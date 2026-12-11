// THE LOST PROPERTY OFFICE (round 630), a stratum below the unbottom. Shelves go up out of sight, and on them is
// everything the sea ever took: odd shoes, umbrellas, spectacles, anchors, a rocking horse, ten thousand single gloves,
// each with a brown paper tag tied on with string. Every 250 ticks on a cesspit layer, from PitHunt:
//  - LOOKING THROUGH THE SHELVES. A diver standing at one of the shelves (within a step) now and then finds something
//    (a chance each look, six finds a dive, PitMapMemory.lostFinds): silver, medicine, components, cloth, an old coat or
//    hat, an old blade. Each has a tag: who lost it, where, and how long ago. A message says so.
//  - YOUR OWN LOST THING. Once in their life (PitLog.lostOwn), a diver searching the shelves may find, instead, the
//    thing they lost when they were small: a tin soldier, a blue marble, a rag rabbit with one ear. Its tag has their
//    name on it, in a hand they half know, and their childhood (the backstory's title). They are very glad (+10 for ten
//    days) and a letter tells it. They bring it home (OS_PitLostThing, CompLostThing remembers whose and what), and it
//    is a pretty thing to have about (Beauty).
//  - THE CLERK SHRIMP AND THE CLAIM TICKET (round 631, Report, Claim). A diver who stays close to the clerk shrimp (within
//    two steps) for six looks has reported something lost, and the shrimp punches them a claim ticket (OS_PitClaimTicket,
//    CompClaimTicket: its number, and what it is for). Once a dive. What they report is a colonist who has died, if the
//    colony has lost any (the one longest gone first, each only once: PitLog.reported); otherwise "something not lost
//    yet". The ticket is no good on the dive it was punched (the shelves have not been told). Brought down to the lost
//    property office another time (carried, in a pocket, or lying near a diver at a shelf), it is claimed at the
//    shelves: for a dead colonist, their own lost thing (an OS_PitLostThing in their name); everybody who thought well
//    of them is glad of it (+6). For something not lost yet, a good find from the shelves, in good repair.
//  - AFTER CLOSING (round 632, Porter, Returned). At three in the night, if the night porter is alive on the layer, it
//    goes round and files everything left lying on the floor that nobody is standing near (up to twenty things a night:
//    the colony's things and its finds alike, not corpses). They are gone, and a message says so; but they are not lost:
//    they are kept (PitLog.filed, forty at most), and the next time a diver stands at the shelves of the lost property
//    office, on this dive or another, they are all handed back, with fresh tags: "left on the floor". Kill the porter
//    and nothing is filed. A diver asleep on the layer at three is found by the porter too, and wakes up with a brown
//    paper tag tied to their ankle (-1, a little funny, a little not).
//  - ON THEIR GRAVE (round 633, Graves, hourly from PitBottles). A dead colonist's lost thing, claimed with a ticket
//    (CompLostThing.dead remembers whose), set down on or beside their grave (or sarcophagus), comforts the colonists
//    who come by: anybody within six steps, in sight, who did not think ill of them, is glad of it (+4), and the first
//    time each does, their grief for that colonist ("my friend died") wears off half again as fast as it was going to
//    (PitLog-free: the thing remembers who it has comforted).
//  - LOST RECIPES (round 634). One find in eight on the shelves is a recipe card somebody lost (tagged "lost overboard
//    by the ship's cook", and so on): the pit sushi counter learns a creature's next dish from it, as the drowned
//    kitchen's cards teach it (PitImagine.FromCard). If there is nothing left to learn, it is an ordinary find.
//  - THE COAT CHECK (round 635, CoatStars, CoatTip). A claim ticket, claimed, leaves its stub (OS_PitTicketStub), torn
//    neatly along the perforation. A stub set down in reach of a sushi bar and the bar runs a coat check: every coat is
//    hung up and every diner given a numbered stub, the way the lost property office would do it. The review is a
//    quarter of a star better ("coats checked properly"), and diners tip a little more on the way out, when they get
//    their coats back and find them exactly as they left them.
//  - THE UNCLAIMED WALRUS, CLAIMED (round 636, Whale, Dawn). Nobody has ever come for it. A diver who holds out a claim
//    ticket for "something not lost yet" within three steps of the unclaimed walrus (the rare visitor; the ticket may be
//    one punched this very dive: the walrus is not on the shelves, and needs no telling) has claimed it. It gets up off
//    the bottom shelf, looks at them, and swims up the hole ahead of the party, and is gone from the layer. From then on
//    (PitLog.whale) it lives in the crystal water of the cesspit's beach: at dawn it hauls out and bellows, and everybody
//    awake within twenty steps of the water is glad to see it (+3); and about one dawn in three it has brought something
//    up from the lost property office's shelves, tag and all, and leaves it at the water's edge.
//  - LEFT BEHIND (round 637, LeftBehind; from the sushi bar's review). Now and then a visiting diner gets up from a
//    sushi bar and leaves something on the seat: a scarf, a hat, an umbrella, one glove (OS_LeftBehind, CompLeftBehind
//    remembers whose). Kept in reach of the bar, it is there the next time they dine, at any of the colony's bars, and
//    is handed back: three quarters of a star better ("given back the scarf they left last time"), and a diner whose
//    things are kept for them comes back: they are a regular from then on, if the book has room. Twice as often with a
//    coat check running (round 635): checked coats are the ones people forget.
//  - THE ATTENDANT, AND THE UNCALLED-FOR (round 638, CoatStars, Uncalled). With a coat check running and the last
//    exhibit (PitAquarium.LastExhibit) standing in reach of the bar, they attend it: they stand so still beside the
//    coats that nobody has ever had a coat looked after so carefully, and the review is another quarter of a star
//    better. And a left-behind thing whose owner will never come back for it (dead, or their people turned hostile) is
//    gone one night (each day at four, from PitBottles): things nobody calls for go, in the end, to the lost property
//    office. It is filed (PitLog.filed) and turns up on the shelves with the rest of the colony's filed things.
//  - LEFT IN THE CESSPIT (round 639, Left; from CesspitDive, as a layer goes). Before, whatever the party left lying on
//    a layer went with it. Now the best of it (worth fifteen silver or more, eight things at most, the most valuable
//    first) goes, in the end, to the lost property office, filed with the rest (PitLog.filed) and handed back at the
//    shelves. And a colonist who fell on a layer and was left there: their weapon is taken off them and filed too
//    (the body goes with the layer, as before).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitLost
    {
        public const string Key = "Lost", Shelf = "OS_PitFeature_LostShelf", LostDef = "OS_PitLostThing";
        public const int Finds = 6;
        public const float Chance = 0.08f, OwnChance = 0.35f;

        static readonly string[] Owners = { "M. Abernethy", "a Mrs Coyle", "Tobias, aged six", "the ship's cook", "H. Okonkwo", "a Miss Plaice", "J. Varga", "somebody called Wren", "the third mate", "Ada (\"please return\")", "R. Sallow", "an unnamed passenger" };
        static readonly string[] Where = { "overboard", "on a beach", "in the bath", "off a pier", "in a storm", "through a hole in a pocket", "down a well", "on purpose, and regretted" };
        static readonly string[] Toys = { "tin soldier", "blue marble", "rag rabbit with one ear", "wooden whistle", "drawing of a horse", "kite with no string", "spinning top", "little knife with a bone handle", "shell with a hole in it", "glass button", "lucky stone", "picture book with the last page gone" };

        public const string TicketDef = "OS_PitClaimTicket", Clerk = "Fish_Pit_ClerkCrab";     // the clerk shrimp (redesign 4)
        public const int Reporting = 6;
        static readonly Dictionary<int, int> reporting = new Dictionary<int, int>();     // diver -> looks at the clerk (not saved)

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            try { Report(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the clerk shrimp: " + e, 81224021); }
            try { ClaimWhale(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the unclaimed walrus: " + e, 81224028); }
            try { Claim(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a claim ticket: " + e, 81224022); }
            try { Porter(map, mem); Returned(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the night porter: " + e, 81224023); }
            if (mem.lostFinds >= Finds) return;
            ThingDef shelfDef = DefDatabase<ThingDef>.GetNamedSilentFail(Shelf);
            if (shelfDef == null) return;
            List<Thing> shelves = map.listerThings.ThingsOfDef(shelfDef);
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.Downed || !Rand.Chance(Chance)) continue;
                Thing shelf = null;
                for (int i = 0; i < shelves.Count; i++) if (shelves[i].Position.InHorDistOf(p.Position, 1.9f)) { shelf = shelves[i]; break; }
                if (shelf == null) continue;
                mem.lostFinds++;
                PitLog log = PitLog.Get;
                if (log != null && !log.lostOwn.Contains(p.thingIDNumber) && Rand.Chance(OwnChance) && Own(p, map, log)) return;
                Found(p, map);
                return;
            }
        }

        // something somebody else lost
        static void Found(Pawn p, Map map)
        {
            if (Rand.Chance(0.125f) && PitImagine.Get != null)
            {
                ThingDef learnt = null;
                try { learnt = PitImagine.Get.FromCard(p, "a recipe card from the shelves of the lost property office, tagged \"Lost " + Where.RandomElement() + " by " + Owners.RandomElement() + "\""); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a lost recipe: " + e, 81224025); }
                if (learnt != null) return;
            }
            Thing t = Gift();
            if (!GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near)) return;
            Messages.Message(p.LabelShort + " has found " + t.LabelNoCount + " on the shelves of the lost property office. The tag says: \"" + Tag() + "\" It is claimed now.", new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
        }

        static string Tag() { return "Lost " + Where.RandomElement() + " by " + Owners.RandomElement() + ", " + Rand.RangeInclusive(3, 400) + " years ago. Unclaimed."; }

        // ---------------------------------------------------------------- a lost umbrella, worn as a hat (round 1326)
        // One find in eight off the shelves (or from the walrus) is an old black umbrella with its handle cut short and a
        // strap on it (OS_PitLostUmbrella, headgear). Whoever wears it is never "soaking wet" from the rain: the memory
        // is refused when it is gained (a prefix on MemoryThoughtHandler.TryGainMemory / TryGainMemoryFast).
        public const string UmbrellaDef = "OS_PitLostUmbrella";
        public const float UmbrellaOdds = 0.125f;
        static ThingDef umbrellaDef;

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                MethodInfo fast = AccessTools.Method(typeof(MemoryThoughtHandler), "TryGainMemoryFast", new Type[] { typeof(ThoughtDef), typeof(Precept) });
                if (fast != null) h.Patch(fast, new HarmonyMethod(typeof(PitLost), "Wet_Pre"));
                MethodInfo gain = AccessTools.Method(typeof(MemoryThoughtHandler), "TryGainMemory", new Type[] { typeof(ThoughtDef), typeof(Pawn), typeof(Precept) });
                if (gain != null) h.Patch(gain, new HarmonyMethod(typeof(PitLost), "Wet_Pre"));
                if (fast == null && gain == null) notes.Add("the lost umbrella: the memory methods were not found, so it does not keep the rain off");
            }
            catch (Exception e) { notes.Add("the lost umbrella: NOT made: " + e.Message); }
        }

        static bool Wet_Pre(MemoryThoughtHandler __instance, ThoughtDef __0)
        {
            try
            {
                if (__0 == null || __0 != ThoughtDefOf.SoakingWet || __instance == null) return true;
                Pawn p = __instance.pawn;
                if (p == null || p.apparel == null) return true;
                if (umbrellaDef == null) umbrellaDef = DefDatabase<ThingDef>.GetNamedSilentFail(UmbrellaDef);
                if (umbrellaDef == null) return true;
                List<Apparel> worn = p.apparel.WornApparel;
                for (int i = 0; i < worn.Count; i++) if (worn[i].def == umbrellaDef) return false;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lost umbrella: " + e, 81224531); }
            return true;
        }

        // something off the shelves (round 636: shared with the walrus)
        internal static Thing Gift()
        {
            Thing t = null;
            ThingDef brolly = DefDatabase<ThingDef>.GetNamedSilentFail(UmbrellaDef);      // round 1326: an old umbrella, sometimes
            if (brolly != null && Rand.Chance(UmbrellaOdds)) return ThingMaker.MakeThing(brolly);
            float r = Rand.Value;
            if (r < 0.2f) { t = ThingMaker.MakeThing(ThingDefOf.Silver); t.stackCount = Rand.RangeInclusive(20, 60); }
            else if (r < 0.35f) { t = ThingMaker.MakeThing(ThingDefOf.MedicineIndustrial); t.stackCount = Rand.RangeInclusive(1, 2); }
            else if (r < 0.5f) { t = ThingMaker.MakeThing(ThingDefOf.ComponentIndustrial); t.stackCount = Rand.RangeInclusive(1, 3); }
            else if (r < 0.62f) { t = ThingMaker.MakeThing(ThingDefOf.Cloth); t.stackCount = Rand.RangeInclusive(10, 25); }
            else if (r < 0.85f) t = Old(d => d.IsApparel && d.techLevel <= TechLevel.Industrial && d.BaseMarketValue < 400f);
            else t = Old(d => d.IsMeleeWeapon && d.techLevel <= TechLevel.Medieval && d.BaseMarketValue < 300f);
            if (t == null) { t = ThingMaker.MakeThing(ThingDefOf.Silver); t.stackCount = Rand.RangeInclusive(20, 60); }
            return t;
        }

        public const string Whale = "Fish_Pit_UnclaimedWhale";     // the unclaimed walrus (redesign 4)

        // a "not lost yet" ticket held out by the unclaimed walrus (round 636; a whale until redesign 4)
        static void ClaimWhale(Map map)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.whale) return;
            FishPawn whale = null;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == Whale) { whale = f; break; }
            }
            if (whale == null) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !p.Position.InHorDistOf(whale.Position, 3f)) continue;
                Thing ticket = TicketOn(p, map);
                CompClaimTicket ct = ticket == null ? null : ticket.TryGetComp<CompClaimTicket>();
                if (ct == null || ct.dead >= 0) continue;
                log.whale = true;
                ticket.Destroy(DestroyMode.Vanish);
                ThingDef stub = DefDatabase<ThingDef>.GetNamedSilentFail(StubDef);
                if (stub != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(stub), p.Position, map, ThingPlaceMode.Near);
                FleckMaker.WaterSplash(whale.DrawPos, map, 4f, 6f);
                whale.Destroy(DestroyMode.Vanish);
                Find.LetterStack.ReceiveLetter("Claimed: the unclaimed walrus",
                    p.LabelShort + " held out claim ticket number " + ct.number + ", for \"something not lost yet\", in front of the unclaimed walrus, not quite meaning to.\n\n"
                    + "The walrus looked at the ticket for a long time. Then it got up off the bottom shelf, where it had lain longer than anything else in the place, and looked at " + p.LabelShort + ", and swam away up the hole, slowly, ahead of the party, and was gone.\n\n"
                    + "Nobody had ever come for it. It lives in the crystal water of the cesspit's beach now. Look for it at dawn.",
                    LetterDefOf.PositiveEvent, new LookTargets(p));
                return;
            }
        }

        // hourly from PitBottles: the claimed walrus at dawn, in the crystal water (round 636)
        public static void Dawn()
        {
            PitLog log = PitLog.Get;
            Map m = CesspitDiving.Surface();
            if (log == null || !log.whale || m == null || GenLocalDate.HourOfDay(m) != 6) return;
            IntVec3 c;
            if (!CellFinder.TryFindRandomCell(m, x => CesspitFish.IsCrystal(x, m), out c)) return;
            FleckMaker.WaterSplash(c.ToVector3Shifted(), m, 5f, 8f);
            MoteMaker.ThrowText(c.ToVector3Shifted(), m, "the walrus bellows", 4f);
            foreach (Pawn p in m.mapPawns.FreeColonistsSpawned)
                if (p.Awake() && p.Position.InHorDistOf(c, 20f)) PitThoughts.Give(p, "OS_PitThought_WhaleBlew");
            if (!Rand.Chance(0.33f)) return;
            Thing t = Gift();
            IntVec3 edge;
            if (!CellFinder.TryFindRandomCellNear(c, m, 12, x => x.Standable(m) && !CesspitFish.IsCrystal(x, m), out edge)) return;
            if (GenPlace.TryPlaceThing(t, edge, m, ThingPlaceMode.Near))
                Messages.Message("The unclaimed walrus hauled out of the crystal water at dawn and bellowed, and left " + t.LabelNoCount + " at the water's edge: something from the lost property office's shelves, tag and all (\"" + Tag() + "\"). It seems to think the colony should have it.", new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Old(Predicate<ThingDef> ok)
        {
            var defs = new List<ThingDef>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
                if (d.tradeability != Tradeability.None && d.BaseMarketValue > 0f && d.category == ThingCategory.Item && ok(d)) defs.Add(d);
            if (defs.Count == 0) return null;
            ThingDef def = defs.RandomElement();
            Thing t = ThingMaker.MakeThing(def, def.MadeFromStuff ? GenStuff.DefaultStuffFor(def) : null);
            CompQuality q = t.TryGetComp<CompQuality>();
            if (q != null) q.SetQuality(QualityCategory.Poor, ArtGenerationContext.Outsider);
            t.HitPoints = Math.Max(1, (int)(t.MaxHitPoints * Rand.Range(0.4f, 0.8f)));
            return t;
        }

        public const string NightPorter = "Fish_Pit_NightPorter";     // a triggerfish since redesign 4 (a shark before)
        public const int FiledPerNight = 20, FiledMax = 40;

        // three in the night: the porter files what is left on the floor (round 632)
        static void Porter(Map map, PitMapMemory mem)
        {
            if (GenLocalDate.HourOfDay(PitBiomes.Clock() ?? map) != 3 || mem.porterNight == GenDate.DaysPassed) return;
            mem.porterNight = GenDate.DaysPassed;
            bool alive = false;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == NightPorter) { alive = true; break; }
            }
            if (!alive) return;
            PitLog log = PitLog.Get;
            if (log == null) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            var take = new List<Thing>();
            foreach (Thing t in map.listerThings.AllThings)
            {
                if (take.Count >= FiledPerNight || log.filed.Count + take.Count >= FiledMax) break;
                if (!t.Spawned || t.def.category != ThingCategory.Item || !t.def.EverHaulable || t is Corpse) continue;
                bool near = false;
                for (int j = 0; j < ours.Count; j++) if (ours[j].Position.InHorDistOf(t.Position, 4f)) { near = true; break; }
                if (!near) take.Add(t);
            }
            for (int i = 0; i < take.Count; i++) { take[i].DeSpawn(); log.filed.Add(take[i]); }
            if (take.Count > 0)
                Messages.Message("After closing, the night porter has been round the lost property office and filed everything left lying on the floor: " + take.Count + (take.Count == 1 ? " thing" : " things") + ", gone. They are not lost, only filed; the next time somebody stands at the shelves, they will be there, tagged.", MessageTypeDefOf.NegativeEvent, false);
            var tagged = new List<Pawn>();
            for (int j = 0; j < ours.Count; j++) if (!ours[j].Awake() && !ours[j].Dead) { tagged.Add(ours[j]); PitThoughts.Give(ours[j], "OS_PitThought_WokeTagged"); }
            if (tagged.Count > 0)
                Messages.Message(string.Join(", ", tagged.ConvertAll(x => x.LabelShort).ToArray()) + (tagged.Count == 1 ? " was" : " were") + " asleep when the night porter came round, and will wake up with a brown paper tag tied to an ankle: name, kind, \"found on the floor after closing\". Nothing else was taken. This time.", new LookTargets(tagged[0]), MessageTypeDefOf.NeutralEvent, false);
        }

        // anything the porter filed comes back at the shelves (round 632)
        static void Returned(Map map)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.filed.Count == 0) return;
            ThingDef shelfDef = DefDatabase<ThingDef>.GetNamedSilentFail(Shelf);
            if (shelfDef == null) return;
            List<Thing> shelves = map.listerThings.ThingsOfDef(shelfDef);
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.Downed) continue;
                bool at = false;
                for (int i = 0; i < shelves.Count; i++) if (shelves[i].Position.InHorDistOf(p.Position, 1.9f)) { at = true; break; }
                if (!at) continue;
                int n = 0;
                Thing first = null;
                var back = new List<Thing>(log.filed);
                log.filed.Clear();
                for (int i = 0; i < back.Count; i++)
                {
                    if (back[i] == null || back[i].Destroyed) continue;
                    if (GenPlace.TryPlaceThing(back[i], p.Position, map, ThingPlaceMode.Near)) { n++; if (first == null) first = back[i]; }
                }
                if (n > 0)
                    Messages.Message(p.LabelShort + " has found the party's things on the shelves, " + n + " of them, all filed by the night porter, each with a fresh tag: \"Left on the floor. Unclaimed.\" They are claimed now.", new LookTargets(first), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // hourly: a dead colonist's lost thing on their grave (round 633)
        public static void Graves()
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LostDef);
            if (def == null) return;
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
            {
                Map map = maps[m];
                if (!map.IsPlayerHome) continue;
                List<Thing> things = map.listerThings.ThingsOfDef(def);
                for (int i = 0; i < things.Count; i++)
                {
                    Thing t = things[i];
                    CompLostThing cl = t.TryGetComp<CompLostThing>();
                    if (cl == null || cl.dead < 0 || !t.Spawned) continue;
                    Building_Grave grave = GraveOf(t, map, cl.dead);
                    if (grave == null)
                    {
                        try { Kept(t, cl, map); }
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] a lost thing kept by a friend: " + e, 81224525); }
                        continue;
                    }
                    Pawn dead = grave.Corpse.InnerPawn;
                    try { Flowers(t, cl, grave, dead, map); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] fresh flowers on the grave: " + e, 81224532); }
                    foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    {
                        if (!p.Awake() || p.Dead || !p.Position.InHorDistOf(grave.Position, 6f) || !GenSight.LineOfSight(p.Position, grave.Position, map)) continue;
                        int op = 0;
                        try { if (p.relations != null) op = p.relations.OpinionOf(dead); } catch { }
                        if (op < 0) continue;
                        PitThoughts.Give(p, "OS_PitThought_ByTheirGrave");
                        if (cl.comforted.Contains(p.thingIDNumber)) continue;
                        cl.comforted.Add(p.thingIDNumber);
                        Soften(p, dead);
                        Messages.Message(p.LabelShort + " has stopped by " + dead.LabelShort + "'s grave and seen " + dead.LabelShort + "'s " + (cl.what ?? "lost thing") + " lying on it, called for at last, and stood a while. It is a little easier now.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
            }
        }

        // FRESH FLOWERS ON THE GRAVE (round 1327): the day a dead colonist's lost thing is first lying on their grave is
        // remembered (CompLostThing.graveDay/graveYear). Every year after, on that day, in the morning, there are fresh
        // flowers on the grave that nobody put there: a posy of white sea-pinks, still wet, with sand on the stems
        // (OS_PitGraveFlowers), and a message. Nobody in the colony has been down to the beach.
        public const string FlowersDef = "OS_PitGraveFlowers";
        static void Flowers(Thing t, CompLostThing cl, Building_Grave grave, Pawn dead, Map map)
        {
            int day = GenLocalDate.DayOfYear(map), year = GenLocalDate.Year(map);
            if (cl.graveDay < 0) { cl.graveDay = day; cl.graveYear = year; cl.flowersYear = year; return; }
            if (day != cl.graveDay || year <= cl.flowersYear || GenLocalDate.HourOfDay(map) < 6) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(FlowersDef);
            if (def == null) return;
            cl.flowersYear = year;
            Thing posy = ThingMaker.MakeThing(def);
            if (!GenPlace.TryPlaceThing(posy, grave.Position, map, ThingPlaceMode.Near)) return;
            Messages.Message("There are fresh flowers on " + dead.LabelShort + "'s grave this morning, by their " + (cl.what ?? "lost thing") + ": white sea-pinks, still wet, with sand on the stems. It is a year to the day since it was laid there. Nobody in the colony put them there.", new LookTargets(posy), MessageTypeDefOf.PositiveEvent, false);
        }

        // KEPT BY A FRIEND (round 1312): a dead colonist's lost thing, set down in the bedroom of somebody who was fond of
        // them (the room's bed is theirs, and they thought well of the dead, opinion 20 or more): they keep it. The first
        // time they are home with it, their grief eases as it does at the grave (Soften), and they are glad to have it
        // (+4 for five days). Once a colonist; kept in the same list as those comforted at the grave.
        static void Kept(Thing t, CompLostThing cl, Map map)
        {
            Room room = t.GetRoom();
            if (room == null || room.PsychologicallyOutdoors) return;
            Pawn dead = null;
            foreach (Pawn x in PawnsFinder.AllMapsWorldAndTemporary_AliveOrDead) if (x.thingIDNumber == cl.dead) { dead = x; break; }
            if (dead == null) return;
            foreach (Building_Bed bed in room.ContainedBeds)
            {
                List<Pawn> owners = bed.OwnersForReading;
                for (int i = 0; i < owners.Count; i++)
                {
                    Pawn p = owners[i];
                    if (p == null || p.Dead || !p.Spawned || p.Map != map || cl.comforted.Contains(p.thingIDNumber)) continue;
                    if (p.GetRoom() != room) continue;
                    int op = 0;
                    try { if (p.relations != null) op = p.relations.OpinionOf(dead); } catch { }
                    if (op < 20) continue;
                    cl.comforted.Add(p.thingIDNumber);
                    Soften(p, dead);
                    PitThoughts.Give(p, "OS_PitThought_KeptTheirThing");
                    Messages.Message(p.LabelShort + " has found " + dead.LabelShort + "'s " + (cl.what ?? "lost thing") + " in their room, and has kept it, on the shelf by the bed. It is a little easier now.", new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
                }
            }
        }

        static Building_Grave GraveOf(Thing t, Map map, int dead)
        {
            foreach (IntVec3 c in GenRadial.RadialCellsAround(t.Position, 1.9f, true))
            {
                if (!c.InBounds(map)) continue;
                List<Thing> here = c.GetThingList(map);
                for (int i = 0; i < here.Count; i++)
                {
                    Building_Grave g = here[i] as Building_Grave;
                    if (g != null && g.HasCorpse && g.Corpse.InnerPawn != null && g.Corpse.InnerPawn.thingIDNumber == dead) return g;
                }
            }
            return null;
        }

        // the grief for the dead wears off half again as fast from here (what is left of it, halved)
        internal static void Soften(Pawn p, Pawn dead)
        {
            if (p.needs == null || p.needs.mood == null) return;
            foreach (Thought_Memory m in p.needs.mood.thoughts.memories.Memories)
                if (m.otherPawn == dead && (m.def == ThoughtDefOf.PawnWithGoodOpinionDied || m.def.defName == "ColonistDied" || m.def.defName.StartsWith("KilledMy") || m.def.defName.StartsWith("My")))
                {
                    int left = m.DurationTicks - m.age;
                    if (left > 0) m.age += left / 2;
                }
        }

        public const string StubDef = "OS_PitTicketStub";

        // the LOST & FOUND sign (round 1313) is made of a stub and a curator's label, and keeps the coat check running too
        public const string SignDef = "OS_PitLostFoundSign";

        static bool Stub(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned) return false;
            string[] defs = { StubDef, SignDef };
            for (int k = 0; k < defs.Length; k++)
            {
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(defs[k]);
                if (def == null) continue;
                List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
                for (int i = 0; i < all.Count; i++) if (all[i].Spawned && all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) return true;
            }
            return false;
        }

        // a ticket stub in reach of a sushi bar: the coat check (round 635)
        public static float CoatStars(Building_SushiBar bar, ref string why)
        {
            if (!Stub(bar)) return 0f;
            why += ", coats checked properly, a numbered stub each";
            Pawn ex = PitAquarium.LastExhibit(bar.Map);
            if (ex != null && !ex.Downed && ex.Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius))
            {
                why += ", by " + ex.LabelShort + ", the last exhibit, who stood so still beside the coats that they might have been one";
                return 0.5f;
            }
            return 0.25f;
        }

        public const string LeftDef = "OS_LeftBehind";
        static readonly string[] Forgotten = { "scarf", "hat", "umbrella", "glove", "coat", "pair of spectacles", "walking stick", "shawl" };

        // a diner at a sushi bar: their thing handed back, or something left on the seat (round 637)
        public static float LeftBehind(Building_SushiBar bar, Pawn diner, ThingDef dish, ref string why)
        {
            if (bar == null || !bar.Spawned || diner == null || diner.Faction == Faction.OfPlayer || !diner.RaceProps.Humanlike) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LeftDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                CompLeftBehind lb = all[i].TryGetComp<CompLeftBehind>();
                if (lb == null || lb.owner != diner.thingIDNumber || !all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                string what = lb.what ?? "thing";
                all[i].Destroy(DestroyMode.Vanish);
                why += ", and was given back the " + what + " they left last time, kept for them with a stub on it";
                MoteMaker.ThrowText(diner.DrawPos, bar.Map, "My " + what + "!", 4f);
                BarWorld w = BarWorld.Get;
                bool made = false;
                if (w != null && !w.regulars.Contains(diner) && w.regulars.Count < Regulars.MostNow)
                {
                    w.regulars.Add(diner); w.regularSeen.Add(Find.TickManager.TicksGame); w.regularUsual.Add(dish == null ? "" : dish.defName); w.regularTab.Add(0);
                    Regulars.Keep(diner, true);
                    made = true;
                }
                Messages.Message(diner.LabelShort + " has been handed back the " + what + " they left at " + bar.Label + " last time, kept safe for them." + (made ? " A house that keeps your things is a house you come back to: they are a regular from now on." : ""), new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
                return 0.75f;
            }
            if (!Rand.Chance(Stub(bar) ? 0.06f : 0.03f)) return 0f;
            Thing t = ThingMaker.MakeThing(def);
            CompLeftBehind c = t.TryGetComp<CompLeftBehind>();
            if (c != null) { c.owner = diner.thingIDNumber; c.who = diner.LabelShort; c.what = Forgotten.RandomElement(); }
            if (GenPlace.TryPlaceThing(t, diner.Position, bar.Map, ThingPlaceMode.Near))
                Messages.Message(diner.LabelShort + " has left their " + (c != null ? c.what : "things") + " behind at " + bar.Label + ". Keep it in reach of a bar: if they come back, they will be glad of it.", new LookTargets(t), MessageTypeDefOf.NeutralEvent, false);
            return 0f;
        }

        // daily at four: left-behind things nobody will call for go to the lost property office (round 638)
        public static void Uncalled()
        {
            Map any = Find.CurrentMap ?? CesspitDiving.Surface();
            if (any == null || GenLocalDate.HourOfDay(any) != 4) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LeftDef);
            PitLog log = PitLog.Get;
            if (def == null || log == null) return;
            var go = new List<Thing>();
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
                foreach (Thing t in maps[m].listerThings.ThingsOfDef(def))
                {
                    CompLeftBehind lb = t.TryGetComp<CompLeftBehind>();
                    if (lb == null || lb.owner < 0) continue;
                    Pawn owner = null;
                    foreach (Pawn x in PawnsFinder.AllMapsWorldAndTemporary_AliveOrDead) if (x != null && x.thingIDNumber == lb.owner) { owner = x; break; }
                    if (owner == null || owner.Dead || owner.Destroyed || (owner.Faction != null && owner.Faction.HostileTo(Faction.OfPlayer))) go.Add(t);
                }
            for (int i = 0; i < go.Count && log.filed.Count < FiledMax; i++)
            {
                CompLeftBehind lb = go[i].TryGetComp<CompLeftBehind>();
                string what = lb != null && !lb.who.NullOrEmpty() ? lb.who + "'s " + lb.what : go[i].LabelNoCount;
                go[i].DeSpawn();
                log.filed.Add(go[i]);
                Messages.Message(what + " is gone from where it was kept. Nobody will be calling for it now, and things nobody calls for go, in the end, to the lost property office. It will be on the shelves.", MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // a layer is going: the best of what was left on it is filed (round 639)
        public static void Left(Map m)
        {
            PitLog log = PitLog.Get;
            if (m == null || log == null) return;
            var fallen = new List<string>();
            var corpses = new List<Corpse>();
            foreach (Thing t in m.listerThings.AllThings)
            {
                Corpse c = t as Corpse;
                if (c != null && c.Spawned && c.InnerPawn != null && c.InnerPawn.Faction == Faction.OfPlayer && c.InnerPawn.RaceProps.Humanlike) corpses.Add(c);
            }
            for (int i = 0; i < corpses.Count && log.filed.Count < FiledMax; i++)
            {
                Pawn dead = corpses[i].InnerPawn;
                if (dead.equipment == null || dead.equipment.Primary == null) continue;
                ThingWithComps eq = dead.equipment.Primary;
                dead.equipment.Remove(eq);
                log.filed.Add(eq);
                fallen.Add(dead.LabelShort + "'s " + eq.LabelNoCount);
            }
            try { PitStrand.Sink(corpses); }        // and the fallen themselves float up to the beach later (round 1117)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the fallen left on a layer: " + e, 81224380); }
            var left = new List<Thing>();
            foreach (Thing t in m.listerThings.AllThings)
                if (t.Spawned && t.def.category == ThingCategory.Item && t.def.EverHaulable && !(t is Corpse) && t.MarketValue * t.stackCount >= 15f) left.Add(t);
            left.Sort((a, b) => (b.MarketValue * b.stackCount).CompareTo(a.MarketValue * a.stackCount));
            int n = 0;
            for (int i = 0; i < left.Count && n < 8 && log.filed.Count < FiledMax; i++)
            {
                left[i].DeSpawn();
                log.filed.Add(left[i]);
                n++;
            }
            if (n > 0 || fallen.Count > 0)
                Messages.Message((n > 0 ? n + (n == 1 ? " thing" : " things") + " left lying on the layer did not go with it. " : "")
                    + (fallen.Count > 0 ? string.Join(", ", fallen.ToArray()) + (fallen.Count == 1 ? " was" : " were") + " taken gently off the fallen and kept. " : "")
                    + "Things left in the cesspit go, in the end, to the lost property office: they will be on its shelves.", MessageTypeDefOf.NeutralEvent, false);
        }

        public static float CoatTip(Building_SushiBar bar) { return Stub(bar) ? 0.05f : 0f; }

        // a diver who waits by the clerk shrimp reports something lost (round 631)
        static void Report(Map map, PitMapMemory mem)
        {
            if (mem.reported) return;
            FishPawn clerk = null;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && f.Spawned && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == Clerk) { clerk = f; break; }
            }
            if (clerk == null) { reporting.Clear(); return; }
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.Downed || !p.Position.InHorDistOf(clerk.Position, 2.5f)) { reporting.Remove(p.thingIDNumber); continue; }
                int n;
                reporting.TryGetValue(p.thingIDNumber, out n);
                n++;
                if (n < Reporting) { reporting[p.thingIDNumber] = n; continue; }
                reporting.Clear();
                mem.reported = true;
                PitLog log = PitLog.Get;
                Pawn dead = Missed(log);
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(TicketDef);
                if (def == null) return;
                Thing t = ThingMaker.MakeThing(def);
                CompClaimTicket ct = t.TryGetComp<CompClaimTicket>();
                if (ct != null)
                {
                    ct.number = Rand.RangeInclusive(1000, 99999);
                    ct.dead = dead != null ? dead.thingIDNumber : -1;
                    ct.what = dead != null ? dead.LabelShort : null;
                    ct.punchedOn = map.uniqueID;
                }
                if (dead != null && log != null) log.reported.Add(dead.thingIDNumber);
                GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
                Find.LetterStack.ReceiveLetter("Reported lost",
                    "The clerk shrimp came along the counter, very slowly, and stopped in front of " + p.LabelShort + ", and waited, the way clerks wait, until " + p.LabelShort + " found themselves saying what they had lost.\n\n"
                    + (dead != null ? "They said: " + dead.LabelShort + ". The shrimp wrote it down in no language, as if it were the most ordinary thing in the world." : "They could not think of anything. The shrimp wrote something down anyway: \"something not lost yet\".")
                    + "\n\nIt punched them a claim ticket, number " + (ct != null ? ct.number : 0) + ". The shelves have to be told, which takes time: the ticket can be claimed at the shelves of the lost property office on another dive, not this one. Keep it safe.",
                    LetterDefOf.NeutralEvent, new LookTargets(t));
                return;
            }
        }

        // the colonist longest dead who has not been reported yet, or null
        static Pawn Missed(PitLog log)
        {
            Pawn best = null;
            foreach (Pawn p in PawnsFinder.AllMapsWorldAndTemporary_AliveOrDead)
            {
                if (p == null || !p.Dead || p.Faction != Faction.OfPlayer || !p.RaceProps.Humanlike) continue;
                if (log != null && log.reported.Contains(p.thingIDNumber)) continue;
                if (best == null || p.thingIDNumber < best.thingIDNumber) best = p;
            }
            return best;
        }

        // a claim ticket brought down on another dive is claimed at the shelves (round 631)
        static void Claim(Map map)
        {
            ThingDef shelfDef = DefDatabase<ThingDef>.GetNamedSilentFail(Shelf);
            if (shelfDef == null) return;
            List<Thing> shelves = map.listerThings.ThingsOfDef(shelfDef);
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.Downed) continue;
                bool atShelf = false;
                for (int i = 0; i < shelves.Count; i++) if (shelves[i].Position.InHorDistOf(p.Position, 1.9f)) { atShelf = true; break; }
                if (!atShelf) continue;
                Thing ticket = TicketOn(p, map);
                if (ticket == null) continue;
                CompClaimTicket ct = ticket.TryGetComp<CompClaimTicket>();
                if (ct == null || ct.punchedOn == map.uniqueID) continue;
                Redeem(p, map, ct);
                ticket.Destroy(DestroyMode.Vanish);
                ThingDef stub = DefDatabase<ThingDef>.GetNamedSilentFail(StubDef);
                if (stub != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(stub), p.Position, map, ThingPlaceMode.Near);
                return;
            }
        }

        static Thing TicketOn(Pawn p, Map map)
        {
            if (p.carryTracker != null && p.carryTracker.CarriedThing != null && p.carryTracker.CarriedThing.def.defName == TicketDef) return p.carryTracker.CarriedThing;
            if (p.inventory != null)
                foreach (Thing t in p.inventory.innerContainer) if (t.def.defName == TicketDef) return t;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(p.Position, 2.9f, true))
            {
                if (!c.InBounds(map)) continue;
                List<Thing> here = c.GetThingList(map);
                for (int i = 0; i < here.Count; i++) if (here[i].def.defName == TicketDef) return here[i];
            }
            return null;
        }

        static void Redeem(Pawn p, Map map, CompClaimTicket ct)
        {
            Pawn dead = null;
            if (ct.dead >= 0)
                foreach (Pawn x in PawnsFinder.AllMapsWorldAndTemporary_AliveOrDead) if (x != null && x.thingIDNumber == ct.dead) { dead = x; break; }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LostDef);
            if (ct.dead >= 0 && def != null)
            {
                string name = dead != null ? dead.LabelShort : (ct.what ?? "somebody");
                string toy = Toys.RandomElement();
                Thing t = ThingMaker.MakeThing(def);
                CompLostThing cl = t.TryGetComp<CompLostThing>();
                if (cl != null) cl.dead = ct.dead;
                if (cl != null) { cl.who = name; cl.what = toy; cl.when = dead != null && dead.story != null && dead.story.Childhood != null ? dead.story.Childhood.TitleShortFor(dead.gender) : null; }
                GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
                var glad = new List<string>();
                if (dead != null)
                    foreach (Pawn o in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                    {
                        if (o.relations == null) continue;
                        int op;
                        try { op = o.relations.OpinionOf(dead); } catch { continue; }
                        if (op < 20) continue;
                        PitThoughts.Give(o, "OS_PitThought_TheirLostThing");
                        glad.Add(o.LabelShort);
                    }
                Find.LetterStack.ReceiveLetter("Claimed: " + name,
                    p.LabelShort + " held out claim ticket number " + ct.number + " at the shelves, and the shelves gave it up: a little brown paper parcel, tagged in a careful hand, \"" + name + ". To be called for.\"\n\n"
                    + "Inside it is " + name + "'s " + toy + ", the one they lost when they were small. They never got it back. Somebody has called for it now."
                    + (glad.Count > 0 ? "\n\n" + string.Join(", ", glad.ToArray()) + " will be glad of it." : ""),
                    LetterDefOf.PositiveEvent, new LookTargets(t));
                return;
            }
            Thing find = Old(d => (d.IsApparel || d.IsMeleeWeapon) && d.techLevel <= TechLevel.Industrial && d.BaseMarketValue >= 80f && d.BaseMarketValue < 800f);
            if (find != null)
            {
                CompQuality q = find.TryGetComp<CompQuality>();
                if (q != null) q.SetQuality(QualityCategory.Good, ArtGenerationContext.Outsider);
                find.HitPoints = find.MaxHitPoints;
            }
            else { find = ThingMaker.MakeThing(ThingDefOf.Silver); find.stackCount = 120; }
            GenPlace.TryPlaceThing(find, p.Position, map, ThingPlaceMode.Near);
            Messages.Message(p.LabelShort + " held out claim ticket number " + ct.number + ", for \"something not lost yet\", and the shelves gave up " + find.LabelNoCount + ", wrapped in brown paper, in good repair, as if it had been kept for them.", new LookTargets(find), MessageTypeDefOf.PositiveEvent, false);
        }

        // the diver's own lost thing, once in their life
        static bool Own(Pawn p, Map map, PitLog log)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LostDef);
            if (def == null) return false;
            string toy = Toys.RandomElement();
            string as_ = null;
            if (p.story != null && p.story.Childhood != null) as_ = p.story.Childhood.TitleShortFor(p.gender);
            Thing t = ThingMaker.MakeThing(def);
            CompLostThing cl = t.TryGetComp<CompLostThing>();
            if (cl != null) { cl.who = p.LabelShort; cl.what = toy; cl.when = as_; }
            if (!GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near)) return false;
            log.lostOwn.Add(p.thingIDNumber);
            PitThoughts.Give(p, "OS_PitThought_FoundMyLostThing");
            Find.LetterStack.ReceiveLetter("Lost property",
                p.LabelShort + " was looking along the shelves of the lost property office, at the shoes and the umbrellas and the spectacles, and stopped.\n\n"
                + "It was their " + toy + ". The one they lost when they were " + (as_.NullOrEmpty() ? "small" : "a " + as_.ToLower()) + ", and looked for for a week, and were told would turn up. It has a tag on it in brown ink, in a hand they half know: \"" + p.LabelShort + ". To be called for.\"\n\n"
                + "It had been waiting. " + p.LabelShort + " has put it inside their suit, against their chest, and will bring it home.",
                LetterDefOf.PositiveEvent, new LookTargets(t));
            return true;
        }
    }

    // whose the lost thing is (round 630)
    public class CompProperties_LostThing : CompProperties { public CompProperties_LostThing() { compClass = typeof(CompLostThing); } }

    public class CompLostThing : ThingComp
    {
        public string who, what, when;
        public int dead = -1;                                       // a dead colonist's, claimed with a ticket (round 633)
        public List<int> comforted = new List<int>();               // who has been comforted by it on the grave
        public int graveDay = -1, graveYear = -1, flowersYear = -1;  // the day it was first on the grave, and the last year of flowers (round 1327)

        public override void PostExposeData()
        {
            Scribe_Values.Look(ref dead, "osLostDead", -1);
            Scribe_Collections.Look(ref comforted, "osLostComforted", LookMode.Value);
            if (comforted == null) comforted = new List<int>();
            Scribe_Values.Look(ref graveDay, "osLostGraveDay", -1);
            Scribe_Values.Look(ref graveYear, "osLostGraveYear", -1);
            Scribe_Values.Look(ref flowersYear, "osLostFlowersYear", -1);
            Scribe_Values.Look(ref who, "osLostWho");
            Scribe_Values.Look(ref what, "osLostWhat");
            Scribe_Values.Look(ref when, "osLostWhen");
        }

        public override string CompInspectStringExtra()
        {
            if (who.NullOrEmpty()) return "The tag has come off.";
            return "The tag says: " + who + ". To be called for." + (when.NullOrEmpty() ? "" : "\nLost when they were " + Find.ActiveLanguageWorker.WithIndefiniteArticle(when.ToLower()) + ".");
        }

        public override string TransformLabel(string label) { return who.NullOrEmpty() || what.NullOrEmpty() ? label : who + "'s " + what; }

        public override bool AllowStackWith(Thing other) { return false; }
    }

    // a claim ticket from the clerk shrimp (round 631)
    public class CompProperties_ClaimTicket : CompProperties { public CompProperties_ClaimTicket() { compClass = typeof(CompClaimTicket); } }

    public class CompClaimTicket : ThingComp
    {
        public int number, dead = -1, punchedOn = -1;
        public string what;

        public override void PostExposeData()
        {
            Scribe_Values.Look(ref number, "osTicketNumber", 0);
            Scribe_Values.Look(ref dead, "osTicketDead", -1);
            Scribe_Values.Look(ref punchedOn, "osTicketMap", -1);
            Scribe_Values.Look(ref what, "osTicketWhat");
        }

        public override string CompInspectStringExtra()
        {
            return "No. " + number + ". For: " + (what.NullOrEmpty() ? "something not lost yet" : what) + ".\nClaim at the shelves of the lost property office, on another dive.";
        }

        public override string TransformLabel(string label) { return label + " no. " + number; }

        public override bool AllowStackWith(Thing other) { return false; }
    }

    // something a diner left at the bar (round 637)
    public class CompProperties_LeftBehind : CompProperties { public CompProperties_LeftBehind() { compClass = typeof(CompLeftBehind); } }

    public class CompLeftBehind : ThingComp
    {
        public int owner = -1;
        public string who, what;

        public override void PostExposeData()
        {
            Scribe_Values.Look(ref owner, "osLeftOwner", -1);
            Scribe_Values.Look(ref who, "osLeftWho");
            Scribe_Values.Look(ref what, "osLeftWhat");
        }

        public override string CompInspectStringExtra()
        {
            return who.NullOrEmpty() ? null : "Left at the bar by " + who + ". Kept in reach of a sushi bar, it is handed back when they next dine.";
        }

        public override string TransformLabel(string label) { return who.NullOrEmpty() || what.NullOrEmpty() ? label : who + "'s " + what; }

        public override bool AllowStackWith(Thing other) { return false; }
    }
}
