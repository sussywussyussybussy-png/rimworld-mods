// THE SHIP GRAVEYARD'S HOLDS (round 1166). "Every boat that ever went down the cesspit seems to have ended here." Each
// 250 ticks from PitHunt, on the ship graveyard:
//  - A diver standing beside wreck timbers (OS_PitFeature_Wreck) may (one chance in twenty a look) find something in
//    them: a rotted purse of silver, iron fittings, a sealed box of parts, a ship's medicine chest, now and then a little
//    gold. A small mote and a message telling what it was. Each timber gives once, at most four a visit to the layer.
//  - Now and then (one look in sixty) the timbers nearest a diver groan as something moves the water ("*groan*").
//  - Round 1183: one find in six, while any are left, is a wreck's logbook instead: a letter with two pages from a boat
//    that went down the cesspit, seven in all, always in the same order (PitLog.wreckLogs, saved).
// Per layer map, not saved. ErrorOnce 81224418. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitGraveyard
    {
        public const string Place = "Graveyard", Timber = "OS_PitFeature_Wreck";
        public const float Chance = 1f / 20f, GroanChance = 1f / 60f, Near = 1.5f;
        public const int MaxPerVisit = 4;
        static readonly HashSet<int> searched = new HashSet<int>();               // timber thing ids
        static readonly Dictionary<int, int> found = new Dictionary<int, int>();   // layer map id -> finds this visit
        static readonly Color Weed = new Color(0.78f, 0.84f, 0.7f);

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            ThingDef timberDef = DefDatabase<ThingDef>.GetNamedSilentFail(Timber);
            if (timberDef == null) return;
            List<Thing> timbers = map.listerThings.ThingsOfDef(timberDef);
            int n;
            found.TryGetValue(map.uniqueID, out n);
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || p.Downed || !p.Awake()) continue;
                for (int j = 0; j < timbers.Count; j++)
                {
                    Thing t = timbers[j];
                    if (!p.Position.InHorDistOf(t.Position, Near)) continue;
                    if (Rand.Chance(GroanChance))
                        MoteMaker.ThrowText(t.DrawPos, map, "*groan*", new Color(0.7f, 0.66f, 0.58f), 2.5f);
                    if (n >= MaxPerVisit || searched.Contains(t.thingIDNumber) || !Rand.Chance(Chance)) break;
                    searched.Add(t.thingIDNumber);
                    found[map.uniqueID] = ++n;
                    Salvage(p, t, map);
                    break;
                }
            }
        }

        // round 1183: the wrecks' logbooks, the last pages of boats that went down the cesspit, found in order (PitLog.wreckLogs)
        public static readonly string[] Logs =
        {
            "THE MARGERY, out of the town on the hill. Day 1. Lowered the boat down the well-shaft on ropes, as agreed. Water clear as glass. Fish everywhere. The men are singing.|Day 2. The ropes do not reach the bottom. We have let them go. The well is bigger inside than out.",
            "THE PATIENCE. We came down after the Margery. We have found her, here, with the others. There are a great many others. Nobody is aboard any of them.|We are going on down. There is a hole in the floor, round, as if it were made.",
            "THE SISTER ANN. Bilge pump broke on the third layer. Water hot as a bath. Tom says he saw a fish on fire. Tom says a great many things.|Something rang a bell under us all night. We have no bell.",
            "THE GOODWIFE. Have reached a place where the books float. Took one aboard. It is in no tongue any of us know, but the pictures are of this boat.|We have put it back.",
            "THE LONG HOPE. We dropped a line to sound the bottom of the hole. Two hundred fathoms and still running. Then something took the weight off the end and pulled, gently, three times, like a bell-pull.|We cut it.",
            "THE WREN. Nobody will read this. I am writing it anyway. We have been down so long that the light from above is a story the cook tells. The fish have stopped being afraid of us.|I think we are the fish now.",
            "No name. Only one line, in a careful hand, at the top of an empty page:|We looked back.",
        };

        // a logbook instead of salvage, one wreck in six, while there are pages not yet found; true if it was
        static bool Logbook(Pawn p, Thing timber, Map map)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.wreckLogs >= Logs.Length || !Rand.Chance(1f / 6f)) return false;
            string[] parts = Logs[log.wreckLogs].Split('|');
            log.wreckLogs++;
            MoteMaker.ThrowText(timber.DrawPos, map, "*a logbook*", Weed, 3f);
            Find.LetterStack.ReceiveLetter("A wreck's logbook",
                p.LabelShort + " has found a logbook in the weed of a wreck in the ship graveyard, swollen shut, and got two pages of it open:\n\n\"" + parts[0] + "\"\n\n\"" + parts[1] + "\"\n\n(" + log.wreckLogs + " of " + Logs.Length + ")",
                LetterDefOf.NeutralEvent, new LookTargets(p));
            return true;
        }

        static void Salvage(Pawn p, Thing timber, Map map)
        {
            if (Logbook(p, timber, map)) return;
            string what, def;
            int count;
            float r = Rand.Value;
            if (r < 0.35f) { def = "Silver"; count = Rand.RangeInclusive(15, 45); what = "a purse rotted to lace with the silver still in it"; }
            else if (r < 0.6f) { def = "Steel"; count = Rand.RangeInclusive(10, 25); what = "iron fittings off a hull, rusted but sound"; }
            else if (r < 0.78f) { def = "ComponentIndustrial"; count = Rand.RangeInclusive(1, 2); what = "a tarred box, still sealed, with machine parts packed in grease"; }
            else if (r < 0.92f) { def = "MedicineIndustrial"; count = Rand.RangeInclusive(1, 2); what = "a ship's medicine chest, the bottles corked and whole"; }
            else { def = "Gold"; count = Rand.RangeInclusive(3, 8); what = "a little gold, rings and a buckle, from someone who never came up"; }
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            if (td == null) return;
            Thing loot = ThingMaker.MakeThing(td);
            loot.stackCount = Mathf.Min(count, td.stackLimit);
            GenPlace.TryPlaceThing(loot, p.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(timber.DrawPos, map, "*found*", Weed, 2.5f);
            Messages.Message(p.LabelShort + " has felt about in the weed of a wreck in the ship graveyard and come out with " + what + ".",
                new LookTargets(loot), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
