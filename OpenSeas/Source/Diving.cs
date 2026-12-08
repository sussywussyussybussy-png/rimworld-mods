// Diving and surfacing: the sea and the sea floor under it as two levels of one place.
// Two buttons on a colonist, each shown only where it means something (nothing is added to the right-click menu,
// which is for moving):
//  - "Dive", while the colonist is in the water of a sea or on a deck floating over it: down to the level under
//    where they are. With both sea floor mods loaded it asks which lies below, Ocean Floor's sea floor or Ocean
//    Overhaul's seabed; with one, it just goes.
//  - "Surface", while under the sea: up over where they stand - onto the deck of one of the colony's ships if one
//    lies there, else into the water.
// With several colonists selected one press sends all of them that the button applies to, each from where it is.
// The levels below are other maps. A sea can have one of each kind under it; each is made by the first dive to it
// (Ocean Floor's by its own generator, or by its dive shaft if one stands on that sea), and both come up to the same
// sea. Ocean Floor's abyss is not part of this: it is still reached by its own deep shaft, and nobody surfaces from
// it here.
// No rules of survival are added: whatever the two mods ask of a diver (air, a suit, the bends) applies as it does
// through their own ways down. The order warns, and asks again, when a diver has nothing to breathe with.
// Both mods are read by name; without either there is nowhere to dive and nothing here shows.
// C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    // Which floor was made for which sea by a dive (a floor Ocean Floor's shaft made is found through the shaft).
    public class DiveWorld : GameComponent
    {
        public List<Map> seas = new List<Map>(), floors = new List<Map>();
        public DiveWorld(Game g) { }
        public static DiveWorld Get { get { return Current.Game == null ? null : Current.Game.GetComponent<DiveWorld>(); } }

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref seas, "seas", LookMode.Reference);
            Scribe_Collections.Look(ref floors, "floors", LookMode.Reference);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (seas == null) seas = new List<Map>();
                if (floors == null) floors = new List<Map>();
                Tidy();
            }
        }

        void Tidy()
        {
            while (floors.Count > seas.Count) floors.RemoveAt(floors.Count - 1);
            while (seas.Count > floors.Count) seas.RemoveAt(seas.Count - 1);
            for (int i = seas.Count - 1; i >= 0; i--)
                if (seas[i] == null || floors[i] == null || !Find.Maps.Contains(seas[i]) || !Find.Maps.Contains(floors[i])) { seas.RemoveAt(i); floors.RemoveAt(i); }
        }

        // (a sea may be in the list twice: once with its Ocean Floor sea floor, once with its Ocean Overhaul seabed)
        public Map FloorOf(Map sea, string kind)
        {
            Tidy();
            for (int i = 0; i < seas.Count; i++)
                if (seas[i] == sea && Diving.KindOf(floors[i]) == kind) return floors[i];
            return null;
        }

        // Nobody of the colony there, nothing of the colony's built there, and not the map on the screen.
        static bool Unused(Map m)
        {
            if (m == null || m == Find.CurrentMap) return false;
            if (m.listerBuildings != null && m.listerBuildings.allBuildingsColonist.Count > 0) return false;
            IReadOnlyList<Pawn> pawns = m.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++) if (pawns[i].Faction == Faction.OfPlayer) return false;
            return true;
        }

        // A sea has one level of each kind. An earlier build could make a second and a third of the same kind (it did
        // not know its own seabeds again): of those, the one the colony uses is kept, or the first, and the unused
        // spares are taken away. Called from a button press, never in the middle of a tick.
        public void DropSpares()
        {
            Tidy();
            for (int i = seas.Count - 1; i >= 1; i--)
            {
                int first = -1;
                string kind = Diving.KindOf(floors[i]);
                for (int j = 0; j < i; j++) if (seas[j] == seas[i] && Diving.KindOf(floors[j]) == kind) { first = j; break; }
                if (first < 0) continue;
                Map spare = floors[i];
                if (!Unused(spare))
                {
                    if (!Unused(floors[first])) continue;         // both in use: leave them
                    spare = floors[first];
                    floors[first] = floors[i];
                }
                seas.RemoveAt(i); floors.RemoveAt(i);
                try
                {
                    int id = spare.uniqueID;
                    PocketMapUtility.DestroyPocketMap(spare);
                    Log.Message("[Open Seas] diving: took away a spare, unused " + (kind == Diving.OceanFloor ? "sea floor" : "seabed") + " (map " + id + ").");
                }
                catch (Exception e) { Log.Warning("[Open Seas] diving: could not take away a spare seabed: " + e.Message); }
            }
        }

        public void Note(Map sea, Map floor)
        {
            Tidy();
            for (int i = 0; i < seas.Count; i++) if (seas[i] == sea && floors[i] == floor) return;
            seas.Add(sea); floors.Add(floor);
        }
    }

    public static class Diving
    {
        const string ShelfGenerator = "OS_DiveShelf";
        // The two kinds of level under a sea: Ocean Floor's sea floor, Ocean Overhaul's seabed.
        public const string OceanFloor = "floor", Seabed = "shelf";

        static bool tried;
        static MethodInfo dUnder, dAbyss, dBelow, dGenFor, dFit, rSeabed, rBreath;
        static FieldInfo dSettings, dFloorSize;

        static void Init()
        {
            if (tried) return;
            tried = true;
            try
            {
                Type du = AccessTools.TypeByName("Depths.DepthsUtility");
                if (du != null)
                {
                    dUnder = AccessTools.Method(du, "IsUnderwater", new[] { typeof(Map) });
                    dAbyss = AccessTools.Method(du, "IsAbyss", new[] { typeof(Map) });
                    Type lv = AccessTools.TypeByName("Depths.Levels");
                    dBelow = lv == null ? null : AccessTools.Method(lv, "Below", new[] { typeof(Map) });
                    Type seas = AccessTools.TypeByName("Depths.Seas");
                    dGenFor = seas == null ? null : AccessTools.Method(seas, "GeneratorFor");
                    Type brief = AccessTools.TypeByName("Depths.Dialog_DiveBriefing");
                    dFit = brief == null ? null : AccessTools.Method(brief, "FitForShelf");
                    Type mod = AccessTools.TypeByName("Depths.DepthsMod");
                    dSettings = mod == null ? null : AccessTools.Field(mod, "Settings");
                    Type st = AccessTools.TypeByName("Depths.DepthsSettings");
                    dFloorSize = st == null ? null : AccessTools.Field(st, "floorSize");
                }
                Type api = AccessTools.TypeByName("Mermaid.Api.ReefkinApi");
                if (api != null)
                {
                    rSeabed = AccessTools.Method(api, "IsSeabedMap", new[] { typeof(Map) });
                    rBreath = AccessTools.Method(api, "GetWaterBreathing", new[] { typeof(Pawn) });
                }
            }
            catch (Exception e) { Log.Warning("[Open Seas] diving: reading the sea floor mods: " + e.Message); }
        }

        public static void Patch(Harmony h, List<string> notes)
        {
            Init();
            if (dUnder == null && rSeabed == null) { notes.Add("diving: no sea floor mod loaded (Ocean Floor or Ocean Overhaul), so nothing to dive to"); return; }
            try
            {
                MethodInfo giz = AccessTools.Method(typeof(Pawn), "GetGizmos");
                if (giz != null) h.Patch(giz, null, new HarmonyMethod(typeof(Diving), "Gizmos_Post"));
                MethodInfo com = AccessTools.Method(typeof(WildAnimalSpawner), "CommonalityOfAnimalNow");
                if (com != null) h.Patch(com, new HarmonyMethod(typeof(Diving), "Commonality_Pre"));
                else notes.Add("diving: the wild animal picker was not found, so a seabed made by a dive gets no fish");
                notes.Add("diving: on (" + (dUnder != null ? "Ocean Floor" : "") + (dUnder != null && rSeabed != null ? " and " : "") + (rSeabed != null ? "Ocean Overhaul" : "") + ")");
            }
            catch (Exception e) { Log.Error("[Open Seas] diving: " + e); notes.Add("diving: FAILED"); }
        }

        static bool Ask(MethodInfo m, object a)
        {
            if (m == null || a == null) return false;
            try { return (bool)m.Invoke(null, new[] { a }); } catch { return false; }
        }

        // ---------------------------------------------------------------- the levels
        public static bool Abyss(Map m) { Init(); return Ask(dAbyss, m); }

        // A sea floor of either mod (or one made here).
        public static bool Underwater(Map m)
        {
            if (m == null) return false;
            Init();
            if (Ask(dUnder, m) || Ask(rSeabed, m)) return true;
            return m.generatorDef != null && m.generatorDef.defName.StartsWith("OS_Dive");
        }

        static Map SourceOf(Map m)
        {
            PocketMapParent pp = m == null ? null : m.Parent as PocketMapParent;
            Map s = pp == null ? null : pp.sourceMap;
            return s != null && Find.Maps.Contains(s) ? s : null;
        }

        // Which kind a level under the sea is: by whose biome (or generator) it has, Ocean Floor's being named DP_...
        // Neither mod can be asked: with the bridge between them loaded each one's "is this under the sea" says yes
        // to the other's maps as well (asking Ocean Floor made every new Ocean Overhaul seabed look like a sea floor
        // of Ocean Floor's, so it was never found again and the next dive made another).
        public static string KindOf(Map floor)
        {
            if (floor == null) return Seabed;
            string b = null, g = null;
            try { b = floor.Biome == null ? null : floor.Biome.defName; } catch { }
            g = floor.generatorDef == null ? null : floor.generatorDef.defName;
            if ((b != null && b.StartsWith("DP_")) || (g != null && g.StartsWith("DP_"))) return OceanFloor;
            return Seabed;
        }

        // The level of that kind under this sea, if there is one yet. A sea can have one of each.
        public static Map Below(Map sea, string kind)
        {
            if (sea == null || Underwater(sea)) return null;
            DiveWorld w = DiveWorld.Get;
            Map f = w == null ? null : w.FloorOf(sea, kind);
            if (f != null) return f;
            if (kind == OceanFloor && dBelow != null)
            {
                try { f = dBelow.Invoke(null, new object[] { sea }) as Map; } catch { f = null; }
                if (f != null && Find.Maps.Contains(f) && !Abyss(f)) return f;
            }
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
                if (SourceOf(maps[i]) == sea && Underwater(maps[i]) && !Abyss(maps[i]) && KindOf(maps[i]) == kind) return maps[i];
            // a deck raised from a seabase (Ocean Overhaul's riser): the seabase is what lies under it
            Map src = SourceOf(sea);
            if (src != null && Underwater(src) && !Abyss(src) && KindOf(src) == kind) return src;
            return null;
        }

        // Any level under this sea (Ocean Floor's first).
        public static Map Below(Map sea) { return Below(sea, OceanFloor) ?? Below(sea, Seabed); }

        // The sea over this sea floor. Never from the abyss.
        public static Map Above(Map floor)
        {
            if (floor == null || !Underwater(floor) || Abyss(floor)) return null;
            Map up = SourceOf(floor);
            if (up != null && !Underwater(up)) return up;
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
                if (SourceOf(maps[i]) == floor && !Underwater(maps[i]) && !Decks.IsDeck(maps[i])) return maps[i];
            return null;
        }

        // Ocean Floor's dive shaft on this sea, if one has been built (its floor is the floor, made its own way).
        static ThingDef shaftDef; static bool shaftTried;
        static MapPortal ShaftOn(Map sea)
        {
            if (!shaftTried) { shaftTried = true; shaftDef = DefDatabase<ThingDef>.GetNamedSilentFail("DP_DiveShaft"); }
            if (shaftDef == null || sea == null) return null;
            List<Thing> list = sea.listerThings.ThingsOfDef(shaftDef);
            for (int i = 0; i < list.Count; i++) { MapPortal p = list[i] as MapPortal; if (p != null && p.Spawned) return p; }
            return null;
        }

        // The kinds of level one can dive to from this sea: those already under it, and those a first dive can make
        // (each mod that is loaded can make its own).
        static MapGeneratorDef shelfGen; static bool shelfTried;
        static List<string> Kinds(Map sea)
        {
            var list = new List<string>();
            Init();
            if (!shelfTried) { shelfTried = true; shelfGen = DefDatabase<MapGeneratorDef>.GetNamedSilentFail(ShelfGenerator); }
            if (dUnder != null || Below(sea, OceanFloor) != null) list.Add(OceanFloor);
            if ((rSeabed != null && shelfGen != null) || Below(sea, Seabed) != null) list.Add(Seabed);
            return list;
        }

        static string KindLabel(string kind) { return kind == OceanFloor ? "Ocean Floor" : "Ocean Overhaul"; }
        static string MakerLabel(string kind) { return kind == OceanFloor ? "an Ocean Floor sea floor" : "an Ocean Overhaul seabed"; }

        static Map Make(Map sea, string kind)
        {
            MapGeneratorDef gen = null;
            // a sea with Ocean Floor's dive shaft on it: the shaft's own sea floor is the Ocean Floor level there
            MapPortal shaft = kind == OceanFloor ? ShaftOn(sea) : null;
            if (shaft != null)
            {
                Map viaShaft = null;
                try { viaShaft = shaft.GetOtherMap(); }
                catch (Exception e) { Log.Warning("[Open Seas] diving: the dive shaft's own sea floor: " + e.Message); }
                if (viaShaft != null) return viaShaft;
            }
            if (kind == OceanFloor)
            {
                try { gen = dGenFor.Invoke(null, new object[] { sea.Tile }) as MapGeneratorDef; }
                catch (Exception e) { Log.Warning("[Open Seas] diving: Ocean Floor's generator for this sea: " + e.Message); }
                if (gen == null) gen = DefDatabase<MapGeneratorDef>.GetNamedSilentFail("DP_SeaFloorPocket");
            }
            else gen = DefDatabase<MapGeneratorDef>.GetNamedSilentFail(ShelfGenerator);
            if (gen == null) return null;
            // as big as the sea over it, so that going down and coming up are the same place
            CellRect area = Bands.SeaRect(sea);
            int w = Mathf.Clamp(area.Width, 75, 275), hgt = Mathf.Clamp(area.Height, 75, 275);
            Map floor = PocketMapUtility.GeneratePocketMap(new IntVec3(w, 1, hgt), gen, null, sea);
            if (floor == null) return null;
            DiveWorld dw = DiveWorld.Get;
            if (dw != null) dw.Note(sea, floor);
            Log.Message("[Open Seas] diving: made " + MakerLabel(kind) + " (" + gen.defName + ", " + w + "x" + hgt + ") under map " + sea.uniqueID + ".");
            return floor;
        }

        // ---------------------------------------------------------------- where one comes out
        static IntVec3 Scale(IntVec3 c, CellRect from, CellRect to)
        {
            float fx = from.Width <= 1 ? 0.5f : Mathf.Clamp01((c.x - from.minX) / (float)(from.Width - 1));
            float fz = from.Height <= 1 ? 0.5f : Mathf.Clamp01((c.z - from.minZ) / (float)(from.Height - 1));
            return new IntVec3(to.minX + Mathf.RoundToInt(fx * (to.Width - 1)), 0, to.minZ + Mathf.RoundToInt(fz * (to.Height - 1)));
        }

        static CellRect AreaOf(Map m) { return Underwater(m) ? CellRect.WholeMap(m) : Bands.SeaRect(m); }

        // On the floor: the nearest place to stand, open water (no roof) before a room.
        static bool FloorSpot(Map floor, IntVec3 want, out IntVec3 at)
        {
            at = IntVec3.Invalid;
            IntVec3 roofed = IntVec3.Invalid;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(want, 45f, true))
            {
                if (!c.InBounds(floor) || !c.Standable(floor) || c.GetEdifice(floor) != null) continue;
                if (!c.Roofed(floor)) { at = c; return true; }
                if (!roofed.IsValid) roofed = c;
            }
            at = roofed;
            return at.IsValid;
        }

        // On the surface: the deck of one of the colony's ships lying over the spot, else the nearest sea water clear
        // of every hull.
        static bool SeaSpot(Map sea, IntVec3 want, out Map map, out IntVec3 at)
        {
            map = sea; at = IntVec3.Invalid;
            CellRect area = Bands.SeaRect(sea);
            var hulls = new List<CellRect>();
            IReadOnlyList<Pawn> all = sea.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
                if (all[i].Map == sea && Mover.IsVehicle(all[i])) hulls.Add(all[i].OccupiedRect().ExpandedBy(1));
            try
            {
                Map deck; IntVec3 dc;
                if (Decks.DeckAt(sea, want, out deck, out dc) && deck != null)
                {
                    Pawn ship = Decks.ShipOf(deck);
                    if (ship != null && ship.Faction == Faction.OfPlayer && dc.InBounds(deck) && dc.Standable(deck)) { map = deck; at = dc; return true; }
                }
            }
            catch { }
            IntVec3 land = IntVec3.Invalid;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(want, 45f, true))
            {
                if (!c.InBounds(sea) || !area.Contains(c) || c.GetEdifice(sea) != null) continue;
                bool under = false;
                for (int i = 0; i < hulls.Count; i++) if (hulls[i].Contains(c)) { under = true; break; }
                if (under) continue;
                if (Sea.IsSeaWater(c, sea)) { at = c; return true; }
                if (!land.IsValid && c.Standable(sea)) land = c;
            }
            at = land;
            return at.IsValid;
        }

        // ---------------------------------------------------------------- going
        // The pawn changes level: down from a sea cell, or up from a floor cell (`cell` on `from`, the sea or the floor
        // it was ordered on - a diver on a deck is still over the sea the deck floats on).
        // Going down, `kind` says to which level (null: whichever is there).
        public static bool Cross(Pawn p, Map from, IntVec3 cell, string kind)
        {
            if (p == null || !p.Spawned || from == null) return false;
            Map to; IntVec3 at;
            bool down = !Underwater(from);
            if (down)
            {
                Map floor = kind == null ? Below(from) : Below(from, kind);
                if (floor == null) { Messages.Message("There is no sea floor under this water yet.", p, MessageTypeDefOf.RejectInput, false); return false; }
                if (!FloorSpot(floor, Scale(cell, AreaOf(from), AreaOf(floor)), out at)) { Messages.Message("There is nowhere to come down on the sea floor under that spot.", p, MessageTypeDefOf.RejectInput, false); return false; }
                to = floor;
            }
            else
            {
                Map sea = Above(from);
                if (sea == null) { Messages.Message("There is no way up from here.", p, MessageTypeDefOf.RejectInput, false); return false; }
                if (!SeaSpot(sea, Scale(cell, AreaOf(from), AreaOf(sea)), out to, out at)) { Messages.Message("There is no open water over that spot to come up in.", p, MessageTypeDefOf.RejectInput, false); return false; }
            }
            Map was = p.Map; Vector3 wasAt = p.DrawPos;
            bool selected = Find.Selector.IsSelected(p);
            try
            {
                Decks.StepOnto(p, to, at);
            }
            catch (Exception e)
            {
                Log.Error("[Open Seas] diving: moving " + p.LabelShort + " between levels: " + e);
                return false;
            }
            try { if (was != null && !Decks.IsDeck(was) && !Underwater(was)) FleckMaker.WaterSplash(wasAt, was, 1.6f, 4f); } catch { }
            try { if (p.Spawned && !Underwater(p.Map) && !Decks.IsDeck(p.Map)) FleckMaker.WaterSplash(p.DrawPos, p.Map, 1.6f, 4f); } catch { }
            try { if (p.Spawned && p.Position.Fogged(p.Map)) FloodFillerFog.FloodUnfog(p.Position, p.Map); } catch { }
            if (selected && p.Spawned) try { CameraJumper.TryJump(p); } catch { }
            if (!down) try { TickOff.Surfaced(p); }       // SLIP REMEMBERED (CatchBoard.cs)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the slip, surfaced: " + e, 81223910); }
            return true;
        }

        // Nothing to breathe with down there: the reason, or null when the pawn is fit (or nobody can say).
        static string Unfit(Pawn p, bool oceanFloor)
        {
            Init();
            try
            {
                if (oceanFloor && dFit != null)
                {
                    object[] a = { p, null };
                    if ((bool)dFit.Invoke(null, a)) return null;
                    string why = a[1] as string;
                    if (why.NullOrEmpty()) return "no diving gear";
                    return why.CanTranslate() ? why.Translate().ToString() : why;
                }
                if (rBreath != null && (float)rBreath.Invoke(null, new object[] { p }) < 1f) return "cannot breathe water";
            }
            catch { }
            return null;
        }

        // Can this pawn breathe water (by Ocean Overhaul's reckoning)? False when nobody can say.
        public static bool BreathesWater(Pawn p)
        {
            Init();
            try { return p != null && rBreath != null && (float)rBreath.Invoke(null, new object[] { p }) >= 1f; }
            catch { return false; }
        }

        // ---------------------------------------------------------------- who, and from where
        public static bool Diver(Pawn p)
        {
            return p != null && p.Spawned && !p.Dead && !p.Downed && p.Faction == Faction.OfPlayer && p.RaceProps != null && p.RaceProps.Humanlike && !Mover.IsVehicle(p);
        }

        // The sea this pawn could go down into from where it is: it is in the water of a sea, or on a deck floating
        // over it. Null anywhere else (on land, under the sea, on a map with no sea).
        static Map DiveSea(Pawn p)
        {
            if (!Diver(p)) return null;
            Map here = p.Map;
            if (Underwater(here)) return null;
            Map sea = Decks.Root(here);
            if (sea == null || Underwater(sea)) return null;
            IntVec3 under = Decks.SeaPos(p).ToIntVec3();
            if (!under.InBounds(sea) || !Sea.IsSeaWater(under, sea) || !Bands.InSea(sea, under)) return null;
            return sea;
        }

        static bool CanSurface(Pawn p)
        {
            return Diver(p) && Underwater(p.Map) && !Abyss(p.Map) && Above(p.Map) != null;
        }

        // A button pressed with several colonists selected is pressed once for each of them: the first press acts
        // for all of them, the rest of that moment's presses do nothing.
        static int lastPress = -1;
        static bool FirstPress()
        {
            if (Time.frameCount == lastPress) return false;
            lastPress = Time.frameCount;
            return true;
        }

        static List<Pawn> Chosen(Pawn pressed, Predicate<Pawn> fits)
        {
            var list = new List<Pawn>();
            try { foreach (Pawn s in Find.Selector.SelectedPawns) if (fits(s) && !list.Contains(s)) list.Add(s); } catch { }
            if (!list.Contains(pressed) && fits(pressed)) list.Add(pressed);
            return list;
        }

        // ---------------------------------------------------------------- the orders
        // These colonists go down from where each of them is, to that level under this sea (made first if it is not
        // there yet). Asks again when some of them have nothing to breathe with.
        static void Dive(List<Pawn> pawns, Map sea, string kind)
        {
            try { DiveWorld dw = DiveWorld.Get; if (dw != null) dw.DropSpares(); }
            catch (Exception e) { Log.Warning("[Open Seas] diving: " + e.Message); }
            Action go = delegate
            {
                foreach (Pawn p in pawns)
                {
                    if (DiveSea(p) != sea) continue;
                    try { Cross(p, sea, Decks.SeaPos(p).ToIntVec3(), kind); }
                    catch (Exception e) { Log.Error("[Open Seas] diving: " + e); }
                }
            };
            Action checkedGo = go;
            var bad = new List<string>();
            foreach (Pawn p in pawns) { string why = Unfit(p, kind == OceanFloor); if (why != null) bad.Add(p.LabelShort + " (" + why + ")"); }
            if (bad.Count > 0)
            {
                checkedGo = delegate
                {
                    Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation("Not everyone is fit to dive: " + string.Join(", ", bad.ToArray())
                        + ".\n\nWithout a way to breathe they will start to drown as soon as they are under. Dive anyway?", go, true));
                };
            }
            if (Below(sea, kind) != null) { checkedGo(); return; }
            LongEventHandler.QueueLongEvent(delegate
            {
                Map floor = null;
                try { floor = Make(sea, kind); }
                catch (Exception e) { Log.Error("[Open Seas] diving: making the sea floor: " + e); }
                if (floor == null) { Messages.Message("The sea floor under this water could not be made (see the log).", MessageTypeDefOf.RejectInput, false); return; }
                checkedGo();
            }, "Sounding the sea floor", false, null);
        }

        static void Surface(List<Pawn> pawns)
        {
            foreach (Pawn p in pawns)
            {
                if (!CanSurface(p)) continue;
                try { Cross(p, p.Map, p.Position, null); }
                catch (Exception e) { Log.Error("[Open Seas] surfacing: " + e); }
            }
        }

        // ---------------------------------------------------------------- buttons
        static Texture2D downTex, upTex;

        static Texture2D Icon(bool down)
        {
            if (down && downTex != null) return downTex;
            if (!down && upTex != null) return upTex;
            const int n = 64;
            var px = new Color32[n * n];
            Color32 water = new Color32(120, 190, 235, 255), arrow = new Color32(245, 245, 245, 255);
            for (int x = 4; x < n - 4; x++)
            {
                int y = 44 + Mathf.RoundToInt(Mathf.Sin(x * 0.42f) * 3f);
                for (int t = -1; t <= 1; t++) px[(y + t) * n + x] = water;
            }
            for (int y = 10; y <= 54; y++) for (int x = 30; x <= 33; x++) px[y * n + x] = arrow;      // the shaft
            for (int k = 0; k <= 12; k++)
            {
                int y = down ? 10 + k : 54 - k;
                for (int t = 0; t < 4; t++)
                {
                    px[y * n + Mathf.Clamp(31 - k + t, 0, n - 1)] = arrow;
                    px[y * n + Mathf.Clamp(32 + k - t, 0, n - 1)] = arrow;
                }
            }
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, true);
            tex.SetPixels32(px);
            tex.Apply();
            if (down) downTex = tex; else upTex = tex;
            return tex;
        }

        // The one button this pawn has just now, if any: "Surface" under the sea (never in the abyss), "Dive" in the
        // water of a sea or on a deck over it, nothing anywhere else.
        static Command ButtonFor(Pawn p)
        {
            if (!Diver(p)) return null;
            if (Underwater(p.Map))
            {
                if (!CanSurface(p)) return null;
                return new Command_Action
                {
                    defaultLabel = "Surface",
                    defaultDesc = "Swim up to the sea over this spot: onto the deck of one of your ships if one lies there, else into the water.",
                    icon = Icon(false),
                    action = delegate
                    {
                        if (!FirstPress()) return;
                        Surface(Chosen(p, CanSurface));
                    }
                };
            }
            Map sea = DiveSea(p);
            if (sea == null) return null;
            List<string> kinds = Kinds(sea);
            if (kinds.Count == 0) return null;
            return new Command_Action
            {
                defaultLabel = "Dive",
                defaultDesc = "Go down to the sea floor under this spot." + (kinds.Count > 1 ? " Asks which lies below: Ocean Floor's sea floor or Ocean Overhaul's seabed." : ""),
                icon = Icon(true),
                action = delegate
                {
                    if (!FirstPress()) return;
                    Map s = DiveSea(p);
                    if (s == null) return;
                    List<Pawn> who = Chosen(p, delegate(Pawn x) { return DiveSea(x) == s; });
                    List<string> ks = Kinds(s);
                    if (ks.Count == 0 || who.Count == 0) return;
                    if (ks.Count == 1) { Dive(who, s, ks[0]); return; }
                    var opts = new List<FloatMenuOption>();
                    foreach (string kind in ks)
                    {
                        string k = kind;
                        opts.Add(new FloatMenuOption(KindLabel(k) + (Below(s, k) == null ? " (first dive: it is sounded out first)" : ""), delegate { Dive(who, s, k); }));
                    }
                    Find.WindowStack.Add(new FloatMenu(opts));
                }
            };
        }

        // Before it picks a wild animal the game asks the map's world tile how polluted it is. A level under the sea
        // is a pocket map with no world tile, so with Biotech that question throws: the seabed's animals step fails
        // when the level is made, and no fish ever arrive afterwards. On such a map the weight of an animal is
        // worked out here the same way, from the biome alone (no pollution, no coast).
        static bool Commonality_Pre(PawnKindDef __0, IntVec3 __1, Map ___map, ref float __result)
        {
            try
            {
                if (__0 == null || ___map == null || !___map.IsPocketMap || ___map.Tile.Valid) return true;
                if (__0.RaceProps.waterSeeker && !___map.terrainGrid.AnyWaterCells) { __result = 0f; return false; }
                BiomeDef biome = MapGenUtility.BiomeAt(___map, __1);
                float avg = __0.wildGroupSize.Average;
                __result = biome == null || avg <= 0f ? 0f : biome.CommonalityOfAnimal(__0) / avg;
                return false;
            }
            catch (Exception e)
            {
                Log.ErrorOnce("[Open Seas] diving: wild animals on a level under the sea: " + e, 0x0D1BE502);
                __result = 0f;
                return false;
            }
        }

        static IEnumerable<Gizmo> Gizmos_Post(IEnumerable<Gizmo> __result, Pawn __instance)
        {
            foreach (Gizmo g in __result) yield return g;
            Command c = null;
            try { c = ButtonFor(__instance); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] diving button: " + e, 0x0D1BE501); }
            if (c != null) yield return c;
        }
    }

    // Kept for games saved with this job under way (an older build walked the diver to a spot first): go to the
    // spot, then go down or up.
    public class JobDriver_SeaLevel : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            yield return Toils_Goto.GotoCell(TargetIndex.A, PathEndMode.OnCell);
            Toil wait = Toils_General.Wait(45);
            yield return wait;
            Toil go = ToilMaker.MakeToil("OS_SeaLevel");
            go.initAction = delegate { Diving.Cross(pawn, pawn.Map, job.targetA.Cell, null); };
            go.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return go;
        }
    }
}
