// THE LUMENFISH TANK (round 1228). A round tank of pit water for the cesspit's beach that takes lumenfish only
// (OS_PitLumenTank, a Building_Storage). The fish in it are kept alive as in a fish tank (their rot held at
// FishTiers.LiveRot below nothing, every rare tick), and while any live lumenfish swim in it the tank glows pale
// cyan with their lights (CompGlower_LumenTank: its ShouldBeLitNow asks for one, and it relights itself when that
// changes). An empty tank is dark. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class CompGlower_LumenTank : CompGlower
    {
        public const string Fish = "Fish_Pit_Lumenfish";
        bool had, looked;

        // a lumenfish, live or not (round 1267: the tank holds live ones)
        static bool Is(ThingDef d)
        {
            if (d == null) return false;
            ThingDef f = LiveFish.IsLive(d) ? LiveFish.FishOf(d) : d;
            return f != null && f.defName == Fish;
        }

        bool HasFish()
        {
            if (!parent.Spawned) return false;
            foreach (IntVec3 c in parent.OccupiedRect())
            {
                List<Thing> here = c.GetThingList(parent.Map);
                for (int i = 0; i < here.Count; i++)
                    if (here[i] != null && Is(here[i].def)) return true;
            }
            return false;
        }

        protected override bool ShouldBeLitNow
        {
            get { return base.ShouldBeLitNow && HasFish(); }
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            try
            {
                if (!parent.Spawned) return;
                bool has = false;
                foreach (IntVec3 c in parent.OccupiedRect())
                {
                    List<Thing> here = c.GetThingList(parent.Map);
                    for (int i = 0; i < here.Count; i++)
                    {
                        Thing t = here[i];
                        if (t == null || !Is(t.def)) continue;
                        has = true;
                        CompRottable rot = t.TryGetComp<CompRottable>();
                        if (rot != null && rot.RotProgress > -FishTiers.LiveRot) rot.RotProgress = -FishTiers.LiveRot;
                    }
                }
                if (!looked || has != had) { looked = true; had = has; UpdateLit(parent.Map); }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lumenfish tank: " + e, 81224454); }
        }

        public override string CompInspectStringExtra()
        {
            return had ? "Lit by the lumenfish swimming in it." : "Dark: no lumenfish in it.";
        }
    }
}
