// Seafaring Fix - a dev tool to find out who turns a pawn. "Dev: trace facing (selected, 30 s)" (Seafaring Fix
// debug actions): for the selected pawns, every change of facing is logged with the code that made it (the first
// frames of the call stack outside the game's own rotation code), and once a second, while one of them is walking
// and facing a different way from its next step, that is logged too.
// C# 5; built into SeafaringFix.DeckWeapons.dll (see build.sh).
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using HarmonyLib;
using LudeonTK;
using RimWorld;
using Verse;

namespace SeafaringFix.DeckWeapons
{
    public static class FacingTrace
    {
        static readonly HashSet<int> traced = new HashSet<int>();
        static readonly List<Pawn> pawns = new List<Pawn>();
        static int until = -1, lastCheck;
        static FieldInfo rotF;

        public static void Patch(Harmony h, List<string> notes)
        {
            rotF = AccessTools.Field(typeof(Thing), "rotationInt");
            MethodInfo set = AccessTools.PropertySetter(typeof(Thing), "Rotation");
            MethodInfo tick = AccessTools.Method(typeof(TickManager), "DoSingleTick");
            if (set != null) h.Patch(set, new HarmonyMethod(typeof(FacingTrace), "Set_Prefix") { priority = Priority.First });
            if (tick != null) h.Patch(tick, null, new HarmonyMethod(typeof(FacingTrace), "Tick_Post"));
            MethodInfo vis = AccessTools.Method(typeof(Pawn), "ProcessPostTickVisuals");
            if (vis != null) h.Patch(vis, new HarmonyMethod(typeof(FacingTrace), "Visuals_Prefix") { priority = Priority.First });
        }

        [DebugAction("Seafaring Fix", "Dev: trace facing (selected, 30 s)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Start()
        {
            traced.Clear(); pawns.Clear();
            foreach (object o in Find.Selector.SelectedObjects)
            {
                Thing t = o as Thing;
                if (t == null || !traced.Add(t.thingIDNumber)) continue;
                Pawn p = t as Pawn;
                if (p != null) pawns.Add(p);
            }
            if (traced.Count == 0) { Messages.Message("Select the pawns or buildings to trace first.", MessageTypeDefOf.RejectInput, false); return; }
            until = Find.TickManager.TicksGame + 1800;
            Log.Message("[Seafaring Fix] facing trace started for " + traced.Count + " thing(s) for 30 s.");
            Messages.Message("Tracing facing of " + traced.Count + " thing(s) for 30 seconds (see the log).", MessageTypeDefOf.NeutralEvent, false);
        }

        // Everything that decides whether a turret can turn and fire, in one log entry.
        [DebugAction("Seafaring Fix", "Dev: explain selected turret", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void ExplainTurret()
        {
            Building_TurretGun gun = Find.Selector.SingleSelectedThing as Building_TurretGun;
            if (gun == null) { Messages.Message("Select one turret first.", MessageTypeDefOf.RejectInput, false); return; }
            Log.Message(Explain(gun));
            Messages.Message("Turret explained in the log.", MessageTypeDefOf.NeutralEvent, false);
        }

        internal static string Explain(Building_TurretGun gun)
        {
            var sb = new StringBuilder("[Seafaring Fix] turret " + gun.LabelShort + " (" + gun.def.defName + ", " + gun.GetType().FullName + ")");
            Map map = gun.Map;
            sb.Append("\n  map ").Append(map == null ? "?" : map.uniqueID + " " + map.Size.x + "x" + map.Size.z).Append(Vmf.IsDeck(map) ? " (a deck)" : "");
            sb.Append(", at ").Append(gun.Position).Append(", facing ").Append(gun.Rotation.ToStringHuman());
            if (Vmf.Ready && Vmf.IsDeck(map)) { try { sb.Append(", sea cell ").Append(Vmf.PosOnBase(gun)); } catch { } }
            try { object top = Traverse.Create(gun).Field("top").GetValue(); sb.Append(", head angle ").Append(top == null ? "?" : Traverse.Create(top).Property("CurRotation").GetValue<float>().ToString("0")); } catch { }
            CompMannable man = gun.TryGetComp<CompMannable>();
            if (man != null)
            {
                sb.Append("\n  mannable: manned now ").Append(man.MannedNow).Append(", last manned by ").Append(Traverse.Create(man).Field("lastManPawn").GetValue<Pawn>() == null ? "nobody" : Traverse.Create(man).Field("lastManPawn").GetValue<Pawn>().LabelShort)
                  .Append(" at tick ").Append(Traverse.Create(man).Field("lastManTick").GetValue<int>()).Append(" (now ").Append(Find.TickManager.TicksGame).Append(")");
                IntVec3 ic = gun.InteractionCell;
                sb.Append("\n  manning spot ").Append(ic).Append(ic.InBounds(map) ? "" : " OUT OF THE MAP");
                if (ic.InBounds(map))
                {
                    sb.Append(", standable ").Append(ic.Standable(map)).Append(", terrain ").Append(ic.GetTerrain(map) == null ? "?" : ic.GetTerrain(map).defName);
                    Building ed = ic.GetEdifice(map);
                    if (ed != null) sb.Append(", blocked by ").Append(ed.LabelShort);
                }
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Position.DistanceTo(gun.Position) > 12f) continue;
                    sb.Append("\n  ").Append(p.LabelShort).Append(" at ").Append(p.Position).Append(": job ").Append(p.CurJob == null ? "none" : p.CurJob.def.defName)
                      .Append(", can reach the spot ").Append(ic.InBounds(map) && p.CanReach(ic, Verse.AI.PathEndMode.OnCell, Danger.Deadly))
                      .Append(p.WorkTagIsDisabled(WorkTags.Violent) ? ", INCAPABLE OF VIOLENCE" : "").Append(p.Drafted ? ", drafted" : "");
                }
            }
            CompRefuelable fuel = gun.TryGetComp<CompRefuelable>();
            if (fuel != null) sb.Append("\n  ammo: ").Append(fuel.Fuel.ToString("0.#")).Append(fuel.HasFuel ? "" : " - EMPTY, cannot shoot");
            Verb v = gun.AttackVerb;
            sb.Append("\n  hold fire ").Append(Traverse.Create(gun).Field("holdFire").GetValue<bool>()).Append(", attack available ").Append(v != null && v.Available())
              .Append(", can set forced target ").Append(Traverse.Create(gun).Property("CanSetForcedTarget").GetValue<bool>())
              .Append(", forced target ").Append(Traverse.Create(gun).Field("forcedTarget").GetValue<LocalTargetInfo>()).Append(", current target ").Append(gun.CurrentTarget);
            if (v != null) sb.Append(", range ").Append(v.verbProps.EffectiveMinRange(false).ToString("0.#")).Append("-").Append(v.EffectiveRange.ToString("0.#"))
              .Append(v.verbProps.requireLineOfSight ? ", needs line of sight" : "");
            // Mortars and other overhead guns: a shell must be loaded, and the gun must not stand under a roof.
            CompChangeableProjectile shell = gun.gun == null ? null : gun.gun.TryGetComp<CompChangeableProjectile>();
            if (shell != null) sb.Append("\n  shell loaded ").Append(shell.Loaded).Append(shell.Loaded ? " (" + (shell.LoadedShell == null ? "?" : shell.LoadedShell.label) + ")" : " - NONE, cannot shoot");
            if (v != null && v.ProjectileFliesOverhead())
                sb.Append("\n  fires overhead; roof over the gun: ").Append(map.roofGrid.Roofed(gun.Position) ? "YES - an overhead gun cannot fire from under a roof" : "no");
            return sb.ToString();
        }

        // How often the game's visual update (where facing is turned) reached each traced pawn, and whether its tile
        // was inside the view rectangle it was given.
        static readonly Dictionary<int, int> visRan = new Dictionary<int, int>(), visInView = new Dictionary<int, int>();
        static readonly Dictionary<int, string> visRect = new Dictionary<int, string>();

        static void Visuals_Prefix(Pawn __instance, CellRect viewRect)
        {
            if (until < 0 || __instance == null || !traced.Contains(__instance.thingIDNumber)) return;
            int id = __instance.thingIDNumber, c;
            visRan.TryGetValue(id, out c); visRan[id] = c + 1;
            if (viewRect.Contains(__instance.Position)) { visInView.TryGetValue(id, out c); visInView[id] = c + 1; }
            visRect[id] = viewRect.ToString();
        }

        static bool Active { get { return until >= 0 && Find.TickManager != null && Find.TickManager.TicksGame <= until; } }

        static void Set_Prefix(Thing __instance, Rot4 value)
        {
            if (until < 0 || traced.Count == 0 || __instance == null || !traced.Contains(__instance.thingIDNumber) || !Active) return;
            try
            {
                Rot4 now = rotF != null ? (Rot4)rotF.GetValue(__instance) : __instance.Rotation;
                if (now == value) return;
                Pawn p = __instance as Pawn;
                Log.Message("[Seafaring Fix] facing: " + __instance.LabelShort + " " + now.ToStringHuman() + " -> " + value.ToStringHuman()
                    + Moving(p) + "\n  by: " + Callers());
            }
            catch { }
        }

        static void Tick_Post()
        {
            if (until < 0) return;
            if (!Active) { if (until >= 0) { Log.Message("[Seafaring Fix] facing trace ended."); until = -1; traced.Clear(); pawns.Clear(); } return; }
            int now = Find.TickManager.TicksGame;
            if (now - lastCheck < 60) return;
            lastCheck = now;
            foreach (Pawn p in pawns)
            {
                if (p == null || !p.Spawned) continue;
                int ran, inView; string rect;
                visRan.TryGetValue(p.thingIDNumber, out ran); visInView.TryGetValue(p.thingIDNumber, out inView); visRect.TryGetValue(p.thingIDNumber, out rect);
                visRan[p.thingIDNumber] = 0; visInView[p.thingIDNumber] = 0;
                Log.Message("[Seafaring Fix] facing: " + p.LabelShort + " at " + p.Position + " on map " + p.Map.uniqueID + ": visual update ran " + ran + " time(s) in the last second, " + inView + " with the pawn inside the view rectangle" + (rect == null ? "" : " (last rectangle " + rect + ")"));
                if (p.pather == null || !p.pather.Moving) continue;
                IntVec3 d = p.pather.nextCell - p.Position;
                if (d == IntVec3.Zero) continue;
                Rot4 want = d.x > 0 ? Rot4.East : d.x < 0 ? Rot4.West : d.z > 0 ? Rot4.North : Rot4.South;
                if (p.Rotation == want) continue;
                bool handling = p.jobs != null && p.jobs.HandlingFacing;
                bool stunned = p.stances != null && p.stances.stunner != null && p.stances.stunner.Stunned;
                Log.Message("[Seafaring Fix] facing held: " + p.LabelShort + " faces " + p.Rotation.ToStringHuman() + " while stepping " + want.ToStringHuman()
                    + "; job " + (p.CurJob == null ? "none" : p.CurJob.def.defName) + " (" + (p.jobs != null && p.jobs.curDriver != null ? p.jobs.curDriver.GetType().FullName : "-") + ")"
                    + (handling ? ", job handles facing" : "") + (stunned ? ", stunned" : "") + ", stance " + (p.stances != null && p.stances.curStance != null ? p.stances.curStance.GetType().Name : "-")
                    + ", terrain " + (p.Position.GetTerrain(p.Map) == null ? "?" : p.Position.GetTerrain(p.Map).defName));
            }
        }

        static string Moving(Pawn p)
        {
            if (p == null || p.pather == null) return "";
            if (!p.pather.Moving) return " (not moving)";
            IntVec3 d = p.pather.nextCell - p.Position;
            return " (moving; next step " + d + ")";
        }

        // The callers, skipping this file and the property setter itself.
        static string Callers()
        {
            var st = new StackTrace(2, false);
            var sb = new StringBuilder();
            int shown = 0;
            for (int i = 0; i < st.FrameCount && shown < 7; i++)
            {
                MethodBase m = st.GetFrame(i).GetMethod();
                if (m == null) continue;
                string t = m.DeclaringType == null ? "?" : m.DeclaringType.FullName;
                if (t.StartsWith("System.") || t.StartsWith("HarmonyLib")) continue;
                if (shown > 0) sb.Append(" <- ");
                sb.Append(t).Append('.').Append(m.Name);
                shown++;
            }
            return sb.ToString();
        }
    }
}
