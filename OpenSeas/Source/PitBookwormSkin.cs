// THE BOOKWORM'S STORY (round 1248). The bookworm (PitBiomes.Rares, the drowned library) has words showing through its
// skin. Butchered, it leaves its skin (PitKeepsakes: OS_PitBookwormSkin), cured flat like a page, and the words are a
// tale: one of Tales, picked the first time the skin is looked at and kept (CompPitBookwormSkin.tale). Selected, the
// skin has "Read the bookworm's skin", which opens the tale. Each skin tells only its own. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class CompProperties_PitBookwormSkin : CompProperties
    {
        public CompProperties_PitBookwormSkin() { compClass = typeof(CompPitBookwormSkin); }
    }

    public class CompPitBookwormSkin : ThingComp
    {
        public int tale = -1;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref tale, "osBookwormTale", -1);
        }

        int Tale()
        {
            if (tale < 0 || tale >= PitBookwormSkin.Tales.Length) tale = Rand.Range(0, PitBookwormSkin.Tales.Length);
            return tale;
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo g in base.CompGetGizmosExtra()) yield return g;
            yield return new Command_Action
            {
                defaultLabel = "Read the bookworm's skin",
                defaultDesc = "The words that showed through it are still there, cured into the skin.",
                icon = parent.def.uiIcon,
                action = delegate
                {
                    string[] t = PitBookwormSkin.Tales[Tale()];
                    Find.WindowStack.Add(new Dialog_MessageBox(t[1], null, null, null, null, t[0].ToUpperInvariant()));
                }
            };
        }

        public override string CompInspectStringExtra()
        {
            return "The tale on it: " + PitBookwormSkin.Tales[Tale()][0] + ".";
        }
    }

    public static class PitBookwormSkin
    {
        public const string SkinDef = "OS_PitBookwormSkin";

        // title, tale
        public static readonly string[][] Tales = new string[][]
        {
            new[] { "The Librarian Who Stayed", "When the water came into the library, the librarian did not leave. She said the books would need someone to stamp them out, and somebody might yet come with a card. She is still at the desk, they say, very patient, and the stamp still has ink in it." },
            new[] { "The Lighthouse Keeper's Daughter", "A lighthouse keeper's daughter dropped her lamp down a well that went further than wells go. She went down after it, and kept going, and the lamp is still lit down there, very far, so she is still looking. If you see a light far below, it is hers. Do not follow it. She would not want you to." },
            new[] { "How the Kettle Got Her Name", "Long before there were vents, there was a cold sea, and an octopus who was always cold. She found a crack where the world was boiling and sat over it, and was warm for the first time, and said she would never leave. Nobody asked her to. That was a very long time ago, and she is still saying it." },
            new[] { "The Fish Who Counted", "A small grey fish learned to count, and counted the other fish, and the stones, and the days. When it reached a number too big to say, it stopped, and has been holding it in its mouth ever since, so as not to lose it. That is why it never speaks." },
            new[] { "The Diver and the Rope", "A diver once went down further than her rope was long. She tied the end of it round her waist and kept going and the rope came with her, and the people at the top pulled and pulled and the rope came up with nobody on it, tied in a neat bow. Underneath the bow, in very small letters, it said: thank you, I'm fine." },
            new[] { "The Bottom", "There is a bottom to the hole, says this one. It is a floor of soft white sand, and on it is a chair, and on the chair is a note: Back soon. The note is very old." },
            new[] { "The Cook Who Imagined", "A cook was given a fish she had never seen, and could not think what to do with it, and sat up all night looking at it. In the morning she had imagined a dish so good the fish itself would have asked for it. She served it, and everybody wept, and she never told anyone what was in it, not even the fish." },
            new[] { "The Whale Who Sang Wrong", "A young whale sang the old song wrong, a note too high, and the other whales went quiet. Then one of them sang it back her way. Now the whole sea sings it wrong, and nobody remembers that it ever went any other way, which is how songs get better." },
            new[] { "The Map of the Unbottom", "Somebody once drew a map of the dark under the floor. It is entirely black, with a little drawing of a ship in one corner, and under the ship, in the mapmaker's hand: You Are Here. The bookworm ate the rest of it." },
            new[] { "The Bell Under the Sea", "There is a bell under the sea that rings when someone is going to come home. It rings very rarely. When it rings, everyone in the drowned town gets up and goes to the window, and waits, and is not disappointed." },
            new[] { "The Shell That Wanted a Crab", "An empty shell lay on the bottom for a hundred years, wanting a crab. Crabs came past, but none of them fit, and the shell would not be anything but itself. At last a small crab came that was exactly the size of the waiting, and moved in, and neither of them ever said how long it had been." },
            new[] { "The Last Page", "This skin has only an ending on it: and so they went home, all of them, and they were not the same, and they were glad. The beginning is not anywhere. The bookworm must have liked the ending best." },
            new[] { "The Moon at the Bottom", "The moon fell into the sea once and sank, and the fish did not know what it was, so they made a place for it and grazed it like a field. When it went back up into the sky it left some of itself behind, which is why some floors far down are grey, and dusty, and quiet." },
            new[] { "The Collector", "A man collected the rarest things in the sea and kept them in a glass room. One day he caught the rarest thing of all, which was a fish that had never been caught, and as soon as he had it, it was not that any more. He let it go, and it was again, and he was happier with the empty jar than with any of the rest." },
            new[] { "Grandmother Lamprey", "A lamprey held on to a whale for so long she forgot which of them was which. When the whale died she went on swimming, very slowly, the way whales do, singing a little, and the other lampreys did not have the heart to tell her." },
            new[] { "A Recipe", "Not a story at all: a recipe, in a very neat hand, for a soup of something nobody now can name, with a note in the margin, much later and shakier: we made it again today. It was not as good. It was never going to be. We ate it all." },
        };
    }
}
