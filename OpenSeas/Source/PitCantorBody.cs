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
//    or gone, they are gone too. They sing streams of the Cantor's hymn at the divers (CantorHell.Choir).
//  - THE LOOK (15 Dec; the user, of the first version: "it looks really fucking stupid"). The head pawn's own picture is
//    blank (FishKinds: Fish_Pit_Cantor) and the whole beast is drawn here from art_cantor_paint.py's textures: the skull
//    turned to the way it is really heading (heading, turned smoothly, not the pawn's four Rot4 facings, which tore the
//    neck off the body on a diagonal), and the body as ONE continuous strip of hide and ribs down the trail, swaying, its
//    torn fins under it, a row of bone pipes leaning back down its spine with violet light in their mouths, the bone fan
//    of the tail. The sockets and the pipes glow and pulse. A dead Cantor's skull is drawn on its corpse.
//  - THE GHOSTS SIT DOWN AS THE ORGAN IS PLAYED (15 Dec, the user): GhostsRising, from the back of the choir to the
//    stalls nearest the player, while the note is played (Playing); if the player stops before the end they go.
// ErrorOnce 81241798 (the body), 81241799 (the ghosts). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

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
        public const float SegGap = 2.1f, NeckOff = 4.4f;
        public const float HeadLen = 13f, HeadWide = 8.125f, BodyTile = 4.5f, TailSize = 4.6f;
        public Pawn summoner;                                         // who played the note: the ghosts look at them
        public bool ghosts;                                           // the ghosts are up on this map
        readonly List<Vector3> trail = new List<Vector3>();          // the neck's way, newest first (not saved)
        readonly List<Pawn> parts = new List<Pawn>();
        public readonly List<Vector3> segPos = new List<Vector3>();   // where each segment is now, neck first (for the coil)
        readonly List<Vector3> segDir = new List<Vector3>();
        bool partsChecked;
        Pawn lastHead;
        Vector3 heading = Vector3.right, lastHeadPos;               // the way the head is really turned (not saved)
        Vector3 glide;                                                // where the head is drawn: eased after the pawn, so it swims, not steps (15 Dec)
        float thrash, wave;                                           // how hard it is thrashing, and the swimming wave's phase
        public int playingUntil = -1;                                 // the organ is being played (GhostsRising)
        public float GhostFrac;                                       // how many of the stalls have their ghost
        List<Thing> stallOrder;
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
                if (now % 10 == 0) WatchOrgan(now);
                Rumble(now);
                Pawn head = Head(map);
                if (head == null)
                {
                    if (parts.Count > 0) RemoveParts();
                    trail.Clear(); segPos.Clear(); segDir.Clear(); lastHead = null;
                    if (ghosts && now % 120 == 0 && !Up() && !Playing) GhostsGone();
                    return;
                }
                if (head != lastHead)
                {
                    lastHead = head; trail.Clear();
                    heading = head.Rotation.FacingCell.ToVector3(); heading.y = 0f;
                    glide = head.DrawPos; glide.y = 0f;
                    lastHeadPos = glide;
                    if (NearEdge(head.Position)) SwimIn(head); else CoilUp(head);
                }
                Vector3 hp0 = head.DrawPos; hp0.y = 0f;
                glide += (hp0 - glide) * 0.14f;
                Turn(head);
                Vector3 neck = Neck(head);
                if (trail.Count == 0 || (trail[0] - neck).sqrMagnitude > 0.04f) trail.Insert(0, neck);
                Trim();
                Lay();
                if (parts.Count == 0) MakeParts();
                if (now % 3 == 0) PlaceParts();
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Cantor's body: " + e, 81241798); }
        }

        Vector3 Neck(Pawn head)
        {
            Vector3 v = glide - heading * NeckOff; v.y = 0f;
            return v;
        }

        bool NearEdge(IntVec3 c) { return c.x < 8 || c.z < 8 || c.x >= map.Size.x - 8 || c.z >= map.Size.z - 8; }

        // come up at the edge: it swims in from beyond it, the body trailing out straight behind (15 Dec)
        void SwimIn(Pawn head)
        {
            Vector3 centre = map.Center.ToVector3Shifted();
            ThingDef od = DefDatabase<ThingDef>.GetNamedSilentFail(Cantor.OrganDef);
            List<Thing> os = od == null ? null : map.listerThings.ThingsOfDef(od);
            if (os != null && os.Count > 0) centre = os[0].DrawPos;
            Vector3 d = centre - glide; d.y = 0f;
            heading = d.sqrMagnitude > 0.01f ? d.normalized : Vector3.right;
            Vector3 n = Neck(head);
            float len = Segs * SegGap + 4f;
            for (float t = 0f; t <= len; t += 0.5f) trail.Add(n - heading * t);
        }

        // THE RUMBLING (15 Dec): the note is done and the floor shakes for ComeTicks, harder and harder; then it comes
        void Rumble(int now)
        {
            PitLeviathanRecord r = PitLeviathans.Rec(Cantor.Key_);
            if (r == null || r.state != PitLeviathanRecord.Omen || r.slain > 0 || !Cantor.InChoir(map)) return;
            int left = r.omenTick + PitLeviathan.OmenTicks - now;
            if (left <= 0) { Cantor.Arrive(map, r); return; }
            if (left > Cantor.ComeTicks) return;
            float k = 1f - left / (float)Cantor.ComeTicks;
            if (now % 12 == 0)
            {
                if (Find.CurrentMap == map) Find.CameraDriver.shaker.DoShake(Mathf.Lerp(0.5f, 2.4f, k));
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < 3 + (int)(k * 7); i++)
                {
                    IntVec3 c = ours.Count > 0 ? ours.RandomElement().Position + IntVec3.FromVector3(Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(1f, 22f)) : CellFinder.RandomCell(map);
                    if (c.InBounds(map)) FleckMaker.ThrowDustPuffThick(c.ToVector3Shifted(), map, Rand.Range(1.2f, 2.6f + k * 2f), new Color(0.82f, 0.78f, 0.68f));
                }
            }
            if (now % 100 == 0)
            {
                List<Thing> gs = Ghosts();
                string[] says = { "*rumbling*", "*the floor shakes*", "*something is coming up*", "*the stalls rattle*" };
                if (gs.Count > 0) MoteMaker.ThrowText(gs.RandomElement().DrawPos + new Vector3(0f, 0f, 0.8f), map, says[Rand.Range(0, says.Length)], new Color(0.9f, 0.82f, 0.7f), 3f);
            }
        }

        // the head turns the way it is going; standing, it turns slowly to whoever is nearest
        void Turn(Pawn head)
        {
            Vector3 hp = glide;
            Vector3 mv = hp - lastHeadPos; lastHeadPos = hp;
            bool moving = mv.sqrMagnitude > 0.0001f && mv.sqrMagnitude < 4f;
            // the faster it goes the harder it thrashes, and the quicker the wave runs down it
            thrash = Mathf.Lerp(thrash, Mathf.Clamp01(mv.magnitude * 9f), 0.05f);
            wave += (2.0f + 3.5f * thrash) / 60f;
            Vector3 want = heading;
            if (moving) want = mv.normalized;
            else
            {
                Pawn t = GrottoBull.Nearest(map, head.DrawPos);
                if (t != null) { want = t.DrawPos - head.DrawPos; want.y = 0f; }
                if (want.sqrMagnitude < 0.01f) want = heading;
                want.Normalize();
            }
            heading = Vector3.RotateTowards(heading, want, (moving ? 3f : 1.2f) * Mathf.Deg2Rad, 0f);
            heading.y = 0f;
            if (heading.sqrMagnitude < 0.0001f) heading = Vector3.right;
            heading.Normalize();
            lastHeading = heading;
        }

        // risen: the body lies in a coil round where the head came up, and swims out of it
        void CoilUp(Pawn head)
        {
            Vector3 n = Neck(head);
            Vector3 back = -heading;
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
        public bool Playing { get { return Find.TickManager.TicksGame <= playingUntil; } }
        int playStart = -1;
        Pawn player;

        // someone sitting at the bone organ playing the note (JobDriver_PitPlayBoneOrgan): the stalls fill as it plays.
        // Watched from here, because the organ toil's own tick never ran in the game (15 Dec, the user: "Ghosts still
        // dont appear mid-organ play").
        void WatchOrgan(int now)
        {
            Pawn who = null; Thing organ = null;
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && who == null; i++)
            {
                Pawn p = ours[i];
                Job j = p.CurJob;
                if (j == null || j.def == null || j.def.defName != Cantor.PlayJob) continue;
                Thing o = j.targetA.Thing;
                if (o == null || !o.Spawned || (p.pather != null && p.pather.Moving)) continue;
                if (!o.OccupiedRect().ExpandedBy(1).Contains(p.Position)) continue;
                who = p; organ = o;
            }
            if (who == null) { if (now > playingUntil) { playStart = -1; player = null; } return; }
            if (Cantor.NotNow(map) != null) return;
            if (playStart < 0 || player != who) { playStart = now; player = who; }
            GhostsRising(who, (now - playStart) / (float)Cantor.PlayTicks);
            if ((now - playStart) % 150 == 0)
            {
                string[] says = { "*the organ*", "*the one note*", "*the choir sings with it*", "*the pipes groan*" };
                MoteMaker.ThrowText(organ.DrawPos + new Vector3(Rand.Range(-2f, 2f), 0f, 1f), map, says[Rand.Range(0, says.Length)], new Color(0.85f, 0.78f, 1f), 2.5f);
            }
        }

        // the organ is being played (frac of the note so far): the stalls fill, from the back of the choir to the player
        public void GhostsRising(Pawn by, float frac)
        {
            if (!Playing) stallOrder = null;          // a new playing
            playingUntil = Find.TickManager.TicksGame + 40;
            summoner = by;
            ghosts = true;
            ThingDef gd = DefDatabase<ThingDef>.GetNamedSilentFail(PitChoirGhost.Def);
            if (gd == null) return;
            if (stallOrder == null)
            {
                stallOrder = new List<Thing>();
                foreach (ThingDef sd in StallDefs()) foreach (Thing st in map.listerThings.ThingsOfDef(sd)) if (st.Spawned) stallOrder.Add(st);
                Vector3 o = by.DrawPos;
                stallOrder.Sort(delegate(Thing a, Thing b) { return (b.DrawPos - o).sqrMagnitude.CompareTo((a.DrawPos - o).sqrMagnitude); });
            }
            int want = Mathf.Clamp(Mathf.CeilToInt(stallOrder.Count * Mathf.Clamp01(frac * 1.08f)), 0, stallOrder.Count);
            GhostFrac = stallOrder.Count == 0 ? 1f : want / (float)stallOrder.Count;
            for (int i = 0; i < want; i++)
            {
                Thing st = stallOrder[i];
                if (st == null || !st.Spawned || HasGhost(st.Position, gd)) continue;
                GenSpawn.Spawn(ThingMaker.MakeThing(gd), st.Position, map);
                FleckMaker.ThrowDustPuffThick(st.DrawPos, map, 1.1f, new Color(0.78f, 0.84f, 1f, 0.6f));
            }
        }

        bool HasGhost(IntVec3 c, ThingDef gd)
        {
            List<Thing> here = c.GetThingList(map);
            for (int j = 0; j < here.Count; j++) if (here[j].def == gd) return true;
            return false;
        }

        public void GhostsUp(Pawn by)
        {
            summoner = by;
            ghosts = true;
            GhostFrac = 1f; stallOrder = null;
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
            GhostFrac = 0f; stallOrder = null; playingUntil = -1;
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

        // ------------------------------------------------------------------ drawn every frame (15 Dec repaint)
        const int RN = 90;                                             // points down the body strip
        const string Tex = "OpenSeas/Cesspit/Cantor/";
        static Material headMat, deadMat, bodyMat, finMat, pipeMat, tailMat;
        static Material[] glowMats;
        static Mesh bodyMesh, finMesh;
        static readonly Vector3[] bv = new Vector3[RN * 2], fv = new Vector3[RN * 2];
        static readonly Vector2[] buv = new Vector2[RN * 2], fuv = new Vector2[RN * 2];
        static readonly int[] strip = MakeStrip();
        static readonly Vector3[] sp = new Vector3[RN], sd = new Vector3[RN];
        static readonly float[] ss = new float[RN];
        static readonly List<Vector3> path = new List<Vector3>();
        static Vector3 lastHeading = Vector3.right;
        static ThingDef headRace;
        static List<Thing> corpses = new List<Thing>();
        static int corpseLook;
        public const float BodyLen = Segs * SegGap;

        // both windings, so the strip shows whichever way it is laid
        static int[] MakeStrip()
        {
            var t = new int[(RN - 1) * 12];
            for (int i = 0; i < RN - 1; i++)
            {
                int a = i * 2, o = i * 12;
                t[o] = a; t[o + 1] = a + 2; t[o + 2] = a + 1; t[o + 3] = a + 1; t[o + 4] = a + 2; t[o + 5] = a + 3;
                t[o + 6] = a; t[o + 7] = a + 1; t[o + 8] = a + 2; t[o + 9] = a + 1; t[o + 10] = a + 3; t[o + 11] = a + 2;
            }
            return t;
        }

        static Material Mat(string name, Shader sh, Color c, bool repeat)
        {
            Texture2D t = ContentFinder<Texture2D>.Get(Tex + name, false);
            if (t == null) return null;
            if (repeat) t.wrapMode = TextureWrapMode.Repeat;
            return MaterialPool.MatFrom(new MaterialRequest(t, sh, c));
        }

        static bool Ready()
        {
            if (headMat != null) return true;
            headMat = Mat("CantorHead", ShaderDatabase.Transparent, Color.white, false);
            deadMat = Mat("CantorHead", ShaderDatabase.Transparent, new Color(0.72f, 0.7f, 0.68f), false);
            bodyMat = Mat("CantorBody", ShaderDatabase.Transparent, Color.white, true);
            finMat = Mat("CantorFins", ShaderDatabase.Transparent, Color.white, true);
            pipeMat = Mat("CantorPipe", ShaderDatabase.Transparent, Color.white, false);
            tailMat = Mat("CantorTail", ShaderDatabase.Transparent, Color.white, false);
            glowMats = new Material[8];
            for (int i = 0; i < glowMats.Length; i++)
                glowMats[i] = Mat("CantorGlow", ShaderDatabase.MoteGlow, new Color(0.7f, 0.47f, 1f, (i + 1) / (float)glowMats.Length), false);
            bodyMesh = new Mesh(); bodyMesh.MarkDynamic();
            finMesh = new Mesh(); finMesh.MarkDynamic();
            return headMat != null && bodyMat != null;
        }

        static Material Glow(float a)
        {
            int i = Mathf.Clamp(Mathf.RoundToInt(a * glowMats.Length) - 1, -1, glowMats.Length - 1);
            return i < 0 ? null : glowMats[i];
        }

        // how wide the body is, s cells behind the neck: swelling behind the skull, then a long taper to the tail
        static float WidthAt(float s)
        {
            float up = 2.5f + 1.1f * Mathf.Sin(Mathf.Clamp01(s / 7f) * Mathf.PI * 0.5f);
            float t = Mathf.Clamp01((s - 7f) / (BodyLen - 7f));
            return up * Mathf.Pow(1f - t, 0.8f) + 0.9f * t;
        }

        public override void MapComponentUpdate()
        {
            if (map != Find.CurrentMap) return;
            try
            {
                if (!Ready()) return;
                float clock = Find.TickManager.TicksGame / 60f;
                Pawn head = Head(map);
                if (head != null && trail.Count >= 2) DrawLiving(head, clock);
                DrawDead();
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the Cantor: " + e, 81241798); }
        }

        void DrawLiving(Pawn head, float clock)
        {
            float yb = AltitudeLayer.Pawn.AltitudeFor() - 0.04f;
            Vector3 hp = glide;
            // the spine: from under the skull, back along the trail, sampled evenly
            path.Clear();
            path.Add(trail[0] + heading * 2.4f);
            for (int i = 0; i < trail.Count; i++) path.Add(trail[i]);
            int n = Resample(path, -2.4f, BodyLen);
            if (n < 4) return;
            for (int pass = 0; pass < 2; pass++)
                for (int i = 1; i < n - 1; i++) sp[i] = (sp[i - 1] + sp[i] * 2f + sp[i + 1]) * 0.25f;
            for (int i = 0; i < n; i++)
            {
                Vector3 d = sp[Mathf.Max(0, i - 1)] - sp[Mathf.Min(n - 1, i + 1)]; d.y = 0f;
                sd[i] = d.sqrMagnitude > 0.0001f ? d.normalized : heading;
            }
            // it swims: a wave down the body, nothing at the neck, most at the tail
            for (int i = 0; i < n; i++)
            {
                float s = Mathf.Max(0f, ss[i]);
                Vector3 side = new Vector3(-sd[i].z, 0f, sd[i].x);
                sp[i] += side * ((0.55f + 1.1f * thrash) * Mathf.Clamp01(s / 14f) * Mathf.Sin(wave - s * 0.32f));
            }
            Build(bodyMesh, bv, buv, n, 1f, yb);
            Build(finMesh, fv, fuv, n, 1.62f, yb - 0.003f);
            Graphics.DrawMesh(finMesh, Matrix4x4.identity, finMat, 0);
            Graphics.DrawMesh(bodyMesh, Matrix4x4.identity, bodyMat, 0);

            // the tail's bone fan, from the last of it
            Vector3 tp = sp[n - 1], back = -sd[n - 1];
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(tp + back * TailSize * 0.42f + Vector3.up * (yb - 0.0015f), Rot(back), new Vector3(TailSize, 1f, TailSize)), tailMat, 0);

            // the pipes down its back, leaning back, a violet light down in each
            bool mad = false;
            PitLeviathanRecord r = PitLeviathans.Rec(Cantor.Key_);
            if (r != null) mad = PitLeviathan.Enraged(r);
            int k = 0;
            for (float s = 2.6f; s < BodyLen - 6f; s += 2.6f, k++)
            {
                int i = Index(s, n);
                float w = WidthAt(s), sc = Mathf.Max(0.5f, 1.35f - s / 32f);
                float lean = k % 2 == 0 ? 16f : -16f;
                Vector3 side = new Vector3(-sd[i].z, 0f, sd[i].x);
                Vector3 bas = sp[i] + side * ((k % 2 == 0 ? 1f : -1f) * w * 0.12f);
                Vector3 dir = Quaternion.AngleAxis(lean, Vector3.up) * -sd[i];
                float len = 2.3f * sc;
                Vector3 c = bas + dir * len * 0.42f; c.y = yb + 0.001f + k * 0.0001f;
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(c, Rot(dir, true), new Vector3(0.9f * sc, 1f, len)), pipeMat, 0);
                Vector3 mouth = bas + dir * len * 0.86f; mouth.y = AltitudeLayer.MoteOverhead.AltitudeFor();
                float pulse = 0.55f + 0.35f * Mathf.Sin(clock * (mad ? 6f : 2.5f) + k * 0.9f);
                Material g = Glow(pulse);
                if (g != null) Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(mouth, Quaternion.identity, Vector3.one * (1.3f * sc + 0.3f)), g, 0);
            }

            // the skull, turned the way it is heading
            Vector3 hpos = hp; hpos.y = AltitudeLayer.Pawn.AltitudeFor() + 0.003f;
            Quaternion q = Rot(heading);
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(hpos, q, new Vector3(HeadLen, 1f, HeadWide)), headMat, 0);
            // the light in its sockets, and in the crown of pipes at the back of the skull
            float eye = 0.75f + 0.25f * Mathf.Sin(clock * (mad ? 7f : 3f));
            for (int e = -1; e <= 1; e += 2)
            {
                Vector3 at = Local(hp, -0.92f, 1.34f * e); at.y = AltitudeLayer.MoteOverhead.AltitudeFor();
                Material g = Glow(eye);
                if (g != null) Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, Quaternion.identity, Vector3.one * (mad ? 2.6f : 2.1f)), g, 0);
            }
            float[] crown = { -1.2f, 1.2f, -0.6f, 0.6f, 0f };
            for (int c2 = 0; c2 < crown.Length; c2++)
            {
                float yy = crown[c2], bx = -2.7f - 0.35f * Mathf.Abs(yy), by = yy * 0.9f, L = 1.35f - 0.25f * Mathf.Abs(yy);
                float a = (180f - 26f * yy) * Mathf.Deg2Rad;
                Vector3 at = Local(hp, bx + L * Mathf.Cos(a), by + L * Mathf.Sin(a)); at.y = AltitudeLayer.MoteOverhead.AltitudeFor();
                Material g = Glow(0.5f + 0.3f * Mathf.Sin(clock * 3f + c2));
                if (g != null) Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, Quaternion.identity, Vector3.one * 0.9f), g, 0);
            }
        }

        // a point on the skull, in the head texture's own cells (x forward, y to the left), scaled as it is drawn
        Vector3 Local(Vector3 hp, float x, float y)
        {
            float k = HeadLen / 10f;
            Vector3 left = new Vector3(-heading.z, 0f, heading.x);
            return hp + heading * (x * k) + left * (y * k);
        }

        // texture +x (or +z when along) laid along dir
        static Quaternion Rot(Vector3 dir, bool along = false)
        {
            return Quaternion.AngleAxis(dir.AngleFlat() - (along ? 0f : 90f), Vector3.up);
        }

        static int Index(float s, int n)
        {
            for (int i = 0; i < n; i++) if (ss[i] >= s) return i;
            return n - 1;
        }

        // the path sampled evenly from s0 to s1 (s = 0 at the neck, which is path[1]) into sp/ss; how many points
        static int Resample(List<Vector3> pts, float s0, float s1)
        {
            float step = (s1 - s0) / (RN - 1), want = 0f, along = 0f;
            int got = 0, i = 0;
            float seg = (pts[1] - pts[0]).magnitude;
            while (got < RN)
            {
                while (along + seg < want)
                {
                    along += seg; i++;
                    if (i + 1 >= pts.Count) return got;
                    seg = (pts[i + 1] - pts[i]).magnitude;
                }
                float t = seg > 0.0001f ? (want - along) / seg : 0f;
                Vector3 p = Vector3.Lerp(pts[i], pts[i + 1], t); p.y = 0f;
                sp[got] = p; ss[got] = s0 + want;
                got++; want += step;
            }
            return got;
        }

        static void Build(Mesh m, Vector3[] v, Vector2[] uv, int n, float mul, float y)
        {
            for (int i = 0; i < RN; i++)
            {
                int j = Mathf.Min(i, n - 1);
                float w = WidthAt(Mathf.Max(0f, ss[j])) * 0.5f * mul;
                if (ss[j] < 0f && mul > 1f) w *= Mathf.Clamp01(1f + ss[j] / 2f);       // no fins under the skull
                Vector3 side = new Vector3(-sd[j].z, 0f, sd[j].x);
                Vector3 p = sp[j]; p.y = y;
                v[i * 2] = p - side * w; v[i * 2 + 1] = p + side * w;
                float vv = -ss[j] / BodyTile;                    // the ribs sweep back toward the flanks
                uv[i * 2] = new Vector2(0f, vv); uv[i * 2 + 1] = new Vector2(1f, vv);
            }
            m.vertices = v; m.uv = uv;
            if (m.GetIndexCount(0) != strip.Length) m.triangles = strip;
            m.RecalculateBounds();
        }

        // a dead Cantor: its skull lies where it fell, the light gone out of it
        void DrawDead()
        {
            if (Time.frameCount >= corpseLook)
            {
                corpseLook = Time.frameCount + 60;
                corpses.Clear();
                if (headRace == null) headRace = DefDatabase<ThingDef>.GetNamedSilentFail("OS_FishRace_" + Cantor.FishDef);
                if (headRace != null)
                    foreach (Thing t in map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse))
                    {
                        Corpse c = t as Corpse;
                        if (c != null && c.Spawned && c.InnerPawn != null && c.InnerPawn.def == headRace) corpses.Add(c);
                    }
            }
            for (int i = 0; i < corpses.Count; i++)
            {
                Thing c = corpses[i];
                if (c == null || !c.Spawned || c.Map != map) continue;
                Vector3 at = c.DrawPos; at.y = AltitudeLayer.Item.AltitudeFor() + 0.01f;
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, Rot(lastHeading), new Vector3(HeadLen, 1f, HeadWide)), deadMat, 0);
            }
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
                if (b == null || (!CantorBody.Up() && !b.Playing)) { Destroy(DestroyMode.Vanish); return; }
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
