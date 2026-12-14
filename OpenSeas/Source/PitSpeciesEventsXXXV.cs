// SPECIES EVENTS, XXXV (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first thirty-four sets (PitSpeciesEvents.cs, II to XXXIV): rare, seen at most once a dive, and
// only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These
// four are for creatures of the drowned garden, the first place a diver comes to, which had none of its own yet.
//
//  - THE SPARK SHOW (the firefly squid, the garden by night): five firefly squid or more on the layer and one within six
//    cells of a diver, one check in six: every one of them lights at once, and the light goes out across the garden in
//    a ring from the diver like a dropped stone's (OS_PitThought_SparkShow, +4, a day). A message.
//  - A BED FOR THE NIGHT (the sleepy grouper, the garden by night): a grouper within three cells of a diver who is
//    tired (rest under half), one check in six: the diver leans on its warm flank for a moment and wakes rested, and
//    the grouper never woke (rest +0.25). A message.
//  - THE STROKE (the velvet ray, the garden by day): a velvet ray within two cells of a diver, one check in six: the
//    diver runs a hand down its back the way you would a cat's, and it lifts into the hand, and likes it (joy +0.2;
//    animals 300). A message.
//  - THE SPRITES' HOARD (the weed sprite, the garden by day): three weed sprites or more within eight cells of a diver,
//    one check in eight: the flock leads them into a hollow in the weed where somebody's lost things have been
//    gathered: silver 10-30, and one time in two a little herbal medicine. A message.
//
// ErrorOnce 81241394 (81241395 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXXV
    {
        public const string Firefly = "Fish_Pit_FireflySquid", Grouper = "Fish_Pit_SleepyGrouper", Velvet = "Fish_Pit_VelvetRay", Sprite = "Fish_Pit_WeedSprite";
        public const string ShowThought = "OS_PitThought_SparkShow";
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 2100; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn fly = null, grouper = null, velvet = null, sprite = null;
            int flies = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Firefly) { flies++; if (fly == null || Nearest(divers, f) < Nearest(divers, fly)) fly = f; }
                else if (d == Grouper) { if (grouper == null || Nearest(divers, f) < Nearest(divers, grouper)) grouper = f; }
                else if (d == Velvet) { if (velvet == null || Nearest(divers, f) < Nearest(divers, velvet)) velvet = f; }
                else if (d == Sprite) { if (sprite == null || Nearest(divers, f) < Nearest(divers, sprite)) sprite = f; }
            }
            try
            {
                if (fly != null && flies >= 5) SparkShow(map, fly, divers);
                if (grouper != null) Bed(map, grouper, divers);
                if (velvet != null) Stroke(map, velvet, divers);
                if (sprite != null) Hoard(map, sprite, divers, all);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXXV): " + e, 81241394); }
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


        // ---- the spark show
        static void SparkShow(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("sparks")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("sparks");
            Remember(who, ShowThought);
            for (int k = 0; k < 6; k++)
            {
                Vector3 at = who.DrawPos + Quaternion.Euler(0f, k * 60f, 0f) * new Vector3(3f, 0f, 0f);
                if (at.ToIntVec3().InBounds(map)) MoteMaker.ThrowText(at, map, "*", new Color(0.45f, 0.75f, 1f), 2.5f);
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*all at once*", new Color(0.45f, 0.75f, 1f), 3.5f);
            Messages.Message("Every firefly squid in the drowned garden lit at once, blue, and the light went out from " + who.LabelShort + " across the weed beds in a ring like the ring round a dropped stone, to the walls and back. Then it went dark, and then, one by one, they lit again.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- a bed for the night
        static void Bed(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("grouper")) return;
            Pawn who = null;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || p.needs == null || p.needs.rest == null || p.needs.rest.CurLevel >= 0.5f) continue;
                if ((p.Position - f.Position).LengthHorizontal <= 3f) { who = p; break; }
            }
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("grouper");
            who.needs.rest.CurLevel = Mathf.Min(who.needs.rest.MaxLevel, who.needs.rest.CurLevel + 0.25f);
            MoteMaker.ThrowText(f.DrawPos, map, "*zzz*", new Color(0.75f, 0.8f, 0.95f), 3.5f);
            Messages.Message(who.LabelShort + ", dead tired, leant for a moment on the flank of a sleeping grouper as big as a bed, and it was warm, and its breathing was slow; and they woke a while later rested, and the grouper had never woken at all.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the stroke
        static void Stroke(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("velvet")) return;
            Pawn who = Near(divers, f.Position, 2f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("velvet");
            if (who.needs != null && who.needs.joy != null) who.needs.joy.GainJoy(0.2f, JoyKindDefOf.Meditative);
            if (who.skills != null) who.skills.Learn(SkillDefOf.Animals, 300f);
            MoteMaker.ThrowText(f.DrawPos, map, "*purr*", new Color(0.8f, 0.6f, 0.85f), 3.5f);
            Messages.Message(who.LabelShort + " ran a hand down the back of a velvet ray lying in the weed, the way you would stroke a cat, and it lifted into the hand, and when they took it away it came after it for more.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the sprites' hoard
        static void Hoard(Map map, FishPawn f, List<Pawn> divers, IReadOnlyList<Pawn> all)
        {
            if (seen.Contains("sprites")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null) return;
            int n = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn g = all[i] as FishPawn;
                if (Wild(g) && !g.Downed && g.Fish.defName == Sprite && (g.Position - who.Position).LengthHorizontal <= 8f) n++;
            }
            if (n < 3 || !Rand.Chance(1f / 8f)) return;
            seen.Add("sprites");
            IntVec3 at = who.Position;
            Vector3 dir = f.DrawPos - who.DrawPos; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = new Vector3(0f, 0f, 1f);
            dir.Normalize();
            for (int k = 6; k >= 2; k--)
            {
                IntVec3 c = (who.DrawPos + dir * k).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map) && who.CanReach(c, Verse.AI.PathEndMode.OnCell, Danger.Some)) { at = c; break; }
            }
            Drop(map, ThingDefOf.Silver, Rand.RangeInclusive(10, 30), at);
            if (Rand.Chance(0.5f)) Drop(map, ThingDefOf.MedicineHerbal, 1, at);
            MoteMaker.ThrowText(f.DrawPos, map, "*this way*", new Color(0.6f, 0.9f, 0.5f), 3.5f);
            Messages.Message("A flock of weed sprites went round and round " + who.LabelShort + " and then off into the weed, and back, and off, until they followed; and in a hollow under the weed was everything the sprites had found and kept, laid out in a ring: coins, mostly.",
                new LookTargets(new TargetInfo(at, map)), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
