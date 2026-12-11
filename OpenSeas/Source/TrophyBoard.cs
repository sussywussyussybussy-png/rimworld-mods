// THE TROPHY BOARD (Building_TrophyBoard, OS_TrophyBoard; CompFishGrade.caughtBy, set in FisherEye;
// BarProgress.TrophyNear; BarMap.DrawTrophies; in the bar's Finished and inspect text). A legendary specimen need
// not be cooked. A trophy board is a small piece of furniture; its button takes one legendary fish lying
// unforbidden within twelve cells and mounts it. The board then shows the fish in the colours of its look (pale,
// rainbow or blackened), and its inspect text says what it is, who landed it (a legendary fish landed by a
// colonist carries their name from the moment it is caught) and on what day it went up.
//
// A mounted board within six cells of a sushi bar lifts the bar's name: every plate of four stars or better adds
// a little more reputation (+0.1), and the bar's inspect text says whose fish hangs there. Taking the fish down
// loses it: it has been dried and varnished and is no longer food.
//
// Nobody carries the fish to the board; the button mounts it where it lies, as the bar's other buttons do.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Building_TrophyBoard : Building
    {
        public const string DefName = "OS_TrophyBoard";
        public const float Reach = 12f;

        public ThingDef fish;           // what hangs here, or null
        public int look;
        public string caughtBy;
        public int day = -1;

        public bool Mounted { get { return fish != null; } }

        // its beauty and value by the fish itself (the user, 11 Dec; FishMounts.Score, StatPart_FishMount in PitFishMount.cs)
        public float Score
        {
            get
            {
                if (fish == null) return 0f;
                FishInfo info = FishKinds.OfFish(fish);
                float size = (info == null ? 0.3f : info.size) * FishGrade.ScaleOf(FishGrade.Legendary, look);
                return FishMounts.Score(fish, size, FishGrade.Legendary, look);
            }
        }

        public override void TickRare()
        {
            base.TickRare();
            if (Spawned && Mounted) FishMounts.Admire(this, FishGrade.Legendary);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Defs.Look(ref fish, "trophyFish");
            Scribe_Values.Look(ref look, "trophyLook");
            Scribe_Values.Look(ref caughtBy, "trophyBy");
            Scribe_Values.Look(ref day, "trophyDay", -1);
        }

        public string What
        {
            get
            {
                if (fish == null) return "";
                string l = FishGrade.LookLabel(look);
                return "a legendary " + (l.Length == 0 ? "" : l + " ") + fish.label + (caughtBy.NullOrEmpty() ? "" : ", landed by " + caughtBy);
            }
        }

        // The legendary fish this board would take: the nearest lying unforbidden in reach.
        Thing Candidate()
        {
            if (!Spawned) return null;
            Thing best = null; float bestDist = Reach * Reach + 0.01f;
            List<Thing> all = Map.listerThings.ThingsInGroup(ThingRequestGroup.HaulableEver);
            for (int i = 0; i < all.Count; i++)
            {
                Thing t = all[i];
                if (t == null || !t.Spawned || t.IsForbidden(Faction.OfPlayer)) continue;
                if (!Legendary(t)) continue;
                float d = (t.Position - Position).LengthHorizontalSquared;
                if (d < bestDist) { best = t; bestDist = d; }
            }
            return best;
        }

        // a legendary fish, or the fresh corpse of a legendary fish (round 1263: legendary ones go only on trophy boards)
        static bool Legendary(Thing t)
        {
            Corpse k = t as Corpse;
            if (k != null)
            {
                if (k.InnerPawn == null || FishKinds.OfRace(k.InnerPawn.def) == null || k.GetRotStage() != RotStage.Fresh) return false;
                Hediff_FishGrade g = FishGrade.Of(k.InnerPawn);
                return g != null && g.Grade >= FishGrade.Legendary;
            }
            CompFishGrade c = t.TryGetComp<CompFishGrade>();
            return c != null && c.grade >= FishGrade.Legendary;
        }

        void Mount()
        {
            Thing t = Candidate();
            if (t == null)
            {
                Messages.Message("There is no legendary specimen lying unforbidden within " + (int)Reach + " cells of the trophy board.", new LookTargets(this), MessageTypeDefOf.RejectInput, false);
                return;
            }
            Corpse k = t as Corpse;
            if (k != null)
            {
                Hediff_FishGrade g = FishGrade.Of(k.InnerPawn);
                fish = FishKinds.OfRace(k.InnerPawn.def).fish; look = g == null ? 0 : g.look; caughtBy = null; day = GenDate.DaysPassed;
                k.Destroy(DestroyMode.Vanish);
                Messages.Message("Mounted on the trophy board: " + What + ".", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            CompFishGrade c = t.TryGetComp<CompFishGrade>();
            fish = t.def; look = c.look; caughtBy = c.caughtBy; day = GenDate.DaysPassed;
            Thing one = t.stackCount > 1 ? t.SplitOff(1) : t;
            if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            Messages.Message("Mounted on the trophy board: " + What + ".", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (Faction != Faction.OfPlayer) yield break;
            if (!Mounted)
            {
                Command_Action mount = new Command_Action();
                mount.defaultLabel = "Mount a legendary specimen";
                mount.defaultDesc = "Take one legendary fish lying unforbidden within " + (int)Reach + " cells and mount it here instead of cooking it. Within six cells of a sushi bar it lifts the bar's name with every good plate.";
                mount.icon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/TrophyFish", false) ?? BaseContent.BadTex;
                mount.action = delegate { Mount(); };
                yield return mount;
            }
            else
            {
                Command_Action down = new Command_Action();
                down.defaultLabel = "Take the fish down";
                down.defaultDesc = "Clear the board for another. The fish that hangs here has been dried and varnished: it is thrown away, not eaten.";
                down.icon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/TrophyBoard", false) ?? BaseContent.BadTex;
                down.action = delegate { fish = null; caughtBy = null; look = 0; day = -1; };
                yield return down;
            }
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            string mine = Mounted ? "Mounted: " + What + (day >= 0 ? " (day " + (day + 1) + ")." : ".") : "Empty: a legendary specimen can be mounted here.";
            return s.NullOrEmpty() ? mine : s + "\n" + mine;
        }
    }
}
