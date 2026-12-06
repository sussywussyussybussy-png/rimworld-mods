// The storm gull's egg, and the young gull that comes out of it.
//
// The egg (OS_GullEgg, CompGullEgg) hatches after about six days kept between 10 and 45 degrees; colder or hotter than
// that it only waits. In its mother's nest it is always warm enough (CareySea, Carey.cs).
//
// What hatches is an animal of the colony (OS_Gull, class GullYoung). It is drawn here, not by its own graphic,
// because it does not grow in steps: a ball of down at first, then a mottled brown young gull that is a little bigger
// every day. Its age is its growth: at half a year (thirty days) it is grown, and if the vehicle frameworks are
// loaded the animal is replaced by the storm gull you can ride (GullVeh, Roc.cs). Without them she stays an animal.
using System;
using System.Collections.Generic;
using LudeonTK;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    // ------------------------------------------------------------------ the egg
    public class CompProperties_GullEgg : CompProperties
    {
        public float days = 6f;
        public float minTemp = 10f, maxTemp = 45f;
        public CompProperties_GullEgg() { compClass = typeof(CompGullEgg); }
    }

    public class CompGullEgg : ThingComp
    {
        public float progress;
        public bool brooded;                 // in its mother's nest

        CompProperties_GullEgg Props { get { return (CompProperties_GullEgg)props; } }

        public override void PostExposeData()
        {
            Scribe_Values.Look(ref progress, "gullEggProgress");
            Scribe_Values.Look(ref brooded, "gullEggBrooded");
        }

        bool Warm
        {
            get
            {
                if (brooded) return true;
                float t = parent.AmbientTemperature;
                return t >= Props.minTemp && t <= Props.maxTemp;
            }
        }

        public override void CompTickRare()
        {
            try
            {
                if (parent.MapHeld == null) return;
                if (Warm) progress += 250f / (Props.days * 60000f);
                if (progress >= 1f) Hatch();
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a storm gull's egg: " + e, 81223310); }
        }

        public override string CompInspectStringExtra()
        {
            string s = "Hatching: " + Mathf.Clamp01(progress).ToStringPercent();
            if (!Warm) s += " (waiting: it needs " + Props.minTemp.ToStringTemperature("F0") + " to " + Props.maxTemp.ToStringTemperature("F0") + ")";
            return s;
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if (!DebugSettings.ShowDevGizmos) yield break;
            yield return new Command_Action { defaultLabel = "DEV: hatch", action = delegate { progress = 1f; Hatch(); } };
        }

        public void Hatch()
        {
            Map map = parent.MapHeld;
            IntVec3 c = parent.PositionHeld;
            if (map == null) return;
            CareySea carey = CareySea.For(map);
            if (carey != null && carey.HatchedInNest(parent)) { parent.Destroy(DestroyMode.Vanish); return; }
            Pawn chick = RocYoung.MakeChick(Faction.OfPlayer);
            if (chick == null) return;
            if (carey != null) carey.HatchedAway(parent);
            parent.Destroy(DestroyMode.Vanish);
            GenSpawn.Spawn(chick, c, map);
            Find.LetterStack.ReceiveLetter("A storm gull has hatched",
                "The egg has opened. What came out is wet, furious, the size of a dog, and already looking at the colony as if it were hers.\n\nShe will eat a great deal, and in about thirty days she will be as big as her mother. " +
                (GullVeh.Ready ? "Then she can be ridden: a howdah on her back, two cells by four, to stand on, build on and shoot from." : "(She can only be ridden with Vehicle Framework, Vehicle Map Framework and Ocean Expansion loaded; without them she stays a pet.)"),
                LetterDefOf.PositiveEvent, new LookTargets(chick));
        }
    }

    // ------------------------------------------------------------------ the young gull
    public class GullYoung : Pawn
    {
        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            if (!RocWorld.young.Contains(this)) RocWorld.young.Add(this);
        }

        public override void DeSpawn(DestroyMode mode = DestroyMode.Vanish)
        {
            RocWorld.young.Remove(this);
            base.DeSpawn(mode);
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            float g = RocYoung.Growth(this);
            string mine = g >= 1f ? "Grown." + (GullVeh.Ready ? " She needs open ground to stretch out on." : " Rideable only with the vehicle frameworks loaded.")
                : "Grown: " + g.ToStringPercent() + ". Big enough to ride in about " + Mathf.Max(1, Mathf.CeilToInt((1f - g) * RocYoung.GrownYears * 60f)) + " days.";
            return string.IsNullOrEmpty(s) ? mine : s + "\n" + mine;
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (!DebugSettings.ShowDevGizmos) yield break;
            Pawn me = this;
            yield return new Command_Action { defaultLabel = "DEV: grow ten days", action = delegate { me.ageTracker.AgeBiologicalTicks += 600000L; } };
            yield return new Command_Action { defaultLabel = "DEV: grow up", action = delegate { me.ageTracker.AgeBiologicalTicks = (long)(RocYoung.GrownYears * 3600000f) + 1000L; RocYoung.TryGrowUp(me, true); } };
        }
    }

    public static class RocYoung
    {
        public const float GrownYears = 0.5f;                // thirty days
        const string KindName = "OS_GullChick";
        static readonly Dictionary<int, float> headings = new Dictionary<int, float>();
        static readonly List<Pawn> tmp = new List<Pawn>();
        static int toldNoRoom = -999999;

        public static float Growth(Pawn p)
        {
            return p == null || p.ageTracker == null ? 0f : Mathf.Clamp01(p.ageTracker.AgeBiologicalYearsFloat / GrownYears);
        }

        public static Pawn MakeChick(Faction f)
        {
            PawnKindDef k = DefDatabase<PawnKindDef>.GetNamedSilentFail(KindName);
            if (k == null) { Log.Error("[Open Seas] no " + KindName + ": the storm gull's egg cannot hatch."); return null; }
            Pawn p = PawnGenerator.GeneratePawn(k, f);
            p.ageTracker.AgeBiologicalTicks = 0L;
            p.ageTracker.AgeChronologicalTicks = 0L;
            return p;
        }

        // ------------------------------------------------------------------ growing up
        public static void Tick(int now)
        {
            if (now % 2000 == 13)
            {
                // any young gull the list does not know (a save read in an order nobody promised)
                List<Map> maps = Find.Maps;
                for (int m = 0; m < maps.Count; m++)
                {
                    IReadOnlyList<Pawn> pawns = maps[m].mapPawns.AllPawnsSpawned;
                    for (int i = 0; i < pawns.Count; i++) if (pawns[i] is GullYoung && !RocWorld.young.Contains(pawns[i])) RocWorld.young.Add(pawns[i]);
                }
            }
            if (now % 250 != 7 || RocWorld.young.Count == 0) return;
            tmp.Clear();
            tmp.AddRange(RocWorld.young);
            for (int i = 0; i < tmp.Count; i++)
            {
                Pawn p = tmp[i];
                if (p == null || p.Destroyed || p.Dead || !p.Spawned) { RocWorld.young.Remove(p); continue; }
                if (p.Faction == Faction.OfPlayer && Growth(p) >= 1f) TryGrowUp(p, false);
            }
        }

        static bool Open(Map map, IntVec3 c)
        {
            // room for her to stand: two by four, and a cell to spare all round
            for (int dx = -2; dx <= 2; dx++)
                for (int dz = -3; dz <= 3; dz++)
                {
                    IntVec3 x = new IntVec3(c.x + dx, 0, c.z + dz);
                    if (!x.InBounds(map) || !x.Standable(map) || x.Roofed(map) || Powers.IsWater(x, map) || x.GetEdifice(map) != null) return false;
                }
            return true;
        }

        public static void TryGrowUp(Pawn p, bool say)
        {
            if (p == null || !p.Spawned || p.Dead) return;
            Map map = p.Map;
            int now = Find.TickManager.TicksGame;
            if (!GullVeh.Ready)
            {
                if (say) Messages.Message("She is grown, but there is nothing to ride her with: that needs Vehicle Framework, Vehicle Map Framework and Ocean Expansion.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            if (Decks.IsDeck(map)) return;                                  // not on a ship's deck: wait until she is ashore
            IntVec3 at = IntVec3.Invalid;
            int n = GenRadial.NumCellsInRadius(28f);
            for (int i = 0; i < n; i++)
            {
                IntVec3 c = p.Position + GenRadial.RadialPattern[i];
                if (Open(map, c)) { at = c; break; }
            }
            if (!at.IsValid)
            {
                if (say || now - toldNoRoom > 60000)
                {
                    toldNoRoom = now;
                    Messages.Message(p.LabelShortCap + " is grown, and has nowhere open to stretch out. She needs clear, unroofed ground five cells by seven.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                }
                return;
            }
            Pawn ship = GullVeh.Make(Faction.OfPlayer);
            if (ship == null) return;
            try
            {
                bool selected = Find.Selector.IsSelected(p);
                Name name = p.Name;
                GenSpawn.Spawn(ship, at, map, Rot4.North);
                try { if (name != null) ship.Name = name; } catch { }
                RocWorld w = RocWorld.Get;
                if (w != null) w.Register(ship);
                p.Destroy(DestroyMode.Vanish);
                if (selected) Find.Selector.Select(ship, false, false);
                RocFx.Dust(map, RocFlight.Mid(at), 5f);
                RocFx.Sound("OS_Gull_Cry", map, at);
                Find.LetterStack.ReceiveLetter("She is grown",
                    "The storm gull you raised has her full wings. There is a howdah on her back, two cells by four: walk onto it as onto a ship's deck. You can build on it and shoot from it.\n\nWith someone on her back she goes where she is sent, and Soar takes her up. Soaring she never stops moving: she circles until she is sent somewhere. From there she can grab and drop, climb higher, dive, and leave the map altogether.\n\nWith nobody on her back she is her own bird. She will stoop on raiders, and carry in what is lying out in the open.",
                    LetterDefOf.PositiveEvent, new LookTargets(ship));
            }
            catch (Exception e)
            {
                Log.Error("[Open Seas] a grown storm gull could not take her place: " + e);
                try { if (!ship.Destroyed && !ship.Spawned) ship.Destroy(DestroyMode.Vanish); } catch { }
            }
        }

        // ------------------------------------------------------------------ drawing them
        public static void Draw(Map root)
        {
            if (RocWorld.young.Count == 0 || !RocDrawer.Ensure()) return;
            float rt = Time.realtimeSinceStartup;
            for (int i = 0; i < RocWorld.young.Count; i++)
            {
                Pawn p = RocWorld.young[i];
                if (p == null || !p.Spawned || p.Dead) continue;
                Map pm = p.Map;
                bool onDeck = pm != root;
                if (onDeck && Decks.Root(pm) != root) continue;
                Vector3 at = onDeck ? Decks.SeaPos(p) : p.DrawPos;
                at.y = 0f;

                float want = p.Rotation.AsAngle;
                if (p.pather != null && p.pather.Moving)
                {
                    IntVec3 d = p.pather.nextCell - p.Position;
                    if (d.x != 0 || d.z != 0) want = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
                }
                float h;
                if (!headings.TryGetValue(p.thingIDNumber, out h)) h = want;
                h = Mathf.MoveTowardsAngle(h, want, 3f);
                headings[p.thingIDNumber] = h;

                float g = Growth(p);
                float y = AltitudeLayer.Pawn.AltitudeFor() + 0.02f;
                if (g < 0.08f)
                {
                    float s = Mathf.Lerp(1.1f, 2.2f, g / 0.08f);
                    float bob = p.pather != null && p.pather.Moving ? 0.04f * Mathf.Sin(rt * 14f + p.thingIDNumber) : 0f;
                    RocDrawer.Sprite(RocDrawer.Chick, at + new Vector3(0f, 0f, bob), h, s * 0.88f, s, y);
                    continue;
                }
                float scale = Mathf.Lerp(0.14f, 0.92f, (g - 0.08f) / 0.92f);
                float turn = 16f * Mathf.Sin(rt * 0.8f + p.thingIDNumber) * Mathf.Sin(rt * 0.27f);
                Vector3 f = RocDrawer.Dir(h);
                RocDrawer.Draw(at - f * RocArt.DeckY * scale, h, scale, RocPose.Folded, turn, g >= 1f ? RocPaint.Fair : RocPaint.Juvenile, false, 0f, y, y);
            }
        }

        // ------------------------------------------------------------------ by hand
        [DebugAction("Open Seas", "Storm gull: egg at the mouse", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevEgg()
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail("OS_GullEgg");
            Map map = Find.CurrentMap;
            if (d == null || map == null) return;
            GenPlace.TryPlaceThing(ThingMaker.MakeThing(d), UI.MouseCell(), map, ThingPlaceMode.Near);
        }

        [DebugAction("Open Seas", "Storm gull: chick at the mouse", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevChick()
        {
            Map map = Find.CurrentMap;
            Pawn p = MakeChick(Faction.OfPlayer);
            if (p == null || map == null || !UI.MouseCell().InBounds(map)) return;
            GenSpawn.Spawn(p, UI.MouseCell(), map);
        }

        [DebugAction("Open Seas", "Storm gull: grown, at the mouse", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevGrown()
        {
            Map map = Find.CurrentMap;
            if (map == null || !UI.MouseCell().InBounds(map)) return;
            if (!GullVeh.Ready) { Messages.Message("A grown storm gull needs Vehicle Framework, Vehicle Map Framework and Ocean Expansion.", MessageTypeDefOf.RejectInput, false); return; }
            Pawn ship = GullVeh.Make(Faction.OfPlayer);
            if (ship == null) return;
            GenSpawn.Spawn(ship, UI.MouseCell(), Decks.Root(map) ?? map, Rot4.North);
            RocWorld w = RocWorld.Get;
            if (w != null) w.Register(ship);
        }

        [DebugAction("Open Seas", "Storm gull: all young grow up", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevGrowAll()
        {
            tmp.Clear();
            tmp.AddRange(RocWorld.young);
            for (int i = 0; i < tmp.Count; i++)
            {
                Pawn p = tmp[i];
                if (p == null || !p.Spawned) continue;
                p.ageTracker.AgeBiologicalTicks = (long)(GrownYears * 3600000f) + 1000L;
                TryGrowUp(p, true);
            }
        }
    }
}
