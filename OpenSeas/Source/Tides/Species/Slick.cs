// The Slick (Advanced; black basin, which must be DARK: "cover the basin"). An oily patch in which a hand keeps
// struggling to the surface; its owner is still on shore. By day it lies offshore. At night it drifts along the coast
// toward light: when a colonist near the water stands in light (glow > 0.3), it raises a REFLECTION of them - a dark,
// wet copy (their own likeness, darkened, standing in a puddle of the oil) that steps out of the water and hunts ONLY
// them: faster in light, slower in darkness. The reflection dissolves at dawn, when its original is far inland in
// darkness, when its original dies or leaves, when the Slick is gone or covered. If it brings its original down it
// drags them to the water and pours itself into them (oil in the lungs, drowning, a great loss of sanity). Seeing
// your own reflection hunt you is ruinous for sanity; while it hunts, the Slick breathes in time with its victim.
// The Slick itself never attacks: touched, it grabs an ankle and pulls; shot, it sinks and surfaces elsewhere.
//
// It is not a thing on one tile: it is a SPREAD (SpreadBody.cs), a patch of oil lying over fifteen tiles of the water
// when the basin is covered, eighteen by day, twenty-five after dark. All of it is the Slick: any tile of it can be
// shot or struck, and it reaches as far as it lies:
//   - a reflection climbs out of the oil itself, at the edge of the patch nearest the one it copies, and only for
//     someone within sixteen cells of that edge (so where the patch has drifted to is what matters);
//   - whoever wades into the patch is coated (slowed for some hours), and after dark the hand closes on an ankle
//     and draws them a step toward the middle;
//   - struck from anywhere along its edge it pulls the striker in; shot, the whole patch draws together, goes under
//     and spreads out again somewhere else;
//   - by day it lies far enough out that none of it touches the shore.
// Held, it is a puddle filling the platform (nine tiles of it on an ordinary one, about twenty on a great vault).
using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas.Tides.Species
{
    public class Slick : TideBehaviour
    {
        public const float LitGlow = 0.3f;
        const int MaxReflections = 2;

        // saved state
        Pawn lure;                              // the lit colonist it is drifting toward
        int nextRaise;
        int nextBreath;
        int nextSubmerge;
        int raised;
        bool lettered;
        int nextCling, sunkUntil;
        bool clingTold;

        // ------------------------------------------------------------------ the patch
        public override void SpreadPose(SpreadPose pose)
        {
            if (!Body.Spawned) { pose.cells = 21; return; }             // held: as much of it as the platform has room for
            pose.sunk = Now < sunkUntil;
            pose.cells = comp.Quiet ? 15 : Night(Map) ? 25 : 18;
        }

        // The tile of the patch nearest to `to` that something can climb out of.
        IntVec3 EdgeToward(IntVec3 to)
        {
            Map map = Map;
            IntVec3 best = IntVec3.Invalid; int bd = int.MaxValue;
            if (comp.Spread != null)
                foreach (IntVec3 c in comp.Spread.Cells)
                {
                    if (!c.InBounds(map) || !c.Walkable(map)) continue;
                    int d = (c - to).LengthHorizontalSquared;
                    if (d < bd) { bd = d; best = c; }
                }
            return best;
        }

        // Whoever wades into it: the oil clings, and after dark the hand closes on an ankle.
        static HediffDef coatDef;
        void Cling(Map map)
        {
            if (comp.Quiet || comp.Spread == null || Now < nextCling) return;
            Pawn got = null;
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (p == Body || p.Dead || p.Downed || !p.RaceProps.IsFlesh || TideIntegration.IsTide(p) || Mover.IsVehicle(p) || Mover.IsFish(p)) continue;
                if (!comp.Spread.Covers(p.Position)) continue;
                got = p;
                break;
            }
            if (got == null) return;
            bool night = Night(map);
            nextCling = Now + (night ? 240 : 420);
            if (coatDef == null) coatDef = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_Slick_Coated");
            if (coatDef != null) HealthUtility.AdjustSeverity(got, coatDef, 0.35f);
            if (night)
            {
                if (got.Position != Body.Position) TideKit.Drag(got, Body.Position, 1, 60);
                TideKit.Play("OS_Tide_Slick_Surface", got);
                if (got.Spawned) MoteMaker.ThrowText(got.DrawPos + new Vector3(0f, 0f, 0.6f), map, "(a hand closes on the ankle)", TideKit.Voice, 3f);
                if (got.IsColonist) TideKit.Sanity(got, -0.012f);
            }
            if (!clingTold && got.Faction == Faction.OfPlayer)
            {
                clingTold = true;
                Messages.Message(got.LabelShortCap + " is wading through the Slick. The oil clings to whatever enters it, and after dark the hand in it takes hold.", new LookTargets(got), MessageTypeDefOf.NegativeEvent, false);
            }
        }

        public static bool Night(Map map)
        {
            if (map == null) return false;
            int h = GenLocalDate.HourOfDay(map);
            return h >= 20 || h < 5;
        }
        public static float Glow(Map map, IntVec3 c) { return c.InBounds(map) ? map.glowGrid.GroundGlowAt(c, false, false) : 0f; }

        // ------------------------------------------------------------------ arrival
        public override void Arrive()
        {
            if (comp.groupId < 0) comp.groupId = TideKit.NewGroup();
            nextRaise = Now + 2500;
        }

        public override string ArrivalLetterText()
        {
            return "An oily patch has drifted in against the shore and will not break up. In the middle of it a hand keeps rising, fingers spread, as if someone underneath were trying to climb out, though the slick is no deeper than a puddle.\n\n"
                + "One of the colonists looked into it for a long time and said, afterwards, that the face under the oil was their own, and that it had been looking up at them first.\n\n"
                + "In daylight it keeps its distance. It seems to like the lamps.";
        }
        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatSmall; }

        // ------------------------------------------------------------------ the mind
        public List<Pawn> Reflections()
        {
            var list = new List<Pawn>();
            if (!Body.Spawned) return list;
            foreach (Pawn p in TideKit.Group(Map, comp.groupId))
            {
                if (p == Body || p.Dead) continue;
                TideEntity c = p.TryGetComp<TideEntity>();
                if (c != null && c.Behaviour is SlickReflection) list.Add(p);
            }
            return list;
        }

        public override void TickInterval()
        {
            if (!Body.Spawned) return;
            Map map = Map;
            int now = Now;
            if (lure != null && (!TideKit.OnMap(lure, map) || lure.Downed)) lure = null;
            List<Pawn> refl = Reflections();
            Cling(map);
            if (comp.Quiet) { lure = null; DissolveAll(refl, "The basin's lid closes. Out by the water, something that was wearing a colonist's shape comes apart into oil."); return; }
            if (!Night(map)) { lure = null; DissolveAll(refl, refl.Count > 0 ? "Dawn. The reflections by the water lose their shape and run back into the oil." : null); return; }

            lure = FindLitColonist(map);
            // (only for someone within sixteen cells of the oil: the reflection climbs out of the patch itself)
            if (lure != null && now >= nextRaise && refl.Count < MaxReflections && !Hunted(lure, refl) && comp.BodyDistance(lure.Position) <= 16f) Raise(lure);

            // While a reflection hunts, the Slick breathes in time with the one it copies.
            if (refl.Count > 0 && now >= nextBreath)
            {
                nextBreath = now + Rand.Range(500, 900);
                foreach (Pawn r in refl)
                {
                    SlickReflection rb = r.TryGetComp<TideEntity>().Behaviour as SlickReflection;
                    Pawn o = rb == null ? null : rb.original;
                    if (!TideKit.OnMap(o, map)) continue;
                    TideKit.Play("OS_Tide_Slick_Breath", o);
                    if (TideKit.CanHear(o)) TideKit.Sanity(o, -0.01f);
                }
            }
        }

        // The nearest colonist standing in light within ten cells of water.
        Pawn FindLitColonist(Map map)
        {
            Pawn best = null; float bd = float.MaxValue;
            foreach (Pawn p in TideKit.Colonists(map))
            {
                if (p.Downed || Glow(map, p.Position) <= LitGlow) continue;
                float d = (p.Position - Body.Position).LengthHorizontalSquared;
                if (d >= bd) continue;
                if (!TideKit.NearestWater(map, p.Position, 10).IsValid) continue;
                best = p; bd = d;
            }
            return best;
        }

        static bool Hunted(Pawn victim, List<Pawn> refl)
        {
            foreach (Pawn r in refl)
            {
                SlickReflection rb = r.TryGetComp<TideEntity>().Behaviour as SlickReflection;
                if (rb != null && rb.original == victim) return true;
            }
            return false;
        }

        void Raise(Pawn victim)
        {
            Map map = Map;
            PawnKindDef kind = DefDatabase<PawnKindDef>.GetNamedSilentFail("OS_Tide_SlickReflection");
            if (kind == null) return;
            // out of the oil, at the edge of the patch nearest the one it copies
            IntVec3 at = EdgeToward(victim.Position);
            if (!at.IsValid) at = TideKit.NearestWater(map, victim.Position, 12);
            if (!at.IsValid) at = Body.Position;
            Pawn r = TideKit.SpawnBody(kind, map, at, comp.groupId, Faction.OfEntities);
            if (r == null) return;
            TideEntity rc = r.TryGetComp<TideEntity>();
            SlickReflection rb = rc == null ? null : rc.Behaviour as SlickReflection;
            if (rb == null) { r.Destroy(DestroyMode.Vanish); return; }
            // (the patch is entered in every one of its tiles, so SpawnBody puts it beside the oil: move it into it)
            if (at.IsValid && r.Position != at) Mover.Teleport(r, at);
            rb.Bind(victim, Body);
            nextRaise = Now + Rand.Range(5000, 10000);
            raised++;
            TideKit.Play("OS_Tide_Slick_Surface", r);
            if (r.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(r.DrawPos, map, 2.4f, 3f);
            // Your own shape climbing out of the water.
            TideKit.Sanity(victim, -0.08f);
            TideKit.Thought(victim, "OS_Tide_Slick_MyReflection");
            foreach (Pawn w in TideKit.Colonists(map))
            {
                if (w == victim || !TideKit.CanSee(w) || !w.Position.InHorDistOf(r.Position, 15f) || !GenSight.LineOfSight(w.Position, r.Position, map)) continue;
                TideKit.Sanity(w, -0.02f);
                TideKit.Thought(w, "OS_Tide_Slick_SawReflection");
            }
            string text = "Something has climbed out of the oil at the water's edge. It has " + victim.LabelShort + "'s shape, " + victim.LabelShort + "'s walk, and nothing at all where the face should catch the light.\n\n"
                + "It is coming for " + victim.LabelShort + ", and for no one else. It moves quickly in the light.";
            if (!lettered) { lettered = true; Find.LetterStack.ReceiveLetter("Reflection: " + victim.LabelShort, text, LetterDefOf.ThreatBig, new LookTargets(r)); }
            else Messages.Message("The Slick has raised a reflection of " + victim.LabelShort + ".", new LookTargets(r), MessageTypeDefOf.ThreatBig, false);
        }

        static void DissolveAll(List<Pawn> refl, string message)
        {
            if (refl.Count == 0) return;
            Pawn first = null;
            foreach (Pawn r in refl)
            {
                SlickReflection rb = r.TryGetComp<TideEntity>().Behaviour as SlickReflection;
                if (rb == null) continue;
                if (first == null && r.Spawned) first = r;
                rb.Dissolve(null);
            }
            if (message != null && first != null) Messages.Message(message, new LookTargets(first.PositionHeld, first.MapHeld), MessageTypeDefOf.NeutralEvent, false);
        }

        // ------------------------------------------------------------------ movement
        public override Job TryGiveJob()
        {
            if (Body.Downed) return null;
            Map map = Map;
            IntVec3 home = comp.home.IsValid ? comp.home : Body.Position;
            if (Night(map))
            {
                if (!comp.Quiet && lure != null && TideKit.OnMap(lure, map))
                {
                    IntVec3 w = TideKit.NearestWater(map, lure.Position, 25);
                    if (w.IsValid && w != Body.Position && Body.CanReach(w, PathEndMode.OnCell, Danger.Deadly)) return TideKit.Goto(w, LocomotionUrgency.Walk, 900);
                    return TideKit.Wait(300);
                }
                IntVec3 c;
                if (TideKit.TryWaterCellNear(map, home, 18, Body, out c) && c != Body.Position) return TideKit.Goto(c, LocomotionUrgency.Amble, 1500);
                return TideKit.Wait(300);
            }
            // By day it lies out on the water, far enough that no part of the patch touches the shore.
            if (TideKit.DistanceToLand(map, Body.Position) < 7)
            {
                IntVec3 off = TideKit.Offshore(map, home, 8, 30);
                if (off.IsValid && off != Body.Position && Body.CanReach(off, PathEndMode.OnCell, Danger.Deadly)) return TideKit.Goto(off, LocomotionUrgency.Amble, 2000);
            }
            return TideKit.Wait(Rand.Range(600, 1200));
        }

        // ------------------------------------------------------------------ reactions
        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            Pawn by = dinfo.Instigator as Pawn;
            if (by == null || by == Body || TideIntegration.IsTide(by) || Body.Dead || Body.Downed) return;
            Map map = Map;
            int now = Now;
            if (by.Spawned && comp.BodyDistance(by.Position) <= 1.5f)
            {
                // Struck from anywhere along its edge: a hand closes on the ankle and pulls.
                IntVec3 deep = TideKit.NearestWater(map, Body.Position, 8, true);
                if (!deep.IsValid) deep = Body.Position;
                TideKit.Drag(by, deep, 2, 90);
                TideKit.Play("OS_Tide_Slick_Surface", by);
                if (by.IsColonist) TideKit.Sanity(by, -0.02f);
                return;
            }
            if (now < nextSubmerge) return;
            IntVec3 to = TideKit.Offshore(map, Body.Position, 6, 30);
            if (!to.IsValid || to.InHorDistOf(by.Position, 12f))
            {
                IntVec3 alt;
                if (!TideKit.TryWaterCellNear(map, comp.home.IsValid ? comp.home : Body.Position, 30, null, out alt) || alt.InHorDistOf(by.Position, 12f)) return;
                to = alt;
            }
            nextSubmerge = now + 2500;
            TideKit.Play("OS_Tide_Slick_Call", Body);
            // the whole patch draws together and goes under; it spreads out again where it comes up
            TideKit.Teleport(Body, to);
            sunkUntil = now + 150;
            if (comp.Spread != null) comp.Spread.Refresh();
        }

        public override void OnStudied(Pawn studier)
        {
            // Studying it is looking into it.
            if (studier == null) return;
            TideKit.Sanity(studier, -0.015f);
            if (studier.Spawned) TideKit.Play("OS_Tide_Slick_Breath", studier);
        }

        // ------------------------------------------------------------------ the black basin, in darkness
        public override string ServiceLabel { get { return "Cover the basin (in darkness)"; } }
        public override bool StationOperational(ShoreStation at)
        {
            if (at == null || !at.Spawned) return false;
            if (Glow(at.Map, at.Position) > LitGlow)
            {
                Messages.Message("The basin is lit. A lid closed under a lamp only holds another reflection: put the " + at.LabelShort + " in darkness first.", at, MessageTypeDefOf.RejectInput, false);
                return false;
            }
            return true;
        }
        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            comp.Settle(24);
            lure = null;
            DissolveAll(Reflections(), null);
            return true;
        }

        public override string InspectExtra()
        {
            if (!Body.Spawned) return null;
            int n = Reflections().Count;
            string s = Night(Map) ? (lure != null ? "Drifting toward the light around " + lure.LabelShort + "." : "Drifting along the shore.") : "Lying out on the water until dark.";
            if (comp.Spread != null && comp.Spread.Cells.Count > 1) s += " Spread over " + comp.Spread.Cells.Count + " tiles.";
            if (n > 0) s += " Reflections walking: " + n + ".";
            else if (raised > 0) s += " Reflections raised: " + raised + ".";
            return s;
        }

        // ------------------------------------------------------------------ what it looks like
        // Oil lying on the water: one soft dark blot to a tile, run together; a slow sheen over some of them; a face
        // under the middle of it, breathing; and the hand (three of them after dark) that keeps coming up somewhere
        // in it, fingers spread, and going down again.
        const string OilA = "OpenSeas/Tides/Spread/Oil_A", OilB = "OpenSeas/Tides/Spread/Oil_B", Sheen = "OpenSeas/Tides/Spread/Oil_Sheen",
            HandTex = "OpenSeas/Tides/Spread/Slick_Hand", FaceTex = "OpenSeas/Tides/Spread/Slick_Face";

        static int CellHash(Vector3 p) { unchecked { return (Mathf.FloorToInt(p.x) * 73856093) ^ (Mathf.FloorToInt(p.z) * 19349663); } }

        public override void DrawSpread(SpreadDraw d)
        {
            int n = d.spots.Count;
            if (n == 0) return;
            float y = (d.held ? AltitudeLayer.LayingPawn : AltitudeLayer.Filth).AltitudeFor() + 0.012f;
            float t = d.time;
            for (int i = 0; i < n; i++)
            {
                Vector3 p = d.spots[i];
                int h = CellHash(p) & 0x7fffffff;
                float a = d.presence[i];
                float breathe = 1f + 0.05f * Mathf.Sin(t * 0.8f + (h % 31));
                Vector3 q = p + new Vector3(0.12f * Mathf.Sin(t * 0.31f + (h % 17)), 0f, 0.12f * Mathf.Cos(t * 0.27f + (h % 23)));
                TideDraw.Quad((h & 1) == 0 ? OilA : OilB, a * 0.95f, q, (h % 360) + t * ((h & 2) == 0 ? 2.5f : -2f), 2.25f * breathe, 2.25f * breathe, y + 0.0001f * (i % 7));
                if (h % 3 == 0) TideDraw.Quad(Sheen, a * 0.55f, p, (h % 180) - t * 5f, 2.5f, 2.5f, y + 0.0012f);
            }
            // the face under the middle of it: it breathes (faster while one of its reflections is out hunting)
            bool hunting = !d.held && Body.Spawned && Now < nextBreath;
            float face = 0.3f + 0.18f * Mathf.Sin(t * (hunting ? 2.6f : 1.1f));
            TideDraw.Quad(FaceTex, face, d.centre, 0f, 1.5f, 1.5f, y + 0.002f);
            // the hands
            int hands = d.held ? 1 : (Body.Spawned && Night(Map) && !comp.Quiet ? 3 : 1);
            for (int k = 0; k < hands; k++)
            {
                float period = 6.5f + k * 1.7f, tt = t + k * 2.9f + (Body.thingIDNumber % 11);
                int turn = Mathf.FloorToInt(tt / period);
                float f = tt / period - turn;
                int pick; unchecked { pick = (int)(((uint)(turn * 2654435761u) + (uint)(k * 40503)) % (uint)n); }
                if (d.presence[pick] < 0.9f) continue;
                // up in the first quarter, held, down in the last
                float up = Mathf.Clamp01(f / 0.22f) * Mathf.Clamp01((1f - f) / 0.25f);
                up = up * up * (3f - 2f * up);
                if (up <= 0.03f) continue;
                Vector3 at = d.spots[pick];
                float ang = ((turn * 53 + k * 101) % 70) - 35f + 6f * Mathf.Sin(tt * 2.3f);
                TideLife.Rings(at + new Vector3(0f, 0f, -0.2f), 1.5f, tt * 1.3f, 0.5f * up);
                TideDraw.Quad(HandTex, up, at + new Vector3(0f, 0f, 0.28f * up - 0.1f), ang, 1.3f * (0.75f + 0.25f * up), 1.3f * (0.55f + 0.45f * up), y + 0.004f + 0.0002f * k);
            }
        }

        public override string MindContext(Pawn about)
        {
            if (about == null || !Body.Spawned || about.Map != Map) return null;
            foreach (Pawn r in Reflections())
            {
                SlickReflection rb = r.TryGetComp<TideEntity>().Behaviour as SlickReflection;
                if (rb != null && rb.original == about) return "A dark wet copy of you has climbed out of the oil by the water and is hunting you. It is faster in the light.";
            }
            return "An oily patch with a hand in it drifts by the shore at night (the Slick). Standing in lamplight near the water at night is dangerous.";
        }

        public override void ExposeData()
        {
            if (Scribe.mode == LoadSaveMode.Saving && lure != null && (lure.Destroyed || lure.Dead)) lure = null;
            Scribe_References.Look(ref lure, "lure");
            Scribe_Values.Look(ref nextRaise, "nextRaise");
            Scribe_Values.Look(ref nextBreath, "nextBreath");
            Scribe_Values.Look(ref nextSubmerge, "nextSubmerge");
            Scribe_Values.Look(ref raised, "raised");
            Scribe_Values.Look(ref lettered, "lettered");
            Scribe_Values.Look(ref nextCling, "nextCling");
            Scribe_Values.Look(ref sunkUntil, "sunkUntil");
            Scribe_Values.Look(ref clingTold, "clingTold");
        }
    }

    // A reflection raised by the Slick: its own pawn (race OS_Tide_SlickReflection, same group as the Slick), hostile,
    // hunting one colonist only. Drawn as that colonist's likeness, darkened, over a puddle of the oil.
    public class SlickReflection : TideBehaviour
    {
        public Pawn original;
        Pawn source;
        bool bound, sourceless, dissolving;
        int nextDrag;
        IntVec3 lastPos = IntVec3.Invalid;

        Material mat;
        Texture lastTex;
        static bool portraitBroken;
        static HediffDef litDef, oilDef;

        public void Bind(Pawn victim, Pawn slick)
        {
            original = victim;
            source = slick;
            bound = true;
            sourceless = slick == null;
            if (victim != null) Body.Name = new NameSingle("reflection of " + victim.LabelShort);
            TideKit.MakeHostile(Body);
        }

        public override string ArrivalLetterText() { return null; }

        bool OriginalHere { get { return original != null && !original.Dead && original.MapHeld == Map; } }

        // Dissolve on the next tick, outside of whatever called us (damage, another pawn's tick).
        public void Dissolve(string message)
        {
            if (dissolving) return;
            dissolving = true;
            if (message != null && Body.Spawned) Messages.Message(message, new LookTargets(Body.Position, Map), MessageTypeDefOf.NeutralEvent, false);
        }

        public override void Tick()
        {
            if (!Body.Spawned || Body.Dead) return;
            if (dissolving || Body.Downed) { dissolving = true; Body.Kill(null, null); }
        }

        public override void TickInterval()
        {
            if (!Body.Spawned || Body.Dead || dissolving) return;
            Map map = Map;
            lastPos = Body.Position;
            if (!bound)
            {
                // Summoned without a Slick (dev menu): it takes the nearest colonist.
                Pawn near = TideKit.Nearest(TideKit.Colonists(map), Body.Position);
                if (near == null) { Dissolve(null); return; }
                Bind(near, null);
                sourceless = true;
            }
            if (!OriginalHere) { Dissolve(original != null && original.Dead ? "With nobody left to follow, the reflection runs back into the oil." : null); return; }
            if (!sourceless && (source == null || source.Dead || !source.Spawned || source.Map != map)) { Dissolve("With the Slick gone, the reflection loses its shape."); return; }
            if (!sourceless)
            {
                TideEntity sc = source.TryGetComp<TideEntity>();
                if (sc != null && sc.Quiet) { Dissolve(null); return; }
            }
            if (!Slick.Night(map)) { Dissolve(null); return; }

            IntVec3 op = original.PositionHeld;
            // Far inland and in darkness, the original casts no reflection to follow.
            if (Slick.Glow(map, op) <= Slick.LitGlow && !TideKit.NearestWater(map, op, 18).IsValid)
            {
                Dissolve(original.LabelShortCap + " is far from the water and in the dark. The reflection has nothing to stand on, and runs out of its shape.");
                return;
            }

            // Faster in the light, slower in the dark.
            if (litDef == null) litDef = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_Slick_Lit");
            if (litDef != null)
            {
                Hediff h = Body.health.hediffSet.GetFirstHediffOfDef(litDef);
                if (h == null) h = Body.health.AddHediff(litDef);
                if (h != null) h.Severity = Slick.Glow(map, Body.Position) > Slick.LitGlow ? 1f : 0.2f;
            }

            // The original watching itself hunt itself.
            if (original.Spawned && TideKit.CanSee(original) && original.Position.InHorDistOf(Body.Position, 15f) && GenSight.LineOfSight(original.Position, Body.Position, map))
                TideKit.Sanity(original, -0.004f);

            // Brought down: dragged to the water, and the reflection lies down in it with them.
            if (original.Spawned && original.Downed && original.Position.AdjacentTo8WayOrInside(Body.Position) && Now >= nextDrag)
            {
                nextDrag = Now + 90;
                if (TideKit.IsWater(original.Position, map)) { PourIn(); return; }
                IntVec3 w = TideKit.NearestWater(map, original.Position, 30);
                if (w.IsValid)
                {
                    TideKit.Drag(original, w, 1, 100);
                    if (TideKit.IsWater(original.Position, map)) PourIn();
                }
            }
        }

        void PourIn()
        {
            Pawn o = original;
            Map map = Map;
            if (oilDef == null) oilDef = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_Slick_Oil");
            if (oilDef != null) HealthUtility.AdjustSeverity(o, oilDef, 1f);
            HediffDef drown = DefDatabase<HediffDef>.GetNamedSilentFail("AC_Drowning");
            if (drown != null) HealthUtility.AdjustSeverity(o, drown, 0.3f);
            TideKit.Sanity(o, -0.2f);
            TideKit.Thought(o, "OS_Tide_Slick_MyReflection");
            if (o.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(o.DrawPos, map, 2.5f, 3f);
            Find.LetterStack.ReceiveLetter("Poured in: " + o.LabelShort,
                o.LabelShortCap + "'s reflection dragged " + o.LabelShort + " to the water and lay down in it, face to face, until there was only one of them.\n\n" + o.LabelShortCap + " is coughing up oil.",
                LetterDefOf.NegativeEvent, new LookTargets(o));
            Dissolve(null);
        }

        public override Job TryGiveJob()
        {
            if (Body.Downed || dissolving) return TideKit.Wait(30);
            if (!bound || !OriginalHere) return TideKit.Wait(60);
            IntVec3 at = original.PositionHeld;
            // Shut in where it cannot follow: it waits outside, as close as it can stand.
            if (!Body.CanReach(at, PathEndMode.Touch, Danger.Deadly)) return TideKit.Wait(120);
            // (a Goto to a cell it cannot stand on - a casket, a vehicle - would fail and be re-given every tick)
            if (!original.Spawned)
            {
                if (at == Body.Position || !Body.CanReach(at, PathEndMode.OnCell, Danger.Deadly)) return TideKit.Wait(60);
                return TideKit.Goto(at, LocomotionUrgency.Jog, 300);       // carried: it follows
            }
            if (original.Downed)
            {
                if (original.Position.AdjacentTo8WayOrInside(Body.Position)) return TideKit.Wait(60);
                if (!Body.CanReach(original.Position, PathEndMode.OnCell, Danger.Deadly)) return TideKit.Wait(60);
                return TideKit.Goto(original.Position, LocomotionUrgency.Sprint, 300);
            }
            Job j = TideKit.Attack(original, 300);
            j.killIncappedTarget = false;
            j.locomotionUrgency = LocomotionUrgency.Sprint;
            return j;
        }

        // Hit by anyone: it does not answer (its wounded gasp is its original's breath: soundWounded). The original
        // hearing their own gasp from the thing loses a little more.
        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            if (Body.Dead || original == null || !original.Spawned || original.Map != Map) return;
            if (TideKit.CanHear(original) && original.Position.InHorDistOf(Body.Position, 20f)) TideKit.Sanity(original, -0.005f);
        }

        public override void OnDowned() { dissolving = true; }

        public override void OnKilled(Map map, DamageInfo? dinfo)
        {
            IntVec3 at = lastPos;
            if (map == null || !at.IsValid || !at.InBounds(map)) return;
            ThingDef filth = DefDatabase<ThingDef>.GetNamedSilentFail("Filth_Slime");
            if (filth != null) FilthMaker.TryMakeFilth(at, map, filth, 2, FilthSourceFlags.None, true);
            if (at.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(at.ToVector3Shifted(), map, 2f, 2f);
            if (dinfo.HasValue && dinfo.Value.Instigator is Pawn && original != null && !original.Dead)
                Messages.Message("The reflection of " + original.LabelShort + " comes apart into oil.", new LookTargets(at, map), MessageTypeDefOf.PositiveEvent, false);
        }

        public override string InspectExtra()
        {
            if (original == null) return null;
            string s = "It has " + original.LabelShort + "'s shape. It is hunting " + original.LabelShort + " and no one else.";
            if (Body.Spawned) s += Slick.Glow(Map, Body.Position) > Slick.LitGlow ? " In the light: fast." : " In the dark: slow.";
            return s;
        }

        // The likeness: the original's portrait, darkened to a wet silhouette, drawn over the oil.
        public override void DrawExtra()
        {
            if (portraitBroken || original == null || original.Dead || !Body.Spawned) return;
            try
            {
                RenderTexture rt = PortraitsCache.Get(original, new Vector2(128f, 128f), Body.Rotation, Vector3.zero, 1f, true, false, true, true, null, null, false, new PawnHealthState?(PawnHealthState.Mobile));
                if (rt == null) return;
                if (mat == null) mat = new Material(ShaderDatabase.TransparentPostLight);
                if (lastTex != rt) { mat.mainTexture = rt; lastTex = rt; }
                float a = 0.82f + 0.1f * Mathf.Sin(Time.realtimeSinceStartup * 2.7f + Body.thingIDNumber % 17);
                mat.color = new Color(0.05f, 0.06f, 0.085f, a);
                Vector3 pos = Body.DrawPos;
                pos.y = AltitudeLayer.Pawn.AltitudeFor() + 0.06f;
                pos.z += 0.25f;
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(pos, Quaternion.identity, new Vector3(1.75f, 1f, 1.75f)), mat, 0);
            }
            catch (Exception e)
            {
                portraitBroken = true;
                Log.Warning("[Open Seas] the Slick's reflections cannot draw a likeness here (" + e.Message + "); they will look like oil.");
            }
        }

        public override void ExposeData()
        {
            if (Scribe.mode == LoadSaveMode.Saving)
            {
                if (original != null && original.Destroyed) original = null;
                if (source != null && source.Destroyed) source = null;
            }
            Scribe_References.Look(ref original, "original");
            Scribe_References.Look(ref source, "source");
            Scribe_Values.Look(ref bound, "bound");
            Scribe_Values.Look(ref sourceless, "sourceless");
            Scribe_Values.Look(ref dissolving, "dissolving");
            Scribe_Values.Look(ref nextDrag, "nextDrag");
            Scribe_Values.Look(ref lastPos, "lastPos", IntVec3.Invalid);
        }
    }
}
