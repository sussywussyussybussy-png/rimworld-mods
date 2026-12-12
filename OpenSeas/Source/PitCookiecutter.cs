// COOKIECUTTER MARKS (round 1281). The big creatures of the deep (body size BigHost or more, on layer 8 and below) are
// pitted with round scars where cookiecutter sharks have twisted plugs out of them: most of them come with one to
// four already (OS_PitCookieBite, its severity the number of marks, up to Most), a hint of what lives down there. On a
// layer with cookiecutters, now and then one goes for the nearest big creature (within Reach) and, once beside it,
// takes another plug: one more mark, a little hurt, and a message the first time a diver sees it. The marks are drawn
// over the creature (PitCookieDraw: pale rings, PitCookieScar.png), at places fixed for each creature.
// ErrorOnce 81224498.
// THE SCAR AND THE STORY (round 1630): a colonist who keeps a cookiecutter's scar (OS_CookiecutterScar, PitScars.cs)
// shows it off at home now and then, the way people do (OS_PitCookieScarStory, InteractionWorker_PitCookieScar, a
// social interaction, only off the cesspit's layers): the listener thinks a little better of them for a while
// (OS_PitThought_CookieScarHeard, opinion +5, ten days, once per teller), and the teller enjoys telling it
// (OS_PitThought_CookieScarTold, +2, a day). Someone who has heard it lately is not told again; two who both have
// scars compare them, and both are glad of it. ErrorOnce 81237922.
// Not tested in the game. C# 5.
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

    // THE SCAR AND THE STORY (round 1630): the cookiecutter scar shown off at home
    public class InteractionWorker_PitCookieScar : InteractionWorker
    {
        public const float Weight = 0.04f;      // chitchat is 1, a deep talk about 0.075
        public const string Scar = "OS_CookiecutterScar", Heard = "OS_PitThought_CookieScarHeard", Told = "OS_PitThought_CookieScarTold";
        static HediffDef scar;
        static ThoughtDef heard;

        static bool Has(Pawn p)
        {
            if (scar == null) scar = DefDatabase<HediffDef>.GetNamedSilentFail(Scar);
            return scar != null && p != null && p.health != null && p.health.hediffSet.HasHediff(scar);
        }

        public override float RandomSelectionWeight(Pawn initiator, Pawn recipient)
        {
            try
            {
                if (initiator == null || recipient == null || !Has(initiator) || initiator.Map == null || CesspitLayers.DepthOf(initiator.Map) >= 1) return 0f;
                if (recipient.RaceProps == null || !recipient.RaceProps.Humanlike || recipient.needs == null || recipient.needs.mood == null) return 0f;
                if (heard == null) heard = DefDatabase<ThoughtDef>.GetNamedSilentFail(Heard);
                if (heard == null) return 0f;
                List<Thought_Memory> mems = recipient.needs.mood.thoughts.memories.Memories;
                for (int i = 0; i < mems.Count; i++)
                    if (mems[i].def == heard && mems[i].otherPawn == initiator) return 0f;     // heard it already
                return Weight;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cookiecutter scar story: " + e, 81237922); return 0f; }
        }

        public override void Interacted(Pawn initiator, Pawn recipient, List<RulePackDef> extraSentencePacks, out string letterText, out string letterLabel, out LetterDef letterDef, out LookTargets lookTargets)
        {
            letterText = null; letterLabel = null; letterDef = null; lookTargets = null;
            PitThoughts.Give(initiator, Told);
            if (Has(recipient)) PitThoughts.Give(recipient, Told);       // they have one too, and compare
        }
    }
}
