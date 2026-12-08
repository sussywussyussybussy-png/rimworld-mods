// TABLE SERVICE (waiter, tablesDay, tablesToday, tablesServed; TableSeating from BarTick; JobDriver_WaitTables;
// JobDriver_DineAtBar.atTable, tableStage, delivered). A bar may have a WAITER, picked on its "Assign waiter"
// button. Waiting is the waiter's whole job: from the moment they are assigned until the button is clicked again they
// do nothing else - no other work, no recreation. Only the game's emergencies win: drafting, a mental break, being
// downed, a wound that wants bed rest. And so they do not starve or drop on their feet: urgently hungry, or
// exhausted, they step away for that need only (one message says so) and come straight back.
//
// TABLE SEATS. Any chair, stool or armchair (anything a pawn sits on) facing or touching a dining table, in the same
// room as the bar (or within the bar's decor reach if it stands out of doors), is a table seat. They are looked for
// once an hour, and only count while a waiter is assigned.
//
// While the waiter is fit to serve, new diners do not come up to the counter: they take a free table seat, or queue
// as before when every table is taken. The waiter walks over and takes their order (the better with people, the
// quicker), carries it to the pass at the end of the bar, takes up the plate when it is plated, and brings it to the
// table. The diner then eats, pays and reviews as anybody at the counter would. Diners already at the counter finish
// as they were. With no waiter able to serve, a table diner is served from the counter by the host as before.
//
// The waiter's Social stands in for the host's at the tables: Social 8 is half a star, 14 a whole one, 3 or less
// costs half a star; the tip goes with their Social and their passion for it. A plate left waiting for the waiter
// goes cold (half a star), and every moment counts against the diner's patience. The review names the waiter now and
// then ("served by ..."). The waiter learns a little Social from every table served.
//
// THE ORDER ON THE INSPECT PANE. Click any diner, at a table or at the counter, to see what they ordered, or that they
// are still waiting to, or what they are eating.
//
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    // The patches table service needs, on a Harmony instance of its own so that nothing else has to call them.
    [StaticConstructorOnStartup]
    public static class BarTables
    {
        static BarTables()
        {
            var h = new Harmony("local.openseas.tables");
            try
            {
                // The waiter's think tree yields the waiter's job: whenever the game looks for something for them to
                // do, it is the tables (BarTick also puts them back every few seconds, in case this is missing).
                MethodInfo next = AccessTools.Method(typeof(Pawn_JobTracker), "DetermineNextJob");
                if (next != null) h.Patch(next, null, new HarmonyMethod(typeof(BarTables), "NextJob_Post"));
                else Log.Warning("[Open Seas] table service: Pawn_JobTracker.DetermineNextJob was not found; the waiter is held to the tables from the bar instead.");
            }
            catch (Exception e) { Log.Warning("[Open Seas] table service: the waiter's think tree NOT patched: " + e.Message); }
            try
            {
                MethodInfo insp = AccessTools.Method(typeof(Pawn), "GetInspectString");
                if (insp != null) h.Patch(insp, null, new HarmonyMethod(typeof(BarTables), "Inspect_Post"));
            }
            catch (Exception e) { Log.Warning("[Open Seas] table service: the diner's order NOT on the inspect pane: " + e.Message); }
        }

        static JobDef waitDef;
        public static JobDef WaitDef { get { if (waitDef == null) waitDef = DefDatabase<JobDef>.GetNamedSilentFail("OS_WaitTables"); return waitDef; } }

        // The bar this colonist waits at, on their own map, or null.
        public static Building_SushiBar BarOf(Pawn p)
        {
            if (p == null || p.Map == null) return null;
            BarMap bm = BarMap.Of(p.Map);
            if (bm == null || bm.bars == null) return null;
            for (int i = 0; i < bm.bars.Count; i++)
            {
                Building_SushiBar b = bm.bars[i];
                if (b != null && b.waiter == p && b.Spawned) return b;
            }
            return null;
        }

        static void NextJob_Post(Pawn ___pawn, ref ThinkResult __result)
        {
            try
            {
                Pawn p = ___pawn;
                if (p == null || !p.Spawned || !p.IsColonist) return;
                Building_SushiBar bar = BarOf(p);
                if (bar == null) return;
                // The game's own pick is kept for its think node (so the job saves and loads against the waiter's tree);
                // with no node to borrow, BarTick sets the job a moment later instead.
                if (__result.SourceNode == null) return;
                Job j = bar.WaiterJobFor(p);
                if (j != null && j != __result.Job) __result = new ThinkResult(j, __result.SourceNode, null, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the waiter's next job: " + e, 81231001); }
        }

        static void Inspect_Post(Pawn __instance, ref string __result)
        {
            try
            {
                if (__instance == null || __instance.jobs == null) return;
                JobDriver_DineAtBar d = __instance.jobs.curDriver as JobDriver_DineAtBar;
                if (d == null) return;
                string s = d.OrderLine();
                if (s.NullOrEmpty()) return;
                __result = __result.NullOrEmpty() ? s : __result.TrimEnd('\n', '\r', ' ') + "\n" + s;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a diner's order, when selected: " + e, 81231002); }
        }

        public static int Social(Pawn p)
        {
            if (p == null || p.skills == null) return 0;
            SkillRecord s = p.skills.GetSkill(SkillDefOf.Social);
            return s == null ? 0 : s.Level;
        }

        static readonly JobGiver_GetFood getFood = new JobGiver_GetFood();
        static readonly JobGiver_GetRest getRest = new JobGiver_GetRest();

        // Urgently hungry or exhausted: the only things the waiter steps away for.
        public static bool Needy(Pawn p, out bool food)
        {
            food = false;
            if (p == null || p.needs == null) return false;
            if (p.needs.food != null && p.needs.food.CurCategory >= HungerCategory.UrgentlyHungry) { food = true; return true; }
            return p.needs.rest != null && p.needs.rest.CurCategory == RestCategory.Exhausted;
        }

        public static Job NeedJob(Pawn p, bool food)
        {
            ThinkResult r = (food ? (ThinkNode_JobGiver)getFood : getRest).TryIssueJobPackage(p, default(JobIssueParams));
            return r.IsValid ? r.Job : null;
        }
    }

    public partial class Building_SushiBar
    {
        public Pawn waiter;                         // TABLE SERVICE: waits tables and does nothing else
        public int tablesDay = -1, tablesToday, tablesServed;
        // not saved
        List<IntVec3> tableSeats = new List<IntVec3>();
        int tableSeatsAt = -999999;
        IntVec3 tableSeatsFor = IntVec3.Invalid;
        bool tableSeatsDirty = true;
        List<Pawn> tableDiners = new List<Pawn>();
        IntVec3 waiterPost = IntVec3.Invalid;
        bool waiterStepping;
        int waiterStepTold = -999999;
        int waiterNeedFailedAt = -999999;      // no food or bed was found for them: they carry on for a while
        static readonly Color tableEdge = new Color(0.6f, 1f, 0.7f);

        void TablesScribe()
        {
            Scribe_References.Look(ref waiter, "osWaiter");
            Scribe_Values.Look(ref tablesDay, "osTablesDay", -1);
            Scribe_Values.Look(ref tablesToday, "osTablesToday");
            Scribe_Values.Look(ref tablesServed, "osTablesServed");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (tableSeats == null) tableSeats = new List<IntVec3>();
                if (tableDiners == null) tableDiners = new List<Pawn>();
                tableSeatsDirty = true;
            }
        }

        // ---- the seats
        // Chairs at tables, in the bar's room (or within its decor reach out of doors), nearest the bar first.
        public List<IntVec3> TableSeats()
        {
            if (!Spawned) return tableSeats;
            int now = Find.TickManager.TicksGame;
            if (!tableSeatsDirty && tableSeatsFor == Position && now - tableSeatsAt < 2500 && now >= tableSeatsAt) return tableSeats;
            tableSeatsDirty = false;
            tableSeatsAt = now;
            tableSeatsFor = Position;
            tableSeats.Clear();
            waiterPost = IntVec3.Invalid;
            Map map = Map;
            Room room = null;
            IntVec3[] probes = { InteractionCell, SeatCell(0), Position };
            for (int i = 0; i < probes.Length && room == null; i++)
                if (probes[i].IsValid && probes[i].InBounds(map)) room = probes[i].GetRoom(map);
            var near = new List<Thing>();
            if (room == null || room.PsychologicallyOutdoors)
            {
                foreach (Thing t in GenRadial.RadialDistinctThingsAround(Position, map, BarProgress.DecorRadius, true)) near.Add(t);
            }
            else
            {
                foreach (Thing t in room.ContainedAndAdjacentThings) if (t.Position.GetRoom(map) == room) near.Add(t);
            }
            CellRect mine = this.OccupiedRect();
            for (int i = 0; i < near.Count; i++)
            {
                Thing t = near[i];
                if (t == null || t.def == null || t.def.building == null || !t.def.building.isSittable || !t.Spawned) continue;
                if (t.Faction != Faction.OfPlayer) continue;
                IntVec3 c = t.Position;
                if (mine.Contains(c) || c == InteractionCell || tableSeats.Contains(c)) continue;
                bool counter = false;
                for (int k = 0; k < SeatCount && !counter; k++) if (SeatCell(k) == c) counter = true;
                if (counter || !TableBeside(c).IsValid) continue;
                tableSeats.Add(c);
            }
            IntVec3 from = Position;
            tableSeats.Sort(delegate(IntVec3 a, IntVec3 b) { return a.DistanceToSquared(from).CompareTo(b.DistanceToSquared(from)); });
            while (tableSeats.Count > 24) tableSeats.RemoveAt(tableSeats.Count - 1);
            return tableSeats;
        }

        // The table a chair is at: the one it faces, else one beside it; Invalid if none.
        public IntVec3 TableBeside(IntVec3 c)
        {
            Map map = Map;
            if (map == null || !c.InBounds(map)) return IntVec3.Invalid;
            List<Thing> here = c.GetThingList(map);
            for (int i = 0; i < here.Count; i++)
            {
                Thing chair = here[i];
                if (chair.def.building == null || !chair.def.building.isSittable) continue;
                IntVec3 f = c + chair.Rotation.FacingCell;
                if (EatAt(map, f)) return f;
            }
            for (int k = 0; k < 4; k++)
            {
                IntVec3 n = c + GenAdj.CardinalDirections[k];
                if (EatAt(map, n)) return n;
            }
            return IntVec3.Invalid;
        }

        static bool EatAt(Map map, IntVec3 c)
        {
            if (!c.InBounds(map)) return false;
            List<Thing> here = c.GetThingList(map);
            for (int i = 0; i < here.Count; i++)
                if (here[i].def != null && here[i].def.surfaceType == SurfaceType.Eat && !(here[i] is Building_SushiBar)) return true;
            return false;
        }

        List<IntVec3> FreeTableSeats()
        {
            var free = new List<IntVec3>();
            List<IntVec3> all = TableSeats();
            for (int i = 0; i < all.Count; i++)
            {
                IntVec3 c = all[i];
                if (!c.InBounds(Map) || !c.Walkable(Map) || !BarProgress.SeatAt(Map, c) || c.GetFirstPawn(Map) != null) continue;
                bool taken = false;
                for (int k = 0; k < tableDiners.Count && !taken; k++)
                {
                    Pawn p = tableDiners[k];
                    if (p != null && p.CurJob != null && p.CurJob.targetB.Cell == c) taken = true;
                }
                if (!taken) free.Add(c);
            }
            return free;
        }

        // The diners at this bar's tables just now (kept by BarTick, checked as they are read).
        public List<Pawn> TableDinersNow()
        {
            tableDiners.RemoveAll(delegate(Pawn p) { return TableDriver(p) == null; });
            return tableDiners;
        }

        public JobDriver_DineAtBar TableDriver(Pawn p)
        {
            if (p == null || p.Dead || !p.Spawned || p.Map != Map || p.jobs == null) return null;
            JobDriver_DineAtBar d = p.jobs.curDriver as JobDriver_DineAtBar;
            return d != null && d.atTable && d.Bar == this ? d : null;
        }

        // Somebody at a table: the bar is busy (AnySeated asks this).
        bool TablesBusy
        {
            get
            {
                for (int i = 0; i < tableDiners.Count; i++) if (TableDriver(tableDiners[i]) != null) return true;
                return false;
            }
        }

        void FindTableDiners()
        {
            tableDiners.Clear();
            IReadOnlyList<Pawn> all = Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++) if (TableDriver(all[i]) != null) tableDiners.Add(all[i]);
        }

        // ---- the waiter
        public bool WaiterUp
        {
            get
            {
                if (waiter == null || !Spawned || !Fit(waiter, Map) || waiterStepping) return false;
                bool food;
                if (BarTables.Needy(waiter, out food) || HealthAIUtility.ShouldSeekMedicalRest(waiter)) return false;
                return waiter.CurJob == null || !waiter.CurJob.playerForced;
            }
        }

        // New diners go to the tables: a waiter who can serve, a table to sit at, and no event that has the counter.
        public bool TableServiceNow
        {
            get { return WaiterUp && !BanquetOn && !WeddingNow && !MagnateTableNow && TableSeats().Count > 0; }
        }

        // What the waiter should be doing now; null leaves it to the game (an emergency, or a meal or sleep under way).
        public Job WaiterJobFor(Pawn p)
        {
            if (p == null || p != waiter || BarTables.WaitDef == null || !Spawned) return null;
            if (p.Dead || p.Downed || p.Drafted || p.InMentalState || !p.Spawned || p.Map != Map) return null;
            if (HealthAIUtility.ShouldSeekMedicalRest(p)) return null;
            Job cur = p.CurJob;
            bool food;
            bool needy = BarTables.Needy(p, out food);
            bool atNeed = cur != null && (cur.def == JobDefOf.Ingest || cur.def == JobDefOf.LayDown);
            if (atNeed && (needy || waiterStepping)) return null;          // let them finish the meal or the sleep
            if (cur != null && cur.playerForced) return null;              // the player's own order, like a draft
            if (needy)
            {
                Job n = BarTables.NeedJob(p, food);
                if (n != null)
                {
                    waiterStepping = true;
                    int now = Find.TickManager.TicksGame;
                    if (now - waiterStepTold > 2500 || now < waiterStepTold)
                    {
                        waiterStepTold = now;
                        Messages.Message(p.LabelShort + " steps away from the tables to " + (food ? "eat" : "sleep") + ", and will be back.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    return n;
                }
                waiterNeedFailedAt = Find.TickManager.TicksGame;
            }
            waiterStepping = false;
            if (cur != null && cur.def == BarTables.WaitDef && cur.targetA.Thing == this) return cur;
            return JobMaker.MakeJob(BarTables.WaitDef, this);
        }

        // Checked by the waiter's job now and then: time to let the game send them to eat, sleep or rest a wound.
        public bool WaiterShouldBreak(Pawn p)
        {
            if (HealthAIUtility.ShouldSeekMedicalRest(p)) return true;
            bool food;
            if (!BarTables.Needy(p, out food)) return false;
            int now = Find.TickManager.TicksGame;
            return now - waiterNeedFailedAt > 2500 || now < waiterNeedFailedAt;
        }

        // Every 250 ticks from BarTick: the waiter's state, the diners at the tables, and the seats once an hour.
        void WaiterTick(int now)
        {
            if (now % 2500 < 250) tableSeatsDirty = true;
            if (tablesDay != GenLocalDate.DayOfYear(Map)) { tablesDay = GenLocalDate.DayOfYear(Map); tablesToday = 0; }
            FindTableDiners();
            if (waiter == null) return;
            if (waiter.Dead || waiter.Destroyed || waiter.Faction != Faction.OfPlayer)
            {
                Messages.Message(Label + " has lost its waiter.", new LookTargets(this), MessageTypeDefOf.NegativeEvent, false);
                waiter = null;
                return;
            }
            if (waiter == host || waiter == apprentice || waiter == musician)
            {
                Messages.Message(waiter.LabelShort + " has another place at " + Label + " now, and no longer waits tables.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                waiter = null;
                return;
            }
            if (!waiter.Spawned || waiter.Map != Map) return;
            Job want = WaiterJobFor(waiter);
            if (want == null || want == waiter.CurJob) return;
            waiter.jobs.StartJob(want, JobCondition.InterruptForced, null, false, true);
        }

        void SetWaiter(Pawn who)
        {
            Pawn was = waiter;
            waiter = who;
            waiterStepping = false;
            tableSeatsDirty = true;
            if (was != null && was != who && was.Spawned && was.jobs != null && was.CurJobDef == BarTables.WaitDef)
                was.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true);      // free at once
            if (was != null && was != who) Messages.Message(was.LabelShort + " no longer waits tables at " + Label + ".", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
            if (who == null) return;
            foreach (Building_SushiBar other in Map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                if (other != null && other != this && other.waiter == who) other.waiter = null;
            int seatsNow = TableSeats().Count;
            Messages.Message(who.LabelShort + " waits tables at " + Label + " now, and does nothing else until unassigned. " + (seatsNow > 0 ? seatsNow + (seatsNow == 1 ? " table seat." : " table seats.") : "There are no chairs at tables here yet."), new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
            try
            {
                Job j = WaiterJobFor(who);
                if (j != null && j != who.CurJob) who.jobs.StartJob(j, JobCondition.InterruptForced, null, false, true);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] sending the waiter to the tables: " + e, 81231003); }
        }

        bool StaffElsewhere(Pawn p)
        {
            foreach (Building_SushiBar b in Map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                if (b != null && (b.host == p || b.apprentice == p || b.musician == p)) return true;
            return false;
        }

        void PickWaiter()
        {
            var opts = new List<FloatMenuOption>();
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
            {
                Pawn who = p;
                if (who == waiter || StaffElsewhere(who)) continue;
                int social = BarTables.Social(who);
                int love = SocialPassion(who);
                string label = who.LabelShort + " (Social " + social + (love == 2 ? ", burning passion" : love == 1 ? ", passion" : "") + ")";
                if (who.WorkTagIsDisabled(WorkTags.Social)) opts.Add(new FloatMenuOption(who.LabelShort + " (cannot talk to people)", null));
                else if (!Fit(who, Map)) opts.Add(new FloatMenuOption(who.LabelShort + " (not fit to work just now)", null));
                else opts.Add(new FloatMenuOption(label, delegate { SetWaiter(who); }));
            }
            if (opts.Count == 0) opts.Add(new FloatMenuOption("There is nobody free to pick", null));
            Find.WindowStack.Add(new FloatMenu(opts));
        }

        IEnumerable<Gizmo> TableGizmos()
        {
            if (!Spawned || Faction != Faction.OfPlayer) yield break;
            int n = TableSeats().Count;
            string seatsWord = n == 0 ? "No chairs at tables near the bar yet." : n + (n == 1 ? " table seat" : " table seats") + " near the bar.";
            if (waiter == null)
                yield return new Command_Action
                {
                    defaultLabel = "Assign waiter",
                    defaultDesc = "Pick a colonist to wait tables. While assigned they do nothing else, until you click here again. Diners then sit at the tables in the bar's room and order from them. Good with people, better tips and reviews.\n\n" + seatsWord,
                    icon = hostIcon ?? BaseContent.BadTex,
                    action = delegate { PickWaiter(); }
                };
            else
                yield return new Command_Action
                {
                    defaultLabel = "Unassign waiter (" + waiter.LabelShort + ")",
                    defaultDesc = waiter.LabelShort + " waits tables here and does nothing else. Click to let them go back to their own work. Diners at tables are then served from the counter.\n\n" + seatsWord,
                    icon = hostIcon ?? BaseContent.BadTex,
                    action = delegate { SetWaiter(null); }
                };
        }

        void TableInspect(System.Text.StringBuilder sb)
        {
            if (waiter == null) return;
            string state = "";
            if (!waiter.Spawned || waiter.Map != Map) state = " (away)";
            else if (waiterStepping) state = " (stepped away)";
            else if (!Fit(waiter, Map)) state = " (cannot serve just now)";
            int n = TableSeats().Count;
            sb.AppendLine("Waiter: " + waiter.LabelShort + state + ", " + tablesToday + (tablesToday == 1 ? " table" : " tables") + " served today. " + (n == 0 ? "No chairs at tables near the bar." : n + (n == 1 ? " table seat." : " table seats.")));
            int at = TableDinersNow().Count;
            if (at > 0) sb.AppendLine("At the tables: " + at + ".");
        }

        void DrawTableSeats()
        {
            if (waiter == null || !Spawned) return;
            List<IntVec3> seatsAt = TableSeats();
            if (seatsAt.Count > 0) GenDraw.DrawFieldEdges(seatsAt, tableEdge);
        }

        // Where the waiter stands and takes up plates: beside the bar, at an end if one is free, on the tables' side.
        public IntVec3 WaiterPost(Pawn p)
        {
            Map map = Map;
            List<IntVec3> tables = TableSeats();        // (a fresh look at the seats forgets the post too)
            if (waiterPost.IsValid && waiterPost.InBounds(map) && waiterPost.Standable(map)) return waiterPost;
            waiterPost = IntVec3.Invalid;
            IntVec3 toward = tables.Count > 0 ? tables[0] : InteractionCell;
            IntVec3 second = IntVec3.Invalid;
            try { second = SecondPost; }
            catch (Exception) { }
            float best = float.MaxValue;
            foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(this))
            {
                if (!c.InBounds(map) || !c.Standable(map) || c == InteractionCell || c == second || BarProgress.SeatAt(map, c)) continue;
                bool counter = false;
                for (int k = 0; k < SeatCount && !counter; k++) if (SeatCell(k) == c) counter = true;
                if (counter) continue;
                if (p != null && !p.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                IntVec3 off = c - Position;
                int across = off.x * Rotation.FacingCell.x + off.z * Rotation.FacingCell.z;     // 0: an end of the bar
                float score = (across == 0 ? 0f : across > 0 ? 100f : 200f) + c.DistanceToSquared(toward) * 0.01f;
                if (score < best) { best = score; waiterPost = c; }
            }
            return waiterPost;
        }

        // A table served: the count, the waiter's practice.
        public void TableServed(Pawn by)
        {
            if (Spawned && tablesDay != GenLocalDate.DayOfYear(Map)) { tablesDay = GenLocalDate.DayOfYear(Map); tablesToday = 0; }
            tablesToday++;
            tablesServed++;
            if (by != null && by.skills != null) by.skills.Learn(SkillDefOf.Social, 150f);
        }

        // ---- seating at the tables (from BarTick, in place of the counter)
        void TableSeating(int now, float chance, bool missed)
        {
            List<IntVec3> free = FreeTableSeats();
            // a critic who is due is seated first
            try
            {
                Pawn critic = free.Count > 0 ? Critic.Tick(this, now) : null;
                if (critic != null)
                    for (int i = 0; i < free.Count; i++)
                        if (critic.CanReach(free[i], PathEndMode.OnCell, Danger.Some)) { if (SeatAtTable(critic, free[i])) free.RemoveAt(i); break; }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the critic at a table: " + e, 81231004); }
            // then the queue, longest waiting first (a gold card ahead of them)
            while (free.Count > 0 && queue.Count > 0)
            {
                int at = GoldInQueue();
                if (at < 0) at = 0;
                Pawn first = queue[at];
                queue.RemoveAt(at);
                if (at < queued.Count) queued.RemoveAt(at);
                if (first == null || !BarMap.IsGuest(first) || first.Map != Map) continue;
                int seat = -1;
                for (int i = 0; i < free.Count && seat < 0; i++) if (first.CanReach(free[i], PathEndMode.OnCell, Danger.Some)) seat = i;
                if (seat < 0) continue;
                if (earlyIds.Remove(first.thingIDNumber)) earlySeated++;
                IntVec3 firstCell = free[seat];
                if (SeatAtTable(first, firstCell)) { free.RemoveAt(seat); try { PartyAtTable(first, firstCell, free); } catch (Exception e) { Log.ErrorOnce("[Open Seas] a party at one table: " + e, 81235001); } }
            }
            // then whoever is about
            for (int i = 0; i < free.Count; i++)
            {
                if (!Rand.Chance(chance)) continue;
                Pawn guest = BarMap.Of(Map).PickGuest(this, free[i]);
                if (guest == null) break;
                IntVec3 guestCell = free[i];
                if (!SeatAtTable(guest, guestCell)) continue;
                if (missed)
                {
                    MoteMaker.ThrowText(guest.DrawPos, Map, "Missed the place", new Color(1f, 0.9f, 0.6f), 3.5f);
                    if (--missLeft <= 0) { missed = false; chance = (0.3f + reputation / 180f) * HourCrowd; }
                }
                free.RemoveAt(i);
                i--;
                try { PartyAtTable(guest, guestCell, free); } catch (Exception e) { Log.ErrorOnce("[Open Seas] a party at one table: " + e, 81235002); }
            }
            // every table taken: they queue, as at the counter
            if (free.Count == 0 && TableSeats().Count > 0 && queue.Count < QueueMost && Rand.Chance(chance * 0.5f))
            {
                Pawn joiner = BarMap.Of(Map).PickGuest(this, TableSeats()[0]);
                if (joiner != null && !queue.Contains(joiner))
                {
                    queue.Add(joiner); queued.Add(now);
                    bool stays = true;
                    try { stays = ToldWait(joiner, now); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] told the wait, for a table: " + e, 81231005); }
                    if (!stays) return;
                    MoteMaker.ThrowText(joiner.DrawPos, Map, "Queues for a table", new Color(0.85f, 0.95f, 1f), 3.5f);
                    if (queue.Count >= 3 && queueDay != GenLocalDate.DayOfYear(Map))
                    {
                        queueDay = GenLocalDate.DayOfYear(Map);
                        nextDiners = Math.Min(nextDiners, now + Day / 2);
                        Messages.Message("There is a queue at " + Label + ". People passing have noticed, and more will come.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
            }
        }

        bool SeatAtTable(Pawn guest, IntVec3 cell)
        {
            if (DineDef == null || guest == null || guest.jobs == null) return false;
            Job j = JobMaker.MakeJob(DineDef, this, cell);
            j.count = -1;           // no counter seat
            guest.jobs.StartJob(j, JobCondition.InterruptForced, null, false, true);
            if (guest.CurJobDef != DineDef) return false;
            JobDriver_DineAtBar d = guest.jobs.curDriver as JobDriver_DineAtBar;
            if (d == null) return false;
            d.atTable = true;
            d.tableFace = TableBeside(cell);
            if (!tableDiners.Contains(guest)) tableDiners.Add(guest);
            try { ReadyAtSeat(guest); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] staff standing by, for a table: " + e, 81231006); }
            Sound(Critic.Is(guest) ? "OS_Bar_Gong" : "OS_Bar_Bell");
            Rival.Seated(this, guest, Find.TickManager.TicksGame);
            if (BookedNow) { d.booked = true; bookings--; if (bookWish > 0) { d.wish = bookWish; d.wishName = bookName; bookWish = 0; } }
            if (LastOrdersNow) d.late = true;
            BarMap.Of(Map).Dined(guest);
            ThingDef usual = Regulars.Usual(guest);
            MoteMaker.ThrowText(guest.DrawPos, Map, Diners.Describe(guest) + (usual == null ? "" : ", the usual: " + usual.label) + ", takes a table", new Color(0.85f, 0.95f, 1f), 4f);
            return true;
        }

        // ---- the review and the tip (from Finished)
        // At a table it is the waiter's manner that counts, not the host's.
        float TableStars(Pawn diner, ref string why)
        {
            JobDriver_DineAtBar d = diner == null || diner.jobs == null ? null : diner.jobs.curDriver as JobDriver_DineAtBar;
            if (d == null || !d.atTable || d.servedBy == null) return 0f;
            float s = 0f;
            int hostSocial = BarTables.Social(host);
            if (hostSocial >= 14) s -= 1f; else if (hostSocial >= 8) s -= 0.5f;       // what Finished gave for the host
            int social = BarTables.Social(d.servedBy);
            if (social >= 14) s += 1f; else if (social >= 8) s += 0.5f; else if (social <= 3) s -= 0.5f;
            string name = d.servedBy.LabelShort;
            if (d.ColdWait) { s -= 0.5f; why += ", the plate gone cold waiting for " + name; }
            else if (social >= 14) why += ", served by " + name + ", who made them feel at home";
            else if (social <= 3) why += ", served by " + name + ", who hardly said a word";
            else if (Rand.Chance(1f / 3f)) why += ", served by " + name;
            return s;
        }

        float TableTip(Pawn diner)
        {
            JobDriver_DineAtBar d = diner == null || diner.jobs == null ? null : diner.jobs.curDriver as JobDriver_DineAtBar;
            if (d == null || !d.atTable || d.servedBy == null) return 1f;
            float f = (0.8f + 0.03f * BarTables.Social(d.servedBy)) * (1f + 0.1f * SocialPassion(d.servedBy));
            return f / (1f + 0.1f * SocialPassion(host));        // the host's passion was counted already
        }
    }

    public partial class JobDriver_DineAtBar
    {
        public bool atTable;                // TABLE SERVICE: seated at a table, served by the waiter
        public int tableStage;              // 0 waiting to order, 1 ordered, 2 the order is in at the pass
        public bool delivered;              // the waiter has brought the plate
        public bool fetched;                // it came some other way (no waiter to bring it)
        public IntVec3 tableFace = IntVec3.Invalid;
        public Pawn servedBy;
        public int orderedAt;
        int deliverWait;
        public bool ColdWait { get { return deliverWait > 600; } }
        public bool PlateWaiting { get { return atTable && dish != null && !delivered && !fetched; } }

        void TableScribe()
        {
            Scribe_Values.Look(ref atTable, "osAtTable");
            Scribe_Values.Look(ref tableStage, "osTableStage");
            Scribe_Values.Look(ref delivered, "osTableDelivered");
            Scribe_Values.Look(ref fetched, "osTableFetched");
            Scribe_Values.Look(ref tableFace, "osTableFace", IntVec3.Invalid);
            Scribe_References.Look(ref servedBy, "osTableServedBy");
            Scribe_Values.Look(ref orderedAt, "osTableOrderedAt");
            Scribe_Values.Look(ref deliverWait, "osTableDeliverWait");
        }

        void FaceDining()
        {
            if (atTable && tableFace.IsValid) pawn.rotationTracker.FaceCell(tableFace);
            else pawn.rotationTracker.FaceTarget(job.targetA);
        }

        // In the wait, in place of "is the host at their post": is the waiter at the pass with the order? With no
        // waiter able to serve, the host serves the table from the counter.
        bool TableGate(Building_SushiBar bar)
        {
            FaceDining();
            if (tableStage >= 2) return true;
            return !bar.WaiterUp && bar.HostAtPost;
        }

        // After the plate is plated: wait for the waiter to bring it. The wait counts against the review.
        Toil TableDelivery()
        {
            Toil t = ToilMaker.MakeToil("OS_DineTableDelivery");
            t.tickAction = delegate
            {
                FaceDining();
                if (!atTable || delivered || fetched) { ReadyForNextToil(); return; }
                Building_SushiBar bar = Bar;
                waited++;
                deliverWait++;
                if (bar == null || !bar.Spawned || (!bar.WaiterUp && (bar.HostAtPost || deliverWait > 300)) || deliverWait > 2500)
                {
                    fetched = true;
                    ReadyForNextToil();
                }
            };
            t.defaultCompleteMode = ToilCompleteMode.Never;
            t.handlingFacing = true;
            return t;
        }

        // The line on the inspect pane: what they ordered, or that they are waiting to.
        public string OrderLine()
        {
            if (dish != null)
            {
                string what = (dishName.NullOrEmpty() ? "" : "\"" + dishName + "\", ") + dish.label + " (" + ((QualityCategory)Mathf.Clamp(quality, 0, 6)).GetLabel() + ")";
                if (PlateWaiting) return "Order: " + what + ", on its way";
                return "Eating: " + what;
            }
            string wants;
            ThingDef usual = Regulars.Usual(pawn);
            if (usual != null) wants = "the usual, " + usual.label;
            else if (pointed != null) wants = "the " + pointed.label + " they pointed at";
            else wants = Diners.TasteLabel(Diners.Taste(pawn));
            Building_SushiBar bar = Bar;
            string patience = "";
            if (bar != null && bar.Spawned)
            {
                int most = Mathf.Max(1, bar.PatienceAt(pawn.Position));
                patience = " Patience: " + Mathf.Clamp(100 - waited * 100 / most, 0, 100) + "%.";
            }
            if (!atTable) return "Waiting at the counter (fancies " + wants + ")." + patience;
            if (tableStage == 0) return "Waiting to order (fancies " + wants + ")." + patience;
            return "Order: " + wants + ", waiting for the plate." + patience;
        }
    }

    // TABLE SERVICE: the waiter's whole job. One toil that walks between the tables, the pass and the post: take an
    // order, take the orders to the pass, take up the plates there, bring them to the tables, and stand by the bar when
    // there is nothing to do. It never ends by itself; the bar (and the think-tree patch) keeps the waiter at it.
    public class JobDriver_WaitTables : JobDriver
    {
        const int Decide = 0, ToOrder = 1, Ordering = 2, ToPass = 3, AtPass = 4, ToTable = 5, ToPost = 6, AtPost = 7;
        int mode, timer;
        Pawn target;
        List<Pawn> carrying = new List<Pawn>();
        readonly Dictionary<int, int> skip = new Dictionary<int, int>();       // diners out of reach, until when (not saved)

        Building_SushiBar Bar { get { return job.targetA.Thing as Building_SushiBar; } }

        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref mode, "osWaitMode");
            Scribe_Values.Look(ref timer, "osWaitTimer");
            Scribe_References.Look(ref target, "osWaitTarget");
            Scribe_Collections.Look(ref carrying, "osWaitCarrying", LookMode.Reference);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (carrying == null) carrying = new List<Pawn>();
                carrying.RemoveAll(delegate(Pawn p) { return p == null; });
            }
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            Toil work = ToilMaker.MakeToil("OS_WaitTables");
            work.tickAction = delegate
            {
                try { Step(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] waiting tables: " + e, 81231007); mode = Decide; }
            };
            work.defaultCompleteMode = ToilCompleteMode.Never;
            work.handlingFacing = true;
            yield return work;
        }

        JobDriver_DineAtBar Diner(Building_SushiBar bar, Pawn p) { return bar.TableDriver(p); }

        void Step()
        {
            Building_SushiBar bar = Bar;
            if (bar == null || !bar.Spawned || bar.waiter != pawn) { EndJobWith(JobCondition.Succeeded); return; }
            if (pawn.IsHashIntervalTick(60) && bar.WaiterShouldBreak(pawn)) { EndJobWith(JobCondition.InterruptForced); return; }
            switch (mode)
            {
                case ToOrder:
                    {
                        if (Diner(bar, target) == null) { mode = Decide; return; }
                        if (pawn.pather.Moving) return;
                        if (!pawn.Position.AdjacentTo8WayOrInside(target.Position)) { mode = Decide; return; }
                        mode = Ordering;
                        timer = Mathf.Max(60, 240 - 9 * BarTables.Social(pawn));       // the better with people, the quicker
                        MoteMaker.ThrowText(pawn.DrawPos, pawn.Map, "Taking the order", new Color(0.85f, 0.95f, 1f), 3f);
                        return;
                    }
                case Ordering:
                    {
                        JobDriver_DineAtBar d = Diner(bar, target);
                        if (d == null) { mode = Decide; return; }
                        pawn.rotationTracker.FaceTarget(target);
                        if (--timer > 0) return;
                        if (d.tableStage < 1) { d.tableStage = 1; d.orderedAt = Find.TickManager.TicksGame; }
                        mode = Decide;
                        return;
                    }
                case ToPass:
                    {
                        if (pawn.pather.Moving) return;
                        if (!AtPassNow(bar)) { mode = Decide; return; }
                        mode = AtPass;
                        timer = 0;
                        return;
                    }
                case AtPass:
                    {
                        pawn.rotationTracker.FaceTarget(bar);
                        if (++timer % 10 != 0) return;
                        List<Pawn> diners = bar.TableDinersNow();
                        bool cooking = false;
                        for (int i = 0; i < diners.Count; i++)
                        {
                            JobDriver_DineAtBar d = Diner(bar, diners[i]);
                            if (d == null) continue;
                            if (d.tableStage == 1) d.tableStage = 2;           // the order is in
                            if (d.PlateWaiting && !carrying.Contains(diners[i]))
                            {
                                carrying.Add(diners[i]);
                                MoteMaker.ThrowText(pawn.DrawPos, pawn.Map, "Takes up the plate for " + diners[i].LabelShort, new Color(0.95f, 0.9f, 0.7f), 3f);
                            }
                            else if (d.tableStage == 2 && !d.HasPlate) cooking = true;
                        }
                        if (cooking && timer < 900) return;        // the rest are nearly plated: wait for them
                        mode = Decide;
                        return;
                    }
                case ToTable:
                    {
                        JobDriver_DineAtBar d = Diner(bar, target);
                        if (d == null || !d.PlateWaiting) { carrying.Remove(target); mode = Decide; return; }
                        if (pawn.pather.Moving) return;
                        if (!pawn.Position.AdjacentTo8WayOrInside(target.Position)) { mode = Decide; return; }
                        d.delivered = true;
                        d.servedBy = pawn;
                        carrying.Remove(target);
                        bar.TableServed(pawn);
                        MoteMaker.ThrowText(target.DrawPos, target.Map, "Served by " + pawn.LabelShort, new Color(0.85f, 1f, 0.85f), 3f);
                        mode = Decide;
                        return;
                    }
                case ToPost:
                    {
                        if (pawn.pather.Moving) return;
                        mode = AtPost;
                        timer = 0;
                        return;
                    }
                case AtPost:
                    {
                        pawn.rotationTracker.FaceTarget(bar);
                        if (++timer % 30 != 0) return;
                        mode = Decide;
                        Choose(bar, true);
                        return;
                    }
                default:
                    Choose(bar, false);
                    return;
            }
        }

        bool AtPassNow(Building_SushiBar bar)
        {
            IntVec3 post = bar.WaiterPost(pawn);
            return post.IsValid ? pawn.Position == post : pawn.CanReachImmediate(bar, PathEndMode.Touch);
        }

        bool Skipped(Pawn p, int now)
        {
            int until;
            return skip.TryGetValue(p.thingIDNumber, out until) && now < until;
        }

        bool GoTo(Pawn p, int next, int now)
        {
            if (pawn.Position.AdjacentTo8WayOrInside(p.Position)) { target = p; mode = next; return true; }
            if (!pawn.CanReach(p, PathEndMode.Touch, Danger.Some)) { skip[p.thingIDNumber] = now + 600; return false; }
            target = p;
            mode = next;
            pawn.pather.StartPath(p, PathEndMode.Touch);
            return true;
        }

        void GoPass(Building_SushiBar bar, int next)
        {
            IntVec3 post = bar.WaiterPost(pawn);
            mode = next;
            timer = 0;
            if (AtPassNow(bar)) { mode = next == ToPass ? AtPass : AtPost; return; }
            if (post.IsValid) pawn.pather.StartPath(post, PathEndMode.OnCell);
            else if (pawn.CanReach(bar, PathEndMode.Touch, Danger.Some)) pawn.pather.StartPath(bar, PathEndMode.Touch);
            else mode = AtPost;         // nowhere to stand: wait where they are
        }

        // What next: plates in hand first, then plates waiting at the pass, then orders to take (unless the orders in
        // hand have waited long enough), then orders to hand in, then the post.
        void Choose(Building_SushiBar bar, bool idle)
        {
            int now = Find.TickManager.TicksGame;
            if (skip.Count > 20) skip.Clear();
            carrying.RemoveAll(delegate(Pawn p) { JobDriver_DineAtBar cd = bar.TableDriver(p); return cd == null || !cd.PlateWaiting; });
            Pawn nearest = null;
            float near = float.MaxValue;
            for (int i = 0; i < carrying.Count; i++)
            {
                float dist = carrying[i].Position.DistanceToSquared(pawn.Position);
                if (dist < near && !Skipped(carrying[i], now)) { near = dist; nearest = carrying[i]; }
            }
            if (nearest != null && GoTo(nearest, ToTable, now)) return;

            List<Pawn> diners = bar.TableDinersNow();
            bool plated = false, cooking = false;
            int inHand = 0, oldest = now;
            Pawn toOrder = null;
            int longest = -1;
            for (int i = 0; i < diners.Count; i++)
            {
                JobDriver_DineAtBar d = bar.TableDriver(diners[i]);
                if (d == null) continue;
                if (d.PlateWaiting) { plated = true; continue; }
                if (d.HasPlate) continue;
                if (d.tableStage == 1) { inHand++; oldest = Math.Min(oldest, d.orderedAt); }
                else if (d.tableStage >= 2) cooking = true;
                else if (d.tableStage == 0 && d.Waited > longest && !Skipped(diners[i], now) && diners[i].Position == diners[i].CurJob.targetB.Cell)
                { longest = d.Waited; toOrder = diners[i]; }
            }
            if (plated) { GoPass(bar, ToPass); return; }
            if (inHand > 0 && (toOrder == null || inHand >= 3 || now - oldest > 600)) { GoPass(bar, ToPass); return; }
            if (toOrder != null && GoTo(toOrder, ToOrder, now)) return;
            if (inHand > 0 || cooking) { GoPass(bar, ToPass); return; }
            if (idle) { mode = AtPost; return; }
            GoPass(bar, ToPost);
        }
    }
}
