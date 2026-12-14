// THE THORN-CUTTER'S CUP (14 Dec, backlog 380). The glow cup (BarGlowCup.cs) is made from the moon thorn's sloes, and the
// moon thorn on the moonlit hollow has to be cut to get them. The bars keep count of who cuts it: each thicket taken
// apart (MoonThorn or MoonThornLit, CompPitSalvage) counts for the colonist who took it apart (BarWorld.thornIds and
// thornCuts, saved). The one who has cut the most, ApprenticeAt or more, is said at the bar to be the thorn-cutter's
// apprentice. The first glow cup of a night while the apprentice is at the bar (the diner, or within ThornCutterNear
// cells of it and awake) is poured for them too, on the house: one more jar and one more ice, the glow cup's memory, a
// mote. The diner whose cup it was hears the story and tips ThornTip more. The pane names the apprentice and the count.
// Kept per bar: thornNight (the night it was last poured, "osThornNight") and thornCups ("osThornCups"). Not tested in
// the game. C# 5.
//
// THE THORN-CUTTER'S GLOVES (14 Dec, backlog 383). When the apprentice is overtaken, the old apprentice brings their
// gloves to the bar, torn on the thorn, and they are hung by the glow syrup (BarWorld.glovesHung and glovesFrom, saved
// "osGlovesHung" and "osGlovesFrom"). While they hang the glow cup is a little dearer, GlovesPrice silver more a cup,
// for the story. The first time the old apprentice and the new are both at a bar after dark (within ThornCutterNear of
// it and awake, or one of them the diner), the gloves are taken down and given to the new apprentice: a memory for
// them (OS_PitThornGloves), a message, a mote, and the count of pairs handed on ("osGlovesGiven"). If the old
// apprentice is gone for good, the gloves just go on hanging there. ErrorOnce 81241459.
using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class BarThornCutter
    {
        public const int ApprenticeAt = 3;

        public static bool IsThorn(string defName)
        {
            return defName != null && defName.IndexOf("MoonThorn", StringComparison.Ordinal) >= 0;
        }

        // A thicket of moon thorn taken apart: count it for whoever took it apart.
        public static void Cut(Map map, Thing thorn)
        {
            if (map == null || thorn == null || !IsThorn(thorn.def.defName)) return;
            BarWorld w = BarWorld.Get;
            if (w == null) return;
            Pawn by = null; float best = 9f;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.CurJob != null && p.CurJob.targetA.Thing == thorn) { by = p; break; }
                float d = p.Position.DistanceToSquared(thorn.Position);
                if (d < best) { best = d; by = p; }
            }
            if (by == null) return;
            Pawn before = Apprentice(null);
            int i = w.thornIds.IndexOf(by.thingIDNumber);
            if (i < 0) { w.thornIds.Add(by.thingIDNumber); w.thornCuts.Add(1); }
            else w.thornCuts[i]++;
            Pawn after = Apprentice(null);
            if (after == by && before != by && before != null)
            {
                w.glovesHung = true;
                w.glovesFrom = before.thingIDNumber;
                Messages.Message(before.LabelShort + " has been overtaken as the thorn-cutter's apprentice, and has brought their gloves to the bar, torn to rags on the thorn. They are hung by the glow syrup, for the story, until " + by.LabelShort + " and " + before.LabelShort + " are at the bar together after dark.",
                    new LookTargets(before), MessageTypeDefOf.NeutralEvent, false);
            }
            if (after == by && before != by)
                Messages.Message(by.LabelShort + " has cut more of the moon thorn than anyone, and at the bar they are saying " + by.LabelShort + " is the thorn-cutter's apprentice now. The first glow cup of a night they are there will be poured for them on the house.",
                    new LookTargets(by), MessageTypeDefOf.PositiveEvent, false);
        }

        public static int CutsOf(Pawn p)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || p == null) return 0;
            int i = w.thornIds.IndexOf(p.thingIDNumber);
            return i < 0 ? 0 : w.thornCuts[i];
        }

        // The thorn-cutter's apprentice: the colonist with the most cuts (ApprenticeAt or more), among those spawned on
        // the map given (or anywhere, for null: then only the id is looked at, through the colonists of every map).
        public static Pawn Apprentice(Map map)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.thornIds.Count == 0) return null;
            int bestId = -1, most = ApprenticeAt - 1;
            for (int i = 0; i < w.thornIds.Count && i < w.thornCuts.Count; i++)
                if (w.thornCuts[i] > most) { most = w.thornCuts[i]; bestId = w.thornIds[i]; }
            if (bestId < 0) return null;
            List<Map> maps = map != null ? new List<Map> { map } : Find.Maps;
            foreach (Map m in maps)
                foreach (Pawn p in m.mapPawns.FreeColonistsSpawned)
                    if (p.thingIDNumber == bestId && !p.Dead) return p;
            return null;
        }
    }

    public partial class Building_SushiBar
    {
        public const int ThornCutterNear = 12;
        public const float ThornTip = 0.15f;
        public const float GlovesPrice = 4f;
        public const string GlovesMemory = "OS_PitThornGloves";
        public int thornNight = -1, thornCups;
        float thornTip;          // carried down to the tip (not saved)

        void ThornCutterExpose()
        {
            Scribe_Values.Look(ref thornNight, "osThornNight", -1);
            Scribe_Values.Look(ref thornCups, "osThornCups", 0);
        }

        int GlowNight()
        {
            int n = GenLocalDate.DayOfYear(Map) + 60 * GenLocalDate.Year(Map);
            return GenLocalDate.HourOfDay(Map) < GlowTo ? n - 1 : n;
        }

        // The apprentice, if they are at this bar now and have not had tonight's cup.
        Pawn ApprenticeHere(Pawn diner)
        {
            if (!Spawned || thornNight == GlowNight()) return null;
            Pawn a = BarThornCutter.Apprentice(Map);
            if (a == null) return null;
            if (a == diner) return a;
            if (a.Downed || !a.Awake() || !a.Position.InHorDistOf(Position, ThornCutterNear)) return null;
            return a;
        }

        // The glow cup is going out (or the apprentice is the diner): pour the apprentice theirs on the house.
        string ThornCup(Pawn diner, Pawn a, ref float stars)
        {
            thornNight = GlowNight();
            thornCups++;
            if (a != diner)
            {
                Thing glow = InReach(GlowName), ice = InReach(IceName);
                if (glow == null || ice == null) return "";
                UseNote(ice);
                Thing oneIce = ice.stackCount > 1 ? ice.SplitOff(1) : ice;
                if (!oneIce.Destroyed) oneIce.Destroy(DestroyMode.Vanish);
                UseNote(glow);
                Thing oneJar = glow.stackCount > 1 ? glow.SplitOff(1) : glow;
                if (!oneJar.Destroyed) oneJar.Destroy(DestroyMode.Vanish);
                ThoughtDef memory = DefDatabase<ThoughtDef>.GetNamedSilentFail(GlowMemory);
                if (memory != null && a.needs != null && a.needs.mood != null) a.needs.mood.thoughts.memories.TryGainMemory(memory);
                thornTip = ThornTip;
            }
            else stars = Mathf.Min(5f, stars + GlowStars);
            MoteMaker.ThrowText(a.DrawPos, Map, "*the thorn-cutter's cup*", new Color(0.6f, 0.78f, 1f), 3.5f);
            if (thornCups == 1)
                Messages.Message("The first glow cup of the night at " + Label + " went to " + a.LabelShort + ", on the house: the thorn-cutter's apprentice, who has cut the moon thorn " + BarThornCutter.CutsOf(a) + " times. " + (a == diner ? "" : diner.LabelShort + " heard the story over their own cup and tipped a little more."),
                    new LookTargets(a), MessageTypeDefOf.PositiveEvent, false);
            return a == diner ? ", poured on the house for the thorn-cutter's apprentice, as the first glow cup of the night always is"
                : ", and the host poured the first glow cup of the night for " + a.LabelShort + " on the house and told why: the thorn-cutter's apprentice, whose thorn the sloes came off";
        }

        // The gloves hang by the syrup: the glow cup that went out is a little dearer for them.
        string GlovesDearer(ref float price)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || !w.glovesHung) return "";
            price += GlovesPrice;
            return ", a little dearer for the torn gloves hung by the syrup";
        }

        // After dark, the old apprentice and the new both at the bar: the gloves are handed on.
        void GlovesHandedOn(Pawn diner)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || !w.glovesHung || !Spawned || !GlowHour()) return;
            Pawn now = BarThornCutter.Apprentice(Map);
            if (now == null || now.thingIDNumber == w.glovesFrom || !AtBar(now, diner)) return;
            Pawn old = null;
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                if (p.thingIDNumber == w.glovesFrom) { old = p; break; }
            if (old == null || !AtBar(old, diner)) return;
            w.glovesHung = false;
            w.glovesGiven++;
            ThoughtDef memory = DefDatabase<ThoughtDef>.GetNamedSilentFail(GlovesMemory);
            if (memory != null && now.needs != null && now.needs.mood != null) now.needs.mood.thoughts.memories.TryGainMemory(memory);
            MoteMaker.ThrowText(now.DrawPos, Map, "*the old gloves*", new Color(0.6f, 0.78f, 1f), 3.5f);
            Messages.Message("At " + Label + " the torn gloves were taken down from beside the glow syrup, and " + old.LabelShort + " gave them to " + now.LabelShort + ", the thorn-cutter's apprentice now, in front of everyone. " + now.LabelShort + " put them on, rags and all.",
                new LookTargets(now), MessageTypeDefOf.PositiveEvent, false);
        }

        bool AtBar(Pawn p, Pawn diner)
        {
            if (p == diner) return true;
            return p.Spawned && p.Map == Map && !p.Dead && !p.Downed && p.Awake() && p.Position.InHorDistOf(Position, ThornCutterNear);
        }

        void ThornCutterPane(StringBuilder sb)
        {
            Pawn a = Spawned ? BarThornCutter.Apprentice(Map) : null;
            if (a == null && thornCups == 0) return;
            sb.AppendLine((a != null ? "The thorn-cutter's apprentice: " + a.LabelShort + " (" + BarThornCutter.CutsOf(a) + " moon thorns cut). " + (thornNight == GlowNight() ? "Tonight's cup poured." : "Tonight's cup not poured yet.") : "No thorn-cutter's apprentice here.")
                + (thornCups > 0 ? " Cups on the house: " + thornCups + "." : ""));
            BarWorld w = BarWorld.Get;
            if (w != null && (w.glovesHung || w.glovesGiven > 0))
                sb.AppendLine((w.glovesHung ? "The old apprentice's torn gloves hang by the glow syrup (+" + GlovesPrice.ToString("0") + " silver a glow cup) until they are handed on." : "No gloves hang by the syrup.")
                    + (w.glovesGiven > 0 ? " Pairs handed on: " + w.glovesGiven + "." : ""));
        }
    }
}
