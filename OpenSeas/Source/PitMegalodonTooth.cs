// THE MEGALODON'S TOOTH AT THE BLOCK (round 1641). A megalodon tooth (OS_PitMegalodonTooth, from butchering one in
// PitKeepsakes, round 1187, or now and then from sifting the bone mound) did nothing at home but sit on a shelf. Its
// edges are a saw, as they were in the mouth: set down in the same indoor room as a butcher's table or spot, or within
// four cells of one, it is picked up for the joints, and whoever is butchering there works 20% quicker
// (StatPart_PitMegalodonTooth on ButcheryFleshSpeed, shown in the stat's explanation; one tooth or ten, the same).
// CompPitMegalodonTooth only gives the inspect line. Registered in Cooking.cs beside the tick crab timer's stat.
// ErrorOnce 81237980 and 81237981. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class CompProperties_PitMegalodonTooth : CompProperties
    {
        public CompProperties_PitMegalodonTooth() { compClass = typeof(CompPitMegalodonTooth); }
    }

    public class CompPitMegalodonTooth : ThingComp
    {
        public override string CompInspectStringExtra()
        {
            if (!parent.Spawned) return null;
            return StatPart_PitMegalodonTooth.ByABlock(parent) ? "Kept by the butcher's block, for the joints. It goes through them like nothing."
                : "Its edges are a saw still. Set down by a butcher's block, it would be picked up for the joints.";
        }
    }

    public class StatPart_PitMegalodonTooth : StatPart
    {
        public const string Def = "OS_PitMegalodonTooth";
        public const float Factor = 1.2f, Reach = 3.9f;
        static ThingDef def;

        static ThingDef Tooth()
        {
            if (def == null) def = DefDatabase<ThingDef>.GetNamedSilentFail(Def);
            return def;
        }

        // a tooth and a bench are near enough: the same indoor room, or a few cells apart
        static bool Near(Thing tooth, Thing bench)
        {
            if (tooth.Position.InHorDistOf(bench.Position, Reach)) return true;
            Room r = bench.GetRoom();
            return r != null && !r.PsychologicallyOutdoors && tooth.GetRoom() == r;
        }

        static bool Butchering(RecipeDef r)
        {
            return r != null && r.workSpeedStat != null && r.workSpeedStat.defName == "ButcheryFleshSpeed";
        }

        static int askedId = -1, askedAt = -99999;
        static bool asked;

        // for the inspect line: is there a bench that butchers anywhere near this tooth (worked out once in a while)
        public static bool ByABlock(Thing tooth)
        {
            if (tooth == null || !tooth.Spawned) return false;
            int now = Find.TickManager.TicksGame;
            if (tooth.thingIDNumber == askedId && now - askedAt < 250) return asked;
            askedId = tooth.thingIDNumber;
            askedAt = now;
            asked = false;
            try { asked = Look(tooth); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the megalodon's tooth by the block: " + e, 81237981); }
            return asked;
        }

        static bool Look(Thing tooth)
        {
            List<Building> all = tooth.Map.listerBuildings.allBuildingsColonist;
            for (int i = 0; i < all.Count; i++)
            {
                ThingDef bd = all[i].def;
                if (bd.AllRecipes == null) continue;
                bool butcher = false;
                for (int j = 0; j < bd.AllRecipes.Count && !butcher; j++) butcher = Butchering(bd.AllRecipes[j]);
                if (butcher && Near(tooth, all[i])) return true;
            }
            return false;
        }

        static bool Sawing(StatRequest req)
        {
            Pawn p = req.HasThing ? req.Thing as Pawn : null;
            if (p == null || !p.Spawned || p.CurJob == null || p.CurJob.def != JobDefOf.DoBill) return false;
            if (p.CurJob.bill != null && !Butchering(p.CurJob.bill.recipe)) return false;
            Thing at = p.CurJob.targetA.Thing;
            if (at == null || !at.Spawned || at.Map != p.Map) return false;
            ThingDef d = Tooth();
            if (d == null) return false;
            List<Thing> all = p.Map.listerThings.ThingsOfDef(d);
            for (int i = 0; i < all.Count; i++) if (all[i].Spawned && Near(all[i], at)) return true;
            return false;
        }

        public override void TransformValue(StatRequest req, ref float val) { if (Sawing(req)) val *= Factor; }

        public override string ExplanationPart(StatRequest req)
        {
            return Sawing(req) ? "A megalodon's tooth by the block: x" + Factor.ToStringPercent() : null;
        }

        public static void Add()
        {
            StatDef stat = DefDatabase<StatDef>.GetNamedSilentFail("ButcheryFleshSpeed");
            if (stat == null) return;
            if (stat.parts == null) stat.parts = new List<StatPart>();
            for (int i = 0; i < stat.parts.Count; i++) if (stat.parts[i] is StatPart_PitMegalodonTooth) return;
            var p = new StatPart_PitMegalodonTooth();
            p.parentStat = stat;
            stat.parts.Add(p);
        }
    }
}
