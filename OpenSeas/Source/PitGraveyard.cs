// THE SHIP GRAVEYARD'S HOLDS (round 1166). "Every boat that ever went down the cesspit seems to have ended here." Each
// 250 ticks from PitHunt, on the ship graveyard:
//  - A diver standing beside wreck timbers (OS_PitFeature_Wreck) may (one chance in twenty a look) find something in
//    them: a rotted purse of silver, iron fittings, a sealed box of parts, a ship's medicine chest, now and then a little
//    gold. A small mote and a message telling what it was. Each timber gives once, at most four a visit to the layer.
//  - Now and then (one look in sixty) the timbers nearest a diver groan as something moves the water ("*groan*").
//  - Round 1183: one find in six, while any are left, is a wreck's logbook instead: a letter with two pages from a boat
//    that went down the cesspit, seven in all, always in the same order (PitLog.wreckLogs, saved).
//  - THE WRECKS' TENANTS (round 1522). The wrecks are lived in. A diver who feels into a timber with a wreck conger
//    within CongerReach of it has found the conger's hold instead: it takes their arm, as its description always said it
//    took divers who look inside, and holds them (stunned CongerHold ticks) before it lets go; nothing found, the timber
//    spent, and "a hand in the hold" (OS_PitThought_HandInTheHold, -3). A timber with a goliath grouper within
//    GrouperReach is that grouper's wreck, one to a wreck: it booms at the visitor out of the hold ("*BOOM*"), and
//    because nobody has ever dared to feel about in a grouper's wreck the find is twice as big.
//    Round 1522 also moved what has been searched and how many finds a visit into PitMapMemory (graveSearched,
//    graveFound), saved with the layer: they were static, never cleared, so a load reset the cap of four and a second
//    game in one sitting could find a layer it thought it had already emptied. ErrorOnce 81237390.
// ErrorOnce 81224418 (from PitHunt). Not tested in the game. C# 5.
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
        public const string CongerDef = "Fish_Pit_WreckConger", GrouperDef = "Fish_Pit_GoliathGrouper";
        public const float CongerReach = 6f, GrouperReach = 3f;
        public const int CongerHold = 150;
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
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            int n = mem.graveFound;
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
                    if (n >= MaxPerVisit || mem.graveSearched.Contains(t.thingIDNumber) || !Rand.Chance(Chance)) break;
                    mem.graveSearched.Add(t.thingIDNumber);
                    mem.graveFound = ++n;
                    if (Tenant(p, t, map)) break;
                    Salvage(p, t, map, false);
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

        // round 1522: the wrecks' tenants. A wreck conger close by means the hold is its own (it takes the diver's arm and
        // holds them, and nothing is found); a goliath grouper close by means it is that grouper's wreck, and it booms,
        // and the find is twice as big. True if the conger had it (no salvage).
        static Pawn Closest(Map map, string def, IntVec3 at, float r)
        {
            Pawn best = null;
            float bd = r * r;
            foreach (Pawn f in PitLido.Alive(map, def))
            {
                float d = f.Position.DistanceToSquared(at);
                if (d <= bd) { bd = d; best = f; }
            }
            return best;
        }

        static bool Tenant(Pawn p, Thing timber, Map map)
        {
            try
            {
                Pawn eel = Closest(map, CongerDef, timber.Position, CongerReach);
                if (eel != null)
                {
                    if (p.stances != null) p.stances.stunner.StunFor(CongerHold, eel, false, false);
                    PitThoughts.Give(p, "OS_PitThought_HandInTheHold");
                    MoteMaker.ThrowText(timber.DrawPos, map, "*it has hold*", new Color(0.62f, 0.66f, 0.7f), 3.5f);
                    Messages.Message(p.LabelShort + " felt into the hold of a wreck in the ship graveyard, up to the shoulder in the weed, and something in there that was not weed took hold of their arm, and held it, quite still, for a long moment, before it let go. A wreck conger. It lives in that one. There was nothing else in the hold.",
                        new LookTargets(p), MessageTypeDefOf.NegativeEvent, false);
                    return true;
                }
                Pawn grouper = Closest(map, GrouperDef, timber.Position, GrouperReach);
                if (grouper != null)
                {
                    MoteMaker.ThrowText(grouper.DrawPos, map, "*BOOM*", new Color(0.72f, 0.6f, 0.42f), 4f);
                    Messages.Message("A goliath grouper boomed out of the hold of its wreck at " + p.LabelShort + ", a sound like a door slammed under the floor, one to a wreck and this one its own. Nobody has ever dared to feel about in a grouper's wreck, so " + p.LabelShort + " did.",
                        new LookTargets(grouper), MessageTypeDefOf.NeutralEvent, false);
                    Salvage(p, timber, map, true);
                    return true;
                }
            }
            catch (System.Exception e) { try { Log.ErrorOnce("[Open Seas] PitGraveyard.Tenant: " + e, 81237390); } catch { } }
            return false;
        }

        static void Salvage(Pawn p, Thing timber, Map map, bool grouper)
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
            if (grouper) count *= 2;
            loot.stackCount = Mathf.Min(count, td.stackLimit);
            GenPlace.TryPlaceThing(loot, p.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(timber.DrawPos, map, "*found*", Weed, 2.5f);
            Messages.Message(p.LabelShort + " has felt about in the weed of a wreck in the ship graveyard and come out with " + what + (grouper ? ", and twice as much of it as anyone finds in a wreck nobody guards" : "") + ".",
                new LookTargets(loot), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
