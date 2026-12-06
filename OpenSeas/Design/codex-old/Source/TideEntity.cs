using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas.Tides
{
    public enum Kind { Underfoot, MarrowChoir, NinthBell, GoodNeighbour, Shipmates, ExtraHand, Heralds, Hail, Gorge, Hammerjaw, Table, Slick, Nacre, Log, PatientGuest, Again, Swallow, Sounding, WrongShore, Crew, Witnessed }

    public class TideProperties : CompProperties
    {
        public Kind species;
        public ThingDef station;
        public SoundDef call;
        public string rule;
        public TideProperties() { compClass = typeof(TideEntity); }
    }

    public partial class TideEntity : ThingComp
    {
        public TideProperties Settings { get { return (TideProperties)props; } }
        internal Pawn Body { get { return (Pawn)parent; } }
        internal Kind Species { get { return Settings.species; } }
        internal Pawn marked, keeper;
        internal ShoreStation station;
        internal Thing lastGift;
        internal IntVec3 homeWater = IntVec3.Invalid;
        internal int nextEvent = -1, due, quietUntil, lastService = -1, count, pendingStrokes, nextStroke;
        internal bool invited, hunting;
        public int Generation;
        internal Map Map { get { return parent.Map; } }
        internal int Now { get { return Find.TickManager.TicksGame; } }
        internal const int Day = 60000;
        public string Appointment { get { return Species == Kind.PatientGuest && marked != null ? "\n\n" + marked.LabelShortCap + " has " + HoursLeft() + " hours until the appointment." : ""; } }
        int HoursLeft() { return Math.Max(0, (due - Now + 2499) / 2500); }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_References.Look(ref marked, "tideMarked"); Scribe_References.Look(ref keeper, "tideKeeper");
            Scribe_References.Look(ref station, "tideStation"); Scribe_References.Look(ref lastGift, "tideGift");
            Scribe_Values.Look(ref homeWater, "tideHome", IntVec3.Invalid);
            Scribe_Values.Look(ref lastObservation, "tideObservation", -1);
            Scribe_Values.Look(ref nextEvent, "tideEvent", -1); Scribe_Values.Look(ref due, "tideDue");
            Scribe_Values.Look(ref quietUntil, "tideQuiet"); Scribe_Values.Look(ref lastService, "tideService", -1);
            Scribe_Values.Look(ref count, "tideCount"); Scribe_Values.Look(ref pendingStrokes, "tideStrokes");
            Scribe_Values.Look(ref nextStroke, "tideNextStroke"); Scribe_Values.Look(ref invited, "tideInvited");
            Scribe_Values.Look(ref hunting, "tideHunting"); Scribe_Values.Look(ref Generation, "tideGeneration");
        }

        internal void Arrive()
        {
            if (nextEvent >= 0 || !parent.Spawned) return;
            homeWater = parent.Position;
            marked = Nearest();
            if (Species == Kind.Heralds) marked = Weakest();
            nextEvent = Now + 5000;
            if (Species == Kind.NinthBell) nextEvent = AtHour(18);
            if (Species == Kind.PatientGuest)
            {
                nextEvent = AtHour(6);
                due = nextEvent + 2 * Day;
                if (marked != null) Say(marked.LabelShortCap + ", I will come on the third morning.");
            }
        }

        int AtHour(int hour)
        {
            float local = GenLocalDate.DayPercent(parent) * Day;
            int delta = (int)(hour * 2500 - local);
            return Now + (delta <= 0 ? delta + Day : delta);
        }

        bool InBand(Pawn p) { return p != null && !p.Dead && p.Spawned && p.Map == Map && Bands.InSea(Map, p.Position); }
        internal List<Pawn> Colonists() { return Map.mapPawns.FreeColonistsSpawned.Where(InBand).ToList(); }
        Pawn Nearest() { return Colonists().OrderBy(p => parent.Position.DistanceToSquared(p.Position)).FirstOrDefault(); }
        Pawn Weakest() { return Colonists().OrderBy(p => p.health.summaryHealth.SummaryHealthPercent).FirstOrDefault(); }
        internal bool Near(Thing t, float range) { return t != null && t.Spawned && t.Map == Map && t.Position.InHorDistOf(parent.Position, range); }
        internal bool Quiet { get { return quietUntil > Now && Near(station, 45) && station.Faction == Faction.OfPlayer && station.Operational(Species); } }

        public override string CompInspectStringExtra()
        {
            string info = Settings.rule;
            if (marked != null && (Species == Kind.PatientGuest || Species == Kind.Underfoot || Species == Kind.Heralds))
                info += "\nMarked: " + marked.LabelShortCap;
            if (Species == Kind.PatientGuest && due > 0) info += hunting ? "\nThe appointment has come due." : "\nAppointment in " + HoursLeft() + " h";
            if (Species == Kind.NinthBell && count > 0) info += "\nLast dusk count: " + count;
            if (parent.Spawned && Quiet) info += "\nContained at " + station.LabelShort + " for up to " + ((quietUntil - Now + 2499) / 2500) + " h";
            return info;
        }

        public override void CompTick()
        {
            base.CompTick();
            if (!parent.Spawned || Body.Dead) return;
            if (pendingStrokes > 0 && Now >= nextStroke) { Sound(); pendingStrokes--; nextStroke = Now + 75; }
            if (!parent.IsHashIntervalTick(250)) return;
            if (!Bands.InSea(Map, parent.Position)) return;
            Arrive();
            if (Body.Downed) return;
            if (Species == Kind.PatientGuest && !hunting && due > 0 && Now >= due)
            {
                if (!InBand(marked)) { parent.Destroy(DestroyMode.Vanish); return; }
                hunting = true; Sound(); Say(marked.LabelShortCap + ", it is time.");
            }
            if (hunting && InBand(marked) && !Quiet) Hunt(marked);
            if (Now < nextEvent) return;
            nextEvent = Now + (Species == Kind.NinthBell || Species == Kind.PatientGuest ? Day : 15000);
            if ((!InBand(marked)) && Species != Kind.PatientGuest) marked = Nearest();
            if (!Quiet || Species == Kind.NinthBell || Species == Kind.PatientGuest) Manifest();
        }

        internal void Sound() { if (Settings.call != null && parent.Spawned) Settings.call.PlayOneShot(new TargetInfo(parent.Position, Map)); }
        void Say(string words)
        {
            if (!parent.Spawned) return;
            MoteMaker.ThrowText(parent.DrawPos, Map, words, new Color(0.76f, 0.86f, 0.80f), 4f);
            Messages.Message(parent.LabelCap + "  ·  " + words, parent, MessageTypeDefOf.NeutralEvent, false);
        }

        internal void Affect(Pawn pawn, float loss, bool pleasing = false)
        {
            if (pawn == null || pawn.Dead) return;
            TideMind.Sanity(pawn, -loss);
            var mood = pawn.needs == null ? null : pawn.needs.mood;
            if (mood != null) mood.thoughts.memories.TryGainMemory(DefDatabase<ThoughtDef>.GetNamed(pleasing ? "OS_Tide_Lustre" : "OS_Tide_Dread"));
        }

        void Hear(float radius, float loss)
        {
            foreach (Pawn p in Colonists()) if (Near(p, radius) && p.health.capacities.CapableOf(PawnCapacityDefOf.Hearing)) Affect(p, loss);
        }

        void Hunt(Pawn target)
        {
            if (!InBand(target) || !Body.Spawned || Body.Downed) return;
            if (Body.CurJobDef == JobDefOf.AttackMelee && Body.CurJob.targetA.Thing == target) return;
            if (!Body.CanReach(target, PathEndMode.Touch, Danger.Deadly)) return;
            Job j = JobMaker.MakeJob(JobDefOf.AttackMelee, target);
            j.expiryInterval = 1500;
            Body.jobs.StartJob(j, JobCondition.InterruptForced);
        }

        public override void PostPostApplyDamage(DamageInfo dinfo, float totalDamageDealt)
        {
            base.PostPostApplyDamage(dinfo, totalDamageDealt);
            Pawn attacker = dinfo.Instigator as Pawn;
            if (totalDamageDealt > 0 && Species == Kind.Again && attacker != null) marked = attacker;
        }
        public override void Notify_Killed(Map previousMap, DamageInfo? dinfo = null)
        {
            base.Notify_Killed(previousMap, dinfo);
            if (Species != Kind.Again || previousMap == null || Body.IsOnHoldingPlatform) return;
            var tide = previousMap.GetComponent<TideNursery>();
            tide.Add(parent.PositionHeld, Generation + 1, dinfo.HasValue ? dinfo.Value.Instigator as Pawn : marked);
        }
    }

    public static class TideMind
    {
        static readonly Action<Pawn,float,string> change = Bind();
        static Action<Pawn,float,string> Bind()
        {
            var type = AccessTools.TypeByName("VAEInsanity.Utils");
            if (type == null) return null;
            var method = AccessTools.Method(type,"SanityGain",new Type[]{typeof(Pawn),typeof(float),typeof(string)});
            return method == null ? null : Delegate.CreateDelegate(typeof(Action<Pawn,float,string>),method,false) as Action<Pawn,float,string>;
        }
        public static void Sanity(Pawn p, float amount) { if (change != null) change(p,amount,null); }
    }
}
