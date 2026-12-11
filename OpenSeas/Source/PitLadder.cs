// THE ROPE LADDER (round 1208). A rope ladder (OS_PitRopeLadder, made at a crafting spot or a tailor's bench) carried
// in a diver's pack. On a layer, a button on the diver, "Hang the rope ladder", hooks it to the rock and lets it down:
// the whole party on the layer gets their breath at once and can go straight up (CesspitDive.Ready for each). The
// ladder stays behind, so it is used up. Pointless where the tether line already reaches (PitTether), so the button
// says so there. ErrorOnce 81224440. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitLadder
    {
        public const string LadderDef = "OS_PitRopeLadder";

        static Thing Carried(Pawn p)
        {
            if (p.inventory == null) return null;
            foreach (Thing t in p.inventory.innerContainer) if (t.def.defName == LadderDef) return t;
            Thing c = p.carryTracker == null ? null : p.carryTracker.CarriedThing;
            return c != null && c.def.defName == LadderDef ? c : null;
        }

        public static Command Button(Pawn p)
        {
            if (p == null || !p.Spawned || !p.IsColonistPlayerControlled || CesspitLayers.DepthOf(p.Map) < 1) return null;
            if (Carried(p) == null) return null;
            var c = new Command_Action
            {
                defaultLabel = "Hang the rope ladder",
                defaultDesc = "Hook the rope ladder to the rock and let it down. Everyone on this layer can go straight up, without waiting for their breath. The ladder stays behind.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitRopeLadder", false) ?? BaseContent.BadTex,
                action = delegate
                {
                    try { Hang(p); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] hanging a rope ladder: " + e, 81237046); }
                }
            };
            CesspitDive dv = CesspitDive.Get;
            if (p.Downed) c.Disable(p.LabelShort + " cannot reach the ladder.");
            else if (PitTether.Holds(p.Map)) c.Disable("The tether line reaches this layer: nobody here needs a ladder.");
            else if (dv == null || !Waiting(p.Map, dv)) c.Disable("Everyone here already has their breath.");
            return c;
        }

        static bool Waiting(Map map, CesspitDive dv)
        {
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++) if (dv.WaitLeft(ours[i]) > 0) return true;
            return false;
        }

        static void Hang(Pawn p)
        {
            Thing l = Carried(p);
            CesspitDive dv = CesspitDive.Get;
            if (l == null || dv == null) return;
            if (l.stackCount > 1) l.SplitOff(1).Destroy(DestroyMode.Vanish); else l.Destroy(DestroyMode.Vanish);
            Map map = p.Map;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++) if (all[i].Faction == Faction.OfPlayer) dv.Ready(all[i]);
            MoteMaker.ThrowText(p.DrawPos, map, "*ladder down*", 2.5f);
            Messages.Message(p.LabelShort + " has hung the rope ladder. Everyone on " + CesspitLayers.Label(CesspitLayers.DepthOf(map)) + " can go straight up.", p, MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
