// The Beachcomber, hurt. He does not want this fight and he is not good at it - he is the weakest of the leviathans
// by a long way (5000 health; the Feeder has 60000) - but he is still a crab the size of a barn.
//
// He turns on whoever hurt him (you, or a raider whose bullet went wide: then he fights them, not you). He keeps to
// the shore and the shallows, as always: stay well inland and he can only blow bubbles at you, and after a while he
// gives up and goes home in a sulk.
//
// What he does, every one of it shown on the ground before it lands:
//   the pinch       - his cutter (the slim left claw) darts out at one target: a cut, and the victim is thrown.
//   the claw slam   - his crusher (the big right claw) goes up, and comes down on a three-tile circle.
//   the scuttle     - he turns side-on and charges down a lane as wide as he is, then has to get his breath back.
//   bubbles         - he blows a string of big slow bubbles. They hardly hurt; whoever one bursts on is stunned.
//   the drop        - both claws up, four clicks in time, and on the fifth beat he brings them down: a ring of
//                     force runs out from him across seventeen tiles. Nearer is worse.
//   burrow          - he digs himself into the sand, and comes up under you. The ground cracks first.
// How to beat him:
//   - his claws are armoured far better than his shell (a hit on a claw says "clack!"): aim for the body;
//   - blunt blows and blasts stagger him: enough of them and he goes over on his back for a few seconds, legs in
//     the air, with no armour at all;
//   - the first time he is brought under 45% he bursts out of his shell (it is yours, with everything on it) and
//     runs for the sea, soft: he can be killed as he goes, or let go. If he gets away he comes back in time with a
//     new shell and a grudge - and the next fight is to the death.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public partial class CrabSea
    {
        public const int AtkPinch = 0, AtkSlam = 1, AtkCharge = 2, AtkBubbles = 3, AtkDrop = 4, AtkBurrow = 5;
        public const float DropRadius = 17f, SlamRadius = 3.3f, PinchRadius = 1.8f, BurstRadius = 4.8f, BubbleRadius = 1.7f;
        public const int DropRingTicks = 40;

        // ---- saved
        public Thing target;
        public bool foePlayer;
        public Faction foe;
        public int nextAttack, lastAttack = -1, noTargetTicks, farTicks, fightStart;
        public Vector3 lockAt;               // where the blow in hand will land
        public Vector3 chargeDir;
        public float chargeLeft, chargeLen;
        public float stagger, anger;
        public int angerTick, bubblesLeft;

        // ---- not saved
        readonly HashSet<int> hitOnce = new HashSet<int>();
        int lastRepath = -999;
        bool standOk;

        public float Rage { get { return visit == Visit.Fight ? 1f - HealthFrac : 0f; } }
        float Might { get { CrabWorld w = CrabWorld.Get; return 1f + 0.25f * Rage + (w != null && w.shed ? 0.15f : 0f); } }

        void ExposeFight()
        {
            Scribe_References.Look(ref target, "target");
            Scribe_Values.Look(ref foePlayer, "foePlayer");
            Scribe_References.Look(ref foe, "foe");
            Scribe_Values.Look(ref nextAttack, "nextAttack");
            Scribe_Values.Look(ref lastAttack, "lastAttack", -1);
            Scribe_Values.Look(ref noTargetTicks, "noTargetTicks");
            Scribe_Values.Look(ref farTicks, "farTicks");
            Scribe_Values.Look(ref fightStart, "fightStart");
            Scribe_Values.Look(ref lockAt, "lockAt");
            Scribe_Values.Look(ref chargeDir, "chargeDir");
            Scribe_Values.Look(ref chargeLeft, "chargeLeft");
            Scribe_Values.Look(ref chargeLen, "chargeLen");
            Scribe_Values.Look(ref stagger, "stagger");
            Scribe_Values.Look(ref anger, "anger");
            Scribe_Values.Look(ref angerTick, "angerTick");
            Scribe_Values.Look(ref bubblesLeft, "bubblesLeft");
            Scribe_Values.Look(ref yourShare, "yourShare");
            Scribe_Values.Look(ref wrathLetterVisit, "wrathLetterVisit", -1);
        }

        float yourShare;                 // hurt done to him by your people while his quarrel is with someone else
        int wrathLetterVisit = -1;       // the visit in which the letter about his turning on you last went out

        void ResetFight()
        {
            target = null; foe = null; foePlayer = false;
            nextAttack = 0; lastAttack = -1; noTargetTicks = 0; farTicks = 0;
            stagger = 0f; anger = 0f; bubblesLeft = 0; yourShare = 0f;
            hitOnce.Clear();
            lastRepath = -999;
        }

        // ------------------------------------------------------------------ being hurt
        // His own health, with his own armour: thick on the claws, less on the shell, none when he is soft or on his
        // back. The sea's own blows (waves, whirlpools) and the other leviathans do not hurt him.
        public void TakeHit(DamageInfo dinfo, Pawn part)
        {
            if (!active || Hidden || mode == Mode.Dying || mode == Mode.BurrowDown || mode == Mode.Shed) return;
            if (dinfo.Def == null || !dinfo.Def.harmsHealth) return;
            Thing by = dinfo.Instigator;
            if (by == null && !dinfo.Def.isExplosive) return;
            if (by != null && (by is CrabPart || Feeder.IsPart(by) || LeviathanSea.IsPart(by))) return;
            int tick = Find.TickManager.TicksGame;
            bool claw = part != null && segs.Count >= PartCount - 1 && (part == segs[3] || part == segs[4]);
            bool soft = skin == CrabPaint.Soft;
            float armor = soft ? 0f : skin == CrabPaint.Fresh ? 0.3f : 0.45f;
            if (claw) armor = soft ? 0.25f : 0.75f;
            float mult = soft ? 2f : 1f;
            if (mode == Mode.Flipped) { armor = 0f; mult = Mathf.Max(mult, 1.5f); }
            armor = Mathf.Max(0f, armor - Mathf.Clamp01(dinfo.ArmorPenetrationInt) * 0.4f);
            float dmg = dinfo.Amount * (1f - armor) * mult;
            if (dmg <= 0f) return;
            hp -= dmg;
            if (part != null && part.Spawned && Find.CurrentMap == map && tick - lastText >= 12)
            {
                lastText = tick;
                bool glance = claw && armor > 0.5f;
                MoteMaker.ThrowText(part.DrawPos + new Vector3(0f, 0f, 0.7f), map, (glance ? "clack! " : "") + Mathf.RoundToInt(dmg),
                    glance ? new Color(0.75f, 0.75f, 0.75f) : mode == Mode.Flipped || soft ? new Color(1f, 0.5f, 0.3f) : Color.white);
            }
            if (visit != Visit.Fight)
            {
                // a stray shot he forgives; more than that he does not
                if (tick - angerTick > 900) anger = 0f;
                angerTick = tick;
                anger += dmg;
                if (anger >= 35f || soft || hp <= 0f) Provoke(by, false);
                if (hp <= 0f) Slain();
                return;
            }
            if (hp <= 0f) { Slain(); return; }
            if (mode == Mode.Flee || mode == Mode.Sink) return;
            noTargetTicks = 0;
            if (!foePlayer && by != null && FeederSea.IsPlayers(by))
            {
                // his quarrel was with someone else. Join in against him and it is with you too.
                yourShare += dmg;
                if (yourShare >= 35f) TurnOnPlayer();
            }
            bool theirs = by != null && (foePlayer ? FeederSea.IsPlayers(by) : (foe != null ? by.Faction == foe : by == target));
            if (theirs && ValidTarget(by) && (!ValidTarget(target) || (!InReach(target) && InReach(by)))) target = by;
            bool heavy = dinfo.Def == DamageDefOf.Blunt || dinfo.Def.isExplosive;
            if (mode != Mode.Flipped) stagger += dmg * (heavy ? 1.6f : 0.8f);
            CrabWorld w = CrabWorld.Get;
            if (w != null && !w.shed && !soft && HealthFrac < 0.45f) { BeginShed(); return; }
            if (stagger >= 520f && CanFlip()) Flip();
        }

        bool CanFlip()
        {
            switch (mode)
            {
                case Mode.Stalk: case Mode.PinchWind: case Mode.Pinch: case Mode.SlamWind: case Mode.Slam: case Mode.ChargeWind: case Mode.ChargeRest:
                case Mode.BubbleWind: case Mode.Bubbles: case Mode.DropWind: case Mode.Drop: case Mode.Burst:
                    return emerge > 0.5f;
            }
            return false;
        }

        void Flip()
        {
            SetMode(Mode.Flipped, 420);
            stagger = 0f;
            Play("OS_Crab_Crack"); Play("OS_Crab_Slam");
            Shake(2.5f);
            for (int i = 0; i < 8; i++) Dust(ToWorld(Rand.Range(-6f, 6f), Rand.Range(-4f, 4f)), 2.6f);
            Messages.Message("The Beachcomber is knocked over onto his back! His belly has no armour at all.", new LookTargets(Cell, map), MessageTypeDefOf.PositiveEvent, false);
        }

        // ------------------------------------------------------------------ turning on someone
        public void Provoke(Thing by, bool forced)
        {
            if (!active || visit == Visit.Fight || crablingsOnly) return;
            int tick = Find.TickManager.TicksGame;
            CrabWorld w = CrabWorld.Get;
            if (by == null && forced) by = NearestColonist(300f);
            foePlayer = forced || (by != null && FeederSea.IsPlayers(by));
            foe = foePlayer ? Faction.OfPlayer : (by != null ? by.Faction : null);
            yourShare = 0f;
            bool wasRaving = mode == Mode.Rave;
            visit = Visit.Fight;
            focus = null;
            path.Clear(); pathAt = 0;
            hitOnce.Clear();
            fightStart = tick; noTargetTicks = 0; farTicks = 0; stagger = 0f;
            nextAttack = tick + 140;
            lastRepath = -999;
            target = ValidTarget(by) ? by : PickTarget();
            LookTargets look = new LookTargets(Cell, map);
            if (w != null && foePlayer) { w.fondness = 0; w.grudge = Mathf.Max(w.grudge, 3); }
            if (skin == CrabPaint.Soft)
            {
                // soft, he cannot fight at all: he runs
                Messages.Message(Under ? "The Beachcomber, soft and shell-less, cannot fight. He runs." : "The Beachcomber, soft and shell-less, cannot fight. He runs for the sea.", look, MessageTypeDefOf.NeutralEvent, false);
                Play("OS_Crab_Call");
                StartFlee();
                return;
            }
            SetMode(Mode.Stalk);
            Play("OS_Crab_Call"); Play("OS_Crab_Snap");
            Shake(2f);
            if (OpenSeasMod.Settings.fightMusic > 0.001f) CrabMusic.Prepare(true);
            if (!foePlayer)
            {
                Messages.Message("The Beachcomber has been hurt, and turns on " + (foe != null ? foe.Name : "whoever did it") + ".", look, MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            WrathLetter(wasRaving, look);
        }

        // His quarrel was with someone else, and your people have joined in on the wrong side.
        void TurnOnPlayer()
        {
            foePlayer = true;
            foe = Faction.OfPlayer;
            yourShare = 0f;
            CrabWorld w = CrabWorld.Get;
            if (w != null) { w.fondness = 0; w.grudge = Mathf.Max(w.grudge, 3); }
            if (OpenSeasMod.Settings.fightMusic > 0.001f) CrabMusic.Prepare(true);
            WrathLetter(false, new LookTargets(Cell, map));
        }

        // Once a visit: if he is driven off and you go on hurting him, he only turns round again.
        void WrathLetter(bool wasRaving, LookTargets look)
        {
            if (wrathLetterVisit == visitId)
            {
                Messages.Message("The Beachcomber turns on you again.", look, MessageTypeDefOf.ThreatSmall, false);
                return;
            }
            wrathLetterVisit = visitId;
            CrabWorld w = CrabWorld.Get;
            bool again = w != null && w.shed;
            Find.LetterStack.ReceiveLetter(again ? "The Beachcomber will not run this time" : wasRaving ? "The music changes" : "The Beachcomber turns on you",
                (again
                    ? "You have hurt the Beachcomber again. He remembers the last time. He raises both claws, and there is no question of his running now: this goes on until he is dead or you are out of his reach.\n\n"
                    : "You have hurt the Beachcomber. He rears back, eyes straight up on their stalks, both claws open - and then he comes at you, sideways, faster than anything that size should move.\n\n") +
                (Under ? "He is too big for narrow places and cannot come into your rooms; rock, walls and shut doors stop his bubbles and the shock of his claws." : "He keeps to the shore and the shallows.") + " His claws are armoured far better than his shell: aim for the body. Blunt blows and blasts stagger him - enough, and he goes over on his back. Watch the ground: everything he does is marked there before it lands." +
                (again ? "" : "\n\nHe is the least of the things in this sea, and he does not want this. Hurt him badly enough and he will leave his shell behind and run."),
                LetterDefOf.ThreatBig, look);
        }

        // Whose side a pawn is on, in his eyes.
        bool IsFoe(Pawn p) { return foePlayer ? FeederSea.IsPlayers(p) : (foe != null ? p.Faction == foe : p == target); }

        // While his quarrel is with someone else he takes care not to hit you or yours.
        bool Spared(Thing t) { return !foePlayer && FeederSea.IsPlayers(t); }

        // Somewhere he can walk up to: the water, the beach and a little way in. Further up he can only blow bubbles.
        bool InReach(Thing t) { return nav == null || (nav.under ? nav.NearestOk(t.Position, 9).IsValid : nav.IsWater(t.Position) || nav.Inland(t.Position) <= CrabNav.MaxInland + 14); }

        public bool ValidTarget(Thing t)
        {
            if (t == null || !t.Spawned || t.Map != map || !Bands.InSea(map, t.Position)) return false;
            Pawn p = t as Pawn;
            if (p != null && (p.Dead || p.Downed || p is CrabPart || Feeder.IsPart(p) || LeviathanSea.IsPart(p))) return false;
            if (p == null && !(t is Building)) return false;
            Vector3 d = t.DrawPos - pos; d.y = 0f;
            return d.sqrMagnitude <= 75f * 75f;
        }

        Thing PickTarget()
        {
            // the nearest he can get at; failing that, the nearest he can at least blow bubbles at
            Thing best = null, far = null;
            float bd = float.MaxValue, fd = 45f * 45f;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                bool theirs = foePlayer ? (FeederSea.IsPlayers(p) && (p.RaceProps == null || !p.RaceProps.Animal || p.Faction == Faction.OfPlayer)) : (foe != null && p.Faction == foe);
                if (!theirs || p.Flying || !ValidTarget(p)) continue;
                float d = (p.DrawPos - pos).sqrMagnitude;
                if (InReach(p)) { if (d < bd) { bd = d; best = p; } }
                else if (d < fd) { fd = d; far = p; }
            }
            return best ?? far;
        }

        // ------------------------------------------------------------------ the fight, tick by tick
        void StepFight(int tick)
        {
            stagger = Mathf.Max(0f, stagger - 0.3f);
            Vector3 tp = ValidTarget(target) ? target.DrawPos : lockAt;
            tp.y = 0f;
            switch (mode)
            {
                case Mode.Stalk:
                    StepStalk(tick);
                    break;

                // ---- the pinch
                case Mode.PinchWind:
                    if (modeTick < 34 && ValidTarget(target)) lockAt = tp;
                    Face(lockAt, 4f);
                    if (modeTick == 34) lockAt = ToWorldV(ClampReach(1, ToLocal(lockAt)));
                    if (modeTick >= modeLen) { PinchHit(); SetMode(Mode.Pinch, 45); }
                    break;
                case Mode.Pinch:
                    if (modeTick >= modeLen) Recover(tick);
                    break;

                // ---- the claw slam
                case Mode.SlamWind:
                    if (modeTick < 48 && ValidTarget(target)) lockAt = tp;
                    Face(lockAt, 3f);
                    if (modeTick == 48) lockAt = ToWorldV(ClampReach(0, ToLocal(lockAt)));
                    if (modeTick >= modeLen)
                    {
                        Click(0, 1f);
                        Play("OS_Crab_Slam");
                        Shake(3f);
                        Strike(lockAt, SlamRadius, DamageDefOf.Blunt, 24f, 36f, 0.3f, 110, 2, 3, 190f, Vector3.zero, null);
                        for (int i = 0; i < 10; i++) Dust(lockAt + Circle(Rand.Range(0f, SlamRadius)), 2.4f);
                        SetMode(Mode.Slam, 60);
                    }
                    break;
                case Mode.Slam:
                    if (modeTick >= modeLen) Recover(tick);
                    break;

                // ---- the scuttle charge
                case Mode.ChargeWind:
                    {
                        if (modeTick < 50 && ValidTarget(target))
                        {
                            Vector3 d = tp - pos; d.y = 0f;
                            if (d.sqrMagnitude > 4f) { chargeDir = d.normalized; chargeLen = Lane(chargeDir, d.magnitude + 9f); }
                        }
                        float a = AngleOf(chargeDir);
                        float left = Mathf.Abs(Mathf.DeltaAngle(facing, a + 90f)), right = Mathf.Abs(Mathf.DeltaAngle(facing, a - 90f));
                        Turn(left < right ? a + 90f : a - 90f, 3.5f);
                        if (modeTick % 14 == 0) Dust(ToWorld(Rand.Range(-6f, 6f), Rand.Range(-4f, 3f)), 2f);
                        if (modeTick >= modeLen)
                        {
                            if (chargeLen < 6f) { Recover(tick); break; }
                            chargeLeft = chargeLen;
                            hitOnce.Clear();
                            Play("OS_Crab_Scuttle"); Play("OS_Crab_Chitter");
                            SetMode(Mode.Charge);
                        }
                    }
                    break;
                case Mode.Charge:
                    {
                        float step = 0.42f;
                        Vector3 next = pos + chargeDir * step;
                        if (chargeLeft <= 0f || !nav.Ok(next)) { Shake(1.5f); SetMode(Mode.ChargeRest, Mathf.RoundToInt(85f - 25f * Rage)); break; }
                        pos = next;
                        chargeLeft -= step;
                        Trample();
                        if (modeTick % 3 == 0) Dust(ToWorld(Rand.Range(-5.5f, 5.5f), Rand.Range(-4f, 3f)), 2.4f);
                    }
                    break;
                case Mode.ChargeRest:
                    if (modeTick >= modeLen) Recover(tick);
                    break;

                // ---- bubbles
                case Mode.BubbleWind:
                    Face(tp, 2.5f);
                    if (modeTick == 0) Play("OS_Crab_Blub");
                    if (modeTick >= modeLen) { bubblesLeft = 6 + Mathf.RoundToInt(3f * Rage); SetMode(Mode.Bubbles); }
                    break;
                case Mode.Bubbles:
                    Face(tp, 1.5f);
                    if (modeTick % 9 == 0)
                    {
                        if (bubblesLeft-- > 0) Blow(tick);
                        else { Recover(tick); break; }
                    }
                    break;

                // ---- the drop
                case Mode.DropWind:
                    Face(tp, 1.5f);
                    if (modeTick % 28 == 0) { Click(0, 0.7f + 0.1f * (modeTick / 28)); Click(1, 0.7f + 0.1f * (modeTick / 28)); }
                    if (modeTick >= modeLen)
                    {
                        hitOnce.Clear();
                        Play("OS_Crab_Slam"); Play("OS_Crab_Snap");
                        Shake(5f);
                        CrabMusic.Duck(0.5f);
                        SetMode(Mode.Drop, 110);
                    }
                    break;
                case Mode.Drop:
                    if (modeTick >= 0 && modeTick <= DropRingTicks)
                    {
                        float r = DropRadius * modeTick / (float)DropRingTicks;
                        RingHit(r);
                        if (modeTick % 2 == 0) for (int i = 0; i < 5; i++) Dust(pos + Circle(r), 1.8f);
                    }
                    if (modeTick >= modeLen) Recover(tick);
                    break;

                // ---- burrow and burst
                case Mode.BurrowDown:
                    presence = Mathf.MoveTowards(presence, 0f, 1f / 80f);
                    if (modeTick == 0) Play("OS_Crab_Dig");
                    if (modeTick % 6 == 0) Dust(ToWorld(Rand.Range(-5.5f, 5.5f), Rand.Range(-4f, 3f)), 2.6f);
                    if (modeTick >= modeLen) { presence = 0f; SetMode(Mode.Burrowed, Rand.RangeInclusive(130, 180)); }
                    break;
                case Mode.Burrowed:
                    {
                        int left = modeLen - modeTick;
                        if (left == 95)
                        {
                            if (ValidTarget(target)) { IntVec3 c = BurstSpot(target.Position); if (c.IsValid) lockAt = c.ToVector3Shifted(); }
                            Play("OS_Crab_Dig"); Shake(1.2f);
                        }
                        if (left < 95 && modeTick % 7 == 0) Dust(lockAt + Circle(Rand.Range(0f, BurstRadius * 0.8f)), 1.6f);
                        if (left <= 0)
                        {
                            pos = new Vector3(lockAt.x, 0f, lockAt.z);
                            presence = 1f;
                            UpdateEmerge(); emerge = Mathf.Max(emerge, 0.7f);
                            if (ValidTarget(target)) { Vector3 d = target.DrawPos - pos; d.y = 0f; if (d.sqrMagnitude > 0.5f) facing = AngleOf(d); }
                            path.Clear(); lastRepath = -999;
                            Play("OS_Crab_Slam"); Play("OS_Crab_Call", 0.8f);
                            Shake(4f);
                            Strike(pos, BurstRadius, DamageDefOf.Blunt, 22f, 32f, 0.3f, 100, 4, 6, 170f, Vector3.zero, null);
                            for (int i = 0; i < 14; i++) Dust(pos + Circle(Rand.Range(1f, 6.5f)), 2.8f);
                            SetMode(Mode.Burst, 50);
                        }
                    }
                    break;
                case Mode.Burst:
                    if (modeTick >= modeLen) Recover(tick);
                    break;

                // ---- on his back
                case Mode.Flipped:
                    if (modeTick % 50 == 10) Play("OS_Crab_Chitter", 0.7f);
                    if (modeTick >= modeLen)
                    {
                        Play("OS_Crab_Scuttle");
                        for (int i = 0; i < 6; i++) Dust(ToWorld(Rand.Range(-6f, 6f), Rand.Range(-4f, 4f)), 2.2f);
                        Recover(tick);
                    }
                    break;

                // ---- out of his shell, and away
                case Mode.Shed:
                    if (modeTick == 40 || modeTick == 85) { Play("OS_Crab_Crack"); Shake(1.2f); }
                    if (modeTick >= modeLen) CastShellAndRun(tick);
                    break;
                case Mode.Flee:
                    if (Advance(FleeSpeed, true) || Stuck) SetMode(Mode.Sink, SinksIn ? 120 : 50);
                    break;
                case Mode.Sink:
                    presence = Mathf.MoveTowards(presence, 0f, 1f / Mathf.Max(1, modeLen));
                    if (SinksIn && modeTick % 8 == 0) Dust(ToWorld(Rand.Range(-5f, 5f), Rand.Range(-4f, 3f)), 2.4f);
                    if (presence <= 0f) Escaped(tick);
                    break;

                case Mode.Dying:
                    if (modeTick == 60 || modeTick == 150) Dust(ToWorld(Rand.Range(-5f, 5f), Rand.Range(-4f, 3f)), 3f);
                    if (modeTick >= modeLen) { DropRemains(); End(false); }
                    break;

                default:
                    SetMode(Mode.Stalk);
                    break;
            }
        }

        Vector3 ToWorldV(Vector2 local) { return ToWorld(local.x, local.y); }
        static Vector3 Circle(float r) { float a = Rand.Range(0f, 6.2832f); return new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r); }

        void Recover(int tick)
        {
            SetMode(Mode.Stalk);
            nextAttack = tick + Mathf.RoundToInt(Rand.Range(70f, 150f) / (1f + 0.6f * Rage));
        }

        // Closing on his target, keeping his front to it, and picking what to do next.
        void StepStalk(int tick)
        {
            presence = Mathf.MoveTowards(presence, 1f, 1f / 60f);
            if (!ValidTarget(target)) target = PickTarget();
            if (target == null)
            {
                if (++noTargetTicks > 480) Calm("The Beachcomber looks about, finds no one left to be angry at, and goes home.");
                return;
            }
            noTargetTicks = 0;
            Vector3 tp = target.DrawPos; tp.y = 0f;
            Vector3 to = tp - pos; to.y = 0f;
            float d = to.magnitude;
            if (tick - lastRepath >= 45)
            {
                lastRepath = tick;
                standOk = false;
                EnsureNav(false);
                IntVec3 here = nav.NearestOk(Cell, 6);
                if (here.IsValid)
                {
                    nav.Flood(here);
                    IntVec3 stand = StandNear(target.Position, 6.5f);
                    bool can = stand.IsValid;
                    if (!can) stand = nav.NearestReached(target.Position, 40);        // up at the top of the beach, clicking at you
                    if (stand.IsValid)
                    {
                        List<Vector3> p = nav.PathTo(stand);
                        if (p != null && p.Count > 0) { p[0] = pos; path = p; pathAt = 0; standOk = can; }
                        else path.Clear();
                    }
                    else path.Clear();
                }
                else path.Clear();
            }
            if (d > 7.6f && path.Count > 0) Advance(HurrySpeed * (1f + 0.35f * Rage), false);
            else if (d < 4.6f && d > 0.01f)
            {
                Vector3 back = pos - to / d * 0.04f;
                if (nav.Ok(back)) pos = back;
            }
            Face(tp, 2.4f);
            if (!standOk || d > 24f) farTicks++; else farTicks = Mathf.Max(0, farTicks - 3);
            if (farTicks > 1500) { Calm(Under ? "The Beachcomber cannot get at you in there. He clicks at you for a while, loses heart, and goes." : "The Beachcomber cannot get at you up there. He clicks at you for a while, loses heart, and goes back to the sea."); return; }
            if (tick < nextAttack || presence < 0.99f) return;
            int a = ChooseAttack(d);
            if (a < 0 || !DoAttack(a, tick)) nextAttack = tick + 45;
        }

        int FoesWithin(float r)
        {
            int n = 0;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (p is CrabPart || p.Dead || p.Downed || !IsFoe(p)) continue;
                Vector3 o = p.DrawPos - pos; o.y = 0f;
                if (o.sqrMagnitude <= r * r) n++;
            }
            return n;
        }

        int ChooseAttack(float d)
        {
            var w = new float[6];
            if (d <= 10.5f) { w[AtkPinch] = 3f; w[AtkSlam] = 3f; }
            if (d <= 14f && HealthFrac < 0.85f) w[AtkDrop] = 1.2f + 0.6f * Mathf.Min(3, FoesWithin(DropRadius));
            if (d >= 9f && d <= 32f && Lane((target.DrawPos - pos).normalized, d + 9f) >= d - 3f) w[AtkCharge] = 2.6f;
            if (d >= 6f && d <= 40f) w[AtkBubbles] = d > 11f ? 3f : 1f;
            if (d > 12f && BurstSpot(target.Position).IsValid) w[AtkBurrow] = farTicks > 240 ? 5f : 1.3f;
            if (lastAttack >= 0) w[lastAttack] *= 0.25f;
            float total = 0f;
            for (int i = 0; i < w.Length; i++) total += w[i];
            if (total <= 0f) return -1;
            float r = Rand.Value * total;
            for (int i = 0; i < w.Length; i++) { r -= w[i]; if (r <= 0f && w[i] > 0f) return i; }
            return -1;
        }

        public bool DoAttack(int which, int tick)
        {
            if (visit != Visit.Fight || mode != Mode.Stalk) return false;
            if (!ValidTarget(target)) target = PickTarget();
            if (target == null) return false;
            Vector3 tp = target.DrawPos; tp.y = 0f;
            Vector3 to = tp - pos; to.y = 0f;
            float d = to.magnitude;
            float quick = 1f / (1f + 0.35f * Rage);
            switch (which)
            {
                case AtkPinch:
                    if (d > 12f) return false;
                    lockAt = tp;
                    SetMode(Mode.PinchWind, Mathf.RoundToInt(58f * quick));
                    break;
                case AtkSlam:
                    if (d > 12f) return false;
                    lockAt = tp;
                    SetMode(Mode.SlamWind, Mathf.RoundToInt(84f * quick));
                    break;
                case AtkCharge:
                    if (d < 3f) return false;
                    chargeDir = to / d;
                    chargeLen = Lane(chargeDir, d + 9f);
                    if (chargeLen < 6f) return false;
                    SetMode(Mode.ChargeWind, Mathf.RoundToInt(88f * quick));
                    break;
                case AtkBubbles:
                    lockAt = tp;
                    SetMode(Mode.BubbleWind, 55);
                    break;
                case AtkDrop:
                    lockAt = tp;
                    SetMode(Mode.DropWind, 112);
                    break;
                case AtkBurrow:
                    {
                        IntVec3 c = BurstSpot(target.Position);
                        if (!c.IsValid) return false;
                        lockAt = c.ToVector3Shifted();
                        SetMode(Mode.BurrowDown, 80);
                    }
                    break;
                default:
                    return false;
            }
            lastAttack = which;
            return true;
        }

        // How far he can run along dir from where he stands (cells), up to max.
        float Lane(Vector3 dir, float max)
        {
            EnsureNav(false);
            max = Mathf.Min(max, 34f);
            float len = 0f;
            for (float s = 1f; s <= max; s += 1f)
            {
                if (!nav.Ok(pos + dir * s)) break;
                len = s;
            }
            return len;
        }

        // Where he can come up near c: somewhere he fits, a little off from where he is now.
        IntVec3 BurstSpot(IntVec3 c)
        {
            EnsureNav(false);
            IntVec3 spot = Under ? DeepBurstSpot(c) : nav.NearestOk(c, 8);
            if (!spot.IsValid) return IntVec3.Invalid;
            if ((spot.ToVector3Shifted() - pos).sqrMagnitude < 36f) return IntVec3.Invalid;
            return spot;
        }

        // ------------------------------------------------------------------ blows
        // Everything within r of c is struck. dir: the way the struck are thrown (zero = away from him). once: those
        // already struck by this attack.
        int Strike(Vector3 c, float r, DamageDef def, float lo, float hi, float pen, int stun, int shoveLo, int shoveHi, float buildDmg, Vector3 dir, HashSet<int> once)
        {
            int n = 0;
            float m = Might;
            foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
            {
                if (p is CrabPart || Feeder.IsPart(p) || LeviathanSea.IsPart(p) || p.Dead || Favor.Has(p) || Spared(p) || !Bands.InSea(map, p.Position)) continue;
                bool veh = Mover.IsVehicle(p);
                Vector3 o = p.DrawPos - c; o.y = 0f;
                if (o.magnitude > r + (veh ? 1.5f : 0.3f)) continue;
                if (once != null && !once.Add(p.thingIDNumber)) continue;
                Hurt(p, def, Rand.Range(lo, hi) * m, pen, stun, shoveLo, shoveHi, dir);
                n++;
            }
            if (buildDmg > 0f)
            {
                var done = new HashSet<Thing>();
                int ri = Mathf.CeilToInt(r);
                IntVec3 cc = CellOf(c);
                for (int dz = -ri; dz <= ri; dz++)
                    for (int dx = -ri; dx <= ri; dx++)
                    {
                        IntVec3 x = new IntVec3(cc.x + dx, 0, cc.z + dz);
                        if (!x.InBounds(map) || (x.ToVector3Shifted() - c).sqrMagnitude > r * r) continue;
                        Building b = x.GetEdifice(map);
                        if (b == null || !b.def.useHitPoints || Spared(b) || !done.Add(b)) continue;
                        b.TakeDamage(new DamageInfo(DamageDefOf.Blunt, buildDmg * Rand.Range(0.8f, 1.2f) * m, 1f, -1f, headPawn));
                    }
            }
            return n;
        }

        void Hurt(Pawn p, DamageDef def, float amount, float pen, int stun, int shoveLo, int shoveHi, Vector3 dir)
        {
            bool veh = Mover.IsVehicle(p);
            if (dir.sqrMagnitude < 0.01f) { dir = p.DrawPos - pos; dir.y = 0f; }
            IntVec3 step = Mover.StepFor(new Vector2(dir.x, dir.z));
            p.TakeDamage(new DamageInfo(def, amount * (veh ? 3f : 1f) * (p.Downed ? 0.4f : 1f), pen, -1f, headPawn));
            if (!p.Spawned || p.Dead) return;
            if (CareyGear.Glides(p)) stun /= 4;                          // Mother Carey's mantle: thrown, they glide
            if (!veh && stun > 0 && p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(stun, headPawn, false, true, false);
            if (shoveHi > 0) Mover.TryShove(p, step, veh ? Mathf.Max(1, shoveLo / 3) : Rand.RangeInclusive(shoveLo, shoveHi), true);
        }

        void PinchHit()
        {
            Click(1, 1f);
            int n = Strike(lockAt, PinchRadius, DamageDefOf.Cut, 16f, 24f, 0.35f, 70, 5, 8, 80f, Vector3.zero, null);
            Dust(lockAt, 2f);
            if (n > 0) Shake(1f);
        }

        // The charge: whatever his shell runs over.
        void Trample()
        {
            float m = Might;
            foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
            {
                if (p is CrabPart || Feeder.IsPart(p) || LeviathanSea.IsPart(p) || p.Dead || Favor.Has(p) || Spared(p)) continue;
                Vector2 l = ToLocal(p.DrawPos);
                if (Mathf.Abs(l.x) > 5.7f || l.y < -4.4f || l.y > 3.8f) continue;
                if (!hitOnce.Add(p.thingIDNumber)) continue;
                Hurt(p, DamageDefOf.Blunt, Rand.Range(20f, 30f) * m, 0.3f, 90, 4, 6, chargeDir);
            }
            if (modeTick % 4 != 0) return;
            foreach (IntVec3 c in foot)
            {
                Building b = c.GetEdifice(map);
                if (b == null || !b.def.useHitPoints || Spared(b) || !hitOnce.Add(b.thingIDNumber)) continue;
                b.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(70f, 120f) * m, 1f, -1f, headPawn));
            }
        }

        // The drop's ring, as it passes radius r.
        void RingHit(float r)
        {
            float m = Might;
            foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
            {
                if (p is CrabPart || Feeder.IsPart(p) || LeviathanSea.IsPart(p) || p.Dead || Favor.Has(p) || Spared(p) || !Bands.InSea(map, p.Position)) continue;
                Vector3 o = p.DrawPos - pos; o.y = 0f;
                float d = o.magnitude;
                if (d > r + 0.4f || d < r - 1.6f) continue;
                if (!hitOnce.Add(p.thingIDNumber)) continue;
                if (Under && !ClearLine(pos, p.DrawPos)) continue;       // under the sea it is a shock through the water: rock, walls and shut doors stop it
                bool near = d < 6.5f;
                Hurt(p, DamageDefOf.Blunt, (near ? Rand.Range(20f, 28f) : Rand.Range(11f, 17f)) * m, 0.2f, near ? 120 : 80, near ? 4 : 2, near ? 5 : 3, Vector3.zero);
            }
        }

        void Blow(int tick)
        {
            // at whoever is fighting him, one each if there are several
            Thing at = target;
            var foes = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (!IsFoe(p) || !ValidTarget(p)) continue;
                Vector3 o = p.DrawPos - pos; o.y = 0f;
                if (o.sqrMagnitude < 42f * 42f) foes.Add(p);
            }
            if (foes.Count > 0 && Rand.Chance(0.6f)) at = foes.RandomElement();
            if (at == null || !at.Spawned) return;
            Vector3 to = at.DrawPos + Circle(Rand.Range(0f, 2.3f)); to.y = 0f;
            Vector3 from = ToWorld(Rand.Range(-0.8f, 0.8f), 3.5f);
            if (Under) to = BubbleEnd(from, to);                 // it does not drift through rock
            float dist = (to - from).magnitude;
            bubbles.Add(new CrabBubble { from = from, at = to, launchTick = tick, fireTick = tick + Mathf.Clamp(Mathf.RoundToInt(dist * 4.2f), 75, 170) });
            if (bubblesLeft % 2 == 0) Play("OS_Crab_Blub", 0.6f);
        }

        void TickBubbles(int tick)
        {
            for (int i = bubbles.Count - 1; i >= 0; i--)
            {
                CrabBubble b = bubbles[i];
                if (tick < b.fireTick) continue;
                bubbles.RemoveAt(i);
                Play("OS_Crab_Pop", 0.85f);
                Strike(b.at, BubbleRadius, DamageDefOf.Blunt, 3f, 5f, 0f, 150, 0, 0, 0f, Vector3.zero, null);
                if (Under) Deep.Splash(b.at, map, 3.2f, 3f);          // a burst of small bubbles, no spray
                else if (Find.CurrentMap == map)
                {
                    IntVec3 c = CellOf(b.at);
                    if (c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(b.at, map, 3.2f, 3f);
                }
            }
        }

        // ------------------------------------------------------------------ how it ends
        void BeginShed()
        {
            SetMode(Mode.Shed, 130);
            bubbles.Clear();
            Play("OS_Crab_Crack"); Play("OS_Crab_Call");
            Shake(2f);
            Messages.Message("The Beachcomber's shell splits down the back. He is tearing himself out of it!", new LookTargets(Cell, map), MessageTypeDefOf.PositiveEvent, false);
        }

        void CastShellAndRun(int tick)
        {
            CrabWorld w = CrabWorld.Get;
            IntVec3 at = DropCell;
            Thing shell = CrabLoot.DropShell(map, at, facing, w);
            skin = CrabPaint.Soft;
            if (w != null) { w.shed = true; w.lastMolt = tick; }
            Play("OS_Crab_Crack"); Play("OS_Crab_Blub");
            Shake(2.5f);
            LookTargets look = shell != null ? new LookTargets(shell) : new LookTargets(at, map);
            try { CrabLoot.GiveFirst(map, at, w); }
            catch (Exception e) { Log.Error("[Open Seas] crab loot: " + e); }
            if (foePlayer)
                Find.LetterStack.ReceiveLetter("The Beachcomber leaves his shell and runs",
                    "With a crack like a mast going, the Beachcomber bursts out of the back of his own shell and bolts for the " + (Under ? "dark water" : "sea") + ": pale, soft, half his size and twice as fast.\n\n" +
                    "The shell is yours, with everything he had stuck to it over the years - take it apart for its chitin. He can be killed as he runs: he has no armour at all now. Or you can let him go.\n\n" +
                    "If he gets away he will grow a new shell and, in time, come back. He will remember this. He will not run a second time.",
                    LetterDefOf.PositiveEvent, look);
            StartFlee();
        }

        void StartFlee()
        {
            target = null;
            bubbles.Clear();
            EnsureNav(false);
            IntVec3 here = nav.NearestOk(Cell, 8);
            if (here.IsValid)
            {
                nav.Flood(here);
                if (Under)
                {
                    // out over the rim of the level (or, with no way there, down into the floor)
                    List<Vector3> out2 = RimRoute();
                    if (out2 != null) { path = out2; pathAt = 0; SetMode(Mode.Flee); return; }
                }
                IntVec3 deep = nav.DeepCell();
                if (deep.IsValid)
                {
                    List<Vector3> p = nav.PathTo(deep);
                    if (p != null && p.Count > 0) { p[0] = pos; path = p; pathAt = 0; SetMode(Mode.Flee); return; }
                }
            }
            SetMode(Mode.Sink, 120);
        }

        void Escaped(int tick)
        {
            quietUntil = tick + 60000 * 9;
            CrabWorld w = CrabWorld.Get;
            if (w != null && foePlayer) w.grudge = Mathf.Max(w.grudge, 3);
            if (foePlayer) Messages.Message("The Beachcomber is gone into the deep water. It will be a while before he shows himself again.", new LookTargets(Cell, map), MessageTypeDefOf.NeutralEvent, false);
            End(false);
        }

        // The fight ends with no one beaten: he goes home, and sulks.
        void Calm(string why)
        {
            Messages.Message(why, new LookTargets(Cell, map), MessageTypeDefOf.NeutralEvent, false);
            visit = Visit.Comb;
            target = null;
            bubbles.Clear();
            quietUntil = Find.TickManager.TicksGame + 60000 * 5;
            mode = Mode.Idle;
            BeginLeave(true);
        }

        public void Slain()
        {
            if (mode == Mode.Dying) return;
            visit = Visit.Fight;
            SetMode(Mode.Dying, 260);
            hp = 0f;
            target = null;
            bubbles.Clear();
            CrabWorld w = CrabWorld.Get;
            if (w != null) w.slain = true;
            Play("OS_Crab_Call"); Play("OS_Crab_Crack");
            Shake(3f);
        }

        void DropRemains()
        {
            CrabWorld w = CrabWorld.Get;
            IntVec3 at = DropCell;
            Thing first = null;
            // his carcass, where he folded up: what is left of him stays in it until it is carved or broken open
            // (facing is degrees clockwise from north; a carcass's heading is radians from east, the other way round)
            LeviathanCarcass body = Carcass.Open(map, at, "Crab", (90f - facing) * Mathf.Deg2Rad, false);
            if (body != null) { body.variant = skin; at = body.Position; }
            try { first = CrabLoot.GiveFinal(map, at, facing, w, skin != CrabPaint.Soft); }
            catch (Exception e) { Log.Error("[Open Seas] crab loot: " + e); }
            string note = Carcass.Note;
            Carcass.Close();
            Find.LetterStack.ReceiveLetter("The Beachcomber is dead",
                "The Beachcomber folds his legs under him, one pair at a time, lays his claws down in front of his face, and is still. The crablings in the shallows go quiet, and then they are gone.\n\n" +
                "What is left: his great cutting claw, the stone of balance from behind his eyes, his meat and his shell. There will be no more trades, and no more dancing on your beach - unless his castanets can still call something up out of the water." + note,
                LetterDefOf.NeutralEvent, first != null ? new LookTargets(first) : new LookTargets(at, map));
        }

        // ------------------------------------------------------------------ his claws, fighting
        void FightClawPose(int c, float side, float t, ref Vector2 tip, ref float open, ref float lift)
        {
            Vector2 rest = new Vector2(CrabArt.RestTipX[c], CrabArt.RestTipY[c]);
            switch (mode)
            {
                case Mode.PinchWind:
                    if (c == 1) { tip = Vector2.Lerp(rest, new Vector2(-4.8f, 3.4f), Smooth(t / 28f)); open = 44f; lift = 0.3f; }
                    break;
                case Mode.Pinch:
                    if (c == 1)
                    {
                        Vector2 at = ClampReach(1, ToLocal(lockAt));
                        if (t < 5f) { tip = Vector2.Lerp(new Vector2(-4.8f, 3.4f), at, t / 5f); open = 44f; }
                        else { tip = Vector2.Lerp(at, rest, Smooth((t - 22f) / 22f)); open = 0f; }
                    }
                    break;
                case Mode.SlamWind:
                    if (c == 0) { tip = Vector2.Lerp(rest, new Vector2(5.4f, 5.4f), Smooth(t / 40f)); lift = Smooth(t / 50f); open = 22f; }
                    break;
                case Mode.Slam:
                    if (c == 0)
                    {
                        Vector2 at = ClampReach(0, ToLocal(lockAt));
                        if (t < 5f) { tip = Vector2.Lerp(new Vector2(5.4f, 5.4f), at, t / 5f); lift = 1f - t / 5f; }
                        else tip = Vector2.Lerp(at, rest, Smooth((t - 32f) / 28f));
                        open = 3f;
                    }
                    break;
                case Mode.ChargeWind: case Mode.Charge:
                    tip = new Vector2(side * 1.4f, 5.0f); open = 0f;
                    break;
                case Mode.ChargeRest:
                    tip = new Vector2(side * 3.6f, 5.3f + 0.25f * Mathf.Sin(t * 0.35f)); open = 18f;
                    break;
                case Mode.BubbleWind: case Mode.Bubbles:
                    tip = new Vector2(side * 7.0f, 3.6f); open = 24f;
                    break;
                case Mode.DropWind:
                    {
                        float ph = (t % 28f) / 28f;
                        tip = new Vector2(side * 4.6f, 7.0f + 0.3f * Mathf.Sin(t * 0.22f));
                        lift = 1f;
                        open = ph < 0.2f ? 0f : 38f;
                    }
                    break;
                case Mode.Drop:
                    if (t < 6f) { tip = Vector2.Lerp(new Vector2(side * 4.6f, 7.0f), new Vector2(side * 6.6f, 4.4f), t / 6f); lift = 1f - t / 6f; }
                    else tip = new Vector2(side * 6.6f, 4.4f);
                    open = 2f;
                    break;
                case Mode.BurrowDown: case Mode.Burrowed:
                    tip = new Vector2(side * 2.2f, 4.6f); open = 0f;
                    break;
                case Mode.Burst:
                    tip = new Vector2(side * 7.2f, 5.8f); open = 40f; lift = Mathf.Max(0f, 1f - t / 30f);
                    break;
                case Mode.Flipped:
                    tip = new Vector2(side * (6.2f + 0.5f * Mathf.Sin(t * 0.2f + c)), 4.2f + 0.8f * Mathf.Sin(t * 0.27f + c * 2f));
                    open = 22f + 14f * Mathf.Sin(t * 0.3f + c); lift = 0.3f;
                    break;
                case Mode.Shed:
                    tip = new Vector2(side * (5.6f + 0.3f * Mathf.Sin(t * 1.1f)), 2.6f); open = 20f;
                    break;
                case Mode.Dying:
                    tip = Vector2.Lerp(rest, new Vector2(side * 2.4f, 5.2f), Smooth(t / 140f)); open = Mathf.Lerp(30f, 4f, Smooth(t / 200f));
                    break;
            }
        }

        // ------------------------------------------------------------------ dev
        public void DebugSkipArrival()
        {
            if (path.Count > 0) { pos = path[path.Count - 1]; pathAt = path.Count - 1; }
            presence = 1f; emerge = 1f;
            SetMode(Mode.Idle, 200);
        }

        public void DebugFlip() { if (CanFlip()) Flip(); }
        public void DebugEnd() { End(false); }
    }
}
