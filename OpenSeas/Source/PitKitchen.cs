// THE DROWNED KITCHEN (round 606), a stratum below the unbottom: a kitchen bigger than a town, with its stoves still lit
// and nobody cooking. Every 250 ticks on a cesspit layer, from PitHunt:
//  - LESSONS AT THE STOVE. A diver standing by a drowned stove (within two cells) learns cooking, as if somebody were
//    showing them: a little cooking experience every few seconds.
//  - THE NIGHT SHIFT. Once a night, after ten, while the colony is on the layer, somebody leaves a plate on one of the
//    stoves: a fine meal (now and then a lavish one), still warm. A message says where.
//  - THE STOCKPOT TURTLE (the rare visitor; a stockpot donkey since redesign 88): divers within eight cells of it smell
//    what is simmering in the pot on its back
//    (+5). Butchered, it gives the meals that were in it (PitKeepsakes).
//    Round 608: the plate is left by the pale cook (see NightShift).
//  - THE RECIPE SHELVES (round 607). The first time the layer ticks, four old kitchen dressers are put up beside
//    stoves. A diver who stands at one searches it (one chance in four every few seconds) and finds an old recipe card:
//    the pit sushi counter learns one creature's next dish, as if Bank had imagined it (PitImagine.FromCard). Each
//    dresser has one card.
//    Round 609: once its card is gone, a dresser searched again gives up a sealed jar from the back of a shelf
//    (OS_PitPickleJar), one a dresser. The seal will not give at the pressure down here: opened on the surface, it is a
//    pit creature pickled in a season that is not this one (CompUseEffect_PitPickleJar, below).
//  - FOLLOWING THE PALE COOK (round 1420, Follow). A diver who does not walk up to the pale cook but keeps at a
//    distance from it (between Meet and FollowFar cells) FollowLooks looks running, once a dive (cookFollowed), sees it
//    put down its spoon and walk away, and they go after it: it goes through a door in the kitchen wall that was not
//    there, and is gone, and the door stands open on the cook's own larder: a lavish plate, a sealed jar and a recipe
//    card (as the dressers give). "followed the pale cook" (+4). A letter.
//  - A TASTE FROM THE LADLE (round 1496, Shovelers). By day a ladle shoveler (Fish_Pit_LadleEel), which swims round the
//    great pots stirring them, that comes within ShovelerReach of a diver, once a dive each (ladleTasted), holds up its
//    bill full and dripping for them to taste, the way a cook holds out a spoon: one of Tastes. They are a little less
//    hungry (TasteFood of a full stomach), learn something of how it should taste (TasteLesson cooking experience), and
//    have OS_PitThought_TasteFromTheLadle (+3). A diver with Cooking TasterSkill or more knows what the pot wants and
//    says so; the shoveler stirs it in, and once a dive (potPutRight) the smell over the whole kitchen comes right:
//    every other colonist on the layer has OS_PitThought_PotPutRight (+2). ErrorOnce 81237261.
//  - THE SCULLIONS' SWEEPINGS (round 1586, Sweepings). The scullions (Fish_Pit_Scullion, the night roster) clear every
//    crumb off the floor in the night, and push what they cannot eat under the stoves, out of a cook's way. On a
//    morning (SweepFrom to SweepTill) after a night they were about while the colony was down (scullionSeen), the first
//    diver to come to a stove (within SweepReach) reaches under it, once a morning (sweptAt): a few silver in old
//    coins, one of Curios (said only), now and then a ring (SweepRing), a sealed jar (SweepJar), and one time in four a
//    recipe card (PitImagine.FromCard, as the dressers give). ErrorOnce 81237701, 81237702.
// What it remembers is kept with the layer (PitMapMemory). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitKitchen
    {
        public const string Key = "Kitchen", Stove = "OS_PitFeature_Stove", Turtle = "Fish_Pit_StockpotTurtle", Shelf = "OS_PitFeature_RecipeShelf";
        public const int Shelves = 4;
        public const string Jar = "OS_PitPickleJar";
        public const float SearchChance = 0.25f;
        public const float Lesson = 30f, Smell = 8f, LavishChance = 0.2f;
        public const string Shoveler = "Fish_Pit_LadleEel";
        public const float ShovelerReach = 2f, TasteFood = 0.3f, TasteLesson = 600f;
        public const int TasterSkill = 8;
        // What a ladle shoveler holds up to be tasted (round 1496).
        public static readonly string[] Tastes =
        {
            "a brown stock that has been going since before the water came, and is nowhere near done",
            "a soup of a kind nobody has made for a hundred years, thick and peppery, and it wanted more pepper",
            "custard, sweet and much too hot, the way custard always is",
            "gravy, and underneath the gravy, very faintly, the sea",
            "a broth so clear they could see the bottom of the ladle through it, and it tasted of everything",
            "jam on the boil, which burned the tongue, and was worth it",
            "porridge with the salt in and not the sugar, the old way",
            "something green, with herbs in it from a garden that is under the water now",
        };

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef stoveDef = DefDatabase<ThingDef>.GetNamedSilentFail(Stove);
            List<Thing> stoves = stoveDef == null ? new List<Thing>() : map.listerThings.ThingsOfDef(stoveDef);
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.skills == null) continue;
                SkillRecord cook = p.skills.GetSkill(SkillDefOf.Cooking);
                if (cook == null || cook.TotallyDisabled) continue;
                for (int i = 0; i < stoves.Count; i++)
                    if (stoves[i].Position.InHorDistOf(p.Position, 2.5f)) { cook.Learn(Lesson, false); break; }
            }
            NightShift(map, stoves, ours, mem);
            try { RecipeShelves(map, stoves, ours, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned kitchen's recipe shelves: " + e, 81224001); }
            try { Shovelers(map, ours, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned kitchen's ladle shovelers: " + e, 81237261); }
            try { Sweepings(map, stoves, ours, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the scullions' sweepings: " + e, 81237701); }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && f.Spawned && f.Fish != null && f.Fish.defName == Turtle) PitThoughts.Near(map, f.Position, Smell, "OS_PitThought_Stockpot", false);     // a smell, not a sight (round 1666)
            }
        }

        // ---------------------------------------------------------------- a taste from the ladle (round 1496)
        static void Shovelers(Map map, IReadOnlyList<Pawn> ours, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> ducks = PitLido.Alive(map, Shoveler);
            if (ducks.Count == 0) return;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.Downed || mem.ladleTasted.Contains(p.thingIDNumber)) continue;
                Pawn duck = null;
                for (int i = 0; i < ducks.Count; i++) if (ducks[i].Position.InHorDistOf(p.Position, ShovelerReach)) { duck = ducks[i]; break; }
                if (duck == null) continue;
                mem.ladleTasted.Add(p.thingIDNumber);
                string taste = Tastes.RandomElement();
                if (p.needs != null && p.needs.food != null) p.needs.food.CurLevelPercentage = Math.Min(1f, p.needs.food.CurLevelPercentage + TasteFood);
                SkillRecord cook = p.skills == null ? null : p.skills.GetSkill(SkillDefOf.Cooking);
                bool knows = false;
                if (cook != null && !cook.TotallyDisabled)
                {
                    knows = cook.Level >= TasterSkill;
                    cook.Learn(TasteLesson, false);
                }
                PitThoughts.Give(p, "OS_PitThought_TasteFromTheLadle");
                MoteMaker.ThrowText(duck.DrawPos, map, "*taste this*", 3f);
                string msg = "A ladle paddlefish swam over to " + p.LabelShort + " out of one of the great copper pots of the drowned kitchen, with the ladle of its snout full and dripping, and held it up to them the way a cook holds out a spoon: taste this. It was " + taste + ".";
                if (knows && !mem.potPutRight)
                {
                    mem.potPutRight = true;
                    for (int k = 0; k < ours.Count; k++) if (ours[k] != p) PitThoughts.Give(ours[k], "OS_PitThought_PotPutRight");
                    MoteMaker.ThrowText(p.DrawPos, map, "*a pinch of salt*", 4f);
                    msg += " " + p.LabelShort + " knew at once what it wanted, and said so, and the paddlefish went back to its pot and stirred it in, round and round, and the smell over the whole kitchen changed, and was right.";
                }
                else if (knows) msg += " " + p.LabelShort + " told it what it wanted, and it went back to stir it in.";
                Messages.Message(msg, new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the scullions' sweepings (round 1586)
        public const string ScullionDef = "Fish_Pit_Scullion";
        public const float SweepReach = 2.5f, SweepCard = 0.25f, SweepJar = 0.15f, SweepRing = 0.1f;
        public const int SweepFrom = 6, SweepTill = 12;
        // what is left under a stove when every crumb has gone, a hundred years of it (said, not given)
        static readonly string[] Curios =
        {
            "a thimble", "three buttons off a cook's whites", "a wishbone, picked clean", "a bent teaspoon", "a cork",
            "a glass marble", "a key to nothing in the kitchen", "a tooth that is not a fish's", "a hairpin", "a pastry cutter shaped like a heart",
        };

        static void Sweepings(Map map, List<Thing> stoves, IReadOnlyList<Pawn> ours, PitMapMemory mem)
        {
            int now = Find.TickManager.TicksGame;
            if (PitBiomes.NightNow())
            {
                if (ours.Count > 0 && PitLido.Alive(map, ScullionDef).Count > 0) mem.scullionSeen = now;
                return;
            }
            int hour = GenLocalDate.HourOfDay(PitBiomes.Clock() ?? map);
            if (hour < SweepFrom || hour >= SweepTill || stoves.Count == 0) return;
            // out last night (seen in the dark within the half day), and not yet reached under for since
            if (mem.scullionSeen < 0 || now - mem.scullionSeen > GenDate.TicksPerDay / 2 || mem.sweptAt >= mem.scullionSeen) return;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.Downed || p.InMentalState) continue;
                Thing stove = null;
                for (int i = 0; i < stoves.Count; i++) if (stoves[i].Position.InHorDistOf(p.Position, SweepReach)) { stove = stoves[i]; break; }
                if (stove == null) continue;
                mem.sweptAt = now;
                IntVec3 at = p.Position;
                var found = new List<string>();
                Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
                silver.stackCount = Rand.RangeInclusive(4, 14);
                if (GenPlace.TryPlaceThing(silver, at, map, ThingPlaceMode.Near)) found.Add(silver.stackCount + " silver in old coins");
                ThingDef ringDef = DefDatabase<ThingDef>.GetNamedSilentFail(Swallowed.RingName);
                if (ringDef != null && Rand.Chance(SweepRing) && GenPlace.TryPlaceThing(ThingMaker.MakeThing(ringDef), at, map, ThingPlaceMode.Near))
                    found.Add("a ring somebody took off to make the pastry");
                ThingDef jarDef = DefDatabase<ThingDef>.GetNamedSilentFail(Jar);
                if (jarDef != null && Rand.Chance(SweepJar) && GenPlace.TryPlaceThing(ThingMaker.MakeThing(jarDef), at, map, ThingPlaceMode.Near))
                    found.Add("a sealed jar that rolled off a shelf");
                found.Add(Curios.RandomElement());
                bool card = Rand.Chance(SweepCard) && PitImagine.Get != null;
                if (card) found.Add("and a recipe card, face down");
                MoteMaker.ThrowText(stove.DrawPos, map, "*sweepings*", 3f);
                Messages.Message("The scullions were out in the drowned kitchen in the night, dozens of them, and every crumb is gone from the floor. What they could not eat they pushed under the stoves, out of a cook's way, and " + p.LabelShort + " has knelt and reached under one: " + string.Join(", ", found.ToArray()) + ".", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                if (card)
                {
                    try { PitImagine.Get.FromCard(p, "a recipe card the scullions swept under a stove of the drowned kitchen"); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the scullions' recipe card: " + e, 81237702); }
                }
                return;
            }
        }

        static void RecipeShelves(Map map, List<Thing> stoves, IReadOnlyList<Pawn> ours, PitMapMemory mem)
        {
            ThingDef shelfDef = DefDatabase<ThingDef>.GetNamedSilentFail(Shelf);
            if (shelfDef == null) return;
            if (!mem.shelved)
            {
                mem.shelved = true;
                var order = new List<Thing>(stoves);
                order.Shuffle();
                int put = 0;
                for (int i = 0; i < order.Count && put < Shelves; i++)
                {
                    IntVec3 at;
                    if (!CellFinder.TryFindRandomCellNear(order[i].Position, map, 3, c => c.Standable(map) && c.GetFirstBuilding(map) == null && !c.InHorDistOf(order[i].Position, 1.5f), out at)) continue;
                    GenSpawn.Spawn(ThingMaker.MakeThing(shelfDef), at, map, Rot4.North);
                    put++;
                }
            }
            if (ours.Count == 0 || PitImagine.Get == null) return;
            List<Thing> shelves = map.listerThings.ThingsOfDef(shelfDef);
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.Downed || p.InMentalState) continue;
                for (int i = 0; i < shelves.Count; i++)
                {
                    Thing s = shelves[i];
                    if (!s.Position.InHorDistOf(p.Position, 1.5f)) continue;
                    if (mem.cards.Contains(s.thingIDNumber))
                    {
                        if (mem.jars.Contains(s.thingIDNumber) || !Rand.Chance(SearchChance * 0.5f)) continue;
                        mem.jars.Add(s.thingIDNumber);
                        ThingDef jar = DefDatabase<ThingDef>.GetNamedSilentFail(Jar);
                        if (jar == null) continue;
                        Thing t = ThingMaker.MakeThing(jar);
                        if (GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near))
                            Messages.Message(p.LabelShort + " reaches to the back of a drowned dresser's shelf and brings out a jar that is still sealed, with something pale curled up in it. The wax will not give down here.", new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
                        return;
                    }
                    if (!Rand.Chance(SearchChance)) break;
                    mem.cards.Add(s.thingIDNumber);
                    ThingDef fish = PitImagine.Get.FromCard(p);
                    if (fish == null)
                        Messages.Message(p.LabelShort + " searches a drowned kitchen dresser and finds a recipe card, but the water has had the ink off it.", new LookTargets(s), MessageTypeDefOf.NeutralEvent, false);
                    return;
                }
            }
        }

        // THE PALE COOK (round 608). The night shift has a cook. Once a night, after ten, a tall pale figure in an apron
        // stands at the stove farthest from the divers, with its back to them, stirring. Whoever walks within seven cells
        // of it meets it:
        //  - a diver who can really cook (Cooking 12 or more) is let stand beside it a moment. It nods, without turning
        //    round, and leaves them a lavish plate and a great deal of cooking, and they are proud of it (+8);
        //  - anybody else finds nobody there, only the plate, still warm, and the stove's fire low (-3, unnerved).
        // If nobody goes near it by morning it is simply gone, and the plate is there (as in round 606).
        public const string Cook = "OS_PitFeature_PaleCook";
        // THE PALE COOK'S LADLE (round 1299). Once a game the pale cook leaves its ladle behind: one time in three for a
        // diver it lets stand beside it, else one morning in a hundred when nobody went near. Hung within a sushi bar's
        // decor reach, every plate the bar serves is the better for it: half a star for a dish of a cesspit creature,
        // a quarter for anything else (LadleStars, from the bar's review).
        public const string Ladle = "OS_PitPaleLadle";
        static void LeaveLadle(Map map, IntVec3 at, float chance)
        {
            PitLog l = PitLog.Get;
            if (l == null || l.ladleLeft || !Rand.Chance(chance)) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Ladle);
            if (def == null) return;
            l.ladleLeft = true;
            Thing t = ThingMaker.MakeThing(def);
            if (GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near))
                Find.LetterStack.ReceiveLetter("The pale cook's ladle", "Beside the plate on the far stove is something the pale cook has never left before: its ladle. Long-handled and pale as a bone, worn thin at the lip by a hundred years of stirring, and still warm.\n\nHung by a sushi bar, every plate served there will be the better for it.", LetterDefOf.PositiveEvent, new LookTargets(t));
        }

        public static float LadleStars(Building_SushiBar bar, ThingDef dish, ref string why)
        {
            if (!BarProgress.PaleLadleNear(bar)) return 0f;
            ThingDef c = null;
            try { c = PitFeast.CreatureOf(dish); } catch (Exception) { }
            why += c != null ? ", served with the pale cook's ladle, as it was meant to be" : ", served with the pale cook's ladle";
            return c != null ? 0.5f : 0.25f;
        }
        public const float Meet = 7f, Lesson2 = 2000f, FollowFar = 14f;
        public const int FollowLooks = 4;

        // following the pale cook (round 1420): true when it has walked off
        static bool Follow(Map map, Thing cook, IReadOnlyList<Pawn> ours, PitMapMemory mem)
        {
            if (mem.cookFollowed) return false;
            Pawn watcher = null;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.Downed || !p.Position.InHorDistOf(cook.Position, FollowFar)) continue;
                if (p.thingIDNumber == mem.cookWatcher || watcher == null) watcher = p;
            }
            if (watcher == null) { mem.cookWatcher = -1; mem.cookWatched = 0; return false; }
            mem.cookWatched = watcher.thingIDNumber == mem.cookWatcher ? mem.cookWatched + 1 : 1;
            mem.cookWatcher = watcher.thingIDNumber;
            if (mem.cookWatched < FollowLooks) { if (mem.cookWatched == 1) MoteMaker.ThrowText(cook.DrawPos, map, "*stir, stir*", 3f); return false; }
            mem.cookFollowed = true;
            IntVec3 at = cook.Position;
            cook.Destroy(DestroyMode.Vanish);
            Thing plate = Plate(map, at, true);
            ThingDef jar = DefDatabase<ThingDef>.GetNamedSilentFail(Jar);
            if (jar != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(jar), at, map, ThingPlaceMode.Near);
            ThingDef learned = null;
            try { if (PitImagine.Get != null) learned = PitImagine.Get.FromCard(watcher); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pale cook's card: " + e, 81237100); }
            PitThoughts.Give(watcher, "OS_PitThought_FollowedPaleCook");
            Find.LetterStack.ReceiveLetter("Following the pale cook",
                watcher.LabelShort + " did not walk up to the pale cook. They hung back, and watched it stir, a long while; and then it put down its spoon, and wiped its hands on its apron, and walked away from the stove, slow, without looking round, and " + watcher.LabelShort + " went after it.\n\nIt went through a door in the kitchen wall, a narrow brown door that was not there before, and when " + watcher.LabelShort + " came to it the cook was gone, and the door stood open on a little larder: a plate set out, still warm, a sealed jar on the shelf, and a recipe card propped against it" + (learned != null ? "." : ", the ink gone with the water.") + "\n\nWhen they looked back from the stove, the door was not there either.",
                LetterDefOf.PositiveEvent, plate != null ? new LookTargets(plate) : new LookTargets(watcher));
            return true;
        }
        public const int Worthy = 12;

        static void NightShift(Map map, List<Thing> stoves, IReadOnlyList<Pawn> ours, PitMapMemory mem)
        {
            ThingDef cookDef = DefDatabase<ThingDef>.GetNamedSilentFail(Cook);
            int hour = GenLocalDate.HourOfDay(PitBiomes.Clock() ?? map);      // the layer keeps the surface's hours
            bool night = hour >= 22 || hour < 6;
            List<Thing> cooks = cookDef == null ? new List<Thing>() : map.listerThings.ThingsOfDef(cookDef);
            for (int i = cooks.Count - 1; i >= 0; i--)
            {
                Thing c = cooks[i];
                Pawn met = null;
                for (int j = 0; j < ours.Count; j++)
                    if (!ours[j].Downed && ours[j].Position.InHorDistOf(c.Position, Meet)) { met = ours[j]; break; }
                if (met == null && night)
                {
                    bool gone = false;
                    try { gone = Follow(map, c, ours, mem); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] following the pale cook: " + e, 81237101); }
                    if (gone) continue;
                }
                if (met != null) Met(map, c, met);
                else if (!night) Gone(map, c);
            }
            if (stoves.Count == 0 || ours.Count == 0 || !night) return;
            // the night is named by the day it began on
            int named = GenDate.DaysPassed - (hour < 6 ? 1 : 0);
            if (mem.plateNight == named) return;
            mem.plateNight = named;
            // the stove farthest from anyone
            Thing far = null; float best = -1f;
            for (int i = 0; i < stoves.Count; i++)
            {
                float near = float.MaxValue;
                for (int j = 0; j < ours.Count; j++) near = Math.Min(near, stoves[i].Position.DistanceToSquared(ours[j].Position));
                if (near > best) { best = near; far = stoves[i]; }
            }
            IntVec3 at;
            if (cookDef != null && best > Meet * Meet * 2f
                && CellFinder.TryFindRandomCellNear(far.Position, map, 2, c => c.Standable(map) && c.GetFirstBuilding(map) == null, out at))
            {
                Thing cook = GenSpawn.Spawn(ThingMaker.MakeThing(cookDef), at, map, Rot4.North);
                Messages.Message("There is somebody at the far stoves of the drowned kitchen: tall, pale, in an apron, with their back to you, stirring.", new LookTargets(cook), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            Plate(map, far.Position, Rand.Chance(LavishChance));
            Messages.Message("Somebody has left a plate on one of the drowned kitchen's stoves, still warm. Nobody saw who.", new LookTargets(far), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Plate(Map map, IntVec3 at, bool lavish)
        {
            ThingDef meal = lavish ? DefDatabase<ThingDef>.GetNamedSilentFail("MealLavish") : ThingDefOf.MealFine;
            if (meal == null) meal = ThingDefOf.MealFine;
            Thing plate = ThingMaker.MakeThing(meal);
            return GenPlace.TryPlaceThing(plate, at, map, ThingPlaceMode.Near) ? plate : null;
        }

        static void Met(Map map, Thing cook, Pawn p)
        {
            IntVec3 at = cook.Position;
            SkillRecord sk = p.skills == null ? null : p.skills.GetSkill(SkillDefOf.Cooking);
            bool worthy = sk != null && !sk.TotallyDisabled && sk.Level >= Worthy;
            cook.Destroy(DestroyMode.Vanish);
            Thing plate = Plate(map, at, worthy || Rand.Chance(LavishChance));
            if (worthy)
            {
                sk.Learn(Lesson2, true);
                PitThoughts.Give(p, "OS_PitThought_PaleCookNodded");
                LeaveLadle(map, at, 1f / 3f);
                Find.LetterStack.ReceiveLetter("The pale cook", p.LabelShort + " went up to the far stove, and the pale cook let them stand beside it. It did not turn round. It went on stirring, and " + p.LabelShort + " watched its hands, and understood something about cooking that they will not be able to put into words.\n\nThen it nodded, once, and when " + p.LabelShort + " looked up from the pot it was not there. There is a plate on the stove, and it is for them.",
                    LetterDefOf.PositiveEvent, plate != null ? new LookTargets(plate) : new LookTargets(p));
            }
            else
            {
                PitThoughts.Give(p, "OS_PitThought_PaleCookGone");
                Messages.Message(p.LabelShort + " walks over to the far stove. There is nobody there: only a plate, still warm, and the fire low in the box, as if somebody had just turned it down.", plate != null ? new LookTargets(plate) : new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        static void Gone(Map map, Thing cook)
        {
            IntVec3 at = cook.Position;
            cook.Destroy(DestroyMode.Vanish);
            Thing plate = Plate(map, at, Rand.Chance(LavishChance));
            LeaveLadle(map, at, 0.01f);
            if (plate != null) Messages.Message("Morning in the drowned kitchen. Whoever was at the far stoves has gone, and left a plate: " + Find.ActiveLanguageWorker.WithIndefiniteArticle(plate.def.label) + ", still warm.", new LookTargets(plate), MessageTypeDefOf.PositiveEvent, false);
        }
    }

    // A SEALED JAR (round 609): opened on the surface, a pit creature pickled in another season: a few of its kind, in
    // brine, from a layer's biome of a season that is not this one (or, failing that, of any season). Pickling keeps
    // them, so they come out fresh. A jar is not a sighting: the pit log does not count it.
    public class CompUseEffect_PitPickleJar : CompUseEffect
    {
        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            Map m = parent.MapHeld;
            if (m == null || m != CesspitDiving.Surface()) return "The wax will not give at this pressure; only on the surface.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            if (usedBy == null || !usedBy.Spawned) return;
            // THE EMPTY JAR (round 1300): one jar in six has nothing in it but brine, under a label nobody can read. The
            // next layer the colony goes down to that has a rare visitor in its place has it, waiting.
            CesspitDive dv = CesspitDive.Get;
            if (dv != null && !dv.promised && Rand.Chance(1f / 6f))
            {
                dv.promised = true;
                Find.LetterStack.ReceiveLetter("An empty jar",
                    usedBy.LabelShort + " has cut the wax off the jar from the drowned kitchen, and it is empty: clear brine, smelling of dill, and nothing in it at all.\n\nThe label is in the same old brown hand as the others, but the name on it has run in the damp and nobody can make it out, and the season is not one of the four. Whatever was put up in this jar has not been caught yet.\n\nThe next time the colony goes down to a place that has a rare visitor, it will be there.",
                    LetterDefOf.NeutralEvent, usedBy);
                return;
            }
            int now = PitBiomes.SeasonNow();
            var other = new List<KeyValuePair<PitBiome, ThingDef>>();
            var any = new List<KeyValuePair<PitBiome, ThingDef>>();
            for (int i = 0; i < PitBiomes.All.Count; i++)
            {
                PitBiome b = PitBiomes.All[i];
                if (b.Stratum || b.season < 0) continue;
                for (int k = 0; k < 2; k++)
                {
                    string[] r = k == 0 ? b.day : b.night;
                    for (int j = 0; j < r.Length; j++)
                    {
                        ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(r[j]);
                        if (d == null || !CesspitFish.IsPitFish(d)) continue;
                        var e = new KeyValuePair<PitBiome, ThingDef>(b, d);
                        any.Add(e);
                        if (b.season != now) other.Add(e);
                    }
                }
            }
            List<KeyValuePair<PitBiome, ThingDef>> pool = other.Count > 0 ? other : any;
            if (pool.Count == 0) return;
            KeyValuePair<PitBiome, ThingDef> pick = pool.RandomElement();
            Thing fish = ThingMaker.MakeThing(pick.Value);
            fish.stackCount = Mathf.Clamp(Rand.RangeInclusive(3, 6), 1, pick.Value.stackLimit);
            GenPlace.TryPlaceThing(fish, usedBy.Position, usedBy.Map, ThingPlaceMode.Near);
            string season = PitBiomes.SeasonName(pick.Key.season);
            Find.LetterStack.ReceiveLetter("A pickled " + pick.Value.label,
                usedBy.LabelShort + " has cut the wax off the jar from the drowned kitchen. The brine smells of dill and of the bottom of the sea, and in it, curled up and perfectly kept, are " + fish.stackCount + " " + Find.ActiveLanguageWorker.Pluralize(pick.Value.label) + ".\n\nThe label is in the same old brown hand as the recipe cards: \"" + pick.Value.LabelCap + ", " + pick.Key.name + ", " + season + ".\""
                + (pick.Key.season != now ? " It is " + PitBiomes.SeasonName(now) + " now; nobody can catch these in the cesspit until " + season + " comes round again." : "")
                + "\n\nThey are fresh, as if just caught. A jar is not a sighting: the pit log does not count them.",
                LetterDefOf.PositiveEvent, new LookTargets(fish));
        }
    }
}
