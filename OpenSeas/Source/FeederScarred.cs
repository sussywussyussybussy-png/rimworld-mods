// The Feeder's second phase: after it has been driven off once, one arm of its hammer is gone, and everything it
// does afterwards it does scarred.
//
//  - Its look: the crossbar ends in a ragged stump on one side (StumpB); the eyes of that side are gone with it.
//  - Feeding: it comes three times as often, and when it has eaten it lifts its broken head and weeps (Mourn),
//    then turns to look at whoever of yours is nearest.
//  - Visits (the old patrol): far out it wails at the sky (Lament), stops offshore and stares at one of your people
//    (Watch), or hurls itself out of the sea and falls back (a breach).
//  - The hunt: it comes straight for one of yours who is in the water. A warning names the place ten seconds before
//    it gets there, and it goes to exactly that place. If no one is there it rears higher than it ever has, screams at
//    the sky, searches for a few seconds, and gives up. With no one in the water at all it only roams, off the land.
//  - The fight: 150,000 health, almost no armour, it does not flee, and eight attacks of its own:
//      the half-hammer sweep, the leap, the death roll, the lament, the coil, the tail whip, the gullet hail, and
//      the stump rampage (three thrash charges on end).
using System;
using System.Collections.Generic;
using LudeonTK;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public partial class FeederSea
    {
        public const float StumpB = -0.28f;             // the hammer now runs from here to +1 (of -1 .. 1)
        public const int AtkS2Sweep = 10, AtkS2Leap = 11, AtkS2Roll = 12, AtkS2Wail = 13, AtkS2Coil = 14, AtkS2Tail = 15, AtkS2Bone = 16, AtkS2Gore = 17;
        const int SeekTicks = 600;                      // ten seconds from the warning to its arrival

        // ---- saved
        public Vector3 seekAt;                          // the marked spot (the hunt), or where a visit happens
        public int arriveTick;
        public int visit;                               // 0 none, 1 lament, 2 watch, 3 breach
        public bool visitDone;
        public Thing watched;
        public Vector3 s2At;
        public Vector3 s2Dir;

        // ---- not saved
        public float air;                               // the leap: 0 .. 1, how far out of the sea all of it is
        public float lash;                              // the tail whip: -1 .. 1
        int lastS2 = -1;
        float leapStep;
        int scarStamp = -99999;
        bool scarCache;

        // Whether it carries the scar (the world remembers; checked a couple of times a second).
        public bool Scarred
        {
            get
            {
                int t = Find.TickManager != null ? Find.TickManager.TicksGame : 0;
                if (t - scarStamp > 30 || t < scarStamp)
                {
                    scarStamp = t;
                    FeederWorld w = FeederWorld.Get;
                    scarCache = w != null && w.escaped && !w.slain;
                }
                return scarCache;
            }
        }

        public void ForgetScarCache() { scarStamp = -99999; }

        bool S2SwingOwn
        {
            get
            {
                return mode == Mode.S2SweepWind || mode == Mode.S2Sweep || mode == Mode.S2SweepRest || mode == Mode.S2RollWind
                    || mode == Mode.S2Roll || mode == Mode.Mourn;
            }
        }

        void ExposeScarred()
        {
            Scribe_Values.Look(ref seekAt, "seekAt");
            Scribe_Values.Look(ref arriveTick, "arriveTick");
            Scribe_Values.Look(ref visit, "visit");
            Scribe_Values.Look(ref visitDone, "visitDone");
            Scribe_References.Look(ref watched, "watched");
            Scribe_Values.Look(ref s2At, "s2At");
            Scribe_Values.Look(ref s2Dir, "s2Dir");
        }

        // ------------------------------------------------------------------ the marked hunt
        // Someone of yours who is in the water (swimming, wading, or a boat). False: no one is, and it only roams.
        bool MarkedHunt(IntVec3? near)
        {
            var cands = new List<Thing>();
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (!IsPlayers(p) || p.Dead || p.Flying || !ValidTarget(p)) continue;
                if (!Under && !Powers.IsWater(p.Position, map)) continue;       // under the sea: anyone not shut indoors (ValidTarget)
                cands.Add(p);
            }
            if (cands.Count == 0)
            {
                Messages.Message(Under ? "Something is searching the sea floor for you. It has found no one out in the open." : "Something is searching the sea for you. It has found no one in the water.", MessageTypeDefOf.ThreatSmall, true);
                return false;
            }
            Thing mark = null;
            if (near.HasValue)
            {
                float bd = float.MaxValue;
                foreach (Thing t in cands) { float d = (t.Position - near.Value).LengthHorizontalSquared; if (d < bd) { bd = d; mark = t; } }
            }
            else mark = cands.RandomElement();

            FeederWorld w = FeederWorld.Get;
            Begin(Kind.Hunt, Mode.Seek);
            scarredRun = true;
            maxHp = MaxHpScarred; hp = maxHp;
            seekAt = mark.DrawPos; seekAt.y = 0f;
            arriveTick = Find.TickManager.TicksGame + SeekTicks;
            EnterToward(new Vector2(seekAt.x, seekAt.z));
            BuildSpine();
            speed = 0.1f;
            MakeParts();
            if (OpenSeasMod.Settings.fightMusic > 0.001f) FeederMusic.Prepare(true);
            if (w != null) w.seenHunt = true;
            Find.LetterStack.ReceiveLetter("The Feeder is coming for " + mark.LabelShort,
                (Under ? "The water has gone still, and the silt hangs where it is. Out in the dark, the Feeder has turned toward " : "The sea has gone flat and quiet. Far below, the Feeder has turned toward ") + mark.LabelShort + ". It knows exactly where " + mark.LabelShort + " is, right now.\n\n" +
                "It will be at that spot in ten seconds. It goes there and nowhere else: whoever is there when it arrives is the one it fights. If it finds no one, it will search for a few seconds, and then it will leave.",
                LetterDefOf.ThreatBig, new LookTargets(seekAt.ToIntVec3(), map));
            Play("OS_Feeder_RoarWeep", 0.6f);
            Log.Message("[Open Seas] the scarred Feeder comes for " + mark.LabelShort + " on map " + map.uniqueID + ".");
            return true;
        }

        Thing PlayerNear(Vector3 at, float range)
        {
            Thing best = null;
            float bd = range;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (!IsPlayers(p) || p.Dead || p.Flying || !ValidTarget(p)) continue;
                float d = Flat(p.DrawPos - at) - TargetRadius(p);
                if (d < bd) { bd = d; best = p; }
            }
            return best;
        }

        Pawn NearestColonist(float range)
        {
            Pawn best = null;
            float bd = range;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                float d = Flat(p.DrawPos - head);
                if (d < bd) { bd = d; best = p; }
            }
            return best;
        }

        // ------------------------------------------------------------------ visits
        IntVec3? PlanVisit(IntVec3? through)
        {
            visit = Rand.RangeInclusive(1, Under ? 2 : 3);       // no breach where there is no surface
            visitDone = false;
            watched = null;
            if (visit == 2)
            {
                Pawn p;
                IntVec3 c;
                if (map.mapPawns.FreeColonistsSpawned.TryRandomElement(out p)
                    && CellFinder.TryFindRandomCellNear(p.Position, map, 34, x => Under ? Swim(x) && SeaCellsNear(x, 5f) >= 60 : Bands.InSea(map, x) && Sea.IsOpenWater(x, map) && SeaCellsNear(x, 5f) >= 60, out c))
                {
                    watched = p;
                    return c;
                }
                visit = 1;
            }
            return through;
        }

        bool VisitReady()
        {
            IntVec3 c = new IntVec3(Mathf.FloorToInt(head.x), 0, Mathf.FloorToInt(head.z));
            if (!c.InBounds(map) || !Bands.SeaRect(map).Contains(c) || !(Under ? Swim(c) : Powers.IsWater(c, map))) return false;
            Vector3 rel = seekAt - head;
            if (Flat(rel) < 12f) return true;
            return Vector3.Dot(HeadDir, rel) < 0f && modeTick > 300;        // it has passed the place
        }

        void BeginVisit()
        {
            visitDone = true;
            modeTick = 0;
            switch (visit)
            {
                case 2:
                    mode = Mode.Watch;
                    break;
                case 3:
                    if (Under) { mode = Mode.Lament; break; }        // nothing to hurl itself out of: it wails instead
                    mode = Mode.S2LeapAir;
                    StartAir(18f);
                    Messages.Message("Out in the deep the Feeder hurls its whole length out of the sea, and falls.", new LookTargets(HeadCell(), map), MessageTypeDefOf.NeutralEvent, false);
                    break;
                default:
                    mode = Mode.Lament;
                    break;
            }
        }

        // ------------------------------------------------------------------ every tick
        void ScarredTick(int tick)
        {
            if (mode != Mode.S2LeapAir && air > 0f) air = Mathf.MoveTowards(air, 0f, 0.08f);
            if (mode != Mode.S2Tail && lash != 0f) lash = Mathf.MoveTowards(lash, 0f, 0.08f);
            // The stump has never closed.
            if (Under)
            {
                if (scarredRun && kind == Kind.Fight && tick % 110 == 0 && Find.CurrentMap == map) Deep.Blood(HammerPoint(StumpB), map, 2.5f, 2);
            }
            else
            if (scarredRun && kind == Kind.Fight && surface > 0f && tick % 110 == 0 && Find.CurrentMap == map)
                FeederDrawer.AddBlood(map, HammerPoint(StumpB), Rand.Range(2.5f, 4f));
        }

        void StepScarred(int tick, ref float surfRate)
        {
            float speedUp = Frenzied ? 1.3f : 1f;
            Vector3 tp = ValidTarget(target) ? target.DrawPos : head + HeadDir * 20f;
            switch (mode)
            {
                // ---------------- the hunt
                case Mode.Seek:
                {
                    // Deep, fast, straight for the marked place.
                    surfaceTarget = -0.9f; jawTarget = 0f;
                    float d = Flat(seekAt - Mouth());
                    int left = Mathf.Max(1, arriveTick - tick);
                    Steer(Mathf.Atan2(seekAt.z - head.z, seekAt.x - head.x), 2.5f);
                    speed = Mathf.MoveTowards(speed, Mathf.Clamp(d / left, 0.06f, 0.45f), 0.02f);
                    if (modeTick % 12 == 0 && left < 360) Bubbles(seekAt, 5f, 3);
                    if (modeTick % 60 == 0 && left < 300) Shake(1.5f + (300 - left) / 100f);
                    if (d < 4f || tick > arriveTick + 240)
                    {
                        Thing t = PlayerNear(seekAt, 22f);
                        if (t != null) { Provoke(t); break; }
                        mode = Mode.Search; modeTick = 0;
                    }
                    break;
                }
                case Mode.Search:
                {
                    // No one. It rears higher than it ever has, screams at the sky, looks about, and gives up.
                    surfRate = 0.03f;
                    if (modeTick == 1)
                    {
                        surface = Mathf.Max(surface, 0.2f);
                        Play("OS_Feeder_Breach"); Shake(7f);
                        Splashes(16f, 40, 5f); HammerSpray(8, 5f);
                        Messages.Message(Under ? "The Feeder comes down on the place it marked. There is no one there." : "The Feeder bursts up at the place it marked. There is no one there.", new LookTargets(HeadCell(), map), MessageTypeDefOf.NeutralEvent, true);
                    }
                    if (modeTick < 330)
                    {
                        surfaceTarget = 1f;
                        speed = Mathf.MoveTowards(speed, 0.004f, 0.006f);
                        rear = Mathf.MoveTowards(rear, 1.55f, 0.02f);
                        jawTarget = modeTick > 55 && modeTick < 300 ? 1f : 0f;
                        if (modeTick == 70) { Play("OS_Feeder_RoarWeep"); Shake(9f); HammerSpray(10, 5f); }
                        if (modeTick == 210) Play("OS_Feeder_Weep");
                        if (modeTick % 10 == 0) Splashes(8f, 2, 3f);
                    }
                    else
                    {
                        // Scouting: the hammer low over the water, turning slowly.
                        rear = Mathf.MoveTowards(rear, 0f, 0.025f);
                        surfaceTarget = 0.45f; jawTarget = 0f;
                        Steer(heading + orbitDir * 1.1f * Mathf.Deg2Rad, 1.1f);
                        speed = Mathf.MoveTowards(speed, 0.045f, 0.002f);
                    }
                    if (modeTick > 90 && modeTick % 30 == 0)
                    {
                        Thing t = PickTarget(modeTick < 330 ? 26f : 38f);
                        if (t != null) { rear = Mathf.Min(rear, 0.4f); Provoke(t); break; }
                    }
                    if (modeTick >= 760)
                    {
                        Messages.Message(Under ? "The Feeder gives up its search and turns away into the dark." : "The Feeder gives up its search and sinks away.", new LookTargets(HeadCell(), map), MessageTypeDefOf.PositiveEvent, true);
                        Play("OS_Feeder_Weep", 0.7f);
                        quietUntil = tick + 60000;
                        if (Under)
                        {
                            // and the sea over this level is quiet as long
                            FeederSea above = For(Diving.Above(map));
                            if (above != null) above.quietUntil = Mathf.Max(above.quietUntil, quietUntil);
                        }
                        rear = 0f; rearTarget = 0f;
                        SetLeaveGoal();
                        mode = Mode.Leave; modeTick = 0;
                    }
                    break;
                }
                // ---------------- after the bite: it weeps
                case Mode.Mourn:
                {
                    surfRate = 0.02f;
                    speed = Mathf.MoveTowards(speed, 0.003f, 0.004f);
                    surfaceTarget = 0.8f;
                    rearTarget = modeTick < 190 ? 0.55f : 0f;
                    jawTarget = modeTick < 180 ? 0.25f + 0.2f * Mathf.Abs(Mathf.Sin(modeTick * 0.07f)) : 0f;
                    swing = 0.14f * Mathf.Sin(modeTick * 0.045f) * Mathf.Clamp01(modeTick / 40f) * Mathf.Clamp01((230 - modeTick) / 40f);
                    if (modeTick == 12)
                    {
                        Play("OS_Feeder_Weep");
                        FeederWorld w = FeederWorld.Get;
                        if (w != null && !w.seenMourn)
                        {
                            w.seenMourn = true;
                            Find.LetterStack.ReceiveLetter("The Feeder weeps",
                                "The Feeder has eaten, and it does not go. It lifts what is left of its hammer " + (Under ? "off the sea floor" : "out of the water") + " and holds it there, and a sound comes out of it that is not a roar: long, broken, falling. It is wailing over its own meal.\n\n" +
                                "It comes more often now. It eats more. It does not seem to enjoy it.",
                                LetterDefOf.NeutralEvent, new LookTargets(HeadCell(), map));
                        }
                        else Messages.Message("The Feeder weeps as it eats.", new LookTargets(HeadCell(), map), MessageTypeDefOf.NeutralEvent, false);
                    }
                    if (modeTick == 125) Play("OS_Feeder_Weep", 0.75f);
                    if (modeTick > 150)
                    {
                        // Then it turns its head toward whoever of yours is nearest, and looks.
                        Pawn p = modeTick % 30 == 1 || watched == null ? NearestColonist(90f) : watched as Pawn;
                        watched = p;
                        if (p != null && p.Spawned) Steer(Mathf.Atan2(p.DrawPos.z - head.z, p.DrawPos.x - head.x), 0.7f);
                    }
                    if (modeTick % 14 == 0) Splashes(8f, 2, 2.5f);
                    if (modeTick >= 300) { watched = null; rearTarget = 0f; swing = 0f; AfterBite(); }
                    break;
                }
                // ---------------- visits
                case Mode.Lament:
                {
                    surfRate = 0.02f;
                    speed = Mathf.MoveTowards(speed, 0.004f, 0.003f);
                    surfaceTarget = modeTick < 280 ? 1f : -0.6f;
                    rearTarget = modeTick > 30 && modeTick < 260 ? 1.3f : 0f;
                    jawTarget = modeTick > 60 && modeTick < 250 ? 1f : 0f;
                    if (modeTick == 1)
                    {
                        surface = Mathf.Max(surface, 0.1f);
                        Play("OS_Feeder_Breach", 0.7f); Splashes(12f, 24, 4f);
                        Messages.Message(Under ? "Out in the dark the Feeder lifts its broken head off the sea floor and wails." : "Out in the deep the Feeder lifts its broken head to the sky and wails.", new LookTargets(HeadCell(), map), MessageTypeDefOf.NeutralEvent, false);
                    }
                    if (modeTick == 70) { Play("OS_Feeder_RoarWeep", 0.85f); Shake(3f); }
                    if (modeTick == 185) Play("OS_Feeder_Weep");
                    if (modeTick % 12 == 0 && modeTick < 280) Splashes(8f, 2, 2.5f);
                    if (modeTick >= 340) { mode = Mode.Cross; modeTick = 0; }
                    break;
                }
                case Mode.Watch:
                {
                    Pawn p = watched as Pawn;
                    bool there = p != null && p.Spawned && p.Map == map && !p.Dead;
                    speed = Mathf.MoveTowards(speed, 0.003f, 0.003f);
                    surfaceTarget = modeTick < 480 ? 0.55f : -0.6f;
                    if (there) Steer(Mathf.Atan2(p.DrawPos.z - head.z, p.DrawPos.x - head.x), 0.9f);
                    if (modeTick == 60)
                    {
                        Play("OS_Feeder_Groan", 0.8f);
                        if (there) Messages.Message((Under ? "The Feeder has stopped, out on the open floor. It is looking at " : "The Feeder has stopped offshore. It is looking at ") + p.LabelShort + ".", new LookTargets(HeadCell(), map), MessageTypeDefOf.ThreatSmall, true);
                    }
                    if (modeTick == 300) Play("OS_Feeder_Weep", 0.6f);
                    if (modeTick == 440) { Play("OS_Feeder_Exhale"); HammerSpray(6, 4f); }
                    if (!there && modeTick > 80 && modeTick < 480) modeTick = 480;
                    if (modeTick >= 560) { watched = null; mode = Mode.Cross; modeTick = 0; }
                    break;
                }
                // ---------------- 1. the half-hammer sweep
                case Mode.S2SweepWind:
                {
                    // The arm it still has is drawn far back; the water under its path churns.
                    speed = Mathf.MoveTowards(speed, 0.02f, 0.004f);
                    surfaceTarget = 0.8f; jawTarget = 0.15f;
                    Steer(Mathf.Atan2(tp.z - head.z, tp.x - head.x), 2.4f * speedUp);
                    swing = Mathf.MoveTowards(swing, 1.7f, 0.035f);
                    if (modeTick % 8 == 0) { Vector3 c0, t0, s0; HammerFrame(out c0, out t0, out s0); SplashAt(c0 + t0 * 9f, 9f, 3); }
                    if (modeTick >= (Frenzied ? 60 : 85))
                    {
                        mode = Mode.S2Sweep; modeTick = 0; hitOnce.Clear();
                        Play("OS_Feeder_Swing"); Play("OS_Feeder_Thrash", 0.8f); Shake(5f);
                    }
                    break;
                }
                case Mode.S2Sweep:
                {
                    speed = Mathf.MoveTowards(speed, 0.05f, 0.01f);
                    surfaceTarget = 0.85f;
                    swing = Mathf.MoveTowards(swing, -2.3f, 0.25f);
                    SweepArcHits();
                    Vector3 c0, t0, s0;
                    HammerFrame(out c0, out t0, out s0);
                    SplashAt(c0 + s0 * 9f, 3.5f, 6);
                    SplashAt(c0 + s0 * 15f, 3f, 3);
                    if (swing <= -2.29f) { mode = Mode.S2SweepRest; modeTick = 0; Play("OS_Feeder_Crash", 0.8f); Shake(6f); }
                    break;
                }
                case Mode.S2SweepRest:
                {
                    speed = Mathf.MoveTowards(speed, 0.04f, 0.004f);
                    swing = Mathf.MoveTowards(swing, 0f, 0.035f);
                    if (modeTick >= 80) { swing = 0f; StartCircling(tick, false); }
                    break;
                }
                // ---------------- 2. the leap
                case Mode.S2LeapDive:
                {
                    // Down and away under its prey; the place it will come down on boils.
                    surfaceTarget = -1f; jawTarget = 0f;
                    if (ValidTarget(target)) s2At = Vector3.Lerp(s2At, target.DrawPos, 0.04f);
                    float d = Flat(s2At - head);
                    float want = Mathf.Atan2(s2At.z - head.z, s2At.x - head.x);
                    if (modeTick < 80 && d < 26f) want += Mathf.PI * 0.6f * orbitDir;        // room to run at it
                    Steer(want, 3.5f * speedUp);
                    speed = Mathf.MoveTowards(speed, 0.24f * speedUp, 0.008f);
                    if (modeTick % 8 == 0) Bubbles(s2At, 8f, 4);
                    if ((modeTick >= 110 && d < 34f && Mathf.Abs(Mathf.DeltaAngle(heading * Mathf.Rad2Deg, Mathf.Atan2(s2At.z - head.z, s2At.x - head.x) * Mathf.Rad2Deg)) < 12f) || modeTick > 300)
                    {
                        mode = Mode.S2LeapAir; modeTick = 0;
                        StartAir(Mathf.Clamp(d - FeederArt.HammerThick * 0.5f, 10f, 34f));
                        Play("OS_Feeder_Roar");
                    }
                    break;
                }
                case Mode.S2LeapAir:
                {
                    // All of it out of the sea, hammer first, and down.
                    const int T = 72;
                    surfRate = 1f;
                    surface = surfaceTarget = 1f;
                    speed = leapStep > 0f ? leapStep : 0.3f;
                    heading = Mathf.Atan2(s2Dir.z, s2Dir.x);
                    air = Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp01(modeTick / (float)T)), 0.75f);
                    jawTarget = modeTick < T * 0.6f ? 0.9f : 0.1f;
                    if (modeTick % 3 == 0 && modeTick < 26) Splashes(BodyLength, 6, 4.5f);
                    if (modeTick >= T) { air = 0f; LeapFall(); mode = Mode.S2LeapRest; modeTick = 0; }
                    break;
                }
                case Mode.S2LeapRest:
                {
                    surfRate = 0.02f;
                    surfaceTarget = kind == Kind.Fight ? 0.35f : -0.6f;
                    jawTarget = 0f;
                    speed = Mathf.MoveTowards(speed, 0.03f, 0.03f);
                    if (modeTick % 6 == 0 && modeTick < 60) Splashes(BodyLength, 5, 4f);
                    if (modeTick >= 120)
                    {
                        if (kind == Kind.Fight) StartCircling(tick, false);
                        else { mode = kind == Kind.Hunt ? Mode.Hunting : Mode.Cross; modeTick = 0; }
                    }
                    break;
                }
                // ---------------- 3. the death roll
                case Mode.S2RollWind:
                {
                    speed = Mathf.MoveTowards(speed, 0.01f, 0.006f);
                    surfaceTarget = 0.5f;
                    Steer(Mathf.Atan2(tp.z - head.z, tp.x - head.x), 2.6f * speedUp);
                    swing = 0.22f * Mathf.Sin(modeTick * 0.8f);
                    if (modeTick % 5 == 0) Splashes(BodyLength, 4, 3f);
                    if (modeTick >= 65) { mode = Mode.S2Roll; modeTick = 0; hitOnce.Clear(); Play("OS_Feeder_Thrash"); Play("OS_Feeder_Roar", 0.7f); Shake(4f); }
                    break;
                }
                case Mode.S2Roll:
                {
                    // It throws itself over and over along its own length, straight through whatever is there.
                    speed = Mathf.MoveTowards(speed, 0.34f * speedUp, 0.03f);
                    Steer(Mathf.Atan2(tp.z - head.z, tp.x - head.x), 0.45f);
                    surfaceTarget = 0.5f + 0.4f * Mathf.Sin(modeTick * 0.42f);
                    surfRate = 0.2f;
                    swing = 0.55f * Mathf.Sin(modeTick * 0.42f);
                    if (modeTick % 30 == 0) hitOnce.Clear();
                    if (modeTick % 3 == 0)
                    {
                        float time = tick / 60f;
                        for (float s = 0f; s <= BodyLength; s += 6f)
                        {
                            Vector3 p, t;
                            Spine(s, out p, out t);
                            p += new Vector3(-t.z, 0f, t.x) * BodySway(s, time);
                            if (Burst(p, FeederArt.WidthAt(s) * 0.5f + 1.6f, 24f, 95f, 220f, 4, 70, true) > 0) ImpactSound();
                        }
                    }
                    if (modeTick % 2 == 0) Splashes(BodyLength, 5, 3.8f);
                    if (modeTick % 25 == 0) Shake(2.5f);
                    if (modeTick >= 150) { swing = 0f; StartCircling(tick, false); }
                    break;
                }
                // ---------------- 4. the lament
                case Mode.S2Wail:
                {
                    surfRate = 0.03f;
                    speed = Mathf.MoveTowards(speed, 0.006f, 0.006f);
                    surfaceTarget = 1f;
                    rearTarget = modeTick < 190 ? 1.25f : 0f;
                    jawTarget = modeTick > 25 && modeTick < 185 ? 1f : 0f;
                    if (modeTick == 45 || modeTick == 105 || modeTick == 165)
                    {
                        Play(modeTick == 45 ? "OS_Feeder_RoarWeep" : "OS_Feeder_Weep");
                        Shake(modeTick == 45 ? 9f : 6f);
                        GriefPulse(46f);
                    }
                    if (modeTick % 9 == 0) Splashes(10f, 3, 3f);
                    if (modeTick >= 230) { rearTarget = 0f; StartCircling(tick, false); }
                    break;
                }
                // ---------------- 5. the coil
                case Mode.S2Coil:
                {
                    // Its whole length drawn in a ring round its prey, tightening; then the head turns in.
                    surfaceTarget = 0.6f; jawTarget = 0.2f;
                    if (!ValidTarget(target)) { StartCircling(tick, false); break; }
                    orbit = Vector3.Lerp(orbit, target.DrawPos, 0.02f);
                    float R = Mathf.Lerp(15f, 10.5f, Mathf.Clamp01(modeTick / 280f));
                    float a = Mathf.Atan2(head.z - orbit.z, head.x - orbit.x);
                    float dist = Flat(head - orbit);
                    Vector3 want = orbit + new Vector3(Mathf.Cos(a + 0.6f * orbitDir), 0f, Mathf.Sin(a + 0.6f * orbitDir)) * R;
                    want += (orbit - head).normalized * (dist - R) * 0.5f;
                    Steer(Mathf.Atan2(want.z - head.z, want.x - head.x), 5f);
                    speed = Mathf.MoveTowards(speed, 0.32f * speedUp, 0.012f);
                    if (modeTick % 20 == 0 && dist < R * 1.6f) CoilPull(R);
                    if (modeTick % 4 == 0) Splashes(BodyLength, 4, 3.2f);
                    if (modeTick >= 300) { mode = Mode.S2CoilSnap; modeTick = 0; Play("OS_Feeder_Roar", 0.8f); }
                    break;
                }
                case Mode.S2CoilSnap:
                {
                    surfaceTarget = 0.9f; jawTarget = 1f;
                    Steer(Mathf.Atan2(orbit.z - head.z, orbit.x - head.x), 9f);
                    speed = Mathf.MoveTowards(speed, 0.36f, 0.05f);
                    if (Flat(Mouth() - orbit) < 3f || modeTick > 55)
                    {
                        Play("OS_Feeder_Bite"); Play("OS_Feeder_Impact"); Shake(9f);
                        SplashAt(orbit, 8f, 40);
                        hitOnce.Clear();
                        Burst(orbit, 7.5f, 58f, 250f, 600f, 7, 200, false);
                        jaw = 0.2f; jawTarget = 0f;
                        if (Rand.Chance(0.5f)) orbitDir = -orbitDir;
                        StartCircling(tick, false);
                    }
                    break;
                }
                // ---------------- 6. the tail whip
                case Mode.S2Tail:
                {
                    speed = Mathf.MoveTowards(speed, 0.05f, 0.006f);
                    surfaceTarget = 0.5f;
                    float side = s2Dir.x >= 0f ? 1f : -1f;           // s2Dir.x carries the side it whips toward
                    if (modeTick <= 34) lash = -side * FeederArt.S(0f, 34f, modeTick) * 0.7f;            // drawn back
                    else if (modeTick <= 44)
                    {
                        lash = Mathf.Lerp(-side * 0.7f, side * 1.4f, (modeTick - 34) / 10f);
                        if (modeTick == 35) { Play("OS_Feeder_Swing"); Play("OS_Feeder_Thrash", 0.7f); hitOnce.Clear(); }
                        float time = tick / 60f;
                        bool any = false;
                        for (float s = 28f; s <= BodyLength; s += 4.5f)
                        {
                            Vector3 p, t;
                            Spine(s, out p, out t);
                            Vector3 lat = new Vector3(-t.z, 0f, t.x);
                            p += lat * BodySway(s, time);
                            if (BurstDir(p, 4.2f, 46f, 200f, 500f, new Vector2(lat.x * side, lat.z * side), 9, 160) > 0) any = true;
                            if (modeTick % 2 == 0) SplashAt(p, 2.5f, 3);
                        }
                        if (any) { ImpactSound(); Shake(5f); }
                    }
                    else lash = Mathf.MoveTowards(lash, 0f, 0.04f);
                    if (modeTick >= 95) { lash = 0f; StartCircling(tick, false); }
                    break;
                }
                // ---------------- 7. the gullet hail
                case Mode.S2Bone:
                {
                    // Everything it has swallowed and could not keep: stones and bones, coughed up over a wide field.
                    speed = Mathf.MoveTowards(speed, 0.008f, 0.006f);
                    surfaceTarget = 0.9f;
                    rearTarget = modeTick < 190 ? 1f : 0f;
                    jawTarget = modeTick > 30 && modeTick < 200 ? 1f : 0f;
                    Steer(Mathf.Atan2(tp.z - head.z, tp.x - head.x), 1.5f);
                    if (modeTick == 45)
                    {
                        Play("OS_Feeder_Heave"); Play("OS_Feeder_RoarWeep", 0.7f); Shake(4f);
                        int n = 18 + Mathf.RoundToInt(10f * Rage);
                        CellRect sea = Bands.SeaRect(map);
                        for (int i = 0; i < n; i++)
                        {
                            Vector2 o = Rand.InsideUnitCircle * (i < 3 ? 2.5f : 13f);
                            Vector3 at = tp + new Vector3(o.x, 0f, o.y);
                            IntVec3 cell = at.ToIntVec3();
                            if (!cell.InBounds(map) || !sea.Contains(cell)) continue;
                            if (Under && Deep.Solid(cell, map)) continue;        // not into the rock itself
                            int fire = tick + 62 + i * 6;
                            stones.Add(new FeederStone { at = at, from = Mouth(), fireTick = fire, launchTick = fire - 42 });
                        }
                    }
                    if (modeTick >= 250) { rearTarget = 0f; StartCircling(tick, false); }
                    break;
                }
            }
        }

        // ------------------------------------------------------------------ choosing
        void ScarredAttack(int tick)
        {
            bool boat = target != null && Mover.IsVehicle(target);
            Vector3 tail, tt;
            Spine(BodyLength - 12f, out tail, out tt);
            bool nearTail = ValidTarget(target) && Flat(target.DrawPos - tail) < 16f;
            var options = new List<KeyValuePair<int, float>>
            {
                new KeyValuePair<int, float>(AtkS2Sweep, 0.2f),
                new KeyValuePair<int, float>(AtkS2Leap, boat ? 0.22f : 0.15f),
                new KeyValuePair<int, float>(AtkS2Roll, 0.13f),
                new KeyValuePair<int, float>(AtkS2Wail, 0.08f),
                new KeyValuePair<int, float>(AtkS2Coil, 0.12f),
                new KeyValuePair<int, float>(AtkS2Tail, nearTail ? 0.45f : 0.03f),
                new KeyValuePair<int, float>(AtkS2Bone, 0.11f),
                new KeyValuePair<int, float>(AtkS2Gore, 0.12f + (Frenzied ? 0.1f : 0f)),
            };
            options.RemoveAll(o => o.Key == lastS2);
            KeyValuePair<int, float> pick;
            options.TryRandomElementByWeight(o => o.Value, out pick);
            if (!DoScarred(pick.Key, tick)) DoScarred(AtkS2Sweep, tick);
        }

        public bool DoScarred(int which, int tick)
        {
            if (kind != Kind.Fight) return false;
            rear = Mathf.Min(rear, 0.2f); rearTarget = 0f; sweepAngle = 0f; swing = 0f; air = 0f; lash = 0f;
            Vector3 tp = ValidTarget(target) ? target.DrawPos : head + HeadDir * 20f;
            hitOnce.Clear(); chargeHit.Clear();
            switch (which)
            {
                case AtkS2Sweep:
                    mode = Mode.S2SweepWind;
                    Play("OS_Feeder_Groan"); Shake(2f);
                    break;
                case AtkS2Leap:
                    // Under the sea there is nothing to leap out of: it is the low rush along the floor (FeederDeep.cs).
                    if (Under) { mode = Mode.RamDive; ramAt = tp; Play("OS_Feeder_Exhale"); Splashes(12f, 16, 3.5f); break; }
                    mode = Mode.S2LeapDive;
                    s2At = tp;
                    Play("OS_Feeder_Exhale"); Splashes(12f, 16, 3.5f);
                    break;
                case AtkS2Roll:
                    mode = Mode.S2RollWind;
                    Play("OS_Feeder_Groan", 0.8f);
                    break;
                case AtkS2Wail:
                    mode = Mode.S2Wail;
                    Play("OS_Feeder_Breach", 0.7f);
                    break;
                case AtkS2Coil:
                    if (!ValidTarget(target)) return false;
                    mode = Mode.S2Coil;
                    orbit = tp;
                    Play("OS_Feeder_Groan");
                    break;
                case AtkS2Tail:
                {
                    Vector3 p, t;
                    Spine(BodyLength - 14f, out p, out t);
                    float side = Vector3.Dot(tp - p, new Vector3(-t.z, 0f, t.x)) >= 0f ? 1f : -1f;
                    s2Dir = new Vector3(side, 0f, 0f);
                    mode = Mode.S2Tail;
                    Play("OS_Feeder_Exhale", 0.8f);
                    break;
                }
                case AtkS2Bone:
                    mode = Mode.S2Bone;
                    Play("OS_Feeder_Groan", 0.8f);
                    break;
                case AtkS2Gore:
                    windup = 46;
                    chainLeft = 2;
                    mode = Mode.ThrashWindup;
                    Play("OS_Feeder_Roar", 0.8f); Shake(3f);
                    break;
                default:
                    return false;
            }
            modeTick = 0;
            lastS2 = which;
            nextAttack = tick + Mathf.RoundToInt(Mathf.Lerp(380f, 150f, Rage) * Rand.Range(0.8f, 1.2f));
            return true;
        }

        // ------------------------------------------------------------------ what its blows do
        // One thing struck: hurt, stunned, thrown along `dir`.
        bool Smite(Thing th, float pawnDmg, float hullDmg, float bldDmg, Vector2 dir, int shove, int stun)
        {
            if (th == null || !th.Spawned || Feeder.IsPart(th) || LeviathanSea.IsPart(th)) return false;
            float m = Might * Rand.Range(0.85f, 1.15f);
            IntVec3 step = Mover.StepFor(dir.sqrMagnitude < 0.01f ? new Vector2(1f, 0f) : dir);
            Pawn pw = th as Pawn;
            if (pw != null && Mover.IsVehicle(pw))
            {
                if (hullDmg > 0f) pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, hullDmg * m, 0.7f, -1f, headPawn));
                if (pw.Spawned && shove > 0) Mover.TryShove(pw, step, Mathf.Max(1, shove - 2), true);
                return true;
            }
            if (pw != null)
            {
                if (pw.Dead || pw.Flying) return false;
                if (pawnDmg > 0f) pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, pawnDmg * m, 0.7f, -1f, headPawn));
                if (pw.Spawned && !pw.Dead)
                {
                    if (stun > 0 && pw.stances != null && pw.stances.stunner != null) pw.stances.stunner.StunFor(stun, headPawn, false, true, false);
                    if (shove > 0) Mover.TryShove(pw, step, shove, true);
                    if (Under && shove > 0) CrushAgainst(pw, step);
                }
                if (Under) { if (pw.Spawned) Deep.Splash(pw.DrawPos, map, 3f, 6f); }
                else
                if (pw.Spawned && pw.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(pw.DrawPos, map, 3f, 6f);
                return true;
            }
            Building bld = th as Building;
            if (bld != null)
            {
                if (bldDmg <= 0f || !bld.def.useHitPoints || (bld.def.building != null && bld.def.building.isNaturalRock)) return false;
                bld.TakeDamage(new DamageInfo(DamageDefOf.Blunt, bldDmg * m, 1f, -1f, headPawn));
                return true;
            }
            if (th.def.category == ThingCategory.Item && shove > 0) Mover.TryShove(th, step, Mathf.Max(1, shove / 2), true);
            return false;
        }

        // Everything within `radius` of a point, thrown outward from it. once: each thing only once until hitOnce clears.
        int Burst(Vector3 at, float radius, float pawnDmg, float hullDmg, float bldDmg, int shove, int stun, bool once)
        {
            IntVec3 c = at.ToIntVec3();
            if (!c.InBounds(map)) return 0;
            int n = 0;
            foreach (Thing th in new List<Thing>(GenRadial.RadialDistinctThingsAround(c, map, radius, true)))
            {
                if (th == null || (once && hitOnce.Contains(th.thingIDNumber))) continue;
                Vector3 o = th.DrawPos - at;
                if (Smite(th, pawnDmg, hullDmg, bldDmg, new Vector2(o.x, o.z), shove, stun)) { n++; if (once) hitOnce.Add(th.thingIDNumber); }
            }
            return n;
        }

        // The same, thrown one way (each thing once).
        int BurstDir(Vector3 at, float radius, float pawnDmg, float hullDmg, float bldDmg, Vector2 dir, int shove, int stun)
        {
            IntVec3 c = at.ToIntVec3();
            if (!c.InBounds(map)) return 0;
            int n = 0;
            foreach (Thing th in new List<Thing>(GenRadial.RadialDistinctThingsAround(c, map, radius, true)))
            {
                if (th == null || hitOnce.Contains(th.thingIDNumber)) continue;
                if (Smite(th, pawnDmg, hullDmg, bldDmg, dir, shove, stun)) { n++; hitOnce.Add(th.thingIDNumber); }
            }
            return n;
        }

        // The sweep: whatever the arm (and the water it drives ahead of it) passes over this tick.
        void SweepArcHits()
        {
            Vector3 c, t, sd;
            HammerFrame(out c, out t, out sd);
            IntVec3 cc = c.ToIntVec3();
            if (!cc.InBounds(map)) return;
            const float reach = 17f;
            bool any = false;
            foreach (Thing th in new List<Thing>(GenRadial.RadialDistinctThingsAround(cc, map, reach + 3f, true)))
            {
                if (th == null || !th.Spawned || hitOnce.Contains(th.thingIDNumber)) continue;
                Vector3 rel = th.DrawPos - c; rel.y = 0f;
                float d = rel.magnitude;
                float r = TargetRadius(th);
                if (d > reach + r) continue;
                if (d > 2.5f + r)
                {
                    float ang = Vector3.Angle(sd, rel);
                    float band = 16f + Mathf.Atan2(r + 1.2f, d) * Mathf.Rad2Deg;
                    if (ang > band) continue;
                }
                float tipK = 0.75f + 0.45f * Mathf.Clamp01(d / 11f);
                Vector2 dir = new Vector2(t.x - sd.x * 0.2f, t.z - sd.z * 0.2f);          // the way the arm is travelling
                if (Smite(th, 62f * tipK, 290f * tipK, 720f * tipK, dir, Mathf.RoundToInt(Mathf.Lerp(6f, 11f, Mathf.Clamp01(d / 14f))), 220))
                {
                    hitOnce.Add(th.thingIDNumber);
                    any = true;
                }
            }
            if (any) { ImpactSound(); Shake(6f); }
        }

        void StartAir(float length)
        {
            const int T = 72;
            s2Dir = HeadDir;
            leapStep = length / T;
            surface = Mathf.Max(surface, 0.3f);
            Play("OS_Feeder_Breach"); Shake(8f);
            Splashes(BodyLength, 44, 5.5f);
            SplashAt(head, 9f, 30);
            HammerSpray(10, 5f);
        }

        // It comes down on its hammer. In a fight: everything under and around it, and the sea thrown out every way.
        void LeapFall()
        {
            Vector3 at = Mouth();
            Play("OS_Feeder_Crash"); Play("OS_Feeder_Impact"); Play("OS_Feeder_Collapse", 0.8f);
            Shake(kind == Kind.Fight ? 16f : 9f);
            SplashAt(at, 13f, 70);
            SplashAt(at, 5f, 30);
            HammerSpray(14, 6f);
            Splashes(BodyLength, 50, 5f);
            bool fight = kind == Kind.Fight;
            hitOnce.Clear();
            if (fight) Burst(at, 12.5f, 72f, 330f, 900f, 10, 240, false);
            else Burst(at, 9f, 30f, 120f, 0f, 6, 120, false);
            try
            {
                Events ev = Events.For(map);
                if (ev == null) return;
                int dirs = fight ? 12 : 6;
                float spin = Rand.Range(0f, Mathf.PI * 2f);
                Vector2 c = Bands.SeaCenter(map);
                Vector2 o = new Vector2(at.x, at.z);
                for (int k = 0; k < dirs; k++)
                {
                    float a = spin + k * Mathf.PI * 2f / dirs;
                    Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                    Swell s = SwellSystem.SpawnFrom(ev, o + d * 5f, a, fight ? 3 : 1, fight ? 20f : 12f);
                    if (s == null) continue;
                    s.speed = fight ? 0.22f : 0.14f;
                    s.endPos = Vector2.Dot(o - c, s.dir) + (fight ? 75f : 40f);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] feeder leap waves: " + e, 81223110); }
        }

        // The lament: everyone of yours who hears it is struck still, and the pressure of it shoves them back.
        void GriefPulse(float radius)
        {
            SplashAt(head, 10f, 30);
            mine.Clear();
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned) if (IsPlayers(p) && !p.Dead) mine.Add(p);
            int struck = 0;
            foreach (Pawn p in mine)
            {
                Vector3 o = p.DrawPos - head;
                float d = Flat(o);
                if (d > radius || !Bands.InSea(map, p.Position)) continue;
                IntVec3 step = Mover.StepFor(new Vector2(o.x, o.z).sqrMagnitude < 0.01f ? new Vector2(1f, 0f) : new Vector2(o.x, o.z));
                if (Mover.IsVehicle(p)) { if (Under ? Swim(p.Position) : Powers.IsWater(p.Position, map)) Mover.TryShove(p, step, 3, true); continue; }
                if (p.Flying) continue;
                float k = 1f - d / radius;
                if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(Mathf.RoundToInt(Mathf.Lerp(70f, 190f, k)), headPawn, false, true, false);
                if (d < radius * 0.5f) p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(4f, 8f) * Might, 0f, -1f, headPawn));
                if (p.Spawned && !p.Dead && (Under ? Swim(p.Position) : Powers.IsWater(p.Position, map))) Mover.TryShove(p, step, Mathf.RoundToInt(Mathf.Lerp(1f, 4f, k)), true);
                struck++;
            }
            if (struck > 0 && lastS2 == AtkS2Wail && modeTick < 60)
                Messages.Message("The Feeder's scream goes through everyone who hears it.", new LookTargets(HeadCell(), map), MessageTypeDefOf.ThreatSmall, false);
        }

        // The coil: the water inside the ring runs inward, and takes what floats in it.
        void CoilPull(float R)
        {
            IntVec3 c = orbit.ToIntVec3();
            if (!c.InBounds(map)) return;
            foreach (Thing th in new List<Thing>(GenRadial.RadialDistinctThingsAround(c, map, R, true)))
            {
                Pawn pw = th as Pawn;
                if (pw == null || !pw.Spawned || pw.Dead || pw.Flying || Feeder.IsPart(pw) || LeviathanSea.IsPart(pw)) continue;
                if (Under ? !Swim(pw.Position) : !Powers.IsWater(pw.Position, map)) continue;
                Vector3 o = orbit - pw.DrawPos;
                if (Flat(o) < 1.5f) continue;
                IntVec3 step = Mover.StepFor(new Vector2(o.x, o.z));
                if (Mover.IsVehicle(pw)) { Mover.TryShove(pw, step, 1, true); pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(14f, 22f) * Might, 0.5f, -1f, headPawn)); }
                else { Mover.TryShove(pw, step, 2, true); pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(4f, 7f) * Might, 0.3f, -1f, headPawn)); }
            }
        }
    }

    public static class FeederScarredDebug
    {
        [DebugAction("Open Seas", "Feeder 2: scar it / heal it (toggle the second phase)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Toggle()
        {
            FeederWorld w = FeederWorld.Get;
            if (w == null) return;
            w.slain = false;
            w.escaped = !w.escaped;
            FeederSea s = FeederSea.For(Find.CurrentMap);
            if (s != null) { s.ForgetScarCache(); s.quietUntil = 0; }
            Messages.Message(w.escaped ? "The Feeder is scarred: every appearance from now on is the second phase." : "The Feeder is whole again (first phase).", MessageTypeDefOf.NeutralEvent, false);
        }

        [DebugAction("Open Seas", "Feeder 2: marked hunt (nearest of yours in the water)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Marked()
        {
            FeederSea s = Ready(false);
            if (s == null) return;
            s.BeginHunt(Find.CameraDriver.MapPosition);
        }

        [DebugAction("Open Seas", "Feeder 2: visit - lament", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Lament() { Visit(1); }

        [DebugAction("Open Seas", "Feeder 2: visit - watch a colonist", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Watch() { Visit(2); }

        [DebugAction("Open Seas", "Feeder 2: visit - breach", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Breach() { Visit(3); }

        static void Visit(int which)
        {
            FeederSea s = Ready(false);
            if (s == null) return;
            s.BeginPatrol(Find.CameraDriver.MapPosition);
            if (!s.active) return;
            if (which == 2 && s.visit != 2)
            {
                Pawn p;
                if (s.map.mapPawns.FreeColonistsSpawned.TryRandomElement(out p)) s.watched = p;
            }
            s.visit = which;
        }

        [DebugAction("Open Seas", "Feeder 2: half-hammer sweep now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Sweep() { Force(FeederSea.AtkS2Sweep); }

        [DebugAction("Open Seas", "Feeder 2: leap now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Leap() { Force(FeederSea.AtkS2Leap); }

        [DebugAction("Open Seas", "Feeder 2: death roll now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Roll() { Force(FeederSea.AtkS2Roll); }

        [DebugAction("Open Seas", "Feeder 2: lament (scream) now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Wail() { Force(FeederSea.AtkS2Wail); }

        [DebugAction("Open Seas", "Feeder 2: coil now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Coil() { Force(FeederSea.AtkS2Coil); }

        [DebugAction("Open Seas", "Feeder 2: tail whip now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Tail() { Force(FeederSea.AtkS2Tail); }

        [DebugAction("Open Seas", "Feeder 2: gullet hail now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Bone() { Force(FeederSea.AtkS2Bone); }

        [DebugAction("Open Seas", "Feeder 2: stump rampage now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Gore() { Force(FeederSea.AtkS2Gore); }

        // The scarred Feeder on this map, made to be so if it is not.
        static FeederSea Ready(bool fighting)
        {
            FeederSea s = FeederSea.For(Find.CurrentMap);
            FeederWorld w = FeederWorld.Get;
            if (s == null || w == null) return null;
            if (!w.escaped || w.slain) { w.escaped = true; w.slain = false; s.ForgetScarCache(); }
            if (!fighting && s.active) { Messages.Message("The Feeder is already here.", MessageTypeDefOf.RejectInput, false); return null; }
            return s;
        }

        static void Force(int which)
        {
            FeederSea s = Ready(true);
            if (s == null) return;
            if (!s.active || s.kind != FeederSea.Kind.Fight || !s.scarredRun)
            {
                Messages.Message("The scarred Feeder is not fighting here (scar it, then use \"Feeder: provoke\").", MessageTypeDefOf.RejectInput, false);
                return;
            }
            if (s.mode == FeederSea.Mode.Dying || s.mode == FeederSea.Mode.Escape) return;
            if (!s.DoScarred(which, Find.TickManager.TicksGame))
                Messages.Message("The Feeder cannot do that now (the coil needs a target in the water).", MessageTypeDefOf.RejectInput, false);
        }
    }
}
