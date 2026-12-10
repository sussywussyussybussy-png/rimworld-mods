// Parrying (not about the sea, but it lives here). Press the parry key (Mod settings > Open Seas; V by default) and
// every pawn you're fighting with - the one you're inhabiting (Perspective Shift), and any selected pawn of yours
// that's drafted - raises its guard for 500 ms of real time (paused time doesn't count). A melee blow that lands
// on a guarding pawn in that window is parried: no damage, a ringing clash, a yellow "Parry!", and the attacker is
// stunned. A guard that parries nothing leaves the pawn off balance: it's stunned instead.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public static class Parry
    {
        public const float Window = 0.5f;           // seconds
        public const int AttackerStun = 120;        // ticks (2 s)
        public const int MissStun = 60;             // ticks (1 s)

        class Guard { public float until; public bool parried; }
        static readonly Dictionary<Pawn, Guard> guards = new Dictionary<Pawn, Guard>();
        static readonly List<Pawn> done = new List<Pawn>();
        static float clock;                         // real seconds of unpaused play

        static FieldInfo stateAvatar, avatarPawn;   // PerspectiveShift.State.Avatar, PerspectiveShift.Avatar.pawn

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                h.Patch(AccessTools.Method(typeof(Verb_MeleeAttack), "TryCastShot"), new HarmonyMethod(typeof(Parry), "TryCastShot_Pre"));
                h.Patch(AccessTools.Method(typeof(Root), "Update"), null, new HarmonyMethod(typeof(Parry), "Root_Update_Post"));
                Type state = AccessTools.TypeByName("PerspectiveShift.State");
                Type avatar = AccessTools.TypeByName("PerspectiveShift.Avatar");
                if (state != null && avatar != null)
                {
                    stateAvatar = AccessTools.Field(state, "Avatar");
                    avatarPawn = AccessTools.Field(avatar, "pawn");
                }
                notes.Add("parry: ready" + (stateAvatar != null ? " (with Perspective Shift)" : ""));
            }
            catch (Exception e) { Log.Error("[Open Seas] parry setup: " + e); notes.Add("parry: FAILED"); }
        }

        static Pawn Inhabited()
        {
            try
            {
                object av = stateAvatar == null ? null : stateAvatar.GetValue(null);
                return av == null || avatarPawn == null ? null : avatarPawn.GetValue(av) as Pawn;
            }
            catch { return null; }
        }

        static bool CanGuard(Pawn p)
        {
            return p != null && p.Spawned && !p.Dead && !p.Downed && p.Map == Find.CurrentMap
                && (p.stances == null || p.stances.stunner == null || !p.stances.stunner.Stunned);
        }

        static void Root_Update_Post()
        {
            try { Update(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] parry: " + e, 81223050); }
        }

        static void Update()
        {
            if (Current.ProgramState != ProgramState.Playing || Current.Game == null || Find.TickManager == null || OpenSeasMod.Settings == null) { guards.Clear(); return; }      // (no game while it is being closed)
            if (!Find.TickManager.Paused) clock += Mathf.Min(Time.unscaledDeltaTime, 0.1f);

            KeyCode key = OpenSeasMod.Settings.parryKey;
            if (key != KeyCode.None && Input.GetKeyDown(key) && GUIUtility.keyboardControl == 0 && !Find.TickManager.Paused && !OpenSeasMod.ListeningForKey)
                Raise();

            // Guards that ran out without parrying anything: off balance.
            done.Clear();
            foreach (KeyValuePair<Pawn, Guard> kv in guards) if (clock > kv.Value.until) done.Add(kv.Key);
            foreach (Pawn p in done)
            {
                Guard g = guards[p];
                guards.Remove(p);
                if (g.parried || !CanGuard(p) || p.stances == null || p.stances.stunner == null) continue;
                p.stances.stunner.StunFor(MissStun, p, false, true, false);
            }
        }

        static void Raise()
        {
            var who = new List<Pawn>();
            Pawn inh = Inhabited();
            if (CanGuard(inh)) who.Add(inh);
            if (Find.Selector != null)
                foreach (object o in Find.Selector.SelectedObjectsListForReading)
                {
                    Pawn p = o as Pawn;
                    if (p == null || who.Contains(p) || !CanGuard(p) || p.Faction != Faction.OfPlayer || !p.Drafted) continue;
                    who.Add(p);
                }
            foreach (Pawn p in who)
            {
                if (guards.ContainsKey(p)) continue;              // already guarding: no re-arming mid-window
                guards[p] = new Guard { until = clock + Window };
            }
        }

        // A melee blow against a guarding pawn: parried.
        static bool TryCastShot_Pre(Verb_MeleeAttack __instance, ref bool __result)
        {
            if (guards.Count == 0) return true;
            Pawn def = __instance.CurrentTarget.Thing as Pawn;
            Guard g;
            if (def == null || !guards.TryGetValue(def, out g) || clock > g.until) return true;
            Pawn atk = __instance.CasterPawn;
            if (atk == null || atk == def || !def.Spawned || def.Downed) return true;
            g.parried = true;
            Map map = def.Map;
            if (atk.stances != null && atk.stances.stunner != null) atk.stances.stunner.StunFor(AttackerStun, def, true, true, false);
            SoundDef clash = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Parry_Clash");
            if (clash != null) clash.PlayOneShot(new TargetInfo(def.Position, map));
            Vector3 mid = (def.DrawPos + atk.DrawPos) * 0.5f;
            FleckMaker.ThrowMicroSparks(mid, map);
            FleckMaker.Static(mid, map, FleckDefOf.ShotFlash, 1.4f);
            MoteMaker.ThrowText(def.DrawPos + new Vector3(0f, 0f, 0.6f), map, "Parry!", Color.yellow, 2.2f);
            __result = true;                                       // the swing happened (cooldown and all); it just didn't land
            return false;
        }
    }
}
