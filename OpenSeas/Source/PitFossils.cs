// LOOSE FOSSILS (round 1164). The fossil bed's slabs (OS_PitFeature_Fossil) are "old stone full of shells and bones from
// the seas before the seas". Each 250 ticks from PitHunt, on the fossil bed: a diver standing beside a slab may (one
// chance in fifteen a look) prise a loose fossil out of it (OS_PitFossil, an ammonite in a flake of stone), "*chip*",
// with a message. Each slab gives one; at most three a visit to the layer. Per layer map, not saved.
// ErrorOnce 81224416. Not tested in the game. C# 5.
// TURNED OVER AT HOME (round 1621). At home a colonist can sit with a fossil and turn it over in the light (a use, the
// fossil is kept): they notice one thing about it (Looks), learn a little (Intellectual, StudyXp) and feel their own
// troubles grow very small for a while (OS_PitThought_FossilTurned, +3, two days; not again while they have it).
// ErrorOnce 81237880.
// THE LEEDSICHTHYS GOES OVER (round 1669). At night on the fossil bed the biggest fish there has ever been drifts over
// with its mouth open. A diver within Hear cells of it may hear the water going through it like wind through a barn
// (OS_Pit_LeedsPass, from Source/AudioGen/cloud/PitAudio_Creatures2.py; at most once a game hour a layer). One within
// Watch cells who can see it, awake and not drafted, looks up as it goes over: "the leedsichthys went over"
// (OS_PitThought_LeedsOver, +4 for a day; not again while it lasts), and the first time a visit, a message.
// ErrorOnce 81238120.
// THE TRILOBITES MOULT (round 1670). By day on the fossil bed a wild trilobite now and then (one chance in MoultOdds a
// look each) creeps out of its old shell and leaves it lying where it was, "*crick*": a trilobite moult
// (OS_PitTrilobiteMoult), whole and empty, a small find for the colony's shelf. At most MaxMoults a visit; the first
// time a visit, a message if a colonist is down there. ErrorOnce 81238121.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public static class PitFossils
    {
        public const string Place = "Fossil", Slab = "OS_PitFeature_Fossil", Fossil = "OS_PitFossil";
        public const float Chance = 1f / 15f, Near = 1.5f;
        public const int MaxPerVisit = 3;
        static readonly HashSet<int> chipped = new HashSet<int>();            // slab thing ids
        static readonly Dictionary<int, int> found = new Dictionary<int, int>(); // layer map id -> fossils this visit

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            try { LeedsOver(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the leedsichthys goes over: " + e, 81238120); }
            try { Moults(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the trilobites moult: " + e, 81238121); }
            int n;
            found.TryGetValue(map.uniqueID, out n);
            if (n >= MaxPerVisit) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            ThingDef slabDef = DefDatabase<ThingDef>.GetNamedSilentFail(Slab), fossilDef = DefDatabase<ThingDef>.GetNamedSilentFail(Fossil);
            if (slabDef == null || fossilDef == null) return;
            List<Thing> slabs = map.listerThings.ThingsOfDef(slabDef);
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || p.Downed || !p.Awake()) continue;
                for (int j = 0; j < slabs.Count; j++)
                {
                    Thing s = slabs[j];
                    if (chipped.Contains(s.thingIDNumber) || !p.Position.InHorDistOf(s.Position, Near)) continue;
                    if (!Rand.Chance(Chance)) break;
                    chipped.Add(s.thingIDNumber);
                    found[map.uniqueID] = n + 1;
                    Thing t = ThingMaker.MakeThing(fossilDef);
                    GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
                    MoteMaker.ThrowText(s.DrawPos, map, "*chip*", new Color(0.86f, 0.8f, 0.66f), 2.5f);
                    Messages.Message(p.LabelShort + " has worked a loose fossil out of a slab in the fossil bed: a coiled shell, older than any sea there is now.",
                        new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
            }
        }

        // ---------------------------------------------------------------- round 1669: the leedsichthys goes over
        public const string Leeds = "Fish_Pit_Leedsichthys", LeedsSound = "OS_Pit_LeedsPass", LeedsThought = "OS_PitThought_LeedsOver";
        public const float Hear = 18f, Watch = 10f, HearChance = 0.4f;
        public const int HearEvery = 2500;
        static readonly Dictionary<int, int> leedsHeard = new Dictionary<int, int>();   // layer map id -> tick last heard
        static readonly HashSet<int> leedsTold = new HashSet<int>();                     // layer map ids told of it

        static void LeedsOver(Map map)
        {
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            List<Pawn> fish = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == Leeds) fish.Add(f);
            }
            if (fish.Count == 0) return;
            ThoughtDef over = DefDatabase<ThoughtDef>.GetNamedSilentFail(LeedsThought);
            Pawn loudest = null; float best = Hear * Hear;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn d = ours[j];
                if (d.Dead || d.Downed) continue;
                Pawn nearest = null; float nd = float.MaxValue;
                for (int i = 0; i < fish.Count; i++)
                {
                    float dd = (fish[i].Position - d.Position).LengthHorizontalSquared;
                    if (dd < nd) { nd = dd; nearest = fish[i]; }
                }
                if (nearest == null || nd > Hear * Hear) continue;
                if (nd <= best) { best = nd; loudest = nearest; }
                if (over == null || nd > Watch * Watch || d.Drafted || !d.Awake() || d.needs == null || d.needs.mood == null) continue;
                if (d.needs.mood.thoughts.memories.GetFirstMemoryOfDef(over) != null) continue;
                if (!GenSight.LineOfSight(d.Position, nearest.Position, map)) continue;
                PitThoughts.Give(d, LeedsThought);
                if (leedsTold.Add(map.uniqueID))
                    Messages.Message(d.LabelShort + " looked up as the leedsichthys went over, slow as weather, with its mouth open wide enough to take a boat. It did not so much as look down.",
                        new LookTargets(nearest), MessageTypeDefOf.NeutralEvent, false);
            }
            if (loudest == null || !Rand.Chance(HearChance)) return;
            int now = Find.TickManager.TicksGame, last;
            if (leedsHeard.TryGetValue(map.uniqueID, out last) && now - last < HearEvery) return;
            leedsHeard[map.uniqueID] = now;
            SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(LeedsSound);
            if (s != null) s.PlayOneShot(new TargetInfo(loudest.Position, map));
        }

        // ---------------------------------------------------------------- round 1670: the trilobites moult
        public const string Trilobite = "Fish_Pit_Trilobite", Moult = "OS_PitTrilobiteMoult";
        public const int MoultOdds = 200, MaxMoults = 2;
        static readonly Dictionary<int, int> moulted = new Dictionary<int, int>();   // layer map id -> moults this visit
        static readonly HashSet<int> moultTold = new HashSet<int>();

        static void Moults(Map map)
        {
            if (PitBiomes.NightNow()) return;
            int n;
            moulted.TryGetValue(map.uniqueID, out n);
            if (n >= MaxMoults) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Moult);
            if (def == null) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != Trilobite || f.Faction != null) continue;
                if (Rand.Range(0, MoultOdds) != 0) continue;
                moulted[map.uniqueID] = n + 1;
                Thing t = ThingMaker.MakeThing(def);
                if (!GenPlace.TryPlaceThing(t, f.Position, map, ThingPlaceMode.Near)) return;
                MoteMaker.ThrowText(f.DrawPos, map, "*crick*", new Color(0.86f, 0.8f, 0.66f), 2.5f);
                if (map.mapPawns.FreeColonistsSpawnedCount > 0 && moultTold.Add(map.uniqueID))
                    Messages.Message("A trilobite has crept out of its old shell in the fossil bed, soft and new, and left the shell lying on the floor: whole, down to the eyes, and empty.",
                        new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }
    }

    // round 1621: a fossil turned over at home
    public class CompUseEffect_PitFossil : CompUseEffect
    {
        public const string Thought = "OS_PitThought_FossilTurned";
        public const float StudyXp = 1200f;
        static readonly string[] Looks = {
            "counted the ribs on the coiled shell: twenty-nine, and a thirtieth only just begun",
            "found a second shell inside the first, much smaller, as if it had swallowed its own child",
            "noticed that it coils the other way from every snail in the colony",
            "found a thumbprint pressed into the stone beside the shell, far too old to be anyone's",
            "held it up to the light, and for a moment the stone looked wet",
            "found a tiny tooth caught in the coil, from something that had a bite of it and gave up"
        };

        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            if (p.MapHeld == null || !p.MapHeld.IsPlayerHome) return "Only at home, somewhere quiet.";
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
            if (t != null && p.needs != null && p.needs.mood != null && p.needs.mood.thoughts.memories.GetFirstMemoryOfDef(t) != null)
                return p.LabelShort + " has turned a fossil over lately, and is still thinking about it.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                if (usedBy == null) return;
                if (usedBy.skills != null) usedBy.skills.Learn(SkillDefOf.Intellectual, StudyXp, true);
                PitThoughts.Give(usedBy, Thought);
                if (usedBy.MapHeld != null) MoteMaker.ThrowText(usedBy.DrawPos, usedBy.MapHeld, "*hm*", new Color(0.86f, 0.8f, 0.66f), 2.5f);
                Messages.Message(usedBy.LabelShort + " sat a while turning a fossil over in the light, and " + Looks.RandomElement() + ".",
                    new LookTargets(usedBy), MessageTypeDefOf.NeutralEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] turning a fossil over: " + e, 81237880); }
        }
    }
}
