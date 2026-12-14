// A CRATE GONE UP (14 Dec, backlog 302). A crate of fireworks (OS_FireworksCrate, now Thing_FireworksCrate) that fire or
// a blast reaches goes off where it lies, at the first touch, before it can burn quietly away: CrateBursts bursts for
// each crate in the stack (at most CrateBurstsMax) scattered over it, the firework sound, and everyone within
// CrateScare cells is stunned for CrateStun ticks; a person among them takes OS_CrateWentUp (-3, a day). The crate is
// gone. If it lay in a sushi bar's reach (StockRadius), that bar's next festival night is talked of as "the one where the
// crate went up": the name rises by CrateTaleFame, once, and a message says so (Building_SushiBar.crateWentUp, saved,
// used in Festival in SushiBar.cs).
// ErrorOnce 81241340 (the crate), 81241341 (the festival). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public class Thing_FireworksCrate : ThingWithComps
    {
        public const int CrateBursts = 3, CrateBurstsMax = 12, CrateStun = 90;
        public const float CrateScare = 3f, CrateTaleFame = 1f;
        bool gone;

        public override void PreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
        {
            base.PreApplyDamage(ref dinfo, out absorbed);
            if (absorbed || gone || !Spawned) return;
            if (dinfo.Def != DamageDefOf.Flame && dinfo.Def != DamageDefOf.Bomb && !this.IsBurning()) return;
            try { GoUp(); absorbed = true; }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a crate gone up: " + e, 81241340); }
        }

        void GoUp()
        {
            gone = true;
            Map map = Map;
            IntVec3 at = Position;
            Vector3 c = DrawPos;
            int n = Mathf.Min(CrateBurstsMax, CrateBursts * Mathf.Max(1, stackCount));
            BarMap bm = BarMap.Of(map);
            for (int k = 0; k < n; k++)
            {
                Vector3 v = c + new Vector3(Rand.Range(-2.5f, 2.5f), 0f, Rand.Range(-1f, 3.5f));
                if (!v.ToIntVec3().InBounds(map)) continue;
                FleckMaker.ThrowLightningGlow(v, map, Rand.Range(1.5f, 3.5f));
                if (bm != null) bm.Burst(v);
            }
            SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Bar_Firework");
            if (s != null) s.PlayOneShot(new TargetInfo(at, map));
            MoteMaker.ThrowText(c + new Vector3(0f, 0f, 1f), map, "*BANG*", new Color(1f, 0.6f, 0.3f), 4f);
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_CrateWentUp");
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            List<Pawn> near = new List<Pawn>();
            for (int i = 0; i < all.Count; i++)
                if (all[i] != null && !all[i].Dead && all[i].Position.InHorDistOf(at, CrateScare)) near.Add(all[i]);
            for (int i = 0; i < near.Count; i++)
            {
                Pawn p = near[i];
                if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(CrateStun, null, false, true);
                if (th != null && p.RaceProps.Humanlike && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(th);
            }
            Building_SushiBar bar = null;
            float best = 999f;
            foreach (Building_SushiBar b in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
            {
                float d = b.Position.DistanceTo(at);
                if (d <= Building_SushiBar.StockRadius && d < best) { best = d; bar = b; }
            }
            if (bar != null) bar.crateWentUp = true;
            Messages.Message("A crate of fireworks caught and went up where it lay: rockets every which way, low over the ground, and everyone near it flat on their face" + (bar != null ? ". They will be talking about it at " + bar.Label + " for a long time." : "."), new LookTargets(at, map), MessageTypeDefOf.NegativeEvent, false);
            Destroy(DestroyMode.Vanish);
        }
    }
}
