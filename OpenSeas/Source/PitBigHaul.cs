// A LEVIATHAN-SIZED CATCH (round 1277). The carcass of a creature of body size Big or more (Leedsichthys, the biggest
// fish there has ever been, and the other giants of the deep) is too big for one diver to bring up the cesspit: it
// takes Hands divers on ropes. A diver carrying one who goes up with fewer than Hands able colonists (themselves
// included) in the same ascent has to let go of it, and it is left on the layer, with a message; with enough, they
// haul it up between them, with a message. The tether line cannot take one (PitHaulLine.Send), and going up the line
// alone always leaves it. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitBigHaul
    {
        public const float Big = 4f;
        public const int Hands = 4;

        public static bool TooBig(Thing t)
        {
            Corpse c = t as Corpse;
            return c != null && c.InnerPawn is FishPawn && c.InnerPawn.BodySize >= Big;
        }

        // the able colonists going up together from this layer
        public static int Count(IEnumerable<Pawn> going, Map from)
        {
            int n = 0;
            foreach (Pawn p in going)
                if (p != null && p.Spawned && p.Map == from && !p.Downed && p.RaceProps != null && p.RaceProps.Humanlike && p.IsColonist) n++;
            return n;
        }

        // just before p goes up, with this many hands going with them (themselves included)
        public static void Check(Pawn p, int hands)
        {
            if (p == null || p.carryTracker == null) return;
            Thing t = p.carryTracker.CarriedThing;
            if (!TooBig(t)) return;
            string what = t is Corpse ? ((Corpse)t).InnerPawn.LabelNoCount : t.LabelNoCount;
            if (hands >= Hands && !p.Downed)
            {
                Messages.Message(hands + " divers haul the " + what + " up between them on ropes, slowly, with " + p.LabelShort + " at the head of it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            Thing dropped;
            p.carryTracker.TryDropCarriedThing(p.Position, ThingPlaceMode.Near, out dropped);
            Messages.Message("The " + what + " is far too big for " + (hands <= 1 ? p.LabelShort + " alone" : "only " + hands + " divers") + " to bring up: it takes " + Hands + " on the ropes. "
                + p.LabelShort + " has had to let go of it, and it is left on the layer.", new LookTargets(dropped ?? (Thing)p), MessageTypeDefOf.NegativeEvent, false);
        }
    }
}
