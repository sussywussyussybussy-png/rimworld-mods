// Main Bar Merge: moves main buttons into UI Rethemed - Main Bar's existing groups at startup, from MergeDefs.
// UI Rethemed keeps its bar as a tree in its settings (UIRethemedMainBarSettings.layout: ButtonLayout.nodes, each
// ButtonNode with key / kind / children; group names in buttonNames). Buttons it has never seen are added at the top
// level, which is how extra mods push the bar onto a second row. This edits that tree in memory only (the saved
// settings are not written), so disabling the mod restores the old bar. Reflection only: if UI Rethemed changes,
// this logs a warning and does nothing. C# 5 for the .NET Framework compiler (see build.sh).
using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace MainBarMerge
{
    public class MergeDef : Def
    {
        public string group;
        public List<string> groupHint = new List<string>();
        public List<string> buttons = new List<string>();
        public List<string> buttonLabels = new List<string>();
    }

    [StaticConstructorOnStartup]
    public static class Merger
    {
        static FieldInfo keyF, kindF, childrenF;
        static IDictionary names;

        static Merger()
        {
            try { Run(); }
            catch (Exception e) { Log.Warning("[Main Bar Merge] could not merge buttons: " + e); }
        }

        // Some mods add their button only when a game starts (Character Editor), after the merge at startup: the merge
        // runs again then (MergeOnLoad). A button already in its group is left where it is.
        public static void Run()
        {
            Type barT = AccessTools.TypeByName("UIRethemed.MainBar.MainBar");
            Type nodeT = AccessTools.TypeByName("UIRethemed.MainBar.ButtonNode");
            Type layoutT = AccessTools.TypeByName("UIRethemed.MainBar.ButtonLayout");
            Type settingsT = AccessTools.TypeByName("UIRethemed.MainBar.UIRethemedMainBarSettings");
            if (barT == null || nodeT == null || layoutT == null || settingsT == null)
            { Log.Warning("[Main Bar Merge] UI Rethemed - Main Bar not found; nothing merged."); return; }

            object settings = null;
            PropertyInfo sp = AccessTools.Property(barT, "Settings");
            if (sp != null && sp.GetGetMethod(true) != null && sp.GetGetMethod(true).IsStatic) settings = sp.GetValue(null, null);
            if (settings == null) { Log.Warning("[Main Bar Merge] UI Rethemed's settings not found; nothing merged."); return; }

            FieldInfo layoutF = null, namesF = AccessTools.Field(settingsT, "buttonNames");
            foreach (FieldInfo f in settingsT.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
                if (f.FieldType == layoutT) { layoutF = f; break; }
            object layout = layoutF == null ? null : layoutF.GetValue(settings);
            PropertyInfo nodesP = AccessTools.Property(layoutT, "Nodes");
            IList nodes = layout == null || nodesP == null ? null : nodesP.GetValue(layout, null) as IList; // also adds new buttons
            keyF = AccessTools.Field(nodeT, "key");
            kindF = AccessTools.Field(nodeT, "kind");
            childrenF = AccessTools.Field(nodeT, "children");
            names = namesF == null ? null : namesF.GetValue(settings) as IDictionary;
            if (nodes == null || keyF == null || kindF == null || childrenF == null)
            { Log.Warning("[Main Bar Merge] UI Rethemed's layout has an unknown shape; nothing merged."); return; }

            int moved = 0;
            var report = new List<string>();
            foreach (MergeDef rule in DefDatabase<MergeDef>.AllDefs)
            {
                object grp = FindGroup(nodes, rule);
                if (grp == null) { report.Add(rule.group + ": group not found"); continue; }
                IList into = (IList)childrenF.GetValue(grp);

                var keys = new List<string>(rule.buttons);
                var all = new List<MainButtonDef>(DefDatabase<MainButtonDef>.AllDefs);
                FieldInfo inOrder = AccessTools.Field(typeof(MainButtonsRoot), "allButtonsInOrder");
                IEnumerable shown = Current.ProgramState == ProgramState.Playing && Find.MainButtonsRoot != null && inOrder != null ? inOrder.GetValue(Find.MainButtonsRoot) as IEnumerable : null;
                if (shown != null)
                    foreach (object o in shown)
                    {
                        MainButtonDef b = o as MainButtonDef;
                        if (b != null && !all.Contains(b)) all.Add(b);
                    }
                foreach (string label in rule.buttonLabels)
                    foreach (MainButtonDef b in all)
                        if (b.label != null && string.Equals(b.label.Trim(), label.Trim(), StringComparison.OrdinalIgnoreCase) && !keys.Contains(b.defName))
                            keys.Add(b.defName);

                foreach (string key in keys)
                {
                    IList from; object node = FindNode(nodes, key, out from);
                    if (node == null) { if (!rule.buttons.Contains(key) || DefDatabase<MainButtonDef>.GetNamedSilentFail(key) != null) report.Add(key + ": not on the bar"); continue; }
                    if (from == into) continue;
                    from.Remove(node);
                    into.Add(node);
                    moved++;
                    report.Add(key + " -> " + rule.group);
                }
            }
            Log.Message("[Main Bar Merge] " + moved + " button(s) moved" + (report.Count > 0 ? ": " + string.Join(", ", report.ToArray()) : "") + ".");
        }

        static bool IsGroup(object node) { return Convert.ToInt32(kindF.GetValue(node)) == 1; }
        static string Key(object node) { return keyF.GetValue(node) as string; }

        static string NameOf(object node)
        {
            string k = Key(node);
            return names != null && k != null && names.Contains(k) ? names[k] as string : k;
        }

        static object FindGroup(IList list, MergeDef rule)
        {
            object byHint = null;
            foreach (object n in list)
            {
                if (n == null || !IsGroup(n)) continue;
                if (string.Equals(NameOf(n), rule.group, StringComparison.OrdinalIgnoreCase)) return n;
                if (byHint == null)
                    foreach (object c in (IList)childrenF.GetValue(n))
                        if (c != null && rule.groupHint.Contains(Key(c))) { byHint = n; break; }
                object inner = FindGroup((IList)childrenF.GetValue(n), rule);
                if (inner != null) return inner;
            }
            return byHint;
        }

        static object FindNode(IList list, string key, out IList parent)
        {
            foreach (object n in list)
            {
                if (n == null) continue;
                if (!IsGroup(n) && Key(n) == key) { parent = list; return n; }
                if (IsGroup(n))
                {
                    object hit = FindNode((IList)childrenF.GetValue(n), key, out parent);
                    if (hit != null) return hit;
                }
            }
            parent = null;
            return null;
        }
    }

    // Runs the merge again once a game has started, for buttons added then.
    public class MergeOnLoad : GameComponent
    {
        public MergeOnLoad(Game game) { }

        public override void FinalizeInit()
        {
            try { Merger.Run(); }
            catch (Exception e) { Log.Warning("[Main Bar Merge] could not merge buttons: " + e); }
        }
    }
}
