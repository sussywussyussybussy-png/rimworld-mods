// THE STRATUM'S NEW LIFE, XXV (sea-life variety round, 13 Dec). One creature more by day for four places that had
// three by day (see PitStratumLife.cs, II to XXIV, for the first ninety-six), each with a use of its own to a diver.
// Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE MIDSHIPMAN (the field of bells, by day): a toadfish with rows of lights down its belly like the buttons on a
//    uniform, that hums, all day, a drone you feel in your teeth; in the field of bells the bells take it up and hum
//    with it. A diver within five cells hears the whole field hum (OS_PitThought_HummingBells, +3, a day), "*the bells
//    hum*". Once a day to each diver. The first time, a message.
//  - THE SEA MOUSE (the lost property office, by day): a fat bristle worm furred grey like a lost mitten, its sides
//    shining green and gold, that lies among the gloves on the shelves and is taken for one until it moves. A diver
//    within five cells picks it up for a mitten (joy +MouseJoy), "*a mitten moved*". Once a quarter of a day to each
//    diver. The first time, a message.
//  - THE FLASHLIGHT FISH (the drowned theatre, by day): a small dark fish with a lamp under each eye it shutters on and
//    off, that has taken over the spotlights: wherever a diver walks on the stage, it follows them with the light. A
//    diver within five cells stands in the spotlight and says a line or two (Social +FlashXp), "*in the spotlight*".
//    Once a quarter of a day to each diver. The first time, a message.
//  - THE WENTLETRAP (the drowned clockworks, by day): a white snail whose tall shell winds up in a spiral of ribs so
//    even it might have been turned on a lathe, living among the mainsprings. A diver within five cells turns it over
//    and sees how it was wound (Crafting +WentleXp), "*wound true*". Once a quarter of a day to each diver. The first
//    time, a message.
//
// ErrorOnce 81241263 (81241264 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXV
    {
        public const string Midship = "Fish_Pit_Midshipman", Mouse = "Fish_Pit_SeaMouse", Flash = "Fish_Pit_FlashlightFish", Wentle = "Fish_Pit_Wentletrap";
        public const string HumThought = "OS_PitThought_HummingBells";
        public const float Reach = 5f, MouseJoy = 0.12f, FlashXp = 150f, WentleXp = 150f;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool midTold, mouseTold, flashTold, wentleTold;
        static Map last;

        static readonly Color Brass = new Color(1f, 0.85f, 0.5f), Fur = new Color(0.75f, 0.95f, 0.7f), Spot = new Color(1f, 1f, 0.8f), Shell = new Color(0.95f, 0.95f, 0.9f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); midTold = mouseTold = flashTold = wentleTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                if (!Mine(f.Fish.defName)) continue;
                if (mine == null) mine = new List<FishPawn>();
                mine.Add(f);
            }
            if (mine == null) return;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < mine.Count; i++)
            {
                FishPawn f = mine[i];
                if (!f.Spawned || f.Dead || f.Downed || (f.stances != null && f.stances.stunner != null && f.stances.stunner.Stunned)) continue;
                string d = f.Fish.defName;
                try
                {
                    int at;
                    if (rest.TryGetValue(f.thingIDNumber, out at) && now < at) continue;
                    if (d == Flash) Taught(f, divers, now, 2, SkillDefOf.Social, FlashXp, "*in the spotlight*", Spot, ref flashTold, "Wherever {0} walked on the drowned theatre's stage a light followed them, a round white spot, and when they turned to see where it came from there was a little dark fish up in the wings with a lamp under each eye, shuttering them on and off: a flashlight fish, working the spotlights for a house of empty red seats. {0} stood in the light, and since it seemed to be expected, said a line or two out to the dark. They have been saying them better since.");
                    else if (d == Wentle) Taught(f, divers, now, 3, SkillDefOf.Crafting, WentleXp, "*wound true*", Shell, ref wentleTold, "Among the mainsprings of the drowned clockworks {0} picked up what they took for a little turned part, white and tall and spiralled; and it was a snail, a wentletrap, its shell wound up in ribs so even, turn after turn, that it might have been made on a lathe by the clockmaker who made all the rest. {0} turned it over in their fingers a long time, and has been trying to make things as true since.");
                    else if (d == Mouse) Mitten(f, divers, now);
                    else Hum(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXV (" + d + "): " + e, 81241263); }
            }
        }

        static bool Mine(string d) { return d == Midship || d == Mouse || d == Flash || d == Wentle; }

        static bool Diver(Pawn p)
        {
            return p != null && !p.Dead && !p.Downed && p.Spawned && p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike && p.health != null;
        }

        static bool Recently(Pawn p, int kind, int now, int within)
        {
            int at;
            return helped.TryGetValue(p.thingIDNumber * 8 + kind, out at) && now - at < within;
        }
        static void Served(Pawn p, int kind, int now) { helped[p.thingIDNumber * 8 + kind] = now; }

        static void Told(ref bool told, string text, Pawn p)
        {
            if (told) return;
            told = true;
            Messages.Message(text, new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the flashlight fish, the wentletrap: something learnt
        static void Taught(FishPawn f, List<Pawn> divers, int now, int kind, SkillDef skill, float xp, string mote, Color col, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(skill);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(xp, true);
                Served(p, kind, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the sea mouse: a mitten moved
        static void Mitten(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.joy == null) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + MouseJoy);
                Served(p, 1, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*a mitten moved*", Fur, 3f);
                Told(ref mouseTold, p.LabelShort + " picked a grey mitten off a shelf of the lost property office, furred and soft, with a brown paper tag beside it, and the mitten moved in their hand. A sea mouse: a fat worm under a coat of grey felt, and along its sides bristles that shone green and gold like a beetle's back when it turned. " + p.LabelShort + " put it back among the gloves, laughing, and it lay still again and was a mitten.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the midshipman: the bells hum
        static void Hum(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(HumThought);
            if (t == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerDay)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Served(p, 4, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*the bells hum*", Brass, 3f);
                Told(ref midTold, "There was a drone in the field of bells that " + p.LabelShort + " felt in their teeth before they heard it: a toadfish under the lip of a bell, with rows of little lights down its belly like the buttons of a uniform, humming, a midshipman. And the bell over it had taken up the note and was humming too, and the bell beside that, until the whole field of bells was humming in the dark round " + p.LabelShort + " like an organ. It went on for a long time.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
