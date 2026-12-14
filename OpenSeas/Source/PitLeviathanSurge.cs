// THE SURGE (14 Dec). A leviathan that is fighting is not to be shot at from across the layer. When every diver it can
// find (within SurgeLook) has kept at least SurgeFar cells off it for SurgeWait ticks (SurgeWaitLast at its last stand),
// and it is fighting (provoked, or enraged), not spent, not about to be, not in a move of its own and nobody is inside
// it, it marks a lane from itself through the nearest diver and two cells past, and SurgeWarn ticks later (four fifths
// of that enraged, SurgeWarnLast at its last stand) it drives down it, a cell a tick, and everyone in the lane is hit
// (SurgeDmin to SurgeDmax, blunt, a SurgeStun-tick stun). It holds still while it gathers; it stops early at anything it
// cannot pass. Then not again for SurgeGap ticks. The first surge in a fight is told in a message: keep close, or keep
// moving. Each leviathan surges its own way (SurgeName). Not saved: a surge under way when the game is saved is lost.
// ErrorOnce 81241369 (the surge), 81241370 (its run). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public partial class PitLeviathanMap
    {
        public const float SurgeFar = 15f, SurgeLook = 60f, SurgeHalf = 1.6f, SurgeMax = 40f;
        public const int SurgeWait = 300, SurgeWaitLast = 180, SurgeWarn = 120, SurgeWarnLast = 80, SurgeGap = 900;
        public const int SurgeDmin = 10, SurgeDmax = 16, SurgeStun = 60;

        class SurgeRun { public Pawn by; public Vector3 a, b; public int start; }
        readonly Dictionary<string, int> farSince = new Dictionary<string, int>();
        readonly Dictionary<string, int> surgeNext = new Dictionary<string, int>();
        readonly HashSet<string> surgeTold = new HashSet<string>();
        readonly List<SurgeRun> surges = new List<SurgeRun>();

        static string SurgeName(PitLeviathan l)
        {
            switch (l.GetType().Name)
            {
                case "LanternThief": return "it comes through the dark";
                case "GrottoBull": return "it charges";
                case "Ironfoot": return "it stamps across";
                case "AmberSleeper": return "it rolls over you";
                case "WreckBorer": return "it bores through";
                case "LashViper": return "it strikes";
                case "SteepleCrab": return "it scuttles";
                case "OldJaw": return "it lunges";
                case "Listener": return "it comes for the sound";
                case "ZodiacRay": return "it falls on you";
                case "TheOther": return "it steps through the glass";
                case "Hoardmother": return "she hauls herself across the floor";
                case "Stormwing": return "it comes down out of the banks";
                case "Cantor": return "it rises through the floor";
                case "Lightcatcher": return "it lifts off the floor in a flash";
                case "PitchWyrm": return "it comes up out of the pitch";
                case "Smasher": return "it darts";
                case "Shroud": return "it sinks over you";
                case "Vesper": return "its eyes open beside you";
                case "Clearblood": return "it comes up through the salt";
                case "Fleeceworm": return "it comes up a chimney";
                case "CinderIguana": return "it comes up out of the cracks in a gout of steam";
                case "Chainmother": return "it streams at you along its whole length";
                case "Quern": return "it comes over you like a kite's shadow";
                case "Glory": return "it comes at you mouth first, running every colour";
                case "Undertaker": return "it comes at you slow, and then not slow, its jaw rolling";
                case "Fourlegs": return "it rears up on its four fins and walks straight through you";
                case "RoadMother": return "she comes along the road through you, lamps first";
                case "Bloodletter": return "it reaches for you sucker first and loops straight through you";
                case "Shusher": return "it darts straight through you and back across, too fast to see";
                case "OldBlue": return "it flips at you all at once, the way a lobster flips, right along the line and through you";
                case "LastExpress": return "it runs at you the whole length of it at once, along the line and through you, and its carriages follow";
                case "OldLight": return "its eye turns on you and the beam comes round, through you and on";
                case "Knell": return "it tolls, and the sound comes out at you in rings, and every bell on the field answers";
                case "Showcase": return "it comes at you dragging its whole tank, claw first, and the glass goes over you";
                case "OldSoak": return "it comes up out of the hot pool at you, tusks first, and the steam goes over you";
                case "HighDiver": return "it comes down off the top board straight at you, wings folded, and the pool comes up round you";
                case "LeadingLady": return "she sweeps down off the stage over the orchestra pit straight at you, fans spread, and the house lights go out";
                case "PaintedMare": return "she comes off the carousel at you at a gallop, mane flying, and the organ plays faster";
                case "OrchardFather": return "he comes stalking down the row at you on his long grey legs, and the trees either side of you lean in";
                case "Unclaimed": return "it comes out from between the shelves at you at a run, the trunk banging on its back and every umbrella on it open";
                case "Firmament": return "it comes down out of the dome at you all at once, every arm open and every tip of it lit";
                case "ReturnToSender": return "it comes down the hall at you all mouth, its jaw open wider than the counter, the letters spilling out of its sack behind it";
                case "OldBogey": return "it comes out from under the great cradle at you all at once, walking fast on its hand-fins, mouth wide";
                case "Swallow": return "it comes across the bright floor at you on its back with its wings spread wide and the stolen stings in every finger of them";
                case "Glazier": return "she comes across the beds at you all arms, and the flowers light up under her as she goes and you can see the sand through her";
                case "Bishop": return "he comes down the nave at you low over the salt with his mitre up and his cope of fringe streaming, and every saltfin parts for him";
                case "Mourner": return "she comes out of the ring of stone divers in one movement, no faster than a statue walks and then much faster, her thirteen spines up";
                case "Chaperone": return "she comes across the floor at you on her two broad fins with her fan up, and every gold chair along the wall turns to watch";
                case "Midnight": return "it comes on along the line to you in jerks, tick, tick, tick, and lands";
                case "Sounder": return "the floor goes from under you and it comes up through the hole";
                case "Skyhorn": return "it breaches straight up through you, tusk first";
                case "Groundskeeper": return "it scuttles straight through you, shears open";
                case "Tongue": return "it curls into a ball and rolls straight through you";
                case "Widower": return "it flicks its tail and shoots straight through you, its veil cutting";
                case "Barrenmaker": return "it rolls in over a fallen trunk";
                case "Skygazer": return "its jaws come up out of the dust";
                default: return "it surges";
            }
        }

        bool Surging(Pawn p)
        {
            for (int i = 0; i < surges.Count; i++) if (surges[i].by == p) return true;
            return false;
        }

        void Surge(PitLeviathan l, PitLeviathanRecord r, int now)
        {
            Pawn p = r.pawn;
            string key = l.Key;
            if (p == null || !p.Spawned || p.Dead || p.Downed || r.state != PitLeviathanRecord.Here || r.inside != null) { farSince.Remove(key); return; }
            if (!r.provoked && r.phase < 2) { farSince.Remove(key); return; }
            if (r.move != 0 || openAt.ContainsKey(key) || openEnd.ContainsKey(key) || Surging(p)) return;
            List<Pawn> ds = Divers(p, SurgeLook);
            if (ds.Count == 0) { farSince.Remove(key); return; }
            Pawn t = ds[0];
            if (t.Position.InHorDistOf(p.Position, SurgeFar)) { farSince.Remove(key); return; }
            int since;
            if (!farSince.TryGetValue(key, out since)) { farSince[key] = now; return; }
            if (now - since < (r.phase >= 3 ? SurgeWaitLast : SurgeWait)) return;
            int next;
            if (surgeNext.TryGetValue(key, out next) && now < next) return;
            Vector3 a = p.DrawPos, b = t.DrawPos; a.y = 0f; b.y = 0f;
            Vector3 dir = b - a;
            float len = dir.magnitude;
            if (len < 0.5f) return;
            dir /= len;
            len = Mathf.Min(len + 2f, SurgeMax);
            b = a + dir * len;
            int warn = r.phase >= 3 ? SurgeWarnLast : r.phase >= 2 ? SurgeWarn * 4 / 5 : SurgeWarn;
            Color col = new Color(1f, 0.35f, 0.3f);
            Blow(PitLeviathanMark.Lane, p, a + dir * 1.5f, b, SurgeHalf, 0f, warn, DamageDefOf.Blunt, SurgeDmin, SurgeDmax, SurgeStun, 0f, col, null);
            SurgeRun s = new SurgeRun();
            s.by = p; s.a = a; s.b = b; s.start = now + warn;
            surges.Add(s);
            if (r.nextMove < now + warn + 60) r.nextMove = now + warn + 60;
            if (p.jobs != null)
            {
                Job j = JobMaker.MakeJob(JobDefOf.Wait_Combat);
                j.expiryInterval = warn;
                p.jobs.StartJob(j, JobCondition.InterruptForced);
            }
            p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
            farSince.Remove(key);
            surgeNext[key] = now + SurgeGap;
            string name = SurgeName(l);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2.4f), map, "*" + name + "*", col, 3.5f);
            if (surgeTold.Contains(key)) return;
            surgeTold.Add(key);
            Messages.Message(l.Name.CapitalizeFirst() + " will not be shot at from across the water: " + name + ", straight down the marked lane at " + t.LabelShort + ". Get out of the lane. Keep close to it, or keep moving, and it has less reason to.",
                new LookTargets(t), MessageTypeDefOf.ThreatBig, false);
        }

        void TickSurges(int now)
        {
            for (int i = surges.Count - 1; i >= 0; i--)
            {
                SurgeRun s = surges[i];
                Pawn p = s.by;
                if (p == null || p.Dead || !p.Spawned || p.Map != map || p.Downed) { surges.RemoveAt(i); continue; }
                if (now < s.start) continue;
                float len = (s.b - s.a).magnitude;
                float done = now - s.start;
                if (done > len) { surges.RemoveAt(i); continue; }
                Vector3 dir = (s.b - s.a) / Mathf.Max(0.01f, len);
                IntVec3 c = (s.a + dir * done).ToIntVec3();
                if (!c.InBounds(map) || !c.Walkable(map)) { surges.RemoveAt(i); continue; }
                if (p.Position != c) { p.Position = c; p.Notify_Teleported(false, false); }
                p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
                if ((int)done % 3 == 0) FleckMaker.ThrowDustPuffThick(p.DrawPos, map, 2.2f, new Color(0.5f, 0.45f, 0.45f));
            }
        }
    }
}
