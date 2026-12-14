// SPECIES EVENTS, LXVIII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LXVII): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for
// eight night creatures of the natural places with no event of their own, all in the first hours of the night (20 to
// midnight), when the night life has only just come up and is busiest. (Night life replaces day life in the cesspit,
// so only creatures of a night roster can be here at this hour.)
//
//  - HIDE AND SEEK (the bobtail squid, the drowned garden): one within six cells of a diver, one check in six: it dives
//    into the sand at their feet and pops up somewhere else, and again, and again, until they are playing (recreation
//    +SeekJoy).
//  - THE NET (the basket star, the blazing reef): one within six cells of a diver, one check in six: its thousand curling
//    arms open in the current and close on something drifting past, and it lets go of it into the diver's hand: a little
//    jade carving (jade, JadeMin to JadeMax).
//  - THE LURE (the needle angler, the pressing dark): one within six cells of a diver, one check in six: they follow its
//    glittering thread without meaning to, into a side passage, and at the end of it is a lost diver's kit, its seals
//    still good (industrial medicine, MedMin to MedMax).
//  - THE CHAMBERS (the nautilus, the pearl beds): one within six cells of a diver, one check in six: it settles on their
//    palm and they count its chambers through the shell by their lamp, each one the last one grown a little (Intellectual,
//    ChamberXp).
//  - PASSED OVER (the mosasaur, the fossil bed): one within twelve cells of a diver, one check in six: it comes down
//    the bed straight at them, as long as a boat, and looks at them, and goes over them (OS_PitThought_PassedOver,
//    +5, a day).
//  - THE CRUSHER (the European lobster, the ship graveyard): one within six cells of a diver, one check in six: it
//    drags out of its hull a brass thing it has been keeping, and leaves it with them (components, PartsMin to PartsMax).
//  - THE MARROW (the marrow eel, the bone choir): one within six cells of a diver, one check in six: they watch it
//    work a great white bone, cracking and sucking, and learn more about getting the good out of a bone than any
//    cook (Cooking, MarrowXp).
//  - THE STRIKE (the viperfish, the maw): one within six cells of a diver, one check in six: it strikes at a passing
//    fish so fast they only see the after, then does it again, slower, and they see it (Melee, StrikeXp).
//
// ErrorOnce 81241701 (81241702 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLXVIII
    {
        public const string Bobtail = "Fish_Pit_BobtailSquid", Basket = "Fish_Pit_BasketStar", Angler = "Fish_Pit_NeedleAngler", Nautilus = "Fish_Pit_Nautilus",
            Mosasaur = "Fish_Pit_Mosasaur", Lobster = "Fish_Pit_WreckLobster", Marrow = "Fish_Pit_MarrowEel", Viper = "Fish_Pit_Viperfish";
        public const string PassedThought = "OS_PitThought_PassedOver";
        public const float SeekJoy = 0.2f, ChamberXp = 350f, MarrowXp = 300f, StrikeXp = 300f;
        public const int JadeMin = 2, JadeMax = 4, MedMin = 1, MedMax = 2, PartsMin = 1, PartsMax = 2;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 450; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < 20) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Bobtail, Basket, Angler, Nautilus, Mosasaur, Lobster, Marrow, Viper };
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
                if (best[0] != null) HideAndSeek(map, best[0], divers);
                if (best[1] != null) TheNet(map, best[1], divers);
                if (best[2] != null) TheLure(map, best[2], divers);
                if (best[3] != null) Chambers(map, best[3], divers);
                if (best[4] != null) PassedOver(map, best[4], divers);
                if (best[5] != null) Crusher(map, best[5], divers);
                if (best[6] != null) TheMarrow(map, best[6], divers);
                if (best[7] != null) TheStrike(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LXVIII): " + e, 81241701); }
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

        static void HideAndSeek(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("bobtail", divers, f, 6f, out who)) return;
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + SeekJoy);
            Say(map, f, who, "*pop*", new Color(0.6f, 0.75f, 1f),
                "A bobtail squid no bigger than a thumb, round and pink with fins like ears, shot down into the drowned garden's sand at " + who.LabelShort + "'s feet and was gone, and popped up a yard off, and looked at them, and was gone again. " + who.LabelShort.CapitalizeFirst() + " found it under a leaf. Then behind a stone. Then in their own boot-print. They were a long while at it, and both of them seemed to enjoy it.");
        }

        static void TheNet(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("basket", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Jade", Rand.RangeInclusive(JadeMin, JadeMax));
            Say(map, f, who, "*curl*", new Color(0.95f, 0.7f, 0.5f),
                "A basket star on the reef's crest opened its arms into the evening current, five arms forked and forked again into a net of a thousand curling tendrils, and " + who.LabelShort + " watched it close on something green that came tumbling past. The tendrils passed it inward, hand to hand, and then, for no reason, outward again, into " + who.LabelShort + "'s glove. It was a little carving in jade, a fish, worn smooth.");
        }

        static void TheLure(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("angler", divers, f, 6f, out who)) return;
            Give(map, who.Position, "MedicineIndustrial", Rand.RangeInclusive(MedMin, MedMax));
            Say(map, f, who, "*glitter*", new Color(0.7f, 0.85f, 1f),
                "In the pressing dark there was a glittering thread, hanging, moving a little, and " + who.LabelShort + " had followed it some way into a side passage before they knew they were following it. At the end of the thread was a needle angler, all mouth, and behind the angler, wedged in the rock where somebody had left it and not come back, a diver's kit with its seals still good. The angler let them take it. It had eaten whoever it was a long time ago.");
        }

        static void Chambers(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("nautilus", divers, f, 6f, out who)) return;
            if (who.skills != null) who.skills.Learn(SkillDefOf.Intellectual, ChamberXp, true);
            Say(map, f, who, "*hm*", new Color(0.95f, 0.9f, 0.8f),
                "A nautilus rising over the pearl beds sank onto " + who.LabelShort + "'s open palm and stayed there, tentacles curled, and with their lamp behind the shell they could count the chambers through it: thirty-one, each the same shape as the one before and a little bigger, round and round to the one it lives in. " + who.LabelShort.CapitalizeFirst() + " worked out the rule of it before it left, and keeps finding it in other things.");
        }

        static void PassedOver(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("mosasaur", divers, f, 12f, out who)) return;
            Remember(who, PassedThought);
            Say(map, f, who, "*...*", new Color(0.6f, 0.7f, 0.6f),
                "The mosasaur came down the fossil bed in the first hours of the night straight at " + who.LabelShort + ", as long as a boat, jaws a little open, and they had nowhere to go. It looked at them, one eye, from close enough to touch. Then it lifted and went over them, the whole length of it, the tail fin last, and on down the bed. " + who.LabelShort.CapitalizeFirst() + " is not sure why they are alive, and feels very much so.");
        }

        static void Crusher(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("lobster", divers, f, 6f, out who)) return;
            Give(map, who.Position, "ComponentIndustrial", Rand.RangeInclusive(PartsMin, PartsMax));
            Say(map, f, who, "*clack*", new Color(0.4f, 0.5f, 0.8f),
                "A blue-black lobster backed out of its hole in a wreck's hull at dark, dragging something with its crusher claw that clanked: a brass housing, gears inside it, that it had been keeping in there with it as lobsters keep things. It pushed it at " + who.LabelShort + ", clacked its claws twice, and backed into its hole again. The parts inside still turn.");
        }

        static void TheMarrow(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("marrow", divers, f, 6f, out who)) return;
            if (who.skills != null) who.skills.Learn(SkillDefOf.Cooking, MarrowXp, true);
            Say(map, f, who, "*crack*", new Color(1f, 0.85f, 0.8f),
                "A marrow eel came half out of one of the bone choir's great white stones and set to work on a fallen bone beside it while " + who.LabelShort + " watched: cracking it at the one place it would crack, working its head in, sucking, turning it, cracking it again further along. There was nothing left in it when it was done. " + who.LabelShort.CapitalizeFirst() + " has been making stock wrong all their life.");
        }

        static void TheStrike(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("viper", divers, f, 6f, out who)) return;
            if (who.skills != null) who.skills.Learn(SkillDefOf.Melee, StrikeXp, true);
            Say(map, f, who, "*snap*", new Color(0.45f, 0.6f, 1f),
                "In the maw, beside " + who.LabelShort + ", a viperfish struck at a passing fish so fast that all they saw was after: the fish gone, the viperfish's head thrown back on its hinge, its fangs closed outside its own mouth. Then another fish came by, and it struck again, and this time " + who.LabelShort + " was watching for it and saw it all: the wait, the hinge, the lunge from the shoulder, not the jaw. They will hit like that now.");
        }
    }
}
