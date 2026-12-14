// THE STRATUM'S NEW LIFE, LV (sea-life variety round, 14 Dec). A fifth creature by day for four more places that had
// only eight, the drowned ballroom, the drowned launderette, the drowned school and the drowned greenhouse, each with a
// use of its own to a diver, the same way as LI to LIV (PitStratumLifeLI.cs ... PitStratumLifeLIV.cs). Every 250 ticks
// on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE DEBUTANTE MANDARIN (the drowned ballroom, by day): a stubby dragonet, blue swirled with orange like a ball gown,
//    with a tall sail of a first dorsal; when a diver comes within five cells it rises off the parquet in front of them
//    and turns, and turns again, and waits, until they take the floor with it, and they come off it easier in company
//    (Social, MandarinXp), "*one, two, three*". Once a quarter of a day to each diver. The first time, a message.
//  - THE SOAP BOXFISH (the drowned launderette, by day): a yellow box of a fish with black spots and a pout, that sweats
//    a soapy froth when it is frightened, as boxfish do; when a diver comes within five cells it noses open the door of
//    a machine to get away from them, and the clean washing that has been going round in it for a hundred years floats
//    out, still good ("Cloth" x BoxfishCloth), "*a clean wash*". Once a quarter of a day to each diver. The first time,
//    a message.
//  - THE SCHOOL TETRA (the drowned school, by day): a slim silver tetra with an ink-blot on its shoulder and a chalk-white
//    line down its side, in a class that files into rows behind the desks; when a diver comes within five cells the class
//    turns to face them, and they find themselves teaching it, at the blackboard, the thing they know least, and learn it
//    better for teaching it (their weakest skill, TetraXp), "*class*". Once a quarter of a day to each diver. The first
//    time, a message.
//  - THE BUMBLEBEE GOBY (the drowned greenhouse, by day): a stout little goby banded yellow and black, that bumbles from
//    flower to flower of the drowned garden and sits on them with its sucker; when a diver comes within five cells it
//    shows them, bloom by bloom, how the flowers set, and they learn something about growing things (Plants, GobyXp),
//    "*bzz*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241555 (81241556 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLV
    {
        public const string Mandarin = "Fish_Pit_DebutanteMandarin", Boxfish = "Fish_Pit_SoapBoxfish", Tetra = "Fish_Pit_SchoolTetra", Goby = "Fish_Pit_BumblebeeGoby";
        public const float Reach = 5f, MandarinXp = 200f, TetraXp = 180f, GobyXp = 220f;
        public const int BoxfishCloth = 5, PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool mandarinTold, boxfishTold, tetraTold, gobyTold;
        static Map last;

        static readonly Color Gown = new Color(1f, 0.6f, 0.25f), Suds = new Color(0.95f, 0.97f, 1f), Chalk = new Color(0.95f, 0.95f, 0.9f), Bee = new Color(1f, 0.85f, 0.2f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); mandarinTold = boxfishTold = tetraTold = gobyTold = false; last = map; }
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
                    if (d == Mandarin) Taught(f, divers, now, 1, SkillDefOf.Social, MandarinXp, "*one, two, three*", Gown, ref mandarinTold, "On the swollen parquet of the drowned ballroom a little dragonet, blue swirled with orange like a ball gown, its tall sail of a fin up, rose in front of {0} and turned, and turned again, and waited, until {0} gave in and took the floor with it. They went round the whole room under the chandeliers, and {0} came off the floor laughing, and easier with people than they went on.");
                    else if (d == Boxfish) Gave(f, divers, now, 2, "Cloth", BoxfishCloth, "*a clean wash*", Suds, ref boxfishTold, "A yellow box of a fish, spotted black, sweating a froth of soap as boxfish do when they are frightened, backed away from {0} into the drowned launderette's machines and nosed one of the round glass doors open to hide; and out of it, slowly, floated the washing that has been going round in there for a hundred years, white and clean and soft, still good.");
                    else if (d == Tetra) Schooled(f, divers, now);
                    else if (d == Goby) Taught(f, divers, now, 4, SkillDefOf.Plants, GobyXp, "*bzz*", Bee, ref gobyTold, "A stout little goby banded yellow and black bumbled from flower to flower of the drowned greenhouse in front of {0}, sitting on each with the sucker under it while the pollen went up round it in a cloud, and {0} followed it down the whole bed and saw, bloom by bloom, how each one sets. They know a good deal more about growing things than they did.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LV (" + d + "): " + e, 81241555); }
            }
        }

        static bool Mine(string d) { return d == Mandarin || d == Boxfish || d == Tetra || d == Goby; }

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

        // ---- the mandarin and the goby: something learnt from it by a diver nearby
        static void Taught(FishPawn f, List<Pawn> divers, int now, int kind, SkillDef sk, float xp, string mote, Color col, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count && sk != null; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || p.skills == null || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                SkillRecord rec = p.skills.GetSkill(sk);
                if (rec == null || rec.TotallyDisabled) continue;
                p.skills.Learn(sk, xp, true);
                Acted(f, p, kind, now, mote, col);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the tetra: a diver nearby teaches the class the thing they know least, and learns it for teaching it
        static void Schooled(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || p.skills == null || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 3, now, PerQuarter)) continue;
                SkillRecord worst = null;
                foreach (SkillRecord rec in p.skills.skills)
                    if (!rec.TotallyDisabled && (worst == null || rec.Level < worst.Level)) worst = rec;
                if (worst == null) continue;
                p.skills.Learn(worst.def, TetraXp, true);
                Acted(f, p, 3, now, "*class*", Chalk);
                Told(ref tetraTold, string.Format("In a classroom of the drowned school a class of little silver tetras, each with an ink-blot on its shoulder, filed into their rows behind the desks and turned, all together, to face {0}, and waited. So {0} took up the chalk at the blackboard and taught them, as well as they could, the thing they know least about, which was {1}; and found by the end of it that they knew it rather better.", p.LabelShort, worst.def.label), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the boxfish: something left at its feet for a diver nearby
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
