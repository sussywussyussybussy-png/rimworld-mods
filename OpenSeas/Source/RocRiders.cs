// Riding the storm gull: the buttons she is flown by, and what her height does for the people on her back.
//
// The buttons are added to the vehicle's own (RocRiders.Gizmos_Post), by where she is:
//   on the ground   Soar (someone must be on her back).
//   soaring         Soar higher, Land, Hover, Circle there, Grab (three cells by three), Drop (when she is holding something).
//   high            Come lower, Hover, Circle there, Dive, Drop, Take off (leave the map and cross the world).
//   hovering        Stop hovering (she stops by herself after twenty seconds, and then must rest).
// A plain right-click while she is in the air sends her to circle over that spot (the frameworks' own move order is
// caught in StartPath_Pre and turned into that).
//
// Her riders, by her height (Gull.alt):
//   soaring   a shot or a blast from off her back misses them more than half the time.
//   high      nothing from off her back can touch them, nothing can target them, and they are not drawn.
// Nobody gets on or off while she is in the air (KeepAboard). A gull in the air cannot be struck by hand.
//
// She needs no helm: the frameworks' "can this vehicle move" is answered yes for her.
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
    public static class RocRiders
    {
        static FieldInfo rendererPawnF;
        static readonly Dictionary<string, Texture2D> icons = new Dictionary<string, Texture2D>();

        // ------------------------------------------------------------------ patches
        public static void Patch(Harmony h, List<string> notes)
        {
            Type veh = AccessTools.TypeByName("Vehicles.VehiclePawn");
            if (veh == null) { notes.Add("storm gull: no Vehicle Framework, so a grown gull stays a pet"); return; }
            int n = 0;
            MethodInfo giz = AccessTools.Method(veh, "GetGizmos");
            if (giz != null) { h.Patch(giz, null, new HarmonyMethod(typeof(RocRiders), "Gizmos_Post")); n++; }

            string[] can = { "CanMoveFinal", "CanMove", "HasEnoughOperators" };
            for (int i = 0; i < can.Length; i++)
            {
                try
                {
                    MethodInfo m = AccessTools.PropertyGetter(veh, can[i]);
                    if (m == null || m.ReturnType != typeof(bool)) continue;
                    HarmonyMethod post = new HarmonyMethod(typeof(RocRiders), "CanMove_Post");
                    post.priority = Priority.Last;
                    h.Patch(m, null, post);
                    n++;
                }
                catch (Exception e) { Log.Warning("[Open Seas] storm gull, " + can[i] + ": " + e.Message); }
            }

            try
            {
                Type pather = AccessTools.TypeByName("Vehicles.VehiclePathFollower");
                MethodInfo start = pather == null ? null : AccessTools.Method(pather, "StartPath", new[] { typeof(LocalTargetInfo), typeof(PathEndMode), typeof(bool) });
                if (start != null) { h.Patch(start, new HarmonyMethod(typeof(RocRiders), "StartPath_Pre")); n++; }
            }
            catch (Exception e) { Log.Warning("[Open Seas] storm gull, move orders in the air: " + e.Message); }

            // each on its own: one that will not take must not cost the others
            rendererPawnF = AccessTools.Field(typeof(PawnRenderer), "pawn");
            n += Hook(h, "riders cannot be targeted", AccessTools.Method(typeof(Pawn), "ThreatDisabled"), null, "Threat_Post");
            n += Hook(h, "riders cannot be hit", AccessTools.Method(typeof(Thing), "TakeDamage"), "TakeDamage_Pre", null);
            n += Hook(h, "a map she is over stays", AccessTools.PropertyGetter(typeof(MapPawns), "AnyPawnBlockingMapRemoval"), null, "Blocking_Post");
            if (rendererPawnF != null) n += Hook(h, "riders are hidden", AccessTools.Method(typeof(PawnRenderer), "DynamicDrawPhaseAt"), "DrawPhase_Pre", null);
            n += Hook(h, "riders' names are hidden", AccessTools.Method(typeof(PawnUIOverlay), "DrawPawnGUIOverlay"), "Label_Pre", null);
            n += Hook(h, "shots from her back are seen", AccessTools.PropertyGetter(typeof(Projectile), "DrawPos"), null, "Shot_Post");
            try
            {
                Type tracker = GullVeh.TrackerType;
                if (Hook(h, "her drawn place", tracker == null ? null : AccessTools.PropertyGetter(tracker, "DrawPos"), null, "DrawPos_Post") == 1) { GullVeh.drawHooked = true; n++; }
                Type order = AccessTools.TypeByName("Vehicles.FloatMenuOptionProvider_OrderVehicle");
                n += Hook(h, "right-click in the air", order == null ? null : AccessTools.Method(order, "GetSingleOption"), "Order_Pre", null);
                Type pf = AccessTools.TypeByName("Vehicles.VehiclePathFollower");
                MethodInfo orderMove = pf == null ? null : AccessTools.Method(pf, "TryOrderMoveTo");
                if (orderMove != null) n += Hook(h, "no ground path in the air", orderMove, "OrderMove_Pre", null);
            }
            catch (Exception e) { Log.Warning("[Open Seas] storm gull, flying hooks: " + e.Message); }
            try
            {
                // Vehicle Map Framework's own lock on a deck that is off the ground: nobody may plan a way on or off it.
                Type withMap = AccessTools.TypeByName("VehicleMapFramework.VehiclePawnWithMap");
                if (withMap != null)
                {
                    n += Hook(h, "her deck is closed in the air", AccessTools.PropertyGetter(withMap, "IsAirborne"), null, "Airborne_Post");
                    n += Hook(h, "nobody plans a way off her", AccessTools.Method(withMap, "AllowExitFor", new[] { typeof(Pawn) }), null, "Allow_Post");
                    n += Hook(h, "nobody plans a way onto her", AccessTools.Method(withMap, "AllowEnterFor", new[] { typeof(Pawn) }), null, "Allow_Post");
                }
            }
            catch (Exception e) { Log.Warning("[Open Seas] storm gull, closing her deck in the air: " + e.Message); }
            notes.Add("storm gull: " + n + " hooks");
        }

        static int Hook(Harmony h, string what, MethodInfo target, string prefix, string postfix)
        {
            try
            {
                if (target == null) { Log.Warning("[Open Seas] storm gull, " + what + ": nothing to hook."); return 0; }
                h.Patch(target, prefix == null ? null : new HarmonyMethod(typeof(RocRiders), prefix), postfix == null ? null : new HarmonyMethod(typeof(RocRiders), postfix));
                return 1;
            }
            catch (Exception e) { Log.Warning("[Open Seas] storm gull, " + what + ": " + e.Message); return 0; }
        }

        static void CanMove_Post(object __instance, ref bool __result)
        {
            if (!__result && GullVeh.IsGull(__instance as Thing)) __result = true;
        }

        // A move order while she is flying is an order to go and circle there.
        static bool StartPath_Pre(object __instance, LocalTargetInfo __0)
        {
            if (RocWorld.airborne == 0) return true;
            try
            {
                RocWorld w = RocWorld.Get;
                if (w == null) return true;
                for (int i = 0; i < w.gulls.Count; i++)
                {
                    Gull g = w.gulls[i];
                    if (g.ship == null || !g.Airborne || !g.ship.Spawned || GullVeh.Pather(g.ship) != __instance) continue;
                    if (g.mode == Gull.Air && __0.IsValid) g.orbit = RocFlight.Mid(__0.Cell);
                    return false;
                }
            }
            catch { }
            return true;
        }

        // ------------------------------------------------------------------ where the frameworks draw her in the air
        // Vehicle Framework eases a vehicle's drawn place toward each new cell, and adds its drawn offset twice. A gull
        // in the air crosses a cell every few ticks, so her deck and everyone on it swam about under her. Here the
        // place itself is given (Gull.deckAt, set each tick in RocFlight.Sync): exactly where she is.
        static void DrawPos_Post(Pawn ___vehicle, ref Vector3 __result)
        {
            if (RocWorld.airborne == 0) return;
            Gull g = RocWorld.Of(___vehicle);
            if (g == null) return;
            if (g.deckSet && g.Airborne)
            {
                __result.x = g.deckAt.x;
                __result.z = g.deckAt.y;
            }
            // Soaring, the vehicle is drawn over her (the framework draws all that is on the deck just above the
            // vehicle): floors, furniture and riders lie over her wings. High, it is left far below her and hidden.
            if (g.DeckLifted) __result.y = RocDrawer.YBody + DeckOver;
        }

        const float DeckOver = 0.03f;         // the lifted vehicle, over the topmost piece of her
        const float ShotOver = 0.33f;         // and what is fired from her back, over the riders that fire it

        // What is fired from her back - a mortar shell, a bullet - is a thing on the map below, and was drawn under her:
        // from a soaring gull a shell seemed never to leave the tube, hidden by thirty cells of wing. Drawn over her.
        static void Shot_Post(Projectile __instance, ref Vector3 __result)
        {
            if (RocWorld.airborne == 0) return;
            Thing by = __instance.Launcher;
            if (by == null) return;
            Gull g = RocWorld.OfDeck(by.MapHeld);
            if (g == null || !g.Airborne) return;
            float y = RocDrawer.YBody + ShotOver;
            if (__result.y < y) __result.y = y;
        }

        // ------------------------------------------------------------------ right-click while she flies
        // The frameworks' own "go here" asks whether she could walk there, which over water or rock she could not.
        // In the air the ground does not matter: any cell of the map is somewhere to go and circle.
        static bool Order_Pre(FloatMenuContext __0, ref FloatMenuOption __result)
        {
            if (RocWorld.airborne == 0 || __0 == null) return true;
            try
            {
                var fly = new List<Gull>();
                if (__0.IsMultiselect)
                {
                    foreach (Pawn p in __0.ValidSelectedPawns)
                    {
                        Gull g = RocWorld.Of(p);
                        if (g == null || !g.Airborne) return true;          // something else is selected too: theirs to answer
                        fly.Add(g);
                    }
                }
                else
                {
                    Gull g = RocWorld.Of(__0.FirstSelectedPawn);
                    if (g == null || !g.Airborne) return true;
                    fly.Add(g);
                }
                if (fly.Count == 0) return true;
                __result = null;
                IntVec3 cell = __0.ClickedCell;
                Map map = fly[0].ship.Map;
                if (map == null || !cell.InBounds(map)) return false;
                bool any = false;
                for (int i = 0; i < fly.Count; i++) if (Steered(fly[i])) any = true;
                if (!any) return false;
                FloatMenuOption o = new FloatMenuOption("Circle here", delegate
                {
                    for (int i = 0; i < fly.Count; i++)
                    {
                        Gull g = fly[i];
                        if (g.ship == null || g.ship.Map != map || !Steered(g)) continue;
                        g.orbit = RocFlight.Mid(cell);
                    }
                    try { FleckMaker.Static(cell, map, FleckDefOf.FeedbackGoto, 1f); } catch { }
                });
                o.isGoto = true;
                o.autoTakeable = true;
                o.autoTakeablePriority = 10f;
                __result = o;
                return false;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a move order to a flying storm gull: " + e, 81223313); return true; }
        }

        // Whether she is hers to send just now: circling, or about something that ends in circling again.
        static bool Steered(Gull g)
        {
            return g.mode == Gull.Air || g.mode == Gull.Swoop || g.mode == Gull.Recover;
        }

        // The frameworks' newer pathfinder is ordered about without StartPath: no ground path for a gull in the air.
        static bool OrderMove_Pre(Pawn ___vehicle, ref bool __result)
        {
            if (RocWorld.airborne == 0) return true;
            Gull g = RocWorld.Of(___vehicle);
            if (g == null || !g.Airborne) return true;
            __result = false;
            return false;
        }

        // ------------------------------------------------------------------ her deck is closed while she flies
        // Colonists going about their day look for work, food and beds across both maps, and the framework lets them
        // walk off a deck as if it stood on the ground. It has its own answer for a deck in the air ("airborne": no way
        // on, no way off, for anyone); a flying gull is that. KeepAboard below stays as the net under it.
        static void Airborne_Post(Pawn __instance, ref bool __result)
        {
            if (__result || RocWorld.airborne == 0) return;
            Gull g = RocWorld.Of(__instance);
            if (g != null && g.Airborne) __result = true;
        }

        static void Allow_Post(Pawn __instance, ref bool __result)
        {
            if (!__result || RocWorld.airborne == 0) return;
            Gull g = RocWorld.Of(__instance);
            if (g != null && g.Airborne) __result = false;
        }

        // High up, her riders' names are not drawn either.
        static bool Label_Pre(Pawn ___pawn)
        {
            if (RocWorld.airborne == 0) return true;
            return RocWorld.HeightOf(___pawn) <= 1.5f;
        }

        static void Threat_Post(Pawn __instance, ref bool __result)
        {
            if (__result || RocWorld.airborne == 0) return;
            if (RocWorld.HeightOf(__instance) > 1.5f) __result = true;
        }

        static bool TakeDamage_Pre(Thing __instance, ref DamageInfo dinfo, ref DamageWorker.DamageResult __result)
        {
            if (RocWorld.airborne == 0 || RocStrike.own) return true;
            try
            {
                if (dinfo.Def == null) return true;
                Thing by = dinfo.Instigator;
                if (GullVeh.IsGull(__instance))
                {
                    Gull g = RocWorld.Of(__instance);
                    if (g != null && g.Airborne && g.alt > 0.6f && by != null && !dinfo.Def.isRanged && !dinfo.Def.isExplosive)
                    {
                        __result = new DamageWorker.DamageResult();
                        return false;
                    }
                    return true;
                }
                float height = RocWorld.HeightOf(__instance);
                if (height <= 0.5f) return true;
                if (by == null || by.MapHeld == __instance.MapHeld) return true;        // from her own back
                if (height > 1.5f || Rand.Chance(0.55f))
                {
                    __result = new DamageWorker.DamageResult();
                    return false;
                }
            }
            catch { }
            return true;
        }

        // A map with a storm gull over it is not empty, whatever the count of people on the ground says.
        static void Blocking_Post(MapPawns __instance, ref bool __result)
        {
            if (__result) return;
            try
            {
                RocWorld w = RocWorld.Get;
                if (w == null || w.gulls.Count == 0) return;
                IReadOnlyList<Pawn> pawns = __instance.AllPawnsSpawned;
                for (int i = 0; i < w.gulls.Count; i++)
                {
                    Pawn s = w.gulls[i].ship;
                    if (s == null || !s.Spawned || s.Faction != Faction.OfPlayer || s.Map == null || s.Map.mapPawns != __instance) continue;
                    if (GullVeh.Riders(s).Count > 0) { __result = true; return; }
                }
            }
            catch { }
        }

        static bool DrawPhase_Pre(PawnRenderer __instance)
        {
            if (RocWorld.airborne == 0) return true;
            try
            {
                Pawn p = rendererPawnF.GetValue(__instance) as Pawn;
                if (p != null && RocWorld.HeightOf(p) > 1.5f) return false;
            }
            catch { }
            return true;
        }

        // ------------------------------------------------------------------ nobody on or off in the air
        public static void KeepAboard(Gull g, List<Pawn> crew)
        {
            Pawn ship = g.ship;
            Map root = ship.Map, deck = Decks.DeckOf(ship);
            if (root == null || deck == null) return;
            if (g.aboard == null)
            {
                g.aboard = new List<Pawn>();
                for (int i = 0; i < crew.Count; i++) if (crew[i] != null && crew[i].Spawned && crew[i].Map == deck) g.aboard.Add(crew[i]);
                return;
            }
            // stepped off into the air: back on
            for (int i = g.aboard.Count - 1; i >= 0; i--)
            {
                Pawn p = g.aboard[i];
                if (p == null || p.Destroyed || p.Dead) { g.aboard.RemoveAt(i); continue; }
                if (!p.Spawned || p.Map == deck) continue;
                if (p.Map != root) { g.aboard.RemoveAt(i); continue; }
                try
                {
                    IntVec3 c;
                    CellRect area = Decks.Area(deck);
                    if (!CellFinder.TryFindRandomCellNear(area.CenterCell, deck, 4, x => area.Contains(x) && x.Standable(deck), out c)) c = area.CenterCell;
                    Decks.StepOnto(p, deck, c);
                }
                catch { g.aboard.RemoveAt(i); }
            }
            for (int i = 0; i < crew.Count; i++)
            {
                Pawn p = crew[i];
                if (p == null || !p.Spawned || p.Map != deck) continue;
                // climbed up from below: back down
                if (!g.aboard.Contains(p))
                {
                    try
                    {
                        IntVec3 c = ship.Position;
                        CellFinder.TryFindRandomCellNear(ship.Position, root, 4, x => x.Walkable(root), out c);
                        RocStrike.PutOff(p, root, c);
                    }
                    catch { g.aboard.Add(p); }
                    continue;
                }
                // setting out for the ground: no
                try
                {
                    Job j = p.CurJob;
                    string n = j == null || j.def == null ? null : j.def.defName;
                    if (n != null && n.StartsWith("VMF_", StringComparison.Ordinal) && (n.IndexOf("Goto", StringComparison.Ordinal) >= 0 || n.IndexOf("Board", StringComparison.Ordinal) >= 0))
                        p.jobs.EndCurrentJob(JobCondition.Incompletable, true);
                }
                catch { }
            }
        }

        // ------------------------------------------------------------------ the buttons
        static Texture2D Icon(string name)
        {
            Texture2D t;
            if (icons.TryGetValue(name, out t) && t != null) return t;
            t = ContentFinder<Texture2D>.Get("OpenSeas/Gull/" + name, false) ?? BaseContent.BadTex;
            icons[name] = t;
            return t;
        }

        static IEnumerable<Gizmo> Gizmos_Post(IEnumerable<Gizmo> __result, Pawn __instance)
        {
            foreach (Gizmo x in __result) yield return x;
            if (!GullVeh.IsGull(__instance) || !__instance.Spawned || __instance.Faction != Faction.OfPlayer) yield break;
            RocWorld w = RocWorld.Get;
            if (w == null) yield break;
            Gull g = RocWorld.Of(__instance) ?? w.Register(__instance);
            foreach (Gizmo x in For(w, g)) yield return x;
        }

        static TargetingParameters Anywhere()
        {
            return new TargetingParameters { canTargetLocations = true, canTargetPawns = true, canTargetBuildings = true, canTargetItems = true };
        }

        static IEnumerable<Gizmo> For(RocWorld w, Gull g)
        {
            Pawn ship = g.ship;
            Map map = ship.Map;

            if (g.mode == Gull.Ground)
            {
                var soar = new Command_Action
                {
                    defaultLabel = "Soar",
                    defaultDesc = "She opens her wings and goes up. Soaring, she is faster than anything on the ground, she never stops moving - she circles until she is sent somewhere - and whoever is on her back is hard to hit.\n\nNobody can get on or off until she lands.",
                    icon = Icon("Soar"),
                    action = delegate
                    {
                        RocFlight.TakeOff(g);
                        g.ordered = true;
                        if (!w.toldRide)
                        {
                            w.toldRide = true;
                            Messages.Message("Right-click to send her to circle somewhere else. She lands only when told to.", new LookTargets(ship), MessageTypeDefOf.NeutralEvent, false);
                        }
                    }
                };
                if (!g.Ridden && !DebugSettings.godMode) soar.Disable("Nobody is on her back. Left to herself, she flies when she chooses.");
                else if (ship.Position.Roofed(map)) soar.Disable("She cannot open her wings under a roof.");
                yield return soar;
                yield break;
            }

            if (g.mode == Gull.Hover)
            {
                int left = Mathf.Max(0, RocFlight.HoverTicks - g.modeTick);
                yield return new Command_Action
                {
                    defaultLabel = "Stop hovering",
                    defaultDesc = "Back to circling, round where she hangs now. She can hover for " + left.ToStringSecondsFromTicks() + " more before she tires.\n\nShe needs twice as long as she hovered to get her breath back.",
                    icon = Icon("FlyTo"),
                    action = delegate { RocFlight.EndHover(g, Find.TickManager.TicksGame); }
                };
                yield break;
            }

            if (g.mode != Gull.Air)
            {
                // a swoop, a dive, a landing: nothing to order until it is done
                yield break;
            }

            if (g.level <= 1)
            {
                yield return new Command_Action
                {
                    defaultLabel = "Soar higher",
                    defaultDesc = "Up into the high air. Up there nobody on her back can be seen or shot at all - only she can - and from there she can dive, or leave the map.",
                    icon = Icon("Higher"),
                    action = delegate { g.level = 2; RocFx.Sound("OS_Gull_Wings", map, ship.Position); }
                };
                yield return new Command_Target
                {
                    defaultLabel = "Land",
                    defaultDesc = "Choose where she comes down. She needs open ground for it.",
                    icon = Icon("Land"),
                    targetingParams = Anywhere(),
                    action = delegate(LocalTargetInfo t)
                    {
                        if (!RocFlight.Land(g, t.Cell)) Messages.Message("There is nowhere near there she can stand.", new LookTargets(t.Cell, map), MessageTypeDefOf.RejectInput, false);
                    }
                };
            }
            else
            {
                yield return new Command_Action
                {
                    defaultLabel = "Come lower",
                    defaultDesc = "Back down to where she can grab, and land.",
                    icon = Icon("Lower"),
                    action = delegate { g.level = 1; }
                };
            }

            int tick = Find.TickManager.TicksGame;
            var hover = new Command_Action
            {
                defaultLabel = "Hover",
                defaultDesc = "She stops circling and hangs where she is, beating her wings down hard. Up to twenty seconds of it, then she is tired and circles again; after that she needs twice as long as she hovered before she can do it again (forty seconds after a full hover).",
                icon = Icon("Hover"),
                action = delegate { RocFlight.StartHover(g, Find.TickManager.TicksGame); }
            };
            if (tick < g.hoverReady) hover.Disable("She is tired from hovering: " + (g.hoverReady - tick).ToStringSecondsFromTicks() + " more.");
            yield return hover;

            yield return new Command_Target
            {
                defaultLabel = "Circle there",
                defaultDesc = "Send her to circle over another spot. A right-click does the same.",
                icon = Icon("FlyTo"),
                targetingParams = Anywhere(),
                action = delegate(LocalTargetInfo t) { g.orbit = RocFlight.Mid(t.Cell); }
            };

            if (g.level <= 1)
            {
                var grab = new Command_Target
                {
                    defaultLabel = "Grab",
                    defaultDesc = "She swoops and takes whatever is loose in three cells by three - things, chunks of rock, creatures no bigger than a horse - and goes back up with it. She will not carry her own people that way.\n\nHolding " + g.held.Count + " of " + RocStrike.MaxHeld + ".",
                    icon = Icon("Grab"),
                    targetingParams = Anywhere(),
                    action = delegate(LocalTargetInfo t) { Swoop(g, Gull.ForGrab, t.Cell); }
                };
                if (g.held.Count >= RocStrike.MaxHeld) grab.Disable("Her feet are full.");
                yield return grab;
            }
            else
            {
                var dive = new Command_Target
                {
                    defaultLabel = "Dive",
                    defaultDesc = "She folds her wings and comes straight down on a spot. Everything under her is crushed. On land a shockwave runs out from the blow; in water she throws up a great splash and a ring of waves.\n\nThe great things of this sea are hurt badly by it, and each has its own answer.",
                    icon = Icon("Dive"),
                    targetingParams = Anywhere(),
                    action = delegate(LocalTargetInfo t)
                    {
                        Vector2 to = RocFlight.Clamp(map, RocFlight.Mid(t.Cell), 3.5f);
                        if ((to - g.pos).magnitude <= 12f) { g.mode = Gull.Dive; g.modeTick = 0; g.to = to; RocFx.Sound("OS_Gull_Cry", map, ship.Position); }
                        else { g.mode = Gull.Swoop; g.modeTick = 0; g.purpose = Gull.ForDive; g.to = to; }
                    }
                };
                if (g.alt < 1.7f) dive.Disable("She is still climbing.");
                yield return dive;
            }

            if (g.held.Count > 0)
            {
                yield return new Command_Target
                {
                    defaultLabel = "Drop",
                    defaultDesc = "She flies over a spot and lets go of everything she holds (" + g.held.Count + "). A chunk of rock lands as a shockwave. Anything explosive goes off. A creature is broken by the fall. From the high air all of it is worse.",
                    icon = Icon("Drop"),
                    targetingParams = Anywhere(),
                    action = delegate(LocalTargetInfo t) { Swoop(g, Gull.ForDrop, t.Cell); }
                };
            }

            if (g.level >= 2)
            {
                var off = new Command_Action
                {
                    defaultLabel = "Take off",
                    defaultDesc = "Leave this map and cross the world. Everyone and everything on her back goes with her.",
                    icon = Icon("TakeOff"),
                    action = delegate { RocTravel.Choose(g); }
                };
                if (g.alt < 1.7f) off.Disable("She is still climbing.");
                yield return off;
            }
        }

        static void Swoop(Gull g, int purpose, IntVec3 cell)
        {
            g.mode = Gull.Swoop; g.modeTick = 0; g.purpose = purpose;
            g.to = RocFlight.Clamp(g.ship.Map, RocFlight.Mid(cell), 2.5f);
        }
    }
}
