// The Heralds (Basic; black basin). A shoal of silver hatchetfish with upturned eyes that never leaves the water. The
// shoal picks the colonist whose mind is weakest (lowest sanity, or lowest mood without VAE Insanity) and follows
// that person's REFLECTION along the coast: always in the water nearest to them, darting, never still. Whenever the
// mark comes near the shoal by the water, every eye in it turns up at once (a glint off each fish, a glass chime):
// the mark feels it, and loses a little of themself. The shoal does not bite. It counts. After three days on the
// same person it HERALDS: something larger, chosen from the Advanced aquatic anomalies, comes out of the water near
// the mark and is told whom it is for; then the shoal scatters and is gone.
// The keeper's answer is the black basin: "cover the viewing basin" takes the reflection away and resets the count
// (and settles the shoal for a day); "open the basin" shows the keeper whom the fish are following, at a price.
//
// The shoal is ONE anomaly spread over the water (SpreadBody.cs), not a handful of pawns: twelve fish when it comes,
// six more after each three quarters of a day on the same reflection, thirty at most, each of them drawn and
// swimming for itself over as many tiles as they need (seven for twelve fish, eighteen for thirty). What that
// changes:
//   - every tile with fish over it is the shoal: it can be clicked, shot or netted anywhere, and it reaches as far
//     as it lies. The eyes turn up when the mark is within eight cells of ANY of the fish (not of one pawn), harder
//     the more fish there are, and half as hard again if the mark is standing in the water among them;
//   - harm kills fish, not "it": the number swimming is the shoal's health (a shoal at half health is half as many
//     fish, and lies over half as much water). Hit, it bursts apart over twice the water and bolts offshore;
//   - covering the basin sends the extra fish away as well as the count (it is twelve again);
//   - held, it is a tank of fish: all of them, swimming round the platform.
// A game saved when the shoal was several small pawns: the oldest of them becomes the shoal and the others join it.
using System;
using System.Collections.Generic;
using System.Reflection;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas.Tides.Species
{
    public class Heralds : TideBehaviour
    {
        public Pawn mark;
        public int followTicks;              // how long the shoal has followed this mark (only while the mark is here)
        public int nextLook;                 // the next time the eyes may turn up
        public int awayTicks;                // the mark has been off the map this long
        public int grown;                    // times it has grown while waiting (six fish each, three at most)
        public bool revealed;                // the keeper opened the basin: the inspect pane names the mark
        public bool heralded;
        int scatterUntil = -1;
        int lookedAt = -9999;                // when the eyes last turned up (the fish hold still and glint for a moment)

        const int FollowGoal = 3 * Day;      // three days on one reflection
        const int GrowEvery = Day * 3 / 4;   // six more fish after each of these
        const float NearWater = 6.5f;        // the mark is "at the water" within this many cells of it
        const float LookReach = 8f;          // ... and seen by the shoal within this many cells of any of its fish
        const int FirstFish = 12, MoreFish = 6, MostFish = 30;

        // ------------------------------------------------------------------ how many
        public int FishMax { get { return Mathf.Min(MostFish, FirstFish + MoreFish * Mathf.Clamp(grown, 0, 3)); } }

        // The fish swimming now: harm to the shoal is fish lost.
        public int Fish
        {
            get
            {
                float pct = 1f;
                try { if (Body.health != null && Body.health.summaryHealth != null) pct = Body.health.summaryHealth.SummaryHealthPercent; } catch (Exception) { }
                return Mathf.Clamp(Mathf.RoundToInt(FishMax * pct), 3, MostFish);
            }
        }

        public override void SpreadPose(SpreadPose pose)
        {
            int tiles = Mathf.Clamp(Mathf.RoundToInt(Fish * 0.6f), 5, 18);
            if (Body.Spawned && scatterUntil > Now) tiles = Mathf.Min(34, tiles * 2);      // burst apart
            pose.cells = tiles;
        }

        // ------------------------------------------------------------------ arrival
        public override void Arrive()
        {
            if (comp.groupId < 0) comp.groupId = TideKit.NewGroup();   // spawned outside the incident (dev tools)
            mark = PickMark(Map, null);
            nextLook = Now + Rand.Range(1200, 2500);
        }

        public override string ArrivalLetterText()
        {
            return "A shoal of small silver fish has come in close to the shore. They hang perfectly still under the surface, and every one of them is looking up.\n\n"
                + "Not at the sky. They have found somebody's reflection, and they will follow it along the coast for as long as it takes. "
                + "Fishermen say hatchetfish only rise ahead of something larger.\n\n"
                + "(A covered basin is said to take the reflection away from them.)";
        }
        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatSmall; }

        static Heralds Of(Pawn p)
        {
            TideEntity c = p == null ? null : p.TryGetComp<TideEntity>();
            return c == null ? null : c.Behaviour as Heralds;
        }

        // A game saved when the shoal was three to seven small pawns: the oldest is the shoal now; the rest join it.
        // True for one of the rest (it does nothing more, and is gone within the second).
        bool JoinOldShoal()
        {
            if (comp.groupId < 0 || Map == null) return false;
            List<Pawn> group = TideKit.Group(Map, comp.groupId);
            if (group.Count <= 1) return false;
            int others = 0;
            foreach (Pawn p in group)
            {
                if (p == Body || Of(p) == null || p.Dead || p.Downed) continue;      // (a downed one never runs this: it joins with the rest)
                if (p.thingIDNumber < Body.thingIDNumber) return true;
                others++;
            }
            if (others == 0) return false;
            foreach (Pawn p in group)
            {
                if (p == Body || Of(p) == null) continue;
                Heralds h = Of(p);
                if (h.followTicks > followTicks) followTicks = h.followTicks;
                HeraldsVanisher.Queue(p);
            }
            grown = Mathf.Clamp(grown + (others + 1) / 3, 0, 3);
            return false;
        }

        // The weakest mind on the shore: lowest sanity, then lowest mood.
        static Pawn PickMark(Map map, Pawn except)
        {
            Pawn best = null; float bestScore = float.MaxValue;
            foreach (Pawn p in TideKit.Colonists(map))
            {
                if (p == except) continue;
                float mood = p.needs != null && p.needs.mood != null ? p.needs.mood.CurLevel : 0.5f;
                float score = TideKit.SanityOf(p) * 2f + mood + Rand.Range(0f, 0.15f);
                if (score < bestScore) { bestScore = score; best = p; }
            }
            return best;
        }

        // ------------------------------------------------------------------ mind
        public override void TickInterval()
        {
            if (heralded) { HeraldsVanisher.Queue(Body); return; }   // (after a load: the scatter was not finished)
            if (JoinOldShoal()) return;
            Map map = Map;

            // the mark: dead -> another reflection; away -> wait (and give up after two days)
            if (mark != null && (mark.Dead || mark.Destroyed)) mark = null;
            if (mark != null && !TideKit.OnMap(mark, map))
            {
                awayTicks += 60;
                if (awayTicks > 2 * Day) mark = null;
            }
            else awayTicks = 0;
            if (mark == null)
            {
                mark = PickMark(map, null);
                followTicks = 0; revealed = false; awayTicks = 0;
                return;
            }
            if (!TideKit.OnMap(mark, map)) return;
            if (comp.Quiet) return;

            followTicks += 60;
            // it grows while it waits
            if (grown < 3 && followTicks >= (grown + 1) * GrowEvery)
            {
                grown++;
                if (comp.Spread != null) comp.Spread.Refresh();
                if (Body.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(Body.DrawPos, map, 1.6f, 2f);
                Messages.Message("There are more of the silver fish in the water now: " + Fish + " of them.", new LookTargets(Body), MessageTypeDefOf.NegativeEvent, false);
            }
            if (Now >= nextLook && MarkAtWater(map) && comp.BodyDistance(mark.Position) <= LookReach)
            {
                LookUp();
                nextLook = Now + Rand.Range(2500, 5000);
            }
            if (followTicks >= FollowGoal) Herald();
        }

        bool MarkAtWater(Map map)
        {
            if (!TideKit.OnMap(mark, map)) return false;
            IntVec3 w = TideKit.NearestWater(map, mark.Position, 7);
            return w.IsValid && w.DistanceTo(mark.Position) <= NearWater;
        }

        // Every eye turns up at once.
        void LookUp()
        {
            Map map = Map;
            lookedAt = Now;
            if (Body.jobs != null && Body.CurJob != null && !Body.Downed) TideKit.Force(Body, TideKit.Wait(150));      // they hold still to look
            if (Body.Position.ShouldSpawnMotesAt(map)) FleckMaker.ThrowLightningGlow(Body.DrawPos, map, 1.2f);
            TideKit.Play("OS_Tide_Heralds_Chime", Body);
            int fish = Fish;
            bool among = comp.Spread != null && comp.Spread.Covers(mark.Position);     // standing in the water with them
            float loss = (0.012f + 0.0008f * fish) * (among ? 1.5f : 1f);
            TideKit.Sanity(mark, -loss);
            TideKit.Thought(mark, "OS_Tide_Heralds_Watched");
            if (mark.Spawned)
                MoteMaker.ThrowText(mark.DrawPos + new Vector3(0f, 0f, 0.6f), mark.Map, among ? "(they are all round me, looking up)" : "(they are looking up at me)", TideKit.Voice, 3.5f);
            // whoever stands with the mark sees it too
            foreach (Pawn c in TideKit.Colonists(map))
                if (c != mark && c.Position.InHorDistOf(mark.Position, 6f) && TideKit.CanSee(c)) TideKit.Sanity(c, -0.01f);
        }

        // ------------------------------------------------------------------ the heralding
        void Herald()
        {
            heralded = true;
            Map map = Map;
            Pawn markNow = mark;
            PawnKindDef kind = PickHeralded(map);
            Pawn came = null;
            if (kind != null && markNow != null)
            {
                try { came = TideArrival.Summon(kind, map, markNow.Position); }
                catch (Exception e) { Log.Error("[Open Seas] Heralds could not summon " + kind.defName + ": " + e); }
                if (came != null) GiveMark(came, markNow);
            }
            TideKit.PlayOnCamera("OS_Tide_Heralds_Herald", map);
            string who = markNow != null ? markNow.LabelShort : "someone";
            string text = "For three days the silver shoal followed " + who + "'s reflection along the shore. Today it stopped. Every fish turned toward the open water at the same moment, and the water there began to move.\n\n"
                + (came != null ? "Something has come up out of the sea, and the shoal has told it whom it is for." : "Whatever they were announcing did not come. Not yet.")
                + "\n\nThe fish are gone.";
            Find.LetterStack.ReceiveLetter("Heralded: " + who, text, came != null ? LetterDefOf.ThreatBig : LetterDefOf.NegativeEvent,
                came != null ? new LookTargets(came) : (markNow != null && markNow.Spawned ? new LookTargets(markNow) : LookTargets.Invalid));
            if (markNow != null) { TideKit.Sanity(markNow, -0.08f); TideKit.Thought(markNow, "OS_Tide_Heralds_Heralded"); }
            TideKit.Play("OS_Tide_Heralds_Scatter", Body);
            // scatter: a splash over every tile of it; the shoal is removed after this tick (a pawn must not destroy
            // itself inside its own tick)
            if (comp.Spread != null)
                foreach (IntVec3 c in comp.Spread.Cells)
                    if (c.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(c.ToVector3Shifted(), map, 1.2f, 3f);
            scatterUntil = Now + 600;
            HeraldsVanisher.Queue(Body);
        }

        // A random Advanced aquatic anomaly (by its codex category), preferring one not already on the map.
        static PawnKindDef PickHeralded(Map map)
        {
            var fresh = new List<PawnKindDef>();
            var any = new List<PawnKindDef>();
            foreach (PawnKindDef k in DefDatabase<PawnKindDef>.AllDefsListForReading)
            {
                if (k.race == null || k.race.GetCompProperties<TideProperties>() == null || !IsAdvanced(k.race)) continue;
                any.Add(k);
                bool present = false;
                foreach (Pawn p in map.mapPawns.AllPawnsSpawned) if (p.def == k.race) { present = true; break; }
                if (!present) fresh.Add(k);
            }
            if (fresh.Count > 0) return fresh.RandomElement();
            return any.Count > 0 ? any.RandomElement() : null;
        }

        static bool IsAdvanced(ThingDef race)
        {
            foreach (EntityCodexEntryDef e in DefDatabase<EntityCodexEntryDef>.AllDefsListForReading)
                if (e.linkedThings != null && e.linkedThings.Contains(race) && e.category != null) return e.category.defName == "Advanced";
            return false;
        }

        // Tells the newcomer whom it is for: a SetMark(Pawn) method or a `mark` (Pawn) field on its behaviour, if it
        // has one. Without either it has simply come out of the water next to the mark.
        static void GiveMark(Pawn came, Pawn markNow)
        {
            TideEntity c = came.TryGetComp<TideEntity>();
            if (c == null) return;
            object mind = c.Behaviour;
            try
            {
                MethodInfo set = mind.GetType().GetMethod("SetMark", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance, null, new Type[] { typeof(Pawn) }, null);
                if (set != null) { set.Invoke(mind, new object[] { markNow }); return; }
                FieldInfo f = mind.GetType().GetField("mark", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
                if (f != null && f.FieldType == typeof(Pawn)) f.SetValue(mind, markNow);
            }
            catch (Exception e) { Log.Warning("[Open Seas] Heralds could not hand the mark to " + came.def.defName + ": " + e.Message); }
        }

        // ------------------------------------------------------------------ moving
        public override Job TryGiveJob()
        {
            if (Body.Downed || !Body.Spawned) return null;
            Map map = Map;
            if (scatterUntil > Now)
            {
                IntVec3 away = TideKit.Offshore(map, Body.Position, 8, 24);
                if (away.IsValid && away != Body.Position && Body.CanReach(away, PathEndMode.OnCell, Danger.Deadly))
                    return TideKit.Goto(away, LocomotionUrgency.Sprint, 300);
                return null;
            }
            if (heralded || comp.Quiet || mark == null || !TideKit.OnMap(mark, map)) return null;   // drift near home water

            // the water nearest the mark's reflection, darting from one place in it to the next
            IntVec3 anchor = TideKit.NearestWater(map, mark.Position, 30);
            if (!anchor.IsValid) return null;
            IntVec3 to;
            if (!CellFinder.TryFindRandomCellNear(anchor, map, 3, c => TideKit.IsWater(c, map) && c.Walkable(map) && Bands.InSea(map, c), out to)) to = anchor;
            if (to == Body.Position) return TideKit.Wait(Rand.Range(20, 70));
            if (!Body.CanReach(to, PathEndMode.OnCell, Danger.Deadly)) return null;
            float d = Body.Position.DistanceTo(to);
            return TideKit.Goto(to, d > 12f ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog, Rand.Range(90, 240));
        }

        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            if (amount <= 0f || Body.Dead) return;
            // the whole shoal bursts apart and bolts
            bool was = scatterUntil > Now;
            scatterUntil = Now + Rand.Range(500, 900);
            if (Body.Spawned && !Body.Downed)
            {
                if (!was && comp.Spread != null) comp.Spread.Refresh();
                if (Body.jobs != null && Body.CurJob != null) Body.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true);
            }
            TideKit.Play("OS_Tide_Heralds_Scatter", Body);
        }

        // ------------------------------------------------------------------ the black basin
        public override IEnumerable<KeyValuePair<string, int>> ServiceOptions()
        {
            yield return new KeyValuePair<string, int>("Cover the viewing basin (the count starts again)", 0);
            yield return new KeyValuePair<string, int>("Open the basin and look (learn whom they follow)", 1);
        }

        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            if (reply == 1)
            {
                revealed = true;
                TideKit.Sanity(worker, -0.03f);
                TideKit.Thought(worker, "OS_Tide_Heralds_Watched");
                string who = mark != null ? mark.LabelShort : "no one yet";
                float days = followTicks / (float)Day;
                Find.LetterStack.ReceiveLetter("In the basin", worker.LabelShort + " lifted the cover. Every fish in the water under the basin was looking up at the same face: " + who
                    + ".\n\nThere are " + Fish + " of them. They have followed that reflection for " + days.ToString("0.0") + " of three days.", LetterDefOf.NeutralEvent,
                    mark != null && mark.Spawned ? new LookTargets(mark) : new LookTargets(Body));
                return false;   // looking does not settle them
            }
            // the count starts again, and the fish that came to wait with them go
            followTicks = 0;
            grown = 0;
            comp.Settle(24);
            if (comp.Spread != null) comp.Spread.Refresh();
            return true;
        }

        // ------------------------------------------------------------------ show
        public override string InspectExtra()
        {
            string shoal = "A shoal of " + Fish + ". ";
            if (heralded) return shoal + "It is scattering.";
            if (mark == null) return shoal + "Looking for a reflection.";
            float days = followTicks / (float)Day;
            if (revealed) return shoal + "Following " + mark.LabelShort + "'s reflection: " + days.ToString("0.0") + " of 3 days.";
            return shoal + "Following someone's reflection (" + days.ToString("0.0") + " of 3 days). Open the basin to see whose.";
        }

        public override string MindContext(Pawn about)
        {
            if (about == null || mark != about || heralded) return null;
            return "A shoal of silver fish has been following your reflection in the water for days. Whenever you go near the shore every one of them looks up at you.";
        }

        public override void OnSpawned(bool respawningAfterLoad)
        {
            // back from a holding platform: the reflection was lost on the way
            if (!respawningAfterLoad && comp.arrived) { followTicks = 0; heralded = false; scatterUntil = -1; }
        }

        // ------------------------------------------------------------------ what it looks like
        // Every fish for itself: each makes for one tile of the shoal's water and then another, keeps off its
        // neighbours, and turns the way it goes. They are drawn just under the surface, a shadow under each. When the
        // eyes turn up they all stop where they are, turn to the one they follow, and glint.
        const string FishA = "OpenSeas/Tides/Spread/Herald_A", FishB = "OpenSeas/Tides/Spread/Herald_B", Glint = "OpenSeas/Tides/Spread/Herald_Glint";

        class Fin { public Vector3 pos, vel; public float ang; public bool placed; }
        readonly List<Fin> fins = new List<Fin>();

        public override void DrawSpread(SpreadDraw d)
        {
            int m = d.spots.Count;
            if (m == 0) return;
            int n = Fish;
            while (fins.Count < n) fins.Add(new Fin());
            if (fins.Count > n) fins.RemoveRange(n, fins.Count - n);
            int now = Now;
            bool loose = !d.held && Body.Spawned;
            bool scatter = loose && scatterUntil > now;
            bool looking = loose && now - lookedAt >= 0 && now - lookedAt < 150;
            bool stunned = loose && Body.Downed;
            Vector3 lookTo = d.centre;
            if (looking && mark != null && mark.Spawned && mark.Map == Map) { lookTo = mark.DrawPos; lookTo.y = 0f; }
            float t = d.time, dt = d.dt;
            float y = (d.held ? AltitudeLayer.LayingPawn : AltitudeLayer.Filth).AltitudeFor() + 0.014f;
            Material shadow = TideDraw.Tinted(FishA, "shadow", new Color(0f, 0.02f, 0.05f, 0.3f));
            float top = stunned ? 0.35f : scatter ? 6.5f : 2.6f;
            for (int i = 0; i < n; i++)
            {
                Fin f = fins[i];
                // the tile it is making for: another one every few seconds, each fish in its own time
                float period = 2.2f + (i % 5) * 0.7f, tt = t + i * 1.37f;
                int turn = Mathf.FloorToInt(tt / period), pick;
                unchecked { pick = (int)(((uint)(turn * 2654435761u) + (uint)(i * 40503)) % (uint)m); }
                Vector3 target = d.spots[pick] + new Vector3(0.38f * Mathf.Sin(t * 1.7f + i * 2.1f), 0f, 0.38f * Mathf.Cos(t * 1.3f + i * 1.3f));
                if (!f.placed || (f.pos - d.centre).sqrMagnitude > 400f) { f.placed = true; f.pos = target; f.vel = Vector3.zero; f.ang = (i * 47) % 360; }
                if (looking) f.vel = Vector3.MoveTowards(f.vel, Vector3.zero, dt * 9f);
                else
                {
                    Vector3 acc = (target - f.pos) * 3.2f;
                    for (int j = 0; j < n; j++)
                    {
                        if (j == i) continue;
                        Vector3 dd = f.pos - fins[j].pos;
                        float q = dd.sqrMagnitude;
                        if (q < 0.16f && q > 1e-5f) acc += dd * (0.3f / q);
                    }
                    if (scatter) { Vector3 away = f.pos - d.centre; if (away.sqrMagnitude > 0.01f) acc += away.normalized * 7f; }
                    f.vel += acc * dt;
                    f.vel *= Mathf.Max(0f, 1f - 2.2f * dt);
                    float sp = f.vel.magnitude;
                    if (sp > top) f.vel *= top / sp;
                }
                f.pos += f.vel * dt;
                float speed = f.vel.magnitude;
                float want = f.ang;
                if (looking) { Vector3 to = lookTo - f.pos; if (to.sqrMagnitude > 0.01f) want = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; }
                else if (speed > 0.12f) want = Mathf.Atan2(f.vel.x, f.vel.z) * Mathf.Rad2Deg;
                f.ang = Mathf.MoveTowardsAngle(f.ang, want, dt * 480f);

                float size = 0.85f + 0.3f * ((i * 7) % 5) / 4f;
                bool flick = Mathf.Sin(t * (9f + speed * 5f) + i * 1.9f) > 0f;
                TideDraw.Quad(shadow, f.pos + new Vector3(0.07f, 0f, -0.1f), f.ang, 0.4f * size, 0.8f * size, y - 0.002f);
                TideDraw.Quad(flick ? FishA : FishB, 1f, f.pos, f.ang, 0.4f * size, 0.8f * size, y + 0.00004f * i);
                if (looking)
                {
                    // the glint off its eyes: quick up, slow away
                    float g = (now - lookedAt) / 150f;
                    g = Mathf.Clamp01(g / 0.12f) * Mathf.Clamp01((1f - g) / 0.6f);
                    Vector3 fwd = new Vector3(Mathf.Sin(f.ang * Mathf.Deg2Rad), 0f, Mathf.Cos(f.ang * Mathf.Deg2Rad));
                    TideDraw.Quad(TideDraw.Glow(Glint, g), f.pos + fwd * (0.2f * size), (i * 31) % 90, 0.55f, 0.55f, y + 0.003f);
                }
            }
        }

        public override void ExposeData()
        {
            Scribe_References.Look(ref mark, "mark");
            Scribe_Values.Look(ref followTicks, "followTicks");
            Scribe_Values.Look(ref nextLook, "nextLook");
            Scribe_Values.Look(ref awayTicks, "awayTicks");
            Scribe_Values.Look(ref grown, "grown");
            Scribe_Values.Look(ref revealed, "revealed");
            Scribe_Values.Look(ref heralded, "heralded");
            Scribe_Values.Look(ref scatterUntil, "scatterUntil", -1);
        }
    }

    // Removes the scattering shoal outside of its own tick: a pawn must not destroy itself from inside its own
    // CompTick (the rest of Pawn.Tick would then run on a destroyed pawn). Nothing to save: a queue lost on save
    // just means a shoal that is still there after loading; it has `heralded` set and queues itself again on its next
    // interval (see TickInterval).
    public class HeraldsVanisher : GameComponent
    {
        static readonly List<Pawn> pending = new List<Pawn>();
        public HeraldsVanisher(Game game) { pending.Clear(); }   // a new or loaded game: nothing of the old one is pending

        public static void Queue(Pawn p) { if (p != null && !pending.Contains(p)) pending.Add(p); }

        public override void GameComponentTick()
        {
            if (pending.Count == 0) return;
            var now = new List<Pawn>(pending);
            pending.Clear();
            foreach (Pawn p in now)
            {
                try { if (p != null && !p.Destroyed && p.Spawned) p.Destroy(DestroyMode.Vanish); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] Heralds could not leave: " + e.Message, 81224301); }
            }
        }
    }
}
