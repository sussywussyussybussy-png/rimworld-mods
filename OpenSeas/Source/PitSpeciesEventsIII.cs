// SPECIES EVENTS, III (13 Dec). More things that happen in the cesspit because of one kind of creature and no other, the
// same way as the first two sets (PitSpeciesEvents.cs, PitSpeciesEventsII.cs): rare, seen at most once a dive (once a
// creature, where it says so), and only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer,
// from PitHunt. Not saved: a new dive can see it all again.
//
//  - THE LIVING FOSSIL (the coelacanth, the brine lake): a coelacanth within eight cells of a diver, one check in twenty:
//    it hangs head down, as they do, moving its four lobed fins like legs, a fish that was old before there were
//    dinosaurs. The diver who sees it learns from it (Intellectual +300 experience) and remembers it
//    (OS_PitThought_SawLivingFossil, +4, a day). Once a dive. A message.
//  - THE OLD HARPOON (the bowhead, the aurora shelf): a bowhead within ten cells of a diver, one check in thirty: it rolls,
//    and a harpoon point, hand-forged, a hundred years and more in its blubber, works loose and sinks at the diver's feet
//    (a spear, poor and worn, if the game has one; else a little steel). Bowheads live two hundred years. Once a whale.
//    A message.
//  - THE WALK (the batfish, the drowned hall): a batfish within six cells of a diver, one check in twenty: it gets up on
//    its fins and walks over to the diver across the floor, red lips pursed, and looks up at them. Every diver within
//    six cells laughs (OS_PitThought_WalkingFish, +2, half a day; a little recreation). Once a dive. A message.
//  - THE OLD ONE (the archelon, the drowned city): an archelon within six cells of a diver, one check in twenty-five:
//    the great old turtle lets the diver scrape the barnacles off its shell, and leans into it. The diver learns
//    something of handling animals (Animals +250 experience) and is the better for it (OS_PitThought_OldTurtle, +3,
//    half a day). Once a turtle. A message.
//
// ErrorOnce 81241171 (81241172 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsIII
    {
        public const string Coelacanth = "Fish_Pit_Coelacanth", Bowhead = "Fish_Pit_Bowhead", Batfish = "Fish_Pit_Batfish", Archelon = "Fish_Pit_Archelon";
        public const string FossilThought = "OS_PitThought_SawLivingFossil", WalkThought = "OS_PitThought_WalkingFish", TurtleThought = "OS_PitThought_OldTurtle";
        public const float FossilXp = 300f, TurtleXp = 250f, WalkJoy = 0.08f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 625; return; }       // a quarter check after the second set's
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn fossil = null, walker = null; List<FishPawn> whales = null, turtles = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                string d = f.Fish.defName;
                if (d == Coelacanth) fossil = f;
                else if (d == Batfish) walker = f;
                else if (d == Bowhead) { if (whales == null) whales = new List<FishPawn>(); whales.Add(f); }
                else if (d == Archelon) { if (turtles == null) turtles = new List<FishPawn>(); turtles.Add(f); }
            }
            try
            {
                if (fossil != null) Fossil(map, fossil, divers);
                if (whales != null) Harpoon(map, whales, divers);
                if (walker != null) Walk(map, walker, divers);
                if (turtles != null) OldOne(map, turtles, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (III): " + e, 81241171); }
        }

        static Pawn Near(List<Pawn> divers, IntVec3 c, float r)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (p != null && p.Spawned && !p.Dead && !p.Downed && p.Position.InHorDistOf(c, r) && p.RaceProps.Humanlike) return p;
            }
            return null;
        }

        static void Remember(Pawn p, string def)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        static void Learn(Pawn p, SkillDef skill, float xp)
        {
            if (p.skills == null || skill == null) return;
            SkillRecord s = p.skills.GetSkill(skill);
            if (s != null && !s.TotallyDisabled) s.Learn(xp, true);
        }

        // ---- the living fossil
        static void Fossil(Map map, FishPawn c, List<Pawn> divers)
        {
            if (seen.Contains("fossil")) return;
            Pawn who = Near(divers, c.Position, 8f);
            if (who == null || !Rand.Chance(1f / 20f)) return;
            seen.Add("fossil");
            Learn(who, SkillDefOf.Intellectual, FossilXp);
            Remember(who, FossilThought);
            MoteMaker.ThrowText(c.DrawPos, map, "*older than dinosaurs*", new Color(0.75f, 0.85f, 1f), 3.5f);
            Messages.Message(who.LabelShort + " watched a coelacanth hanging head down in the brine, steel-blue with white flecks, moving its four lobed fins one after another like legs walking on nothing. It is a fish that was old before there were dinosaurs, and everyone thought it was gone, until one turned up in a net. " + who.LabelShort + " won't forget it.",
                new LookTargets(c), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the old harpoon
        static void Harpoon(Map map, List<FishPawn> whales, List<Pawn> divers)
        {
            for (int i = 0; i < whales.Count; i++)
            {
                FishPawn w = whales[i];
                string key = "harpoon" + w.thingIDNumber;
                if (seen.Contains(key)) continue;
                Pawn who = Near(divers, w.Position, 10f);
                if (who == null || !Rand.Chance(1f / 30f)) continue;
                seen.Add(key);
                Thing t = null;
                ThingDef spear = DefDatabase<ThingDef>.GetNamedSilentFail("MeleeWeapon_Spear");
                if (spear != null)
                {
                    ThingDef stuff = spear.MadeFromStuff ? (DefDatabase<ThingDef>.GetNamedSilentFail("Steel") ?? GenStuff.DefaultStuffFor(spear)) : null;
                    t = ThingMaker.MakeThing(spear, stuff);
                    CompQuality q = t.TryGetComp<CompQuality>();
                    if (q != null) q.SetQuality(QualityCategory.Poor, ArtGenerationContext.Outsider);
                    if (t.def.useHitPoints) t.HitPoints = Mathf.Max(1, Mathf.RoundToInt(t.MaxHitPoints * 0.35f));
                }
                else
                {
                    ThingDef steel = DefDatabase<ThingDef>.GetNamedSilentFail("Steel");
                    if (steel == null) return;
                    t = ThingMaker.MakeThing(steel);
                    t.stackCount = 6;
                }
                GenPlace.TryPlaceThing(t, who.Position, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(w.DrawPos, map, "*something works loose*", new Color(0.85f, 0.85f, 0.8f), 3.5f);
                Messages.Message("A bowhead rolled over beside " + who.LabelShort + ", slow as a ship, and something worked loose from the blubber of its neck and sank: a harpoon point, hand-forged, black with age, of a kind nobody has made for a hundred years and more. It has been carrying it all that time. Bowheads live two hundred years.",
                    new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---- the walk
        static void Walk(Map map, FishPawn b, List<Pawn> divers)
        {
            if (seen.Contains("walk")) return;
            Pawn who = Near(divers, b.Position, 6f);
            if (who == null || !Rand.Chance(1f / 20f)) return;
            seen.Add("walk");
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (p == null || p.Dead || !p.Spawned || !p.RaceProps.Humanlike || !p.Position.InHorDistOf(b.Position, 6f)) continue;
                Remember(p, WalkThought);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(WalkJoy, JoyKindDefOf.Meditative);
            }
            MoteMaker.ThrowText(b.DrawPos, map, "*it walks*", new Color(1f, 0.6f, 0.6f), 3.5f);
            Messages.Message("A batfish got up on its fins on the drowned hall's floor and walked over to " + who.LabelShort + ", quite slowly, one fin and then the other, like somebody in shoes too big for them, and stopped, and looked up, with its bright red lips pursed. Nobody there could keep a straight face.",
                new LookTargets(b), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the old one
        static void OldOne(Map map, List<FishPawn> turtles, List<Pawn> divers)
        {
            for (int i = 0; i < turtles.Count; i++)
            {
                FishPawn t = turtles[i];
                string key = "oldone" + t.thingIDNumber;
                if (seen.Contains(key)) continue;
                Pawn who = Near(divers, t.Position, 6f);
                if (who == null || !Rand.Chance(1f / 25f)) continue;
                seen.Add(key);
                Learn(who, SkillDefOf.Animals, TurtleXp);
                Remember(who, TurtleThought);
                MoteMaker.ThrowText(t.DrawPos, map, "*it leans into it*", new Color(0.8f, 0.9f, 0.7f), 3.5f);
                Messages.Message("The old archelon let " + who.LabelShort + " come up to it in the streets of the drowned city and scrape the barnacles off its great shell, a shell as wide as a cart, and it leaned into the scraping like an old dog having its back scratched, and shut its eyes.",
                    new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }
    }
}
