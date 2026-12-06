using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace OpenSeas.Tides
{
    [StaticConstructorOnStartup]
    public static class TideIntegration
    {
        static TideIntegration()
        {
            var harmony = new Harmony("local.openseas.aquatic");
            var study = AccessTools.Method(typeof(CompStudiable), "Study", new Type[]{typeof(Pawn),typeof(float),typeof(float)});
            if (study != null) harmony.Patch(study,postfix:new HarmonyMethod(typeof(TideIntegration),"AfterStudy"));
            // AI Minds builds this specific pawn context on the game thread before handing the text to its backend.
            var mind = AccessTools.TypeByName("AIMinds.WorldBriefing");
            var self = mind == null ? null : AccessTools.Method(mind,"BuildSelf",new Type[]{typeof(Pawn)});
            if (self != null) harmony.Patch(self,postfix:new HarmonyMethod(typeof(TideIntegration),"AddWitnessContext"));
        }
        public static void AfterStudy(CompStudiable __instance,Pawn studier,float anomalyKnowledgeAmount)
        {
            if (anomalyKnowledgeAmount<=0 || studier==null) return;
            var c=__instance.parent.TryGetComp<TideEntity>();
            if(c!=null) c.RecordStudy(studier);
        }
        public static void AddWitnessContext(Pawn p,ref string __result)
        {
            if(p==null || !p.Spawned) return;
            foreach(Pawn other in p.Map.mapPawns.AllPawnsSpawned)
            {
                TideEntity c=other.TryGetComp<TideEntity>(); if(c==null) continue;
                if(c.Species==Kind.PatientGuest && (p==other || p==c.marked || p==c.keeper))
                    __result+="\nThe Patient Guest has spoken a binding appointment."+c.Appointment+" A change of date requires a negotiation at the parley rail.";
                else if(p==other && c.Species==Kind.Hail)
                    __result+="\nYour throat mimics familiar voices. Ask politely for permission to come ashore. You can cross only when invited at the rail.";
            }
        }
    }

    public partial class TideEntity
    {
        int lastObservation=-1;
        internal void RecordStudy(Pawn studier)
        {
            if(lastObservation>=0 && Now-lastObservation<2500) return;
            lastObservation=Now;Observed(studier);
        }
    }

    public class Moulting : IExposable
    {
        public int tick,generation;
        public IntVec3 cell;
        public Pawn killer;
        public void ExposeData()
        {
            Scribe_Values.Look(ref tick,"tick");Scribe_Values.Look(ref generation,"generation");Scribe_Values.Look(ref cell,"cell");
            Scribe_References.Look(ref killer,"killer");
        }
    }
    public class TideNursery : MapComponent
    {
        List<Moulting> moults=new List<Moulting>();
        public TideNursery(Map map):base(map) {}
        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref moults,"osAquaticMoults",LookMode.Deep);
            if(moults==null) moults=new List<Moulting>();
        }
        internal void Add(IntVec3 cell,int generation,Pawn killer)
        {
            moults.Add(new Moulting{cell=cell,tick=Find.TickManager.TicksGame+18000,generation=generation,killer=killer});
            Messages.Message("A smaller shell is moving inside the moult.",new TargetInfo(cell,map),MessageTypeDefOf.ThreatSmall,false);
        }
        public override void MapComponentTick()
        {
            if(moults.Count==0 || Find.TickManager.TicksGame%250!=0) return;
            for(int i=moults.Count-1;i>=0;i--) {
                var m=moults[i];if(Find.TickManager.TicksGame<m.tick)continue;
                var c=TideArrival.Shore(map);
                if(!c.IsValid){m.tick+=6000;continue;}
                var p=PawnGenerator.GeneratePawn(DefDatabase<PawnKindDef>.GetNamed("OS_Tide_Again"),null);
                GenSpawn.Spawn(p,c,map);moults.RemoveAt(i);
                var t=p.TryGetComp<TideEntity>();t.Arrive();t.Generation=m.generation;
                if(m.killer!=null && !m.killer.Dead)t.marked=m.killer;
                Find.LetterStack.ReceiveLetter("Another moult","It has come back. There is a fresh seam where the old wound was.",LetterDefOf.ThreatSmall,p);
            }
        }
    }
}
