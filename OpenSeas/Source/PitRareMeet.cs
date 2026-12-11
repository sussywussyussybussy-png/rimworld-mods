// MEETING THE RARE VISITORS (round 1178). Some of the rare visitors (one dive in ten, PitBiomes) had nothing to do but
// be there. Now each in this table has a moment: the first time a diver comes within reach of it on a visit, a small
// thing happens, with a mote, a message and a thought of its own. Each 250 ticks from PitHunt; once a visit per
// creature kind and layer. More are added to the table round by round. Not saved. ErrorOnce 81224427. Not tested in
// the game. C# 5.
//  - the bloomback dugong (the drowned garden) lets the diver pick a flower off its back;
//  - the golden manta (the blazing reef) turns a slow loop over the diver, and the reef stops to watch;
//  - the snowball sunfish, a frosted manul (the ice grotto), glares down at the diver from a ledge and hisses;
//  - round 1179, the other nine: the phantom jelly drifts over without noticing; the brimstone hellbender soaks; the great
//    auk of the brine lake blinks; the sponge hermit's eyes come up; the paper argonaut is let past the kraken's garden;
//    the prism kingfisher flashes colours with no names; hallucigenia walks past (which end?); the moon hare grazes round
//    the diver's boots; the titanichthys swims over, jaw open.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitRareMeet
    {
        class Meet
        {
            public string fish, mote, message, thought;
            public float range;
            public Color colour;
            public Meet(string fish, float range, string mote, Color colour, string message, string thought)
            { this.fish = fish; this.range = range; this.mote = mote; this.colour = colour; this.message = message; this.thought = thought; }
        }

        // {0} is the diver
        static readonly Meet[] Meets =
        {
            new Meet("Fish_Pit_BloombackDugong", 2.5f, "a flower", new Color(1f, 0.75f, 0.85f),
                "The bloomback dugong has let {0} come right up to it, and pick a flower off its back. It went on grazing.", "OS_PitThought_DugongFlower"),
            new Meet("Fish_Pit_GoldenManta", 4f, "*a loop*", new Color(1f, 0.85f, 0.4f),
                "The golden manta has turned a slow loop right over {0}, all the way round, and every fish on the reef stopped to watch.", "OS_PitThought_MantaLoop"),
            new Meet("Fish_Pit_SnowballSunfish", 3f, "*hiss*", new Color(0.85f, 0.95f, 1f),
                "The snowball on the ledge over {0} has opened two yellow eyes, glared, and hissed. It is a cat. It is very cross.", "OS_PitThought_ManulGlare"),
            new Meet("Fish_Pit_PhantomJelly", 4f, "...", new Color(0.8f, 0.3f, 0.35f),
                "The phantom jelly has come up out of the pressing dark and drifted right over {0}, its four red curtains trailing past for a long, silent time. It did not notice them at all.", "OS_PitThought_PhantomPassed"),
            new Meet("Fish_Pit_BrimstoneHellbender", 3f, "*blub*", new Color(1f, 0.9f, 0.3f),
                "In the hottest of the sulphur springs a nostril has opened, then an eye: {0} has found the brimstone hellbender, soaking, perfectly content. The smell is beyond words.", "OS_PitThought_HellbenderSoak"),
            new Meet("Fish_Pit_PickledPlesiosaur", 3f, "*blink*", new Color(0.95f, 0.95f, 0.85f),
                "The great auk has come up out of the brine beside {0}, pale and salted through, and is looking at them, blinking, as if to ask what year it is.", "OS_PitThought_AukBlinked"),
            new Meet("Fish_Pit_SpongeHermit", 2f, "*eyes*", new Color(0.85f, 0.92f, 1f),
                "{0} reached out to touch one of the sponge cathedral's sponges, and two eyes on stalks came up out of it and looked at them: the sponge hermit.", "OS_PitThought_SpongeEyes"),
            new Meet("Fish_Pit_PaperArgonaut", 3f, "*hush*", new Color(1f, 1f, 0.95f),
                "The paper argonaut has crept past {0} in her shell as thin as paper, and every great tentacle in the kraken's garden curled aside to let her by, and let {0} by with her.", "OS_PitThought_ArgonautPassed"),
            new Meet("Fish_Pit_PrismCuttle", 4f, "*flash*", new Color(0.4f, 0.85f, 1f),
                "The prism kingfisher has dropped like a stone past {0} after a fish, and for a moment {0} saw colours that have no names.", "OS_PitThought_NamelessColours"),
            new Meet("Fish_Pit_Hallucigenia", 2.5f, "?", new Color(0.9f, 0.8f, 0.6f),
                "A hallucigenia has walked across the fossil bed in front of {0}, on all fourteen legs, and {0} still cannot say which end was its head.", "OS_PitThought_WhichEnd"),
            new Meet("Fish_Pit_MoonHare", 2.5f, "*munch*", new Color(0.85f, 0.85f, 0.9f),
                "The moon hare has hopped across the craters to {0}, slowly, and grazed the dust round their boots, and hopped on. It did not hurry.", "OS_PitThought_MoonHare"),
            new Meet("Fish_Pit_Titanichthys", 4f, "*gape*", new Color(0.95f, 0.75f, 0.4f),
                "The titanichthys has come down the amber trench with its great jaw hanging open and swum right over {0}. There are no teeth in it at all, and it was older than trees.", "OS_PitThought_TitanOver"),
        };

        static readonly HashSet<string> met = new HashSet<string>();     // map id / fish def

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null) continue;
                Meet m = Lookup(f.Fish.defName);
                if (m == null) continue;
                string key = map.uniqueID + "/" + m.fish;
                if (met.Contains(key)) continue;
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn p = ours[j];
                    if (p.Dead || p.Downed || !p.Awake() || !p.Position.InHorDistOf(f.Position, m.range)) continue;
                    met.Add(key);
                    MoteMaker.ThrowText(f.DrawPos, map, m.mote, m.colour, 3f);
                    Messages.Message(string.Format(m.message, p.LabelShort), new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
                    PitThoughts.Give(p, m.thought);
                    break;
                }
            }
        }

        static Meet Lookup(string defName)
        {
            for (int i = 0; i < Meets.Length; i++) if (Meets[i].fish == defName) return Meets[i];
            return null;
        }
    }
}
