// The Swallow (ULTIMATE; offering platform, 45 raw meat). Not a creature so much as a place: a vertical fold that stands
// open far offshore (it moves itself out there on arrival: 12-22 cells from land, as near the colony as it can) with the
// water running upward into it. It never moves and never fights. Every 6-10 hours it BREATHES: an hour before, the
// water near it starts to darken and run uphill (warning); then for 30 seconds it inhales, and everything in the water
// within 45 cells (people, animals, corpses, floating items, boats) is dragged toward it, faster the nearer it is;
// whatever reaches the fold is gone (boats are smashed and flung back instead). Then it closes with a blow you feel in
// your teeth, and a moment later EXHALES: monstrous swells (tier 4) roll out from it in eight directions. Harming it
// only makes it breathe sooner. A heavy offering at the platform keeps it shut for a day. Killing it is possible (it is
// enormous) and it goes out with one last, smaller exhale.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas.Tides.Species
{
    public class Swallow : TideBehaviour
    {
        const float Reach = 45f;
        const int InhaleTicks = 1800;

        int nextInhale = -1;
        int inhaleStart = -1;
        int closedAt = -999999;
        int exhaleAt = -1;
        bool warned;
        int taken;
        int lastProvoked = -999999;

        // ------------------------------------------------------------------ arrival: out to sea
        public override void Arrive()
        {
            TideKit.MakeNeutral(Body);
            IntVec3 c = FindStation();
            if (c.IsValid && c != Body.Position && TideKit.Teleport(Body, c)) comp.home = c;
            nextInhale = Now + Rand.Range(6 * Hour, 10 * Hour);
        }

        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatBig; }

        public override string ArrivalLetterText()
        {
            return "Far out, the sea has a seam in it. A tall fold stands open on the water, and the water around it runs the wrong way: upward, "
                + "into the fold, in long glassy ropes.\n\nEvery few hours it draws a breath. Whatever is in the water when it does goes with the "
                + "water.\n\nIt is not hungry for anything in particular. It is simply open. The old harbour towns used to throw it something heavy, "
                + "so that it would close for a while.";
        }

        // Deep water 12-22 cells from land, as near the colony as possible (the offering platform must reach it).
        IntVec3 FindStation()
        {
            Map map = Map;
            IntVec3 colony = Body.Position;
            List<Pawn> cs = TideKit.Colonists(map);
            if (cs.Count > 0)
            {
                int x = 0, z = 0;
                foreach (Pawn p in cs) { x += p.Position.x; z += p.Position.z; }
                colony = new IntVec3(x / cs.Count, 0, z / cs.Count);
            }
            IntVec3 best = IntVec3.Invalid;
            float bestScore = float.MaxValue;
            CellRect r = Bands.SeaRect(map);
            for (int z = r.minZ; z <= r.maxZ; z += 2)
                for (int x = r.minX; x <= r.maxX; x += 2)
                {
                    IntVec3 c = new IntVec3(x, 0, z);
                    if (!c.InBounds(map) || !TideKit.IsWater(c, map) || c.Fogged(map)) continue;
                    int d = TideKit.DistanceToLand(map, c);
                    if (d < 3) continue;   // without walkable deep water (no SeafaringFix / Waves) it settles for the deepest shallows
                    if (!c.Walkable(map) || c.GetFirstPawn(map) != null) continue;
                    float score = (c - colony).LengthHorizontal + (d < 12 ? (12 - d) * 6f : d > 22 ? (d - 22) * 4f : 0f);
                    if (score < bestScore) { bestScore = score; best = c; }
                }
            return best;
        }

        // ------------------------------------------------------------------ the breath
        public override void TickInterval()
        {
            if (!Body.Spawned || Map == null) return;
            if (goBack)
            {
                goBack = false;
                IntVec3 c = FindStation();
                if (c.IsValid && c != Body.Position && TideKit.Teleport(Body, c)) comp.home = c;
            }
            if (TideKit.Hostile(Body)) TideKit.MakeNeutral(Body);
            if (nextInhale < 0) nextInhale = Now + Rand.Range(6 * Hour, 10 * Hour);
            if (exhaleAt >= 0 && Now >= exhaleAt) Exhale(4, 8);
            if (comp.Quiet)
            {
                if (inhaleStart >= 0) { inhaleStart = -1; closedAt = Now; }   // fed mid-breath: it shuts, quietly
                if (nextInhale < comp.quietUntil + Hour) { nextInhale = comp.quietUntil + Rand.Range(2 * Hour, 4 * Hour); warned = false; }
                return;
            }
            if (inhaleStart >= 0)
            {
                Pull();
                int t = Now - inhaleStart;
                if (t % 600 < 60) TideKit.Shake(Map, 0.6f + 1.4f * t / InhaleTicks);
                if (t >= InhaleTicks) Close();
                return;
            }
            if (!warned && Now >= nextInhale - Hour) Warn();
            if (Now >= nextInhale) StartInhale();
        }

        void Warn()
        {
            warned = true;
            Messages.Message("The water around the Swallow is running uphill. It will breathe within the hour: get everyone out of the water.",
                new LookTargets(Body), MessageTypeDefOf.ThreatBig, false);
            TideKit.PlayOnCamera("OS_Tide_Swallow_Warning", Map);
            foreach (Pawn p in TideKit.Colonists(Map)) if (TideKit.IsWater(p.Position, Map) && TideKit.CanSee(p)) TideKit.Sanity(p, -0.01f);
        }

        void StartInhale()
        {
            inhaleStart = Now;
            if (!warned) Warn();
            TideKit.PlayOnCamera("OS_Tide_Swallow_Inhale", Map);
            TideKit.Shake(Map, 1f);
            foreach (Pawn p in TideKit.Colonists(Map)) if (TideKit.CanHear(p)) TideKit.Sanity(p, -0.025f);
        }

        void Pull()
        {
            Map map = Map;
            IntVec3 eye = Body.Position;
            float frac = Mathf.Clamp01((Now - inhaleStart) / (float)InhaleTicks);
            var victims = new List<Thing>();
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                // Not the leviathan's own bodies (its hitbox segments are pawns the boss places itself).
                if (p == Body || p.Dead || TideIntegration.IsTide(p) || LeviathanSea.IsPart(p) || !Bands.InSea(map, p.Position)) continue;
                if (!TideKit.IsWater(p.Position, map) || !p.Position.InHorDistOf(eye, Reach)) continue;
                victims.Add(p);
            }
            foreach (Thing t in map.listerThings.ThingsInGroup(ThingRequestGroup.HaulableEver))
            {
                if (!t.Spawned || t is Pawn || !t.Position.InHorDistOf(eye, Reach) || !TideKit.IsWater(t.Position, map) || !Bands.InSea(map, t.Position)) continue;
                victims.Add(t);
            }
            foreach (Thing v in victims)
            {
                if (!v.Spawned) continue;
                float d = (v.Position - eye).LengthHorizontal;
                if (d <= 2.2f || (comp.Big != null && comp.Big.DistanceTo(v.Position) <= 1.3f)) { Take(v); continue; }      // whatever touches the fold
                int steps = d < 12f ? 3 : d < 25f ? 2 : 1;
                if (frac > 0.6f && d < 20f) steps++;   // the last breaths are the strongest
                IntVec3 step = Mover.StepFor(new Vector2(eye.x - v.Position.x, eye.z - v.Position.z));
                Mover.TryShove(v, step, steps, true);
                Pawn p = v as Pawn;
                if (p != null && p.IsColonist) TideKit.Sanity(p, -0.006f);
            }
        }

        void Take(Thing v)
        {
            Map map = Map;
            IntVec3 eye = Body.Position;
            if (Mover.IsVehicle(v))
            {
                v.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(150f, 260f), 0.5f, -1f, Body));
                if (v.Spawned)
                {
                    IntVec3 away = Mover.StepFor(new Vector2(v.Position.x - eye.x, v.Position.z - eye.z));
                    if (away == IntVec3.Zero) away = GenAdj.CardinalDirections[Rand.Range(0, 4)];
                    Mover.TryShove(v, away, 6, true);
                }
                Messages.Message("The Swallow has crushed a hull and spat it back out.", new LookTargets(new TargetInfo(eye, map)), MessageTypeDefOf.NegativeEvent, false);
                TideKit.Play("OS_Tide_Swallow_Gulp", eye, map);
                return;
            }
            Pawn p = v as Pawn;
            string letter = null;
            if (p != null)
            {
                letter = p.LabelShortCap + " was pulled into the Swallow with the water. The fold closed over " + p.LabelShort + " and there was nothing left on "
                    + "the surface, not even a ripple.";
                if (!p.Dead) p.Kill(new DamageInfo(DamageDefOf.Crush, 999f, 1f, -1f, Body), null);
                Thing body = p.Corpse != null && !p.Corpse.Destroyed ? (Thing)p.Corpse : null;
                if (body != null) TideKit.PullUnder(body, null);   // the game already sent its death letter
                if (p.IsColonist || p.Faction == Faction.OfPlayer) Messages.Message(letter, new LookTargets(new TargetInfo(eye, map)), MessageTypeDefOf.NegativeHealthEvent, true);
            }
            else
            {
                Corpse c = v as Corpse;
                if (c != null) letter = c.InnerPawn.LabelShortCap + "'s body was pulled into the Swallow.";
                TideKit.PullUnder(v, letter);
            }
            taken++;
            TideKit.Play("OS_Tide_Swallow_Gulp", eye, map);
            if (p != null)
                foreach (Pawn w in TideKit.Colonists(map))
                    if (TideKit.CanSee(w) && w.Position.InHorDistOf(eye, 50f)) TideKit.Sanity(w, -0.04f);
        }

        void Close()
        {
            inhaleStart = -1;
            closedAt = Now;
            warned = false;
            nextInhale = Now + Rand.Range(6 * Hour, 10 * Hour);
            exhaleAt = Now + 150;
            TideKit.PlayOnCamera("OS_Tide_Swallow_Close", Map);
            TideKit.Shake(Map, 5f);
            foreach (Pawn p in TideKit.Colonists(Map)) { TideKit.Thought(p, "OS_Tide_Swallow_HorizonDropped"); if (TideKit.CanHear(p)) TideKit.Sanity(p, -0.01f); }
        }

        // Monstrous swells out of the fold, in `count` directions.
        void Exhale(int tier, int count)
        {
            exhaleAt = -1;
            Map map = Map;
            if (map == null) return;
            Events ev = Events.For(map);
            if (ev != null)
            {
                Vector2 origin = new Vector2(Body.PositionHeld.x + 0.5f, Body.PositionHeld.z + 0.5f);
                float off = Rand.Range(0f, Mathf.PI * 2f);
                for (int k = 0; k < count; k++)
                {
                    try { SwellSystem.SpawnFrom(ev, origin, off + k * Mathf.PI * 2f / count, tier, Rand.Range(18f, 26f)); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the Swallow could not exhale: " + e.Message, 0x5a1104); break; }
                }
            }
            TideKit.PlayOnCamera("OS_Tide_Swallow_Exhale", map);
            TideKit.Shake(map, 3f);
            Messages.Message("The Swallow breathes out. Great swells are rolling away from it.", new LookTargets(new TargetInfo(Body.Position, map)), MessageTypeDefOf.ThreatSmall, false);
        }

        // ------------------------------------------------------------------ provocation and death
        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            if (inhaleStart >= 0 || comp.Quiet || Now - lastProvoked < 2 * Hour) return;
            lastProvoked = Now;
            if (nextInhale - Now > Hour + 600)
            {
                nextInhale = Now + Hour;
                warned = false;
                Messages.Message("Something under the fold has noticed the wound. The Swallow will breathe early.", new LookTargets(Body), MessageTypeDefOf.ThreatBig, false);
            }
        }

        // Back out of a holding vault (an escape): it goes back out to its station at sea, where it belongs.
        bool goBack;    // not saved: set on a respawn, done at the next think
        public override void OnSpawned(bool respawningAfterLoad)
        {
            if (!respawningAfterLoad && comp.arrived && !Body.Dead) goBack = true;
        }

        public override void OnKilled(Map map, DamageInfo? dinfo)
        {
            if (map == null) return;
            inhaleStart = -1;
            TideKit.PlayOnCamera("OS_Tide_Swallow_Close", map);
            TideKit.Shake(map, 7f);
            Events ev = Events.For(map);
            if (ev != null)
            {
                Vector2 origin = new Vector2(Body.PositionHeld.x + 0.5f, Body.PositionHeld.z + 0.5f);
                float off = Rand.Range(0f, Mathf.PI * 2f);
                for (int k = 0; k < 6; k++)
                {
                    try { SwellSystem.SpawnFrom(ev, origin, off + k * Mathf.PI / 3f, 3, 20f); }
                    catch (Exception) { break; }
                }
            }
            Find.LetterStack.ReceiveLetter("The Swallow has closed",
                "The fold has shut for good. The water around it falls flat, all at once, as if it had been holding its breath for a very long time.\n\n"
                + "The horizon is where it should be.", LetterDefOf.PositiveEvent, new LookTargets(new TargetInfo(Body.PositionHeld, map)));
        }

        // ------------------------------------------------------------------ per tick: what the water does
        public override void Tick()
        {
            Map map = Map;
            if (map == null || Find.CurrentMap != map || !TideTime.Due(Body, 6)) return;
            IntVec3 eye = Body.Position;
            if (!eye.ShouldSpawnMotesAt(map)) return;
            if (inhaleStart >= 0)
            {
                float frac = Mathf.Clamp01((Now - inhaleStart) / (float)InhaleTicks);
                float ring = Mathf.Lerp(Reach * 0.8f, 3f, (Now % 120) / 120f);
                for (int i = 0; i < 3; i++)
                {
                    Vector2 o = Rand.UnitVector2 * ring * Rand.Range(0.6f, 1f);
                    Vector3 p = Body.DrawPos + new Vector3(o.x, 0f, o.y);
                    IntVec3 pc = p.ToIntVec3();
                    if (pc.InBounds(map) && TideKit.IsWater(pc, map)) FleckMaker.WaterSplash(p, map, Rand.Range(0.8f, 1.8f), 3f);
                }
                FleckMaker.WaterSplash(Body.DrawPos + new Vector3(Rand.Range(-0.6f, 0.6f), 0f, Rand.Range(0.2f, 1.6f)), map, 1.5f + 2.5f * frac, 8f);
            }
            else if (warned && Rand.Chance(0.35f))
            {
                FleckMaker.WaterSplash(Body.DrawPos + new Vector3(Rand.Range(-0.5f, 0.5f), 0f, Rand.Range(0.3f, 1.4f)), map, 1f, 5f);
            }
        }

        // ------------------------------------------------------------------ drawing: the sea darkens around it
        static Material darkMat;
        static Material DarkMat
        {
            get
            {
                if (darkMat == null)
                {
                    const int n = 64;
                    Texture2D tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
                    tex.wrapMode = TextureWrapMode.Clamp;
                    Color32[] px = new Color32[n * n];
                    for (int y = 0; y < n; y++)
                        for (int x = 0; x < n; x++)
                        {
                            float dx = (x + 0.5f) / n * 2f - 1f, dy = (y + 0.5f) / n * 2f - 1f;
                            float a = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy));
                            a = a * a * (3f - 2f * a);
                            px[y * n + x] = new Color32(4, 8, 14, (byte)Mathf.RoundToInt(a * 255f));
                        }
                    tex.SetPixels32(px);
                    tex.Apply(false, false);
                    darkMat = new Material(ShaderDatabase.Transparent);
                    darkMat.mainTexture = tex;
                }
                return darkMat;
            }
        }

        // The fold: a seam while it is shut, standing wide open while it breathes in (BigBody.cs).
        public override void BigPose(BigPose pose)
        {
            if (inhaleStart >= 0) pose.open = 1f;
            else if (exhaleAt >= 0) pose.open = 0.6f;
            else if (warned && nextInhale > Now) pose.open = 0.12f + 0.4f * Mathf.Clamp01(1f - (nextInhale - Now) / (float)Hour);
            else pose.open = 0.06f;
        }

        public override void DrawExtra()
        {
            float level, radius;
            if (inhaleStart >= 0)
            {
                float f = Mathf.Clamp01((Now - inhaleStart) / (float)InhaleTicks);
                level = 0.4f + 0.4f * f; radius = 18f + 22f * f;
            }
            else if (warned && nextInhale > Now)
            {
                float f = Mathf.Clamp01(1f - (nextInhale - Now) / (float)Hour);
                level = 0.4f * f; radius = 8f + 10f * f;
            }
            else if (Now - closedAt < 900)
            {
                float f = 1f - (Now - closedAt) / 900f;
                level = 0.8f * f; radius = 40f;
            }
            else return;
            if (level <= 0.01f) return;
            Material m = DarkMat;
            m.color = new Color(1f, 1f, 1f, level);
            Vector3 pos = Body.DrawPos;
            pos.y = Altitudes.AltitudeFor(AltitudeLayer.TerrainScatter) + 0.0047f;
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(pos, Quaternion.identity, new Vector3(radius * 2f, 1f, radius * 2f)), m, 0);
        }

        // ------------------------------------------------------------------ jobs: none, it is a place
        public override Job TryGiveJob() { return TideKit.Wait(600); }

        // ------------------------------------------------------------------ the offering platform
        public override string ServiceLabel { get { return "Heavy offering (45 raw meat)"; } }

        public override bool Pay(ShoreStation at, int reply)
        {
            return TideKit.TakeNear(at, t => t.def.IsMeat, 45, "raw meat");
        }

        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            comp.Settle(24);
            bool mid = inhaleStart >= 0;
            inhaleStart = -1;
            warned = false;
            if (mid) closedAt = Now;
            nextInhale = comp.quietUntil + Rand.Range(2 * Hour, 4 * Hour);
            TideKit.Play("OS_Tide_Swallow_Gulp", Body);
            Messages.Message("The offering went into the fold. The water near it is lying flat again.", new LookTargets(Body), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        // ------------------------------------------------------------------ UI
        public override string InspectExtra()
        {
            if (inhaleStart >= 0) return "It is breathing in. Everything in the water within " + (int)Reach + " cells is moving toward it.";
            string s = "Next breath in about " + Mathf.Max(0, (nextInhale - Now) / Hour) + " h.";
            if (warned) s = "The water near it is running uphill: it will breathe very soon.";
            if (taken > 0) s += "\nIt has taken " + taken + (taken == 1 ? " thing." : " things.");
            return s;
        }

        public override IEnumerable<Gizmo> Gizmos()
        {
            if (!Prefs.DevMode) yield break;
            yield return new Command_Action { defaultLabel = "DEV: breathe now", icon = Body.def.uiIcon, action = delegate { nextInhale = Now; warned = true; } };
        }

        public override string MindContext(Pawn about)
        {
            return "Far offshore stands the Swallow, a fold in the sea that breathes in every few hours and drags everything in the water toward it. "
                + "Nobody should be in the water when it does.";
        }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref nextInhale, "nextInhale", -1);
            Scribe_Values.Look(ref inhaleStart, "inhaleStart", -1);
            Scribe_Values.Look(ref closedAt, "closedAt", -999999);
            Scribe_Values.Look(ref exhaleAt, "exhaleAt", -1);
            Scribe_Values.Look(ref warned, "warned");
            Scribe_Values.Look(ref taken, "taken");
            Scribe_Values.Look(ref lastProvoked, "lastProvoked", -999999);
        }
    }
}
