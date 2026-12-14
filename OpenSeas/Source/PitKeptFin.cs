// THE FIN SAVED FOR A FRIEND (13 Dec, backlog 328). A regular poured leviathan hirezake (PitLeviathanDishes.Hirezake)
// on a night a friend of theirs is not at the bar (a regular or a colonist they and the friend both think well of,
// opinion 20 or more each way, not within twelve cells of the bar) may ask for the fin to be kept back dry, not topped up
// for tsugizake: one diner in KeepChance. The bar keeps it (saved here, osKeptFins) for KeptDays. The next time the
// friend is poured hot sake at that bar the fin goes into their cup, whether or not there is a fin in the stock ring:
// HirezakeStars and KeptStars more, the review naming who kept it and what leviathan it was, and a memory each
// (OS_PitThought_FinKeptForMe, OS_PitThought_FinPassedOn). ErrorOnce 81241194, 81241195.
// THE FIN THAT WENT ROUND (13 Dec, backlog 332). A kept fin whose friend never comes within KeptDays (or who dies) is not
// thrown out: it goes back to the one who kept it (back), dry and curled, with a note from the host, and waits KeptDays
// more. The next time they are poured hot sake at that bar they may give it to a stranger at the counter (PitLeviathanDishes
// .FinWentRound): the stranger has it in their cup, the two think a little better of each other from then on
// (OS_PitThought_FinFromStranger, social), and the diner's evening is RoundStars better. With no stranger at the bar they
// put it in their pocket. ErrorOnce 81241199. Not tested in the game. C# 5.
using System.Collections.Generic;
using Verse;

namespace OpenSeas
{
    public class KeptFin : IExposable
    {
        public Pawn friend, giver;
        public string giverName, names;
        public int tick;
        public bool back;                                          // THE FIN THAT WENT ROUND: come back to the giver

        public void ExposeData()
        {
            Scribe_References.Look(ref friend, "friend");
            Scribe_References.Look(ref giver, "giver");
            Scribe_Values.Look(ref giverName, "giverName", null);
            Scribe_Values.Look(ref names, "names", null);
            Scribe_Values.Look(ref tick, "tick", 0);
            Scribe_Values.Look(ref back, "back", false);
        }
    }

    public partial class Building_SushiBar
    {
        public List<KeptFin> keptFins = new List<KeptFin>();       // THE FIN SAVED FOR A FRIEND (backlog 328)
    }
}
