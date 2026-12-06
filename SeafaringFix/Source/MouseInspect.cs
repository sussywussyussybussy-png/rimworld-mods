// Seafaring Fix - "Dev: inspect everything under the mouse (all maps)". Writes to the log every map in the game and
// every pawn, on any map, that is drawn within two tiles of the mouse: the map it is really on (a ship's deck, the
// sea, another map), its true tile and where it is drawn, its level on a stacked map, the ground under it, whether it
// counts as swimming, its job, its movement and its facing. For pawns that are drawn somewhere other than where
// they are.
// C# 5; built into SeafaringFix.DeckWeapons.dll (see build.sh).
using System;
using System.Reflection;
using System.Text;
using HarmonyLib;
using LudeonTK;
using RimWorld;
using UnityEngine;
using Verse;

namespace SeafaringFix.DeckWeapons
{
    public static class MouseInspect
    {
        [DebugAction("Seafaring Fix", "Dev: inspect everything under the mouse (all maps)", false, false, false, false, false, 0, false, actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Inspect()
        {
            Vector3 mouse = UI.UIToMapPosition(UI.MousePositionOnUI);
            var sb = new StringBuilder("[Seafaring Fix] under the mouse: world " + mouse.ToString("F1") + ", viewing map " + (Find.CurrentMap == null ? "none" : Find.CurrentMap.uniqueID.ToString()));
            Type bands = AccessTools.TypeByName("AsAboveSoBelow.ABBands");
            MethodInfo bandOf = bands == null ? null : AccessTools.Method(bands, "BandOf", new[] { typeof(Map), typeof(IntVec3) });
            MethodInfo banded = bands == null ? null : AccessTools.Method(bands, "IsBanded", new[] { typeof(Map) });
            sb.Append("\n  maps:");
            foreach (Map m in Find.Maps)
            {
                sb.Append("\n    ").Append(m.uniqueID).Append(": ").Append(m.Size.x).Append("x").Append(m.Size.z)
                  .Append(", ").Append(m.Parent == null ? "no parent" : m.Parent.GetType().Name + " '" + m.Parent.LabelCap + "'");
                if (Vmf.IsDeck(m)) { Pawn ship = Vmf.VehicleOf(m); sb.Append(", the deck of ").Append(ship == null ? "?" : ship.LabelShort + " (on map " + (ship.Map == null ? "?" : ship.Map.uniqueID.ToString()) + " at " + ship.Position + ")"); }
                try { if (banded != null && (bool)banded.Invoke(null, new object[] { m })) sb.Append(", stacked in levels"); } catch { }
                sb.Append(" (").Append(DeckBands.BandState(m)).Append(")");
                if (m == Find.CurrentMap) sb.Append(" [viewed]");
            }
            int found = 0;
            foreach (Map m in Find.Maps)
                foreach (Pawn p in m.mapPawns.AllPawnsSpawned)
                {
                    Vector3 dp;
                    try { dp = p.DrawPos; } catch { continue; }
                    Vector3 seaPos = dp;
                    if (Vmf.IsDeck(m)) { try { seaPos = Vmf.PosOnBase(p).ToVector3Shifted(); } catch { } }
                    bool nearDrawn = new Vector2(dp.x - mouse.x, dp.z - mouse.z).magnitude <= 2f;
                    bool nearTrue = new Vector2(seaPos.x - mouse.x, seaPos.z - mouse.z).magnitude <= 2f;
                    if (!nearDrawn && !nearTrue) continue;
                    found++;
                    TerrainDef ter = p.Position.GetTerrain(m);
                    sb.Append("\n  ").Append(p.LabelShort).Append(" (").Append(p.def.defName).Append(", ").Append(p.GetType().Name).Append(")")
                      .Append("\n    on map ").Append(m.uniqueID).Append(Vmf.IsDeck(m) ? " (a deck)" : "").Append(", tile ").Append(p.Position)
                      .Append(Vmf.IsDeck(m) ? ", that is sea tile " + seaPos.ToIntVec3() : "")
                      .Append(", drawn at ").Append(dp.ToString("F1")).Append(nearDrawn ? " (under the mouse)" : "").Append(nearTrue ? "" : " - NOT where it stands");
                    try { if (bandOf != null && banded != null && (bool)banded.Invoke(null, new object[] { m })) sb.Append(", level ").Append(bandOf.Invoke(null, new object[] { m, p.Position })); } catch { }
                    sb.Append("\n    ground ").Append(ter == null ? "?" : ter.defName).Append(ter != null && ter.IsWater ? " (water)" : "")
                      .Append(", swimming ").Append(Prop(p, "Swimming")).Append(", posture ").Append(p.GetPosture())
                      .Append(", facing ").Append(p.Rotation.ToStringHuman());
                    if (p.pather != null) sb.Append(", ").Append(p.pather.Moving ? "moving, next step " + (p.pather.nextCell - p.Position) + ", destination " + p.pather.Destination : "not moving");
                    sb.Append("\n    job ").Append(p.CurJob == null ? "none" : p.CurJob.def.defName).Append(p.jobs != null && p.jobs.curDriver != null ? " (" + p.jobs.curDriver.GetType().FullName + ")" : "")
                      .Append(", faction ").Append(p.Faction == null ? "none" : p.Faction.Name);
                }
            if (found == 0) sb.Append("\n  no pawn is drawn or stands within two tiles of the mouse");
            Log.Message(sb.ToString());
            Messages.Message("Written to the log (" + found + " pawn(s) near the mouse).", MessageTypeDefOf.NeutralEvent, false);
        }

        static string Prop(object o, string name)
        {
            try { PropertyInfo pi = AccessTools.Property(o.GetType(), name); return pi == null ? "?" : Convert.ToString(pi.GetValue(o, null)); } catch { return "?"; }
        }
    }
}
