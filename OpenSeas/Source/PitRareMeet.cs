// MEETING THE RARE VISITORS (round 1178). Some of the rare visitors (one dive in ten, PitBiomes) had nothing to do but
// be there. Now each in this table has a moment: the first time a diver comes within reach of it on a visit, a small
// thing happens, with a mote, a message and a thought of its own. Each 250 ticks from PitHunt; once a visit per
// creature kind and layer. More are added to the table round by round. Not saved. ErrorOnce 81224427. Not tested in
// the game. C# 5.
//  - the bloomback dugong (the drowned garden) lets the diver pick a flower off its back;
//  - the golden manta (the blazing reef) turns a slow loop over the diver, and the reef stops to watch;
//  - the snowball sunfish, a frosted manul (the ice grotto), glares down at the diver from a ledge and hisses.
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
