// SPECIES EVENTS, LXXVII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LXXVI): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for the
// four night creatures of stratum life LXXVIII and four older night creatures of the same strata that never had an
// event of their own (the escapologist, the tail lamp glowworm, the lengths mackerel, the window lobster), all late at
// night (ten to two), when the menagerie, the station, the lido and the store are at their emptiest.
//
//  - THE GRAND PARADE (the ringmaster lionfish, the drowned menagerie): one within six cells of a diver, one check in
//    six: it cracks its spines and every creature in the menagerie comes out of its cage and goes round the ring once
//    behind it in a parade (OS_PitThought_GrandParade, +4, a day).
//  - THE BUFFET (the tea trolley crab, the drowned railway station): one within six cells of a diver, one check in six:
//    it brings the diver the last train's buffet, a plate of sandwiches under a glass dome, dry (a simple meal).
//  - THE MEDAL (the midnight swimmer, the drowned lido): one within six cells of a diver, one check in six: after the
//    race it dives to the bottom of the deep end and brings up the gala's lost medals for the winner (gold, MedalMin
//    to MedalMax).
//  - NO SALE (the till crab, the drowned department store): one within six cells of a diver, one check in six: it rings
//    up NO SALE and its drawer opens on a bolt of the haberdashery's cloth (cloth, BoltMin to BoltMax).
//  - THE KEY (the escapologist, the drowned menagerie): one within six cells of a diver, one check in six: it slips out
//    of a cage with the keeper's key hooked on its snout, and turning the lock to put it back the diver sees how locks
//    are made (crafting, LockXp).
//  - THE WAITING ROOM (the tail lamp glowworm, the drowned railway station): one within six cells of a diver, one check
//    in six: its red lamp turns green, and following it the diver finds the waiting room, a fire still in its grate,
//    and dozes on the bench (rest +Doze).
//  - THE LENGTHS (the lengths mackerel, the drowned lido): one within six cells of a diver, one check in six: the diver
//    falls in beside the shoal and swims lengths with them for an hour, and comes out glowing (recreation +Lengths).
//  - THE WINDOW (the window lobster, the drowned department store): one within six cells of a diver, one check in six: it
//    poses beside the diver in the display window among the mannequins, and for a moment the diver is the best-dressed
//    thing in the store (OS_PitThought_WindowDressed, +3, a day).
//
// ErrorOnce 81241779 (81241780 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLXXVII
    {
        public const string Lion = "Fish_Pit_RingmasterLionfish", Trolley = "Fish_Pit_TeaTrolleyCrab", Swimmer = "Fish_Pit_MidnightSwimmer", Till = "Fish_Pit_TillCrab",
            Escape = "Fish_Pit_Escapologist", Lamp = "Fish_Pit_TailLampSnail", Mackerel = "Fish_Pit_LengthsMackerel", Lobster = "Fish_Pit_WindowLobster";
        public const string ParadeThought = "OS_PitThought_GrandParade", WindowThought = "OS_PitThought_WindowDressed";
        public const float LockXp = 300f, Doze = 0.2f, Lengths = 0.3f;
        public const int MedalMin = 2, MedalMax = 4, BoltMin = 15, BoltMax = 30;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1740; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < 22 && hour >= 2) return;                                                     // all of these late at night, ten to two
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Lion, Trolley, Swimmer, Till, Escape, Lamp, Mackerel, Lobster };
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
                if (best[0] != null) Parade(map, best[0], divers);
                if (best[1] != null) Buffet(map, best[1], divers);
                if (best[2] != null) Medal(map, best[2], divers);
                if (best[3] != null) NoSale(map, best[3], divers);
                if (best[4] != null) Key(map, best[4], divers);
                if (best[5] != null) WaitingRoom(map, best[5], divers);
                if (best[6] != null) Swum(map, best[6], divers);
                if (best[7] != null) Window(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LXXVII): " + e, 81241779); }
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

        static void Parade(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("ringmasterlionfish", divers, f, 6f, out who)) return;
            Remember(who, ParadeThought);
            Say(map, f, who, "*the grand parade*", new Color(1f, 0.45f, 0.4f),
                "A ringmaster lionfish cracked its spines once in the middle of the menagerie's ring, and every cage door swung open, and out they came, everything that lives in them, and went round the ring once behind it in a grand parade, in the dark, for nobody but " + who.LabelShort + ", and went back in, and the doors shut.");
        }

        static void Buffet(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("teatrolleycrab", divers, f, 6f, out who)) return;
            Give(map, who.Position, "MealSimple", 1);
            Say(map, f, who, "*the buffet*", new Color(0.85f, 0.65f, 0.4f),
                "A tea trolley crab came along the platform with a plate on its back under a glass dome, and stopped at " + who.LabelShort + "'s feet: the last train's buffet, sandwiches with the crusts on, dry under the glass and somehow fresh. It waited while they were taken, and clattered off.");
        }

        static void Medal(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("midnightswimmer", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Gold", Rand.RangeInclusive(MedalMin, MedalMax));
            Say(map, f, who, "*a medal*", new Color(0.55f, 0.85f, 1f),
                "After the race a midnight swimmer dived straight down through the lid of the deep end, into the air of the pool, and came back up with something in its mouth for the winner: the lido's lost gala medals, gold, on faded ribbons. It laid them at " + who.LabelShort + "'s feet.");
        }

        static void NoSale(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("tillcrab", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Cloth", Rand.RangeInclusive(BoltMin, BoltMax));
            Say(map, f, who, "*NO SALE*", new Color(0.95f, 0.8f, 0.4f),
                "A till crab rang itself up by " + who.LabelShort + ", and the little flag that came up said NO SALE, and its drawer opened on a bolt of the haberdashery's best cloth, rolled tight and dry. Nobody had paid for it. Nobody was going to.");
        }

        static void Key(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("escapologist", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Crafting, LockXp);
            Say(map, f, who, "*a key*", new Color(0.85f, 0.75f, 0.5f),
                "An escapologist slipped out between the bars of a cage with the keeper's big iron key hooked on its keyhole snout and dropped it at " + who.LabelShort + "'s feet, and " + who.LabelShort + ", putting it back in the lock, turned it slowly and watched the wards go round, and understood how a lock is made.");
        }

        static void WaitingRoom(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("taillampsnail", divers, f, 6f, out who)) return;
            if (who.needs != null && who.needs.rest != null) who.needs.rest.CurLevel = Mathf.Min(1f, who.needs.rest.CurLevel + Doze);
            Say(map, f, who, "*the waiting room*", new Color(0.5f, 1f, 0.55f),
                "The red lamp at a glowworm's tail turned green, the way a signal does, and " + who.LabelShort + " followed it along the rails to a door marked WAITING ROOM, and inside there was a fire in the grate, burning in a bubble of air, and a long bench, and they sat down for a moment and dozed, and woke rested, and nobody had come.");
        }

        static void Swum(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("lengthsmackerel", divers, f, 6f, out who)) return;
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + Lengths);
            Say(map, f, who, "*lengths*", new Color(0.4f, 0.8f, 0.7f),
                who.LabelShort + " fell in beside a shoal of lengths mackerel swimming the lido's empty pool and kept their pace, length after length, turning at the tiles when they turned, for an hour, and came out of it glowing, the way you only do after a good swim.");
        }

        static void Window(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("windowlobster", divers, f, 6f, out who)) return;
            Remember(who, WindowThought);
            Say(map, f, who, "*the window*", new Color(0.45f, 0.55f, 1f),
                "A window lobster, blue as the store's best silk, climbed up into the display window beside " + who.LabelShort + " and struck a pose among the mannequins, and " + who.LabelShort + " struck one too, and for a moment, in the window of the drowned department store, they were the best-dressed thing in it.");
        }
    }
}
