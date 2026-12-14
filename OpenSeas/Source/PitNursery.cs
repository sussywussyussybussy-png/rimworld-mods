// THE DROWNED NURSERY (round 680), a stratum below the unbottom. A long low room with a painted ceiling of ducks and
// boats, and cradles everywhere (OS_PitFeature_Cradle), wooden, on rockers, each with a faded blanket and a mobile of
// painted wooden fish, all empty; some of them rock by themselves. By day cradle lancelets hang over them in clouds,
// rattle boxfish rattle across the floorboards and barnacle mobiles turn slowly overhead; at night lullaby pipefish hum between them,
// nightlight oysters glow along their rails, and the bogey frogfish comes out from under them and hunts (the night roster).
// The rare visitor is the nursemaid, a vast old grey manatee who rocks every cradle. Every 250 ticks, from PitHunt:
//  - THE LULLABY. At night, a diver who stays by a cradle (within a step and a half) three looks running
//    (PitMapMemory.rocking) rocks it, and sings the nursery's lullaby without meaning to: every creature within
//    LullabyRange of the cradle falls asleep where it swims for an hour (stunned; the bogey frogfish too), "sang a drowned
//    lullaby" (+3 for a day), and a message. Each cradle once a dive (rocked). Stepping away loses the count. By day
//    the cradles only rock a little on their own: a message the first time (toldNursery).
//  - A DROWNED BLANKET (round 681). By day, a diver by a cradle now and then (one look in four) lifts its blanket out,
//    once a dive (blanketTaken): OS_PitDrownedBlanket, still warm. Laid down at home indoors, everyone asleep in its
//    room at night sleeps soundly (CompPitBlanket; "slept under a drowned blanket", +3).
//  - THE NURSEMAID, ALIVE (round 682). At night, while she is on the layer and up, the bogey frogfish stay asleep
//    (kept stunned) and a cradle rocks in one look, not three. A letter the first time (toldNursemaid).
//  - THE NURSEMAID, DEAD (round 683). Butchered, she leaves her whiskers (OS_PitNursemaidWhiskers, PitKeepsakes),
//    bound into a brush: used, it hums her tune, and every manhunting animal within eighteen cells of the user stops
//    (CompUseEffect_PitWhiskers); once a day (CompPitWhiskers). Works anywhere, not used up.
//  - NIGHTLIGHT SHELLS (round 684). A butchered nightlight oyster leaves its shell (OS_PitNightlightShell, PitKeepsakes),
//    which goes on glowing, soft and orange, wherever it lies (a glower). At night, three or more within a sushi bar's
//    reach add to its stars, six or more more so (Nightlit, from SushiBar's review).
//  - AFRAID OF THE LIGHT (round 685, Nightlights). At night a bogey frogfish that comes within five cells of a lit diver
//    (within four of a living nightlight oyster, or carrying a nightlight shell) shies away and does not bite (stunned a
//    moment, "*shies from the light*"); a message the first time (toldShy). Bring a shell down.
//  - A RATTLE (round 686). A butchered rattle boxfish leaves its box, pebbles and all (OS_PitRattle, PitKeepsakes).
//    Shaken (CompUseEffect_PitRattle), every colonist within fourteen cells in a mental break that is not violent
//    snaps out of it. Used up: the pebbles fall out.
//  - A NAP UNDER THE MOBILE (round 687, Mobiles). By day a tired diver (rest below 90%) within two and a half cells of
//    a barnacle mobile watches it turn and rests as if dozing, a little each look ("*watches it turn*"); a message the
//    first time (toldMobile).
//  - ROCKED TO SLEEP (round 688, Settle). By day, a diver rocking a cradle (two looks) with three or more cradle lancelets
//    within five cells lulls them down into it, asleep, and lifts the whole catch out at once: two fish for each fry
//    (the fry are gone from the water). The cradle is spent for the dive.
//  - THE NURSERY SLEEPS (round 689, Sleeps). Once ever (PitLog.nurseryAsleep), when twelve cradles (or all there are)
//    have been rocked in one dive, by lullaby or by fry: every cradle stops, the painted ceiling sails away, a letter,
//    every colonist "the drowned nursery sleeps" (+3, three days), and a painted wooden boat (OS_PitToyBoat): sailed
//    along the floor at home once a day, everyone awake within ten cells gains recreation.
//  - THE PIPEFISH'S TUNE (round 1509, Tune). The lullaby pipefish were only scenery. Now at night a diver who comes
//    within TuneReach of one hears it humming the tune the cradles rock to and picks it up without meaning to, for the
//    rest of the dive (tuneHeard): they rock a cradle in TuneLooks looks, not three, and their lullaby (at a cradle or
//    on the rocking horse) carries TuneRange cells, not twelve. A message the first time (toldTune). ErrorOnce 81237321.
//  - THE RATTLE BOXFISH (round 1582, Rattles). The rattle boxfish were only scenery (and a rattle, butchered). Now by
//    day a rattle boxfish swims over to a diver within RattleCome cells, one in a quiet mental break first, then the
//    unhappiest, and shakes its pebbles at them under their nose ("*rattle rattle*"), once a dive each diver
//    (rattledFor). Nobody can stay miserable at a baby's rattle: a quiet break ends, and a diver who was in one or near
//    one (mood within LowBy of a minor break) is "a rattle when I needed one" (OS_PitThought_RattledAt stage 1, +5);
//    anyone else is only "rattled at by a boxfish" (stage 0, +2). A message the first time (toldRattle) and whenever
//    it cheers someone up. ErrorOnce 81237681.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    // a drowned blanket set out in a bedroom (round 681): at night everyone asleep in that room sleeps soundly
    public class CompPitBlanket : ThingComp
    {
        public override void CompTickRare()
        {
            base.CompTickRare();
            try
            {
                Thing t = parent;
                if (!t.Spawned || !PitBiomes.NightNow()) return;
                Room room = t.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                foreach (Pawn p in t.Map.mapPawns.FreeColonistsSpawned)
                    if (!p.Awake() && p.GetRoom() == room) PitThoughts.Give(p, "OS_PitThought_DrownedBlanket");
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a drowned blanket: " + e, 81224071); }
        }

        public override string CompInspectStringExtra() { return "Everyone asleep in this room at night sleeps soundly."; }
    }

    public class CompProperties_PitBlanket : CompProperties { public CompProperties_PitBlanket() { compClass = typeof(CompPitBlanket); } }

    // A BARNACLE MOBILE AT HOME (round 1330): a butchered barnacle mobile leaves its driftwood bar (OS_PitBarnacleMobile,
    // PitKeepsakes), the barnacles closed up and still. Set down by a bed (within a step and a half, indoors), at night it
    // turns, slowly, on its own, and whoever is asleep in that bed rests faster (a little each rare tick, a fifth of a
    // night's sleep over a night), so they wake rested and early; "a mobile over the bed" (+2).
    public class CompPitMobile : ThingComp
    {
        public const float Reach = 1.5f, Rest = 0.002f;

        public override void CompTickRare()
        {
            base.CompTickRare();
            try
            {
                Thing t = parent;
                if (!t.Spawned || !PitBiomes.NightNow()) return;
                Room room = t.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                bool turned = false;
                foreach (Pawn p in t.Map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Awake() || p.needs == null || p.needs.rest == null) continue;
                    Building_Bed bed = p.CurrentBed();
                    if (bed == null || bed.GetRoom() != room) continue;
                    bool near = false;
                    foreach (IntVec3 c in bed.OccupiedRect()) if (c.InHorDistOf(t.Position, Reach)) { near = true; break; }
                    if (!near) continue;
                    p.needs.rest.CurLevel = Math.Min(1f, p.needs.rest.CurLevel + Rest);
                    PitThoughts.Give(p, "OS_PitThought_MobileOverBed");
                    turned = true;
                }
                if (turned && Rand.Chance(0.1f)) MoteMaker.ThrowText(t.DrawPos, t.Map, "*turns*", 2f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a barnacle mobile at home: " + e, 81237061); }
        }
    }

    public class CompProperties_PitMobile : CompProperties { public CompProperties_PitMobile() { compClass = typeof(CompPitMobile); } }

    // the nursemaid's whiskers, bound into a little brush (round 683): drawn through the air at home it hums her tune,
    // and every animal within Calm cells that is manhunting stops, and goes back to being an animal; colony animals
    // and the colonist's own are soothed (a thought for the user). Once a day (CompPitWhiskers.last).
    public class CompPitWhiskers : ThingComp
    {
        public int last = -999999;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref last, "osWhiskersLast", -999999);
        }

        public bool Ready { get { return Find.TickManager.TicksGame - last >= GenDate.TicksPerDay; } }

        public override string CompInspectStringExtra() { return Ready ? "Ready: it will hum." : "It has hummed today; tomorrow it will again."; }
    }

    public class CompProperties_PitWhiskers : CompProperties { public CompProperties_PitWhiskers() { compClass = typeof(CompPitWhiskers); } }

    public class CompUseEffect_PitWhiskers : CompUseEffect
    {
        public const float Calm = 18f;

        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            CompPitWhiskers w = parent.TryGetComp<CompPitWhiskers>();
            if (w != null && !w.Ready) return "It has hummed already today.";
            if (p.MapHeld == null) return false;
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                CompPitWhiskers w = parent.TryGetComp<CompPitWhiskers>();
                if (w != null) w.last = Find.TickManager.TicksGame;
                Map map = usedBy.MapHeld;
                if (map == null) return;
                int calmed = 0;
                foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
                {
                    if (x.Dead || !x.RaceProps.Animal || !x.Position.InHorDistOf(usedBy.Position, Calm) || !x.InMentalState) continue;
                    if (x.MentalStateDef != MentalStateDefOf.Manhunter && x.MentalStateDef != MentalStateDefOf.ManhunterPermanent) continue;
                    x.MentalState.RecoverFromState();
                    calmed++;
                }
                PitThoughts.Give(usedBy, "OS_PitThought_Whiskers");
                MoteMaker.ThrowText(usedBy.DrawPos, map, "*hmm, hmm-hmm*", 4f);
                Messages.Message(usedBy.LabelShort + " has drawn the nursemaid's whiskers slowly through the air, and they hummed, very low, the drowned nursery's lullaby. " + (calmed == 0 ? "Nothing near was angry, but every animal in earshot lay down for a moment." : (calmed == 1 ? "An animal that was hunting them" : calmed + " animals that were hunting them") + " stopped, and blinked, and wandered off, " + (calmed == 1 ? "an animal" : "animals") + " again."), new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the nursemaid's whiskers: " + e, 81224072); }
        }
    }

    // a rattle boxfish's box, a rattle (round 686): shaken, every colonist within Earshot who is in a mental break that is
    // not violent (sad wandering, hiding in their room, binges, and the rest) snaps out of it, the way a crying grown
    // person stops for a baby's rattle; the pebbles fall out and it is spent
    public class CompUseEffect_PitRattle : CompUseEffect
    {
        public const float Earshot = 14f;

        static List<Pawn> Broken(Pawn by)
        {
            var list = new List<Pawn>();
            Map map = by.MapHeld;
            if (map == null) return list;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                if (p != by && p.InMentalState && p.MentalStateDef != null && !p.MentalStateDef.IsAggro && p.Position.InHorDistOf(by.Position, Earshot)) list.Add(p);
            return list;
        }

        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            if (Broken(p).Count == 0) return "Nobody within earshot is in a quiet mental break.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                List<Pawn> broken = Broken(usedBy);
                for (int i = 0; i < broken.Count; i++) if (broken[i].MentalState != null) broken[i].MentalState.RecoverFromState();
                if (usedBy.MapHeld != null) MoteMaker.ThrowText(usedBy.DrawPos, usedBy.MapHeld, "*rattle rattle*", 3.5f);
                string who = broken.Count == 1 ? broken[0].LabelShort : broken.Count + " colonists";
                Messages.Message(usedBy.LabelShort + " has shaken a rattle boxfish's box, and " + who + (broken.Count == 1 ? " has" : " have") + " stopped what they were doing and looked round, and laughed, a little, despite themselves, and come back to themselves. The pebbles have fallen out of the shell.", new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a rattle boxfish's rattle: " + e, 81224075); }
        }
    }

    // the painted wooden boat from the last cradle (round 689): sailed along the floor at home, once a day, it makes
    // everyone within Watch cells glad for a while (recreation)
    public class CompPitToyBoat : ThingComp
    {
        public int last = -999999;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref last, "osToyBoatLast", -999999);
        }

        public bool Ready { get { return Find.TickManager.TicksGame - last >= GenDate.TicksPerDay; } }

        public override string CompInspectStringExtra() { return Ready ? "Ready to sail." : "It has sailed today."; }
    }

    public class CompProperties_PitToyBoat : CompProperties { public CompProperties_PitToyBoat() { compClass = typeof(CompPitToyBoat); } }

    public class CompUseEffect_PitToyBoat : CompUseEffect
    {
        public const float Watch = 10f, Glad = 0.3f;

        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            CompPitToyBoat b = parent.TryGetComp<CompPitToyBoat>();
            if (b != null && !b.Ready) return "It has sailed already today.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                CompPitToyBoat b = parent.TryGetComp<CompPitToyBoat>();
                if (b != null) b.last = Find.TickManager.TicksGame;
                Map map = usedBy.MapHeld;
                if (map == null) return;
                int n = 0;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || !p.Position.InHorDistOf(usedBy.Position, Watch) || p.needs == null || p.needs.joy == null) continue;
                    p.needs.joy.CurLevel = Math.Min(1f, p.needs.joy.CurLevel + Glad);
                    n++;
                }
                MoteMaker.ThrowText(usedBy.DrawPos, map, "*whoosh, splash*", 3.5f);
                Messages.Message(usedBy.LabelShort + " has sailed the little painted boat from the drowned nursery along the floor, making the noises, and " + (n <= 1 ? "had a lovely time." : "everyone near stopped to watch, and had a lovely time (" + n + " of them).") , new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the toy boat: " + e, 81224078); }
        }
    }

    public static class PitNursery
    {
        public const string Key = "Nursery", CradleDef = "OS_PitFeature_Cradle";
        public const float Reach = 1.9f, LullabyRange = 12f;
        public const int Looks = 3, Asleep = 2500;

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            if (!PitBiomes.NightNow())
            {
                try { Mobiles(map, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a nap under a barnacle mobile: " + e, 81224076); }
                try { Rattles(map, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the rattle boxfish: " + e, 81237681); }
            }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(CradleDef);
            if (def == null) return;
            List<Thing> cradles = map.listerThings.ThingsOfDef(def);
            if (cradles.Count == 0) return;
            bool night = PitBiomes.NightNow();
            FishPawn maid = null;
            if (night) { maid = Nursemaid(map); if (maid != null) Rounds(map, mem, maid); }
            if (night)
            {
                try { Nightlights(map, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the bogey frogfish and the light: " + e, 81224074); }
                try { Tune(map, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the lullaby pipefish's tune: " + e, 81237321); }
            }
            try { Horse(map, mem, cradles, night); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the nursery's rocking horse: " + e, 81237060); }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Thing cradle = null;
                for (int i = 0; i < cradles.Count; i++)
                    if (cradles[i].Position.InHorDistOf(p.Position, Reach) && !mem.rocked.Contains(cradles[i].thingIDNumber)) { cradle = cradles[i]; break; }
                if (cradle == null) { mem.rocking.Remove(p.thingIDNumber); continue; }
                if (!night)
                {
                    if (!mem.blanketTaken && Rand.Chance(BlanketChance)) { mem.blanketTaken = true; Blanket(p, cradle, map); continue; }
                    List<FishPawn> fry = Fry(map, cradle.Position);
                    if (fry.Count >= FryCloud)
                    {
                        int k;
                        mem.rocking.TryGetValue(p.thingIDNumber, out k);
                        mem.rocking[p.thingIDNumber] = ++k;
                        if (k < FryLooks) { MoteMaker.ThrowText(cradle.DrawPos, map, "*rock, rock*", 2f); continue; }
                        mem.rocking.Remove(p.thingIDNumber);
                        mem.rocked.Add(cradle.thingIDNumber);
                        Settle(p, cradle, map, fry);
                        continue;
                    }
                    if (!mem.toldNursery)
                    {
                        mem.toldNursery = true;
                        MoteMaker.ThrowText(cradle.DrawPos, map, "*creak*", 2f);
                        Messages.Message(p.LabelShort + " has put a hand on one of the drowned nursery's cradles, and it rocked a little, on its own, and then stopped. They say the cradles down there only really rock at night.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    continue;
                }
                int looks = maid != null ? 1 : (mem.tuneHeard.Contains(p.thingIDNumber) ? TuneLooks : Looks);
                int n;
                mem.rocking.TryGetValue(p.thingIDNumber, out n);
                mem.rocking[p.thingIDNumber] = ++n;
                if (n < looks) { MoteMaker.ThrowText(cradle.DrawPos, map, "*rock, rock*", 2f); continue; }
                mem.rocking.Remove(p.thingIDNumber);
                mem.rocked.Add(cradle.thingIDNumber);
                Lullaby(p, cradle, map, mem);
            }
            PitLog log = PitLog.Get;
            if (log != null && !log.nurseryAsleep && mem.rocked.Count >= Math.Min(cradles.Count, AllCradles))
            {
                log.nurseryAsleep = true;
                try { Sleeps(map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned nursery sleeps: " + e, 81224077); }
            }
        }

        // THE NURSEMAID, ALIVE (round 682): at night, while she is on the layer, she goes from cradle to cradle nudging
        // them so they rock, and the bogey frogfish stay asleep under them (kept stunned, a little at a time, while she is
        // there), and a diver rocking a cradle needs only one look, she is humming the tune already. A letter the first
        // time (toldNursemaid).
        public const string NursemaidDef = "Fish_Pit_Nursemaid", BogeyDef = "Fish_Pit_BogeyShark", WhiskersDef = "OS_PitNursemaidWhiskers", RattleDef = "OS_PitRattle";
        public const int Hush = 400;

        public static FishPawn Nursemaid(Map map)
        {
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == NursemaidDef) return f;
            }
            return null;
        }

        static void Rounds(Map map, PitMapMemory mem, FishPawn maid)
        {
            int hushed = 0;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Fish == null || f.Fish.defName != BogeyDef || f.stances == null || f.stances.stunner == null) continue;
                f.stances.stunner.StunFor(Hush, null, false, false, false);
                hushed++;
            }
            if (Rand.Chance(0.2f)) MoteMaker.ThrowText(maid.DrawPos, map, "*hmm, hmm-hmm*", 2.5f);
            if (mem.toldNursemaid) return;
            mem.toldNursemaid = true;
            Find.LetterStack.ReceiveLetter("The nursemaid", "The nursemaid has come to the drowned nursery: a vast old grey manatee, whiskered and slow, going from cradle to cradle in the dark and nudging each one with her nose, so that it rocks, and humming, very low, the lullaby the pipefish hum.\n\nWhile she is here at night, " + (hushed > 0 ? "the bogey frogfish stay asleep under the cradles, " : "nothing that hunts will wake, ") + "and a diver who puts a hand to a cradle need only rock it once: she is humming the tune already.", LetterDefOf.PositiveEvent, new LookTargets(maid));
        }

        // THE THING UNDER THE BED IS AFRAID OF THE LIGHT (round 685): at night a bogey frogfish that comes within ShyRange of a
        // diver who is lit, standing within LitRange of a living nightlight oyster or carrying a nightlight shell, shies
        // from the light: it stops short (stunned a moment) and does not bite. A message the first time (toldShy).
        public const float ShyRange = 5f, LitRange = 4f;
        public const int Shy = 300;

        // Old Bogey's (PitOldBogey.cs): is this diver in the light? Finds the living nightlight oysters itself.
        public static bool Lit(Pawn p, Map map)
        {
            var snails = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == "Fish_Pit_NightlightSnail") snails.Add(f);
            }
            return Lit(p, map, snails);
        }

        static bool Lit(Pawn p, Map map, List<FishPawn> snails)
        {
            for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, LitRange)) return true;
            if (p.inventory == null) return false;
            ThingOwner<Thing> inv = p.inventory.innerContainer;
            for (int i = 0; i < inv.Count; i++) if (inv[i].def.defName == NightlightDef) return true;
            return false;
        }

        static void Nightlights(Map map, PitMapMemory mem)
        {
            var bogeys = new List<FishPawn>(); var snails = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null) continue;
                if (f.Fish.defName == BogeyDef) bogeys.Add(f);
                else if (f.Fish.defName == "Fish_Pit_NightlightSnail") snails.Add(f);
            }
            if (bogeys.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Dead || !Lit(p, map, snails)) continue;
                for (int i = 0; i < bogeys.Count; i++)
                {
                    FishPawn b = bogeys[i];
                    if (!b.Position.InHorDistOf(p.Position, ShyRange) || b.stances == null || b.stances.stunner == null || b.stances.stunner.Stunned) continue;
                    b.stances.stunner.StunFor(Shy, null, false, false, false);
                    MoteMaker.ThrowText(b.DrawPos, map, "*shies from the light*", 2.5f);
                    if (!mem.toldShy)
                    {
                        mem.toldShy = true;
                        Messages.Message("A bogey frogfish came out of the dark at " + p.LabelShort + " in the drowned nursery, and stopped short, and turned its head away: " + p.LabelShort + " was in the light of a nightlight. The thing under the bed is afraid of the light. A diver who keeps near a nightlight oyster, or carries a nightlight shell, is safe from it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
            }
        }

        // A NAP UNDER THE MOBILE (round 687): by day a tired diver (rest below Tired) who stays under a barnacle mobile,
        // within MobileReach, watches it turn and rests as if dozing: Doze rest each look, until they are rested. A
        // message the first time (toldMobile).
        public const string MobileDef = "Fish_Pit_MobileJelly";
        public const float MobileReach = 2.5f, Tired = 0.9f, Doze = 0.03f;

        static void Mobiles(Map map, PitMapMemory mem)
        {
            var mobiles = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == MobileDef) mobiles.Add(f);
            }
            if (mobiles.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.Drafted || p.needs == null || p.needs.rest == null || p.needs.rest.CurLevel >= Tired) continue;
                FishPawn m = null;
                for (int i = 0; i < mobiles.Count; i++) if (mobiles[i].Position.InHorDistOf(p.Position, MobileReach)) { m = mobiles[i]; break; }
                if (m == null) continue;
                p.needs.rest.CurLevel = Math.Min(1f, p.needs.rest.CurLevel + Doze);
                if (Rand.Chance(0.25f)) MoteMaker.ThrowText(p.DrawPos, map, "*watches it turn*", 2f);
                if (!mem.toldMobile)
                {
                    mem.toldMobile = true;
                    Messages.Message(p.LabelShort + " has stopped under a barnacle mobile in the drowned nursery, and is watching it turn, slowly, over the cradles, the way you watch the toy over a cot when you are very small. Their eyes are heavy. A tired diver who stays under one rests as if dozing.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
            }
        }

        // NIGHTLIGHTS AT THE BAR (round 684), from the sushi bar's review: at night, nightlight shells set out within the
        // bar's reach, three or more (+0.1) or six or more (+0.2), light the place the way a lamp by a child's bed does
        public const string NightlightDef = "OS_PitNightlightShell";

        public static float Nightlit(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned || !PitBiomes.NightNow()) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(NightlightDef);
            if (def == null) return 0f;
            int n = 0;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
                if (all[i].Spawned && all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) n += all[i].stackCount;
            if (n < 3) return 0f;
            if (n >= 6)
            {
                why += ", by the soft orange light of " + n + " nightlight shells, which made everyone at the counter feel about six years old and safe";
                return 0.2f;
            }
            why += ", by the glow of a few nightlight shells, warm and low";
            return 0.1f;
        }

        // ROCKED TO SLEEP (round 688): by day, a diver who rocks a cradle (two looks) with a cloud of cradle lancelets over it
        // (FryCloud or more within FryReach) lulls them: they settle into the cradle, asleep, and the diver lifts the
        // whole sleeping catch out at once, two for each fish. The cradle is spent for the dive (rocked).
        public const string FryDef = "Fish_Pit_CradleFry";
        public const float FryReach = 5f;
        public const int FryCloud = 3, FryLooks = 2;

        static List<FishPawn> Fry(Map map, IntVec3 at)
        {
            var list = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == FryDef && f.Position.InHorDistOf(at, FryReach)) list.Add(f);
            }
            return list;
        }

        static void Settle(Pawn p, Thing cradle, Map map, List<FishPawn> fry)
        {
            ThingDef item = fry[0].Fish;
            int n = fry.Count;
            for (int i = 0; i < fry.Count; i++) if (!fry[i].Destroyed) fry[i].Destroy(DestroyMode.Vanish);
            int left = n * 2;
            while (left > 0)
            {
                Thing t = ThingMaker.MakeThing(item);
                t.stackCount = Math.Min(left, item.stackLimit);
                left -= t.stackCount;
                GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
            }
            MoteMaker.ThrowText(cradle.DrawPos, map, "*shh*", 3f);
            Messages.Message(p.LabelShort + " has rocked a cradle in the drowned nursery, slowly, and the cloud of cradle lancelets over it came down into it, all " + n + " of them, and settled on the faded blanket, and went to sleep. " + p.LabelShort + " has lifted the whole sleeping catch out at once: " + (n * 2) + " cradle lancelets.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE NURSERY'S ROCKING HORSE (round 1329): at the start of a dive a rocking horse (the toyshop's, OS_PitFeature_
        // RockingHorse) stands among the cradles (PitMapMemory horsePlaced, horseNear and horseRidden: the nursery is its
        // own layer, so the toyshop's fields serve). Once a dive a diver who stays at it HorseLooks looks climbs on: by day
        // it only rocks them, and the cradles creak along (recreation, the toyshop's "rode the rocking horse" +4); at
        // night every cradle in the nursery rocks with it, all at once: each counts as rocked (and so towards the nursery
        // sleeping), and the lullaby comes out of the rider, and everything within earshot of them sleeps.
        public const int HorseLooks = 3;

        static void Horse(Map map, PitMapMemory mem, List<Thing> cradles, bool night)
        {
            ThingDef hd = DefDatabase<ThingDef>.GetNamedSilentFail(PitToyshop.HorseDef);
            if (hd == null) return;
            if (!mem.horsePlaced)
            {
                mem.horsePlaced = true;
                Thing by = cradles.RandomElement();
                IntVec3 c;
                if (CellFinder.TryFindRandomCellNear(by.Position, map, 5, x => x.Standable(map) && x.GetEdifice(map) == null && x.GetFirstItem(map) == null, out c))
                    GenSpawn.Spawn(hd, c, map);
                return;
            }
            if (mem.horseRidden.Count > 0) return;
            List<Thing> horses = map.listerThings.ThingsOfDef(hd);
            if (horses.Count == 0) return;
            Thing horse = horses[0];
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !p.Position.InHorDistOf(horse.Position, Reach)) { mem.horseNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.horseNear.TryGetValue(p.thingIDNumber, out n);
                mem.horseNear[p.thingIDNumber] = ++n;
                if (n < HorseLooks) { MoteMaker.ThrowText(horse.DrawPos, map, "*creak*", 2f); continue; }
                mem.horseNear.Clear();
                mem.horseRidden.Add(p.thingIDNumber);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(0.2f, JoyKindDefOf.Meditative);
                PitThoughts.Give(p, "OS_PitThought_RockingHorse");
                MoteMaker.ThrowText(horse.DrawPos, map, "*giddy-up*", 4f);
                int rocked = 0;
                for (int i = 0; i < cradles.Count; i++)
                {
                    MoteMaker.ThrowText(cradles[i].DrawPos, map, night ? "*rock, rock*" : "*creak*", 3f);
                    if (night && !mem.rocked.Contains(cradles[i].thingIDNumber)) { mem.rocked.Add(cradles[i].thingIDNumber); rocked++; }
                }
                if (night) { Lullaby(p, horse, map, mem); return; }
                Messages.Message(p.LabelShort + " has climbed up onto the rocking horse among the drowned nursery's cradles, far too big for it, and rocked, and every cradle in the room creaked along with it, a little, the way they do by day. At night, they say, they would all rock.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // THE NURSERY SLEEPS (round 689): once, when twelve cradles (or all there are) have been rocked in one dive, the
        // whole nursery goes still: every cradle stops, the pipefish stop humming, and the painted ducks and boats on the
        // ceiling come loose and sail away up into the dark. A letter; every colonist "the drowned nursery sleeps" (+3,
        // three days); and in the last cradle, under the blanket, a painted wooden boat (OS_PitToyBoat) to bring home.
        public const int AllCradles = 12;
        public const string BoatDef = "OS_PitToyBoat";

        static void Sleeps(Map map)
        {
            foreach (Map m in Find.Maps)
                foreach (Pawn c in m.mapPawns.FreeColonistsSpawned) PitThoughts.Give(c, "OS_PitThought_NurserySleeps");
            Pawn by = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) { by = p; break; }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BoatDef);
            if (def != null && by != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(def), by.Position, map, ThingPlaceMode.Near);
            Find.LetterStack.ReceiveLetter("The nursery sleeps", "Every cradle in the drowned nursery has been rocked, and now they have all stopped, at once, and the lullaby pipefish have stopped humming, and there is no sound at all down there.\n\nThen the painted ducks and boats on the ceiling came loose, one by one, and sailed away up into the dark, very slowly, the ducks in a line, the boats after them, until the ceiling was bare board.\n\nIn the last cradle, under the blanket, there was something after all: a little painted wooden boat, to bring home." + (by != null ? " " + by.LabelShort + " has it." : ""), LetterDefOf.PositiveEvent, by != null ? new LookTargets(by) : LookTargets.Invalid);
        }

        // THE PIPEFISH'S TUNE (round 1509): at night a diver who comes within TuneReach of a lullaby pipefish hears it
        // humming, very low, the tune the cradles rock to, and picks it up without meaning to, for the rest of the dive
        // (tuneHeard): a cradle rocks for them in TuneLooks looks, not Looks, and their lullaby carries TuneRange cells.
        public const string PipefishDef = "Fish_Pit_LullabyEel";
        public const float TuneReach = 4f, TuneRange = 18f;
        public const int TuneLooks = 2;

        static void Tune(Map map, PitMapMemory mem)
        {
            List<Pawn> pipes = PitLido.Alive(map, PipefishDef);
            if (pipes.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.tuneHeard.Contains(p.thingIDNumber)) continue;
                Pawn f = null;
                for (int i = 0; i < pipes.Count; i++) if (pipes[i].Position.InHorDistOf(p.Position, TuneReach)) { f = pipes[i]; break; }
                if (f == null) continue;
                mem.tuneHeard.Add(p.thingIDNumber);
                MoteMaker.ThrowText(f.DrawPos, map, "*hmm, hmm-hmm*", 2.5f);
                MoteMaker.ThrowText(p.DrawPos, map, "*hums along*", 3f);
                if (mem.toldTune) continue;
                mem.toldTune = true;
                Messages.Message(p.LabelShort + " has come close by a lullaby pipefish in the drowned nursery, upright in the dark between the cradles, and heard it humming, very low, the tune the cradles rock to, and has picked it up without meaning to. With the tune in their head, a cradle will rock for " + p.LabelShort + " sooner, and their lullaby will carry further, for the rest of the dive.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // the rattle boxfish (round 1582): by day it comes to a diver, the unhappiest first, and rattles at them
        public const string RattleFishDef = "Fish_Pit_RattleCrab";
        public const float RattleCome = 9f, RattleReach = 2.2f, LowBy = 0.1f;

        static bool Quiet(Pawn p) { return p.InMentalState && p.MentalStateDef != null && !p.MentalStateDef.IsAggro; }

        static bool Low(Pawn p)
        {
            if (p.needs == null || p.needs.mood == null || p.mindState == null || p.mindState.mentalBreaker == null) return false;
            return p.needs.mood.CurLevel < p.mindState.mentalBreaker.BreakThresholdMinor + LowBy;
        }

        static void Rattles(Map map, PitMapMemory mem)
        {
            List<Pawn> boxes = PitLido.Alive(map, RattleFishDef);
            if (boxes.Count == 0) return;
            foreach (Pawn box in boxes)
            {
                if (box.stances != null && box.stances.stunner != null && box.stances.stunner.Stunned) continue;
                Pawn best = null;
                float bestScore = float.MinValue;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead || mem.rattledFor.Contains(p.thingIDNumber) || !p.Position.InHorDistOf(box.Position, RattleCome)) continue;
                    float score = (Quiet(p) ? 200f : Low(p) ? 100f : 0f) - p.Position.DistanceTo(box.Position);
                    if (score > bestScore) { bestScore = score; best = p; }
                }
                if (best == null) continue;
                if (best.Position.InHorDistOf(box.Position, RattleReach)) { Rattle(box, best, map, mem); continue; }
                if (box.CurJob != null && box.CurJob.def == JobDefOf.Goto) continue;
                IntVec3 to;
                if (!CellFinder.TryFindRandomReachableNearbyCell(best.Position, map, 1.9f, TraverseParms.For(box), c => c.Standable(map) && c != best.Position, null, out to)) continue;
                Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
                job.locomotionUrgency = LocomotionUrgency.Walk;
                box.jobs.StartJob(job, JobCondition.InterruptForced);
                if (Rand.Chance(0.3f)) MoteMaker.ThrowText(box.DrawPos, map, "*rattle?*", 2f);
            }
        }

        static void Rattle(Pawn box, Pawn p, Map map, PitMapMemory mem)
        {
            mem.rattledFor.Add(p.thingIDNumber);
            bool broke = Quiet(p);
            bool needed = broke || Low(p);
            if (broke && p.MentalState != null) p.MentalState.RecoverFromState();
            PitThoughts.Give(p, "OS_PitThought_RattledAt", needed ? 1 : 0);
            MoteMaker.ThrowText(box.DrawPos, map, "*rattle rattle*", 3.5f);
            MoteMaker.ThrowText(p.DrawPos, map, needed ? "*laughs, despite everything*" : "*laughs*", 3f);
            if (needed)
                Messages.Message("A rattle boxfish has swum up under " + p.LabelShort + "'s nose in the drowned nursery, a little pink box with a face, and shaken all its swallowed pebbles at them, very seriously, the way you would for a baby who was crying. " + (broke ? p.LabelShort + " stopped what they were doing, and looked at it, and laughed, and came back to themselves." : p.LabelShort + " has been low all dive, and laughed, despite everything, and feels a good deal better."), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            else if (!mem.toldRattle)
                Messages.Message("A rattle boxfish has come rattling across the drowned nursery's floorboards to " + p.LabelShort + " and shaken its pebbles at them, the way you would for a baby. " + p.LabelShort + " laughed. It goes first to whoever looks unhappiest.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            mem.toldRattle = true;
        }

        // a drowned blanket (round 681): by day, now and then, a diver by a cradle lifts its blanket out, once a dive
        public const string BlanketDef = "OS_PitDrownedBlanket";
        public const float BlanketChance = 0.25f;

        static void Blanket(Pawn p, Thing cradle, Map map)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BlanketDef);
            if (def == null) return;
            GenPlace.TryPlaceThing(ThingMaker.MakeThing(def), p.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(cradle.DrawPos, map, "*a blanket*", 3f);
            try { OldBogey.BlanketTaken(map, cradle.Position); }      // it wants its blanket back (PitOldBogey.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Old Bogey's blanket: " + e, 81241781); }
            Messages.Message(p.LabelShort + " has lifted the faded blanket out of one of the drowned nursery's cradles. It is soft, still, after everything, and warm, which it should not be. The cradle stopped rocking.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Lullaby(Pawn p, Thing cradle, Map map, PitMapMemory mem)
        {
            int slept = 0; bool bogey = false;
            bool tune = mem != null && mem.tuneHeard.Contains(p.thingIDNumber);
            float range = tune ? TuneRange : LullabyRange;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.stances == null || f.stances.stunner == null || !f.Position.InHorDistOf(cradle.Position, range)) continue;
                if (OldBogey.IsIt(f)) continue;                     // it only blinks (OldBogey.Lullaby, below)
                f.stances.stunner.StunFor(Asleep, null, false, false, false);
                if (f.Fish != null && f.Fish.defName == "Fish_Pit_BogeyShark") bogey = true;
                slept++;
            }
            PitThoughts.Give(p, "OS_PitThought_Lullaby");
            MoteMaker.ThrowText(p.DrawPos, map, "*hush now*", 4f);
            try { OldBogey.Lullaby(map, cradle.Position); }           // asleep, it settles; up, it blinks (PitOldBogey.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Old Bogey's lullaby: " + e, 81241785); }
            if (cradle.def.defName != CradleDef)        // the rocking horse (round 1329)
            {
                Messages.Message(p.LabelShort + " has climbed up onto the rocking horse in the drowned nursery and rocked, and every cradle in the room rocked with it, all at once, creaking together like a ship, and " + p.LabelShort + " found themselves singing the lullaby. " + (slept == 0 ? "There was nothing near to hear it." : (slept == 1 ? "The one creature" : "Every creature, " + slept + " of them,") + " within earshot has gone to sleep where it swam" + (bogey ? ", the bogey frogfish too" : "") + ", for about an hour." + (tune ? " They had the pipefish's tune exactly, and it carried a long way." : "")), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            Messages.Message(p.LabelShort + " has rocked a cradle in the drowned nursery, slowly, a long while, and found themselves singing, very low, a lullaby they did not know they knew. " + (slept == 0 ? "There was nothing near to hear it." : (slept == 1 ? "The one creature" : "Every creature, " + slept + " of them,") + " within earshot has gone to sleep where it swam" + (bogey ? ", the bogey frogfish too" : "") + ", for about an hour." + (tune ? " They had the pipefish's tune exactly, and it carried a long way." : "")), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
