// SPECIES EVENTS, XLI (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first forty sets (PitSpeciesEvents.cs, II to XL): rare, seen at most once a dive, and only while
// a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. Three are for the
// tar pits' day creatures and two for the lava gardens', which had none of their own (the tar croc's ambush, the pitch
// lamprey's latch and the lava creatures' glow are elsewhere).
//
//  - THE DRY BEETLE (the tar beetle, by day): a tar beetle within four cells of a diver, one check in six: it rows up
//    out of a tar pool with a silver bubble of air held under its wing cases and not a speck of tar on it. The diver
//    sees how it is done, and it is a thing worth knowing for anyone who seals a hull or a cask (Crafting, BeetleXp).
//  - THE CONCH'S ROAD (the pitch conch, by day): a pitch conch within three cells of a diver, one check in six: the
//    diver follows the skin its slime leaves on the tar, which dries hard, and walks out on it. Any tar they are stuck
//    in or tarred with comes off them (OS_PitTarStuck, OS_PitTarred, OS_PitTarSinking); if there was none, they are
//    pleased with themselves all the same (OS_PitThought_ConchPath, +1, a day). A message.
//  - THE SALMON'S DIG (the spike salmon, by day): a spike salmon within five cells of a diver, one check in eight: it
//    digs its redd in the gravel by the tar with its tusks, and turns up a few coins somebody lost there, black with
//    tar (SalmonSilverMin to SalmonSilverMax silver, where it dug). A message.
//  - THE GLASS RAY (the obsidian ray, by night): an obsidian ray within four cells of a diver, not hunting them, one
//    check in six: it glides over them so low that the cracks in its back light their faceplate orange, and goes on
//    (OS_PitThought_GlassRay, +3, a day). A message.
//  - THE PUMICE RISE (the pumice fish, by day): a pumice fish within four cells of a diver, one check in six: the
//    fish over a crack all puff up at once in the heat and rise on it like stones floating, and come down again
//    further on (OS_PitThought_PumiceRise, +2, a day). A message.
//
// ErrorOnce 81241448 (81241449 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXLI
    {
        public const string Beetle = "Fish_Pit_TarBeetle", Conch = "Fish_Pit_PitchConch", Salmon = "Fish_Pit_SpikeSalmon",
            Ray = "Fish_Pit_ObsidianRay", Pumice = "Fish_Pit_PumiceFish";
        public const string ConchThought = "OS_PitThought_ConchPath", RayThought = "OS_PitThought_GlassRay", PumiceThought = "OS_PitThought_PumiceRise";
        public static readonly string[] TarHediffs = { "OS_PitTarStuck", "OS_PitTarred", "OS_PitTarSinking" };
        public const float BeetleXp = 500f;
        public const int SalmonSilverMin = 8, SalmonSilverMax = 20;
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
            FishPawn beetle = null, conch = null, salmon = null, ray = null, pumice = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Beetle) { if (beetle == null || Nearest(divers, f) < Nearest(divers, beetle)) beetle = f; }
                else if (d == Conch) { if (conch == null || Nearest(divers, f) < Nearest(divers, conch)) conch = f; }
                else if (d == Salmon) { if (salmon == null || Nearest(divers, f) < Nearest(divers, salmon)) salmon = f; }
                else if (d == Ray) { if (ray == null || Nearest(divers, f) < Nearest(divers, ray)) ray = f; }
                else if (d == Pumice) { if (pumice == null || Nearest(divers, f) < Nearest(divers, pumice)) pumice = f; }
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (beetle != null && day) DryBeetle(map, beetle, divers);
                if (conch != null && day) ConchRoad(map, conch, divers);
                if (salmon != null && day) SalmonDig(map, salmon, divers);
                if (ray != null && !day) GlassRay(map, ray, divers);
                if (pumice != null && day) PumiceRise(map, pumice, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XLI): " + e, 81241448); }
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

        // ---- the dry beetle
        static void DryBeetle(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("beetle")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("beetle");
            if (who.skills != null) who.skills.Learn(SkillDefOf.Crafting, BeetleXp, false, false);
            MoteMaker.ThrowText(f.DrawPos, map, "*not a speck on it*", new Color(0.8f, 0.85f, 0.95f), 3.5f);
            Messages.Message("A tar beetle rowed up out of a tar pool by " + who.LabelShort + " with a silver bubble of air held under its wing cases, and climbed out onto the bank without a speck of tar on it: its back is waxed, and the tar slides off. " + who.LabelShort + " has sealed casks that leaked worse than that beetle, and has an idea now about how to do it.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the conch's road
        static void ConchRoad(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("conch")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("conch");
            bool freed = false;
            if (who.health != null)
                foreach (string h in TarHediffs)
                {
                    HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(h);
                    if (hd == null) continue;
                    Hediff got = who.health.hediffSet.GetFirstHediffOfDef(hd);
                    if (got != null) { who.health.RemoveHediff(got); freed = true; }
                }
            if (!freed) Remember(who, ConchThought);
            MoteMaker.ThrowText(who.DrawPos, map, freed ? "*out of the tar*" : "*the conch's road*", new Color(1f, 0.6f, 0.25f), 3.5f);
            Messages.Message(freed
                ? who.LabelShort + " was fast in the tar when a pitch conch slid by on its orange foot, leaving a skin of slime behind it that dried hard on the tar as they watched. They got a knee on it, then a boot, and walked out along the snail's road, and the tar let go of them."
                : who.LabelShort + " followed a pitch conch across the tar on the skin its slime leaves behind it, which dries hard as card, and got over a pool that would have had them to the knee, step by careful step behind a snail.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the salmon's dig
        static void SalmonDig(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("salmon")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("salmon");
            Thing coins = ThingMaker.MakeThing(ThingDefOf.Silver);
            coins.stackCount = Rand.RangeInclusive(SalmonSilverMin, SalmonSilverMax);
            GenPlace.TryPlaceThing(coins, f.Position, map, ThingPlaceMode.Near);
            for (int k = 0; k < 5; k++) FleckMaker.ThrowDustPuff(f.DrawPos + new Vector3(Rand.Range(-1f, 1f), 0f, Rand.Range(-1f, 1f)), map, 0.9f);
            MoteMaker.ThrowText(f.DrawPos, map, "*coins in the gravel*", new Color(0.85f, 0.85f, 0.85f), 3.5f);
            Messages.Message("A spike salmon dug its redd in the gravel by the tar with its tusks, throwing the stones aside, and turned up " + coins.stackCount + " silver coins somebody lost there long ago, black with tar. It does not want them. " + who.LabelShort + " does.",
                new LookTargets(coins), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the glass ray
        static void GlassRay(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("ray")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            if (f.CurJob != null && f.CurJob.targetA.Thing == who) return;      // not while it is hunting them
            seen.Add("ray");
            Remember(who, RayThought);
            FleckMaker.ThrowHeatGlow(who.Position, map, 1.4f);
            MoteMaker.ThrowText(who.DrawPos + new Vector3(0f, 0f, 1f), map, "*lit orange*", new Color(1f, 0.5f, 0.2f), 3.5f);
            Messages.Message("An obsidian ray came over " + who.LabelShort + " in the dark so low they could have touched it, a black glass wing with the cracks in its back glowing, and lit their faceplate orange from a hand away, and its tail went by, and it went on without a look at them.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the pumice rise
        static void PumiceRise(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("pumice")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("pumice");
            Remember(who, PumiceThought);
            for (int k = 0; k < 6; k++) FleckMaker.ThrowDustPuff(f.DrawPos + new Vector3(Rand.Range(-1.5f, 1.5f), 0f, Rand.Range(0f, 2f)), map, 0.8f);
            MoteMaker.ThrowText(f.DrawPos, map, "*stones floating*", new Color(0.8f, 0.78f, 0.74f), 3.5f);
            Messages.Message("The pumice fish over a hot crack by " + who.LabelShort + " all puffed up at once in the heat and rose on it, a dozen round grey stones going up through the water, and drifted, and came down again further on, as if nothing had happened.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
