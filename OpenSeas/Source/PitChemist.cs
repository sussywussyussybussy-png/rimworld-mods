// THE DROWNED CHEMIST'S SHOP (round 890), a stratum below the unbottom. A chemist's shop sunk whole: dark polished boards
// (OS_PitChemistBoards) with pools of coloured light lying on them from the carboys in the window, little wooden drawers
// to the ceiling each with a porcelain label, a brass weighing machine, and here and there a dispensing counter with a
// bell and a pestle and mortar on it (OS_PitFeature_DispensingCounter). By day pill hamsters potter under the counters,
// carboy lacewings hang green in the window and cough-drop dormice sleep on the drawers; at night leech mongooses go
// from jar to jar, pestle kiwis grind at the mortars, and the poison komodo hunts by the coloured light. Very rarely
// the apothecary anteater goes along the drawers, looking for the right one.
// Redesign 26 (9 Dec): these were a crab, a jelly, a snail, a squid, a cuttle, a shark and a whale. The defNames stay.
//  - A REMEDY (round 890). A diver who waits at a dispensing counter (within Reach) BellLooks looks rings the bell,
//    once a dive each (dispensedFor), and is handed across the counter a little blue bottle with a label tied round
//    its neck: one of Remedies, a remedy for something nobody has ever had, one the colony has not been given yet if
//    any (PitLog.remediesGiven). OS_PitRemedy (a tonic, new art) and OS_PitThought_Dispensed (+3).
//  - THE LEECH (round 891). At night a diver who has something bad in their blood (toxic buildup, food poisoning, or
//    any illness that makes them feel sick) and comes within LeechReach of a leech mongoose, once a dive (leeched), has
//    the mongoose fasten on for a moment and draw it out: each such condition loses LeechDraw severity.
//    OS_PitThought_Leeched (+1, and a shudder). A diver with nothing to draw out is left alone and may come back.
//  - GROUND DOWN (round 892). A hunter that comes within PestleReach of a pestle kiwi while a diver is within
//    PestleWatch has the kiwi take its teeth to the mortar, as it does everything, and grind them down blunt: its hunt
//    is over (RecoverFromState) and it will not hunt again this dive (ground; PitChemist.Blunted, per hunter, in
//    PitHunt). Each kiwi grinds once a dive (pestleUsed). ErrorOnce 81224201.
//  - A CLEAR HEAD (round 893). By day a diver with a bad memory on their mind who comes within DropReach of a cough-drop
//    dormouse, once a dive (cleared), breathes the menthol off it and their head clears: the worst bad mood memory they
//    have (not a social one) is gone, and OS_PitThought_ClearHead (+1). A diver with nothing on their mind may come back.
//  - IN A POOL OF COLOUR (round 894). By day a diver who comes within TintReach of a carboy lacewing, once a dive (tinted),
//    is lit right through with its green and keeps the colour for TintTicks (tintedUntil): they look, to anything
//    hunting by the carboys' coloured light, like one more pool of it on the floor, and are seen only TintSight as far
//    (PitChemist.Tinted, per pair, in PitHunt's seen).
//  - THE RIGHT DRAWER (round 895). When a diver comes within WhaleReach of the apothecary anteater, once a dive
//    (rightDrawer), it goes along the wall of drawers looking for the right one for each diver within WhaleReach, and
//    finds it: each of them is given a remedy, a fresh one if any (PitLog.remediesGiven), an OS_PitRemedy, and
//    OS_PitThought_RightDrawer (+4). It is the quickest way through the sixteen.
//  - YOUR WEIGHT AND YOUR FORTUNE (round 896). By day a diver who comes within CardReach of a pill hamster, once a dive
//    (weighed), is brought a little printed card from the weighing machine in the corner: their weight in stones and
//    pounds, and one of Fortunes, which comes true at once (more rest, more recreation, or a remedy in their pocket).
//    OS_PitThought_WeightAndFortune (+2).
//  - THE NIGHT BELL (round 897). At night a tired diver (rest below DraughtTired) who comes within Reach of a dispensing
//    counter, once a dive (draught), is served at the night bell: a sleeping draught in a little glass, which does the
//    work of a night's sleep in a moment, DraughtRest rest. OS_PitThought_SleepingDraught (+2).
//  - THE CARBOYS AT DUSK (round 898). Once a dive (carboyDusk), at DuskHour, when the last of the light goes through
//    the carboys in the window and lies across the whole floor in long bars of colour, every diver on the layer stands
//    in one: red (CarboyNeed recreation), green (CarboyNeed rest) or blue (a calm), and OS_PitThought_CarboyLight,
//    one stage for each colour (+2).
//  - THE LAST PRESCRIPTION (round 899, the shop finished). When the colony has been given all sixteen remedies
//    (PitLog.remediesGiven), the next time a diver is on the layer the bell rings by itself, and the last
//    prescription, written out for somebody who never came to collect it, is handed across the counter at last, to
//    them, because it was always for them. Every hunt on the layer ends; every colonist has
//    OS_PitThought_LastPrescription (+6 there, +3 elsewhere); a letter; and a diver is given one of the carboys from
//    the window, OS_PitCarboy (Building_PitCarboy, new art): every evening at Building_PitCarboy.GlowHour it throws
//    its coloured light across its room, and everyone awake there stands in a colour, as at dusk in the shop
//    (OS_PitThought_CarboyLight; red recreation, green rest, blue a calm). From then on nothing hunts in the shop
//    (PitChemist.Closed, in PitHunt). PitLog.chemistClosed. ErrorOnce 81224202.
//  - Also (round 1516): The Last Prescription can no longer come across the counter at the bell, or out of the right
//    drawer, before the end. The bell and the anteater pick only from the ordinary remedies (Pick, Dispensable), of
//    which there are sixteen again, as the letter always said (Syrup of Squills and Sea Air was added before it); the
//    finale comes when those sixteen are given (Known), and The Last Prescription goes into PitLog.remediesGiven at
//    the finale. Saved lists keep the remedies by name, so an old save that already had The Last Prescription from the
//    bell simply needs the ordinary ones it is missing.
//  - AS REQUIRED (round 1530). The little blue bottles (OS_PitRemedy) were a food nobody would eat but the starving; now
//    a colonist at home can take one ("Take the remedy, as required", CompUseEffect_PitRemedy). The label is one of the
//    remedies the colony has been given (Label). If they have a hangover or food poisoning (Ailments), it turns out to
//    be for exactly that after all, whatever the label says, and it goes; otherwise it is for something they have never
//    had, and they still have not had it, so it must be working. OS_PitThought_TookRemedy (+2, or +4 when it cured
//    something). ErrorOnce 81237430.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitChemist
    {
        public const string Key = "Chemist", CounterDef = "OS_PitFeature_DispensingCounter", Floor = "OS_PitChemistBoards", WhaleDef = "Fish_Pit_ApothecaryWhale";
        public const string RemedyDef = "OS_PitRemedy";
        public const float Reach = 1.5f;
        public const int BellLooks = 2;
        public const string SquidDef = "Fish_Pit_LeechSquid";
        public const float LeechReach = 2f, LeechDraw = 0.3f;
        public const string CuttleDef = "Fish_Pit_PestleCuttle";
        public const float PestleReach = 3f, PestleWatch = 12f;
        public const string SnailDef = "Fish_Pit_CoughDropSnail";
        public const float DropReach = 1.5f;
        public const string JellyDef = "Fish_Pit_CarboyJelly";
        public const float TintReach = 2f, TintSight = 0.5f;
        public const int TintTicks = 30000;
        public const float WhaleReach = 6f;
        public const string CrabDef = "Fish_Pit_PillCrab";
        public const float CardReach = 1.5f, FortuneRest = 0.3f, FortuneJoy = 0.3f;
        public const float DraughtTired = 0.35f, DraughtRest = 0.5f;
        public const int DuskHour = 18;
        public const float CarboyNeed = 0.3f;
        public const string HomeCarboyDef = "OS_PitCarboy";

        // "fortune|what comes true": 0 rest, 1 recreation, 2 a remedy.
        public static readonly string[] Fortunes =
        {
            "You will sleep tonight as you have not slept since you were small.|0",
            "A weight will be lifted from you. Not this one.|0",
            "Rest is coming, and it is closer than you think.|0",
            "Something will make you laugh when you least expect it.|1",
            "You have a cheerful nature and should indulge it.|1",
            "Good company will find you before the day is out.|1",
            "Look in your pocket.|2",
            "What you need is already on its way to you.|2",
        };

        // "name|what it is for": sixteen remedies for things nobody has ever had.
        public static readonly string[] Remedies =
        {
            "Dr Halloran's Drops|for the feeling that you have left something switched on, somewhere, years ago",
            "Tincture of Low Tide|for dreaming you are late for something under the sea",
            "The Mariner's Linctus|for a cough you have not caught yet",
            "Essence of Sunday Afternoon|for Monday mornings, taken the night before",
            "Compound Syrup of Figs and Regret|for things you nearly said",
            "Miss Ashby's Restorative|for a heart that has been left out in the rain",
            "Spirit of Hartshorn and Hush|for hearing your own name called in an empty room",
            "The Grey Powders|for being the second person to think of something",
            "Oil of Long Ago|for not remembering the tune, only that there was one",
            "Elixir of the Right Word|for having it on the tip of your tongue",
            "Gentian Bitters No. 9|for a sweet tooth that will not stop",
            "Paregoric of Pebbles|for the weight in your pocket you cannot find",
            "Balm of Being Missed|for when nobody has written",
            "The Cure for Hiccups|which is the only one anybody has ever asked for, and it works",
            "Smelling Salts of the Deep|for fainting at the sight of the sea",
            "Syrup of Squills and Sea Air|for missing somewhere you have never been",
            "The Last Prescription|written out for somebody who never came to collect it",
        };
        public static string Remedy(int i) { string s = Remedies[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string For(int i) { string s = Remedies[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The Last Prescription (the last of Remedies) is only handed over at the end; the bell gives the other sixteen (round 1516).
        public static int Dispensable { get { return Remedies.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Dispensable; i++) if (log.remediesGiven.Contains(Remedy(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.chemistClosed && Known(fin) >= Dispensable) { LastPrescription(map, fin); return; }
            Leech(map, mem);
            GroundDown(map, mem);
            ClearHead(map, mem);
            Tint(map, mem);
            if (!mem.rightDrawer) RightDrawer(map, mem);
            if (!mem.carboyDusk) Dusk(map, mem);
            Fortune(map, mem);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(CounterDef);
            if (def == null) return;
            List<Thing> counters = map.listerThings.ThingsOfDef(def);
            if (counters.Count == 0) return;
            NightBell(map, mem, counters);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.dispensedFor.Contains(p.thingIDNumber)) continue;
                Thing c = Near(counters, p.Position, Reach);
                if (c == null) { mem.dispenseNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.dispenseNear.TryGetValue(p.thingIDNumber, out n);
                mem.dispenseNear[p.thingIDNumber] = ++n;
                if (n < BellLooks) { MoteMaker.ThrowText(c.DrawPos, map, "*ting*", 3f); continue; }
                mem.dispenseNear.Remove(p.thingIDNumber);
                mem.dispensedFor.Add(p.thingIDNumber);
                Dispense(p, c, map);
            }
        }

        // ---------------------------------------------------------------- the last prescription (round 899)
        static void LastPrescription(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.chemistClosed = true;
            if (!log.remediesGiven.Contains(Remedy(Remedies.Length - 1))) log.remediesGiven.Add(Remedy(Remedies.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitChemist.LastPrescription: " + e, 81224202); } catch { } }
            }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastPrescription", c.Map == map ? 1 : 0);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomeCarboyDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            var names = new List<string>();
            foreach (Pawn p in there) names.Add(p.LabelShort);
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            MoteMaker.ThrowText(by.DrawPos, map, "*the last prescription*", 6f);
            Find.LetterStack.ReceiveLetter("The last prescription", col + " has been given every remedy the drowned chemist's shop had in its drawers now, all sixteen of them, from Dr Halloran's Drops to the Cure for Hiccups, for complaints nobody has ever had.\n\nAnd the shop knew. When " + string.Join(", ", names.ToArray()) + " came in, the bell on the counter rang by itself, once, and the drawers slid shut one after another all the way up the wall, until there was only one open, at the very top, and out of it came an envelope, yellow with age, which had been waiting there for somebody since the shop went under, with a name on the front that nobody could read.\n\nIt was the last prescription. It was for " + by.LabelShort + ". It had always been for them. What it said is between them and the shop; but they read it twice, and folded it up small, and put it away somewhere safe, and they have looked better ever since.\n\nThe pill hamsters came out from under the counter to see it collected at last, and the carboy lacewings hung still in the window, and the poison komodo lay along the floor in the green light with its tongue in.\n\nThen the carboys in the window went out, one by one, all but one, and somebody, nobody, lifted it down and put it in " + by.LabelShort + "'s arms.\n\nAt home, every evening, it throws its coloured light across the room it is in.\n\nThe shop is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.chemistClosed;
        }

        // ---------------------------------------------------------------- the carboys at dusk (round 898)
        static void Dusk(Map map, PitMapMemory mem)
        {
            if (GenLocalDate.HourOfDay(map) != DuskHour) return;
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Dead) there.Add(p);
            if (there.Count == 0) return;
            mem.carboyDusk = true;
            string[] colour = { "red", "green", "blue" };
            var told = new List<string>();
            foreach (Pawn p in there)
            {
                int c = Rand.Range(0, 3);
                if (c == 0 && p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += CarboyNeed;
                else if (c == 1 && p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel += CarboyNeed;
                PitThoughts.Give(p, "OS_PitThought_CarboyLight", c);
                told.Add(p.LabelShort + " in the " + colour[c]);
            }
            Messages.Message("The last of the light went through the carboys in the window of the drowned chemist's shop, as it does at this hour, and lay across the whole floor in long bars of colour, red and green and blue, and everyone stood still in whichever one they were in: " + string.Join(", ", told.ToArray()) + ". The red makes you laugh; the green makes you rest; the blue makes you quiet. Then it was dark.", new LookTargets(there[0]), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the night bell (round 897)
        static void NightBell(Map map, PitMapMemory mem, List<Thing> counters)
        {
            if (!PitBiomes.NightNow()) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.draught.Contains(p.thingIDNumber) || p.needs == null || p.needs.rest == null || p.needs.rest.CurLevel >= DraughtTired) continue;
                Thing c = Near(counters, p.Position, Reach);
                if (c == null) continue;
                mem.draught.Add(p.thingIDNumber);
                p.needs.rest.CurLevel += DraughtRest;
                PitThoughts.Give(p, "OS_PitThought_SleepingDraught");
                MoteMaker.ThrowText(c.DrawPos, map, "*night bell*", 4f);
                Messages.Message(p.LabelShort + " was so tired by the time they came to the counter of the drowned chemist's shop in the dark that they leaned on the night bell without meaning to, and a little glass came across the counter with something in it that smelled of camomile and the bottom of the sea. They drank it standing up, and for a moment they were asleep, deeply, a whole night of it, and then they were awake again and quite rested, and the glass was gone.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- your weight and your fortune (round 896)
        static void Fortune(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> crabs = PitLido.Alive(map, CrabDef);
            if (crabs.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.weighed.Contains(p.thingIDNumber)) continue;
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, CardReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                mem.weighed.Add(p.thingIDNumber);
                string f = Fortunes.RandomElement();
                int k = f.IndexOf('|');
                int what = k < 0 ? 1 : (int)(f[k + 1] - '0');
                if (k >= 0) f = f.Substring(0, k);
                if (what == 0 && p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel += FortuneRest;
                else if (what == 1 && p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += FortuneJoy;
                else if (what == 2)
                {
                    ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(RemedyDef);
                    if (td != null)
                    {
                        Thing t = ThingMaker.MakeThing(td);
                        if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
                    }
                }
                float kg = p.GetStatValue(StatDefOf.Mass);
                int lb = Mathf.RoundToInt(kg * 2.2046f);
                PitThoughts.Give(p, "OS_PitThought_WeightAndFortune");
                MoteMaker.ThrowText(c.DrawPos, map, "*a card*", 4f);
                Messages.Message("A pill hamster came out from under the counter of the drowned chemist's shop holding up a little printed card in its paws, the kind the brass weighing machine in the corner gives out for a penny, and gave it to " + p.LabelShort + ", though nobody had stood on the machine. On one side: " + (lb / 14) + " stone " + (lb % 14) + " lb. On the other: \"" + f + "\" It came true at once.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the right drawer (round 895)
        static void RightDrawer(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                var near = new List<Pawn>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) near.Add(p);
                if (near.Count == 0) continue;
                mem.rightDrawer = true;
                PitLog log = PitLog.Get;
                ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(RemedyDef);
                var given = new List<string>();
                int fresh = 0;
                foreach (Pawn p in near)
                {
                    int i = Pick();
                    if (log != null && !log.remediesGiven.Contains(Remedy(i))) { log.remediesGiven.Add(Remedy(i)); fresh++; }
                    if (td != null)
                    {
                        Thing t = ThingMaker.MakeThing(td);
                        if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
                    }
                    PitThoughts.Give(p, "OS_PitThought_RightDrawer");
                    given.Add(Remedy(i) + " for " + p.LabelShort);
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*the right drawer*", 6f);
                Messages.Message("The apothecary anteater came along the wall of little drawers in the drowned chemist's shop, slowly, reading the porcelain labels one by one with its small pale eye, the way it has been doing since the shop went under; and stopped; and nosed open the right drawer with its long nose, and another, and another: " + string.Join("; ", given.ToArray()) + "." + (fresh > 0 && log != null ? " (" + Known(log) + " of " + Dispensable + " remedies.)" : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- in a pool of colour (round 894)
        static void Tint(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> jellies = PitLido.Alive(map, JellyDef);
            if (jellies.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.tinted.Contains(p.thingIDNumber)) continue;
                Pawn j = null;
                for (int i = 0; i < jellies.Count; i++) if (jellies[i].Position.InHorDistOf(p.Position, TintReach)) { j = jellies[i]; break; }
                if (j == null) continue;
                mem.tinted.Add(p.thingIDNumber);
                mem.tintedUntil[p.thingIDNumber] = Find.TickManager.TicksGame + TintTicks;
                MoteMaker.ThrowText(p.DrawPos, map, "*green*", 4f);
                Messages.Message("A carboy lacewing fluttered down through the drowned chemist's shop and hung for a moment right in front of " + p.LabelShort + ", and its green light went straight through them, as it goes through the water in the carboys, and stayed there. They are green now, faintly, all over, like a pool of the carboys' light on the floor, and will be until tomorrow. Anything that hunts by that light will take them for one more pool of it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public static bool Tinted(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int until;
            return mem != null && mem.tintedUntil.TryGetValue(d.thingIDNumber, out until) && Find.TickManager.TicksGame < until;
        }

        // ---------------------------------------------------------------- a clear head (round 893)
        static void ClearHead(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> snails = PitLido.Alive(map, SnailDef);
            if (snails.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.cleared.Contains(p.thingIDNumber) || p.needs == null || p.needs.mood == null) continue;
                Pawn s = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, DropReach)) { s = snails[i]; break; }
                if (s == null) continue;
                MemoryThoughtHandler mh = p.needs.mood.thoughts.memories;
                Thought_Memory worst = null;
                float least = 0f;
                foreach (Thought_Memory m in mh.Memories)
                {
                    if (m is Thought_MemorySocial) continue;
                    float o = m.MoodOffset();
                    if (o < least) { least = o; worst = m; }
                }
                if (worst == null) continue;
                mem.cleared.Add(p.thingIDNumber);
                string what = worst.LabelCap;
                mh.RemoveMemory(worst);
                PitThoughts.Give(p, "OS_PitThought_ClearHead");
                MoteMaker.ThrowText(s.DrawPos, map, "*menthol*", 4f);
                Messages.Message(p.LabelShort + " bent down by a cough-drop dormouse asleep on the drawers of the drowned chemist's shop and breathed in, without meaning to, and the menthol went up behind their eyes, sharp and cold and clean, and their head cleared. They cannot now remember what it was that was bothering them (it was \"" + what + "\").", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- ground down (round 892)
        static bool Hunting(Pawn f)
        {
            return f != null && !f.Dead && !f.Downed && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
        }

        static void GroundDown(Map map, PitMapMemory mem)
        {
            List<Pawn> cuttles = PitLido.Alive(map, CuttleDef);
            if (cuttles.Count == 0) return;
            List<Pawn> hunters = null;
            foreach (Pawn c in cuttles)
            {
                if (mem.pestleUsed.Contains(c.thingIDNumber)) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
                    if (hunters.Count == 0) return;
                }
                Pawn f = null;
                for (int i = 0; i < hunters.Count; i++) if (hunters[i].Position.InHorDistOf(c.Position, PestleReach)) { f = hunters[i]; break; }
                if (f == null) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(c.Position, PestleWatch)) { d = p; break; }
                if (d == null) continue;
                mem.pestleUsed.Add(c.thingIDNumber);
                if (!mem.ground.Contains(f.thingIDNumber)) mem.ground.Add(f.thingIDNumber);
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitChemist.GroundDown: " + e, 81224201); } catch { } }
                hunters.Remove(f);
                MoteMaker.ThrowText(c.DrawPos, map, "*grind, grind*", 5f);
                Messages.Message("A pestle kiwi caught hold of " + f.LabelShort + " as it came for " + d.LabelShort + " through the drowned chemist's shop, and took its teeth to the mortar, as it takes everything, and went round and round with them, grind, grind, until they were ground down blunt as a row of pills. It went off into the dark with its mouth shut, and it will not be hunting anything again tonight.", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public static bool Blunted(Pawn f, Map map)
        {
            if (f == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && mem.ground.Contains(f.thingIDNumber);
        }

        // ---------------------------------------------------------------- the leech (round 891)
        static bool InTheBlood(Hediff h)
        {
            if (h == null || h.def == null || h is Hediff_Injury || h is Hediff_MissingPart || h.Severity <= 0f) return false;
            return h.def == HediffDefOf.ToxicBuildup || h.def == HediffDefOf.FoodPoisoning || (h.def.isBad && h.def.makesSickThought);
        }

        static void Leech(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> squids = PitLido.Alive(map, SquidDef);
            if (squids.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (mem.leeched.Contains(p.thingIDNumber) || p.health == null || p.health.hediffSet == null) continue;
                Pawn s = null;
                for (int i = 0; i < squids.Count; i++) if (squids[i].Position.InHorDistOf(p.Position, LeechReach)) { s = squids[i]; break; }
                if (s == null) continue;
                var bad = new List<Hediff>();
                foreach (Hediff h in p.health.hediffSet.hediffs) if (InTheBlood(h)) bad.Add(h);
                if (bad.Count == 0) continue;
                mem.leeched.Add(p.thingIDNumber);
                var names = new List<string>();
                foreach (Hediff h in bad)
                {
                    names.Add(h.LabelBase);
                    h.Severity -= LeechDraw;
                }
                PitThoughts.Give(p, "OS_PitThought_Leeched");
                MoteMaker.ThrowText(s.DrawPos, map, "*shlup*", 4f);
                Messages.Message("A leech mongoose came across the dark of the drowned chemist's shop to " + p.LabelShort + ", quick and low, and fastened on their arm for a moment, quite gently, the way the old chemists' leeches did, and let go, and went away licking its lips, none the worse; and they felt the " + string.Join(", ", names.ToArray()) + " go out of them with it, some of the way.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- a remedy (round 890)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Dispensable; i++) if (log == null || !log.remediesGiven.Contains(Remedy(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Dispensable);
        }

        static void Dispense(Pawn p, Thing counter, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.remediesGiven.Contains(Remedy(i));
            if (isNew) log.remediesGiven.Add(Remedy(i));
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(RemedyDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            PitThoughts.Give(p, "OS_PitThought_Dispensed");
            MoteMaker.ThrowText(counter.DrawPos, map, "*" + Remedy(i) + "*", 4f);
            Messages.Message(p.LabelShort + " rang the bell on the counter of the drowned chemist's shop, ting, and after a while one of the little drawers behind the counter slid open by itself, and then another, and the pestle went round in the mortar, and a little blue bottle came across the counter with a label tied round its neck in faded copperplate: " + Remedy(i) + ", " + For(i) + ". To be taken as required." + (isNew ? " (" + Known(log) + " of " + Dispensable + " remedies.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // A drowned remedy taken at home, as required (round 1530).
    public class CompUseEffect_PitRemedy : CompUseEffect
    {
        // What the remedy turns out to be for after all, if the colonist has it.
        static readonly string[] Ailments = { "Hangover", "FoodPoisoning" };

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                Map map = usedBy.MapHeld;
                int i = Label();
                Hediff cured = null;
                if (usedBy.health != null && usedBy.health.hediffSet != null)
                {
                    foreach (Hediff h in usedBy.health.hediffSet.hediffs)
                    {
                        if (h == null || h.def == null || Array.IndexOf(Ailments, h.def.defName) < 0) continue;
                        cured = h;
                        break;
                    }
                }
                string what = cured != null ? cured.LabelBase : null;
                if (cured != null) usedBy.health.RemoveHediff(cured);
                if (parent.stackCount > 1) parent.SplitOff(1).Destroy(DestroyMode.Vanish); else parent.Destroy(DestroyMode.Vanish);
                PitThoughts.Give(usedBy, "OS_PitThought_TookRemedy", cured != null ? 1 : 0);
                if (map != null) MoteMaker.ThrowText(usedBy.DrawPos, map, "*as required*", 3.5f);
                string label = PitChemist.Remedy(i) + ", " + PitChemist.For(i);
                Messages.Message(usedBy.LabelShort + " took one of the little blue bottles from the drowned chemist's shop, as required. The label said " + label + "." + (what != null ? " It turned out to be for " + what + " after all, whatever the label said, and the " + what + " went, quietly, as if it had been asked to leave." : " They have never had that, and they still have not had it, so it must be working."), new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] taking a drowned remedy: " + e, 81237430); } catch { } }
        }

        // One of the ordinary remedies the colony has been given, if any; else any ordinary one.
        static int Label()
        {
            PitLog log = PitLog.Get;
            var had = new List<int>();
            for (int i = 0; i < PitChemist.Dispensable; i++) if (log != null && log.remediesGiven.Contains(PitChemist.Remedy(i))) had.Add(i);
            return had.Count > 0 ? had.RandomElement() : Rand.Range(0, PitChemist.Dispensable);
        }
    }

    // One of the chemist's carboys, at home (round 899): every evening at GlowHour it throws its colours across its room.
    public class Building_PitCarboy : Building
    {
        public const int GlowHour = 18;
        int lastDay = -1, evenings;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osCarboyDay", -1);
            Scribe_Values.Look(ref evenings, "osCarboyEvenings", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != GlowHour) return;
                lastDay = day;
                evenings++;
                MoteMaker.ThrowText(DrawPos, Map, "*red, green, blue*", 4f);
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                string[] colour = { "red", "green", "blue" };
                var there = new List<string>();
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    int c = Rand.Range(0, 3);
                    if (c == 0 && p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += PitChemist.CarboyNeed;
                    else if (c == 1 && p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel += PitChemist.CarboyNeed;
                    PitThoughts.Give(p, "OS_PitThought_CarboyLight", c);
                    there.Add(p.LabelShort + " in the " + colour[c]);
                }
                if (there.Count > 0) Messages.Message("The carboy from the drowned chemist's shop caught the last of the light, as it does every evening, and threw it across the room in long bars of colour: " + string.Join(", ", there.ToArray()) + ".", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the chemist's carboy: " + e, 81237005); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Remedies from the drowned chemist's shop: " + PitChemist.Known(log) + " of " + PitChemist.Dispensable + "\nEvenings it has glowed: " + evenings;
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
