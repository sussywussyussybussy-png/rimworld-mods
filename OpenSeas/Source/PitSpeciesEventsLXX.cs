// SPECIES EVENTS, LXX (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LXIX): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for
// eight day creatures of the deeper natural places with no event of their own, all in the middle of the day (ten to
// two), when the day life is at its busiest. (Day life replaces night life in the cesspit, so only creatures of a day
// roster can be here at this hour.)
//
//  - THE FANG (the daggertooth, the pressing dark): one within six cells of a diver, one check in six: it takes a bite
//    out of a passing fish and, gagging on it, spits out what that fish had swallowed (jade, JadeMin to JadeMax).
//  - THE NOTE (the chorister, the bone choir): one within six cells of a diver, one check in six: the choir finds the
//    note the diver is humming and holds it with them (OS_PitThought_SangWithChoir, +4, a day).
//  - THE PRINT (the pale sole, the mirror floor): one within six cells of a diver, one check in six: it lifts off the
//    mirror and leaves its print in the silt, every bone of it, and the diver copies it (Medicine, PrintXp).
//  - THE CROWN (the crownfish, the unbottom): one within six cells of a diver, one check in six: it sheds a spine of its
//    crown, and the gold tip is not gold (plasteel, CrownMin to CrownMax).
//  - THE VEIL (the veil gossamer worm, the glowing curtain): one within six cells of a diver, one check in six: a
//    drift of them settles over a tired diver like a veil and they sleep standing (rest +VeilRest).
//  - THE PICKLE (the cusk eel, the brine lake): one within six cells of a diver, one check in six: it digs out of the
//    salt mud something the brine has kept perfectly for who knows how long (pemmican, PickleMin to PickleMax).
//  - THE HAT (the sponge crab, the sponge cathedral): one within six cells of a diver, one check in six: it trims a new
//    hat of glass sponge to fit its back, and the diver sees how to cut to a fit (Crafting, HatXp).
//  - THE CRUSH (the wolffish, the ship graveyard): one within six cells of a diver, one check in six: it crushes the
//    corner off a sealed tin box on a wreck, and the parts inside are dry (components, CrushMin to CrushMax).
//
// ErrorOnce 81241718 (81241719 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLXX
    {
        public const string Dagger = "Fish_Pit_Daggertooth", Chorister = "Fish_Pit_Chorister", Sole = "Fish_Pit_PaleSole", Crown = "Fish_Pit_Crownfish",
            Veil = "Fish_Pit_VeilJelly", Cusk = "Fish_Pit_CuskEel", Sponge = "Fish_Pit_SpongeCrab", Wolf = "Fish_Pit_Wolffish";
        public const string ChoirThought = "OS_PitThought_SangWithChoir";
        public const float PrintXp = 300f, HatXp = 300f, VeilRest = 0.3f;
        public const int JadeMin = 3, JadeMax = 6, CrownMin = 3, CrownMax = 6, PickleMin = 6, PickleMax = 10, CrushMin = 2, CrushMax = 3;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 700; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < 10 || hour >= 14) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Dagger, Chorister, Sole, Crown, Veil, Cusk, Sponge, Wolf };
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
                if (best[0] != null) Fang(map, best[0], divers);
                if (best[1] != null) Note(map, best[1], divers);
                if (best[2] != null) Print(map, best[2], divers);
                if (best[3] != null) CrownSpine(map, best[3], divers);
                if (best[4] != null) VeilSleep(map, best[4], divers);
                if (best[5] != null) Pickle(map, best[5], divers);
                if (best[6] != null) Hat(map, best[6], divers);
                if (best[7] != null) Crush(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LXX): " + e, 81241718); }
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

        static bool Once(string key, List<Pawn> divers, FishPawn f, float r, out Pawn who)
        {
            who = null;
            if (seen.Contains(key)) return false;
            who = Near(divers, f.Position, r);
            if (who == null || !Rand.Chance(1f / 6f)) return false;
            seen.Add(key);
            return true;
        }

        static void Say(Map map, FishPawn f, Pawn who, string mote, Color c, string text)
        {
            MoteMaker.ThrowText(f.DrawPos, map, mote, c, 3.5f);
            Messages.Message(text, new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Fang(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("dagger", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Jade", Rand.RangeInclusive(JadeMin, JadeMax));
            Say(map, f, who, "*hrk*", new Color(0.6f, 1f, 0.7f),
                "A daggertooth came out of the dark beside " + who.LabelShort + " at a passing fish and took a bite out of it with the one great fang in its jaw, and then gagged, and shook its head, and spat out what the fish had swallowed before it: a few green stones, smooth as river pebbles. Jade. The daggertooth went back into the dark offended.");
        }

        static void Note(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("chorister", divers, f, 6f, out who)) return;
            Remember(who, ChoirThought);
            Say(map, f, who, "*mmmm*", new Color(0.95f, 0.92f, 0.8f),
                who.LabelShort.CapitalizeFirst() + " was humming to themselves in the bone choir without thinking about it when a chorister turned its tall ivory head, and then another, and the whole choir went quiet, and found the note " + who.LabelShort + " was humming, and held it with them, low, all together, for as long as they had the breath.");
        }

        static void Print(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("sole", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Medicine, PrintXp);
            Say(map, f, who, "*a print*", new Color(0.9f, 0.9f, 1f),
                "A pale sole that had been lying on the mirror floor beside " + who.LabelShort + " lifted off it and swam away, and where it had lain was its print in the fine silt: every bone of it, every fin ray and the little bones of the skull, as clear as a drawing in a book. " + who.LabelShort.CapitalizeFirst() + " copied it onto their slate bone by bone, and learned more about how a body hangs together than from any book.");
        }

        static void CrownSpine(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("crown", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Plasteel", Rand.RangeInclusive(CrownMin, CrownMax));
            Say(map, f, who, "*a spine*", new Color(1f, 0.85f, 0.3f),
                "The crownfish, the queen of the unbottom, came up out of the black past " + who.LabelShort + " and shook herself, and a few spines of her crown came loose and sank at their feet. The tips are not gold, as everyone says. They are a pale metal, very light and very hard, that nobody up top knows how to make.");
        }

        static void VeilSleep(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("veil", divers, f, 6f, out who)) return;
            if (who.needs != null && who.needs.rest != null) who.needs.rest.CurLevel = Mathf.Min(1f, who.needs.rest.CurLevel + VeilRest);
            Say(map, f, who, "*hush*", new Color(0.8f, 0.6f, 1f),
                "A drift of veil gossamer worms let go of the glowing curtain in the middle of the day and came down over " + who.LabelShort + " like a veil, clear, their little paddles lit violet down both sides, and settled on them so softly that they slept where they stood. When they woke the worms had gone, and they were rested as if after a night.");
        }

        static void Pickle(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("cusk", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Pemmican", Rand.RangeInclusive(PickleMin, PickleMax));
            Say(map, f, who, "*pickled*", new Color(0.95f, 0.95f, 0.85f),
                "A cusk eel dug head first into the salt mud by the brine lake and backed out of it again with something in its mouth, and dropped it at " + who.LabelShort + "'s feet and went back for more: cakes of fat and dried meat, wrapped in oilcloth, that the brine had kept perfectly for who knows how long. They are still good. They will be good for a long time yet.");
        }

        static void Hat(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("sponge", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Crafting, HatXp);
            Say(map, f, who, "*snip*", new Color(0.8f, 0.9f, 0.95f),
                "A little sponge crab had outgrown its hat. " + who.LabelShort.CapitalizeFirst() + " watched it pick a new lump of glass sponge, try it on, take it off, snip at the edge with its claws, try it on again, snip, and again, until it sat on its back like it had grown there. They came away knowing a good deal more about cutting to a fit.");
        }

        static void Crush(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("wolf", divers, f, 6f, out who)) return;
            Give(map, who.Position, "ComponentIndustrial", Rand.RangeInclusive(CrushMin, CrushMax));
            Say(map, f, who, "*crunch*", new Color(0.7f, 0.75f, 0.8f),
                "A wolffish with a face like an old dog's was biting the barnacles off a wreck beside " + who.LabelShort + " when it got its crushing teeth round the corner of a sealed tin box instead, and crushed it, and spat, and went back to the barnacles. The box had kept the sea out all these years. The parts inside were dry.");
        }
    }
}
