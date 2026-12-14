// SPECIES EVENTS, LV (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LIV): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. One each for the
// black maw, the sulphur springs, the salt cathedral, the drowned sky, the prism caves, the fossil bed, the hollow moon
// and the ship graveyard: natural layers, from the creatures there that had nothing at all of their own yet.
//
//  - THE GULP (the black gulper, by night): a black gulper within six cells of a diver, one check in eight: it opens its mouth over
//    them and they are inside it, in the dark, among its red lights, for as long as it takes it to find that a diving
//    suit does not go down (a stun of GulpStun); it spits them out, and with them the last thing it could not swallow
//    either (silver, GulpSilver).
//  - THE SEAM (the eelpout, by night): an eelpout within five cells of a diver, one check in six: the diver follows it to
//    where it lies, in the seam between the hot water and the cold, and lies down beside it, and it is the warmest,
//    softest water in the cesspit (rest +SeamRest).
//  - THE MOULT (the halite horseshoe, by day): a halite horseshoe within eight cells of a diver, one check in six: it splits its
//    crust of rock salt down the back and walks out of it soft and pink, and leaves the whole knobbed shell of salt
//    behind for the diver (cathedral salt, MoultSalt).
//  - THE FLOOR GETS UP (the cloud ankylosaurus, by day): a cloud ankylosaurus within six cells of a diver, one check in eight: the
//    diver has been standing on it, taking it for the cloud floor, and it gets up, and the diver falls off it and gets
//    a swing of the club for their trouble (a stun of FloorStun, a bruise of FloorBlunt) and a story to tell
//    (OS_PitThought_CloudWhale, +3, a day).
//  - THE FROZEN ONE (the glass springer, by night): a glass springer within six cells of a diver, one check in six: the
//    diver's light finds it and it freezes, pink and glowing, so still and so long that the diver gets it all by heart,
//    every hair of it, and draws it after (Artistic, FrozenXp).
//  - THE ROWERS (the feather star, by day): a feather star within six cells of a diver, one check in six: it rows past
//    them and settles on a stone one of its kind, the same ten arms in the same places, and the diver sees what the
//    whole fossil bed is (Intellectual, RowersXp).
//  - THE STITCHES (the silver moonrat, by day): a silver moonrat within eight cells of a diver, one check in six: the diver
//    follows its tracks across the dust, stitch after stitch, to the hole where it keeps what it finds, and it has
//    been finding bits of the thing that made the craters (plasteel, StitchPlasteel).
//  - THE SPAR (the wreck potoo, by night): a wreck potoo within eight cells of a diver, one check in six: the snapped
//    spar on the wreck beside them opens a mouth as wide as itself and two cold blue eyes and sails off at them over
//    their head (a stun of SparStun); and the mast it was sitting on, when the diver goes to look, is good timber
//    still (wood, SparWood).
//
// ErrorOnce 81241590 (81241591 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLV
    {
        public const string Gulper = "Fish_Pit_Gulper", Eelpout = "Fish_Pit_Eelpout", Halite = "Fish_Pit_HaliteCrab",
            CloudWhale = "Fish_Pit_CloudWhale", Jumper = "Fish_Pit_GlassSquid", Feather = "Fish_Pit_FeatherStar", MoonSpider = "Fish_Pit_MoonSpider",
            Wraith = "Fish_Pit_WreckWraith";
        public const string CloudThought = "OS_PitThought_CloudWhale";
        public const float SeamRest = 0.25f, FrozenXp = 220f, RowersXp = 220f;
        public const int GulpStun = 120, GulpSilver = 18, MoultSalt = 12, FloorStun = 60, FloorBlunt = 5, StitchPlasteel = 5, SparStun = 40, SparWood = 14;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1500; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn gulper = null, eelpout = null, halite = null, cloud = null, jumper = null, feather = null, moon = null, wraith = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Gulper) { if (gulper == null || Nearest(divers, f) < Nearest(divers, gulper)) gulper = f; }
                else if (d == Eelpout) { if (eelpout == null || Nearest(divers, f) < Nearest(divers, eelpout)) eelpout = f; }
                else if (d == Halite) { if (halite == null || Nearest(divers, f) < Nearest(divers, halite)) halite = f; }
                else if (d == CloudWhale) { if (cloud == null || Nearest(divers, f) < Nearest(divers, cloud)) cloud = f; }
                else if (d == Jumper) { if (jumper == null || Nearest(divers, f) < Nearest(divers, jumper)) jumper = f; }
                else if (d == Feather) { if (feather == null || Nearest(divers, f) < Nearest(divers, feather)) feather = f; }
                else if (d == MoonSpider) { if (moon == null || Nearest(divers, f) < Nearest(divers, moon)) moon = f; }
                else if (d == Wraith) { if (wraith == null || Nearest(divers, f) < Nearest(divers, wraith)) wraith = f; }
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (gulper != null && !day) Gulp(map, gulper, divers);
                if (eelpout != null && !day) Seam(map, eelpout, divers);
                if (halite != null && day) Moult(map, halite, divers);
                if (cloud != null && day) FloorGetsUp(map, cloud, divers);
                if (jumper != null && !day) Frozen(map, jumper, divers);
                if (feather != null && day) Rowers(map, feather, divers);
                if (moon != null && day) Stitches(map, moon, divers);
                if (wraith != null && !day) Spar(map, wraith, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LV): " + e, 81241590); }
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

        // ---- the gulp
        static void Gulp(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("gulper")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("gulper");
            Stun(who, GulpStun);
            Give(map, who.Position, "Silver", GulpSilver);
            MoteMaker.ThrowText(f.DrawPos, map, "*GULP*", new Color(0.9f, 0.2f, 0.2f), 3.5f);
            Messages.Message("A black gulper came out of the black maw and opened its mouth over " + who.LabelShort + ", and they were inside it, in the dark, among its little red lights, for as long as it took it to find out that a diving suit does not go down. It spat them out. With them came the last thing it had not been able to swallow either: a purse, rotted through, and the coins out of it.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the seam
        static void Seam(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("eelpout")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            if (who.needs == null || who.needs.rest == null) return;
            seen.Add("eelpout");
            who.needs.rest.CurLevel = Mathf.Min(1f, who.needs.rest.CurLevel + SeamRest);
            MoteMaker.ThrowText(f.DrawPos, map, "*warm*", new Color(1f, 0.75f, 0.7f), 3.5f);
            Messages.Message(who.LabelShort + " followed an eelpout to where it lay in the sulphur springs, frog-faced and pink, in the thin seam between the scalding water and the cold, and lay down there beside it for a while. It was the warmest, softest water in the whole cesspit, and they came up from it rested.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the moult
        static void Moult(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("halite")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("halite");
            Give(map, f.Position, "OS_PitSalt", MoultSalt);
            MoteMaker.ThrowText(f.DrawPos, map, "*crack*", new Color(1f, 0.85f, 0.88f), 3.5f);
            Messages.Message("A halite horseshoe among the salt cathedral's pillars, while " + who.LabelShort + " watched, split its crust of rock salt down the back with a crack like ice and walked out of it slowly, soft and pink and new, and went off to hide until it hardened. It left the whole knobbed shell of salt behind it, a crab of salt, empty.",
                new LookTargets(f.Position, map), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the floor gets up
        static void FloorGetsUp(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("cloud")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("cloud");
            Stun(who, FloorStun);
            who.TakeDamage(new DamageInfo(DamageDefOf.Blunt, FloorBlunt, 0f, -1f, f));
            Remember(who, CloudThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*the floor gets up*", new Color(0.92f, 0.94f, 1f), 3.5f);
            Messages.Message(who.LabelShort + " had been standing for some time on a soft white knoll of the drowned sky's cloud floor when the knoll got up. It was a cloud ankylosaurus. " + who.LabelShort + " fell off it, and it swung its club at them for their trouble, not hard, and went on cropping. They will be telling this one for a while.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the frozen one
        static void Frozen(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("jumper")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("jumper");
            Learn(who, SkillDefOf.Artistic, FrozenXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*still*", new Color(1f, 0.6f, 0.85f), 3.5f);
            Messages.Message(who.LabelShort + "'s light found a glass springer in the prism caves and it froze, sitting up on its fins, glowing pink, and stayed frozen, and " + who.LabelShort + " stayed still too, and they looked at each other for so long that " + who.LabelShort + " has every fin ray of it by heart. They mean to draw it.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the rowers
        static void Rowers(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("feather")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("feather");
            Learn(who, SkillDefOf.Intellectual, RowersXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*row, row*", new Color(1f, 0.6f, 0.25f), 3.5f);
            Messages.Message("A feather star rowed past " + who.LabelShort + " over the fossil bed on its ten feathered arms and settled on a stone one of its kind, arm for arm, the same ten in the same places, orange on grey, so that for a moment there was no telling where the stone stopped. " + who.LabelShort + " has been thinking about how old the stone ones are ever since.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the stitches
        static void Stitches(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("moon")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("moon");
            Give(map, f.Position, "Plasteel", StitchPlasteel);
            MoteMaker.ThrowText(f.DrawPos, map, "*sniff*", new Color(0.85f, 0.85f, 0.9f), 3.5f);
            Messages.Message(who.LabelShort + " followed a silver moonrat's tracks across the hollow moon's dust, stitch after stitch, smelling it the whole way (onions), to the hole where it keeps whatever it finds. What it has been finding is bits of whatever made the craters: little dull lumps, very heavy, that the knives will not mark.",
                new LookTargets(f.Position, map), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the spar
        static void Spar(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("wraith")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("wraith");
            Stun(who, SparStun);
            Give(map, f.Position, "WoodLog", SparWood);
            MoteMaker.ThrowText(f.DrawPos, map, "*it opens*", new Color(0.55f, 0.8f, 1f), 3.5f);
            Messages.Message("The snapped spar on the wreck beside " + who.LabelShort + " opened a mouth as wide as itself, and two cold blue eyes, and sailed off at them over their head and away across the graveyard: a wreck potoo. When " + who.LabelShort + " had got their breath back and went to look, the mast it had been sitting on was good timber still, under the weed.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
