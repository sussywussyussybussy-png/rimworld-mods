// THE COOKIECUTTER'S PLUG (round 586). A cookiecutter shark beside a diver may clamp on and twist out a little round
// plug (a small bite) and dart off. The first time, the diver keeps a neat round scar for good (OS_CookiecutterScar,
// on the torso, harmless) and is rather proud of it: a story to tell (OS_PitThought_Cookiecutter). Every 250 ticks on
// a cesspit layer, from PitHunt. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitScars
    {
        public const string Cookiecutter = "Fish_Pit_Cookiecutter";
        public const float BiteChance = 0.12f;
        public const float Plug = 5f;

        public static void Tick(Map map)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            List<Pawn> ours = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Fish.defName != Cookiecutter) continue;
                if (ours == null) ours = new List<Pawn>(map.mapPawns.FreeColonistsSpawned);
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn d = ours[j];
                    if (d.Dead || !f.Position.AdjacentTo8WayOrInside(d.Position) || !Rand.Chance(BiteChance)) continue;
                    Bite(f, d);
                    return;     // one plug at a time
                }
            }
        }

        static void Bite(FishPawn f, Pawn d)
        {
            d.TakeDamage(new DamageInfo(DamageDefOf.Bite, Plug, 0f, -1f, f));
            PitHardened.Mark(d, "bitten by a cookiecutter");
            HediffDef scar = DefDatabase<HediffDef>.GetNamedSilentFail("OS_CookiecutterScar");
            bool first = scar != null && !d.Dead && !d.health.hediffSet.HasHediff(scar);
            if (first)
            {
                d.health.AddHediff(scar, d.RaceProps.body.corePart);
                PitThoughts.Give(d, "OS_PitThought_Cookiecutter");
            }
            Messages.Message("A cookiecutter shark has twisted a little round plug out of " + d.LabelShort + " and darted off." + (first ? " It will leave a neat round scar, and a story." : ""),
                new LookTargets(d), MessageTypeDefOf.NegativeEvent, false);
            // it darts off: a few cells away, if there is water for it
            for (int k = 0; k < 10; k++)
            {
                IntVec3 c = f.Position + GenRadial.RadialPattern[Rand.Range(9, 37)];
                if (CesspitFish.Swims(c, f.Map)) { f.Position = c; f.Notify_Teleported(true, true); break; }
            }
        }
    }
}
