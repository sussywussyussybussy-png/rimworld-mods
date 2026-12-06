// The shore stations: buildings where a keeper performs the odd procedure that settles a nearby anomaly (answering
// a bell, an offering, silence at a rail, a cold cradle...). Which station serves which anomaly is in the anomaly's
// def (TideProperties.station); what the procedure costs and does is in its behaviour (Pay / Service).
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas.Tides
{
    public class ShoreStation : Building
    {
        public const float Reach = 45f;
        Pawn linked;
        internal Pawn orderedFor;        // the anomaly a keeper was sent for, when it is on another map (the sea under this ship)

        // A station on a ship's deck serves what is on the sea the ship floats on.
        Map Sea { get { return OpenSeas.Decks.Root(Map); } }
        IntVec3 SeaCell { get { return OpenSeas.Decks.IsDeck(Map) ? OpenSeas.Decks.SeaPos(this).ToIntVec3() : Position; } }

        public bool Powered
        {
            get
            {
                CompPowerTrader power = this.TryGetComp<CompPowerTrader>();
                return power == null || power.PowerOn;
            }
        }

        bool AvailableTo(Pawn specimen)
        {
            if (linked == null || !linked.Spawned || linked.Map != Sea) return true;
            TideEntity c = linked.TryGetComp<TideEntity>();
            return linked == specimen || c == null || c.station != this || !c.Quiet;
        }

        public override void ExposeData() { base.ExposeData(); Scribe_References.Look(ref linked, "tideLink"); Scribe_References.Look(ref orderedFor, "tideOrdered"); }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (Faction != Faction.OfPlayer) yield break;
            yield return new Command_Action
            {
                defaultLabel = "Assign keeper",
                defaultDesc = "Choose a nearby anomaly, the procedure, and the colonist who will carry it out.",
                icon = def.uiIcon,
                action = ChooseEntity
            };
        }

        void ChooseEntity()
        {
            var opts = new List<FloatMenuOption>();
            Map sea = Sea; IntVec3 here = SeaCell;
            foreach (Pawn p in sea.mapPawns.AllPawnsSpawned)
            {
                TideEntity c = p.TryGetComp<TideEntity>();
                if (c == null || c.Settings.station != def || !p.Position.InHorDistOf(here, Reach) || !Bands.InSea(sea, p.Position)) continue;
                Pawn specimen = p;
                opts.Add(new FloatMenuOption(p.LabelCap, AvailableTo(p) ? (Action)(() => ChooseAction(specimen)) : null));
            }
            if (opts.Count == 0) opts.Add(new FloatMenuOption("No anomaly this station can serve within " + (int)Reach + " cells.", null));
            Find.WindowStack.Add(new FloatMenu(opts));
        }

        void ChooseAction(Pawn p)
        {
            TideEntity c = p.TryGetComp<TideEntity>();
            var options = new List<FloatMenuOption>();
            foreach (KeyValuePair<string, int> o in c.Behaviour.ServiceOptions())
            {
                int reply = o.Value;
                options.Add(new FloatMenuOption(o.Key, () => ChooseKeeper(p, reply)));
            }
            Find.WindowStack.Add(new FloatMenu(options));
        }

        void ChooseKeeper(Pawn specimen, int reply)
        {
            var opts = new List<FloatMenuOption>();
            foreach (Pawn worker in Map.mapPawns.FreeColonistsSpawned)
            {
                Pawn who = worker;
                bool able = !who.Downed && !who.InMentalState && who.CanReserveAndReach(this, PathEndMode.Touch, Danger.Some);
                string label = who.LabelShortCap;
                if (who.skills != null) label += " (Social " + who.skills.GetSkill(SkillDefOf.Social).Level + ")";
                opts.Add(new FloatMenuOption(label, able ? (Action)(() => Order(who, specimen, reply)) : null));
            }
            if (opts.Count == 0) opts.Add(new FloatMenuOption("No keeper available.", null));
            Find.WindowStack.Add(new FloatMenu(opts));
        }

        void Order(Pawn worker, Pawn specimen, int reply)
        {
            // (an anomaly on another map, the sea under this ship, is not put in the job: the station remembers it)
            bool same = specimen.Map == Map;
            if (!same) orderedFor = specimen;
            Job j = same ? JobMaker.MakeJob(DefDatabase<JobDef>.GetNamed("OS_Tide_Tend"), this, specimen) : JobMaker.MakeJob(DefDatabase<JobDef>.GetNamed("OS_Tide_Tend"), this);
            j.count = reply;
            worker.jobs.TryTakeOrderedJob(j);
        }

        internal void Finish(Pawn worker, Pawn specimen, int reply)
        {
            TideEntity c = specimen.TryGetComp<TideEntity>();
            if (c == null || !specimen.Spawned || specimen.Map != Sea || !specimen.Position.InHorDistOf(SeaCell, Reach) || !AvailableTo(specimen) || !Powered || !c.Behaviour.StationOperational(this))
            {
                Messages.Message("The " + LabelShort + " cannot serve it now (occupied, out of range, unpowered or wrong conditions).", this, MessageTypeDefOf.RejectInput, false);
                return;
            }
            string why;
            if (!c.Behaviour.ReadyForService(out why)) { if (!why.NullOrEmpty()) Messages.Message(why, specimen, MessageTypeDefOf.RejectInput, false); return; }
            if (!c.Behaviour.Pay(this, reply)) return;
            c.lastService = Find.TickManager.TicksGame;
            c.station = this;
            if (c.Behaviour.Service(worker, this, reply))
            {
                linked = specimen;
                Messages.Message(specimen.LabelCap + " is settled at the " + LabelShort + ".", specimen, MessageTypeDefOf.PositiveEvent, false);
            }
        }
    }

    public class TendTide : JobDriver
    {
        // The anomaly to be tended: in the job, or (on the sea under a ship) remembered by the station.
        Pawn Specimen
        {
            get
            {
                Pawn s = job.targetB.Thing as Pawn;
                if (s != null) return s;
                ShoreStation st = job.targetA.Thing as ShoreStation;
                return st == null ? null : st.orderedFor;
            }
        }

        public override bool TryMakePreToilReservations(bool errorOnFailed) { return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed); }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedNullOrForbidden(TargetIndex.A);
            this.FailOn(delegate { Pawn s = Specimen; return s == null || !s.Spawned; });
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            Toil wait = Toils_General.Wait(300, TargetIndex.A);
            wait.WithProgressBarToilDelay(TargetIndex.A);
            yield return wait;
            Toil finish = ToilMaker.MakeToil();
            finish.initAction = () => { Pawn s = Specimen; if (s != null) ((ShoreStation)job.targetA.Thing).Finish(pawn, s, job.count); };
            finish.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return finish;
        }
    }
}
