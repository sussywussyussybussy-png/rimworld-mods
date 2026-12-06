// The ones that stay the size of a person (the Good Neighbour, the Shipmates, the Extra Hand, the Crew, the Log) keep
// their sprites; a def with a <life> makes the sprite move like something alive instead of sliding about like a game
// piece: it rises and falls a little as it breathes, steps from side to side and lifts as it walks, and stands in
// rings where it stands in water. A behaviour may add to that (TideBehaviour.LifePose): sink (a bow, a crouch),
// tremble, lift.
// How: the place the pawn's sprite is drawn at is nudged just before the game draws it (a prefix on the pawn
// renderer). The nudge is worked out on the anomaly's own tick and only READ when drawing, because part of the
// game's pawn drawing runs off the main thread, where nothing of the game may be asked. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas.Tides
{
    public class LifeProps
    {
        public float bob = 0.018f;          // how far it rises and falls as it breathes, cells
        public float breath = 3.4f;         // seconds to a breath
        public float sway = 0.03f;          // side to side with each step, cells
        public float hop = 0.03f;           // the lift of each step, cells
        public float stride = 1.1f;         // cells to a pair of steps
        public bool ripples = true;         // rings round it where it stands in water
        public float rippleSize = 1.5f;     // how wide the rings grow, cells
    }

    // What a behaviour may add, asked every tick.
    public class LifePose
    {
        public float sink;                  // drawn this much lower (a bow, a crouch), cells
        public float lift;                  // or higher
        public float shake;                 // trembling this far, cells
        public bool still;                  // not breathing, not swaying: stood like a thing (it may still tremble)
    }

    public class LifeState
    {
        public Vector3 last, offset;
        public bool placed;
        public float walked, going;
        public int lastTick = -1;
    }

    [StaticConstructorOnStartup]
    public static class TideLife
    {
        public const string RippleTex = "OpenSeas/Tides/Spread/Ripple";
        static readonly HashSet<ThingDef> lifeDefs = new HashSet<ThingDef>();       // filled once, then only read (it is read off the main thread)
        static readonly LifePose pose = new LifePose();

        static TideLife()
        {
            try
            {
                foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
                {
                    if (d.comps == null) continue;
                    foreach (CompProperties cp in d.comps) { TideProperties tp = cp as TideProperties; if (tp != null && tp.life != null) lifeDefs.Add(d); }
                }
                if (lifeDefs.Count == 0) return;
                Harmony h = new Harmony("local.openseas.aquatic.life");
                int patched = 0;
                // Only the pre-render step: that is where the body's place is worked out and kept. RenderPawnAt uses its
                // own position for nothing but the shadow (which should stay at its feet) and for calling the pre-render
                // step itself when nothing is kept yet, so nudging both would move the sprite twice on those frames.
                foreach (string name in new[] { "ParallelPreRenderPawnAt" })
                {
                    foreach (MethodInfo m in AccessTools.GetDeclaredMethods(typeof(PawnRenderer)))
                    {
                        if (m.Name != name) continue;
                        ParameterInfo[] ps = m.GetParameters();
                        if (ps.Length == 0 || ps[0].ParameterType != typeof(Vector3)) continue;
                        h.Patch(m, new HarmonyMethod(typeof(TideLife), "Nudge"));
                        patched++;
                    }
                }
                if (patched == 0) Log.Warning("[Open Seas] the pawn renderer was not found: the small anomalies will not sway or breathe.");
            }
            catch (Exception e) { Log.Warning("[Open Seas] the small anomalies will not sway or breathe (" + e.Message + ")."); }
        }

        // (may run off the main thread: it reads two fields and nothing else)
        static void Nudge(Pawn ___pawn, ref Vector3 __0)
        {
            try
            {
                if (___pawn == null || !lifeDefs.Contains(___pawn.def) || !___pawn.Spawned || ___pawn.Downed) return;
                TideEntity c = ___pawn.TryGetComp<TideEntity>();
                if (c == null || c.lifeState == null) return;
                __0 += c.lifeState.offset;
            }
            catch (Exception) { }
        }

        static float Jitter(int a, int b)
        {
            unchecked
            {
                uint h = (uint)(a * 374761393 + b * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xffff) / 65535f * 2f - 1f;
            }
        }

        // Every tick of an anomaly with <life> (from TideEntity.Drive): where its sprite is, relative to where it stands.
        public static void Tick(TideEntity c)
        {
            LifeProps lp = c.Settings.life;
            Pawn p = c.Body;
            if (lp == null || !p.Spawned) return;
            LifeState s = c.lifeState;
            if (s == null) { s = new LifeState(); c.lifeState = s; }
            int now = Find.TickManager.TicksGame;
            Vector3 at = p.DrawPos; at.y = 0f;
            if (!s.placed) { s.placed = true; s.last = at; s.lastTick = now; }
            int ticks = Mathf.Clamp(now - s.lastTick, 1, 30);
            s.lastTick = now;
            float d = (at - s.last).magnitude;
            s.last = at;
            if (d > 2f) d = 0f;                             // carried at once (dragged, put somewhere): not a step
            s.walked += d;
            s.going = Mathf.MoveTowards(s.going, d > 0.0006f * ticks ? 1f : 0f, 0.07f * ticks);

            pose.sink = 0f; pose.lift = 0f; pose.shake = 0f; pose.still = false;
            try { c.Behaviour.LifePose(pose); } catch (Exception) { }
            float t = now / 60f, step = s.walked / Mathf.Max(0.2f, lp.stride) * 6.2832f;
            float alive = pose.still ? 0f : 1f;
            float z = alive * (lp.bob * Mathf.Sin(t * 6.2832f / Mathf.Max(0.5f, lp.breath) + (p.thingIDNumber % 13)) * (1f - 0.6f * s.going)
                + lp.hop * Mathf.Abs(Mathf.Sin(step)) * s.going) + pose.lift - pose.sink;
            float x = alive * lp.sway * Mathf.Sin(step) * s.going;
            if (pose.shake > 0f) { x += pose.shake * Jitter(now / 2, p.thingIDNumber); z += pose.shake * 0.6f * Jitter(now / 2, p.thingIDNumber + 77); }
            s.offset = new Vector3(x, 0f, z);
        }

        // Where its sprite is drawn just now, for a behaviour that draws something of its own on it.
        public static Vector3 DrawPos(TideEntity c)
        {
            Vector3 at = c.Body.DrawPos;
            if (c.lifeState != null && c.Settings.life != null && !c.Body.Downed) at += c.lifeState.offset;
            return at;
        }

        // Every frame it is on the screen (from TideEntity.PostDraw): the rings it stands in.
        public static void Draw(TideEntity c)
        {
            LifeProps lp = c.Settings.life;
            Pawn p = c.Body;
            if (lp == null || !lp.ripples || !p.Spawned || p.Dead) return;
            if (!TideKit.IsWater(p.Position, p.Map)) return;
            Rings(p.DrawPos + new Vector3(0f, 0f, -0.28f), lp.rippleSize, Find.TickManager.TicksGame / 60f + (p.thingIDNumber % 7), 0.55f);
        }

        // Two rings widening from a point and fading as they go (anything standing or rising in water).
        public static void Rings(Vector3 at, float size, float time, float strength)
        {
            float y = AltitudeLayer.LowPlant.AltitudeFor();
            for (int k = 0; k < 2; k++)
            {
                float f = (time * 0.42f + k * 0.5f) % 1f;
                float a = strength * Mathf.Sin(f * 3.1416f) * (1f - 0.5f * f);
                float w = size * (0.35f + 0.65f * f);
                TideDraw.Quad(RippleTex, a, at, 0f, w, w * 0.8f, y + 0.001f * k);
            }
        }
    }
}
