using System;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas.Tides
{
    public partial class TideEntity
    {
        void Manifest()
        {
            switch (Species)
            {
                case Kind.Underfoot:
                    if (InBand(marked) && ByWater(marked)) {
                        Sound(); Affect(marked, Colonists().Any(p => p != marked && p.Position.InHorDistOf(marked.Position, 8)) ? .004f : .017f);
                        GoNear(marked.Position);
                    }
                    break;
                case Kind.MarrowChoir:
                    Sound(); Hear(14, .012f);
                    foreach (Pawn p in Colonists().Where(p => Near(p, 4))) Hurt(p, 3);
                    break;
                case Kind.NinthBell:
                    if (count > 0 && lastService < Now - Day) Hear(36,.025f);
                    count = count % 9 + 1;
                    pendingStrokes = count; nextStroke = Now;
                    Say("The dusk toll begins."); break;
                case Kind.GoodNeighbour:
                    if (lastGift != null && lastGift.Spawned && Near(lastGift,4)) { Hear(22,.018f); count++; }
                    lastGift = Leave(DefDatabase<ThingDef>.GetNamedSilentFail("Meat_Muffalo"), 3 + Math.Min(count,6));
                    Sound();
                    if (count > 1) {
                        Pawn animal = Map.mapPawns.AllPawnsSpawned.FirstOrDefault(p => p.Faction == Faction.OfPlayer && p.RaceProps.Animal && Near(p,14));
                        if (animal != null) Hunt(animal);
                    }
                    nextEvent = AtHour(6); break;
                case Kind.Shipmates:
                    CarryCargo();
                    nextEvent = Now + 2500; break;
                case Kind.ExtraHand:
                    if (marked != null && !marked.Drafted && marked.Awake() && !marked.Downed) { Affect(marked,.012f); DrawToShore(marked); }
                    break;
                case Kind.Heralds:
                    marked = Weakest();
                    if (marked != null) { GoNear(marked.Position); if (ByWater(marked)) Affect(marked,.014f); }
                    break;
                case Kind.Hail:
                    if (marked != null) { Sound(); Say(marked.LabelShortCap + ", may I come up?"); Hear(20,.009f); if (invited) Hunt(marked); }
                    break;
                case Kind.Gorge:
                    Sound(); Hear(45,.012f);
                    Pawn hull = Map.mapPawns.AllPawnsSpawned.FirstOrDefault(p => Mover.IsVehicle(p) && Near(p,18));
                    if (hull != null) Hunt(hull);
                    else if (marked != null && Near(marked,9)) Hunt(marked);
                    break;
                case Kind.Hammerjaw:
                    Sound(); foreach (Pawn p in Colonists().Where(p => Near(p,7))) {
                        Affect(p,.015f); Hurt(p,6);
                        if (!p.Dead && p.Spawned) p.stances.stunner.StunFor(90,Body);
                    } break;
                case Kind.Table:
                    Sound();
                    var diners = Colonists();
                    foreach (Pawn p in diners)
                        if (p.CurJobDef == JobDefOf.Ingest && !diners.Any(o=>o!=p && o.Position.InHorDistOf(p.Position,6))) { Affect(p,.024f); DrawToShore(p); }
                    break;
                case Kind.Slick:
                    foreach (Pawn p in Colonists().Where(p=>Near(p,16) && GenSight.LineOfSight(parent.Position,p.Position,Map))) {
                        Affect(p,.014f);
                        if (p.Position.GetTerrain(Map).IsWater && !p.Downed) p.stances.stunner.StunFor(60,Body);
                    } break;
                case Kind.Nacre:
                    if (marked != null && Near(marked,12)) {
                        Affect(marked,.012f,true); if (!marked.Downed && !marked.Drafted) marked.stances.stunner.StunFor(120,Body);
                        Leave(ThingDefOf.Silver,4);
                    } break;
                case Kind.Log:
                    count++; if (keeper != null && InBand(keeper)) { Affect(keeper,.012f); Say("A further page has dried in " + keeper.LabelShortCap + "'s hand."); }
                    nextEvent = AtHour(6); break;
                case Kind.PatientGuest:
                    if (!InBand(marked)) { parent.Destroy(DestroyMode.Vanish); return; }
                    if (Now >= due) {
                        if (!hunting) { Say(marked.LabelShortCap + ", it is time."); Sound(); }
                        hunting = true; Hunt(marked);
                    } else { Say(marked.LabelShortCap + ", " + Math.Max(1,(due-Now+Day-1)/Day) + " mornings."); Sound(); }
                    if (marked.health.capacities.CapableOf(PawnCapacityDefOf.Hearing)) Affect(marked,.025f);
                    foreach (Pawn p in Colonists().Where(p=>p!=marked && Near(p,22) && p.health.capacities.CapableOf(PawnCapacityDefOf.Hearing))) Affect(p,.008f);
                    nextEvent = AtHour(6); break;
                case Kind.Again:
                    if (Generation > 0 && marked != null) { Say("I remember your hands, " + marked.LabelShortCap + "."); Affect(marked,.015f); Hunt(marked); }
                    break;
                case Kind.Swallow:
                    Sound(); Hear(70,.022f);
                    foreach (Pawn p in Colonists().Where(p=>ByWater(p) && Near(p,45))) {
                        IntVec3 d = parent.Position-p.Position;
                        if (d.x!=0 || d.z!=0) Mover.TryShove(p,new IntVec3(Math.Sign(d.x),0,Math.Sign(d.z)),3,true);
                    }
                    break;
                case Kind.Sounding:
                    if (keeper != null && keeper.Dead) { foreach(Pawn p in Colonists()) Affect(p,.04f); keeper=null; Say("Every sounding book on shore now contains the figure."); }
                    else if (keeper != null && InBand(keeper)) Affect(keeper,.008f);
                    else if (marked != null && Near(marked,12)) { keeper=marked; Affect(marked,.015f); }
                    break;
                case Kind.WrongShore:
                    count++; Sound();
                    foreach (Pawn p in Colonists().Where(p=>Near(p,Math.Min(75,12+count*4)) && !p.Position.Roofed(Map))) Affect(p,.012f);
                    break;
                case Kind.Crew:
                    if (marked!=null && Near(marked,18)) { Sound(); Hunt(marked); Hear(16,.014f); }
                    break;
                case Kind.Witnessed:
                    if (count>0) { foreach(Pawn p in Colonists().Where(p=>Near(p,Math.Min(19,4+count*2)))) { Affect(p,.007f* Math.Min(4,count)); Hurt(p,Math.Min(10,count*2)); } }
                    break;
            }
        }

        internal void Observed(Pawn studier)
        {
            if (Species == Kind.Witnessed || Species == Kind.WrongShore) count++;
            if (Species == Kind.Log || Species == Kind.Sounding) keeper = studier;
        }

        void CarryCargo()
        {
            if (Body.carryTracker == null) return;
            IntVec3 destination = homeWater.Or(parent.Position);
            if (Body.carryTracker.CarriedThing != null)
            {
                if (!parent.Position.InHorDistOf(destination, 2)) { GoNear(destination); return; }
                Thing delivered;
                if (Body.carryTracker.TryDropCarriedThing(destination, ThingPlaceMode.Near, out delivered))
                {
                    Hear(10, .012f); Sound();
                }
                return;
            }
            if (lastGift == null || !lastGift.Spawned || lastGift.Map != Map)
                lastGift = GenRadial.RadialDistinctThingsAround(parent.Position, Map, 18, true)
                    .FirstOrDefault(t => t.def.category == ThingCategory.Item && t.def.EverHaulable &&
                        !(t is Corpse) && !t.Position.InHorDistOf(destination, 3) &&
                        Body.CanReach(t, PathEndMode.Touch, Danger.Deadly));
            if (lastGift == null) return;
            if (!Near(lastGift, 1.5f)) { GoNear(lastGift.Position); return; }
            if (Body.carryTracker.TryStartCarry(lastGift, Math.Min(3, lastGift.stackCount)) > 0)
                GoNear(destination);
            lastGift = null;
        }

        static bool ByWater(Pawn p)
        {
            if (p.Position.GetTerrain(p.Map).IsWater) return true;
            return GenAdj.CardinalDirections.Any(d => (p.Position+d).InBounds(p.Map) && (p.Position+d).GetTerrain(p.Map).IsWater);
        }
        void GoNear(IntVec3 pos)
        {
            if (!Body.RaceProps.doesntMove && Body.CanReach(pos,PathEndMode.Touch,Danger.Deadly)) {
                Job j=JobMaker.MakeJob(JobDefOf.Goto,pos); j.expiryInterval=2600;
                Body.jobs.StartJob(j,JobCondition.InterruptForced);
            }
        }
        void DrawToShore(Pawn p)
        {
            if (p.InMentalState || p.Drafted || p.Downed || !p.Awake() || p.CurJob != null && p.CurJob.playerForced) return;
            IntVec3 bank = GenAdj.CardinalDirections.Select(d=>parent.Position+d).FirstOrDefault(c=>c.InBounds(Map) && c.Standable(Map) && !c.GetTerrain(Map).IsWater && p.CanReach(c,PathEndMode.OnCell,Danger.Some));
            if (bank == default(IntVec3)) return;
            p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto,bank),JobCondition.InterruptForced);
        }
        void Hurt(Pawn p,float amount) { p.TakeDamage(new DamageInfo(DamageDefOf.Blunt,amount,0f,-1f,Body)); }

        Thing Leave(ThingDef item,int n)
        {
            if (item==null) return null;
            Thing gift=ThingMaker.MakeThing(item); gift.stackCount=n;
            Thing placed;
            if (GenPlace.TryPlaceThing(gift,parent.Position,Map,ThingPlaceMode.Near,out placed)) return placed;
            gift.Destroy(); return null;
        }
    }

    internal static class TideCell
    {
        internal static IntVec3 Or(this IntVec3 c,IntVec3 fallback) { return c.IsValid ? c : fallback; }
    }
}
