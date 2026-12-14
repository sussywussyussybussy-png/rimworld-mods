// SPECIES EVENTS, LXVII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LXVI): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for
// eight night creatures of the drowned town with no event of their own, all in the small hours (2 to 6), the dead part
// of the night after LXVI's late one, when the places they keep are at their emptiest. (Night life replaces day life
// in the cesspit, so only creatures of a night roster can be here at this hour.)
//
//  - HANDOVER (the night sister, the cottage hospital): one within six cells of a diver, one check in six: going off
//    duty at the hour she always does, she takes the diver round the ward with her first, bed by bed, as the night
//    sister handed over to the day one (Medicine, HandoverXp).
//  - FIRST BATCH (the yeast piglet, the drowned bakery): one within six cells of a diver, one check in six: it breathes
//    on a tray of dough that has waited since the town went down, and the loaves rise, and are still warm (simple
//    meals, LoafMin to LoafMax).
//  - WRONG ROOM (the sleepwalker sifaka, the grand hotel): one within six cells of a diver, one check in six: it bounds
//    sideways into the diver with its arms out, fast asleep, and lies down against them, and they carry it back to its
//    own room and tuck it in (OS_PitThought_Sleepwalker, +3, a day).
//  - QUENCHED (the quench desman, the drowned smithy): one within six cells of a diver with a burn, one check in six:
//    its cold wet fur pressed to each burn, the heat goes out of it in a hiss of bubbles (each burn heals by Quench).
//  - THE OLD KNOT (the knot raven, the drowned ropewalk): one within six cells of a diver, one check in six: it ties, very
//    slowly, while they watch, a knot nobody living has seen, and unties it, and ties it again (Artistic, KnotXp).
//  - REDEEMED (the midshipman, the drowned pawnshop): one within six cells of a diver, one check in six: its row of
//    lights shines down on a pawn ticket under the counter's edge, long expired, and the drawer it names is still
//    full (gold, GoldMin to GoldMax).
//  - LAST TRAIN (the guard swordfish, the railway station): one within six cells of a diver, one check in six: it
//    punches their ticket with the tip of its sword and waves them along the platform, and they ride, standing, in
//    the carriage of a train that has not moved in a hundred years (recreation +TrainJoy).
//  - TRIMMED (the wick-trimmer shrimp, the lighthouse): one within six cells of a diver, one check in six: it goes over
//    their lamp, snip, snip, and for the rest of the dive it burns clean and white (OS_PitWickTrimmed: sight +0.08,
//    a day).
//
// ErrorOnce 81241692 (81241693 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLXVII
    {
        public const string Sister = "Fish_Pit_NightSisterShark", Yeast = "Fish_Pit_YeastSquid", Sleepwalker = "Fish_Pit_SleepwalkerSquid", Quench = "Fish_Pit_QuenchCuttle",
            Knot = "Fish_Pit_KnotCuttle", Midshipman = "Fish_Pit_TallowCuttle", Guard = "Fish_Pit_GuardShark", Trimmer = "Fish_Pit_WickTrimmer";
        public const string SleepwalkerThought = "OS_PitThought_Sleepwalker", TrimmedHediff = "OS_PitWickTrimmed";
        public const float HandoverXp = 300f, KnotXp = 300f, QuenchHeal = 4f, TrainJoy = 0.22f;
        public const int LoafMin = 2, LoafMax = 3, GoldMin = 3, GoldMax = 6;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 400; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < 2 || hour >= 6) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Sister, Yeast, Sleepwalker, Quench, Knot, Midshipman, Guard, Trimmer };
            FishPawn[] best = new FishPawn[kinds.Length];
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                int k = Array.IndexOf(kinds, f.Fish.defName);
                if (k < 0) continue;
                if (best[k] == null || Nearest(divers, f) < Nearest(divers, best[k])) best[k] = f;
            }
            try
            {
                if (best[0] != null) Handover(map, best[0], divers);
                if (best[1] != null) FirstBatch(map, best[1], divers);
                if (best[2] != null) WrongRoom(map, best[2], divers);
                if (best[3] != null) Quenched(map, best[3], divers);
                if (best[4] != null) OldKnot(map, best[4], divers);
                if (best[5] != null) Redeemed(map, best[5], divers);
                if (best[6] != null) LastTrain(map, best[6], divers);
                if (best[7] != null) Trimmed(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LXVII): " + e, 81241692); }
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

        static void Give(Map map, IntVec3 at, string def, int n)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            if (d == null || n <= 0) return;
            while (n > 0)
            {
                Thing t = ThingMaker.MakeThing(d);
                t.stackCount = Mathf.Min(n, d.stackLimit);
                n -= t.stackCount;
                GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
            }
        }

        static void Learn(Pawn p, SkillDef sk, float xp)
        {
            if (p.skills != null) p.skills.Learn(sk, xp, true);
        }

        static bool Once(string key, List<Pawn> divers, FishPawn f, float r, out Pawn who)
        {
            who = null;
            if (seen.Contains(key)) return false;
            who = Near(divers, f.Position, r);
            if (who == null || !Rand.Chance(1f / 6f)) return false;
            seen.Add(key);
            return true;
        }

        static void Say(Map map, FishPawn f, Pawn who, string mote, Color c, string text)
        {
            MoteMaker.ThrowText(f.DrawPos, map, mote, c, 3.5f);
            Messages.Message(text, new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static List<Hediff_Injury> Burns(Pawn p)
        {
            var hurt = new List<Hediff_Injury>();
            var burns = new List<Hediff_Injury>();
            if (p.health == null || p.health.hediffSet == null) return burns;
            p.health.hediffSet.GetHediffs<Hediff_Injury>(ref hurt);
            for (int i = 0; i < hurt.Count; i++)
                if (hurt[i].def.defName == "Burn" && !hurt[i].IsPermanent() && hurt[i].Severity > 0f) burns.Add(hurt[i]);
            return burns;
        }

        static void Handover(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("sister", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Medicine, HandoverXp);
            Say(map, f, who, "*handover*", new Color(0.85f, 0.85f, 0.95f),
                "At the hour she always goes off duty, the night sister of the drowned cottage hospital, long and russet and silent, came for " + who.LabelShort + " instead of going, and took them round the ward with her: bed by bed, slowly, stopping at each chart, as the night sister must once have handed over to the day one. Nobody was in the beds. " + who.LabelShort.CapitalizeFirst() + " came away knowing what had been wrong with every one of them, and what had been done.");
        }

        static void FirstBatch(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("yeast", divers, f, 6f, out who)) return;
            Give(map, who.Position, "MealSimple", Rand.RangeInclusive(LoafMin, LoafMax));
            Say(map, f, who, "*hff*", new Color(0.95f, 0.8f, 0.6f),
                "In the small hours a yeast piglet came snuffling along the drowned bakery's benches to a tray of dough that has sat waiting for the oven since the town went down, and breathed on it, warm and sour, nose going all the while. The loaves rose under " + who.LabelShort + "'s eyes, and browned, somehow, and were warm in their hands. They took what they could carry.");
        }

        static void WrongRoom(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("sleepwalker", divers, f, 6f, out who)) return;
            Remember(who, SleepwalkerThought);
            Say(map, f, who, "*zz*", new Color(0.95f, 0.95f, 1f),
                "A sleepwalker sifaka came bounding sideways down the drowned hotel's corridor in the small hours, arms held out in front of it, orange eyes wide open and seeing nothing, and walked straight into " + who.LabelShort + " and lay down against them, fast asleep. " + who.LabelShort.CapitalizeFirst() + " carried it back along the corridor, trying doors, until they found the room with its smell in it, and put it into bed, and pulled the drowned covers up.");
        }

        static void Quenched(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("quench")) return;
            Pawn who = null; float bd = 7f;
            for (int i = 0; i < divers.Count; i++)
            {
                if (!Able(divers[i]) || Burns(divers[i]).Count == 0) continue;
                float dd = (divers[i].Position - f.Position).LengthHorizontal;
                if (dd <= 6f && dd < bd) { who = divers[i]; bd = dd; }
            }
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("quench");
            List<Hediff_Injury> burns = Burns(who);
            for (int i = 0; i < burns.Count; i++) burns[i].Heal(QuenchHeal);
            Say(map, f, who, "*hsss*", new Color(0.6f, 0.75f, 0.9f),
                "A quench desman climbed out of the drowned smithy's trough and up " + who.LabelShort + ", who still had burns on them, and pressed its cold wet fur against each one in turn, as if they were a horseshoe come out of the fire. The heat went out of every burn in a hiss of bubbles. They hurt much less already.");
        }

        static void OldKnot(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("knot", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Artistic, KnotXp);
            Say(map, f, who, "*kraa*", new Color(0.55f, 0.45f, 0.7f),
                "On the drowned ropewalk's knotting bench, in the small hours, a knot raven took two ends of rope and tied, very slowly, while " + who.LabelShort + " watched, a knot that is in no book: over, under, round, through, and back on itself, until it sat there like a carved flower. Then it untied it and tied it again, slower, as if for them. " + who.LabelShort.CapitalizeFirst() + " thinks they could tie it now.");
        }

        static void Redeemed(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("midshipman", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Gold", Rand.RangeInclusive(GoldMin, GoldMax));
            Say(map, f, who, "*hmmmm*", new Color(1f, 0.85f, 0.45f),
                "A midshipman lay humming on the drowned pawnshop's boards with its rows of lights shining down, and in the light, under the edge of the counter, " + who.LabelShort + " saw a pawn ticket, a century out of date. The drawer behind the counter with its number on was still shut, and in it, wrapped in a handkerchief, was what somebody pawned the week the town went down and never came back for: a little gold.");
        }

        static void LastTrain(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("guard", divers, f, 6f, out who)) return;
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + TrainJoy);
            Say(map, f, who, "*clip*", new Color(0.4f, 0.5f, 0.8f),
                "The guard swordfish of the drowned station came gliding down the platform in the small hours, checking doors, and stopped at " + who.LabelShort + ", and punched a hole in the air in front of their chest with the tip of its sword, neat, and waved them on. " + who.LabelShort.CapitalizeFirst() + " got into the last carriage of the train at the platform and stood there holding the strap a long while, swaying, though it has not moved in a hundred years.");
        }

        static void Trimmed(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("trimmer", divers, f, 6f, out who)) return;
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(TrimmedHediff);
            if (h != null && who.health != null && !who.health.hediffSet.HasHediff(h)) who.health.AddHediff(h);
            Say(map, f, who, "*snip snip*", new Color(1f, 0.95f, 0.7f),
                "A wick-trimmer shrimp, clear as lamp glass with its own little wick alight inside its head, climbed onto " + who.LabelShort + "'s helmet lamp in the small hours and went over it with its two scissor claws, snip, snip, the way the old keeper went over the great lamp every night. Their lamp burns clean and white now, and they can see a good deal further.");
        }
    }
}
