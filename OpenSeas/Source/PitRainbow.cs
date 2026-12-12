// A RAINBOW INTO THE CESSPIT (round 1660). The rain on the cesspit's own sea ended and that was that. Now, when it
// stops by day (rain of RainRate Wet or more within the last After ticks, now under Dry, 7 to 17 o'clock, the sky
// bright again), one time in two, once a day at most, the sun comes out on the wet and there is a rainbow over the
// crystal water for Lasts ticks: one foot on the beach (a cell of dry sand at the water's edge, Near to Far cells from
// the whirlpool, PitBottles.Shore) and the other going straight down the whirlpool. It is drawn by the map component
// PitRainbowDrawer while the surface is on screen (PitRainbow.png, from Source/AudioGen/cloud/PitArt_Surface3.py),
// fading in and out, and it fades early if the rain comes back.
//  - SEEN. Every colonist awake out of doors on the map while it stands has "a rainbow into the cesspit"
//    (OS_PitThought_RainbowIntoPit, +3 for a day), once a rainbow.
//  - THE NEAR END. Where its foot comes down on the sand something glints (a message says so): one time in four a few
//    pieces of gold (3 to 8), otherwise a handful of sea glass (3 to 6). A colonist who picks it up while the rainbow
//    still stands has found the end of the rainbow (OS_PitThought_RainbowsEnd, +4 for two days), and a message names
//    them. Left lying where it was when the rainbow fades, it was never quite there, and is gone.
// Kept per map, not saved: a game loaded mid-rainbow forgets it, and the find stays as an ordinary find.
// ErrorOnce 81238071 (the tick), 81238072 (the drawing). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitRainbow
    {
        public const string Seen = "OS_PitThought_RainbowIntoPit", Found = "OS_PitThought_RainbowsEnd", Glass = "OS_SeaGlass";
        public const float Wet = 0.2f, Dry = 0.02f, Chance = 0.5f, Near = 14f, Far = 42f, GoldOdds = 0.25f, Bright = 0.5f;
        public const int After = 2500, Lasts = 2500, FadeIn = 400, FadeOut = 600, RainBack = 300;

        public class Bow
        {
            public IntVec3 foot, end;
            public int start, until;
            public Thing find;
            public Pawn carrier;
            public bool done;
            public readonly HashSet<int> saw = new HashSet<int>();
        }

        static readonly Dictionary<int, Bow> bows = new Dictionary<int, Bow>();       // surface map id -> its rainbow now
        static readonly Dictionary<int, int> lastRain = new Dictionary<int, int>();   // surface map id -> last tick it rained
        static readonly Dictionary<int, int> shown = new Dictionary<int, int>();      // surface map id -> day of its last rainbow

        // the rainbow standing over this map now, or null
        public static Bow Over(Map map)
        {
            Bow b;
            return map != null && bows.TryGetValue(map.uniqueID, out b) ? b : null;
        }

        // every 250 ticks from PitHunt
        public static void Tick(Map map)
        {
            if (map == null || !Cesspit.IsSurface(map) || map.weatherManager == null) return;
            int now = Find.TickManager.TicksGame, id = map.uniqueID;
            bool raining = map.weatherManager.RainRate >= Wet;
            if (raining) lastRain[id] = now;
            Bow b = Over(map);
            if (b != null)
            {
                if (b.until <= now - FadeOut || now < b.start) { End(map, b); bows.Remove(id); return; }   // (a stale one, after a load)
                if (raining && b.until > now + RainBack) b.until = now + RainBack;                          // the rain is back: it fades
                if (now < b.until) Stands(map, b);
                else if (!b.done) End(map, b);
                return;
            }
            int lr;
            if (raining || !lastRain.TryGetValue(id, out lr)) return;
            if (now < lr || now - lr > After) { lastRain.Remove(id); return; }       // too long since: the moment has passed
            if (map.weatherManager.RainRate > Dry || !Sunny(map)) return;
            lastRain.Remove(id);                                                      // one chance for each spell of rain
            int day = GenDate.DaysPassed, had;
            if (shown.TryGetValue(id, out had) && had == day) return;
            if (!Rand.Chance(Chance)) return;
            IntVec3 end = CesspitWhirl.Center(map), foot;
            if (!end.IsValid || !Foot(map, end, out foot)) return;
            shown[id] = day;
            Begin(map, foot, end, now);
        }

        // by day, and the sky bright again
        static bool Sunny(Map map)
        {
            int h = GenLocalDate.HourOfDay(map);
            return h >= 7 && h <= 17 && map.skyManager != null && map.skyManager.CurSkyGlow >= Bright;
        }

        // dry sand at the water's edge, not too near the whirlpool and not too far
        static bool Foot(Map map, IntVec3 end, out IntVec3 foot)
        {
            IntVec3 best = IntVec3.Invalid, at;
            for (int t = 0; t < 24; t++)
            {
                if (!PitBottles.Shore(map, out at)) break;
                if (at.Fogged(map)) continue;
                float d = at.DistanceTo(end);
                if (d >= Near && d <= Far) { foot = at; return true; }
                if (!best.IsValid || Math.Abs(d - (Near + Far) / 2f) < Math.Abs(best.DistanceTo(end) - (Near + Far) / 2f)) best = at;
            }
            foot = best;
            return best.IsValid;
        }

        static void Begin(Map map, IntVec3 foot, IntVec3 end, int now)
        {
            Bow b = new Bow();
            b.foot = foot; b.end = end; b.start = now; b.until = now + Lasts;
            bool gold = Rand.Chance(GoldOdds);
            ThingDef def = gold ? ThingDefOf.Gold : DefDatabase<ThingDef>.GetNamedSilentFail(Glass);
            if (def != null)
            {
                Thing t = ThingMaker.MakeThing(def);
                t.stackCount = gold ? Rand.RangeInclusive(3, 8) : Rand.RangeInclusive(3, 6);
                if (GenPlace.TryPlaceThing(t, foot, map, ThingPlaceMode.Direct)) b.find = t;
            }
            bows[map.uniqueID] = b;
            if (map.mapPawns.FreeColonistsSpawnedCount == 0) return;
            string what = "The rain has stopped over the cesspit's own sea and the sun is out on the wet, and there is a rainbow over the crystal water: one foot on the beach, and the other going straight down the whirlpool.";
            if (b.find != null) what += " Where the near end comes down on the sand, something glints.";
            Messages.Message(what, new LookTargets(new TargetInfo(foot, map)), MessageTypeDefOf.PositiveEvent, false);
        }

        // while it stands: seen by everyone out of doors, and the find picked up or not
        static void Stands(Map map, Bow b)
        {
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (b.saw.Contains(p.thingIDNumber) || p.Downed || !p.Awake() || p.Position.Roofed(map)) continue;
                b.saw.Add(p.thingIDNumber);
                PitThoughts.Give(p, Seen);
            }
            Thing t = b.find;
            if (t == null) return;
            Pawn_CarryTracker ct = t.ParentHolder as Pawn_CarryTracker;
            if (ct != null && ct.pawn != null) b.carrier = ct.pawn;
            if (t.Spawned && t.Position == b.foot && t.Map == map) return;          // still lying there
            Pawn who = b.carrier;
            if (who == null && t.Spawned && t.Map == map)
                for (int i = 0; i < ours.Count; i++)
                    if (ours[i].Position.InHorDistOf(t.Position, 2f) && (who == null || ours[i].Position.DistanceTo(t.Position) < who.Position.DistanceTo(t.Position))) who = ours[i];
            b.find = null;
            if (who == null || !who.IsColonist) return;
            PitThoughts.Give(who, Found);
            Messages.Message(who.LabelShort + " has gone to where the rainbow comes down on the sand, the way nobody bothers to after they are about six, and there really was something there: " + (t.def == ThingDefOf.Gold ? "a few pieces of gold" : "a handful of sea glass, every colour of it") + ".",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // the rainbow fades: what glinted at its end, if it is still lying there, goes with it
        static void End(Map map, Bow b)
        {
            b.done = true;
            Thing t = b.find;
            b.find = null;
            if (t == null || t.Destroyed || !t.Spawned || t.Map != map || t.Position != b.foot || t.ParentHolder is Pawn_CarryTracker) return;
            t.Destroy(DestroyMode.Vanish);
            if (map.mapPawns.FreeColonistsSpawnedCount > 0)
                Messages.Message("The rainbow over the cesspit has faded, and whatever glinted where it came down on the sand has gone with it. It was never quite there.",
                    new LookTargets(new TargetInfo(b.foot, map)), MessageTypeDefOf.NeutralEvent, false);
        }

        // how strongly it shows now, 0 to 1, fading in and out
        public static float Strength(Bow b, float now)
        {
            if (b == null) return 0f;
            float a = Mathf.Clamp01((now - b.start) / FadeIn);
            float o = Mathf.Clamp01((b.until + FadeOut - now) / FadeOut);
            return Mathf.Min(a, o);
        }
    }

    // draws the rainbow over the cesspit's own sea while it stands and the map is on screen
    public class PitRainbowDrawer : MapComponent
    {
        public const float BandMid = 203f / 256f;     // where the bow's middle band meets the bottom edge, as a part of its half width
        static Material mat;
        static MaterialPropertyBlock block;
        static bool looked;

        public PitRainbowDrawer(Map map) : base(map) { }

        public override void MapComponentUpdate()
        {
            if (Find.CurrentMap != map) return;
            PitRainbow.Bow b = PitRainbow.Over(map);
            if (b == null || !Cesspit.IsSurface(map)) return;
            try
            {
                if (!looked)
                {
                    looked = true;
                    block = new MaterialPropertyBlock();
                    if (ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitRainbow", false) != null)
                        mat = MaterialPool.MatFrom("OpenSeas/Cesspit/PitRainbow", ShaderDatabase.Transparent);
                }
                if (mat == null) return;
                float now = Find.TickManager.TicksGame;
                float s = PitRainbow.Strength(b, now);
                if (s <= 0.001f) return;
                Vector3 a = b.foot.ToVector3Shifted(), e = b.end.ToVector3Shifted();
                Vector3 along = e - a;
                along.y = 0f;
                float dist = along.magnitude;
                if (dist < 1f) return;
                Vector3 n = new Vector3(-along.z, 0f, along.x) / dist;          // square to the line between its feet
                if (n.z < 0f || (n.z == 0f && n.x < 0f)) n = -n;                // and it bows up the screen
                float width = dist / BandMid, height = width / 2f;
                Vector3 mid = (a + e) / 2f + n * (height / 2f);
                mid.y = AltitudeLayer.Weather.AltitudeFor();
                Quaternion q = Quaternion.LookRotation(n, Vector3.up);
                block.SetColor(ShaderPropertyIDs.Color, new Color(1f, 1f, 1f, s * (0.85f + 0.15f * Mathf.Sin(now / 90f))));
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(mid, q, new Vector3(width, 1f, height)), mat, 0, null, 0, block);
            }
            catch (Exception ex) { Log.ErrorOnce("[Open Seas] drawing the rainbow: " + ex, 81238072); }
        }
    }
}
