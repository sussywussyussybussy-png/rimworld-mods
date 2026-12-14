// THE OTHER (Design/PitLeviathans.md, the eleventh leviathan and the second of THE SUMMONED; the mirror floor, 14 Dec).
// The mirror floor shows every diver their own reflection; the cutters who worked it found, once, a third face in it.
// The Other lives on the other side of the mirror. It has no side of its own: it is long and pale and silvered all over
// like the back of a looking glass, a ribbon of a thing as long as a street, and where its face should be there is a
// smooth oval of mirror in which whoever looks sees their own face looking back.
//
//  IT IS SUMMONED (Terraria-fashion: a thing done on purpose; the cutter's ledger gives it away). Two divers kneel at
//    once on a pair of the cutters' kneeling mats (OS_PitFeature_KneelingMat), one each side of the seam, level with each
//    other, facing, and look down into the mirror; and keep still there, together, for Hold looks (every 250 ticks).
//    Each look a mote between them; the first, a message; if either gets up, it starts again. At the last look the floor
//    shows a third face between them, a message, and after ComeTicks it comes up out of the mirror at the hole.
//  ON THE LAYER: it keeps to the reflection of the diver it is watching (the nearest): the same place, the other side of
//    the seam, and does not bite. It fights with the mirror. Every shot is warned on the floor before it lands, and
//    every one of them twice: once where it is aimed, and once at its reflection across the seam. Cut by glass.
//      - SHARDS: a fan of Fan (Fan2) lanes of broken glass from it toward the diver; and its reflection, which is a fan
//        from the diver toward it (8-12).
//      - ECHO: where the diver stands, the floor shatters; and again where they stand then, and again, Echoes (Echoes2)
//        times, each warned only a little before: keep moving (6-9).
//      - CRACKS: the seam cracks across the whole oval in bars, every Gap cells, and then the bars between them: step
//        between, then step again (5-8, a stun of 30).
//      - KALEIDOSCOPE (second phase only): six lanes from the hole, turning, three times (9-13).
//  SECOND PHASE (below half, Enraged): its face cracks, and it is everywhere it is reflected at once; a message. Its
//    patterns come faster and thicker, and it begins to turn the kaleidoscope.
//  It fights to the death (14 Dec: nothing is driven off now; see PitLeviathans.cs). Summoned, it is stronger:
//    SummonedHealth.
//  SLAIN: its face (OS_PitOtherFace, a trophy: an oval of mirror on a stand, in which a looker sees their own face, and
//    sometimes, behind it, someone else's), the silver of its back (Silver 40-80), and its meat in its carcass.
//
// ErrorOnce 81241312 (the summoning), 81241313 (its glass). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class TheOther : PitLeviathan
    {
        public const string Key_ = "TheOther";
        public override string Key { get { return Key_; } }
        public override string Biome { get { return "Mirror"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Other"; } }
        public override string BroodCall { get { return "looks into the floor, and the mirror's creatures come up out of their own reflections"; } }

        // THE GLASS CAGE: four lanes of mirror close a box round the diver, then the box shatters inward on the middle;
        // its reflection across the seam too. Step out of the box before the middle goes
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 at = target.DrawPos; at.y = 0f;
            float h = phase >= 3 ? 3.5f : 4.5f;
            Vector3[] c = { at + new Vector3(-h, 0f, -h), at + new Vector3(h, 0f, -h), at + new Vector3(h, 0f, h), at + new Vector3(-h, 0f, h) };
            for (int side = 0; side < 2; side++)
            {
                Vector3[] q = c;
                if (side == 1) { q = new Vector3[4]; for (int i = 0; i < 4; i++) q[i] = Mirror(map, c[i]); }
                for (int i = 0; i < 4; i++) m.Lane(p, q[i], q[(i + 1) % 4], 0.8f, 120, DamageDefOf.Cut, 10, 14, 30, side == 0 ? Glass : Silver);
                Vector3 mid = (q[0] + q[2]) / 2f;
                m.Disc(p, mid, h - 0.8f, phase >= 2 ? 190 : 220, DamageDefOf.Cut, 12, 18, 60, Crack);
            }
            MoteMaker.ThrowText(target.DrawPos + new Vector3(0f, 0f, 1.4f), map, "*a cage of glass*", Glass, 3.5f);
        }
        public override bool Summoned { get { return true; } }

        public const string FishDef = "Fish_Pit_TheOther", FaceDef = "OS_PitOtherFace", MatDef = "OS_PitFeature_KneelingMat";
        public const float Kneel = 1.3f, MinOff = 6f;
        public const int Hold = 4, ComeTicks = 600, MoveGap = 500, MoveGap2 = 330, Fan = 5, Fan2 = 7, Echoes = 3, Echoes2 = 5, Gap = 6;
        const int MoveVolley = 1;
        static readonly Color Glass = new Color(0.8f, 0.92f, 1f), Silver = new Color(0.85f, 0.85f, 0.9f), Crack = new Color(1f, 0.8f, 0.85f);

        class Shot
        {
            public Vector3 a, b;
            public float r;
            public bool lane;
            public int fire, dmin, dmax, stun, echo;
            public Pawn follow;
        }
        static readonly List<Shot> volley = new List<Shot>();       // its glass in the air (not saved: a few seconds' worth)

        // ---- the mirror
        static float Seam(Map map) { return map.Center.x + 0.5f; }
        static Vector3 Mirror(Map map, Vector3 v) { return new Vector3(2f * Seam(map) - v.x, v.y, v.z); }

        static Pawn KneelerOn(Map map, Thing mat, Pawn not)
        {
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn c = ours[i];
                if (c == not || c.Dead || c.Downed || !Ours(c)) continue;
                if (c.Position.InHorDistOf(mat.Position, Kneel)) return c;
            }
            return null;
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            try
            {
                int now = Find.TickManager.TicksGame;
                if (r.state == PitLeviathanRecord.Asleep)
                {
                    ThingDef md = DefDatabase<ThingDef>.GetNamedSilentFail(MatDef);
                    if (md == null) return;
                    List<Thing> mats = map.listerThings.ThingsOfDef(md);
                    if (mats.Count == 0) return;
                    // THE LOOKING: two divers on a pair of mats, one each side of the seam, level with each other, kept still
                    float seam = Seam(map);
                    bool any = false;
                    for (int i = 0; i < mats.Count; i++)
                        for (int j = 0; j < mats.Count; j++)
                        {
                            if (i == j) continue;
                            Thing a = mats[i], b = mats[j];
                            if (a.Position.x >= seam || b.Position.x < seam || Mathf.Abs(a.Position.z - b.Position.z) > 1) continue;
                            Pawn ka = KneelerOn(map, a, null);
                            if (ka == null) continue;
                            Pawn kb = KneelerOn(map, b, ka);
                            if (kb == null) continue;
                            any = true;
                            Vector3 between = new Vector3(seam, 0f, (a.DrawPos.z + b.DrawPos.z) / 2f);
                            r.build += 1f;
                            if (r.build < Hold)
                            {
                                MoteMaker.ThrowText(between, map, r.build < 2f ? "*the floor goes still between them*" : "*something under the glass*", Silver, 3f);
                                if (r.build < 2f) Messages.Message(ka.LabelShort + " and " + kb.LabelShort + " are kneeling facing each other across the seam of the mirror floor, each looking down at their own face, and the floor between them has gone perfectly still. If they keep still, something may look back.",
                                    new LookTargets(ka), MessageTypeDefOf.NeutralEvent, false);
                                return;
                            }
                            r.state = PitLeviathanRecord.Omen; r.omenTick = now; r.build = 0f; r.warned = 0;
                            MoteMaker.ThrowText(between, map, "*a third face*", Crack, 4f);
                            Messages.Message(ka.LabelShort + " and " + kb.LabelShort + " knelt facing each other across the seam and looked down, each at their own face in the mirror; and between them, on the seam, where nobody is kneeling, there is a third face looking up. It is not a reflection of anyone. It is coming up.",
                                new LookTargets(ka), MessageTypeDefOf.ThreatBig, false);
                            return;
                        }
                    if (!any) r.build = 0f;      // one of them got up: it starts again
                    return;
                }
                if (r.state == PitLeviathanRecord.Omen)
                {
                    if (now - r.omenTick < ComeTicks) return;
                    Pawn p = Spawn(map, r);
                    if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
                    IntVec3 to = IntVec3.Invalid;
                    foreach (IntVec3 c in GenRadial.RadialCellsAround(map.Center, 9f, true))
                        if (c.InBounds(map) && c.Standable(map) && !c.InHorDistOf(map.Center, 4f)) { to = c; break; }
                    if (to.IsValid) { p.Position = to; p.Notify_Teleported(true, true); }
                    for (int i = 0; i < 10; i++) FleckMaker.ThrowLightningGlow(p.DrawPos + Vector3Utility.FromAngleFlat(i * 36f) * 2.5f, map, 1.2f);
                    r.provoked = true; r.build = 0f; r.warned = 0;
                    volley.Clear();
                    Find.LetterStack.ReceiveLetter(r.scarred ? "The Other comes up again" : "The Other has come up",
                        (r.scarred
                            ? "The Other has come up out of the mirror floor again, the way a reflection comes up when you lean over still water: the long pale thing your divers drove back into the glass, the crack still across its face.\n\n"
                            : "It came up out of the mirror floor by the hole the way a reflection comes up when you lean over still water: from underneath, already there. It is long and pale and silvered all over like the back of a looking glass, a ribbon as long as a street, and where its face should be there is a smooth oval of mirror, and in it each diver who looks sees their own face looking back.\n\n")
                        + "It does not bite. It keeps to the reflection of whoever it is watching, the same place on the other side of the seam, and it fights with the mirror: fans of broken glass, the floor shattering wherever the diver stands, the seam cracking across the whole oval in bars. Every shot of it is marked on the floor before it lands, and every one twice: once where it is aimed, and once at its reflection across the seam. Watch both sides.\n\n"
                        + "Hurt it badly and its face cracks, and it is everywhere it is reflected at once.",
                        LetterDefOf.ThreatBig, new LookTargets(p));
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Other's summoning: " + e, 81241312); }
        }

        public override void Present(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            float hp = Hp(p);
            r.lastHp = hp;
            if (r.state == PitLeviathanRecord.Fleeing || r.state == PitLeviathanRecord.Leaving)
            {
                for (int i = 0; i < 10; i++) FleckMaker.ThrowLightningGlow(p.DrawPos + Vector3Utility.FromAngleFlat(i * 36f) * 2f, map, 1f);
                volley.Clear();
                p.Destroy();
                r.pawn = null; r.lastLeft = now; r.move = 0;
                r.state = PitLeviathanRecord.Asleep; r.build = 0f;
                r.drivenOff++;
                Find.LetterStack.ReceiveLetter("The Other is driven back", "The Other has gone back down into the mirror floor, the way a reflection goes when the water is touched: all at once. The crack across its face went down with it. It is not dead, and if the floor is stilled again and two divers look into it across the seam, it will come up again.", LetterDefOf.PositiveEvent);
                return;
            }
            if (Enraged(r) && r.warned == 0)
            {
                r.warned = 1;
                for (int i = 0; i < 6; i++) MoteMaker.ThrowText(p.DrawPos + Vector3Utility.FromAngleFlat(i * 60f) * 1.5f, map, "*its face cracks*", Crack, 3f);
                Messages.Message("The mirror of the Other's face has cracked across, and in every piece of it is a different diver's face. It is quicker now, and its glass comes thicker, and the hole has begun to turn like a kaleidoscope.", new LookTargets(p), MessageTypeDefOf.ThreatBig, false);
            }
            Pawn target = Watched(map, p);
            if (target == null) { if (p.jobs != null && p.CurJobDef != JobDefOf.Wait_Combat) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, 120), JobCondition.InterruptForced); return; }
            if (r.move == 0 && now >= r.nextMove)
            {
                try { Pattern(map, r, target, m); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Other's glass: " + e, 81241313); }
                r.nextMove = now + (Enraged(r) ? MoveGap2 : MoveGap) + Rand.Range(0, 120);
            }
            Keep(map, p, target);
        }

        // the nearest diver; one who has eaten kagami-zukuri has no reflection, and is watched only if nobody else is there
        static Pawn Watched(Map map, Pawn self)
        {
            Pawn best = null, hidden = null; float bd = 99999f, hd = 99999f;
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn c = ours[i];
                if (!Ours(c) || c.Downed || c.Dead) continue;
                float d = (c.DrawPos - self.DrawPos).sqrMagnitude;
                if (PitLeviathanDishes.Unreflected(c)) { if (d < hd) { hd = d; hidden = c; } continue; }
                if (d < bd) { bd = d; best = c; }
            }
            return best != null ? best : hidden;
        }

        // it keeps to the diver's reflection: the same place, the other side of the seam (never too close to them)
        static void Keep(Map map, Pawn p, Pawn target)
        {
            if (p.jobs == null || (p.pather != null && p.pather.Moving && Rand.Chance(0.8f))) return;
            Vector3 want = Mirror(map, target.DrawPos);
            if ((want - target.DrawPos).magnitude < MinOff) want.z += (want.z < map.Center.z ? -1f : 1f) * MinOff;
            if ((want - p.DrawPos).magnitude < 2f) return;
            IntVec3 c = want.ToIntVec3();
            if (!c.InBounds(map) || !c.Standable(map))
            {
                IntVec3 near;
                if (!CellFinder.TryFindRandomCellNear(c, map, 4, delegate(IntVec3 x) { return x.Standable(map); }, out near)) return;
                c = near;
            }
            Job j = JobMaker.MakeJob(JobDefOf.Goto, c);
            j.locomotionUrgency = LocomotionUrgency.Jog;
            j.expiryInterval = 300;
            p.jobs.StartJob(j, JobCondition.InterruptForced);
        }

        // ---- its glass
        void Pattern(Map map, PitLeviathanRecord r, Pawn target, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            bool two = Enraged(r);
            int now = Find.TickManager.TicksGame;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 at = target.DrawPos; at.y = 0f;
            float pick = Rand.Value;
            if (two && pick < 0.22f)
            {
                // KALEIDOSCOPE: six lanes from the hole, turning, three times
                Vector3 hole = map.Center.ToVector3Shifted(); hole.y = 0f;
                float a0 = Rand.Range(0f, 60f), turn = Rand.Chance(0.5f) ? 20f : -20f;
                for (int s = 0; s < 3; s++)
                    for (int k = 0; k < 6; k++)
                    {
                        Vector3 end = hole + Vector3Utility.FromAngleFlat(a0 + s * turn + k * 60f) * 32f;
                        Add(map, m, hole + Vector3Utility.FromAngleFlat(a0 + s * turn + k * 60f) * 3f, end, 1.0f, true, now + 120 + s * 50, 9, 13, 0, false);
                    }
                MoteMaker.ThrowText(hole + new Vector3(0f, 0f, 2f), map, "*the hole turns like a kaleidoscope*", Crack, 3.5f);
            }
            else if (pick < 0.35f)
            {
                // SHARDS: a fan from it toward the diver, and its reflection, a fan from the diver's side toward it
                int n = two ? Fan2 : Fan;
                Vector3 dir = at - me; if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
                float a0 = dir.AngleFlat();
                for (int k = 0; k < n; k++)
                {
                    float a = a0 + (k - (n - 1) / 2f) * 13f;
                    Add(map, m, me + Vector3Utility.FromAngleFlat(a) * 1.5f, me + Vector3Utility.FromAngleFlat(a) * 22f, 0.8f, true, now + (two ? 90 : 120), 8, 12, 0, true);
                }
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*glass breaks out of it*", Glass, 3f);
            }
            else if (pick < 0.65f)
            {
                // ECHO: where the diver stands, the floor shatters, and again where they stand then
                Shot s = Add(map, m, at, at, 1.6f, false, now + 100, 6, 9, 0, true);
                s.follow = target; s.echo = (two ? Echoes2 : Echoes) - 1;
                MoteMaker.ThrowText(target.DrawPos + new Vector3(0f, 0f, 1.4f), map, "*the floor under them is a mirror*", Silver, 3f);
            }
            else
            {
                // CRACKS: bars across the whole oval, every Gap cells, then the bars between
                float seam = Seam(map), off = Rand.Range(0f, Gap);
                for (int wave = 0; wave < 2; wave++)
                    for (float z = map.Center.z - 40f + off + wave * Gap / 2f; z < map.Center.z + 40f; z += Gap)
                        Add(map, m, new Vector3(seam - 40f, 0f, z), new Vector3(seam, 0f, z), 0.9f, true, now + 120 + wave * (two ? 55 : 75), 5, 8, 30, true);
                MoteMaker.ThrowText(new Vector3(seam, 0f, at.z + 2f), map, "*the seam cracks*", Crack, 3.5f);
            }
            r.move = MoveVolley;
            if (p.jobs != null && Rand.Chance(0.5f)) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, 60), JobCondition.InterruptForced);
        }

        // a shot, and (mirrored) its reflection across the seam
        static Shot Add(Map map, PitLeviathanMap m, Vector3 a, Vector3 b, float rad, bool lane, int fire, int dmin, int dmax, int stun, bool mirrored)
        {
            Shot s = One(m, a, b, rad, lane, fire, dmin, dmax, stun, Glass);
            if (mirrored)
            {
                Vector3 ma = Mirror(map, a), mb = Mirror(map, b);
                if ((ma - a).magnitude > 1.5f || (mb - b).magnitude > 1.5f) One(m, ma, mb, rad, lane, fire, dmin, dmax, stun, Silver);
            }
            return s;
        }

        static Shot One(PitLeviathanMap m, Vector3 a, Vector3 b, float rad, bool lane, int fire, int dmin, int dmax, int stun, Color col)
        {
            Shot s = new Shot();
            s.a = a; s.b = b; s.r = rad; s.lane = lane; s.fire = fire; s.dmin = dmin; s.dmax = dmax; s.stun = stun;
            volley.Add(s);
            m.Warn(lane ? PitLeviathanMark.Lane : PitLeviathanMark.Disc, a, b, rad, fire, col);
            return s;
        }

        public override void EveryTick(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            if (r.move != MoveVolley) return;
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            try
            {
                List<Shot> next = null;
                for (int i = volley.Count - 1; i >= 0; i--)
                {
                    Shot s = volley[i];
                    if (now < s.fire) continue;
                    volley.RemoveAt(i);
                    List<Pawn> hit = new List<Pawn>();
                    if (s.lane)
                    {
                        Vector3 d = s.b - s.a; d.y = 0f;
                        float len = d.magnitude;
                        if (len > 0.01f)
                        {
                            d /= len;
                            for (float t = 0f; t <= len; t += 0.5f)
                                foreach (Pawn v in GrottoBull.Victims(map, s.a + d * t, s.r, p)) if (!hit.Contains(v)) hit.Add(v);
                        }
                    }
                    else
                    {
                        hit = GrottoBull.Victims(map, s.a, s.r, p);
                        if (s.a.ToIntVec3().InBounds(map)) FleckMaker.ThrowLightningGlow(s.a, map, 0.6f);
                    }
                    for (int k = 0; k < hit.Count; k++)
                        if (!m.Hit(hit[k].thingIDNumber, now)) GrottoBull.Knock(hit[k], p, DamageDefOf.Cut, s.dmin, s.dmax, s.stun, 0f);
                    // the echo: again, where they stand now
                    if (s.echo > 0 && s.follow != null && s.follow.Spawned && !s.follow.Dead && s.follow.Map == map && !PitLeviathanDishes.Unreflected(s.follow))
                    {
                        if (next == null) next = new List<Shot>();
                        Vector3 at = s.follow.DrawPos; at.y = 0f;
                        next.Add(s);
                        s.a = at; s.b = at;
                    }
                }
                if (next != null)
                    for (int i = 0; i < next.Count; i++)
                    {
                        Shot s = next[i];
                        Shot e = Add(map, m, s.a, s.a, s.r, false, now + 70, s.dmin, s.dmax, s.stun, true);
                        e.follow = s.follow; e.echo = s.echo - 1;
                    }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Other's glass: " + e, 81241313); volley.Clear(); }
            if (volley.Count == 0) r.move = 0;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            volley.Clear();
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing face = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(FaceDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                face = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (face == null || !GenPlace.TryPlaceThing(face, at, map, ThingPlaceMode.Near)) face = null;
            }
            if (at.IsValid)
            {
                Thing s = ThingMaker.MakeThing(ThingDefOf.Silver);
                s.stackCount = Rand.RangeInclusive(40, 80);
                GenPlace.TryPlaceThing(s, at, map, ThingPlaceMode.Near);
            }
            Find.LetterStack.ReceiveLetter("The Other is dead",
                "It lies along the seam of the mirror floor, half on one side of it and half on the other, and for the first time it has a reflection of its own: a long pale shape under the glass, lying the same way, not moving.\n\n"
                + "The silver of its back has come away in flakes, like the silvering off an old glass, and it is real silver."
                + (face != null ? " Its face has come away whole: a smooth oval of mirror, and in it whoever looks sees their own face. Sometimes, they say, someone else's behind it." : "")
                + "\n\nUnder the silver its flesh is pale and clean and smells of nothing at all.",
                LetterDefOf.PositiveEvent, face != null ? new LookTargets(face) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
        }
    }
}
