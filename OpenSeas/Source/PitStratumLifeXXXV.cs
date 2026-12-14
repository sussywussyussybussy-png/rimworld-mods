// THE STRATUM'S NEW LIFE, XXXV (sea-life variety round, 14 Dec). One creature more by day for the last three places that
// had three by day, and one more by night for the drowned fairground (see PitStratumLife.cs, II to XXXIV, for the first
// hundred and thirty-six), each with a use of its own to a diver. Every 250 ticks on a cesspit layer, from PitHunt. Kept
// while the layer is (not saved).
//
//  - THE BARGE HORSE (the drowned canal lock, by day): a stocky brown seahorse with a pale blaze down its face, a row of
//    brass discs hung on its neck like horse brasses and a frayed tow line trailing from it, that plods the towpath up
//    and down the flight of locks. A diver within five cells walks beside it a while and learns how a big slow animal is
//    led and steadied (Animals +HorseXp), "*clop*". Once a quarter of a day to each diver. The first time, a message.
//  - THE TUMBLER (the drowned pigeon loft, by day): a little slate-blue fish with an iridescent green and violet throat
//    and a ring on one fin, that swims up off the loft roof and turns over and over backwards on the way down, for no
//    reason at all. A diver within five cells watching it laughs out loud (joy +TumbleJoy), "*tumble*". Once a quarter
//    of a day to each diver. The first time, a message.
//  - THE PUPILFISH (the open eye, by day): a round black fish ringed in gold and brown exactly like an iris, that hangs
//    in the water and looks at things, and when it looks at a diver the diver finds they are looking back, down its
//    line, the way one sights down a barrel (Shooting +PupilXp), "*blink*". Once a quarter of a day to each diver. The
//    first time, a message.
//  - THE FORTUNE-TELLER (the drowned fairground, by night): a hooded violet jelly, fringed with gold like a booth's
//    curtain, a little glass ball lit inside its bell, that drifts between the dark stalls. A diver within five cells has
//    their fortune told, one of three: a long sleep (rest +FortuneRest), a happy day (joy +FortuneJoy), or a fight they
//    will win (Melee or Shooting, the better of the two, +FortuneXp), "*cross my palm*". Once a quarter of a day to each
//    diver. The first time, a message.
//
// ErrorOnce 81241338 (81241339 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXXV
    {
        public const string Horse = "Fish_Pit_BargeHorse", Tumbler = "Fish_Pit_Tumbler", Pupil = "Fish_Pit_Pupilfish", Fortune = "Fish_Pit_FortuneJelly";
        public const float Reach = 5f, HorseXp = 150f, TumbleJoy = 0.15f, PupilXp = 150f, FortuneRest = 0.15f, FortuneJoy = 0.2f, FortuneXp = 200f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool horseTold, tumblerTold, pupilTold, fortuneTold;
        static Map last;

        static readonly Color Brass = new Color(1f, 0.85f, 0.45f), Sheen = new Color(0.6f, 1f, 0.75f), Iris = new Color(1f, 0.8f, 0.35f), Crystal = new Color(0.85f, 0.7f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); horseTold = tumblerTold = pupilTold = fortuneTold = false; last = map; }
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
                    if (d == Horse) Taught(f, divers, now, 2, SkillDefOf.Animals, HorseXp, "*clop*", Brass, ref horseTold, "Up the towpath of the drowned flight of locks, plodding, came a stocky brown seahorse with a pale blaze down its face and a row of brass discs swinging on its neck like horse brasses, a frayed tow line trailing behind it for a boat that was not there; and {0} walked beside it the length of a lock, a hand on its neck, and learnt how a big slow animal is led and steadied. A barge horse. At the top gate it turned round and plodded back.");
                    else if (d == Tumbler) Joy(f, divers, now, 3, ref tumblerTold);
                    else if (d == Pupil) Taught(f, divers, now, 4, SkillDefOf.Shooting, PupilXp, "*blink*", Iris, ref pupilTold, "Out in the water over the open eye hung a round black fish ringed gold and brown exactly like an iris, and it looked at {0}; and {0} found they were looking back, straight down the line of its gaze, the way you sight down a barrel, and that they could not miss a thing on that line if they tried. A pupilfish. It blinked, which a fish cannot do, and looked away.");
                    else if (d == Fortune) Tell(f, divers, now, 5);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXXV (" + d + "): " + e, 81241338); }
            }
        }

        static bool Mine(string d) { return d == Horse || d == Tumbler || d == Pupil || d == Fortune; }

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

        static void Told(ref bool told, string text, Pawn p)
        {
            if (told) return;
            told = true;
            Messages.Message(text, new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Acted(FishPawn f, Pawn p, int kind, int now, string mote, Color col)
        {
            Served(p, kind, now);
            rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
            MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
        }

        // ---- the barge horse and the pupilfish: something learnt
        static void Taught(FishPawn f, List<Pawn> divers, int now, int kind, SkillDef skill, float xp, string mote, Color col, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(skill);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(xp, true);
                Acted(f, p, kind, now, mote, col);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the tumbler: a laugh
        static void Joy(FishPawn f, List<Pawn> divers, int now, int kind, ref bool told)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.needs == null || p.needs.joy == null) continue;
                p.needs.joy.CurLevel = Mathf.Min(p.needs.joy.MaxLevel, p.needs.joy.CurLevel + TumbleJoy);
                Acted(f, p, kind, now, "*tumble*", Sheen);
                Told(ref told, "Up off the roof of the drowned pigeon loft went a little slate-blue fish with a throat that shone green and violet and a ring on one fin, up and up; and on the way down it turned over backwards, and over, and over, for no reason at all that anybody has ever found, and " + p.LabelShort + " laughed out loud. A tumbler. It landed on the roof and went straight back up to do it again.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the fortune-teller: one of three fortunes
        static void Tell(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.needs == null) continue;
                int which = Rand.RangeInclusive(0, 2);
                string fortune = null;
                if (which == 0 && p.needs.rest != null) { p.needs.rest.CurLevel = Mathf.Min(p.needs.rest.MaxLevel, p.needs.rest.CurLevel + FortuneRest); fortune = "a long sleep, and a good one"; }
                else if (which == 1 && p.needs.joy != null) { p.needs.joy.CurLevel = Mathf.Min(p.needs.joy.MaxLevel, p.needs.joy.CurLevel + FortuneJoy); fortune = "a happy day, soon"; }
                else if (p.skills != null)
                {
                    SkillRecord m = p.skills.GetSkill(SkillDefOf.Melee), s = p.skills.GetSkill(SkillDefOf.Shooting), best = null;
                    if (m != null && !m.TotallyDisabled) best = m;
                    if (s != null && !s.TotallyDisabled && (best == null || s.Level > best.Level)) best = s;
                    if (best != null) { best.Learn(FortuneXp, true); fortune = "a fight, and that they would win it"; }
                }
                if (fortune == null) continue;
                Acted(f, p, kind, now, "*cross my palm*", Crystal);
                Told(ref fortuneTold, "Between the dark stalls of the drowned fairground, at night, drifted a hooded violet jelly fringed with gold like the curtain of a booth, a little glass ball glowing inside its bell; and it stopped in front of " + p.LabelShort + ", and the ball clouded and cleared, and in it " + p.LabelShort + " saw, quite plainly, " + fortune + ". A fortune-teller. It did not ask to have its palm crossed. It drifted on to the next stall.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
