// THE ICE FOR THE CHILDREN (13 Dec, backlog 313). On a summer afternoon, when the festival stall's bell would ring
// (Building_SushiBar.IceBell: noon to six, the stall in the yard, shaved ice in reach), if a party of guests has
// children with it within Reach of the stall, the bell rings for them first: a cup of shaved ice each, given free (up
// to MaxCups, as many as there are in reach), joy for each child (ChildJoy), and their parents think the better of
// the bar (reputation +RepRise). That hour nothing is sold. Once a season a bar, with a message. Kept while the game is
// (not saved: at worst a reload gives the children another round). ErrorOnce 81241262 (in SushiBar.cs). Not tested in
// the game.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class BarIceForChildren
    {
        public const float Reach = 25f, ChildJoy = 0.2f, RepRise = 1.5f;
        public const int MaxCups = 4;
        static readonly Dictionary<int, int> rung = new Dictionary<int, int>();          // bar id -> the season it rang for children

        // true if the bell rang for the children this hour (and nothing is to be sold)
        public static bool Ring(Building_SushiBar bar, Thing stall)
        {
            if (bar == null || stall == null || !bar.Spawned) return false;
            int season = GenDate.Year(Find.TickManager.TicksAbs, Find.WorldGrid.LongLatOf(bar.Map.Tile).x) * 4 + BarProgress.SeasonIndex(bar.Map), had;
            if (rung.TryGetValue(bar.thingIDNumber, out had) && had == season) return false;
            List<Pawn> kids = new List<Pawn>();
            IReadOnlyList<Pawn> all = bar.Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count && kids.Count < MaxCups; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || p.Downed || p.RaceProps == null || !p.RaceProps.Humanlike) continue;
                if (p.DevelopmentalStage != DevelopmentalStage.Child || !BarMap.IsGuest(p)) continue;
                if (!p.Position.InHorDistOf(stall.Position, Reach)) continue;
                kids.Add(p);
            }
            if (kids.Count == 0) return false;
            int given = 0;
            for (int i = 0; i < kids.Count; i++)
            {
                Thing ice = bar.InReach(Building_SushiBar.IceName);
                if (ice == null) break;
                Thing one = ice.stackCount > 1 ? ice.SplitOff(1) : ice;
                if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
                Pawn k = kids[i];
                if (k.needs != null && k.needs.joy != null) k.needs.joy.CurLevel = Mathf.Min(1f, k.needs.joy.CurLevel + ChildJoy);
                MoteMaker.ThrowText(k.DrawPos, bar.Map, "*shaved ice!*", new Color(0.75f, 0.9f, 1f), 3f);
                given++;
            }
            if (given == 0) return false;
            rung[bar.thingIDNumber] = season;
            bar.reputation = Mathf.Min(100f, bar.reputation + RepRise);
            Messages.Message("The bell on the festival stall at " + bar.Label + " rang for the children first: " + (given == 1 ? "a cup of shaved ice, given free, to " + kids[0].LabelShort : given + " cups of shaved ice, given free, one each to the children of the party passing") + ". Their parents will remember it, and the bar is thought the better of.", new LookTargets(stall), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }
    }
}
