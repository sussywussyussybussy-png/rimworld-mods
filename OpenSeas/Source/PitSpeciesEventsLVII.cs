// SPECIES EVENTS, LVII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LVI): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. One each for the
// drowned lighthouse, the underside (two), the black maw, the salt cathedral and the glass garden (three), from the
// creatures there that had nothing of their own yet.
//
//  - THE SWEEP (the beam ray, by night): one within eight cells of a diver, one check in six: the lights on its back go
//    round like the lighthouse beam and stop, all pointing one way, at a lamp-oil drum fallen off the gallery (chemfuel,
//    SweepFuel).
//  - THE BUTTONS (the blue button, by day): one within six cells of a diver, one check in six: a drift of them comes
//    down over the diver like buttons spilled on a floor, and the diver threads a string of them after (Crafting,
//    ButtonsXp).
//  - THE LOOK DOWN (the upside-down jelly, by night): one within six cells of a diver, one check in six: the diver lies
//    on their back beside it on the underside of the sea and looks down with it into the dark where the bottom should
//    be (OS_PitThought_LookedDown, -2, half a day; Intellectual, LookXp).
//  - THE RUN (the maw solifuge, by day): one within eight cells of a diver, one check in six: it runs past them faster
//    than anything to something the teeth have caught, and the diver, following, finds it was a diver's kit
//    (components, RunParts).
//  - THE CONGREGATION (the saltfin, by day): one within six cells of a diver, one check in six: the saltfins take the
//    diver for a pillar and gather round them to lick the salt off, and the diver holds still for them (a stun of
//    CongregationStun; OS_PitThought_SaltfinPillar, +3, a day).
//  - THE MIGRATION (the glass eel, by night): one within six cells of a diver, one check in six: the eels pour past the
//    diver in their hundreds, through their arms and round their legs, all one way (Animals, MigrationXp).
//  - THE BOOM (the glass kakapo, by day): one within six cells of a diver, one check in six: it walks up, pulls at the
//    diver's hose, puffs itself up and booms at them, so deep the glass rings (OS_PitThought_KakapoBoom, +3, a day).
//  - THE HOVER (the petal hoverfly, by day): one within six cells of a diver, one check in six: it hangs dead still in
//    front of the diver's mask and then goes from flower to flower, and the diver, watching which, learns which are
//    worth taking (Plants, HoverXp).
//
// ErrorOnce 81241604 (81241605 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLVII
    {
        public const string Beam = "Fish_Pit_BeamRay", Button = "Fish_Pit_BlueButton", Cassiopea = "Fish_Pit_CassiopeaJelly",
            Solifuge = "Fish_Pit_MawNewt", Saltfin = "Fish_Pit_Saltfin", GlassEel = "Fish_Pit_GlassEel", Kakapo = "Fish_Pit_GlassSnail",
            Hoverfly = "Fish_Pit_PetalAngel";
        public const string DownThought = "OS_PitThought_LookedDown", PillarThought = "OS_PitThought_SaltfinPillar", BoomThought = "OS_PitThought_KakapoBoom";
        public const float ButtonsXp = 200f, LookXp = 150f, MigrationXp = 200f, HoverXp = 200f;
        public const int SweepFuel = 12, RunParts = 2, CongregationStun = 90;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1900; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Beam, Button, Cassiopea, Solifuge, Saltfin, GlassEel, Kakapo, Hoverfly };
            FishPawn[] best = new FishPawn[kinds.Length];
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                int k = Array.IndexOf(kinds, f.Fish.defName);
                if (k < 0) continue;
                if (best[k] == null || Nearest(divers, f) < Nearest(divers, best[k])) best[k] = f;
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (best[0] != null && !day) Sweep(map, best[0], divers);
                if (best[1] != null && day) Buttons(map, best[1], divers);
                if (best[2] != null && !day) LookDown(map, best[2], divers);
                if (best[3] != null && day) Run(map, best[3], divers);
                if (best[4] != null && day) Congregation(map, best[4], divers);
                if (best[5] != null && !day) Migration(map, best[5], divers);
                if (best[6] != null && day) Boom(map, best[6], divers);
                if (best[7] != null && day) Hover(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LVII): " + e, 81241604); }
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

        static void Sweep(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("beam")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            Give(map, f.Position, "Chemfuel", SweepFuel);
            seen.Add("beam");
            MoteMaker.ThrowText(f.DrawPos, map, "*the beam*", new Color(1f, 0.95f, 0.7f), 3.5f);
            Messages.Message("A beam ray glided over the drowned lighthouse's rocks past " + who.LabelShort + " with the little lights on its back going round and round like the beam, and then they stopped going round and all pointed one way, and stayed, and the ray hung there. Where they pointed, wedged among the rocks, was a drum of lamp oil fallen off the gallery, still sealed.",
                new LookTargets(f.Position, map), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Buttons(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("button")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            Learn(who, SkillDefOf.Crafting, ButtonsXp);
            seen.Add("button");
            MoteMaker.ThrowText(f.DrawPos, map, "*pitter*", new Color(0.4f, 0.6f, 1f), 3.5f);
            Messages.Message("A drift of blue buttons came loose from the underside of the upside-down sea and fell over " + who.LabelShort + " like buttons spilled on a floor, hundreds of them, harmless, catching on their suit. " + who.LabelShort + " picked off the dead ones and threaded them on a line, and it is a good string; they have the knack of it now.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void LookDown(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("cassiopea")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            Remember(who, DownThought);
            Learn(who, SkillDefOf.Intellectual, LookXp);
            seen.Add("cassiopea");
            MoteMaker.ThrowText(f.DrawPos, map, "*down*", new Color(0.8f, 0.75f, 0.6f), 3.5f);
            Messages.Message(who.LabelShort + " lay on their back beside an upside-down jelly on the underside of the sea, with its frilled arms up in the air beside them, and looked down with it, the way it looks, into the dark where the bottom of the sea should be. There is nothing there. They looked for a long time. They have been thinking about it since, and not all of it is comfortable.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        static void Run(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("solifuge")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            Give(map, f.Position, "ComponentIndustrial", RunParts);
            seen.Add("solifuge");
            MoteMaker.ThrowText(f.DrawPos, map, "*skitter*", new Color(0.9f, 0.7f, 0.5f), 3.5f);
            Messages.Message("A maw solifuge went past " + who.LabelShort + " among the black maw's teeth faster than anything they have ever seen move underwater, to something the teeth had caught. " + who.LabelShort + " followed to see what. It was a diver's kit, the diver long gone, and in it, as good as the day they were packed, spare parts.",
                new LookTargets(f.Position, map), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Congregation(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("saltfin")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            Stun(who, CongregationStun);
            Remember(who, PillarThought);
            seen.Add("saltfin");
            MoteMaker.ThrowText(f.DrawPos, map, "*lick, lick*", new Color(1f, 1f, 1f), 3.5f);
            Messages.Message("A congregation of saltfins in the salt cathedral, glittering white, took " + who.LabelShort + " for one of the pillars and gathered round them to lick the salt off their suit, all over, very gently. " + who.LabelShort + " held quite still for them until they had done, like a pillar, and thinks it the nicest thing that has happened to them down there.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Migration(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("glasseel")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            Learn(who, SkillDefOf.Animals, MigrationXp);
            seen.Add("glasseel");
            MoteMaker.ThrowText(f.DrawPos, map, "*all one way*", new Color(0.8f, 0.95f, 1f), 3.5f);
            Messages.Message("The glass eels came through the glass garden at night in their hundreds, clear as water, only their eyes and their spines to be seen, and poured past " + who.LabelShort + ", through their arms and round their legs, all going one way, and did not stop. " + who.LabelShort + " watched which way, and when, and has worked out where they are going.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Boom(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("kakapo")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            Remember(who, BoomThought);
            seen.Add("kakapo");
            MoteMaker.ThrowText(f.DrawPos, map, "*BOOM*", new Color(0.3f, 0.7f, 0.4f), 3.5f);
            Messages.Message("A glass kakapo, fat and bottle-green, walked up to " + who.LabelShort + " in the glass garden, pulled at their air hose to see what it was, and then puffed itself up into a ball and boomed at them, so deep that the glass flowers rang. " + who.LabelShort + " has decided to take it as a compliment.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Hover(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("hoverfly")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            Learn(who, SkillDefOf.Plants, HoverXp);
            seen.Add("hoverfly");
            MoteMaker.ThrowText(f.DrawPos, map, "*hover*", new Color(1f, 0.6f, 0.7f), 3.5f);
            Messages.Message("A petal hoverfly hung dead still in front of " + who.LabelShort + "'s mask in the glass garden, banded rose and gold, for as long as they could hold their breath, and then went from flower to flower, choosing. " + who.LabelShort + " watched which it chose. It knows which are worth having, and now so do they.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
