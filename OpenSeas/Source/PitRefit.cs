// THE PIT GEAR BENCH (round 1237). A bench on the cesspit's beach where a diver's gear is refitted with pit glass
// (OS_PitGearBench). Its button, "Refit a diver's gear", lists the colonists within three cells of it wearing a piece of
// pit gear that stands pressure and has not been refitted; picking one sets new seals and pit-glass ports in that piece,
// for ten pit glass from the beach map: it stands half a layer more (+0.5 pressure, CesspitBody.Rating asks Bonus),
// once a piece, for good. Refitted pieces are kept by thing id in this game component. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class PitRefit : GameComponent
    {
        public const string Glass = "OS_PitGlass";
        public const int GlassCost = 10;
        public const float Extra = 0.5f, Reach = 3f;

        HashSet<int> refitted = new HashSet<int>();

        public PitRefit(Game g) { }
        public static PitRefit Get { get { return Current.Game == null ? null : Current.Game.GetComponent<PitRefit>(); } }

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref refitted, "osPitRefitted", LookMode.Value);
            if (refitted == null) refitted = new HashSet<int>();
        }

        public static bool Refitted(Thing t) { PitRefit g = Get; return g != null && t != null && g.refitted.Contains(t.thingIDNumber); }

        static bool Fits(Apparel a)
        {
            PitGear g = a == null ? null : a.def.GetModExtension<PitGear>();
            return g != null && g.pressure > 0f;
        }

        // what refitting adds to this pawn's rating: half a layer for each refitted piece worn
        public static float Bonus(Pawn p)
        {
            PitRefit g = Get;
            if (g == null || p == null || p.apparel == null || g.refitted.Count == 0) return 0f;
            float r = 0f;
            List<Apparel> worn = p.apparel.WornApparel;
            for (int i = 0; i < worn.Count; i++) if (Fits(worn[i]) && g.refitted.Contains(worn[i].thingIDNumber)) r += Extra;
            return r;
        }

        static int GlassOn(Map map)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(Glass);
            if (d == null) return 0;
            int n = 0;
            List<Thing> all = map.listerThings.ThingsOfDef(d);
            for (int i = 0; i < all.Count; i++) if (!all[i].IsForbidden(Faction.OfPlayer)) n += all[i].stackCount;
            return n;
        }

        static void TakeGlass(Map map, int count)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(Glass);
            List<Thing> all = new List<Thing>(map.listerThings.ThingsOfDef(d));
            for (int i = 0; i < all.Count && count > 0; i++)
            {
                Thing t = all[i];
                if (t.IsForbidden(Faction.OfPlayer)) continue;
                int take = Mathf.Min(count, t.stackCount);
                t.SplitOff(take).Destroy(DestroyMode.Vanish);
                count -= take;
            }
        }

        public static IEnumerable<Gizmo> Gizmos(Thing bench)
        {
            var c = new Command_Action
            {
                defaultLabel = "Refit a diver's gear",
                defaultDesc = "New seals and pit-glass ports for one piece of diving gear worn by a colonist within " + Reach.ToString("0") + " cells: it stands half a layer more pressure, for good. Once a piece. " + GlassCost + " pit glass.",
                icon = bench.def.uiIcon,
                action = delegate
                {
                    var opts = new List<FloatMenuOption>();
                    foreach (Pawn p in bench.Map.mapPawns.FreeColonistsSpawned)
                    {
                        if (p.apparel == null || !p.Position.InHorDistOf(bench.Position, Reach)) continue;
                        foreach (Apparel a in p.apparel.WornApparel)
                        {
                            if (!Fits(a) || Refitted(a)) continue;
                            Pawn who = p; Apparel what = a;
                            opts.Add(new FloatMenuOption(who.LabelShort + ": " + what.LabelCap, delegate { Refit(bench, who, what); }));
                        }
                    }
                    if (opts.Count == 0) opts.Add(new FloatMenuOption("Nobody within " + Reach.ToString("0") + " cells is wearing gear to refit", null));
                    Find.WindowStack.Add(new FloatMenu(opts));
                }
            };
            if (GlassOn(bench.Map) < GlassCost) c.Disable("Needs " + GlassCost + " pit glass on this map, from the glass forest's spires.");
            yield return c;
        }

        static void Refit(Thing bench, Pawn p, Apparel a)
        {
            try
            {
                PitRefit g = Get;
                if (g == null || Refitted(a) || GlassOn(bench.Map) < GlassCost) return;
                TakeGlass(bench.Map, GlassCost);
                g.refitted.Add(a.thingIDNumber);
                MoteMaker.ThrowText(bench.DrawPos, bench.Map, "*refitted*", new Color(0.8f, 0.95f, 1f), 3f);
                Messages.Message(p.LabelShort + "'s " + a.def.label + " has new seals and pit-glass ports, and will stand half a layer more.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] refitting pit gear: " + e, 81224460); }
        }
    }

    public class CompProperties_PitGearBench : CompProperties
    {
        public CompProperties_PitGearBench() { compClass = typeof(CompPitGearBench); }
    }

    public class CompPitGearBench : ThingComp
    {
        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo g in base.CompGetGizmosExtra()) yield return g;
            if (parent.Spawned) foreach (Gizmo g in PitRefit.Gizmos(parent)) yield return g;
        }
    }
}
