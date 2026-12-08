// THE DISPLAY CASE (OS_DisplayCase; Building_DisplayCase; BarProgress.CaseDraw; BarMap.DrawCases).
// A glass case stood within six cells of a sushi bar. "Show the best plate" takes the finest plate from that
// bar's stock and shuts it in the case, where it does not spoil (nothing inside the case ages). While a plate
// is on show the bar's seats fill faster by its quality: 3% for an awful plate up to 21% for a legendary one.
// Only the best case near a bar counts. "Take the plate out" sets it down beside the case again, to be sold
// or eaten like any other; breaking or moving the case does the same. The plate is drawn inside the glass by
// the bar's map component. The plate is taken and put back at once, with nobody carrying it.
//
// CARD IN THE CASE (Card; CompDish.madeBy, madeOn; ThoughtWorker_PlateOnShow, OS_PlateOnShow). A small card stands
// in the case beside the plate, with who cooked it and the day it was cooked (the inspect pane reads it out; an
// old plate's card says only what it is). While a plate of theirs is on show in a case on the map, the cook has a
// small lift in mood: their work is where everyone can see it.
//
// STALE SHOWPIECE (shownAt, staleTold; Stale). A plate left in the case more than a season (fifteen days) stops
// drawing anyone: everybody who comes has seen it. It counts for nothing toward filling the seats, the case says
// so, and the first time it is found stale a message asks for a new plate. Taking it out and showing another (or
// the same one again) starts the count afresh. A plate already in a case from before this was written is counted
// from when the game was loaded.
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Building_DisplayCase : Building, IThingHolder
    {
        public const string DefName = "OS_DisplayCase";
        public ThingOwner<Thing> inner;
        static Texture2D putIcon, takeIcon;

        public Building_DisplayCase() { inner = new ThingOwner<Thing>(this, true, LookMode.Deep); }

        public ThingOwner GetDirectlyHeldThings() { return inner; }
        public void GetChildHolders(List<IThingHolder> outChildren) { ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, GetDirectlyHeldThings()); }

        public Thing Shown { get { return inner != null && inner.Count > 0 ? inner[0] : null; } }

        // 0 with nothing on show; otherwise 1 (awful) to 7 (legendary). A plate with no quality counts as normal.
        public int Rank
        {
            get
            {
                Thing t = Shown;
                if (t == null) return 0;
                if (Stale) { TellStale(); return 0; }      // STALE SHOWPIECE
                QualityCategory q;
                return (t.TryGetQuality(out q) ? (int)q : 2) + 1;
            }
        }

        // STALE SHOWPIECE
        public int shownAt = -1;
        public bool staleTold;
        public const int StaleTicks = 15 * 60000;
        public bool Stale { get { return Shown != null && shownAt >= 0 && Find.TickManager.TicksGame - shownAt > StaleTicks; } }
        void TellStale()
        {
            if (staleTold || !Spawned) return;
            staleTold = true;
            Messages.Message("The plate in the display case has been on show for more than a season, and everyone who comes has seen it: it draws nobody now. Put a new plate in the case.", this, MessageTypeDefOf.CautionInput, false);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Deep.Look(ref inner, "osCase", this);
            Scribe_Values.Look(ref shownAt, "osShownAt", -1);
            Scribe_Values.Look(ref staleTold, "osStaleTold");
            if (Scribe.mode == LoadSaveMode.PostLoadInit && shownAt < 0 && inner != null && inner.Count > 0) shownAt = Find.TickManager.TicksGame;
            if (Scribe.mode == LoadSaveMode.PostLoadInit && inner == null) inner = new ThingOwner<Thing>(this, true, LookMode.Deep);
        }

        Building_SushiBar Bar()
        {
            if (!Spawned) return null;
            Building_SushiBar best = null;
            float bestD = 0f;
            List<Building> all = Map.listerBuildings.allBuildingsColonist;
            for (int i = 0; i < all.Count; i++)
            {
                Building_SushiBar bar = all[i] as Building_SushiBar;
                if (bar == null || !bar.Position.InHorDistOf(Position, BarProgress.DecorRadius)) continue;
                float d = bar.Position.DistanceToSquared(Position);
                if (best == null || d < bestD) { best = bar; bestD = d; }
            }
            return best;
        }

        void Put()
        {
            Building_SushiBar bar = Bar();
            if (bar == null) { Messages.Message("There is no sushi bar within six cells of the case.", this, MessageTypeDefOf.RejectInput, false); return; }
            List<Thing> stock = bar.Stock();
            Thing best = null;
            int bestQ = -1;
            for (int i = 0; i < stock.Count; i++)
            {
                QualityCategory q;
                int rank = stock[i].TryGetQuality(out q) ? (int)q : 2;
                if (rank > bestQ) { bestQ = rank; best = stock[i]; }
            }
            if (best == null) { Messages.Message(bar.Label + " has no plate in its stock to show.", this, MessageTypeDefOf.RejectInput, false); return; }
            Thing one = best.stackCount > 1 ? best.SplitOff(1) : best;
            if (one.Spawned) one.DeSpawn(DestroyMode.Vanish);
            if (!inner.TryAdd(one, true))
            {
                GenPlace.TryPlaceThing(one, Position, Map, ThingPlaceMode.Near);
                return;
            }
            shownAt = Find.TickManager.TicksGame; staleTold = false;      // STALE SHOWPIECE
            Messages.Message("On show in the case by " + bar.Label + ": " + one.LabelCap + ". Seats fill " + (Rank * 3) + "% faster while it is there.", this, MessageTypeDefOf.PositiveEvent, false);
        }

        void Take()
        {
            if (inner == null || inner.Count == 0 || !Spawned) return;
            inner.TryDropAll(Position, Map, ThingPlaceMode.Near);
        }

        public override void DeSpawn(DestroyMode mode = DestroyMode.Vanish)
        {
            try { Take(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] emptying the display case: " + e, 81223559); }
            base.DeSpawn(mode);
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (Faction != Faction.OfPlayer) yield break;
            if (Shown == null)
            {
                if (putIcon == null) putIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/DisplayCase", false) ?? BaseContent.BadTex;
                yield return new Command_Action
                {
                    defaultLabel = "Show the best plate",
                    defaultDesc = "Take the finest plate from the stock of the nearest sushi bar and shut it in the case. It does not spoil there, and while it is on show the bar's seats fill faster by its quality (3% for an awful plate, up to 21% for a legendary one).",
                    icon = putIcon,
                    action = delegate { Put(); }
                };
            }
            else
            {
                if (takeIcon == null) takeIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/DisplayCase", false) ?? BaseContent.BadTex;
                yield return new Command_Action
                {
                    defaultLabel = "Take the plate out",
                    defaultDesc = "Set the plate down beside the case, to be sold or eaten like any other. It starts to age again.",
                    icon = takeIcon,
                    action = delegate { Take(); }
                };
            }
        }

        // CARD IN THE CASE
        public static string CookOf(Thing t)
        {
            CompDish d = t == null ? null : t.TryGetComp<CompDish>();
            return d == null ? null : d.madeBy;
        }
        static string Card(Thing t)
        {
            CompDish d = t.TryGetComp<CompDish>();
            if (d == null || d.madeBy.NullOrEmpty()) return "The card says: " + t.LabelNoCount + ".";
            return "The card says: " + t.LabelNoCount + ", cooked by " + d.madeBy + (d.madeOn.NullOrEmpty() ? "." : ", " + d.madeOn + ".");
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            Thing t = Shown;
            string line;
            if (t == null) line = "Empty.";
            else if (Stale) line = "On show: " + t.LabelCap + ", for more than a season: everyone has seen it, and it draws nobody. Put a new plate in.\n" + Card(t);
            else line = "On show: " + t.LabelCap + " (seats fill " + (Rank * 3) + "% faster; " + Mathf.Max(0, (StaleTicks - (Find.TickManager.TicksGame - shownAt)) / 60000) + " days before it grows stale).\n" + Card(t);
            if (Bar() == null) line += "\nNo sushi bar within six cells.";
            return b.NullOrEmpty() ? line : b + "\n" + line;
        }
    }

    // CARD IN THE CASE: the cook whose plate is on show in a case on their map
    public class ThoughtWorker_PlateOnShow : ThoughtWorker
    {
        protected override ThoughtState CurrentStateInternal(Pawn p)
        {
            if (p == null || !p.Spawned || p.Map == null || !p.IsColonist) return ThoughtState.Inactive;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Building_DisplayCase.DefName);
            if (def == null) return ThoughtState.Inactive;
            List<Thing> all = p.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                Building_DisplayCase c = all[i] as Building_DisplayCase;
                if (c == null) continue;
                string by = Building_DisplayCase.CookOf(c.Shown);
                if (!by.NullOrEmpty() && by == p.LabelShort) return ThoughtState.ActiveDefault;
            }
            return ThoughtState.Inactive;
        }
    }
}
