// THE STRATUM'S NEW LIFE, XXXI (sea-life variety round, 14 Dec). One creature more by day for four places that had
// three by day (see PitStratumLife.cs, II to XXX, for the first hundred and twenty), each with a use of its own to a
// diver. Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE CROAKER (the drowned telephone exchange, by day): a deep-bellied silver-bronze drum fish that sits in the
//    switchboards and croaks into the old receivers, so that the lines carry its voice. A diver within five cells
//    listens in and learns how a conversation is carried (Social +CroakXp), "*a croak down the line*". Once a quarter
//    of a day to each diver. The first time, a message.
//  - THE CONE SNAIL (the drowned chemist's, by day): a cone of a shell patterned like cloth, that hunts with a
//    harpoon full of a venom that is also a medicine. A diver within five cells watches it measure out a dose (Medicine
//    +ConeXp), "*just a drop*". Once a quarter of a day to each diver. The first time, a message.
//  - THE SEA HARE (the drowned printworks, by day): a soft sea slug with ears like a hare's, that lets out clouds of
//    purple ink over the type beds. A diver within five cells sees a page printed in it (Artistic +HareXp), "*purple
//    ink*". Once a quarter of a day to each diver. The first time, a message.
//  - THE FIREFISH (the drowned fire station, by day): a slim little dart goby going from lemon to flame, with one long
//    spine stood up on its back, that drops down the pole hole at a signal no one else hears. A diver within five cells
//    sees it go (OS_PitThought_ThePole, +3, a day), "*down the pole*". Once a day to each diver. The first time, a
//    message.
//
// ErrorOnce 81241296 (81241297 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXXI
    {
        public const string Croak = "Fish_Pit_Croaker", Cone = "Fish_Pit_ConeSnail", Hare = "Fish_Pit_SeaHare", Fire = "Fish_Pit_Firefish";
        public const string PoleThought = "OS_PitThought_ThePole";
        public const float Reach = 5f, CroakXp = 150f, ConeXp = 150f, HareXp = 150f;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool croakTold, coneTold, hareTold, fireTold;
        static Map last;

        static readonly Color Bronze = new Color(0.9f, 0.85f, 0.7f), Drop_ = new Color(0.9f, 0.7f, 0.7f), Purple = new Color(0.75f, 0.5f, 0.95f), Flame = new Color(1f, 0.6f, 0.3f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); croakTold = coneTold = hareTold = fireTold = false; last = map; }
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
                    if (d == Croak) Taught(f, divers, now, 1, SkillDefOf.Social, CroakXp, "*a croak down the line*", Bronze, ref croakTold, "In the drowned telephone exchange a fat silver fish was sitting in the switchboard among the plugs and croaking, a deep slow drumming croak, and every receiver on every desk down the long room carried it, so that the whole exchange was talking in its voice; and {0}, lifting one to their ear, could hear how the croaks went back and forth, one line answering another. A croaker. {0} has a better idea now of how a conversation is carried.");
                    else if (d == Cone) Taught(f, divers, now, 2, SkillDefOf.Medicine, ConeXp, "*just a drop*", Drop_, ref coneTold, "On the dispensing counter of the drowned chemist's a cone-shaped shell patterned like cloth, brown tents on white, put out a fine pink harpoon and touched it, very lightly, to a little fish, and the fish went still, not dead, only still; and {0} understood, watching, that the same thing in a smaller dose is what the bottles on the shelves are for. A cone snail. {0} has been thinking about doses since.");
                    else if (d == Hare) Taught(f, divers, now, 3, SkillDefOf.Artistic, HareXp, "*purple ink*", Purple, ref hareTold, "A soft brown slug with two rolled ears on its head like a hare's crept over the type locked in a forme in the drowned printworks and let out a cloud of purple ink over it, and the ink settled into the letters; and when {0} laid a sheet on it and pressed, the page came up printed, a poster for a concert long ago, in a purple no printer ever had. A sea hare. {0} keeps the page.");
                    else Pole(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXXI (" + d + "): " + e, 81241296); }
            }
        }

        static bool Mine(string d) { return d == Croak || d == Cone || d == Hare || d == Fire; }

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

        // ---- the croaker, the cone snail, the sea hare: something learnt
        static void Taught(FishPawn f, List<Pawn> divers, int now, int kind, SkillDef skill, float xp, string mote, Color col, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(skill);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(xp, true);
                Served(p, kind, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the firefish: down the pole
        static void Pole(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(PoleThought);
            if (t == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerDay)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Served(p, 4, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*down the pole*", Flame, 3f);
                Told(ref fireTold, "In the drowned fire station a slim little fish, lemon at the head and flame at the tail, with one long spine stood up on its back, was hanging at the top of the brass pole when " + p.LabelShort + " came in; and at some signal nobody else heard it dropped straight down the pole hole, spine first, quick as a fireman, and was gone. A firefish. " + p.LabelShort + " laughed out loud.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
