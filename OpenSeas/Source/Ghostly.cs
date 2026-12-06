// The ghost ship's helmsman looks like what it is: pale, see-through, faintly glowing and drifting with a cold
// light, instead of an ordinary villager. Every part of the pawn (body, head, hair, clothes) is drawn through the
// game's own material override with a translucent spectral tint. Ghosts are the pawns named "the ghost"
// (ShipEncounters.Ghost). C# 5.
using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class Ghostly
    {
        static readonly Dictionary<Material, Material> mats = new Dictionary<Material, Material>();
        static readonly Color Tint = new Color(0.72f, 0.9f, 1f, 0.42f);

        public static void Patch(Harmony h, List<string> notes)
        {
            var over = AccessTools.Method(typeof(PawnRenderer), "OverrideMaterialIfNeeded");
            var needs = AccessTools.Method(typeof(PawnRenderer), "PawnNeedsHediffMaterial");
            if (over == null) { notes.Add("ghosts: drawn plain (game changed)"); return; }
            h.Patch(over, null, new HarmonyMethod(typeof(Ghostly), "Over_Post") { priority = Priority.Last });
            if (needs != null) h.Patch(needs, null, new HarmonyMethod(typeof(Ghostly), "Needs_Post"));
            // The game draws a pawn part by part (body, head, hair, each piece of clothing), each part's material chosen by
            // its node worker; the cached whole-pawn path above is not used for ghosts (Needs_Post), so the parts are it.
            int parts = 0;
            var types = new List<Type>(GenTypes.AllSubclasses(typeof(PawnRenderNodeWorker)));
            types.Add(typeof(PawnRenderNodeWorker));
            foreach (Type t in types)
            {
                System.Reflection.MethodInfo m = t.GetMethod("GetMaterial", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.DeclaredOnly, null, new[] { typeof(PawnRenderNode), typeof(PawnDrawParms) }, null);
                if (m == null || m.IsAbstract) continue;
                try { h.Patch(m, null, new HarmonyMethod(typeof(Ghostly), "Part_Post") { priority = Priority.Last }); parts++; } catch { }
            }
            notes.Add("ghosts drawn spectral (" + parts + " kinds of pawn parts)");
            var tick = AccessTools.Method(typeof(TickManager), "DoSingleTick");
            if (tick != null) h.Patch(tick, null, new HarmonyMethod(typeof(Ghostly), "Tick_Post"));
            notes.Add("ghosts look like ghosts");
        }

        public static bool IsGhost(Pawn p)
        {
            if (p == null) return false;
            NameSingle n = p.Name as NameSingle;
            if (n != null && n.Name == "the ghost") return true;
            return GhostShip.IsHaunted(p);
        }

        static readonly System.Reflection.FieldInfo pawnF = AccessTools.Field(typeof(PawnRenderer), "pawn");

        static void Over_Post(PawnRenderer __instance, ref Material __result)
        {
            try
            {
                if (__result == null || pawnF == null) return;
                Pawn p = pawnF.GetValue(__instance) as Pawn;
                if (!IsGhost(p)) return;
                __result = Spectral(__result);
            }
            catch { }
        }

        static readonly HashSet<Pawn> drawn = new HashSet<Pawn>();

        static void Part_Post(PawnDrawParms __1, ref Material __result)
        {
            try
            {
                if (__result == null || !IsGhost(__1.pawn)) return;
                lock (gate) drawn.Add(__1.pawn);
                __result = Spectral(__result);
            }
            catch { }
        }

        // Pawns are prepared for drawing on worker threads, and materials can only be made on the main thread: a worker
        // only looks up what is made; anything missing is made on the main thread (MainThread, every frame) and used
        // from the next frame on.
        static readonly object gate = new object();
        static readonly HashSet<Material> pending = new HashSet<Material>();
        static readonly HashSet<Material> made = new HashSet<Material>();

        static Material Spectral(Material m)
        {
            lock (gate)
            {
                Material g;
                if (mats.TryGetValue(m, out g)) return g;
                if (made.Contains(m)) return m;
                pending.Add(m);
            }
            return m;
        }

        public static void MainThread()
        {
            List<Material> todo;
            lock (gate) { if (pending.Count == 0) { drawn.Clear(); return; } todo = new List<Material>(pending); pending.Clear(); }
            foreach (Material m in todo)
            {
                Material g = m;
                try
                {
                    Texture2D tex = m.mainTexture as Texture2D;
                    if (tex != null) g = MaterialPool.MatFrom(new MaterialRequest(tex, ShaderDatabase.Transparent, Tint));
                }
                catch { }
                lock (gate) { mats[m] = g; made.Add(g); }
            }
            // the ghosts drawn with plain materials meanwhile are drawn afresh, with these
            List<Pawn> redo;
            lock (gate) { redo = new List<Pawn>(drawn); drawn.Clear(); }
            foreach (Pawn p in redo)
            {
                try { if (p != null && !p.Destroyed && p.Drawer != null && p.Drawer.renderer != null) p.Drawer.renderer.SetAllGraphicsDirty(); } catch { }
            }
        }

        static void Needs_Post(PawnRenderer __instance, ref bool __result)
        {
            if (__result || pawnF == null) return;
            try { if (IsGhost(pawnF.GetValue(__instance) as Pawn)) __result = true; } catch { }
        }

        // a cold glow and wisps about it
        static void Tick_Post()
        {
            int now = Find.TickManager.TicksGame;
            if (now % 20 != 3) return;
            try
            {
                foreach (Map m in Find.Maps)
                {
                    IReadOnlyList<Pawn> ps = m.mapPawns.AllPawnsSpawned;
                    for (int i = 0; i < ps.Count; i++)
                    {
                        Pawn p = ps[i];
                        if (!IsGhost(p)) continue;
                        if (p.CurJob == null || p.CurJob.def != JobDefOf.Wait_MaintainPosture)
                        {
                            Verse.AI.Job stand = JobMaker.MakeJob(JobDefOf.Wait_MaintainPosture, 4000);
                            try { p.jobs.TryTakeOrderedJob(stand, Verse.AI.JobTag.Misc); } catch { }
                        }
                        Vector3 at = p.DrawPos;
                        if (Decks.IsDeck(m)) at = Decks.ToSea(m, at);
                        Map root = Decks.Root(m);
                        if (root == null) continue;
                        FleckMaker.ThrowLightningGlow(at, root, 0.9f);
                        if (Rand.Chance(0.5f)) FleckMaker.ThrowAirPuffUp(at + new Vector3(Rand.Range(-0.3f, 0.3f), 0f, Rand.Range(-0.2f, 0.4f)), root);
                    }
                }
            }
            catch { }
        }
    }
}
