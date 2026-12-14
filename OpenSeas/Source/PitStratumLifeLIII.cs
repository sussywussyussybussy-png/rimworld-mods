// THE STRATUM'S NEW LIFE, LIII (sea-life variety round, 14 Dec). A fifth creature by day for four more places that had
// only eight, the drowned post office, the drowned fairground, the drowned menagerie and the drowned station, each with
// a use of its own to a diver, the same way as LI and LII (PitStratumLifeLI.cs, PitStratumLifeLII.cs). Every 250 ticks
// on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE FRANKED REMORA (the drowned post office, by day): a grey remora with a sucker-disc franked like a postmark
//    and a sodden parcel stuck fast to its back, still tied with string; when a diver comes within five cells it lets
//    go of the parcel at their feet. Inside, packed in wax paper, two bundles of herbal medicine posted to somebody who
//    never came for them ("MedicineHerbal" x RemoraHerbs), "*for you*". Once a quarter of a day to each diver. The
//    first time, a message.
//  - THE STRONGMAN GROUPER (the drowned fairground, by day): a great brown grouper in a red-and-white striped
//    leotard-band, with a moustache of barbels; by the old high striker it slams its tail into the pad and the bell
//    rings, and a diver within five cells who watches learns how a blow should land (Melee +GrouperXp), "*DING!*".
//    Once a quarter of a day to each diver. The first time, a message.
//  - THE ZEBRA SHARK (the drowned menagerie, by day): a long tawny shark spotted like a leopard (it was striped when
//    it was a pup, and the keepers' sign still says zebra), gentle as a dog; when a diver comes within five cells it
//    rests its chin on the bottom and lets itself be stroked (OS_PitThought_StrokedTheShark, +3, half a day),
//    "*purr*". Once a quarter of a day to each diver. The first time, a message.
//  - THE SIGNALMAN JACK (the drowned station, by day): a silver jack with yellow fins and one red eye and one green,
//    that swims the platforms on a timetable and is never late; a diver within five cells, keeping its time, thinks
//    the clearer for it (Intellectual +JackXp), "*on time*". Once a quarter of a day to each diver. The first time, a
//    message.
//
// ErrorOnce 81241537 (81241538 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLIII
    {
        public const string Remora = "Fish_Pit_FrankedRemora", Grouper = "Fish_Pit_StrongmanGrouper", Zebra = "Fish_Pit_ZebraShark", Jack = "Fish_Pit_SignalmanJack";
        public const string StrokedThought = "OS_PitThought_StrokedTheShark";
        public const float Reach = 5f, GrouperXp = 200f, JackXp = 200f;
        public const int RemoraHerbs = 2, PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool remoraTold, grouperTold, zebraTold, jackTold;
        static Map last;

        static readonly Color Wax = new Color(0.95f, 0.85f, 0.6f), Bell = new Color(1f, 0.45f, 0.4f), Tawny = new Color(0.95f, 0.85f, 0.65f), Signal = new Color(0.6f, 1f, 0.6f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); remoraTold = grouperTold = zebraTold = jackTold = false; last = map; }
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
                    if (d == Remora) Gave(f, divers, now, 1, "MedicineHerbal", RemoraHerbs, "*for you*", Wax, ref remoraTold, "Along the sorting racks of the drowned post office a grey remora came nosing up to {0} with a sodden parcel stuck fast to its back, still tied with string, and let go of it at their feet. Its sucker is franked like a postmark. Inside, in wax paper, were two bundles of herbs posted to somebody who never came for them.");
                    else if (d == Grouper) Taught(f, divers, now, 2, SkillDefOf.Melee, GrouperXp, "*DING!*", Bell, ref grouperTold, "By the old high striker in the drowned fairground a great grouper in a red-and-white striped band twirled its barbels at {0}, swung round and slammed its tail down on the pad, and the bell at the top rang clear through the water. {0} has a better idea now of how a blow should land.");
                    else if (d == Zebra) Stroked(f, divers, now);
                    else if (d == Jack) Taught(f, divers, now, 4, SkillDefOf.Intellectual, JackXp, "*on time*", Signal, ref jackTold, "Along the drowned station's platforms a silver jack with one red eye and one green swam past {0} on the dot, turned at the buffers on the dot and came back on the dot, as it does every day; {0} kept its time for an hour and thinks the clearer for it.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LIII (" + d + "): " + e, 81241537); }
            }
        }

        static bool Mine(string d) { return d == Remora || d == Grouper || d == Zebra || d == Jack; }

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

        // ---- the zebra shark: a diver nearby strokes it
        static void Stroked(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(StrokedThought);
            if (t == null) { rest[f.thingIDNumber] = now + Idle; return; }
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 3, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Acted(f, p, 3, now, "*purr*", Tawny);
                Told(ref zebraTold, string.Format("In the drowned menagerie, by a cage whose sign still says ZEBRA, a long tawny shark spotted like a leopard came up to {0}, rested its chin on the bottom and waited, like a dog, to be stroked. {0} stroked it. Its skin goes smooth one way and rough the other.", p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the grouper and the jack: a diver nearby learns a little of something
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
        // ---- the remora: something left at its feet for a diver nearby
        static void Gave(FishPawn f, List<Pawn> divers, int now, int kind, string what, int count, string mote, Color col, ref bool told, string text)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(what);
            for (int i = 0; i < divers.Count && def != null; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                Thing t = ThingMaker.MakeThing(def);
                t.stackCount = count;
                GenPlace.TryPlaceThing(t, f.Position, f.Map, ThingPlaceMode.Near);
                Acted(f, p, kind, now, mote, col);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
