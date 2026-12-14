// THE SLAYER AT THE COUNTER (13 Dec, backlog 341). When a cesspit leviathan is slain, the colonist whose blow was the
// last struck at it (the latest LastAttackTargetTick at it within SlayWindow ticks, among the colonists on that layer)
// is remembered as its slayer, by thing id and name (PitLeviathanRecord.slayerId and slayerName, saved). When a dish
// of that leviathan is served at a sushi bar and its slayer is up and about within SlayerNear of the bar, the diner
// asks to hear how it was done and the slayer tells them: the dish is SlayerStars better, the review says so, the
// slayer remembers telling it (OS_Bar_ToldTheSlaying, +3, a day) and learns a little Social (SlayerXp). The first
// time each slayer tells it, a message (slayerTold, saved). ErrorOnce 81241232 (in SushiBar.cs) and 81241233 (in
// PitLeviathans.cs). Not tested in the game.
//
// THE SLAYER'S TOAST (13 Dec, backlog 342). On the day a year (or two, or more) from a leviathan's first slaying, the pit
// bar drinks to whoever slew it: every diner served there that day thinks ToastStars better of the evening, and the
// review says so; the first time on each such day the bar's name rises by ToastFame, the slayer (if they are on the
// bar's map) remembers it (OS_Bar_SlayersToast, +5, two days), and a message (the day is kept in PitLeviathans.barServed,
// saved). The slayer is named if known (PitLeviathanRecord.slayerName); a leviathan slain before slayers were kept is
// drunk to as "the divers who slew it". ErrorOnce 81241236 (in SushiBar.cs).
//
// A HUNTER OF THE DEEP (13 Dec, backlog 343). Every slaying's slayer is kept (PitLeviathans.hunts, "colonist id:leviathan",
// saved; a slayer kept on a record from before is counted too). A colonist who has slain two different leviathans is a
// hunter of the deep, and known at both bars: the day they become one, a message. When a dish is reviewed at a bar with
// a hunter up and about within HunterNear of it, the diners seated stood up when they came in: HunterStars better, and
// the review says so; the first time each day at each bar, the hunter remembers it (OS_Bar_StoodFor, +4, a day) and the
// bar's name rises by HunterFame. And a trader on the bar's map while a hunter is on it asks after them by name, once
// for each trader: the hunter remembers it (OS_Bar_AskedAfter, +3, two days), and a message. The day keys are kept in
// PitLeviathans.barServed and yesterday's let go. ErrorOnce 81241237 (in SushiBar.cs).
//
// THE PLACE LAID (13 Dec, backlog 344). When a leviathan's slayer has died, the next dish of that leviathan reviewed at
// the pit bar is served with a place laid for them at the counter, a plate and a cup and their stool pulled out: the
// dish is PlaceStars better and the review says so, and every person within PlaceNear of the bar remembers it
// (OS_Bar_PlaceLaid, +3, a day), and a message. Once for each slayer (PitLeviathanRecord.placeLaid, saved; cleared when a
// new slayer is recorded). The slayer is looked for among the dead world pawns and the corpses on every map.
// ErrorOnce 81241242 (in SushiBar.cs).
//
// THE STORY BOUGHT (13 Dec, backlog 345). When a slayer tells how it was done at the counter (Review, above) and a
// trader of another faction, not hostile, is within StoryNear of the bar, the trader buys the story to tell at other
// fires: StorySilverMin to StorySilverMax silver at the slayer's feet, the leviathan heard of in that faction's
// settlements (StoryGoodwill with it), and a message. Once for each trader ("Story:trader id" in
// PitLeviathans.barServed). Inside the slayer-at-the-counter call, ErrorOnce 81241232.
//
// THE BOWL AT THE GRAVESIDE (14 Dec, backlog 357). On the day a year (or two, or more) from a leviathan's first slaying,
// if its slayer is dead and lies in a grave on a home map, and a bowl of the deep with that leviathan's bones in it is
// on that map (not carried), the colonist up and about who thought most of the slayer carries one bowl out and sets it
// on the grave: the bowl is gone, every colonist on the map remembers it (OS_Bar_GravesideBowl, +4, two days), every
// sushi bar on the map gains GraveFame on its name, and a message. Once each year for each leviathan
// ("Grave:leviathan:years" in PitLeviathans.barServed). Checked every 2500 ticks from PitLeviathanMap. ErrorOnce
// 81241324. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSlayer
    {
        public const int SlayWindow = 2500;
        public const float SlayerNear = 8f, SlayerStars = 0.5f, SlayerXp = 120f;
        public const string ToldThought = "OS_Bar_ToldTheSlaying", ToastThought = "OS_Bar_SlayersToast";
        public const float ToastStars = 0.3f, ToastFame = 1f;
        public const float HunterNear = 10f, HunterStars = 0.25f, HunterFame = 0.5f;
        public const string StoodThought = "OS_Bar_StoodFor", AskedThought = "OS_Bar_AskedAfter";
        public const float PlaceStars = 0.4f, PlaceNear = 12f;
        public const string PlaceThought = "OS_Bar_PlaceLaid";
        public const float StoryNear = 12f;
        public const int StorySilverMin = 60, StorySilverMax = 120, StoryGoodwill = 5;
        public const float GraveFame = 1f;
        public const string GraveThought = "OS_Bar_GravesideBowl";

        // THE BOWL AT THE GRAVESIDE: on a home map, every 2500 ticks
        public static void Graveside(Map map)
        {
            if (map == null || !map.IsPlayerHome) return;
            PitLeviathans g = PitLeviathans.Get;
            if (g == null) return;
            if (g.barServed == null) g.barServed = new List<string>();
            int now = Find.TickManager.TicksGame;
            ThingDef bowlDef = DefDatabase<ThingDef>.GetNamedSilentFail(PitDeepBowl.BowlDef);
            if (bowlDef == null) return;
            for (int i = 0; i < PitLeviathan.All.Count; i++)
            {
                PitLeviathan l = PitLeviathan.All[i];
                PitLeviathanRecord r = PitLeviathans.Rec(l.Key);
                if (r == null || r.firstSlainTick < 0 || r.slayerId <= 0) continue;
                int since = now - r.firstSlainTick, years = since / GenDate.TicksPerYear;
                if (years < 1 || since - years * GenDate.TicksPerYear >= GenDate.TicksPerDay) continue;
                string k = "Grave:" + l.Key + ":" + years;
                if (g.barServed.Contains(k)) continue;
                // the grave
                Building_Grave grave = null;
                foreach (Building b in map.listerBuildings.allBuildingsColonist)
                {
                    Building_Grave gr = b as Building_Grave;
                    if (gr != null && gr.Corpse != null && gr.Corpse.InnerPawn != null && gr.Corpse.InnerPawn.thingIDNumber == r.slayerId) { grave = gr; break; }
                }
                if (grave == null) continue;
                // the bowl, with this leviathan's bones in it
                Thing bowl = null;
                foreach (Thing t in map.listerThings.ThingsOfDef(bowlDef))
                    if (t.Spawned && !t.IsForbidden(Faction.OfPlayer) && PitLeviathanDishes.OnBoard(t).Contains(l)) { bowl = t; break; }
                if (bowl == null) continue;
                // who carries it: whoever up and about thought most of the slayer
                Pawn dead = grave.Corpse.InnerPawn, by = null;
                int best = int.MinValue;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Downed || p.Dead || p.InMentalState || p.relations == null) continue;
                    int o = p.relations.OpinionOf(dead);
                    if (o > best) { best = o; by = p; }
                }
                if (by == null) continue;
                g.barServed.Add(k);
                Thing one = bowl.stackCount > 1 ? bowl.SplitOff(1) : bowl;
                if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
                ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail(GraveThought);
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    if (th != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(th);
                foreach (Building b in map.listerBuildings.allBuildingsColonist)
                {
                    Building_SushiBar bar = b as Building_SushiBar;
                    if (bar != null) bar.reputation = Mathf.Min(100f, bar.reputation + GraveFame);
                }
                MoteMaker.ThrowText(grave.DrawPos + new Vector3(0f, 0f, 0.8f), map, "*a bowl of the deep*", new Color(0.85f, 0.8f, 0.6f), 4f);
                string who = string.IsNullOrEmpty(r.slayerName) ? dead.LabelShort : r.slayerName;
                Messages.Message("It is " + (years == 1 ? "a year" : years + " years") + " to the day since " + who + " slew " + l.Name + ". " + by.LabelShort + " carried a bowl of the deep, with its bones in the stock, out to " + who + "'s grave and set it there, still warm. Everyone in the colony knows whose it is. The bars' names rise a little.",
                    new LookTargets(grave), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // at the slaying, before the record lets go of the dead leviathan
        public static void Record(PitLeviathanRecord r, Map map, Pawn dead, int now)
        {
            if (r == null || map == null || dead == null) return;
            Pawn best = null; int bestTick = -1;
            List<Pawn> cols = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < cols.Count; i++)
            {
                Pawn c = cols[i];
                if (c == null || c.Dead) continue;
                if (c.LastAttackedTarget.Thing != dead) continue;
                int t = c.LastAttackTargetTick;
                if (t < now - SlayWindow || t <= bestTick) continue;
                best = c; bestTick = t;
            }
            if (best == null) return;
            r.slayerId = best.thingIDNumber;
            r.slayerName = best.LabelShort;
            r.slayerTold = 0;
            r.placeLaid = false;
            PitLeviathans g = PitLeviathans.Get;
            if (g == null) return;
            if (g.hunts == null) g.hunts = new List<string>();
            int had = Kills(best.thingIDNumber).Count;
            string k = best.thingIDNumber + ":" + r.key;
            if (!g.hunts.Contains(k)) g.hunts.Add(k);
            List<string> now2 = Kills(best.thingIDNumber);
            if (had < 2 && now2.Count >= 2)
                Messages.Message(best.LabelShort + " has slain " + now2[0] + " and " + now2[1] + ": two of the deep's leviathans, by one hand. Word goes round the bars that there is a hunter of the deep in the colony, and the next trader through will ask after " + best.LabelShort + " by name.", new LookTargets(best), MessageTypeDefOf.PositiveEvent, false);
        }

        // is the colonist with this id dead? (a dead world pawn, or a corpse on any map)
        static bool DeadNow(int id)
        {
            if (id <= 0) return false;
            if (Find.WorldPawns != null)
                foreach (Pawn p in Find.WorldPawns.AllPawnsDead)
                    if (p != null && p.thingIDNumber == id) return true;
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
            {
                List<Thing> corpses = maps[m].listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
                for (int i = 0; i < corpses.Count; i++)
                {
                    Corpse c = corpses[i] as Corpse;
                    if (c != null && c.InnerPawn != null && c.InnerPawn.thingIDNumber == id) return true;
                }
            }
            return false;
        }

        // in the review at the pit bar: a place laid for the dead slayer
        public static float PlaceLaid(Building_SushiBar bar, ThingDef dish, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned || bar.def.defName != PitBar.BarDef) return stars;
            PitLeviathan l = PitLeviathanDishes.Of(dish);
            if (l == null) return stars;
            PitLeviathanRecord r = PitLeviathans.Rec(l.Key);
            if (r == null || r.slayerId <= 0 || r.placeLaid || Slayer(bar.Map, r.slayerId) != null || !DeadNow(r.slayerId)) return stars;
            r.placeLaid = true;
            string who = string.IsNullOrEmpty(r.slayerName) ? "the diver who slew it" : r.slayerName;
            why += ", and a place laid at the counter for " + who + ", who slew " + l.Name + " and is dead";
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(PlaceThought);
            IReadOnlyList<Pawn> all = bar.Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || !p.RaceProps.Humanlike || !p.Position.InHorDistOf(bar.Position, PlaceNear)) continue;
                if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
            }
            Messages.Message("The first " + dish.label + " served at " + bar.Label + " since " + who + " died came with a place laid beside it at the counter: a plate, a cup, the stool pulled out, for whoever slew " + l.Name + ". Nobody sat in it. Everybody at the bar that evening will remember it.", new LookTargets(bar), MessageTypeDefOf.NeutralEvent, false);
            return stars + PlaceStars;
        }

        // the names of the different leviathans a colonist has slain
        public static List<string> Kills(int id)
        {
            List<string> names = new List<string>();
            if (id <= 0) return names;
            PitLeviathans g = PitLeviathans.Get;
            string pre = id + ":";
            for (int i = 0; i < PitLeviathan.All.Count; i++)
            {
                PitLeviathan l = PitLeviathan.All[i];
                bool slew = false;
                if (g != null && g.hunts != null && g.hunts.Contains(pre + l.Key)) slew = true;
                if (!slew && g != null && g.records != null)
                    for (int j = 0; j < g.records.Count && !slew; j++)
                        if (g.records[j] != null && g.records[j].key == l.Key && g.records[j].slayerId == id) slew = true;
                if (slew) names.Add(l.Name);
            }
            return names;
        }

        // in the review at either bar: a hunter of the deep comes in, and the bar stands
        public static float Hunter(Building_SushiBar bar, Pawn diner, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned) return stars;
            PitLeviathans g = PitLeviathans.Get;
            if (g == null) return stars;
            if (g.hunts == null) g.hunts = new List<string>();
            if (g.barServed == null) g.barServed = new List<string>();
            int day = Find.TickManager.TicksGame / GenDate.TicksPerDay;
            for (int i = g.barServed.Count - 1; i >= 0; i--)
            {
                string s = g.barServed[i];
                if (s == null || s.IndexOf(":Hunter:") < 0) continue;
                int at = s.LastIndexOf(':');
                int d;
                if (int.TryParse(s.Substring(at + 1), out d) && d < day - 1) g.barServed.RemoveAt(i);
            }
            List<Pawn> cols = bar.Map.mapPawns.FreeColonistsSpawned;
            Pawn hunter = null, anyHunter = null; List<string> kills = null;
            for (int i = 0; i < cols.Count; i++)
            {
                Pawn c = cols[i];
                if (c == null || c.Dead || c.Downed) continue;
                List<string> ks = Kills(c.thingIDNumber);
                if (ks.Count < 2) continue;
                if (anyHunter == null) anyHunter = c;
                if (c == diner || c.InMentalState || !c.Awake() || !c.Position.InHorDistOf(bar.Position, HunterNear)) continue;
                hunter = c; kills = ks; break;
            }
            if (anyHunter != null) Asked(bar.Map, anyHunter, g);
            if (hunter == null) return stars;
            why += ", and " + hunter.LabelShort + ", who slew " + kills[0] + " and " + kills[1] + (kills.Count > 2 ? " and more" : "") + ", came in, and the bar stood up";
            string key = bar.thingIDNumber + ":Hunter:" + hunter.thingIDNumber + ":" + day;
            if (!g.barServed.Contains(key))
            {
                g.barServed.Add(key);
                bar.reputation = Mathf.Min(100f, bar.reputation + HunterFame);
                ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(StoodThought);
                if (t != null && hunter.needs != null && hunter.needs.mood != null) hunter.needs.mood.thoughts.memories.TryGainMemory(t);
            }
            return stars + HunterStars;
        }

        // a trader on the map asks after the hunter by name, once for each trader
        static void Asked(Map map, Pawn hunter, PitLeviathans g)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn t = all[i];
                if (t == null || t.Dead || t.trader == null || t.Faction == null || t.Faction == Faction.OfPlayer || t.HostileTo(Faction.OfPlayer)) continue;
                string key = "Asked:" + t.thingIDNumber;
                if (g.barServed.Contains(key)) continue;
                g.barServed.Add(key);
                ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail(AskedThought);
                if (th != null && hunter.needs != null && hunter.needs.mood != null) hunter.needs.mood.thoughts.memories.TryGainMemory(th);
                Messages.Message(t.LabelShort + ", trading for " + t.Faction.Name + ", asked first thing whether " + hunter.LabelShort + " was about: the hunter of the deep, the one who slew the leviathans. They had heard of it three settlements back.", new LookTargets(hunter), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        static Pawn Slayer(Map map, int id)
        {
            if (map == null || id <= 0) return null;
            List<Pawn> cols = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < cols.Count; i++) if (cols[i] != null && cols[i].thingIDNumber == id) return cols[i];
            return null;
        }

        // in the review: the slayer at the counter
        public static float Review(Building_SushiBar bar, ThingDef dish, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned) return stars;
            PitLeviathan l = PitLeviathanDishes.Of(dish);
            if (l == null) return stars;
            PitLeviathanRecord r = PitLeviathans.Rec(l.Key);
            if (r == null || r.slayerId <= 0) return stars;
            Pawn s = Slayer(bar.Map, r.slayerId);
            if (s == null || s.Downed || s.InMentalState || !s.Awake() || !s.Position.InHorDistOf(bar.Position, SlayerNear)) return stars;
            why += ", and " + s.LabelShort + ", who slew " + l.Name + ", was at the counter and told how it was done";
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(ToldThought);
            if (t != null && s.needs != null && s.needs.mood != null) s.needs.mood.thoughts.memories.TryGainMemory(t);
            if (s.skills != null)
            {
                SkillRecord sk = s.skills.GetSkill(SkillDefOf.Social);
                if (sk != null && !sk.TotallyDisabled) sk.Learn(SlayerXp, true);
            }
            if (r.slayerTold == 0)
                Messages.Message("A diner at " + bar.Label + " was served " + l.Name + " and asked who had killed it, and " + s.LabelShort + " was at the counter, and told them: the dark, the waiting, the blow. The whole bar listened, and the plate went cold while they did. " + s.LabelShort + " will be asked again.", new LookTargets(s), MessageTypeDefOf.PositiveEvent, false);
            r.slayerTold++;
            Bought(bar, s, l);
            return stars + SlayerStars;
        }

        // a trader at the bar buys the story
        static void Bought(Building_SushiBar bar, Pawn slayer, PitLeviathan l)
        {
            PitLeviathans g = PitLeviathans.Get;
            if (g == null) return;
            if (g.barServed == null) g.barServed = new List<string>();
            IReadOnlyList<Pawn> all = bar.Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn t = all[i];
                if (t == null || t.Dead || t.Downed || t.trader == null || t.Faction == null || t.Faction == Faction.OfPlayer || t.HostileTo(Faction.OfPlayer)) continue;
                if (!t.Position.InHorDistOf(bar.Position, StoryNear)) continue;
                string key = "Story:" + t.thingIDNumber;
                if (g.barServed.Contains(key)) continue;
                g.barServed.Add(key);
                Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
                silver.stackCount = Rand.RangeInclusive(StorySilverMin, StorySilverMax);
                int paid = silver.stackCount;
                GenPlace.TryPlaceThing(silver, slayer.Position, slayer.Map, ThingPlaceMode.Near);
                try { t.Faction.TryAffectGoodwillWith(Faction.OfPlayer, StoryGoodwill, false, false); }
                catch (Exception) { }
                Messages.Message(t.LabelShort + ", trading for " + t.Faction.Name + ", was at " + bar.Label + " while " + slayer.LabelShort + " told how " + l.Name + " was slain, and at the end of it counted out " + paid + " silver on the counter for the story, to tell at other fires. " + l.Name + " will be heard of in " + t.Faction.Name + "'s settlements, and " + slayer.LabelShort + " with it.", new LookTargets(slayer), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // in the review at the pit bar: on a slaying's anniversary, a toast to the slayer
        public static float Toast(Building_SushiBar bar, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned || bar.def.defName != PitBar.BarDef) return stars;
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < PitLeviathan.All.Count; i++)
            {
                PitLeviathan l = PitLeviathan.All[i];
                PitLeviathanRecord r = PitLeviathans.Rec(l.Key);
                if (r == null || r.firstSlainTick < 0) continue;
                int since = now - r.firstSlainTick;
                int years = since / GenDate.TicksPerYear;
                if (years < 1 || since - years * GenDate.TicksPerYear >= GenDate.TicksPerDay) continue;
                string who = string.IsNullOrEmpty(r.slayerName) ? "the divers who slew it" : r.slayerName;
                why += ", on the day " + (years == 1 ? "a year" : years + " years") + " from the slaying of " + l.Name + ", every glass raised to " + who;
                PitLeviathans g = PitLeviathans.Get;
                if (g != null)
                {
                    if (g.barServed == null) g.barServed = new List<string>();
                    string k = bar.thingIDNumber + ":Toast:" + l.Key + ":" + years;
                    if (!g.barServed.Contains(k))
                    {
                        g.barServed.Add(k);
                        bar.reputation = Mathf.Min(100f, bar.reputation + ToastFame);
                        Pawn s = Slayer(bar.Map, r.slayerId);
                        ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(ToastThought);
                        if (s != null && t != null && s.needs != null && s.needs.mood != null) s.needs.mood.thoughts.memories.TryGainMemory(t);
                        Messages.Message("It is " + (years == 1 ? "a year" : years + " years") + " to the day since " + l.Name + " was slain, and at " + bar.LabelCap + " on the cesspit's beach the whole bar stands and drinks to " + who + (s != null ? ", who is there to hear it" : "") + ". Its name rises.", new LookTargets(s != null ? (Thing)s : bar), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
                return stars + ToastStars;
            }
            return stars;
        }
    }
}
