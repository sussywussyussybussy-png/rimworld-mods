// THE DEEP'S OWN SOUNDS (round 1202). A cesspit layer on screen is never quite silent: now and then (about one look in
// twelve, a little under once a game hour), quietly, on the camera, one of the deep's sounds (OS_Pit_Deep, seven clips
// from Source/AudioGen/cloud/PitDeepAudio.py): rock settling far off, something huge and far away calling once, a
// stream of bubbles going past, or the dry crackle of snapping shrimp all round. Never twice the same in a row.
// THE SHALLOWS (round 1203): the cesspit's own sea on screen has its own, as often: small waves lapping the sand,
// glass minnows jumping in the crystal water with a faint glassy ring, and the storm gulls' far cries
// (OS_Pit_Shallows, Source/AudioGen/cloud/PitShallowsAudio.py and the gulls' own clips).
// THE DEEP'S SOUNDS MEAN SOMETHING (round 1633). On a layer the sounds are no longer only for the camera: while the
// colony has divers down there, about one look in twelve one of the four happens, by one diver (never the same kind
// twice running), whether the layer is on screen or not; the sound plays only if it is. Each has its own SoundDef now
// (OS_Pit_DeepCreak, OS_Pit_DeepGroan, OS_Pit_DeepDrift, OS_Pit_DeepCrackle, the same clips):
//  - THE ROCK SETTLES: grit and stones patter down a few cells from the diver (rock rubble, dust). One time in four a
//    stone comes down on the diver themself: a small knock (2 to 4 blunt), and a message.
//  - SOMETHING CALLS, FAR DOWN: every diver on the layer hears it. If the Pit Log has the mourning whale, they know
//    the voice ("only a whale, a long way off", +1, six hours); if not, "something called, far down" (-2, six hours).
//  - BUBBLES GO PAST: a stream of air from a vent below goes up beside the diver, and every diver within three cells
//    of it gets a mouthful (CesspitBody.Gulp, 0.05 of a full breath).
//  - THE SNAPPING SHRIMP: the crackle stuns every small wild creature (body size up to 0.5, not hidden) within eight
//    cells of the diver for four seconds: easy to catch, or to slip past.
// From PitHunt's 250-tick list, ErrorOnce 81224439 (and 81237940 for the kinds). Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public static class PitDeepSounds
    {
        public const string Sound = "OS_Pit_Deep", Shallows = "OS_Pit_Shallows";
        public const float Chance = 1f / 12f;
        // round 1633
        public static readonly string[] Kinds = { "OS_Pit_DeepCreak", "OS_Pit_DeepGroan", "OS_Pit_DeepDrift", "OS_Pit_DeepCrackle" };
        public const string CallThought = "OS_PitThought_DeepCall", WhaleThought = "OS_PitThought_DeepCallWhale", Whale = "Fish_Pit_MourningWhale";
        public const float StoneChance = 0.25f, BubbleReach = 3f, BubbleAir = 0.05f, ShrimpReach = 8f, SmallSize = 0.5f;
        public const int StoneMin = 2, StoneMax = 5, ShrimpStun = 240;
        static int last = -1;

        public static void Tick(Map map)
        {
            if (map == null || !Rand.Chance(Chance)) return;
            if (Cesspit.IsSurface(map))
            {
                if (Find.CurrentMap != map) return;
                SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(Shallows);
                if (s != null) s.PlayOneShotOnCamera(map);
                return;
            }
            if (CesspitLayers.DepthOf(map) < 1) return;
            List<Pawn> divers = new List<Pawn>();
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++) if (!ours[i].Dead && !ours[i].Downed) divers.Add(ours[i]);
            if (divers.Count == 0) return;
            int kind = last < 0 ? Rand.Range(0, Kinds.Length) : Rand.Range(0, Kinds.Length - 1);
            if (last >= 0 && kind >= last) kind++;       // never the same kind twice running
            last = kind;
            Pawn d = divers.RandomElement();
            try
            {
                switch (kind)
                {
                    case 0: Settle(d, map); break;
                    case 1: Call(map, divers); break;
                    case 2: Drift(d, map); break;
                    default: Crackle(d, map); break;
                }
            }
            catch (System.Exception e) { Log.ErrorOnce("[Open Seas] what the deep's sounds do: " + e, 81237940); }
        }

        static void Play(int kind, IntVec3 at, Map map)
        {
            if (Find.CurrentMap != map) return;
            SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(Kinds[kind]) ?? DefDatabase<SoundDef>.GetNamedSilentFail(Sound);
            if (s == null) return;
            if (kind == 1) s.PlayOneShotOnCamera(map);
            else s.PlayOneShot(new TargetInfo(at, map));
        }

        // the rock settles: stones come down near the diver, and now and then on them
        static void Settle(Pawn d, Map map)
        {
            bool hit = Rand.Chance(StoneChance);
            IntVec3 at = d.Position;
            if (!hit)
            {
                IntVec3 c;
                if (CellFinder.TryFindRandomCellNear(d.Position, map, 4, delegate(IntVec3 x) { return x.Standable(map) && !x.InHorDistOf(d.Position, 1.9f); }, out c)) at = c;
            }
            Play(0, at, map);
            for (int i = 0; i < 3; i++)
            {
                IntVec3 c = at + GenRadial.RadialPattern[Rand.Range(0, 9)];
                if (!c.InBounds(map) || !c.Standable(map)) continue;
                FilthMaker.TryMakeFilth(c, map, ThingDefOf.Filth_RubbleRock, 1);
                FleckMaker.ThrowDustPuff(c, map, 1.2f);
            }
            if (!hit) return;
            d.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(StoneMin, StoneMax)));
            MoteMaker.ThrowText(d.DrawPos, map, "ow", new Color(0.85f, 0.8f, 0.7f), 2.5f);
            Messages.Message("Somewhere in the dark the rock settles with a long groan, and a stone comes down out of the water above and catches " + d.LabelShort + ".",
                new LookTargets(d), MessageTypeDefOf.NegativeHealthEvent, false);
        }

        // something huge and far away calls once
        static void Call(Map map, List<Pawn> divers)
        {
            Play(1, divers[0].Position, map);
            PitLog log = PitLog.Get;
            bool known = log != null && log.Seen(Whale);
            for (int i = 0; i < divers.Count; i++) PitThoughts.Give(divers[i], known ? WhaleThought : CallThought);
        }

        // a stream of bubbles goes up past the diver, and they catch a breath of it
        static void Drift(Pawn d, Map map)
        {
            IntVec3 at = d.Position;
            IntVec3 c;
            if (CellFinder.TryFindRandomCellNear(d.Position, map, 2, delegate(IntVec3 x) { return x.InBounds(map) && x != d.Position; }, out c)) at = c;
            Play(2, at, map);
            Vector3 v = at.ToVector3Shifted();
            for (int i = 0; i < 6; i++) FleckMaker.ThrowAirPuffUp(v + new Vector3(Rand.Range(-0.4f, 0.4f), 0f, Rand.Range(-0.6f, 0.8f)), map);
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || !p.Position.InHorDistOf(at, BubbleReach)) continue;
                if (CesspitBody.Gulp(p, BubbleAir)) MoteMaker.ThrowText(p.DrawPos, map, "a breath", new Color(0.75f, 0.9f, 1f), 2.5f);
            }
        }

        // the snapping shrimp: a crackle all round, and the small things near the diver hang stunned in the water
        static void Crackle(Pawn d, Map map)
        {
            Play(3, d.Position, map);
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int n = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Faction != null || f.BodySize > SmallSize) continue;
                if (!f.Position.InHorDistOf(d.Position, ShrimpReach) || PitAmbush.Hidden(f) || f.stances == null || f.stances.stunner == null) continue;
                f.stances.stunner.StunFor(ShrimpStun, null, false);
                n++;
            }
            if (n > 0) MoteMaker.ThrowText(d.DrawPos, map, "crackle", new Color(0.95f, 0.85f, 0.6f), 2.5f);
        }
    }
}
