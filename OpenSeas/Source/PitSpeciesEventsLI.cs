// SPECIES EVENTS, LI (14 Dec). More things that happen in the cesspit because of one kind of creature and no other, the
// same way as the first fifty sets (PitSpeciesEvents.cs, II to L): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. Two for the mirror
// floor, two for the fossil bed, and one each for the lava gardens, the ship graveyard and the hollow moon, all of
// them layers where too few of the creatures had anything of their own.
//
//  - THE PAIR (the twinfish, by day): a twinfish within eight cells of a diver, one check in six: a pair swims either
//    side of them, turning as one, each the other's reflection, and the diver thinks of the one they love
//    (OS_PitThought_TwinfishPair, +2, a day); if their lover is on the layer too, they think of them as well. A message.
//  - THE RISING (the reflection, by night): a reflection within two cells of a diver, one check in eight: the mirror
//    under their feet opens and it rises under them, mostly mouth, and bites (RiseBite) before it sinks back. A message.
//  - THE SKETCH (the Tully monster, by day): a Tully monster within six cells of a diver, one check in six: the diver
//    sees alive the thing they had only ever seen in the stone of the fossil bed, and draws it on their slate while it
//    lasts (Intellectual, SketchXp). A message.
//  - THE OPEN MOUTH (the leedsichthys, by night): a leedsichthys within twelve cells of a diver, one check in eight: the
//    biggest fish there has ever been drifts over them with its mouth open on the dark, the size of a door, and they
//    lie still under it until it has gone (OS_PitThought_UnderTheGiant, +4, a day). A message.
//  - THE SNEEZE (the marine iguana, by day): a marine iguana within six cells of a diver, one check in six: it sneezes
//    the salt of the weed out of its nose all over them, and they laugh (joy +SneezeJoy), and scrape a little salt off
//    the warm rock where it has been doing it for years (OS_SeaSalt, SneezeSalt). A message.
//  - THE TANGLE (the ghost net, by night): a ghost net within three cells of a diver, one check in eight: it drifts onto
//    them and wraps them up (a stun of TangleStun), and when they have cut themselves free they keep the old net it had
//    wound round itself, good cord yet (Cloth, TangleCloth). A message.
//  - THE LEAN (the dust bear, by day): a dust bear within six cells of a diver, one check in six: it ambles up out of
//    the moon's dust and leans its whole weight against them like a sheep at a gate, and will not be moved, and they
//    learn something about animals from it (Animals, LeanXp). A message.
//
// ErrorOnce 81241553 (81241554 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLI
    {
        public const string Twin = "Fish_Pit_Twinfish", Rising = "Fish_Pit_Reflection", Tully = "Fish_Pit_TullyMonster",
            Giant = "Fish_Pit_Leedsichthys", Iguana = "Fish_Pit_MarineIguana", Net = "Fish_Pit_GhostNet", Bear = "Fish_Pit_DustBear";
        public const string TwinThought = "OS_PitThought_TwinfishPair", GiantThought = "OS_PitThought_UnderTheGiant";
        public const float SketchXp = 260f, SneezeJoy = 0.15f, LeanXp = 240f;
        public const int RiseBite = 5, SneezeSalt = 4, TangleStun = 240, TangleCloth = 8;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 2100; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn twin = null, rising = null, tully = null, giant = null, iguana = null, net = null, bear = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Twin) { if (twin == null || Nearest(divers, f) < Nearest(divers, twin)) twin = f; }
                else if (d == Rising) { if (rising == null || Nearest(divers, f) < Nearest(divers, rising)) rising = f; }
                else if (d == Tully) { if (tully == null || Nearest(divers, f) < Nearest(divers, tully)) tully = f; }
                else if (d == Giant) { if (giant == null || Nearest(divers, f) < Nearest(divers, giant)) giant = f; }
                else if (d == Iguana) { if (iguana == null || Nearest(divers, f) < Nearest(divers, iguana)) iguana = f; }
                else if (d == Net) { if (net == null || Nearest(divers, f) < Nearest(divers, net)) net = f; }
                else if (d == Bear) { if (bear == null || Nearest(divers, f) < Nearest(divers, bear)) bear = f; }
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (twin != null && day) Pair(map, twin, divers);
                if (rising != null && !day) Rise(map, rising, divers);
                if (tully != null && day) Sketch(map, tully, divers);
                if (giant != null && !day) OpenMouth(map, giant, divers);
                if (iguana != null && day) Sneeze(map, iguana, divers);
                if (net != null && !day) Tangle(map, net, divers);
                if (bear != null && day) Lean(map, bear, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LI): " + e, 81241553); }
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

        // ---- the pair
        static void Pair(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("twin")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("twin");
            Remember(who, TwinThought);
            Pawn love = LovePartnerRelationUtility.ExistingLovePartner(who, false);
            bool here = love != null && love.Spawned && love.Map == map && !love.Dead;
            if (here) Remember(love, TwinThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*two as one*", new Color(0.85f, 0.9f, 1f), 3.5f);
            Messages.Message("A pair of twinfish swam up either side of " + who.LabelShort + " on the mirror floor, silver and the same above and below, and turned when they turned and stopped when they stopped, each the other's reflection exactly, and " + who.LabelShort + " found they were thinking of " + (love != null ? love.LabelShort + (here ? ", who was on the layer too, and went to find them" : "") : "somebody") + ".",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the rising
        static void Rise(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("rising")) return;
            Pawn who = Near(divers, f.Position, 2f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("rising");
            who.TakeDamage(new DamageInfo(DamageDefOf.Bite, RiseBite, 0f, -1f, f));
            MoteMaker.ThrowText(who.DrawPos, map, "*CHOMP*", new Color(0.85f, 0.88f, 0.95f), 3.5f);
            Messages.Message("In the dark the mirror floor under " + who.LabelShort + "'s feet was not the floor: it was the silver back of a reflection, buried with only its eyes showing, and it rose under them all mouth and bit, and sank back into the mirror before they could see where it went.",
                new LookTargets(who), MessageTypeDefOf.NegativeEvent, false);
        }

        // ---- the sketch
        static void Sketch(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("tully")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("tully");
            Learn(who, SkillDefOf.Intellectual, SketchXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*it's real*", new Color(0.9f, 0.8f, 0.6f), 3.5f);
            Messages.Message(who.LabelShort + " has seen a Tully monster alive: the soft segmented thing with the little toothed claw on the end of its trunk and an eye at each end of the bar across its back, that they had only ever seen pressed flat in the stone of the fossil bed. They drew it on their slate as fast as they could, every segment, while it lasted, and know now which way round it goes.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the open mouth
        static void OpenMouth(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("giant")) return;
            Pawn who = Near(divers, f.Position, 12f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("giant");
            Remember(who, GiantThought);
            MoteMaker.ThrowText(who.DrawPos, map, "*...*", new Color(0.85f, 0.85f, 0.8f), 3.5f);
            Messages.Message("Over the fossil bed in the dark the leedsichthys came over " + who.LabelShort + ", the biggest fish there has ever been, pale and slow, its mouth open on the dark as wide as a door and the gill rakers inside it like the pipes of an organ. " + who.LabelShort + " lay quite still on the bones under it and watched it go over, and over, and over, until it had gone.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the sneeze
        static void Sneeze(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("iguana")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("iguana");
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + SneezeJoy);
            Give(map, who.Position, "OS_SeaSalt", SneezeSalt);
            MoteMaker.ThrowText(f.DrawPos, map, "*PFFT*", new Color(0.95f, 0.95f, 0.9f), 3.5f);
            Messages.Message("A marine iguana basking on the warm rock of the lava gardens looked " + who.LabelShort + " in the eye and sneezed, hard, and the salt of all the weed it had eaten came out of its nose in a white spray all over them. " + who.LabelShort + " laughed until they had to sit down, and scraped a little of the salt off the rock where it has been doing it for years.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the tangle
        static void Tangle(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("net")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("net");
            if (who.stances != null && who.stances.stunner != null) who.stances.stunner.StunFor(TangleStun, null, false, true);
            Give(map, who.Position, "Cloth", TangleCloth);
            MoteMaker.ThrowText(who.DrawPos, map, "*tangled*", new Color(0.6f, 0.75f, 0.65f), 3.5f);
            Messages.Message("In the dark of the ship graveyard a ghost net drifted onto " + who.LabelShort + " and wrapped them up, grey-green and stinging faintly, and the old fishing net it had wound itself round over the years came with it. By the time they had cut themselves free they had a good length of the net, and it is sound cord yet.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the lean
        static void Lean(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("bear")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("bear");
            Learn(who, SkillDefOf.Animals, LeanXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*lean*", new Color(0.85f, 0.85f, 0.9f), 3.5f);
            Messages.Message("A dust bear ambled up out of the hollow moon's dust, all eight legs going, and leaned its whole weight against " + who.LabelShort + " like a sheep against a gate, and would not be moved, and breathed through its round mouth, and after a while " + who.LabelShort + " stopped trying and scratched it behind the gills. They have learnt something about animals.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
