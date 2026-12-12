// THE OPEN EYE (round 601). The cesspit's history ends with a picture of something below the strata whose eye is open,
// and of one of the colony's own divers going down (PitHistory). When the colony knows the whole of it, something
// answers: the next layer made below the unbottom is not one of the strata's usual places (they are rolled as ever
// after) but the open eye, once, and never again.
//  - Its floor is the eye: wet, warm (30°C), ringed brown and gold, with lashes as tall as a diver standing out of it
//    in fans, and its own small life (lash mites, tearfish and floaters by day; cataract slime moulds (cataract jellies until
//    redesign 84), lid crabs and sandmongers at night).
//  - A letter says so as it is made, and its tears are pearls: a dozen sea pearls lie in the middle of it.
//  - IT BLINKS. About every hour (one chance in two each hour), the floor blinks: everything on the layer, diver and
//    creature, is thrown off its feet for three seconds, and the divers feel watched (-3).
//  - THE PUPIL (round 602). The middle of the eye is a round of black (abyssal stone, four cells across the middle).
//    A diver who walks into it is looked into: held still a few seconds, and then, once a diver, one of four things:
//    they understand something (a good deal of experience in a skill they care about, or any), they come out marked
//    (PitHardened), it weeps for them (three sea pearls in their hands), or it is kind (+8, "the eye looked into me").
// A lid crab killed on it makes it weep tearfish (Weeps, round 1288).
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
        public const float BlinkChance = 0.5f, PupilRadius = 2.9f;
        public const int LookedStun = 300;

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
            TerrainDef black = DefDatabase<TerrainDef>.GetNamedSilentFail(CesspitLayers.Abyss);
            if (black != null)
                foreach (IntVec3 c in GenRadial.RadialCellsAround(mid, PupilRadius, true))
                    if (c.InBounds(m) && c.Standable(m)) m.terrainGrid.SetTerrain(c, black);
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

        // IT WEEPS (round 1288): a lid crab killed on the open eye (from FishPawn.Kill) makes the eye weep where it lay:
        // five to eight tearfish well up out of the floor round the body in a flood, among puddles of tears, while there
        // are fewer than 24 on the layer. ErrorOnce 81224504.
        public const string LidCrab = "Fish_Pit_LidCrab", Tearfish = "Fish_Pit_Tearfish";
        public const int FloodCap = 24;

        public static void Weeps(FishPawn dead)
        {
            if (dead == null || !dead.Spawned || dead.Fish == null || dead.Fish.defName != LidCrab) return;
            Map map = dead.Map;
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != Key) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int have = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == Tearfish) have++;
            }
            if (have >= FloodCap) return;
            int n = Math.Min(Rand.RangeInclusive(5, 8), FloodCap - have), came = 0;
            Map m = map;
            Pawn first = null;
            for (int i = 0; i < n; i++)
            {
                Pawn t = PitTricks.Make(Tearfish);
                IntVec3 c;
                if (t == null || !CellFinder.TryFindRandomCellNear(dead.Position, m, 4, delegate(IntVec3 x) { return x.Standable(m) && x.GetFirstPawn(m) == null; }, out c)) continue;
                GenSpawn.Spawn(t, c, m, Rot4.Random);
                FilthMaker.TryMakeFilth(c, m, ThingDefOf.Filth_Slime, 1);
                came++;
                if (first == null) first = t;
            }
            if (came == 0) return;
            Messages.Message("The lid crab is dead, and where it lay the eye is weeping: " + came + " tearfish have welled up out of the floor in a flood of tears.",
                new LookTargets(first), MessageTypeDefOf.NeutralEvent, false);
        }

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != Key) return;
            Pupil(map);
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

        static void Pupil(Map map)
        {
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            IntVec3 mid = map.Center;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || !p.Position.InHorDistOf(mid, PupilRadius) || mem.lookedInto.Contains(p.thingIDNumber)) continue;
                mem.lookedInto.Add(p.thingIDNumber);
                p.stances.stunner.StunFor(LookedStun, null, false);
                string what;
                switch (Rand.Range(0, 4))
                {
                    case 0:
                        SkillRecord s = Skill(p);
                        if (s != null) { s.Learn(6000f, true); what = "understands something about " + s.def.label + " they did not before"; }
                        else { PitThoughts.Give(p, "OS_PitThought_EyeKind"); what = "was looked at kindly"; }
                        break;
                    case 1:
                        PitHardened.Mark(p, "looked into by the open eye");
                        what = "has come out of it marked, and harder";
                        break;
                    case 2:
                        ThingDef pearl = DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaPearl");
                        if (pearl != null) { Thing t = ThingMaker.MakeThing(pearl); t.stackCount = 3; GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near); }
                        what = "made it weep, and has its tears: pearls";
                        break;
                    default:
                        PitThoughts.Give(p, "OS_PitThought_EyeKind");
                        what = "was looked at kindly, for a long moment";
                        break;
                }
                Messages.Message(p.LabelShort + " walked into the eye's black middle and was looked into, all the way down. They " + what + ".", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // a skill they have a passion for, else any they can learn
        static SkillRecord Skill(Pawn p)
        {
            if (p.skills == null) return null;
            var keen = new List<SkillRecord>();
            var any = new List<SkillRecord>();
            foreach (SkillRecord s in p.skills.skills)
            {
                if (s.TotallyDisabled) continue;
                any.Add(s);
                if (s.passion != Passion.None) keen.Add(s);
            }
            return keen.Count > 0 ? keen.RandomElement() : any.Count > 0 ? any.RandomElement() : null;
        }
    }
}
