// COOKIECUTTER MARKS (round 1281). The big creatures of the deep (body size BigHost or more, on layer 8 and below) are
// pitted with round scars where cookiecutter sharks have twisted plugs out of them: most of them come with one to
// four already (OS_PitCookieBite, its severity the number of marks, up to Most), a hint of what lives down there. On a
// layer with cookiecutters, now and then one goes for the nearest big creature (within Reach) and, once beside it,
// takes another plug: one more mark, a little hurt, and a message the first time a diver sees it. The marks are drawn
// over the creature (PitCookieDraw: pale rings, PitCookieScar.png), at places fixed for each creature.
// ErrorOnce 81224498. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitCookiecutter
    {
        public const string Shark = "Fish_Pit_Cookiecutter", Bite = "OS_PitCookieBite";
        public const float BigHost = 2.5f, Reach = 20f, GoChance = 0.08f, ScarredChance = 0.6f;
        public const int Most = 8, DeepFrom = 8;
        static readonly HashSet<int> looked = new HashSet<int>();       // creatures already given their old marks (not saved; the hediff is)
        static bool told;

        public static void Tick(Map map)
        {
            if (CesspitLayers.DepthOf(map) < 1) return;
            HediffDef bite = DefDatabase<HediffDef>.GetNamedSilentFail(Bite);
            if (bite == null) return;
            bool deep = CesspitLayers.DepthOf(map) >= DeepFrom;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            var hosts = new List<Pawn>();
            var sharks = new List<FishPawn>();
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Fish == null) continue;
                if (f.Fish.defName == Shark) { if (!f.Downed && f.Faction == null) sharks.Add(f); continue; }
                if (f.BodySize < BigHost) continue;
                hosts.Add(f);
                if (deep && looked.Add(f.thingIDNumber) && Rand.Chance(ScarredChance) && f.health.hediffSet.GetFirstHediffOfDef(bite) == null)
                {
                    Hediff h = HediffMaker.MakeHediff(bite, f);
                    h.Severity = Rand.RangeInclusive(1, 4);
                    f.health.AddHediff(h);
                }
            }
            if (hosts.Count == 0) return;
            for (int i = 0; i < sharks.Count; i++)
            {
                FishPawn s = sharks[i];
                Pawn host = null;
                float best = Reach * Reach;
                for (int k = 0; k < hosts.Count; k++)
                {
                    float d = (hosts[k].Position - s.Position).LengthHorizontalSquared;
                    if (d < best) { best = d; host = hosts[k]; }
                }
                if (host == null) continue;
                if (s.Position.AdjacentTo8WayOrInside(host.Position) || best <= 4f) { Plug(s, host, bite); continue; }
                if (s.CurJobDef == JobDefOf.Goto || !Rand.Chance(GoChance)) continue;
                Job j = JobMaker.MakeJob(JobDefOf.Goto, host.Position);
                j.locomotionUrgency = LocomotionUrgency.Jog;
                j.expiryInterval = 600;
                s.jobs.StartJob(j, JobCondition.InterruptForced);
            }
        }

        static void Plug(FishPawn s, Pawn host, HediffDef bite)
        {
            if (!Rand.Chance(0.5f)) return;
            Hediff h = host.health.hediffSet.GetFirstHediffOfDef(bite);
            if (h == null) { h = HediffMaker.MakeHediff(bite, host); h.Severity = 1f; host.health.AddHediff(h); }
            else if (h.Severity < Most) h.Severity += 1f;
            else return;
            host.TakeDamage(new DamageInfo(DamageDefOf.Bite, 2f, 0f, -1f, s));
            try { FleckMaker.ThrowDustPuffThick(host.DrawPos, host.Map, 0.8f, new Color(0.6f, 0.1f, 0.1f, 0.6f)); } catch (Exception) { }
            if (told) return;
            foreach (Pawn p in host.Map.mapPawns.FreeColonistsSpawned)
                if (p.Position.InHorDistOf(host.Position, 15f))
                {
                    told = true;
                    Messages.Message("A cookiecutter shark has fastened on to the " + host.LabelNoCount + ", turned once, and let go with a round plug of it. That is what all those round scars are.",
                        new LookTargets(host), MessageTypeDefOf.NeutralEvent, false);
                    break;
                }
        }
    }

    // the marks, drawn over the creature
    public class PitCookieDraw : MapComponent
    {
        static HediffDef bite;
        static Material mat;
        static bool looked;

        public PitCookieDraw(Map map) : base(map) { }

        public override void MapComponentUpdate()
        {
            if (Find.CurrentMap != map || CesspitLayers.DepthOf(map) < 1) return;
            if (!looked)
            {
                looked = true;
                bite = DefDatabase<HediffDef>.GetNamedSilentFail(PitCookiecutter.Bite);
                if (ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitCookieScar", false) != null) mat = MaterialPool.MatFrom("OpenSeas/Cesspit/PitCookieScar", ShaderDatabase.Transparent);
            }
            if (bite == null || mat == null) return;
            CellRect view = Find.CameraDriver.CurrentViewRect.ExpandedBy(3);
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.BodySize < PitCookiecutter.BigHost || !view.Contains(f.Position)) continue;
                try { Draw(f); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing cookiecutter marks: " + e, 81224498); }
            }
        }

        static void Draw(FishPawn f)
        {
            Hediff h = f.health.hediffSet.GetFirstHediffOfDef(bite);
            if (h == null) return;
            int n = Mathf.Clamp(Mathf.RoundToInt(h.Severity), 1, PitCookiecutter.Most);
            PawnKindLifeStage ls = f.ageTracker != null ? f.ageTracker.CurKindLifeStage : null;
            Vector2 size = ls != null && ls.bodyGraphicData != null ? ls.bodyGraphicData.drawSize : new Vector2(2f, 2f);
            bool side = f.Rotation == Rot4.East || f.Rotation == Rot4.West;
            float rx = (side ? size.x : size.y) * 0.2f, rz = (side ? size.y : size.x) * 0.05f;     // over the middle of the body
            Vector3 mid = f.DrawPos;
            mid.y = AltitudeLayer.MetaOverlays.AltitudeFor() - 0.1f;
            Rand.PushState(f.thingIDNumber);
            try
            {
                for (int i = 0; i < n; i++)
                {
                    float u = Rand.Range(-1f, 1f), v = Rand.Range(-1f, 1f), s = Rand.Range(0.16f, 0.24f) * Mathf.Sqrt(f.BodySize / PitCookiecutter.BigHost);
                    Vector3 at = side ? new Vector3(mid.x + u * rx, mid.y + i * 0.0005f, mid.z + v * rz) : new Vector3(mid.x + v * rz, mid.y + i * 0.0005f, mid.z + u * rx);
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, Quaternion.identity, new Vector3(s, 1f, s)), mat, 0);
                }
            }
            finally { Rand.PopState(); }
        }
    }
}
