// The Extra Hand (Basic; keeper's desk + a meal). A presence that takes a seat at the table. It is barely there: a
// faint, wet chair-shaped shape (the body graphic is drawn at low alpha; this file draws it more solid when it sits,
// when it is in a bed and when it has been struck). At breakfast, lunch and dinner it walks up from the water, pulls
// a chair out at one of the colony's tables, sits through the meal and eats one meal from the stores. Everyone who
// eats at that table while it sits there loses a little of their mind. Each day one colonist starts missing someone
// who never existed (a new name every day, often with one of the colony's family names). If nobody lays a place for
// it at the keeper's desk (a name in the ledger and a meal) for two days, then at night it TAKES someone's place:
// the colonist sleeping alone, farthest from anyone else, wakes up in the water, half drowned, and the Extra Hand is
// lying in their bed. Struck, it shows itself, fights weakly, and runs back into the water.
//
// Barely there, but it leaves signs (Life.cs, <life> in its def): where it waits in the shallows there are rings on
// the water with nothing standing in them; the chair it sits in drips (a wet patch under the place that was not
// laid); seated, it comes and goes with its breathing instead of sitting there like a stain. It does not step: it
// glides. In a bed it lies dead still; fighting, it shakes.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas.Tides.Species
{
    public enum ExtraHandState { Waiting, ToTable, Seated, Returning, InBed, Fighting, Fleeing }

    public class ExtraHand : TideBehaviour
    {
        const string P = "OS_Tide_ExtraHand_";
        const string TexPath = "OpenSeas/Tides/ExtraHand";
        public ExtraHandState state = ExtraHandState.Waiting;
        int stateSince;
        Building table, seat;
        IntVec3 seatCell = IntVec3.Invalid;
        IntVec3 waterTarget = IntVec3.Invalid;
        IntVec3 lieCell = IntVec3.Invalid;          // the bed (or floor) it took
        bool ate;
        int lastMeal = -9999999, lastFed, arrivedAt, lastMissing = -9999999, lastReplace = -9999999, revealedUntil = -1, fightUntil;
        string lastName;
        Pawn attacker, drowning, bedOwner;
        int drowningUntil;
        Building_Bed bed;
        readonly HashSet<int> sharedWith = new HashSet<int>();   // per sitting, not saved
        bool sawInBedGiven;

        float HourOfDay { get { return GenLocalDate.HourFloat(Map); } }
        bool Night { get { float h = HourOfDay; return h >= 23f || h < 5f; } }
        void SetState(ExtraHandState s) { state = s; stateSince = Now; }
        int InState { get { return Now - stateSince; } }
        bool Hurt { get { return Body.health != null && Body.health.summaryHealth.SummaryHealthPercent < 0.5f; } }
        bool MealTime { get { float h = HourOfDay; return (h >= 7f && h < 9f) || (h >= 12f && h < 14f) || (h >= 18f && h < 20f); } }
        int DaysUnfed { get { return (Now - Mathf.Max(lastFed, arrivedAt)) / Day; } }

        // ------------------------------------------------------------------ arrival
        public override void Arrive()
        {
            arrivedAt = Now;
            lastFed = Now;
            lastMissing = Now - Day / 2;   // the first name comes within the day
            SetState(ExtraHandState.Waiting);
        }

        public override string ArrivalLetterText()
        {
            return "The cook has set out one plate too many. Nobody can say who it was for.\n\n"
                + "Down on the beach there is a chair standing in the shallows, facing the colony, as if it had been pulled out for someone. "
                + "It is hard to look at directly. When you look away it is somewhere else.\n\n"
                + "Everyone remembers who used to sit there. Nobody gives the same name. Perhaps someone should write the name down, and keep a place laid.";
        }

        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatSmall; }

        public override void OnSpawned(bool respawningAfterLoad)
        {
            if (!respawningAfterLoad && comp.arrived) { attacker = null; bed = null; seat = null; table = null; SetState(ExtraHandState.Returning); }
        }

        // ------------------------------------------------------------------ the mind
        public override void TickInterval()
        {
            if (!Body.Spawned) return;
            Map map = Map;
            TickDrowning(map);
            TickMissing(map);
            Drip(map);

            switch (state)
            {
                case ExtraHandState.Waiting:
                    if (TryTakePlace(map)) break;
                    if (MealTime && Now - lastMeal > Hour * 4 && TideKit.Colonists(map).Count > 0)
                    {
                        lastMeal = Now;
                        if (PickSeat(map)) { SetState(ExtraHandState.ToTable); TideKit.Force(Body, GotoOrWait(seatCell, LocomotionUrgency.Walk)); }
                    }
                    break;
                case ExtraHandState.ToTable:
                    if (table == null || table.Destroyed || !table.Spawned || InState > Hour * 3) { SetState(ExtraHandState.Returning); break; }
                    if (Body.Position == seatCell)
                    {
                        SetState(ExtraHandState.Seated);
                        ate = false;
                        sharedWith.Clear();
                        TideKit.Play(P + "Scrape", Body);
                        if (Body.rotationTracker != null) Body.rotationTracker.FaceCell(table.Position);
                    }
                    break;
                case ExtraHandState.Seated: TickSeated(map); break;
                case ExtraHandState.Returning:
                    if (InWater(map) || InState > Hour * 5) SetState(ExtraHandState.Waiting);
                    break;
                case ExtraHandState.InBed: TickInBed(map); break;
                case ExtraHandState.Fighting:
                    if (Now > fightUntil || Hurt || attacker == null || attacker.Dead || attacker.Downed || !attacker.Spawned)
                    {
                        attacker = null;
                        SetState(ExtraHandState.Fleeing);
                        TideKit.Force(Body, GotoOrWait(WaterFrom(map), LocomotionUrgency.Sprint));
                    }
                    break;
                case ExtraHandState.Fleeing:
                    if (InWater(map) || InState > Hour * 2)
                    {
                        TideKit.MakeNeutral(Body);
                        SetState(ExtraHandState.Waiting);
                    }
                    break;
            }
        }

        void TickSeated(Map map)
        {
            if (table == null || table.Destroyed || !table.Spawned || InState > Hour * 3 / 2 || Body.Position != seatCell)
            {
                SetState(ExtraHandState.Returning);
                return;
            }
            if (!ate && InState > Hour * 2 / 5)
            {
                ate = true;
                if (!comp.Quiet) EatFromStores(map);
                TideKit.Play(P + "Spoon", Body);
            }
            if (comp.Quiet) return;
            // whoever eats at the same table while it sits there
            foreach (Pawn p in TideKit.Colonists(map))
            {
                if (p.CurJobDef != JobDefOf.Ingest || !p.Position.InHorDistOf(seatCell, 4.5f)) continue;
                TideKit.Sanity(p, -0.0015f);
                if (sharedWith.Add(p.thingIDNumber))
                {
                    TideKit.Thought(p, P + "SharedTable");
                    if (Rand.Chance(0.4f)) TideKit.Play(P + "Spoon", Body);
                }
            }
        }

        void EatFromStores(Map map)
        {
            Thing best = null; float bestD = float.MaxValue;
            foreach (SlotGroup g in map.haulDestinationManager.AllGroupsListForReading)
                foreach (Thing t in g.HeldThings)
                {
                    if (!t.Spawned || !t.def.IsIngestible || t.def.ingestible == null || !t.def.ingestible.IsMeal || t.IsForbidden(Faction.OfPlayer)) continue;
                    float d = t.Position.DistanceTo(seatCell);
                    if (d < bestD) { bestD = d; best = t; }
                }
            if (best != null) best.SplitOff(1).Destroy(DestroyMode.Vanish);
        }

        void TickInBed(Map map)
        {
            float h = HourOfDay;
            if ((bed != null && (bed.Destroyed || !bed.Spawned)) || !lieCell.IsValid || (h >= 7f && h < 22f) || InState > Hour * 10)
            {
                bed = null; bedOwner = null;
                SetState(ExtraHandState.Returning);
                return;
            }
            if (sawInBedGiven) return;
            foreach (Pawn p in TideKit.Colonists(map))
            {
                if (p == bedOwner || p.Downed || !RestUtility.Awake(p) || !TideKit.CanSee(p) || !p.Position.InHorDistOf(Body.Position, 8f)) continue;
                if (!GenSight.LineOfSight(p.Position, Body.Position, map)) continue;
                sawInBedGiven = true;
                TideKit.Sanity(p, -0.015f);
                TideKit.Thought(p, P + "SawInBed");
                TideKit.Play(P + "Whisper", Body);
                break;
            }
        }

        // ------------------------------------------------------------------ someone who never existed
        void TickMissing(Map map)
        {
            if (comp.Quiet || Now - lastMissing < Day || HourOfDay < 9f) return;
            List<Pawn> cols = TideKit.Colonists(map);
            if (cols.Count == 0) return;
            lastMissing = Now;
            Pawn p = cols.RandomElement();
            lastName = NewName(map);
            GiveMissing(p, lastName);
            TideKit.Sanity(p, -0.01f);
            TideKit.Say(p, "..." + lastName + "?", false, new Color(0.7f, 0.74f, 0.78f));
            TideKit.Play(P + "Whisper", p);
            Messages.Message(p.LabelShortCap + " keeps setting a place at the table for " + lastName + ". Nobody else remembers anyone called " + lastName + ".", new LookTargets(p), MessageTypeDefOf.NegativeEvent, false);
        }

        static void GiveMissing(Pawn p, string name)
        {
            if (p == null || p.needs == null || p.needs.mood == null) return;
            ThoughtDef def = DefDatabase<ThoughtDef>.GetNamedSilentFail(P + "Missing");
            if (def == null) return;
            MemoryThoughtHandler mem = p.needs.mood.thoughts.memories;
            mem.RemoveMemoriesOfDef(def);
            Thought_Memory t = ThoughtMaker.MakeThought(def) as Thought_Memory;
            if (t == null) return;
            ExtraHandMissingThought named = t as ExtraHandMissingThought;
            if (named != null) named.missingName = name;
            mem.TryGainMemory(t, null);
        }

        static readonly string[] FallbackNames = { "Mara", "Ines", "Tobias", "Ada", "Simon", "Kate", "Noor", "Elias", "Ruth", "Jonah" };

        // A first name from the game's name bank; half the time with one of the colony's own family names.
        static string NewName(Map map)
        {
            string first = null;
            try
            {
                NameBank bank = PawnNameDatabaseShuffled.BankOf(PawnNameCategory.HumanStandard);
                if (bank != null) first = bank.GetName(PawnNameSlot.First, Rand.Bool ? Gender.Female : Gender.Male, false);
            }
            catch (Exception) { }
            if (first.NullOrEmpty()) first = FallbackNames.RandomElement();
            if (map != null && Rand.Chance(0.5f))
            {
                var lasts = new List<string>();
                foreach (Pawn c in TideKit.Colonists(map)) { NameTriple n = c.Name as NameTriple; if (n != null && !n.Last.NullOrEmpty()) lasts.Add(n.Last); }
                if (lasts.Count > 0) first += " " + lasts.RandomElement();
            }
            return first;
        }

        // ------------------------------------------------------------------ taking a place
        bool TryTakePlace(Map map)
        {
            if (comp.Quiet || !Night || Now - Mathf.Max(lastFed, arrivedAt) < Day * 2 || Now - lastReplace < Day) return false;
            List<Pawn> cols = TideKit.Colonists(map);
            Pawn victim = null; float best = 4f;
            foreach (Pawn p in cols)
            {
                if (p.Dead || p.Downed || p.Drafted || RestUtility.Awake(p) || p.InMentalState) continue;
                float nearest = 999f;
                foreach (Pawn q in cols) if (q != p) nearest = Mathf.Min(nearest, q.Position.DistanceTo(p.Position));
                if (nearest > best) { best = nearest; victim = p; }
            }
            if (victim == null) return false;
            IntVec3 water = TideKit.NearestWater(map, victim.Position, 56);
            IntVec3 cell;
            if (!water.IsValid || !TideKit.TryWaterCellNear(map, water, 4, null, out cell)) return false;
            Building_Bed b = RestUtility.CurrentBed(victim);
            IntVec3 from = victim.Position;
            if (victim.jobs != null) victim.jobs.StopAll(false, true);
            if (!TideKit.Teleport(victim, cell)) return false;
            TideKit.Stun(victim, 180, Body);
            TideKit.Play(P + "Gasp", victim);
            HediffDef drown = DefDatabase<HediffDef>.GetNamedSilentFail("AC_Drowning");
            if (drown != null) HealthUtility.AdjustSeverity(victim, drown, 0.2f);
            drowning = victim;
            drowningUntil = Now + 1500;
            TideKit.Sanity(victim, -0.03f);
            TideKit.Thought(victim, P + "InMyBed");
            lastFed = Now;
            lastReplace = Now;
            // it lies down where they were
            bed = b;
            bedOwner = victim;
            sawInBedGiven = false;
            IntVec3 lie = b != null ? b.Position : from;
            lieCell = lie;
            if (!TideKit.Teleport(Body, lie)) TideKit.Force(Body, GotoOrWait(lie, LocomotionUrgency.Walk));
            SetState(ExtraHandState.InBed);
            Find.LetterStack.ReceiveLetter("A place taken",
                victim.LabelShortCap + " went to sleep alone and woke up in the water, choking, with no memory of walking there.\n\n"
                + (b != null ? "Something is lying in " + victim.LabelShortCap + "'s bed. It is hard to look at directly." : "Something is lying where " + victim.LabelShortCap + " slept.")
                + "\n\nNobody laid a place for it. So it took one.", LetterDefOf.ThreatSmall, new LookTargets(victim));
            return true;
        }

        // The one it put in the water: blunt "drowning" if Ocean Overhaul's drowning is missing.
        void TickDrowning(Map map)
        {
            if (drowning == null) return;
            if (!TideKit.Alive(drowning) || !drowning.Spawned || drowning.Map != map || Now > drowningUntil || !TideKit.IsWater(drowning.Position, map)) { drowning = null; return; }
            HediffDef drown = DefDatabase<HediffDef>.GetNamedSilentFail("AC_Drowning");
            if (drown != null) HealthUtility.AdjustSeverity(drowning, drown, 0.012f);
            else if (Rand.Chance(0.5f)) TideKit.Hurt(drowning, 2f, Body, DamageDefOf.Blunt);
        }

        // ------------------------------------------------------------------ places
        bool PickSeat(Map map)
        {
            table = null; seat = null; seatCell = IntVec3.Invalid;
            float bestScore = float.MinValue;
            foreach (Building b in map.listerBuildings.allBuildingsColonist)
            {
                if (b.def == null || !b.def.IsTable || !b.Spawned || !Bands.InSea(map, b.Position)) continue;
                foreach (IntVec3 c in GenAdj.CellsAdjacentCardinal(b))
                {
                    if (!c.InBounds(map) || !c.Walkable(map)) continue;
                    Building chair = null;
                    foreach (Thing t in c.GetThingList(map))
                        if (t.def.building != null && t.def.building.isSittable) { chair = t as Building; break; }
                    float score = (chair != null ? 100f : 0f) - c.DistanceTo(Body.Position) * 0.1f;
                    Pawn sitter = c.GetFirstPawn(map);
                    if (sitter != null && sitter != Body) score -= 200f;
                    if (score <= bestScore) continue;
                    if (!Body.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) continue;
                    bestScore = score; table = b; seat = chair; seatCell = c;
                }
            }
            return table != null;
        }

        bool InWater(Map map)
        {
            IntVec3 c = Body.Position;
            if (!TideKit.IsWater(c, map)) return !WaterFrom(map).IsValid;
            return TideKit.DistanceToLand(map, c) >= 1 || (waterTarget.IsValid && c.DistanceTo(waterTarget) < 1.5f);
        }

        IntVec3 WaterFrom(Map map)
        {
            if (waterTarget.IsValid && waterTarget.InBounds(map) && TideKit.IsWater(waterTarget, map) && waterTarget.DistanceTo(Body.Position) < 70f && Body.CanReach(waterTarget, PathEndMode.OnCell, Danger.Deadly)) return waterTarget;
            waterTarget = IntVec3.Invalid;
            IntVec3 w = TideKit.NearestWater(map, Body.Position, 56);
            IntVec3 r;
            if (w.IsValid && TideKit.TryWaterCellNear(map, w, 3, Body, out r)) waterTarget = r;
            else if (comp.home.IsValid && comp.home.InBounds(map) && Body.CanReach(comp.home, PathEndMode.OnCell, Danger.Deadly)) waterTarget = comp.home;
            return waterTarget;
        }

        Job GotoOrWait(IntVec3 c, LocomotionUrgency urgency)
        {
            if (!c.IsValid || c == Body.Position) return TideKit.Wait(180);
            return TideKit.Goto(c, urgency, 1500);
        }

        // ------------------------------------------------------------------ jobs
        public override Job TryGiveJob()
        {
            if (Body.Downed || !Body.Spawned) return null;
            Map map = Map;
            switch (state)
            {
                case ExtraHandState.ToTable:
                    if (seatCell.IsValid && Body.CanReach(seatCell, PathEndMode.OnCell, Danger.Deadly)) return GotoOrWait(seatCell, LocomotionUrgency.Walk);
                    SetState(ExtraHandState.Returning);
                    break;
                case ExtraHandState.Seated:
                    if (table != null && Body.rotationTracker != null) Body.rotationTracker.FaceCell(table.Position);
                    return TideKit.Wait(300);
                case ExtraHandState.InBed:
                    if (lieCell.IsValid && Body.Position != lieCell && Body.CanReach(lieCell, PathEndMode.OnCell, Danger.Deadly)) return GotoOrWait(lieCell, LocomotionUrgency.Walk);
                    return TideKit.Wait(600);
                case ExtraHandState.Fighting:
                    if (attacker != null && attacker.Spawned && !attacker.Downed && Body.CanReach(attacker, PathEndMode.Touch, Danger.Deadly)) return TideKit.Attack(attacker, 600);
                    break;
                case ExtraHandState.Fleeing:
                    return GotoOrWait(WaterFrom(map), LocomotionUrgency.Sprint);
            }
            // Waiting / Returning: back to the shallows, standing like a chair someone pulled out and forgot.
            if (!TideKit.IsWater(Body.Position, map))
            {
                IntVec3 w = WaterFrom(map);
                if (w.IsValid && w != Body.Position) return TideKit.Goto(w, LocomotionUrgency.Walk, 1500);
            }
            if (state == ExtraHandState.Returning) SetState(ExtraHandState.Waiting);
            Job wait = TideKit.Wait(Rand.Range(400, 900));
            IntVec3 col = Colony(map);
            if (col.IsValid && col != Body.Position && Body.rotationTracker != null) Body.rotationTracker.FaceCell(col);
            return wait;
        }

        static IntVec3 Colony(Map map)
        {
            int n = 0; long x = 0, z = 0;
            foreach (Pawn p in TideKit.Colonists(map)) { x += p.Position.x; z += p.Position.z; n++; }
            return n == 0 ? IntVec3.Invalid : new IntVec3((int)(x / n), 0, (int)(z / n));
        }

        // ------------------------------------------------------------------ reactions
        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            if (Body.Dead || Body.Downed) return;
            revealedUntil = Now + Hour * 4;
            Pawn by = dinfo.Instigator as Pawn;
            if (state == ExtraHandState.Fleeing) return;
            if (Hurt || by == null || by == Body)
            {
                SetState(ExtraHandState.Fleeing);
                TideKit.Force(Body, GotoOrWait(WaterFrom(Map), LocomotionUrgency.Sprint));
                return;
            }
            if (state != ExtraHandState.Fighting)
            {
                bed = null; bedOwner = null;
                TideKit.MakeHostile(Body);
                SetState(ExtraHandState.Fighting);
                fightUntil = Now + Rand.Range(360, 660);
                TideKit.Play(P + "Whisper", Body);
            }
            attacker = by;
            if (!TideKit.Doing(Body, JobDefOf.AttackMelee, attacker) && Body.CanReach(attacker, PathEndMode.Touch, Danger.Deadly)) TideKit.Force(Body, TideKit.Attack(attacker, 600));
        }

        public override void OnDowned()
        {
            attacker = null; bed = null; bedOwner = null; table = null; seat = null;
            revealedUntil = Now + Hour * 24;
            // downed while fighting it is still in the Entities faction: Fleeing walks it back to the water and makes
            // it neutral there (Waiting would leave it hostile for good)
            SetState(TideKit.Hostile(Body) ? ExtraHandState.Fleeing : ExtraHandState.Waiting);
        }

        public override void OnStudied(Pawn studier)
        {
            // whoever studies it starts to remember someone too
            if (studier == null || studier.Dead) return;
            lastName = NewName(studier.MapHeld);
            GiveMissing(studier, lastName);
            TideKit.Sanity(studier, -0.01f);
        }

        // ------------------------------------------------------------------ drawing: more there than it should be
        static readonly Material[] mats = new Material[11];
        static Mesh mesh;

        public override void DrawExtra()
        {
            float a = 0f;
            if (revealedUntil > Now) a = Mathf.Clamp01((revealedUntil - Now) / 900f) * 0.85f;
            if (state == ExtraHandState.InBed || state == ExtraHandState.Fighting) a = Mathf.Max(a, 0.8f);
            else if (state == ExtraHandState.Seated) a = Mathf.Max(a, 0.3f + 0.14f * Mathf.Sin(Now / 60f * 1.7f));     // it comes and goes as it breathes
            if (Body.Downed) a = Mathf.Max(a, 0.7f);
            int step = Mathf.Clamp(Mathf.RoundToInt(a * 10f), 0, 10);
            if (step == 0) return;
            if (mats[step] == null) mats[step] = MaterialPool.MatFrom(TexPath, ShaderDatabase.Transparent, new Color(1f, 1f, 1f, step / 10f));
            if (mesh == null) mesh = MeshPool.GridPlane(new Vector2(1.9f, 1.9f));
            Vector3 at = TideLife.DrawPos(comp);            // (where its faint sprite is: Life.cs moves that)
            at.y += 0.01f;
            GenDraw.DrawMeshNowOrLater(mesh, at, Quaternion.identity, mats[step], false);
        }

        public override void LifePose(LifePose pose)
        {
            if (state == ExtraHandState.InBed) pose.still = true;
            else if (state == ExtraHandState.Fighting) pose.shake = 0.02f;
        }

        // The chair it sits in drips.
        int lastDrip;
        void Drip(Map map)
        {
            if (state != ExtraHandState.Seated || Now - lastDrip < 420) return;
            lastDrip = Now;
            ThingDef water = DefDatabase<ThingDef>.GetNamedSilentFail("Filth_Water");
            if (water != null) FilthMaker.TryMakeFilth(Body.Position, map, water, 1, FilthSourceFlags.None, true);
        }

        // ------------------------------------------------------------------ the keeper's desk
        public override string ServiceLabel { get { return "Enter a name and leave a meal"; } }

        public override IEnumerable<KeyValuePair<string, int>> ServiceOptions()
        {
            string n = lastName.NullOrEmpty() ? "one more name" : "\"" + lastName + "\"";
            yield return new KeyValuePair<string, int>("Write " + n + " in the ledger and leave a meal", 0);
        }

        public override bool Pay(ShoreStation at, int reply)
        {
            return TideKit.TakeNear(at, t => t.def.IsIngestible && t.def.ingestible != null && t.def.ingestible.IsMeal, 1, "meal");
        }

        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            lastFed = Now;
            comp.Settle(24);
            if (Body.Spawned)
            {
                TideKit.Play(P + "Whisper", Body);
                TideKit.Say(Body, lastName.NullOrEmpty() ? "..." : "..." + lastName + ".", false, new Color(0.7f, 0.74f, 0.78f));
            }
            return true;
        }

        // ------------------------------------------------------------------ text
        public override string InspectExtra()
        {
            string s;
            switch (state)
            {
                case ExtraHandState.ToTable: s = "Going up to the table."; break;
                case ExtraHandState.Seated: s = "Sitting at the table."; break;
                case ExtraHandState.InBed: s = "Lying in " + (bedOwner != null ? bedOwner.LabelShort + "'s" : "someone's") + " bed."; break;
                case ExtraHandState.Fighting: s = "Seen."; break;
                case ExtraHandState.Fleeing: s = "Going back into the water."; break;
                default: s = "Standing in the shallows, facing the colony."; break;
            }
            if (!lastName.NullOrEmpty()) s += "\nThe colony keeps remembering someone called " + lastName + ".";
            if (Body.Spawned && !comp.Quiet)
            {
                int d = DaysUnfed;
                s += d >= 2 ? "\nNo place has been laid for it in " + d + " days. Nobody should sleep alone." : "\nDays since a place was laid: " + d + ".";
            }
            return s;
        }

        public override string MindContext(Pawn about)
        {
            if (about == null || about.Map != Map) return null;
            string s = "A barely-visible presence from the sea (the Extra Hand) sits at the colony's table at mealtimes and eats a meal.";
            if (!lastName.NullOrEmpty()) s += " Colonists keep remembering a person called " + lastName + " who never existed.";
            return s;
        }

        public override IEnumerable<Gizmo> Gizmos()
        {
            if (!Prefs.DevMode || !Body.Spawned) yield break;
            yield return new Command_Action { defaultLabel = "DEV: sit now", icon = Body.def.uiIcon, action = () => { lastMeal = Now; if (PickSeat(Map)) { SetState(ExtraHandState.ToTable); TideKit.Force(Body, GotoOrWait(seatCell, LocomotionUrgency.Walk)); } } };
            yield return new Command_Action { defaultLabel = "DEV: unfed 3 days", icon = Body.def.uiIcon, action = () => { lastFed = Now - Day * 3; arrivedAt = Now - Day * 3; lastReplace = -9999999; } };
            yield return new Command_Action { defaultLabel = "DEV: missing name", icon = Body.def.uiIcon, action = () => { lastMissing = -9999999; } };
        }

        public override void ExposeData()
        {
            if (Scribe.mode == LoadSaveMode.Saving)
            {
                if (table != null && table.Destroyed) table = null;
                if (seat != null && seat.Destroyed) seat = null;
                if (bed != null && bed.Destroyed) bed = null;
                if (attacker != null && attacker.Destroyed) attacker = null;
                if (drowning != null && drowning.Destroyed) drowning = null;
                if (bedOwner != null && bedOwner.Destroyed) bedOwner = null;
            }
            Scribe_Values.Look(ref state, "ehState", ExtraHandState.Waiting);
            Scribe_Values.Look(ref stateSince, "ehSince");
            Scribe_References.Look(ref table, "ehTable");
            Scribe_References.Look(ref seat, "ehSeat");
            Scribe_Values.Look(ref seatCell, "ehSeatCell", IntVec3.Invalid);
            Scribe_Values.Look(ref waterTarget, "ehWater", IntVec3.Invalid);
            Scribe_Values.Look(ref lieCell, "ehLie", IntVec3.Invalid);
            Scribe_Values.Look(ref ate, "ehAte");
            Scribe_Values.Look(ref lastMeal, "ehLastMeal", -9999999);
            Scribe_Values.Look(ref lastFed, "ehLastFed");
            Scribe_Values.Look(ref arrivedAt, "ehArrived");
            Scribe_Values.Look(ref lastMissing, "ehLastMissing", -9999999);
            Scribe_Values.Look(ref lastReplace, "ehLastReplace", -9999999);
            Scribe_Values.Look(ref revealedUntil, "ehRevealed", -1);
            Scribe_Values.Look(ref fightUntil, "ehFightUntil");
            Scribe_Values.Look(ref lastName, "ehName");
            Scribe_References.Look(ref attacker, "ehAttacker");
            Scribe_References.Look(ref drowning, "ehDrowning");
            Scribe_Values.Look(ref drowningUntil, "ehDrowningUntil");
            Scribe_References.Look(ref bed, "ehBed");
            Scribe_References.Look(ref bedOwner, "ehBedOwner");
            Scribe_Values.Look(ref sawInBedGiven, "ehSawInBed");
        }
    }

    // "Missing <name>": a memory of a colonist who never existed. The name is saved with the thought.
    public class ExtraHandMissingThought : Thought_Memory
    {
        public string missingName = "someone";

        public override string LabelCap { get { return ("missing " + missingName).CapitalizeFirst(); } }

        public override string Description
        {
            get
            {
                string d = CurStage != null && !CurStage.description.NullOrEmpty() ? CurStage.description : def.description;
                return (d ?? "").Replace("[NAME]", missingName);
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref missingName, "missingName", "someone");
        }
    }
}
