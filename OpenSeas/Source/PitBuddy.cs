// BUDDY BREATHING (round 1209). On a layer, a diver standing next to another colonist who is shorter of air than they
// are (by at least a sixth of a tank) gets a button, "Share air with ...": the two breathe from one mouthpiece until
// they are even, each with the same share of their air left (the OS_PitBreath severities averaged). It saves the one
// in trouble at the cost of the pair. ErrorOnce 81224441. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitBuddy
    {
        public const float Gap = 0.15f;

        static Hediff Breath(Pawn p)
        {
            HediffDef def = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitBreath");
            return def == null || p.health == null ? null : p.health.hediffSet.GetFirstHediffOfDef(def);
        }

        static float Used(Pawn p) { Hediff h = Breath(p); return h == null ? 0f : h.Severity; }

        // the colonist beside p who is shortest of air, if short enough to need it
        static Pawn Buddy(Pawn p)
        {
            Pawn best = null;
            float mine = Used(p), worst = mine + Gap;
            IReadOnlyList<Pawn> ours = p.Map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn o = ours[i];
                if (o == p || o.Dead || !o.Position.InHorDistOf(p.Position, 1.5f) || CesspitBody.Breathes(o)) continue;
                float u = Used(o);
                if (u >= worst) { worst = u; best = o; }
            }
            return best;
        }

        public static Command Button(Pawn p)
        {
            if (p == null || !p.Spawned || !p.IsColonistPlayerControlled || CesspitLayers.DepthOf(p.Map) < 1 || CesspitBody.Breathes(p)) return null;
            Pawn o = Buddy(p);
            if (o == null) return null;
            var c = new Command_Action
            {
                defaultLabel = "Share air with " + o.LabelShort,
                defaultDesc = o.LabelShort + " is short of air. " + p.LabelShort + " can share their mouthpiece until the two of them are even: " + o.LabelShort
                    + " gets air back, and " + p.LabelShort + " has less left.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitBuddy", false) ?? BaseContent.BadTex,
                action = delegate
                {
                    try { Share(p, o); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] sharing air: " + e, 81224441); }
                }
            };
            if (p.Downed) c.Disable(p.LabelShort + " cannot reach " + o.LabelShort + ".");
            return c;
        }

        static void Share(Pawn p, Pawn o)
        {
            Hediff a = Breath(p), b = Breath(o);
            if (b == null) return;
            float even = ((a == null ? 0f : a.Severity) + b.Severity) / 2f;
            if (a == null) { a = HediffMaker.MakeHediff(b.def, p); a.Severity = 0.001f; p.health.AddHediff(a); }
            a.Severity = Mathf.Max(0.001f, even);
            b.Severity = Mathf.Max(0.001f, even);
            MoteMaker.ThrowText(o.DrawPos, o.Map, "*shares air*", 2.5f);
            Messages.Message(p.LabelShort + " shares their air with " + o.LabelShort + ": they breathe turn and turn about until they are even.", o, MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
