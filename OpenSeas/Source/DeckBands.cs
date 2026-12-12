// Nobody stands on a deck's copied level (the user, 12 Dec: "this guy is teleporting all over the place after he
// got on a raft ... now he's walking on the ocean").
//
// A ship's deck made before DeckLevels was stacked into levels by As Above, So Below: the raft's deck is 27 x 128 in
// two levels, the real deck and a copy of it 64 cells off. A pawn put in the copy (a level crossing, a teleport, Perspective
// Shift's walking) is on the deck map but drawn far out over the sea from the ship, walks on the water there and finds
// no path anywhere. Every quarter second, whoever (and whatever) is on a deck outside the deck's own level is put back on the same
// spot of the real deck, or the nearest place to stand on it. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class DeckBands
    {
        // Vehicle Map Framework turns a cell of the sea into a cell of a deck about the middle of the whole deck map
        // (its size / 2), where every other one of its turns (and its drawing) goes about the middle of the deck's own
        // level. On a stacked deck (27 x 128, the real deck the bottom 27 rows) every click, order and aim on the deck
        // came out about 50 cells off the deck: "No path", a pawn sent off over the water, shots far off. For a stacked
        // deck the cell is now worked out the same way as the framework's own drawing: by its position, about the level.
        static MethodInfo toDeckVec;

        public static void Patch(Harmony h, List<string> notes)
        {
            Type util = AccessTools.TypeByName("VehicleMapFramework.VehicleMapUtility");
            if (util == null) return;
            MethodInfo cell = null;
            foreach (MethodInfo m in util.GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                if (m.Name != "ToVehicleMapCoord") continue;
                ParameterInfo[] ps = m.GetParameters();
                if (ps.Length != 2) continue;
                if (ps[0].ParameterType == typeof(IntVec3) && m.ReturnType == typeof(IntVec3)) cell = m;
                if (ps[0].ParameterType == typeof(Vector3) && m.ReturnType == typeof(Vector3)) toDeckVec = m;
            }
            int pivots = 0;
            foreach (MethodInfo m in util.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
            {
                if (m.Name != "MapPivot" || m.ReturnType != typeof(Vector3)) continue;
                ParameterInfo[] ps = m.GetParameters();
                if (ps.Length < 1 || ps[0].ParameterType != typeof(Map)) continue;
                h.Patch(m, null, new HarmonyMethod(typeof(DeckBands), "Pivot_Post") { priority = Priority.Last });
                pivots++;
            }
            Type bands = AccessTools.TypeByName("AsAboveSoBelow.ABBands"), bm = AccessTools.TypeByName("AsAboveSoBelow.ABBandMap");
            if (bands != null) compOfM = AccessTools.Method(bands, "CompOf", new[] { typeof(Map) });
            if (bm != null) viewBandF = AccessTools.Field(bm, "viewBand");
            if (cell != null && toDeckVec != null) h.Patch(cell, null, new HarmonyMethod(typeof(DeckBands), "ToDeckCell_Post"));
            notes.Add("a stacked deck is drawn and clicked about its own floor (" + pivots + " pivots)");
        }

        // Vehicle Map Framework puts a deck over its ship about the middle of the level As Above, So Below says is viewed on
        // that deck - and As Above, So Below sets that level from where the camera is, in the sea's cells. On a stacked deck
        // the middle of the wrong level was used: the deck drawn off its ship (the ship alone, a bare raft square), every
        // click and order on it off the deck ("No path"). A stacked deck is now always about the middle of its floor.
        static MethodInfo compOfM;
        static FieldInfo viewBandF;
        static void Pivot_Post(Map __0, ref Vector3 __result)
        {
            try
            {
                Map deck = __0;
                if (deck == null || !Decks.IsDeck(deck)) return;
                // an unstacked deck (every ship's deck made since DeckLevels): Vehicle Map Framework still asked As Above,
                // So Below for the "level" it is viewed at, and the answer was not the deck: every ship made since was drawn
                // shifted back along its hull, half of it missing (the user, 12 Dec). About the middle of the whole deck,
                // as the framework puts it without As Above, So Below.
                bool stacked = Bands.IsBanded(deck);
                CellRect floor = stacked ? Bands.SeaRect(deck) : DeckView.UsedRect(deck);
                if (floor.Width <= 0 || floor.Height <= 0) return;
                Vector3 want = floor.CenterVector3;
                if (!told.Contains(-deck.uniqueID - 1000))
                {
                    told.Add(-deck.uniqueID - 1000);
                    Pawn ship = Decks.ShipOf(deck);
                    Log.Message("[Open Seas] " + (stacked ? "stacked" : "unstacked") + " deck map " + deck.uniqueID + " (" + deck.Size.x + "x" + deck.Size.z + ", floor " + floor.minX + "," + floor.minZ + " to " + floor.maxX + "," + floor.maxZ
                        + ", view level " + (viewBandF == null || compOfM == null ? "?" : Convert.ToString(viewBandF.GetValue(compOfM.Invoke(null, new object[] { deck }))))
                        + "): Vehicle Map Framework put it about " + __result + "; now about its floor's middle " + want + ". Ship " + (ship == null ? "?" : ship.LabelShort + " at " + ship.Position) + ". Shown once.");
                }
                __result = new Vector3(want.x, __result.y, want.z);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a stacked deck's middle: " + e.Message, 0x0DEC4B7); }
        }

        // the level As Above, So Below takes as viewed on a stacked deck: its floor, always
        public static void PinView(Map deck)
        {
            if (deck == null || !Decks.IsDeck(deck) || !Bands.IsBanded(deck)) return;
            if (compOfM == null || viewBandF == null) return;
            object comp = compOfM.Invoke(null, new object[] { deck });
            if (comp == null) return;
            int floor = Bands.Surface(deck);
            if (floor >= 0 && (int)viewBandF.GetValue(comp) != floor) viewBandF.SetValue(comp, floor);
        }

        static bool inCell;
        static void ToDeckCell_Post(IntVec3 __0, object __1, ref IntVec3 __result)
        {
            if (inCell) return;
            try
            {
                Pawn ship = __1 as Pawn;
                Map deck = ship == null ? null : Decks.DeckOf(ship);
                if (deck == null || !Bands.IsBanded(deck)) return;
                inCell = true;
                Vector3 v = (Vector3)toDeckVec.Invoke(null, new object[] { __0.ToVector3Shifted(), __1 });
                IntVec3 c = v.ToIntVec3();
                if (c != __result && !told.Contains(-deck.uniqueID - 1))
                {
                    told.Add(-deck.uniqueID - 1);
                    Log.Message("[Open Seas] a sea cell over a stacked deck (map " + deck.uniqueID + ", " + deck.Size.x + "x" + deck.Size.z + ") came out at " + __result + " on it; about its own level it is " + c + ". Shown once.");
                }
                __result = c;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a stacked deck's cell: " + e.Message, 0x0DEC4B6); }
            finally { inCell = false; }
        }

        static readonly HashSet<int> told = new HashSet<int>();
        static readonly List<Thing> stray = new List<Thing>();

        public static void Tick(int now)
        {
            if (now % 5 != 0) return;
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
            {
                Map m = maps[i];
                try
                {
                    if (Decks.IsDeck(m) && Bands.IsBanded(m)) { PinView(m); Gather(m); }
                    else if (Decks.IsDeck(m)) Overboard(m);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] keeping a deck's people on its own level: " + e.Message, 0x0DEC4B5); }
            }
        }

        static void Gather(Map deck)
        {
            CellRect floor = Bands.SeaRect(deck);
            if (floor.Width <= 0 || floor.Height <= 0 || (floor.Width >= deck.Size.x && floor.Height >= deck.Size.z)) return;
            stray.Clear();
            foreach (Pawn p in deck.mapPawns.AllPawnsSpawned)
                if (!floor.Contains(p.Position) && p.GetType().Name.IndexOf("Vehicle", StringComparison.Ordinal) < 0) stray.Add(p);
            foreach (Thing t in deck.listerThings.ThingsInGroup(ThingRequestGroup.HaulableEver))
                if (t.Spawned && !floor.Contains(t.Position)) stray.Add(t);
            for (int k = 0; k < stray.Count; k++)
            {
                Thing t = stray[k];
                IntVec3 to = Bands.ToSurface(deck, t.Position);
                if (!Stand(deck, floor, ref to)) continue;
                Pawn p = t as Pawn;
                if (p != null)
                {
                    if (p.pather != null) p.pather.StopDead();
                    p.Position = to;
                    p.Notify_Teleported(true, false);
                    if (p.jobs != null && p.jobs.curJob != null && p.Drafted) p.jobs.EndCurrentJob(JobCondition.InterruptForced, false);
                }
                else
                {
                    t.DeSpawn();
                    GenPlace.TryPlaceThing(t, to, deck, ThingPlaceMode.Near);
                }
                if (!told.Contains(deck.uniqueID))
                {
                    told.Add(deck.uniqueID);
                    Log.Message("[Open Seas] " + t.LabelShort + " was on a copy of a ship's deck (map " + deck.uniqueID + ", " + deck.Size.x + "x" + deck.Size.z
                        + ", stacked by As Above, So Below before it was kept off decks) and is put back on the deck itself at " + to + ". Shown once per deck.");
                }
            }
            stray.Clear();
        }

        // A stretched deck that is not stacked (a raft built since DeckLevels: its 27 x 27 deck made 27 x 128) has the
        // empty rest of its map drawn over the open sea, and a pawn could walk off the raft into it - shown swimming, but
        // still on the deck's map, so nothing on the sea could reach them nor they it (the user, 12 Dec: gap step from
        // there went nowhere). Whoever is off the ship's part of the map is put in the sea where they are shown.
        static readonly HashSet<int> toldOverboard = new HashSet<int>();
        static void Overboard(Map deck)
        {
            CellRect used = DeckView.UsedRect(deck);
            if (used.Width >= deck.Size.x && used.Height >= deck.Size.z) return;
            Map sea = Decks.Root(deck);
            if (sea == null || sea == deck) return;
            stray.Clear();
            foreach (Pawn p in deck.mapPawns.AllPawnsSpawned)
                if (!used.Contains(p.Position) && p.GetType().Name.IndexOf("Vehicle", StringComparison.Ordinal) < 0) stray.Add(p);
            for (int k = 0; k < stray.Count; k++)
            {
                Pawn p = (Pawn)stray[k];
                IntVec3 to = Decks.ToSea(deck, p.Position.ToVector3Shifted()).ToIntVec3();
                if (!to.InBounds(sea) || !to.Standable(sea))
                {
                    IntVec3 near;
                    if (!CellFinder.TryFindRandomCellNear(to.ClampInsideMap(sea), sea, 6, delegate(IntVec3 c) { return c.Standable(sea); }, out near)) continue;
                    to = near;
                }
                if (p.pather != null) p.pather.StopDead();
                Decks.StepOnto(p, sea, to);
                if (!toldOverboard.Contains(deck.uniqueID))
                {
                    toldOverboard.Add(deck.uniqueID);
                    Log.Message("[Open Seas] " + p.LabelShort + " had walked off the ship onto the empty rest of its deck map (map " + deck.uniqueID + ") and is put in the sea where they were shown, at " + to + ". Shown once per deck.");
                }
            }
            stray.Clear();
        }

        // the cell itself if one can stand there on the real deck, else the nearest such cell
        static bool Stand(Map deck, CellRect floor, ref IntVec3 c)
        {
            if (floor.Contains(c) && c.Standable(deck)) return true;
            for (int i = 1; i < GenRadial.NumCellsInRadius(30f); i++)
            {
                IntVec3 q = c + GenRadial.RadialPattern[i];
                if (floor.Contains(q) && q.InBounds(deck) && q.Standable(deck)) { c = q; return true; }
            }
            return false;
        }
    }
}
