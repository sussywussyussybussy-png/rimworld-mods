// SPECIES EVENTS, LXIV (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LXIII): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for
// eight day creatures of the drowned places with no event of their own, and all eight are in the morning (9 to 13),
// when they are busiest.
//
//  - THE SALT BLESSING (the salt sunfish, the salt cathedral): one within six cells of a diver, one check in six: the
//    great grey sea hare that licks the pillars smooth turns and licks the diver's faceplate clean of the silt, the
//    way the old priests salted the doorposts, and they feel blessed (OS_PitThought_SaltBlessed, +3, a day).
//  - THE KOI'S WISH (the wish koi, the wishing floor): one within six cells of a diver, one check in six: it noses
//    about the drift of coins round their feet, finds the one with a wish on it that was meant for them, and grants it:
//    an old gold sovereign (Gold, KoiGold).
//  - A GOOD SCRUB (the soapfish, the drowned bathhouse): one within six cells of a diver, one check in six: it lathers
//    up against them and scrubs their suit down all over, the way the bath attendants did, and they come out of it
//    pleased with themselves (recreation +ScrubJoy).
//  - WOUND UP (the cogfish, the drowned clockworks): one within six cells of a diver, one check in six: it grazes round
//    and round the wheel of something they had always thought was jammed, and it starts going, and they see how
//    (Crafting, CogXp).
//  - A LETTER FOR YOU (the stampfish, the sea's post office): one within six cells of a diver, one check in six: it
//    comes flat on a letter, and the letter is addressed to them, in a hand they nearly know, and says only that
//    someone is thinking of them (OS_PitThought_LetterForMe, +4, a day).
//  - SPUN SUGAR (the candyfloss jelly, the drowned fairground): one within six cells of a diver, one check in six: a
//    cloud of them drifts round the diver's helmet, and they get a mouthful through the valve: sugar (food need
//    +FlossFood, recreation +FlossJoy).
//  - FEEDING TIME (the keeper wrasse, the drowned menagerie): one within eight cells of a diver, one check in six: it
//    takes them round the cages at feeding time, cage by cage, what each one eats and how much and how to give it
//    (Animals, FeedXp).
//  - LEFT LUGGAGE (the porter crab, the drowned railway station): one within six cells of a diver, one check in six:
//    the big-mouthed jawfish brings them a lost suitcase off the platform, and it is full of good folded linen, dry
//    (Cloth, LinenMin to LinenMax).
//
// ErrorOnce 81241665 (81241666 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLXIV
    {
        public const string Sunfish = "Fish_Pit_SaltSunfish", Koi = "Fish_Pit_WishKoi", Soap = "Fish_Pit_Soapfish", Cog = "Fish_Pit_Cogfish",
            Stamp = "Fish_Pit_Stampfish", Floss = "Fish_Pit_CandyflossJelly", Keeper = "Fish_Pit_KeeperWrasse", Porter = "Fish_Pit_PorterCrab";
        public const string BlessedThought = "OS_PitThought_SaltBlessed", LetterThought = "OS_PitThought_LetterForMe";
        public const float CogXp = 300f, FeedXp = 300f, ScrubJoy = 0.25f, FlossFood = 0.2f, FlossJoy = 0.15f;
        public const int KoiGold = 2, LinenMin = 12, LinenMax = 24;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 500; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < 9 || hour >= 13) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Sunfish, Koi, Soap, Cog, Stamp, Floss, Keeper, Porter };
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
                if (best[0] != null) SaltBlessing(map, best[0], divers);
                if (best[1] != null) KoisWish(map, best[1], divers);
                if (best[2] != null) GoodScrub(map, best[2], divers);
                if (best[3] != null) WoundUp(map, best[3], divers);
                if (best[4] != null) LetterForYou(map, best[4], divers);
                if (best[5] != null) SpunSugar(map, best[5], divers);
                if (best[6] != null) FeedingTime(map, best[6], divers);
                if (best[7] != null) LeftLuggage(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LXIV): " + e, 81241665); }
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

        static void Joy(Pawn p, float add)
        {
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + add);
        }

        static void SaltBlessing(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("sunfish", divers, f, 6f, out who)) return;
            Remember(who, BlessedThought);
            Say(map, f, who, "*salt*", new Color(0.92f, 0.9f, 0.86f),
                "In the morning light coming down through the salt cathedral's high windows the great grey sea hare that licks the pillars smooth turned from its pillar and licked " + who.LabelShort + "'s faceplate instead, slowly, all over, until it was clean of the silt and tasted of salt, the way the old priests salted the doorposts against harm. They felt blessed, and still do.");
        }

        static void KoisWish(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("koi", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Gold", KoiGold);
            Say(map, f, who, "*a wish*", new Color(1f, 0.75f, 0.3f),
                "The golden koi of the wishing floor came nosing through the drift of coins round " + who.LabelShort + "'s boots, turning them over one by one, and stopped at one, and pushed it up to them: an old gold sovereign, with a wish on it that somebody threw in a long time ago, for whoever came down here next. It seems to have been them.");
        }

        static void GoodScrub(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("soap", divers, f, 6f, out who)) return;
            Joy(who, ScrubJoy);
            Say(map, f, who, "*lather*", new Color(0.95f, 0.95f, 1f),
                "A soapfish of the drowned bathhouse lathered itself up against " + who.LabelShort + " until they stood in a cloud of suds, and then went over their whole suit, seams and boots and the backs of the knees, the way the bath attendants scrubbed a gentleman down, and left them shining. They came out of it rather pleased with themselves.");
        }

        static void WoundUp(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("cog", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Crafting, CogXp);
            Say(map, f, who, "*tick*", new Color(0.85f, 0.7f, 0.35f),
                "A cogfish of the drowned clockworks grazed round and round the rim of a wheel by " + who.LabelShort + " that they had taken for rusted solid, its little brass teeth catching every tooth of it, and the wheel moved, and the one beside it, and a whole run of the works started going with a sound like a sigh. Watching it, they saw how it all went together.");
        }

        static void LetterForYou(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("stamp", divers, f, 6f, out who)) return;
            Remember(who, LetterThought);
            Say(map, f, who, "*a letter*", new Color(0.85f, 0.25f, 0.25f),
                "A stampfish of the sea's post office came skipping over the sorting tables to " + who.LabelShort + " clinging flat to a letter, and let go of it into their glove. It was addressed to them, by name, in a hand they nearly know, and the stamp was franked with no date, and inside it said only: thinking of you. They have read it a good many times since.");
        }

        static void SpunSugar(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("floss", divers, f, 6f, out who)) return;
            if (who.needs != null && who.needs.food != null) who.needs.food.CurLevel = Mathf.Min(who.needs.food.MaxLevel, who.needs.food.CurLevel + FlossFood * who.needs.food.MaxLevel);
            Joy(who, FlossJoy);
            Say(map, f, who, "*sugar*", new Color(1f, 0.7f, 0.85f),
                "A pink cloud of candyfloss jellies drifted over the drowned fairground and settled round " + who.LabelShort + "'s helmet like a hat, and some of it came in through the valve, and it was sugar: spun pink sugar, the real thing, the way it tastes at the fair when you are small. They are not so hungry, and they are smiling.");
        }

        static void FeedingTime(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("keeper", divers, f, 8f, out who)) return;
            Learn(who, SkillDefOf.Animals, FeedXp);
            Say(map, f, who, "*feeding time*", new Color(0.3f, 0.55f, 0.95f),
                "A keeper wrasse of the drowned menagerie took " + who.LabelShort + " round the cages at feeding time, the way it does every morning, cage by cage: what this one eats and how much, and which ones you must not turn your back on, and which want talking to while they eat. By the end of the row they could have done the round themselves.");
        }

        static void LeftLuggage(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("porter", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Cloth", Rand.RangeInclusive(LinenMin, LinenMax));
            Say(map, f, who, "*left luggage*", new Color(0.6f, 0.2f, 0.25f),
                "The porter crab of the drowned railway station, the big-mouthed maroon jawfish that carries lost things up and down the platforms, came along to " + who.LabelShort + " with a suitcase in its mouth and set it down at their feet. Inside, packed tight and somehow dry, was good folded linen, sheets and shirts and pillowcases, somebody's whole trousseau. The label on the handle has washed off.");
        }
    }
}
