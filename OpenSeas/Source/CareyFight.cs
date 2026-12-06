// Mother Carey's fight (Design/briefs/mother-carey.md, sections 4 and 5).
//
// She is always at one of three heights. High: shots and blasts reach her, but have lost some force (70%). Low
// (passing, hovering, carrying): only shots and blasts reach her, at full force. Grounded (after a stoop, or brought
// down by her wings): anything reaches her, melee too, and every hit counts for more.
//
// Her whole drawn body is a target. Twelve pawns with no AI (CareyPart, like the Feeder's) sit spread over her - three
// down her body, four along each wing, one on the red spot on her bill - and move with her every tick, so turrets and
// shooters always have something of her to aim at; and a click anywhere on her silhouette (to select her, or to aim
// at her) picks the part under the cursor (Carey.Things_Post). Every hit goes to her own health. A hit on a wing also
// breaks flight feathers: break enough on one side and she comes down and has to rest, and that is the way to beat
// her. A hit on the bill makes her let go of whatever she is doing with it.
//
// Fair weather (fight 1): she fights to drive you off. At a quarter of her health she breaks off and stays away for a
// year - unless she is on the ground when it happens; then she cannot, and can be finished. Started by hurting her,
// by staying by her nest after she has warned and pecked, or from the dev menu.
// In mourning (fight 2): if her egg was taken and kept, she comes back with the next storm on that map, black, with
// blue fire on her wingtips, and fights to the death. The storm is hers. Lightning walks under her shadow while she is
// high, her wingtips short anything powered when she passes low, and her call is a dirge.
//
// Her attacks (act): the stoop (the shadow stops and shrinks, then she comes straight down; then she is grounded for a
// moment, bill buried); snatch and drop (a low pass, a pawn taken up and dropped on the hardest ground near); the
// bombing run (a stone carried over at height and let go); the wing gale (hovering low, a cone of wind that shoves
// people and puts out fires); the long call (petrels mob one target, everyone near gets a fright); spit (a low pass
// laying a line of fuel). Grounded by her wings she pecks (a reach of four tiles) and buffets one side.
//
// Bait, nets and harpoons, the petrel flocks, her oil and what she leaves are in CareyLoot.cs; her music is in
// CareyMusic.cs.
// Log.ErrorOnce keys 81223313 to 81223317, 81223327 to 81223329 (and 81223318 to 81223326 in CareyLoot.cs).
using System;
using System.Collections.Generic;
using HarmonyLib;
using LudeonTK;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class Carey
    {
        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                System.Reflection.MethodInfo stays = AccessTools.Method(AccessTools.TypeByName("RimWorldWaves.WavesApi"), "AddStaysInWater");
                if (stays != null) { Func<Pawn, bool> f = IsPartPawn; stays.Invoke(null, new object[] { f }); }
                h.Patch(AccessTools.Method(typeof(ReachabilityImmediate), "CanReachImmediate",
                    new[] { typeof(IntVec3), typeof(LocalTargetInfo), typeof(Map), typeof(PathEndMode), typeof(Pawn) }), null,
                    new HarmonyMethod(typeof(Carey), "Reach_Post"));
                try
                {
                    System.Reflection.MethodInfo under = AccessTools.Method(typeof(GenUI), "ThingsUnderMouse");
                    if (under != null) h.Patch(under, null, new HarmonyMethod(typeof(Carey), "Things_Post"));
                    else notes.Add("Mother Carey: clicking her silhouette not patched");
                }
                catch (Exception e) { Log.Error("[Open Seas] Mother Carey, clicking her silhouette: " + e); notes.Add("Mother Carey: clicking her silhouette FAILED"); }
                notes.Add("Mother Carey: ready");
            }
            catch (Exception e) { Log.Error("[Open Seas] Mother Carey setup: " + e); notes.Add("Mother Carey: FAILED"); }
        }

        static bool IsPartPawn(Pawn p) { return p is CareyPart; }

        // Clicking (selecting, or aiming a command or a shot) anywhere on her drawn shape finds the part of her there.
        static void Things_Post(Vector3 __0, TargetingParameters __2, ref List<Thing> __result)
        {
            try
            {
                Map map = Find.CurrentMap;
                if (map == null || __result == null) return;
                CareySea s = CareySea.For(map);
                if (s == null || s.stage == CareySea.None || s.stage == CareySea.Leaving) return;
                Pawn p = s.PartUnder(__0);
                if (p == null || __result.Contains(p)) return;
                if (__2 != null && !__2.CanTarget(p)) return;
                __result.Insert(0, p);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] clicking on Mother Carey: " + e, 81223327); }
        }

        // Melee: while she is on the ground, touching any part of her counts.
        static void Reach_Post(IntVec3 start, LocalTargetInfo target, Map map, PathEndMode peMode, ref bool __result)
        {
            if (__result || !target.HasThing || !(target.Thing is CareyPart)) return;
            CareySea s = CareySea.For(map);
            if (s == null || !s.Grounded) return;
            for (int i = 0; i < 9; i++)
                if (s.foot.Contains(start + GenAdj.AdjacentCellsAndInside[i])) { __result = true; return; }
        }
    }

    // Where she can be hit. No AI, no damage of their own: every hit goes to her.
    public class CareyPart : Pawn
    {
        public override void PreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
        {
            absorbed = true;
            CareySea s = CareySea.For(MapHeld);
            if (s != null) s.TakeHit(dinfo, this);
        }

        public override void Kill(DamageInfo? dinfo, Hediff exactCulprit = null) { }

        public override string GetInspectString()
        {
            CareySea s = CareySea.For(MapHeld);
            return s == null ? "" : s.Describe(this);
        }
    }

    public class MentalState_CareyWrath : MentalState
    {
        public override RandomSocialMode SocialModeMax() { return RandomSocialMode.Off; }
    }

    public partial class CareySea
    {
        public const int Fighting = 5;
        public const int NoFight = 0, Fair = 1, Mourning = 2;
        public const int AHigh = 0, AStoopMark = 1, AStoopFall = 2, ABuried = 3, AClimb = 4, ASnatch = 5, ACarry = 6, AFetch = 7, ABomb = 8,
            AGale = 9, ACall = 10, ASpit = 11, ADowned = 12, ADying = 13, ABait = 14;
        public const float FairHp = 16000f, MourningHp = 42000f, FairWing = 2400f, MourningWing = 4500f;
        const float BreakAt = 0.25f, BillFlinch = 70f, LowestTouch = 1.3f;
        const int Year = 3600000;

        // ---- saved
        public int fight, act, actTick, step, nextAct, restUntil, callLeft, noFoe, linger, petrelsUntil;
        public float hp, maxHp, wingL, wingR, wingMax, billHurt;
        public bool dropped;
        public Thing foe, fetch;
        public Vector2 aim, lineA, lineB, petrelsAt;
        public List<Thing> carried = new List<Thing>();
        public bool baitUsed;
        public Thing bait;
        public int heldUntil;
        public int bombTick;                                   // when a stone she let go of reaches the sea (and any ship there)
        public Vector2 bombAt;

        // ---- not saved
        public static CareySea flocking;                       // the one map whose petrels are thick enough to block a shot
        Vector2 flockAnchor;
        public readonly HashSet<IntVec3> foot = new HashSet<IntVec3>();
        readonly List<Pawn> parts = new List<Pawn>();          // 0 her body, 1 her left wing, 2 her right wing, 3 the red spot on her bill
        float anger, speedNow;
        int angerTick = -99999, lastText = -99999;
        bool partsChecked;

        void ExposeFight()
        {
            Scribe_Values.Look(ref fight, "fight");
            Scribe_Values.Look(ref act, "act");
            Scribe_Values.Look(ref actTick, "actTick");
            Scribe_Values.Look(ref step, "step");
            Scribe_Values.Look(ref nextAct, "nextAct");
            Scribe_Values.Look(ref restUntil, "restUntil");
            Scribe_Values.Look(ref callLeft, "callLeft");
            Scribe_Values.Look(ref noFoe, "noFoe");
            Scribe_Values.Look(ref linger, "linger");
            Scribe_Values.Look(ref petrelsUntil, "petrelsUntil");
            Scribe_Values.Look(ref hp, "hp");
            Scribe_Values.Look(ref maxHp, "maxHp");
            Scribe_Values.Look(ref wingL, "wingL");
            Scribe_Values.Look(ref wingR, "wingR");
            Scribe_Values.Look(ref wingMax, "wingMax");
            Scribe_Values.Look(ref billHurt, "billHurt");
            Scribe_Values.Look(ref dropped, "dropped");
            Scribe_References.Look(ref foe, "foe");
            Scribe_References.Look(ref fetch, "fetch");
            Scribe_Values.Look(ref aim, "aim");
            Scribe_Values.Look(ref lineA, "lineA");
            Scribe_Values.Look(ref lineB, "lineB");
            Scribe_Values.Look(ref petrelsAt, "petrelsAt");
            Scribe_Values.Look(ref baitUsed, "baitUsed");
            Scribe_References.Look(ref bait, "bait");
            Scribe_Values.Look(ref heldUntil, "heldUntil");
            Scribe_Values.Look(ref bombTick, "bombTick");
            Scribe_Values.Look(ref bombAt, "bombAt");
            Scribe_Collections.Look(ref carried, "carried", LookMode.Deep);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && carried == null) carried = new List<Thing>();
        }

        public bool Grounded { get { return stage == Fighting && alt < 0.15f; } }
        public float HealthFrac { get { return maxHp <= 0f ? 1f : Mathf.Clamp01(hp / maxHp); } }
        float K { get { return fight == Mourning ? 1.25f : 1f; } }
        bool Touchable
        {
            get
            {
                if (stage == Fighting) return act != ADying;
                return stage == Nesting || stage == Robbed || stage == Visiting;
            }
        }
        static int Now { get { return Find.TickManager.TicksGame; } }
        static Vector3 V3(Vector2 p) { return new Vector3(p.x, 0f, p.y); }
        Vector2 Point(float lx, float ly) { Vector3 v = RocDrawer.Point(V3(pos), heading, Scale, alt, lx, ly); return new Vector2(v.x, v.z); }
        Pawn Body { get { return parts.Count > 0 && parts[0] != null && !parts[0].Destroyed ? parts[0] : null; } }

        // ------------------------------------------------------------------ starting and ending
        public void StartFight(int kind, Thing by)
        {
            if (stage == Fighting && fight == kind) return;
            int now = Now;
            bool wasNone = stage == None;
            stage = Fighting; stageTick = 0; mode = Circling;
            fight = kind;
            maxHp = kind == Mourning ? MourningHp : FairHp;
            if (kind == Mourning || hp <= 0f || hp > maxHp) hp = maxHp;
            wingMax = kind == Mourning ? MourningWing : FairWing;
            wingL = wingR = wingMax;
            billHurt = 0f; anger = 0f; noFoe = 0; callLeft = 0; dropped = false; step = 0; fetch = null;
            baitUsed = false; bait = null; heldUntil = 0; bombTick = 0;
            foe = ValidFoe(by) ? by : PickFoe();
            act = alt < 1.9f ? AClimb : AHigh; actTick = 0;
            nextAct = now + (kind == Mourning ? 240 : 360);
            if (wasNone)
            {
                ComeIn(foe != null ? FoeAt(foe) : RocFlight.Mid(Bands.SeaCenterCell(map)));
                act = AHigh;
            }
            RocFx.Sound("OS_Gull_Cry", map, RocFlight.Cell(pos));
            if (kind == Mourning)
            {
                StormStart();
                Find.LetterStack.ReceiveLetter("Mother Carey, in mourning",
                    "The storm came in with her. She is soot black now, like her petrels, and blue fire burns on her wingtips and on her bill. She remembers the egg.\n\nShe will not break off this time. While she is high, lightning walks under her shadow. When she passes low, her wingtips arc to anything powered. Her call is a dirge.\n\nBring her down by the wings, as before: it is the only way. Roofs still keep her stoop and her talons off you.",
                    LetterDefOf.ThreatBig, (foe != null ? new LookTargets(foe) : new LookTargets(RocFlight.Cell(pos), map)));
            }
            else
                Find.LetterStack.ReceiveLetter("Mother Carey is fighting",
                    "The storm gull is done warning you. She will come down out of the sky on whoever she wants gone: watch for where her shadow stops and shrinks.\n\nRoofs are real cover: she cannot stoop or snatch under one, though she can drop stones on it. While she is low only shots and blasts reach her. Shoot her wings: with enough flight feathers broken on one side she comes down and has to rest, and then anything can reach her. A hit on the red spot on her bill makes her let go of whatever she holds.\n\nShe does not want to kill you. Hurt her badly and she will break off and stay away for a year - unless she is on the ground when it happens.",
                    LetterDefOf.ThreatBig, (foe != null ? new LookTargets(foe) : new LookTargets(RocFlight.Cell(pos), map)));
        }

        void BreakOff(string text)
        {
            DropCarried(pos + RocFlight.Dir(heading) * 1.5f, alt);
            RocWorld w = RocWorld.Get;
            if (w != null) w.careyAwayUntil = Now + Year;
            stage = Leaving; stageTick = 0; mode = Circling; act = AHigh;
            RemoveParts();
            Find.LetterStack.ReceiveLetter("Mother Carey has broken off", text, LetterDefOf.PositiveEvent, new LookTargets(RocFlight.Cell(pos), map));
        }

        // She is over the edge: the fight, if there was one, is over.
        void Gone()
        {
            if (carried.Count > 0) DropCarried(pos, 0.5f);
            if (fight == Mourning) StormEnd(false);
            if (flocking == this) flocking = null;
            fight = NoFight; act = AHigh; foe = null; fetch = null;
            RemoveParts();
        }

        void Die()
        {
            if (act == ADying) return;
            DropCarried(pos + RocFlight.Dir(heading) * 1.5f, alt);
            act = ADying; actTick = 0; step = 0;
            RemoveParts();
            RocFx.Sound("OS_Gull_Cry", map, RocFlight.Cell(pos));
        }

        void Slain()
        {
            RocWorld w = RocWorld.Get;
            if (w != null) { w.careySlain = true; w.careyVendetta = false; }
            IntVec3 at = RocFlight.Cell(pos);
            bool mourning = fight == Mourning;
            try
            {
                if (!RocFlight.InSky(map, at)) at = Bands.SeaCenterCell(map);
                CareyRemains r = CareyRemains.Make(map, at, heading, mourning);
                if (r != null) at = r.Position;
                else CareyRemains.Spill(map, at, mourning);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Mother Carey's body: " + e, 81223325); }
            if (flocking == this) flocking = null;
            if (mourning) StormEnd(true);
            petrelsUntil = Now + 60000; petrelsAt = pos;
            RocFx.Dust(map, pos, 7f);
            Powers.Shake(map, 3f);
            stage = None; fight = NoFight; act = AHigh; foe = null; fetch = null;
            RemoveParts();
            Find.LetterStack.ReceiveLetter("Mother Carey is dead",
                mourning
                    ? "Mother Carey is dead. The storm stopped the moment she did.\n\nHer petrels came down onto the water round her and have not moved. They will stay a day. The sailors' name for them was hers.\n\nHer body lies where she came down. Someone will have to take what she left."
                    : "Mother Carey is dead: the storm gull that was the size of a ship, whose petrels the sailors named for her. There will be no more nests on this coast.\n\nHer petrels have settled round her. Her body lies where she came down: send someone to take what she left before the sea birds do.",
                LetterDefOf.NeutralEvent, new LookTargets(at, map));
        }

        void Spawn(ThingDef def, int count, IntVec3 at)
        {
            if (!RocFlight.InSky(map, at)) at = Bands.SeaCenterCell(map);
            while (count > 0)
            {
                Thing t = ThingMaker.MakeThing(def);
                t.stackCount = Mathf.Min(count, def.stackLimit);
                count -= t.stackCount;
                if (!GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near)) { t.Destroy(); break; }
            }
        }

        // ------------------------------------------------------------------ the tick
        void FightStep(int now)
        {
            actTick++;
            if (bombTick > 0 && now >= bombTick) { bombTick = 0; HitShips(bombAt, 1.6f, fight == Mourning ? 60f : 45f, 1, 18f, 1, 90); }
            if (act != ADying && hp <= 0f) Die();
            switch (act)
            {
                case AHigh: High(now); break;
                case AStoopMark: StoopMark(now); break;
                case AStoopFall: StoopFall(now); break;
                case ABuried:
                    alt = 0f; speedNow = 0f;
                    if (now >= restUntil) Climb();
                    break;
                case AClimb:
                    Rise(2f, 0.0085f * K);
                    Glide(heading, 1.5f, 0.09f);
                    if (alt >= 1.95f) { act = AHigh; actTick = 0; nextAct = now + Gap(); }
                    break;
                case ASnatch: Snatch(now); break;
                case ACarry: Carry(now); break;
                case AFetch: Fetch(now); break;
                case ABomb: Bomb(now); break;
                case AGale: Gale(now); break;
                case ACall: Call(now); break;
                case ASpit: Spit(now); break;
                case ADowned: Downed(now); break;
                case ABait: Bait(now); break;
                case ADying:
                    Rise(0f, 0.025f);
                    Glide(heading, 1f, 0.06f);
                    if (alt <= 0.01f) { Slain(); return; }
                    break;
            }
            if (stage != Fighting) { RemoveParts(); if (flocking == this) flocking = null; return; }
            // a net or a harpoon line on her: she cannot climb, and can barely get along
            if (now < heldUntil && act != ADying && act != ADowned && act != ABuried && act != ABait && alt > 0.05f)
            {
                if (alt > 0.9f) alt = Mathf.MoveTowards(alt, 0.9f, 0.03f);          // dragged down to Low, not snapped
                speedNow = Mathf.Min(speedNow, 0.07f);
            }
            pos = RocFlight.Clamp(map, pos, 1f);
            if (FlocksUp)
            {
                flocking = this;
                Vector2 want = ValidFoe(foe) ? FoeAt(foe) : pos;
                flockAnchor = flockAnchor == Vector2.zero ? want : Vector2.MoveTowards(flockAnchor, want, 0.04f);
            }
            else if (flocking == this) flocking = null;
            if (fight == Mourning)
            {
                Thunder(now);
                Corposant(now);
                if (now % 2000 == 0) StormKeep();
            }
        }

        int Gap() { return fight == Mourning ? Rand.Range(120, 240) : Rand.Range(240, 420); }

        void Climb() { act = AClimb; actTick = 0; step = 0; }

        // ------------------------------------------------------------------ flying
        void Circle(Vector2 c, float radius, float speed)
        {
            Vector2 r = pos - c;
            float d = r.magnitude;
            Vector2 rn = d > 0.01f ? r / d : RocFlight.Dir(heading);
            Vector2 tan = new Vector2(rn.y, -rn.x);
            Vector2 want = tan + rn * Mathf.Clamp((radius - d) / radius, -1f, 1f) * 1.3f;
            Glide(RocFlight.Bearing(want), 2.4f * K, speed);
        }

        void Steer(Vector2 at, float speed, float rate) { Glide(RocFlight.Bearing(at - pos), rate, speed); }

        void Glide(float bearing, float rate, float speed)
        {
            float t = Turn(bearing, rate);
            turning = Mathf.Lerp(turning, t, 0.08f);
            speedNow = Mathf.MoveTowards(speedNow, speed, 0.006f);
            pos += RocFlight.Dir(heading) * speedNow;
        }

        void Hold(Vector2 faceAt)
        {
            Turn(RocFlight.Bearing(faceAt - pos), 3f);
            turning = Mathf.Lerp(turning, 0f, 0.08f);
            speedNow = Mathf.MoveTowards(speedNow, 0f, 0.01f);
            pos += RocFlight.Dir(heading) * speedNow;
        }

        void Rise(float want, float rate) { alt = Mathf.MoveTowards(alt, want, rate); }

        // ------------------------------------------------------------------ high, choosing
        void High(int now)
        {
            Rise(2f, 0.012f);
            Vector2 c = ValidFoe(foe) ? FoeAt(foe) : (nestCell.IsValid ? RocFlight.Mid(nestCell) : RocFlight.Mid(Bands.SeaCenterCell(map)));
            Circle(c, 13f, 0.17f * K);
            if (now < nextAct || alt < 1.8f) return;
            if (!baitUsed)
            {
                Thing b = FindBait();
                if (b != null)
                {
                    bait = b; baitUsed = true;
                    act = ABait; actTick = 0; step = 0;
                    RocFx.Sound("OS_Gull_Cry", map, b.Position);
                    Messages.Message("Mother Carey has seen the fish. She is coming down for it.", new LookTargets(b), MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
            }
            if (!ValidFoe(foe)) foe = PickFoe();
            if (foe == null)
            {
                noFoe += 120; nextAct = now + 120;
                if (noFoe >= (fight == Mourning ? 9000 : 4000))
                {
                    if (fight == Mourning) { stage = Leaving; stageTick = 0; RemoveParts(); Messages.Message("Mother Carey can find no one under the open sky. She has gone back into the storm. She has not forgotten.", MessageTypeDefOf.NeutralEvent, false); }
                    else BreakOff("Nobody stayed out under the open sky, and Mother Carey has lost interest. She has gone out to sea, and will keep away from this coast for a year.");
                }
                return;
            }
            noFoe = 0;
            Vector2 fc = FoeAt(foe);
            if (Roofed(foe)) { BeginFetch(); return; }
            float[] w = new float[6];
            w[0] = 3f;                                                     // stoop
            w[1] = Snatchable(foe) ? 2f : 0f;                              // snatch
            w[2] = Mover.IsVehicle((Pawn)foe) ? 2.4f : 1.2f;               // bomb (a ship is a big mark)
            w[3] = FoesNear(fc, 6f) >= 2 ? 1.6f : 0.6f;                    // gale
            w[4] = 1f;                                                     // call
            w[5] = 1.2f;                                                   // spit
            float sum = 0f;
            for (int i = 0; i < w.Length; i++) sum += w[i];
            float roll = Rand.Range(0f, sum);
            int pick = 0;
            for (int i = 0; i < w.Length; i++) { roll -= w[i]; if (roll <= 0f) { pick = i; break; } }
            Begin(pick == 0 ? AStoopMark : pick == 1 ? ASnatch : pick == 2 ? AFetch : pick == 3 ? AGale : pick == 4 ? ACall : ASpit);
        }

        public void Begin(int a)
        {
            if (stage != Fighting || act == ADying || act == ADowned) return;
            if (!ValidFoe(foe)) foe = PickFoe();
            if (foe == null && a != AFetch) return;
            act = a; actTick = 0; step = 0;
            Vector2 f = foe != null ? FoeAt(foe) : pos;
            switch (a)
            {
                case AStoopMark: aim = f; RocFx.Sound("OS_Gull_Cry", map, RocFlight.Cell(f)); break;
                case AFetch: BeginFetch(); break;
                case AGale: aim = f; break;
                case ACall: aim = f; break;
                case ASpit:
                    {
                        Vector2 d = f - pos;
                        d = d.sqrMagnitude > 0.01f ? d.normalized : RocFlight.Dir(heading);
                        lineA = RocFlight.Clamp(map, f - d * 10f, 2f);
                        lineB = RocFlight.Clamp(map, f + d * 10f, 2f);
                        break;
                    }
            }
        }

        // ------------------------------------------------------------------ bait: fish in the open
        Thing FindBait()
        {
            Thing best = null;
            float bd = float.MaxValue;
            List<Thing> food = map.listerThings.ThingsInGroup(ThingRequestGroup.FoodSourceNotPlantOrTree);
            for (int i = 0; i < food.Count; i++)
            {
                Thing t = food[i];
                if (t == null || !t.Spawned || !CareyGear.IsBait(t) || !RocFlight.InSky(map, t.Position) || t.Position.Roofed(map)) continue;
                float d = (RocFlight.Mid(t.Position) - pos).sqrMagnitude;
                if (d < bd) { bd = d; best = t; }
            }
            return best;
        }

        // Down to it, onto it, and busy with it: on the ground, where anything can reach her, until it is gone.
        void Bait(int now)
        {
            if (step == 0)
            {
                if (bait == null || bait.Destroyed || !bait.Spawned || bait.Map != map || bait.Position.Roofed(map) || actTick > 900) { bait = null; Climb(); return; }
                Vector2 b = RocFlight.Mid(bait.Position);
                float d = (b - pos).magnitude;
                if (d > 1.2f) Steer(b, Mathf.Clamp(d * 0.03f, 0.05f, 0.22f * K), 4f); else Hold(pos + RocFlight.Dir(heading));
                Rise(Mathf.Clamp((d - 1f) / 8f, 0f, 1.6f), 0.03f);
                if (d > 1.6f || alt > 0.06f) return;
                step = 1; actTick = 0; alt = 0f; speedNow = 0f;
                IntVec3 c = bait.Position;
                try { if (bait.stackCount > 20) bait.SplitOff(20).Destroy(); else bait.Destroy(); } catch { }
                bait = null;
                restUntil = now + (fight == Mourning ? 900 : 1200);
                RocFx.Dust(map, pos, 4f);
                RocFx.Sound("OS_Crab_Slam", map, c);
                Messages.Message("Mother Carey is down on the fish, and busy with it: on the ground, where anything can reach her. She will not fall for it twice in one fight.", new LookTargets(c, map), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            alt = 0f; speedNow = 0f;
            if (actTick % 200 == 100) Peck();
            if (now < restUntil) return;
            if (fight == Fair && HealthFrac < BreakAt) { BreakOff("Mother Carey has finished the fish, and had enough. She has gone out to sea, hurt, and will keep away from this coast for a year."); return; }
            Climb();
        }

        // ------------------------------------------------------------------ the stoop
        void StoopMark(int now)
        {
            int mark = fight == Mourning ? 80 : 120;
            if (actTick < mark / 2 && ValidFoe(foe)) aim = FoeAt(foe);
            if (RocFlight.Cell(aim).Roofed(map) || actTick > mark + 400) { act = AHigh; actTick = 0; nextAct = now + 60; return; }
            Rise(2f, 0.012f);
            float d = (aim - pos).magnitude;
            if (d > 3f) Steer(aim, 0.22f * K, 4f); else Hold(pos + RocFlight.Dir(heading));
            if (actTick >= mark && d <= 12f)
            {
                act = AStoopFall; actTick = 0; lineA = pos;
                RocFx.Sound("OS_Gull_Wings", map, RocFlight.Cell(aim));
            }
        }

        void StoopFall(int now)
        {
            const int Fall = 30;
            float t = Mathf.Clamp01(actTick / (float)Fall);
            speedNow = 0f;
            heading = Mathf.MoveTowardsAngle(heading, RocFlight.Bearing(aim - lineA), 9f);
            pos = Vector2.Lerp(lineA, aim, t * t);
            alt = 2f * (1f - t * t * t);
            if (t < 1f) return;
            alt = 0f;
            StoopImpact();
            act = ABuried; actTick = 0;
            restUntil = now + (fight == Mourning ? 150 : 240);
        }

        void StoopImpact()
        {
            IntVec3 cell = RocFlight.Cell(aim);
            bool water = Powers.IsWater(cell, map);
            Pawn by = Body;
            RocStrike.Crush(map, aim, 1.6f, fight == Mourning ? 32f : 24f, 2, 240f, by);
            HitShips(aim, 1.8f, fight == Mourning ? 95f : 70f, 2, fight == Mourning ? 32f : 24f, 2, 240);
            if (water)
            {
                try { WaterBreak.Splash(map, V3(aim), 7f, 1.4f); } catch { }
                try
                {
                    Events ev = Events.For(map);
                    if (ev != null)
                    {
                        float off = Rand.Range(0f, Mathf.PI * 2f);
                        for (int k = 0; k < 10; k++) SwellSystem.SpawnFrom(ev, aim, off + k * Mathf.PI * 2f / 10f, 2, 14f);
                    }
                }
                catch { }
                RocFx.Splash(map, aim, 6f);
                RocFx.Wave(map, aim, 5f, 0.4f, 10f, 90, by, true);
                RocFx.Sound("OS_Leviathan_Splash", map, cell);
            }
            else
            {
                RocFx.Wave(map, aim, 6.5f, 0.38f, fight == Mourning ? 20f : 14f, 150, by, false);
                RocFx.Dust(map, aim, 5f);
                RocFx.Sound("OS_Crab_Slam", map, cell);
            }
            Powers.Shake(map, 4f);
        }

        // ------------------------------------------------------------------ snatch and drop
        void Snatch(int now)
        {
            if (!ValidFoe(foe) || !Snatchable(foe) || Roofed(foe) || actTick > 700) { Climb(); return; }
            Vector2 f = FoeAt(foe);
            float d = (f - pos).magnitude;
            Steer(f, 0.24f * K, 4.5f);
            Rise(d < 12f ? 0.45f : 1.2f, 0.025f);
            if (d >= 1.4f || alt >= 0.8f) return;
            Pawn p = (Pawn)foe;
            if (Heavy(p))
            {
                for (int i = 0; i < 2 && !p.Dead && !p.Destroyed; i++) p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(8f, 12f), 0.3f, -1f, Body));
                if (!p.Dead && p.Spawned) CrabPincer.Stun(p, 180, Body);
                Messages.Message("Mother Carey caught " + p.LabelShort + ", but their armour is too heavy to lift. She shook them and let go.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                Climb();
                return;
            }
            try
            {
                p.DeSpawn(DestroyMode.Vanish);
                carried.Add(p);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Mother Carey taking someone up: " + e, 81223314); Climb(); return; }
            aim = HardGround();
            act = ACarry; actTick = 0;
            Messages.Message("Mother Carey has taken " + p.LabelShort + " up in her feet. Hit the red spot on her bill to make her let go while she is still low.", new LookTargets(RocFlight.Cell(pos), map), MessageTypeDefOf.ThreatBig, false);
        }

        void Carry(int now)
        {
            if (carried.Count == 0) { Climb(); return; }
            Rise(1.9f, 0.012f);
            float d = (aim - pos).magnitude;
            Steer(aim, 0.2f * K, 3.5f);
            if ((d < 1.6f && alt > 1.5f) || actTick > 600)
            {
                DropCarried(aim, alt);
                Climb();
            }
        }

        // Somewhere hard to drop a clam on: stone and built floor first, then sand and soil; never water.
        Vector2 HardGround()
        {
            Vector2 best = pos;
            float bs = float.MinValue;
            IntVec3 c0 = RocFlight.Cell(pos);
            for (int i = 0; i < 90; i++)
            {
                IntVec3 c = c0 + new IntVec3(Rand.RangeInclusive(-28, 28), 0, Rand.RangeInclusive(-28, 28));
                if (!RocFlight.InSky(map, c) || c.Roofed(map) || Powers.IsWater(c, map) || !c.Walkable(map)) continue;
                TerrainDef td = map.terrainGrid.TerrainAt(c);
                if (td == null) continue;
                string n = td.defName;
                float s = 0.5f;
                if (n.IndexOf("Stone", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Granite", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Marble", StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Slate", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Limestone", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Sandstone", StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Concrete", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Paved", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Tile", StringComparison.OrdinalIgnoreCase) >= 0
                    || n.IndexOf("Flagstone", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Rough", StringComparison.OrdinalIgnoreCase) >= 0) s = 3f;
                else if (n.IndexOf("Sand", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Soil", StringComparison.OrdinalIgnoreCase) >= 0 || n.IndexOf("Gravel", StringComparison.OrdinalIgnoreCase) >= 0) s = 1f;
                s -= (c - c0).LengthHorizontal * 0.02f;
                if (s > bs) { bs = s; best = RocFlight.Mid(c); }
            }
            return best;
        }

        void DropCarried(Vector2 to, float height)
        {
            if (carried.Count == 0) return;
            to = RocFlight.Clamp(map, to, 1.5f);
            for (int i = 0; i < carried.Count; i++)
            {
                Thing t = carried[i];
                if (t == null || t.Destroyed) continue;
                if (height < 0.2f) { RocStrike.Land(map, t, RocFlight.Cell(to), 0f, null, true); continue; }
                RocFx.Drop(map, t, pos, to, Mathf.Max(0.3f, height), null);
            }
            carried.Clear();
        }

        // ------------------------------------------------------------------ the bombing run
        void BeginFetch()
        {
            act = AFetch; actTick = 0; step = 0; dropped = false;
            fetch = FindChunk();
            if (fetch == null)
            {
                Thing made = MakeChunk();
                if (made == null) { act = AHigh; nextAct = Now + 120; return; }
                carried.Add(made);
                BeginBomb();
            }
        }

        void Fetch(int now)
        {
            Thing c = fetch;
            if (c == null || c.Destroyed || !c.Spawned || c.Map != map || c.Position.Roofed(map) || actTick > 900)
            {
                fetch = null;
                Thing made = MakeChunk();
                if (made == null) { Climb(); return; }
                carried.Add(made);
                BeginBomb();
                return;
            }
            Vector2 f = RocFlight.Mid(c.Position);
            float d = (f - pos).magnitude;
            Steer(f, 0.24f * K, 4.5f);
            Rise(d < 12f ? 0.45f : 1.2f, 0.025f);
            if (d < 1.4f && alt < 0.8f)
            {
                c.DeSpawn(DestroyMode.Vanish);
                carried.Add(c);
                fetch = null;
                BeginBomb();
            }
        }

        void BeginBomb()
        {
            act = ABomb; actTick = 0; dropped = false;
            aim = ValidFoe(foe) ? FoeAt(foe) : BombTarget();
        }

        Vector2 BombTarget()
        {
            List<Building> built = map.listerBuildings.allBuildingsColonist;
            Building best = null;
            float bd = float.MaxValue;
            for (int i = 0; i < built.Count; i++)
            {
                Building b = built[i];
                if (b == null || !RocFlight.InSky(map, b.Position)) continue;
                float d = (RocFlight.Mid(b.Position) - pos).sqrMagnitude;
                if (d < bd) { bd = d; best = b; }
            }
            return best != null ? RocFlight.Mid(best.Position) : pos;
        }

        void Bomb(int now)
        {
            Rise(2f, 0.012f);
            if (!dropped)
            {
                if (actTick < 400 && ValidFoe(foe)) aim = FoeAt(foe);
                Vector2 r = aim - pos;
                float d = r.magnitude;
                Steer(aim, 0.22f * K, 3f);
                bool over = d < 2.2f || (d < 6f && Vector2.Dot(r, RocFlight.Dir(heading)) < 0f);
                if ((alt > 1.6f && over) || actTick > 1500)
                {
                    Vector2 to = RocFlight.Clamp(map, aim + RocFlight.Dir(heading) * 2f, 1.5f);
                    for (int i = 0; i < carried.Count; i++)
                        if (carried[i] != null && !carried[i].Destroyed) RocFx.Drop(map, carried[i], pos, to, 2f, null);
                    carried.Clear();
                    bombAt = to; bombTick = now + 46;              // RocFx.Drop: a fall from this height lasts 46 ticks
                    dropped = true; actTick = 0;
                    RocFx.Sound("OS_Gull_Cry", map, RocFlight.Cell(aim));
                }
                return;
            }
            Glide(heading, 1f, 0.2f * K);
            if (actTick > 60) { act = AHigh; actTick = 0; nextAct = now + Gap(); }
        }

        Thing FindChunk()
        {
            Thing best = null;
            float bd = 60f * 60f;
            List<Thing> chunks = map.listerThings.ThingsInGroup(ThingRequestGroup.Chunk);
            for (int i = 0; i < chunks.Count; i++)
            {
                Thing t = chunks[i];
                if (t == null || !t.Spawned || !RocFlight.InSky(map, t.Position) || t.Position.Roofed(map)) continue;
                float d = (RocFlight.Mid(t.Position) - pos).sqrMagnitude;
                if (d < bd) { bd = d; best = t; }
            }
            return best;
        }

        static Thing MakeChunk()
        {
            string[] names = { "ChunkGranite", "ChunkSandstone", "ChunkLimestone", "ChunkSlate", "ChunkMarble" };
            for (int i = 0; i < names.Length; i++)
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(names[i]);
                if (d != null) return ThingMaker.MakeThing(d);
            }
            return null;
        }

        // ------------------------------------------------------------------ the wing gale
        void Gale(int now)
        {
            if (step == 0)
            {
                if (!ValidFoe(foe) || actTick > 500) { if (actTick > 500 && ValidFoe(foe)) { step = 1; actTick = 0; } else { Climb(); return; } }
                else
                {
                    aim = FoeAt(foe);
                    float d = (aim - pos).magnitude;
                    Rise(0.75f, 0.02f);
                    if (d > 8f) Steer(aim, 0.22f * K, 4f);
                    else { step = 1; actTick = 0; }
                }
                return;
            }
            Rise(0.75f, 0.02f);
            Hold(aim);
            if (step == 1)
            {
                if (actTick >= (fight == Mourning ? 28 : 40)) { step = 2; actTick = 0; RocFx.Sound("OS_Gull_Wings", map, RocFlight.Cell(pos)); }
                return;
            }
            if (actTick % 15 == 0) Gust();
            if (actTick >= 120) Climb();
        }

        void Gust()
        {
            Vector2 f = RocFlight.Dir(heading);
            const float Range = 13f, Cos = 0.79f;                 // about 38 degrees either side
            var hit = new List<Pawn>();
            List<Pawn> pawns = PawnsOver();
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (p == null || p.Dead || p is CareyPart || Mover.IsVehicle(p) || RocStrike.IsBossPart(p)) continue;
                if (p.Map != map && Roofed(p)) continue;                    // a cabin keeps the wind off
                Vector2 v = FoeAt(p) - pos;
                float d = v.magnitude;
                if (d > Range || d < 0.5f || Vector2.Dot(v / d, f) < Cos) continue;
                hit.Add(p);
            }
            for (int i = 0; i < hit.Count; i++)
            {
                Pawn p = hit[i];
                try
                {
                    // on a deck the wind knocks them flat where they stand (a shove across a turning deck goes astray)
                    if (p.Map != map) { CrabPincer.Stun(p, 45, Body); continue; }
                    Vector2 v = FoeAt(p) - pos;
                    Mover.TryShove(p, Mover.StepFor(v), 1, false);
                    if (p.Spawned && !p.Dead) CrabPincer.Stun(p, 25, Body);
                }
                catch { }
            }
            // fires go out
            int n = GenRadial.NumCellsInRadius(Range);
            IntVec3 c0 = RocFlight.Cell(pos);
            var fires = new List<Thing>();
            for (int i = 0; i < n; i++)
            {
                IntVec3 c = c0 + GenRadial.RadialPattern[i];
                if (!c.InBounds(map)) continue;
                Vector2 v = RocFlight.Mid(c) - pos;
                float d = v.magnitude;
                if (d < 0.5f || Vector2.Dot(v / d, f) < Cos) continue;
                List<Thing> here = c.GetThingList(map);
                for (int k = 0; k < here.Count; k++) if (here[k] is Fire) fires.Add(here[k]);
            }
            for (int i = 0; i < fires.Count; i++) if (!fires[i].Destroyed) fires[i].Destroy();
            RocFx.Dust(map, pos + f * 6f, 3f);
        }

        // ------------------------------------------------------------------ the long call
        void Call(int now)
        {
            Rise(2f, 0.012f);
            Vector2 c = ValidFoe(foe) ? FoeAt(foe) : pos;
            Circle(c, 13f, 0.15f * K);
            if (step == 0)
            {
                if (actTick < 70) return;
                step = 1; actTick = 0; callLeft = 10;
                RocFx.Sound("OS_Gull_Cry", map, RocFlight.Cell(pos));
                Fright();
                return;
            }
            if (actTick % 30 != 0) return;
            if (!ValidFoe(foe)) foe = PickFoe();
            Pawn p = foe as Pawn;
            if (p != null && Mover.IsVehicle(p)) p = CrewOf(p);
            if (p != null && !Roofed(p))
            {
                try
                {
                    p.TakeDamage(new DamageInfo(DamageDefOf.Cut, Rand.Range(2f, 4f), 0f, -1f, Body));
                    Thing dropped2;
                    if (!p.Dead && p.carryTracker != null && p.carryTracker.CarriedThing != null) p.carryTracker.TryDropCarriedThing(p.Position, ThingPlaceMode.Near, out dropped2);
                    ThingDef filth = DefDatabase<ThingDef>.GetNamedSilentFail("Filth_AnimalFilth") ?? ThingDefOf.Filth_Dirt;
                    if (p.Spawned) FilthMaker.TryMakeFilth(p.Position + GenAdj.AdjacentCellsAndInside[Rand.Range(0, 9)], p.Map, filth, 1);
                }
                catch { }
            }
            callLeft--;
            if (callLeft <= 0) { act = AHigh; actTick = 0; nextAct = now + Gap(); }
        }

        // Everyone of the colony near her hears it: a fright in fair weather, a dirge in mourning.
        void Fright()
        {
            ThoughtDef dirge = fight == Mourning ? DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_CareyDirge") : null;
            List<Pawn> pawns = PawnsOver();
            var heard = new List<Pawn>();
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (p == null || p.Dead || p.Faction != Faction.OfPlayer || !p.RaceProps.Humanlike) continue;
                if ((FoeAt(p) - pos).sqrMagnitude > 35f * 35f) continue;
                heard.Add(p);
            }
            for (int i = 0; i < heard.Count; i++)
            {
                Pawn p = heard[i];
                try
                {
                    CrabPincer.Stun(p, fight == Mourning ? 30 : 40, Body);
                    if (dirge != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(dirge);
                }
                catch { }
            }
        }

        // ------------------------------------------------------------------ spit
        void Spit(int now)
        {
            Rise(0.6f, 0.02f);
            if (step == 0)
            {
                Steer(lineA, 0.24f * K, 4f);
                if ((lineA - pos).magnitude < 2.5f || actTick > 600) { step = 1; actTick = 0; }
                return;
            }
            Steer(lineB, 0.26f * K, 1.2f);
            if (actTick % 3 == 0)
            {
                IntVec3 c = RocFlight.Cell(Point(0f, 6.5f));
                if (RocFlight.InSky(map, c))
                {
                    ThingDef fuel = DefDatabase<ThingDef>.GetNamedSilentFail("Filth_Fuel");
                    try
                    {
                        if (fuel != null && !Powers.IsWater(c, map)) FilthMaker.TryMakeFilth(c, map, fuel, 1);
                        List<Thing> here = c.GetThingList(map);
                        for (int k = 0; k < here.Count; k++)
                        {
                            Pawn p = here[k] as Pawn;
                            if (p == null || p.Dead || p is CareyPart || Mover.IsVehicle(p)) continue;
                            CrabPincer.Stun(p, 50, Body);
                            CareyGear.Oil(p, Body);
                        }
                    }
                    catch { }
                    try { SpitOnDecks(c, fuel); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] Mother Carey spitting on a deck: " + e, 81223328); }
                }
            }
            Vector2 r = lineB - pos;
            if (r.magnitude < 2f || Vector2.Dot(r, RocFlight.Dir(heading)) < 0f || actTick > 400) Climb();
        }

        // ------------------------------------------------------------------ brought down
        public void Downed()
        {
            if (stage != Fighting || act == ADowned || act == ADying) return;
            DropCarried(pos + RocFlight.Dir(heading) * 1.5f, alt);
            fetch = null;
            act = ADowned; actTick = 0; step = 0;
            restUntil = Now + 60 + (fight == Mourning ? 1500 : 1800);
            Messages.Message("Mother Carey's flight feathers are broken on one side. She cannot hold her height: she is coming down, and will have to rest. Now anything can reach her.", new LookTargets(RocFlight.Cell(pos), map), MessageTypeDefOf.PositiveEvent, false);
        }

        void Downed(int now)
        {
            if (step == 0)
            {
                Rise(0f, 0.03f);
                Glide(heading, 2f, 0.05f);
                if (alt > 0.01f) return;
                step = 1; actTick = 0;
                RocFx.Dust(map, pos, 6f);
                Powers.Shake(map, 3f);
                RocFx.Sound("OS_Crab_Slam", map, RocFlight.Cell(pos));
                return;
            }
            alt = 0f; speedNow = 0f;
            int peckEvery = fight == Mourning ? 110 : 140, buffetEvery = fight == Mourning ? 280 : 360;
            if (actTick % peckEvery == peckEvery / 2) Peck();
            if (actTick % buffetEvery == buffetEvery - 1) Buffet();
            if (fight == Mourning && actTick % 200 == 100)
            {
                IntVec3 c = RocFlight.Cell(pos + RocFlight.Dir(Rand.Range(0f, 360f)) * Rand.Range(5f, 10f));
                Strike(c);
            }
            if (now < restUntil) return;
            wingL = Mathf.Max(wingL, wingMax * 0.6f);
            wingR = Mathf.Max(wingR, wingMax * 0.6f);
            if (fight == Fair && HealthFrac < BreakAt) { BreakOff("Mother Carey got her wings under her again, and has had enough. She has gone out to sea, hurt, and will keep away from this coast for a year."); return; }
            Messages.Message("Mother Carey is up again.", new LookTargets(RocFlight.Cell(pos), map), MessageTypeDefOf.NeutralEvent, false);
            Climb();
        }

        void Peck()
        {
            Vector2 head = Point(0f, 6.5f);
            Pawn best = null;
            float bd = 4.5f;
            List<Pawn> pawns = PawnsOver();
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (!ValidFoe(p) || (p.Map != map && Roofed(p))) continue;
                float d = (FoeAt(p) - head).magnitude;
                if (Mover.IsVehicle(p)) d = Mathf.Max(0f, d - HalfSize(p));           // a hull is big: its side is nearer than its middle
                if (d < bd) { bd = d; best = p; }
            }
            if (best == null) return;
            Vector2 at = FoeAt(best);
            heading = Mathf.MoveTowardsAngle(heading, RocFlight.Bearing(at - pos), 30f);
            if (Mover.IsVehicle(best))
            {
                for (int h = 0; h < 2 && !best.Dead && !best.Destroyed; h++)
                    best.TakeDamage(new DamageInfo(DamageDefOf.Blunt, fight == Mourning ? Rand.Range(40f, 55f) : Rand.Range(30f, 42f), 0.5f, -1f, Body));
            }
            else
            {
                for (int h = 0; h < 2 && !best.Dead && !best.Destroyed; h++)
                    best.TakeDamage(new DamageInfo(DamageDefOf.Stab, fight == Mourning ? Rand.Range(18f, 28f) : Rand.Range(14f, 22f), 0.5f, -1f, Body));
                if (!best.Dead && best.Spawned) CrabPincer.Stun(best, 60, Body);
            }
            RocFx.Dust(map, at, 1.6f);
        }

        void Buffet()
        {
            Vector2 f = RocFlight.Dir(heading), right = new Vector2(f.y, -f.x);
            var near = new List<Pawn>();
            int l = 0, r = 0;
            List<Pawn> pawns = PawnsOver();
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (p == null || p.Dead || p is CareyPart || Mover.IsVehicle(p) || RocStrike.IsBossPart(p)) continue;
                if (p.Map != map && Roofed(p)) continue;
                Vector2 v = FoeAt(p) - pos;
                if (v.sqrMagnitude > 7f * 7f) continue;
                near.Add(p);
                if (Vector2.Dot(v, right) > 0f) r++; else l++;
            }
            if (near.Count == 0) return;
            int side = r >= l ? 1 : -1;
            for (int i = 0; i < near.Count; i++)
            {
                Pawn p = near[i];
                Vector2 v = FoeAt(p) - pos;
                if (Vector2.Dot(v, right) * side <= 0.5f) continue;
                try
                {
                    bool deck = p.Map != map;
                    p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(8f, 12f), 0.3f, -1f, Body));
                    if (p.Dead || !p.Spawned) continue;
                    CrabPincer.Stun(p, 150, Body);
                    if (!deck) Mover.TryShove(p, Mover.StepFor(v), 2, false);
                }
                catch { }
            }
            RocFx.Dust(map, pos + right * side * 4f, 4f);
            RocFx.Sound("OS_Gull_Wings", map, RocFlight.Cell(pos));
        }

        // ------------------------------------------------------------------ mourning: the storm, the thunderhead, the corposant
        void StormStart()
        {
            WeatherDef storm = DefDatabase<WeatherDef>.GetNamedSilentFail("RainyThunderstorm") ?? DefDatabase<WeatherDef>.GetNamedSilentFail("Rain");
            if (storm != null && map.weatherManager.curWeather != storm) map.weatherManager.TransitionTo(storm);
        }

        void StormKeep() { StormStart(); }

        void StormEnd(bool atOnce)
        {
            try
            {
                map.weatherManager.TransitionTo(WeatherDefOf.Clear);
                if (atOnce) { map.weatherManager.curWeather = WeatherDefOf.Clear; map.weatherManager.lastWeather = WeatherDefOf.Clear; }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Mother Carey's storm ending: " + e, 81223315); }
        }

        // Lightning walks along under her shadow while she is high.
        void Thunder(int now)
        {
            if (alt < 1.5f || now % 140 != 0) return;
            Vector2 sh = pos + new Vector2(0.62f, -0.78f) * (0.5f + 3.6f * alt) * Scale;
            Strike(RocFlight.Cell(sh + RocFlight.Dir(Rand.Range(0f, 360f)) * Rand.Range(0f, 2.5f)));
        }

        void Strike(IntVec3 c)
        {
            if (!RocFlight.InSky(map, c)) return;
            try { map.weatherManager.eventHandler.AddEvent(new WeatherEvent_LightningStrike(map, c)); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Mother Carey's lightning: " + e, 81223316); }
        }

        // Passing low, her wingtips arc to anything powered near her.
        void Corposant(int now)
        {
            if (alt > 1.2f || alt < 0.1f || now % 30 != 0) return;
            IntVec3 c0 = RocFlight.Cell(pos);
            int n = GenRadial.NumCellsInRadius(8f);
            var hit = new List<Building>();
            for (int i = 0; i < n; i++)
            {
                IntVec3 c = c0 + GenRadial.RadialPattern[i];
                if (!c.InBounds(map)) continue;
                Building b = c.GetEdifice(map);
                if (b == null || hit.Contains(b)) continue;
                if (b is Building_Turret || b.GetComp<CompPowerTrader>() != null) hit.Add(b);
            }
            for (int i = 0; i < hit.Count; i++)
            {
                try { if (!hit[i].Destroyed) hit[i].TakeDamage(new DamageInfo(DamageDefOf.EMP, 20f, 0f, -1f, Body)); } catch { }
            }
        }

        // ------------------------------------------------------------------ being hurt
        public void TakeHit(DamageInfo dinfo, Pawn part)
        {
            if (stage == None || stage == Leaving) return;
            if (stage == Fighting && act == ADying) return;
            if (dinfo.Def == null) return;
            int hold = CareyGear.HoldTicks(dinfo);
            if (hold > 0 && stage == Fighting && act != ADowned && act != ABuried && act != ABait)
            {
                if (heldUntil < Now) Text(part, CareyGear.IsNet(dinfo) ? "netted" : "harpooned", new Color(0.6f, 0.85f, 1f));
                heldUntil = Mathf.Max(heldUntil, Now + hold);
                if (act == AHigh || act == AStoopMark || act == ACall || act == ABomb) { if (act == ABomb && !dropped) DropCarried(pos, alt); Climb(); }
            }
            if (!dinfo.Def.harmsHealth) return;
            Thing by = dinfo.Instigator;
            if (by == null && !dinfo.Def.isExplosive) return;
            if (by != null && (by is CareyPart || Feeder.IsPart(by) || LeviathanSea.IsPart(by))) return;
            int now = Now;
            bool ground = alt < 0.15f;
            if (!ground && !dinfo.Def.isRanged && !dinfo.Def.isExplosive) { Text(part, "out of reach", new Color(0.7f, 0.7f, 0.7f)); return; }
            if (maxHp <= 0f) { maxHp = FairHp; hp = maxHp; wingMax = FairWing; wingL = wingR = wingMax; }
            int which = KindOf(part);
            float armor = which == KBill ? 0.5f : (which == KLeft || which == KRight ? 0.1f : 0.2f);
            armor = Mathf.Max(0f, armor - Mathf.Clamp01(dinfo.ArmorPenetrationInt) * 0.4f);
            // on the ground every hit counts for more; low, as it is; high, a shot that reaches her has lost some of its force
            bool high = alt >= LowestTouch;
            float dmg = dinfo.Amount * (1f - armor) * (ground ? 1.4f : high ? 0.7f : 1f);
            if (dmg <= 0f) return;
            hp -= dmg;
            Text(part, (which == KBill ? "bill! " : "") + Mathf.RoundToInt(dmg), ground ? new Color(1f, 0.5f, 0.3f) : high ? new Color(0.8f, 0.85f, 0.9f) : Color.white);
            if (stage != Fighting)
            {
                if (now - angerTick > 1200) anger = 0f;
                angerTick = now;
                anger += dmg;
                if (anger >= 250f) StartFight(Fair, by);
                return;
            }
            if (which == KLeft) wingL -= dmg * 1.3f;
            else if (which == KRight) wingR -= dmg * 1.3f;
            if ((which == KLeft || which == KRight) && Mathf.Min(wingL, wingR) <= 0f && act != ADowned) Downed();
            if (which == KBill)
            {
                billHurt += dmg;
                if (billHurt >= BillFlinch) { billHurt = 0f; Flinch(); }
            }
            if (ValidFoe(by) && (!ValidFoe(foe) || Rand.Chance(0.25f))) foe = by;
            if (hp <= 0f) { Die(); return; }
            if (fight == Fair && HealthFrac < BreakAt && act != ADowned && act != ABuried && act != ABait)
                BreakOff("Mother Carey has had enough. She has gone out to sea, hurt, and will keep away from this coast for a year.\n\nShe could only have been finished while she was on the ground.");
        }

        // A hit on the red spot: she lets go of whatever she is doing with her bill (and her feet).
        void Flinch()
        {
            switch (act)
            {
                case ACarry:
                    {
                        string who = carried.Count > 0 && carried[0] != null ? carried[0].LabelShort : "what she held";
                        DropCarried(pos + RocFlight.Dir(heading) * 1.5f, alt * 0.5f);
                        Messages.Message("Hit on the bill, Mother Carey let go of " + who + " early.", new LookTargets(RocFlight.Cell(pos), map), MessageTypeDefOf.PositiveEvent, false);
                        Climb();
                        break;
                    }
                case ABomb:
                    if (!dropped) { DropCarried(pos + RocFlight.Dir(heading) * 1.5f, alt); dropped = true; actTick = 0; }
                    break;
                case ASnatch: case AFetch: case AGale: case ASpit:
                    Climb();
                    break;
                case ACall:
                    if (step == 0) { act = AHigh; actTick = 0; nextAct = Now + Gap(); }
                    break;
            }
        }

        void Text(Pawn part, string s, Color c)
        {
            int now = Now;
            if (part == null || !part.Spawned || Find.CurrentMap != map || now - lastText < 10) return;
            lastText = now;
            MoteMaker.ThrowText(part.DrawPos + new Vector3(0f, 0f, 0.7f), map, s, c);
        }

        public string Describe(Pawn part)
        {
            int which = KindOf(part);
            string s = "Mother Carey" + (fight == Mourning ? ", in mourning" : "") + ".";
            if (which == KLeft) s += " Her left wing: flight feathers " + Mathf.RoundToInt(Mathf.Clamp01(wingL / Mathf.Max(1f, wingMax)) * 100f) + "%.";
            else if (which == KRight) s += " Her right wing: flight feathers " + Mathf.RoundToInt(Mathf.Clamp01(wingR / Mathf.Max(1f, wingMax)) * 100f) + "%.";
            else if (which == KBill) s += " The red spot on her bill: hit it and she lets go of what she holds.";
            if (stage == Fighting) s += Grounded ? "\nOn the ground: anything can reach her." : alt >= LowestTouch ? "\nHigh: only shots and blasts reach her, and they do less." : "\nLow: only shots and blasts reach her.";
            else s += "\nShe has not turned on you. Hurt her and she will.";
            if (maxHp > 0f) s += " Health: " + Mathf.RoundToInt(HealthFrac * 100f) + "%";
            return s;
        }

        // ------------------------------------------------------------------ who she goes for
        // Anyone of the colony under the open sky of her map: on the land, on the sea in a ship (the ship itself is a
        // mark), or on the deck of a ship afloat there (a deck is a map of its own; it goes by where it lies on the sea).
        // The ridden gull is not a ship to her: its rider is the mark, and the gull's own fight is elsewhere.
        bool ValidFoe(Thing t)
        {
            Pawn p = t as Pawn;
            if (p == null || !p.Spawned || p.Dead) return false;
            if (p is CareyPart || RocStrike.IsBossPart(p) || GullVeh.IsGull(p)) return false;
            if (p.Faction != Faction.OfPlayer && p.HostFaction != Faction.OfPlayer) return false;
            bool ship = Mover.IsVehicle(p);
            if (!ship && p.Downed) return false;
            if (p.Map == map) return RocFlight.InSky(map, p.Position);
            if (ship || !OnDeckOver(p.Map)) return false;
            return RocFlight.InSky(map, RocFlight.Cell(FoeAt(p)));
        }

        bool OnDeckOver(Map m)
        {
            return m != null && m != map && Decks.IsDeck(m) && Decks.Root(m) == map;
        }

        // Everyone on her map and on every deck afloat on it.
        List<Pawn> PawnsOver()
        {
            var list = new List<Pawn>();
            List<Map> maps = Decks.MapsOver(map);
            for (int m = 0; m < maps.Count; m++)
            {
                if (maps[m] == null || (maps[m] != map && !OnDeckOver(maps[m]))) continue;
                list.AddRange(maps[m].mapPawns.AllPawnsSpawned);
            }
            return list;
        }

        // Where a mark is on her sea. A deck thing goes by its deck cell turned onto the sea.
        Vector2 FoeAt(Thing t)
        {
            if (t == null) return pos;
            if (t.Spawned)
            {
                Vector3 v = Decks.SeaPos(t);
                return new Vector2(v.x, v.z);
            }
            return RocFlight.Mid(t.PositionHeld);
        }

        // Under a roof on its own map: a cabin on a deck keeps them out of her reach as a roof ashore does.
        static bool Roofed(Thing t)
        {
            if (t == null) return false;
            Map m = t.MapHeld;
            IntVec3 c = t.PositionHeld;
            return m != null && c.InBounds(m) && c.Roofed(m);
        }

        static float HalfSize(Thing t)
        {
            return t == null || t.def == null ? 0.5f : Mathf.Max(t.def.size.x, t.def.size.z) * 0.5f;
        }

        // Someone she can reach on a ship's deck: out in the open first, anyone else after.
        Pawn CrewOf(Pawn ship)
        {
            Map deck = Decks.DeckOf(ship);
            if (deck == null) return null;
            Pawn best = null;
            foreach (Pawn p in deck.mapPawns.AllPawnsSpawned)
            {
                if (p == null || p.Dead || Mover.IsVehicle(p) || p is CareyPart) continue;
                if (p.Faction != Faction.OfPlayer && p.HostFaction != Faction.OfPlayer) continue;
                if (Roofed(p)) continue;
                if (best == null || (p.RaceProps.Humanlike && !best.RaceProps.Humanlike) || Rand.Chance(0.3f)) best = p;
            }
            return best;
        }

        Pawn PickFoe()
        {
            Pawn best = null;
            float bd = float.MaxValue;
            List<Pawn> pawns = PawnsOver();
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (!ValidFoe(p)) continue;
                bool ship = Mover.IsVehicle(p);
                float d = (FoeAt(p) - pos).magnitude + (Roofed(p) ? 80f : 0f) + (ship ? 10f : p.RaceProps.Humanlike ? 0f : 20f);
                if (d < bd) { bd = d; best = p; }
            }
            return best;
        }

        int FoesNear(Vector2 at, float r)
        {
            int n = 0;
            List<Pawn> pawns = PawnsOver();
            for (int i = 0; i < pawns.Count; i++) if (ValidFoe(pawns[i]) && (FoeAt(pawns[i]) - at).sqrMagnitude <= r * r) n++;
            return n;
        }

        static bool Snatchable(Thing t)
        {
            Pawn p = t as Pawn;
            return p != null && !Mover.IsVehicle(p) && p.BodySize <= 2f;
        }

        // A blow that lands on the sea also lands on any ship there, and on whoever is out on its deck.
        // (Her map's own things are already dealt with by RocStrike.Crush.)
        void HitShips(Vector2 at, float r, float shipDmg, int shipHits, float pawnDmg, int pawnHits, int stun)
        {
            try
            {
                Pawn by = Body;
                var ships = new List<Pawn>();
                foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
                {
                    if (p == null || p.Dead || !Mover.IsVehicle(p) || GullVeh.IsGull(p) || p is CareyPart) continue;
                    if ((FoeAt(p) - at).magnitude <= r + HalfSize(p)) ships.Add(p);
                }
                var crew = new List<Pawn>();
                List<Map> maps = Decks.MapsOver(map);
                for (int m = 0; m < maps.Count; m++)
                {
                    if (!OnDeckOver(maps[m])) continue;
                    foreach (Pawn p in maps[m].mapPawns.AllPawnsSpawned)
                    {
                        if (p == null || p.Dead || Mover.IsVehicle(p) || p is CareyPart || RocStrike.IsBossPart(p) || Roofed(p)) continue;
                        if ((FoeAt(p) - at).magnitude <= r) crew.Add(p);
                    }
                }
                for (int i = 0; i < ships.Count; i++)
                    for (int h = 0; h < shipHits && !ships[i].Dead && !ships[i].Destroyed; h++)
                        ships[i].TakeDamage(new DamageInfo(DamageDefOf.Blunt, shipDmg * Rand.Range(0.85f, 1.15f), 0.5f, -1f, by));
                for (int i = 0; i < crew.Count; i++)
                {
                    Pawn p = crew[i];
                    for (int h = 0; h < pawnHits && !p.Dead && !p.Destroyed; h++)
                        p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, pawnDmg * Rand.Range(0.85f, 1.15f), 0.3f, -1f, by));
                    if (!p.Dead && p.Spawned && stun > 0) CrabPincer.Stun(p, stun, by);
                }
                if (ships.Count > 0) RocFx.Sound("OS_Crab_Slam", map, RocFlight.Cell(at));
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Mother Carey hitting a ship: " + e, 81223329); }
        }

        // Her oil falls on a deck as on the shore: a slick where it lands, and on whoever is standing in it.
        void SpitOnDecks(IntVec3 sea, ThingDef fuel)
        {
            List<Map> maps = Decks.MapsOver(map);
            Vector2 at = RocFlight.Mid(sea);
            for (int m = 0; m < maps.Count; m++)
            {
                Map deck = maps[m];
                if (!OnDeckOver(deck)) continue;
                IntVec3 dc = Decks.FromSea(deck, sea);
                if (fuel != null && dc.InBounds(deck) && Decks.On(deck, dc) && !dc.Roofed(deck)) FilthMaker.TryMakeFilth(dc, deck, fuel, 1);
                var hit = new List<Pawn>();
                foreach (Pawn p in deck.mapPawns.AllPawnsSpawned)
                {
                    if (p == null || p.Dead || Mover.IsVehicle(p) || p is CareyPart || Roofed(p)) continue;
                    if ((FoeAt(p) - at).sqrMagnitude <= 0.9f * 0.9f) hit.Add(p);
                }
                for (int i = 0; i < hit.Count; i++)
                {
                    CrabPincer.Stun(hit[i], 50, Body);
                    CareyGear.Oil(hit[i], Body);
                }
            }
        }

        static bool Heavy(Pawn p)
        {
            if (p.apparel == null) return false;
            float m = 0f;
            List<Apparel> worn = p.apparel.WornApparel;
            for (int i = 0; i < worn.Count; i++) m += worn[i].GetStatValue(StatDefOf.Mass);
            return m > 10f;
        }

        // ------------------------------------------------------------------ hit parts
        // Where the hit parts sit on her, in her own frame (+x her right, +y ahead), wings spread and folded, and what
        // each one is: 0 her body, 1 her left wing, 2 her right wing, 3 the red spot on her bill.
        public const int KBody = 0, KLeft = 1, KRight = 2, KBill = 3;
        static readonly int[] partKind = { 0, 0, 0, 1, 1, 1, 1, 2, 2, 2, 2, 3 };
        static readonly float[] openX = { 0f, 0f, 0f, -3.5f, -7f, -10.5f, -14f, 3.5f, 7f, 10.5f, 14f, 0f };
        static readonly float[] openY = { -0.5f, -3.5f, 2.5f, 1.4f, 1.2f, 0.6f, -0.4f, 1.4f, 1.2f, 0.6f, -0.4f, 6.4f };
        static readonly float[] foldX = { 0f, 0f, 0f, -1.8f, -1.8f, -1.8f, -1.6f, 1.8f, 1.8f, 1.8f, 1.6f, 0f };
        static readonly float[] foldY = { -0.5f, -3.5f, 2.5f, 1.5f, 0f, -1.5f, -3.2f, 1.5f, 0f, -1.5f, -3.2f, 6.4f };

        int KindOf(Pawn part)
        {
            int i = parts.IndexOf(part);
            return i < 0 || i >= partKind.Length ? -1 : partKind[i];
        }

        void MakeParts()
        {
            RemoveParts();
            PawnKindDef body = DefDatabase<PawnKindDef>.GetNamedSilentFail("OS_Carey");
            PawnKindDef wing = DefDatabase<PawnKindDef>.GetNamedSilentFail("OS_CareyWing");
            PawnKindDef bill = DefDatabase<PawnKindDef>.GetNamedSilentFail("OS_CareyBill");
            if (body == null || wing == null || bill == null) return;
            for (int i = 0; i < partKind.Length; i++)
                parts.Add(PawnGenerator.GeneratePawn(partKind[i] == KBody ? body : partKind[i] == KBill ? bill : wing, null));
        }

        // Which part of her (if any) is under a point of the map, going by her drawn shape: the body and head, either
        // wing (spread or folded), and the bill. Returns the nearest hit part of that kind.
        public Pawn PartUnder(Vector3 at)
        {
            if (parts.Count < partKind.Length || !Touchable) return null;
            float s = Scale * (1f + 0.07f * alt);
            Vector3 f = RocDrawer.Dir(heading), r = new Vector3(f.z, 0f, -f.x);
            Vector3 d = new Vector3(at.x - pos.x, 0f, at.z - pos.y) / s;
            float lx = Vector3.Dot(d, r), ly = Vector3.Dot(d, f);
            bool folded = alt < 0.15f;
            int kind = -1;
            if (ly > 5.4f && ly < 7.6f && Mathf.Abs(lx) < 1.2f) kind = KBill;
            else if (Mathf.Abs(lx) <= (folded ? 2.9f : 2.4f) && ly >= -6.2f && ly <= 5.4f) kind = folded && Mathf.Abs(lx) > 1.3f ? (lx < 0f ? KLeft : KRight) : KBody;
            else if (!folded && Mathf.Abs(lx) <= 16.5f && ly >= -2.8f - Mathf.Abs(lx) * 0.1f && ly <= 3.6f) kind = lx < 0f ? KLeft : KRight;
            if (kind < 0) return null;
            Pawn best = null;
            float bd = float.MaxValue;
            for (int i = 0; i < partKind.Length; i++)
            {
                Pawn p = parts[i];
                if (partKind[i] != kind || p == null || !p.Spawned) continue;
                float dd = (p.DrawPos - at).sqrMagnitude;
                if (dd < bd) { bd = dd; best = p; }
            }
            return best;
        }

        void RemoveParts()
        {
            foot.Clear();
            for (int i = 0; i < parts.Count; i++) Discard(parts[i]);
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
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned) if (p is CareyPart && !parts.Contains(p)) stray.Add(p);
            foreach (Pawn p in stray) Discard(p);
        }

        void PlaceParts(int now)
        {
            if (!Touchable)
            {
                for (int i = 0; i < parts.Count; i++) if (parts[i] != null && parts[i].Spawned) parts[i].DeSpawn(DestroyMode.Vanish);
                foot.Clear();
                return;
            }
            if (parts.Count < partKind.Length || parts[0] == null || parts[0].Destroyed)
            {
                if (parts.Count == 0 || now % 60 == 0) MakeParts();
                if (parts.Count < partKind.Length) return;
            }
            bool folded = alt < 0.15f;
            for (int i = 0; i < partKind.Length; i++)
                Place(parts[i], folded ? Point(foldX[i], foldY[i]) : Point(openX[i], openY[i]));
            if (now % 5 == 0)
            {
                foot.Clear();
                if (folded)
                    for (float ly = -4.5f; ly <= 6.6f; ly += 0.9f)
                        for (float lx = -2.6f; lx <= 2.61f; lx += 0.9f)
                        {
                            IntVec3 c = RocFlight.Cell(Point(lx, ly));
                            if (c.InBounds(map)) foot.Add(c);
                        }
            }
            bool hostile = stage == Fighting && act != ADying;
            for (int i = 0; i < parts.Count; i++) SetHostile(parts[i], hostile);
        }

        void Place(Pawn p, Vector2 v)
        {
            if (p == null || p.Destroyed) return;
            IntVec3 c = RocFlight.Cell(v);
            if (!RocFlight.InSky(map, c)) { if (p.Spawned) p.DeSpawn(DestroyMode.Vanish); return; }
            if (c.Filled(map))
            {
                IntVec3 found = IntVec3.Invalid;
                for (int i = 1; i < 13; i++)
                {
                    IntVec3 x = c + GenRadial.RadialPattern[i];
                    if (RocFlight.InSky(map, x) && !x.Filled(map)) { found = x; break; }
                }
                if (!found.IsValid) { if (p.Spawned) p.DeSpawn(DestroyMode.Vanish); return; }
                c = found;
            }
            if (!p.Spawned) { GenSpawn.Spawn(p, c, map); return; }
            if (p.Position != c)
            {
                if (p.pather != null) p.pather.StopDead();
                p.Position = c;
            }
        }

        static MentalStateDef wrath;

        static void SetHostile(Pawn p, bool on)
        {
            if (p == null || !p.Spawned || p.mindState == null || p.mindState.mentalStateHandler == null) return;
            if (wrath == null) wrath = DefDatabase<MentalStateDef>.GetNamedSilentFail("OS_CareyWrath") ?? MentalStateDefOf.Manhunter;
            bool angry = p.MentalStateDef == wrath;
            if (on && !angry) p.mindState.mentalStateHandler.TryStartMentalState(wrath, null, true, true, false, null, true, false, false);
            else if (!on && p.MentalState != null) p.MentalState.RecoverFromState();
        }

        // ------------------------------------------------------------------ the vendetta: back with the next storm
        void MaybeReturn()
        {
            RocWorld w = RocWorld.Get;
            if (w == null || !w.careyVendetta || w.careySlain || !map.IsPlayerHome || Decks.IsDeck(map) || RocStrike.GodIsHere(map)) return;
            WeatherDef cur = map.weatherManager.curWeather;
            if (cur == null) return;
            bool stormy = cur.rainRate > 0.1f || cur.defName.IndexOf("Thunder", StringComparison.OrdinalIgnoreCase) >= 0 || cur.defName.IndexOf("Storm", StringComparison.OrdinalIgnoreCase) >= 0;
            if (!stormy || !Rand.Chance(0.35f)) return;
            StartFight(Mourning, null);
        }

        // ------------------------------------------------------------------ peace: her gifts (the egg was let hatch)
        static ThingDef remainsDef;

        // About once a fortnight she passes over high and lets something fall.
        void MaybeGift() { MaybeGift(false); }

        void MaybeGift(bool force)
        {
            RocWorld w = RocWorld.Get;
            if (w == null || (!force && (!w.careyFriend || w.careySlain || w.careyVendetta || !map.IsPlayerHome || Decks.IsDeck(map)))) return;
            if (!force && !Rand.Chance(2500f / (14f * 60000f))) return;
            IntVec3 at = IntVec3.Invalid;
            List<Pawn> folk = new List<Pawn>(map.mapPawns.FreeColonistsSpawned);
            folk.Shuffle();
            for (int i = 0; i < folk.Count && !at.IsValid; i++)
            {
                IntVec3 c = folk[i].Position + new IntVec3(Rand.RangeInclusive(-6, 6), 0, Rand.RangeInclusive(-6, 6));
                if (RocFlight.InSky(map, c) && !c.Roofed(map) && c.Standable(map)) at = c;
            }
            if (!at.IsValid) return;
            var gifts = new List<Thing>();
            float roll = Rand.Value;
            string what;
            if (roll < 0.25f) { gifts.Add(Make("OS_RocPinion", 1)); what = "one of her flight feathers, moulted"; }
            else if (roll < 0.55f) { gifts.Add(Make("OS_RocDown", Rand.RangeInclusive(15, 30))); what = "a drift of her down"; }
            else if (roll < 0.75f) { gifts.Add(Make("OS_GizzardStones", Rand.RangeInclusive(2, 4))); what = "a few smooth stones from her gizzard"; }
            else { Thing s = ThingMaker.MakeThing(ThingDefOf.Silver); s.stackCount = Rand.RangeInclusive(80, 160); gifts.Add(s); what = "a tangle of bright things from the tideline"; }
            gifts.RemoveAll(t => t == null);
            if (gifts.Count == 0) return;
            for (int i = 0; i < gifts.Count; i++) RocFx.Drop(map, gifts[i], RocFlight.Mid(at) + new Vector2(-3f, 2f), RocFlight.Mid(at), 2f, null);
            Messages.Message("Mother Carey passed over, high, and let something fall: " + what + ".", new LookTargets(at, map), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Make(string def, int count)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            if (d == null) return null;
            Thing t = ThingMaker.MakeThing(d);
            t.stackCount = Mathf.Clamp(count, 1, d.stackLimit);
            return t;
        }

        [DebugAction("Open Seas", "Mother Carey: a gift now (friendly route)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevGift()
        {
            IntVec3 at; CareySea s = DevHere(out at);
            if (s != null) s.MaybeGift(true);
        }

        // ------------------------------------------------------------------ the frame
        void DrawFight(float rt)
        {
            RocPose pose;
            bool grounded = alt < 0.1f;
            if (grounded) pose = RocPose.Folded;
            else if (act == AStoopFall || (act == AStoopMark && actTick > 60)) pose = RocPose.Stoop;
            else if (act == AGale && step >= 1)
            {
                float beat = 0.5f + 0.5f * Mathf.Sin(rt * 7f);
                pose = RocPose.Lerp(RocPose.Brake, RocPose.Up, beat * (step == 2 ? 0.9f : 0.3f));
            }
            else if (act == ACarry || ((act == ASnatch || act == AFetch) && alt < 0.9f)) pose = RocPose.Lerp(RocPose.Brake, RocPose.Soar, 0.3f);
            else
            {
                bool climbing = act == AClimb || act == ADowned;
                float beat = 0.5f + 0.5f * Mathf.Sin(rt * (climbing ? 5.2f : 1.4f) + 2.1f);
                pose = RocPose.Lerp(RocPose.Soar, RocPose.Up, beat * (climbing ? 0.85f : 0.16f));
            }
            float y = grounded ? RocDrawer.YUnder : RocDrawer.YBody;
            float look = act == ACall && step == 0 ? (actTick < 35 ? -30f : 30f) : 22f * turning;
            RocDrawer.Draw(V3(pos), heading, Scale, pose, look, fight == Mourning ? RocPaint.Mourning : RocPaint.Fair, false, alt, y, y);
            // what she holds
            for (int i = 0; i < carried.Count; i++) RocFx.DrawThing(carried[i], V3(Point(0f, 2.6f)), RocDrawer.YBody - 0.01f);
            // the stoop: her mark on the ground, stopping and shrinking
            if (act == AStoopMark)
            {
                int mark = fight == Mourning ? 80 : 120;
                float t = Mathf.Clamp01(actTick / (float)mark);
                RocDrawer.BlotAt(V3(aim), Mathf.Lerp(7f, 2.2f, t), 0.3f + 0.35f * t, RocDrawer.YShadow);
            }
            // the call: her petrels round whoever she has set them on
            if (act == ACall && step == 1 && foe != null && foe.Spawned) DrawPetrels(FoeAt(foe), 8, 1.6f, rt, true);
            // a net or a harpoon line on her
            if (Find.TickManager.TicksGame < heldUntil)
            {
                Vector3 at = V3(Point(0f, 0.5f));
                at.y = (grounded ? RocDrawer.YUnder : RocDrawer.YBody) + 0.03f;
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, Quaternion.AngleAxis(heading, Vector3.up), new Vector3(6.5f, 1f, 6.5f)), CareyLootTex.Net, 0);
            }
            // in mourning, the flocks
            if (FlocksUp)
            {
                float t = Find.TickManager.TicksGame;
                for (int i = 0; i < 3; i++)
                {
                    Vector2 c = FlockAt(i, t);
                    RocDrawer.BlotAt(V3(c), FlockR * 2.1f, 0.22f, RocDrawer.YShadow);
                    DrawPetrels(c, 10, FlockR * 0.55f, rt + i * 1.3f, true);
                    DrawPetrels(c, 8, FlockR * 0.95f, -rt * 0.8f + i, true);
                }
            }
        }

        // ------------------------------------------------------------------ in mourning: three flocks of petrels that block a line of fire
        public const float FlockR = 2.6f;
        public bool FlocksUp { get { return stage == Fighting && fight == Mourning && act != ADying; } }

        Vector2 FlockAt(int i, float t)
        {
            float a = i * 120f + t * 0.05f * (i == 1 ? -1f : 1f);
            float r = 7f + 3f * Mathf.Sin(t * 0.004f + i * 2.1f);
            return flockAnchor + RocFlight.Dir(a) * r;
        }

        public bool FlockBlocks(IntVec3 from, IntVec3 to)
        {
            Vector2 a = RocFlight.Mid(from), b = RocFlight.Mid(to), ab = b - a;
            float len2 = ab.sqrMagnitude, t = Find.TickManager.TicksGame;
            for (int i = 0; i < 3; i++)
            {
                Vector2 c = FlockAt(i, t);
                float k = len2 < 0.01f ? 0f : Mathf.Clamp01(Vector2.Dot(c - a, ab) / len2);
                if ((a + ab * k - c).sqrMagnitude < FlockR * FlockR) return true;
            }
            return false;
        }

        void DrawPetrels(Vector2 at, int n, float r, float rt, bool flying)
        {
            for (int i = 0; i < n; i++)
            {
                float a = i * 360f / n + (flying ? rt * 140f : Mathf.Sin(rt * 0.6f + i) * 6f);
                float rr = r * (flying ? 1f + 0.3f * Mathf.Sin(rt * 3f + i * 1.7f) : 0.6f + 0.4f * ((i * 7) % 5) / 4f);
                Vector2 p = at + RocFlight.Dir(a) * rr;
                RocDrawer.Sprite(RocDrawer.Petrel, V3(p), flying ? a + 90f : a * 2.3f, 0.9f, 0.9f, RocDrawer.YBody + 0.02f);
            }
        }

        // ------------------------------------------------------------------ dev menu
        static CareySea DevFight(out IntVec3 at)
        {
            CareySea s = DevHere(out at);
            if (s == null) return null;
            if (s.stage != Fighting) { s.StartFight(Fair, null); }
            return s;
        }

        [DebugAction("Open Seas", "Mother Carey: fight (fair weather)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevFair() { IntVec3 at; CareySea s = DevHere(out at); if (s != null) { if (s.stage == Fighting) s.fight = NoFight; s.StartFight(Fair, null); } }

        [DebugAction("Open Seas", "Mother Carey: fight (in mourning)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevMourning() { IntVec3 at; CareySea s = DevHere(out at); if (s != null) { if (s.stage == Fighting) s.fight = NoFight; s.StartFight(Mourning, null); } }

        [DebugAction("Open Seas", "Mother Carey: stoop now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevActStoop() { IntVec3 at; CareySea s = DevFight(out at); if (s != null) s.Begin(AStoopMark); }

        [DebugAction("Open Seas", "Mother Carey: snatch now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevActSnatch() { IntVec3 at; CareySea s = DevFight(out at); if (s != null) s.Begin(ASnatch); }

        [DebugAction("Open Seas", "Mother Carey: bombing run now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevActBomb() { IntVec3 at; CareySea s = DevFight(out at); if (s != null) s.Begin(AFetch); }

        [DebugAction("Open Seas", "Mother Carey: wing gale now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevActGale() { IntVec3 at; CareySea s = DevFight(out at); if (s != null) s.Begin(AGale); }

        [DebugAction("Open Seas", "Mother Carey: long call now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevActCall() { IntVec3 at; CareySea s = DevFight(out at); if (s != null) s.Begin(ACall); }

        [DebugAction("Open Seas", "Mother Carey: spit now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevActSpit() { IntVec3 at; CareySea s = DevFight(out at); if (s != null) s.Begin(ASpit); }

        [DebugAction("Open Seas", "Mother Carey: break her wing (ground her)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevGround() { IntVec3 at; CareySea s = DevFight(out at); if (s != null) { s.wingL = 0f; s.Downed(); } }

        [DebugAction("Open Seas", "Mother Carey: down to 30% health", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevHurt() { IntVec3 at; CareySea s = DevFight(out at); if (s != null) s.hp = s.maxHp * 0.3f; }

        [DebugAction("Open Seas", "Mother Carey: vendetta (back with the next storm)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevVendetta()
        {
            RocWorld w = RocWorld.Get;
            if (w == null) return;
            w.careyVendetta = true; w.careySlain = false;
            Messages.Message("Mother Carey will come back in mourning with the next storm on a home map.", MessageTypeDefOf.NeutralEvent, false);
        }

        [DebugAction("Open Seas", "Mother Carey: forget everything", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevForget()
        {
            RocWorld w = RocWorld.Get;
            if (w == null) return;
            w.careyVendetta = false; w.careySlain = false; w.careyAwayUntil = 0; w.careyRobbed = false; w.careyFriend = false;
            Messages.Message("Mother Carey remembers nothing of this colony.", MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
