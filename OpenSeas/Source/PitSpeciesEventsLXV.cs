// SPECIES EVENTS, LXV (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LXIV): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for
// eight day creatures of the drowned places with no event of their own, and all eight are in the evening (17 to 21),
// as the light goes and they come out to the edges of things.
//
//  - THE AUDIENCE (the gawper, the upturned aquarium): one within eight cells of a diver, one check in six: the whole
//    crowd of them comes to the glass and turns to watch the diver, every eye, for as long as they stay, and the diver
//    finds they rather like it (OS_PitThought_Gawped, +3, a day).
//  - PICKLING (the pot vinegaroon, the drowned kitchen): one within six cells of a diver, one check in six: bothered in
//    its pan, it sprays, and the whole kitchen smells of pickling, and the diver works out from the smell alone what
//    went into the old cook's brine (Cooking, PickleXp).
//  - ON THE BOARD (the chalk foram, the drowned school): one within six cells of a diver, one check in six: its white
//    smear across a slate by them is the working of a sum, all the way down, and at the bottom is the answer
//    (Intellectual, ChalkXp).
//  - THE OTHER SOCK (the odd-sock cucumber, the drowned launderette): one within six cells of a diver, one check in
//    six: frightened, it leaves its spotted skin behind, and the diver knows it at once for the pair to a sock they
//    lost years ago (OS_PitThought_OtherSock, +2, a day).
//  - THE SHELL'S LINES (the paper nautilus, the drowned library): one within six cells of a diver, one check in six:
//    it lets them hold its paper shell up to the last of the light, and the lines written round its ribs scan, and
//    they copy them out (Artistic, LinesXp).
//  - CURTAIN CALL (the matinee idol, the drowned theatre): one within six cells of a diver, one check in six: it takes
//    its evening bow with the diver, trailing its white streamer round their neck like a scarf (recreation +BowJoy).
//  - A SHOT FOR YOU (the orchard archerfish, the egg orchard): one within eight cells of a diver, one check in six: it
//    spits down the ripest eggs it can see, one after another, into the diver's hands, and they watch how it aims
//    (pit eggs, EggMin to EggMax; Shooting, AimXp).
//  - THE HOLD (the wreckfish, the ship graveyard): one within eight cells of a diver, one check in six: the old grouper
//    that knows every wreck leads them through a split in a hull they had swum past twice, to a dry tool locker
//    (components, PartsMin to PartsMax).
//
// ErrorOnce 81241674 (81241675 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLXV
    {
        public const string Gawper = "Fish_Pit_Gawper", Vinegaroon = "Fish_Pit_PotHermit", Foram = "Fish_Pit_ChalkCrab", Sock = "Fish_Pit_OddSockCrab",
            Argonaut = "Fish_Pit_PaperNautilus", Idol = "Fish_Pit_MatineeIdol", Archer = "Fish_Pit_OrchardArcher", Wreck = "Fish_Pit_Wreckfish";
        public const string GawpedThought = "OS_PitThought_Gawped", SockThought = "OS_PitThought_OtherSock";
        public const float PickleXp = 300f, ChalkXp = 300f, LinesXp = 300f, AimXp = 200f, BowJoy = 0.2f;
        public const int EggMin = 2, EggMax = 3, PartsMin = 1, PartsMax = 2;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 700; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < 17 || hour >= 21) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Gawper, Vinegaroon, Foram, Sock, Argonaut, Idol, Archer, Wreck };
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
                if (best[0] != null) Audience(map, best[0], divers);
                if (best[1] != null) Pickling(map, best[1], divers);
                if (best[2] != null) OnTheBoard(map, best[2], divers);
                if (best[3] != null) OtherSock(map, best[3], divers);
                if (best[4] != null) ShellsLines(map, best[4], divers);
                if (best[5] != null) CurtainCall(map, best[5], divers);
                if (best[6] != null) ShotForYou(map, best[6], divers);
                if (best[7] != null) TheHold(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LXV): " + e, 81241674); }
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

        static void Joy(Pawn p, float add)
        {
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + add);
        }

        static void Audience(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("gawper", divers, f, 8f, out who)) return;
            Remember(who, GawpedThought);
            Say(map, f, who, "*stare*", new Color(0.7f, 0.72f, 0.75f),
                "As the evening came down through the upturned aquarium the gawpers left the dry rooms they spend all day looking into and came to the glass round " + who.LabelShort + ", the whole grey crowd of them, and turned, every round dark eye, to watch them instead. They watched everything " + who.LabelShort + " did for as long as they stayed. " + who.LabelShort.CapitalizeFirst() + " found, a little to their surprise, that they rather liked it.");
        }

        static void Pickling(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("vinegaroon", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Cooking, PickleXp);
            Say(map, f, who, "*vinegar*", new Color(0.55f, 0.5f, 0.3f),
                "A pot vinegaroon of the drowned kitchen, bothered in its copper pan by " + who.LabelShort + " at the end of the day, sprayed, and the whole kitchen smelled at once of pickling: malt vinegar, and dill, and mustard seed, and a bay leaf, and something sweet. Standing in it, " + who.LabelShort + " worked out from the smell alone everything the old cook put in the brine, and in what order.");
        }

        static void OnTheBoard(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("foram", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Intellectual, ChalkXp);
            Say(map, f, who, "*chalk*", new Color(0.95f, 0.95f, 0.92f),
                "In the last light through the drowned school's windows " + who.LabelShort + " looked properly at the white smear a chalk foram had left across a slate by them, and saw that it was not a smear. It was the working of a sum, line under line, all the way down the slate in a neat small hand, with the carrying done, and at the bottom, underlined twice, the answer. They followed it through, and it was right.");
        }

        static void OtherSock(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("sock", divers, f, 6f, out who)) return;
            Remember(who, SockThought);
            Say(map, f, who, "*the other sock*", new Color(1f, 0.6f, 0.75f),
                "An odd-sock cucumber took fright at " + who.LabelShort + " coming round one of the drowned launderette's machines and crept off, leaving behind it a limp spotted sock of its own skin. " + who.LabelShort.CapitalizeFirst() + " picked it up and knew it at once: the pair to a sock they lost years ago, pink with yellow spots, that they never did find. They have it now. Both, in a way.");
        }

        static void ShellsLines(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("argonaut", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Artistic, LinesXp);
            Say(map, f, who, "*lines*", new Color(0.95f, 0.93f, 0.85f),
                "A paper nautilus of the drowned library drifted down onto " + who.LabelShort + "'s glove and stayed, and let them hold its shell up to the last of the evening light. The lines written round its ribs in the library's script are no easier to read than ever, but held like that they scan: they have a beat, and a rhyme at the end of every rib. " + who.LabelShort.CapitalizeFirst() + " copied them out by their sound alone, and the copy is a poem.");
        }

        static void CurtainCall(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("idol", divers, f, 6f, out who)) return;
            Joy(who, BowJoy);
            Say(map, f, who, "*bravo*", new Color(1f, 0.85f, 0.3f),
                "At the hour the evening performance used to end a matinee idol came down to the front of the drowned theatre's stage, where " + who.LabelShort + " was, and swept round them once, so that its long white streamer went about their neck like a scarf, and then turned to the empty house beside them and bowed. " + who.LabelShort.CapitalizeFirst() + " bowed too. It seemed only right. They came off feeling marvellous.");
        }

        static void ShotForYou(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("archer", divers, f, 8f, out who)) return;
            Give(map, who.Position, "OS_PitEggs", Rand.RangeInclusive(EggMin, EggMax));
            Learn(who, SkillDefOf.Shooting, AimXp);
            Say(map, f, who, "*splash*", new Color(0.85f, 0.85f, 0.75f),
                "An orchard archerfish hanging under the egg trees in the evening looked up, and looked at " + who.LabelShort + ", and looked up again, and spat: one jet, and the ripest egg on the branch dropped into their hands; and another, and another. " + who.LabelShort.CapitalizeFirst() + " watched how it did it, the way it leant for the bend of the water and never once missed, and they think they have the trick of it now.");
        }

        static void TheHold(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("wreckfish", divers, f, 8f, out who)) return;
            Give(map, who.Position, "ComponentIndustrial", Rand.RangeInclusive(PartsMin, PartsMax));
            Say(map, f, who, "*this way*", new Color(0.55f, 0.48f, 0.4f),
                "An old wreckfish of the ship graveyard, a great grey-brown grouper with barnacles down its back, came out of the dusk alongside " + who.LabelShort + " and swam ahead of them, stopping to wait, through a split in a hull they had swum past twice already, down a passage, to a tool locker bolted to a bulkhead and still shut tight. Inside it was dry, and the parts in it were good. The wreckfish knows every one of them.");
        }
    }
}
