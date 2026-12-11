// THE HAND NET (OS_HandNet; the user, 10 Dec: "add a melee net, it tangles regular pawns (causing a net texture to be
// drawn over them, slowing them until they are downed) and insta-catches small fish. If it happens to be used to tangle
// something then it is used up immediately"). A melee weapon: a blow that lands
//  - on a small fish that can be kept alive catches it outright, a live fish in the pack (the net is kept);
//  - on any other fish never hurts it: a bigger one is tangled like anyone else (the user: "too big of a fish to
//    capture... it's meant to tangle");
//  - on anything else that is up and not already in a net throws the net over it: OS_Tangled slows its moving and its
//    hands and a net is drawn over it (NetTangleDrawer) until it goes down (or struggles free after a day). The net
//    stays on it, so the hand net is gone from its holder's hands.
//  - on one already in a net, or down, is a plain light blow.
// What a blow does is done on the next tick (Pending), not inside the attack itself. It is caught at the game's melee
// attack, at the damage itself (Take_Pre: Melee Animation's duels and executions do not go through the first), and
// at a fish's own damage and death (FishPawn).
// C# 5.
using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class NetMelee
    {
        public const string NetDef = "OS_HandNet", TangledDef = "OS_Tangled";
        static HediffDef tangled;
        public static HediffDef Tangled { get { if (tangled == null) tangled = DefDatabase<HediffDef>.GetNamedSilentFail(TangledDef); return tangled; } }

        // what is to happen next tick: catch (fish) or tangle (anyone else)
        struct Blow { public Pawn by, target; public ThingWithComps net; public bool fish; }
        static readonly List<Blow> pending = new List<Blow>();

        public static void Patch(Harmony h, List<string> notes)
        {
            var m = AccessTools.Method(typeof(Verb_MeleeAttackDamage), "ApplyMeleeDamageToTarget");
            if (m == null) { Log.Warning("[Open Seas] the hand net: no melee damage method to patch."); return; }
            h.Patch(m, new HarmonyMethod(typeof(NetMelee), "Melee_Pre"));
            var take = AccessTools.Method(typeof(Thing), "TakeDamage", new[] { typeof(DamageInfo) });
            if (take != null) h.Patch(take, new HarmonyMethod(typeof(NetMelee), "Take_Pre"));
            notes.Add("hand net: on");
        }

        static bool Melee_Pre(Verb_MeleeAttackDamage __instance, LocalTargetInfo target, ref DamageWorker.DamageResult __result)
        {
            try
            {
                ThingWithComps net = __instance.EquipmentSource;
                if (net == null || net.def.defName != NetDef) return true;
                if (!Struck(target.Thing as Pawn, __instance.CasterPawn, net)) return true;
                __result = new DamageWorker.DamageResult();
                return false;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the hand net: " + e, 81224533); return true; }
        }

        // The same at the damage itself, for blows that do not come through the game's own melee attack (Melee
        // Animation's duels and executions): a blow from the hand net does the net's work and no harm.
        static bool Take_Pre(Thing __instance, DamageInfo dinfo, ref DamageWorker.DamageResult __result)
        {
            Pawn p = __instance as Pawn;
            if (p == null || dinfo.Instigator == null && dinfo.Weapon == null) return true;
            try
            {
                Pawn by; ThingWithComps net;
                if (!ByNet(dinfo, out by, out net) || !Struck(p, by, net)) return true;
                __result = new DamageWorker.DamageResult();
                return false;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the hand net's blow: " + e, 81224535); return true; }
        }

        // Is this the hand net's blow? Its weapon is the net, or it is a blow from one holding the net.
        public static bool ByNet(DamageInfo d, out Pawn by, out ThingWithComps net)
        {
            by = d.Instigator as Pawn;
            net = by != null && by.equipment != null ? by.equipment.Primary : null;
            if (net != null && net.def.defName != NetDef) net = null;
            if (d.Weapon != null) return d.Weapon.defName == NetDef;
            return net != null && d.Def != null && !d.Def.isRanged && !d.Def.isExplosive;
        }

        // A fish killed by the net's blow is not killed (FishPawn.Kill asks): it is caught, or tangled.
        public static bool Spares(Pawn fish, DamageInfo? d)
        {
            if (fish == null || !fish.Spawned) return false;
            Pawn by; ThingWithComps net;
            if (d.HasValue && ByNet(d.Value, out by, out net)) { Struck(fish, by, net); return true; }
            // a death with no blow named (an animated execution, say): one beside it swinging a hand net at it
            by = Swinger(fish);
            if (by == null) return false;
            Struck(fish, by, by.equipment.Primary);
            return true;
        }

        static Pawn Swinger(Pawn fish)
        {
            Map m = fish.Map;
            int now = Find.TickManager.TicksGame;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(fish.Position, 2.9f, true))
            {
                if (!c.InBounds(m)) continue;
                List<Thing> things = c.GetThingList(m);
                for (int i = 0; i < things.Count; i++)
                {
                    Pawn p = things[i] as Pawn;
                    if (p == null || p == fish || p.equipment == null || p.equipment.Primary == null || p.equipment.Primary.def.defName != NetDef) continue;
                    bool atIt = p.CurJob != null && p.CurJob.targetA.Thing == fish;
                    if (!atIt && p.mindState != null && p.mindState.lastAttackedTarget.Thing == fish && now - p.mindState.lastAttackTargetTick < 180) atIt = true;
                    if (atIt) return p;
                }
            }
            return null;
        }

        // What the net does to the one it lands on; true if no harm is to be done (the blow is the net's alone).
        //  - a small fish that can be kept alive is caught;
        //  - anyone else up and not in a net already is tangled (and the net stays on them);
        //  - a fish is never hurt by the net; anyone else already in it, or down, takes a plain light blow.
        public static bool Struck(Pawn p, Pawn by, ThingWithComps net)
        {
            if (p == null || by == null || p.Dead || !p.Spawned) return false;
            bool isFish = p is FishPawn;
            bool catchIt = isFish && PitCatch.Small(p) && !PitCatch.Lassoed(p) && LiveFish.LiveOf(((FishPawn)p).Fish) != null;
            bool tangle = !catchIt && !p.Downed && Tangled != null && !p.health.hediffSet.HasHediff(Tangled) && !(isFish && PitCatch.Lassoed(p));
            if (!catchIt && !tangle) return isFish;
            for (int i = 0; i < pending.Count; i++) if (pending[i].target == p) return true;
            Blow b = new Blow(); b.by = by; b.target = p; b.net = net; b.fish = catchIt;
            pending.Add(b);
            return true;
        }


        // From NetTangleDrawer's tick (any map; the list is shared, so whichever map ticks first does it).
        public static void Pending()
        {
            if (pending.Count == 0) return;
            List<Blow> now = new List<Blow>(pending);
            pending.Clear();
            foreach (Blow b in now)
            {
                try
                {
                    Pawn p = b.target;
                    if (p == null || p.Dead || !p.Spawned || b.by == null) continue;
                    if (b.fish)
                    {
                        Vector3 at = p.DrawPos; Map m = p.Map; string label = p.LabelShort;
                        if (PitCatch.Bag(p, b.by)) MoteMaker.ThrowText(at, m, "Netted: " + label, new Color(0.75f, 0.95f, 1f), 2.5f);
                        continue;
                    }
                    if (p.Downed || p.health.hediffSet.HasHediff(Tangled)) continue;
                    p.health.AddHediff(Tangled);
                    MoteMaker.ThrowText(p.DrawPos, p.Map, "Tangled", new Color(0.9f, 0.85f, 0.6f), 2.5f);
                    FleckMaker.ThrowDustPuff(p.Position, p.Map, 1f);
                    ThingWithComps net = b.net;
                    if (net == null && b.by.equipment != null && b.by.equipment.Primary != null && b.by.equipment.Primary.def.defName == NetDef) net = b.by.equipment.Primary;
                    if (net != null && !net.Destroyed && b.by.equipment != null && b.by.equipment.Primary == net)
                    {
                        b.by.equipment.DestroyEquipment(net);
                        if (b.by.Faction != null && b.by.Faction.IsPlayer)
                            Messages.Message(b.by.LabelShortCap + "'s hand net is left on " + p.LabelShort + ".", p, MessageTypeDefOf.NeutralEvent, false);
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the hand net's blow: " + e, 81224534); }
            }
        }
    }

    // ---- the net on a tangled pawn: it holds until the pawn goes down
    public class HediffCompProperties_Tangled : HediffCompProperties
    {
        public HediffCompProperties_Tangled() { compClass = typeof(HediffComp_Tangled); }
    }

    public class HediffComp_Tangled : HediffComp
    {
        public float turn = -1f;

        public override void CompPostTick(ref float severityAdjustment)
        {
            Pawn p = Pawn;
            if (p == null) return;
            NetTangleDrawer.Netted.Add(p);
            if (turn < 0f) turn = Rand.Range(-25f, 25f);
            if (p.Downed && p.IsHashIntervalTick(30)) p.health.RemoveHediff(parent);
        }

        public override void CompPostPostRemoved()
        {
            base.CompPostPostRemoved();
            NetTangleDrawer.Netted.Remove(Pawn);
        }
    }

    // ---- draws the nets, and does the hand net's blows
    public class NetTangleDrawer : MapComponent
    {
        public static readonly HashSet<Pawn> Netted = new HashSet<Pawn>();
        static Material mat;
        static readonly List<Pawn> gone = new List<Pawn>();

        public NetTangleDrawer(Map map) : base(map) { }

        public override void MapComponentTick() { NetMelee.Pending(); }

        public override void MapComponentUpdate()
        {
            if (Netted.Count == 0 || map != Find.CurrentMap || NetMelee.Tangled == null) return;
            if (mat == null) mat = MaterialPool.MatFrom("OpenSeas/LiveFish/NetTangle", ShaderDatabase.Transparent);
            gone.Clear();
            foreach (Pawn p in Netted)
            {
                if (p == null || p.Destroyed || p.Dead) { gone.Add(p); continue; }
                if (!p.Spawned || p.Map != map) continue;
                Hediff h = p.health.hediffSet.GetFirstHediffOfDef(NetMelee.Tangled);
                if (h == null) { gone.Add(p); continue; }
                HediffComp_Tangled c = h is HediffWithComps ? ((HediffWithComps)h).TryGetComp<HediffComp_Tangled>() : null;
                float s = Mathf.Clamp(1.15f * Mathf.Sqrt(Mathf.Max(0.25f, p.BodySize)), 0.7f, 3.2f);
                Vector3 at = p.DrawPos;
                at.y += 0.05f;
                float wob = Mathf.Sin(Time.realtimeSinceStartup * 2.1f + p.thingIDNumber) * 3f;
                Quaternion q = Quaternion.AngleAxis((c != null ? c.turn : 0f) + wob, Vector3.up);
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, q, new Vector3(s, 1f, s)), mat, 0);
            }
            foreach (Pawn p in gone) Netted.Remove(p);
        }
    }
}
