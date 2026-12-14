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
// THE GLOVES ON THE WALL (14 Dec, backlog 386): the pair that goes round remembers who has worn it (BarWorld.gloveNames,
// saved "osGloveNames"). When it has been handed on FrameAfter times, so that FrameAfter + 1 apprentices have worn it,
// it is too far gone to put on again, and instead of being handed on it goes up on the wall over the glow syrup for
// good, in a frame with every wearer's name burnt into it (BarWorld.framedNames and glovesFramed, saved): a message,
// and the new apprentice still takes the memory, and starts a new pair. Only one pair is ever framed. From then on,
// every apprentice whose name is not on the frame likes the bar the better for it when their cup is poured
// (OS_PitThornFrame), and one glow-cup diner in FrameOdds asks whose names they are, hears the story and gives a better
// review (FrameStars). The pane lists the names. ErrorOnce 81241479.
// THE SECOND FRAME (14 Dec, backlog 389): the new pair goes round too, and when it has been handed on FrameAfter times it
// goes up on the wall beside the first, with its own names burnt in (BarWorld.framedNames2, glovesFramed2; a message).
// From then on, the first glow cup of each night costs one jar more: a glow cup is left on the shelf between the two
// frames, lit, all night (BarWorld.framesLitNight); while it burns a diner asks about the names one glow cup in
// LitFrameOdds instead of FrameOdds. And on the first night of every winter (after dark; BarWorld.thornToastYear) the
// whole bar toasts whichever of the names on both frames has cut the most moon thorn: to their face if they are at the
// bar (OS_PitThornToast, +5, three days), and to their name if they are not. A message. ErrorOnce 81241499.
// THE THORN-CUTTER'S KNIFE (14 Dec, backlog 392): the winter toast remembers whose name it was drunk to
// (BarWorld.toastName, toastRun: the winters running). The name toasted KnifeAfter winters running, if they are at the
// bar that night and nobody has the knife, is given the bar's old pruning knife, its handle worn to the grip by every
// thorn-cutter before them (BarWorld.knifeHolder, knifeName, knifeYear; a memory, OS_PitThornKnife; a message). With it
// they lose fewer sloes: every thicket they cut gives KnifeSloes more; and one cut in KnifeOdds takes the thicket next to
// it (within KnifeReach) apart in the same stroke. When they have had it KnifeYears winters and are at the toast, they
// give it up, and the player chooses who for them (a dialog, among the colonists here who have cut the thorn, most cuts
// first), or they keep it one more winter. If they are dead or gone for good it goes back on its nail behind the bar,
// and the toasts start counting again. The pane says who has it. ErrorOnce 81241510.
// THE KNIFE'S NOTCHES (14 Dec, backlog 395): a thorn-cutter who gives the knife up cuts a notch in its handle first, one
// for each winter they had it (BarWorld.knifeNotches; the winters kept past the giving-up count, knifeKept). A glow-cup
// diner who sees the holder at the bar, cutting the sloes for the syrup in front of them, counts the notches: NotchTip
// more tip a notch (to NotchTipMax), and they sit over the cup longer (NotchJoy joy a notch, to NotchJoyMax). When there
// is no room on the handle for the next notches (NotchRoom), the host has a new handle fitted and the old one goes up in
// the frame beside the gloves (knifeHandles; a message); while one hangs there, a diner who asks about the frames hears
// about it too (HandleStars more). The pane counts the notches. ErrorOnce 81241527.
// THE BLADE OUTLIVES THEM ALL (14 Dec, backlog 398): the bar keeps who cut how many notches, across every handle
// (BarWorld.notchesBy). When the BladeHandles-th handle goes up in the frame, the blade itself is worn so thin from the
// whetstone that the host retires it (bladeHung; a message): it is hung bare across the two frames, and a new blade is
// fitted to the new handle, so the knife goes on. From then on the first glow cup of every winter, after dark, is cut
// with the old blade one last time (bladeYear), one jar of glow, by the name with the most notches (at the bar, or the
// host cuts it in their name), and goes out on the house to the oldest regular at the bar (the diner, if no regular is
// near): BladeJoy joy, and a memory (OS_PitBladeCup, +4, three days). A message; bladeCups counts them.
// A diner asking about the frames then hears of the blade too. The pane shows it. ErrorOnce 81241548.
// THE WHETSTONE'S TURN (14 Dec, backlog 401): the whetstone that wore the old blade thin is still under the counter. Once
// the blade is hung, the name with the most notches, at the bar after dark (a glow-cup night) with Crafting WhetSkill or
// better, asks for it (BarWorld.whetKeeper, whetName; a message, a memory, OS_PitWhetstone). From then on, each time the
// knife changes hands (and the day the stone is given, if somebody has it), the keeper hones it on the stone first
// (hones; honedUntil): for HoneDays after, a thicket cut with it loses no sloes at all (HoneSloes more again, a mote).
// After HoneCrack honings the stone cracks clean across, and goes up under the old blade (stoneHung; a message): a diner
// asking about the frames then hears of the stone too (StoneStars more). The pane shows the stone. ErrorOnce 81241575.
// THE STONE'S TWO HALVES (14 Dec, backlog 404): when the stone cracks, if the keeper and whoever holds the knife that night
// are two people, the host gives them a half each (BarWorld.halfA, halfB) instead of hanging it. The first winter night
// both are at the bar after dark, they set the halves together on the counter under the old blade (mendedYear,
// mendedNight; a message, OS_PitStoneMended for each): every glow cup that night is cut on the mended stone and spares its
// jar of glow (BarGlowCup.cs; mendedCups). The pane and the frame story tell of it. ErrorOnce 81241603.
// THE HALVES FOR THE GRANDCHILDREN (14 Dec, backlog 407): when one of the two who keep a half of the cracked stone dies,
// their half goes to the child of the colony they were fondest of (by their opinion; checked at most once a day, when a
// diner is served; BarWorld.halfHeir, halfHeirOf; a message). The child keeps it in their place, so the next winter night
// the child and the other keeper are both at the bar, the halves are set together as before, and the child is given the
// first glow cup cut on the mended stone, on the house, with a little sugar on top (OS_PitFirstCupOnTheStone, +4, three
// days; recreation; a message). If the colony has no child, the half waits with the dead until there is one. Both halves
// can pass down this way, one after the other. ErrorOnce 81241685.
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
            try { KnifeCut(map, thorn, by, w); }      // THE THORN-CUTTER'S KNIFE (backlog 392)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the thorn-cutter's knife: " + e, 81241510); }
            Pawn before = Apprentice(null);
            int i = w.thornIds.IndexOf(by.thingIDNumber);
            if (i < 0) { w.thornIds.Add(by.thingIDNumber); w.thornCuts.Add(1); }
            else w.thornCuts[i]++;
            Pawn after = Apprentice(null);
            if (after == by && before != by && before != null)
            {
                w.glovesHung = true;
                w.glovesFrom = before.thingIDNumber;
                if (w.gloveNames.Count == 0 || w.gloveNames[w.gloveNames.Count - 1] != before.LabelShort) { w.gloveNames.Clear(); w.gloveNames.Add(before.LabelShort); }      // THE GLOVES ON THE WALL: the pair remembers
                Messages.Message(before.LabelShort + " has been overtaken as the thorn-cutter's apprentice, and has brought their gloves to the bar, torn to rags on the thorn. They are hung by the glow syrup, for the story, until " + by.LabelShort + " and " + before.LabelShort + " are at the bar together after dark.",
                    new LookTargets(before), MessageTypeDefOf.NeutralEvent, false);
            }
            if (after == by && before != by)
                Messages.Message(by.LabelShort + " has cut more of the moon thorn than anyone, and at the bar they are saying " + by.LabelShort + " is the thorn-cutter's apprentice now. The first glow cup of a night they are there will be poured for them on the house.",
                    new LookTargets(by), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE THORN-CUTTER'S KNIFE (backlog 392): cut with the old knife, fewer sloes are lost, and now and then the
        // next thicket comes apart in the same stroke
        public const int KnifeSloes = 2, KnifeOdds = 3, HoneSloes = 2;
        public const float KnifeReach = 3f;
        static bool knifeStroke;
        static void KnifeCut(Map map, Thing thorn, Pawn by, BarWorld w)
        {
            if (knifeStroke || w.knifeHolder < 0 || by.thingIDNumber != w.knifeHolder) return;
            ThingDef sloe = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitMoonSloes");
            if (sloe != null)
            {
                Thing t = ThingMaker.MakeThing(sloe);
                t.stackCount = KnifeSloes;
                GenPlace.TryPlaceThing(t, thorn.Position, map, ThingPlaceMode.Near);
            }
            bool honed = w.honedUntil > Find.TickManager.TicksGame;      // THE WHETSTONE'S TURN (backlog 401): a fresh edge loses no sloes at all
            if (honed && sloe != null)
            {
                Thing h = ThingMaker.MakeThing(sloe);
                h.stackCount = HoneSloes;
                GenPlace.TryPlaceThing(h, thorn.Position, map, ThingPlaceMode.Near);
            }
            MoteMaker.ThrowText(thorn.DrawPos, map, honed ? "*a fresh edge*" : "*the old knife*", new Color(0.6f, 0.78f, 1f), 2.5f);
            if (!Rand.Chance(1f / KnifeOdds)) return;
            Thing next = null;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(thorn.Position, KnifeReach, false))
            {
                if (!c.InBounds(map)) continue;
                Building b = c.GetEdifice(map);
                if (b != null && b != thorn && !b.Destroyed && IsThorn(b.def.defName)) { next = b; break; }
            }
            if (next == null) return;
            knifeStroke = true;
            try { next.Destroy(DestroyMode.Deconstruct); }
            finally { knifeStroke = false; }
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
        public const int FrameAfter = 3, FrameOdds = 3;
        public const float FrameStars = 0.1f;
        public const string FrameMemory = "OS_PitThornFrame";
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
            try { FrameMemoryFor(a); }      // THE GLOVES ON THE WALL (backlog 386)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the gloves on the wall: " + e, 81241479); }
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
            try { if (GlovesFramed(w, old, now)) return; }      // THE GLOVES ON THE WALL (backlog 386)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the gloves on the wall: " + e, 81241479); }
            MoteMaker.ThrowText(now.DrawPos, Map, "*the old gloves*", new Color(0.6f, 0.78f, 1f), 3.5f);
            Messages.Message("At " + Label + " the torn gloves were taken down from beside the glow syrup, and " + old.LabelShort + " gave them to " + now.LabelShort + ", the thorn-cutter's apprentice now, in front of everyone. " + now.LabelShort + " put them on, rags and all.",
                new LookTargets(now), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE GLOVES ON THE WALL (backlog 386): the pair has been handed on FrameAfter times; it goes up on the wall
        bool GlovesFramed(BarWorld w, Pawn old, Pawn now)
        {
            if (w.gloveNames.Count == 0 || w.gloveNames[w.gloveNames.Count - 1] != old.LabelShort) { w.gloveNames.Clear(); w.gloveNames.Add(old.LabelShort); }
            w.gloveNames.Add(now.LabelShort);
            if (w.glovesFramed2 || w.gloveNames.Count < FrameAfter + 1) return false;
            if (w.glovesFramed) return SecondFrame(w, now);      // THE SECOND FRAME (backlog 389)
            w.glovesFramed = true;
            w.framedNames = new List<string>(w.gloveNames);
            w.gloveNames.Clear();
            w.gloveNames.Add(now.LabelShort);          // a new pair, theirs
            MoteMaker.ThrowText(DrawPos + new Vector3(0f, 0f, 1f), Map, "*up on the wall*", new Color(0.6f, 0.78f, 1f), 3.5f);
            Messages.Message("At " + Label + " the torn gloves came down from beside the glow syrup for the last time. They have been worn by " + w.framedNames.Count + " apprentices now, " + Names(w.framedNames) + ", and there is nothing left of them to put on. So they have gone up on the wall over the syrup for good, in a frame with every one of those names burnt into the wood, and " + now.LabelShort + " has been given a new pair, to wear to rags in their turn.",
                new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        // THE SECOND FRAME (backlog 389): the next pair goes up beside the first
        public const int LitFrameOdds = 2;
        public const string ToastMemory = "OS_PitThornToast";
        bool SecondFrame(BarWorld w, Pawn now)
        {
            w.glovesFramed2 = true;
            w.framedNames2 = new List<string>(w.gloveNames);
            w.gloveNames.Clear();
            w.gloveNames.Add(now.LabelShort);
            MoteMaker.ThrowText(DrawPos + new Vector3(0f, 0f, 1f), Map, "*the second frame*", new Color(0.6f, 0.78f, 1f), 3.5f);
            Messages.Message("At " + Label + " the second pair of thorn gloves has gone to rags too, worn by " + Names(w.framedNames2) + ", and it has gone up on the wall over the glow syrup beside the first, with their names burnt into its frame. From tonight a glow cup will be left lit on the shelf between the two frames, all night, every night; and on the first night of every winter the bar will toast whoever of all those names has cut the most moon thorn.",
                new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        // the first glow cup of the night: one jar more for the cup left lit between the frames
        bool FramesLit(BarWorld w)
        {
            if (!w.glovesFramed2) return false;
            int night = GlowNight();
            if (w.framesLitNight == night) return true;
            Thing glow = InReach(GlowName);
            if (glow == null) return false;
            UseNote(glow);
            Thing oneJar = glow.stackCount > 1 ? glow.SplitOff(1) : glow;
            if (!oneJar.Destroyed) oneJar.Destroy(DestroyMode.Vanish);
            w.framesLitNight = night;
            return true;
        }

        // the first night of winter: the whole bar toasts the name on the frames that cut the most thorn
        void WinterToast(Pawn diner)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || !w.glovesFramed2 || !Spawned || !GlowHour() || BarProgress.SeasonIndex(Map) != 3) return;
            int year = GenLocalDate.Year(Map);
            if (w.thornToastYear == year) return;
            int lastToast = w.thornToastYear;
            w.thornToastYear = year;
            List<string> all = new List<string>(w.framedNames);
            foreach (string n in w.framedNames2) if (!all.Contains(n)) all.Add(n);
            Pawn best = null; int most = -1; string name = null;
            foreach (Pawn p in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
            {
                if (!all.Contains(p.LabelShort)) continue;
                int c = BarThornCutter.CutsOf(p);
                if (c > most) { most = c; best = p; }
            }
            name = best != null ? best.LabelShort : all.Count > 0 ? all[0] : null;
            if (name == null) return;
            bool here = best != null && AtBar(best, diner);
            if (here)
            {
                ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(ToastMemory);
                if (t != null && best.needs != null && best.needs.mood != null) best.needs.mood.thoughts.memories.TryGainMemory(t);
                MoteMaker.ThrowText(best.DrawPos, Map, "*to the thorn-cutter!*", new Color(0.6f, 0.78f, 1f), 4f);
            }
            Messages.Message("It is the first night of winter at " + Label + ", and the whole bar stood up under the two frames of thorn gloves and drank to " + name + (most > 0 ? ", who has cut the moon thorn " + most + " times, more than any other name on them" : ", the first name on them") + (here ? ", and " + name + " did not know where to look." : best != null ? ", though " + name + " was not there to hear it." : ", who is not with the colony any more; a cup was poured out for them on the counter."),
                new LookTargets(here ? (Thing)best : (Thing)this), MessageTypeDefOf.PositiveEvent, false);
            try { KnifeAtToast(w, year, lastToast, name, best, here); }      // THE THORN-CUTTER'S KNIFE (backlog 392)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the thorn-cutter's knife: " + e, 81241510); }
        }

        // THE THORN-CUTTER'S KNIFE (backlog 392)
        public const int KnifeAfter = 3, KnifeYears = 3, KnifeChoices = 5;
        public const string KnifeMemory = "OS_PitThornKnife";
        void KnifeAtToast(BarWorld w, int year, int lastToast, string name, Pawn best, bool here)
        {
            if (w.toastName == name && lastToast == year - 1) w.toastRun++;
            else w.toastRun = 1;
            w.toastName = name;
            if (w.knifeHolder >= 0)
            {
                Pawn holder = null;
                foreach (Pawn p in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                    if (p.thingIDNumber == w.knifeHolder) { holder = p; break; }
                if (holder == null)
                {
                    Messages.Message("The old pruning knife " + w.knifeName + " had has come back to " + Label + ", and the host has hung it on its nail behind the bar again, until the bar has drunk to the same thorn-cutter " + KnifeAfter + " winters running.",
                        new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                    w.knifeHolder = -1;
                    w.toastRun = 0;
                    return;
                }
                if (year - w.knifeYear >= KnifeYears && holder.Spawned && holder.Map == Map && !holder.Downed && holder.Awake()) KnifeGiveUp(w, holder, year);
                return;
            }
            if (w.toastRun < KnifeAfter || best == null || !here) return;
            KnifeTo(w, best, year, null);
        }

        void KnifeTo(BarWorld w, Pawn to, int year, Pawn from)
        {
            string notched = "";
            if (from != null)
            {
                try { notched = Notch(w, from, year); }      // THE KNIFE'S NOTCHES (backlog 395)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the knife's notches: " + e, 81241527); }
                try { notched += BarGrudgeJaw.Notched(Map, from); }      // THE TWO KNIVES ON THE WALL (backlog 403)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the two knives: " + e, 81241594); }
            }
            string honed = "";
            try { honed = Honed(w, to); }      // THE WHETSTONE'S TURN (backlog 401)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the whetstone's turn: " + e, 81241575); }
            w.knifeHolder = to.thingIDNumber;
            w.knifeName = to.LabelShort;
            w.knifeYear = year;
            w.knifeKept = 0;
            if (from != null) w.knifeHanded++;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(KnifeMemory);
            if (t != null && to.needs != null && to.needs.mood != null) to.needs.mood.thoughts.memories.TryGainMemory(t);
            MoteMaker.ThrowText(to.DrawPos, Map, "*the old knife*", new Color(0.6f, 0.78f, 1f), 4f);
            if (from == null)
                Messages.Message("The bar has drunk to " + to.LabelShort + " as the thorn-cutter " + w.toastRun + " winters running, and tonight the host took the old pruning knife down from its nail behind the bar and gave it to them. Its handle is worn to the shape of a grip by every thorn-cutter before them. With it " + to.LabelShort + " will lose fewer sloes on the thorn, and cut it faster." + honed,
                    new LookTargets(to), MessageTypeDefOf.PositiveEvent, false);
            else
                Messages.Message(from.LabelShort + " has had the old pruning knife " + KnifeYears + " winters and more, and tonight at " + Label + " they gave it up, in front of everyone, to " + to.LabelShort + "." + notched + " " + to.LabelShort + " tried the handle; it fits." + honed,
                    new LookTargets(to), MessageTypeDefOf.PositiveEvent, false);
        }

        void KnifeGiveUp(BarWorld w, Pawn holder, int year)
        {
            List<Pawn> who = new List<Pawn>();
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                if (p != holder && !p.Dead && BarThornCutter.CutsOf(p) > 0) who.Add(p);
            if (who.Count == 0) return;      // nobody else has cut the thorn: they keep it
            who.Sort(delegate(Pawn a, Pawn b) { return BarThornCutter.CutsOf(b).CompareTo(BarThornCutter.CutsOf(a)); });
            if (who.Count > KnifeChoices) who.RemoveRange(KnifeChoices, who.Count - KnifeChoices);
            DiaNode root = new DiaNode(holder.LabelShort + " has had the bar's old pruning knife for " + (year - w.knifeYear) + " winters now. Tonight, after the toast, they took it out and laid it on the counter, and said it was time it went to somebody else, and that they would choose who.\n\nWho does " + holder.LabelShort + " give it to?");
            foreach (Pawn p in who)
            {
                Pawn to = p;
                DiaOption o = new DiaOption(to.LabelShort + " (" + BarThornCutter.CutsOf(to) + " moon thorns cut)");
                o.action = delegate { if (w.knifeHolder == holder.thingIDNumber) KnifeTo(w, to, GenLocalDate.Year(Map), holder); };
                o.resolveTree = true;
                root.options.Add(o);
            }
            DiaOption keep = new DiaOption("Nobody yet: keep it one more winter");
            keep.action = delegate { w.knifeYear++; w.knifeKept++; };
            keep.resolveTree = true;
            root.options.Add(keep);
            Find.WindowStack.Add(new Dialog_NodeTree(root, true, false, "The thorn-cutter's knife"));
        }

        // THE KNIFE'S NOTCHES (backlog 395)
        public const int NotchRoom = 12;
        public const float NotchTip = 0.02f, NotchTipMax = 0.24f, NotchJoy = 0.015f, NotchJoyMax = 0.2f, HandleStars = 0.05f;

        // the one giving the knife up cuts a notch for each winter they had it; a full handle is changed and framed
        string Notch(BarWorld w, Pawn from, int year)
        {
            int n = Mathf.Max(1, year - w.knifeYear + w.knifeKept);
            int had;
            w.notchesBy.TryGetValue(from.LabelShort, out had);      // THE BLADE OUTLIVES THEM ALL (backlog 398)
            w.notchesBy[from.LabelShort] = had + n;
            string s = " First they took their own knife to its handle and cut " + (n == 1 ? "a notch" : n + " notches") + " in it, one for each winter they had it";
            if (w.knifeNotches > 0 && w.knifeNotches + n > NotchRoom)
            {
                w.knifeHandles++;
                Messages.Message("There was no room left on the old pruning knife's handle for " + from.LabelShort + "'s notches: " + w.knifeNotches + " were cut in it already, end to end. So the host had a new handle fitted to the blade, and the old one has gone up in the frame beside the gloves over the glow syrup" + (w.knifeHandles > 1 ? ", the " + Ordinal(w.knifeHandles) + " handle to go there" : "") + ". " + from.LabelShort + " cut their notches in the new one.",
                    new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                w.knifeNotches = n;
                if (w.knifeHandles >= BladeHandles && !w.bladeHung) RetireBlade(w);      // THE BLADE OUTLIVES THEM ALL (backlog 398)
                return s + ", the first in a new handle.";
            }
            w.knifeNotches += n;
            return s + "; there are " + w.knifeNotches + " in it now.";
        }

        // THE BLADE OUTLIVES THEM ALL (backlog 398)
        public const int BladeHandles = 3;
        public const float BladeJoy = 0.25f;
        public const string BladeMemory = "OS_PitBladeCup";

        // the third handle framed: the blade is worn too thin, and goes up bare across the frames
        void RetireBlade(BarWorld w)
        {
            w.bladeHung = true;
            string most = NotchLeader(w);
            MoteMaker.ThrowText(DrawPos + new Vector3(0f, 0f, 1f), Map, "*the old blade*", new Color(0.6f, 0.78f, 1f), 4f);
            Messages.Message("That is the " + Ordinal(w.knifeHandles) + " handle gone up beside the gloves at " + Label + ", and the blade of the old pruning knife has outlived all of them: it has been on the whetstone so many winters it is worn thin as a leaf. The host has taken it off and hung it bare across the two frames over the glow syrup, and fitted a new blade to the new handle. From now on the first glow cup of every winter will be cut with the old blade one last time, by whoever has cut the most notches in its handles" + (most != null ? " (" + most + ", for now)" : "") + ", and go out to the oldest regular at the bar, on the house.",
                new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        static string NotchLeader(BarWorld w)
        {
            string best = null; int most = 0;
            foreach (KeyValuePair<string, int> kv in w.notchesBy)
                if (kv.Value > most) { most = kv.Value; best = kv.Key; }
            return best != null ? best : w.knifeName;
        }

        // the first glow cup of winter, after dark, cut with the old blade and sent to the oldest regular at the bar
        void BladeCup(Pawn diner)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || !w.bladeHung || !Spawned || !GlowHour() || BarProgress.SeasonIndex(Map) != 3) return;
            int year = GenLocalDate.Year(Map);
            if (w.bladeYear == year) return;
            Thing glow = InReach(GlowName);
            if (glow == null) return;
            UseNote(glow);
            Thing oneJar = glow.stackCount > 1 ? glow.SplitOff(1) : glow;
            if (!oneJar.Destroyed) oneJar.Destroy(DestroyMode.Vanish);
            w.bladeYear = year;
            w.bladeCups++;
            string name = NotchLeader(w);
            int notches = 0;
            if (name != null) w.notchesBy.TryGetValue(name, out notches);
            Pawn cutter = null;
            if (name != null)
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                    if (p.LabelShort == name && AtBar(p, diner)) { cutter = p; break; }
            Pawn old = null;
            foreach (Pawn p in Map.mapPawns.AllPawnsSpawned)
            {
                if (p.RaceProps == null || !p.RaceProps.Humanlike || p == cutter || !Regulars.Is(p) || !AtBar(p, diner)) continue;
                if (old == null || p.ageTracker.AgeBiologicalYearsFloat > old.ageTracker.AgeBiologicalYearsFloat) old = p;
            }
            if (old == null) old = diner;
            if (old.needs != null && old.needs.joy != null) old.needs.joy.CurLevel = Mathf.Min(1f, old.needs.joy.CurLevel + BladeJoy);
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(BladeMemory);
            if (t != null && old.needs != null && old.needs.mood != null) old.needs.mood.thoughts.memories.TryGainMemory(t);
            MoteMaker.ThrowText((cutter != null ? cutter : old).DrawPos, Map, "*the old blade*", new Color(0.6f, 0.78f, 1f), 4f);
            string by = cutter != null ? cutter.LabelShort + " took it down and cut the sloes with it" + (notches > 0 ? ", whose " + notches + " notches are more than anyone's" : "")
                : "the host took it down and cut the sloes with it in " + (name != null ? name + "'s name, since the most notches are theirs and they were not there" : "the name of every thorn-cutter before them");
            Messages.Message("The first glow cup of winter at " + Label + " has been cut with the old blade, one last time: " + by + ", and hung it back across the frames. The cup went out on the house to " + old.LabelShort + (old == diner && !Regulars.Is(old) ? ", since there was no older regular at the bar" : ", the oldest regular at the bar") + (w.bladeCups > 1 ? ". That is " + w.bladeCups + " winters of it." : "."),
                new LookTargets(old), MessageTypeDefOf.PositiveEvent, false);
        }

        // a glow-cup diner watches the holder cut the sloes with the old knife and counts the notches
        string KnifeNotchesSeen(Pawn diner)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.knifeHolder < 0 || w.knifeNotches <= 0 || !Spawned) return "";
            Pawn holder = null;
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                if (p.thingIDNumber == w.knifeHolder) { holder = p; break; }
            if (holder == null || holder == diner || !AtBar(holder, diner)) return "";
            thornTip += Mathf.Min(NotchTipMax, NotchTip * w.knifeNotches);
            if (diner.needs != null && diner.needs.joy != null) diner.needs.joy.CurLevel = Mathf.Min(1f, diner.needs.joy.CurLevel + Mathf.Min(NotchJoyMax, NotchJoy * w.knifeNotches));
            MoteMaker.ThrowText(holder.DrawPos, Map, "*" + w.knifeNotches + " notches*", new Color(0.6f, 0.78f, 1f), 3f);
            return ", and watched " + holder.LabelShort + " cut the sloes for the syrup with the old knife, and counted the " + w.knifeNotches + " notch" + (w.knifeNotches == 1 ? "" : "es") + " in its handle, and sat over the cup a good while longer";
        }

        static string Names(List<string> names)
        {
            if (names.Count == 1) return names[0];
            return string.Join(", ", names.GetRange(0, names.Count - 1).ToArray()) + " and " + names[names.Count - 1];
        }

        // a glow-cup diner asks whose names are on the frame
        string FrameStory(ref float stars)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || !w.glovesFramed || w.framedNames.Count == 0) return "";
            bool lit = false;
            try { lit = FramesLit(w); }      // THE SECOND FRAME (backlog 389)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the second frame: " + e, 81241499); }
            if (!Rand.Chance(1f / (lit ? LitFrameOdds : FrameOdds))) return "";
            stars = Mathf.Min(5f, stars + FrameStars);
            if (w.bladeHung)      // THE BLADE OUTLIVES THEM ALL (backlog 398): the old blade hung bare across the frames
            {
                stars = Mathf.Min(5f, stars + HandleStars * 2f);
                if (w.stoneHung)      // THE WHETSTONE'S TURN (backlog 401): the cracked stone under the blade
                {
                    stars = Mathf.Min(5f, stars + StoneStars);
                    if (w.halfA != null)      // THE STONE'S TWO HALVES (backlog 404)
                        return ", and asked about the thin old blade hung bare across the frames over the syrup, and the place under it where " + w.halfA + " and " + w.halfB + " set the two halves of the cracked whetstone together every winter, and the " + w.knifeHandles + " notched handles beside the gloves, and whose names were burnt into the frames, and heard about the thorn and the gloves and the knife and the stone";
                    return ", and asked about the thin old blade hung bare across the frames over the syrup, and the cracked whetstone under it that wore it thin, and the " + w.knifeHandles + " notched handles beside the gloves, and whose names were burnt into the frames, and heard about the thorn and the gloves and the knife and the stone";
                }
                return ", and asked about the thin old blade hung bare across the frames over the syrup, and the " + w.knifeHandles + " notched handles beside the gloves, and whose names were burnt into the frames, and heard about the thorn and the gloves and the knife that outlived them";
            }
            if (w.knifeHandles > 0)      // THE KNIFE'S NOTCHES (backlog 395): an old handle in the frame beside the gloves
            {
                stars = Mathf.Min(5f, stars + HandleStars);
                return ", and asked whose names were burnt into the frame" + (w.glovesFramed2 ? "s" : "") + " over the syrup, and about the old knife handle" + (w.knifeHandles > 1 ? "s" : "") + " beside the gloves, notched end to end, and heard about the thorn and the gloves and the knife";
            }
            if (w.glovesFramed2) return lit ? ", and asked about the glow cup burning on the shelf between the two frames over the syrup, and whose names were burnt into them, and heard about the thorn and the gloves" : ", and asked whose names were burnt into the two frames over the syrup, and heard about the thorn and the gloves";
            return ", and asked whose names were burnt into the frame over the syrup, and heard about the thorn and the gloves";
        }

        // an apprentice not on the frame, poured their cup under it
        void FrameMemoryFor(Pawn a)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || !w.glovesFramed || a == null || w.framedNames.Contains(a.LabelShort) || w.framedNames2.Contains(a.LabelShort)) return;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(FrameMemory);
            if (t != null && a.needs != null && a.needs.mood != null) a.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        bool AtBar(Pawn p, Pawn diner)
        {
            if (p == diner) return true;
            return p.Spawned && p.Map == Map && !p.Dead && !p.Downed && p.Awake() && p.Position.InHorDistOf(Position, ThornCutterNear);
        }

        // THE WHETSTONE'S TURN (backlog 401)
        public const int WhetSkill = 12, HoneDays = 15, HoneCrack = 3;
        public const float StoneStars = 0.05f;
        public const string WhetMemory = "OS_PitWhetstone";

        static Pawn Keeper(BarWorld w)
        {
            if (w.whetKeeper < 0) return null;
            foreach (Pawn p in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                if (p.thingIDNumber == w.whetKeeper) return p;
            return null;
        }

        // the name with the most notches, at the bar on a glow-cup night with the craft for it, asks for the old stone
        void WhetstoneAsked(Pawn diner)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || !w.bladeHung || w.stoneHung || !Spawned || !GlowHour()) return;
            if (w.whetKeeper >= 0 && Keeper(w) != null) return;
            string name = NotchLeader(w);
            if (name == null) return;
            Pawn who = null;
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                if (p.LabelShort == name && AtBar(p, diner)) { who = p; break; }
            if (who == null || who.skills == null) return;
            SkillRecord craft = who.skills.GetSkill(SkillDefOf.Crafting);
            if (craft == null || craft.TotallyDisabled || craft.Level < WhetSkill) return;
            bool again = w.whetKeeper >= 0;
            w.whetKeeper = who.thingIDNumber;
            w.whetName = who.LabelShort;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(WhetMemory);
            if (t != null && who.needs != null && who.needs.mood != null) who.needs.mood.thoughts.memories.TryGainMemory(t);
            MoteMaker.ThrowText(who.DrawPos, Map, "*the whetstone*", new Color(0.75f, 0.8f, 0.9f), 4f);
            string now = "";
            if (w.knifeHolder >= 0) now = Honed(w, null);
            Messages.Message(who.LabelShort + (again ? " has asked the host for the whetstone, since the one who kept it is gone," : " asked the host tonight for the whetstone under the counter, the one that wore the old blade thin as a leaf,") + " and the host fished it out and gave it to them across the bar. From now on, whenever the old pruning knife changes hands, " + who.LabelShort + " will hone it on the stone first, and for " + HoneDays + " days after, it will lose no sloes on the thorn at all." + now,
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // the keeper hones the knife before it is handed over; returns a sentence for the message
        string Honed(BarWorld w, Pawn to)
        {
            if (w.stoneHung || w.whetKeeper < 0) return "";
            Pawn k = Keeper(w);
            if (k == null) return "";
            w.hones++;
            w.honedUntil = Find.TickManager.TicksGame + HoneDays * GenDate.TicksPerDay;
            string s = to == null ? " " + k.LabelShort + " honed the knife there and then, while " + w.knifeName + " waited." : " Before it changed hands " + k.LabelShort + " honed it on the old whetstone, slow and even, and tested the edge on a hair.";
            if (w.hones >= HoneCrack)
            {
                w.stoneHung = true;
                string holder = to != null ? to.LabelShort : w.knifeName;
                if (holder != null && holder != k.LabelShort)      // THE STONE'S TWO HALVES (backlog 404)
                {
                    w.halfA = k.LabelShort; w.halfB = holder;
                    s += " On the last stroke the stone cracked clean across, worn through at last after all those blades. The host gave one half to " + k.LabelShort + ", who kept it, and the other to " + holder + ", who held the knife that night; the first winter night they are both at the bar, they are to set the halves together under the old blade.";
                }
                else
                    s += " On the last stroke the stone cracked clean across, worn through at last after all those blades; the host has put the two halves up on the shelf under the old blade, where they belong.";
                MoteMaker.ThrowText(DrawPos + new Vector3(0f, 0f, 1f), Map, "*the stone cracks*", new Color(0.75f, 0.8f, 0.9f), 4f);
            }
            return s;
        }

        // THE STONE'S TWO HALVES (backlog 404): the first winter night both halves are at the bar, the stone is mended for a night
        public const string MendedMemory = "OS_PitStoneMended";
        void StoneMended(Pawn diner)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.halfA == null || !Spawned || !GlowHour() || BarProgress.SeasonIndex(Map) != 3) return;
            int year = GenLocalDate.Year(Map);
            if (w.mendedYear == year) return;
            Pawn a = null, b = null;
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
            {
                if (!AtBar(p, diner)) continue;
                if (p.LabelShort == w.halfA) a = p;
                else if (p.LabelShort == w.halfB) b = p;
            }
            if (a == null || b == null) return;
            w.mendedYear = year;
            w.mendedNight = GlowNight();
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(MendedMemory);
            foreach (Pawn p in new Pawn[] { a, b })
                if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
            MoteMaker.ThrowText(DrawPos + new Vector3(0f, 0f, 1f), Map, "*the stone mended*", new Color(0.75f, 0.8f, 0.9f), 4f);
            string heirs = "";
            try { heirs = HeirsCup(a, b); }      // THE HALVES FOR THE GRANDCHILDREN (backlog 407)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the halves for the grandchildren: " + e, 81241685); }
            Messages.Message("It is a winter night at " + Label + " and " + a.LabelShort + " and " + b.LabelShort + " are both at the bar, so each took out their half of the cracked whetstone and they set the two together on the counter under the old blade, where the crack all but vanished. Tonight every glow cup is cut on the mended stone, in their honour, and the edge is so true that each one spares a jar of glow." + heirs,
                new LookTargets(a), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE HALVES FOR THE GRANDCHILDREN (backlog 407): a dead keeper's half goes to the child they were fondest of
        public const string FirstCupMemory = "OS_PitFirstCupOnTheStone";
        public const float FirstCupJoy = 0.2f;
        static int heirCheckedDay = -1;
        void HalfInherited()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.halfA == null || w.halfB == null || !Spawned) return;
            int day = GenDate.DaysPassed;
            if (day == heirCheckedDay) return;
            heirCheckedDay = day;
            Pawn deadA = null, deadB = null;
            foreach (Pawn x in PawnsFinder.AllMapsWorldAndTemporary_AliveOrDead)
            {
                if (x == null || !x.Dead || x.RaceProps == null || !x.RaceProps.Humanlike) continue;
                if (x.LabelShort == w.halfA) deadA = x;
                else if (x.LabelShort == w.halfB) deadB = x;
            }
            if (deadA == null && deadB == null) return;
            // only a keeper who is not still alive somewhere (two pawns can share a short name)
            foreach (Pawn x in PawnsFinder.AllMapsWorldAndTemporary_AliveOrDead)
            {
                if (x == null || x.Dead) continue;
                if (deadA != null && x.LabelShort == w.halfA) deadA = null;
                if (deadB != null && x.LabelShort == w.halfB) deadB = null;
            }
            Pawn dead = deadA ?? deadB;
            if (dead == null) return;
            string other = dead == deadA ? w.halfB : w.halfA;
            Pawn child = null; int best = int.MinValue;
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
            {
                if (p.DevelopmentalStage != DevelopmentalStage.Child || p.LabelShort == other) continue;
                int o = 0;
                try { if (dead.relations != null) o = dead.relations.OpinionOf(p); }
                catch (Exception) { o = 0; }
                if (child == null || o > best) { child = p; best = o; }
            }
            if (child == null) return;
            string was = dead.LabelShort;
            if (dead == deadA) w.halfA = child.LabelShort; else w.halfB = child.LabelShort;
            w.halfHeir = child.LabelShort;
            w.halfHeirOf = was;
            w.mendedYear = -1;
            MoteMaker.ThrowText(child.DrawPos, Map, "*the half*", new Color(0.75f, 0.8f, 0.9f), 4f);
            Messages.Message(was + " kept one half of the cracked whetstone from under the old blade at " + Label + ", and " + was + " is gone. The host found it among their things, wrapped in a cloth, and has given it to " + child.LabelShort + ", the child at the bar " + was + " was fondest of. The next winter night " + child.LabelShort + " and " + other + " are both at the bar, they are to set the two halves together, the way " + was + " used to.",
                new LookTargets(child), MessageTypeDefOf.PositiveEvent, false);
        }

        // the night the heir first sets their half: the first glow cup cut on the mended stone is theirs, on the house
        string HeirsCup(Pawn a, Pawn b)
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.halfHeir == null) return "";
            Pawn heir = a.LabelShort == w.halfHeir ? a : (b.LabelShort == w.halfHeir ? b : null);
            if (heir == null) return "";
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(FirstCupMemory);
            if (t != null && heir.needs != null && heir.needs.mood != null) heir.needs.mood.thoughts.memories.TryGainMemory(t);
            if (heir.needs != null && heir.needs.joy != null) heir.needs.joy.CurLevel = Mathf.Min(1f, heir.needs.joy.CurLevel + FirstCupJoy);
            string of = w.halfHeirOf ?? "the one before them";
            w.halfHeir = null;
            return " It was " + heir.LabelShort + "'s first time, with " + of + "'s half, and the host cut the first glow cup of the night on the mended stone for them, on the house, with a little sugar on top, the way " + of + " used to take it.";
        }

        // a glow cup tonight, cut on the mended stone: it spares its jar
        bool CutOnMended()
        {
            BarWorld w = BarWorld.Get;
            if (w == null || w.halfA == null || w.mendedNight < 0 || !Spawned || w.mendedNight != GlowNight()) return false;
            w.mendedCups++;
            return true;
        }

        string WhetPane(BarWorld w)
        {
            if (w.stoneHung && w.halfA != null)
                return " The cracked whetstone's halves are kept by " + w.halfA + " and " + w.halfB + (w.halfHeir != null && w.halfHeirOf != null ? " (" + w.halfHeir + " has " + w.halfHeirOf + "'s)" : "") + "; the first winter night both are at the bar they set them together under the blade, and every glow cup that night is cut on it and spares a jar of glow" + (w.mendedYear == (Spawned ? GenLocalDate.Year(Map) : -2) ? " (mended this winter)" : "") + (w.mendedCups > 0 ? ", " + w.mendedCups + " cut on it" : "") + ".";
            if (w.stoneHung) return " The cracked whetstone sits under it" + (w.whetName != null ? " (kept by " + w.whetName + ", " + w.hones + " blades honed)" : "") + ".";
            if (w.whetKeeper >= 0) return " " + w.whetName + " keeps the whetstone (" + w.hones + " of " + HoneCrack + " honings before it cracks)" + (w.honedUntil > Find.TickManager.TicksGame ? "; the knife has a fresh edge" : "") + ".";
            return " The whetstone is under the counter, for the most notches and Crafting " + WhetSkill + ".";
        }

        string BladePane(BarWorld w)
        {
            if (!w.bladeHung) return w.knifeHandles > 0 ? " The blade is retired when the " + Ordinal(BladeHandles) + " handle is framed." : "";
            string name = NotchLeader(w);
            return " The old blade hangs across the frames; the first glow cup of winter is cut with it" + (name != null ? " (most notches: " + name + ")" : "") + (w.bladeYear == (Spawned ? GenLocalDate.Year(Map) : -2) ? ", poured this winter" : "") + (w.bladeCups > 0 ? ", " + w.bladeCups + " poured" : "") + "." + WhetPane(w);
        }

        void ThornCutterPane(StringBuilder sb)
        {
            Pawn a = Spawned ? BarThornCutter.Apprentice(Map) : null;
            if (a == null && thornCups == 0) return;
            sb.AppendLine((a != null ? "The thorn-cutter's apprentice: " + a.LabelShort + " (" + BarThornCutter.CutsOf(a) + " moon thorns cut). " + (thornNight == GlowNight() ? "Tonight's cup poured." : "Tonight's cup not poured yet.") : "No thorn-cutter's apprentice here.")
                + (thornCups > 0 ? " Cups on the house: " + thornCups + "." : ""));
            BarWorld w = BarWorld.Get;
            if (w != null && (w.knifeHolder >= 0 || w.toastRun > 0))      // THE THORN-CUTTER'S KNIFE (backlog 392)
                sb.AppendLine(w.knifeHolder >= 0 ? "The old pruning knife: " + w.knifeName + " has it" + (w.knifeHanded > 0 ? " (handed on " + w.knifeHanded + " times)" : "") + "." + (w.knifeNotches > 0 ? " " + w.knifeNotches + " of " + NotchRoom + " notches cut in its handle (+" + Mathf.Min(NotchTipMax, NotchTip * w.knifeNotches).ToString("0.00") + " tip to a glow-cup diner who sees it used)." : "") + (w.knifeHandles > 0 ? " Old handles framed beside the gloves: " + w.knifeHandles + "." : "") + BladePane(w)
                    : "The old pruning knife hangs behind the bar" + (w.toastName != null && w.toastRun > 0 ? "; the winter toast has gone to " + w.toastName + " " + w.toastRun + " winter" + (w.toastRun == 1 ? "" : "s") + " running (" + KnifeAfter + " to earn it)" : "") + ".");
            if (w != null && (w.glovesHung || w.glovesGiven > 0))
                sb.AppendLine((w.glovesHung ? "The old apprentice's torn gloves hang by the glow syrup (+" + GlovesPrice.ToString("0") + " silver a glow cup) until they are handed on." : "No gloves hang by the syrup.")
                    + (w.glovesGiven > 0 ? " Pairs handed on: " + w.glovesGiven + "." : "")
                    + (w.glovesFramed && w.framedNames.Count > 0 ? " Over the syrup, the framed gloves of " + Names(w.framedNames) + (w.glovesFramed2 && w.framedNames2.Count > 0 ? ", and beside them the framed gloves of " + Names(w.framedNames2) + ", a glow cup lit between them " + (w.framesLitNight == GlowNight() ? "tonight" : "each night (one jar)") : "") + " (+" + FrameStars.ToString("0.0#") + " stars, one glow cup in " + (w.glovesFramed2 && w.framesLitNight == GlowNight() ? LitFrameOdds : FrameOdds) + ")." : "")
                    + (w.glovesFramed2 ? (w.thornToastYear == (Spawned ? GenLocalDate.Year(Map) : -2) ? " The winter toast to the thorn-cutter has been drunk this year." : " The bar toasts the thorn-cutter on the first night of winter.") : ""));
        }
    }
}
