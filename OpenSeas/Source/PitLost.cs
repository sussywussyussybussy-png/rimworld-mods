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
//  - THE CLERK CRAB AND THE CLAIM TICKET (round 631, Report, Claim). A diver who stays close to the clerk crab (within
//    two steps) for six looks has reported something lost, and the crab punches them a claim ticket (OS_PitClaimTicket,
//    CompClaimTicket: its number, and what it is for). Once a dive. What they report is a colonist who has died, if the
//    colony has lost any (the one longest gone first, each only once: PitLog.reported); otherwise "something not lost
//    yet". The ticket is no good on the dive it was punched (the shelves have not been told). Brought down to the lost
//    property office another time (carried, in a pocket, or lying near a diver at a shelf), it is claimed at the
//    shelves: for a dead colonist, their own lost thing (an OS_PitLostThing in their name); everybody who thought well
//    of them is glad of it (+6). For something not lost yet, a good find from the shelves, in good repair.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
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

        public const string TicketDef = "OS_PitClaimTicket", Clerk = "Fish_Pit_ClerkCrab";
        public const int Reporting = 6;
        static readonly Dictionary<int, int> reporting = new Dictionary<int, int>();     // diver -> looks at the clerk (not saved)

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            try { Report(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the clerk crab: " + e, 81224021); }
            try { Claim(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a claim ticket: " + e, 81224022); }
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
            Thing t = null;
            float r = Rand.Value;
            if (r < 0.2f) { t = ThingMaker.MakeThing(ThingDefOf.Silver); t.stackCount = Rand.RangeInclusive(20, 60); }
            else if (r < 0.35f) { t = ThingMaker.MakeThing(ThingDefOf.MedicineIndustrial); t.stackCount = Rand.RangeInclusive(1, 2); }
            else if (r < 0.5f) { t = ThingMaker.MakeThing(ThingDefOf.ComponentIndustrial); t.stackCount = Rand.RangeInclusive(1, 3); }
            else if (r < 0.62f) { t = ThingMaker.MakeThing(ThingDefOf.Cloth); t.stackCount = Rand.RangeInclusive(10, 25); }
            else if (r < 0.85f) t = Old(d => d.IsApparel && d.techLevel <= TechLevel.Industrial && d.BaseMarketValue < 400f);
            else t = Old(d => d.IsMeleeWeapon && d.techLevel <= TechLevel.Medieval && d.BaseMarketValue < 300f);
            if (t == null) { t = ThingMaker.MakeThing(ThingDefOf.Silver); t.stackCount = Rand.RangeInclusive(20, 60); }
            if (!GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near)) return;
            Messages.Message(p.LabelShort + " has found " + t.LabelNoCount + " on the shelves of the lost property office. The tag says: \"Lost " + Where.RandomElement() + " by " + Owners.RandomElement() + ", " + Rand.RangeInclusive(3, 400) + " years ago. Unclaimed.\" It is claimed now.", new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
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

        // a diver who waits by the clerk crab reports something lost (round 631)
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
                    "The clerk crab came along the counter, very slowly, and stopped in front of " + p.LabelShort + ", and waited, the way clerks wait, until " + p.LabelShort + " found themselves saying what they had lost.\n\n"
                    + (dead != null ? "They said: " + dead.LabelShort + ". The crab wrote it down in no language, as if it were the most ordinary thing in the world." : "They could not think of anything. The crab wrote something down anyway: \"something not lost yet\".")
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

        public override void PostExposeData()
        {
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

    // a claim ticket from the clerk crab (round 631)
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
}
