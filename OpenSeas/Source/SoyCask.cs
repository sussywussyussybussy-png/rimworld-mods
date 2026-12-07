// THE SOY CASK (OS_SoyCask, OS_AgedSoy, OS_CondimentSetAged). A cedar cask that is a store for bottled soy sauce and
// nothing else. While there is soy in it, it counts the time (every 250 ticks, the game's rare tick); after a
// season (fifteen days) everything in it has become aged soy, which the cask does not hold, so it is hauled away.
// Taking every bottle out starts the count again; adding bottles part way does not (they are taken to have been
// topped up from the cask). Aged soy is worth three times a bottle, every trader takes it
// (BarProgress.WillTrade_Post), and the sushi counter makes aged condiment sets of it, which go out with raw
// dishes before the plain ones and are worth a whole star instead of half (Building_SushiBar.Side, Finished).
//
// VINTAGE (OS_VintageSoy, "two-year soy"; aged2, TurnVintage). The cask can also be told to take aged soy (its
// storage settings allow it, but it is off to begin with, so freshly aged soy is still hauled away). Aged soy
// lying in the cask is counted on its own clock, and after a second season it has become two-year soy: worth
// nine times a bottle of the plain kind, taken by every trader. Kept in reach of a sushi bar, a bottle is opened
// for the critic or a magnate (one each), who writes of nothing else: a star and a half (SushiBar.cs, Finished).
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Building_SoyCask : Building_Storage
    {
        public const int AgeTicks = 900000;         // fifteen days
        public const string SoyName = "OS_SoySauce", AgedName = "OS_AgedSoy", AgedSetName = "OS_CondimentSetAged", VintageName = "OS_VintageSoy";

        int aged2;                                  // VINTAGE: ticks the aged soy now in the cask has lain there
        int aged;                                   // ticks the soy now in the cask has lain there
        public string caskName;                     // CASK LABEL (HouseLabel.cs)

        // CASK LABEL: a bottle that has just turned in this cask takes its name and the year, if it has no cask's yet
        void Stamp(Thing made)
        {
            if (caskName.NullOrEmpty() || !Spawned) return;
            CompHouseLabel c = made == null ? null : made.TryGetComp<CompHouseLabel>();
            if (c != null && c.cask.NullOrEmpty()) c.cask = caskName + ", " + GenLocalDate.Year(Map);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref aged, "osAged");
            Scribe_Values.Look(ref aged2, "osAged2");
            Scribe_Values.Look(ref caskName, "osCaskName");
        }

        List<Thing> Soy() { return Holding(SoyName); }

        List<Thing> Holding(string name)
        {
            var found = new List<Thing>();
            if (!Spawned) return found;
            foreach (IntVec3 c in this.OccupiedRect())
            {
                List<Thing> here = c.GetThingList(Map);
                for (int i = 0; i < here.Count; i++)
                    if (here[i] != null && here[i].def.defName == name) found.Add(here[i]);
            }
            return found;
        }

        // VINTAGE: aged soy left in the cask a second season.
        void TurnVintage()
        {
            List<Thing> old = Holding(AgedName);
            if (old.Count == 0) { aged2 = 0; return; }
            aged2 += 250;
            if (aged2 < AgeTicks) return;
            aged2 = 0;
            ThingDef vintage = DefDatabase<ThingDef>.GetNamedSilentFail(VintageName);
            if (vintage == null) return;
            int bottles = 0;
            Map map = Map;
            for (int i = 0; i < old.Count; i++)
            {
                IntVec3 at = old[i].Position;
                int n = old[i].stackCount;
                Thing made = ThingMaker.MakeThing(vintage);
                HouseLabel.Carry(old[i], made);
                Stamp(made);
                old[i].Destroy(DestroyMode.Vanish);
                made.stackCount = Mathf.Min(n, vintage.stackLimit);
                GenPlace.TryPlaceThing(made, at, map, ThingPlaceMode.Near);
                bottles += made.stackCount;
            }
            Messages.Message("The aged soy in the cask has stood a second season: " + bottles + (bottles == 1 ? " bottle" : " bottles") + " of two-year soy are ready.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        public override void TickRare()
        {
            base.TickRare();
            try { TurnVintage(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the soy cask's vintage: " + e, 81223522); }
            try
            {
                List<Thing> soy = Soy();
                if (soy.Count == 0) { aged = 0; return; }
                aged += 250;
                if (aged < AgeTicks) return;
                aged = 0;
                ThingDef agedDef = DefDatabase<ThingDef>.GetNamedSilentFail(AgedName);
                if (agedDef == null) return;
                int bottles = 0;
                Map map = Map;
                for (int i = 0; i < soy.Count; i++)
                {
                    Thing old = soy[i];
                    IntVec3 at = old.Position;
                    int n = old.stackCount;
                    Thing made = ThingMaker.MakeThing(agedDef);
                    HouseLabel.Carry(old, made);
                    Stamp(made);
                    old.Destroy(DestroyMode.Vanish);
                    made.stackCount = Mathf.Min(n, agedDef.stackLimit);
                    GenPlace.TryPlaceThing(made, at, map, ThingPlaceMode.Near);
                    bottles += made.stackCount;
                }
                Messages.Message("The soy in the cask has aged a full season: " + bottles + (bottles == 1 ? " bottle" : " bottles") + " of aged soy are ready.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the soy cask: " + e, 81223434); }
        }

        // CELLAR BOOK: what is in this cask and how far along, in one line.
        public string StateLine()
        {
            int soy = 0, old = 0;
            List<Thing> a = Holding(SoyName), b = Holding(AgedName);
            for (int i = 0; i < a.Count; i++) soy += a[i].stackCount;
            for (int i = 0; i < b.Count; i++) old += b[i].stackCount;
            if (soy == 0 && old == 0) return "empty.";
            string s = "";
            if (soy > 0) s += soy + " soy, " + ((AgeTicks - aged) / 60000f).ToString("0.#") + " days from aged";
            if (old > 0) s += (s.Length > 0 ? "; " : "") + old + " aged soy, " + ((AgeTicks - aged2) / 60000f).ToString("0.#") + " days from two-year";
            return s + ".";
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            yield return new Command_Action
            {
                defaultLabel = caskName.NullOrEmpty() ? "Name the cask" : "Cask: " + caskName,
                defaultDesc = "Give this cask a name. Soy that turns to aged soy in it carries the name and the year on its label, and a review of the two-year soy quotes it. Bottles from different casks or years do not stack.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/AgedSoy", false) ?? BaseContent.BadTex,
                action = delegate { Find.WindowStack.Add(new Dialog_NameCask(this)); }
            };
            yield return new Command_Action
            {
                defaultLabel = "Cellar book",
                defaultDesc = "Everything the colony is keeping and ageing on this map: each cask and its clocks, and what is in store of soy, sake, tea, ice and the rest.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/AgedSoy", false) ?? BaseContent.BadTex,
                action = delegate { Find.WindowStack.Add(new Dialog_CellarBook(Map)); }
            };
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            if (!caskName.NullOrEmpty()) b = b.NullOrEmpty() ? "The cask " + caskName + "." : b + "\nThe cask " + caskName + ".";
            string line;
            if (Soy().Count == 0) line = "Empty. Bottled soy sauce stored here ages into aged soy in " + (AgeTicks / 60000) + " days.";
            else line = "Ageing: " + (aged / 60000f).ToString("0.#") + " of " + (AgeTicks / 60000) + " days.";
            if (Holding(AgedName).Count > 0) line += "\nAged soy standing a second season: " + (aged2 / 60000f).ToString("0.#") + " of " + (AgeTicks / 60000) + " days.";
            else line += "\nAllow aged soy in its storage settings to age it a second season into two-year soy.";
            return b.NullOrEmpty() ? line : b + "\n" + line;
        }
    }

    // CASK LABEL: the window that names a cask.
    public class Dialog_NameCask : Window
    {
        Building_SoyCask cask;
        string text;

        public Dialog_NameCask(Building_SoyCask cask)
        {
            this.cask = cask;
            text = cask.caskName ?? "";
            doCloseX = true;
            forcePause = true;
            absorbInputAroundWindow = true;
            closeOnClickedOutside = true;
        }

        public override Vector2 InitialSize { get { return new Vector2(380f, 170f); } }

        public override void DoWindowContents(Rect inRect)
        {
            if (cask == null || cask.Destroyed) { Close(); return; }
            Text.Font = GameFont.Small;
            Widgets.Label(new Rect(0f, 0f, inRect.width, 28f), "The cask's name (leave it empty for none):");
            text = Widgets.TextField(new Rect(0f, 34f, inRect.width, 30f), text ?? "");
            if (text.Length > 24) text = text.Substring(0, 24);
            if (Widgets.ButtonText(new Rect(inRect.width - 120f, inRect.height - 36f, 120f, 36f), "OK"))
            {
                string name = text.Trim();
                cask.caskName = name.Length == 0 ? null : name;
                Close();
            }
        }
    }
}
