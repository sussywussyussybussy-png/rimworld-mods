// THE TETHER WINCH (round 1207; the user, 11 Dec: "upgradable forever while costing exponentially more"). A winch
// built on the cesspit's beach (OS_PitTether, Building_PitTether) pays a line down the whirlpool. While the party is
// on a layer the line reaches, every diver is clipped on and comes straight back up without waiting for their breath
// (CesspitDive.WaitLeft asks Holds), and the deep angler's lure cannot draw them off (PitLure). The line starts two
// layers long. A button on the winch, "Lengthen the line", splices on one more layer, paid in steel and cloth from the
// beach map; every layer costs twice the one before (50 steel and 25 cloth for the third, 100 and 50 for the fourth,
// 200 and 100 for the fifth, and so on down the unbottom, for ever). The longest line on the beach counts. Not tested
// in the game. C# 5.
// BY THE WHIRLPOOL (the user, 11 Dec: "only work if it is close to the whirlpool to begin with"). A winch only works
// within Near cells of the whirlpool's middle: it can only be built there (PlaceWorker_PitTether, which draws the ring),
// and one that is somehow further off (built before this) does nothing and says so.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitTether
    {
        public const string Def = "OS_PitTether";
        public const int StartReach = 2, BaseSteel = 50, BaseCloth = 25;
        public const float Near = CesspitWhirl.Radius + 6f;

        // close enough to the whirlpool for its line to go down it
        public static bool ByWhirl(Thing w)
        {
            return w != null && w.Spawned && Cesspit.IsSurface(w.Map) && w.Position.InHorDistOf(CesspitWhirl.Center(w.Map), Near);
        }
        static int cached, cachedAt = -99999;

        // how many layers the longest line on the beach reaches (0 with no winch)
        public static int Reach()
        {
            int now = Find.TickManager == null ? 0 : Find.TickManager.TicksGame;
            if (now - cachedAt < 250 && now >= cachedAt) return cached;
            cachedAt = now;
            cached = 0;
            Map surface = CesspitDiving.Surface();
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Def);
            if (surface == null || def == null) return 0;
            List<Thing> all = surface.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                Building_PitTether w = all[i] as Building_PitTether;
                if (w != null && w.Spawned && PitTether.ByWhirl(w) && w.reach > cached) cached = w.reach;
            }
            return cached;
        }

        public static void Changed() { cachedAt = -99999; }

        // the layer is within the line's reach: every diver on it is clipped on
        public static bool Holds(int depth) { return depth >= 1 && depth <= Reach(); }

        public static bool Holds(Map map) { return Holds(CesspitLayers.DepthOf(map)); }

        // the cost of splicing on the layer after `reach`: twice the one before, for ever (capped so it never overflows)
        public static int Cost(int baseCost, int reach)
        {
            long c = baseCost;
            for (int i = StartReach; i < reach && c < 1000000000L; i++) c *= 2;
            return (int)System.Math.Min(c, 1000000000L);
        }

        public static int OnMap(Map map, string def)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            if (map == null || d == null) return 0;
            int n = 0;
            List<Thing> l = map.listerThings.ThingsOfDef(d);
            for (int i = 0; i < l.Count; i++) if (l[i].Spawned && !l[i].IsForbidden(Faction.OfPlayer)) n += l[i].stackCount;
            return n;
        }

        public static void Take(Map map, string def, int count)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            if (map == null || d == null) return;
            List<Thing> l = new List<Thing>(map.listerThings.ThingsOfDef(d));
            for (int i = 0; i < l.Count && count > 0; i++)
            {
                Thing t = l[i];
                if (!t.Spawned || t.IsForbidden(Faction.OfPlayer)) continue;
                int take = Mathf.Min(count, t.stackCount);
                count -= take;
                if (take >= t.stackCount) t.Destroy(DestroyMode.Vanish);
                else t.SplitOff(take).Destroy(DestroyMode.Vanish);
            }
        }
    }

    public class Building_PitTether : Building
    {
        public int reach = PitTether.StartReach;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref reach, "osTetherReach", PitTether.StartReach);
            if (reach < PitTether.StartReach) reach = PitTether.StartReach;
        }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            PitTether.Changed();
        }

        public override void DeSpawn(DestroyMode mode = DestroyMode.Vanish)
        {
            base.DeSpawn(mode);
            PitTether.Changed();
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            string add = !PitTether.ByWhirl(this) ? "Too far from the whirlpool: its line cannot reach the water there, so it does nothing. Build it by the whirlpool." : "The line reaches down to " + CesspitLayers.Label(reach) + ". Divers on a layer it reaches are clipped on, and come straight up without waiting for their breath.";
            return string.IsNullOrEmpty(s) ? add : s + "\n" + add;
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (Faction != Faction.OfPlayer) yield break;
            int steel = PitTether.Cost(PitTether.BaseSteel, reach), cloth = PitTether.Cost(PitTether.BaseCloth, reach);
            Command_Action c = new Command_Action
            {
                defaultLabel = "Lengthen the line",
                defaultDesc = "Splice on another layer's worth of line, down to " + CesspitLayers.Label(reach + 1) + ". It takes " + steel + " steel and " + cloth
                    + " cloth from this map. Every layer of line costs twice the one before: the deeper it goes, the more there is to hold up.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitTether", false) ?? BaseContent.BadTex,
                action = delegate
                {
                    PitTether.Take(Map, "Steel", steel);
                    PitTether.Take(Map, "Cloth", cloth);
                    reach++;
                    PitTether.Changed();
                    MoteMaker.ThrowText(DrawPos, Map, "*spliced*", 2.5f);
                    Messages.Message("The tether line now reaches " + CesspitLayers.Label(reach) + ".", this, MessageTypeDefOf.PositiveEvent, false);
                }
            };
            int haveS = PitTether.OnMap(Map, "Steel"), haveC = PitTether.OnMap(Map, "Cloth");
            if (!PitTether.ByWhirl(this)) c.Disable("Too far from the whirlpool for its line to go down it.");
            else if (haveS < steel || haveC < cloth)
                c.Disable("Needs " + steel + " steel and " + cloth + " cloth on this map (there are " + haveS + " and " + haveC + ").");
            yield return c;
        }
    }

    // the winch: on the beach, and close to the whirlpool
    public class PlaceWorker_PitTether : PlaceWorker_CesspitBeach
    {
        public override AcceptanceReport AllowsPlacing(BuildableDef checkingDef, IntVec3 loc, Rot4 rot, Map map, Thing thingToIgnore = null, Thing thing = null)
        {
            AcceptanceReport r = base.AllowsPlacing(checkingDef, loc, rot, map, thingToIgnore, thing);
            if (!r.Accepted) return r;
            if (!loc.InHorDistOf(CesspitWhirl.Center(map), PitTether.Near)) return new AcceptanceReport("Too far from the whirlpool: the line has to go straight down it.");
            return true;
        }

        public override void DrawGhost(ThingDef def, IntVec3 center, Rot4 rot, Color ghostCol, Thing thing = null)
        {
            Map m = Find.CurrentMap;
            if (m != null && Cesspit.IsSurface(m)) GenDraw.DrawRadiusRing(CesspitWhirl.Center(m), PitTether.Near);
        }
    }
}
