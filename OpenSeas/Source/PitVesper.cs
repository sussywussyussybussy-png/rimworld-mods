// THE VESPER (Design/PitLeviathans.md, the nineteenth leviathan; the twilight shelf's, 14 Dec). A vampire squid the size
// of a barn: a cloak of black-red webbing between eight arms lined with soft spines, two fins like ears on its mantle,
// and the largest eyes for its body of anything in the sea, blue, the size of plates. It has no ink. It makes light
// instead, glowing mucus it throws in clouds, and it can put out every light on itself at once and be gone. It comes up
// the shelf from the abyss at dusk, and only at dusk.
//
//  WHY IT COMES: the hour. It stirs only in the vesper hours (DuskFrom to DuskTo) while divers are on the layer (Drift
//    every check then), and faster when what it lives on is taken: the larvaceans' sunk houses and the lanternfish's
//    shed scales, the falling snow and its light (+TakeBuild); and the squids' spawning beds on the lower shelves, its
//    own kind's young (+YoungBuild). At OmenBuild (two less once it has been driven off), and only at dusk, the omen:
//    the blue light from above goes out, every lanternfish on the shelf goes dark at once, and far down the slope over
//    the abyss two blue eyes the size of plates open.
//  THE DARK (how it moves): when the nearest diver is more than DarkFar off, or one move in four, it puts out every
//    light on itself and is gone, and its eyes open again on the far side of them (its arrival marked, DarkWarn, a disc
//    of ArriveR: blunt 8-12, a stun of 40). Where it was it leaves a cloud of its glowing mucus hanging (CloudR, struck
//    CloudPulses times, CloudGap apart: whoever walks into it is blinded, a stun of 30). Do not follow it in.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE CLOAK: a diver within CloakReach: it turns itself inside out, the spined webbing outward, and the spines go
//      out in two rings (to CloakR1, then CloakR1 to CloakR2, CloakSecond later): cut 10-16, a stun of 30. Get clear of
//      it, and fast: the second ring is wider.
//    - THE FILAMENTS: a diver within FilamentReach: the two long filaments it keeps coiled in pockets go out either
//      side of them (FilamentOpen degrees off), and close in on them in FilamentSets steps, FilamentStep apart, the last
//      straight at them (lanes of FilamentLen, half-width FilamentHalf): blunt 6-10, a stun of 25. Step sideways out
//      past where the first pair fell, or back out of their reach.
//    - THE GLOW: a diver further off: it throws glowing clouds at them, GlowClouds (more enraged), one after another
//      on where they stand and round it (GlowR, GlowStep apart): blunt 3-5, a stun of 60, the blinding. Keep moving.
//  SIGNATURE (the framework's): THE STARFIELD: it lights its whole body, and the water round its target fills with
//    points of light laid out like a chessboard (SigSpacing apart out to SigRadius): the white squares flash, then the
//    black, and at its last stand the white again. Stand on a square that has just flashed.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): vesper sashimi (its mantle sliced thin, black-red, flecked with the blue of its
//    lights) gives its eater eyes like its own for a day (sight +0.2); braised cloak (its webbing slow-braised soft in
//    red wine with sea salt) gives them its slow blood, the slowest of any squid's, for a day (hunger rate x0.6).
//  SLAIN: the lens of one of its eyes (OS_PitVesperLens, a sphere of clear blue as big as a melon, on a black stand,
//    that throws a cold blue light), and what had settled in its cloak: sea pearls 1-3, silver 30-60, gold 2-5.
//
// ErrorOnce 81241437 (taken, in PitSalvage), 81241438 (the dark); 81241439 its dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Vesper : PitLeviathan
    {
        public override string Key { get { return "Vesper"; } }
        public override string Biome { get { return "Twilight"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Vesper"; } }
        public override string BroodCall { get { return "flashes its lights once, all of them, and the shelf's own hunters come up out of the dark to it"; } }

        public const string FishDef = "Fish_Pit_Vesper", LensDef = "OS_PitVesperLens";
        public const int DuskFrom = 17, DuskTo = 21;
        public const float OmenBuild = 6f, Drift = 0.016f, TakeBuild = 1f, YoungBuild = 2f;
        public const float Reach = 34f, DarkFar = 12f, ArriveR = 2.4f, CloudR = 2.2f;
        public const float CloakReach = 4f, CloakR1 = 3.2f, CloakR2 = 5.8f;
        public const float FilamentReach = 13f, FilamentLen = 14f, FilamentHalf = 0.9f, FilamentOpen = 36f;
        public const float GlowR = 1.8f, GlowSpread = 3f;
        public const int MoveGap = 520, MoveGapEnraged = 340, DarkWarn = 120, CloudPulses = 4, CloudGap = 60;
        public const int CloakWarn = 100, CloakSecond = 30, FilamentWarn = 110, FilamentSets = 4, FilamentStep = 22;
        public const int GlowClouds = 4, GlowCloudsEnraged = 6, GlowWarn = 100, GlowStep = 34;
        public const float SigSpacing = 3f, SigRadius = 10f, SigR = 1.25f;
        public const int SigWarn = 180, SigStep = 60;
        const int MoveDark = 1;
        static readonly Color Cloak = new Color(0.45f, 0.12f, 0.16f), Blue = new Color(0.45f, 0.7f, 1f), Spine = new Color(0.9f, 0.85f, 0.8f);

        static bool OnShelf(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Twilight";
        }

        public static bool Dusk(Map map)
        {
            int h = GenLocalDate.HourOfDay(map);
            return h >= DuskFrom && h < DuskTo;
        }

        // From CompPitSalvage: something it lives on was taken from the shelf.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!OnShelf(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);      // the features' defNames carry the prefix: match on the short name
            float add = defName.StartsWith("SquidEggMops", StringComparison.Ordinal) ? YoungBuild
                : (defName.StartsWith("SunkHouses", StringComparison.Ordinal) || defName.StartsWith("LanternScales", StringComparison.Ordinal)) ? TakeBuild : 0f;
            if (add <= 0f) return;
            PitLeviathanRecord r = PitLeviathans.Rec("Vesper");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, "*a blue light far down the slope*", Blue, 3f);
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            bool dusk = Dusk(map);
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (dusk && map.mapPawns.FreeColonistsSpawned.Count > 0) r.build += Drift;
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark || !dusk) return;            // it comes up only in the vesper hours
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the lights go out*", Blue, 2.5f);
                Messages.Message("The little blue light from above has gone out over the twilight shelf, and every lanternfish on it has gone dark at once, and far down the slope, over the abyss, two blue eyes the size of plates have opened." + (r.drivenOff > 0 ? " It has been driven off before. It has not forgotten." : " They are coming up."),
                    ours.Count > 0 ? new LookTargets(ours[0]) : LookTargets.Invalid, MessageTypeDefOf.ThreatSmall, false);
                return;
            }
            if (r.state == PitLeviathanRecord.Omen)
            {
                if (now - r.omenTick < OmenTicks) return;
                Pawn p = Spawn(map, r);
                if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
                r.build = 0f; r.bareUntil = -1;
                Provoke(r);
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Vesper comes again" : "The Vesper",
                    (r.scarred
                        ? "It is dusk on the twilight shelf, and the Vesper your divers hurt has come up out of the abyss again, the torn webbing of its cloak healed pale between the arms.\n\n"
                        : "It is dusk on the twilight shelf, and something has come up the slope out of the abyss: a vampire squid the size of a barn, a cloak of black-red webbing between eight arms lined with soft spines, two fins like ears, and eyes as big as plates, blue, that see everything down here.\n\n")
                    + "It has no ink. It puts out every light on itself and is gone, and its eyes open again on the far side of you: watch for where they will open, and do not walk into the glowing cloud it leaves where it was.\n\n"
                    + "Close in, it turns itself inside out and its spines go out in two rings, the second wider: get clear fast. Further off, its two long filaments go out either side of you and close in: step out past where the first pair fell. Far off, it throws glowing clouds that blind: keep moving.\n\n"
                    + "It has not come up to be driven off. It fights to the end.",
                    LetterDefOf.ThreatBig, new LookTargets(p));
            }
        }

        static void Provoke(PitLeviathanRecord r)
        {
            if (r.provoked || r.pawn == null) return;
            r.provoked = true;
            Pawn p = r.pawn;
            if (p.mindState != null && p.mindState.mentalStateHandler != null)
                p.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, transitionSilently: true);
        }

        // THE STARFIELD: a chessboard of lights round its target, the white squares and then the black
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            int waves = phase >= 3 ? 3 : 2;
            int n = Mathf.CeilToInt(SigRadius / SigSpacing);
            for (int i = -n; i <= n; i++)
                for (int j = -n; j <= n; j++)
                {
                    Vector3 at = c + new Vector3(i * SigSpacing, 0f, j * SigSpacing);
                    if ((at - c).magnitude > SigRadius) continue;
                    IntVec3 cell = at.ToIntVec3();
                    if (!cell.InBounds(map)) continue;
                    int colour = ((i + j) % 2 + 2) % 2;
                    for (int w = 0; w < waves; w++)
                        if (w % 2 == colour) m.Blow(PitLeviathanMark.Disc, p, at, at, SigR, 0f, SigWarn + w * SigStep, DamageDefOf.Burn, 6, 10, 25, 0f, Blue, null);
                }
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*every light on it at once*", Blue, 3.5f);
        }

        public override void Present(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            r.lastHp = Hp(p);
            if (r.state == PitLeviathanRecord.Fleeing || r.state == PitLeviathanRecord.Leaving)
            {
                if (p.Position.InHorDistOf(r.moveA.ToIntVec3(), 3f) || now > r.moveEnd)
                {
                    p.Destroy();
                    r.pawn = null; r.lastLeft = now;
                    r.state = PitLeviathanRecord.Asleep; r.build = 0f;
                    Messages.Message("The Vesper has put out its lights and gone back down the slope into the abyss, and after a while the lanternfish on the shelf come on again, one and then another. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveDark)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Arrive(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Vesper's dark: " + e, 81241438); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > DarkFar || (dist > CloakReach && Rand.Chance(0.25f))) StartDark(map, r, target);
            else if (dist <= CloakReach) StartCloak(map, r);
            else if (dist <= FilamentReach) StartFilaments(map, r, target);
            else StartGlow(map, r, target);
            r.nextMove = Mathf.Max(r.nextMove, now + (Enraged(r) ? MoveGapEnraged : MoveGap) + Rand.Range(0, 120));
        }

        int Warn(PitLeviathanRecord r, int ticks) { return Enraged(r) ? ticks * 3 / 5 : ticks; }

        static void Hold(Pawn p, int warn)
        {
            if (p.jobs != null) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
        }

        static void Face(Pawn p, Vector3 to)
        {
            Vector3 dir = to - p.DrawPos; dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f) p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
        }

        // a standable spot on the far side of the diver from where it is now
        static IntVec3 FarSideOf(Map map, Pawn p, Pawn target)
        {
            Vector3 on = target.DrawPos - p.DrawPos; on.y = 0f;
            if (on.sqrMagnitude < 0.01f) on = Vector3.forward;
            on.Normalize();
            for (int k = 0; k < 12; k++)
            {
                float a = on.AngleFlat() + Rand.Range(-50f, 50f);
                IntVec3 c = (target.DrawPos + Vector3Utility.FromAngleFlat(a) * Rand.Range(3f, 5.5f)).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) return c;
            }
            return IntVec3.Invalid;
        }

        // the dark: gone, a glowing cloud left hanging where it was, and its eyes open on the far side of them
        void StartDark(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            IntVec3 to = FarSideOf(map, p, target);
            if (!to.IsValid || !to.Standable(map)) { StartGlow(map, r, target); return; }
            int warn = Warn(r, DarkWarn);
            Vector3 at = to.ToVector3Shifted(); at.y = 0f;
            Vector3 was = p.DrawPos; was.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Disc, p, at, at, ArriveR, 0f, warn, DamageDefOf.Blunt, 8, 12, 40, 0f, Blue, null);
            for (int k = 0; k < CloudPulses; k++)
                m.Blow(PitLeviathanMark.Disc, p, was, was, CloudR, 0f, warn + 20 + k * CloudGap, DamageDefOf.Blunt, 2, 4, 30, 0f, Blue, null);
            r.move = MoveDark; r.moveA = at; r.moveFire = Find.TickManager.TicksGame + warn;
            Face(p, at);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*every light on it goes out*", Blue, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn;
        }

        static void Arrive(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            for (int k = 0; k < 6; k++) FleckMaker.ThrowLightningGlow(p.DrawPos + Vector3Utility.FromAngleFlat(k * 60f) * 1.5f, map, 0.8f);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*two blue eyes open*", Blue, 3f);
        }

        void StartCloak(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, CloakWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Disc, p, me, me, CloakR1, 0f, warn, DamageDefOf.Cut, 10, 16, 30, 0f, Spine, null);
            m.Blow(PitLeviathanMark.Ring, p, me, me, CloakR2, CloakR1, warn + CloakSecond, DamageDefOf.Cut, 10, 16, 30, 0f, Spine, null);
            Hold(p, warn + CloakSecond);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it turns inside out*", Cloak, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + CloakSecond;
        }

        void StartFilaments(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, FilamentWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float a0 = dir.sqrMagnitude < 0.01f ? 0f : dir.AngleFlat();
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int t = 0; t < FilamentSets; t++)
            {
                float off = FilamentOpen * (1f - t / (float)(FilamentSets - 1));
                for (int s = -1; s <= 1; s += 2)
                {
                    if (off < 0.5f && s > 0) continue;               // the last pair is one lane, straight at them
                    Vector3 end = me + Vector3Utility.FromAngleFlat(a0 + s * off) * FilamentLen;
                    m.Blow(PitLeviathanMark.Lane, p, me, end, FilamentHalf, 0f, warn + t * FilamentStep, DamageDefOf.Blunt, 6, 10, 25, 0f, Blue, null);
                }
            }
            Face(p, target.DrawPos);
            Hold(p, warn + FilamentSets * FilamentStep);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its filaments uncoil*", Blue, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + FilamentSets * FilamentStep;
        }

        void StartGlow(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, GlowWarn);
            int n = Enraged(r) ? GlowCloudsEnraged : GlowClouds;
            Vector3 at0 = target.DrawPos; at0.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int k = 0; k < n; k++)
            {
                Vector3 at = k == 0 ? at0 : at0 + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(1f, GlowSpread);
                m.Blow(PitLeviathanMark.Disc, p, at, at, GlowR, 0f, warn + k * GlowStep, DamageDefOf.Blunt, 3, 5, 60, 0f, Blue, null);
            }
            Face(p, target.DrawPos);
            Hold(p, warn + n * GlowStep);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it throws its light*", Blue, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + n * GlowStep;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing lens = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(LensDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                lens = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (lens == null || !GenPlace.TryPlaceThing(lens, at, map, ThingPlaceMode.Near)) lens = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "OS_SeaPearl", Rand.RangeInclusive(1, 3));
                Drop(map, at, "Silver", Rand.RangeInclusive(30, 60));
                Drop(map, at, "Gold", Rand.RangeInclusive(2, 5));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the lanternfish come on*", Blue, 3f);
            Find.LetterStack.ReceiveLetter("The Vesper is dead",
                "It lies on the slate of the twilight shelf with its cloak spread out round it like a fallen umbrella, black-red, and the last of its lights going out along its arms one by one. Its eyes are still open, and still blue. Down the slope the lanternfish are coming on again.\n\n"
                + "In the webbing of its cloak was what had settled there: pearls, and silver, and a little gold."
                + (lens != null ? " And from one of its eyes, a lens: a sphere of clear blue as big as a melon, that still gives off a cold light." : "")
                + "\n\nIts mantle is eaten raw, sliced thin; its cloak is braised slow in red wine until it is soft.",
                LetterDefOf.PositiveEvent, lens != null ? new LookTargets(lens) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
        }

        static void Drop(Map map, IntVec3 at, string def, int n)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            while (d != null && n > 0)
            {
                Thing t = ThingMaker.MakeThing(d);
                t.stackCount = Mathf.Min(n, d.stackLimit);
                n -= t.stackCount;
                GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
            }
        }
    }
}
