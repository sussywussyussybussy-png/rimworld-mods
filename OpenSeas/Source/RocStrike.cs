// What the storm gull does to the ground, and what the ground does back.
//
// The dive (RocStrike.Impact): from the highest level she comes straight down on a point. Everything directly under
// her is crushed. On land a shockwave runs out from where she struck; in water she throws up a great splash and a ring
// of swells. If one of the great things of this sea is under her, it is hurt badly - and each has an answer:
//   the Devil Whale  the first dive only earns a warning. After that, one dive in four, it throws every rider off her
//                    back and she flees the map until the whale is gone.
//   the Feeder       one dive in two, it takes her under: riders in the water, the gull and her howdah lost.
//   the Beachcomber  one dive in ten, he catches her out of the air and throws her, and she is badly hurt.
// When the sea god rises she leaves at once, and comes back when it is over (RocTravel.cs).
//
// The grab and the drop (RocStrike.Arrive): from the first level she swoops and takes whatever is loose in three
// cells by three - items, chunks of rock, creatures no bigger than a horse - and carries it under her. Dropped, a
// chunk lands as a shockwave, anything explosive goes off, a creature is broken by the fall, and the rest just lands.
// All of it is worse from the second level.
//
// The same swoop serves her when she is nobody's mount (RocPet.cs): to strike a raider, to pick a thing up, to set
// it down.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class RocStrike
    {
        public const int MaxHeld = 12;
        // While true, harm done to a flying gull is this file's own and is let through (RocRiders.cs).
        public static bool own;

        // ------------------------------------------------------------------ small things
        public static bool GodIsHere(Map map)
        {
            try
            {
                if (map == null) return false;
                GodSea s = GodSea.For(Decks.Root(map) ?? map);
                return s != null && s.active;
            }
            catch { return false; }
        }

        public static bool IsBossPart(Thing t) { return LeviathanSea.IsPart(t) || Feeder.IsPart(t); }

        static bool IsChunk(Thing t)
        {
            if (t == null || t.def == null) return false;
            if (t.def.thingCategories != null)
                for (int i = 0; i < t.def.thingCategories.Count; i++)
                {
                    ThingCategoryDef c = t.def.thingCategories[i];
                    if (c != null && c.defName != null && c.defName.IndexOf("Chunk", StringComparison.Ordinal) >= 0) return true;
                }
            return t.def.defName.StartsWith("Chunk", StringComparison.Ordinal);
        }

        static bool Near(HashSet<IntVec3> foot, IntVec3 c, float radius)
        {
            if (foot == null || foot.Count == 0) return false;
            int n = GenRadial.NumCellsInRadius(radius);
            for (int i = 0; i < n; i++) if (foot.Contains(c + GenRadial.RadialPattern[i])) return true;
            return false;
        }

        static Vector3 V3(Vector2 p) { return new Vector3(p.x, 0f, p.y); }

        static IntVec3 CellNear(Map map, IntVec3 c, bool walkable)
        {
            if (!c.InBounds(map)) c = new IntVec3(Mathf.Clamp(c.x, 1, map.Size.x - 2), 0, Mathf.Clamp(c.z, 1, map.Size.z - 2));
            int n = GenRadial.NumCellsInRadius(9f);
            for (int i = 0; i < n; i++)
            {
                IntVec3 x = c + GenRadial.RadialPattern[i];
                if (!x.InBounds(map)) continue;
                if (walkable ? x.Walkable(map) : x.Standable(map)) return x;
            }
            return c;
        }

        // ------------------------------------------------------------------ the dive
        public static void Impact(RocWorld w, Gull g, int now)
        {
            Pawn ship = g.ship;
            Map map = ship.Map;
            Vector2 at = g.pos + g.parity;
            IntVec3 cell = RocFlight.Cell(at);
            bool water = Powers.IsWater(cell, map);

            Crush(map, at, 4.3f, 85f, 3, 520f, ship);
            if (water)
            {
                try { WaterBreak.Splash(map, V3(at), 10f, 1.6f); } catch { }
                try
                {
                    Events ev = Events.For(map);
                    if (ev != null)
                    {
                        float off = Rand.Range(0f, Mathf.PI * 2f);
                        for (int k = 0; k < 16; k++) SwellSystem.SpawnFrom(ev, at, off + k * Mathf.PI * 2f / 16f, 3, 20f);
                    }
                }
                catch { }
                RocFx.Splash(map, at, 9f);
                RocFx.Wave(map, at, 7.5f, 0.42f, 16f, 110, ship, true);
                RocFx.Sound("OS_Leviathan_Splash", map, cell);
            }
            else
            {
                RocFx.Wave(map, at, 11.5f, 0.38f, 30f, 200, ship, false);
                Buildings(map, at, 11.5f, 70f, 4.3f, ship);
                RocFx.Dust(map, at, 9f);
                RocFx.Sound("OS_Crab_Slam", map, cell);
            }
            RocFx.Sound("OS_Leviathan_Slam", map, cell);
            RocFx.Sound("OS_Gull_Cry", map, cell);
            Powers.Shake(map, 10f);
            try { Bosses(w, g, map, at, now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the storm gull's dive onto something great: " + e, 81223305); }
        }

        // Everything directly under her: pawns take `hits` blows, buildings and plants one.
        public static void Crush(Map map, Vector2 at, float radius, float perHit, int hits, float toBuildings, Thing by)
        {
            IntVec3 c = RocFlight.Cell(at);
            int n = GenRadial.NumCellsInRadius(radius);
            var seen = new HashSet<int>();
            var things = new List<Thing>();
            for (int i = 0; i < n; i++)
            {
                IntVec3 x = c + GenRadial.RadialPattern[i];
                if (!x.InBounds(map)) continue;
                List<Thing> here = x.GetThingList(map);
                for (int k = 0; k < here.Count; k++) if (seen.Add(here[k].thingIDNumber)) things.Add(here[k]);
            }
            for (int i = 0; i < things.Count; i++)
            {
                Thing t = things[i];
                if (t == null || t == by || !t.Spawned || t.Destroyed) continue;
                float d = (new Vector2(t.Position.x + 0.5f, t.Position.z + 0.5f) - at).magnitude;
                float f = Mathf.Lerp(1f, 0.55f, Mathf.Clamp01(d / radius));
                try
                {
                    Pawn p = t as Pawn;
                    if (p != null)
                    {
                        if (IsBossPart(p) || GullVeh.IsGull(p)) continue;
                        for (int h = 0; h < hits && !p.Dead && !p.Destroyed; h++)
                            p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, perHit * f * Rand.Range(0.8f, 1.2f), 0.9f, -1f, by));
                        if (!p.Dead && !p.Destroyed && by is Pawn) CrabPincer.Stun(p, 300, (Pawn)by);
                        continue;
                    }
                    if (t.def.category == ThingCategory.Building) { if (t.def.useHitPoints) t.TakeDamage(new DamageInfo(DamageDefOf.Blunt, toBuildings * f, 1f, -1f, by)); continue; }
                    if (t.def.category == ThingCategory.Plant) { t.Destroy(DestroyMode.Vanish); continue; }
                }
                catch { }
            }
        }

        // A shockwave's toll on what is built: once, at the moment of the blow, falling away with distance.
        static void Buildings(Map map, Vector2 at, float radius, float amount, float inner, Thing by)
        {
            IntVec3 c = RocFlight.Cell(at);
            int n = GenRadial.NumCellsInRadius(radius);
            var hit = new List<Thing>();
            for (int i = 0; i < n; i++)
            {
                IntVec3 x = c + GenRadial.RadialPattern[i];
                if (!x.InBounds(map)) continue;
                Building b = x.GetEdifice(map);
                if (b != null && b.def.useHitPoints && !hit.Contains(b)) hit.Add(b);
            }
            for (int i = 0; i < hit.Count; i++)
            {
                Thing b = hit[i];
                float d = (new Vector2(b.Position.x + 0.5f, b.Position.z + 0.5f) - at).magnitude;
                if (d <= inner) continue;                                       // already crushed
                float f = 1f - Mathf.Clamp01((d - inner) / Mathf.Max(0.1f, radius - inner));
                try { if (!b.Destroyed) b.TakeDamage(new DamageInfo(DamageDefOf.Blunt, amount * f * f, 0.5f, -1f, by)); } catch { }
            }
        }

        // ------------------------------------------------------------------ the great things
        static void Bosses(RocWorld w, Gull g, Map map, Vector2 at, int now)
        {
            IntVec3 c = RocFlight.Cell(at);
            Pawn ship = g.ship;

            LeviathanSea whale = LeviathanSea.For(map);
            if (whale != null && whale.active && whale.headPawn != null && Near(whale.foot, c, 4.5f))
            {
                for (int i = 0; i < 3 && whale.active && whale.headPawn != null && whale.headPawn.Spawned; i++)
                    whale.headPawn.TakeDamage(new DamageInfo(DamageDefOf.Blunt, 300f, 2f, -1f, ship));
                if (!w.whaleWarned)
                {
                    w.whaleWarned = true;
                    Find.LetterStack.ReceiveLetter("It felt that",
                        ship.LabelShortCap + " struck the Devil Whale with her whole weight, and it felt it. It also saw where the blow came from.\n\nShe got away with it once. If she dives on it again, there is one chance in four that it throws everyone off her back into the sea and drives her from the sky. She would not come back until the whale is gone.",
                        LetterDefOf.NeutralEvent, new LookTargets(ship));
                }
                else if (Rand.Chance(0.25f)) WhaleAnswers(w, g, map, at);
                return;
            }

            FeederSea feeder = FeederSea.For(map);
            if (feeder != null && feeder.active && feeder.HasParts && Near(feeder.foot, c, 4.5f))
            {
                feeder.TakeHit(new DamageInfo(DamageDefOf.Blunt, Mathf.Max(600f, feeder.maxHp * 0.08f), 2f, -1f, ship), feeder.headPawn);
                if (feeder.active && Rand.Chance(0.5f) && g.ship.Spawned)
                {
                    Vector3 m = feeder.Mouth();
                    g.mode = Gull.Drown; g.modeTick = 0; g.level = 0; g.alt = 0f; g.speed = 0f;
                    g.from = g.pos; g.to = RocFlight.Clamp(map, new Vector2(m.x, m.z), 3f);
                    Find.LetterStack.ReceiveLetter("The Feeder has her",
                        "The Feeder did not flinch. It closed on " + ship.LabelShort + " where she struck and it is taking her under, howdah and all.",
                        LetterDefOf.ThreatBig, new LookTargets(ship));
                }
                return;
            }

            CrabSea crab = CrabSea.For(map);
            if (crab != null && crab.active && crab.Touchable && Near(crab.foot, c, 4.5f))
            {
                crab.TakeHit(new DamageInfo(DamageDefOf.Blunt, 700f, 2f, -1f, ship), crab.headPawn);
                if (crab.active && Rand.Chance(0.1f))
                {
                    g.mode = Gull.Thrown; g.modeTick = 0; g.level = 1;
                    g.from = g.pos;
                    g.to = RocFlight.Clamp(map, g.pos + RocFlight.Dir(crab.facing) * 16f, 3f);
                    RocFx.Sound("OS_Crab_Snap", map, c);
                    Powers.Shake(map, 6f);
                    Messages.Message("The Beachcomber snatched " + ship.LabelShort + " out of the air and threw her.", new LookTargets(ship), MessageTypeDefOf.NegativeEvent, false);
                }
            }
        }

        static void WhaleAnswers(RocWorld w, Gull g, Map map, Vector2 at)
        {
            Pawn ship = g.ship;
            int n = ThrowRiders(g, map, at, 5f, 11f, 10f, 300);
            Find.LetterStack.ReceiveLetter("Thrown from the sky",
                "The Devil Whale was ready for her. It heaved under the blow and threw " + (n > 0 ? "everyone on " + ship.LabelShort + "'s back into the sea" : ship.LabelShort + " off") + ", and she has fled the map.\n\nShe will come back when the whale is gone.",
                LetterDefOf.ThreatBig, new LookTargets(RocFlight.Cell(at), map));
            RocTravel.FlyAway(w, g, RocTravel.UntilWhale);
        }

        // Everyone on her back, off it: thrown out around a point, hurt and stunned. Returns how many.
        public static int ThrowRiders(Gull g, Map map, Vector2 at, float near, float far, float hurt, int stun)
        {
            int n = 0;
            List<Pawn> crew = GullVeh.Riders(g.ship);
            for (int i = 0; i < crew.Count; i++)
            {
                Pawn p = crew[i];
                if (p == null || !p.Spawned || p.Destroyed) continue;
                try
                {
                    Vector2 d = RocFlight.Dir(Rand.Range(0f, 360f)) * Rand.Range(near, far);
                    IntVec3 c = CellNear(map, RocFlight.Cell(at + d), true);
                    PutOff(p, map, c);
                    n++;
                    if (hurt > 0f && !p.Dead) p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, hurt * Rand.Range(0.7f, 1.3f), 0f, -1f, null));
                    if (stun > 0 && !p.Dead && p.Spawned) CrabPincer.Stun(p, stun, null);
                    CrabPincer.Puff(map, c.ToVector3Shifted(), 1.6f);
                }
                catch { }
            }
            if (g.aboard != null) g.aboard.Clear();
            return n;
        }

        // Sets everyone on her back down beside her, unhurt.
        public static void PutRidersDown(Gull g)
        {
            Map map = g.ship.Map;
            if (map == null) return;
            ThrowRiders(g, map, g.pos + g.parity, 2.5f, 4.5f, 0f, 0);
        }

        public static void PutOff(Pawn p, Map map, IntVec3 c)
        {
            bool drafted = p.Drafted, selected = Find.Selector.IsSelected(p);
            p.DeSpawn(DestroyMode.Vanish);
            GenSpawn.Spawn(p, c, map);
            if (drafted && p.drafter != null) p.drafter.Drafted = true;
            if (selected) Find.Selector.Select(p, false, false);
        }

        // ------------------------------------------------------------------ taken under by the Feeder
        // True once she is gone.
        public static bool DrownStep(RocWorld w, Gull g, int now)
        {
            Pawn ship = g.ship;
            Map map = ship.Map;
            const int Drag = 110, End = 200;
            float t = Mathf.Clamp01(g.modeTick / (float)Drag);
            g.pos = Vector2.Lerp(g.from, g.to, t * t * (3f - 2f * t));
            g.heading = Mathf.Repeat(g.heading + 9f * Mathf.Sin(g.modeTick * 0.5f), 360f);
            g.speed = 0f; g.alt = 0f;
            if (g.modeTick % 7 == 0)
            {
                Vector2 s = g.pos + RocFlight.Dir(Rand.Range(0f, 360f)) * Rand.Range(0f, 4f);
                RocFx.Splash(map, s, Rand.Range(2.5f, 5f));
                try { WaterBreak.Splash(map, V3(s), 4f, 0.8f); } catch { }
            }
            if (g.modeTick == 40)
            {
                ThrowRiders(g, map, g.pos, 4f, 9f, 14f, 240);
                RocFx.Sound("OS_Gull_Cry", map, ship.Position);
            }
            if (g.modeTick < End) return false;

            // gone: whoever is somehow still aboard goes into the water, what was loose on her back floats up
            try
            {
                ThrowRiders(g, map, g.pos, 3f, 7f, 14f, 240);
                Map deck = Decks.DeckOf(ship);
                if (deck != null)
                {
                    List<Thing> all = new List<Thing>(deck.listerThings.AllThings);
                    for (int i = 0; i < all.Count; i++)
                    {
                        Thing item = all[i];
                        if (item == null || !item.Spawned || item.def.category != ThingCategory.Item) continue;
                        item.DeSpawn(DestroyMode.Vanish);
                        if (!GenPlace.TryPlaceThing(item, CellNear(map, RocFlight.Cell(g.pos), true), map, ThingPlaceMode.Near)) item.Destroy(DestroyMode.Vanish);
                    }
                }
                Spill(g, map, RocFlight.Cell(g.pos));
            }
            catch (Exception e) { Log.Warning("[Open Seas] emptying a drowned storm gull: " + e.Message); }
            RocFx.Splash(map, g.pos, 11f);
            try { WaterBreak.Splash(map, V3(g.pos), 9f, 1.5f); } catch { }
            string name = ship.LabelShortCap;
            IntVec3 where = ship.Position;
            try { ship.Destroy(DestroyMode.Vanish); }
            catch (Exception e) { Log.Error("[Open Seas] a drowned storm gull could not be removed: " + e); }
            Find.LetterStack.ReceiveLetter("Drowned", name + " is gone. The Feeder held her under until she stopped, and let the wreck of the howdah go.", LetterDefOf.NegativeEvent, new LookTargets(where, map));
            return true;
        }

        // ------------------------------------------------------------------ thrown by the crab
        public static void ThrownDown(Gull g)
        {
            Pawn ship = g.ship;
            Map map = ship.Map;
            RocFx.Dust(map, g.pos, 7f);
            RocFx.Wave(map, g.pos, 5f, 0.4f, 12f, 90, null, Powers.IsWater(ship.Position, map));
            Powers.Shake(map, 7f);
            RocFx.Sound("OS_Crab_Slam", map, ship.Position);
            own = true;
            try
            {
                for (int i = 0; i < 4 && !ship.Destroyed; i++)
                    ship.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(130f, 190f), 2f, -1f, null));
            }
            catch (Exception e) { Log.Warning("[Open Seas] hurting a thrown storm gull: " + e.Message); }
            finally { own = false; }
            List<Pawn> crew = GullVeh.Riders(ship);
            for (int i = 0; i < crew.Count; i++)
            {
                try
                {
                    Pawn p = crew[i];
                    if (p == null || !p.Spawned || p.Dead) continue;
                    p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(6f, 12f), 0f, -1f, null));
                    if (!p.Dead && p.Spawned) CrabPincer.Stun(p, 240, null);
                }
                catch { }
            }
        }

        // ------------------------------------------------------------------ the end of a swoop
        public static void Arrive(RocWorld w, Gull g, int now)
        {
            Map map = g.ship.Map;
            IntVec3 cell = RocFlight.Cell(g.to);
            switch (g.purpose)
            {
                case Gull.ForGrab:
                    {
                        int n = Grab(g, map, cell, null);
                        g.orbit = g.to;
                        if (n == 0) Messages.Message(g.ship.LabelShortCap + " found nothing there she could lift.", new LookTargets(cell, map), MessageTypeDefOf.NeutralEvent, false);
                        break;
                    }
                case Gull.ForDrop:
                    Release(g, map, g.to);
                    break;
                case Gull.ForDive:
                    g.mode = Gull.Dive; g.modeTick = 0;
                    RocFx.Sound("OS_Gull_Cry", map, cell);
                    break;
                case Gull.ForStrike:
                    Strike(g, map, g.to, now);
                    g.orbit = g.to;
                    break;
                case Gull.ForPick:
                    {
                        Thing t = g.petThing;
                        if (t != null && t.Spawned && t.Map == map && (t.Position - cell).LengthHorizontalSquared <= 8) Grab(g, map, t.Position, t);
                        break;
                    }
                case Gull.ForPlace:
                    {
                        for (int i = g.held.Count - 1; i >= 0; i--)
                        {
                            Thing t = g.held[i];
                            g.held.RemoveAt(i);
                            if (t == null || t.Destroyed) continue;
                            Land(map, t, cell, 0f, null, true);
                        }
                        RocFx.Dust(map, g.to, 2f);
                        break;
                    }
            }
        }

        // Takes what is loose in three cells by three (or just `only`). Returns how many things.
        static int Grab(Gull g, Map map, IntVec3 cell, Thing only)
        {
            int taken = 0;
            var found = new List<Thing>();
            if (only != null) found.Add(only);
            else
                for (int dx = -1; dx <= 1; dx++)
                    for (int dz = -1; dz <= 1; dz++)
                    {
                        IntVec3 c = new IntVec3(cell.x + dx, 0, cell.z + dz);
                        if (!c.InBounds(map)) continue;
                        List<Thing> here = c.GetThingList(map);
                        for (int i = 0; i < here.Count; i++) if (!found.Contains(here[i])) found.Add(here[i]);
                    }
            for (int i = 0; i < found.Count && g.held.Count < MaxHeld; i++)
            {
                Thing t = found[i];
                if (t == null || !t.Spawned || t.Destroyed || t == g.ship) continue;
                try
                {
                    Pawn p = t as Pawn;
                    if (p != null)
                    {
                        if (Mover.IsVehicle(p) || IsBossPart(p) || p.RaceProps == null || p.RaceProps.baseBodySize > 3.2f) continue;
                        if (p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike) continue;           // she will not carry her own people in her feet
                        p.DeSpawn(DestroyMode.Vanish);
                        g.held.Add(p); taken++;
                        continue;
                    }
                    if (t.def.category != ThingCategory.Item) continue;
                    t.DeSpawn(DestroyMode.Vanish);
                    g.held.Add(t); taken++;
                }
                catch (Exception e) { Log.Warning("[Open Seas] the storm gull could not lift " + t + ": " + e.Message); }
            }
            if (taken > 0)
            {
                RocFx.Dust(map, RocFlight.Mid(cell), 3.5f);
                RocFx.Sound("OS_Gull_Wings", map, cell);
            }
            return taken;
        }

        // Lets go of everything, over a point.
        static void Release(Gull g, Map map, Vector2 over)
        {
            if (g.held.Count == 0) return;
            float height = Mathf.Max(0.6f, g.alt);
            Vector2 feet = g.pos + g.parity;
            for (int i = 0; i < g.held.Count; i++)
            {
                Thing t = g.held[i];
                if (t == null || t.Destroyed) continue;
                Vector2 to = over + (g.held.Count > 1 ? RocFlight.Dir(Rand.Range(0f, 360f)) * Rand.Range(0f, 1.5f) : Vector2.zero);
                RocFx.Drop(map, t, feet, RocFlight.Clamp(map, to, 1.5f), height, g.ship);
            }
            g.held.Clear();
            RocFx.Sound("OS_Gull_Cry", map, RocFlight.Cell(over));
        }

        // What she holds, put down where she is (she is dead, or going away).
        public static void Spill(Gull g, Map map, IntVec3 cell)
        {
            if (g == null || g.held == null || g.held.Count == 0) return;
            if (map == null) { g.held.Clear(); return; }
            for (int i = g.held.Count - 1; i >= 0; i--)
            {
                Thing t = g.held[i];
                g.held.RemoveAt(i);
                if (t == null || t.Destroyed) continue;
                try { Land(map, t, cell, 0f, null, true); } catch { }
            }
        }

        // ------------------------------------------------------------------ what a dropped thing does when it lands
        static MethodInfo detonateM;
        static bool detonateTried;

        // Water a rock goes to the bottom of: the sea, and any water too deep to wade.
        static bool Sinks(IntVec3 c, Map map)
        {
            try
            {
                if (Sea.IsSeaWater(c, map)) return true;
                TerrainDef td = map.terrainGrid.TerrainAt(c);
                return td != null && td.IsWater && (td.passability == Traversability.Impassable || td.defName.IndexOf("Deep", StringComparison.OrdinalIgnoreCase) >= 0);
            }
            catch { return false; }
        }

        // height: 0 set down, about 1 from the first level, about 2 from the second.
        public static void Land(Map map, Thing t, IntVec3 cell, float height, Thing by, bool gently)
        {
            if (map == null || t == null || t.Destroyed) return;
            bool high = height > 1.5f;
            Vector2 at = RocFlight.Mid(cell);
            Pawn p = t as Pawn;
            if (p != null)
            {
                IntVec3 c = CellNear(map, cell, true);
                GenSpawn.Spawn(p, c, map);
                if (gently) return;
                if (CareyGear.Glides(p)) { CrabPincer.Puff(map, c.ToVector3Shifted(), 1.2f); return; }      // Mother Carey's mantle: a glide, not a fall
                bool water = Powers.IsWater(c, map);
                int hits = high ? 6 : 3;
                if (water) hits = (hits + 1) / 2;
                for (int i = 0; i < hits && !p.Dead && !p.Destroyed; i++)
                    p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(10f, 16f), 0.3f, -1f, by));
                if (!p.Dead && !p.Destroyed && p.Spawned) CrabPincer.Stun(p, high ? 420 : 240, by as Pawn);
                CrabPincer.Puff(map, c.ToVector3Shifted(), high ? 2.4f : 1.6f);
                return;
            }

            if (!gently && t.TryGetComp<CompExplosive>() != null)
            {
                IntVec3 c = CellNear(map, cell, false);
                GenSpawn.Spawn(t, c, map);
                CompExplosive ex = t.TryGetComp<CompExplosive>();
                try
                {
                    if (!detonateTried) { detonateTried = true; detonateM = AccessTools.Method(typeof(CompExplosive), "Detonate"); }
                    if (detonateM != null)
                    {
                        ParameterInfo[] ps = detonateM.GetParameters();
                        object[] args = new object[ps.Length];
                        for (int i = 0; i < ps.Length; i++) args[i] = ps[i].ParameterType == typeof(Map) ? (object)map : (ps[i].ParameterType == typeof(bool) ? (object)false : null);
                        detonateM.Invoke(ex, args);
                    }
                    else ex.StartWick(by);
                }
                catch { try { ex.StartWick(by); } catch { } }
                return;
            }

            if (!gently && IsChunk(t))
            {
                Crush(map, at, 1.7f, high ? 55f : 32f, 2, high ? 260f : 140f, by);
                if (Powers.IsWater(cell, map))
                {
                    // into water: a splash, no shockwave over the surface (and no swells: she may drop a dozen rocks at
                    // once). What is in the water near it is still knocked about - the wave is felt, not drawn.
                    try { WaterBreak.Splash(map, V3(at), high ? 4.2f : 2.8f, high ? 1.1f : 0.8f); } catch { }
                    RocFx.Splash(map, at, high ? 5f : 3.2f);
                    RocFx.Wave(map, at, high ? 5f : 3.2f, 0.34f, high ? 16f : 9f, high ? 110 : 70, by, true);
                    Powers.Shake(map, high ? 2.2f : 1.2f);
                    RocFx.Sound("OS_Leviathan_Splash", map, cell);
                    // and it is gone: a rock does not lie on the sea. (In a creek or a marsh it stands in the shallows.)
                    if (Sinks(cell, map)) { t.Destroy(DestroyMode.Vanish); return; }
                }
                else
                {
                    RocFx.Wave(map, at, high ? 6.2f : 3.9f, 0.34f, high ? 22f : 12f, high ? 150 : 90, by, false);
                    Buildings(map, at, high ? 6.2f : 3.9f, high ? 45f : 25f, 1.7f, by);
                    RocFx.Dust(map, at, high ? 5f : 3.2f);
                    Powers.Shake(map, high ? 4f : 2.2f);
                    RocFx.Sound("OS_Crab_Slam", map, cell);
                }
                if (t.def.useHitPoints)
                {
                    int left = t.HitPoints - (high ? 200 : 120);
                    if (left <= 0) { t.Destroy(DestroyMode.Vanish); return; }
                    t.HitPoints = left;
                }
            }
            else if (!gently) CrabPincer.Puff(map, new Vector3(at.x, 0f, at.y), 1.2f);

            if (!GenPlace.TryPlaceThing(t, CellNear(map, cell, false), map, ThingPlaceMode.Near)) t.Destroy(DestroyMode.Vanish);
        }

        // ------------------------------------------------------------------ her own strike (RocPet.cs)
        static void Strike(Gull g, Map map, Vector2 at, int now)
        {
            Pawn ship = g.ship;
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            var hit = new List<Pawn>();
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (p == null || p == ship || p.Dead || Mover.IsVehicle(p) || IsBossPart(p)) continue;
                if (!p.HostileTo(Faction.OfPlayer)) continue;
                if ((new Vector2(p.Position.x + 0.5f, p.Position.z + 0.5f) - at).sqrMagnitude > 2.6f * 2.6f) continue;
                hit.Add(p);
            }
            for (int i = 0; i < hit.Count; i++)
            {
                Pawn p = hit[i];
                try
                {
                    for (int h = 0; h < 2 && !p.Dead && !p.Destroyed; h++)
                        p.TakeDamage(new DamageInfo(DamageDefOf.Cut, Rand.Range(16f, 24f), 0.5f, -1f, ship));
                    if (!p.Dead && p.Spawned)
                    {
                        CrabPincer.Stun(p, 100, ship);
                        Vector2 d = new Vector2(p.Position.x + 0.5f, p.Position.z + 0.5f) - at;
                        if (d.sqrMagnitude < 0.01f) d = RocFlight.Dir(g.heading);
                        Mover.TryShove(p, Mover.StepFor(d), 2, false);
                    }
                }
                catch { }
            }
            RocFx.Dust(map, at, 3f);
            RocFx.Sound("OS_Gull_Cry", map, RocFlight.Cell(at));
            g.strikeReady = now + 360;
        }
    }
}
