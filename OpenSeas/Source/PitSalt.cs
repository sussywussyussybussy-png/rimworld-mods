// THE SALT CATHEDRAL (round 610), a stratum below the unbottom: a nave cut out of a mountain of rock salt, its pillars
// lit from inside, some of them worn into the shapes of people looking back. Every 250 ticks on a cesspit layer, from
// PitHunt:
//  - NOTHING ROTS HERE. Anything that would rot (a corpse, a catch, a meal) lying on the layer keeps: its rot is held
//    where it was when it came down.
//  - CATHEDRAL SALT. A diver standing at a salt pillar (within a step) chips at it, one chance in six every few seconds,
//    and brings away a handful of cathedral salt (OS_PitSalt), once a pillar. At the sushi bar a pinch goes over a plate
//    with no roe on it, a quarter-star better (PitFeast.Caviar).
//  - LIGHT THROUGH THE SALT. From eleven to one, divers who can see a pillar are glad of it (+5).
//  - THE PILLARS THAT WERE PEOPLE (round 611). A diver who stays by the same pillar a while (ten looks, about forty
//    seconds) hears it: a voice in the salt, one of the old town's divers, who says who they were and how they came to
//    be standing here (Voices). Each pillar speaks once. What it says is the next piece of what the cesspit remembers
//    (PitHistory.Learn), and the diver is shaken by it (-2) or not, as they are.
//  - SALT-BAKED (round 612): a dish at the pit sushi counter: any creature of the cesspit, baked whole in a crust of
//    cathedral salt, cracked open at the table (+4 for whoever eats it).
// What it remembers is kept with the layer (PitMapMemory: the pillars already chipped, and heard). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSalt
    {
        public const string Key = "Salt", Pillar = "OS_PitFeature_SaltPillar", Salt = "OS_PitSalt";
        public const float ChipChance = 1f / 6f, Light = 6f;
        // SALT-BAKED (round 612): a dish at the pit sushi counter, any cesspit creature baked whole in cathedral salt. Its
        // bill is open to every creature (PitImagine's general-dish filler fills its first filter). Whoever eats it has
        // the crust cracked at the table, and is glad of it (PitFeast.Ate -> Cracked).
        public const string BakeRecipe = "OS_PitSaltBake_Make", Baked = "OS_PitSaltBaked";

        public static void Cracked(Pawn p, Thing eaten)
        {
            if (p == null || eaten == null || eaten.def.defName != Baked) return;
            PitThoughts.Give(p, "OS_PitThought_SaltCracked");
        }

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            Keep(map);
            ThingDef pillarDef = DefDatabase<ThingDef>.GetNamedSilentFail(Pillar);
            if (pillarDef == null) return;
            List<Thing> pillars = map.listerThings.ThingsOfDef(pillarDef);
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            ThingDef saltDef = DefDatabase<ThingDef>.GetNamedSilentFail(Salt);
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.Downed || p.InMentalState || saltDef == null) continue;
                for (int i = 0; i < pillars.Count; i++)
                {
                    Thing s = pillars[i];
                    if (mem.chipped.Contains(s.thingIDNumber) || !s.Position.InHorDistOf(p.Position, 1.5f)) continue;
                    if (!Rand.Chance(ChipChance)) break;
                    mem.chipped.Add(s.thingIDNumber);
                    Thing salt = ThingMaker.MakeThing(saltDef);
                    salt.stackCount = Rand.RangeInclusive(4, 9);
                    if (GenPlace.TryPlaceThing(salt, p.Position, map, ThingPlaceMode.Near))
                        Messages.Message(p.LabelShort + " chips at a salt pillar and brings away a handful of cathedral salt, rose and white." + (mem.chipped.Count == 1 ? " Close to, the pillar has a face." : ""), new LookTargets(salt), MessageTypeDefOf.PositiveEvent, false);
                    break;
                }
            }
            try { Listen(map, pillars, ours, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the salt pillars' voices: " + e, 81224004); }
            int hour = GenLocalDate.HourOfDay(PitBiomes.Clock() ?? map);
            if (hour >= 11 && hour < 13)
                for (int i = 0; i < pillars.Count; i++) PitThoughts.Near(map, pillars[i].Position, Light, "OS_PitThought_SaltLight");
        }

        public const int Hear = 10;
        // who has been standing by which pillar, and for how many looks: not saved, a load starts the listening again
        static readonly Dictionary<int, KeyValuePair<int, int>> listening = new Dictionary<int, KeyValuePair<int, int>>();

        public static readonly string[] Voices =
        {
            "My name was Ysolde Marr. I dived for the town nineteen years and I was never afraid of the water. On the last dive I heard the bells ring behind me, and I looked back.",
            "I was Tamsin Odd, the bell-ringer's girl. I came down to fetch my father up. I found his chain and I followed it, and when I looked back up it, it went on for ever.",
            "Hob Veller. I carried the books down for the library, a crate at a time. On the last trip I heard one of them reading itself aloud behind me. I looked back.",
            "I was a fishmonger. I never dived. I came down once, to see where it all came from, and a diver told me not to look back, and I laughed.",
            "My name is gone. The salt had it first. I remember the town on the hill and the well, and I remember that I wanted to see the bottom, and that there isn't one.",
            "Corra Fenn. I was the last diver the town sent down, the night it left. I was to see if the water would spill. I looked back to tell them it would not, and they had already gone.",
            "I was a child. I fell. Everybody thinks the cesspit took me. It didn't; I walked. It is very beautiful down here. I only looked back once, for my mother.",
            "Abel Thorne, diver, of the square. I found the egg orchard, and the one who tends it. It turned round. I was not looking back, that time. I was looking at it.",
            "I was nobody's diver. I came down on my own to steal the fish. I filled my bag and I heard my name called behind me, in my own voice, and I looked back.",
            "Nell Asker. I tasted the salt off this floor, and it was so good that I stayed to taste it again, and again, and I am still tasting it.",
            "We were two. Wil and Wenna Draye, brother and sister. Wenna is the pillar beside me. Ask her which of us looked back first. She says it was me.",
            "I dived for the town in the dry summer. I am the one who saw the open eye, and I am the one who told them, and they did not believe me. I looked back at them. That is all.",
        };

        static void Listen(Map map, List<Thing> pillars, IReadOnlyList<Pawn> ours, PitMapMemory mem)
        {
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                Thing at = null;
                for (int i = 0; i < pillars.Count; i++)
                    if (!mem.heard.Contains(pillars[i].thingIDNumber) && pillars[i].Position.InHorDistOf(p.Position, 1.5f)) { at = pillars[i]; break; }
                if (at == null || p.Downed) { listening.Remove(p.thingIDNumber); continue; }
                KeyValuePair<int, int> was;
                int n = listening.TryGetValue(p.thingIDNumber, out was) && was.Key == at.thingIDNumber ? was.Value + 1 : 1;
                if (n < Hear) { listening[p.thingIDNumber] = new KeyValuePair<int, int>(at.thingIDNumber, n); continue; }
                listening.Remove(p.thingIDNumber);
                mem.heard.Add(at.thingIDNumber);
                PitLog log = PitLog.Get;
                int k = log == null ? Rand.Range(0, Voices.Length) : log.voices++;
                string voice = Voices[k % Voices.Length];
                Find.LetterStack.ReceiveLetter("A voice in the salt",
                    p.LabelShort + " has stood by one of the salt cathedral's pillars long enough to hear it. The voice comes through the salt, slow and dry, from about the height of a person's mouth:\n\n\"" + voice + "\"\n\nIt does not say anything else.",
                    LetterDefOf.NeutralEvent, new LookTargets(at));
                if (p.story == null || p.story.traits == null || !p.story.traits.HasTrait(TraitDefOf.Psychopath)) PitThoughts.Give(p, "OS_PitThought_SaltVoice");
                try { PitHistory.Learn(p, "heard from a salt pillar"); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the salt pillars' history: " + e, 81224005); }
            }
        }

        // nothing rots: each rottable thing loses the rot it gained since the last look (a rare tick, 250 ticks)
        static void Keep(Map map)
        {
            List<Thing> all = map.listerThings.ThingsInGroup(ThingRequestGroup.HaulableEver);
            for (int i = 0; i < all.Count; i++)
            {
                ThingWithComps t = all[i] as ThingWithComps;
                if (t == null) continue;
                CompRottable rot = t.GetComp<CompRottable>();
                if (rot != null && rot.RotProgress > 0f) rot.RotProgress = Mathf.Max(0f, rot.RotProgress - 250f);
            }
        }
    }
}
