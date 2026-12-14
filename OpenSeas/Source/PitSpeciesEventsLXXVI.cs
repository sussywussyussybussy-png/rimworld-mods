// SPECIES EVENTS, LXXVI (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LXXV): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for the
// four night creatures of stratum life LXXVII and four older night creatures of the same strata that never had an event
// of their own (the moon snail, the nightlight snail, the inkwell snail, the mirror carp), all in the evening (seven to
// eleven), when the lights in those rooms come up.
//
//  - THE SHOOTING STAR (the starchart cuttle, the drowned observatory): one within six cells of a diver, one check in
//    six: a shooting star goes right across its skin from fin to fin, and the diver wishes on it
//    (OS_PitThought_ShootingStar, +4, a day).
//  - THE COT (the swaddle ray, the drowned nursery): one within six cells of a diver, one check in six: it wraps the
//    diver and one of the cradles rocks them, as the nurses rocked the babies (comfort +Cot).
//  - THE PARCEL (the letter pilot, the sea's post office): one within six cells of a diver, one check in six: it brings a
//    parcel wrapped in oilskin addressed to whoever needs it, and inside is medicine (a pack of medicine).
//  - THE PRIZE (the toffee urchin, the drowned fairground): one within six cells of a diver, one check in six: it rolls
//    into a hoopla ring and the stall's shelf lets go a prize at the diver's feet (jade, PrizeMin to PrizeMax).
//  - THE FULL MOON (the moon snail, the drowned observatory): one within six cells of a diver, one check in six: its
//    shell waxes full while the diver watches, a whole moon under the sea (OS_PitThought_FullMoonShell, +3, a day).
//  - THE PEARL (the nightlight snail, the drowned nursery): one within six cells of a diver, one check in six: the
//    glowing oyster on the cradle rail opens and lets fall a pearl into the diver's hand (a sea pearl).
//  - THE COPPERPLATE (the inkwell snail, the sea's post office): one within six cells of a diver, one check in six: its
//    quill crown writes the diver's name across the desk in a perfect copperplate, and they learn how from watching
//    (Artistic, HandXp).
//  - THE HALL OF MIRRORS (the mirror carp, the drowned fairground): one within six cells of a diver, one check in six: a
//    dozen of them turn at once and the diver sees themselves in all of them, tall and short and wide, and laughs out
//    loud (joy +Laugh).
//
// ErrorOnce 81241769 (81241770 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLXXVI
    {
        public const string Cuttle = "Fish_Pit_StarchartCuttle", Ray = "Fish_Pit_SwaddleRay", Pilot = "Fish_Pit_LetterPilot", Urchin = "Fish_Pit_ToffeeUrchin",
            Moon = "Fish_Pit_MoonSnail", Nightlight = "Fish_Pit_NightlightSnail", Inkwell = "Fish_Pit_InkwellSnail", Carp = "Fish_Pit_MirrorCarp";
        public const string StarThought = "OS_PitThought_ShootingStar", MoonThought = "OS_PitThought_FullMoonShell";
        public const float Cot = 0.3f, HandXp = 300f, Laugh = 0.3f;
        public const int PrizeMin = 3, PrizeMax = 6;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1720; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < 19 || hour >= 23) return;                                                    // all of these in the evening, seven to eleven
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Cuttle, Ray, Pilot, Urchin, Moon, Nightlight, Inkwell, Carp };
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
                if (best[0] != null) ShootingStar(map, best[0], divers);
                if (best[1] != null) Rocked(map, best[1], divers);
                if (best[2] != null) Parcel(map, best[2], divers);
                if (best[3] != null) Prize(map, best[3], divers);
                if (best[4] != null) FullMoon(map, best[4], divers);
                if (best[5] != null) Pearl(map, best[5], divers);
                if (best[6] != null) Copperplate(map, best[6], divers);
                if (best[7] != null) Mirrors(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LXXVI): " + e, 81241769); }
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

        static void ShootingStar(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("starchartcuttle", divers, f, 6f, out who)) return;
            Remember(who, StarThought);
            Say(map, f, who, "*a shooting star*", new Color(0.75f, 0.85f, 1f),
                "Across a starchart cuttle's skin, as " + who.LabelShort + " watched the constellations turning on it, a shooting star went right over from one fin to the other and was gone, and " + who.LabelShort + " made a wish on it before they could think not to, the way you do. They have not said what for.");
        }

        static void Rocked(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("swaddleray", divers, f, 6f, out who)) return;
            if (who.needs != null && who.needs.comfort != null) who.needs.comfort.CurLevel = Mathf.Min(1f, who.needs.comfort.CurLevel + Cot);
            Say(map, f, who, "*rock-a-bye*", new Color(0.75f, 0.85f, 1f),
                "A swaddle ray wrapped " + who.LabelShort + " up snug where they leant on one of the drowned cradles, and the cradle began to rock, slow, the way the nurses rocked them here, under the painted ducks and boats, with the little wooden fish of its mobile turning overhead. It was the most comfortable " + who.LabelShort + " had been in years.");
        }

        static void Parcel(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("letterpilot", divers, f, 6f, out who)) return;
            Give(map, who.Position, "MedicineIndustrial", 1);
            Say(map, f, who, "*a parcel*", new Color(0.95f, 0.85f, 0.7f),
                "A letter pilot came out of the parcel office pushing something in front of it, a parcel wrapped in oilskin and tied with string, and left it at " + who.LabelShort + "'s feet. The label said: to whoever needs it. Inside, dry, a pack of medicine, the kind people used to send to sailors.");
        }

        static void Prize(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("toffeeurchin", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Jade", Rand.RangeInclusive(PrizeMin, PrizeMax));
            Say(map, f, who, "*winner!*", new Color(0.95f, 0.45f, 0.35f),
                "A toffee urchin rolled across the fairground and dropped neatly into one of the hoopla rings on the stall's cloth, and somewhere the steam organ played its three notes, and the shelf behind let go its prize at " + who.LabelShort + "'s feet: a little green jade elephant, and two more behind it.");
        }

        static void FullMoon(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("moonsnail", divers, f, 6f, out who)) return;
            Remember(who, MoonThought);
            Say(map, f, who, "*a full moon*", new Color(0.95f, 0.95f, 0.85f),
                "A moon snail's shell, a thin pale sickle of light when " + who.LabelShort + " first saw it, waxed as they watched, half and then gibbous and then full, a whole round moon lying on the observatory floor among the brass telescopes all pointed down at it, and they understood at last what the astronomers had been looking at.");
        }

        static void Pearl(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("nightlightsnail", divers, f, 6f, out who)) return;
            Give(map, who.Position, "OS_SeaPearl", 1);
            Say(map, f, who, "*a pearl*", new Color(1f, 0.75f, 0.45f),
                "The nightlight oyster on the cradle rail by " + who.LabelShort + " opened its glowing shell, slowly, the way a child opens a hand to show you something, and let fall a pearl, warm orange in its light, and closed again. Somebody's baby must have been given it once, to hold.");
        }

        static void Copperplate(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("inkwellsnail", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Artistic, HandXp);
            Say(map, f, who, "*copperplate*", new Color(0.7f, 0.75f, 0.95f),
                "An inkwell snail put out its quill crown on the post office desk and wrote, in a perfect looping copperplate, every stroke thick going down and thin coming up, " + who.LabelShort + "'s own name; and " + who.LabelShort + ", watching it, saw how the hand was made, and could make it.");
        }

        static void Mirrors(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("mirrorcarp", divers, f, 6f, out who)) return;
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + Laugh);
            Say(map, f, who, "*ha!*", new Color(0.85f, 0.9f, 1f),
                "A dozen mirror carp hanging by the fairground's stalls all turned at once, and " + who.LabelShort + " saw themselves in every one of them, tall and thin in one, short and wide in the next, upside down in another, like a hall of mirrors, and laughed out loud into their helmet, and could not stop.");
        }
    }
}
