// THE SEA'S POST OFFICE (round 690), a stratum below the unbottom. A long dim hall with a counter and brass grilles,
// scales for parcels, and racks of pigeonholes to the ceiling (OS_PitFeature_Pigeonholes), stuffed with every letter
// anyone ever wrote to someone the sea had taken. By day stampfish stick themselves to letters, franking crabs thump
// their claws on everything they pass, and envelope rays lie folded on the linoleum; at night sealing-wax eels seal
// the open letters, inkwell snails write on the desks, and the dead-letter shark guards what could not be delivered and
// hunts divers (the night roster). The rare visitor is the postmaster, a vast old turtle who sorts the post.
// Every 250 ticks on a cesspit layer, from PitHunt:
//  - SORTING THE POST. By day, a diver who stays by a rack of pigeonholes (within a step and a half) two looks running
//    (PitMapMemory.sorting) finds a letter that can still be read (OS_PitDrownedLetter: one of Letters, kept on it by
//    CompPitLetter, its label the first words). One letter from each rack a dive (sortedHoles), three a dive at most.
//    At home any colonist can read it once (the readers are kept): "read a letter to the drowned" (+1). By night the
//    hall is too dark to read the addresses (a message the first time, toldPost).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    // a letter to the drowned (round 690): which one it is, and who has read it
    public class CompPitLetter : ThingComp
    {
        public int which = -1;
        public List<int> readers = new List<int>();

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref which, "osLetter", -1);
            Scribe_Collections.Look(ref readers, "osLetterReaders", LookMode.Value);
            if (readers == null) readers = new List<int>();
        }

        public string Text { get { return which >= 0 && which < PitPost.Letters.Length ? PitPost.Letters[which] : null; } }

        public override string TransformLabel(string label)
        {
            string t = Text;
            if (t == null) return label;
            int cut = t.IndexOf(',');
            return label + " (\"" + (cut > 0 && cut < 24 ? t.Substring(0, cut) : t.Substring(0, Math.Min(18, t.Length)) + "...") + "\")";
        }

        public override string CompInspectStringExtra()
        {
            string t = Text;
            return t == null ? null : "\"" + t + "\"";
        }
    }

    public class CompProperties_PitLetter : CompProperties { public CompProperties_PitLetter() { compClass = typeof(CompPitLetter); } }

    public class CompUseEffect_PitLetter : CompUseEffect
    {
        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            CompPitLetter c = parent.TryGetComp<CompPitLetter>();
            if (c != null && c.readers.Contains(p.thingIDNumber)) return "Has already read this letter.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                CompPitLetter c = parent.TryGetComp<CompPitLetter>();
                if (c != null) c.readers.Add(usedBy.thingIDNumber);
                PitThoughts.Give(usedBy, "OS_PitThought_DrownedLetter");
                string t = c != null ? c.Text : null;
                Messages.Message(usedBy.LabelShort + " has read a letter to the drowned" + (t != null ? ": \"" + t + "\"" : "."), new LookTargets(usedBy), MessageTypeDefOf.NeutralEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reading a letter to the drowned: " + e, 81224080); }
        }
    }

    public static class PitPost
    {
        public const string Key = "Post", HolesDef = "OS_PitFeature_Pigeonholes", LetterDef = "OS_PitDrownedLetter";
        public const float Reach = 1.9f;
        public const int Looks = 2, PerDive = 3;

        public static readonly string[] Letters =
        {
            "Dear Tom, the roof is fixed and the goat had twins. I keep your boots by the door. Love, Mags",
            "Pa, I got the job at the mill. You said I would. I wish you'd been right in person. Your Jen",
            "To whoever has my brother: he snores, he can't cook, and he's the best man I know. Please give him back",
            "Dear Ollie, I planted the apple seeds from your pocket. Two came up. I'm calling them Ollie and Also Ollie",
            "Mum, I'm not angry about the last thing I said. I hope you're not either. I'll say it better next time",
            "Captain, the crew are all home but you. We drank to you. Hal fell in the harbour. You'd have laughed",
            "Dear Sea, I know you didn't mean it. But I'd like him back when you're finished with him. Annie, aged 7",
            "Lew, it's been ten years and I still set two cups out some mornings. I've stopped minding. Ruth",
            "Dear Grandad, the dog still waits at the end of the jetty at four o'clock every day. So do I, sometimes",
            "To my wife, who swims better than me and still drowned, which I'm told is unfair. It is. All my love, Ben",
            "Sis, I finished the boat. She floats. I named her after you, so she'd better. Kit",
            "Dear Mr Abernathy, your library book is now 31 years overdue. The fine has been waived. We miss you",
            "Fen, the baby has your ears. I'm sorry about that. She'll grow into them, like you did. Love, Dee",
            "Dear Sam, there's a fish here that comes up to the harbour wall every evening. I've decided it's you",
            "Papa, they say you were brave at the end. I knew that already. Your Lise",
            "Whoever reads this: if you see a tall man with a red scarf down there, tell him I kept the scarf warm"
        };

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(HolesDef);
            if (def == null) return;
            List<Thing> holes = map.listerThings.ThingsOfDef(def);
            if (holes.Count == 0) return;
            bool night = PitBiomes.NightNow();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Thing rack = null;
                for (int i = 0; i < holes.Count; i++)
                    if (holes[i].Position.InHorDistOf(p.Position, Reach) && !mem.sortedHoles.Contains(holes[i].thingIDNumber)) { rack = holes[i]; break; }
                if (rack == null || mem.sortedHoles.Count >= PerDive) { mem.sorting.Remove(p.thingIDNumber); continue; }
                if (night)
                {
                    if (!mem.toldPost)
                    {
                        mem.toldPost = true;
                        Messages.Message(p.LabelShort + " has put a hand into the sea's post office's pigeonholes, which are full of letters, thousands of them. In the dark there is no reading the addresses. By day they could be sorted.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    continue;
                }
                int n;
                mem.sorting.TryGetValue(p.thingIDNumber, out n);
                mem.sorting[p.thingIDNumber] = ++n;
                if (n < Looks) { MoteMaker.ThrowText(rack.DrawPos, map, "*sorting*", 2f); continue; }
                mem.sorting.Remove(p.thingIDNumber);
                mem.sortedHoles.Add(rack.thingIDNumber);
                Letter(p, map);
            }
        }

        static void Letter(Pawn p, Map map)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LetterDef);
            if (def == null) return;
            Thing t = ThingMaker.MakeThing(def);
            CompPitLetter c = t.TryGetComp<CompPitLetter>();
            int which = Rand.Range(0, Letters.Length);
            if (c != null) c.which = which;
            GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(p.DrawPos, map, "*a letter*", 3f);
            Messages.Message(p.LabelShort + " has sorted through a rack of pigeonholes in the sea's post office and found a letter that can still be read: \"" + Letters[which] + "\"", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
