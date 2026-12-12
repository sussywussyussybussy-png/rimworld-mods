// SILT CLOUDS (round 1177). The cesspit's soft floors (pit silt, dark silt) are fine as flour. Each 250 ticks from PitHunt,
// on any layer: a pawn on silt who is fighting hand to hand, has just been hurt, or is fleeing kicks it up into a cloud
// that hangs and blocks sight a few seconds (the game's own blinding smoke, GasType.BlindSmoke, a little of it), with
// "*silt*" over the first of a look. At most a dozen clouds a look. Not saved. ErrorOnce 81224426.
// LOST IN THE SILT (round 1618). The cloud blinded guns, but the cesspit's hunters hunt by eye at arm's length, and went
// on seeing straight through it. Now:
//  - A diver in a cloud, or a hunter in one, is seen only from SiltSight of the hunter's usual sight (Silted, a seen
//    multiplier in PitHunt's Watch): in a cloud, a hunter has to be all but on top of a diver to spot them.
//  - A hunter already after a diver who is in a cloud more than Lose cells off may lose them, one chance in LoseOdds a
//    look: it gives up the hunt (RecoverFromState), "lost them", and the first time on each layer a message.
//  - "Kick up the silt", a button on a diver standing on silt: they stamp and kick and the floor goes up round them in a
//    thick cloud (Kick radius, KickAmount a cell), and every hunter after them that is further off than Lose loses them
//    there and then. Then their legs need a rest, once every KickRest ticks. Kept for the session only.
// ErrorOnce 81237860 to 81237862. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitSiltCloud
    {
        public const int Amount = 60, Max = 12, Recent = 250;
        public const float SiltSight = 0.2f, Lose = 3f, Kick = 2.5f;
        public const int LoseOdds = 2, KickAmount = 255, KickRest = 2500;
        static readonly Dictionary<int, int> kicked = new Dictionary<int, int>();   // diver -> tick they last kicked it up
        static readonly HashSet<int> told = new HashSet<int>();                     // maps that have had the message

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1 || map.gasGrid == null) return;
            TerrainDef silt = DefDatabase<TerrainDef>.GetNamedSilentFail(CesspitLayers.Silt), dark = DefDatabase<TerrainDef>.GetNamedSilentFail(CesspitLayers.DarkSilt);
            if (silt == null && dark == null) return;
            int now = Find.TickManager.TicksGame, made = 0;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count && made < Max; i++)
            {
                Pawn p = all[i];
                if (p.Dead || !p.Spawned) continue;
                TerrainDef t = p.Position.GetTerrain(map);
                if (t == null || (t != silt && t != dark)) continue;
                bool stir = p.CurJob != null && (p.CurJob.def == JobDefOf.AttackMelee || p.CurJob.def == JobDefOf.Flee);
                if (!stir && p.mindState != null && now - p.mindState.lastHarmTick < Recent && p.mindState.lastHarmTick > 0) stir = true;
                if (!stir) continue;
                map.gasGrid.AddGas(p.Position, GasType.BlindSmoke, Amount);
                if (made == 0 && p.Position.ShouldSpawnMotesAt(map)) MoteMaker.ThrowText(p.DrawPos, map, "*silt*", new Color(0.78f, 0.74f, 0.64f), 2f);
                made++;
            }
            try { LoseThem(map, null, false); }      // lost in the silt (round 1618)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] lost in the silt: " + e, 81237861); }
        }

        // ---------------------------------------------------------------- lost in the silt (round 1618)
        static bool InCloud(IntVec3 c, Map map)
        {
            return map.gasGrid != null && c.InBounds(map) && map.gasGrid.DensityAt(c, GasType.BlindSmoke) > 0;
        }

        // a seen multiplier for PitHunt's Watch: a diver in a cloud, or a hunter in one, is seen only from close by
        public static float Silted(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null || map.gasGrid == null || CesspitLayers.DepthOf(map) < 1) return 1f;
            return InCloud(d.Position, map) || InCloud(f.Position, map) ? SiltSight : 1f;
        }

        static bool Diver(Pawn p)
        {
            return p != null && !p.Dead && p.Spawned && p.Faction == Faction.OfPlayer && p.RaceProps != null && p.RaceProps.Humanlike;
        }

        // hunters after a diver who is in a cloud and further off than Lose give up; only those after `only` if it is given,
        // and every one of them if `sure`, else one chance in LoseOdds each
        static int LoseThem(Map map, Pawn only, bool sure)
        {
            List<Pawn> all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            int lost = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Faction != null || f.MentalState == null || f.MentalStateDef != MentalStateDefOf.ManhunterPermanent) continue;
                Pawn d = f.CurJob == null ? null : f.CurJob.targetA.Thing as Pawn;
                if (!Diver(d) || (only != null && d != only)) continue;
                if (d.Position.InHorDistOf(f.Position, Lose) || !InCloud(d.Position, map)) continue;
                if (!sure && !Rand.Chance(1f / LoseOdds)) continue;
                f.MentalState.RecoverFromState();
                if (f.Spawned && f.Position.ShouldSpawnMotesAt(map)) MoteMaker.ThrowText(f.DrawPos, map, "lost them", new Color(0.78f, 0.74f, 0.64f), 2.5f);
                lost++;
                if (!told.Contains(map.uniqueID))
                {
                    told.Add(map.uniqueID);
                    Messages.Message(d.LabelShort + " went into a cloud of silt, and the " + f.LabelNoCount + " that was after them has lost them in it. It is turning slowly in the murk where they were.",
                        new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            return lost;
        }

        static bool OnSilt(Pawn p)
        {
            TerrainDef t = p.Position.GetTerrain(p.Map);
            return t != null && (t.defName == CesspitLayers.Silt || t.defName == CesspitLayers.DarkSilt);
        }

        // "Kick up the silt", from CesspitDive's colonist buttons
        public static Command Button(Pawn p)
        {
            if (p == null || !p.Spawned || !p.IsColonistPlayerControlled || p.RaceProps == null || !p.RaceProps.Humanlike) return null;
            if (CesspitLayers.DepthOf(p.Map) < 1 || p.Map.gasGrid == null || !OnSilt(p)) return null;
            var c = new Command_Action
            {
                defaultLabel = "Kick up the silt",
                defaultDesc = "Stamp and kick until the silt goes up all round " + p.LabelShort + " in a thick cloud. A hunter in it, or looking into it, can hardly see them, and one already after them from further off loses them.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitSiltKick", false) ?? BaseContent.BadTex,
                action = delegate
                {
                    try { KickUp(p); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] kicking up the silt: " + e, 81237862); }
                }
            };
            int at, now = Find.TickManager.TicksGame;
            if (p.Downed) c.Disable(p.LabelShort + " cannot kick from the floor.");
            else if (kicked.TryGetValue(p.thingIDNumber, out at) && now - at < KickRest)
                c.Disable(p.LabelShort + "'s legs are still heavy from the last time. Again in " + (KickRest - (now - at)).ToStringTicksToPeriod() + ".");
            return c;
        }

        static void KickUp(Pawn p)
        {
            if (!p.Spawned || p.Map.gasGrid == null) return;
            Map map = p.Map;
            kicked[p.thingIDNumber] = Find.TickManager.TicksGame;
            int n = GenRadial.NumCellsInRadius(Kick);
            for (int k = 0; k < n; k++)
            {
                IntVec3 c = p.Position + GenRadial.RadialPattern[k];
                if (!c.InBounds(map) || !c.Walkable(map)) continue;
                map.gasGrid.AddGas(c, GasType.BlindSmoke, KickAmount);
            }
            FleckMaker.ThrowDustPuffThick(p.DrawPos, map, 2f, new Color(0.62f, 0.58f, 0.5f));
            MoteMaker.ThrowText(p.DrawPos, map, "*silt*", new Color(0.78f, 0.74f, 0.64f), 2.5f);
            LoseThem(map, p, true);
        }
    }
}
