// THE SYRUP OF THE SEASON (14 Dec, backlog 309). The berry syrup (SYRUP ON THE ICE, backlog 53) has two kin now:
//  - citron syrup (OS_CitronSyrup, from the bar's citrons): in spring the shaved ice goes out too, but only with
//    syrup on it, yellow with citron; a diner whose taste is for the raw and sharp (Diners.Raw) likes it sour, a
//    quarter star more. Citron and agave in spring, citron first.
//  - agave syrup (OS_AgaveSyrup, from agave fruit): amber, and it keeps a whole year, so it stands in for the berry
//    syrup in summer when the berry jars are gone, and for the citron in spring.
// Every cup is sold at double, one jar to a cup, as before. The red cup (backlog 310) wants the berry syrup and no
// other. Counted (citronCups, agaveCups, saved "osCitronCups", "osAgaveCups") with the berry cups in syrupCups. The
// ice seller's bell (backlog 54) takes the agave too in summer. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public partial class Building_SushiBar
    {
        public const string CitronSyrupName = "OS_CitronSyrup", AgaveSyrupName = "OS_AgaveSyrup";
        public const int SyrupBerry = 1, SyrupCitron = 2, SyrupAgave = 3;
        public int citronCups, agaveCups;

        void SeasonSyrupExpose()
        {
            Scribe_Values.Look(ref citronCups, "osCitronCups", 0);
            Scribe_Values.Look(ref agaveCups, "osAgaveCups", 0);
        }

        // the jar for the ice this season, if any: summer berry then agave, spring citron then agave
        Thing SeasonSyrup(int season, out int kind)
        {
            kind = 0;
            Thing t = null;
            if (season == 1) { t = InReach(SyrupName); if (t != null) { kind = SyrupBerry; return t; } }
            else if (season == 0) { t = InReach(CitronSyrupName); if (t != null) { kind = SyrupCitron; return t; } }
            else return null;
            t = InReach(AgaveSyrupName);
            if (t != null) kind = SyrupAgave;
            return t;
        }

        static string SyrupCup(int kind)
        {
            return kind == SyrupCitron ? "yellow with citron syrup" : kind == SyrupAgave ? "amber with agave syrup" : "red with berry syrup";
        }

        void SyrupCounted(int kind)
        {
            syrupCups++;
            if (kind == SyrupCitron) citronCups++;
            else if (kind == SyrupAgave) agaveCups++;
        }
    }
}
