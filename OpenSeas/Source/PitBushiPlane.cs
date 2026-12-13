// THE PLANE PASSED DOWN (13 Dec, backlog 327). A bushi plane (PitLeviathanDishes.PlaneDef) keeps count of the plates
// shaved with it and of whose hand drew it each time: the bar's host when the plate went out. Once it has shaved WornAt
// plates it is worn to the hand of whoever drew it most, and a message says so (again whenever that changes). In that
// cook's hand it shaves HandStars better; in anyone else's the review says whose plane it was. Saved on the plane, so it
// keeps its count if it is carried to another bar. ErrorOnce 81241191 (in PitLeviathanDishes.Shave). Not tested in the
// game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class CompProperties_BushiPlane : CompProperties
    {
        public CompProperties_BushiPlane() { compClass = typeof(CompBushiPlane); }
    }

    public class CompBushiPlane : ThingComp
    {
        public const int WornAt = 100;
        public const float HandStars = 0.25f;

        public int total;
        Dictionary<string, int> plates = new Dictionary<string, int>();       // cook's ThingID -> plates drawn
        Dictionary<string, string> names = new Dictionary<string, string>();  // cook's ThingID -> their name when last drawn
        string toldOwner;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref total, "osPlaneTotal", 0);
            Scribe_Values.Look(ref toldOwner, "osPlaneTold", null);
            Scribe_Collections.Look(ref plates, "osPlaneHands", LookMode.Value, LookMode.Value);
            Scribe_Collections.Look(ref names, "osPlaneNames", LookMode.Value, LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (plates == null) plates = new Dictionary<string, int>();
                if (names == null) names = new Dictionary<string, string>();
            }
        }

        public bool Worn { get { return total >= WornAt && OwnerId != null; } }

        // whoever has drawn it most; the earlier hand keeps it on a tie
        public string OwnerId
        {
            get
            {
                string best = null; int most = 0;
                foreach (KeyValuePair<string, int> kv in plates)
                    if (kv.Value > most || (kv.Value == most && kv.Key == toldOwner)) { best = kv.Key; most = kv.Value; }
                return best;
            }
        }

        public string OwnerName
        {
            get
            {
                string id = OwnerId, n;
                return id != null && names.TryGetValue(id, out n) ? n : "somebody";
            }
        }

        // a plate shaved with it by this cook: counted, and if that makes the plane somebody's (or somebody else's), told
        public void Drew(Pawn cook)
        {
            if (cook == null) return;
            string id = cook.ThingID;
            int n;
            plates.TryGetValue(id, out n);
            plates[id] = n + 1;
            names[id] = cook.LabelShort;
            total++;
            if (!Worn) return;
            string owner = OwnerId;
            if (owner == toldOwner) return;
            bool first = toldOwner == null;
            toldOwner = owner;
            if (parent == null || !parent.Spawned) return;
            Messages.Message(first
                ? "The bushi plane has shaved " + total + " plates, and has worn to " + OwnerName + "'s hand: the bone sole has gone smooth to the shape of their palm, and the iron sits at their angle. It shaves better for them now than for anyone."
                : "The bushi plane has worn to " + OwnerName + "'s hand now: they have drawn it more than anyone, and it has taken to their palm instead.",
                new LookTargets(parent), MessageTypeDefOf.PositiveEvent, false);
        }

        public bool IsOwner(Pawn cook) { return cook != null && Worn && OwnerId == cook.ThingID; }

        public override string CompInspectStringExtra()
        {
            if (total <= 0) return null;
            if (!Worn) return "Plates shaved: " + total + " (worn to a hand at " + WornAt + ")";
            return "Worn to " + OwnerName + "'s hand (" + total + " plates shaved)";
        }
    }
}
