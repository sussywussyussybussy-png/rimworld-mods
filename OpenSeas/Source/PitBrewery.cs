// THE DROWNED BREWERY (round 1060), a stratum below the unbottom. A country brewery sunk whole: the copper cold, the
// mash tun still full, the cooling trays, a dray in the yard with no horse, flagstones sticky with spilt wort
// (OS_PitBreweryFlags), and down in the cellar sixteen casks laid down on their stillages for an occasion and never
// tapped (OS_PitFeature_Cask), each chalked on its head with whose it was and what it was for. By day cask crabs, froth
// jellies and malt snails; at night bung eels, copper cuttles, and the drayman shark, which hunts. Very rarely the vat
// whale.
//  - A CASK TAPPED (round 1060). A diver who stands at a cask (within Reach) TapLooks looks, once a dive each
//    (tappedBy), reads the chalk on one of Casks, one the colony has not tapped yet if any (PitLog.casksTapped), and taps
//    it at last, for the occasion it was laid down for. TapJoy recreation and OS_PitThought_Tapped (+3). The first cask
//    the colony ever taps, the smell of malt comes up through the whole brewery and the copper ticks as if it were
//    warming. ErrorOnce 81224319 (the tick hook in PitHunt).
//  - Rolled up (round 1061). By day a diver who comes within RollReach of a cask crab, once a dive each (rolledBy), has a
//    little firkin rolled up to their feet by it, the way it rolls itself along the cellar floor, one that was never
//    broached and is sound, and they bring it up: RollBeer bottles of beer into their inventory (or at their feet if
//    it will not take them). ErrorOnce 81224320.
//  - A good head (round 1062). By day a diver who comes within FrothReach of a froth jelly, once a dive each (frothedBy),
//    watches it rise through the water the way the head rises on a pint drawn properly, and their spirits rise with it:
//    OS_PitGoodCheer for a long while (MentalBreakThreshold -0.06, so it takes more to break them), and a mote and a
//    message. ErrorOnce 81224321.
//  - Malt (round 1063). By day a diver who comes within MaltReach of a malt snail, once a dive each (maltedBy), breaks
//    off a little of the sweet crust it leaves on the malting floor and eats it like toffee, the way the brewery
//    children used to: MaltFood food, MaltJoy recreation and OS_PitThought_Malt (+2). No new ErrorOnce.
//  - Bunged (round 1064). By night a diver who comes within BungReach of a bung eel, once a dive each (bungedBy), has it
//    nose round their diving gear the way it noses into a cask's bung hole and stop up every little leak, so their air
//    goes further: OS_PitBunged for a while, which carries PitGear air (CesspitBody.Gear reads hediffs), so the diver's
//    air lasts longer while it is on. When it works loose the extra goes. ErrorOnce 81224322.
//  - On the boil (round 1065). By night a diver who comes within CopperReach of a copper cuttle, once a dive each
//    (copperedBy), is wrapped in its warmth, warm as a copper on the boil: any of the pit's own chill (OS_PitChill)
//    goes, and they carry the warmth for a while (OS_PitOnTheBoil, PitGear warm +CopperWarm, read by CesspitBody, so
//    colder layers do not bite until it fades). Unlike the hot springs and the fire station, which take away cold the
//    diver has already caught, this keeps it off ahead. ErrorOnce 81224323.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitBrewery
    {
        public const string Key = "Brewery", CaskDef = "OS_PitFeature_Cask", Floor = "OS_PitBreweryFlags", WhaleDef = "Fish_Pit_VatWhale";
        public const float Reach = 2.5f, TapJoy = 0.15f;
        public const int TapLooks = 2;
        public const string RollDef = "Fish_Pit_CaskCrab";
        public const float RollReach = 1.9f;
        public const int RollBeer = 3;
        public const string FrothDef = "Fish_Pit_FrothJelly", CheerDef = "OS_PitGoodCheer";
        public const float FrothReach = 1.9f;
        public const string MaltDef = "Fish_Pit_MaltSnail";
        public const float MaltReach = 1.9f, MaltFood = 0.2f, MaltJoy = 0.1f;
        public const string BungDef = "Fish_Pit_BungEel", BungedDef = "OS_PitBunged";
        public const float BungReach = 1.9f;
        public const string CopperDef = "Fish_Pit_CopperCuttle", BoilDef = "OS_PitOnTheBoil";
        public const float CopperReach = 1.9f;

        // "whose it was|what it was for"
        public static readonly string[] Casks = {
            "the squire|his son's coming of age, to be broached on the day and not before",
            "the Harvest Home|the supper in the tithe barn, the year the wheat came in so heavy",
            "the bell-ringers|the night they rang the full peal at last, all five thousand changes",
            "a young couple at the mill cottages|their wedding, laid down the week he asked her",
            "the cricket club|the match against the next village, win or lose",
            "the brewer's old mother|her ninetieth birthday, which she said she would not see, and did",
            "the lifeboat crew|the first rescue of the winter, whenever it came",
            "the hop-pickers|the last day of picking, when the bins are emptied and everyone is paid",
            "the schoolmaster|the day the new schoolroom opened, with a half-day for the children",
            "the drayman|his last round before he gave up the horses, after forty years",
            "the village|the coronation, with a bonfire on the green",
            "the choir|Christmas Eve, after the carols round the houses",
            "a sailor's widow|the day her boy came home from sea, which she was sure would be soon",
            "the band|the first summer concert on the new bandstand",
            "the brewer himself|the day his own boy was old enough to learn the trade",
            "the night the water came|a cask with no name, only a date, chalked the morning of the flood"
        };

        public static string Whose(int i) { string s = Casks[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string ForWhat(int i) { string s = Casks[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            if (PitBiomes.NightNow())
            {
                try { Bung(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBrewery.Bung: " + e, 81224322); } catch { } }
                try { Boil(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBrewery.Boil: " + e, 81224323); } catch { } }
            }
            if (!PitBiomes.NightNow())
            {
                try { Roll(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBrewery.Roll: " + e, 81224320); } catch { } }
                Malt(map, mem);
                try { Froth(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBrewery.Froth: " + e, 81224321); } catch { } }
            }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(CaskDef);
            if (def == null) return;
            List<Thing> casks = map.listerThings.ThingsOfDef(def);
            if (casks.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.tappedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(casks, p.Position, Reach);
                if (t == null) { mem.caskNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.caskNear.TryGetValue(p.thingIDNumber, out n);
                mem.caskNear[p.thingIDNumber] = ++n;
                if (n < TapLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*chalk on a cask head*", 3f); continue; }
                mem.caskNear.Remove(p.thingIDNumber);
                mem.tappedBy.Add(p.thingIDNumber);
                Tap(p, t, map);
            }
        }

        // ---------------------------------------------------------------- rolled up (round 1061)
        static void Roll(Map map, PitMapMemory mem)
        {
            ThingDef beer = DefDatabase<ThingDef>.GetNamedSilentFail("Beer");
            if (beer == null) return;
            List<Pawn> crabs = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.rolledBy.Contains(p.thingIDNumber)) continue;
                if (crabs == null) { crabs = PitLido.Alive(map, RollDef); if (crabs.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, RollReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                mem.rolledBy.Add(p.thingIDNumber);
                Thing t = ThingMaker.MakeThing(beer);
                t.stackCount = RollBeer;
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(c.DrawPos, map, "*rumble, rumble*", 4f);
                Messages.Message("A cask crab came rumbling across the cellar floor of the drowned brewery the way it rolls itself along, and rolled something up to " + p.LabelShort + "'s feet with it: a little firkin, never broached, the bung still tight and the beer in it sound. " + p.LabelShort + " is bringing it up (" + RollBeer + " " + beer.label + ").", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- on the boil (round 1065)
        static void Boil(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(BoilDef);
            if (hd == null) return;
            HediffDef chill = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitChill");
            List<Pawn> cuttles = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.copperedBy.Contains(p.thingIDNumber)) continue;
                if (cuttles == null) { cuttles = PitLido.Alive(map, CopperDef); if (cuttles.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < cuttles.Count; i++) if (cuttles[i].Position.InHorDistOf(p.Position, CopperReach)) { c = cuttles[i]; break; }
                if (c == null) continue;
                mem.copperedBy.Add(p.thingIDNumber);
                bool thawed = false;
                Hediff h = chill == null ? null : p.health.hediffSet.GetFirstHediffOfDef(chill);
                if (h != null) { p.health.RemoveHediff(h); thawed = true; }
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(c.DrawPos, map, "*on the boil*", 4f);
                Messages.Message("A copper cuttle came down off the cold copper of the drowned brewery and wrapped itself round " + p.LabelShort + ", warm as the copper on brewing day with the wort at a rolling boil" + (thawed ? ", and the chill the water had put into them went out all at once" : "") + ". " + p.LabelShort + " will carry the warmth with them for a while, and the cold of the deeper water will not bite until it fades.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- bunged (round 1064)
        static void Bung(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(BungedDef);
            if (hd == null) return;
            List<Pawn> eels = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.bungedBy.Contains(p.thingIDNumber)) continue;
                if (CesspitBody.Breathes(p)) continue;
                if (eels == null) { eels = PitLido.Alive(map, BungDef); if (eels.Count == 0) return; }
                Pawn e = null;
                for (int i = 0; i < eels.Count; i++) if (eels[i].Position.InHorDistOf(p.Position, BungReach)) { e = eels[i]; break; }
                if (e == null) continue;
                mem.bungedBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(e.DrawPos, map, "*pop*", 4f);
                Messages.Message("A bung eel in the cellar of the drowned brewery pulled its head out of a cask with a pop and came nosing round " + p.LabelShort + "'s diving gear, the way it noses into a bung hole, and stopped up every little leak there was, tight as a cask. " + p.LabelShort + "'s air will go further until the stopping works loose.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- malt (round 1063)
        static void Malt(Map map, PitMapMemory mem)
        {
            List<Pawn> snails = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.needs == null || mem.maltedBy.Contains(p.thingIDNumber)) continue;
                if (snails == null) { snails = PitLido.Alive(map, MaltDef); if (snails.Count == 0) return; }
                Pawn s = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, MaltReach)) { s = snails[i]; break; }
                if (s == null) continue;
                mem.maltedBy.Add(p.thingIDNumber);
                if (p.needs.food != null) p.needs.food.CurLevel += MaltFood;
                if (p.needs.joy != null) p.needs.joy.CurLevel += MaltJoy;
                PitThoughts.Give(p, "OS_PitThought_Malt");
                MoteMaker.ThrowText(s.DrawPos, map, "*sweet as toffee*", 4f);
                Messages.Message(p.LabelShort + " found the trail a malt snail had left over the malting floor of the drowned brewery, a thin brown crust, sweet-smelling, and broke a little off and ate it, the way the brewery children used to when nobody was looking. Sweet as toffee, and warm in the belly.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- a good head (round 1062)
        static void Froth(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(CheerDef);
            if (hd == null) return;
            List<Pawn> jellies = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.frothedBy.Contains(p.thingIDNumber)) continue;
                if (jellies == null) { jellies = PitLido.Alive(map, FrothDef); if (jellies.Count == 0) return; }
                Pawn j = null;
                for (int i = 0; i < jellies.Count; i++) if (jellies[i].Position.InHorDistOf(p.Position, FrothReach)) { j = jellies[i]; break; }
                if (j == null) continue;
                mem.frothedBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(j.DrawPos, map, "*a good head on it*", 4f);
                Messages.Message("A froth jelly rose slowly up through the water beside " + p.LabelShort + " in the drowned brewery, creamy white over its amber heart, the way the head rises on a pint drawn properly, and settled, and " + p.LabelShort + "'s spirits rose with it. They are in good cheer, and it will take more than usual to get them down for a while.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Casks.Length; i++) if (log == null || !log.casksTapped.Contains(Whose(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Casks.Length);
        }

        static void Tap(Pawn p, Thing cask, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.casksTapped.Count == 0;
            bool isNew = log != null && !log.casksTapped.Contains(Whose(i));
            if (isNew) log.casksTapped.Add(Whose(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += TapJoy;
            PitThoughts.Give(p, "OS_PitThought_Tapped");
            MoteMaker.ThrowText(cask.DrawPos, map, "*tap, tap, and the spile out*", 5f);
            Messages.Message(p.LabelShort + " wiped the silt off the head of a cask in the cellar of the drowned brewery and read the chalk on it: " + Whose(i) + ", for " + ForWhat(i) + ". Laid down for the occasion and never tapped. " + p.LabelShort + " took the mallet down off its hook and knocked the tap in, the way the cellarman did, and drew off a little into a pewter tankard from the shelf, and drank to it. Tapped at last." + (first ? " And as the first cask was broached the smell of malt came up through the whole brewery, warm and sweet, and somewhere above, the cold copper ticked, as if it were warming for a brew." : "") + (isNew ? " (" + log.casksTapped.Count + " of " + Casks.Length + " casks.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
