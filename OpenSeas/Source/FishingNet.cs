// A fishing net, rigged at a ship's rail (Fishing\Defs\FishingNet.xml).
// It is built on a ship's deck at its edge, facing in; the net itself hangs over the side behind it and trails in the
// water a few cells off the hull (its picture is drawn there: Textures\OpenSeas\Fishing\Net_*.png).
// It holds what it catches (up to Capacity fish) until the crew haul it in: by its "Haul in" button on a map, by the
// caravan's "Haul in the nets", or by the crew on their own when it is full (ShipFishing). Torn by use (it loses a
// little condition on every stretch of sea it is dragged through), it catches less; repaired, it catches fully again.
// C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Building_FishingNet : Building
    {
        public const int Capacity = 50;
        List<ThingDef> defs = new List<ThingDef>();
        List<int> counts = new List<int>();

        public int Count { get { int n = 0; for (int i = 0; i < counts.Count; i++) n += counts[i]; return n; } }
        public bool Full { get { return Count >= Capacity; } }
        public float Condition { get { return MaxHitPoints <= 0 ? 1f : HitPoints / (float)MaxHitPoints; } }

        // Into the net, as much as it still holds; how many went in.
        public int Put(ThingDef d, int n)
        {
            if (d == null || n <= 0) return 0;
            n = Math.Min(n, Capacity - Count);
            if (n <= 0) return 0;
            int i = defs.IndexOf(d);
            if (i < 0) { defs.Add(d); counts.Add(n); }
            else counts[i] += n;
            return n;
        }

        // Everything out of the net, as stacks.
        public List<Thing> TakeAll()
        {
            var list = new List<Thing>();
            for (int i = 0; i < defs.Count; i++)
            {
                ThingDef d = defs[i];
                int left = counts[i];
                while (d != null && left > 0)
                {
                    Thing t = ThingMaker.MakeThing(d);
                    t.stackCount = Math.Min(left, Math.Max(1, d.stackLimit));
                    left -= t.stackCount;
                    list.Add(t);
                }
            }
            defs.Clear(); counts.Clear();
            return list;
        }

        public string Contents()
        {
            if (Count == 0) return "empty";
            var parts = new List<string>();
            for (int i = 0; i < defs.Count; i++) if (defs[i] != null && counts[i] > 0) parts.Add(counts[i] + " " + defs[i].label);
            return string.Join(", ", parts.ToArray());
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref defs, "catchDefs", LookMode.Def);
            Scribe_Collections.Look(ref counts, "catchCounts", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (defs == null) defs = new List<ThingDef>();
                if (counts == null) counts = new List<int>();
                while (counts.Count < defs.Count) counts.Add(0);
                while (defs.Count < counts.Count) defs.Add(null);
                for (int i = defs.Count - 1; i >= 0; i--) if (defs[i] == null) { defs.RemoveAt(i); counts.RemoveAt(i); }
            }
        }

        public override string GetInspectString()
        {
            var sb = new StringBuilder();
            string b = base.GetInspectString();
            if (!b.NullOrEmpty()) sb.AppendLine(b);
            sb.Append("In the net: " + Count + " / " + Capacity + (Count > 0 ? " (" + Contents() + ")" : ""));
            if (Condition < 0.5f) sb.Append("\nTorn: it catches less until it is repaired.");
            return sb.ToString();
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (Faction != Faction.OfPlayer) yield break;
            Command_Action haul = new Command_Action
            {
                defaultLabel = "Haul in",
                defaultDesc = "Haul the net in and lay its catch on the deck beside it.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Fishing/HaulNets", false) ?? BaseContent.BadTex,
                action = delegate { Empty(); }
            };
            if (Count == 0) haul.Disable("The net is empty.");
            yield return haul;
        }

        // Its catch onto the deck beside it.
        public void Empty()
        {
            if (!Spawned) return;
            foreach (Thing t in TakeAll())
                if (!GenPlace.TryPlaceThing(t, Position, Map, ThingPlaceMode.Near)) t.Destroy();
        }

        public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
        {
            try { if (Spawned && Count > 0) Empty(); } catch { }
            base.Destroy(mode);
        }
    }

    // At the rail: the cell behind it (the way it faces, reversed) is off the deck - outside the ship's map, or a cell of
    // it that is not the ship (Vehicle Map Framework leaves those impassable) - and not a wall.
    public class PlaceWorker_FishingNet : PlaceWorker
    {
        public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
        {
            if (!Decks.IsDeck(map))
            {
                // Over a ship seen from the sea, Vehicle Map Framework hands a build order to the deck only where the
                // cursor is on a tile of the deck that can be walked; over the hull's rim, its bow or its built-in
                // structure the order stays on the sea. That case gets its own answer (and its own line in the log).
                bool hull = false;
                try
                {
                    if (map != null && loc.InBounds(map))
                    {
                        List<Thing> under = map.thingGrid.ThingsListAtFast(loc);
                        for (int i = 0; i < under.Count; i++) if (Mover.IsVehicle(under[i])) { hull = true; break; }
                    }
                }
                catch { hull = false; }
                if (map != null)
                    Log.WarningOnce("[Open Seas] fishing net refused: map " + map.uniqueID + " (" + map.Size.x + "x" + map.Size.z + ", parent " + (map.Parent == null ? "none" : map.Parent.GetType().FullName) + ") is not a ship's deck; deck framework ready: " + Decks.Ready
                        + (hull ? "; a ship is under the spot " + loc + ", but that tile is its hull, not a tile of its deck" : "; no ship under the spot " + loc), (0x5A1B2C31 ^ map.uniqueID) + (hull ? 7919 : 0));
                if (hull) return "That spot is the ship's hull, not its deck: rig the net on the outermost deck tile, facing in.";
                return "Must be rigged on a ship's deck.";
            }
            // A deck stacked into levels (As Above, So Below) has map beyond the ship's own level: a cell there is off
            // the ship too, whatever lies on it.
            IntVec3 outside = loc - rot.FacingCell;
            if (outside.InBounds(map) && Decks.On(map, outside) && (outside.Walkable(map) || outside.GetEdifice(map) != null))
                return "Must stand at the ship's side, facing in: the net hangs over the side behind it.";
            return true;
        }
    }
}
