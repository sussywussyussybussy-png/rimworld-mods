// Favor of the Ocean - what crushing the Heart of the Sea gives a pawn.
//  - Waves never touch them (swells, tsunamis, whirlpools, waterspouts pass them by).
//  - In water they are fast (x2.5 move speed), can never drown and never tire; no pressure, no decompression;
//    Ocean Overhaul's depth rating is the highest tier (3: the abyss and the trenches).
//  - Abilities: Call the Swell (waves from every side converge on a spot and a towering wave crashes down on it)
//    and Deep Whirlpool (the sea swallows everything there, and gives it back later - the living, dead).
//  - Command the Tides: a button to set the strength of every wave in the world, 0-1000%.
// The world also remembers the leviathan here: whether it fled wounded once (it comes back scarred) and whether it
// has been slain.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class OceanWorld : GameComponent
    {
        public bool leviathanScarred, leviathanSlain;
        public int whaleSeen, whaleRisen, whaleDriven, whalePilots;      // the Devil Whale's record: visits, times it rose, times driven off, pilot fish taken
        public float tides = 1f;

        public OceanWorld(Game game) { }

        public static OceanWorld Get { get { return Current.Game == null ? null : Current.Game.GetComponent<OceanWorld>(); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref leviathanScarred, "leviathanScarred");
            Scribe_Values.Look(ref leviathanSlain, "leviathanSlain");
            Scribe_Values.Look(ref whaleSeen, "whaleSeen");
            Scribe_Values.Look(ref whaleRisen, "whaleRisen");
            Scribe_Values.Look(ref whaleDriven, "whaleDriven");
            Scribe_Values.Look(ref whalePilots, "whalePilots");
            Scribe_Values.Look(ref tides, "tides", 1f);
        }
    }

    public static class Favor
    {
        static HediffDef def;
        static readonly string[] Cleared = { "AC_Drowning", "OS_SwimExhaustion", "AC_PressureStrain", "AC_DecompressionDebt", "AC_Decompression", "DP_Pressure" };
        static List<HediffDef> cleared;

        public static HediffDef Def { get { if (def == null) def = DefDatabase<HediffDef>.GetNamedSilentFail("OS_FavorOfTheOcean"); return def; } }

        public static bool Has(Pawn p)
        {
            return p != null && p.health != null && Def != null && p.health.hediffSet.HasHediff(Def);
        }

        public static bool Has(Thing t) { return Has(t as Pawn); }

        // Breath of the Sea: a lesser, temporary share of the favor.
        static HediffDef blessedDef;
        public static bool Blessed(Pawn p)
        {
            if (blessedDef == null) blessedDef = DefDatabase<HediffDef>.GetNamedSilentFail("OS_TideBlessed");
            return p != null && p.health != null && blessedDef != null && p.health.hediffSet.HasHediff(blessedDef);
        }

        // Waves pass them by: the favored and the blessed.
        public static bool Untouched(Thing t) { Pawn p = t as Pawn; return Has(p) || Blessed(p) || FeederLoot.WaveProof(t); }

        public static float Tides { get { OceanWorld w = OceanWorld.Get; return w == null ? 1f : w.tides; } }

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                MethodInfo addAfloat = AccessTools.Method(AccessTools.TypeByName("RimWorldWaves.WavesApi"), "AddKeepsAfloat");
                if (addAfloat != null) { Func<Pawn, bool> f = Has; addAfloat.Invoke(null, new object[] { f }); }
                Type dr = AccessTools.TypeByName("Mermaid.StatWorker_AC_DepthRating");
                if (dr != null)
                {
                    foreach (string n in new[] { "Of", "Adjusted" })
                    {
                        MethodInfo m = AccessTools.Method(dr, n, new[] { typeof(Pawn) });
                        if (m != null) h.Patch(m, null, new HarmonyMethod(typeof(Favor), n == "Of" ? "DepthOf_Post" : "DepthAdj_Post"));
                    }
                    MethodInfo gv = AccessTools.Method(dr, "GetValueUnfinalized");
                    if (gv != null) h.Patch(gv, null, new HarmonyMethod(typeof(Favor), "DepthStat_Post"));
                }
                MethodInfo cost = AccessTools.Method(typeof(Pawn_PathFollower), "CostToMoveIntoCell", new[] { typeof(Pawn), typeof(IntVec3) });
                if (cost != null)
                {
                    var post = new HarmonyMethod(typeof(Favor), "Cost_Post");
                    post.priority = Priority.Last;            // after anything else that slows swimmers
                    h.Patch(cost, null, post);
                }
                notes.Add("favor of the ocean: ready");
            }
            catch (Exception e) { Log.Error("[Open Seas] favor of the ocean: " + e); notes.Add("favor of the ocean: FAILED"); }
        }

        // Swimming speed. The water itself costs far more to cross than a pawn's own stride (deep water adds dozens of
        // ticks per cell), so a faster stride alone barely helps. The favored ignore the water entirely: a cell of sea
        // costs them only their (already sea-quickened) stride. The blessed shed most of it.
        static void Cost_Post(Pawn pawn, IntVec3 c, ref float __result)
        {
            if (pawn == null || pawn.Map == null || !c.InBounds(pawn.Map)) return;
            TerrainDef t = pawn.Map.terrainGrid.TerrainAt(c);
            if (t == null || !t.IsWater) return;
            bool fav = Has(pawn);
            if (!fav && !Blessed(pawn)) return;
            bool diag = c.x != pawn.Position.x && c.z != pawn.Position.z;
            float stride = diag ? pawn.TicksPerMoveDiagonal : pawn.TicksPerMoveCardinal;
            if (fav) __result = Mathf.Min(__result, Mathf.Max(1f, stride));
            else __result = Mathf.Min(__result, stride + Mathf.Max(0f, __result - stride) * 0.25f);
        }

        static void DepthOf_Post(Pawn pawn, ref int __result) { if (Has(pawn)) __result = 3; }
        static void DepthAdj_Post(Pawn pawn, ref float __result) { if (Has(pawn)) __result = 3f; }
        static void DepthStat_Post(StatRequest req, ref float __result) { if (Has(req.Thing as Pawn)) __result = 3f; }

        // No drowning, no tiring in the water, no pressure.
        public static void Cleanse(Pawn p)
        {
            if (cleared == null)
            {
                cleared = new List<HediffDef>();
                foreach (string n in Cleared) { HediffDef d = DefDatabase<HediffDef>.GetNamedSilentFail(n); if (d != null) cleared.Add(d); }
            }
            foreach (HediffDef d in cleared)
            {
                Hediff hd = p.health.hediffSet.GetFirstHediffOfDef(d);
                if (hd != null) p.health.RemoveHediff(hd);
            }
        }
    }

    public class HediffCompProperties_OceanFavor : HediffCompProperties
    {
        public HediffCompProperties_OceanFavor() { compClass = typeof(HediffComp_OceanFavor); }
    }

    public class HediffComp_OceanFavor : HediffComp
    {
        static readonly string[] Abilities = { "OS_CallTheSwell", "OS_DeepWhirlpool", "OS_TidalStep", "OS_CallOfTheDeep", "OS_RiptideLash", "OS_BreathOfTheSea", "OS_RogueWave" };

        public override void CompPostPostAdd(DamageInfo? dinfo)
        {
            base.CompPostPostAdd(dinfo);
            Grant();
        }

        void Grant()
        {
            Pawn p = Pawn;
            if (p == null || p.abilities == null) return;
            foreach (string n in Abilities)
            {
                AbilityDef a = DefDatabase<AbilityDef>.GetNamedSilentFail(n);
                if (a != null && p.abilities.GetAbility(a) == null) p.abilities.GainAbility(a);
            }
        }

        public override void CompPostPostRemoved()
        {
            base.CompPostPostRemoved();
            Pawn p = Pawn;
            if (p == null || p.abilities == null) return;
            foreach (string n in Abilities)
            {
                AbilityDef a = DefDatabase<AbilityDef>.GetNamedSilentFail(n);
                if (a != null) p.abilities.RemoveAbility(a);
            }
        }

        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);
            Pawn p = Pawn;
            if (p == null || !p.IsHashIntervalTick(60)) return;
            Favor.Cleanse(p);
            if (p.IsHashIntervalTick(600)) Grant();          // e.g. after loading a save made before the abilities existed
        }

        public override IEnumerable<Gizmo> CompGetGizmos()
        {
            Pawn p = Pawn;
            if (p == null || p.Faction != Faction.OfPlayer) yield break;
            yield return new Command_Action
            {
                defaultLabel = "Command the tides: " + Mathf.RoundToInt(Favor.Tides * 100f) + "%",
                defaultDesc = "Set how strong every wave in the world is, from a dead calm (0%) to the sea let loose (1000%). Those with the favor of the ocean are never touched by them.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Abilities/CommandTides", false) ?? BaseContent.BadTex,
                action = delegate { Find.WindowStack.Add(new Dialog_Tides()); }
            };
        }
    }

    public class Dialog_Tides : Window
    {
        float value;

        public Dialog_Tides()
        {
            value = Favor.Tides;
            doCloseButton = true;
            doCloseX = true;
            absorbInputAroundWindow = true;
            closeOnClickedOutside = true;
        }

        public override Vector2 InitialSize { get { return new Vector2(460f, 200f); } }

        public override void DoWindowContents(Rect inRect)
        {
            var l = new Listing_Standard();
            l.Begin(inRect);
            Text.Font = GameFont.Medium;
            l.Label("Command the tides");
            Text.Font = GameFont.Small;
            l.Label("Every wave in the world: " + Mathf.RoundToInt(value * 100f) + "%" + (value <= 0.001f ? " (dead calm)" : value >= 9.99f ? " (the sea let loose)" : ""));
            value = Mathf.Round(l.Slider(value, 0f, 10f) * 20f) / 20f;
            l.End();
            OceanWorld w = OceanWorld.Get;
            if (w != null) w.tides = value;
        }
    }

    // In the water, the favored move like they belong there.
    public class StatPart_OceanFavor : StatPart
    {
        public float factor = 7.5f;        // the favored
        public float blessed = 2.5f;       // those given the Breath of the Sea

        float Factor(StatRequest req)
        {
            Pawn p = req.Thing as Pawn;
            if (p == null || !p.Spawned || p.Map == null) return 1f;
            TerrainDef t = p.Map.terrainGrid.TerrainAt(p.Position);
            if (t == null || !t.IsWater) return 1f;
            if (Favor.Has(p)) return factor;
            if (Favor.Blessed(p)) return blessed;
            return 1f;
        }

        public override void TransformValue(StatRequest req, ref float val)
        {
            val *= Factor(req);
        }

        public override string ExplanationPart(StatRequest req)
        {
            float f = Factor(req);
            if (f <= 1f) return null;
            return (f >= factor ? "Favor of the ocean" : "Breath of the sea") + " (in water): x" + f.ToString("0.##");
        }
    }

    // Crushing the Heart of the Sea.
    public class CompUseEffect_OceanFavor : CompUseEffect
    {
        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            if (usedBy == null || Favor.Def == null) return;
            if (!Favor.Has(usedBy)) usedBy.health.AddHediff(Favor.Def);
            if (usedBy.Spawned)
            {
                FleckMaker.Static(usedBy.DrawPos, usedBy.Map, FleckDefOf.PsycastAreaEffect, 6f);
                for (int i = 0; i < 8; i++)
                    FleckMaker.WaterSplash(usedBy.DrawPos + new Vector3(Rand.Range(-2f, 2f), 0f, Rand.Range(-2f, 2f)), usedBy.Map, Rand.Range(1.5f, 3f), Rand.Range(2f, 5f));
                SoundDef sd = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Leviathan_Wail");
                if (sd != null) Verse.Sound.SoundStarter.PlayOneShotOnCamera(sd, usedBy.Map);
            }
            Find.LetterStack.ReceiveLetter("Favor of the ocean",
                usedBy.LabelShort + " has crushed the heart of the sea. Its tide pours into " + usedBy.gender.GetPossessive() + " blood: the waves will never touch "
                + usedBy.gender.GetObjective() + " again, the water carries " + usedBy.gender.GetObjective() + " like one of its own, and it answers " + usedBy.gender.GetPossessive() + " call.",
                LetterDefOf.PositiveEvent, usedBy);
        }
    }
}
