// THE PLANTS THAT BITE BACK (round 1123). Every 250 ticks on a cesspit layer, from PitHunt:
//  - SMOKE FERN (the brine vents, the lava gardens, the sulphur springs): its fronds sit in the vents' heat, and a
//    diver who stands in a grown patch is scalded a little, now and then (not more than once in half an hour each),
//    unless their gear cools them. A reason to path around it.
//  - SNOW ANEMONE (the blazing reef, the ice grotto, the twilight shelf): a diver harvesting one with bare hands, no
//    gloves and no pit suit, is stung: a numb hand (OS_PitNumbHand) for an hour or so, clumsier at everything.
//  - THUMB ON THE STALK (round 1605). Every sting is kept (PitLog.anemoneStings), and the third teaches a diver the
//    trick of it: a thumb on the stalk, and the anemone closes on nothing. A diver who knows it is never stung again,
//    and one stung within sight of a diver who knows it is shown at once (PitLog.anemoneWise). Glad of it (+3).
// ErrorOnce 81224381, 81237800.  Not tested in the game. C# 5.
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitThorns
    {
        public const string SmokeFern = "OS_PitPlant_SmokeFern", SnowAnemone = "OS_PitPlant_SnowAnemone";
        public const int Again = 1250;
        static readonly Dictionary<int, int> scalded = new Dictionary<int, int>();
        static readonly HashSet<long> stung = new HashSet<long>();

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || !p.Spawned || p.RaceProps == null || !p.RaceProps.Humanlike) continue;
                Fern(p, map, now);
                Anemone(p, map);
            }
        }

        static void Fern(Pawn p, Map map, int now)
        {
            Plant plant = p.Position.GetPlant(map);
            if (plant == null || plant.def.defName != SmokeFern || plant.Growth < 0.3f) return;
            int at;
            if (scalded.TryGetValue(p.thingIDNumber, out at) && now - at < Again) return;
            if (!Rand.Chance(0.5f)) return;
            foreach (PitGear g in CesspitBody.Gear(p)) if (g.cool > 0f) return;
            scalded[p.thingIDNumber] = now;
            p.TakeDamage(new DamageInfo(DamageDefOf.Burn, 2f, 0f, -1f, plant));
            MoteMaker.ThrowText(p.DrawPos, map, "smoke fern!", new Color(1f, 0.55f, 0.35f), 2f);
        }

        static void Anemone(Pawn p, Map map)
        {
            Job j = p.CurJob;
            if (j == null || (j.def != JobDefOf.Harvest && j.def != JobDefOf.HarvestDesignated)) return;
            Plant plant = j.targetA.Thing as Plant;
            if (plant == null || plant.def.defName != SnowAnemone || !p.Position.AdjacentTo8WayOrInside(plant.Position)) return;
            long key = ((long)plant.thingIDNumber << 32) | (uint)p.thingIDNumber;
            if (stung.Contains(key)) return;
            if (stung.Count > 4000) stung.Clear();
            stung.Add(key);
            if (Gloved(p) || Wise(p)) return;
            HediffDef def = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitNumbHand");
            if (def == null || p.health.hediffSet.HasHediff(def)) return;
            p.health.AddHediff(def);
            MoteMaker.ThrowText(p.DrawPos, map, "stung!", new Color(0.7f, 0.85f, 1f), 2f);
            try { Learn(p, map); }
            catch (System.Exception e) { Log.ErrorOnce("[Open Seas] the snow anemone's trick: " + e, 81237800); }
        }

        // ------------------------------------------------------------------ thumb on the stalk (round 1605)
        public const int StingsToLearn = 3;
        public const float ShowRange = 6f;

        static bool Wise(Pawn p)
        {
            PitLog log = PitLog.Get;
            return log != null && log.anemoneWise.Contains(p.thingIDNumber);
        }

        static void Learn(Pawn p, Map map)
        {
            PitLog log = PitLog.Get;
            if (log == null) return;
            log.anemoneStings.Add(p.thingIDNumber);
            // somebody close by who knows the trick shows them, there and then
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn t = ours[i];
                if (t == p || t.Downed || t.InMentalState || !t.Awake() || !log.anemoneWise.Contains(t.thingIDNumber)) continue;
                if (!t.Position.InHorDistOf(p.Position, ShowRange) || !GenSight.LineOfSight(t.Position, p.Position, map)) continue;
                Wisen(log, p);
                Messages.Message(t.LabelShort + " comes over to " + p.LabelShort + ", who is shaking a stung hand, and shows them the trick of the snow anemone: a thumb on the stalk first, and it closes on nothing.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            int n = 0;
            for (int i = 0; i < log.anemoneStings.Count; i++) if (log.anemoneStings[i] == p.thingIDNumber) n++;
            if (n < StingsToLearn) return;
            Wisen(log, p);
            Messages.Message(p.LabelShort + " has been stung by snow anemones " + (n == StingsToLearn ? "three" : n.ToString()) + " times now, and has learned the trick of it: a thumb on the stalk first, and the anemone closes on nothing.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Wisen(PitLog log, Pawn p)
        {
            if (!log.anemoneWise.Contains(p.thingIDNumber)) log.anemoneWise.Add(p.thingIDNumber);
            log.anemoneStings.RemoveAll(x => x == p.thingIDNumber);
            PitThoughts.Give(p, "OS_PitThought_AnemoneTrick");
        }

        // gloves, or a pit suit (any pit gear that stands pressure)
        static bool Gloved(Pawn p)
        {
            foreach (PitGear g in CesspitBody.Gear(p)) if (g.pressure > 0f) return true;
            if (p.apparel == null) return false;
            List<Apparel> worn = p.apparel.WornApparel;
            for (int i = 0; i < worn.Count; i++)
            {
                ApparelProperties ap = worn[i].def.apparel;
                if (ap != null && ap.bodyPartGroups != null && ap.bodyPartGroups.Any(delegate(BodyPartGroupDef b) { return b != null && b.defName == "Hands"; })) return true;
            }
            return false;
        }
    }
}
