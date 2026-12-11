// SENT UP THE LINE (round 1235). Where the tether winch's line reaches (PitTether), a diver on a layer has "Send up the
// line": the stack in their hands, or else the most valuable stack in their pack, is tied on and wound up to the
// winch on the beach, where it is set down beside it. The line takes an hour to go up and come down again (2500 ticks,
// for the whole party; not saved), so it is one stack a trip. A reason to lengthen the line. ErrorOnce 81224458.
// UP THE LINE THEMSELVES (the user, 11 Dec: "allow for pawns to have the option to send themselves up the tether
// line"). On a layer the line reaches, "Go up the line" clips the diver on and the winch winds them all the way up to
// the beach, alone, set down beside the winch; the rest of the party stays where it is. The winch is slow and steady,
// so there are no bends from it. It takes the line, as a stack does: an hour before it is back down for anyone or
// anything else. If they were the last of the party on the layer, the layer goes. ErrorOnce 81224483.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitHaulLine
    {
        public const int Trip = 2500;
        static int back = -99999;

        static Thing Load(Pawn p)
        {
            Thing c = p.carryTracker == null ? null : p.carryTracker.CarriedThing;
            if (c != null) return c;
            if (p.inventory == null) return null;
            Thing best = null;
            foreach (Thing t in p.inventory.innerContainer)
                if (t != null && (best == null || t.MarketValue * t.stackCount > best.MarketValue * best.stackCount)) best = t;
            return best;
        }

        static Building_PitTether Winch()
        {
            Map surface = CesspitDiving.Surface();
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(PitTether.Def);
            if (surface == null || def == null) return null;
            Building_PitTether best = null;
            List<Thing> all = surface.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                Building_PitTether w = all[i] as Building_PitTether;
                if (w != null && w.Spawned && PitTether.ByWhirl(w) && (best == null || w.reach > best.reach)) best = w;
            }
            return best;
        }

        public static Command Button(Pawn p)
        {
            if (p == null || !p.Spawned || !p.IsColonistPlayerControlled || CesspitLayers.DepthOf(p.Map) < 1 || !PitTether.Holds(p.Map)) return null;
            Thing load = Load(p);
            var c = new Command_Action
            {
                defaultLabel = "Send up the line",
                defaultDesc = "Tie " + (load == null ? "something" : load.LabelCap) + " to the tether line and have it wound up to the winch on the beach. The line takes an hour to go up and come down again.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitTether", false) ?? BaseContent.BadTex,
                action = delegate
                {
                    try { Send(p); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] sending a stack up the line: " + e, 81237049); }
                }
            };
            int now = Find.TickManager.TicksGame;
            if (p.Downed) c.Disable(p.LabelShort + " cannot reach the line.");
            else if (load == null) c.Disable(p.LabelShort + " has nothing in hand or pack to send up.");
            else if (now < back) c.Disable("The line is still on its way: back in " + (back - now).ToStringTicksToPeriod() + ".");
            return c;
        }

        public static Command RideButton(Pawn p)
        {
            if (p == null || !p.Spawned || !p.IsColonistPlayerControlled || CesspitLayers.DepthOf(p.Map) < 1 || !PitTether.Holds(p.Map)) return null;
            var c = new Command_Action
            {
                defaultLabel = "Go up the line",
                defaultDesc = "Clip " + p.LabelShort + " on to the tether line and have the winch wind them all the way up to the beach, alone. The rest of the party stays down. The line takes an hour to come back down.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitTether", false) ?? BaseContent.BadTex,
                action = delegate
                {
                    try { Ride(p); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] going up the line: " + e, 81237050); }
                }
            };
            int now = Find.TickManager.TicksGame;
            if (p.Downed) c.Disable(p.LabelShort + " cannot clip on.");
            else if (now < back) c.Disable("The line is still on its way: back in " + (back - now).ToStringTicksToPeriod() + ".");
            return c;
        }

        static void Ride(Pawn p)
        {
            CesspitDive d = CesspitDive.Get;
            Building_PitTether w = Winch();
            if (d == null || w == null || p.Map == null || p.Map != d.layer) return;
            Map from = p.Map, up = w.Map;
            IntVec3 at;
            if (!CellFinder.TryFindRandomCellNear(w.Position, up, 4, delegate(IntVec3 x) { return x.Standable(up) && x.GetEdifice(up) == null && !x.Fogged(up); }, out at))
                at = CesspitWhirl.SpotIn(up);
            if (!at.IsValid) { Messages.Message("There is no room by the winch to set " + p.LabelShort + " down.", p, MessageTypeDefOf.RejectInput, false); return; }
            if (p.Drafted && p.drafter != null) p.drafter.Drafted = false;
            PitBigHaul.Check(p, 1);           // a leviathan-sized catch does not go up the line (round 1277)
            MoteMaker.ThrowText(p.DrawPos, from, "*up the line*", 2.5f);
            CesspitDiving.Move(p, up, at);
            back = Find.TickManager.TicksGame + Trip;
            Messages.Message(p.LabelShort + " has gone up the line and is on the beach by the winch.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            if (CesspitDive.Empty(from))
            {
                if (CesspitLayers.DepthOf(from) <= 1) PitSealPup.Bring(from, up);         // the colony's animals come up too (round 1268)
                d.Abandon();
            }
        }

        static void Send(Pawn p)
        {
            Thing t = Load(p);
            Building_PitTether w = Winch();
            if (t == null || w == null) return;
            if (PitBigHaul.TooBig(t)) { Messages.Message("The line would part under " + t.LabelShort + ". It takes " + PitBigHaul.Hands + " divers on ropes to bring something that big up.", p, MessageTypeDefOf.RejectInput, false); return; }
            if (p.carryTracker != null && p.carryTracker.CarriedThing == t) p.carryTracker.innerContainer.Remove(t);
            else p.inventory.innerContainer.Remove(t);
            if (!GenPlace.TryPlaceThing(t, w.Position, w.Map, ThingPlaceMode.Near))
            {
                p.inventory.innerContainer.TryAdd(t);       // nowhere to put it up there: it stays with the diver
                Messages.Message("There is no room by the winch for " + t.LabelShort + ".", p, MessageTypeDefOf.RejectInput, false);
                return;
            }
            back = Find.TickManager.TicksGame + Trip;
            MoteMaker.ThrowText(p.DrawPos, p.Map, "*up the line*", 2.5f);
            Messages.Message(p.LabelShort + " has sent " + t.LabelShort + " up the line. It is lying by the winch on the beach.", new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
