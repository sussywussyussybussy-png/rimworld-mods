// Perspective Shift Fixes
// Inhabiting a pawn that isn't part of the colony (a wild animal, say) and drafting it locked the game: the UI
// vanished, Esc did nothing, only WASD worked. Two mods collided:
//  1. Run and Gun's button code for drafted pawns checks pawn.Faction.Equals(player faction), which throws when the
//     pawn has no faction. Only Perspective Shift can draft a pawn like that, so Run and Gun never met one.
//  2. Perspective Shift draws the inhabited pawn's buttons itself, in the middle of the game's UI pass, without
//     catching errors: that one throw aborted the whole UI on every frame (so Esc was never read), left the selection
//     swapped to the inhabited pawn, and took Perspective Shift's own "Return to Director" button with it.
// This fixes 1 and makes 2 harmless: a failing button from any mod costs only that button, never the UI.
// C# 5 (built with the .NET Framework compiler against RimWorld 1.7's libraries; see build.sh).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace PerspectiveShiftFixes
{
    [StaticConstructorOnStartup]
    public static class Fixes
    {
        static readonly FieldInfo selectorSelected = AccessTools.Field(typeof(Selector), "selected");
        static FieldInfo drawingTopRight;   // PerspectiveShift.State.DrawingTopRightGizmos
        static FieldInfo stateAvatar;       // PerspectiveShift.State.Avatar
        static FieldInfo avatarPawn;        // PerspectiveShift.Avatar.pawn
        static MethodInfo clearAvatar;      // PerspectiveShift.State.ClearAvatar()
        static readonly HashSet<string> reported = new HashSet<string>();

        // UI state saved before Perspective Shift draws, put back if it throws.
        static List<object> savedSelection;
        static Matrix4x4 savedMatrix, savedMatrixOuter;
        static Color savedColor, savedColorOuter;
        static TextAnchor savedAnchor, savedAnchorOuter;
        static GameFont savedFont, savedFontOuter;

        static Fixes()
        {
            var h = new Harmony("local.perspectiveshiftfixes");
            var notes = new List<string>();

            Type rg = AccessTools.TypeByName("RunAndGun.Harmony.Pawn_DraftController_GetGizmos_Patch");
            if (rg != null) notes.Add(Try(h, AccessTools.Method(rg, "Postfix"), "RunAndGun_Prefix", null, null, "Run and Gun buttons"));

            Type state = AccessTools.TypeByName("PerspectiveShift.State");
            Type avatar = AccessTools.TypeByName("PerspectiveShift.Avatar");
            if (state != null && avatar != null)
            {
                drawingTopRight = AccessTools.Field(state, "DrawingTopRightGizmos");
                stateAvatar = AccessTools.Field(state, "Avatar");
                avatarPawn = AccessTools.Field(avatar, "pawn");
                clearAvatar = AccessTools.Method(state, "ClearAvatar");
                notes.Add(Try(h, AccessTools.Method(avatar, "DrawPlayerGizmos"), "Draw_Prefix", "Draw_Transpiler", "Draw_Finalizer", "Perspective Shift button bar"));
                notes.Add(Try(h, AccessTools.Method(state, "OnGUI"), "OnGUI_Prefix", null, "OnGUI_Finalizer", "Perspective Shift UI"));
            }
            Log.Message("[Perspective Shift Fixes] " + (notes.Count == 0 ? "nothing to fix: Perspective Shift and Run and Gun are not loaded." : string.Join("; ", notes.ToArray()) + "."));
        }

        static string Try(Harmony h, MethodInfo target, string prefix, string transpiler, string finalizer, string what)
        {
            if (target == null) return what + ": not found";
            try
            {
                h.Patch(target,
                    prefix == null ? null : new HarmonyMethod(typeof(Fixes), prefix),
                    null,
                    transpiler == null ? null : new HarmonyMethod(typeof(Fixes), transpiler),
                    finalizer == null ? null : new HarmonyMethod(typeof(Fixes), finalizer));
                return what + ": fixed";
            }
            catch (Exception e)
            {
                Log.Error("[Perspective Shift Fixes] could not patch " + what + ": " + e);
                return what + ": FAILED";
            }
        }

        // ---------- 1. Run and Gun ----------

        // For a pawn with no faction Run and Gun adds nothing anyway (its toggle is for the player's own pawns): hand
        // the buttons straight through instead of reaching the check that throws. (__0 is the buttons so far, __1 the pawn.)
        static bool RunAndGun_Prefix(IEnumerable<Gizmo> __0, Pawn __1, ref IEnumerable<Gizmo> __result)
        {
            if (__1 == null || __1.Faction != null) return true;
            __result = __0 ?? Enumerable.Empty<Gizmo>();
            return false;
        }

        // ---------- 2. Perspective Shift's button bar ----------

        static void Draw_Prefix()
        {
            savedSelection = Find.Selector != null ? new List<object>(Find.Selector.SelectedObjects) : null;
            savedMatrix = GUI.matrix;
            savedColor = GUI.color;
            savedAnchor = Text.Anchor;
            savedFont = Text.Font;
        }

        // Perspective Shift asks the inhabited pawn for its buttons; any mod's button code can throw in there. Take
        // every button up to the failure instead of losing the whole bar, and always leave a way out.
        static IEnumerable<CodeInstruction> Draw_Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            MethodInfo safe = AccessTools.Method(typeof(Fixes), "SafeGizmos");
            int replaced = 0;
            foreach (CodeInstruction ci in instructions)
            {
                var m = ci.operand as MethodInfo;
                if (m != null && (ci.opcode == OpCodes.Callvirt || ci.opcode == OpCodes.Call) && m.Name == "GetGizmos"
                    && m.GetParameters().Length == 0 && typeof(Thing).IsAssignableFrom(m.DeclaringType))
                {
                    ci.opcode = OpCodes.Call;
                    ci.operand = safe;
                    replaced++;
                }
                yield return ci;
            }
            if (replaced == 0) Log.Warning("[Perspective Shift Fixes] Perspective Shift's button bar has changed; only the error catching applies.");
        }

        public static IEnumerable<Gizmo> SafeGizmos(Thing thing)
        {
            var list = new List<Gizmo>();
            if (thing == null) return list;
            IEnumerator<Gizmo> e = null;
            try
            {
                e = thing.GetGizmos().GetEnumerator();
                while (e.MoveNext())
                    if (e.Current != null) list.Add(e.Current);
            }
            catch (Exception ex)
            {
                Report("listing the buttons of " + thing.LabelShort, ex);
                AddWayOut(thing, list);
            }
            finally
            {
                if (e != null)
                {
                    try { e.Dispose(); } catch { }
                }
            }
            return list;
        }

        // Perspective Shift adds its "Return to Director" button last, so a failure earlier in the chain loses it.
        static void AddWayOut(Thing thing, List<Gizmo> list)
        {
            if (clearAvatar == null || thing == null || thing != AvatarPawn()) return;
            list.Add(new Command_Action
            {
                defaultLabel = "Stop inhabiting",
                defaultDesc = "Return to the normal view. (Added by Perspective Shift Fixes because another mod's buttons failed for this pawn.)",
                icon = ContentFinder<Texture2D>.Get("Gizmos/DirectorMode", false) ?? BaseContent.BadTex,
                action = delegate
                {
                    try { clearAvatar.Invoke(null, null); }
                    catch (Exception x) { Log.Error("[Perspective Shift Fixes] could not stop inhabiting: " + x); }
                }
            });
        }

        static Exception Draw_Finalizer(Exception __exception)
        {
            if (__exception == null) return null;
            RestoreSelection();
            ResetDrawingFlag();
            GUI.matrix = savedMatrix;
            GUI.color = savedColor;
            Text.Anchor = savedAnchor;
            Text.Font = savedFont;
            Report("drawing the inhabited pawn's buttons", __exception);
            return null;
        }

        // ---------- 3. All of Perspective Shift's UI ----------

        static void OnGUI_Prefix()
        {
            savedMatrixOuter = GUI.matrix;
            savedColorOuter = GUI.color;
            savedAnchorOuter = Text.Anchor;
            savedFontOuter = Text.Font;
        }

        // Whatever goes wrong in Perspective Shift's UI, the game's own UI (main buttons, windows, Esc) still runs.
        static Exception OnGUI_Finalizer(Exception __exception)
        {
            if (__exception == null) return null;
            ResetDrawingFlag();
            GUI.matrix = savedMatrixOuter;
            GUI.color = savedColorOuter;
            Text.Anchor = savedAnchorOuter;
            Text.Font = savedFontOuter;
            Report("Perspective Shift's UI", __exception);
            return null;
        }

        // ---------- helpers ----------

        static Pawn AvatarPawn()
        {
            try
            {
                object av = stateAvatar == null ? null : stateAvatar.GetValue(null);
                return av == null || avatarPawn == null ? null : avatarPawn.GetValue(av) as Pawn;
            }
            catch { return null; }
        }

        static void RestoreSelection()
        {
            if (savedSelection == null || Find.Selector == null || selectorSelected == null) return;
            var sel = selectorSelected.GetValue(Find.Selector) as List<object>;
            if (sel == null) return;
            sel.Clear();
            foreach (object o in savedSelection)
            {
                var t = o as Thing;
                if (t != null && (t.Destroyed || !t.Spawned)) continue;
                sel.Add(o);
            }
        }

        static void ResetDrawingFlag()
        {
            try { if (drawingTopRight != null) drawingTopRight.SetValue(null, false); } catch { }
        }

        static void Report(string where, Exception ex)
        {
            Exception inner = ex is TargetInvocationException && ex.InnerException != null ? ex.InnerException : ex;
            string first = (inner.StackTrace ?? "").Split('\n').Select(delegate(string s) { return s.Trim(); })
                .FirstOrDefault(delegate(string s) { return s.Length > 0; }) ?? "";
            string key = where + "|" + inner.GetType().Name + "|" + first;
            lock (reported)
            {
                if (!reported.Add(key)) return;
            }
            Log.Warning("[Perspective Shift Fixes] An error in " + where + " was caught so the UI keeps working (shown once): " + inner);
        }
    }
}
