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

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null || mem.lostFinds >= Finds) return;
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
}
