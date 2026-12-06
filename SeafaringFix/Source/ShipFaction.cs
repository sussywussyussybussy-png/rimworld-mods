// Seafaring Fix - a ship's deck belongs to whoever owns the ship. When a ship with a deck (Vehicle Map Framework)
// changes hands - "Turn pirate", a ship claimed or captured back, anything that calls SetFaction on it - every
// building on its deck that belonged to the old owner (turrets, mortars, doors, walls, the hull itself, benches,
// frames) goes to the new owner. So pirate turrets shoot at the player, not at their own crew, and pirates no longer
// smash a ship full of "enemy" buildings that is really their own; the same in reverse when the player takes it back.
// The deck's map (its world object) changes owner too, so the game and VMF see whose deck it is.
// Saves: the owners of buildings are saved by the game itself. Ships whose owner changed without this (older saves,
// or a mod setting the owner directly) are put right on load and then every few seconds: the deck map remembers its
// previous owner, and whatever that owner still holds on the deck goes to the ship's owner.
// Pawns are never touched here (the crew is the job of whatever changed the ship), nor blueprints.
// C# 5; see build.sh.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;
using Verse.AI;

namespace SeafaringFix.DeckWeapons
{
    public static class ShipFaction
    {
        static bool warned;

        public static void Patch(Harmony h, List<string> notes)
        {
            if (!Vmf.Ready) return;
            Type vehicle = AccessTools.TypeByName("Vehicles.VehiclePawn");
            MethodInfo set = null;
            for (Type t = Vmf.VehicleType; t != null && set == null && t != typeof(Thing); t = t.BaseType)
                set = AccessTools.DeclaredMethod(t, "SetFaction", new[] { typeof(Faction), typeof(Pawn) });
            if (set == null && vehicle != null) set = AccessTools.Method(vehicle, "SetFaction", new[] { typeof(Faction), typeof(Pawn) });
            if (set == null) { notes.Add("ship faction: vehicle mod changed; not added"); return; }
            h.Patch(set, new HarmonyMethod(typeof(ShipFaction), "SetFaction_Prefix"), new HarmonyMethod(typeof(ShipFaction), "SetFaction_Postfix"));
            MethodInfo tick = AccessTools.Method(typeof(Map), "MapPostTick");
            if (tick != null) h.Patch(tick, null, new HarmonyMethod(typeof(ShipFaction), "Tick_Post"));
            MethodInfo init = AccessTools.Method(typeof(Map), "FinalizeInit");
            if (init != null) h.Patch(init, null, new HarmonyMethod(typeof(ShipFaction), "Init_Post"));
            notes.Add("ship faction: deck follows the ship (" + set.DeclaringType.Name + ".SetFaction)");
        }

        static void SetFaction_Prefix(Pawn __instance, out Faction __state)
        {
            __state = __instance == null ? null : __instance.Faction;
        }

        static void SetFaction_Postfix(Pawn __instance, Faction __state)
        {
            try
            {
                if (__instance == null || !Vmf.VehicleType.IsInstanceOfType(__instance)) return;
                Faction now = __instance.Faction;
                if (now == __state) return;
                Map deck = Vmf.DeckOf(__instance);
                if (deck == null) return;
                Sync(__instance, deck, __state, now);
                Reconcile(deck);
            }
            catch (Exception e) { Warn(e); }
        }

        static void Tick_Post(Map __instance)
        {
            if (__instance == null || Find.TickManager == null) return;
            if ((Find.TickManager.TicksGame + __instance.uniqueID * 37) % 250 != 0) return;
            try { if (Vmf.IsDeck(__instance)) { Reconcile(__instance); ManGuns(__instance); } }
            catch (Exception e) { Warn(e); }
        }

        // Non-player crews man their own deck's mortars and manned guns (the raft mod's assault AI never does).
        // Every 250 ticks: each unmanned gun of a hostile faction gets the nearest free crewman of that faction who
        // is not already manning, in melee, downed or busy with an ordered job.
        static readonly Dictionary<int, Pawn> gunner = new Dictionary<int, Pawn>();   // gun -> who manned it last

        static void ManGuns(Map map)
        {
            List<Building> guns = new List<Building>();
            foreach (Building b in map.listerBuildings.allBuildingsNonColonist)
            {
                CompMannable m = b.TryGetComp<CompMannable>();
                if (m == null || m.MannedNow || b.Faction == null || b.Faction == Faction.OfPlayer) continue;
                guns.Add(b);
            }
            if (guns.Count == 0) return;
            var assigned = new HashSet<Pawn>();
            foreach (Building gun in guns)
            {
                Pawn best = null; float bd = float.MaxValue;
                Pawn last;
                if (gunner.TryGetValue(gun.thingIDNumber, out last) && last != null && last.Spawned && last.Map == map && !last.Dead && !last.Downed
                    && last.Faction == gun.Faction && (last.CurJob == null || (last.CurJob.def != JobDefOf.ManTurret && last.CurJob.def != JobDefOf.AttackMelee))
                    && last.CanReserveAndReach(gun, PathEndMode.InteractionCell, Danger.Deadly)) best = last;   // the same gunner goes back to the same gun
                if (best == null)
                foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
                {
                    if (assigned.Contains(p)) continue;
                    if (p.Faction != gun.Faction || p.Dead || p.Downed || p.Drafted || p.InMentalState || !p.RaceProps.Humanlike) continue;
                    if (p.CurJob != null && (p.CurJob.def == JobDefOf.ManTurret || p.CurJob.def == JobDefOf.AttackMelee || p.CurJob.playerForced)) continue;
                    if (!p.CanReserveAndReach(gun, Verse.AI.PathEndMode.InteractionCell, Danger.Deadly)) continue;
                    float d = (p.Position - gun.Position).LengthHorizontalSquared;
                    if (d < bd) { bd = d; best = p; }
                }
                if (best == null) continue;
                assigned.Add(best);
                gunner[gun.thingIDNumber] = best;
                Verse.AI.Job j = JobMaker.MakeJob(JobDefOf.ManTurret, gun);
                j.expiryInterval = 6000;
                j.checkOverrideOnExpire = true;
                best.jobs.StartJob(j, Verse.AI.JobCondition.InterruptForced, null, false, true);
            }
        }

        static void Init_Post(Map __instance)
        {
            Map map = __instance;
            LongEventHandler.ExecuteWhenFinished(delegate
            {
                try { if (map != null && Vmf.IsDeck(map)) Reconcile(map); }
                catch (Exception e) { Warn(e); }
            });
        }

        // The deck's world object still names an earlier owner: hand that owner's things to the ship's owner.
        public static void Reconcile(Map deck)
        {
            Pawn ship = Vmf.VehicleOf(deck);
            if (ship == null || ship.Destroyed) return;
            MapParent parent = deck.Parent;
            Faction to = ship.Faction;
            if (parent == null || to == null) return;
            Faction from = parent.Faction;
            if (from == to) return;
            Sync(ship, deck, from, to);
        }

        public static void Sync(Pawn ship, Map deck, Faction from, Faction to)
        {
            if (deck == null || to == null || from == to) return;
            int moved = 0;
            if (from != null)
                foreach (Thing t in new List<Thing>(deck.listerThings.AllThings))
                {
                    if (t == null || t.Destroyed || !t.Spawned || t is Pawn || t is Blueprint) continue;
                    if (t.def == null || !t.def.CanHaveFaction || t.Faction != from) continue;
                    try { t.SetFaction(to, null); moved++; }
                    catch (Exception e) { Warn(e); }
                }
            MapParent parent = deck.Parent;
            if (parent != null && parent.Faction != to)
            {
                try { parent.SetFaction(to); }
                catch (Exception e) { Warn(e); }
            }
            if (moved > 0)
                Log.Message("[Seafaring Fix] " + ship.LabelShort + ": " + moved + " things on its deck now belong to " + to.Name
                    + (from != null ? " (were " + from.Name + ")" : "") + ".");
        }

        static void Warn(Exception e)
        {
            if (warned) return;
            warned = true;
            Log.Warning("[Seafaring Fix] ship faction: " + e);
        }
    }
}
