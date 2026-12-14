// SPECIES EVENTS, LXI (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LX): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for
// eight of the newest creatures of the drowned places (stratum life LX and LXIII), each of which already has a habit of
// its own. The six day creatures' are at dusk (16 to 20), the last of their day; the two night creatures' are in the
// small hours (0 to 4), the middle of theirs (PitBiomes.cs keeps each to its own time).
//
//  - THE FREEDOM OF THE TOWN (the alderman grouper, the drowned town hall, at dusk): one within six cells of a diver,
//    one check in six: it makes them a freeman of the drowned town, with the casket the scroll came in
//    (OS_PitThought_FreedomOfTheTown, +4, a day; Silver, CasketSilver).
//  - THE LAST FRAME (the bowling puffer, the drowned bowling alley, at dusk): one within six cells of a diver, one check
//    in six: the diver bowls the last frame of the last league night, and every pin goes (OS_PitThought_LastFrame, +3,
//    a day).
//  - THE LAST LOG (the forecast tetra, the drowned weather station, at dusk): one within six cells of a diver, one check
//    in six: it leads them to the station's log and they read the last week of it, and how the forecaster worked
//    (Intellectual, LogXp).
//  - THE MEDICINE CUPBOARD (the matron wrasse, the drowned cottage hospital, at dusk): one within six cells of a diver,
//    one check in six: it brings them the key on its frill and the cupboard's seals held (MedicineIndustrial,
//    CupboardMedicine).
//  - THE BUCKBY CAN (the roses-and-castles tetra, the drowned canal lock, at dusk): one within eight cells of a diver,
//    one check in six: the tetras paint a boatman's water can, rose by rose, and the diver learns the brushwork
//    (Artistic, PaintXp).
//  - HOME LATE (the clocking goby, the drowned pigeon loft, at dusk): one within six cells of a diver, one check in six:
//    the last bird of the last race comes home, years late, and the goby clocks it in (OS_PitThought_HomeLate, +3, a
//    day).
//  - THE LOCK KEEPER'S LAMP (the towpath tench, the drowned canal lock, in the small hours): one within eight cells of a
//    diver, one check in six: it leads them along the towpath to the lock keeper's lamp room, and the paraffin kept
//    (Chemfuel, LampFuel).
//  - THE RACE CUPS (the fancier's dragonet, the drowned pigeon loft, in the small hours): one within six cells of a
//    diver, one check in six: it shows them where the fancier hid the club's cups in the corn bin when the water came
//    (Silver, CupSilver).
//
// ErrorOnce 81241635 (81241636 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLXI
    {
        public const string Grouper = "Fish_Pit_AldermanGrouper", Puffer = "Fish_Pit_BowlingPuffer", Tetra = "Fish_Pit_ForecastTetra",
            Wrasse = "Fish_Pit_MatronWrasse", Roses = "Fish_Pit_RosesTetra", Goby = "Fish_Pit_ClockingGoby",
            Tench = "Fish_Pit_TowpathTench", Dragonet = "Fish_Pit_FancierDragonet";
        public const string FreedomThought = "OS_PitThought_FreemanOfTheTown", FrameThought = "OS_PitThought_FishLastFrame", HomeThought = "OS_PitThought_HomeLate";
        public const float LogXp = 300f, PaintXp = 300f;
        public const int CasketSilver = 12, CupboardMedicine = 3, LampFuel = 12, CupSilver = 16;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 2200; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            bool dusk = hour >= 16 && hour < 20, small = hour < 4;
            if (!dusk && !small) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Grouper, Puffer, Tetra, Wrasse, Roses, Goby, Tench, Dragonet };
            FishPawn[] best = new FishPawn[kinds.Length];
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                int k = Array.IndexOf(kinds, f.Fish.defName);
                if (k < 0) continue;
                if (best[k] == null || Nearest(divers, f) < Nearest(divers, best[k])) best[k] = f;
            }
            try
            {
                if (dusk)
                {
                    if (best[0] != null) Freedom(map, best[0], divers);
                    if (best[1] != null) LastFrame(map, best[1], divers);
                    if (best[2] != null) LastLog(map, best[2], divers);
                    if (best[3] != null) Cupboard(map, best[3], divers);
                    if (best[4] != null) BuckbyCan(map, best[4], divers);
                    if (best[5] != null) HomeLate(map, best[5], divers);
                }
                else
                {
                    if (best[6] != null) Lamp(map, best[6], divers);
                    if (best[7] != null) RaceCups(map, best[7], divers);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LXI): " + e, 81241635); }
        }

        static bool Wild(FishPawn f) { return f != null && !f.Dead && f.Spawned && f.Fish != null && f.Faction == null; }

        static bool Able(Pawn p) { return p != null && p.Spawned && !p.Dead && !p.Downed && p.RaceProps.Humanlike; }

        static float Nearest(List<Pawn> divers, Thing t)
        {
            float best = 9999f;
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i])) best = Mathf.Min(best, (divers[i].Position - t.Position).LengthHorizontal);
            return best;
        }

        static Pawn Near(List<Pawn> divers, IntVec3 c, float r)
        {
            Pawn best = null; float bd = r + 1f;
            for (int i = 0; i < divers.Count; i++)
            {
                if (!Able(divers[i])) continue;
                float dd = (divers[i].Position - c).LengthHorizontal;
                if (dd <= r && dd < bd) { best = divers[i]; bd = dd; }
            }
            return best;
        }

        static void Remember(Pawn p, string def)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        static void Give(Map map, IntVec3 at, string def, int n)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            if (d == null || n <= 0) return;
            while (n > 0)
            {
                Thing t = ThingMaker.MakeThing(d);
                t.stackCount = Mathf.Min(n, d.stackLimit);
                n -= t.stackCount;
                GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
            }
        }

        static void Learn(Pawn p, SkillDef sk, float xp)
        {
            if (p.skills != null) p.skills.Learn(sk, xp, true);
        }

        static void Stun(Pawn p, int ticks)
        {
            if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(ticks, null, false, true);
        }

        static bool Once(string key, List<Pawn> divers, FishPawn f, float r, out Pawn who)
        {
            who = null;
            if (seen.Contains(key)) return false;
            who = Near(divers, f.Position, r);
            if (who == null || !Rand.Chance(1f / 6f)) return false;
            seen.Add(key);
            return true;
        }

        static void Freedom(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("grouper", divers, f, 6f, out who)) return;
            Remember(who, FreedomThought);
            Give(map, who.Position, "Silver", CasketSilver);
            MoteMaker.ThrowText(f.DrawPos, map, "*hear, hear*", new Color(0.85f, 0.25f, 0.25f), 3.5f);
            Messages.Message("At dusk the alderman grouper of the drowned town hall rose up on the dais in its ermine fin and, before the empty benches, conferred the freedom of the drowned town on " + who.LabelShort + ": the right to drive sheep over its bridge and to be hanged with a silken rope. The scroll had long since gone to pulp, but the silver casket it came in had not, and the grouper nosed it into their hands.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void LastFrame(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("puffer", divers, f, 6f, out who)) return;
            Remember(who, FrameThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*STRIKE*", new Color(0.6f, 0.2f, 0.3f), 4f);
            Messages.Message("The scoreboard of the drowned bowling alley still shows the last league night, one frame short, and at dusk the bowling puffer blew itself up hard and round and rolled into " + who.LabelShort + "'s hands. They bowled the last frame. Every pin went. Somewhere in the dark the old scoreboard clicked over, for the first time in years.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void LastLog(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("tetra", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Intellectual, LogXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*fair, then rain*", new Color(0.5f, 0.75f, 0.95f), 3.5f);
            Messages.Message("At dusk the forecast tetra led " + who.LabelShort + " to the observer's desk in the drowned weather station, where the log lay open under glass, and they read the last week of it in the failing light: pressure, wind, cloud, the readings every three hours and the forecaster's working in the margin. They know now how a forecast is made. The last line reads: fair, then rain.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Cupboard(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("wrasse", divers, f, 6f, out who)) return;
            Give(map, who.Position, "MedicineIndustrial", CupboardMedicine);
            MoteMaker.ThrowText(f.DrawPos, map, "*the key*", new Color(0.95f, 0.95f, 1f), 3.5f);
            Messages.Message("As the light went in the drowned cottage hospital the matron wrasse came to " + who.LabelShort + " with a little iron key hooked over its starched frill, and took them to the medicine cupboard on the ward, which was locked, as matron always kept it. Inside, the bottles were stoppered and waxed, and the dressings were still in their paper.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void BuckbyCan(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("roses", divers, f, 8f, out who)) return;
            Learn(who, SkillDefOf.Artistic, PaintXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*a rose, a castle*", new Color(0.9f, 0.3f, 0.35f), 3.5f);
            Messages.Message("At dusk the roses-and-castles tetras gathered on an old boatman's water can lying in the drowned lock and painted it, all of them at once, nibbling the old paint off and laying new: roses down the sides, a castle on the lid, a gold line round the spout. " + who.LabelShort + " watched every stroke, and their hand has the knack of it now: the rose is five strokes and a dab.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void HomeLate(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("goby", divers, f, 6f, out who)) return;
            Remember(who, HomeThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*clocked in*", new Color(0.85f, 0.72f, 0.4f), 3.5f);
            Messages.Message("At dusk something came down out of the dark water into the drowned pigeon loft: a pigeon's skeleton, light as paper, a race ring still on its leg, settling on the landing board the way a bird comes home. The clocking goby was there at once, and clocked it in. " + who.LabelShort + " looked at the ring. It was the last race the club ever flew, and it was the last bird home.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Lamp(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("tench", divers, f, 8f, out who)) return;
            Give(map, who.Position, "Chemfuel", LampFuel);
            MoteMaker.ThrowText(f.DrawPos, map, "*slick*", new Color(0.7f, 0.65f, 0.3f), 3.5f);
            Messages.Message("In the small hours the towpath tench led " + who.LabelShort + " along the drowned towpath to the lock keeper's cottage and in at the back, to the lamp room, where the keeper kept his paraffin for the lock lamps in sealed tins on a shelf. The tins had held.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void RaceCups(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("dragonet", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Silver", CupSilver);
            MoteMaker.ThrowText(f.DrawPos, map, "*the corn bin*", new Color(0.6f, 0.5f, 0.85f), 3.5f);
            Messages.Message("In the small hours the fancier's dragonet dug down and down in the old corn bin of the drowned pigeon loft until " + who.LabelShort + " saw what it was after: the club's race cups, wrapped in a sack and buried in the corn when the water came, so that whatever else was lost, the cups would not be.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
