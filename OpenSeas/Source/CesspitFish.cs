// THE CESSPIT'S FISH
//
// The five fish of the crystal shallows (glass minnow, prism perch, sunsucker, crystal ribbon, bubble carp) are
// ordinary fish items named Fish_Pit_*, defined in Defs/Cesspit.xml, so FishKinds makes their swimming animals,
// Specialties their sea dishes and the sushi bar its recipes, like any other fish. Their pictures are drawn by
// hand in FishArt.Known and shipped under Textures/OpenSeas/FishAnimal.
//
// They swim in the cesspit and nowhere else: FishSwim.PickFor leaves them out of every other map, and here a
// map component on the cesspit's surface keeps the crystal water stocked (about eighteen of them, a shoal or a
// pair at a time, never in sight of a colonist). Each layer below has four fish of its own (Layers; the fish of
// the unbottom, three more), stocked the same way on its floor; For(map) says which.

using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class CesspitFish
    {
        public const string Prefix = "Fish_Pit_";

        public static readonly string[] Shallows =
        {
            "Fish_Pit_GlassMinnow", "Fish_Pit_PrismPerch", "Fish_Pit_Sunsucker", "Fish_Pit_CrystalRibbon", "Fish_Pit_BubbleCarp"
        };

        // the fish of each layer below (layer 1 first)
        public static readonly string[][] Layers =
        {
            new[] { "Fish_Pit_VelvetRay", "Fish_Pit_CoralEyeSnapper", "Fish_Pit_SleepyGrouper", "Fish_Pit_WeedSprite" },       // the drowned garden
            new[] { "Fish_Pit_ShardPike", "Fish_Pit_MirrorGar", "Fish_Pit_Bellfish", "Fish_Pit_HollowCod" },                    // the glass forest
            new[] { "Fish_Pit_Lumenfish", "Fish_Pit_LampJaw", "Fish_Pit_FrostHake", "Fish_Pit_GhostSole" },                     // the twilight shelf
            new[] { "Fish_Pit_EmberGoby", "Fish_Pit_VentEel", "Fish_Pit_AshTetra", "Fish_Pit_BoilingBream" },                   // the brine vents
            new[] { "Fish_Pit_BlindMaw", "Fish_Pit_NeedleAngler", "Fish_Pit_Inkwing", "Fish_Pit_HushRay" },                     // the pressing dark
            new[] { "Fish_Pit_Chorister", "Fish_Pit_BoneCarp", "Fish_Pit_MarrowEel" },                                          // the bone choir
            new[] { "Fish_Pit_Twinfish", "Fish_Pit_Glassjaw", "Fish_Pit_PaleSole" },                                            // the mirror floor
        };

        // every layer past the seventh
        public static readonly string[] Unbottom = { "Fish_Pit_StarlessEel", "Fish_Pit_Crownfish", "Fish_Pit_Drifter" };

        public static bool IsPitFish(ThingDef d)
        {
            return d != null && d.defName != null && d.defName.StartsWith(Prefix);
        }

        // Its rarity: the shallows' fish are fine or rare by price; the deep layers' will be rarer still.
        public static int Tier(ThingDef d)
        {
            if (d == null) return FishTiers.Fine;
            float v = d.BaseMarketValue;
            return v >= 14f ? FishTiers.Legendary : v >= 4.5f ? FishTiers.Rare : FishTiers.Fine;
        }

        public static string Where(ThingDef d)
        {
            int layer = LayerOf(d);
            PitBiome home = d == null ? null : PitBiomes.HomeOf(d.defName);
            if (home != null && home.season > 0) return "lives only in the cesspit, " + PitBiomes.WhereWords(home, d.defName);
            if (layer > Layers.Length) return "swims only in the cesspit, in the unbottom (below layer " + Layers.Length + ")";
            return layer <= 0 ? "swims only in the crystal water of the cesspit" : "swims only in the cesspit, in " + CesspitLayers.Label(layer);
        }

        // Which layer this fish swims in (0 for the crystal shallows, -1 if none).
        public static int LayerOf(ThingDef d)
        {
            if (d == null) return -1;
            if (Array.IndexOf(Shallows, d.defName) >= 0) return 0;
            for (int i = 0; i < Layers.Length; i++) if (Array.IndexOf(Layers[i], d.defName) >= 0) return i + 1;
            if (Array.IndexOf(Unbottom, d.defName) >= 0) return Layers.Length + 1;
            PitBiome home = PitBiomes.HomeOf(d.defName);
            return home != null ? home.depth : -1;
        }

        // Where a cesspit fish can be: crystal water on the surface; anywhere open on a layer (it is all under water).
        public static bool Swims(IntVec3 c, Map map)
        {
            if (map == null || !c.InBounds(map) || !c.Standable(map)) return false;
            return IsCrystal(c, map) || CesspitLayers.DepthOf(map) >= 1;
        }

        public static bool IsCrystal(IntVec3 c, Map map)
        {
            if (map == null || !c.InBounds(map)) return false;
            TerrainDef t = c.GetTerrain(map);
            return t != null && (t.defName == Cesspit.WaterDef || t.defName == Cesspit.MidDef || t.defName == Cesspit.DeepDef);     // any depth of it
        }

        // The fish that swim on this map of the cesspit; null if it is not the cesspit.
        public static string[] For(Map map)
        {
            if (map == null) return null;
            if (Cesspit.IsSurface(map)) return PitBiomes.NightNow() ? Night() : Shallows;
            int depth = CesspitLayers.DepthOf(map);
            if (depth >= 1)
            {
                // the biome's own, by day or by night (PitBiomes)
                string[] r = PitBiomes.Roster(PitBiomes.Of(depth), PitBiomes.NightNow() && !PitClock.Evening(map));      // the evening again in the clockworks (round 1603)
                if (r != null && r.Length > 0) return r;
            }
            if (depth >= 1 && depth <= Layers.Length) return Layers[depth - 1];
            if (depth > Layers.Length) return Unbottom;
            return null;
        }

        // THE SHALLOWS AT NIGHT (round 1116): after dark a few of layer 1's night life rise into the crystal water, as it is
        // this season below (never its hunters, never a rare visitor), and sink again at dawn (CesspitLife.SlipAway).
        public static string[] Risers()
        {
            PitBiome b = PitBiomes.For(1, PitBiomes.SeasonNow());
            var l = new List<string>();
            if (b == null) return l.ToArray();
            for (int i = 0; i < b.night.Length; i++)
            {
                string n = b.night[i];
                if (PitBiomes.IsRare(n) || Array.IndexOf(PitCreatures.Hunters, n) >= 0) continue;
                l.Add(n);
            }
            return l.ToArray();
        }

        static string[] Night()
        {
            string[] r = Risers();
            if (r.Length == 0) return Shallows;
            string[] all = new string[Shallows.Length + r.Length];
            Shallows.CopyTo(all, 0);
            r.CopyTo(all, Shallows.Length);
            return all;
        }

        public static bool IsRiser(string defName)
        {
            return defName != null && Array.IndexOf(Shallows, defName) < 0 && Array.IndexOf(Risers(), defName) >= 0;
        }

        // FOLLOWING THE DRIFTER (round 1130). "Nobody has followed one to where it comes from." A party that goes down the
        // hole with a drifter still alive on the layer has followed it: on the layer below, drifters rise out of the next
        // hole, one more than were left alive (at most three), and a message says so. A trail toward the dearest fish.
        public const string Drifter = "Fish_Pit_Drifter";

        public static int Count(Map map, string defName)
        {
            if (map == null) return 0;
            int n = 0;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishInfo info = FishKinds.OfRace(all[i].def);
                if (info != null && info.fish != null && info.fish.defName == defName && !all[i].Dead) n++;
            }
            return n;
        }

        public static void Followed(Map map, int left)
        {
            if (map == null || left <= 0) return;
            ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(Drifter);
            FishInfo info = fish == null ? null : FishKinds.OfFish(fish);
            if (info == null || info.kind == null) return;
            Thing hole = CesspitDiving.HoleOn(map);
            IntVec3 near = hole != null ? hole.Position : map.Center;
            int n = Mathf.Min(left + 1, 3), made = 0;
            Pawn first = null;
            for (int i = 0; i < n; i++)
            {
                IntVec3 c;
                if (!CellFinder.TryFindRandomCellNear(near, map, 6, x => Swims(x, map), out c)) break;
                Pawn p = PawnGenerator.GeneratePawn(info.kind, null);
                if (p == null) break;
                int grade = FishGrade.RollGrade();
                FishGrade.Give(p, grade, FishGrade.RollLook(grade));
                GenSpawn.Spawn(p, c, map, Rot4.Random);
                if (first == null) first = p;
                made++;
            }
            if (made > 0)
                Messages.Message("The party followed the drifter down, and here there " + (made == 1 ? "is one" : "are " + made) + ", rising slowly out of the next hole, as if from further down than anywhere.",
                    new LookTargets(first), MessageTypeDefOf.PositiveEvent, false);
        }

        // A fish for this map, weighted rarer the dearer it is; null if the cesspit has none here.
        public static ThingDef Pick(Map map)
        {
            string[] names = For(map);
            if (names == null) return null;
            var have = new List<ThingDef>();
            for (int i = 0; i < names.Length; i++)
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(names[i]);
                if (d != null && FishKinds.OfFish(d) != null) have.Add(d);
            }
            if (have.Count == 0) return null;
            return have.RandomElementByWeight(delegate(ThingDef d) { return 10f / Mathf.Max(1f, d.BaseMarketValue); });
        }
    }

    public class CesspitLife : MapComponent
    {
        public const int Stock = 18;

        public CesspitLife(Map map) : base(map) { }

        bool rose;          // the surface: the night's risers have been seen to come up (round 1116)

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref rose, "osRose", false);
        }

        public override void MapComponentTick()
        {
            if (Find.TickManager.TicksGame % 1250 != 611) return;
            try { Fade(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the ghost whale's carcass fading: " + e, 81223980); }
            try { Restock(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] stocking the cesspit with fish: " + e, 81223945); }
        }

        int Count()
        {
            int n = 0;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead) continue;
                FishInfo info = FishKinds.OfRace(p.def);
                if (info != null && CesspitFish.IsPitFish(info.fish)) n++;
            }
            return n;
        }

        // DAY AND NIGHT: what does not belong to this hour slips away when nobody is near (a few at a time).
        void SlipAway(string[] now)
        {
            if (CesspitLayers.DepthOf(map) < 1 && !Cesspit.IsSurface(map)) return;     // the surface too: its risers sink at dawn
            List<Pawn> ours = new List<Pawn>(map.mapPawns.FreeColonistsSpawned);
            List<Pawn> all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            string rare = PitBiomes.RareNow(map);
            // at dusk and dawn the layer changes over quickly; the rest of the time a stray now and then
            bool changing = PitBiomes.ChangingNow();
            int most = changing ? 9 : 4;
            float chance = changing ? 0.8f : 0.35f;
            int gone = 0;
            for (int i = 0; i < all.Count && gone < most; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || p.Downed || p.Faction != null) continue;
                FishInfo info = FishKinds.OfRace(p.def);
                if (info == null || !CesspitFish.IsPitFish(info.fish) || Array.IndexOf(now, info.fish.defName) >= 0) continue;
                if (info.fish.defName == rare) continue;        // the rare visitor stays, day and night
                if (PitWhaleFallTurn.OnBones(p)) continue;      // bone worms on bones stay (round 1276)
                if (PitStage.Stays(info.fish.defName, map)) continue;      // the proscenium on the surface stays (round 1381)
                if (map.designationManager.DesignationOn(p, DesignationDefOf.Hunt) != null) continue;
                if (p.MentalStateDef == MentalStateDefOf.ManhunterPermanent) continue;      // still hunting a diver: it does not slip away mid-hunt
                if (p.CurJobDef == JobDefOf.AttackMelee) continue;      // nor mid-fight (the rivals, the dawn battle: round 1152)
                bool seen = false;
                for (int j = 0; j < ours.Count && !seen; j++) if (ours[j].Position.InHorDistOf(p.Position, 16f)) seen = true;
                if (seen || !Rand.Chance(chance)) continue;
                p.Destroy(DestroyMode.Vanish);
                gone++;
            }
        }

        void Restock()
        {
            string[] now = CesspitFish.For(map);
            if (now == null) return;
            if (rose && !PitBiomes.NightNow()) rose = false;
            SlipAway(now);
            Visitor();
            int have = Count();
            int stock = CesspitLayers.DepthOf(map) >= 1 ? Mathf.RoundToInt(Stock * Mathf.Clamp(map.Area / 10000f, 1f, 3f)) : Stock;      // more water, more life: the layers grew to the surface's size
            if (have >= stock) return;
            // a fresh map is stocked all at once; after that, a shoal or a pair at a time
            int rounds = have == 0 ? 8 : PitBiomes.ChangingNow() ? 3 : 1;
            for (int r = 0; r < rounds * (stock / Stock) && have < stock; r++)
            {
                ThingDef fish = CesspitFish.Pick(map);
                FishInfo info = fish == null ? null : FishKinds.OfFish(fish);
                if (info == null || info.kind == null) return;
                IntVec3 at;
                // FROM THE DARK (round 1141): after dark, on a layer already stocked, a hunter comes in from the edge of
                // the layer and makes its way in, rather than being there all at once
                bool fromDark = have > 0 && CesspitLayers.DepthOf(map) >= 1 && PitBiomes.NightNow()
                    && info.kind.race != null && info.kind.race.race != null && info.kind.race.race.predator;
                if (!(fromDark && Edge(out at)) && !Spot(out at)) return;
                IntRange g = info.kind.wildGroupSize;
                int n = Mathf.Clamp(g.max > 0 ? g.RandomInRange : 1, 1, stock - have);
                for (int i = 0; i < n; i++)
                {
                    IntVec3 c = at;
                    for (int t = 0; t < 8; t++)
                    {
                        IntVec3 near = at + GenRadial.RadialPattern[Rand.Range(0, 21)];
                        if (CesspitFish.Swims(near, map)) { c = near; break; }
                    }
                    Pawn p = PawnGenerator.GeneratePawn(info.kind, null);
                    if (p == null) break;
                    int grade = FishGrade.RollGrade();
                    FishGrade.Give(p, grade, FishGrade.RollLook(grade));
                    GenSpawn.Spawn(p, c, map, Rot4.Random);
                    have++;
                    if (!rose && Cesspit.IsSurface(map) && CesspitFish.IsRiser(fish.defName)) Rise(p);
                }
            }
        }

        // the first riser of the night: a message, if anyone is on the beach to see it
        void Rise(Pawn p)
        {
            rose = true;
            if (map.mapPawns.FreeColonistsSpawnedCount == 0) return;
            PitBiome b = PitBiomes.For(1, PitBiomes.SeasonNow());
            Messages.Message("Night on the cesspit: " + Find.ActiveLanguageWorker.WithIndefiniteArticle(p.def.label) + " has risen into the crystal water from "
                + (b == null ? "the layer below" : b.name) + ", and others will follow it up until dawn.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
        }

        // THE GHOST WHALE (round 579): its carcass fades away if nobody has butchered it within a quarter of a day, on any map.
        public const int FadeTicks = 15000;
        void Fade()
        {
            List<Thing> corpses = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            for (int i = corpses.Count - 1; i >= 0; i--)
            {
                Corpse c = corpses[i] as Corpse;
                if (c == null || c.Destroyed || c.InnerPawn == null || c.InnerPawn.def == null) continue;
                FishInfo info = FishKinds.OfRace(c.InnerPawn.def);
                if (info == null || info.fish == null) continue;
                if (info.fish.defName == "Fish_Pit_PhoenixFish" && c.Age >= AshTicks) { Ash(c); continue; }
                if (info.fish.defName != "Fish_Pit_GhostWhale" || c.Age < FadeTicks) continue;
                IntVec3 at = c.PositionHeld;
                bool seen = c.Spawned;
                c.Destroy(DestroyMode.Vanish);
                if (seen) Messages.Message("The ghost whale's carcass has faded away, as if it had never been there.", new TargetInfo(at, map), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // THE PHOENIX FISH (round 588): a day after it dies, its carcass burns away to ash, and on the next dive to the
        // lava gardens there is a phoenix fish again (CesspitDive.phoenix).
        public const int AshTicks = 60000;
        void Ash(Corpse c)
        {
            IntVec3 at = c.PositionHeld;
            bool seen = c.Spawned;
            c.Destroy(DestroyMode.Vanish);
            if (seen)
            {
                FilthMaker.TryMakeFilth(at, map, ThingDefOf.Filth_Ash, 3);
                Messages.Message("The phoenix fish's carcass has burned away to ash. Somewhere in the lava gardens, something red and gold is swimming.", new TargetInfo(at, map), MessageTypeDefOf.NeutralEvent, false);
            }
            CesspitDive d = CesspitDive.Get;
            if (d != null) d.phoenix = true;
        }

        // THE CALF'S MOTHER (round 585): the first time a party comes to the leviathan's road after the colony killed the
        // leviathan calf, the leviathan is there, by day or by night, and it has been waiting.
        void Mother(CesspitDive d)
        {
            if (d == null || !d.calfKilled || d.layer != map || d.biome != "Leviathan") return;
            ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail("Fish_Pit_Leviathan");
            FishInfo info = fish == null ? null : FishKinds.OfFish(fish);
            if (info == null || info.kind == null) { d.calfKilled = false; return; }
            IntVec3 at;
            if (!Spot(out at)) return;
            Pawn p = PawnGenerator.GeneratePawn(info.kind, null);
            if (p == null) return;
            int grade = FishGrade.RollGrade();
            FishGrade.Give(p, grade, FishGrade.RollLook(grade));
            GenSpawn.Spawn(p, at, map, Rot4.Random);
            p.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, transitionSilently: true);
            d.calfKilled = false;
            Find.LetterStack.ReceiveLetter("The calf's mother", "The leviathan is on its road, and it is not passing through. It has been waiting for whoever killed its calf, and it does not care which of you it was.",
                LetterDefOf.ThreatBig, new LookTargets(p));
        }

        // RARE VISITORS (round 578): if this dive has its place's rare visitor, it comes once, out of sight; one of it.
        void Visitor()
        {
            CesspitDive d = CesspitDive.Get;
            Mother(d);
            string rare = PitBiomes.RareNow(map);
            if (rare == null || d.rareCome) return;
            ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(rare);
            FishInfo info = fish == null ? null : FishKinds.OfFish(fish);
            if (info == null || info.kind == null) { d.rareCome = true; return; }
            IntVec3 at;
            if (!Spot(out at)) return;
            Pawn p = PawnGenerator.GeneratePawn(info.kind, null);
            if (p == null) return;
            int grade = FishGrade.RollGrade();
            FishGrade.Give(p, grade, FishGrade.RollLook(grade));
            GenSpawn.Spawn(p, at, map, Rot4.Random);
            d.rareCome = true;
            // the pearl dragon's hoard (round 590): its pearls are somewhere on the layer, out of sight, for a diver to find
            if (rare == "Fish_Pit_PearlDragon")
            {
                ThingDef pearl = DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaPearl");
                IntVec3 hoard;
                if (pearl != null && Spot(out hoard))
                {
                    Thing t = ThingMaker.MakeThing(pearl);
                    t.stackCount = Rand.RangeInclusive(4, 8);
                    GenPlace.TryPlaceThing(t, hoard, map, ThingPlaceMode.Near);
                }
            }
            // the blue whale is heard before it is seen (round 580)
            if (rare == "Fish_Pit_BlueWhale")
                Messages.Message("A sound so low the divers feel it in their chests before they hear it: something enormous has come onto the shelf.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
        }

        public bool SpotFor(out IntVec3 at) { return Spot(out at); }

        // a crystal-water cell out of every colonist's sight
        // a swimmable cell near the edge of the layer (within eight cells of it: the layers are often walled), out of
        // sight of the divers (round 1141)
        bool Edge(out IntVec3 at)
        {
            List<Pawn> ours = new List<Pawn>(map.mapPawns.FreeColonistsSpawned);
            for (int tries = 0; tries < 80; tries++)
            {
                IntVec3 c = CellFinder.RandomCell(map);
                int fromEdge = Mathf.Min(Mathf.Min(c.x, map.Size.x - 1 - c.x), Mathf.Min(c.z, map.Size.z - 1 - c.z));
                if (fromEdge > 8 || !CesspitFish.Swims(c, map) || c.Fogged(map)) continue;
                bool seen = false;
                for (int i = 0; i < ours.Count && !seen; i++) if (ours[i].Position.InHorDistOf(c, 14f)) seen = true;
                if (seen) continue;
                at = c;
                return true;
            }
            at = IntVec3.Invalid;
            return false;
        }

        bool Spot(out IntVec3 at)
        {
            List<Pawn> ours = new List<Pawn>(map.mapPawns.FreeColonistsSpawned);
            for (int tries = 0; tries < 60; tries++)
            {
                IntVec3 c = CellFinder.RandomCell(map);
                if (!CesspitFish.Swims(c, map) || c.Fogged(map)) continue;
                bool seen = false;
                for (int i = 0; i < ours.Count && !seen; i++) if (ours[i].Position.InHorDistOf(c, 14f)) seen = true;
                if (seen && tries < 40) continue;
                at = c;
                return true;
            }
            at = IntVec3.Invalid;
            return false;
        }
    }
}
