// THE HALL OF FAME (OS_FameScroll). A long paper scroll on a stand, on which the names of the dishes the colony's
// bars have served are written as they are served (BarWorld.famed: the last thirty, newest last). It is read on its
// inspect pane (the latest few) and from its Read button (all of them). Every name on it is worth one point of
// beauty to the scroll, up to thirty (StatPart_FameScroll, added to the beauty stat at startup by Dishes.Init), so
// a famous dish leaves something behind after it has been eaten. The game keeps beauty in a grid of its own, so a
// new name may only show in a room's beauty after the scroll is moved or the map is loaded again.
//
// WHO ATE IT. Beside each name the scroll keeps who cooked the dish, who ate it, where, and the stars they gave
// (BarWorld.famedNote, written by the bar when the name is first served), and the Read button shows it. A scroll
// with ten names or more, within six cells of a bar, starts every diner there half a star up (BarProgress.ScrollNear).
//
// RIVALS ON THE SCROLL (BarWorld.beatenRivals, written by Rival when a feud is won). Every rival bar seen off is
// written at the foot of the scroll with the score and the bar that did it. Each is worth three points of
// beauty to the scroll, on top of the names. The Read button lists them and the inspect pane counts them.
// Rivals seen off before this was kept are not on it.
//
// THE DINER SIGNS TOO (BarWorld.FameSigned, SignedMark; written by the bar in Finished). When the first plate of
// a named dish is eaten by the critic or a magnate and they give it five stars, they sign the scroll beside
// the name: the note ends "signed by X". A signed name is worth two points of beauty, not one. The inspect
// pane counts the signatures, and a message says when one is made.
//
// SIGNED IN GOLD (CriticSigned; sealName, BarWorld; Seal, Print, Reseal; ScrollSeal.png). In the Read window a name
// the critic signed is written in gold (a magnate's signature stays in ink). The first signature ever made on the
// scroll, by the critic or a magnate, earns it a seal: a red wax seal with a gold rim pressed on its paper, drawn on
// the scroll itself, and named at the head of the reading ("sealed beside ..."). The seal is kept even after that
// name has scrolled off the last thirty. Saved (BarWorld.sealName).
//
// LOST DISHES. Under the names served, the Read button lists in grey the named dishes that were never served: left
// to rot, or eaten at home (BarWorld.lost, the last twelve). The inspect pane counts them.
// C# 5.
using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Building_FameScroll : Building
    {
        static Texture2D readIcon;

        public static List<string> Names()
        {
            BarWorld w = BarWorld.Get;
            return w == null || w.famed == null ? new List<string>() : w.famed;
        }

        // SIGNED IN GOLD: the critic's own signature in a note.
        public static bool CriticSigned(string note)
        {
            if (note.NullOrEmpty()) return false;
            int at = note.IndexOf(BarWorld.SignedMark);
            return at >= 0 && note.IndexOf(", the critic", at) > 0;
        }

        // SIGNED IN GOLD: the name the scroll's seal is pressed beside, or null (older saves: the first signed note).
        public static string Seal()
        {
            BarWorld w = BarWorld.Get;
            if (w == null) return null;
            if (w.sealName.NullOrEmpty() && w.famed != null)
                for (int i = 0; i < w.famed.Count; i++)
                {
                    string n = w.NoteOf(i);
                    if (n != null && n.Contains(BarWorld.SignedMark)) { w.sealName = w.famed[i]; break; }
                }
            return w.sealName.NullOrEmpty() ? null : w.sealName;
        }

        // SIGNED IN GOLD: a signature has been made; the first one presses the seal.
        public static void Signed(string name)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || !w.sealName.NullOrEmpty() || name.NullOrEmpty()) return;
            w.sealName = name;
            List<Map> maps = Find.Maps;
            Thing shown = null;
            for (int m = 0; m < maps.Count; m++)
                foreach (Building_FameScroll s in maps[m].listerBuildings.AllBuildingsColonistOfClass<Building_FameScroll>())
                {
                    s.Reseal();
                    if (shown == null) shown = s;
                }
            Messages.Message("The first signature on the scroll of names, beside \"" + name + "\", has earned it a seal: red wax with a gold rim, pressed on its paper.", shown != null ? new LookTargets(shown) : LookTargets.Invalid, MessageTypeDefOf.PositiveEvent, false);
        }

        public void Reseal() { if (Spawned) Map.mapDrawer.MapMeshDirty(Position, (ulong)MapMeshFlagDefOf.Things); }

        static Material sealMat;
        public override void Print(SectionLayer layer)
        {
            base.Print(layer);
            try
            {
                if (Seal() == null) return;
                if (sealMat == null) sealMat = MaterialPool.MatFrom("OpenSeas/Cooking/ScrollSeal", ShaderDatabase.Cutout);
                Vector3 c = this.TrueCenter();
                c.y += 0.005f; c.x += 0.22f; c.z -= 0.22f;
                Printer_Plane.PrintPlane(layer, c, new Vector2(0.34f, 0.34f), sealMat, 0f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the scroll's seal: " + e, 81223923); }
        }

        public override string GetInspectString()
        {
            var sb = new StringBuilder();
            string b = base.GetInspectString();
            if (!b.NullOrEmpty()) sb.AppendLine(b);
            try
            {
                List<string> names = Names();
                if (names.Count == 0) sb.AppendLine("Nothing is written on it yet. A dish fine enough to have a name, served at a bar, will be the first.");
                else
                {
                    BarWorld sw = BarWorld.Get;
                    int signed = sw == null ? 0 : sw.FameSigned();
                    sb.AppendLine("Names written: " + names.Count + (signed > 0 ? ", " + signed + " signed by the critic or a magnate" : "") + " (beauty +" + (Mathf.Min(30, names.Count) + signed) + ")");
                    var last = new StringBuilder();
                    for (int i = names.Count - 1; i >= 0 && i >= names.Count - 3; i--)
                    {
                        if (last.Length > 0) last.Append(", ");
                        last.Append("\"" + names[i] + "\"");
                    }
                    sb.AppendLine("Latest: " + last);
                    if (names.Count >= BarProgress.ScrollNames) sb.AppendLine("Diners at a bar within " + BarProgress.DecorRadius.ToString("0") + " cells start half a star up.");
                    else sb.AppendLine("At " + BarProgress.ScrollNames + " names, diners at a bar within " + BarProgress.DecorRadius.ToString("0") + " cells start half a star up.");
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reading the scroll of names: " + e, 81223409); }
            BarWorld lw = BarWorld.Get;
            if (lw != null && lw.lostCount > 0) sb.AppendLine("Named dishes never served: " + lw.lostCount);
            if (lw != null && lw.festivalYears != null && lw.festivalYears.Count > 0) sb.AppendLine("Festival years, fireworks at all four: " + lw.festivalYears.Count + " (beauty +" + BarWorld.FestivalYearBeauty * lw.festivalYears.Count + ")");      // THE FESTIVAL YEAR
            if (lw != null && lw.allFirsts != null && lw.allFirsts.Count > 0) sb.AppendLine("Seasons with every first served: " + lw.allFirsts.Count + " (beauty +" + BarWorld.AllFirstsBeauty * lw.allFirsts.Count + ")");      // ALL THE FIRSTS
            if (lw != null && lw.beatenRivals != null && lw.beatenRivals.Count > 0) sb.AppendLine("Rivals seen off, written at the foot: " + lw.beatenRivals.Count + " (beauty +" + (3 * lw.beatenRivals.Count + 3 * lw.rivalsPraised) + (lw.rivalsPraised > 0 ? ", " + lw.rivalsPraised + " with five stars from the owner" : "") + ")");
            return sb.ToString().TrimEndNewlines();
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (Faction != Faction.OfPlayer) yield break;
            if (readIcon == null) readIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/CatchBoardRead", false) ?? BaseContent.BadTex;
            yield return new Command_Action
            {
                defaultLabel = "Read",
                defaultDesc = "Every named dish the colony's bars have served, newest first.",
                icon = readIcon,
                action = delegate
                {
                    List<string> names = Names();
                    var text = new StringBuilder();
                    text.AppendLine("Dishes that have been served at the colony's bars and are still spoken of:");
                    string seal = Seal();       // SIGNED IN GOLD
                    if (seal != null) text.AppendLine("<color=#d8b04a>The scroll bears a seal, pressed beside \"" + seal + "\", the first name ever signed on it.</color>");
                    text.AppendLine();
                    if (names.Count == 0) text.AppendLine("None yet.");
                    BarWorld w = BarWorld.Get;
                    for (int i = names.Count - 1; i >= 0; i--)
                    {
                        string note = w == null ? null : w.NoteOf(i);
                        string line = (names.Count - i) + ".  \"" + names[i] + "\"" + (note == null ? "" : "  -  " + note);
                        text.AppendLine(CriticSigned(note) || (note != null && note.Contains(BarWorld.GoldMark)) ? "<color=#d8b04a>" + line + "</color>" : line);      // SIGNED IN GOLD
                    }
                    if (w != null && w.lost != null && w.lost.Count > 0)
                    {
                        text.AppendLine();
                        text.AppendLine("<color=#8a8a8a>Never served (" + w.lostCount + " in all; every third costs the bars standing):</color>");
                        for (int i = w.lost.Count - 1; i >= 0; i--)
                            text.AppendLine("<color=#8a8a8a>\"" + w.lost[i] + "\"" + (w.lostNote != null && i < w.lostNote.Count && !w.lostNote[i].NullOrEmpty() ? "  -  " + w.lostNote[i] : "") + "</color>");
                    }
                    if (w != null && w.threeHouses != null && w.threeHouses.Count > 0)
                    {
                        // FAMILY TREE (SushiBar.cs)
                        text.AppendLine();
                        text.AppendLine("The houses of three generations:");
                        for (int i = 0; i < w.threeHouses.Count; i++) text.AppendLine("- " + w.threeHouses[i] + ".");
                    }
                    if (w != null && w.namedSets != null && w.namedSets.Count > 0)
                    {
                        // QUALITY ON THE TEA SET (SushiBar.cs)
                        text.AppendLine();
                        text.AppendLine("The tea sets with a name:");
                        for (int i = 0; i < w.namedSets.Count; i++) text.AppendLine("- " + w.namedSets[i] + ".");
                    }
                    if (w != null && w.festivalYears != null && w.festivalYears.Count > 0)
                    {
                        // THE FESTIVAL YEAR (BarProgress.cs)
                        text.AppendLine();
                        text.AppendLine("Festival years:");
                        for (int i = 0; i < w.festivalYears.Count; i++) text.AppendLine("- " + w.festivalYears[i] + ".");
                    }
                    if (w != null && w.allFirsts != null && w.allFirsts.Count > 0)
                    {
                        // ALL THE FIRSTS (BarProgress.cs)
                        text.AppendLine();
                        text.AppendLine("Seasons with every first served:");
                        for (int i = 0; i < w.allFirsts.Count; i++) text.AppendLine("- " + w.allFirsts[i] + ".");
                    }
                    if (w != null && w.beatenRivals != null && w.beatenRivals.Count > 0)
                    {
                        text.AppendLine();
                        text.AppendLine("At the foot, the rivals seen off:");
                        for (int i = 0; i < w.beatenRivals.Count; i++) text.AppendLine("- " + w.beatenRivals[i] + ".");
                    }
                    Find.WindowStack.Add(new Dialog_MessageBox(text.ToString().TrimEndNewlines()));
                }
            };
        }
    }

    // A point of beauty for every name on the scroll.
    public class StatPart_FameScroll : StatPart
    {
        static float Bonus(StatRequest req)
        {
            if (req.HasThing && req.Thing is Building_GuestBook) return GuestBook.Beauty();
            if (req.HasThing && req.Thing is Building_BottleShelf) return 2f * Building_BottleShelf.Shown();
            if (req.HasThing && req.Thing is Building_BarCertificate) return Building_BarCertificate.Shining(req.Thing) ? 6f : 0f;
            if (req.HasThing && req.Thing is Building_BarLantern) return ((Building_BarLantern)req.Thing).FestiveLit ? Building_BarLantern.FestiveBeauty : 0f;   // LIGHTS ON THE LANTERNS
            if (req.HasThing && req.Thing is Building_SushiBar) return 5f * ((Building_SushiBar)req.Thing).milestoneTold       // TEN THOUSAND PLATES
                + PitBar.PostcardsBeauty((Building_SushiBar)req.Thing);                                                         // POSTCARDS FROM BELOW (PitBar.cs)
            if (!req.HasThing || !(req.Thing is Building_FameScroll)) return 0f;
            BarWorld sw = BarWorld.Get;
            return Mathf.Min(30, Building_FameScroll.Names().Count) + (sw == null ? 0 : sw.FameSigned())       // THE DINER SIGNS TOO
                + (sw == null || sw.beatenRivals == null ? 0 : 3 * sw.beatenRivals.Count)                        // RIVALS ON THE SCROLL
                + (sw == null ? 0 : 3 * sw.rivalsPraised)                                                         // A RIVAL COMES TO EAT
                + (sw == null || sw.allFirsts == null ? 0 : BarWorld.AllFirstsBeauty * sw.allFirsts.Count)           // ALL THE FIRSTS
                + (sw == null || sw.festivalYears == null ? 0 : BarWorld.FestivalYearBeauty * sw.festivalYears.Count);   // THE FESTIVAL YEAR
        }

        public override void TransformValue(StatRequest req, ref float val) { val += Bonus(req); }

        public override string ExplanationPart(StatRequest req)
        {
            float b = Bonus(req);
            if (b == 0f) return null;
            return (req.Thing is Building_GuestBook ? "Pages written in: +" : req.Thing is Building_BottleShelf ? "Bottles kept: +" : req.Thing is Building_BarCertificate ? "The seal shines: +" : req.Thing is Building_SushiBar ? (PitBar.PostcardsBeauty((Building_SushiBar)req.Thing) > 0f ? "Plates served and postcards from below: +" : "Plates served: +") : req.Thing is Building_BarLantern ? "Lit for the festival: +" : "Names on the scroll: +") + b.ToString("0");
        }

        public static void Add()
        {
            StatDef stat = StatDefOf.Beauty;
            if (stat == null) return;
            if (stat.parts == null) stat.parts = new List<StatPart>();
            for (int i = 0; i < stat.parts.Count; i++) if (stat.parts[i] is StatPart_FameScroll) return;
            var p = new StatPart_FameScroll();
            p.parentStat = stat;
            stat.parts.Add(p);
        }
    }
}
