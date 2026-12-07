// UNDERWATER DINERS: a sushi bar on the sea floor is visited by the sea's own people.
//
// A bar calls for diners by asking the game for a group of visitors (Building_SushiBar.Invite). Under the sea
// (Deep.Is: a sea floor of Ocean Overhaul or Ocean Floor, or one of this mod's dives) that would bring land
// folk walking in off the map's edge to drown. So there the bar's call comes here instead:
//
//  - Nine parties in ten are of an UNDERWATER PEOPLE: the Tidecommons of Ocean Overhaul (reefkin), the Deepfolk
//    of Ocean Floor (their divers and merfolk), or any other faction that is not hostile and whose name says it
//    lives in the sea. Which, is by chance among those there are.
//  - One in ten (or every one, if no underwater people is on speaking terms) is a party of REGULAR DIVERS: people
//    of an ordinary friendly faction who have come down in diving gear (Ocean Floor's wetsuit and aqualung or
//    diving suit and helmet, when that mod is loaded).
//  - A guest the bar asks for by name's faction (a regular, a critic, a booking) comes from that faction: as
//    themselves if they are sea people, as divers if not.
//  - Every one of them has the hediff OS_GuestAir (Defs/Cooking.xml) and cannot drown while here.
//
// They arrive at the map's edge, in a party of two to five, as visitors (the game's own visiting lord, so they
// behave as any visitors do, are counted by the bar as guests, and leave when the visit is over).
//
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace OpenSeas
{
    public static class UnderwaterGuests
    {
        const float DiverChance = 0.1f;
        static readonly string[] seaWords = { "tidecommons", "deepfolk", "reefkin", "merfolk", "mermaid", "merman", "mermen", "merpeople", "siren", "atlant", "triton", "naga", "undersea", "underwater", "seafolk", "sea folk", "abyssal" };

        public static bool Applies(Map map) { return Deep.Is(map); }

        public static bool IsSeaPeople(Faction f)
        {
            if (f == null || f.def == null) return false;
            string n = ((f.def.defName ?? "") + " " + (f.def.label ?? "") + " " + (f.Name ?? "")).ToLowerInvariant();
            if (f.def.defName != null && (f.def.defName.StartsWith("AC_") || f.def.defName.StartsWith("DP_"))) return true;
            for (int i = 0; i < seaWords.Length; i++) if (n.Contains(seaWords[i])) return true;
            return false;
        }

        static bool Friendly(Faction f)
        {
            return f != null && !f.IsPlayer && !f.defeated && f.def != null && f.def.humanlikeFaction && !f.HostileTo(Faction.OfPlayer);
        }

        // Brings a party to dine. from: whose people were asked for, or null. False if nobody could come.
        public static bool Invite(Building bar, Faction from)
        {
            Map map = bar.Map;
            var sea = new List<Faction>();
            var land = new List<Faction>();
            foreach (Faction f in Find.FactionManager.AllFactionsListForReading)
            {
                if (!Friendly(f)) continue;
                if (IsSeaPeople(f)) sea.Add(f);
                else if (!f.Hidden && !f.temporary) land.Add(f);
            }
            Faction who;
            bool divers;
            if (from != null && Friendly(from)) { who = from; divers = !IsSeaPeople(from); }
            else if (sea.Count > 0 && (land.Count == 0 || !Rand.Chance(DiverChance))) { who = sea.RandomElement(); divers = false; }
            else if (land.Count > 0) { who = land.RandomElement(); divers = true; }
            else return false;

            IntVec3 goal = bar.InteractionCell;
            IntVec3 edge;
            if (!EntryCell(map, goal, out edge)) return false;

            int n = Rand.RangeInclusive(2, 5);
            var party = new List<Pawn>();
            for (int i = 0; i < n; i++)
            {
                Pawn p = null;
                try
                {
                    PawnKindDef kind = KindFor(who);
                    if (kind == null) break;
                    p = PawnGenerator.GeneratePawn(kind, who);
                    if (p == null || p.RaceProps == null || !p.RaceProps.Humanlike) { if (p != null) p.Destroy(DestroyMode.Vanish); continue; }
                    if (divers) Dress(p);
                    Air(p);
                    IntVec3 at = CellFinder.RandomClosewalkCellNear(edge, map, 4);
                    GenSpawn.Spawn(p, at, map);
                    party.Add(p);
                }
                catch (Exception e)
                {
                    Log.ErrorOnce("[Open Seas] a diner for a bar under the sea: " + e, 81223720);
                    if (p != null && !p.Spawned && !p.Destroyed) p.Destroy(DestroyMode.Vanish);
                }
            }
            if (party.Count == 0) return false;
            LordMaker.MakeNewLord(who, new LordJob_VisitColony(who, goal), map, party);
            string people = divers ? "divers of " + who.Name + ", come down in their gear" : who.Name + ", who live down here";
            Messages.Message("A party of " + party.Count + " has come to " + bar.Label + ": " + people + ".", new LookTargets(party[0]), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        static bool EntryCell(Map map, IntVec3 goal, out IntVec3 edge)
        {
            TraverseParms walk = TraverseParms.For(TraverseMode.PassDoors);
            try
            {
                if (RCellFinder.TryFindRandomPawnEntryCell(out edge, map, CellFinder.EdgeRoadChance_Neutral) && map.reachability.CanReach(edge, goal, PathEndMode.OnCell, walk)) return true;
            }
            catch (Exception) { }
            if (CellFinder.TryFindRandomEdgeCellWith(delegate(IntVec3 c) { return c.Standable(map) && !c.Fogged(map) && map.reachability.CanReach(c, goal, PathEndMode.OnCell, walk); }, map, CellFinder.EdgeRoadChance_Neutral, out edge)) return true;
            // a sea floor with no way in from its edge (a walled pocket): they swim down beside the bar
            return CellFinder.TryFindRandomCellNear(goal, map, 18, delegate(IntVec3 c) { return c.Standable(map) && !c.Fogged(map) && !c.Roofed(map) && c.DistanceTo(goal) > 8f && map.reachability.CanReach(c, goal, PathEndMode.OnCell, walk); }, out edge);
        }

        static readonly Dictionary<FactionDef, List<PawnKindDef>> kinds = new Dictionary<FactionDef, List<PawnKindDef>>();

        // An ordinary member of this people: not a fighter out of a raid, if there is anyone else.
        static PawnKindDef KindFor(Faction f)
        {
            List<PawnKindDef> list;
            if (!kinds.TryGetValue(f.def, out list))
            {
                list = new List<PawnKindDef>();
                string[] known = { "AC_Tidecommons_Villager", "AC_Tidecommons_Trader", "AC_Tidecommons_Elder", "AC_Tidecommons_Guard", "DP_Deepfolk_Mer", "DP_Deepfolk_Diver", "DP_Deepfolk_Trader" };
                for (int i = 0; i < known.Length; i++)
                {
                    PawnKindDef k = DefDatabase<PawnKindDef>.GetNamedSilentFail(known[i]);
                    if (k != null && k.defaultFactionDef == f.def) list.Add(k);
                }
                if (list.Count == 0)
                    foreach (PawnKindDef k in DefDatabase<PawnKindDef>.AllDefsListForReading)
                        if (k != null && k.defaultFactionDef == f.def && k.RaceProps != null && k.RaceProps.Humanlike && k.combatPower <= 120f && !k.factionLeader) list.Add(k);
                kinds[f.def] = list;
            }
            if (list.Count > 0) return list.RandomElement();
            return f.RandomPawnKind();
        }

        static void Air(Pawn p)
        {
            HediffDef air = DefDatabase<HediffDef>.GetNamedSilentFail("OS_GuestAir");
            if (air != null && p.health != null && !p.health.hediffSet.HasHediff(air)) p.health.AddHediff(air);
        }

        // Diving gear over what they came in: a wetsuit and aqualung, or a diving suit and helmet.
        static void Dress(Pawn p)
        {
            if (p.apparel == null) return;
            string[][] sets = { new[] { "DP_Wetsuit", "DP_Aqualung" }, new[] { "DP_DivingSuit", "DP_DivingHelmet" } };
            string[] set = sets[Rand.Chance(0.7f) ? 0 : 1];
            for (int i = 0; i < set.Length; i++)
            {
                try
                {
                    ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(set[i]);
                    if (d == null || d.apparel == null || !d.apparel.PawnCanWear(p)) continue;
                    List<Apparel> worn = p.apparel.WornApparel;
                    for (int k = worn.Count - 1; k >= 0; k--)
                        if (!ApparelUtility.CanWearTogether(d, worn[k].def, p.RaceProps.body))
                        {
                            Apparel off = worn[k];
                            p.apparel.Remove(off);
                            if (!off.Destroyed) off.Destroy(DestroyMode.Vanish);
                        }
                    Apparel a = ThingMaker.MakeThing(d, d.MadeFromStuff ? GenStuff.DefaultStuffFor(d) : null) as Apparel;
                    if (a != null) p.apparel.Wear(a, false);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] dressing a diver for the bar: " + e, 81223721); }
            }
        }
    }
}
