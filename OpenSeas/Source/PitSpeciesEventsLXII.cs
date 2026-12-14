// SPECIES EVENTS, LXII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LXI): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for
// eight older day creatures of the drowned places that had a habit of their own but no event (stratum life III to
// LVI), and all eight are in the morning (6 to 10), the first of their day: the drowned places wake up.
//
//  - THE LAST WINDING (the clockwork seahorse, the drowned toyshop): one within six cells of a diver, one check in six:
//    it brings them the music box's key on its tail and they wind it, and the box plays its tune through once
//    (OS_PitThought_LastWinding, +3, a day).
//  - THE FIRST DANCE (the debutante mandarin, the drowned ballroom): one within six cells of a diver, one check in six:
//    it leads them out for the first waltz of the season, and they learn how to be led and how to lead (Social,
//    DanceXp).
//  - THE MEASURING (the haberdasher sole, the drowned department store): one within six cells of a diver, one check in
//    six: it measures them, collar and sleeve, flat along their arm like a tape, and brings out the bolt it kept back
//    for a customer who never came (Cloth, BoltCloth).
//  - THE MORNING LECTURE (the lecturer lanternfish, the drowned planetarium): one within six cells of a diver, one
//    check in six: it gives the first lecture of the day under the dark dome, to the diver alone (Intellectual,
//    LectureXp).
//  - THE SITTING (the portrait puffer, the drowned photographer's studio): one within six cells of a diver, one check
//    in six: it puffs up and holds still in the morning light, and so does the diver, for as long as an old plate takes
//    (OS_PitThought_SatForPortrait, +3, a day).
//  - THE REGISTER (the school tetra, the drowned schoolroom): one within eight cells of a diver, one check in six: the
//    tetras take the morning register, and the last name in the book is answered for the first time, and the gold
//    stars come out of the teacher's tin (Gold, StarGold).
//  - THE SIGNAL BOX (the signalman jack, the drowned railway station): one within six cells of a diver, one check in
//    six: it takes them up into the signal box for the first train of the day, and they find the signalman's spares
//    (ComponentIndustrial, BoxParts).
//  - THE TEST OF STRENGTH (the strongman grouper, the drowned funfair): one within six cells of a diver, one check in
//    six: it hands them the mallet at the high striker and they ring the bell (OS_PitThought_RangTheBell, +3, a day).
//
// ErrorOnce 81241642 (81241643 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLXII
    {
        public const string Seahorse = "Fish_Pit_ClockworkSeahorse", Mandarin = "Fish_Pit_DebutanteMandarin", Sole = "Fish_Pit_HaberdasherSole",
            Lantern = "Fish_Pit_LecturerLanternfish", Puffer = "Fish_Pit_PortraitPuffer", Tetra = "Fish_Pit_SchoolTetra",
            Jack = "Fish_Pit_SignalmanJack", Grouper = "Fish_Pit_StrongmanGrouper";
        public const string WindingThought = "OS_PitThought_LastWinding", SittingThought = "OS_PitThought_SatForPortrait", BellThought = "OS_PitThought_RangTheBellFish";
        public const float DanceXp = 300f, LectureXp = 300f;
        public const int BoltCloth = 30, StarGold = 3, BoxParts = 2;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1100; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < 6 || hour >= 10) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Seahorse, Mandarin, Sole, Lantern, Puffer, Tetra, Jack, Grouper };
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
                if (best[0] != null) Winding(map, best[0], divers);
                if (best[1] != null) FirstDance(map, best[1], divers);
                if (best[2] != null) Measuring(map, best[2], divers);
                if (best[3] != null) Lecture(map, best[3], divers);
                if (best[4] != null) Sitting(map, best[4], divers);
                if (best[5] != null) Register(map, best[5], divers);
                if (best[6] != null) SignalBox(map, best[6], divers);
                if (best[7] != null) Strength(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LXII): " + e, 81241642); }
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

        static bool Once(string key, List<Pawn> divers, FishPawn f, float r, out Pawn who)
        {
            who = null;
            if (seen.Contains(key)) return false;
            who = Near(divers, f.Position, r);
            if (who == null || !Rand.Chance(1f / 6f)) return false;
            seen.Add(key);
            return true;
        }

        static void Winding(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("seahorse", divers, f, 6f, out who)) return;
            Remember(who, WindingThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*tink, tink, tink*", new Color(0.85f, 0.7f, 0.35f), 3.5f);
            Messages.Message("In the morning the clockwork seahorse of the drowned toyshop came to " + who.LabelShort + " with a little brass key hooked in the curl of its tail, and led them to the music box on the counter. They wound it, all the way, the way the shopkeeper would have every morning to open up. The lid came up, the dancer turned, and the tune played through once, slow and a little flat, to the empty shop.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void FirstDance(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("mandarin", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Social, DanceXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*one, two, three*", new Color(0.95f, 0.55f, 0.3f), 3.5f);
            Messages.Message("The season in the drowned ballroom never opened, and this morning the debutante mandarin opened it: it curtseyed to " + who.LabelShort + " under the dead chandelier, all its painted fins spread like a gown, and led them out for the first waltz. They went round the floor twice, and somewhere in there they learned how to be led, and then how to lead, and how to talk to a partner while counting.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Measuring(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("sole", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Cloth", BoltCloth);
            MoteMaker.ThrowText(f.DrawPos, map, "*sixteen and a half*", new Color(0.8f, 0.75f, 0.6f), 3.5f);
            Messages.Message("At opening time the haberdasher sole of the drowned department store laid itself flat along " + who.LabelShort + "'s arm, shoulder to wrist, then round their neck, the inch marks down its back lining up, measuring them for a shirt. Then it went behind the counter and nosed out a bolt of cloth, wrapped in brown paper, that had been kept back for a customer who never came to collect it.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Lecture(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("lantern", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Intellectual, LectureXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*and here, the Plough*", new Color(0.55f, 0.65f, 1f), 3.5f);
            Messages.Message("The first lecture of the day in the drowned planetarium was given this morning, by the lecturer lanternfish, to an audience of one. It went up and down under the dark dome, lighting the stars one by one with the lamp on its chin and joining them up, the way the lecturer did with his pointer, and " + who.LabelShort + " followed every word of it they could not hear.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Sitting(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("puffer", divers, f, 6f, out who)) return;
            Remember(who, SittingThought);
            Stun(who, 300);
            MoteMaker.ThrowText(f.DrawPos, map, "*hold still*", new Color(0.75f, 0.6f, 0.45f), 3.5f);
            Messages.Message("In the morning light that comes down through the drowned studio's glass roof, the portrait puffer puffed itself up round and took its place on the posing chair, and looked at " + who.LabelShort + " until they understood, and sat beside it, and held still for as long as an old plate takes, which is a long time. Nobody took the picture. It did not seem to matter.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Register(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("tetra", divers, f, 8f, out who)) return;
            Give(map, who.Position, "Gold", StarGold);
            MoteMaker.ThrowText(f.DrawPos, map, "*present*", new Color(0.95f, 0.85f, 0.3f), 3.5f);
            Messages.Message("The school tetras of the drowned schoolroom took the morning register, flickering along the open book on the teacher's desk name by name, and at the bottom of the page, the one name that had been marked absent every day since the water came, they stopped by " + who.LabelShort + ", and waited. Present. The teacher's tin of gold stars was opened for the occasion.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void SignalBox(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("jack", divers, f, 6f, out who)) return;
            Give(map, who.Position, "ComponentIndustrial", BoxParts);
            MoteMaker.ThrowText(f.DrawPos, map, "*line clear*", new Color(0.85f, 0.25f, 0.2f), 3.5f);
            Messages.Message("In the morning the signalman jack of the drowned railway station took " + who.LabelShort + " up the steps into the signal box, and stood its red fin at the levers to give the first train of the day the line, as the signalman always had. Nothing came. In the signalman's locker, under his tea things, his box of spares had kept dry.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Strength(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("grouper", divers, f, 6f, out who)) return;
            Remember(who, BellThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*DING*", new Color(0.95f, 0.8f, 0.2f), 4f);
            Messages.Message("Before the drowned funfair opens, the strongman grouper tries the high striker, and this morning it handed the mallet to " + who.LabelShort + " instead, the haft in its big lips. They swung it. The weight went up the pole through all the old words, WEAKLING, NOT BAD, STRONGMAN, and rang the bell at the top, and the sound went out over the dark rides.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
