// SPECIES EVENTS, LXIII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LXII): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for
// eight day creatures of the drowned places with no event of their own, and all eight are in the afternoon (13 to 17),
// the long slow part of their day.
//
//  - THE PRUNING (the pruner crab, the egg orchard): one within six cells of a diver, one check in six: it sits on
//    their hand and takes them along a row of the orchard, showing them which eggs to snip and which to leave
//    (Plants, PruneXp).
//  - THE RIGHT SHELF (the archivist, the drowned library): one within six cells of a diver, one check in six: it gives
//    them the book it has carried about in its long arms for years, which nobody else wanted, and they read it there
//    in the aisle (Intellectual, ReadXp).
//  - THE TASTING (the ladle eel, the drowned kitchen): one within six cells of a diver, one check in six: it brings
//    them a ladle of whatever has been on the stove all these years, to taste, and it is very good (food need
//    +SoupFood).
//  - THE CURE (the doctor fish, the drowned bathhouse): one within six cells of a hurt diver, one check in six: the
//    shoal comes up out of the hot pool and nibbles them all over, the way they did the bathers at the spas, and the
//    worst hurt is the better for it (the worst injury heals CureHeal).
//  - THE CUE (the prompt crab, the drowned theatre): one within six cells of a diver, one check in six: it sings them a
//    line from the prompt box, and they find they know the rest of the speech, and deliver it to the empty house
//    (OS_PitThought_KnewMyLines, +3, a day).
//  - THE GUIDED TOUR (the docent, the upturned aquarium): one within eight cells of a diver, one check in six: it
//    takes them round the tanks, the right way, one after another, and what is in each one (Animals, TourXp).
//  - HEADS OR TAILS (the tribute dory, the wishing floor): one within six cells of a diver, one check in six: it spins
//    a coin up for them; heads, and it noses up the whole drift of coins it lay in (Silver, HeadsSilver); tails, and
//    they keep the coin (Silver, 1).
//  - THE NEST LINING (the clapper, the field of bells): one within six cells of a diver, one check in six: it comes out
//    of its bell, which rings, and brings them the bright thing its nest was lined with, a lost diver's wedding ring
//    (Gold, RingGold).
//
// ErrorOnce 81241651 (81241652 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLXIII
    {
        public const string Pruner = "Fish_Pit_PrunerCrab", Archivist = "Fish_Pit_Archivist", Ladle = "Fish_Pit_LadleEel", Doctor = "Fish_Pit_DoctorFish",
            Prompt = "Fish_Pit_PromptCrab", Docent = "Fish_Pit_Docent", Dory = "Fish_Pit_TributeDory", Clapper = "Fish_Pit_Clapper";
        public const string LinesThought = "OS_PitThought_KnewMyLines";
        public const float PruneXp = 300f, ReadXp = 300f, TourXp = 300f, SoupFood = 0.4f, CureHeal = 6f;
        public const int HeadsSilver = 40, RingGold = 3;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1700; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < 13 || hour >= 17) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Pruner, Archivist, Ladle, Doctor, Prompt, Docent, Dory, Clapper };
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
                if (best[0] != null) Pruning(map, best[0], divers);
                if (best[1] != null) RightShelf(map, best[1], divers);
                if (best[2] != null) Tasting(map, best[2], divers);
                if (best[3] != null) Cure(map, best[3], divers);
                if (best[4] != null) Cue(map, best[4], divers);
                if (best[5] != null) Tour(map, best[5], divers);
                if (best[6] != null) HeadsOrTails(map, best[6], divers);
                if (best[7] != null) NestLining(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LXIII): " + e, 81241651); }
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

        static Hediff_Injury Worst(Pawn p)
        {
            Hediff_Injury w = null;
            List<Hediff> hs = p.health.hediffSet.hediffs;
            for (int i = 0; i < hs.Count; i++)
            {
                Hediff_Injury h = hs[i] as Hediff_Injury;
                if (h == null || h.IsPermanent()) continue;
                if (w == null || h.Severity > w.Severity) w = h;
            }
            return w;
        }

        static void Say(Map map, FishPawn f, Pawn who, string mote, Color c, string text)
        {
            MoteMaker.ThrowText(f.DrawPos, map, mote, c, 3.5f);
            Messages.Message(text, new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Pruning(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("pruner", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Plants, PruneXp);
            Say(map, f, who, "*snip*", new Color(0.8f, 0.35f, 0.25f),
                "In the long warm afternoon of the egg orchard the pruner parrotfish, the little red fish with shears for a beak, came and settled on " + who.LabelShort + "'s glove, and would not get off, and took them down a whole row of the pale trees that way, darting to a branch, snipping a dead egg, darting back. Which to take and which to leave, and where to cut: by the end of the row they could have done it themselves.");
        }

        static void RightShelf(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("archivist", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Intellectual, ReadXp);
            Say(map, f, who, "*shh*", new Color(0.85f, 0.5f, 0.25f),
                "The old archivist of the drowned library, the great shaggy orange frogfish that walks the aisles all day on its arm-like fins with a fallen book hugged to it, stopped by " + who.LabelShort + " this afternoon and looked at them for a long time with its little deep-set eyes, and then gave them the book it has carried about longer than any, the one nobody else would take. They sat down on the floor of the aisle and read it, the swollen pages turning slowly in the water. It is written in nothing anyone can read, and they understood quite a lot of it.");
        }

        static void Tasting(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("ladle", divers, f, 6f, out who)) return;
            if (who.needs != null && who.needs.food != null) who.needs.food.CurLevel = Mathf.Min(who.needs.food.MaxLevel, who.needs.food.CurLevel + SoupFood * who.needs.food.MaxLevel);
            Say(map, f, who, "*taste that*", new Color(0.9f, 0.6f, 0.3f),
                "In the slow afternoon of the drowned kitchen the ladle paddlefish, the green-headed fish with the great flat ladle of a snout that goes round and round in the pots, came swimming over to " + who.LabelShort + " with its ladle full of whatever has been on the stove all these years, and held it out to them to taste, the way a cook does. It was very, very good. They are not hungry any more.");
        }

        static void Cure(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("doctor")) return;
            Pawn who = null; float bd = 7f;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn q = divers[i];
                if (!Able(q) || Worst(q) == null) continue;
                float dd = (q.Position - f.Position).LengthHorizontal;
                if (dd <= 6f && dd < bd) { who = q; bd = dd; }
            }
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("doctor");
            Worst(who).Heal(CureHeal);
            Say(map, f, who, "*nibble nibble*", new Color(0.7f, 0.85f, 0.75f),
                "The doctor fish of the drowned bathhouse came up out of the hot pool, the whole grey shoal of them, and went over " + who.LabelShort + " the way they went over the bathers at the old spas, nibbling, nibbling, all along the hurt, until it tickled more than it hurt. It is a good deal better.");
        }

        static void Cue(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("prompt", divers, f, 6f, out who)) return;
            Remember(who, LinesThought);
            Say(map, f, who, "*line!*", new Color(0.85f, 0.85f, 0.95f),
                "As " + who.LabelShort + " crossed the stage of the drowned theatre the prompt crab, the grey croaking gourami that lives in the prompt box and knows every play, croaked them a line, a little too loudly, the way it does. And they found they knew the next one, and the one after, and the whole speech, and they gave it, there under the great curtain, to two thousand empty red seats.");
        }

        static void Tour(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("docent", divers, f, 8f, out who)) return;
            Learn(who, SkillDefOf.Animals, TourXp);
            Say(map, f, who, "*this way*", new Color(0.5f, 0.6f, 0.8f),
                "The docent of the upturned aquarium, the solemn slate-blue fish that leads the shoals from tank to tank, took " + who.LabelShort + " round this afternoon instead: the right way, tank after tank, stopping at each long wall of glass while they looked through at the dry rooms and the chairs and lamps and painted towns, and at the end of it they know a good deal more about what keeps what, and why.");
        }

        static void HeadsOrTails(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("dory", divers, f, 6f, out who)) return;
            bool heads = Rand.Chance(0.5f);
            Give(map, who.Position, "Silver", heads ? HeadsSilver : 1);
            Say(map, f, who, heads ? "*heads*" : "*tails*", new Color(0.85f, 0.8f, 0.5f),
                heads ? "The tribute dory of the wishing floor nosed a coin up for " + who.LabelShort + " and spat it spinning up into the water, the way it does, heads or tails. Heads: and it turned over the whole drift of coins it had been lying in and pushed them over to them, every wish in it."
                      : "The tribute dory of the wishing floor nosed a coin up for " + who.LabelShort + " and spat it spinning up into the water, the way it does, heads or tails. Tails: and it swam off, and left them the coin. Somebody's wish is on it.");
        }

        static void NestLining(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("clapper", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Gold", RingGold);
            Say(map, f, who, "*bong*", new Color(0.95f, 0.8f, 0.3f),
                "The clapper came out of its bell in the field of bells, so that the bell rang once, deep, and swam down to " + who.LabelShort + " with something bright in its mouth, and left it in their glove: the thing its long woven nest was lined with, a gold wedding ring, worn thin, that came off the hand of a diver who went down in that bell and did not come up.");
        }
    }
}
