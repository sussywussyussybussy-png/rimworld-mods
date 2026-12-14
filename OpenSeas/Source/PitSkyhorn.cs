// THE SKYHORN (Design/PitLeviathans.md, the thirty-first natural leviathan; the aurora shelf's, 14 Dec). A narwhal as
// long as a ship, slate grey mottled white like old ice, and its tusk, a spiral three men long, glows the green of the
// lights overhead: the aurora runs up and down it in waves. It is the old bull of the narwhal pods, and the pods of the
// shelf are its. The watchers who camped on the shelf cut its tally on their stones, and the last line on every stone
// is the same: the horn came. Divers call it the Skyhorn.
//
//  WHY IT COMES: by itself while divers are on the shelf (Drift every check), sooner when they rob the watchers' camp and
//    the floes (a tally stone, the light jars, a seal hole, a sledge, +TakeBuild; PitSalvage), and soonest when they
//    kill one of its narwhals (+KinBuild; FishSwim.cs). At OmenBuild (two less once it has been driven off), the omen:
//    the lights overhead go still, every curtain at once, and from far off under the ice comes a long whistle, the
//    sound narwhals make, but deeper than any narwhal.
//  THE BREACH (how it moves): a diver further than BreachFar and it dives and comes up under them: a pool of light
//    gathers where they stand (blunt 10-15, a stun of 40) and it is there, and a ring of ice bursts round it a moment
//    later (frostbite 5-8, a stun of 25, chilled). Get out of the pool, and then not too far out.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE TUSK: a diver within TuskReach, three times in five: it lunges, its tusk a lance of light straight down a long
//      lane at them (stab 10-16, a stun of 30). Step off the line. Enraged, two more lances after, twenty degrees
//      either side of the first.
//    - THE CURTAINS: a diver further off within CurtainReach: the lights come down round them in long parallel
//      curtains, the odd ones and then the even ones (frostbite 5-9, a stun of 25, chilled). Stand between two curtains,
//      then step into a spent one. Enraged, the odd ones again.
//    - THE SONG: further still: it sings, and the song goes out from it in rings, one after another (blunt 3-6, a long
//      stun of 60). Step through each ring as it passes, or be out of reach. Enraged, rings between the rings.
//  SIGNATURE (the framework's): THE CORONA: the lights draw together into a crown overhead, and its rays strike down
//    round the diver in a star, then another star turned between, and then the heart of the crown comes down where the
//    diver stood (frostbite 6-10, a stun of 30, chilled): get out between the rays and out of the middle. Enraged, a
//    third star. At its last stand the tusk lunges too. It fights to the end (provoked as it comes; the framework will
//    not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): seared skyhorn (its dark loin seared at the edges and sliced, raw in the middle;
//    cooked, a stove too) and for a day its eater's aim is quick (AimingDelayFactor -0.25); skyhorn muktuk (the skin and
//    the fat under it, cut raw in cubes, the old food of the far north; raw) and for a day they hunt like the watchers
//    did, unseen (HuntingStealth +0.3).
//  SLAIN: its tusk (OS_PitSkyhornTusk, still glowing faintly green), and what lay where it went down: the watchers'
//    things it had broken through the ice for: silver 15-30, glass 6-10 (the light jars), jade 2-4.
//
// ErrorOnce 81241577 (the kill, in FishSwim.cs), 81241578 (taken, in PitSalvage), 81241579 (the breach); 81241580 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Skyhorn : PitLeviathan
    {
        public override string Key { get { return "Skyhorn"; } }
        public override string Biome { get { return "Aurora"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Skyhorn"; } }
        public override string BroodCall { get { return "whistles long and low under the ice, and the things of the aurora shelf come out to it"; } }

        public const string FishDef = "Fish_Pit_Skyhorn", TuskDef = "OS_PitSkyhornTusk", KinFish = "Fish_Pit_Narwhal";
        public const float OmenBuild = 6f, Drift = 0.01f, TakeBuild = 1f, KinBuild = 2f;
        public const float Reach = 34f, BreachFar = 17f, PoolR = 3.2f, IceIn = 3.4f, IceOut = 5.6f;
        public const float TuskReach = 10f, TuskLen = 18f, TuskHalf = 0.9f, TuskFan = 20f;
        public const float CurtainReach = 22f, CurtainLen = 13f, CurtainHalf = 0.75f, CurtainStep = 2.6f;
        public const float SongStep = 4f, SongBand = 1.3f;
        public const float RayIn = 1.6f, RayLen = 13f, RayHalf = 0.6f, HeartR = 2.4f;
        public const int MoveGap = 520, MoveGapEnraged = 350, BreachWarn = 110, IceAfter = 40;
        public const int TuskWarn = 90, TuskEach = 35;
        public const int CurtainWarn = 110, CurtainEach = 60, Curtains = 7;
        public const int SongRings = 4, SongWarn = 90, SongEach = 30;
        public const int Rays = 12, CoronaWarn = 130, CoronaEach = 45;
        const int MoveBreach = 1;
        static readonly Color Light = new Color(0.4f, 1f, 0.6f), Ice = new Color(0.7f, 0.9f, 1f), Violet = new Color(0.7f, 0.5f, 1f);

        static bool OnTheShelf(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Aurora";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Skyhorn");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Light, 3f);
        }

        // From CompPitSalvage: the watchers' camp robbed, or the floes broken.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!OnTheShelf(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName.EndsWith("Lit", StringComparison.Ordinal)) defName = defName.Substring(0, defName.Length - 3);
            if (defName != "TallyStone" && defName != "LightJars" && defName != "SealHole" && defName != "WatchersSledge") return;
            Add(map, at, TakeBuild, "*a whistle, far off*");
        }

        // From FishPawn.Kill: one of its narwhals, killed.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!OnTheShelf(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*the lights flicker*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0) r.build += Drift;
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the lights stop*", Light, 2.5f);
                Messages.Message("Over the aurora shelf the lights have stopped moving: every green curtain hangs still at once, as if something were holding its breath. From far off under the ice comes a long whistle, the sound narwhals make to each other, but deeper than any narwhal, so deep it is felt in the teeth. The narwhal pods have gone quiet and turned all one way.",
                    ours.Count > 0 ? new LookTargets(ours[0]) : LookTargets.Invalid, MessageTypeDefOf.ThreatSmall, false);
                return;
            }
            if (r.state == PitLeviathanRecord.Omen)
            {
                if (now - r.omenTick < OmenTicks) return;
                Pawn p = Spawn(map, r);
                if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
                r.build = 0f; r.bareUntil = -1;
                Provoke(r);
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Skyhorn comes up through the lights again" : "The Skyhorn",
                    (r.scarred
                        ? "It is the Skyhorn again, the old bull of the narwhals, the scars your divers left in its grey hide gone white like the rest of it. The lights run up and down its tusk as they did. It has come up under the shelf to finish what was started.\n\n"
                        : "Up through the green light comes a narwhal as long as a ship: slate grey mottled white like old ice, and out of its head a spiral tusk three men long that glows the green of the lights overhead, the aurora running up and down it in waves. It is the old bull of the narwhal pods, and the shelf is its. The watchers who camped here cut its tally on their stones, and the last line on every one of them is the same: the horn came. Divers will call it the Skyhorn.\n\n")
                    + "Keep off it and it dives and comes up under you: a pool of light gathers where you stand, and a ring of ice bursts round it after. Get out of the pool, and then not too far out.\n\n"
                    + "Near, its tusk lunges down a long lane of light: step off the line. Further, the lights come down round you in long curtains, every other one and then the rest: stand between, then step into a spent one. Far off, it sings, and the song goes out in rings: step through each. And sometimes the lights draw into a crown over you, and its rays come down in a star and then another, and then the heart of it: get out between the rays and out of the middle.\n\n"
                    + "It has not come to be driven off. It fights to the end.",
                    LetterDefOf.ThreatBig, new LookTargets(p));
            }
        }

        static void Provoke(PitLeviathanRecord r)
        {
            if (r.provoked || r.pawn == null) return;
            r.provoked = true;
            Pawn p = r.pawn;
            if (p.mindState != null && p.mindState.mentalStateHandler != null)
                p.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, transitionSilently: true);
        }

        // THE CORONA: rays striking round the diver in a star, a star turned between, then the heart; enraged, a third star
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            int stars = phase >= 2 ? 3 : 2;
            float a0 = Rand.Range(0f, 360f / Rays);
            int last = CoronaWarn;
            for (int s = 0; s < stars; s++)
            {
                int when = CoronaWarn + s * CoronaEach;
                float a = a0 + (s % 2 == 1 ? 180f / Rays : 0f) + (s == 2 ? 90f / Rays : 0f);
                for (int k = 0; k < Rays; k++)
                {
                    Vector3 u = Vector3Utility.FromAngleFlat(a + k * 360f / Rays);
                    m.Blow(PitLeviathanMark.Lane, p, c + u * RayIn, c + u * RayLen, RayHalf, 0f, when, DamageDefOf.Frostbite, 6, 10, 30, 0.05f, s % 2 == 0 ? Light : Violet, null);
                }
                last = when;
            }
            last += CoronaEach;
            m.Blow(PitLeviathanMark.Disc, p, c, c, HeartR, 0f, last, DamageDefOf.Frostbite, 6, 10, 30, 0.08f, Ice, null);
            if (phase >= 3 && target != null) last = Mathf.Max(last, Tusk(m, p, target.DrawPos, CoronaWarn + 30, false));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the corona*", Light, 3.5f);
        }

        public override void Present(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            r.lastHp = Hp(p);
            if (r.state == PitLeviathanRecord.Fleeing || r.state == PitLeviathanRecord.Leaving)
            {
                if (p.Position.InHorDistOf(r.moveA.ToIntVec3(), 3f) || now > r.moveEnd)
                {
                    p.Destroy();
                    r.pawn = null; r.lastLeft = now;
                    r.state = PitLeviathanRecord.Asleep; r.build = 0f;
                    Messages.Message("The Skyhorn has gone down under the ice, and overhead the lights have begun to move again. Far off the narwhals are whistling. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveBreach)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Surface(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Skyhorn's breach: " + e, 81241579); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > BreachFar && Rand.Chance(0.55f)) StartBreach(map, r, target);
            else if (dist <= TuskReach && Rand.Chance(0.6f)) StartTusk(map, r, target);
            else if (dist <= CurtainReach) StartCurtains(map, r, target);
            else StartSong(map, r, target);
            r.nextMove = Mathf.Max(r.nextMove, now + (Enraged(r) ? MoveGapEnraged : MoveGap) + Rand.Range(0, 120));
        }

        int Warn(PitLeviathanRecord r, int ticks) { return Enraged(r) ? ticks * 3 / 5 : ticks; }

        static void Hold(Pawn p, int warn)
        {
            if (p.jobs != null) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
        }

        static void Face(Pawn p, Vector3 to)
        {
            Vector3 dir = to - p.DrawPos; dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f) p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
        }

        // the breach: a pool of light under the diver, it comes up there, and a ring of ice bursts round it after
        void StartBreach(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            IntVec3 to = IntVec3.Invalid;
            IntVec3 at = target.Position;
            if (at.InBounds(map) && at.Standable(map)) to = at;
            for (int k = 0; k < 8 && !to.IsValid; k++)
            {
                IntVec3 c = at + GenRadial.RadialPattern[Rand.Range(1, 20)];
                if (c.InBounds(map) && c.Standable(map)) to = c;
            }
            if (!to.IsValid) { StartSong(map, r, target); return; }
            Vector3 end = to.ToVector3Shifted(); end.y = 0f;
            int warn = Warn(r, BreachWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Disc, p, end, end, PoolR, 0f, warn, DamageDefOf.Blunt, 10, 15, 40, 0f, Light, null);
            m.Blow(PitLeviathanMark.Ring, p, end, end, IceOut, IceIn, warn + IceAfter, DamageDefOf.Frostbite, 5, 8, 25, 0.06f, Ice, null);
            r.move = MoveBreach; r.moveA = end; r.moveFire = Find.TickManager.TicksGame + warn;
            Face(p, end);
            Hold(p, warn + 10);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it dives*", Light, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + IceAfter;
        }

        static void Surface(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            for (int k = 0; k < 8; k++) MoteMaker.ThrowText(p.DrawPos + Vector3Utility.FromAngleFlat(k * 45f) * 1.8f, map, "*", Ice, 1.5f);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*it breaches*", Light, 3f);
        }

        // the tusk: a lance of light from it down a long lane at the diver; enraged, two more either side; returns the last tick
        static int Tusk(PitLeviathanMap m, Pawn p, Vector3 to, int warn, bool fan)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = to - me; dir.y = 0f;
            float aim = dir.sqrMagnitude < 0.01f ? Rand.Range(0f, 360f) : dir.AngleFlat();
            Vector3 u = Vector3Utility.FromAngleFlat(aim);
            m.Blow(PitLeviathanMark.Lane, p, me + u * 1.5f, me + u * TuskLen, TuskHalf, 0f, warn, DamageDefOf.Stab, 10, 16, 30, 0f, Light, null);
            if (!fan) return warn;
            for (int s = -1; s <= 1; s += 2)
            {
                Vector3 w = Vector3Utility.FromAngleFlat(aim + s * TuskFan);
                m.Blow(PitLeviathanMark.Lane, p, me + w * 1.5f, me + w * TuskLen, TuskHalf, 0f, warn + TuskEach, DamageDefOf.Stab, 10, 16, 30, 0f, Violet, null);
            }
            return warn + TuskEach;
        }

        void StartTusk(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, TuskWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int last = Tusk(m, p, target.DrawPos, warn, Enraged(r));
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the tusk*", Light, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the curtains: long parallel curtains of light round the diver, the odd ones then the even; enraged, the odd again
        void StartCurtains(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, CurtainWarn), each = Enraged(r) ? CurtainEach * 4 / 5 : CurtainEach;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 u = Vector3Utility.FromAngleFlat(Rand.Range(0f, 180f)), v = new Vector3(u.z, 0f, -u.x);
            int waves = Enraged(r) ? 3 : 2, last = warn;
            for (int w = 0; w < waves; w++)
            {
                int when = warn + w * each;
                for (int k = 0; k < Curtains; k++)
                {
                    if (k % 2 != w % 2) continue;
                    Vector3 at = c + v * ((k - (Curtains - 1) / 2f) * CurtainStep);
                    m.Blow(PitLeviathanMark.Lane, p, at - u * CurtainLen, at + u * CurtainLen, CurtainHalf, 0f, when, DamageDefOf.Frostbite, 5, 9, 25, 0.05f, w % 2 == 0 ? Light : Violet, null);
                }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the lights come down*", Light, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the song: rings going out from it one after another; enraged, rings between the rings
        void StartSong(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, SongWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int last = warn;
            int rings = Enraged(r) ? SongRings * 2 : SongRings;
            float step = Enraged(r) ? SongStep / 2f : SongStep;
            int each = Enraged(r) ? SongEach / 2 : SongEach;
            for (int k = 1; k <= rings; k++)
            {
                float outer = k * step + 1f;
                int when = warn + (k - 1) * each;
                m.Blow(PitLeviathanMark.Ring, p, me, me, outer, Mathf.Max(0f, outer - SongBand), when, DamageDefOf.Blunt, 3, 6, 60, 0f, k % 2 == 0 ? Violet : Light, null);
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it sings*", Violet, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing tk = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(TuskDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                tk = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (tk == null || !GenPlace.TryPlaceThing(tk, at, map, ThingPlaceMode.Near)) tk = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Silver", Rand.RangeInclusive(15, 30));
                Drop(map, at, "OS_PitGlass", Rand.RangeInclusive(6, 10));
                Drop(map, at, "Jade", Rand.RangeInclusive(2, 4));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the lights move*", Light, 3f);
            Find.LetterStack.ReceiveLetter("The Skyhorn is dead",
                "It has gone down on the shelf with its tusk out before it, and the green has run out of the tusk and back up into the lights, which have begun to move again overhead, slowly, as if nothing had happened. The narwhals will need a new old bull.\n\n"
                + "Where it went down lay what it had broken through the ice for over the years: the watchers' things, coins and the glass of their light jars, and a little jade."
                + (tk != null ? " Your divers have taken its tusk, and there is still a faint green in it, deep in the spiral." : "")
                + "\n\nIts meat is dark and rich. Sear the loin and slice it; or cut the skin and fat raw in cubes, the old way of the far north.",
                LetterDefOf.PositiveEvent, tk != null ? new LookTargets(tk) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
        }

        static void Drop(Map map, IntVec3 at, string def, int n)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            while (d != null && n > 0)
            {
                Thing t = ThingMaker.MakeThing(d);
                t.stackCount = Mathf.Min(n, d.stackLimit);
                n -= t.stackCount;
                GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
            }
        }
    }
}
