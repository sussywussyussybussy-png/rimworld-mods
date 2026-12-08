// THE DROWNED THEATRE (round 650), a stratum below the unbottom. A theatre sunk whole: red velvet seats going back into
// the dark, gilt boxes, a painted ceiling, and the stage (OS_PitFeature_Stage), under a hanging curtain, with footlights.
// By day the creatures of the place come in and take their seats; at night the stage is empty but for the ghost light,
// and the understudy (a hunter, the night roster) patrols it. Every 250 ticks on a cesspit layer, from PitHunt:
//  - THE PERFORMANCE. By day, a diver standing on or beside a stage (within a step and a half) is performing: a look at a
//    time (PitMapMemory.onStage), and after eight looks (about half an hour on the boards) the show is over and they
//    bow. Whatever creatures are in the house then (alive, within fourteen steps) are the audience:
//      - three or more: a standing ovation at the bottom of the sea (+7 for two days), a good deal of recreation, and
//        Social and Artistic learned, more for a bigger house; a message counting the house and naming who was in it.
//      - one or two: a polite smattering (a little recreation, a little Social).
//      - nobody at all: "played to an empty house" (-3 for a day).
//    And if a prompt crab is in its box (within four steps of the performer) when they bow, they never missed a line:
//    more Social learned, and the message says so. Once a dive for each diver (PitMapMemory.bowed).
//  - THE GHOST LIGHT. At night the stage does nothing; the first night a diver stands on one, a message about the ghost
//    light, and the understudy.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitStage
    {
        public const string Key = "Stage", StageDef = "OS_PitFeature_Stage", PromptDef = "Fish_Pit_PromptCrab";
        public const float Reach = 1.9f, House = 14f;
        public const int Looks = 8;

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(StageDef);
            if (def == null) return;
            List<Thing> stages = map.listerThings.ThingsOfDef(def);
            if (stages.Count == 0) return;
            bool night = PitBiomes.NightNow();
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                Thing stage = null;
                for (int i = 0; i < stages.Count; i++) if (stages[i].Position.InHorDistOf(p.Position, Reach)) { stage = stages[i]; break; }
                if (stage == null) continue;
                if (night)
                {
                    if (!mem.toldGhostLight)
                    {
                        mem.toldGhostLight = true;
                        Messages.Message(p.LabelShort + " is standing on the drowned theatre's stage in the dark. There is one light on it, as there always is in a theatre at night, so that nobody falls into the pit, and so that the ghosts can see to perform. Nobody comes to watch at night. Except the understudy, who wants this part.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    continue;
                }
                if (mem.bowed.Contains(p.thingIDNumber)) continue;
                int n;
                mem.onStage.TryGetValue(p.thingIDNumber, out n);
                n++;
                mem.onStage[p.thingIDNumber] = n;
                if (!mem.toldStage)
                {
                    mem.toldStage = true;
                    Messages.Message(p.LabelShort + " has climbed up onto the drowned theatre's stage, and the curtain jellies have risen. Out in the dark, things are coming in and taking their seats. If they stay up there a while, they will have to do something.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                }
                if (n < Looks)
                {
                    if (Rand.Chance(0.5f)) MoteMaker.ThrowText(p.DrawPos, map, Line(), 2.5f);
                    continue;
                }
                mem.onStage.Remove(p.thingIDNumber);
                mem.bowed.Add(p.thingIDNumber);
                Bow(p, stage, map);
            }
        }

        static readonly string[] Lines = { "to be, or...", "alas!", "*a little dance*", "*juggles shells*", "a horse!", "*sings, badly*", "*mimes a wall*", "out, out!", "*a long pause*", "*a pratfall*" };
        static string Line() { return Lines[Rand.Range(0, Lines.Length)]; }

        // the show is over: who was in the house
        static void Bow(Pawn p, Thing stage, Map map)
        {
            var house = new List<FishPawn>();
            bool prompted = false;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Fish == null || !f.Position.InHorDistOf(p.Position, House)) continue;
                house.Add(f);
                if (f.Fish.defName == PromptDef && f.Position.InHorDistOf(p.Position, 4f)) prompted = true;
            }
            MoteMaker.ThrowText(p.DrawPos, map, "*bows*", 3f);
            if (house.Count == 0)
            {
                PitThoughts.Give(p, "OS_PitThought_EmptyHouse");
                Messages.Message(p.LabelShort + " has finished their performance on the drowned stage and bowed, to an empty house. Not even a fish.", new LookTargets(p), MessageTypeDefOf.NegativeEvent, false);
                return;
            }
            float scale = Math.Min(3f, house.Count / 3f);
            if (p.skills != null)
            {
                p.skills.Learn(SkillDefOf.Social, (house.Count >= 3 ? 1500f : 300f) * scale + (prompted ? 1000f : 0f), true);
                if (house.Count >= 3) p.skills.Learn(SkillDefOf.Artistic, 1500f * scale, true);
            }
            if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(house.Count >= 3 ? 0.35f : 0.1f, JoyKindDefOf.Social);
            string prompt = prompted ? " The prompt crab in its box fed them every line, a little too loudly; they never missed one." : "";
            if (house.Count < 3)
            {
                Messages.Message(p.LabelShort + " has finished their performance on the drowned stage and bowed, to a polite smattering from " + Names(house) + "." + prompt, new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            PitThoughts.Give(p, "OS_PitThought_Applause");
            FleckMaker.WaterSplash(stage.DrawPos, map, 3f, 6f);
            Messages.Message(p.LabelShort + " has finished their performance on the drowned stage and bowed, and the house is on its fins: " + house.Count + " creatures, " + Names(house) + ", all flapping at once. A standing ovation at the bottom of the sea." + prompt, new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // "two usherfish, a curtain jelly and a towel ray"
        static string Names(List<FishPawn> house)
        {
            var count = new Dictionary<string, int>();
            var order = new List<string>();
            for (int i = 0; i < house.Count; i++)
            {
                string l = house[i].Fish.label;
                if (!count.ContainsKey(l)) { count[l] = 0; order.Add(l); }
                count[l]++;
            }
            var parts = new List<string>();
            for (int i = 0; i < order.Count && i < 5; i++)
                parts.Add(count[order[i]] == 1 ? Find.ActiveLanguageWorker.WithIndefiniteArticle(order[i]) : count[order[i]] + " " + Find.ActiveLanguageWorker.Pluralize(order[i], count[order[i]]));
            if (order.Count > 5) parts.Add("others");
            if (parts.Count == 1) return parts[0];
            return string.Join(", ", parts.GetRange(0, parts.Count - 1).ToArray()) + " and " + parts[parts.Count - 1];
        }
    }
}
