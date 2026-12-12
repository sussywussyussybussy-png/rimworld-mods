// LOOSE FOSSILS (round 1164). The fossil bed's slabs (OS_PitFeature_Fossil) are "old stone full of shells and bones from
// the seas before the seas". Each 250 ticks from PitHunt, on the fossil bed: a diver standing beside a slab may (one
// chance in fifteen a look) prise a loose fossil out of it (OS_PitFossil, an ammonite in a flake of stone), "*chip*",
// with a message. Each slab gives one; at most three a visit to the layer. Per layer map, not saved.
// ErrorOnce 81224416. Not tested in the game. C# 5.
// TURNED OVER AT HOME (round 1621). At home a colonist can sit with a fossil and turn it over in the light (a use, the
// fossil is kept): they notice one thing about it (Looks), learn a little (Intellectual, StudyXp) and feel their own
// troubles grow very small for a while (OS_PitThought_FossilTurned, +3, two days; not again while they have it).
// ErrorOnce 81237880.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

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
