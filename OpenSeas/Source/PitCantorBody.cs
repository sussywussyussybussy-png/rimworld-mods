// THE CANTOR'S BODY AND THE GHOSTS OF THE CHOIR (16 Dec; the user: "huge and more akin to the feeder in terms of its pawn
// structure", "ghosts appear on the chairs and they look at the pawn ... until the leviathan is gone and dead").
//  - THE BODY. The Cantor's head is the framework's own pawn (PitLeviathans.cs: r.pawn, its health, its phases, its
//    corpse and dishes). Behind it CantorBody draws a body as long as the choir, every frame, segment by segment along
//    the way the head has gone (the trail): pale ghastly hide stretched over ribs, a pair of hollow bone pipes standing
//    up out of every segment with a violet light down in them, torn fins of membrane down the sides, a ragged fan of
//    bone at the tail. It comes up out of the floor in a coil round the head (CoilUp) and then swims out of it. Along
//    it, every PartEvery-th segment, an invisible CantorPart pawn (OS_PitCantorPart) is somewhere to hit it, like the
//    Feeder's: it takes no harm itself and passes every blow to the head, so the whole body is one great health pool.
//    Parts are not saved: they are cleared and made again after a load (ClearStrayParts).
//  - THE GHOSTS. When the bone organ is played and the hum answers (Cantor.Played), a ghost of the choir appears on
//    every stall of the choir (PitChoirGhost, OS_PitChoirGhost), and every one of them turns to look at whoever played
//    the note, and goes on looking at them, turning as they move, for as long as the Cantor is on the layer. If the
//    one who played is gone (dead, downed, off the layer) they look at whoever the Cantor is after. When it is dead,
//    or gone, they are gone too. They are what the Cantor's requiem is sung from (Cantor.Requiem).
// ErrorOnce 81241798 (the body), 81241799 (the ghosts). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    // somewhere to hit it along its body: every blow goes to the head
    public class CantorPart : Pawn
    {
        public override void PreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
        {
            absorbed = true;
            try
            {
                Pawn head = CantorBody.Head(MapHeld);
                if (head != null && !head.Dead && head.Spawned) head.TakeDamage(dinfo);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a blow on the Cantor's body: " + e, 81241798); }
        }

        public override void Kill(DamageInfo? dinfo, Hediff exactCulprit = null) { }

        public override string GetInspectString()
        {
            Pawn head = CantorBody.Head(MapHeld);
            if (head == null) return "";
            return "The Cantor's body. Every blow on it goes home. Health: " + Mathf.RoundToInt(PitLeviathan.Hp(head) * 100f) + "%";
        }
    }

    public class CantorBody : MapComponent
    {
        public const int Segs = 18, PartEvery = 2;
        public const float SegGap = 2.1f, NeckOff = 3.4f, WidthHead = 6.4f, WidthTail = 2.2f;
        public Pawn summoner;                                         // who played the note: the ghosts look at them
        public bool ghosts;                                           // the ghosts are up on this map
        readonly List<Vector3> trail = new List<Vector3>();          // the neck's way, newest first (not saved)
        readonly List<Pawn> parts = new List<Pawn>();
        public readonly List<Vector3> segPos = new List<Vector3>();   // where each segment is now, neck first (for the coil)
        readonly List<Vector3> segDir = new List<Vector3>();
        bool partsChecked;
        Pawn lastHead;

        static Material segA, segB, tail;
        static readonly Dictionary<int, CantorBody> byMap = new Dictionary<int, CantorBody>();

        public CantorBody(Map map) : base(map) { }

        public static CantorBody For(Map map)
        {
            if (map == null) return null;
            CantorBody s;
            if (byMap.TryGetValue(map.uniqueID, out s) && s.map == map) return s;
            s = map.GetComponent<CantorBody>();
            if (s != null) byMap[map.uniqueID] = s;
            return s;
        }

        public override void ExposeData()
        {
            Scribe_References.Look(ref summoner, "summoner");
            Scribe_Values.Look(ref ghosts, "ghosts");
        }

        // the Cantor's head on this map, up and alive, or null
        public static Pawn Head(Map map)
        {
            if (map == null) return null;
            PitLeviathanRecord r = PitLeviathans.Rec(Cantor.Key_);
            if (r == null || r.pawn == null || r.pawn.Dead || !r.pawn.Spawned || r.pawn.Map != map) return null;
            return r.pawn;
        }

        // who the ghosts look at: whoever played the note while they are here and able; else whoever is nearest the Cantor
        public Pawn Watched()
        {
            if (summoner != null && summoner.Spawned && summoner.Map == map && !summoner.Dead && !summoner.Downed) return summoner;
            Pawn head = Head(map);
            if (head != null) return GrottoBull.Nearest(map, head.DrawPos);
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            return ours.Count > 0 ? ours[0] : null;
        }

        // the Cantor is called or here: the ghosts stay
        public static bool Up()
        {
            PitLeviathanRecord r = PitLeviathans.Rec(Cantor.Key_);
            return r != null && r.slain == 0 && (r.state == PitLeviathanRecord.Omen || r.state == PitLeviathanRecord.Here);
        }

        public override void MapComponentTick()
        {
            try
            {
                int now = Find.TickManager.TicksGame;
                if (!partsChecked) { partsChecked = true; ClearStrayParts(); }
                Pawn head = Head(map);
                if (head == null)
                {
                    if (parts.Count > 0) RemoveParts();
                    trail.Clear(); segPos.Clear(); segDir.Clear(); lastHead = null;
                    if (ghosts && now % 120 == 0 && !Up()) GhostsGone();
                    return;
                }
                if (head != lastHead) { lastHead = head; trail.Clear(); CoilUp(head); }
                Vector3 neck = Neck(head);
                if (trail.Count == 0 || (trail[0] - neck).sqrMagnitude > 0.04f) trail.Insert(0, neck);
                Trim();
                Lay();
                if (parts.Count == 0) MakeParts();
                if (now % 3 == 0) PlaceParts();
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Cantor's body: " + e, 81241798); }
        }

        public static Vector3 Neck(Pawn head)
        {
            Vector3 d = head.Rotation.FacingCell.ToVector3();
            Vector3 v = head.DrawPos - d * NeckOff; v.y = 0f;
            return v;
        }

        // risen: the body lies in a coil round where the head came up, and swims out of it
        void CoilUp(Pawn head)
        {
            Vector3 n = Neck(head);
            Vector3 back = -head.Rotation.FacingCell.ToVector3();
            float a0 = back.AngleFlat();
            float len = Segs * SegGap + 4f, r = 5.5f, got = 0f, a = 0f;
            Vector3 c = n + back * r;
            trail.Add(n);
            while (got < len)
            {
                a += 9f; r += 0.18f;
                Vector3 p = c + Vector3Utility.FromAngleFlat(a0 + 180f + a) * r;
                got += (p - trail[trail.Count - 1]).magnitude;
                trail.Add(p);
            }
        }

        void Trim()
        {
            float need = Segs * SegGap + 4f, got = 0f;
            for (int i = 1; i < trail.Count; i++)
            {
                got += (trail[i] - trail[i - 1]).magnitude;
                if (got > need) { if (i + 1 < trail.Count) trail.RemoveRange(i + 1, trail.Count - (i + 1)); return; }
            }
        }

        // the segments' places along the trail, SegGap apart
        void Lay()
        {
            segPos.Clear(); segDir.Clear();
            if (trail.Count < 2) return;
            int i = 0; float along = 0f, want = SegGap * 0.5f;
            Vector3 a = trail[0], b = trail[1];
            float seg = (b - a).magnitude;
            for (int k = 0; k < Segs; k++)
            {
                while (along + seg < want)
                {
                    along += seg; i++;
                    if (i + 1 >= trail.Count) return;
                    a = trail[i]; b = trail[i + 1]; seg = (b - a).magnitude;
                }
                float t = seg > 0.001f ? (want - along) / seg : 0f;
                Vector3 p = Vector3.Lerp(a, b, t);
                Vector3 d = a - b; d.y = 0f;
                segPos.Add(p);
                segDir.Add(d.sqrMagnitude > 0.0001f ? d.normalized : Vector3.forward);
                want += SegGap;
            }
        }

        // ------------------------------------------------------------------ somewhere to hit it
        void MakeParts()
        {
            PawnKindDef k = DefDatabase<PawnKindDef>.GetNamedSilentFail("OS_PitCantorPart");
            if (k == null) { Log.ErrorOnce("[Open Seas] the Cantor's body has no pawn kind (OS_PitCantorPart): it can only be hit at the head.", 81241798); return; }
            for (int i = PartEvery - 1; i < Segs; i += PartEvery) parts.Add(PawnGenerator.GeneratePawn(k, null));
        }

        void RemoveParts()
        {
            foreach (Pawn p in parts) Discard(p);
            parts.Clear();
        }

        static void Discard(Pawn p)
        {
            if (p == null || p.Destroyed) return;
            if (p.Spawned) p.DeSpawn(DestroyMode.Vanish);
            if (!p.Destroyed) p.Destroy(DestroyMode.Vanish);
        }

        void ClearStrayParts()
        {
            var stray = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned) if (p is CantorPart) stray.Add(p);
            foreach (Pawn p in stray) Discard(p);
        }

        static MentalStateDef wrath;

        void PlaceParts()
        {
            if (wrath == null) wrath = DefDatabase<MentalStateDef>.GetNamedSilentFail("OS_LeviathanWrath") ?? MentalStateDefOf.Manhunter;
            for (int k = 0; k < parts.Count; k++)
            {
                Pawn p = parts[k];
                if (p == null || p.Destroyed) continue;
                int s = PartEvery - 1 + k * PartEvery;
                if (s >= segPos.Count) { if (p.Spawned) p.DeSpawn(DestroyMode.Vanish); continue; }
                IntVec3 c = segPos[s].ToIntVec3();
                if (!c.InBounds(map)) { if (p.Spawned) p.DeSpawn(DestroyMode.Vanish); continue; }
                if (!p.Spawned) GenSpawn.Spawn(p, c, map);
                else if (p.Position != c) { if (p.pather != null) p.pather.StopDead(); p.Position = c; }
                if (p.mindState != null && p.MentalStateDef != wrath) p.mindState.mentalStateHandler.TryStartMentalState(wrath, null, true, true, false, null, true, false, false);
                if (Find.TickManager.TicksGame % 120 == 7 && p.health != null && p.health.hediffSet.hediffs.Count > 0) p.health.RemoveAllHediffs();
            }
        }

        // ------------------------------------------------------------------ the ghosts
        public void GhostsUp(Pawn by)
        {
            summoner = by;
            ghosts = true;
            ThingDef gd = DefDatabase<ThingDef>.GetNamedSilentFail(PitChoirGhost.Def);
            if (gd == null) return;
            foreach (ThingDef sd in StallDefs())
            {
                List<Thing> stalls = map.listerThings.ThingsOfDef(sd);
                for (int i = 0; i < stalls.Count; i++)
                {
                    Thing st = stalls[i];
                    if (!st.Spawned) continue;
                    bool taken = false;
                    List<Thing> here = st.Position.GetThingList(map);
                    for (int j = 0; j < here.Count; j++) if (here[j].def == gd) { taken = true; break; }
                    if (taken) continue;
                    GenSpawn.Spawn(ThingMaker.MakeThing(gd), st.Position, map);
                }
            }
        }

        public void GhostsGone()
        {
            ghosts = false;
            summoner = null;
            ThingDef gd = DefDatabase<ThingDef>.GetNamedSilentFail(PitChoirGhost.Def);
            if (gd == null) return;
            List<Thing> all = new List<Thing>(map.listerThings.ThingsOfDef(gd));
            for (int i = 0; i < all.Count; i++)
            {
                if (i % 9 == 0) MoteMaker.ThrowText(all[i].DrawPos + new Vector3(0f, 0f, 0.6f), map, "*gone*", new Color(0.8f, 0.85f, 1f), 2.5f);
                all[i].Destroy(DestroyMode.Vanish);
            }
        }

        public List<Thing> Ghosts()
        {
            ThingDef gd = DefDatabase<ThingDef>.GetNamedSilentFail(PitChoirGhost.Def);
            return gd == null ? new List<Thing>() : map.listerThings.ThingsOfDef(gd);
        }

        static List<ThingDef> stallDefs;
        static List<ThingDef> StallDefs()
        {
            if (stallDefs != null) return stallDefs;
            stallDefs = new List<ThingDef>();
            foreach (string n in new[] { "OS_PitFeature_ChoirStall", "OS_PitFeature_ChoirStallLit" })
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(n);
                if (d != null) stallDefs.Add(d);
            }
            return stallDefs;
        }

        // the candles are lit: night in the choir (PitNightShift has put the lit stalls out)
        public static bool CandlesLit(Map map)
        {
            ThingDef lit = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFeature_ChoirStallLit"), dark = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFeature_ChoirStall");
            if (map == null || lit == null) return false;
            int l = map.listerThings.ThingsOfDef(lit).Count, d = dark == null ? 0 : map.listerThings.ThingsOfDef(dark).Count;
            return l > 0 && l >= d;
        }

        // ------------------------------------------------------------------ drawn every frame
        public override void MapComponentUpdate()
        {
            if (segPos.Count == 0 || map != Find.CurrentMap) return;
            try
            {
                if (segA == null)
                {
                    segA = MaterialPool.MatFrom("OpenSeas/Cesspit/Cantor/CantorSegA", ShaderDatabase.Transparent);
                    segB = MaterialPool.MatFrom("OpenSeas/Cesspit/Cantor/CantorSegB", ShaderDatabase.Transparent);
                    tail = MaterialPool.MatFrom("OpenSeas/Cesspit/Cantor/CantorTail", ShaderDatabase.Transparent);
                }
                float y = AltitudeLayer.Pawn.AltitudeFor() - 0.04f;
                for (int k = segPos.Count - 1; k >= 0; k--)
                {
                    float t = k / (float)(Segs - 1);
                    float w = Mathf.Lerp(WidthHead, WidthTail, t);
                    bool last = k == Segs - 1;
                    float len = last ? w * 1.6f : SegGap * 1.75f;
                    Vector3 pos = segPos[k] + (last ? -segDir[k] * len * 0.3f : Vector3.zero);
                    pos.y = y - k * 0.0004f;
                    Quaternion q = Quaternion.AngleAxis(segDir[k].AngleFlat() - 90f, Vector3.up);
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(pos, q, new Vector3(len, 1f, last ? w * 1.5f : w)), last ? tail : (k % 2 == 0 ? segA : segB), 0);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the Cantor's body: " + e, 81241798); }
        }
    }

    // a ghost of the choir on a stall, looking at whoever played the note (round 16 Dec)
    public class PitChoirGhost : ThingWithComps
    {
        public const string Def = "OS_PitChoirGhost";

        protected override void Tick()
        {
            base.Tick();
            if (!Spawned || !this.IsHashIntervalTick(20)) return;
            try
            {
                CantorBody b = CantorBody.For(Map);
                if (b == null || !CantorBody.Up()) { Destroy(DestroyMode.Vanish); return; }
                Pawn w = b.Watched();
                if (w == null) return;
                Vector3 d = w.DrawPos - DrawPos; d.y = 0f;
                if (d.sqrMagnitude < 0.01f) return;
                Rot4 r = Rot4.FromAngleFlat(d.AngleFlat());
                if (r != Rotation) Rotation = r;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a ghost of the choir: " + e, 81241799); }
        }

        public override string GetInspectString()
        {
            CantorBody b = Spawned ? CantorBody.For(Map) : null;
            Pawn w = b != null ? b.Watched() : null;
            return w != null ? "It is looking at " + w.LabelShort + "." : "";
        }
    }
}
