using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

// LIFE IN THE LAYERS, round 2: the places stir. Every 30 ticks, on the cesspit's layers, for what is on screen only:
//
//  - Each of the place's own things (OS_PitFeature_*) does what it would: vents, chimneys, kilns, ovens, stoves, hot
//    pools, engines and washing machines breathe steam; anvils, switchboards, mainsprings and pumps spit sparks;
//    crystals, starstones, prisms, glass flowers, chandeliers, projectors and siphons pulse with light; everything else
//    (wrecks, clams, bells, bones, cradles) lets go a thread of bubbles now and then.
//  - Bubbles come up off the floor here and there, more of them deeper down.
//  - From layer 5 down, the creatures on screen glow faintly now and then (round 4).
//  - Each place has its own air (round 7): steam where it is hot, glints where it is starry, murk in the dead places,
//    rime where it is cold, floating dust in the busy ones.
//  - Round 11: the lighthouse sweeps a beam round from the middle; the aurora hangs waving ribbons of light.
//  - Round 12: the heart beats; the clock keeps the hour with two hands of light; stars streak across the starry places.
//  - Round 15: ink clouds bloom in the kraken's water; the maw breathes in and out.
//  - Round 16: will-o'-wisps wander the dark places.
//  - Round 17: marine snow sinks slowly through the water from layer 3 down.
//  - Round 19: bells, notes and drops send rings of light spreading out (bell field, bandstand, bath).
//  - Round 21: ember cracks glow and spit sparks; sulphur flats breathe yellow fumes.
//  - Round 22: star floor, coins, ice and glass glint; aurora silt glows; tar burps; brine and kelp beds bubble.
//  - Round 23: big creatures on the move leave a wake of bubbles.
//  - Round 24: the divers breathe out bubbles. Round 26: petals drift in the gardens, pollen in the apiary and greenhouse.
//  - Round 29: from layer 5 down a big swimmer's wake glows.
//  - Round 31: pale shafts of light fall in the two shallowest layers.
//  - Round 34: spotlights sweep the stage, ballroom, cinema, fair, lanes and rink.
//  - Round 36: lightning in the weather station, rain in the drowned sky. Round 38: a huge shadow passes in the leviathan's water.
//  - Round 39: at the faster game speeds these are looked at less often. Round 40: rainbow sparkle in the glass and prism places.
//  - Round 42: spokes of light turn round the mill's wheels. Round 44: on the underside of the sea the bubbles fall.
//  - Round 45: hunters' eyes glint at night. Round 47: a fixed starfield twinkles in the star places.
//  - Rounds 82-84: airs for the amber, kelp, reef, chemist, fire station, hospital and nursery.
//  - Rounds 85-87: confetti in the toyshop, lamplight in the parlour, spores off the sponges, glints in the aquarium,
//    camera flashes in the studio, and a lit train running across the station.
//  - Rounds 88-90: the town hall's bell rings the hour, lit windows by night in the city, a chandelier in the hall, a
//    ripple of light across the curtains.
//  - Round 1655: when the clockwork snail stops (PitTricks), every diving bell on the field rings at once: a ring of
//    light from each, a few heard knocking (Peal). Round 1656: the snow crabs leave a little rime behind them as they
//    march across the ice grotto at night (PitMarch).
//
// What a thing does is read from its name (Kind). Purely to look at: nothing is changed. Not tested in the game. C# 5.

namespace OpenSeas
{
    public class PitStir : MapComponent
    {
        enum Stir { Bubbles, Steam, Sparks, Glow }

        int pit = -1, depth, air = -1;
        string place;
        List<Vector3> wisps;
        List<float> heading;
        List<Vector3> spots;
        List<float> spotHeading;
        List<IntVec3> starfield;
        int shadowAt = -1;
        Vector3 shadowFrom, shadowDir;
        readonly List<KeyValuePair<Vector3, int>> rings = new List<KeyValuePair<Vector3, int>>();

        // round 7: what hangs in the water of each place. 1 steam, 2 glints, 3 murk, 4 rime, 5 dust; 0 nothing more
        static int Air(string key)
        {
            switch (key)
            {
                case "Vents": case "Lava": case "Sulphur": case "Tar": case "Bath": case "Kitchen": case "Bakery": case "Smithy":
                case "Launderette": case "Brewery": case "Pottery": case "Dairy": case "Lido": case "Hotel":
                    return 1;
                case "Starfall": case "Stars": case "Planetarium": case "Aurora": case "Prism": case "Pearl": case "Wishes": case "Glass":
                case "GlassGarden": case "Mirror": case "Ballroom": case "Cinema": case "Eye": case "Lighthouse":
                    return 2;
                case "Graveyard": case "Bone": case "Lost": case "Dark": case "Hollow": case "Maw": case "Fossil": case "WhaleFall":
                case "Leviathan": case "Unbottom": case "Kraken": case "Waxworks": case "Underside":
                    return 3;
                case "Ice": case "Brinicle": case "Salt": case "Rink": case "BrineLake": case "Weather":
                    return 4;
                case "Mill": case "Printworks": case "Ropewalk": case "Tailor": case "Loft": case "Store": case "Garage": case "Boatyard":
                case "Library": case "School": case "Barber": case "Apiary": case "Exchange": case "Pawnshop": case "Post":
                    return 5;
            }
            return 0;
        }


        // a line of light from the middle at an angle (0 is north, clockwise), for the clock's hands
        static void Hand(Map map, CellRect view, float ang, float reach, float size) { Hand(map, view, map.Center.ToVector3Shifted(), ang, reach, size, 3f); }

        static void Hand(Map map, CellRect view, Vector3 o, float ang, float reach, float size, float from)
        {
            Vector3 dir = Vector3Utility.FromAngleFlat(ang);
            for (float r = from; r < reach; r += Mathf.Min(2f, reach / 3f))
            {
                IntVec3 c = (o + dir * r).ToIntVec3();
                if (view.Contains(c) && c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.ThrowLightningGlow(o + dir * r, map, size);
            }
        }
        string SafeKey()
        {
            try { return GenStep_CesspitLayer.LayoutKey(map); } catch (Exception) { return null; }
        }
        readonly List<Thing> features = new List<Thing>();
        readonly List<Stir> kinds = new List<Stir>();
        int listedAt = -99999;

        public PitStir(Map map) : base(map) { }

        // round 1655: every bell on the field rings at once, a moment apart, when the clockwork snail stops
        public const string Bell = "OS_PitFeature_DivingBell";
        public void Peal()
        {
            int now = Find.TickManager.TicksGame;
            var bells = new List<Thing>();
            List<Thing> all = map.listerThings.AllThings;
            for (int i = 0; i < all.Count; i++) if (all[i].Spawned && all[i].def.defName == Bell) bells.Add(all[i]);
            for (int i = 0; i < bells.Count && i < 40; i++) rings.Add(new KeyValuePair<Vector3, int>(bells[i].DrawPos, now + Rand.Range(0, 4) * 30));
            if (Find.CurrentMap != map || bells.Count == 0) return;
            SoundDef clap = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Pit_BellClap");
            if (clap == null) return;
            for (int k = 0; k < 3; k++) clap.PlayOneShot(new TargetInfo(bells.RandomElement().Position, map));
        }

        static Stir Kind(string defName)
        {
            string n = defName;
            // (cesspit round 189) the dead chimneys of the brine vents are cold, and brine crystals are only salt: bubbles;
            // the pot boiling on a lava crack and the sulphur miners' capped fumarole do steam
            if (n.Contains("ColdChimney") || n.Contains("FallenChimney") || n.Contains("BrineCrystals")) return Stir.Bubbles;
            if (n.Contains("CrackPot") || n.Contains("CondensingPipes")) return Stir.Steam;
            if (n.Contains("Vent") || n.Contains("Chimney") || n.Contains("HotPool") || n.Contains("Kiln") || n.Contains("Oven") || n.Contains("Stove")
                || n.Contains("Engine") || n.Contains("Washing") || n.Contains("Cask") || n.Contains("Press")) return Stir.Steam;
            if (n.Contains("Anvil") || n.Contains("Switchboard") || n.Contains("Mainspring") || n.Contains("Escalator") || n.Contains("Pump")) return Stir.Sparks;
            if (n.Contains("Crystal") || n.Contains("Starstone") || n.Contains("Prism") || n.Contains("Flower") || n.Contains("Chandelier")
                || n.Contains("Projector") || n.Contains("Siphon") || n.Contains("Telescope") || n.Contains("SaltPillar")) return Stir.Glow;
            return Stir.Bubbles;
        }

        public override void MapComponentTick()
        {
            int now = Find.TickManager.TicksGame;
            if (now % 30 != 13) return;
            // round 39: at the faster speeds every 30 ticks is many more effects a second: look in less often
            if (Find.TickManager.CurTimeSpeed >= TimeSpeed.Superfast && now % 90 != 13) return;
            if (pit < 0) { try { depth = CesspitLayers.DepthOf(map); pit = depth >= 1 ? 1 : 0; } catch (Exception) { pit = 0; } }
            if (pit == 0 || Find.CurrentMap != map) return;
            try { Tick(now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the layers stirring: " + e, 81229141); }
        }

        void Tick(int now)
        {
            if (now - listedAt > 2500)
            {
                listedAt = now;
                features.Clear(); kinds.Clear();
                List<Thing> all = map.listerThings.AllThings;
                for (int i = 0; i < all.Count; i++)
                    if (all[i].def.defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) { features.Add(all[i]); kinds.Add(Kind(all[i].def.defName)); }
            }
            CellRect view = Find.CameraDriver.CurrentViewRect.ExpandedBy(2);
            for (int i = 0; i < features.Count; i++)
            {
                Thing t = features[i];
                if (!t.Spawned || !view.Contains(t.Position)) continue;
                Vector3 at = t.DrawPos;
                switch (kinds[i])
                {
                    case Stir.Steam:
                        if (Rand.Chance(0.35f)) FleckMaker.ThrowSmoke(at + new Vector3(Rand.Range(-0.3f, 0.3f), 0f, 0.4f), map, Rand.Range(0.7f, 1.4f));
                        break;
                    case Stir.Sparks:
                        if (Rand.Chance(0.12f)) FleckMaker.ThrowMicroSparks(at, map);
                        break;
                    case Stir.Glow:
                        if (Rand.Chance(0.18f)) FleckMaker.ThrowLightningGlow(at, map, Rand.Range(0.9f, 1.8f));
                        break;
                    default:
                        if (Rand.Chance(0.06f)) Bubbles(at, 2 + Rand.Range(0, 3));
                        break;
                }
            }
            // round 24: the divers breathe. Every person on screen down here lets a few bubbles go now and then
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                if (x.Dead || x.RaceProps == null || !x.RaceProps.Humanlike || !view.Contains(x.Position) || !Rand.Chance(0.2f)) continue;
                Vector3 head = x.DrawPos + new Vector3(Rand.Range(-0.1f, 0.1f), 0f, 0.35f);
                if (head.ShouldSpawnMotesAt(map)) { FleckMaker.ThrowAirPuffUp(head, map); if (Rand.Chance(0.4f)) FleckMaker.ThrowAirPuffUp(head + new Vector3(0.1f, 0f, 0.2f), map); }
            }
            // round 26: petals and pollen. Pink petals drift in the gardens and the bloom; pollen in the apiary and the greenhouse
            if (place == "Garden" || place == "Bloom" || place == "Orchard" || place == "GlassGarden" || place == "Greenhouse" || place == "Apiary" || place == "Bandstand")
            {
                bool pollen = place == "Apiary" || place == "Greenhouse";
                for (int k = 0; k < 3; k++)
                {
                    IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                    if (!c.InBounds(map) || !c.ShouldSpawnMotesAt(map) || !Rand.Chance(0.6f)) continue;
                    FleckMaker.ThrowDustPuffThick(c.ToVector3Shifted(), map, pollen ? Rand.Range(0.3f, 0.5f) : Rand.Range(0.4f, 0.7f),
                        pollen ? new Color(1f, 0.85f, 0.2f, 0.7f) : new Color(1f, 0.6f, 0.75f, 0.75f));
                }
            }
            // round 31: light shafts. In the two shallowest layers, broad pale columns of light fall here and there, slowly
            bool moon = PitLife.Night(map);       // round 78: by night only a little pale moonlight comes down, in thin cold patches
            if (depth <= 2 && Rand.Chance(moon ? 0.06f : 0.12f))
            {
                IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                if (c.InBounds(map) && c.ShouldSpawnMotesAt(map))
                    for (int k = 0; k < 3; k++)
                    {
                        Vector3 at = c.ToVector3Shifted() + new Vector3(0f, 0f, k * 1.3f);
                        if (moon) FleckMaker.ThrowDustPuffThick(at, map, Rand.Range(1.4f, 2.2f), new Color(0.7f, 0.8f, 1f, 0.25f));
                        else FleckMaker.ThrowLightningGlow(at, map, Rand.Range(2.4f, 3.4f));
                    }
            }
            // round 23: wakes. A creature of size 1 and up on the move leaves bubbles behind it, more the bigger and faster
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.pather == null || !f.pather.Moving || !view.Contains(f.Position)) continue;
                FishInfo info = FishKinds.OfRace(f.def);
                if (info == null || info.size < 1f) continue;
                bool fast = f.CurJob != null && f.CurJob.locomotionUrgency == Verse.AI.LocomotionUrgency.Sprint;
                if (!Rand.Chance(Mathf.Min(0.9f, 0.2f * info.size * (fast ? 2f : 1f)))) continue;
                Vector3 back = f.DrawPos - f.Rotation.FacingCell.ToVector3() * Mathf.Min(info.size * 0.5f, 2f);
                if (back.ShouldSpawnMotesAt(map)) FleckMaker.ThrowAirPuffUp(back + new Vector3(Rand.Range(-0.3f, 0.3f), 0f, Rand.Range(-0.3f, 0.3f)), map);
                if (depth >= 5 && back.ShouldSpawnMotesAt(map) && Rand.Chance(0.5f)) FleckMaker.ThrowLightningGlow(back, map, Mathf.Clamp(info.size * 0.25f, 0.3f, 0.8f));      // round 29: deep down the wake glows
                if (info.size >= 1.5f && Rand.Chance(0.4f) && back.ShouldSpawnMotesAt(map))      // round 66: the big ones stir the silt as they pass
                    FleckMaker.ThrowDustPuffThick(back + new Vector3(Rand.Range(-0.5f, 0.5f), 0f, Rand.Range(-0.5f, 0.5f)), map, Mathf.Clamp(info.size * 0.5f, 0.8f, 2f), new Color(0.45f, 0.4f, 0.32f, 0.45f));
            }
            // round 1656: the snow crabs marching across the ice grotto at night kick up a little rime as they go
            if (place == "Ice" && PitBiomes.NightNow())
                foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
                {
                    FishPawn f = x as FishPawn;
                    if (f == null || f.Dead || f.Fish == null || f.Fish.defName != PitMarch.Crab || f.pather == null || !f.pather.Moving) continue;
                    if (!view.Contains(f.Position) || !Rand.Chance(0.3f)) continue;
                    Vector3 heel = f.DrawPos - f.Rotation.FacingCell.ToVector3() * 0.3f + new Vector3(Rand.Range(-0.2f, 0.2f), 0f, Rand.Range(-0.2f, 0.2f));
                    if (heel.ShouldSpawnMotesAt(map)) FleckMaker.ThrowDustPuffThick(heel, map, Rand.Range(0.3f, 0.5f), new Color(0.9f, 0.95f, 1f, 0.55f));
                }
            // round 69: a creature that is bleeding leaves faint red clouds behind it in the water
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.health == null || !view.Contains(f.Position) || !Rand.Chance(0.5f)) continue;
                if (f.health.hediffSet.BleedRateTotal <= 0.01f || !f.DrawPos.ShouldSpawnMotesAt(map)) continue;
                FleckMaker.ThrowDustPuffThick(f.DrawPos + new Vector3(Rand.Range(-0.3f, 0.3f), 0f, Rand.Range(-0.3f, 0.3f)), map, Rand.Range(0.5f, 1f), new Color(0.6f, 0.08f, 0.08f, 0.45f));
            }
            // round 111: at night the greatest creatures sing: a ring of faint light goes out from them now and then
            if (PitLife.Night(map))
                foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
                {
                    FishPawn f = x as FishPawn;
                    if (f == null || f.Dead || !view.Contains(f.Position) || !Rand.Chance(0.02f)) continue;
                    FishInfo info = FishKinds.OfRace(f.def);
                    if (info == null || info.size < 3f) continue;
                    float rr = Rand.Range(2.5f, 4f);
                    for (int a = 0; a < 360; a += 30) { Vector3 v = f.DrawPos + Vector3Utility.FromAngleFlat(a) * rr; if (v.ShouldSpawnMotesAt(map)) FleckMaker.ThrowLightningGlow(v, map, 0.5f); }
                }
            // round 93: a giant lying still breathes out now and then, a tall column of bubbles rising off it
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.pather == null || f.pather.Moving || !view.Contains(f.Position) || !Rand.Chance(0.03f)) continue;
                FishInfo info = FishKinds.OfRace(f.def);
                if (info != null && info.size >= 2f) Bubbles(f.DrawPos + new Vector3(0f, 0f, 0.5f), 7);
            }
            // deep down (layer 5 and below) the creatures glow faintly now and then, the bigger ones more often
            if (depth >= 5)
                foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
                {
                    FishPawn f = x as FishPawn;
                    if (f == null || f.Dead || !view.Contains(f.Position)) continue;
                    FishInfo info = FishKinds.OfRace(f.def);
                    float size = info == null ? 0.5f : info.size;
                    if (Rand.Chance(0.03f + 0.02f * Mathf.Min(size, 3f))) FleckMaker.ThrowLightningGlow(f.DrawPos, map, Mathf.Clamp(size * 0.8f, 0.4f, 2f));
                }
            // the place's own air (round 7)
            if (air < 0) { place = SafeKey(); air = Air(place); }
            // round 19: ripples. In the bell field a bell rings now and then, on the bandstand a note sounds, in the bath
            // a drop falls: a ring of light spreads out from it and fades
            if ((place == "BellField" || place == "Bandstand" || place == "Bath") && Rand.Chance(0.07f) && rings.Count < 6)
            {
                Vector3 at = IntVec3.Invalid.ToVector3();
                List<Thing> seen = new List<Thing>();
                foreach (Thing t in features) if (t.Spawned && view.Contains(t.Position)) seen.Add(t);
                if (seen.Count > 0) at = seen.RandomElement().DrawPos;
                else { IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1)); if (c.InBounds(map)) at = c.ToVector3Shifted(); }
                if (at.x >= 0f) rings.Add(new KeyValuePair<Vector3, int>(at, now));
            }
            for (int r = rings.Count - 1; r >= 0; r--)
            {
                if (now < rings[r].Value) continue;          // round 1655: a bell of the peal that has not rung yet
                float rad = (now - rings[r].Value) / 30f * 1.4f + 0.8f;
                if (rad > 9f) { rings.RemoveAt(r); continue; }
                int dots = Mathf.Clamp((int)(rad * 3f), 6, 24);
                for (int k = 0; k < dots; k++)
                {
                    Vector3 p = rings[r].Key + Vector3Utility.FromAngleFlat(k * 360f / dots) * rad;
                    IntVec3 c = p.ToIntVec3();
                    if (view.Contains(c) && c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.ThrowLightningGlow(p, map, Mathf.Lerp(0.9f, 0.3f, rad / 9f));
                }
            }
            // round 34: spotlights. On the stage, in the ballroom, the cinema, the fair, the lanes and the rink, two pools of
            // light sweep slowly about
            if (place == "Stage" || place == "Ballroom" || place == "Cinema" || place == "Fair" || place == "Lanes" || place == "Rink")
            {
                if (spots == null)
                {
                    spots = new List<Vector3>(); spotHeading = new List<float>();
                    for (int k = 0; k < 2; k++) { spots.Add(CellFinder.RandomNotEdgeCell(5, map).ToVector3Shifted()); spotHeading.Add(Rand.Range(0f, 360f)); }
                }
                for (int k = 0; k < spots.Count; k++)
                {
                    spotHeading[k] += Rand.Range(-12f, 12f);
                    Vector3 s = spots[k] + Vector3Utility.FromAngleFlat(spotHeading[k]) * 0.9f;
                    if (!s.ToIntVec3().InBounds(map) || s.ToIntVec3().DistanceToEdge(map) < 3) { spotHeading[k] += 180f; s = spots[k]; }
                    spots[k] = s;
                    if (!view.Contains(s.ToIntVec3()) || !s.ShouldSpawnMotesAt(map)) continue;
                    FleckMaker.ThrowLightningGlow(s, map, 2.2f);
                    FleckMaker.ThrowLightningGlow(s + new Vector3(0.6f, 0f, 0.3f), map, 1.4f);
                }
            }
            // round 36: weather. Lightning flashes now and then in the weather station's water; rain streaks down through
            // the drowned sky
            if (place == "Weather" && Rand.Chance(0.03f))
            {
                IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                if (c.InBounds(map) && c.ShouldSpawnMotesAt(map))
                    for (int k = 0; k < 4; k++) FleckMaker.ThrowLightningGlow(c.ToVector3Shifted() + new Vector3(Rand.Range(-3f, 3f), 0f, Rand.Range(-3f, 3f)), map, Rand.Range(5f, 8f));
            }
            else if (place == "DrownedSky")
                for (int k = 0; k < 6; k++)
                {
                    IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                    if (!c.InBounds(map) || !c.ShouldSpawnMotesAt(map)) continue;
                    FleckCreationData d = FleckMaker.GetDataStatic(c.ToVector3Shifted(), map, FleckDefOf.AirPuff, Rand.Range(0.2f, 0.35f));
                    d.velocityAngle = 180f + Rand.Range(-5f, 5f);
                    d.velocitySpeed = Rand.Range(3f, 4.5f);
                    map.flecks.CreateFleck(d);
                }
            // round 38: in the leviathan's water, now and then something huge passes far below: a long dark shadow that
            // slides across the layer and is gone
            if (place == "Leviathan")
            {
                if (shadowAt < 0 && Rand.Chance(0.004f))
                {
                    shadowAt = now;
                    bool horiz = Rand.Bool;
                    shadowFrom = horiz ? new Vector3(-10f, 0f, Rand.Range(map.Size.z * 0.2f, map.Size.z * 0.8f)) : new Vector3(Rand.Range(map.Size.x * 0.2f, map.Size.x * 0.8f), 0f, -10f);
                    shadowDir = horiz ? new Vector3(1f, 0f, Rand.Range(-0.2f, 0.2f)).normalized : new Vector3(Rand.Range(-0.2f, 0.2f), 0f, 1f).normalized;
                }
                if (shadowAt >= 0)
                {
                    Vector3 head = shadowFrom + shadowDir * ((now - shadowAt) / 30f * 0.8f);
                    if ((now - shadowAt) > 30 * (map.Size.x + map.Size.z) / 0.8f) shadowAt = -1;
                    else
                        for (int k = 0; k < 7; k++)
                        {
                            Vector3 p = head - shadowDir * (k * 2.2f);
                            IntVec3 c = p.ToIntVec3();
                            if (view.Contains(c) && c.InBounds(map) && c.ShouldSpawnMotesAt(map))
                                FleckMaker.ThrowDustPuffThick(p, map, Mathf.Lerp(6f, 3f, k / 6f), new Color(0.02f, 0.03f, 0.05f, 0.35f));
                        }
                }
            }
            // round 40: in the glass, the prism and the glass garden the light breaks into colours: little puffs of every
            // hue, the colour turning slowly with the hour
            if (place == "Glass" || place == "Prism" || place == "GlassGarden")
                for (int k = 0; k < 3; k++)
                {
                    IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                    if (!c.InBounds(map) || !c.ShouldSpawnMotesAt(map) || !Rand.Chance(0.6f)) continue;
                    float hue = ((now / 60f) * 0.01f + c.x * 0.013f + c.z * 0.007f) % 1f;
                    Color col = Color.HSVToRGB(hue, 0.7f, 1f); col.a = 0.6f;
                    FleckMaker.ThrowDustPuffThick(c.ToVector3Shifted(), map, Rand.Range(0.35f, 0.6f), col);
                }
            // round 42: the mill's wheels. Round each of the mill's own things on screen, four spokes of light turn
            if (place == "Mill")       // (at most six wheels turning on screen at a time)
                for (int i = 0, wheels = 0; i < features.Count && wheels < 6; i++)
                {
                    Thing t = features[i];
                    if (!t.Spawned || !view.Contains(t.Position)) continue;
                    wheels++;
                    float spin = (now * 0.8f + t.thingIDNumber * 37f) % 90f;
                    for (int s = 0; s < 4; s++) Hand(map, view, t.DrawPos, spin + s * 90f, 3.2f, 0.6f, 1f);
                }
            // round 45: at night the eyes of the creatures that hunt divers catch the light: a pair of small glints at
            // the head now and then. Round 47: in the star places a fixed field of stars twinkles, a few at a time.
            if (PitLife.Night(map))
                foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
                {
                    FishPawn f = x as FishPawn;
                    if (f == null || f.Dead || f.Fish == null || !view.Contains(f.Position) || !Rand.Chance(0.25f)) continue;
                    if (PitCreatures.Sight(f.Fish.defName, true) <= 0f) continue;
                    Vector3 face = f.DrawPos + f.Rotation.FacingCell.ToVector3() * 0.35f;
                    Vector3 side = new Vector3(f.Rotation.FacingCell.z, 0f, -f.Rotation.FacingCell.x) * 0.12f;
                    if (face.ShouldSpawnMotesAt(map)) { FleckMaker.ThrowLightningGlow(face + side, map, 0.25f); FleckMaker.ThrowLightningGlow(face - side, map, 0.25f); }
                }
            if (place == "Stars" || place == "Planetarium" || place == "Starfall")
            {
                if (starfield == null)
                {
                    starfield = new List<IntVec3>();
                    Rand.PushState(map.uniqueID);
                    for (int k = 0; k < map.Area / 120; k++) starfield.Add(CellFinder.RandomCell(map));
                    Rand.PopState();
                }
                for (int k = 0; k < 5 && starfield.Count > 0; k++)
                {
                    IntVec3 s = starfield.RandomElement();
                    if (view.Contains(s) && s.ShouldSpawnMotesAt(map)) FleckMaker.ThrowLightningGlow(s.ToVector3Shifted(), map, Rand.Range(0.3f, 0.6f));
                }
            }
            // round 81: from the fourth layer down, faint lichen glows on the rock faces: a few soft blue-green points
            // on the edges of the stone, here and there across the screen
            if (depth >= 4)
                for (int k = 0; k < 4; k++)
                {
                    IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                    if (!c.InBounds(map) || !c.Standable(map) || !c.ShouldSpawnMotesAt(map)) continue;
                    IntVec3 wall = IntVec3.Invalid;
                    for (int d = 0; d < 4 && !wall.IsValid; d++)
                    {
                        IntVec3 o = c + GenAdj.CardinalDirections[d];
                        if (o.InBounds(map) && o.Impassable(map)) wall = o;
                    }
                    if (!wall.IsValid) continue;
                    FleckMaker.ThrowDustPuffThick((c.ToVector3Shifted() + wall.ToVector3Shifted()) * 0.5f, map, Rand.Range(0.3f, 0.5f), new Color(0.3f, 1f, 0.8f, 0.5f));
                }
            // rounds 82-84: places that had no air of their own.
            //  - Amber: slow honey-gold motes hang in the water. Kelp: green flecks drift off the fronds with the current.
            //  - Reef: puffs of reef colour, coral pink, sea blue, sun yellow. Chemist: bubbles of green and violet.
            //  - Fire station: now and then a red flash goes round, an old alarm. Hospital and nursery: soft white light.
            if (place != null)
            {
                Color tint = Color.clear; int puffs = 0; float size = 0.5f;
                switch (place)
                {
                    case "Amber": tint = new Color(1f, 0.7f, 0.2f, 0.45f); puffs = 3; size = 0.45f; break;
                    case "Kelp": tint = new Color(0.35f, 0.7f, 0.3f, 0.5f); puffs = 3; size = 0.35f; break;
                    case "Reef":
                        Color[] reef = { new Color(1f, 0.45f, 0.55f, 0.55f), new Color(0.3f, 0.7f, 1f, 0.55f), new Color(1f, 0.9f, 0.3f, 0.55f) };
                        tint = reef[Rand.Range(0, reef.Length)]; puffs = 3; size = 0.4f; break;
                    case "Chemist": tint = Rand.Bool ? new Color(0.4f, 1f, 0.3f, 0.5f) : new Color(0.7f, 0.35f, 1f, 0.5f); puffs = 2; size = 0.35f; break;
                    case "Hospital": case "Nursery": tint = new Color(0.95f, 0.98f, 1f, 0.3f); puffs = 1; size = 1.2f; break;
                    // rounds 85-87
                    case "Toyshop": tint = Color.HSVToRGB(Rand.Value, 0.8f, 1f); tint.a = 0.6f; puffs = 3; size = 0.3f; break;
                    case "Parlour": tint = new Color(1f, 0.65f, 0.35f, 0.3f); puffs = 1; size = 1.4f; break;
                    case "Sponges": tint = new Color(1f, 0.95f, 0.6f, 0.4f); puffs = 3; size = 0.3f; break;
                    case "Aquarium": tint = new Color(0.75f, 0.9f, 1f, 0.35f); puffs = 2; size = 0.7f; break;
                }
                for (int k = 0; k < puffs; k++)
                {
                    IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                    if (!c.InBounds(map) || !c.ShouldSpawnMotesAt(map) || !Rand.Chance(0.6f)) continue;
                    if (place == "Kelp" && c.GetPlant(map) == null) continue;               // only off the plants
                    FleckMaker.ThrowDustPuffThick(c.ToVector3Shifted(), map, size * Rand.Range(0.8f, 1.2f), tint);
                }
                // round 86: in the studio a camera flash goes off somewhere now and then
                if (place == "Studio" && Rand.Chance(0.08f))
                {
                    IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                    if (c.InBounds(map) && c.ShouldSpawnMotesAt(map)) { FleckMaker.ThrowLightningGlow(c.ToVector3Shifted(), map, 3f); FleckMaker.ThrowLightningGlow(c.ToVector3Shifted(), map, 1.2f); }
                }
                // round 87: in the station a train's lit windows run across the layer once in a while, west to east
                if (place == "Station")
                {
                    int cycle = 2400, t = now % cycle;
                    if (t < 300)
                    {
                        float head = t / 300f * (map.Size.x + 30f) - 15f;
                        int z = map.Center.z + map.Size.z / 5;
                        for (int car = 0; car < 6; car++)
                        {
                            IntVec3 c = new IntVec3(Mathf.RoundToInt(head - car * 3f), 0, z);
                            if (view.Contains(c) && c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.ThrowLightningGlow(c.ToVector3Shifted(), map, car == 0 ? 2f : 1.2f);
                        }
                    }
                }
                // round 88: the town hall's bell strikes the hour: rings of light go out from the middle
                if (place == "TownHall" && now % GenDate.TicksPerHour < 30)
                    for (float r = 5f; r <= 17f; r += 6f)
                        for (int a = 0; a < 360; a += 30)
                        {
                            Vector3 v = map.Center.ToVector3Shifted() + Vector3Utility.FromAngleFlat(a + r * 7f) * r;
                            if (view.Contains(v.ToIntVec3()) && v.ShouldSpawnMotesAt(map)) FleckMaker.ThrowLightningGlow(v, map, 0.9f);
                        }
                // round 89: by night in the drowned city and the town hall's square a few windows are lit: warm points
                // beside the walls
                if ((place == "City" || place == "TownHall") && PitLife.Night(map))
                    for (int k = 0; k < 4; k++)
                    {
                        IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                        if (!c.InBounds(map) || !c.Standable(map) || !c.ShouldSpawnMotesAt(map)) continue;
                        for (int d = 0; d < 4; d++)
                        {
                            IntVec3 o = c + GenAdj.CardinalDirections[d];
                            Building b = o.InBounds(map) ? o.GetEdifice(map) : null;
                            if (b == null || b.def != ThingDefOf.Wall) continue;
                            FleckMaker.ThrowDustPuffThick((c.ToVector3Shifted() + o.ToVector3Shifted()) * 0.5f, map, 0.5f, new Color(1f, 0.8f, 0.4f, 0.6f));
                            break;
                        }
                    }
                // round 90: a chandelier hangs over the middle of the great hall, its lights flickering; a curtain of
                // light ripples slowly across the curtains
                if (place == "Hall")
                    for (int k = 0; k < 6; k++)
                    {
                        Vector3 v = map.Center.ToVector3Shifted() + Vector3Utility.FromAngleFlat(k * 60f + now * 0.2f) * 2.5f;
                        if (Rand.Chance(0.7f) && view.Contains(v.ToIntVec3()) && v.ShouldSpawnMotesAt(map)) FleckMaker.ThrowLightningGlow(v, map, Rand.Range(0.5f, 0.8f));
                    }
                if (place == "Curtain")
                {
                    int x = Mathf.RoundToInt((now * 0.04f) % (map.Size.x + 20f)) - 10;
                    for (int z = view.minZ; z <= view.maxZ; z += 3)
                    {
                        IntVec3 c = new IntVec3(x + Mathf.RoundToInt(Mathf.Sin(z * 0.15f + now * 0.004f) * 3f), 0, z);
                        if (view.Contains(c) && c.InBounds(map) && c.ShouldSpawnMotesAt(map) && Rand.Chance(0.6f)) FleckMaker.ThrowLightningGlow(c.ToVector3Shifted(), map, 0.9f);
                    }
                }
                // round 91: in the menagerie pairs of eyes shine out of the dark corners by the cage walls; along the
                // canal the water spills and bubbles where it runs deep
                if (place == "Menagerie" && Rand.Chance(0.5f))
                {
                    IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                    if (c.InBounds(map) && c.Standable(map) && c.ShouldSpawnMotesAt(map) && PitLife.Snug(map, c))
                    {
                        FleckMaker.ThrowLightningGlow(c.ToVector3Shifted() + new Vector3(-0.15f, 0f, 0f), map, 0.25f);
                        FleckMaker.ThrowLightningGlow(c.ToVector3Shifted() + new Vector3(0.15f, 0f, 0f), map, 0.25f);
                    }
                }
                if (place == "Canal")
                    for (int k = 0; k < 4; k++)
                    {
                        IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                        if (!c.InBounds(map) || !c.ShouldSpawnMotesAt(map)) continue;
                        TerrainDef t = c.GetTerrain(map);
                        if (t == null || t.passability == Traversability.Impassable || !(t.defName.Contains("Water") || t.defName.Contains("Pool") || t.defName.Contains("Brine"))) continue;
                        Bubbles(c.ToVector3Shifted(), 2);
                    }
                if (place == "FireStation" && now % 900 < 30)
                {
                    float ang = ((now / 900) % 30) * 12f;      // a little further round each flash
                    Hand(map, view, map.Center.ToVector3Shifted(), ang, Mathf.Min(map.Size.x, map.Size.z) * 0.3f, 1.3f, 4f);
                    for (int k = 0; k < 3; k++)
                    {
                        IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                        if (c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.ThrowFireGlow(c.ToVector3Shifted(), map, 1.2f);
                    }
                }
            }
            // round 16: will-o'-wisps in the dark places, a few lights that wander slowly about the layer
            if (place == "Graveyard" || place == "Lost" || place == "Hollow" || place == "Dark" || place == "Twilight" || place == "Bone")
            {
                if (wisps == null)
                {
                    wisps = new List<Vector3>(); heading = new List<float>();
                    for (int k = 0; k < 5; k++) { wisps.Add(CellFinder.RandomCell(map).ToVector3Shifted()); heading.Add(Rand.Range(0f, 360f)); }
                }
                for (int k = 0; k < wisps.Count; k++)
                {
                    heading[k] += Rand.Range(-25f, 25f);
                    Vector3 w = wisps[k] + Vector3Utility.FromAngleFlat(heading[k]) * 0.45f;
                    if (!w.ToIntVec3().InBounds(map)) { w = CellFinder.RandomCell(map).ToVector3Shifted(); heading[k] = Rand.Range(0f, 360f); }
                    wisps[k] = w;
                    IntVec3 c = w.ToIntVec3();
                    if (view.Contains(c) && c.ShouldSpawnMotesAt(map)) FleckMaker.ThrowLightningGlow(w, map, Rand.Range(0.5f, 0.8f));
                }
            }
            // round 11: the lighthouse's beam sweeps round from the middle; the aurora hangs ribbons of light that wave
            if (place == "Lighthouse")
            {
                float ang = (now * 0.4f) % 360f;
                Vector3 o = map.Center.ToVector3Shifted(), dir = Vector3Utility.FromAngleFlat(ang);
                float reach = Mathf.Min(map.Size.x, map.Size.z) * 0.5f;
                for (float r = 4f; r < reach; r += 3f)
                {
                    IntVec3 c = (o + dir * r).ToIntVec3();
                    if (view.Contains(c) && c.InBounds(map) && c.ShouldSpawnMotesAt(map))
                        FleckMaker.ThrowLightningGlow(c.ToVector3Shifted(), map, Mathf.Lerp(1.8f, 0.7f, r / reach));
                }
            }
            // round 12: the heart beats (two pulses, a rest); the clock's two hands keep the hour; stars fall streaking
            else if (place == "Heart")
            {
                int beat = (now / 30) % 5;
                if (beat == 0 || beat == 1)
                {
                    Vector3 o = map.Center.ToVector3Shifted();
                    float r = beat == 0 ? 7f : 10f;
                    for (int k = 0; k < 10; k++)
                    {
                        IntVec3 c = (o + Vector3Utility.FromAngleFlat(k * 36f + beat * 18f) * r).ToIntVec3();
                        if (view.Contains(c) && c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.ThrowLightningGlow(c.ToVector3Shifted(), map, beat == 0 ? 2.2f : 1.4f);
                    }
                }
            }
            else if (place == "Clock")
            {
                float hours = GenLocalDate.DayPercent(map) * 24f;
                Hand(map, view, (hours % 12f) / 12f * 360f, Mathf.Min(map.Size.x, map.Size.z) * 0.22f, 1.6f);
                Hand(map, view, (hours % 1f) * 360f, Mathf.Min(map.Size.x, map.Size.z) * 0.38f, 1.1f);
            }
            else if ((place == "Starfall" || place == "Stars") && Rand.Chance(0.12f))
            {
                Vector3 s = new Vector3(Rand.Range(view.minX, view.maxX + 1), 0f, Rand.Range(view.minZ, view.maxZ + 1));
                Vector3 dir = Vector3Utility.FromAngleFlat(Rand.Range(120f, 150f));
                for (int k = 0; k < 7; k++)
                {
                    IntVec3 c = (s + dir * k * 1.2f).ToIntVec3();
                    if (c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.ThrowLightningGlow(c.ToVector3Shifted(), map, Mathf.Lerp(1.6f, 0.3f, k / 6f));
                }
            }
            // round 15: somewhere in the kraken's water a cloud of ink blooms now and then; the maw breathes, the water
            // drawn in towards the middle for a while, then blown out again
            else if (place == "Kraken" && Rand.Chance(0.06f))
            {
                IntVec3 c0 = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                for (int k = 0; k < 9; k++)
                {
                    IntVec3 c = c0 + GenRadial.RadialPattern[Rand.Range(0, 21)];
                    if (c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.ThrowDustPuffThick(c.ToVector3Shifted(), map, Rand.Range(1.8f, 3f), new Color(0.05f, 0.04f, 0.08f, 0.85f));
                }
            }
            else if (place == "Maw")
            {
                bool inhale = (now / 600) % 2 == 0;          // 10 seconds in, 10 out
                Vector3 o = map.Center.ToVector3Shifted();
                for (int k = 0; k < 5; k++)
                {
                    IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                    if (!c.InBounds(map) || !c.ShouldSpawnMotesAt(map) || c.InHorDistOf(map.Center, 4f)) continue;
                    float toMid = (o - c.ToVector3Shifted()).AngleFlat();
                    FleckCreationData d = FleckMaker.GetDataStatic(c.ToVector3Shifted(), map, FleckDefOf.AirPuff, Rand.Range(0.5f, 0.9f));
                    d.velocityAngle = inhale ? toMid : toMid + 180f;
                    d.velocitySpeed = Rand.Range(1.5f, 2.6f);
                    map.flecks.CreateFleck(d);
                }
            }
            else if (place == "Aurora")
                for (int band = 0; band < 3; band++)
                {
                    float z0 = map.Size.z * (0.25f + 0.25f * band);
                    for (int x = view.minX; x <= view.maxX; x += 6)
                    {
                        if (!Rand.Chance(0.45f)) continue;
                        IntVec3 c = new IntVec3(x, 0, Mathf.RoundToInt(z0 + Mathf.Sin(x * 0.09f + now * 0.0025f + band * 2.1f) * 7f));
                        if (view.Contains(c) && c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.ThrowLightningGlow(c.ToVector3Shifted(), map, Rand.Range(0.8f, 1.4f));
                    }
                }
            if (air > 0)
                for (int k = 0; k < 2; k++)
                {
                    IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                    if (!c.InBounds(map) || !c.ShouldSpawnMotesAt(map) || c.GetEdifice(map) != null || !Rand.Chance(0.6f)) continue;
                    Vector3 v = c.ToVector3Shifted();
                    switch (air)
                    {
                        case 1: FleckMaker.ThrowSmoke(v, map, Rand.Range(1.2f, 2.2f)); break;                       // hot: steam off the floor
                        case 2: FleckMaker.ThrowLightningGlow(v, map, Rand.Range(0.3f, 0.6f)); break;              // starry: glints
                        case 3: FleckMaker.ThrowDustPuffThick(v, map, Rand.Range(1.5f, 2.6f), new Color(0.2f, 0.22f, 0.2f, 0.5f)); break;   // dead places: murk
                        case 4: FleckMaker.ThrowDustPuffThick(v, map, Rand.Range(0.6f, 1.1f), new Color(0.9f, 0.95f, 1f, 0.6f)); break;     // cold: drifting rime
                        case 5: FleckMaker.ThrowDustPuffThick(v, map, Rand.Range(0.8f, 1.4f), new Color(1f, 0.85f, 0.5f, 0.5f)); break;     // warm and busy: floating dust and flour
                    }
                }
            // a current carries motes across the screen (round 5)
            if (PitLife.HasCurrent(map))
            {
                Vector3 run = Vector3Utility.FromAngleFlat(PitLife.Current(map));
                for (int k = 0; k < 3; k++)
                {
                    IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                    if (!c.InBounds(map) || !c.ShouldSpawnMotesAt(map)) continue;
                    FleckCreationData d = FleckMaker.GetDataStatic(c.ToVector3Shifted(), map, FleckDefOf.AirPuff, Rand.Range(0.4f, 0.8f));
                    d.velocityAngle = PitLife.Current(map) + Rand.Range(-10f, 10f);
                    d.velocitySpeed = Rand.Range(0.8f, 1.6f);
                    map.flecks.CreateFleck(d);
                }
            }
            // round 21: hot ground. Ember cracks glow and spit sparks; sulphur flats breathe yellow fumes
            for (int k = 0; k < 8; k++)
            {
                IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                if (!c.InBounds(map) || !c.ShouldSpawnMotesAt(map)) continue;
                TerrainDef t = c.GetTerrain(map);
                if (t == null) continue;
                Vector3 v = c.ToVector3Shifted();
                switch (t.defName)
                {
                    case "OS_PitEmberCrack":
                        FleckMaker.ThrowFireGlow(v, map, Rand.Range(0.5f, 0.9f));
                        if (Rand.Chance(0.3f)) FleckMaker.ThrowMicroSparks(v, map);
                        break;
                    case "OS_PitSulphur":
                        if (Rand.Chance(0.4f)) FleckMaker.ThrowDustPuffThick(v, map, Rand.Range(1f, 1.8f), new Color(0.85f, 0.8f, 0.25f, 0.45f));
                        break;
                    // round 22: more floors. Star floor, coins, grotto ice and black glass catch the light; aurora silt
                    // glows; tar burps slow black bubbles; brine shimmers; the warm red floor flushes; kelp beds bubble
                    case "OS_PitStarFloor": case "OS_PitCoinFloor": case "OS_PitIceFloor": case "OS_PitBlackGlass":
                        if (Rand.Chance(0.25f)) FleckMaker.ThrowLightningGlow(v, map, Rand.Range(0.25f, 0.45f));
                        break;
                    case "OS_PitAuroraSilt":
                        if (Rand.Chance(0.3f)) FleckMaker.ThrowLightningGlow(v, map, Rand.Range(0.5f, 0.8f));
                        break;
                    case "OS_PitTar":
                        if (Rand.Chance(0.3f)) FleckMaker.ThrowDustPuffThick(v, map, Rand.Range(0.5f, 0.9f), new Color(0.05f, 0.04f, 0.03f, 0.8f));
                        break;
                    case "OS_PitBrine":
                        if (Rand.Chance(0.3f)) FleckMaker.ThrowAirPuffUp(v, map);
                        break;
                    case "OS_PitFlesh":
                        if (Rand.Chance(0.15f)) FleckMaker.ThrowFireGlow(v, map, Rand.Range(0.4f, 0.7f));
                        break;
                    case "OS_PitKelpBed":
                        if (Rand.Chance(0.2f)) FleckMaker.ThrowAirPuffUp(v, map);
                        break;
                }
            }
            // round 17: marine snow. From layer 3 down, pale flecks sink slowly through the water, more the deeper it is
            if (depth >= 3)
                for (int k = 0; k < Mathf.Min(depth - 1, 6); k++)
                {
                    IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                    if (!c.InBounds(map) || !c.ShouldSpawnMotesAt(map)) continue;
                    FleckCreationData d = FleckMaker.GetDataStatic(c.ToVector3Shifted(), map, FleckDefOf.AirPuff, Rand.Range(0.15f, 0.3f));
                    d.velocityAngle = 180f + Rand.Range(-15f, 15f);
                    d.velocitySpeed = Rand.Range(0.25f, 0.5f);
                    map.flecks.CreateFleck(d);
                }
            // off the floor: more the deeper it is
            int n = Mathf.Clamp(1 + depth / 3, 1, 5);
            for (int k = 0; k < n; k++)
            {
                if (!Rand.Chance(0.5f)) continue;
                IntVec3 c = new IntVec3(Rand.Range(view.minX, view.maxX + 1), 0, Rand.Range(view.minZ, view.maxZ + 1));
                if (c.InBounds(map) && c.GetEdifice(map) == null) Bubbles(c.ToVector3Shifted(), 1 + Rand.Range(0, 2));
            }
        }

        void Bubbles(Vector3 at, int count)
        {
            for (int b = 0; b < count; b++)
            {
                Vector3 p = at + new Vector3(Rand.Range(-0.25f, 0.25f), 0f, b * 0.25f);
                if (!p.ShouldSpawnMotesAt(map)) continue;
                if (place == "Underside")      // round 44: on the underside of the sea the bubbles fall
                {
                    FleckCreationData d = FleckMaker.GetDataStatic(p, map, FleckDefOf.AirPuff, Rand.Range(0.4f, 0.7f));
                    d.velocityAngle = 180f; d.velocitySpeed = Rand.Range(0.6f, 1.1f);
                    map.flecks.CreateFleck(d);
                }
                else FleckMaker.ThrowAirPuffUp(p, map);
            }
        }
    }
}
