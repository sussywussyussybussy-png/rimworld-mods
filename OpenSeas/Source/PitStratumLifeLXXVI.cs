// THE STRATUM'S NEW LIFE, LXXVI (sea-life variety round, 14 Dec). After LXXV, 44 of the strata and the town under them
// still had four creatures by night. The next four in the list, the lost property office, the drowned bathhouse, the
// drowned theatre and the drowned clockworks, each get a fifth, with a use of its own to a diver, the same way as LI to
// LXXV. They are in the night lists (PitBiomes.cs), so each is only about at night. Every 250 ticks on a cesspit layer,
// from PitHunt. Kept while the layer is (not saved). 40 strata are left with four.
//
//  - THE FINDER (the lost property office, by night): a goatfish, red and gold, that runs its two long barbels through
//    the drifts of lost things on the floor the way goatfish run them through the sand, and turns up what was lost: a
//    few coins of silver left at a diver's feet (FoundMin-FoundMax), "*found it*". Once a quarter-day to each diver.
//    The first time, a message.
//  - THE HOT-WATER COWFISH (the drowned bathhouse, by night): a longhorn cowfish, boxy and yellow with two little horns,
//    as warm as a stone bottle out of the copper, that presses itself against a cold diver (comfort under ColdBelow, or
//    chilled): comfort +Warm, and hypothermia eased (-Thaw), "*a hot-water bottle*". Once a quarter-day to each diver.
//    The first time, a message.
//  - THE PROMPT WRASSE (the drowned theatre, by night): a little blue wrasse that lives in the prompt box at the front
//    of the stage and whispers the lines to whoever stands there, the way cleaner wrasses work at their station: a
//    diver learns how to say a thing (social +LineXp), "*line!*". Once a day to each diver. The first time, a message.
//  - THE PENDULUM JELLY (the drowned clockworks, by night): a long brass-coloured jelly that hangs from one thread and
//    swings, slow and even, from one side to the other like the clock's pendulum; a bored diver (joy under BoredBelow)
//    stops and watches it and loses the time (joy +Swing), "*tick... tock...*". Once a day to each diver. The first
//    time, a message.
//
// ErrorOnce 81241759 (81241760 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXXVI
    {
        public const string Goat = "Fish_Pit_FinderGoatfish", Cow = "Fish_Pit_HotWaterCowfish", Wrasse = "Fish_Pit_PromptWrasse", Pendulum = "Fish_Pit_PendulumJelly";
        public const float Reach = 5f, ColdBelow = 0.7f, Warm = 0.2f, Thaw = 0.1f, LineXp = 400f, BoredBelow = 0.55f, Swing = 0.2f;
        public const int FoundMin = 3, FoundMax = 8;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool goatTold, cowTold, wrasseTold, pendulumTold;
        static Map last;

        static readonly Color Found = new Color(1f, 0.85f, 0.45f), Warmth = new Color(1f, 0.7f, 0.5f), Cue = new Color(0.8f, 0.85f, 1f), Brass = new Color(0.95f, 0.8f, 0.45f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); goatTold = cowTold = wrasseTold = pendulumTold = false; last = map; }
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
                    if (d == Goat) Turned(f, divers, now, 1);
                    else if (d == Cow) Warmed(f, divers, now, 2);
                    else if (d == Wrasse) Prompted(f, divers, now, 3);
                    else if (d == Pendulum) Swung(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXXVI (" + d + "): " + e, 81241759); }
            }
        }

        static bool Mine(string d) { return d == Goat || d == Cow || d == Wrasse || d == Pendulum; }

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

        // ---- the finder: found it
        static void Turned(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerQuarter, null);
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Thing t = ThingMaker.MakeThing(ThingDefOf.Silver);
            t.stackCount = Rand.RangeInclusive(FoundMin, FoundMax);
            GenPlace.TryPlaceThing(t, p.Position, p.Map, ThingPlaceMode.Near);
            Acted(f, p, kind, now, "*found it*", Found);
            Told(ref goatTold, "A red and gold goatfish ran its two long barbels through the drift of lost things at " + p.LabelShort + "'s feet, gloves and tickets and buttons, the way goatfish go through sand, and turned up a few silver coins, and left them there, and went on to the next drift. Everything in the lost property office was somebody's.", p);
        }

        // ---- the hot-water cowfish: a hot-water bottle
        static void Warmed(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerQuarter, delegate(Pawn q) { return Chilled(q) != null || (q.needs != null && q.needs.comfort != null && q.needs.comfort.CurLevel < ColdBelow); });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            if (p.needs != null && p.needs.comfort != null) p.needs.comfort.CurLevel = Mathf.Min(1f, p.needs.comfort.CurLevel + Warm);
            Hediff cold = Chilled(p);
            if (cold != null) cold.Severity = Mathf.Max(0.01f, cold.Severity - Thaw);
            Acted(f, p, kind, now, "*a hot-water bottle*", Warmth);
            Told(ref cowTold, "A boxy yellow cowfish with two little horns came bumping along the bathhouse tiles and pressed itself against " + p.LabelShort + ", and it was hot, as hot as a stone bottle filled out of the copper and wrapped in flannel, and it stayed there till " + p.LabelShort + " was warm through. The bathers used to bring them in under their towels.", p);
        }

        static Hediff Chilled(Pawn p)
        {
            return p.health == null ? null : p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
        }

        // ---- the prompt wrasse: line!
        static void Prompted(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.skills != null && q.skills.GetSkill(SkillDefOf.Social) != null && !q.skills.GetSkill(SkillDefOf.Social).TotallyDisabled; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.skills.Learn(SkillDefOf.Social, LineXp, true);
            Acted(f, p, kind, now, "*line!*", Cue);
            Told(ref wrasseTold, "A little blue wrasse put its head out of the prompt box at the front of the stage when " + p.LabelShort + " stood there and whispered, very fast, the next line, and then the one after, and " + p.LabelShort + " found themselves saying them out loud to the empty seats, and they were good lines, and they knew afterwards how to say a thing so it was heard at the back.", p);
        }

        // ---- the pendulum jelly: tick... tock...
        static void Swung(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.needs != null && q.needs.joy != null && q.needs.joy.CurLevel < BoredBelow; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + Swing);
            Acted(f, p, kind, now, "*tick... tock...*", Brass);
            Told(ref pendulumTold, "A long jelly the colour of old brass hung from a single thread between the wheels of the clockworks and swung, slow and even, from one side to the other, exactly as the great pendulum swings, and " + p.LabelShort + " stopped to watch it and lost the time; when they looked away, the hands on every face in the case had moved, and they felt better for it.", p);
        }
    }
}
