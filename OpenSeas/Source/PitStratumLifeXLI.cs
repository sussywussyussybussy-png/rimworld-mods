// THE STRATUM'S NEW LIFE, XLI (sea-life variety round, 14 Dec). A fifth creature by day for four more of the places
// most dived, the first layer's reef, kelp and ice and the second's glass forest, each with a use of its own to a diver,
// the same way as XL (PitStratumLifeXL.cs). Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is
// (not saved).
//
//  - THE NURSE GOBY (the blazing reef, by day): a little goby striped electric blue and black that keeps a cleaning
//    station on the coral. A diver within five cells with a wound not yet seen to is cleaned and picked at till it is
//    as good as dressed (one untended wound tended, quality NurseQuality), "*pick pick*". Once a quarter of a day to
//    each diver. The first time, a message.
//  - THE DRESSER CRAB (the kelp cathedral, by day): a spider crab that cuts strips of kelp and sews them onto the hooks
//    of its own shell till it is dressed head to foot in gold. A diver within five cells, seeing how it was stitched,
//    learns a better seam (Crafting +DresserXp), "*snip snip*". Once a quarter of a day to each diver. The first time,
//    a message.
//  - THE CLEARBLOOD FISH (the ice grotto, by day): an icefish with no red in its blood at all, so clear that every
//    vessel and the beating heart show through its white skin. A diver within five cells, watching the blood go round,
//    learns how a body works (Medicine +ClearXp), "*thump*". Once a quarter of a day to each diver. The first time, a
//    message.
//  - THE GLASSWING BUTTERFLY (the glass forest, by day): a butterflyfish whose fins are as clear as a glasswing
//    butterfly's, edged in black and set with two false eyes. A diver within five cells, seeing the light fall through
//    them in patterns on the sand, has an idea for a piece (Artistic +GlasswingXp), "*flutter*". Once a quarter of a
//    day to each diver. The first time, a message.
//
// ErrorOnce 81241405 (81241406 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXLI
    {
        public const string Goby = "Fish_Pit_NurseGoby", Dresser = "Fish_Pit_DresserCrab", Clearblood = "Fish_Pit_ClearbloodFish", Glasswing = "Fish_Pit_GlasswingButterfly";
        public const float Reach = 5f, NurseQuality = 0.4f, DresserXp = 150f, ClearXp = 150f, GlasswingXp = 150f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool gobyTold, dresserTold, clearTold, glassTold;
        static Map last;

        static readonly Color Blue = new Color(0.4f, 0.7f, 1f), Gold = new Color(0.95f, 0.8f, 0.4f), Pale = new Color(0.9f, 0.95f, 1f), Clear = new Color(0.85f, 0.95f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); gobyTold = dresserTold = clearTold = glassTold = false; last = map; }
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
                    if (d == Goby) Nursed(f, divers, now, 2, ref gobyTold);
                    else if (d == Dresser) Taught(f, divers, now, 3, SkillDefOf.Crafting, DresserXp, "*snip snip*", Gold, ref dresserTold, "Up the gold aisle of the kelp cathedral came a spider crab dressed head to foot in strips of kelp, and as {0} watched it cut one more strip with its claws, chew the end soft, and sew it onto the hooks of its own back, they saw at last how a seam ought to be laid. A dresser crab. It went on its way, rustling.");
                    else if (d == Clearblood) Taught(f, divers, now, 4, SkillDefOf.Medicine, ClearXp, "*thump*", Pale, ref clearTold, "Under the blue ice of the grotto hung a fish as white as the ice itself, and through its skin, because there is no red in its blood at all, {0} could see every vessel in it and the heart beating, and the clear blood going round and back; and they understood something about how a body works that no book had shown them. A clearblood fish. It did not mind being looked at.");
                    else if (d == Glasswing) Taught(f, divers, now, 5, SkillDefOf.Artistic, GlasswingXp, "*flutter*", Clear, ref glassTold, "Among the glass spires a butterflyfish was hanging in a shaft of light, its fins as clear as a glasswing butterfly's, edged in black, with a false eye on each; and the light falling through them laid a pattern on the sand under it that moved as the fins moved, and {0} could not stop looking at it, and had an idea. A glasswing butterfly. The pattern stayed in their head all day.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XLI (" + d + "): " + e, 81241405); }
            }
        }

        static bool Mine(string d) { return d == Goby || d == Dresser || d == Clearblood || d == Glasswing; }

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

        // ---- the dresser crab, the clearblood fish and the glasswing butterfly: something learnt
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

        // ---- the nurse goby: a wound cleaned
        static void Nursed(FishPawn f, List<Pawn> divers, int now, int kind, ref bool told)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                Hediff_Injury w = null;
                List<Hediff> hs = p.health.hediffSet.hediffs;
                for (int k = 0; k < hs.Count && w == null; k++)
                {
                    Hediff_Injury inj = hs[k] as Hediff_Injury;
                    if (inj != null && inj.TendableNow()) w = inj;
                }
                if (w == null) continue;
                w.Tended(NurseQuality, NurseQuality, 0);
                Acted(f, p, kind, now, "*pick pick*", Blue);
                Told(ref told, "On a head of coral at the blazing reef a little goby striped electric blue and black keeps a cleaning station, and when " + p.LabelShort + " came by with a wound open it came straight out to it and cleaned it, picking away at the edges, quick and careful, till it was as clean as if it had been dressed. A nurse goby. Then it went back to its coral to wait for the next one.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
