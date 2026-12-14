// THE RIVAL'S SIGN (cloud bar round, 13 Dec; backlog 9). A rival seen off sends its old signboard along with the purse
// (Rival, where the feud ends): the board comes down off its door and is left at the bar, packed up, for the colony to
// hang wherever it likes. It is a decoration (Beauty), and remembers whose it was and the score: its label is "the
// sign of The Jade Carp" and its inspect pane says "Taken down from The Jade Carp, seen off 4 to 1 by the Sushi Bar".
// The ledger is not touched; the scroll already names the rivals seen off. C# 5.
using System;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Building_RivalSign : Building
    {
        public string rivalName, score, byBar;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref rivalName, "osRivalName");
            Scribe_Values.Look(ref score, "osRivalScore");
            Scribe_Values.Look(ref byBar, "osRivalBy");
        }

        public override string LabelNoCount
        {
            get { return rivalName.NullOrEmpty() ? base.LabelNoCount : "sign of " + rivalName; }
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            if (rivalName.NullOrEmpty()) return s;
            string add = "Taken down from " + rivalName + (score.NullOrEmpty() ? "" : ", seen off " + score) + (byBar.NullOrEmpty() ? "" : " by " + byBar) + ".";
            return s.NullOrEmpty() ? add : s + "\n" + add;
        }

        // Where the feud ends: the sign comes with the purse, packed, at the bar. False if it could not be made.
        public static bool Send(Building_SushiBar bar, string rival, int won, int lost)
        {
            if (bar == null || !bar.Spawned) return false;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_RivalSign");
            if (def == null) return false;
            try
            {
                Building_RivalSign sign = ThingMaker.MakeThing(def) as Building_RivalSign;
                if (sign == null) return false;
                sign.rivalName = rival;
                sign.score = won + " to " + lost;
                sign.byBar = bar.Label;
                Thing drop = def.Minifiable ? (Thing)sign.MakeMinified() : sign;
                return GenPlace.TryPlaceThing(drop, bar.InteractionCell, bar.Map, ThingPlaceMode.Near);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the rival's sign: " + e, 81241010); return false; }
        }
    }
}
