// THE DROWNED BAKERY (round 830), a stratum below the unbottom. A bakery sunk whole: floury flagstones
// (OS_PitBakeryFlags) between brick bread ovens (OS_PitFeature_BakersOven) whose fires have never gone out under the
// water, glowing orange in their mouths, and loaves in them rising and rising and never stopping. By day crusty sparrows
// hop along the counters after crumbs, dough camels kneel and rise, and bun hedgehogs trundle along the shelves; at
// night yeast piglets breathe on the loaves, flour rabbits leave clouds behind them, and the rolling pin rhinoceros comes
// down the aisles and flattens what it finds. Very rarely the wedding cake swan sits along the counter, waiting to be cut.
// Redesign 20 (9 Dec): these were a crab, a jelly, a snail, a squid, a cuttle, a shark and a whale. The defNames stay.
//  - THE OVEN (round 830). A diver who stands at an oven (within Reach) OvenLooks looks opens its door, once a dive
//    each (ovenOpened): inside is a loaf, one of Loaves, one the colony has not tasted if any (PitLog.loavesTasted), and
//    they take it out: OS_PitDrownedLoaf, a good plain meal, and the loaf's name and what it tastes of in a message.
//    "Something baking" (OS_PitThought_SomethingBaking, +3).
//  - A BAKER'S DOZEN (round 831). PitLog.ovensOpened counts every oven the colony has ever opened; every Dozen-th
//    one, the loaf comes out with a baker's dozen with it: Dozen bread rolls (OS_PitBakersRoll, a snack, new art), and
//    every diver on the layer has OS_PitThought_BakersDozen (+4).
//  - BREAD AT THE BAR (round 832). A loaf from the drowned oven or a bread roll within a sushi bar's stock radius
//    puts a side of bread on every plate: BreadStars, and BreadPerLoaf more for every loaf the colony has tasted, at
//    most BreadMax; the review names the loaf (one the colony has tasted). PitBakery.Bread, ErrorOnce 81224177.
//  - CUTTING THE CAKE (round 833). The wedding cake swan sits along the counter waiting to be cut, and it takes two.
//    Once a dive (cakeCut), when two divers are both within CakeReach of it, they cut it together: a slice each
//    (OS_PitWeddingCakeSlice, a sweet, new art), and the icing closes over the cut behind them. Each thinks the better of
//    the other (OS_PitThought_CakeWithMe, an opinion memory, +12 for 20 days), and both are pleased: OS_PitThought_CutTheCake
//    stage 0 (+4), or stage 1 (+8) if they are already lovers, engaged or married. Among several divers at the swan,
//    a couple is chosen first. A lone diver at the swan only hears it waiting.
//  - FLOUR FOOTPRINTS (round 834). At night a flour rabbit that comes within FlourReach of a diver, once a dive each
//    (flourDusted), puffs its cloud over them: they are floured white for FlourTicks (floured, diver -> until), and
//    OS_PitThought_Floured (-1). While floured they leave white footprints on the dark flagstones, now and then a mote,
//    and a rolling pin rhinoceros follows them: it sees a floured diver from FlourSight times as far (PitBakery.Floured, in
//    PitHunt's sight check). Other hunters do not care.
//  - THE YEAST PIGLET'S BREATH (round 835). At night a yeast piglet that comes within YeastReach of a diver carrying bread
//    from the drowned bakery (a drowned loaf or bread rolls), once a dive each (yeastBreathed), breathes on it: the bread
//    rises, and every stack of it they carry doubles (at most YeastMax more of each). OS_PitThought_TheBreadRose (+2).
//    A diver with no bread on them is only sniffed at, and may be breathed on later.
//  - STICKY BUNS (round 836). By day a bun hedgehog that comes within BunReach of a diver, once a dive each (bunPicked),
//    lets them have a sticky bun off the shelf it is creeping along: OS_PitStickyBun (a sweet, new art: a glazed
//    cinnamon swirl), BunsGiven of them, and OS_PitThought_StickyFingers (+2). If the diver is floured (round 834) the
//    glaze takes the flour off their hands and face, and the white footprints stop: floured ends.
//  - RISING DOUGH (round 837). By day a dough camel is a rescue: when a hunter (a wild creature hunting, in the
//    manhunter state) comes within DoughThreat cells of a diver who is within DoughReach of a dough camel, the camel gets
//    up under them and lifts them high out of reach. The hunter loses them and gives up the hunt (its state ends), and
//    for DoughTicks no hunter starts after that diver (doughLifted, diver -> until; PitBakery.Lifted in PitHunt). Each
//    camel rises once a dive (doughRisen). OS_PitThought_LiftedByDough (+3).
//  - CRUMBS (round 838). By day a diver carrying bread (a sticky bun, a bread roll or a drowned loaf, in that order)
//    who comes within CrumbReach of a crusty sparrow, once a dive each (crumbsGiven), breaks one up and scatters the
//    crumbs: the crusty sparrows follow the crumbs, and then lead the diver along the counter to an oven hidden behind it
//    that nobody had found, and they open it (OpenOven: a loaf, one not yet tasted if any; it counts towards the
//    baker's dozen). OS_PitThought_Crumbs (+2). A diver with no bread is only looked at hopefully.
//  - THE LAST LOAF (round 839, the bakery finished). When the colony has tasted all sixteen loaves (PitLog.loavesTasted),
//    the next time a diver is on the layer the baker comes up from the cellar: a great grey octopus in a white apron,
//    floured to the elbows of all eight arms. It goes along the ovens and shuts every door, and the fires go down at
//    last. Every hunt on the layer ends; every colonist has OS_PitThought_TheBaker (+6 there, +3 elsewhere); a letter;
//    and a diver is given the baker's sourdough starter, OS_PitSourdoughCrock (Building_PitSourdoughCrock, new art): every
//    morning at CrockHour a fresh drowned loaf is beside it, unless CrockKeep are there already. From then on nothing
//    hunts in the drowned bakery (PitBakery.Shut, in PitHunt). PitLog.bakeryShut. ErrorOnce 81224178.
//  - THE LOAVES THAT NEVER STOP RISING (round 1495). An oven a diver has opened (OpenOven, the crusty sparrows' hidden
//    oven too) goes on rising with its door open: RiseTicks later (an hour) the dough heaves out over the hearth, and
//    it goes on doing so every hour for the rest of the dive (ovenRising, oven -> tick). Everything standing within
//    SpillReach of the oven mouth, divers and creatures, hunters too, is shoved SpillPush cells back (the great ones,
//    body size over 3, hold their place); a hunter is knocked off its stride and stunned for SpillStun ticks; a diver
//    has OS_PitThought_PushedByDough (+1). Nothing near, and the dough only sighs back in. Not once the baker has shut
//    the ovens (round 839). ErrorOnce 81237260.
//  - THE ROLLING PIN (round 1576). The rolling pin rhinoceros flattens what it finds. When one comes within FlattenReach
//    of a diver carrying bread from the drowned bakery (a drowned loaf, bread rolls or sticky buns), it goes for the
//    bread and not the diver: it rolls their pack flat. Every drowned loaf they carry comes out a rolled-flat loaf
//    (OS_PitDrownedFlatbread, new art: the same meal, a third of the weight, and a side of bread at the sushi bar too);
//    the rolls and buns are pressed into the flagstones and gone. If it was hunting, its hunt ends, and for RollTicks it
//    hunts nobody, busy rolling out the flagstones (rhinoRolled, rhino -> until; PitBakery.Rolling, in PitHunt). Each
//    rhinoceros once a dive. OS_PitThought_RolledFlat (+2). ErrorOnce 81237651.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitBakery
    {
        public const string Key = "Bakery", OvenDef = "OS_PitFeature_BakersOven", Flags = "OS_PitBakeryFlags", WhaleDef = "Fish_Pit_WeddingCakeWhale";
        public const string LoafDef = "OS_PitDrownedLoaf";
        public const float Reach = 1.5f;
        public const int OvenLooks = 2, Dozen = 13;
        public const string RollDef = "OS_PitBakersRoll";
        public const float BreadStars = 0.04f, BreadPerLoaf = 0.003f, BreadMax = 0.1f;
        public const string SliceDef = "OS_PitWeddingCakeSlice";
        public const float CakeReach = 3f;
        public const string CuttleDef = "Fish_Pit_FlourCuttle", SharkDef = "Fish_Pit_RollingPinShark";
        public const float FlourReach = 2f, FlourSight = 2f;
        public const int FlourTicks = 3750;
        public const string YeastDef = "Fish_Pit_YeastSquid";
        public const float YeastReach = 2f;
        public const int YeastMax = 13;
        public const string BunSnailDef = "Fish_Pit_BunSnail", BunDef = "OS_PitStickyBun";
        public const float BunReach = 1.5f;
        public const int BunsGiven = 2;
        public const string DoughDef = "Fish_Pit_DoughJelly";
        public const float DoughReach = 2f, DoughThreat = 4f;
        public const int DoughTicks = 2500;
        public const string CrabDef = "Fish_Pit_CrustyCrab";
        public const float CrumbReach = 2f;
        public const string CrockDef = "OS_PitSourdoughCrock";
        public const int RiseTicks = 2500, SpillPush = 3, SpillStun = 300;
        public const float SpillReach = 2.9f;
        public const string FlatDef = "OS_PitDrownedFlatbread";
        public const float FlattenReach = 2f;
        public const int RollTicks = 2500;

        // The loaves in the drowned ovens: "the loaf|what it tastes of".
        public static readonly string[] Loaves =
        {
            "a tide loaf|salt, and a little of the sea, and the crust crackles like surf going out over shingle",
            "a lighthouse cob|bright, somehow, and it is warm all the way through, and keeps warm in the pocket all day",
            "a sailor's twist|tar and rope and a long way from home, and then, at the very end, home",
            "a sunken rye|dark and heavy and sour, and good, the way a long sleep is good",
            "a whale-oil brioche|rich, very rich, and it leaves you a little sad, in a way you cannot explain",
            "a moon bap|cool and pale and soft, and it tastes of exactly nothing, and it is perfect",
            "a pearl roll|smooth, with something hard and round in the middle that is not a stone",
            "a kelp bloomer|green and salty and alive, and it is still, very faintly, swaying",
            "a coral plait|sweet and pink and crunchy in places, and it is better than it has any right to be",
            "a fog loaf|nothing, at first, and then everything, all at once, like a coastline coming out of the fog",
            "a drowned bell bread|bronze and honey, and when you break it, it rings",
            "a mermaid's cake|something you were never meant to eat, and you are glad you did",
            "a deep-water sourdough|old, older than the colony, older than the pit, from a starter nobody fed",
            "a wreck loaf|smoke and ship's biscuit and a long-ago storm, and it is the best bread you have ever had",
            "a lantern bun|a little light, and when you have eaten it you can see a little better in the dark",
            "a thirteenth loaf|the one that is always left over in a baker's dozen, the one nobody ordered, which is the best one",
        };
        public static string Loaf(int i) { string s = Loaves[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Taste(int i) { string s = Loaves[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.bakeryShut && fin.loavesTasted.Count >= Loaves.Length) { LastLoaf(map, fin); return; }
            if (!mem.cakeCut) Cake(map, mem);
            Flour(map, mem);
            Yeast(map, mem);
            Buns(map, mem);
            Dough(map, mem);
            Crumbs(map, mem);
            try { Flatten(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the rolling pin rhinoceros: " + e, 81237651); }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(OvenDef);
            if (def == null) return;
            List<Thing> ovens = map.listerThings.ThingsOfDef(def);
            if (ovens.Count == 0) return;
            try { Rising(map, mem, ovens); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned bakery's rising dough: " + e, 81237260); }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.ovenOpened.Contains(p.thingIDNumber)) continue;
                Thing o = Near(ovens, p.Position, Reach);
                if (o == null) { mem.ovenNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.ovenNear.TryGetValue(p.thingIDNumber, out n);
                mem.ovenNear[p.thingIDNumber] = ++n;
                if (n < OvenLooks) { MoteMaker.ThrowText(o.DrawPos, map, "*smells of baking*", 3f); continue; }
                mem.ovenNear.Remove(p.thingIDNumber);
                mem.ovenOpened.Add(p.thingIDNumber);
                OpenOven(p, o, map);
            }
        }

        // ---------------------------------------------------------------- the oven (round 830)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Loaves.Length; i++) if (log == null || !log.loavesTasted.Contains(Loaf(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Loaves.Length);
        }

        static void OpenOven(Pawn p, Thing oven, Map map)
        {
            int l = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.loavesTasted.Contains(Loaf(l));
            if (isNew) log.loavesTasted.Add(Loaf(l));
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(LoafDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            PitThoughts.Give(p, "OS_PitThought_SomethingBaking");
            MoteMaker.ThrowText(oven.DrawPos, map, "*warm bread*", 4f);
            PitMapMemory om = PitMapMemory.Of(map);
            if (om != null && oven.def.defName == OvenDef && !om.ovenRising.ContainsKey(oven.thingIDNumber))
                om.ovenRising[oven.thingIDNumber] = Find.TickManager.TicksGame + RiseTicks;
            if (log != null) { log.ovensOpened++; if (log.ovensOpened % Dozen == 0) BakersDozen(p, oven, map, log); }
            Messages.Message(p.LabelShort + " opened the iron door of a bread oven in the drowned bakery, and the heat came out, under the water, and the smell, and inside, on the hearth, risen, golden, was " + Loaf(l) + ". They broke a corner off. It tasted of " + Taste(l) + "." + (isNew ? " (" + log.loavesTasted.Count + " of " + Loaves.Length + " loaves tasted.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the loaves that never stop rising (round 1495)
        static void Rising(Map map, PitMapMemory mem, List<Thing> ovens)
        {
            if (mem.ovenRising.Count == 0) return;
            PitLog log = PitLog.Get;
            if (log != null && log.bakeryShut) { mem.ovenRising.Clear(); return; }
            int now = Find.TickManager.TicksGame;
            var due = new List<int>();
            foreach (KeyValuePair<int, int> kv in mem.ovenRising) if (now >= kv.Value) due.Add(kv.Key);
            for (int d = 0; d < due.Count; d++)
            {
                Thing oven = null;
                for (int i = 0; i < ovens.Count; i++) if (ovens[i].thingIDNumber == due[d]) { oven = ovens[i]; break; }
                if (oven == null || !oven.Spawned) { mem.ovenRising.Remove(due[d]); continue; }
                mem.ovenRising[due[d]] = now + RiseTicks;
                Spill(oven, map);
            }
        }

        static void Spill(Thing oven, Map map)
        {
            IntVec3 c = oven.Position;
            for (int i = 0; i < 4; i++) FleckMaker.ThrowDustPuffThick((c + GenRadial.RadialPattern[Rand.Range(1, 9)]).ToVector3Shifted(), map, 1.6f, new Color(0.95f, 0.9f, 0.78f));
            var divers = new List<Pawn>();
            var hunters = new List<Pawn>();
            int shoved = 0;
            List<Pawn> all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || !p.Spawned || p.Position == c || !p.Position.InHorDistOf(c, SpillReach)) continue;
                if (p.BodySize > 3f) continue;                 // the great ones hold their place
                Vector3 dir = (p.Position - c).ToVector3().normalized;
                IntVec3 want = p.Position + new IntVec3(Mathf.RoundToInt(dir.x * SpillPush), 0, Mathf.RoundToInt(dir.z * SpillPush));
                IntVec3 to;
                if (!CellFinder.TryFindRandomCellNear(want, map, 1, x => x.Standable(map) && !x.InHorDistOf(c, SpillReach), out to)) continue;
                p.Position = to;
                p.Notify_Teleported(true, true);
                shoved++;
                FishPawn f = p as FishPawn;
                if (p.IsColonist) { divers.Add(p); PitThoughts.Give(p, "OS_PitThought_PushedByDough"); }
                else if (f != null && !f.Downed && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent)
                {
                    hunters.Add(f);
                    if (f.stances != null) f.stances.stunner.StunFor(SpillStun, null, false, false);
                }
            }
            if (shoved == 0) { MoteMaker.ThrowText(oven.DrawPos, map, "*the dough sighs back in*", 3f); return; }
            MoteMaker.ThrowText(oven.DrawPos, map, "*the dough comes out*", 5f);
            if (divers.Count == 0 && hunters.Count == 0) return;
            string msg = "The bread oven in the drowned bakery that was left open has gone on rising, as they do, and now the dough came heaving out over the hearth, pale and warm and slow and not to be argued with, and pushed back everything that was standing in front of it";
            if (divers.Count > 0) msg += ", " + (divers.Count == 1 ? divers[0].LabelShort : divers.Count + " divers");
            if (hunters.Count > 0) msg += (divers.Count > 0 ? " and " : ", ") + "the " + hunters[0].LabelNoCount + (hunters.Count > 1 ? " and the rest" : "") + ", which was hunting, and is too surprised to go on for a moment";
            msg += ". Then it sank back into the oven, and went on rising. It will come out again in an hour.";
            Messages.Message(msg, new LookTargets(divers.Count > 0 ? (Thing)divers[0] : hunters[0]), hunters.Count > 0 ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
        }

        // ---------------------------------------------------------------- bread at the bar (round 832)
        public static float Bread(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            PitLog log = PitLog.Get;
            if (log == null || log.loavesTasted.Count == 0) return 0f;
            string[] defs = { LoafDef, RollDef, FlatDef };
            for (int d = 0; d < defs.Length; d++)
            {
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(defs[d]);
                if (def == null) continue;
                List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
                for (int i = 0; i < all.Count; i++)
                {
                    if (!all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                    string loaf = log.loavesTasted[Rand.Range(0, log.loavesTasted.Count)];
                    why += ", with a side of bread, " + loaf + " out of the drowned bakery's ovens, still warm";
                    return Math.Min(BreadMax, BreadStars + BreadPerLoaf * log.loavesTasted.Count);
                }
            }
            return 0f;
        }

        // ---------------------------------------------------------------- cutting the cake (round 833)
        static void Cake(Map map, PitMapMemory mem)
        {
            List<Pawn> whales = PitLido.Alive(map, WhaleDef);
            for (int w = 0; w < whales.Count; w++)
            {
                Pawn whale = whales[w];
                var at = new List<Pawn>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    if (!p.Downed && p.Position.InHorDistOf(whale.Position, CakeReach)) at.Add(p);
                if (at.Count == 0) continue;
                if (at.Count == 1) { if (Rand.Chance(0.25f)) MoteMaker.ThrowText(whale.DrawPos, map, "*waiting for two*", 3f); continue; }
                Pawn a = at[0], b = at[1];
                bool couple = false;
                for (int i = 0; i < at.Count && !couple; i++)
                    for (int j = i + 1; j < at.Count; j++)
                        if (LovePartnerRelationUtility.LovePartnerRelationExists(at[i], at[j])) { a = at[i]; b = at[j]; couple = true; break; }
                mem.cakeCut = true;
                CutTheCake(a, b, whale, map, couple);
                return;
            }
        }

        static void CutTheCake(Pawn a, Pawn b, Pawn whale, Map map, bool couple)
        {
            ThingDef sd = DefDatabase<ThingDef>.GetNamedSilentFail(SliceDef);
            Pawn[] two = { a, b };
            for (int i = 0; i < 2; i++)
            {
                Pawn p = two[i], other = two[1 - i];
                if (sd != null)
                {
                    Thing t = ThingMaker.MakeThing(sd);
                    if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
                }
                PitThoughts.Give(p, "OS_PitThought_CutTheCake", couple ? 1 : 0);
                ThoughtDef od = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_PitThought_CakeWithMe");
                if (od != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(od, other);
            }
            MoteMaker.ThrowText(whale.DrawPos, map, "*the cake is cut*", 5f);
            Messages.Message(a.LabelShort + " and " + b.LabelShort + " stood together at the wedding cake swan where it sat along the counter of the drowned bakery, white and iced and waiting, and found a knife there that had been waiting too, and put their hands on it together, one over the other, and cut. The swan did not mind. It seemed to have been waiting a long time for exactly this. They each took a slice, and its feathers closed over the cut behind them like icing." + (couple ? " Somewhere in the dark of the bakery, something that might have been a sparrow threw flour like confetti." : ""), new LookTargets(a, b), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- flour footprints (round 834)
        static void Flour(Map map, PitMapMemory mem)
        {
            int now = Find.TickManager.TicksGame;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                int until;
                if (mem.floured.TryGetValue(p.thingIDNumber, out until) && now < until && p.pather != null && p.pather.Moving && Rand.Chance(0.2f))
                    MoteMaker.ThrowText(p.DrawPos, map, "*white footprints*", 2f);
            }
            if (!PitBiomes.NightNow()) return;
            List<Pawn> cuttles = PitLido.Alive(map, CuttleDef);
            if (cuttles.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.flourDusted.Contains(p.thingIDNumber)) continue;
                Pawn c = null;
                for (int i = 0; i < cuttles.Count; i++) if (cuttles[i].Position.InHorDistOf(p.Position, FlourReach)) { c = cuttles[i]; break; }
                if (c == null) continue;
                mem.flourDusted.Add(p.thingIDNumber);
                mem.floured[p.thingIDNumber] = now + FlourTicks;
                PitThoughts.Give(p, "OS_PitThought_Floured");
                MoteMaker.ThrowText(c.DrawPos, map, "*poof*", 3f);
                Messages.Message("A flour rabbit thumped past " + p.LabelShort + " in the dark of the drowned bakery and shook itself, and a cloud of flour came off it, and they are white all over, head to foot, like a baker at the end of a long night. Wherever they go now they leave white footprints on the dark flagstones, and something heavy and pale is coming down the aisles after them, nose to the floor.", new LookTargets(p), MessageTypeDefOf.NegativeEvent, false);
            }
        }

        // a rolling pin rhinoceros follows a floured diver's footprints: it sees them from further off
        public static bool Floured(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null) return false;
            FishPawn fp = f as FishPawn;
            if (fp == null || fp.Fish == null || fp.Fish.defName != SharkDef) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int until;
            return mem != null && mem.floured.TryGetValue(d.thingIDNumber, out until) && Find.TickManager.TicksGame < until;
        }

        // ---------------------------------------------------------------- the yeast piglet's breath (round 835)
        static void Yeast(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> squid = PitLido.Alive(map, YeastDef);
            if (squid.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.inventory == null || mem.yeastBreathed.Contains(p.thingIDNumber)) continue;
                Pawn s = null;
                for (int i = 0; i < squid.Count; i++) if (squid[i].Position.InHorDistOf(p.Position, YeastReach)) { s = squid[i]; break; }
                if (s == null) continue;
                var bread = new List<Thing>();
                foreach (Thing t in p.inventory.innerContainer)
                    if (t.def.defName == LoafDef || t.def.defName == RollDef) bread.Add(t);
                if (bread.Count == 0) { if (Rand.Chance(0.25f)) MoteMaker.ThrowText(s.DrawPos, map, "*sniff*", 2f); continue; }
                mem.yeastBreathed.Add(p.thingIDNumber);
                int risen = 0;
                for (int i = 0; i < bread.Count; i++)
                {
                    int more = Math.Min(YeastMax, Math.Min(bread[i].stackCount, bread[i].def.stackLimit - bread[i].stackCount));
                    if (more <= 0) continue;
                    Thing t = ThingMaker.MakeThing(bread[i].def);
                    t.stackCount = more;
                    if (!p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
                    risen += more;
                }
                PitThoughts.Give(p, "OS_PitThought_TheBreadRose");
                MoteMaker.ThrowText(p.DrawPos, map, "*rising*", 4f);
                Messages.Message("A yeast piglet came snuffling up out of the dark of the drowned bakery and put its soft beige snout close to " + p.LabelShort + "'s pack and breathed on the bread in it, warm and sour, and went away again. The bread rose. And rose. " + p.LabelShort + " is carrying " + risen + " more than they were.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- sticky buns (round 836)
        static void Buns(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> snails = PitLido.Alive(map, BunSnailDef);
            if (snails.Count == 0) return;
            ThingDef bd = DefDatabase<ThingDef>.GetNamedSilentFail(BunDef);
            int now = Find.TickManager.TicksGame;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.bunPicked.Contains(p.thingIDNumber)) continue;
                Pawn s = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, BunReach)) { s = snails[i]; break; }
                if (s == null) continue;
                mem.bunPicked.Add(p.thingIDNumber);
                if (bd != null)
                {
                    Thing t = ThingMaker.MakeThing(bd);
                    t.stackCount = BunsGiven;
                    if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
                }
                int until;
                bool deflour = mem.floured.TryGetValue(p.thingIDNumber, out until) && now < until;
                if (deflour) mem.floured.Remove(p.thingIDNumber);
                PitThoughts.Give(p, "OS_PitThought_StickyFingers");
                MoteMaker.ThrowText(s.DrawPos, map, "*sticky*", 3f);
                Messages.Message("A bun hedgehog trundling along a shelf in the drowned bakery stopped beside " + p.LabelShort + " and let them take " + BunsGiven + " sticky buns off the end of the shelf, glazed and swirled with cinnamon, still warm under the water. Their fingers are sticky now." + (deflour ? " The glaze took the flour off their hands and their face, too, and they have stopped leaving white footprints." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- rising dough (round 837)
        static void Dough(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> jellies = PitLido.Alive(map, DoughDef);
            if (jellies.Count == 0) return;
            var hunters = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent) hunters.Add(f);
            }
            if (hunters.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Pawn j = null;
                for (int i = 0; i < jellies.Count; i++)
                    if (!mem.doughRisen.Contains(jellies[i].thingIDNumber) && jellies[i].Position.InHorDistOf(p.Position, DoughReach)) { j = jellies[i]; break; }
                if (j == null) continue;
                var close = new List<Pawn>();
                for (int i = 0; i < hunters.Count; i++)
                    if (hunters[i].Spawned && hunters[i].InMentalState && hunters[i].Position.InHorDistOf(p.Position, DoughThreat)) close.Add(hunters[i]);
                if (close.Count == 0) continue;
                mem.doughRisen.Add(j.thingIDNumber);
                mem.doughLifted[p.thingIDNumber] = now + DoughTicks;
                for (int i = 0; i < close.Count; i++) if (close[i].MentalState != null) close[i].MentalState.RecoverFromState();
                PitThoughts.Give(p, "OS_PitThought_LiftedByDough");
                MoteMaker.ThrowText(j.DrawPos, map, "*rising*", 5f);
                Messages.Message("The " + close[0].LabelNoCount + " was nearly on " + p.LabelShort + " when the dough camel kneeling beside them got up under them, and up, and up, soft and pale and warm, and lifted them high out of reach on its hump. The " + close[0].LabelNoCount + (close.Count > 1 ? " and the rest" : "") + " circled below and lost them and went away. It will be a while before anything starts after " + p.LabelShort + " again.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // a diver the dough lifted out of reach: no hunter starts after them for a while
        public static bool Lifted(Pawn d, Map map)
        {
            if (d == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int until;
            return mem != null && mem.doughLifted.TryGetValue(d.thingIDNumber, out until) && Find.TickManager.TicksGame < until;
        }

        // ---------------------------------------------------------------- the rolling pin (round 1576)
        static void Flatten(Map map, PitMapMemory mem)
        {
            List<Pawn> rhinos = PitLido.Alive(map, SharkDef);
            if (rhinos.Count == 0) return;
            ThingDef fd = DefDatabase<ThingDef>.GetNamedSilentFail(FlatDef);
            int now = Find.TickManager.TicksGame;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.inventory == null) continue;
                Pawn r = null;
                for (int i = 0; i < rhinos.Count; i++)
                    if (!mem.rhinoRolled.ContainsKey(rhinos[i].thingIDNumber) && rhinos[i].Spawned && rhinos[i].Position.InHorDistOf(p.Position, FlattenReach)) { r = rhinos[i]; break; }
                if (r == null) continue;
                var bread = new List<Thing>();
                foreach (Thing t in p.inventory.innerContainer)
                    if (t.def.defName == LoafDef || t.def.defName == RollDef || t.def.defName == BunDef) bread.Add(t);
                if (bread.Count == 0) continue;
                mem.rhinoRolled[r.thingIDNumber] = now + RollTicks;
                int loaves = 0, small = 0;
                for (int i = 0; i < bread.Count; i++)
                {
                    if (bread[i].def.defName == LoafDef) loaves += bread[i].stackCount; else small += bread[i].stackCount;
                    bread[i].Destroy();
                }
                if (loaves > 0 && fd != null)
                {
                    Thing flat = ThingMaker.MakeThing(fd);
                    flat.stackCount = Math.Min(loaves, fd.stackLimit);
                    if (!p.inventory.innerContainer.TryAdd(flat)) GenPlace.TryPlaceThing(flat, p.PositionHeld, map, ThingPlaceMode.Near);
                }
                bool hunting = r.InMentalState && r.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
                if (r.InMentalState && r.MentalState != null) r.MentalState.RecoverFromState();
                PitThoughts.Give(p, "OS_PitThought_RolledFlat");
                MoteMaker.ThrowText(r.DrawPos, map, "*flat*", 4f);
                string what = loaves > 0 ? "every loaf in it came out as flat as a plate" + (small > 0 ? ", and the rolls and buns went into the flagstones and did not come out at all" : "")
                                         : "the " + (small == 1 ? "bread" : small + " rolls and buns") + " in it went into the flagstones and did not come out at all";
                Messages.Message("The rolling pin rhinoceros came down the aisle of the drowned bakery to " + p.LabelShort + (hunting ? ", which it had been hunting," : "") + " and stopped, and put its great pale nose to their pack, and smelt the bread in it, and rolled over the pack instead of them, back and forth, slowly, the way it was made to: " + what + ". Then it went off along the flagstones, rolling them out, very satisfied. It will not be after anybody for a while.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // a rolling pin rhinoceros that has just rolled a diver's bread flat is busy rolling out the floor: it hunts nobody
        public static bool Rolling(Pawn f, Map map)
        {
            if (f == null || map == null) return false;
            FishPawn fp = f as FishPawn;
            if (fp == null || fp.Fish == null || fp.Fish.defName != SharkDef) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int until;
            return mem != null && mem.rhinoRolled.TryGetValue(f.thingIDNumber, out until) && Find.TickManager.TicksGame < until;
        }

        // ---------------------------------------------------------------- the last loaf (round 839)
        static void LastLoaf(Map map, PitLog log)
        {
            Pawn by = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) { by = p; break; }
            if (by == null) return;
            log.bakeryShut = true;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && f.InMentalState && f.MentalState != null) f.MentalState.RecoverFromState();
            }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_TheBaker", c.Map == map ? 1 : 0);
            ThingDef od = DefDatabase<ThingDef>.GetNamedSilentFail(OvenDef);
            if (od != null) foreach (Thing o in map.listerThings.ThingsOfDef(od)) MoteMaker.ThrowText(o.DrawPos, map, "*clunk*", 6f);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(CrockDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            Find.LetterStack.ReceiveLetter("The last loaf", "Every loaf in the drowned bakery's ovens, " + col + " has tasted now, all sixteen of them, the tide loaf and the fog loaf and the thirteenth loaf that nobody ordered.\n\nAnd then the trapdoor behind the counter lifted, and up out of the cellar came the baker. A great grey octopus, old and slow, in a white apron tied twice round, floured to the elbows of all eight arms. It went along the ovens one by one, and looked in each, and shut each iron door, clunk, and behind every door the fire that had burned under the water for longer than anyone knew went down at last to embers, and out.\n\nAt the last oven it stopped by " + by.LabelShort + ", and took down from a shelf a stoneware crock with a cloth over it, and lifted the cloth to show what was inside, pale and bubbling and alive, older than the colony, older than the pit: its starter, that it had fed every night of all those years. It put the crock in " + by.LabelShort + "'s arms, and dusted off its eight hands, and went back down into the cellar, and pulled the trapdoor shut.\n\nAt home, every morning, there will be a fresh loaf beside the crock, still warm, and nobody will have baked it.\n\nThe ovens are out. Nothing in the drowned bakery will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Shut(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.bakeryShut;
        }

        // ---------------------------------------------------------------- crumbs (round 838)
        static void Crumbs(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> crabs = PitLido.Alive(map, CrabDef);
            if (crabs.Count == 0) return;
            string[] order = { BunDef, RollDef, LoafDef, FlatDef };      // round 1576: a rolled-flat loaf crumbles too
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.inventory == null || mem.crumbsGiven.Contains(p.thingIDNumber)) continue;
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, CrumbReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                Thing bread = null;
                for (int o = 0; o < order.Length && bread == null; o++)
                    foreach (Thing t in p.inventory.innerContainer)
                        if (t.def.defName == order[o]) { bread = t; break; }
                if (bread == null) { if (Rand.Chance(0.25f)) MoteMaker.ThrowText(c.DrawPos, map, "*hopeful clicking*", 2f); continue; }
                mem.crumbsGiven.Add(p.thingIDNumber);
                string what = bread.def.label;
                if (bread.stackCount > 1) bread.SplitOff(1).Destroy(); else bread.Destroy();
                PitThoughts.Give(p, "OS_PitThought_Crumbs");
                MoteMaker.ThrowText(c.DrawPos, map, "*crumbs*", 3f);
                Messages.Message(p.LabelShort + " broke up a " + what + " and scattered the crumbs for the crusty sparrows of the drowned bakery, and they came fluttering down from the rafters after them, and when the crumbs were gone they did not go away. They went along the counter, and stopped, and waited, and went on, until " + p.LabelShort + " followed them, round the back, to an oven that nobody had found.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                OpenOven(p, c, map);
            }
        }

        // ---------------------------------------------------------------- a baker's dozen (round 831)
        static void BakersDozen(Pawn p, Thing oven, Map map, PitLog log)
        {
            ThingDef rd = DefDatabase<ThingDef>.GetNamedSilentFail(RollDef);
            if (rd != null)
            {
                Thing t = ThingMaker.MakeThing(rd);
                t.stackCount = Dozen;
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            foreach (Pawn d in map.mapPawns.FreeColonistsSpawned) PitThoughts.Give(d, "OS_PitThought_BakersDozen");
            MoteMaker.ThrowText(oven.DrawPos, map, "*thirteen*", 5f);
            Messages.Message("That made " + log.ovensOpened + " ovens the colony has opened in the drowned bakery, a multiple of thirteen, and behind the loaf, on a tray, there was a baker's dozen: thirteen little bread rolls, glossy, golden, seeded, for nobody, for " + p.LabelShort + ". Somewhere in the dark of the bakery something counted them, thirteen, and was satisfied.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // The baker's sourdough starter at home (round 839): every morning at CrockHour a fresh drowned loaf beside it.
    public class Building_PitSourdoughCrock : Building
    {
        public const int CrockHour = 6, CrockKeep = 3;
        public const float CrockReach = 2f;
        int lastDay = -1, baked;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osCrockDay", -1);
            Scribe_Values.Look(ref baked, "osCrockBaked", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != CrockHour) return;
                lastDay = day;
                ThingDef ld = DefDatabase<ThingDef>.GetNamedSilentFail(PitBakery.LoafDef);
                if (ld == null) return;
                int there = 0;
                foreach (Thing l in Map.listerThings.ThingsOfDef(ld)) if (l.Position.InHorDistOf(Position, CrockReach)) there += l.stackCount;
                if (there >= CrockKeep) return;
                Thing t = ThingMaker.MakeThing(ld);
                if (!GenPlace.TryPlaceThing(t, Position, Map, ThingPlaceMode.Near)) return;
                baked++;
                MoteMaker.ThrowText(DrawPos, Map, "*fresh bread*", 4f);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the baker's sourdough starter: " + e, 81224178); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Loaves tasted in the drowned bakery: " + (log != null ? log.loavesTasted.Count : 0) + " of " + PitBakery.Loaves.Length + "\nLoaves found beside the crock of a morning: " + baked;
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
