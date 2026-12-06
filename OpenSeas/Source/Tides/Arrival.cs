// How the aquatic anomalies come: one generic incident per species (only on an ocean or a beach), the shore cell
// they come out of, the waterlocked vault's placement rule, and the dev menu that can summon every one of them.
using System;
using System.Collections.Generic;
using LudeonTK;
using RimWorld;
using Verse;

namespace OpenSeas.Tides
{
    public class TideArrival : IncidentWorker
    {
        public static string SpeciesDefName(IncidentDef def) { return def.defName.Substring(0, def.defName.Length - "_Arrival".Length); }

        // A species' other forms count as the same kind (the Again's adult and its moult, a Crew's suits...).
        static bool SameKind(string defName, string race) { return defName == race || defName.StartsWith(race); }

        protected override bool CanFireNowSub(IncidentParms parms)
        {
            Map map = parms.target as Map;
            if (!base.CanFireNowSub(parms) || map == null || !TideKit.HasSea(map) || map.mapPawns.FreeColonistsSpawnedCount == 0) return false;
            // At most three arrivals at once (counted by group: a shoal or a crew is one arrival), never two of a kind.
            string race = SpeciesDefName(def);
            var groups = new HashSet<int>();
            // One that has gone under for a while (held by a map component, e.g. the Patient Guest) still counts.
            foreach (MapComponent mc in map.components)
            {
                IThingHolder holder = mc as IThingHolder;
                ThingOwner held = holder == null ? null : holder.GetDirectlyHeldThings();
                if (held == null) continue;
                for (int i = 0; i < held.Count; i++) if (held[i] != null && SameKind(held[i].def.defName, race)) return false;
            }
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                TideEntity c = p.TryGetComp<TideEntity>();
                if (c == null) continue;
                if (SameKind(p.def.defName, race)) return false;
                groups.Add(c.groupId >= 0 ? c.groupId : -p.thingIDNumber);
                if (groups.Count >= 3) return false;
            }
            return true;
        }

        protected override bool TryExecuteWorker(IncidentParms parms)
        {
            Map map = parms.target as Map;
            if (map == null || !TideKit.HasSea(map)) return false;
            return Summon(DefDatabase<PawnKindDef>.GetNamedSilentFail(SpeciesDefName(def)), map, IntVec3.Invalid) != null;
        }

        // Brings one anomaly (and the companions its behaviour spawns) out of the water near `near` (or anywhere).
        public static Pawn Summon(PawnKindDef kind, Map map, IntVec3 near)
        {
            if (kind == null || map == null) return null;
            IntVec3 at = near.IsValid ? TideKit.NearestWater(map, near, 40) : Shore(map);
            if (!at.IsValid) at = near.IsValid ? near : Shore(map);
            if (!at.IsValid) return null;
            Pawn p = PawnGenerator.GeneratePawn(kind, null);
            GenSpawn.Spawn(p, at, map);
            TideEntity tide = p.TryGetComp<TideEntity>();
            if (tide == null) return p;
            tide.groupId = TideKit.NewGroup();
            tide.home = at;
            tide.Arrive();
            string text = null;
            LetterDef ld = LetterDefOf.ThreatSmall;
            try { text = tide.Behaviour.ArrivalLetterText(); ld = tide.Behaviour.ArrivalLetterDef(); } catch (Exception e) { Log.Error("[Open Seas] letter: " + e); }
            if (!text.NullOrEmpty()) Find.LetterStack.ReceiveLetter(p.LabelCap, text, ld ?? LetterDefOf.ThreatSmall, p);
            return p;
        }

        // A sea cell next to land (where something can come ashore); failing that, any sea cell.
        public static IntVec3 Shore(Map map)
        {
            IntVec3 picked = IntVec3.Invalid, openWater = IntVec3.Invalid;
            int count = 0, waterCount = 0;
            foreach (IntVec3 c in Bands.SeaRect(map))
            {
                if (!Sea.IsSeaWater(c, map) || !c.Walkable(map) || c.Fogged(map) || c.GetEdifice(map) != null || c.GetFirstPawn(map) != null) continue;
                if (Rand.Range(0, ++waterCount) == 0) openWater = c;
                foreach (IntVec3 step in GenAdj.CardinalDirections)
                {
                    IntVec3 bank = c + step;
                    if (!bank.InBounds(map) || !Bands.InSea(map, bank) || !bank.Standable(map) || bank.GetTerrain(map).IsWater) continue;
                    if (Rand.Range(0, ++count) == 0) picked = c;
                    break;
                }
            }
            return picked.IsValid ? picked : openWater;
        }
    }

    public class WaterVaultPlacement : PlaceWorker
    {
        public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
        {
            CellRect rect = GenAdj.OccupiedRect(loc, rot, checkingDef.Size);
            foreach (IntVec3 c in rect)
                if (!c.InBounds(map) || !Bands.InSea(map, c) || !c.GetTerrain(map).IsWater) return "Every vault cell must be over water.";
            foreach (IntVec3 c in rect.AdjacentCellsCardinal)
                if (c.InBounds(map) && Bands.InSea(map, c) && c.Standable(map)) return true;
            return "Place the vault beside a standable shore or walkway for the keeper.";
        }
    }

    // ------------------------------------------------------------------ dev menu
    public static class TideDebug
    {
        // Extra summons that are not pawns (e.g. the Dead Sea): label -> action on the current map.
        public static readonly List<KeyValuePair<string, Action<Map>>> Extra = new List<KeyValuePair<string, Action<Map>>>();

        [DebugAction("Open Seas", "Summon an aquatic anomaly...", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void SummonMenu()
        {
            var opts = new List<DebugMenuOption>();
            var kinds = new List<PawnKindDef>();
            foreach (PawnKindDef k in DefDatabase<PawnKindDef>.AllDefsListForReading)
                if (k.race != null && k.race.GetCompProperties<TideProperties>() != null) kinds.Add(k);
            kinds.Sort((a, b) => string.Compare(a.label, b.label, StringComparison.OrdinalIgnoreCase));
            foreach (PawnKindDef k in kinds)
            {
                PawnKindDef kind = k;
                string tier = Tier(kind);
                opts.Add(new DebugMenuOption((tier != null ? "[" + tier + "] " : "") + kind.LabelCap, DebugMenuOptionMode.Action,
                    () => TideArrival.Summon(kind, Find.CurrentMap, UI.MouseCell().InBounds(Find.CurrentMap) ? UI.MouseCell() : IntVec3.Invalid)));
            }
            foreach (var e in Extra)
            {
                Action<Map> act = e.Value;
                opts.Add(new DebugMenuOption(e.Key, DebugMenuOptionMode.Action, () => act(Find.CurrentMap)));
            }
            Find.WindowStack.Add(new Dialog_DebugOptionListLister(opts));
        }

        static string Tier(PawnKindDef k)
        {
            foreach (EntityCodexEntryDef e in DefDatabase<EntityCodexEntryDef>.AllDefsListForReading)
                if (e.linkedThings != null && e.linkedThings.Contains(k.race) && e.category != null) return e.category.LabelCap;
            return null;
        }
    }
}
