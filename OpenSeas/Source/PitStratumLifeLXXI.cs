// THE STRATUM'S NEW LIFE, LXXI (sea-life variety round, 14 Dec). After LXX, 12 natural places still had only four
// creatures by night. The sixth layer's four natural places, the bone choir, the ship graveyard, the kraken's garden and
// the pearl beds, each get a fifth, with a use of its own to a diver, the same way as LI to LXX. They are in the night
// lists (PitBiomes.cs), so each is only about at night. Every 250 ticks on a cesspit layer, from PitHunt. Kept while the
// layer is (not saved). 8 natural places are left with four.
//
//  - THE HUM GRUNT (the bone choir, by night): a little silver-blue grunt with yellow stripes and a red mouth, that grinds
//    its throat teeth together to grunt, low, in time with the choir's hum; it settles by a tired diver (rest under
//    TiredBelow) and grunts them a lullaby until their eyes close where they stand (rest +Lull), "*a lullaby*". Once a
//    quarter of a day to each diver. The first time, a message.
//  - THE CARPENTER WRASSE (the ship graveyard, by night): a small red and violet wrasse with a long sail of a fin that
//    picks over the joints of the wrecks, tapping every peg and dovetail with its lips; a diver who follows it round a
//    hull learns how the boat was put together (Construction +Joinery xp), "*a dovetail*". Once a day to each diver. The
//    first time, a message.
//  - THE PIGLET SQUID (the kraken's garden, by night): a round see-through squid the size of a fist, with a tuft of short
//    arms on its head like a hairdo and two light organs under its eyes that make it look as if it is grinning; it bobs
//    up in front of a diver and grins at them until they grin back (thought OS_PitThought_PigletSquid), "*a grin*". Once
//    a day to each diver. The first time, a message.
//  - THE NOBLE PEN SHELL (the pearl beds, by night): a fan-shaped clam as tall as a child, standing point-down in the
//    sand, whose byssus threads are long and golden and fine as hair; at night it lets a skein of them go to a diver, the
//    sea silk the old weavers made gloves of (Cloth SilkMin-SilkMax), "*sea silk*". Once a day to each diver. The first
//    time, a message.
//
// ErrorOnce 81241716 (81241717 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXXI
    {
        public const string Grunt = "Fish_Pit_HumGrunt", Wrasse = "Fish_Pit_CarpenterWrasse", Piglet = "Fish_Pit_PigletSquid", Pen = "Fish_Pit_NoblePen";
        public const string GrinThought = "OS_PitThought_PigletSquid";
        public const float Reach = 5f, TiredBelow = 0.4f, Lull = 0.15f, Joinery = 250f;
        public const int SilkMin = 8, SilkMax = 15;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool gruntTold, wrasseTold, pigletTold, penTold;
        static Map last;

        static readonly Color Blue = new Color(0.6f, 0.75f, 1f), Violet = new Color(0.85f, 0.55f, 1f), Glass = new Color(0.8f, 0.95f, 1f), Gold = new Color(1f, 0.85f, 0.4f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); gruntTold = wrasseTold = pigletTold = penTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                if (!Mine(f.Fish.defName)) continue;
                if (mine == null) mine = new List<FishPawn>();
                mine.Add(f);
            }
            if (mine == null) return;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < mine.Count; i++)
            {
                FishPawn f = mine[i];
                if (!f.Spawned || f.Dead || f.Downed || (f.stances != null && f.stances.stunner != null && f.stances.stunner.Stunned)) continue;
                string d = f.Fish.defName;
                try
                {
                    int at;
                    if (rest.TryGetValue(f.thingIDNumber, out at) && now < at) continue;
                    if (d == Grunt) Lullaby(f, divers, now, 1);
                    else if (d == Wrasse) Dovetail(f, divers, now, 2);
                    else if (d == Piglet) Grin(f, divers, now, 3);
                    else if (d == Pen) Silk(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXXI (" + d + "): " + e, 81241716); }
            }
        }

        static bool Mine(string d) { return d == Grunt || d == Wrasse || d == Piglet || d == Pen; }

        static bool Diver(Pawn p)
        {
            return p != null && !p.Dead && !p.Downed && p.Spawned && p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike && p.health != null;
        }

        static bool Recently(Pawn p, int kind, int now, int within)
        {
            int at;
            return helped.TryGetValue(p.thingIDNumber * 8 + kind, out at) && now - at < within;
        }
        static void Served(Pawn p, int kind, int now) { helped[p.thingIDNumber * 8 + kind] = now; }

        static void Told(ref bool told, string text, Thing at)
        {
            if (told) return;
            told = true;
            Messages.Message(text, new LookTargets(at), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Acted(FishPawn f, Pawn p, int kind, int now, string mote, Color col)
        {
            Served(p, kind, now);
            rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
            MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
        }

        static Pawn Near(FishPawn f, List<Pawn> divers, int kind, int now, int within, Predicate<Pawn> wants)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (Diver(p) && p.Position.InHorDistOf(f.Position, Reach) && !Recently(p, kind, now, within) && (wants == null || wants(p))) return p;
            }
            return null;
        }

                // ---- the hum grunt: a lullaby
        static void Lullaby(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerQuarter, delegate(Pawn q) { return q.needs != null && q.needs.rest != null && q.needs.rest.CurLevel < TiredBelow; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.rest.CurLevel = Mathf.Min(1f, p.needs.rest.CurLevel + Lull);
            Acted(f, p, kind, now, "*a lullaby*", Blue);
            Told(ref gruntTold, "A little silver-blue fish with yellow stripes settled in the bone sand by " + p.LabelShort + " and opened its red mouth and grunted, low, grinding its throat teeth, in time with the hum that never stops down here: once, and again, and again, slower each time, until " + p.LabelShort + "'s eyes closed where they stood. They woke a little later, rested.", p);
        }

        // ---- the carpenter wrasse: a dovetail
        static void Dovetail(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.skills != null && q.skills.GetSkill(SkillDefOf.Construction) != null && !q.skills.GetSkill(SkillDefOf.Construction).TotallyDisabled; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.skills.Learn(SkillDefOf.Construction, Joinery, true);
            Acted(f, p, kind, now, "*a dovetail*", Violet);
            Told(ref wrasseTold, "A small red and violet wrasse with a long sail of a fin went over a wreck's hull in front of " + p.LabelShort + ", tapping every peg and scarf and dovetail with its lips as if counting them. " + p.LabelShort + " followed it round the whole boat, and came away knowing how she had been put together, and why she had held as long as she had.", p);
        }

        // ---- the piglet squid: a grin
        static void Grin(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(GrinThought);
            if (t == null) { rest[f.thingIDNumber] = now + PerDay; return; }
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.needs != null && q.needs.mood != null; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.mood.thoughts.memories.TryGainMemory(t);
            Acted(f, p, kind, now, "*a grin*", Glass);
            Told(ref pigletTold, "A round see-through squid the size of a fist bobbed up out of the kraken's garden in front of " + p.LabelShort + "'s faceplate, a tuft of little arms sticking up off its head like a bad haircut and two lights under its eyes that made it look as if it was grinning. It hung there grinning at them until they grinned back, and then it bobbed away.", p);
        }

        // ---- the noble pen shell: sea silk
        static void Silk(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, null);
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Thing t = ThingMaker.MakeThing(ThingDefOf.Cloth);
            t.stackCount = Rand.RangeInclusive(SilkMin, SilkMax);
            GenPlace.TryPlaceThing(t, p.Position, p.Map, ThingPlaceMode.Near);
            Acted(f, p, kind, now, "*sea silk*", Gold);
            Told(ref penTold, "A clam as tall as a child stood point-down in the sand of the pearl beds like a great brown fan, and from the sand at its foot it let go, to " + p.LabelShort + ", a skein of long golden threads as fine as hair: sea silk, that the old weavers made gloves of so light they folded into a walnut shell.", p);
        }
    }
}
