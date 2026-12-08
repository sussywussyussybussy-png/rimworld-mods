// THE OPEN EYE (round 601). The cesspit's history ends with a picture of something below the strata whose eye is open,
// and of one of the colony's own divers going down (PitHistory). When the colony knows the whole of it, something
// answers: the next layer made below the unbottom is not one of the strata's usual places (they are rolled as ever
// after) but the open eye, once, and never again.
//  - Its floor is the eye: wet, warm (30°C), ringed brown and gold, with lashes as tall as a diver standing out of it
//    in fans, and its own small life (lash mites, tearfish and floaters by day; cataract jellies, lid crabs and
//    sandmongers at night).
//  - A letter says so as it is made, and its tears are pearls: a dozen sea pearls lie in the middle of it.
//  - IT BLINKS. About every hour (one chance in two each hour), the floor blinks: everything on the layer, diver and
//    creature, is thrown off its feet for three seconds, and the divers feel watched (-3).
// After it, the Pit Log lists the open eye with the strata. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitEye
    {
        public const string Key = "Eye";
        public const int Tears = 12, BlinkEvery = 2500, Stun = 180;
        public const float BlinkChance = 0.5f;

        public static bool Answers(int depth)
        {
            PitLog l = PitLog.Get;
            return depth > CesspitLayers.Unbottom && l != null && !l.answered && PitHistory.Known >= PitHistory.Lines.Length;
        }

        // the layer has been made: it is the open eye
        public static void Opened(Map m)
        {
            PitLog l = PitLog.Get;
            if (l != null) l.answered = true;
            ThingDef pearl = DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaPearl");
            IntVec3 mid = m.Center;
            if (pearl != null)
            {
                Thing t = ThingMaker.MakeThing(pearl);
                t.stackCount = Tears;
                IntVec3 at;
                if (CellFinder.TryFindRandomCellNear(mid, m, 6, c => c.Standable(m) && !c.Fogged(m), out at)) GenPlace.TryPlaceThing(t, at, m, ThingPlaceMode.Near);
            }
            Find.LetterStack.ReceiveLetter("Something answers",
                "The colony knows the whole of the cesspit's history now, and something below the strata knows that it does. This time the floor past the unbottom is not one of the usual places.\n\n"
                + "It is an eye. The floor is the eye: wet and warm and ringed brown and gold, with lashes standing out of it as tall as a diver, and in the middle a darkness that goes down further than the cesspit does. It is open, and it is looking at the divers. Now and then it blinks.\n\n"
                + "Its tears are pearls, and some are lying in the middle of it. Nobody will come here again.",
                LetterDefOf.NeutralEvent);
        }

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != Key) return;
            if (Find.TickManager.TicksGame % BlinkEvery >= 250 || !Rand.Chance(BlinkChance)) return;
            List<Pawn> all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            Pawn first = null;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || p.stances == null) continue;
                p.stances.stunner.StunFor(Stun, null, false);
                if (p.IsColonist) { PitThoughts.Give(p, "OS_PitThought_Watched"); if (first == null) first = p; }
            }
            if (first != null)
                Messages.Message("The floor blinks. Everything on it, " + first.LabelShort + " and all, is thrown off its feet.", new LookTargets(first), MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
