// THE HEATED STONE (round 1212). A stone heated in a campfire's embers and wrapped in rag (OS_PitHeatedStone, made at
// a campfire from stone blocks and wood) carried in a diver's pack keeps them 6 degrees warmer in the cold layers
// (CesspitBody.WetMin, as the sunsucker's warm belly does; one is enough) for about two hours from when it came out of
// the fire (CompPitHeatedStone.warmUntil, saved). Then it has gone cold and is let fall (destroyed, from TickRare, in
// the pack or wherever it lies). Not tested in the game. C# 5.
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class CompProperties_PitHeatedStone : CompProperties
    {
        public int warmTicks = 5000;
        public CompProperties_PitHeatedStone() { compClass = typeof(CompPitHeatedStone); }
    }

    public class CompPitHeatedStone : ThingComp
    {
        public int warmUntil = -1;
        public const string Def = "OS_PitHeatedStone";
        public const float Warmth = 6f;

        CompProperties_PitHeatedStone Props { get { return (CompProperties_PitHeatedStone)props; } }

        public override void PostPostMake()
        {
            base.PostPostMake();
            warmUntil = Find.TickManager.TicksGame + Props.warmTicks;
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref warmUntil, "osWarmUntil", -1);
        }

        public bool Warm { get { return Find.TickManager.TicksGame < warmUntil; } }

        public override void CompTickRare()
        {
            base.CompTickRare();
            if (Warm || parent.Destroyed) return;
            Pawn holder = parent.ParentHolder is Pawn_InventoryTracker ? ((Pawn_InventoryTracker)parent.ParentHolder).pawn : null;
            if (holder != null && holder.IsColonist && CesspitLayers.DepthOf(holder.MapHeld) >= 1)
                Messages.Message(holder.LabelShort + "'s heated stone has gone cold.", holder, MessageTypeDefOf.NeutralEvent, false);
            parent.Destroy(DestroyMode.Vanish);
        }

        public override string CompInspectStringExtra()
        {
            int left = warmUntil - Find.TickManager.TicksGame;
            return left > 0 ? "Still warm: about " + CesspitBody.Time(left) + " left." : "Cold.";
        }

        // a warm stone in the diver's pack or hands
        public static bool Carries(Pawn p)
        {
            if (p == null) return false;
            if (p.carryTracker != null && IsWarm(p.carryTracker.CarriedThing)) return true;
            if (p.inventory == null) return false;
            ThingOwner inv = p.inventory.innerContainer;
            for (int i = 0; i < inv.Count; i++) if (IsWarm(inv[i])) return true;
            return false;
        }

        static bool IsWarm(Thing t)
        {
            if (t == null || t.def.defName != Def) return false;
            CompPitHeatedStone c = t.TryGetComp<CompPitHeatedStone>();
            return c != null && c.Warm;
        }
    }
}
