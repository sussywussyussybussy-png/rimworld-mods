// MOODS FROM THE DEEP (round 568). What divers see and what happens to them down there stays with them a while:
//  - seen (every 250 ticks, within 15 cells and in sight): the bowhead singing by day (good), the sea sparkling with
//    firefly squid or glimmer mayflies at night (good), something enormous (awe: the leviathan, the kraken, the colossal
//    squid, the sperm whale, the star siphonophore, the mourning whale, the megalodon, the unbottom gorgonopsid, the liopleurodon);
//  - giants fighting (PitHunt.Rivals): everyone within 25 cells when it starts;
//  - ambushed (PitAmbush.Strike, when stunned) and a lamprey drinking from them (PitLamprey) (bad).
//  - knowing the deep (round 570): once the pit log is half filled in, divers on a layer feel at home there.
// Memories, one of each at a time (stackLimit 1).
//  - looked over (round 1666): a thing seen needs a diver who is awake with their eyes working (Sees: awake, Sight at
//    least SightMin; so in Near, which the giants' fight, a rare one seen, the salt light and the rest use too, but not
//    the stockpot donkey's smell, eyes false), and the siren's song one who is awake and can hear (Hears: Hearing at
//    least HearMin); a deaf diver is not stopped by it. Anything of body size GiantSize or more counts as enormous too, not only the Giants
//    list (so the rare visitors since round 580: the leedsichthys, the titanichthys, the pledge whale, the egg mother
//    and the rest). A blind diver near something enormous feels it go by in the water instead
//    (OS_PitThought_FeltGiant, +3, two days). ErrorOnce 81238101.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitThoughts
    {
        public const float SeeRange = 15f, FightRange = 25f;
        public const float SightMin = 0.3f, HearMin = 0.2f, GiantSize = 3f;     // round 1666
        static readonly string[] Giants = { "Fish_Pit_Leviathan", "Fish_Pit_Kraken", "Fish_Pit_ColossalSquid", "Fish_Pit_SpermWhale", "Fish_Pit_StarWhale",
            "Fish_Pit_MourningWhale", "Fish_Pit_Megalodon", "Fish_Pit_UnbottomWyrm", "Fish_Pit_Liopleurodon",
            "Fish_Pit_BlueWhale", "Fish_Pit_LanternWhaleShark", "Fish_Pit_StellerSeaCow" };     // round 580: and three rare visitors
        public const float SongRange = 20f;           // the aurora siren's song carries, round corners too
        public const int ListenTicks = 240;
        static readonly string[] Sparkle = { "Fish_Pit_FireflySquid", "Fish_Pit_GlimmerSquid", "Fish_Pit_Earthshine" };

        public static void Give(Pawn p, string defName)
        {
            if (p == null || p.Dead || p.needs == null || p.needs.mood == null) return;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(defName);
            if (t != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        // a memory at a given stage (round 673, the star lamp)
        public static void Give(Pawn p, string defName, int stage)
        {
            if (p == null || p.Dead || p.needs == null || p.needs.mood == null) return;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(defName);
            if (t == null) return;
            Thought_Memory m = ThoughtMaker.MakeThought(t, Math.Max(0, Math.Min(stage, t.stages.Count - 1)));
            p.needs.mood.thoughts.memories.TryGainMemory(m);
        }

        public static void Near(Map map, IntVec3 at, float range, string defName)
        {
            Near(map, at, range, defName, true);
        }

        // eyes false: not a thing seen (the stockpot donkey's smell), so a blind or sleeping diver has it too
        public static void Near(Map map, IntVec3 at, float range, string defName, bool eyes)
        {
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
                if ((!eyes || Sees(ours[i])) && ours[i].Position.InHorDistOf(at, range) && GenSight.LineOfSight(ours[i].Position, at, map)) Give(ours[i], defName);
        }

        // round 1666: to see a thing, a diver has to be awake with their eyes working; to hear one, awake with their ears
        public static bool Sees(Pawn p)
        {
            return Can(p, PawnCapacityDefOf.Sight, SightMin);
        }

        public static bool Hears(Pawn p)
        {
            return Can(p, PawnCapacityDefOf.Hearing, HearMin);
        }

        static bool Can(Pawn p, PawnCapacityDef cap, float min)
        {
            if (p == null || p.Dead || !p.Awake()) return false;
            if (p.health == null || p.health.capacities == null || cap == null) return true;
            return p.health.capacities.GetLevel(cap) >= min;
        }

        // something enormous: on the list, or simply that big (round 1666)
        static bool Giant(FishPawn f, string n)
        {
            return Array.IndexOf(Giants, n) >= 0 || f.BodySize >= GiantSize;
        }

        // a blind diver near something enormous feels it go by in the water (round 1666)
        static void Felt(Map map, FishPawn f)
        {
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || !p.Awake() || Sees(p) || !p.Position.InHorDistOf(f.Position, SeeRange)) continue;
                Give(p, "OS_PitThought_FeltGiant");
            }
        }

        // THE AURORA SIREN SINGS (round 580): everyone within SongRange who has not heard it lately stops where they are
        // and listens a while, and is glad of it for a long time after.
        static void Song(Map map, FishPawn f)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_PitThought_SirenSong");
            if (t == null) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            Pawn first = null;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (!p.Position.InHorDistOf(f.Position, SongRange) || p.needs == null || p.needs.mood == null || !Hears(p)) continue;
                if (p.needs.mood.thoughts.memories.GetFirstMemoryOfDef(t) != null) continue;
                if (!p.Downed && !p.InMentalState && !p.Drafted) p.stances.stunner.StunFor(ListenTicks, f, false);
                Give(p, t.defName);
                if (first == null) first = p;
            }
            if (first != null)
                Messages.Message(first.LabelShort + " stops to listen: the aurora siren is singing, a high slow song with no end.", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE LOOKING-GLASS AROWANA (round 589; since redesign 86, was the looking-glass ray): a diver in sight of it sees their own face looking back, and it depends on the face
        static void Mirror(Map map, FishPawn f)
        {
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (!Sees(p) || !p.Position.InHorDistOf(f.Position, SeeRange) || !GenSight.LineOfSight(p.Position, f.Position, map)) continue;
                float beauty = p.GetStatValue(StatDefOf.PawnBeauty);
                Give(p, beauty >= 0f ? "OS_PitThought_MirrorGood" : "OS_PitThought_MirrorBad");
            }
        }

        // every 250 ticks on a cesspit layer, from PitHunt
        public static void Tick(Map map)
        {
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            // half the pit log filled in: divers who know the deep feel it (round 570)
            if (Find.TickManager.TicksGame % 2500 < 250 && CesspitLayers.DepthOf(map) >= 1)
            {
                PitLog log = PitLog.Get;
                if (log != null)
                {
                    List<string> every = PitLog.AllCreatures();
                    int seen = 0;
                    for (int i = 0; i < every.Count; i++) if (log.Seen(every[i])) seen++;
                    if (every.Count > 0 && seen * 2 >= every.Count)
                        for (int i = 0; i < ours.Count; i++) Give(ours[i], "OS_PitThought_KnowsDeep");
                }
            }
            bool night = PitBiomes.NightNow();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            // the beating heart (round 587): the floor beats, and it gets to people; unless the pacemaker jelly is in,
            // and then the beat is slow and steady and it is the calmest place in the pit
            CesspitDive dive = CesspitDive.Get;
            if (Find.TickManager.TicksGame % 2500 < 250 && dive != null && dive.layer == map && dive.biome == "Heart")
            {
                bool calm = false;
                for (int i = 0; i < all.Count && !calm; i++)
                {
                    FishPawn pm = all[i] as FishPawn;
                    if (pm != null && !pm.Dead && pm.Fish != null && pm.Fish.defName == "Fish_Pit_PacemakerJelly") calm = true;
                }
                for (int i = 0; i < ours.Count; i++) Give(ours[i], calm ? "OS_PitThought_HeartCalm" : "OS_PitThought_FloorBeats");
            }
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || !f.Spawned || f.Fish == null || PitAmbush.Hidden(f)) continue;
                string n = f.Fish.defName, thought = null;
                if (n == "Fish_Pit_AuroraSiren") { Song(map, f); continue; }
                if (n == "Fish_Pit_LookingGlassRay") { Mirror(map, f); continue; }
                if (n == "Fish_Pit_Bowhead" && !night) thought = "OS_PitThought_WhaleSong";
                else if (night && Array.IndexOf(Sparkle, n) >= 0) thought = "OS_PitThought_SeaSparkle";
                else if (n == "Fish_Pit_DriftingEye") thought = "OS_PitThought_Watched";
                else if (Giant(f, n))
                {
                    thought = "OS_PitThought_SawGiant";
                    try { Felt(map, f); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] felt something enormous: " + e, 81238101); }
                }
                if (thought == null) continue;
                Near(map, f.Position, SeeRange, thought);
            }
        }
    }
}
