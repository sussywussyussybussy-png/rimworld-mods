// SWIMMING FISH: what the fish animals do on a map.
//
// Every fish that can be caught is an animal of its own (FishKinds.cs makes the kinds: "tuna", "cod", "marlin"),
// with its own body, picture in three views, size, speed, bite and temper. This file is the animal's class
// (FishPawn) and what goes on round it:
//
//  - Butchered, a fish animal gives its fish and nothing else: no meat, no leather. How many follows its meat
//    amount (so its size, its rarity and the butcher's skill). The QUALITY of the fish is the animal's rarity,
//    less what a messy kill cost it (FishGrade.FleshGrade): each kind has a best way of being taken.
//  - The catch board lists what is swimming now (SwimmingLine).
//  - They come up with the rest of the sea's life (SeaLife.cs lists each kind where its fish is caught;
//    Surfacing.cs spawns the shoals) and go down again after a while.
//  - A dead fish floating in the sea, where no hauler can walk, is hauled aboard whole by whoever of yours passes
//    within two cells of it (FishSwimMap), set down beside them to be butchered at a table. What it is cut into is
//    sashimi, more the bigger it was; a fish caught on a line is caught alive (LiveFish.cs).
//  - AN OLDER VERSION had one kind of animal, "fish", that wore a fish item's picture. One of those left in a
//    save is turned into the proper animal, of the same rarity, when the map next looks (Convert).
//  - ISEKAI LEVELING: FishSwimMap is also where a sea creature's rank there is raised for its rarity, a few
//    seconds after it arrives (FishGrade.Isekai).
//
// The pattern race and kind and the fish's body are in Defs/Cooking.xml. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class FishSwim
    {
        public const string KindName = "OS_Fish";      // the pattern, and the one kind of the older version

        // What is swimming on this map now, for the catch board: "tuna x3 (one of them legendary, rainbow), cod x2".
        public static string SwimmingLine(Map map)
        {
            if (map == null) return null;
            var kinds = new List<ThingDef>();
            var counts = new List<int>();
            var bestGrade = new List<int>();
            var bestLook = new List<int>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Fish == null) continue;
                Hediff_FishGrade g = FishGrade.Of(f);
                int grade = g == null ? FishGrade.Common : g.Grade, look = g == null ? FishGrade.Plain : g.look;
                int at = kinds.IndexOf(f.Fish);
                if (at < 0) { kinds.Add(f.Fish); counts.Add(1); bestGrade.Add(grade); bestLook.Add(look); }
                else { counts[at]++; if (grade > bestGrade[at]) { bestGrade[at] = grade; bestLook[at] = look; } }
            }
            if (kinds.Count == 0) return null;
            var sb = new System.Text.StringBuilder("Swimming here now: ");
            for (int i = 0; i < kinds.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(kinds[i].label + " x" + counts[i]);
                if (bestGrade[i] >= FishGrade.Rare) sb.Append(" (" + (counts[i] > 1 ? "one of them " : "") + FishGrade.Words(bestGrade[i], bestLook[i]) + ")");
            }
            sb.Append(".");
            return sb.ToString();
        }

        // Which fish one of the older, plain "fish" is to become: one of this map's waters if it has any.
        public static ThingDef PickFor(Map map)
        {
            ThingDef pit = CesspitFish.Pick(map);        // the cesspit has its own fish (CesspitFish.cs)
            if (pit != null) return pit;
            var local = new List<FishInfo>();
            var anywhere = new List<FishInfo>();
            List<FishInfo> all = FishKinds.All;
            for (int i = 0; i < all.Count; i++)
            {
                if (CesspitFish.IsPitFish(all[i].fish)) continue;        // and its fish swim nowhere else
                anywhere.Add(all[i]);
                if (FishTiers.SwimsHere(all[i].fish, map)) local.Add(all[i]);
            }
            List<FishInfo> from = local.Count > 0 ? local : anywhere;
            if (from.Count == 0) return null;
            return from.RandomElementByWeight(delegate(FishInfo f)
            {
                int tier = FishTiers.Of(f.fish);
                return tier <= FishTiers.Common ? 6f : tier == FishTiers.Fine ? 3f : tier == FishTiers.Rare ? 1.2f : 0.3f;
            }).fish;
        }
    }

    public class FishSwimMap : MapComponent
    {
        public FishSwimMap(Map map) : base(map) { }

        public override void MapComponentTick()
        {
            int t = Find.TickManager.TicksGame;
            if (t % 60 == 23)
            {
                try { Sweep(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] taking floating fish aboard: " + e, 81223503); }
            }
            if (t % 250 == 117)
            {
                try { Ranks(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] rarity and Isekai ranks: " + e, 81223715); }
                try { Counterparts.Tick(map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] counterparts: " + e, 81223734); }
            }
        }

        // ISEKAI LEVELING: a creature that has been here for one look already gets its rank raised for its rarity.
        void Ranks()
        {
            if (!FishGrade.IsekaiLoaded) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || p.RaceProps == null || !p.RaceProps.Animal) continue;
                Hediff_FishGrade h = FishGrade.Of(p);
                if (h == null || h.ranked) continue;
                if (!h.seen) { h.seen = true; continue; }
                h.ranked = true;
                try { FishGrade.Isekai(p, h.Grade); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] raising an Isekai rank: " + e, 81223716); }
            }
        }

        void Sweep()
        {
            // the plain "fish" of an older version: made into the proper animal
            List<FishPawn> old = null;
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                FishPawn f = pawns[i] as FishPawn;
                if (f != null && !f.Dead && f.def.defName == FishKinds.Pattern) { if (old == null) old = new List<FishPawn>(); old.Add(f); }
            }
            if (old != null) for (int i = 0; i < old.Count; i++) Convert(old[i]);

            // dead, and floating where no one can walk
            List<Pawn> takers = null;
            List<Thing> corpses = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            for (int i = corpses.Count - 1; i >= 0; i--)
            {
                Corpse c = corpses[i] as Corpse;
                FishPawn f = c == null ? null : c.InnerPawn as FishPawn;
                if (f == null || !c.Spawned || c.IsForbidden(Faction.OfPlayer) || !Sea.IsSeaWater(c.Position, map) && !CesspitFish.IsCrystal(c.Position, map)) continue;
                if (c.Position.Standable(map)) continue;          // a hauler can fetch it
                if (takers == null) takers = Takers();
                Pawn by = Near(takers, c.Position);
                if (by != null) TakeAboard(by, f, c, 0.8f);
            }
        }

        void Convert(FishPawn f)
        {
            ThingDef fish = f.legacyFish ?? FishSwim.PickFor(map);
            FishInfo info = FishKinds.OfFish(fish);
            if (info == null) { fish = FishSwim.PickFor(map); info = FishKinds.OfFish(fish); }
            if (info == null) return;
            Hediff_FishGrade g = FishGrade.Of(f);
            int grade = g == null ? FishGrade.RollGrade() : g.Grade;
            int look = g == null || FishGrade.FitLook(grade, g.look) == FishGrade.Plain ? FishGrade.RollLook(grade) : g.look;
            IntVec3 at = f.Position;
            Rot4 rot = f.Rotation;
            bool hunted = map.designationManager.DesignationOn(f, DesignationDefOf.Hunt) != null;
            Pawn p = PawnGenerator.GeneratePawn(info.kind, f.Faction);
            FishGrade.Give(p, grade, look);
            f.Destroy(DestroyMode.Vanish);
            GenSpawn.Spawn(p, at, map, rot);
            if (hunted && p.Faction == null) map.designationManager.AddDesignation(new Designation(p, DesignationDefOf.Hunt));
        }

        List<Pawn> Takers()
        {
            var list = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || p.Downed || p.Faction != Faction.OfPlayer) continue;
                if (Mover.IsVehicle(p) || (p.RaceProps != null && p.RaceProps.Humanlike)) list.Add(p);
            }
            return list;
        }

        static Pawn Near(List<Pawn> takers, IntVec3 at)
        {
            for (int i = 0; i < takers.Count; i++)
                if (takers[i].Position.InHorDistOf(at, 2.2f)) return takers[i];
            return null;
        }

        // The body is hauled aboard whole, beside whoever passed, to be butchered like any other (LiveFish.cs).
        void TakeAboard(Pawn by, FishPawn f, Thing gone, float efficiency)
        {
            Corpse c = gone as Corpse;
            if (c == null || !c.Spawned) return;
            IntVec3 was = c.Position;
            Vector3 at = c.DrawPos;
            c.DeSpawn();
            bool placed = false;
            try { placed = GenPlace.TryPlaceThing(c, by.Position, map, ThingPlaceMode.Near, null, delegate(IntVec3 x) { return x.Standable(map); }); }
            catch (Exception) { }
            if (!placed && !c.Destroyed && !c.Spawned)
            {
                bool carried = false;
                if (Mover.IsVehicle(by)) try { carried = by.inventory != null && by.inventory.innerContainer.TryAdd(c); } catch (Exception) { }
                if (!carried) { GenSpawn.Spawn(c, was, map); return; }
            }
            MoteMaker.ThrowText(at, map, "Hauled aboard: " + f.LabelShort, new Color(0.8f, 0.95f, 1f), 3.5f);
        }
    }

    public class FishPawn : Pawn
    {
        public ThingDef legacyFish;     // only on the plain "fish" of an older version: which fish it was

        // The fish this animal is.
        public ThingDef Fish
        {
            get
            {
                FishInfo i = FishKinds.OfRace(def);
                return i != null ? i.fish : legacyFish;
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Defs.Look(ref legacyFish, "osFish");
        }

        // An ambusher (PitAmbush.cs) is seen once it is hurt or dead.
        // THE STONE CARP (round 588): standing still, it is a statue again, and nothing hurts it.
        public override void PreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
        {
            base.PreApplyDamage(ref dinfo, out absorbed);
            if (!absorbed && PitCatch.Lassoed(this)) { absorbed = true; return; }        // on a lasso, kept alive (PitCatch.cs)
            Pawn netBy; ThingWithComps netOf;
            if (!absorbed && NetMelee.ByNet(dinfo, out netBy, out netOf)) { NetMelee.Struck(this, netBy, netOf); absorbed = true; return; }     // the hand net never hurts a fish (NetMelee.cs)
            if (!absorbed) PitWays.Before(this, ref dinfo);       // the redesign's ways (PitWays.cs): shut up in its shell
            if (!absorbed) OldJaw.Armour(this, ref dinfo);       // the Old Jaw's helmet (PitOldJaw.cs)
            if (!absorbed) Listener.Armour(this, ref dinfo);     // the Listener's ears (PitListener.cs)
            if (!absorbed && PitBubble.Takes(this, dinfo)) { absorbed = true; return; }     // the bubble carp's bubble, once (PitBubble.cs)
            if (absorbed || Fish == null || Fish.defName != "Fish_Pit_StoneCarp" || !Spawned || pather == null || pather.Moving) return;
            absorbed = true;
            MoteMaker.ThrowText(DrawPos, Map, "stone", 2f);
        }

        public override void PostApplyDamage(DamageInfo dinfo, float totalDamageDealt)
        {
            base.PostApplyDamage(dinfo, totalDamageDealt);
            try { PitAmbush.Reveal(this); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] an ambusher hurt: " + e, 81223972); }
        }

        public override void Kill(DamageInfo? dinfo, Hediff exactCulprit = null)
        {
            if (PitCatch.Lassoed(this)) return;                     // on a lasso, kept alive (PitCatch.cs)
            if (NetMelee.Spares(this, dinfo)) return;               // the hand net catches or tangles, never kills (NetMelee.cs)
            PitWays.OnDeath(this);                                  // its young swim free (PitWays.cs)
            try { PitHunt.Avenge(this, dinfo); }                    // the pack avenges (PitHunt.cs, round 1142)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pack avenges: " + e, 81224397); }
            try { PitChoir.Broken(this); }                          // a chorister killed mid-song (PitChoir.cs, round 1287)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bone choir broken: " + e, 81224503); }
            try { PitEye.Weeps(this); }                             // a lid crab killed on the open eye (PitEye.cs, round 1288)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the open eye weeps: " + e, 81224504); }
            try { PitAmbush.Reveal(this); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] an ambusher killed: " + e, 81223973); }
            try { PitBounty b = PitBounty.Get; if (b != null) b.Killed(this, dinfo); }     // BANK'S BOUNTIES (PitBounty.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Bank's bounty on a kill: " + e, 81223983); }
            try { if (Faction == null && MapHeld != null && Fish != null && !PitLeviathan.Is(Fish.defName)) GrottoBull.Taken(MapHeld, GrottoBull.KillBuild); }      // the Grotto Bull's grotto (PitLeviathans.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Grotto Bull's grotto: " + e, 81241076); }
            try { Barrenmaker.Killed(this); }                      // a sunflower star killed, in the kelp cathedral (PitBarrenmaker.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Barrenmaker's star: " + e, 81241482); }
            try { CinderIguana.Killed(this); }                     // a marine iguana killed, in the lava gardens (PitCinderIguana.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Cinder Iguana's kin: " + e, 81241492); }
            try { Chainmother.Killed(this); }                      // a chain siphon killed, on the glowing curtain (PitChainmother.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Chainmother's kin: " + e, 81241503); }
            try { Quern.Killed(this); }                        // an eagle ray killed, on the pearl beds (PitQuern.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Quern's kin: " + e, 81241513); }
            try { Glory.Killed(this); }                        // a comb jelly killed, in the prism caves (PitGlory.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Glory's kind: " + e, 81241521); }
            try { Undertaker.Killed(this); }                   // a sleeper shark killed, at the whale fall (PitUndertaker.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Undertaker's kind: " + e, 81241530); }
            try { Fourlegs.Killed(this); }                     // a coelacanth killed, at the brine lake (PitFourlegs.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Old Fourlegs' kind: " + e, 81241540); }
            try { Widower.Killed(this); }                      // a basket shrimp killed, in the sponge cathedral (PitWidower.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Widower's kind: " + e, 81241549); }
            try { Tongue.Killed(this); }                       // a tongue-biter killed, in the black maw (PitTongue.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Tongue's kind: " + e, 81241558); }
            try { Groundskeeper.Killed(this); }                       // a topiary puffer killed, in the drowned garden (PitGroundskeeper.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Groundskeeper's kind: " + e, 81241567); }
            try { Skyhorn.Killed(this); }                       // one of its narwhals killed, on the aurora shelf (PitSkyhorn.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Skyhorn's kind: " + e, 81241577); }
            try { Sounder.Killed(this); }                       // one of its snailfish killed, in the unbottom (PitSounder.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Sounder's kind: " + e, 81241586); }
            try { RoadMother.Killed(this); }                       // one of her serpents killed, on the leviathan's road (PitRoadMother.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Road-Mother's kind: " + e, 81241595); }
            try { Bloodletter.Killed(this); }                      // one of the bloodworms feeding with it killed, on the beating heart (PitBloodletter.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Bloodletter's kind: " + e, 81241612); }
            try { Shusher.Killed(this); }                          // one of the page lice eating the books with it killed, in the drowned library (PitShusher.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Shusher's kind: " + e, 81241621); }
            try { Midnight.Killed(this); }                         // one of the tick crabs that keep the seconds killed, in the drowned clockworks (PitMidnight.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Old Midnight's kind: " + e, 81241631); }
            try { OldBlue.Killed(this); }                          // a cleaver prawn killed, in the drowned kitchen (PitOldBlue.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Old Blue's kind: " + e, 81241638); }
            try { LastExpress.Killed(this); }                        // a coal eel, which keeps its fire, killed in the drowned station (PitLastExpress.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Last Express's fireman: " + e, 81241645); }
            try { OldLight.Killed(this); }                           // a wrecker angler, a false light it hunts, killed at the drowned lighthouse (PitOldLight.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Old Light's false lights: " + e, 81241654); }
            try { Knell.Killed(this); }                              // a bell ringer, which rings for it, killed on the field of bells (PitKnell.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Knell's bell ringers: " + e, 81241661); }
            try { Showcase.Killed(this); }                           // a gawper, its audience, killed in the upturned aquarium (PitShowcase.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Showcase's audience: " + e, 81241670); }
            try { HighDiver.Killed(this); }                          // one of the lengths mackerel, the shoal it swims with, killed at the drowned lido (PitHighDiver.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the High Diver's kin: " + e, 81241686); }
            try { LeadingLady.Killed(this); }                        // an understudy, who would go on in her place, killed in the drowned theatre (PitLeadingLady.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Leading Lady's understudy: " + e, 81241695); }
            try { PaintedMare.Killed(this); }                        // a barker cormorant, who calls the punters to her ride, killed at the drowned fair (PitPaintedMare.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Painted Mare's barker: " + e, 81241703); }
            try { OrchardFather.Killed(this); }                      // a hatchling, one of his, killed in the egg orchard (PitOrchardFather.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Orchard Father's hatchling: " + e, 81241712); }
            try { Swallow.Killed(this); }                            // a blue dragon, one of its brood, killed in the upside-down sea (PitSwallow.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Swallow's blue dragon: " + e, 81241755); }
            try { Unclaimed.Killed(this); }                          // a thimble hermit, one of its brood, killed in the lost property office (PitUnclaimed.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Unclaimed's thimble hermit: " + e, 81241763); }
            try { Firmament.Killed(this); }                          // an orrery brittle star, one of its brood, killed in the drowned observatory (PitFirmament.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Firmament's orrery brittle star: " + e, 81241772); }
            try { ReturnToSender.Killed(this); }                     // a dead-letter ray, one of its brood, killed in the sea's post office (PitReturnToSender.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Return to Sender's dead-letter rays: " + e, 81241792); }
            try { OldBogey.Killed(this); }                           // a bogey frogfish, one of its brood, killed in the drowned nursery (PitOldBogey.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Old Bogey's bogey frogfish: " + e, 81241782); }
            try { Glazier.Killed(this); }                            // a petal angel, one of her bees, killed in the glass garden (PitGlazier.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Glazier's petal angel: " + e, 81241747); }
            try { Bishop.Killed(this); }                             // a saltfin, one of his flock, killed in the salt cathedral (PitBishop.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Bishop's saltfin: " + e, 81241739); }
            try { Mourner.Killed(this); }                            // a stonefish, one of hers, killed in the drowned hall (PitMourner.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Mourner's stonefish: " + e, 81241730); }
            try { Chaperone.Killed(this); }                          // a debutante mandarin, one of hers, killed in the drowned ballroom (PitChaperone.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Chaperone's debutante: " + e, 81241721); }
            try { OldSoak.Killed(this); }                            // a doctor fish, the ones that nibble its scalds, killed in the drowned bathhouse (PitOldSoak.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Old Soak's doctor fish: " + e, 81241679); }
            try { BarGrudgeJaw.Killed(this); }                      // the grudge's jaw, for a bar's wall (BarGrudgeJaw.cs, backlog 296)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the grudge jaw: " + e, 81241329); }
            try { PitGrudge.Killed(this); }                         // the grudge ends with her (PitGrudge.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the leviathan's grudge ended: " + e, 81224469); }
            try { PitKettleClutch.Killed(this, dinfo); }           // her eggs go cold (PitKettleClutch.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the kettle's eggs gone cold: " + e, 81224467); }
            try { PitLog l = PitLog.Get; if (l != null) l.Killed(this, dinfo); }           // TAKEN BY, THE CALF'S MOTHER (PitLog.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pit log on a kill: " + e, 81223984); }
            base.Kill(dinfo, exactCulprit);
            try { PitTun.Died(this); }                              // the dust bear waits it out (PitTun.cs, round 1149)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the dust bear drying: " + e, 81224403); }
        }

        // Butchered, it is the fish it was: so many of them, of the quality of its rarity and its kill.
        public override IEnumerable<Thing> ButcherProducts(Pawn butcher, float efficiency)
        {
            ThingDef fish = Fish;
            if (fish == null) return base.ButcherProducts(butcher, efficiency);
            var made = new List<Thing>();
            try
            {
                int n = Mathf.Max(1, Mathf.RoundToInt(this.GetStatValue(StatDefOf.MeatAmount) * efficiency * 0.5f));      // sashimi: the bigger the fish, the more
                Hediff_FishGrade g = FishGrade.Of(this);
                int rarity = g == null ? FishGrade.Common : g.Grade;
                int quality = g == null ? FishGrade.Common : FishGrade.FleshGrade(this);
                int look = g != null && quality == rarity ? g.look : FishGrade.Plain;      // spoiled flesh has lost what was odd about it
                while (n > 0)
                {
                    Thing t;
                    CompFishGrade.nextGrade = quality;
                    CompFishGrade.nextLook = look;
                    try { t = ThingMaker.MakeThing(fish); }
                    finally { CompFishGrade.nextGrade = -1; CompFishGrade.nextLook = -1; }
                    t.stackCount = Mathf.Min(n, Mathf.Max(1, fish.stackLimit));
                    n -= t.stackCount;
                    made.Add(t);
                }
                try { Swallowed.Belly(this, butcher, rarity, made); }        // SWALLOWED WHOLE (Swallowed.cs)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] what a fish had swallowed: " + e, 81223806); }
                try { Ink.FromBody(this, made); }                             // INK (Ink.cs)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] ink from a fish: " + e, 81223815); }
                try { PitKeepsakes.FromBody(this, butcher, made); }         // KEEPSAKES OF THE RARE VISITORS (PitKeepsakes.cs)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a rare visitor's keepsake: " + e, 81223981); }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] butchering a fish: " + e, 81223501); }
            return made;
        }
    }
}
