// THE BUBBLE CARP'S BUBBLE (round 1154). The bubble carp of the crystal shallows blows a bubble when it is threatened,
// and it was said never to work. Once, it does: the first shot fired at each bubble carp from range (a ranged weapon)
// is lost in its bubble, "pop!" and a puff of bubbles, and does it no harm; after that the bubble is gone. Melee, and
// anything not from a ranged weapon, is not stopped. Called from FishPawn.PreApplyDamage. Kept per game session, not
// saved. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitBubble
    {
        public const string Carp = "Fish_Pit_BubbleCarp";
        static readonly HashSet<int> popped = new HashSet<int>();

        // true if the bubble took this shot
        public static bool Takes(FishPawn f, DamageInfo d)
        {
            if (f == null || f.Fish == null || f.Fish.defName != Carp || !f.Spawned || f.Dead) return false;
            if (d.Weapon == null || !d.Weapon.IsRangedWeapon || popped.Contains(f.thingIDNumber)) return false;
            if (popped.Count > 2000) popped.Clear();
            popped.Add(f.thingIDNumber);
            MoteMaker.ThrowText(f.DrawPos, f.Map, "pop!", new Color(0.8f, 0.92f, 1f), 2f);
            for (int i = 0; i < 3; i++) FleckMaker.ThrowDustPuffThick(f.DrawPos, f.Map, 0.7f, new Color(0.82f, 0.94f, 1f, 0.8f));
            return true;
        }
    }
}
