// THE STRATUM'S NEW LIFE, X (sea-life variety round, 13 Dec). Four more places of the ninth layer get a fourth
// creature, each with a use of its own to a diver (see PitStratumLife.cs, II to IX, for the first thirty-six). Every
// 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE CUSHION STAR (the drowned hotel, by day): a pin-cushion sea star, plump and soft as a pillow, orange-red with a
//    pale net over it, lying on the lobby carpet. A tired diver within five cells is rested by leaning on it a while
//    (rest +CushionRest), "*soft*". Once a quarter of a day to each diver. The first time, a message.
//  - THE SEA PEN (the drowned printworks, at night): a sea pen standing up out of the floor like a quill in an
//    inkwell, its feathery leaves lighting one after another as if writing in the dark. A diver within five cells who
//    watches it learns something of the hand (Artistic +SeaPenXp), "*scratch*". Once a quarter of a day to each
//    diver. The first time, a message.
//  - THE ROPEFISH (the drowned ropewalk, by day): a reedfish, long and thin and olive as an old rope, that picks the
//    rotten rope on the walk apart for the worms in it and leaves the good fibre behind. One within five cells of a
//    diver now and then pushes a hank of it to them (six cloth, at their feet), "*a hank*". Once half a day to each
//    diver; the fish rests an hour after. The first time, a message.
//  - THE DECORATOR CRAB (the drowned pawnshop, at night): a decorator crab that dresses its shell in whatever it finds,
//    and in a pawnshop finds rings and chains and watch-cases. One within five cells of a diver now and then lets
//    something drop (one or two gold, at their feet), "*clink*". Once half a day to each diver; the crab rests an hour
//    after. The first time, a message.
//
// ErrorOnce 81241189 (81241190 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeX
    {
        public const string Cushion = "Fish_Pit_CushionStar", SeaPen = "Fish_Pit_SeaPen", Ropefish = "Fish_Pit_Ropefish", Decorator = "Fish_Pit_DecoratorCrab";
        public const float Reach = 5f, CushionRest = 0.1f, SeaPenXp = 200f;
        public const int ClothCount = 6, GoldMin = 1, GoldMax = 2;
        public const int PerQuarter = 15000, PerHalf = 30000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool cushionTold, penTold, ropeTold, crabTold;
        static Map last;

        static readonly Color Soft = new Color(1f, 0.75f, 0.6f), Ink = new Color(0.6f, 0.95f, 1f), Hemp = new Color(0.85f, 0.8f, 0.6f), Gold = new Color(1f, 0.85f, 0.35f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); cushionTold = penTold = ropeTold = crabTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                if (!Mine(f.Fish.defName)) continue;
                if (mine == null) mine = new List<FishPawn>();
                mine.Add(f);
            }
            if (mine == null) return;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < mine.Count; i++)
            {
                FishPawn f = mine[i];
                if (!f.Spawned || f.Dead || f.Downed || (f.stances != null && f.stances.stunner != null && f.stances.stunner.Stunned)) continue;
                string d = f.Fish.defName;
                try
                {
                    int at;
                    if (rest.TryGetValue(f.thingIDNumber, out at) && now < at) continue;
                    if (d == Cushion) Rested(f, divers, now);
                    else if (d == SeaPen) Written(f, divers, now);
                    else if (d == Ropefish) Bring(f, divers, now, 3, "Cloth", ClothCount, "*a hank*", Hemp, ref ropeTold,
                        "A long thin fish, olive as an old rope, was picking at the rotten coils along the ropewalk, and when {0} came by it pushed a hank of good fibre out of the rot towards them with its snout, and went back to the worms.");
                    else Bring(f, divers, now, 4, "Gold", Rand.RangeInclusive(GoldMin, GoldMax), "*clink*", Gold, ref crabTold,
                        "A crab came along the pawnshop counter dressed all over its shell in pawned things, a ring here, a bit of chain there, a watch-case on its back like a hat, and as it passed {0} something dropped off it with a clink. Gold.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, X (" + d + "): " + e, 81241189); }
            }
        }

        static bool Mine(string d) { return d == Cushion || d == SeaPen || d == Ropefish || d == Decorator; }

        static bool Diver(Pawn p)
        {
            return p != null && !p.Dead && !p.Downed && p.Spawned && p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike && p.health != null;
        }

        static bool Recently(Pawn p, int kind, int now, int within)
        {
            int at;
            return helped.TryGetValue(p.thingIDNumber * 8 + kind, out at) && now - at < within;
        }
        static void Served(Pawn p, int kind, int now) { helped[p.thingIDNumber * 8 + kind] = now; }

        // ---- the cushion star: a rest against it
        static void Rested(FishPawn c, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(c.Position, Reach) || Recently(p, 1, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.rest == null || p.needs.rest.CurLevel > 0.9f) continue;
                p.needs.rest.CurLevel = Mathf.Min(1f, p.needs.rest.CurLevel + CushionRest);
                Served(p, 1, now);
                rest[c.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(c.DrawPos, c.Map, "*soft*", Soft, 3f);
                if (!cushionTold)
                {
                    cushionTold = true;
                    Messages.Message("On the carpet of the drowned hotel's lobby lay a sea star as plump as a pillow, orange-red under a pale net, and " + p.LabelShort + " sat down by it for a minute and leaned on it, and it let them. They got up a good deal more rested than a minute should make anyone.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[c.thingIDNumber] = now + Idle;
        }

        // ---- the sea pen: the hand, watched
        static void Written(FishPawn s, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(s.Position, Reach) || Recently(p, 2, now, PerQuarter)) continue;
                if (p.skills != null)
                {
                    SkillRecord sk = p.skills.GetSkill(SkillDefOf.Artistic);
                    if (sk != null && !sk.TotallyDisabled) sk.Learn(SeaPenXp, true);
                }
                Served(p, 2, now);
                rest[s.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(s.DrawPos, s.Map, "*scratch*", Ink, 3f);
                if (!penTold)
                {
                    penTold = true;
                    Messages.Message("Among the presses a sea pen stood up out of the floor like a quill in an inkwell, and when the water moved its feathery leaves lit blue-green one after another down its length, like a line being written in the dark. " + p.LabelShort + " watched it write for a long time, and their own hand has been the better for it.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[s.thingIDNumber] = now + Idle;
        }

        // ---- the ropefish and the decorator crab: each now and then finds a diver something, at their feet
        static void Bring(FishPawn f, List<Pawn> divers, int now, int kind, string what, int count, string mote, Color col, ref bool told, string first)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(what);
            if (def == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerHalf)) continue;
                if (!Rand.Chance(0.25f)) break;
                Thing t = ThingMaker.MakeThing(def);
                t.stackCount = Mathf.Min(count, def.stackLimit);
                GenPlace.TryPlaceThing(t, p.Position, p.Map, ThingPlaceMode.Near);
                Served(p, kind, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
                if (!told)
                {
                    told = true;
                    Messages.Message(string.Format(first, p.LabelShort), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

    }
}
