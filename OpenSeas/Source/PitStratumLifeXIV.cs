// THE STRATUM'S NEW LIFE, XIV (sea-life variety round, 13 Dec). Four more places of the ninth layer that still had only
// six creatures get a seventh, each with a use of its own to a diver (see PitStratumLife.cs, II to XIII, for the first
// fifty-two). Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE LENS SNAIL (the open eye, at night): a snail whose shell is a clear lens of living glass, the coil of its body
//    ringed brown and gold under it like an iris. A diver within five cells looks through it across the eye and sees
//    the far side sharp as near, and learns something about looking (Shooting +LensXp), "*sharp*". Once a quarter of a
//    day to each diver. The first time, a message.
//  - THE WEATHERCOCK (the drowned weather station, by day): a gilt fish shaped like the cockerel on a vane, red comb and
//    sickle tail, that turns on the roof to face the current and crows when it changes. A diver within five cells who
//    is tired wakes up properly (rest +CockRest), "*cock-a-doodle*". Once half a day to each diver. The first time, a
//    message.
//  - THE MODELLER OCTOPUS (the drowned waxworks, at night): a small octopus the cream of fresh wax that works in the
//    workshop at the back in the dark, pressing faces out of the soft wax with a loop tool. A diver within five cells who
//    watches learns how a likeness is got (Artistic +ModelXp), "*a likeness*". Once a quarter of a day to each diver.
//    The first time, a message.
//  - THE PINCUSHION URCHIN (the drowned tailor's shop, by day): an urchin like a red velvet pincushion, bristling with
//    dressmaker's pins. It climbs onto a diver and pins and tacks the worst-torn thing they are wearing, and it holds
//    (Mend of its hit points back, at least MendLeast), "*stitched*". Once a day to each diver, only if something they
//    wear is torn. The first time, a message.
//
// ErrorOnce 81241211 (81241212 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXIV
    {
        public const string Lens = "Fish_Pit_LensSnail", Cock = "Fish_Pit_Weathercock", Modeller = "Fish_Pit_ModellerOctopus", Pins = "Fish_Pit_PincushionUrchin";
        public const float Reach = 5f, LensXp = 200f, CockRest = 0.15f, ModelXp = 200f, Mend = 0.15f;
        public const int MendLeast = 5;
        public const int PerQuarter = 15000, PerHalf = 30000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool lensTold, cockTold, modelTold, pinsTold;
        static Map last;

        static readonly Color Sharp = new Color(0.85f, 0.7f, 0.4f), Crow = new Color(1f, 0.85f, 0.35f), Likeness = new Color(0.95f, 0.85f, 0.7f), Stitch = new Color(0.95f, 0.45f, 0.5f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); lensTold = cockTold = modelTold = pinsTold = false; last = map; }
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
                    if (d == Lens) Looked(f, divers, now);
                    else if (d == Cock) Crowed(f, divers, now);
                    else if (d == Modeller) Modelled(f, divers, now);
                    else Mended(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XIV (" + d + "): " + e, 81241211); }
            }
        }

        static bool Mine(string d) { return d == Lens || d == Cock || d == Modeller || d == Pins; }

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

        // ---- the lens snail: looking through it, the far side sharp as near
        static void Looked(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(SkillDefOf.Shooting);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(LensXp, true);
                Served(p, 1, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*sharp*", Sharp, 3f);
                Told(ref lensTold, "A snail was crossing the wet gold rings of the eye in the dark, and its shell was not a shell but a lens, clear as water and domed, with the coil of its body ringed brown and gold underneath it like another iris. " + p.LabelShort + " knelt and looked through it across the eye, and the far side came up sharp as if it were at arm's length: every lash, every ring. They have been looking at things differently since.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the weathercock: crows at the change, and the tired wake up
        static void Crowed(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 2, now, PerHalf)) continue;
                if (p.needs == null || p.needs.rest == null || p.needs.rest.CurLevel > 0.85f) continue;
                p.needs.rest.CurLevel = Mathf.Min(1f, p.needs.rest.CurLevel + CockRest);
                Served(p, 2, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*cock-a-doodle*", Crow, 3f);
                Told(ref cockTold, "On the roof of the drowned weather station, where the vane should be, a gilt fish shaped like a cockerel was turning slowly on the spindle to face the current, red comb up, great sickle tail streaming. The current changed, and it swung round, and threw back its head and crowed, loud as any farmyard, right in " + p.LabelShort + "'s ear. They have not been so awake since they were a child.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the modeller octopus: how a likeness is got, watched
        static void Modelled(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 3, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(SkillDefOf.Artistic);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(ModelXp, true);
                Served(p, 3, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*a likeness*", Likeness, 3f);
                Told(ref modelTold, "In the workshop at the back of the drowned waxworks a small octopus the colour of fresh wax was working in the dark: it had a lump of wax in two arms and a modeller's loop tool in another, and it was pressing a face out of the wax, a nose, the closed eyes, the line of a mouth. When it saw " + p.LabelShort + " it looked up at them a long while, and went back to the face, and the face was " + p.LabelShort + "'s.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the pincushion urchin: the worst-torn thing pinned and tacked
        static void Mended(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerDay) || p.apparel == null) continue;
                Apparel worst = null; float least = 1f;
                List<Apparel> worn = p.apparel.WornApparel;
                for (int j = 0; j < worn.Count; j++)
                {
                    Apparel a = worn[j];
                    if (a == null || !a.def.useHitPoints || a.MaxHitPoints <= 0 || a.HitPoints >= a.MaxHitPoints) continue;
                    float frac = (float)a.HitPoints / a.MaxHitPoints;
                    if (frac < least) { least = frac; worst = a; }
                }
                if (worst == null) continue;
                worst.HitPoints = Mathf.Min(worst.MaxHitPoints, worst.HitPoints + Mathf.Max(MendLeast, Mathf.RoundToInt(worst.MaxHitPoints * Mend)));
                Served(p, 4, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*stitched*", Stitch, 3f);
                Told(ref pinsTold, "An urchin like a red velvet pincushion, stuck all over with dressmaker's pins with coloured glass heads, came over the chalky boards of the drowned tailor's shop and climbed up " + p.LabelShort + "'s leg to where their " + worst.def.label + " was torn, and pinned it, and tacked it, quick and neat as any tailor, and climbed down again. The tacking held.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
