// Seafaring Fix - swimmers face the way they swim.
// A pawn walking through water sometimes kept facing one way while it swam another. Something in the mod list
// takes the turn away from the game's own rotation update for swimmers (not found by reading the patches: the
// candidates are a job that claims to handle facing itself, a stun, or Perspective Shift's avatar). After the
// game's update, a pawn moving under its own power through water, and not aiming or firing, is turned to face the
// next cell it is stepping into - the game's own rule. In dev mode, every correction logs (at most once a minute
// per pawn) what was holding the facing, so the culprit can be named.
// C# 5; built into SeafaringFix.DeckWeapons.dll (see build.sh).
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;

namespace SeafaringFix.DeckWeapons
{
    public static class SwimFacing
    {
        static FieldInfo pawnF;
        static MethodInfo isAvatar;
        static readonly Dictionary<int, int> lastLog = new Dictionary<int, int>();

        public static void Patch(Harmony h, List<string> notes)
        {
            pawnF = AccessTools.Field(typeof(Pawn_RotationTracker), "pawn");
            MethodInfo upd = AccessTools.Method(typeof(Pawn_RotationTracker), "UpdateRotation");
            if (pawnF == null || upd == null) { notes.Add("swim facing: game changed, off"); return; }
            Type st = AccessTools.TypeByName("PerspectiveShift.State");
            isAvatar = st == null ? null : AccessTools.Method(st, "IsAvatar", new[] { typeof(Pawn) });
            h.Patch(upd, null, new HarmonyMethod(typeof(SwimFacing), "Update_Post"));
            notes.Add("swimmers face the way they swim");
        }

        static bool Avatar(Pawn p)
        {
            if (isAvatar == null) return false;
            try { return (bool)isAvatar.Invoke(null, new object[] { p }); } catch { return false; }
        }

        static void Update_Post(Pawn_RotationTracker __instance)
        {
            try
            {
                Pawn p = pawnF.GetValue(__instance) as Pawn;
                if (p == null || !p.Spawned || p.Dead || p.Downed || p.pather == null || !p.pather.Moving) return;
                Map map = p.Map;
                TerrainDef ter = p.Position.GetTerrain(map);
                if (ter == null || !ter.IsWater) return;
                if (p.stances != null && p.stances.curStance is Stance_Busy) return;      // aiming or firing: it faces its target
                if (p.def.race == null || p.RaceProps.FleshType == null) return;
                IntVec3 next = p.pather.nextCell;
                if (!next.IsValid || next == p.Position) return;
                IntVec3 d = next - p.Position;
                Rot4 want = d.x > 0 ? Rot4.East : d.x < 0 ? Rot4.West : d.z > 0 ? Rot4.North : Rot4.South;
                if (p.Rotation == want) return;
                bool avatar = Avatar(p);
                if (Prefs.DevMode)
                {
                    int now = Find.TickManager.TicksGame, last;
                    if (!lastLog.TryGetValue(p.thingIDNumber, out last) || now - last > 3600)
                    {
                        lastLog[p.thingIDNumber] = now;
                        bool handling = p.jobs != null && p.jobs.HandlingFacing;
                        bool stunned = p.stances != null && p.stances.stunner != null && p.stances.stunner.Stunned;
                        Log.Message("[Seafaring Fix] swimmer facing held: " + p.LabelShort + " facing " + p.Rotation.ToStringHuman() + ", moving " + want.ToStringHuman()
                            + "; job " + (p.CurJob == null ? "none" : p.CurJob.def.defName) + " (" + (p.jobs != null && p.jobs.curDriver != null ? p.jobs.curDriver.GetType().FullName : "-") + ")"
                            + (handling ? ", job handles facing" : "") + (stunned ? ", stunned" : "") + (avatar ? ", Perspective Shift avatar" : "")
                            + (p.Drafted ? ", drafted" : "") + (avatar ? " - left to Perspective Shift" : " - corrected"));
                    }
                }
                if (avatar) return;                 // its player steers it; Perspective Shift owns its facing
                p.Rotation = want;
            }
            catch { }
        }
    }
}
