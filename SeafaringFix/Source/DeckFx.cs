// Seafaring Fix - effects and sounds made on a ship's deck are seen and heard.
// A deck is its own small map, drawn by Vehicle Map Framework over the sea; the sea is the map being viewed. The game
// draws a map's flecks (most spell, impact and ability effects: glows, circles, bursts, sparks) only while that map is
// the current one, and plays a positional sound only when its map is the current one - so every effect and sound
// made on a deck was invisible and silent (the damage still happened). While the deck itself is not the map being
// viewed, a fleck created on it is created on the sea under it instead, at the same spot, and a sound made on it is
// made at that spot of the sea.
// C# 5; built into SeafaringFix.DeckWeapons.dll (see build.sh).
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace SeafaringFix.DeckWeapons
{
    public static class DeckFx
    {
        static MethodInfo toBaseV;
        static FieldInfo makerF, parentF;

        public static void Patch(Harmony h, List<string> notes)
        {
            if (!Vmf.Ready) { notes.Add("deck effects: off"); return; }
            Type util = AccessTools.TypeByName("VehicleMapFramework.VehicleMapUtility");
            toBaseV = util == null ? null : AccessTools.Method(util, "ToBaseMapCoord", new[] { typeof(Vector3), Vmf.VehicleType });
            parentF = AccessTools.Field(typeof(FleckManager), "parent");
            makerF = AccessTools.Field(typeof(SoundInfo), "<Maker>k__BackingField");
            int n = 0;
            MethodInfo fleck = AccessTools.Method(typeof(FleckManager), "CreateFleck", new[] { typeof(FleckCreationData) });
            if (fleck != null && toBaseV != null && parentF != null) { h.Patch(fleck, new HarmonyMethod(typeof(DeckFx), "Fleck_Prefix") { priority = Priority.First }); n++; }
            MethodInfo one = AccessTools.Method(typeof(SoundStarter), "PlayOneShot", new[] { typeof(SoundDef), typeof(SoundInfo) });
            MethodInfo sus = AccessTools.Method(typeof(SoundStarter), "TrySpawnSustainer", new[] { typeof(SoundDef), typeof(SoundInfo) });
            MethodInfo cam = AccessTools.Method(typeof(SoundStarter), "PlayOneShotOnCamera", new[] { typeof(SoundDef), typeof(Map) });
            if (makerF != null)
            {
                if (one != null) { h.Patch(one, new HarmonyMethod(typeof(DeckFx), "Sound_Prefix") { priority = Priority.First }); n++; }
                if (sus != null) { h.Patch(sus, new HarmonyMethod(typeof(DeckFx), "Sound_Prefix") { priority = Priority.First }); n++; }
            }
            if (cam != null) { h.Patch(cam, new HarmonyMethod(typeof(DeckFx), "Camera_Prefix") { priority = Priority.First }); n++; }
            MethodInfo spawn = AccessTools.Method(typeof(GenSpawn), "Spawn", new[] { typeof(Thing), typeof(IntVec3), typeof(Map), typeof(Rot4), typeof(WipeMode), typeof(bool), typeof(bool) });
            if (spawn != null && toBaseV != null) { h.Patch(spawn, new HarmonyMethod(typeof(DeckFx), "Spawn_Prefix") { priority = Priority.First }); n++; }
            notes.Add("deck effects and sounds shown on the sea (" + n + " hooks)");
        }

        // The map really being viewed (Vehicle Map Framework can make Find.CurrentMap report a deck).
        static Map Viewed()
        {
            try
            {
                int i = Vmf.MapIndex;
                return i >= 0 && i < Find.Maps.Count ? Find.Maps[i] : Find.CurrentMap;
            }
            catch { return Find.CurrentMap; }
        }

        // The deck's ship, if this is a deck that is not itself being viewed.
        internal static Pawn HiddenDeckShip(Map m)
        {
            if (m == null || !Vmf.IsDeck(m) || m == Viewed()) return null;
            Pawn ship = Vmf.VehicleOf(m);
            return ship != null && ship.Spawned && ship.Map != null ? ship : null;
        }

        // A position given on the deck, on the sea. One already on the sea (Vehicle Map Framework reports a deck
        // pawn's DrawPos there, and effects often start from it) is left as it is: deck positions lie inside the
        // deck's own small grid, sea positions do not.
        internal static Vector3 ToSea(Vector3 v, Pawn ship)
        {
            Map deck = Vmf.DeckOf(ship);
            if (deck != null && !v.ToIntVec3().InBounds(deck)) return v;
            Vector3 b = (Vector3)toBaseV.Invoke(null, new object[] { v, ship });
            return new Vector3(b.x, v.y, b.z);
        }

        static bool busy;

        static bool Fleck_Prefix(FleckManager __instance, FleckCreationData fleckData)
        {
            if (busy) return true;
            try
            {
                Map m = parentF.GetValue(__instance) as Map;
                Pawn ship = HiddenDeckShip(m);
                if (ship == null) return true;
                fleckData.spawnPosition = ToSea(fleckData.spawnPosition, ship);
                busy = true;
                try { ship.Map.flecks.CreateFleck(fleckData); }
                finally { busy = false; }
                return false;
            }
            catch { busy = false; return true; }
        }

        static void Sound_Prefix(ref SoundInfo info)
        {
            try
            {
                if (info.IsOnCamera) return;
                TargetInfo maker = info.Maker;
                Map m = maker.Map;
                Pawn ship = HiddenDeckShip(m);
                if (ship == null) return;
                IntVec3 c = maker.HasThing && maker.Thing.Spawned ? maker.Thing.Position : maker.Cell;
                IntVec3 sea = ToSea(c.ToVector3Shifted(), ship).ToIntVec3();
                if (!sea.InBounds(ship.Map)) return;
                object boxed = info;
                makerF.SetValue(boxed, new TargetInfo(sea, ship.Map));
                info = (SoundInfo)boxed;
            }
            catch { }
        }

        // Motes (sprite effects that are things on the map: rune circles, glows, thrown sparks) placed on a deck go
        // onto the sea under it at the same spot; one attached to something on the deck keeps following it.
        static void Spawn_Prefix(Thing newThing, ref IntVec3 loc, ref Map map)
        {
            try
            {
                Mote mote = newThing as Mote;
                if (mote == null) return;
                Pawn ship = HiddenDeckShip(map);
                if (ship == null) return;
                Vector3 at = mote.exactPosition;
                if (at == Vector3.zero) at = loc.ToVector3Shifted();
                Vector3 sea = ToSea(at, ship);
                IntVec3 c = sea.ToIntVec3();
                if (!c.InBounds(ship.Map)) return;
                mote.exactPosition = sea;
                loc = c;
                map = ship.Map;
            }
            catch { }
        }

        static void Camera_Prefix(ref Map onlyThisMap)
        {
            try
            {
                Pawn ship = HiddenDeckShip(onlyThisMap);
                if (ship != null) onlyThisMap = ship.Map;
            }
            catch { }
        }
    }
}
