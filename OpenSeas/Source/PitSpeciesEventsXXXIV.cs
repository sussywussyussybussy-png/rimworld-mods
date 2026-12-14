// SPECIES EVENTS, XXXIV (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first thirty-three sets (PitSpeciesEvents.cs, II to XXXIII): rare, seen at most once a dive, and
// only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These
// four are for creatures of the drowned weather station and the twilight shelf that had nothing of their own yet.
//
//  - THE WIND'S WAY (the windsock betta, the weather station): three bettas or more on the layer and one within six
//    cells of a diver, one check in six: every betta in sight is pointing the same way, very exactly, and the diver
//    follows the line of them down the current to where it drops what it carries: silver 15-40 and, one time in three,
//    a component. A message.
//  - THE CHART (the isobar orb-weaver, the weather station): an orb-weaver within four cells of a diver, one check in
//    six: the diver stops and reads its web as the chart it is, the lows drawn tight and the fronts coming in, and
//    understands something of weather they did not before (intellectual 600; OS_PitThought_WebChart, +2, a day). A
//    message.
//  - DIVERS HAVE (the lamp-jaw, the twilight shelf): a lamp-jaw within three cells of a diver, one check in eight: the
//    diver comes to with their face a hand from its teeth, with no memory of walking toward the little yellow light,
//    and gets out with a bite (5 to 9) and a fright (OS_PitThought_LampJawLure, -3, a day). A message.
//  - COLD IN THE HAND (the frost hake, the twilight shelf): a frost hake within two cells of a diver, one check in six:
//    the shoal goes through the diver's hands and leaves them so cold the fingers will not close for a while
//    (hypothermia, a little: 0.08). A message.
//
// ErrorOnce 81241384 (81241385 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXXIV
    {
        public const string Betta = "Fish_Pit_WindsockJelly", Weaver = "Fish_Pit_IsobarEel", LampJaw = "Fish_Pit_LampJaw", Hake = "Fish_Pit_FrostHake";
        public const string ChartThought = "OS_PitThought_WebChart", LureThought = "OS_PitThought_LampJawLure";
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1900; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn betta = null, weaver = null, jaw = null, hake = null;
            int bettas = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Betta) { bettas++; if (betta == null || Nearest(divers, f) < Nearest(divers, betta)) betta = f; }
                else if (d == Weaver) { if (weaver == null || Nearest(divers, f) < Nearest(divers, weaver)) weaver = f; }
                else if (d == LampJaw) { if (jaw == null || Nearest(divers, f) < Nearest(divers, jaw)) jaw = f; }
                else if (d == Hake) { if (hake == null || Nearest(divers, f) < Nearest(divers, hake)) hake = f; }
            }
            try
            {
                if (betta != null && bettas >= 3) WindsWay(map, betta, divers);
                if (weaver != null) Chart(map, weaver, divers);
                if (jaw != null) DiversHave(map, jaw, divers);
                if (hake != null) ColdHands(map, hake, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXXIV): " + e, 81241384); }
        }
        static bool Wild(FishPawn f) { return f != null && !f.Dead && f.Spawned && f.Fish != null && f.Faction == null; }

        static bool Able(Pawn p) { return p != null && p.Spawned && !p.Dead && !p.Downed && p.RaceProps.Humanlike; }

        static float Nearest(List<Pawn> divers, Thing t)
        {
            float best = 9999f;
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i])) best = Mathf.Min(best, (divers[i].Position - t.Position).LengthHorizontal);
            return best;
        }

        static Pawn Near(List<Pawn> divers, IntVec3 c, float r)
        {
            Pawn best = null; float bd = r + 1f;
            for (int i = 0; i < divers.Count; i++)
            {
                if (!Able(divers[i])) continue;
                float dd = (divers[i].Position - c).LengthHorizontal;
                if (dd <= r && dd < bd) { best = divers[i]; bd = dd; }
            }
            return best;
        }

        static void Remember(Pawn p, string def)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        static void Drop(Map map, ThingDef def, int count, IntVec3 at)
        {
            if (def == null || count <= 0) return;
            Thing t = ThingMaker.MakeThing(def);
            t.stackCount = count;
            GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
        }


        // ---- the wind's way
        static void WindsWay(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("windsway")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("windsway");
            IntVec3 at = who.Position;
            Vector3 dir = (f.DrawPos - who.DrawPos); dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = new Vector3(1f, 0f, 0f);
            dir.Normalize();
            for (int k = 8; k >= 2; k--)
            {
                IntVec3 c = (who.DrawPos + dir * k).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map) && who.CanReach(c, Verse.AI.PathEndMode.OnCell, Danger.Some)) { at = c; break; }
            }
            Drop(map, ThingDefOf.Silver, Rand.RangeInclusive(15, 40), at);
            if (Rand.Chance(1f / 3f)) Drop(map, ThingDefOf.ComponentIndustrial, 1, at);
            MoteMaker.ThrowText(f.DrawPos, map, "*all one way*", new Color(1f, 0.7f, 0.35f), 3.5f);
            Messages.Message("Every windsock betta in sight was pointing the same way, very exactly, fins streaming, and " + who.LabelShort + " followed the line of them down the current to where it lets go of what it carries. There was silver in the drift.",
                new LookTargets(new TargetInfo(at, map)), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the chart
        static void Chart(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("chart")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("chart");
            if (who.skills != null) who.skills.Learn(SkillDefOf.Intellectual, 600f);
            Remember(who, ChartThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*a low coming in*", new Color(0.8f, 0.85f, 0.9f), 3.5f);
            Messages.Message(who.LabelShort + " stopped at an isobar orb-weaver's web and read it the way it was spun, as a weather chart: the lines drawn tight round a low, the front coming in behind it. They understand something about weather they did not before.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- divers have
        static void DiversHave(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("lampjaw")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("lampjaw");
            who.TakeDamage(new DamageInfo(DamageDefOf.Bite, Rand.Range(5f, 9f), 0f, -1f, f));
            Remember(who, LureThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*the little light*", new Color(1f, 0.9f, 0.4f), 3.5f);
            Messages.Message(who.LabelShort + " came to with their face a hand from a lamp-jaw's needle teeth and no memory at all of walking toward the little yellow light hung before it. They got out, but not before it had a bite of them.",
                new LookTargets(who), MessageTypeDefOf.NegativeEvent, false);
        }

        // ---- cold in the hand
        static void ColdHands(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("hake")) return;
            Pawn who = Near(divers, f.Position, 2f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("hake");
            if (who.health != null) HealthUtility.AdjustSeverity(who, HediffDefOf.Hypothermia, 0.08f);
            MoteMaker.ThrowText(who.DrawPos, map, "*so cold*", new Color(0.7f, 0.85f, 1f), 3.5f);
            Messages.Message("A shoal of frost hake went through " + who.LabelShort + "'s hands, slim and quick and pale blue, and left them so cold the fingers will not close for a while.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
