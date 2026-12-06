// Swells as things of their own: separate wave fronts that sweep across the map.
// Each arrives already grown out at sea, travelling its own way around the sea's prevailing direction (which
// wanders over the days and swings with the weather). Five strengths: gentle, moderate, heavy, huge and monstrous.
// A fair-weather sea is mostly gentle with the odd heavy one; storms shift the mix hard toward the top, and a
// hurricane throws monstrous walls of water. LENGTH (front-to-back depth of the moving water) is strength.
// When the crest reaches something on the water:
//  - gentle/moderate: a nudge, a cell or two;
//  - heavy and up: it is CAUGHT - hit, then carried along on the crest for many cells, tumbling and stunned,
//    swallowing water (drowning builds fast, tiring them out); boats are battered and swept along, and smash
//    into whatever stops them.
// Land breaks it: wherever its crest runs onto land, that stretch of it is gone from there on - not drawn, hitting
// nothing, letting go of whatever it carried - while the rest rolls on. What lies behind an island is sheltered.
// (Not tsunamis: they cross land, Tsunami.cs.)
// What you see is exactly this: each swell drawn where it is, as wide and long as it is.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Swell : IExposable
    {
        public Vector2 dir;            // travel direction (unit)
        public float lateral;          // centre offset across the travel direction, from the map centre (cells)
        public float pos;              // crest position along dir, from the map centre (cells)
        public float speed;            // cells per tick
        public float widthStart, widthEnd, lengthStart, lengthEnd;
        public float startPos, endPos;
        public int id;
        public int tier;               // 0 gentle .. 4 monstrous
        public bool mega;              // the favored's towering wave
        public bool power;             // called by the favored (never touches them)
        public float force = -1f;      // when set: the force it strikes with, whatever its size (call the swell's rings)
        public bool tsunami;           // a tsunami (Tsunami.cs): drawn and run on its own
        public float height = 1f;      // tsunami strength
        public HashSet<int> hit = new HashSet<int>();

        // The lengths of its crest that have run into land: from there on that part of it is gone (not drawn, hits
        // nothing, carries nothing) while the rest rolls on - land shelters what lies behind it. In strips a cell wide
        // across the swell (p, from its middle). Not for tsunamis: they cross land.
        bool[] broken;
        int binOff;
        public bool anyBroken;
        public int landStep = int.MinValue;          // where along it last looked for land (not saved)

        void Bins()
        {
            if (broken != null) return;
            binOff = Mathf.CeilToInt(Mathf.Max(widthStart, widthEnd) * 0.5f) + 2;
            broken = new bool[binOff * 2 + 1];
        }

        bool BrokenBin(int i) { return broken != null && i >= 0 && i < broken.Length && broken[i]; }
        public bool Broken(float p) { return anyBroken && BrokenBin(Mathf.FloorToInt(p) + binOff); }
        public void Break(float p)
        {
            Bins();
            int i = Mathf.FloorToInt(p) + binOff;
            if (i < 0 || i >= broken.Length) return;
            broken[i] = true; anyBroken = true;
        }

        public void ExposeData()
        {
            Scribe_Values.Look(ref dir, "dir");
            Scribe_Values.Look(ref lateral, "lateral");
            Scribe_Values.Look(ref pos, "pos");
            Scribe_Values.Look(ref speed, "speed");
            Scribe_Values.Look(ref widthStart, "widthStart");
            Scribe_Values.Look(ref widthEnd, "widthEnd");
            Scribe_Values.Look(ref lengthStart, "lengthStart");
            Scribe_Values.Look(ref lengthEnd, "lengthEnd");
            Scribe_Values.Look(ref startPos, "startPos");
            Scribe_Values.Look(ref endPos, "endPos");
            Scribe_Values.Look(ref id, "id");
            Scribe_Values.Look(ref tier, "tier");
            Scribe_Values.Look(ref mega, "mega");
            Scribe_Values.Look(ref power, "power");
            Scribe_Values.Look(ref force, "force", -1f);
            Scribe_Values.Look(ref tsunami, "tsunami");
            Scribe_Values.Look(ref height, "height", 1f);
            Scribe_Collections.Look(ref hit, "hitThingIds", LookMode.Value);
            if (hit == null) hit = new HashSet<int>();
            List<int> gone = null;
            if (Scribe.mode == LoadSaveMode.Saving && anyBroken)
            {
                gone = new List<int>();
                for (int i = 0; i < broken.Length; i++) if (broken[i]) gone.Add(i - binOff);
            }
            Scribe_Collections.Look(ref gone, "brokenOnLand", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.LoadingVars && gone != null)
                foreach (int b in gone) Break(b + 0.5f);
        }

        public float Progress { get { return Mathf.Clamp01((pos - startPos) / Mathf.Max(1f, endPos - startPos)); } }
        float Grow { get { float t = Progress; return t * t * (3f - 2f * t); } }
        public float Width { get { return Mathf.Lerp(widthStart, widthEnd, Grow); } }
        public float Length { get { return Mathf.Lerp(lengthStart, lengthEnd, Grow); } }
        public Vector2 Perp { get { return new Vector2(-dir.y, dir.x); } }

        public float Strength(float intensity) { return Length * Mathf.Clamp(0.8f + 0.1f * intensity, 0.8f, 1.4f); }

        public void Local(Vector2 rel, out float d, out float p)
        {
            d = pos - Vector2.Dot(rel, dir);
            p = Vector2.Dot(rel, Perp) - lateral;
        }

        public float Taper(float p)
        {
            float half = Width * 0.5f;
            float ap = Mathf.Abs(p);
            if (ap >= half) return 0f;
            float t = Mathf.InverseLerp(half, half * 0.55f, ap);
            t = t * t * (3f - 2f * t);
            if (anyBroken)
            {
                // gone where it met land; half height beside that, so the break is not a knife edge
                int i = Mathf.FloorToInt(p) + binOff;
                if (BrokenBin(i)) return 0f;
                if (BrokenBin(i - 1) || BrokenBin(i + 1)) t *= 0.5f;
            }
            return t;
        }
    }

    // Something caught by a big swell and riding its crest.
    public class Carried : IExposable
    {
        public Thing thing;
        public int swellId;
        public int cellsLeft, steps;
        public float force;
        public IntVec3 lastCell = IntVec3.Invalid;     // a gliding ship's cell (not saved: picked up again on load)

        public void ExposeData()
        {
            Scribe_References.Look(ref thing, "rider");
            Scribe_Values.Look(ref swellId, "swellId");
            Scribe_Values.Look(ref cellsLeft, "cellsLeft");
            Scribe_Values.Look(ref steps, "steps");
            Scribe_Values.Look(ref force, "force");
        }
    }

    public static class SwellSystem
    {
        static readonly string[] TierNames = { "gentle", "moderate", "heavy", "huge", "monstrous" };
        // length range (cells), width range (fraction of map)
        static readonly float[,] Len = { { 2.5f, 4f }, { 4.5f, 7f }, { 8f, 12f }, { 13f, 19f }, { 20f, 30f } };
        static readonly float[,] Wid = { { 0.10f, 0.20f }, { 0.15f, 0.30f }, { 0.25f, 0.45f }, { 0.35f, 0.60f }, { 0.50f, 0.85f } };

        static HediffDef drowning, exhaustion;

        public static void Tick(Events ev)
        {
            Map map = ev.map;
            float I = SwellField.Intensity(map);
            int tick = Find.TickManager.TicksGame;
            TurnTheSea(ev, I, tick);
            Vector2 center = Bands.SeaCenter(map);
            for (int i = ev.swells.Count - 1; i >= 0; i--)
            {
                Swell s = ev.swells[i];
                s.pos += s.speed;
                if (s.pos - s.Length > s.endPos) { ev.swells.RemoveAt(i); continue; }
                if (!s.tsunami) BreakOnLand(map, s, center);
                if (s.tsunami) Tsunami.Tick(ev, s, center, tick);
                else if (tick % 3 == i % 3) Hits(ev, s, I, center);
            }
            RideCarried(ev, center);
            if (I <= 0.02f) return;
            float rough = Rough(I);
            int cap = Mathf.Clamp(Mathf.RoundToInt(2f + 7f * rough), 2, 10);
            if (ev.swells.Count < cap && tick >= ev.nextSwellTick)
            {
                Spawn(ev, I, center);
                float gap = Rand.Range(1200f, 3000f) / Mathf.Lerp(0.6f, 5f, Mathf.Min(rough, 1.2f));
                ev.nextSwellTick = tick + Mathf.RoundToInt(gap);
            }
        }

        // 0 = fair weather, 1 = hurricane at 100%; above 1 at higher settings.
        public static float Rough(float I) { return Mathf.Clamp((I - 0.5f) / 3f, 0f, 1.6f); }

        static int PickTier(float rough)
        {
            float r1 = Mathf.Clamp01(rough);
            float[] w =
            {
                Mathf.Lerp(70f, 3f, r1),
                Mathf.Lerp(22f, 15f, r1),
                Mathf.Lerp(6f, 30f, r1),
                Mathf.Lerp(1.6f, 30f, r1),
                Mathf.Lerp(0.3f, 22f, r1) + Mathf.Max(0f, rough - 1f) * 40f,
            };
            float sum = 0f;
            foreach (float x in w) sum += x;
            float pick = Rand.Value * sum;
            for (int i = 0; i < w.Length; i++) { pick -= w[i]; if (pick <= 0f) return i; }
            return 0;
        }

        // Two swell trains, not every direction at once: most swells come from the prevailing direction, the rest from
        // a second, clearly different one (more of them in storms, for a crossed sea).
        public static Swell Spawn(Events ev, float I, Vector2 center)
        {
            int tier = PickTier(Rough(I));
            float crossShare = Mathf.Lerp(0.25f, 0.4f, Mathf.Clamp01(Rough(I)));
            bool cross = Rand.Chance(crossShare);
            float baseDir = cross ? ev.secondary : ev.prevailing;
            return SpawnTier(ev, I, center, tier, baseDir + Rand.Range(-0.3f, 0.3f), Rand.Range(-0.35f, 0.35f));
        }

        // The sea turns with the weather: each time the weather changes, the prevailing swell swings toward a new
        // direction over a few hours (further in storms), and the second train settles somewhere well apart from it.
        // Between changes both still wander a little.
        static void TurnTheSea(Events ev, float I, int tick)
        {
            Map map = ev.map;
            WeatherDef w = map.weatherManager.curWeather;
            if (ev.secondary < 0f) { ev.secondary = Mathf.Repeat(ev.prevailing + Rand.Range(1.2f, 2.2f) * (Rand.Bool ? 1f : -1f), Mathf.PI * 2f); ev.secondaryTarget = ev.secondary; }
            if (ev.prevailingTarget < 0f) ev.prevailingTarget = ev.prevailing;
            if (w != null && w.defName != ev.lastWeather)
            {
                ev.lastWeather = w.defName;
                // A fresh heading from anywhere on the compass: top to bottom, left to right, any diagonal.
                ev.prevailingTarget = Mathf.Repeat(Rand.RangeInclusive(0, 7) * Mathf.PI / 4f + Rand.Range(-0.3f, 0.3f), Mathf.PI * 2f);
                ev.secondaryTarget = Mathf.Repeat(ev.prevailingTarget + Rand.Range(1.1f, 2.4f) * (Rand.Bool ? 1f : -1f), Mathf.PI * 2f);
            }
            if (tick % 2500 == 7)
            {
                ev.prevailingTarget = Mathf.Repeat(ev.prevailingTarget + Rand.Range(-0.1f, 0.1f), Mathf.PI * 2f);
                ev.secondaryTarget = Mathf.Repeat(ev.secondaryTarget + Rand.Range(-0.15f, 0.15f), Mathf.PI * 2f);
            }
            // About 90 degrees in three in-game hours.
            ev.prevailing = Mathf.Repeat(Mathf.MoveTowardsAngle(ev.prevailing * Mathf.Rad2Deg, ev.prevailingTarget * Mathf.Rad2Deg, 0.012f) * Mathf.Deg2Rad, Mathf.PI * 2f);
            ev.secondary = Mathf.Repeat(Mathf.MoveTowardsAngle(ev.secondary * Mathf.Rad2Deg, ev.secondaryTarget * Mathf.Rad2Deg, 0.012f) * Mathf.Deg2Rad, Mathf.PI * 2f);
        }

        public static Swell SpawnTier(Events ev, float I, Vector2 center, int tier, float angle, float lateralFrac, bool announce = true)
        {
            Map map = ev.map;
            float size = Bands.SeaSize(map);
            var s = new Swell { dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)), id = ev.nextSwellId++, tier = tier };
            float half = Bands.SeaHalfDiagonal(map);
            float lenScale = Mathf.Clamp(0.75f + 0.12f * I, 0.75f, 1.6f);
            s.lengthEnd = Rand.Range(Len[tier, 0], Len[tier, 1]) * lenScale;
            s.widthEnd = size * Rand.Range(Wid[tier, 0], Wid[tier, 1]);
            float rough = Rough(I);
            bool building = rough > 0.3f && Rand.Chance(0.15f * Mathf.Min(1f, rough));
            s.lengthStart = building ? s.lengthEnd * 0.6f : s.lengthEnd;
            s.widthStart = building ? s.widthEnd * 0.7f : s.widthEnd;
            s.lateral = lateralFrac * size;
            s.startPos = -half - 2f;
            s.endPos = half + 2f;
            s.pos = s.startPos;
            s.speed = (0.04f + 0.0025f * s.lengthEnd) * Rand.Range(0.9f, 1.1f);
            ev.swells.Add(s);
            if (announce && tier >= 4 && Find.CurrentMap == map)
                Messages.Message("A monstrous wave is rolling in.", new LookTargets(Bands.SeaCenterCell(map), map), MessageTypeDefOf.ThreatSmall, false);
            return s;
        }

        // A swell born somewhere on the map (the leviathan's tail slam), heading `angle`.
        public static Swell SpawnFrom(Events ev, Vector2 origin, float angle, int tier, float width)
        {
            Map map = ev.map;
            Vector2 center = Bands.SeaCenter(map);
            Swell s = SpawnTier(ev, Mathf.Max(1f, SwellField.Intensity(map)), center, tier, angle, 0f, false);
            Vector2 rel = origin - center;
            s.pos = Vector2.Dot(rel, s.dir);
            s.startPos = s.pos;
            s.lateral = Vector2.Dot(rel, s.Perp);
            s.widthStart = width * 0.6f;
            s.widthEnd = width;
            return s;
        }

        // Where its crest now lies on land, that strip of it breaks there and goes no further (Swell.Break). Looked at
        // each half cell it moves.
        static void BreakOnLand(Map map, Swell s, Vector2 center)
        {
            int step = Mathf.FloorToInt(s.pos * 2f);
            if (step == s.landStep) return;
            s.landStep = step;
            float half = s.Width * 0.5f;
            Vector2 crest = center + s.dir * s.pos + s.Perp * s.lateral;
            for (int b = Mathf.FloorToInt(-half); b < Mathf.CeilToInt(half); b++)
            {
                float p = b + 0.5f;
                if (s.Broken(p)) continue;
                Vector2 w = crest + s.Perp * p;
                IntVec3 c = new IntVec3(Mathf.FloorToInt(w.x), 0, Mathf.FloorToInt(w.y));
                if (!c.InBounds(map) || !Bands.InSea(map, c)) continue;
                if (!Powers.IsWater(c, map)) s.Break(p);
            }
        }

        static void Hits(Events ev, Swell s, float I, Vector2 center)
        {
            Map map = ev.map;
            float strength = s.force > 0f ? s.force : s.mega ? 45f : s.power ? Mathf.Max(s.Strength(1.5f), 3f) : s.Strength(I);
            List<Thing> things = Mover.Pushable(map);
            for (int i = 0; i < things.Count; i++)
            {
                Thing t = things[i];
                if (!t.Spawned || s.hit.Contains(t.thingIDNumber) || IsCarried(ev, t)) continue;
                Vector2 rel = new Vector2(t.Position.x + 0.5f - center.x, t.Position.z + 0.5f - center.y);
                float d, p;
                s.Local(rel, out d, out p);
                if (d < -0.5f || d > 1.5f) continue;
                float taper = s.Taper(p);
                if (taper <= 0.05f) continue;
                s.hit.Add(t.thingIDNumber);
                if (!Powers.IsWater(t.Position, map)) continue;
                Strike(ev, s, t, strength * taper);
            }
        }

        static bool IsCarried(Events ev, Thing t)
        {
            for (int i = 0; i < ev.carried.Count; i++) if (ev.carried[i].thing == t) return true;
            return false;
        }

        public static void Strike(Events ev, Swell s, Thing t, float f)
        {
            IntVec3 step = Mover.StepFor(s.dir);
            Pawn p = t as Pawn;
            if (p != null && Mover.IsVehicle(p))
            {
                float heft = Heft(p);
                // a monstrous wave (or a huge one taking it from astern) picks the ship up and keeps it: it rides the
                // crest all the way across, until the wave leaves the sea and the ship is left at the edge
                bool astern = Vector2.Dot(ShipPhysics.HeadingOf(p), s.dir) > 0.5f;
                if (!s.tsunami && p.Spawned && (s.tier >= 4 || (s.tier >= 3 && astern)))
                {
                    if (f >= 9f) p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Mathf.Round((f - 7f) * Rand.Range(1.5f, 3f)), 0f, -1f, null));
                    if (!p.Spawned) return;
                    Catch(ev, s, p, f, LongRide);
                    if (p.Map == Find.CurrentMap)
                        Messages.Message(p.LabelShortCap + " is caught by the " + TierNames[Mathf.Clamp(s.tier, 0, 4)] + " wave and carried off with it!", p, MessageTypeDefOf.NeutralEvent, false);
                    return;
                }
                if (f >= 9f)
                    p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Mathf.Round((f - 7f) * Rand.Range(1.5f, 3f)), 0f, -1f, null));
                if (f >= 10f && p.Spawned)
                {
                    Catch(ev, s, p, f, Mathf.Clamp(Mathf.RoundToInt(f * 0.7f / heft), 2, 24));
                    return;
                }
                int cells = Mathf.Clamp(Mathf.RoundToInt(f / (5f * heft)), 0, 3);
                if (cells == 0 && Rand.Chance(f / (5f * heft))) cells = 1;
                if (cells > 0) Mover.TryShove(p, step, cells, f >= 8f);
                return;
            }
            if (p != null)
            {
                float size = Mathf.Max(0.3f, p.BodySize);
                if (f >= 10f && !p.Dead)
                {
                    p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Mathf.Round(Mathf.Min(25f, Rand.Range(0.5f, 1f) * (f - 8f) / Mathf.Sqrt(size))), 0f, -1f, null));
                    if (p.Spawned && !p.Dead)
                    {
                        Catch(ev, s, p, f, Mathf.Clamp(Mathf.RoundToInt(f * 0.9f / Mathf.Sqrt(size)), 3, 30));
                        if (p.Faction == Faction.OfPlayer)
                            Messages.Message(p.LabelShort + " is swept away by a " + TierNames[Mathf.Clamp(s.tier, 0, 4)] + " wave!", p, MessageTypeDefOf.NegativeEvent, false);
                    }
                    return;
                }
                if (f >= 6f && p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(30, null, false, true, false);
                int cells = Mathf.Clamp(Mathf.RoundToInt(f / (4f * Mathf.Sqrt(size))), 0, 2);
                if (cells == 0 && Rand.Chance(0.4f)) cells = 1;
                if (cells > 0) Mover.TryShove(p, step, cells, true);
                return;
            }
            if (f >= 10f) { Catch(ev, s, t, f, Mathf.Clamp(Mathf.RoundToInt(f), 3, 30)); return; }
            Mover.TryShove(t, step, Mathf.Clamp(Mathf.RoundToInt(f / 4f), 1, 3), true);
        }

        static float Heft(Pawn v)
        {
            int area = 4;
            try { area = Math.Max(1, v.OccupiedRect().Area); } catch { }
            return Mathf.Sqrt(area / 4f + 0.25f);
        }

        const int LongRide = 100000;                    // rides until its wave is gone

        public static void Catch(Events ev, Swell s, Thing t, float f, int cells)
        {
            ev.carried.Add(new Carried { thing = t, swellId = s.id, cellsLeft = cells, force = f });
            Pawn p = t as Pawn;
            if (p != null && !Mover.IsVehicle(p) && p.stances != null && p.stances.stunner != null)
                p.stances.stunner.StunFor(60, null, false, true, false);
        }

        // Carried things move with the crest, a cell at a time as it passes them.
        static void RideCarried(Events ev, Vector2 center)
        {
            if (ev.carried.Count == 0) return;
            Map map = ev.map;
            if (drowning == null) drowning = DefDatabase<HediffDef>.GetNamedSilentFail("AC_Drowning");
            if (exhaustion == null) exhaustion = DefDatabase<HediffDef>.GetNamedSilentFail("OS_SwimExhaustion");
            for (int i = ev.carried.Count - 1; i >= 0; i--)
            {
                Carried c = ev.carried[i];
                Swell s = null;
                foreach (Swell x in ev.swells) if (x.id == c.swellId) { s = x; break; }
                Thing t = c.thing;
                if (s == null || t == null || !t.Spawned || t.Map != map || c.cellsLeft <= 0 || (t is Pawn && ((Pawn)t).Dead))
                { ev.carried.RemoveAt(i); continue; }
                Vector2 rel = new Vector2(t.Position.x + 0.5f - center.x, t.Position.z + 0.5f - center.y);
                float d, p;
                s.Local(rel, out d, out p);
                // the part of the wave it was riding broke on land: it is let go where it is
                if (!s.tsunami && s.Broken(p)) { ev.carried.RemoveAt(i); continue; }
                if (t is Pawn && Mover.IsVehicle(t) && ShipPhysics.Afloat((Pawn)t))
                {
                    RideShip(ev, i, c, s, (Pawn)t, d, map, center);
                    continue;
                }
                if (d < 0.6f) continue;                         // crest hasn't moved past it yet
                IntVec3 step = Mover.StepFor(s.dir);
                bool open = s.tsunami ? Tsunami.CanRide(map, t.Position + step) : Sea.IsSeaWater(t.Position + step, map);
                if (t is Pawn && Mover.IsVehicle(t) && ShipPhysics.SlideAlong((Pawn)t, s.dir) > (c.cellsLeft > 1000 ? 0.14f : 0.08f)) continue;   // already sliding along with it
                if (c.cellsLeft > 1000 && !ShipSpawner.InSea(map, t.Position + step))
                {
                    // the edge of the sea: the wave rolls on out, the ship is left here
                    ev.carried.RemoveAt(i);
                    continue;
                }
                if (!open || !Mover.TryShove(t, step, 1, true))
                {
                    Crash(t, c.force, s.tsunami);
                    ev.carried.RemoveAt(i);
                    continue;
                }
                c.cellsLeft--; c.steps++;
                if (s.tsunami && c.cellsLeft <= 0)
                {
                    // The ride is over: the wave spits it out to one side.
                    ev.carried.RemoveAt(i);
                    try { Tsunami.Fling(ev, s, t, c.force, center); }
                    catch (Exception x) { Log.ErrorOnce("[Open Seas] tsunami fling " + t + ": " + x.Message, t.thingIDNumber ^ 0x7f1); }
                    continue;
                }
                Pawn pawn = t as Pawn;
                if (pawn != null && !Mover.IsVehicle(pawn) && !pawn.Dead)
                {
                    if (pawn.stances != null && pawn.stances.stunner != null) pawn.stances.stunner.StunFor(45, null, false, false, false);
                    bool afloat = Exhaustion.KeepsAfloat(pawn);
                    // Dragged under again and again: drowning builds fast, and it wears them out.
                    if (drowning != null && !afloat && pawn.RaceProps.IsFlesh)
                        HealthUtility.AdjustSeverity(pawn, drowning, 0.012f * Mathf.Clamp(c.force / 12f, 0.8f, 2.5f) * (1f - Exhaustion.WaterBreathing(pawn)));
                    if (exhaustion != null && pawn.RaceProps.Humanlike) HealthUtility.AdjustSeverity(pawn, exhaustion, 0.015f);
                    if (c.steps % (s.tsunami ? 8 : 4) == 0)
                        pawn.TakeDamage(new DamageInfo(DamageDefOf.Blunt, s.tsunami ? Rand.Range(2, 6) : Rand.Range(1, 4), 0f, -1f, null));
                    if (pawn.Spawned && c.steps % 2 == 0 && pawn.Position.ShouldSpawnMotesAt(map))
                        FleckMaker.WaterSplash(pawn.DrawPos, map, 1.4f, 3f);
                }
                else if (Mover.IsVehicle(t) && c.steps % 3 == 0 && t.Position.ShouldSpawnMotesAt(map))
                    FleckMaker.WaterSplash(t.DrawPos, map, 3f, 4f);
            }
        }

        // A ship on the crest glides with it every tick (ShipPhysics.Carry), its cells committed by its slide; a cell
        // counts toward the ride each time it changes cell. Still swept along until it smashes into something: the
        // slide stopped by a hull, a wreck or land (ShipPhysics.Blocked does the collision or the damage) ends the ride,
        // and no sea ahead once the crest is past it is a crash, as before. A long ride ends at the edge of the sea.
        // A tsunami's ride: the same glide, at the tsunami's speed. Stopped by something, or no tsunami left ahead to
        // ride, it is slammed (the tsunami's crash); at the end of the ride the wave flings it aside (Tsunami.Fling).
        static void RideShip(Events ev, int i, Carried c, Swell s, Pawn ship, float d, Map map, Vector2 center)
        {
            if (!c.lastCell.IsValid) c.lastCell = ship.Position;
            IntVec3 step = Mover.StepFor(s.dir);
            if (ShipPhysics.CarryBlocked(ship))
            {
                ev.carried.RemoveAt(i);
                if (s.tsunami) Crash(ship, c.force, true);
                return;
            }
            if (d >= 0.6f)
            {
                if (!s.tsunami && c.cellsLeft > 1000 && !ShipSpawner.InSea(map, ship.Position + step)) { ev.carried.RemoveAt(i); return; }
                bool open = s.tsunami ? Tsunami.CanRide(map, ship.Position + step) : Sea.IsSeaWater(ship.Position + step, map);
                if (!open) { Crash(ship, c.force, s.tsunami); ev.carried.RemoveAt(i); return; }
            }
            ShipPhysics.Carry(ship, s.dir, s.speed, d);
            if (ship.Position != c.lastCell)
            {
                c.lastCell = ship.Position;
                c.cellsLeft--; c.steps++;
                if (c.steps % 3 == 0 && ship.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(ship.DrawPos, map, 3f, 4f);
                if (c.cellsLeft <= 0)
                {
                    ev.carried.RemoveAt(i);                                  // the ride is over: it coasts off the crest
                    if (s.tsunami)
                    {
                        try { Tsunami.Fling(ev, s, ship, c.force, center); }
                        catch (Exception x) { Log.ErrorOnce("[Open Seas] tsunami fling " + ship + ": " + x.Message, ship.thingIDNumber ^ 0x7f1); }
                    }
                }
            }
        }

        // Swept into something solid.
        static void Crash(Thing t, float f, bool tsunami = false)
        {
            if (!t.Spawned) return;
            if (tsunami)
            {
                // Slammed into whatever stopped it, by a tsunami.
                if (Mover.IsVehicle(t)) t.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Mathf.Round(f * Rand.Range(1.5f, 3f) * Tsunami.HullDamage), 0f, -1f, null));
                else if (t is Pawn && !((Pawn)t).Dead) t.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Mathf.Round(Rand.Range(10f, 24f) * Mathf.Clamp(f / 50f, 0.5f, 1.4f)), 0f, -1f, null));
                if (t.Spawned && t.Position.ShouldSpawnMotesAt(t.Map)) FleckMaker.WaterSplash(t.DrawPos, t.Map, 3f, 5f);
                return;
            }
            if (Mover.IsVehicle(t))
                t.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Mathf.Round(f * Rand.Range(1.2f, 2.2f)), 0f, -1f, null));
            else if (t is Pawn)
                t.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Mathf.Round(Rand.Range(2f, 6f) * Mathf.Clamp(f / 12f, 0.8f, 2f)), 0f, -1f, null));
        }
    }
}
