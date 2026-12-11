// THE LEVIATHAN'S GRUDGE, LONGER (round 1249). Killing the leviathan calf already brings its mother to the next dive
// on the leviathan's road (CesspitFish.Mother). Now the grudge lasts too: from the calf's death until the leviathan is
// killed or a season (Season ticks) has passed, every dive at layer Deep or below hears it singing far off, low and
// slow (OS_Pit_LeviathanFar, the whale song's clips played deep), now and then (every Every ticks, on a chance), and
// the colonists down there feel it: "it's looking for us" (OS_PitLeviathanGrudge, -4, refreshed while they are down).
// The first song of each dive comes with a message. Saved here: until when (grudgeUntil). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public class PitGrudge : GameComponent
    {
        public const string Mother = "Fish_Pit_Leviathan", Sound = "OS_Pit_LeviathanFar", Thought = "OS_PitLeviathanGrudge";
        public const int Season = 900000, Deep = 8, Every = 2500;
        public int grudgeUntil = -1;
        static readonly HashSet<int> toldMaps = new HashSet<int>();

        public PitGrudge(Game g) { }
        public static PitGrudge Get { get { return Current.Game == null ? null : Current.Game.GetComponent<PitGrudge>(); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref grudgeUntil, "osLeviathanGrudgeUntil", -1);
        }

        public static bool On()
        {
            PitGrudge g = Get;
            return g != null && g.grudgeUntil > Find.TickManager.TicksGame;
        }

        // from PitLog.Killed, when the colony kills the calf
        public static void Start()
        {
            PitGrudge g = Get;
            if (g != null) g.grudgeUntil = Find.TickManager.TicksGame + Season;
        }

        // from FishPawn.Kill: the leviathan is dead, and the grudge with it
        public static void Killed(FishPawn f)
        {
            PitGrudge g = Get;
            if (g == null || f == null || f.Fish == null || f.Fish.defName != Mother || !On()) return;
            g.grudgeUntil = -1;
            Messages.Message("The leviathan is dead. Nothing down there is looking for you any more.", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // from PitHunt, each layer, every 250 ticks
        public static void Tick(Map map)
        {
            if (Find.TickManager.TicksGame % Every >= 250) return;
            if (!On()) { toldMaps.Clear(); return; }
            if (CesspitLayers.DepthOf(map) < Deep) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (t == null || p.Dead || p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.RemoveMemoriesOfDef(t);
                p.needs.mood.thoughts.memories.TryGainMemory(t);
            }
            bool first = !toldMaps.Contains(map.uniqueID);
            if (!first && !Rand.Chance(0.25f)) return;
            Pawn who = ours.RandomElement();
            SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(Sound);
            if (s != null) s.PlayOneShot(new TargetInfo(who.Position, map));
            if (!first) return;
            toldMaps.Add(map.uniqueID);
            Messages.Message("Far off, below even this, something enormous is singing, low and slow. It is the leviathan, and it is looking for whoever killed its calf.", new LookTargets(who), MessageTypeDefOf.ThreatSmall, false);
        }
    }
}
