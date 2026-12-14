// SPECIES EVENTS, LVIII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LVII): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. One each for the
// beating heart, the field of bells, the drowned hall (two), the glass garden, the bone choir, the glass forest and the
// egg orchard, from the creatures there that had nothing of their own yet.
//
//  - THE GRIP (the vein Gila monster, by night): one within six cells of a diver, one check in six: it takes hold of the
//    diver's boot, slowly, and will not let go, and the diver has to work it off a finger at a time (a stun of
//    GripStun; Melee, GripXp).
//  - THE PEEK (the porthole jumping spider, by night): one within six cells of a diver, one check in six: it swims out
//    of its helmet, sits on the diver's faceplate and looks in, porthole to porthole (OS_PitThought_PortholePeek, +3, a
//    day).
//  - THE STILLNESS (the marble fairy tern, by day): one within six cells of a diver, one check in six: the diver
//    watches it sit on a statue so still it turns to marble, and sees how the sculptor saw it (Artistic, StillXp).
//  - THE BELLY LIGHT (the shard lancetfish, by night): one within eight cells of a diver, one check in six: it turns its
//    cold belly light on the diver, and by it they see the broken glass flowers lying at their feet (OS_PitGlass,
//    LightGlass).
//  - THE HUM (the choir tuatara, by night): one within six cells of a diver, one check in six: the diver sits by it on
//    the sand and listens to the bones hum with it, and it turns the third eye on its head up to them
//    (OS_PitThought_TuataraHum, +3, a day).
//  - THE STRIKE (the shard pike, by night): one within six cells of a diver, one check in six: it strikes past the
//    diver's mask at something they never saw, and they spend the dive learning to see it (Shooting, StrikeXp).
//  - THE STATUE THAT GOT UP (the hall entelodont, by night): one within eight cells of a diver, one check in six: the
//    diver leans on a statue and it gets up and walks off; in the hollow it lay in for years, coins
//    (OS_PitThought_StatueGotUp, -2, half a day; silver, HollowSilver).
//  - THE WHISTLES (the egg warden bush dog, by night): one within eight cells of a diver, one check in six: the pack
//    whistle to each other in the dark and the diver whistles back, and they take the diver in and walk the orchard
//    with them (Animals, WhistleXp).
//
// ErrorOnce 81241607 (81241608 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLVIII
    {
        public const string Gila = "Fish_Pit_VeinEel", Porthole = "Fish_Pit_PortholeOctopus", Tern = "Fish_Pit_MarbleCrab",
            Lancet = "Fish_Pit_ShardMantis", Tuatara = "Fish_Pit_ChoirSpider", Pike = "Fish_Pit_ShardPike", Entelodont = "Fish_Pit_HallWarden",
            BushDog = "Fish_Pit_EggWarden";
        public const string PeekThought = "OS_PitThought_PortholePeek", HumThought = "OS_PitThought_TuataraHum", StatueThought = "OS_PitThought_StatueGotUp";
        public const float GripXp = 200f, StillXp = 250f, StrikeXp = 250f, WhistleXp = 200f;
        public const int GripStun = 150, LightGlass = 8, HollowSilver = 35;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 2100; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Gila, Porthole, Tern, Lancet, Tuatara, Pike, Entelodont, BushDog };
            FishPawn[] best = new FishPawn[kinds.Length];
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                int k = Array.IndexOf(kinds, f.Fish.defName);
                if (k < 0) continue;
                if (best[k] == null || Nearest(divers, f) < Nearest(divers, best[k])) best[k] = f;
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (best[0] != null && !day) Grip(map, best[0], divers);
                if (best[1] != null && !day) Peek(map, best[1], divers);
                if (best[2] != null && day) Stillness(map, best[2], divers);
                if (best[3] != null && !day) BellyLight(map, best[3], divers);
                if (best[4] != null && !day) Hum(map, best[4], divers);
                if (best[5] != null && !day) Strike(map, best[5], divers);
                if (best[6] != null && !day) StatueGotUp(map, best[6], divers);
                if (best[7] != null && !day) Whistles(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LVIII): " + e, 81241607); }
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

        static void Stun(Pawn p, int ticks)
        {
            if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(ticks, null, false, true);
        }

        static void Grip(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("gila")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            Stun(who, GripStun);
            Learn(who, SkillDefOf.Melee, GripXp);
            seen.Add("gila");
            MoteMaker.ThrowText(f.DrawPos, map, "*grip*", new Color(0.9f, 0.3f, 0.3f), 3.5f);
            Messages.Message("A vein Gila monster came up out of the beating floor beside " + who.LabelShort + ", slowly, and took hold of their boot, slowly, and would not let go. It did not bite hard. It simply would not let go. " + who.LabelShort + " had to work its jaws off a finger at a time, which took a long while, and they know a good deal now about where a grip is weakest.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        static void Peek(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("porthole")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            Remember(who, PeekThought);
            seen.Add("porthole");
            MoteMaker.ThrowText(f.DrawPos, map, "*peek*", new Color(0.85f, 0.7f, 0.35f), 3.5f);
            Messages.Message("A porthole jumping spider swam out of its old diving helmet in the field of bells, sat on the front of " + who.LabelShort + "'s helmet and looked in through the faceplate, its two great round eyes to their two, porthole to porthole, for a long minute, turning its head a little. Then it went back to its own helmet and looked out of that instead.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Stillness(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("tern")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            Learn(who, SkillDefOf.Artistic, StillXp);
            seen.Add("tern");
            MoteMaker.ThrowText(f.DrawPos, map, "*still*", new Color(1f, 1f, 1f), 3.5f);
            Messages.Message("A marble fairy tern sat on the open hand of a statue in the drowned hall and " + who.LabelShort + " watched it, and it held so still, so long, that it turned to marble in their eyes, part of the statue, and they saw for a moment how the sculptor must have seen the hand: as somewhere for a bird. They have been drawing hands since.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void BellyLight(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("lancet")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            Give(map, who.Position, "OS_PitGlass", LightGlass);
            seen.Add("lancet");
            MoteMaker.ThrowText(f.DrawPos, map, "*glint*", new Color(0.6f, 0.8f, 1f), 3.5f);
            Messages.Message("A shard lancetfish hanging among the stems of the glass garden turned the cold light in its belly on " + who.LabelShort + ", perhaps to see what they were, and by it they saw that the floor round their feet was strewn with glass flowers broken off at the stem, whole heads of them, clear and perfect. They gathered what they could carry before the light went out.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Hum(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("tuatara")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            Remember(who, HumThought);
            seen.Add("tuatara");
            MoteMaker.ThrowText(f.DrawPos, map, "*hmmm*", new Color(0.95f, 0.92f, 0.8f), 3.5f);
            Messages.Message(who.LabelShort + " sat down on the sand of the bone choir beside a choir tuatara, which had stopped to listen to the hum, and listened with it. After a while it turned its blunt head and looked at them, and they saw the third eye on the top of its head, the little pale one, turned up at them too. They sat there until the hum changed.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Strike(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("pike")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            Learn(who, SkillDefOf.Shooting, StrikeXp);
            seen.Add("pike");
            MoteMaker.ThrowText(f.DrawPos, map, "*snap*", new Color(0.85f, 0.9f, 0.95f), 3.5f);
            Messages.Message("A shard pike struck past " + who.LabelShort + "'s mask between the spires of the glass forest at something they never saw, and was back where it had been, still, before they had blinked. They spent the rest of the dive watching for the next one, and by the end they could see them coming.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void StatueGotUp(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("entelodont")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            Remember(who, StatueThought);
            Give(map, f.Position, "Silver", HollowSilver);
            seen.Add("entelodont");
            MoteMaker.ThrowText(f.DrawPos, map, "*it moved*", new Color(0.7f, 0.7f, 0.7f), 3.5f);
            Messages.Message(who.LabelShort + " leant on one of the grey statues in the drowned hall to catch their breath, and the statue got up. It was a hall entelodont, as big as a bull, all head and teeth, and it looked at them and walked off into the dark without hurrying. In the hollow it had lain in for who knows how many years were coins, a little heap of them, pressed into the silt.",
                new LookTargets(f.Position, map), MessageTypeDefOf.NeutralEvent, false);
        }

        static void Whistles(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("bushdog")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            Learn(who, SkillDefOf.Animals, WhistleXp);
            seen.Add("bushdog");
            MoteMaker.ThrowText(f.DrawPos, map, "*whistle*", new Color(0.8f, 0.45f, 0.3f), 3.5f);
            Messages.Message("The egg warden bush dogs were whistling to one another in the dark of the egg orchard, high and thin, keeping in touch, and " + who.LabelShort + " whistled back. The whistling stopped. Then three of them came out of the dark, looked at " + who.LabelShort + ", and fell in round them, and walked the orchard with them, whistling, as if they were one of the pack.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
