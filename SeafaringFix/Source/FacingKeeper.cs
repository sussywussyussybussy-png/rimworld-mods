// Seafaring Fix - walking pawns always face the way they walk. No exceptions for "something else turned it".
// Traces showed walkers facing one way for seconds while stepping another (Thornock: facing West while stepping East
// and South, on sand and in deep water), with nothing in the game turning them back: the map's per-frame visual
// update (where the game turns walkers) never ran for pawns on the sea map. Asking the game to update rotation from
// the tick was not enough either. So, for a pawn that is walking under its own power:
//  1. any write to its facing is replaced with the direction of its next step (whoever writes it);
//  2. every tick, and every frame before the maps are drawn, its facing is set to the direction of its next step.
// Left alone: pawns aiming or firing (they face their target), stunned, downed or dead pawns, jobs that face for
// themselves, vehicles, and Perspective Shift's player-steered avatar.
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
    public static class FacingKeeper
    {
        static MethodInfo isAvatar;

        public static void Patch(Harmony h, List<string> notes)
        {
            Type st = AccessTools.TypeByName("PerspectiveShift.State");
            isAvatar = st == null ? null : AccessTools.Method(st, "IsAvatar", new[] { typeof(Pawn) });
            var done = new List<string>();
            MethodInfo set = AccessTools.PropertySetter(typeof(Thing), "Rotation");
            if (set != null) { h.Patch(set, new HarmonyMethod(typeof(FacingKeeper), "Set_Prefix") { priority = Priority.Last }); done.Add("every turn"); }
            MethodInfo tick = AccessTools.Method(typeof(TickManager), "DoSingleTick");
            if (tick != null) { h.Patch(tick, null, new HarmonyMethod(typeof(FacingKeeper), "TickAll")); done.Add("every tick (aiming and jobs too)"); }
            MethodInfo frame = AccessTools.Method(typeof(Game), "UpdatePlay");
            if (frame != null) { h.Patch(frame, new HarmonyMethod(typeof(FacingKeeper), "Enforce")); done.Add("every frame"); }
            MethodInfo mapUpd = AccessTools.Method(typeof(Map), "MapUpdate");
            if (mapUpd != null) { h.Patch(mapUpd, new HarmonyMethod(typeof(FacingKeeper), "EnforceMap")); done.Add("before drawing"); }
            // The drawing itself: the renderer draws the facing it is given (an override from an animation or
            // control mod) over the pawn's own. A walking pawn is drawn facing its step, whatever it was given.
            pawnF = AccessTools.Field(typeof(PawnRenderer), "pawn");
            MethodInfo pre = AccessTools.Method(typeof(PawnRenderer), "ParallelGetPreRenderResults");
            if (pre != null && pawnF != null && pre.GetParameters().Length >= 2 && pre.GetParameters()[1].ParameterType == typeof(Rot4?))
            {
                h.Patch(pre, new HarmonyMethod(typeof(FacingKeeper), "Render_Prefix") { priority = Priority.Last });
                done.Add("when drawn");
            }
            Type avatar = AccessTools.TypeByName("PerspectiveShift.Avatar");
            MethodInfo toMouse = avatar == null ? null : AccessTools.Method(avatar, "RotateTowardsMouse");
            avatarPawnF = avatar == null ? null : AccessTools.Field(avatar, "pawn");
            aimAngleF = avatar == null ? null : AccessTools.Field(avatar, "aimAngle");
            if (toMouse != null && avatarPawnF != null && aimAngleF != null)
            {
                h.Patch(toMouse, null, new HarmonyMethod(typeof(FacingKeeper), "AimToSea"));
                done.Add("Perspective Shift's aim on decks");
            }
            notes.Add("walking pawns face the way they walk (" + string.Join(", ", done.ToArray()) + ")");
        }

        static FieldInfo pawnF, avatarPawnF, aimAngleF;
        static readonly Dictionary<int, int> overrideLogged = new Dictionary<int, int>();

        // Perspective Shift draws the avatar's weapon at the angle it worked out toward the mouse - in the deck's grid.
        // On a turned deck, turned to the sea's.
        static void AimToSea(object __instance)
        {
            try
            {
                Pawn p = avatarPawnF.GetValue(__instance) as Pawn;
                int q = Quarters(p);
                if (q == 0) return;
                float a = (float)aimAngleF.GetValue(__instance);
                if (a < 0f) return;
                a = (a + 90f * q) % 360f;
                aimAngleF.SetValue(__instance, a);
            }
            catch { }
        }

        static void Render_Prefix(PawnRenderer __instance, ref Rot4? __1)
        {
            try
            {
                Pawn p = pawnF.GetValue(__instance) as Pawn;
                if (p == null) return;
                Rot4 want;
                if (!Want(p, out want)) { ToScreen(p, ref __1); return; }
                if (__1.HasValue && __1.Value == want) { ToScreen(p, ref __1); return; }
                if (Exempt(p)) { ToScreen(p, ref __1); return; }
                if (__1.HasValue)
                {
                    bool log = false;
                    lock (overrideLogged)
                    {
                        int now = Environment.TickCount, last;
                        if (!overrideLogged.TryGetValue(p.thingIDNumber, out last) || now - last > 60000) { overrideLogged[p.thingIDNumber] = now; log = true; }
                    }
                    if (log) Log.Message("[Seafaring Fix] facing: " + p.LabelShort + " was being drawn facing " + __1.Value.ToStringHuman() + " while walking " + want.ToStringHuman() + " - drawn facing its step. Given by:\n" + new System.Diagnostics.StackTrace(1, false));
                }
                __1 = want;
                ToScreen(p, ref __1);
            }
            catch { }
        }

        // A pawn on a deck faces (and steps) in the deck's own grid, but the deck is drawn turned with its ship, and the
        // renderer drew that deck facing as if it were the sea's: a trace (Jerrel on a ship turned a quarter) showed him
        // stepping (0,-1) on the deck - screen right - drawn facing South. So the facing drawn for a pawn on a deck is
        // turned by its ship's quarter turns (worked out each frame on the main thread, below). Its own facing is not
        // touched: only what is drawn. Not for vehicles. Perspective Shift's avatar too: it faces the mouse in the
        // deck's grid (the framework hands it the mouse on the deck), so on a ship turned half round it was drawn
        // looking up when the mouse was below it, and left when it was right. Its weapon's aim is turned the same way
        // (AimToSea, below).
        static readonly Dictionary<int, int> deckQuarters = new Dictionary<int, int>();
        static int Quarters(Pawn p)
        {
            Map m = p == null ? null : p.MapHeld;
            if (m == null) return 0;
            int q;
            lock (deckQuarters) { if (!deckQuarters.TryGetValue(m.uniqueID, out q)) return 0; }
            return q;
        }

        static void ToScreen(Pawn p, ref Rot4? rot)
        {
            int q = Quarters(p);
            if (q == 0 || p.GetType().Name.Contains("Vehicle")) return;
            Rot4 r = rot.HasValue ? rot.Value : p.Rotation;
            if (!r.IsValid) return;
            rot = new Rot4((r.AsInt + q) % 4);
        }

        // For each deck: where its north points on the sea (from the framework's own deck-to-sea cell conversion),
        // in quarter turns clockwise.
        static void UpdateQuarters()
        {
            List<Map> maps = Find.Maps;
            if (maps == null) return;
            var fresh = new Dictionary<int, int>();
            for (int m = 0; m < maps.Count; m++)
            {
                Map map = maps[m];
                try
                {
                    if (map == null || !Vmf.IsDeck(map)) continue;
                    Pawn ship = Vmf.VehicleOf(map);
                    if (ship == null || !ship.Spawned) continue;
                    IntVec3 a = Vmf.ToBase(IntVec3.Zero, ship), b = Vmf.ToBase(new IntVec3(0, 0, 8), ship);
                    int dx = b.x - a.x, dz = b.z - a.z;
                    if (dx == 0 && dz == 0) continue;
                    float ang = (float)(Math.Atan2(dx, dz) * 180.0 / Math.PI);
                    int q = ((int)Math.Round(ang / 90f) % 4 + 4) % 4;
                    fresh[map.uniqueID] = q;
                }
                catch { }
            }
            lock (deckQuarters)
            {
                deckQuarters.Clear();
                foreach (KeyValuePair<int, int> kv in fresh) deckQuarters[kv.Key] = kv.Value;
            }
        }

        // The way this pawn must face, if it is walking under its own power and nothing else owns its facing.
        internal static bool Want(Pawn p, out Rot4 want)
        {
            want = Rot4.Invalid;
            if (p == null || !p.Spawned || p.Dead || p.Downed) return false;
            Pawn_PathFollower pather = p.pather;
            if (pather == null || !pather.Moving) return false;
            IntVec3 next = pather.nextCell;
            if (!next.IsValid) return false;
            IntVec3 d = next - p.Position;
            if (d.x == 0 && d.z == 0) return false;
            if (Math.Abs(d.x) > 1 || Math.Abs(d.z) > 1) return false;
            Pawn_StanceTracker st = p.stances;
            if (st != null && (st.curStance is Stance_Busy || (st.stunner != null && st.stunner.Stunned))) return false;
            // (a job that "handles facing itself" no longer keeps a walker facing elsewhere: swimming and other
            // modded jobs claimed it and then faced nowhere in particular)
            want = d.x > 0 ? Rot4.East : d.x < 0 ? Rot4.West : d.z > 0 ? Rot4.North : Rot4.South;
            return true;
        }

        static bool Exempt(Pawn p)
        {
            if (p.GetType().Name.Contains("Vehicle")) return true;
            if (isAvatar != null) { try { if ((bool)isAvatar.Invoke(null, new object[] { p })) return true; } catch { } }
            return false;
        }

        static void Set_Prefix(Thing __instance, ref Rot4 value)
        {
            Pawn p = __instance as Pawn;
            if (p == null) return;
            try
            {
                Rot4 want;
                if (!Want(p, out want) || value == want) return;
                if (Exempt(p)) return;
                value = want;
            }
            catch { }
        }

        static void Fix(Pawn p)
        {
            Rot4 want;
            if (!Want(p, out want) || p.Rotation == want) return;
            if (Exempt(p)) return;
            p.Rotation = want;
        }

        // The game turns pawns (toward what they aim at, what their job faces, where they step) only in the map's
        // per-frame visual pass, and only for pawns whose tile is inside the camera's view - which a pawn on a deck
        // (its tile is on the deck's own small grid) never is, so it never turned to aim. That same update is run here,
        // from the tick, for every pawn on a deck every tick and for others every third tick; the walking rule after it.
        static void TickAll()
        {
            List<Map> maps = Find.Maps;
            if (maps == null) return;
            int now = Find.TickManager.TicksGame;
            for (int m = 0; m < maps.Count; m++)
            {
                Map map = maps[m];
                if (map == null || map.mapPawns == null) continue;
                bool deck = false;
                try { deck = Vmf.IsDeck(map); } catch { }
                try
                {
                    IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
                    for (int i = 0; i < pawns.Count; i++)
                    {
                        Pawn p = pawns[i];
                        if (p == null) continue;
                        try
                        {
                            if ((deck || (p.thingIDNumber + now) % 3 == 0) && !p.Dead && p.rotationTracker != null && !Exempt(p))
                                p.rotationTracker.UpdateRotation();
                            Fix(p);
                        }
                        catch { }
                    }
                }
                catch { }
            }
        }

        static void Enforce()
        {
            List<Map> maps = Find.Maps;
            if (maps == null) return;
            try { UpdateQuarters(); } catch { }
            for (int m = 0; m < maps.Count; m++) EnforceMap(maps[m]);
        }

        static void EnforceMap(Map __instance)
        {
            Map map = __instance;
            if (map == null || map.mapPawns == null) return;
            try
            {
                IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < pawns.Count; i++)
                {
                    try { Fix(pawns[i]); } catch { }
                }
            }
            catch { }
        }
    }
}
