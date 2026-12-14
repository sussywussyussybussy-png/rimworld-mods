// THE STRATUM'S NEW LIFE, LXXII (sea-life variety round, 14 Dec). After LXXI, 8 natural places still had only four
// creatures by night. The seventh layer's four natural places, the mirror floor, the prism caves, the fossil bed and the
// fallen stars, each get a fifth, with a use of its own to a diver, the same way as LI to LXXI. They are in the
// night lists (PitBiomes.cs), so each is only about at night. Every 250 ticks on a cesspit layer, from PitHunt. Kept
// while the layer is (not saved). 4 natural places are left with four.
//
//  - THE MIRRORBELLY (the mirror floor, by night): a little barreleye spookfish, its tube eyes looking straight up
//    through a clear dome of a head, with a sole of silver mirror along its belly that it lights from inside. It turns
//    over under a diver who has had no joy of the dive (joy under DullBelow) and shows them their own face in its belly,
//    lit, smiling back at them before they know they are (joy +Face), "*your face*". Once a day to each diver. The first
//    time, a message.
//  - THE RAINBOW RUNNER (the prism caves, by night): a slim fast jack striped blue and yellow along its length, that
//    runs the caves in the light the crystals split, so that a rainbow goes along its side; it runs a diver to where a
//    crystal has broken off and stops over it (OS_PitGlass GlassMin-GlassMax), "*a shard*". Once a day to each diver.
//    The first time, a message.
//  - THE BELEMNITE (the fossil bed, by night): a squid of the old seas, its body ending in a long stone guard like a
//    bullet, the very thing the slabs are full of, alive. It inks for a diver, and the ink is the brown the old painters
//    drew with, ground out of its fossil kin (Artistic +Ink xp), "*sepia*". Once a day to each diver. The first time, a
//    message.
//  - THE BRITTLE STAR (the fallen stars, by night): a black brittle star as wide as a hand is long, the tips of its
//    five arms glowing green; it climbs a fallen star and holds its arms up, one to each of the stars that are still
//    up, and a diver who watches learns their names (Intellectual +Stars xp), "*a constellation*". Once a day to each
//    diver. The first time, a message.
//
// ErrorOnce 81241725 (81241726 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXXII
    {
        public const string Belly = "Fish_Pit_Mirrorbelly", Runner = "Fish_Pit_RainbowRunner", Belemnite = "Fish_Pit_Belemnite", Brittle = "Fish_Pit_Brittlestar";
        public const string Glass = "OS_PitGlass";
        public const float Reach = 5f, DullBelow = 0.6f, Face = 0.2f, Ink = 250f, Stars = 250f;
        public const int GlassMin = 2, GlassMax = 4;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool bellyTold, runnerTold, belemniteTold, brittleTold;
        static Map last;

        static readonly Color Silver = new Color(0.85f, 0.9f, 1f), Rainbow = new Color(1f, 0.7f, 0.9f), Sepia = new Color(0.75f, 0.55f, 0.35f), Green = new Color(0.55f, 1f, 0.6f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); bellyTold = runnerTold = belemniteTold = brittleTold = false; last = map; }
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
                    if (d == Belly) YourFace(f, divers, now, 1);
                    else if (d == Runner) Shard(f, divers, now, 2);
                    else if (d == Belemnite) FossilInk(f, divers, now, 3);
                    else if (d == Brittle) StarNames(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXXII (" + d + "): " + e, 81241725); }
            }
        }

        static bool Mine(string d) { return d == Belly || d == Runner || d == Belemnite || d == Brittle; }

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

                // ---- the mirrorbelly: your face
        static void YourFace(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.needs != null && q.needs.joy != null && q.needs.joy.CurLevel < DullBelow; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + Face);
            Acted(f, p, kind, now, "*your face*", Silver);
            Told(ref bellyTold, "A little fish with a clear dome of a head and its eyes looking straight up through it turned over under " + p.LabelShort + " on the mirror floor, and along its belly was a sole of silver, lit from inside. In it " + p.LabelShort + " saw their own face, lit, smiling back at them, before they knew they were smiling.", p);
        }

        // ---- the rainbow runner: a shard
        static void Shard(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThingDef g = DefDatabase<ThingDef>.GetNamedSilentFail(Glass);
            if (g == null) { rest[f.thingIDNumber] = now + PerDay; return; }
            Pawn p = Near(f, divers, kind, now, PerDay, null);
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Thing t = ThingMaker.MakeThing(g);
            t.stackCount = Rand.RangeInclusive(GlassMin, GlassMax);
            GenPlace.TryPlaceThing(t, p.Position, p.Map, ThingPlaceMode.Near);
            Acted(f, p, kind, now, "*a shard*", Rainbow);
            Told(ref runnerTold, "A slim fast fish striped blue and yellow went past " + p.LabelShort + " in the prism caves with a rainbow running along its side, came back, went past again, and when " + p.LabelShort + " followed it, it ran them to a crystal that had broken off the wall and stopped over it, waiting, the rainbow on it now.", p);
        }

        // ---- the belemnite: sepia
        static void FossilInk(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.skills != null && q.skills.GetSkill(SkillDefOf.Artistic) != null && !q.skills.GetSkill(SkillDefOf.Artistic).TotallyDisabled; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.skills.Learn(SkillDefOf.Artistic, Ink, true);
            Acted(f, p, kind, now, "*sepia*", Sepia);
            Told(ref belemniteTold, "A squid with a long stone point to its body like a bullet, the very thing the fossil slabs are full of, came up off the bed alive in front of " + p.LabelShort + " and inked. The cloud hung there brown, the warm brown of old drawings, and " + p.LabelShort + " drew in it with a gloved finger until it settled, and found they could draw.", p);
        }

        // ---- the brittle star: the stars' names
        static void StarNames(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.skills != null && q.skills.GetSkill(SkillDefOf.Intellectual) != null && !q.skills.GetSkill(SkillDefOf.Intellectual).TotallyDisabled; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.skills.Learn(SkillDefOf.Intellectual, Stars, true);
            Acted(f, p, kind, now, "*a constellation*", Green);
            Told(ref brittleTold, "A black brittle star climbed a fallen star in front of " + p.LabelShort + " and held up its five arms, their tips glowing green, each one pointing at one of the stars that are still up in the drowned sky. It moved them, one by one, to the next star and the next, and " + p.LabelShort + " found that they knew the names of them all.", p);
        }
    }
}
