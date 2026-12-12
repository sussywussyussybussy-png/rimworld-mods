// THE DROWNED CLOCKWORKS (round 660), a stratum below the unbottom. The inside of a clock the size of a cathedral:
// brass wheels turning overhead, escapements, mainsprings in rows (OS_PitFeature_Mainspring), a pendulum somewhere in
// the dark. By day cog limpets circle the wheels, tick fireflies click in time and a pendulum sea lily swings; at night cuckoo toadfish
// come out on the hour, hourglass peanut worms crawl, and the ratchet mantis hunts (the night roster). Every 250 ticks on a
// cesspit layer, from PitHunt:
//  - WINDING THE CLOCK. A diver standing at a mainspring (within a step and a half) winds it, a look at a time, and
//    learns a little Crafting doing it. The winding adds up for the whole layer (PitMapMemory.wound); at sixteen looks
//    (about an hour and a half of winding, shared between however many are at it) the clock strikes, and while it
//    strikes time stops: every creature on the layer, hunters included, is held where it is for an hour (stunned), and
//    the divers, who are not, feel it ("the clock struck and time stopped", +3 for a day). A letter the first time,
//    a message after. Three strikes a dive (PitMapMemory.strikes), and then the spring will take no more.
//  - THE CUCKOOS. At night, on the hour, every cuckoo toadfish on the layer pops out and calls (PitMapMemory.cuckooHour).
//  - THE GRANDFATHER'S WATCH (round 661, CompUseEffect_PitPocketWatch). Inside the grandfather, butchered, is a gold
//    pocket watch he swallowed long ago, still going (OS_PitPocketWatch, PitKeepsakes; and a little gold). Wound and
//    clicked shut at home, once, it stops time on that map: everything hostile there is held where it stands for about
//    an hour (stunned), and the colonists, who are not, feel it. Then it stops for good, and is only a lovely old watch
//    (it is not used up: it keeps its value, but will not stop time again; CompPitPocketWatch.spent).
//  - THE GRANDFATHER, ALIVE (round 662, Grandfather). While the grandfather is on the layer, alive, a diver who comes
//    within three steps of him: if they carry a stopped watch of his (CompPitPocketWatch.spent), he takes it, opens it,
//    turns something inside with one claw, and hands it back going again (it will stop time once more); otherwise, if
//    the clock has struck this dive (somebody wound it: he approves), he gives them his own watch, once a dive
//    (PitMapMemory.grandfatherGave): the watch without the butchering.
//  - HOURGLASS SAND (round 663, CompUseEffect_PitHourglassSand). The hourglass peanut worm's shell, butchered, holds a pinch
//    of pale sand, two pinches a snail (OS_PitHourglassSand, PitKeepsakes). A wounded colonist, anywhere (at home or
//    down a dive), can pour one out and the last hour unhappens for them: every injury less than an hour old is gone
//    (Hediff.ageTicks under 2500), scars and older wounds untouched. It can be used only by someone with such a wound.
//  - THE GREAT HOURGLASS (round 664, Building_PitHourglass). Ten pinches of hourglass sand and some steel build a great
//    hourglass at home (OS_PitHourglass, Misc, once the cesspit is known), brass-framed, taller than a colonist. Its
//    command turns it over: the last hour unhappens for every colonist on the map (wounds under an hour old gone), and
//    then the sand must run through, fifteen days, before it can be turned again (Building_PitHourglass.turned).
//    DURING A RAID (round 1408, Raiders): the hour unhappens for the raiders too. Every hostile on the map that came
//    with a raid (has a Lord) loses its own wounds under an hour old, and has forgotten where it was going: it stands
//    about for Forget ticks (stunned), looking round, before it remembers.
//  - UNDER THE PENDULUM (round 665, Pendulum). By day, a diver who stands within two and a half steps of a pendulum sea lily
//    as it swings, three looks running, is mesmerised: they sleep on their feet for what feels like a second, and
//    wake fully rested ("slept under the pendulum", +3), and a message says they lost an hour somewhere. Once a dive
//    (PitMapMemory.mesmerised; the count, swung, resets if they step away).
//  - CLICK, CLICK, CLICK. At night a ratchet mantis that is hunting clicks as it comes (a mote now and then), so a diver
//    can hear it coming.
//  - A TICK FIREFLY TIMER (round 666, OnTime). A tick firefly's shell, butchered, goes on clicking once a second, exactly
//    (OS_PitTickTimer, PitKeepsakes): a kitchen timer. One in reach of a sushi bar (its stock radius) and every dish
//    comes out exactly on time: a little better review. And if the grandfather's watch is there too, still going, the
//    bar keeps the drowned clockworks' own time: better still.
//  - WINDING BACKWARDS (round 667, Unwind). By night the ratchet will not hold: a diver at a mainspring winds the
//    clockworks backwards instead (PitMapMemory.unwound, its own count), and the cuckoo toadfishs call backwards while it
//    is being done ("!ookcuc"). At eight looks the night runs back to before anything noticed the divers: every creature
//    on the layer that was hunting forgets it was, and goes about its business (its hunt given up), and the winding
//    forward is lost too (wound back to nothing). Twice a dive (unwinds). A message.
//  - THE EVENING AGAIN (round 1603, EveningAgain). The second winding back of a dive goes past dusk: for two hours it is
//    the evening before on the layer (PitMapMemory.eveningUntil; CesspitFish.For gives the day roster), the night's life
//    has not come up yet (it vanishes), the clock winds forward again, and the divers have "the evening again" (+3).
//  - THE MUSIC BOX (round 668, Building_PitMusicBox). A cog limpet, butchered, leaves two brass cogs (OS_PitCog,
//    PitKeepsakes). Six cogs, a tick firefly timer and some wood build a music box at home (OS_PitMusicBox, Joy, once the
//    cesspit is known). Its command winds it: it plays for a day (it says how long is left), and every colonist awake
//    within seven steps hears it ("a music box playing", +2), and if anyone in the colony has sung with the diva
//    (PitLog.duet), it plays her song instead ("heard the diva's song", +3).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitClock
    {
        public const string WatchDef = "OS_PitPocketWatch", SandDef = "OS_PitHourglassSand";
        public const int Hour = 2500;
        public const string TimerDef = "OS_PitTickTimer";
        public const string CogDef = "OS_PitCog", MusicBoxDef = "OS_PitMusicBox";

        // a tick firefly timer, and perhaps the grandfather's watch, at the sushi bar (round 666)
        public static float OnTime(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef timer = DefDatabase<ThingDef>.GetNamedSilentFail(TimerDef), watch = DefDatabase<ThingDef>.GetNamedSilentFail(WatchDef);
            if (timer == null || !Near(bar, timer, false)) return 0f;
            if (watch != null && Near(bar, watch, true))
            {
                why += ", and the bar kept the drowned clockworks' own time: every dish came out on the tick of a gold watch nobody could match";
                return 0.3f;
            }
            why += ", and every dish came out exactly on time, to the click of a crab's shell";
            return 0.15f;
        }

        static bool Near(Building_SushiBar bar, ThingDef def, bool going)
        {
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                if (going) { CompPitPocketWatch w = all[i].TryGetComp<CompPitPocketWatch>(); if (w != null && w.spent) continue; }
                return true;
            }
            return false;
        }
        public const string HourglassDef = "OS_PitHourglass";
        public const string Key = "Clock", SpringDef = "OS_PitFeature_Mainspring", CuckooDef = "Fish_Pit_CuckooEel";
        public const float Reach = 1.9f;
        public const int Wind = 16, MaxStrikes = 3, Held = 2500;

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            Cuckoos(map, mem);
            try { Grandfather(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the grandfather: " + e, 81224055); }
            try { Pendulum(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] under the pendulum: " + e, 81224058); }
            bool night = PitBiomes.NightNow() && !Evening(map);
            try { EveningEnds(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the evening again: " + e, 81237790); }
            if (!night && mem.strikes >= MaxStrikes) return;
            if (night && mem.unwinds >= MaxUnwinds) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(SpringDef);
            if (def == null) return;
            List<Thing> springs = map.listerThings.ThingsOfDef(def);
            if (springs.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Thing at = null;
                for (int i = 0; i < springs.Count; i++) if (springs[i].Position.InHorDistOf(p.Position, Reach)) { at = springs[i]; break; }
                if (at == null) continue;
                if (night)
                {
                    mem.unwound++;
                    if (Rand.Chance(0.4f)) MoteMaker.ThrowText(p.DrawPos, map, "*winds back*", 2f);
                    if (mem.unwound >= Unwinding) { Unwind(map, mem, p); return; }
                    continue;
                }
                mem.wound++;
                if (p.skills != null) p.skills.Learn(SkillDefOf.Crafting, 100f, true);
                if (Rand.Chance(0.4f)) MoteMaker.ThrowText(p.DrawPos, map, "*winds*", 2f);
                if (!mem.toldWinding)
                {
                    mem.toldWinding = true;
                    Messages.Message(p.LabelShort + " has taken hold of the key standing up out of a mainspring, and turned it, and it has turned, with a deep click that everything on the layer seems to hear. The drowned clockworks are being wound.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                }
                if (mem.wound >= Wind) { Strike(map, mem, p); return; }
            }
        }

        public const int Unwinding = 8, MaxUnwinds = 2;

        // the night runs back to before anything noticed the divers (round 667)
        static void Unwind(Map map, PitMapMemory mem, Pawn winder)
        {
            mem.unwound = 0;
            mem.unwinds++;
            mem.wound = 0;
            int calmed = 0;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.mindState == null || f.mindState.mentalStateHandler == null) continue;
                if (f.MentalStateDef != MentalStateDefOf.Manhunter && f.MentalStateDef != MentalStateDefOf.ManhunterPermanent) continue;
                f.mindState.mentalStateHandler.CurState.RecoverFromState();
                calmed++;
            }
            MoteMaker.ThrowText(winder.DrawPos, map, "*the night runs back*", 4f);
            if (mem.unwinds >= MaxUnwinds)
            {
                try { if (EveningAgain(map, mem, winder)) return; }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the evening again: " + e, 81237791); }
            }
            Messages.Message(winder.LabelShort + " has wound the drowned clockworks backwards, against the ratchet, and the night has run back to before anything noticed the divers. " + (calmed == 0 ? "Nothing was hunting them; now nothing remembers they came." : calmed + (calmed == 1 ? " thing that was hunting has" : " things that were hunting have") + " forgotten all about it.") + " The clock's winding is gone too." + (mem.unwinds >= MaxUnwinds ? " It will not wind back again this dive." : ""), new LookTargets(winder), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE EVENING AGAIN (round 1603). The second winding back of a dive (the last the ratchet allows) runs so far back
        // that it goes past dusk: on the clockworks layer it is the evening before again, for EveningHours hours
        // (PitMapMemory.eveningUntil). The night's life was never here yet: every creature of the night roster that is not
        // downed, kept or the rare visitor goes (vanishes), and the layer's roster is the day's again (CesspitFish.For asks
        // Evening), so the day's life comes back in its own time, the clock winds forward again and may strike, and the
        // pendulum swings. The divers have "the evening again" (+3). When the hours are up, night comes down again,
        // and a message says so. Once a dive at most (it needs both unwindings).
        public const int EveningHours = 2;

        public static bool Evening(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && mem.eveningUntil > Find.TickManager.TicksGame;
        }

        static bool EveningAgain(Map map, PitMapMemory mem, Pawn winder)
        {
            PitBiome b = PitBiomes.Named(Key);
            string[] dark = PitBiomes.Roster(b, true), light = PitBiomes.Roster(b, false);
            if (dark == null) return false;
            mem.eveningUntil = Find.TickManager.TicksGame + EveningHours * Hour;
            string rare = PitBiomes.RareNow(map);
            int gone = 0;
            var all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            foreach (Pawn x in all)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Faction != null || f.Fish == null) continue;
                string n = f.Fish.defName;
                if (n == rare || n == GrandfatherDef || Array.IndexOf(dark, n) < 0 || (light != null && Array.IndexOf(light, n) >= 0)) continue;
                if (map.designationManager.DesignationOn(f, DesignationDefOf.Hunt) != null) continue;
                if (gone < 5) MoteMaker.ThrowText(f.DrawPos, map, "*not yet*", 2.5f);
                f.Destroy(DestroyMode.Vanish);
                gone++;
            }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) PitThoughts.Give(p, "OS_PitThought_EveningAgain");
            Find.LetterStack.ReceiveLetter("The evening again",
                winder.LabelShort + " has gone on winding the drowned clockworks backwards, against the ratchet, further than anyone should, and the night has run all the way back past dusk. It is the evening before again down here: the water has a little of the day's last light in it, the hands overhead stand at a quarter to eight, and "
                + (gone == 0 ? "nothing of the night had come up yet anyway." : gone + (gone == 1 ? " creature of the night has" : " creatures of the night have") + " simply not come up yet.")
                + " The day's life will be about again soon, and the clock can be wound forward.\n\nIt will not last. In about " + EveningHours + " hours the night will come down again, the way it did the first time.",
                LetterDefOf.PositiveEvent, new LookTargets(winder));
            return true;
        }

        static void EveningEnds(Map map, PitMapMemory mem)
        {
            if (mem.eveningUntil <= 0 || mem.eveningUntil > Find.TickManager.TicksGame) return;
            mem.eveningUntil = 0;
            if (!PitBiomes.NightNow() || map.mapPawns.FreeColonistsSpawnedCount == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) { MoteMaker.ThrowText(p.DrawPos, map, "*dusk*", 2.5f); break; }
            Messages.Message("The borrowed evening in the drowned clockworks is over: the hands overhead have come round to eight again, the last of the light has gone out of the water, and the night's life is coming up for the second time. Some of it hunts.", MessageTypeDefOf.NeutralEvent, false);
        }

        // the clock strikes, and while it strikes nothing else moves
        static void Strike(Map map, PitMapMemory mem, Pawn winder)
        {
            mem.wound = 0;
            mem.strikes++;
            int held = 0;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.stances == null || f.stances.stunner == null) continue;
                f.stances.stunner.StunFor(Held, null, false, false, false);
                held++;
            }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) PitThoughts.Give(p, "OS_PitThought_TimeStopped");
            MoteMaker.ThrowText(winder.DrawPos, map, "BONG", 5f);
            string left = mem.strikes >= MaxStrikes ? " The spring is wound as tight as it will go now; it will take no more this dive." : "";
            if (mem.strikes >= MaxStrikes && Follows(map)) left += " Somewhere in the works the grandfather has lifted his old head and is looking at the divers, as if he had been waiting a long time for somebody to do that properly.";
            if (mem.strikes == 1)
                Find.LetterStack.ReceiveLetter("The clock strikes", "The drowned clockworks have been wound enough, and the clock has struck, once, a sound so deep the divers felt it in their teeth rather than heard it. And while it strikes, time has stopped: every creature on the layer, " + held + " of them, the hunters too, is hanging still in the water where it was, mid-swim, mouths open, and the bubbles are standing still. Only the divers can move.\n\nIt will last about an hour. Wind it again and it will strike again." + left, LetterDefOf.PositiveEvent, new LookTargets(winder));
            else
                Messages.Message("The drowned clock has struck again, and time has stopped for everything on the layer but the divers, for about an hour." + left, new LookTargets(winder), MessageTypeDefOf.PositiveEvent, false);
        }

        public const string GrandfatherDef = "Fish_Pit_Grandfather";

        // THE GRANDFATHER COMES UP (round 1382). A party that winds the clock all the way, to its third strike in one dive,
        // while the grandfather is alive on the layer, has done what nobody has done for him in years. He follows them up:
        // once the dive is over he comes up out of the cesspit and settles in the shallows at the edge of the beach, for
        // good (PitLog.grandfatherComing, then grandfatherHome; he does not slip away with the surface's day and night,
        // PitStage.Stays). On every hour, he ticks. Once a game.
        static bool Follows(Map map)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.grandfatherComing || log.grandfatherHome) return false;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == GrandfatherDef) { log.grandfatherComing = true; return true; }
            }
            return false;
        }

        public static void GrandfatherUp()
        {
            PitLog log = PitLog.Get;
            if (log == null) return;
            Map m = CesspitDiving.Surface();
            if (m == null) return;
            if (log.grandfatherHome)
            {
                foreach (Pawn x in m.mapPawns.AllPawnsSpawned)
                {
                    FishPawn f = x as FishPawn;
                    if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == GrandfatherDef) { MoteMaker.ThrowText(f.DrawPos, m, GenLocalDate.HourOfDay(m) == 12 ? "*BONG*" : "*tick*", 2.5f); break; }
                }
                return;
            }
            if (!log.grandfatherComing) return;
            CesspitDive cd = CesspitDive.Get;
            if (cd != null && cd.Layer != null) return;         // not while the party is still down there
            IntVec3 c;
            if (!CellFinder.TryFindRandomCell(m, delegate(IntVec3 x) { return x.Standable(m) && CesspitFish.IsCrystal(x, m) && x.GetTerrain(m).defName == Cesspit.WaterDef && Shore(x, m); }, out c)
                && !CellFinder.TryFindRandomCell(m, delegate(IntVec3 x) { return x.Standable(m) && CesspitFish.IsCrystal(x, m); }, out c)) return;
            FishPawn g = PitMenagerie.Spawn(GrandfatherDef, m, c);
            if (g == null) return;
            log.grandfatherComing = false;
            log.grandfatherHome = true;
            FleckMaker.WaterSplash(g.DrawPos, m, 3f, 6f);
            Find.LetterStack.ReceiveLetter("The grandfather came up", "Something very old and very slow has come up out of the cesspit and waded to the edge of the beach: the grandfather, the great turtle of the drowned clockworks, his shell of dark varnished wood seamed in gold like the face of a clock.\n\nThe colony wound his clock all the way, three strikes, the way it was meant to be wound, and he has followed them up to see who did it. He has settled in the shallows where he can see the colony's lights, and he does not seem to mean to go back. On every hour, if you stand near, you can hear him tick.", LetterDefOf.PositiveEvent, new LookTargets(g));
        }

        static bool Shore(IntVec3 c, Map m)
        {
            for (int i = 0; i < 4; i++)
            {
                IntVec3 n = c + GenAdj.CardinalDirections[i];
                if (n.InBounds(m) && !CesspitFish.IsCrystal(n, m)) return true;
            }
            return false;
        }

        // the grandfather sets a stopped watch going, or gives his own to whoever wound his clock (round 662)
        static void Grandfather(Map map, PitMapMemory mem)
        {
            FishPawn g = null;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == GrandfatherDef) { g = f; break; }
            }
            if (g == null) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (!p.Position.InHorDistOf(g.Position, 3f) || p.inventory == null) continue;
                ThingOwner<Thing> inv = p.inventory.innerContainer;
                for (int i = 0; i < inv.Count; i++)
                {
                    CompPitPocketWatch w = inv[i].TryGetComp<CompPitPocketWatch>();
                    if (w == null || !w.spent) continue;
                    w.spent = false;
                    MoteMaker.ThrowText(g.DrawPos, map, "*tick*", 3f);
                    Messages.Message("The grandfather has looked at the stopped watch " + p.LabelShort + " is carrying, and held out a flipper for it, and opened it, and turned something inside with one claw, very carefully, and handed it back. It is going again. It will stop time once more.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
                if (mem.strikes == 0 || mem.grandfatherGave) continue;
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(WatchDef);
                if (def == null) return;
                mem.grandfatherGave = true;
                Thing t = ThingMaker.MakeThing(def);
                if (!inv.TryAdd(t)) GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(g.DrawPos, map, "*nods*", 3f);
                Messages.Message("The grandfather has come slowly over to " + p.LabelShort + ", and looked at them for a long time, the way you look at someone who has wound your clock for you. Then he coughed up a gold pocket watch, still going, and pushed it over to them with his nose. It will stop time once, at home.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        public const string PendulumDef = "Fish_Pit_PendulumRay", RatchetDef = "Fish_Pit_RatchetShark";

        // by day the pendulum sea lily swings and a diver under it is mesmerised; at night the ratchet mantis clicks (round 665)
        static void Pendulum(Map map, PitMapMemory mem)
        {
            bool night = PitBiomes.NightNow() && !Evening(map);
            var rays = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Fish == null) continue;
                if (!night && f.Fish.defName == PendulumDef && !f.Downed) rays.Add(f);
                if (night && f.Fish.defName == RatchetDef && (f.MentalStateDef == MentalStateDefOf.Manhunter || f.MentalStateDef == MentalStateDefOf.ManhunterPermanent) && Rand.Chance(0.5f))
                    MoteMaker.ThrowText(f.DrawPos, map, "click, click", 2f);
            }
            if (night) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (mem.mesmerised.Contains(p.thingIDNumber)) continue;
                bool under = false;
                for (int i = 0; i < rays.Count && !under; i++) under = rays[i].Position.InHorDistOf(p.Position, 2.5f);
                if (!under) { mem.swung.Remove(p.thingIDNumber); continue; }
                int n;
                mem.swung.TryGetValue(p.thingIDNumber, out n);
                mem.swung[p.thingIDNumber] = ++n;
                if (n < 3) { MoteMaker.ThrowText(p.DrawPos, map, "...", 2f); continue; }
                mem.swung.Remove(p.thingIDNumber);
                mem.mesmerised.Add(p.thingIDNumber);
                if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel = 1f;
                PitThoughts.Give(p, "OS_PitThought_Pendulum");
                MoteMaker.ThrowText(p.DrawPos, map, "*wakes with a start*", 3f);
                PitLog pl = PitLog.Get;
                if (pl != null)
                {
                    pl.mesmerTally.Add(p.thingIDNumber);
                    if (Mesmerised(p) == Clockwork)
                        Messages.Message(p.LabelShort + " has been mesmerised by the pendulum " + Clockwork + " times now, and something of the drowned clockworks has stayed in them: they have started keeping its time. At home they will wake on the stroke of six, every morning, like clockwork.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                }
                Messages.Message(p.LabelShort + " has been standing under a pendulum sea lily, watching it swing, side to side, side to side, and has slept on their feet for what felt like a second. They are wide awake and fully rested. They are not sure where the hour went.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // KEEPING THE CLOCKWORKS' TIME (round 1389). A colonist mesmerised by the pendulum Clockwork times (over any
        // number of dives; PitLog.mesmerTally) keeps the drowned clock's time ever after: at home, at six every morning on
        // the stroke, if they are asleep and rested enough (half or more), they wake, all at once, "*tick*", and are
        // pleased with it ("up like clockwork", +2 for the day). From PitBottles, hourly.
        public const int Clockwork = 3;

        public static int Mesmerised(Pawn p)
        {
            PitLog log = PitLog.Get;
            if (log == null || p == null) return 0;
            int n = 0;
            for (int i = 0; i < log.mesmerTally.Count; i++) if (log.mesmerTally[i] == p.thingIDNumber) n++;
            return n;
        }

        public static void Stroke()
        {
            PitLog log = PitLog.Get;
            if (log == null || log.mesmerTally.Count < Clockwork) return;
            foreach (Map m in Find.Maps)
            {
                if (!m.IsPlayerHome || GenLocalDate.HourOfDay(m) != 6) continue;
                foreach (Pawn p in m.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Awake() || p.Downed || p.needs == null || p.needs.rest == null || p.needs.rest.CurLevel < 0.5f) continue;
                    if (Mesmerised(p) < Clockwork) continue;
                    RestUtility.WakeUp(p);
                    MoteMaker.ThrowText(p.DrawPos, m, "*tick*", 3f);
                    PitThoughts.Give(p, "OS_PitThought_Clockwork");
                }
            }
        }

        // on the hour at night, the cuckoo toadfish
        static void Cuckoos(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow() || Evening(map)) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour == mem.cuckooHour) return;
            mem.cuckooHour = hour;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == CuckooDef) MoteMaker.ThrowText(f.DrawPos, map, mem.unwound > 0 ? "!ookcuc" : "cuckoo!", 2.5f);
            }
        }
    }

    // the grandfather's watch: stops time once, at home (round 661)
    public class CompPitPocketWatch : ThingComp
    {
        public bool spent;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref spent, "osSpent", false);
        }

        public override string TransformLabel(string label) { return spent ? label + " (stopped)" : label; }

        public override string CompInspectStringExtra()
        {
            return spent ? "It has stopped, for good, at the moment it stopped time." : "Still going. It will stop time once.";
        }
    }

    public class CompProperties_PitPocketWatch : CompProperties { public CompProperties_PitPocketWatch() { compClass = typeof(CompPitPocketWatch); } }

    public class CompUseEffect_PitPocketWatch : CompUseEffect
    {
        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            CompPitPocketWatch w = parent.TryGetComp<CompPitPocketWatch>();
            if (w != null && w.spent) return "It has stopped for good.";
            if (p.MapHeld == null || !p.MapHeld.IsPlayerHome) return "Only at home.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                CompPitPocketWatch w = parent.TryGetComp<CompPitPocketWatch>();
                if (w != null) w.spent = true;
                Map map = usedBy.MapHeld;
                if (map == null) return;
                int held = 0;
                foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
                {
                    if (x.Dead || x.stances == null || x.stances.stunner == null || !x.HostileTo(Faction.OfPlayer)) continue;
                    x.stances.stunner.StunFor(PitClock.Held, usedBy, false, false, false);
                    held++;
                }
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) PitThoughts.Give(p, "OS_PitThought_TimeStopped");
                MoteMaker.ThrowText(usedBy.DrawPos, map, "*click*", 4f);
                Messages.Message(usedBy.LabelShort + " has wound the grandfather's watch and clicked it shut, and time has stopped: " + (held == 0 ? "nothing hostile was here to stop, but the birds hang still in the air and the smoke stands up like a pillar" : held + " hostile " + (held == 1 ? "thing is" : "things are") + " standing frozen where they were") + ", for about an hour. The watch has stopped for good.", new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the grandfather's watch: " + e, 81224054); }
        }
    }

    // the great hourglass: turned, the last hour unhappens for everyone at home (round 664)
    public class Building_PitHourglass : Building
    {
        public const int Runs = 15 * 60000;
        int turned = -Runs;
        static Texture2D icon;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref turned, "osTurned", -Runs);
        }

        int Left { get { return turned + Runs - Find.TickManager.TicksGame; } }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            string add = Left > 0 ? "The sand is running: it can be turned again in " + Left.ToStringTicksToPeriod() + "." : "The sand has run through. It can be turned.";
            return string.IsNullOrEmpty(s) ? add : s + "\n" + add;
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (Faction != Faction.OfPlayer) yield break;
            if (icon == null) icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitHourglassSand", false) ?? BaseContent.BadTex;
            var turn = new Command_Action
            {
                defaultLabel = "Turn the hourglass",
                defaultDesc = "Turn the great hourglass over: the last hour unhappens for every colonist here, and every wound less than an hour old is gone. In a raid, the raiders forget where they were going for an hour (and their fresh wounds go too). Then the sand must run through for fifteen days.",
                icon = icon,
                action = Turn
            };
            if (Left > 0) turn.Disable("The sand is still running (" + Left.ToStringTicksToPeriod() + ").");
            yield return turn;
        }

        void Turn()
        {
            try
            {
                turned = Find.TickManager.TicksGame;
                int wounds = 0, people = 0;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.health == null || p.health.hediffSet == null) continue;
                    var hurt = new List<Hediff_Injury>();
                    p.health.hediffSet.GetHediffs<Hediff_Injury>(ref hurt);
                    int n = 0;
                    for (int i = 0; i < hurt.Count; i++) if (hurt[i].ageTicks < PitClock.Hour) { p.health.RemoveHediff(hurt[i]); n++; }
                    if (n > 0) { wounds += n; people++; }
                }
                MoteMaker.ThrowText(DrawPos, Map, "*the hour unhappens*", 4f);
                int raiders = 0;
                try { raiders = Raiders(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the great hourglass in a raid: " + e, 81237088); }
                if (raiders > 0)
                    Find.LetterStack.ReceiveLetter("The hour unhappens for them too",
                        "The great hourglass has been turned over in the middle of a raid, and the last hour has unhappened for everybody, raiders and all. Their own fresh wounds are gone with ours. But " + raiders + (raiders == 1 ? " of them has" : " of them have") + " forgotten where they were going, and why, and stand about looking round at the colony as if they have never seen it before. It will come back to them in an hour or so.",
                        LetterDefOf.PositiveEvent, new LookTargets(this));
                Messages.Message("The great hourglass has been turned over, and the last hour has unhappened: " + (wounds == 0 ? "nobody had been hurt in it, but the clocks all say an hour earlier for a moment" : wounds + (wounds == 1 ? " wound" : " wounds") + " on " + people + (people == 1 ? " colonist" : " colonists") + " simply not there any more") + ". The sand will take fifteen days to run through.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the great hourglass: " + e, 81224057); }
        }

        public const int Forget = 2500;

        int Raiders()
        {
            int n = 0;
            var all = new List<Pawn>(Map.mapPawns.AllPawnsSpawned);
            foreach (Pawn p in all)
            {
                if (p.Dead || p.Faction == null || !p.HostileTo(Faction.OfPlayer) || Verse.AI.Group.LordUtility.GetLord(p) == null) continue;
                if (p.health != null && p.health.hediffSet != null)
                {
                    var hurt = new List<Hediff_Injury>();
                    p.health.hediffSet.GetHediffs<Hediff_Injury>(ref hurt);
                    for (int i = 0; i < hurt.Count; i++) if (hurt[i].ageTicks < PitClock.Hour) p.health.RemoveHediff(hurt[i]);
                }
                if (p.Downed || p.stances == null || p.stances.stunner == null) continue;
                p.stances.stunner.StunFor(Forget, null, false, false, false);
                if (n < 6) MoteMaker.ThrowText(p.DrawPos, Map, "*where was I going?*", 3f);
                n++;
            }
            return n;
        }
    }

    // a music box of cogs and a tick firefly's shell, wound to play for a day (round 668)
    public class Building_PitMusicBox : Building
    {
        public const int Plays = 60000;
        int until = -1;
        bool cogsCame;          // THE COGFISH COME UP (round 1318): once a winding
        static Texture2D icon;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref until, "osPlaysUntil", -1);
            Scribe_Values.Look(ref cogsCame, "osCogsCame", false);
        }

        // THE COGFISH COME UP (round 1318): a music box left playing within twelve steps of the crystal water on the
        // cesspit's beach is heard all the way down in the drowned clockworks. Once a winding, some hours in, the
        // cogfish come up the cesspit to it: the crystal water by the box splashes and clicks, they turn round and round
        // in time to the tune, and they leave a few brass cogs on the sand when they go. Everyone awake within twelve
        // steps who sees it is delighted (+4 for a day).
        public const float CogReach = 12f;

        void Cogfish()
        {
            if (cogsCame || Map != CesspitDiving.Surface() || until - Find.TickManager.TicksGame > Plays - 7500 || !Rand.Chance(0.05f)) return;
            IntVec3 water = IntVec3.Invalid;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(Position, CogReach, true))
                if (c.InBounds(Map) && CesspitFish.IsCrystal(c, Map)) { water = c; break; }
            if (!water.IsValid) return;
            cogsCame = true;
            for (int k = 0; k < 3; k++) FleckMaker.WaterSplash(water.ToVector3Shifted() + new Vector3(Rand.Range(-1f, 1f), 0f, Rand.Range(-1f, 1f)), Map, 1.5f, 2f);
            MoteMaker.ThrowText(water.ToVector3Shifted(), Map, "*click, click, click*", new Color(0.95f, 0.8f, 0.4f), 4f);
            ThingDef cog = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitCog");
            int left = Rand.RangeInclusive(1, 3);
            if (cog != null)
            {
                Thing t = ThingMaker.MakeThing(cog);
                t.stackCount = left;
                GenPlace.TryPlaceThing(t, water, Map, ThingPlaceMode.Near, null, c => !CesspitFish.IsCrystal(c, Map));
            }
            int saw = 0;
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
            {
                if (!p.Awake() || !p.Position.InHorDistOf(water, CogReach) || !GenSight.LineOfSight(p.Position, water, Map)) continue;
                PitThoughts.Give(p, "OS_PitThought_CogfishDanced");
                saw++;
            }
            Messages.Message("The music box has been heard all the way down in the drowned clockworks: a school of cogfish has come up the cesspit to it, and is turning round and round in the crystal water in time to the tune, clicking. When they went down again they left " + (left == 1 ? "a brass cog" : left + " brass cogs") + " on the sand." + (saw > 0 ? "" : " Nobody was there to see it."), new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        bool Playing { get { return Find.TickManager.TicksGame < until; } }

        static bool Diva()
        {
            PitLog log = PitLog.Get;
            return log != null && log.duet.Count > 0;
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            string add = Playing ? "Playing " + (Diva() ? "the diva's song" : "a little tune") + " for another " + (until - Find.TickManager.TicksGame).ToStringTicksToPeriod() + "." : "Run down. Wind it to play.";
            return string.IsNullOrEmpty(s) ? add : s + "\n" + add;
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (Faction != Faction.OfPlayer) yield break;
            if (icon == null) icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitCog", false) ?? BaseContent.BadTex;
            yield return new Command_Action
            {
                defaultLabel = "Wind the music box",
                defaultDesc = "Wind the music box. It plays for a day, and everyone awake nearby hears it.",
                icon = icon,
                action = delegate { until = Find.TickManager.TicksGame + Plays; cogsCame = false; MoteMaker.ThrowText(DrawPos, Map, "*wound*", 2.5f); }
            };
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned || !Playing) return;
                bool diva = Diva();
                if (Rand.Chance(0.15f)) MoteMaker.ThrowText(DrawPos, Map, diva ? "*the diva's song*" : "*plink, plink*", 2f);
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                    if (p.Awake() && p.Position.InHorDistOf(Position, 7f)) PitThoughts.Give(p, diva ? "OS_PitThought_HeardDiva" : "OS_PitThought_MusicBox");
                Cogfish();
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the music box: " + e, 81224060); }
        }
    }

    // a pinch of hourglass sand: the last hour unhappens (round 663)
    public class CompUseEffect_PitHourglassSand : CompUseEffect
    {
        static List<Hediff_Injury> Fresh(Pawn p)
        {
            var hurt = new List<Hediff_Injury>();
            if (p.health == null || p.health.hediffSet == null) return hurt;
            p.health.hediffSet.GetHediffs<Hediff_Injury>(ref hurt);
            hurt.RemoveAll(h => h.ageTicks >= PitClock.Hour);
            return hurt;
        }

        // BLIGHT UNHAPPENS TOO (round 1319): poured out over a field, the sand takes back the blight on every plant within
        // a few steps of where it lies, as if it had never come (and the blight's spread with it). With wounds as well,
        // both unhappen.
        public const float BlightReach = 4.9f;

        List<Plant> Blighted(Pawn p)
        {
            var found = new List<Plant>();
            Map m = parent.MapHeld;
            if (m == null) return found;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(parent.PositionHeld, BlightReach, true))
            {
                if (!c.InBounds(m)) continue;
                Plant pl = c.GetPlant(m);
                if (pl != null && pl.Blighted) found.Add(pl);
            }
            return found;
        }

        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            if (Fresh(p).Count == 0 && Blighted(p).Count == 0) return "No wounds less than an hour old, and no blight close by.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                List<Plant> blighted = Blighted(usedBy);
                for (int i = 0; i < blighted.Count; i++)
                {
                    Blight b = blighted[i].Blight;
                    if (b != null && !b.Destroyed) b.Destroy(DestroyMode.Vanish);
                }
                if (blighted.Count > 0)
                {
                    if (usedBy.MapHeld != null) MoteMaker.ThrowText(usedBy.DrawPos, usedBy.MapHeld, "*the blight unhappens*", 3.5f);
                    Messages.Message(usedBy.LabelShort + " has poured out a pinch of hourglass sand over the field, and the blight has unhappened: " + (blighted.Count == 1 ? "a plant" : blighted.Count + " plants") + " close by " + (blighted.Count == 1 ? "is" : "are") + " green again, as if it had never come.", new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
                }
                List<Hediff_Injury> fresh = Fresh(usedBy);
                if (fresh.Count == 0) return;
                for (int i = 0; i < fresh.Count; i++) usedBy.health.RemoveHediff(fresh[i]);
                if (usedBy.MapHeld != null) MoteMaker.ThrowText(usedBy.DrawPos, usedBy.MapHeld, "*the hour unhappens*", 3.5f);
                Messages.Message(usedBy.LabelShort + " has poured out a pinch of hourglass sand, and the last hour has unhappened for them: " + (fresh.Count == 1 ? "a wound" : fresh.Count + " wounds") + " less than an hour old " + (fresh.Count == 1 ? "is" : "are") + " simply not there any more.", new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] hourglass sand: " + e, 81224056); }
        }
    }

    // A TICK TIMER BY THE STOVE (round 1321): a tick crab timer set down within three steps of the stove a cook is
    // working at keeps them in time, click by click, and they cook a little faster (cooking speed x1.1).
    public class StatPart_PitTickTimer : StatPart
    {
        public const float Factor = 1.1f, Reach = 3.9f;

        static bool Timed(StatRequest req)
        {
            Pawn p = req.HasThing ? req.Thing as Pawn : null;
            if (p == null || !p.Spawned || p.CurJob == null || p.CurJob.def != JobDefOf.DoBill) return false;
            Thing at = p.CurJob.targetA.Thing;
            if (at == null || !at.Spawned || at.Map != p.Map) return false;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(PitClock.TimerDef);
            if (def == null) return false;
            List<Thing> all = p.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++) if (all[i].Spawned && all[i].Position.InHorDistOf(at.Position, Reach)) return true;
            return false;
        }

        public override void TransformValue(StatRequest req, ref float val) { if (Timed(req)) val *= Factor; }

        public override string ExplanationPart(StatRequest req)
        {
            return Timed(req) ? "A tick crab timer by the stove: x" + Factor.ToStringPercent() : null;
        }

        public static void Add()
        {
            StatDef stat = DefDatabase<StatDef>.GetNamedSilentFail("CookSpeed");
            if (stat == null) return;
            if (stat.parts == null) stat.parts = new List<StatPart>();
            for (int i = 0; i < stat.parts.Count; i++) if (stat.parts[i] is StatPart_PitTickTimer) return;
            var p = new StatPart_PitTickTimer();
            p.parentStat = stat;
            stat.parts.Add(p);
        }
    }
}
