// The cesspit's features (OS_PitFeatureBase) and its big plants (coral heads, kelp trunks) say what they are when
// selected, not only in the info card (the user, 11 Dec: "nothing has a description or hover bio"). And since every
// feature can now be broken (deconstructed, or attacked) and the fallen star mined, a feature from a save made before
// that gets its hit points (none were saved) and, if its def's class changed (the fallen star is a Mineable now), is
// swapped for a new one of the right class.
using System;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class CompProperties_PitFeatureInfo : CompProperties
    {
        public CompProperties_PitFeatureInfo() { compClass = typeof(CompPitFeatureInfo); }
    }

    public class CompPitFeatureInfo : ThingComp
    {
        public override string CompInspectStringExtra()
        {
            string d = parent.def.description;
            return d.NullOrEmpty() ? null : d.TrimEnd();
        }

        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            if (!respawningAfterLoad) return;
            try
            {
                if (parent.def.useHitPoints && parent.HitPoints <= 0) parent.HitPoints = parent.MaxHitPoints;
                if (parent.def.thingClass != null && parent.GetType() != parent.def.thingClass && parent.def.category == ThingCategory.Building)
                {
                    Thing old = parent;
                    LongEventHandler.ExecuteWhenFinished(delegate
                    {
                        try
                        {
                            if (!old.Spawned) return;
                            Map map = old.Map; IntVec3 at = old.Position; ThingDef def = old.def;
                            old.Destroy(DestroyMode.Vanish);
                            GenSpawn.Spawn(def, at, map);
                        }
                        catch (Exception e) { Log.WarningOnce("[Open Seas] renewing an old cesspit feature: " + e.Message, 81240117); }
                    });
                }
            }
            catch (Exception e) { Log.WarningOnce("[Open Seas] an old cesspit feature: " + e.Message, 81240118); }
        }
    }
}
