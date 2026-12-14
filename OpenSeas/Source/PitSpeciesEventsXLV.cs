// SPECIES EVENTS, XLV (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first forty-four sets (PitSpeciesEvents.cs, II to XLIV): rare, seen at most once a dive, and
// only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. Two are
// for the fallen stars, three for the jellyfish bloom and one for the amber trench.
//
//  - THE BURIED SHOCK (the stargazer, by day): a stargazer within two cells of a diver, one check in six: the diver
//    puts a boot down on it where it lies buried in the dust with only its eyes showing, and it gives them the shock
//    every stargazer carries behind its eyes (a stun of ShockStun), and they go over backwards in a cloud of black dust.
//    A message.
//  - THE WHALE'S LULLABY (the star whale, by night): a star whale within eight cells of a diver, one check in eight: it
//    sings, low and slow, and the lights in its hide go on and off in time; every diver within SongReach of it is lulled
//    by it, rested by SongRest. A message.
//  - THE SAILING COLONY (the Portuguese man o' war, by day): a man o' war within five cells of a diver, one check in
//    six: a current catches its float and it sails off on it, crooked, its threads trailing, and the diver sees it come
//    apart at the edges and stay together: it is not an animal but a colony of them, each doing one job (Intellectual,
//    SailXp). A message.
//  - THE MANE'S NURSERY (the lion's mane, by night): a lion's mane within five cells of a diver, one check in six: in
//    among its threads, where nothing else can go, a school of little fish no longer than a fingernail is sheltering, at
//    home in a forest of stings (OS_PitThought_ManeNursery, +3, a day). A message.
//  - THE BOX JELLY'S EYES (the box jelly, by night): a box jelly within four cells of a diver, one check in six: it
//    turns, which no jellyfish ought to be able to do, and looks at them with its twenty-four eyes, and then swims round
//    them, deliberately, the long way (OS_PitThought_BoxEyes, -2, a day). A message.
//  - THE CRUSHED SHELLS (the placodus, by day): a placodus within five cells of a diver, one check in six: it plucks
//    oysters off the trench wall with its buck teeth and cracks them on the pavement of teeth in its mouth, and spits
//    out a pearl it does not want at the diver's feet (OS_SeaPearl). A message.
//
// ErrorOnce 81241488 (81241489 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXLV
    {
        public const string Gazer = "Fish_Pit_Stargazer", Whale = "Fish_Pit_StarWhale", ManOWar = "Fish_Pit_ManOWar",
            Mane = "Fish_Pit_LionsMane", Box = "Fish_Pit_BoxJelly", Placodus = "Fish_Pit_Placodus";
        public const string NurseryThought = "OS_PitThought_ManeNursery", EyesThought = "OS_PitThought_BoxEyes", PearlDef = "OS_SeaPearl";
        public const float SongReach = 14f, SongRest = 0.15f, SailXp = 300f;
        public const int ShockStun = 90;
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
            FishPawn gazer = null, whale = null, war = null, mane = null, box = null, placo = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Gazer) { if (gazer == null || Nearest(divers, f) < Nearest(divers, gazer)) gazer = f; }
                else if (d == Whale) { if (whale == null || Nearest(divers, f) < Nearest(divers, whale)) whale = f; }
                else if (d == ManOWar) { if (war == null || Nearest(divers, f) < Nearest(divers, war)) war = f; }
                else if (d == Mane) { if (mane == null || Nearest(divers, f) < Nearest(divers, mane)) mane = f; }
                else if (d == Box) { if (box == null || Nearest(divers, f) < Nearest(divers, box)) box = f; }
                else if (d == Placodus) { if (placo == null || Nearest(divers, f) < Nearest(divers, placo)) placo = f; }
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (gazer != null && day) BuriedShock(map, gazer, divers);
                if (whale != null && !day) Lullaby(map, whale, divers);
                if (war != null && day) SailingColony(map, war, divers);
                if (mane != null && !day) ManesNursery(map, mane, divers);
                if (box != null && !day) BoxEyes(map, box, divers);
                if (placo != null && day) CrushedShells(map, placo, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XLV): " + e, 81241488); }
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

        // ---- the buried shock
        static void BuriedShock(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("gazer")) return;
            Pawn who = Near(divers, f.Position, 2f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("gazer");
            if (who.stances != null && who.stances.stunner != null) who.stances.stunner.StunFor(ShockStun, f, false, true);
            FleckMaker.ThrowDustPuffThick(who.DrawPos, map, 1.6f, new Color(0.2f, 0.2f, 0.24f));
            MoteMaker.ThrowText(f.DrawPos, map, "*zzt*", new Color(0.6f, 0.9f, 1f), 3.5f);
            Messages.Message(who.LabelShort + " put a boot down on a stargazer where it lay buried in the dust with only its eyes showing, and it gave them the shock every stargazer carries behind its eyes, and they went over backwards in a cloud of black dust. The stargazer has not moved.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the whale's lullaby
        static void Lullaby(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("whale")) return;
            if (Near(divers, f.Position, 8f) == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("whale");
            int lulled = 0;
            Pawn first = null;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || (p.Position - f.Position).LengthHorizontal > SongReach || p.needs == null || p.needs.rest == null) continue;
                p.needs.rest.CurLevel = Mathf.Min(1f, p.needs.rest.CurLevel + SongRest);
                if (first == null) first = p;
                lulled++;
            }
            if (first == null) return;
            MoteMaker.ThrowText(f.DrawPos, map, "*a long low note*", new Color(0.75f, 0.85f, 1f), 4f);
            Messages.Message("A star whale out in the dark is singing, low and slow, a note at a time, and the lights in its hide go on and off in time with it. " + (lulled == 1 ? first.LabelShort + " has stopped to listen, and feels rested by it, as if they had slept." : lulled + " divers have stopped to listen, and feel rested by it, as if they had slept."),
                new LookTargets(first), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the sailing colony
        static void SailingColony(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("war")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("war");
            if (who.skills != null) who.skills.Learn(SkillDefOf.Intellectual, SailXp, false, false);
            MoteMaker.ThrowText(f.DrawPos, map, "*it sails*", new Color(0.7f, 0.6f, 1f), 3.5f);
            Messages.Message("A current caught a man o' war's float by " + who.LabelShort + " and it sailed off on it, crooked, its threads trailing, and as it went " + who.LabelShort + " saw it come apart a little at the edges and hold together: it is not one animal at all but a colony of them, the float one, the stings others, the stomachs others, each doing one job for the rest. " + who.LabelShort + " has been thinking about it since.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the mane's nursery
        static void ManesNursery(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("mane")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("mane");
            Remember(who, NurseryThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*a flicker of little fish*", new Color(1f, 0.7f, 0.5f), 3.5f);
            Messages.Message("In among a lion's mane's threads, where nothing else can go, " + who.LabelShort + " saw a school of little fish no longer than a fingernail, sheltering, darting in and out between the stings as if they were at home in them. They are. Nothing that eats little fish will follow them in there.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the box jelly's eyes
        static void BoxEyes(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("box")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("box");
            Remember(who, EyesThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*it turns*", new Color(0.7f, 0.9f, 1f), 3.5f);
            Messages.Message("A box jelly by " + who.LabelShort + " turned round in the water, which no jellyfish ought to be able to do, and looked at them with its twenty-four eyes, and then swam round them the long way, deliberately, as if it had decided something. " + who.LabelShort + " did not like being looked at by a jellyfish.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the crushed shells
        static void CrushedShells(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("placo")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            ThingDef pearl = DefDatabase<ThingDef>.GetNamedSilentFail(PearlDef);
            if (pearl == null) return;
            seen.Add("placo");
            Thing t = ThingMaker.MakeThing(pearl);
            GenPlace.TryPlaceThing(t, who.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(f.DrawPos, map, "*crunch* *ptoo*", new Color(1f, 0.85f, 0.6f), 3.5f);
            Messages.Message("A placodus by " + who.LabelShort + " was plucking oysters off the trench wall with its buck teeth and cracking them on the pavement of flat teeth in its mouth, shell and all, and it spat something out that it did not want at " + who.LabelShort + "'s feet: a pearl.",
                new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
