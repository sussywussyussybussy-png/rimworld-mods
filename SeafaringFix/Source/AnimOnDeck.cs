// Seafaring Fix - Melee Animation's executions (and other animations) play on a ship's deck.
// Melee Animation draws an animated pawn by taking the draw settings the game worked out for that pawn on its last
// ordinary draw, and adjusting them. Pawns on a deck are drawn by Vehicle Map Framework instead, so those settings were
// never worked out: the pawn in them is empty, the body-tattoo check throws on every frame ("Rendering exception when
// doing animation Execution"), and the execution never plays out. The pawn is now filled in (with clothes and headgear
// drawn) whenever it is missing, before Melee Animation uses them.
// C# 5; built into SeafaringFix.DeckWeapons.dll (see build.sh).
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace SeafaringFix.DeckWeapons
{
    public static class AnimOnDeck
    {
        static int filled;

        public static void Patch(Harmony h, List<string> notes)
        {
            Type t = AccessTools.TypeByName("AM.Patches.Patch_PawnRenderer_RenderPawnAt");
            MethodInfo m = t == null ? null : AccessTools.Method(t, "MakeDrawArgs");
            if (m == null) { notes.Add("animations on deck: Melee Animation not here"); return; }
            ParameterInfo[] ps = m.GetParameters();
            if (ps.Length != 3 || ps[1].ParameterType != typeof(Pawn) || ps[2].ParameterType != typeof(PawnDrawParms).MakeByRefType())
            { notes.Add("animations on deck: Melee Animation changed, not patched"); return; }
            h.Patch(m, new HarmonyMethod(typeof(AnimOnDeck), "MakeArgs_Pre"));
            notes.Add("animations on deck: on");
            // ... and drawn on top of the deck, not under it: while an animation on a deck draws, its root is lifted to
            // the height Vehicle Map Framework draws that deck's pawns at
            try
            {
                Type ar = AccessTools.TypeByName("AM.AnimRenderer");
                rootF = ar == null ? null : AccessTools.Field(ar, "RootTransform");
                mapP = ar == null ? null : AccessTools.Property(ar, "Map");
                if (ar != null)
                    foreach (FieldInfo f in AccessTools.GetDeclaredFields(ar))
                        if (!f.IsStatic && (typeof(IEnumerable<Pawn>).IsAssignableFrom(f.FieldType))) { pawnsF = f; break; }
                int n = 0;
                if (rootF != null && rootF.FieldType == typeof(Matrix4x4) && mapP != null)
                    foreach (MethodInfo d in AccessTools.GetDeclaredMethods(ar))
                    {
                        if (d.IsStatic || d.IsAbstract || !d.Name.StartsWith("Draw", StringComparison.Ordinal) || d.Name == "DrawGUI") continue;
                        h.Patch(d, new HarmonyMethod(typeof(AnimOnDeck), "Draw_Pre"), null, null, new HarmonyMethod(typeof(AnimOnDeck), "Draw_Fin"));
                        n++;
                    }
                notes.Add(n > 0 ? "animations on deck drawn above it (" + n + " draw calls" + (pawnsF == null ? ", no pawn list" : "") + ")" : "animations on deck: height not patched (Melee Animation changed: root " + (rootF != null) + ", map " + (mapP != null) + ")");
            }
            catch (Exception e) { notes.Add("animations on deck: height not patched (" + e.Message + ")"); }
        }

        static FieldInfo rootF, pawnsF;
        static PropertyInfo mapP;
        static bool toldLift;
        [ThreadStatic] static int depth;
        [ThreadStatic] static float lifted;

        // the height a deck's pawns are drawn at: one of the animation's own pawns, as Vehicle Map Framework draws it
        static float DeckHeight(object renderer, Map deck)
        {
            float y = float.MinValue;
            if (pawnsF != null)
            {
                IEnumerable<Pawn> ps = pawnsF.GetValue(renderer) as IEnumerable<Pawn>;
                if (ps != null) foreach (Pawn p in ps) if (p != null && p.Spawned && p.Map == deck) y = Mathf.Max(y, p.DrawPos.y);
            }
            if (y == float.MinValue)
                foreach (Pawn p in deck.mapPawns.AllPawnsSpawned) { y = p.DrawPos.y; break; }
            return y;
        }

        static void Draw_Pre(object __instance)
        {
            if (depth++ > 0) return;                    // nested draw calls: lifted once, by the outermost
            lifted = 0f;
            try
            {
                Map m = mapP.GetValue(__instance, null) as Map;
                if (m == null || !Vmf.IsDeck(m)) return;
                Pawn ship = Vmf.VehicleOf(m);
                if (ship == null || !ship.Spawned) return;
                Matrix4x4 root = (Matrix4x4)rootF.GetValue(__instance);
                float want = DeckHeight(__instance, m);
                if (want == float.MinValue || want <= root.m13) return;
                lifted = want - root.m13;
                if (!toldLift)
                {
                    toldLift = true;
                    Log.Message("[Seafaring Fix] an animation on " + ship.LabelShort + "'s deck: root at (" + root.m03.ToString("0.0") + ", " + root.m13.ToString("0.00") + ", " + root.m23.ToString("0.0") + "), deck pawns drawn at height " + want.ToString("0.00") + ", ship at " + ship.DrawPos + ": lifted by " + lifted.ToString("0.00") + ".");
                }
                root.m13 += lifted;
                rootF.SetValue(__instance, root);
            }
            catch { lifted = 0f; }
        }

        static Exception Draw_Fin(object __instance, Exception __exception)
        {
            if (--depth > 0) return __exception;
            if (lifted != 0f)
            {
                try { Matrix4x4 root = (Matrix4x4)rootF.GetValue(__instance); root.m13 -= lifted; rootF.SetValue(__instance, root); } catch { }
                lifted = 0f;
            }
            return __exception;
        }

        static void MakeArgs_Pre(Pawn __1, ref PawnDrawParms __2)
        {
            if (__2.pawn != null || __1 == null) return;
            __2.pawn = __1;
            __2.flags |= PawnRenderFlags.Clothes | PawnRenderFlags.Headgear;
            if (filled++ == 0) Log.Message("[Seafaring Fix] Melee Animation had no draw settings for " + __1.LabelShort + " (on a deck): filled in, so the animation plays.");
        }
    }
}
