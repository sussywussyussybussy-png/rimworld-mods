// A ship's seated crew have their looks made before they are drawn (the user, 12 Dec: a ghost ship "makes everything
// invisible"). Vehicle Framework draws whoever sits in a ship's seats (helm, oars, guns) itself, on the game's drawing
// workers. A pawn put straight into a seat - a ghost ship's ghosts, a crew we seat (ShipFleet.Seat) - was never on the
// map, so its looks were never made; the game refuses to draw it ("Node is null - you must call
// EnsureGraphicsInitialized()") and the whole map's drawing fails with it, every frame: nothing is drawn. On the main
// thread, before each frame is drawn, every seated pawn of every ship on the map shown has its looks made. C# 5.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Verse;

namespace OpenSeas
{
    public static class CrewGraphics
    {
        static bool resolved;
        static PropertyInfo aboardP;
        static MethodInfo ensureM;
        static readonly HashSet<int> made = new HashSet<int>();
        static int lastCheck;

        static void Resolve()
        {
            if (resolved) return;
            resolved = true;
            Type veh = AccessTools.TypeByName("Vehicles.VehiclePawn");
            if (veh != null) aboardP = AccessTools.Property(veh, "AllPawnsAboard");
            ensureM = AccessTools.Method(typeof(PawnRenderer), "EnsureGraphicsInitialized");
        }

        public static void Frame(Map map)
        {
            if (map == null) return;
            Resolve();
            if (aboardP == null || ensureM == null) return;
            int f = UnityEngine.Time.frameCount;
            if (f - lastCheck < 10 && f >= lastCheck) return;
            lastCheck = f;
            try
            {
                foreach (Map m in Decks.MapsOver(map))
                    foreach (Pawn v in m.mapPawns.AllPawnsSpawned)
                    {
                        if (!Mover.IsVehicle(v)) continue;
                        IList aboard = aboardP.GetValue(v, null) as IList;
                        if (aboard == null) continue;
                        for (int i = 0; i < aboard.Count; i++)
                        {
                            Pawn p = aboard[i] as Pawn;
                            if (p == null || p.Destroyed || made.Contains(p.thingIDNumber) || p.Drawer == null || p.Drawer.renderer == null) continue;
                            try { ensureM.Invoke(p.Drawer.renderer, null); made.Add(p.thingIDNumber); }
                            catch (Exception e) { Log.ErrorOnce("[Open Seas] making the looks of " + p.LabelShort + " in a ship's seat: " + e.Message, 0x0C3E06F); }
                        }
                    }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] ships' seated crews' looks: " + e.Message, 0x0C3E070); }
        }
    }
}
