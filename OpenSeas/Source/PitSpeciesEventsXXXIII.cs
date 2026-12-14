// SPECIES EVENTS, XXXIII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first thirty-two sets (PitSpeciesEvents.cs, II to XXXII): rare, seen at most once a dive, and only
// while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These four
// are for creatures of the layers worked on in rounds 501 to 507 that had nothing of their own yet.
//
//  - THE SONG (the mourning whale, the whale fall): a mourning whale within fourteen cells of a diver, one check in
//    eight: it sings over the fallen whale, and every diver within fourteen hears it. A diver who has lost someone of
//    their own family hears it as sung for them (OS_PitThought_MourningSongGrief, +6, three days); the rest are only
//    moved by it (OS_PitThought_MourningSong, +2, a day). A message.
//  - IT DOES NOT SEE YOU (the sleeper shark, the whale fall): a sleeper shark within three cells of a diver, one check in
//    eight: it blunders into them as if they were not there, which to it they are not, and knocks them flat (stunned
//    for a second and a half); and lets go the slab of blubber it was carrying, which renders to oil (chemfuel 10-20). A
//    message.
//  - A HUNDRED MIRRORS (the hatchetfish, the twilight shelf): four hatchetfish or more on the layer and one within five
//    cells of a diver, one check in six: the shoal turns all at once round the diver's lamp, a hundred little mirrors,
//    and the diver is in every one (OS_PitThought_HundredMirrors, +3, a day; recreation +0.25). A message.
//  - UNDERFOOT (the ghost sole, the twilight shelf): a ghost sole within a cell and a half of a diver, one check in six:
//    the diver treads on it without ever having seen it, and it flaps off out of the slate; where it lay is a pearl
//    (one sea pearl). A message.
//
// ErrorOnce 81241375 (81241376 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXXIII
    {
        public const string Mourning = "Fish_Pit_MourningWhale", Sleeper = "Fish_Pit_SleeperShark", Hatchet = "Fish_Pit_Hatchetfish", Sole = "Fish_Pit_GhostSole";
        public const string SongThought = "OS_PitThought_MourningSong", GriefThought = "OS_PitThought_MourningSongGrief", MirrorThought = "OS_PitThought_HundredMirrors";
        public const float SongRange = 14f;
        public const int Every = 2500, BumpStun = 90;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1700; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn whale = null, sleeper = null, hatchet = null, sole = null;
            int hatchets = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Mourning) { if (whale == null || Nearest(divers, f) < Nearest(divers, whale)) whale = f; }
                else if (d == Sleeper) { if (sleeper == null || Nearest(divers, f) < Nearest(divers, sleeper)) sleeper = f; }
                else if (d == Hatchet) { hatchets++; if (hatchet == null || Nearest(divers, f) < Nearest(divers, hatchet)) hatchet = f; }
                else if (d == Sole) { if (sole == null || Nearest(divers, f) < Nearest(divers, sole)) sole = f; }
            }
            try
            {
                if (whale != null) Song(map, whale, divers);
                if (sleeper != null) Bump(map, sleeper, divers);
                if (hatchet != null && hatchets >= 4) Mirrors(map, hatchet, divers);
                if (sole != null) Underfoot(map, sole, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXXIII): " + e, 81241375); }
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

        static void Drop(Map map, ThingDef def, int count, IntVec3 at)
        {
            if (def == null || count <= 0) return;
            Thing t = ThingMaker.MakeThing(def);
            t.stackCount = count;
            GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
        }

        static bool Bereaved(Pawn p)
        {
            if (p.relations == null) return false;
            List<DirectPawnRelation> rels = p.relations.DirectRelations;
            for (int i = 0; i < rels.Count; i++)
                if (rels[i].otherPawn != null && rels[i].otherPawn.Dead && rels[i].def != PawnRelationDefOf.ExLover && rels[i].def != PawnRelationDefOf.ExSpouse) return true;
            return false;
        }

        // ---- the song
        static void Song(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("song")) return;
            if (Near(divers, f.Position, SongRange) == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("song");
            Pawn first = null; int grieving = 0;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn d = divers[i];
                if (!Able(d) || !d.Position.InHorDistOf(f.Position, SongRange)) continue;
                if (first == null) first = d;
                if (Bereaved(d)) { Remember(d, GriefThought); grieving++; }
                else Remember(d, SongThought);
            }
            if (first == null) return;
            MoteMaker.ThrowText(f.DrawPos, map, "*a long low song*", new Color(0.8f, 0.85f, 0.95f), 4.5f);
            Messages.Message("The mourning whale sang over the whale fall, long and low, the pale streaks from its eyes very white in the lamplight, and the whole layer was quiet to hear it." +
                (grieving > 0 ? " Those who have lost someone of their own heard it as sung for them." : ""),
                new LookTargets(first), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- it does not see you
        static void Bump(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("sleeper")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("sleeper");
            if (who.stances != null && who.stances.stunner != null) who.stances.stunner.StunFor(BumpStun, null, false, true);
            Drop(map, ThingDefOf.Chemfuel, Rand.RangeInclusive(10, 20), f.Position);
            MoteMaker.ThrowText(who.DrawPos, map, "*thump*", new Color(0.85f, 0.75f, 0.6f), 3.5f);
            Messages.Message("The sleeper shark came slowly through the whale fall with a slab of blubber in its jaws and walked straight into " + who.LabelShort + " as if they were not there, which to it they are not, and knocked them flat; and in its surprise let go the blubber, which will render down to oil.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- a hundred mirrors
        static void Mirrors(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("mirrors")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("mirrors");
            Remember(who, MirrorThought);
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + 0.25f);
            MoteMaker.ThrowText(who.DrawPos, map, "*flash*", new Color(0.9f, 0.95f, 1f), 3.5f);
            Messages.Message("A shoal of hatchetfish turned all at once round " + who.LabelShort + "'s lamp, a hundred little mirrors flashing silver together, and in every one of them was " + who.LabelShort + ".",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- underfoot
        static void Underfoot(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("sole")) return;
            Pawn who = Near(divers, f.Position, 1.5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("sole");
            Drop(map, DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaPearl"), 1, f.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*flap*", new Color(0.9f, 0.9f, 0.95f), 3.5f);
            Messages.Message(who.LabelShort + " trod on a ghost sole without ever having seen it, and it flapped off out of the slate like a lifted sheet; and where it had lain, pressed into the silt, was a pearl.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
