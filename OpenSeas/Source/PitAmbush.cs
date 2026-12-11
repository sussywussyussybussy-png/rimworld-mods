// AMBUSHERS (round 560). Some of the cesspit's hunters are not seen until they strike: the reflection lies flat as the
// mirror floor, the plinth octopus stands still on a plinth as a statue, the shelf moray waits behind the drowned
// library's books, and the dragonfish watches by a red light nothing else can see.
//
//  - HIDDEN. While one of them is calm (wild, not hunting, not hurt), it carries OS_PitAmbush, a hediff with the game's
//    own invisibility comp (visibleToPlayer false): it is not drawn, it cannot be targeted, and the Pit Log does not
//    count it as seen. The reflection and the plinth octopus (a plinth baboon since redesign 72) also keep still.
//  - THE STRIKE. When it sees a diver (PitHunt.Watch, its short Sight) it comes out of hiding. The reflection, the
//    plinth octopus and the shelf moray are on the diver before the diver knows it: a moment's stun, "Ambush!".
//  - A FEELING (round 561). The first time a diver comes within 10 cells of a hidden one, in sight of it, they get a
//    vague word of it ("one of the statues is not a statue"), once per ambusher, so a careful player can pull back.
//  - MORE (round 561): the tar croc lies in the tar pits as a log; the mimic octopus, harmless, lies as a stone and
//    only shows itself when a diver comes right up to it (2.5 cells), then swims off and stays seen a while.
//  - The bobbit worm (round 562) waits buried in the blazing reef's sand at night, still, its feelers up like weed.
//  - KNOWN (round 561). If the Pit Log already has the creature, the diver knows what to look for: no stun.
//  - THE LAMP (round 1238). A diver carrying a lit diver's lamp (PitDiverLamp) gets the feeling at 14 cells, not 10,
//    and is not stunned when one strikes: the lamp caught it moving. So is one who ate the caught-off-guard stew in
//    the last day (OS_PitKeenEyed, round 1241).
//  - REVEALED for good once it is hunting, hurt, downed or dead (FishPawn.PostApplyDamage and Kill call Reveal).
//  - Round 1147: the gargoyle ray, caught on the sunken city's roofs by daylight, sits there as a carving, still and
//    unseen, until a diver comes within three cells: then it opens its eyes and glides off (by night it is seen, and
//    hunts as it always did). The glass octopus is all but invisible: unseen while calm, it shows itself only when a
//    diver comes right up to it (2.5 cells), and slips back into the sponges.
//  - Round 1256, more things that are not what they seem: the sponge hermit (the sponge cathedral's rare visitor) sits
//    among the sponges as one, unseen, until a diver comes right up to it, then gets up on its legs and walks off; and
//    by day the fossil bed may have a dunkleosteus asleep among the slabs (half its dives; it hunts under the ice at
//    night, and sleeps where it likes), unseen and still, a slab that breathes. A diver who comes within three cells
//    wakes it: it is on them at once (an ambush, stunned as by the others, unless the Pit Log knows it, a lamp or the
//    stew, or a teacher halves it), and hunts for a while.
//
// Only in the cesspit. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitAmbush
    {
        public static readonly string[] Ambushers = { "Fish_Pit_Reflection", "Fish_Pit_PlinthOctopus", "Fish_Pit_ShelfMoray", "Fish_Pit_Dragonfish", "Fish_Pit_TarCroc", "Fish_Pit_MimicOctopus", "Fish_Pit_BobbitWorm",
            "Fish_Pit_GargoyleRay", "Fish_Pit_GlassOctopus",      // round 1147
            "Fish_Pit_SpongeHermit" };                              // round 1256
        public const string Gargoyle = "Fish_Pit_GargoyleRay", GlassOctopus = "Fish_Pit_GlassOctopus";
        // not hunters: these only show themselves when a diver comes right up to them, and swim off
        static readonly string[] Startle = { "Fish_Pit_MimicOctopus", "Fish_Pit_GargoyleRay", "Fish_Pit_GlassOctopus", "Fish_Pit_SpongeHermit" };
        public const string Dunkle = "Fish_Pit_Dunkleosteus", SpongeHermit = "Fish_Pit_SpongeHermit", Fossil = "Fossil";
        public const float WakeRange = 3f;
        static readonly HashSet<int> sleeperTried = new HashSet<int>();
        public const float StartleRange = 2.5f;
        public const int ShownTicks = 2500;      // once seen, it stays seen for about an hour
        static readonly Dictionary<int, int> shown = new Dictionary<int, int>();
        static readonly string[] Still = { "Fish_Pit_Reflection", "Fish_Pit_PlinthOctopus", "Fish_Pit_BobbitWorm", "Fish_Pit_GargoyleRay", "Fish_Pit_Dunkleosteus" };
        public const int StunTicks = 90;

        static HediffDef def;
        static HediffDef Def
        {
            get
            {
                if (def == null) def = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitAmbush");
                return def;
            }
        }

        public static bool Is(FishPawn f)
        {
            if (f == null || f.Fish == null) return false;
            if (Array.IndexOf(Ambushers, f.Fish.defName) >= 0) return true;
            return f.Fish.defName == Dunkle && OnFossilBed(f.MapHeld);      // asleep in the fossil bed (round 1256)
        }

        static bool OnFossilBed(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == Fossil;
        }

        // by day, half the fossil bed's dives have a dunkleosteus asleep among the slabs
        static void Sleeper(Map map)
        {
            if (sleeperTried.Contains(map.uniqueID) || PitBiomes.NightNow() || !OnFossilBed(map)) return;
            sleeperTried.Add(map.uniqueID);
            if (CesspitFish.Count(map, Dunkle) > 0 || !Rand.Chance(0.5f)) return;
            IntVec3 at;
            if (!CellFinder.TryFindRandomCell(map, delegate(IntVec3 c) { return c.Standable(map) && CesspitFish.Swims(c, map) && !c.InHorDistOf(map.Center, 15f); }, out at)) return;
            Pawn p = PitTricks.Make(Dunkle);
            if (p == null) return;
            GenSpawn.Spawn(p, at, map, Rot4.Random);
            if (Def != null) p.health.AddHediff(Def);
        }

        // a diver has come too close to the sleeping dunkleosteus
        static bool Woken(FishPawn f, Map map)
        {
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn d = ours[i];
                if (d.Dead || d.Downed || !d.Position.InHorDistOf(f.Position, WakeRange)) continue;
                Reveal(f);
                shown[f.thingIDNumber] = Find.TickManager.TicksGame;
                PitLog log = PitLog.Get;
                bool known = log != null && log.Seen(Dunkle);
                bool lamp = PitDiverLamp.Lit(d) || KeenEyed(d);
                if (f.jobs != null) f.jobs.EndCurrentJob(JobCondition.InterruptForced);
                if (f.mindState != null) f.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.Manhunter, null, true);
                if (!known && !lamp && d.stances != null && d.stances.stunner != null)
                {
                    Pawn teacher = PitHardened.Teacher(d);
                    d.stances.stunner.StunFor(teacher != null ? StunTicks / 2 : StunTicks, f);
                    PitThoughts.Give(d, "OS_PitThought_Ambushed");
                    PitHardened.Mark(d, "ambushed");
                    MoteMaker.ThrowText(d.DrawPos, map, "Ambush!", new Color(1f, 0.55f, 0.45f), 3f);
                }
                Messages.Message("The slab beside " + d.LabelShort + " opens a mouth of bone blades: it was a dunkleosteus, asleep in the fossil bed, and it is awake now."
                    + (known ? " " + d.LabelShort + " knew what to look for, and is ready." : lamp ? " " + d.LabelShort + "'s lamp caught it stirring, and " + d.LabelShort + " is ready." : ""),
                    new LookTargets(f), MessageTypeDefOf.ThreatSmall, false);
                return true;
            }
            return false;
        }

        public static bool Hidden(Pawn p)
        {
            return p != null && Def != null && p.health != null && p.health.hediffSet.HasHediff(Def);
        }

        // Every 250 ticks on a cesspit layer: hide the calm ones, show the rest.
        public static void Tick(Map map)
        {
            if (Def == null) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            Sleeper(map);
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Is(f)) continue;
                int at;
                bool calm = !f.Dead && !f.Downed && f.Faction == null && !f.InMentalState
                    && (f.mindState == null || now - f.mindState.lastHarmTick > 2500)
                    && !(shown.TryGetValue(f.thingIDNumber, out at) && now - at < ShownTicks)
                    && !((f.Fish.defName == Gargoyle || f.Fish.defName == Dunkle) && PitBiomes.NightNow());        // a carving (or asleep) by day only
                if (!calm) { Reveal(f); continue; }
                if (!Hidden(f)) f.health.AddHediff(Def);
                if (Array.IndexOf(Still, f.Fish.defName) >= 0 && f.CurJobDef != JobDefOf.Wait)
                {
                    Job sit = JobMaker.MakeJob(JobDefOf.Wait);
                    sit.expiryInterval = 600;
                    f.jobs.StartJob(sit, JobCondition.InterruptForced);
                }
                if (Array.IndexOf(Startle, f.Fish.defName) >= 0) { Startled(f, map); continue; }
                if (f.Fish.defName == Dunkle && Woken(f, map)) continue;
                Feel(f, map);
            }
        }

        public const float FeelRange = 10f;
        public const float LampFeelRange = 14f;      // a lit diver's lamp shows the odd shape further off (round 1238)
        static readonly HashSet<int> felt = new HashSet<int>();

        // a harmless one shows itself when a diver comes right up to it
        static void Startled(FishPawn f, Map map)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn d = all[i];
                if (d == null || d.Dead || d.Faction != Faction.OfPlayer || d.RaceProps == null || !d.RaceProps.Humanlike) continue;
                if (!d.Position.InHorDistOf(f.Position, f.Fish.defName == Gargoyle ? 3f : StartleRange)) continue;
                Reveal(f);
                shown[f.thingIDNumber] = Find.TickManager.TicksGame;
                string text;
                if (f.Fish.defName == Gargoyle) text = "A carving on the roof beside " + d.LabelShort + " opens its eyes, spreads wings of skin and glides off over the street: it was a gargoyle ray.";
                else if (f.Fish.defName == SpongeHermit) text = "One of the sponges beside " + d.LabelShort + " gets up on legs and walks off: it was the sponge hermit, wearing a whole glass sponge for a shell.";
                else if (f.Fish.defName == GlassOctopus) text = "The water beside " + d.LabelShort + " moves, and there are eyes in it, and a gut: a glass octopus, all but invisible, slipping back into the sponges.";
                else text = "A stone beside " + d.LabelShort + " changes colour, grows arms and swims off: it was a mimic octopus.";
                if (f.jobs != null && f.Fish.defName == Gargoyle) f.jobs.EndCurrentJob(JobCondition.InterruptForced);
                Messages.Message(text, new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
        }

        // the first time a diver comes near a hidden one, a feeling
        static void Feel(FishPawn f, Map map)
        {
            if (felt.Contains(f.thingIDNumber)) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn d = all[i];
                if (d == null || d.Dead || d.Downed || d.Faction != Faction.OfPlayer || d.RaceProps == null || !d.RaceProps.Humanlike) continue;
                if (!d.Position.InHorDistOf(f.Position, PitDiverLamp.Lit(d) || KeenEyed(d) ? LampFeelRange : FeelRange) || !GenSight.LineOfSight(d.Position, f.Position, map)) continue;
                felt.Add(f.thingIDNumber);
                string who = d.LabelShort, text;
                switch (f.Fish.defName)
                {
                    case "Fish_Pit_Reflection": text = who + " has the feeling that the floor is looking back."; break;
                    case "Fish_Pit_PlinthOctopus": text = who + " has the feeling that one of the statues nearby is not a statue."; break;
                    case "Fish_Pit_ShelfMoray": text = "Something shifts behind the books near " + who + "."; break;
                    case "Fish_Pit_TarCroc": text = who + " does not like the look of one of the logs in the tar."; break;
                    case "Fish_Pit_Dunkleosteus": text = "One of the slabs near " + who + " is breathing."; break;
                    case "Fish_Pit_BobbitWorm": text = "Some of the weed near " + who + " is not moving with the water."; break;
                    default: text = who + " has the feeling of being watched from the dark."; break;
                }
                Messages.Message(text, new LookTargets(d), MessageTypeDefOf.CautionInput, false);
                return;
            }
        }

        // the caught-off-guard stew (round 1241): a day of looking twice at everything
        static HediffDef keen;
        public static bool KeenEyed(Pawn p)
        {
            if (keen == null) keen = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitKeenEyed");
            return keen != null && p != null && p.health != null && p.health.hediffSet.HasHediff(keen);
        }

        public static void Reveal(Pawn p)
        {
            if (p == null || Def == null || p.health == null) return;
            Hediff h = p.health.hediffSet.GetFirstHediffOfDef(Def);
            if (h != null) p.health.RemoveHediff(h);
        }

        // It has seen a diver and turned. Returns the message to give, or null for the usual one.
        public static string Strike(FishPawn f, Pawn diver)
        {
            if (!Is(f)) return null;
            bool was = Hidden(f);
            Reveal(f);
            shown[f.thingIDNumber] = Find.TickManager.TicksGame;
            if (!was) return null;
            string name = f.Fish.defName;
            PitLog log = PitLog.Get;
            bool known = log != null && log.Seen(name);
            bool lamp = PitDiverLamp.Lit(diver) || KeenEyed(diver);        // round 1238: in the lamp's light the diver sees it coming; round 1241: or after the stew
            if (!known && !lamp && name != "Fish_Pit_Dragonfish" && diver.stances != null && diver.stances.stunner != null && diver.Position.InHorDistOf(f.Position, 6f))
            {
                Pawn teacher = PitHardened.Teacher(diver);                  // round 1250: a pit-hardened colonist told them what to watch for
                diver.stances.stunner.StunFor(teacher != null ? StunTicks / 2 : StunTicks, f);
                if (teacher != null && diver.Map != null) MoteMaker.ThrowText(teacher.DrawPos, diver.Map, "\"Like I told you!\"", new Color(0.9f, 0.9f, 0.7f), 3f);
                PitThoughts.Give(diver, "OS_PitThought_Ambushed");
                PitHardened.Mark(diver, "ambushed");
                if (diver.Map != null) MoteMaker.ThrowText(diver.DrawPos, diver.Map, "Ambush!", new Color(1f, 0.55f, 0.45f), 3f);
            }
            string who = diver.LabelShort;
            string knew = known ? " " + who + " knew what to look for, and is ready." : lamp ? " " + who + "'s lamp caught it moving, and " + who + " is ready." : "";
            switch (name)
            {
                case "Fish_Pit_Reflection": return "The floor under " + who + " rises: it was not the floor, it was a reflection, and the reflection is all mouth: a reflection horned frog." + knew;
                case "Fish_Pit_PlinthOctopus": return "The statue beside " + who + " moves: it was a plinth baboon." + knew;
                case "Fish_Pit_BobbitWorm": return "The sand at " + who + "'s feet opens: a bobbit worm, its jaws as wide as a door." + knew;
                case "Fish_Pit_TarCroc": return "A log in the tar beside " + who + " opens its jaws: it was a tar croc." + knew;
                case "Fish_Pit_ShelfMoray": return "A book scorpion comes out of the books beside " + who + "." + knew;
                case "Fish_Pit_Dragonfish": return "Two red lights in the dark: a dragonfish has been watching " + who + ", and it is coming.";
                case "Fish_Pit_GargoyleRay": return "A carving on the roof over " + who + " drops on them with its claws out: it was a gargoyle ray." + knew;
                case "Fish_Pit_GlassOctopus": return "The water beside " + who + " closes round them in clear arms: a glass octopus." + knew;
            }
            return null;
        }
    }
}
