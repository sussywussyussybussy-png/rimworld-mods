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
//  - BOUQUETS (round 651, Bouquet). After a standing ovation the house throws things onto the stage, at the performer's
//    feet: a bouquet of sea flowers (OS_PitBouquet: kelp roses and glass anemones tied with a curtain jelly's gold
//    fringe; set down at home, it makes a room lovelier, Beauty 20, and slowly wilts), a few coins, and a fish or two of
//    whatever kind was most of the house, which threw one of its own. A house of eight or more throws a sea pearl too.
//  - THE DUET (round 652, Duet, Dusk). If the diva (the rare visitor) is on the layer, alive, when a diver bows to a
//    house of three or more, she has come up onto the stage beside them, and sung: a duet. In place of the ovation,
//    "sang with the diva" (+10 for five days) and a great deal of Artistic learned; the house weeps. And the diver comes
//    home knowing her song (PitLog.duet): every evening at seven, on a home map, they sing it, and every colonist awake
//    within twelve steps stops to listen ("heard the diva's song", +3 for a day). The first time, a message.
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
            FishPawn diva = Diva(map);
            if (diva != null)
            {
                PitThoughts.Give(p, "OS_PitThought_Duet");
                if (p.skills != null) p.skills.Learn(SkillDefOf.Artistic, 6000f, true);
                PitLog log = PitLog.Get;
                if (log != null && !log.duet.Contains(p.thingIDNumber)) log.duet.Add(p.thingIDNumber);
                MoteMaker.ThrowText(diva.DrawPos, map, "*sings*", 4f);
                prompt += " And the diva herself came up onto the stage beside them and sang, and they sang with her, a duet, and the whole house wept. " + p.LabelShort + " will remember her song for the rest of their life.";
            }
            else PitThoughts.Give(p, "OS_PitThought_Applause");
            FleckMaker.WaterSplash(stage.DrawPos, map, 3f, 6f);
            string thrown = "";
            try { thrown = Bouquet(p, house, map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] bouquets on the stage: " + e, 81224043); }
            Messages.Message(p.LabelShort + " has finished their performance on the drowned stage and bowed, and the house is on its fins: " + house.Count + " creatures, " + Names(house) + ", all flapping at once. A standing ovation at the bottom of the sea." + prompt + thrown, new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        public const string DivaDef = "Fish_Pit_Diva";

        // the diva, alive on the layer, or null (round 652)
        static FishPawn Diva(Map map)
        {
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == DivaDef) return f;
            }
            return null;
        }

        // at seven in the evening, whoever sang with the diva sings her song at home (round 652)
        public static void Dusk()
        {
            PitLog log = PitLog.Get;
            if (log == null || log.duet.Count == 0) return;
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
            {
                Map map = maps[m];
                if (!map.IsPlayerHome || GenLocalDate.HourOfDay(map) != 19) continue;
                Pawn singer = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    if (log.duet.Contains(p.thingIDNumber) && p.Awake() && !p.Downed) { singer = p; break; }
                if (singer == null) continue;
                MoteMaker.ThrowText(singer.DrawPos, map, "*sings the diva's song*", 4f);
                int heard = 0;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p == singer || !p.Awake() || !p.Position.InHorDistOf(singer.Position, 12f)) continue;
                    PitThoughts.Give(p, "OS_PitThought_HeardDiva");
                    heard++;
                }
                if (!log.duetTold && heard > 0)
                {
                    log.duetTold = true;
                    Messages.Message("As the sun goes down, " + singer.LabelShort + " has started to sing the song the diva sang with them at the bottom of the sea. Everyone near enough has stopped what they were doing to listen. They will sing it every evening.", new LookTargets(singer), MessageTypeDefOf.PositiveEvent, false);
                }
            }
        }

        public const string BouquetDef = "OS_PitBouquet";

        // the house throws things onto the stage (round 651); says what, for the message
        static string Bouquet(Pawn p, List<FishPawn> house, Map map)
        {
            var found = new List<string>();
            ThingDef bq = DefDatabase<ThingDef>.GetNamedSilentFail(BouquetDef);
            if (bq != null && GenPlace.TryPlaceThing(ThingMaker.MakeThing(bq), p.Position, map, ThingPlaceMode.Near)) found.Add("a bouquet of sea flowers");
            Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
            silver.stackCount = Rand.RangeInclusive(2, 4) * house.Count;
            if (GenPlace.TryPlaceThing(silver, p.Position, map, ThingPlaceMode.Near)) found.Add(silver.stackCount + " coins");
            var count = new Dictionary<ThingDef, int>();
            ThingDef most = null;
            for (int i = 0; i < house.Count; i++)
            {
                ThingDef k = house[i].Fish;
                int c;
                count.TryGetValue(k, out c);
                count[k] = ++c;
                if (most == null || c > count[most]) most = k;
            }
            if (most != null)
            {
                Thing fish = ThingMaker.MakeThing(most);
                fish.stackCount = Math.Min(most.stackLimit, count[most] >= 3 ? 2 : 1);
                if (GenPlace.TryPlaceThing(fish, p.Position, map, ThingPlaceMode.Near))
                    found.Add(fish.stackCount == 1 ? Find.ActiveLanguageWorker.WithIndefiniteArticle(most.label) + " (the " + Find.ActiveLanguageWorker.Pluralize(most.label) + " threw one of their own)" : "two " + Find.ActiveLanguageWorker.Pluralize(most.label) + " (the " + Find.ActiveLanguageWorker.Pluralize(most.label) + " threw some of their own)");
            }
            ThingDef pearl = DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaPearl");
            if (pearl != null && house.Count >= 8 && GenPlace.TryPlaceThing(ThingMaker.MakeThing(pearl), p.Position, map, ThingPlaceMode.Near)) found.Add("a sea pearl");
            if (found.Count == 0) return "";
            string list = found.Count == 1 ? found[0] : string.Join(", ", found.GetRange(0, found.Count - 1).ToArray()) + " and " + found[found.Count - 1];
            return " Things come flying onto the stage at their feet: " + list + ".";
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
