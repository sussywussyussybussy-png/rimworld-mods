// THE CUP HANDED ON (13 Dec, backlog 329). An apprentice shown the pour by a steady host (ShowPour, backlog 325) is
// remembered with the name of who showed them (shownIds, shownBy, saved). When they reach a steady hand of their own
// (SteadyCount), the host who showed them gives them a cup from the jade set to keep: it hangs by the set with their
// name (cupNames, saved; the inspect pane lists them) and a message says so. The first ceremony they then make in the
// jade set as host (firstAlone, saved) is worth FirstAloneStars more, the review saying whose cup it was. ErrorOnce
// 81241207. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public partial class Building_SushiBar
    {
        public List<int> shownIds = new List<int>();
        public List<string> shownBy = new List<string>();
        public List<string> cupNames = new List<string>();
        public List<int> firstAlone = new List<int>();
        public const float FirstAloneStars = 0.5f;

        // remembered at ShowPour: who showed this apprentice the pour (the latest teacher wins)
        void ShownBy(Pawn apprentice, Pawn teacher)
        {
            if (apprentice == null || teacher == null) return;
            if (shownIds == null || shownBy == null || shownIds.Count != shownBy.Count) { shownIds = new List<int>(); shownBy = new List<string>(); }
            int i = shownIds.IndexOf(apprentice.thingIDNumber);
            if (i < 0) { shownIds.Add(apprentice.thingIDNumber); shownBy.Add(teacher.LabelShort); }
            else shownBy[i] = teacher.LabelShort;
        }

        // at the moment a steady hand is reached: a cup handed on, if somebody showed them
        void HandCupOn(Pawn p)
        {
            if (p == null || shownIds == null || shownBy == null) return;
            int i = shownIds.IndexOf(p.thingIDNumber);
            if (i < 0 || i >= shownBy.Count) return;
            string teacher = shownBy[i];
            shownIds.RemoveAt(i); shownBy.RemoveAt(i);
            if (cupNames == null) cupNames = new List<string>();
            if (firstAlone == null) firstAlone = new List<int>();
            cupNames.Add(p.LabelShort);
            if (!firstAlone.Contains(p.thingIDNumber)) firstAlone.Add(p.thingIDNumber);
            Messages.Message(teacher + ", who took the shaking cup out of " + p.LabelShort + "'s hands to finish the pour, has given them a cup from the jade set to keep now that their own hand is steady. It hangs on a hook by the set with " + p.LabelShort + "'s name under it, and the first ceremony they make alone will be watched.",
                new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // the first ceremony a host with a cup handed on makes in the jade set: the stars for it, once
        float FirstAloneCeremony(ref string why)
        {
            if (host == null || firstAlone == null || !firstAlone.Contains(host.thingIDNumber)) return 0f;
            firstAlone.Remove(host.thingIDNumber);
            why += ", the first ceremony " + host.LabelShort + " has made alone since they were given their own cup from the set, and they poured into it first, for luck, before anyone's";
            return FirstAloneStars;
        }
    }
}
