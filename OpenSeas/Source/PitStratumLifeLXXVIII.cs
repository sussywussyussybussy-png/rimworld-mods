// THE STRATUM'S NEW LIFE, LXXVIII (sea-life variety round, 14 Dec). After LXXVII, 36 of the strata and the town under them
// still had four creatures by night. The next four in the list, the drowned menagerie, the drowned railway station, the
// drowned lido and the drowned department store, each get a fifth, with a use of its own to a diver, the same way as LI
// to LXXVII. They are in the night lists (PitBiomes.cs), so each is only about at night. Every 250 ticks on a cesspit
// layer, from PitHunt. Kept while the layer is (not saved). 32 strata are left with four.
//
//  - THE RINGMASTER LIONFISH (the drowned menagerie, by night): a lionfish striped red and white like a ringmaster's
//    coat, its long spines fanned like a whip's lash, that cracks them at the shut cages and everything in them lies
//    down; a diver who watches it work learns how a beast is handled (animals +HandleXp), "*hup!*". Once a day to each
//    diver. The first time, a message.
//  - THE TEA TROLLEY CRAB (the drowned railway station, by night): a crab with a shell like a tea urn, brass-coloured
//    and steaming at the vent, that pushes along the platforms out of the shuttered tea room and stops for a diver who
//    is low (recreation under GloomBelow) to give them a cup: recreation +Tea, "*a cup of tea*". Once a quarter-day to
//    each diver. The first time, a message.
//  - THE MIDNIGHT SWIMMER (the drowned lido, by night): a slim silver dolphinfish, blue along the back like the pool's
//    tiles, that swims lengths of the air-filled pools' lids at night and races a diver along them, and lets them win:
//    a mood (OS_PitThought_MidnightSwim, +3 for a day), "*a length!*". Once a day to each diver. The first time, a message.
//  - THE TILL CRAB (the drowned department store, by night): a box crab with a shell like a brass till, its claws
//    clicking like the drawer, that rings a diver up and gives them their change, silver it has picked up off the shop
//    floors (Change, a little heap), "*ka-ching*". Once a day to each diver. The first time, a message.
//
// ErrorOnce 81241777 (81241778 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXXVIII
    {
        public const string Lion = "Fish_Pit_RingmasterLionfish", Trolley = "Fish_Pit_TeaTrolleyCrab", Swimmer = "Fish_Pit_MidnightSwimmer", Till = "Fish_Pit_TillCrab";
        public const string SwimThought = "OS_PitThought_MidnightSwim";
        public const float Reach = 5f, HandleXp = 350f, GloomBelow = 0.45f, Tea = 0.25f;
        public const int ChangeMin = 4, ChangeMax = 10;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool lionTold, trolleyTold, swimmerTold, tillTold;
        static Map last;

        static readonly Color Ring = new Color(1f, 0.45f, 0.4f), Brew = new Color(0.85f, 0.65f, 0.4f), Pool = new Color(0.55f, 0.85f, 1f), Brass = new Color(0.95f, 0.8f, 0.4f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); lionTold = trolleyTold = swimmerTold = tillTold = false; last = map; }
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
                    if (d == Lion) Tamed(f, divers, now, 1);
                    else if (d == Trolley) Poured(f, divers, now, 2);
                    else if (d == Swimmer) Raced(f, divers, now, 3);
                    else if (d == Till) RungUp(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXXVIII (" + d + "): " + e, 81241777); }
            }
        }

        static bool Mine(string d) { return d == Lion || d == Trolley || d == Swimmer || d == Till; }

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

        static void Told(ref bool told, string text, Thing at)
        {
            if (told) return;
            told = true;
            Messages.Message(text, new LookTargets(at), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Acted(FishPawn f, Pawn p, int kind, int now, string mote, Color col)
        {
            Served(p, kind, now);
            rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
            MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
        }

        static Pawn Near(FishPawn f, List<Pawn> divers, int kind, int now, int within, Predicate<Pawn> wants)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (Diver(p) && p.Position.InHorDistOf(f.Position, Reach) && !Recently(p, kind, now, within) && (wants == null || wants(p))) return p;
            }
            return null;
        }

        // ---- the ringmaster lionfish: hup!
        static void Tamed(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.skills != null && q.skills.GetSkill(SkillDefOf.Animals) != null && !q.skills.GetSkill(SkillDefOf.Animals).TotallyDisabled; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.skills.Learn(SkillDefOf.Animals, HandleXp, true);
            Acted(f, p, kind, now, "*hup!*", Ring);
            Told(ref lionTold, "A lionfish striped red and white like a ringmaster's coat swam the ring of cages with its long spines fanned out behind it like a whip, and cracked them, once, at every shut door, and whatever was in each cage lay down in the straw. " + p.LabelShort + " watched it go round, and has learned how a beast is handled.", p);
        }

        // ---- the tea trolley crab: a cup of tea
        static void Poured(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerQuarter, delegate(Pawn q) { return q.needs != null && q.needs.joy != null && q.needs.joy.CurLevel < GloomBelow; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + Tea);
            Acted(f, p, kind, now, "*a cup of tea*", Brew);
            Told(ref trolleyTold, "A crab with a shell like a brass tea urn, steaming at the vent, came clattering along the platform out of the shuttered tea room and stopped by " + p.LabelShort + ", and there was a cup of tea, hot, in a thick white station cup, in the dry bubble under its shell. " + p.LabelShort + " drank it on a bench under the stopped clock and felt better about everything.", p);
        }

        // ---- the midnight swimmer: a length!
        static void Raced(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail(SwimThought);
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.needs != null && q.needs.mood != null; });
            if (p == null || th == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.mood.thoughts.memories.TryGainMemory(th);
            Acted(f, p, kind, now, "*a length!*", Pool);
            Told(ref swimmerTold, "A slim silver fish, blue along the back like the lido's tiles, came alongside " + p.LabelShort + " over the shining lid of a pool and waited, nose to nose, and then they raced a length of it together in the dark, and it let " + p.LabelShort + " win by a nose. Nobody has had a midnight swim like that since the lido was built.", p);
        }

        // ---- the till crab: ka-ching
        static void RungUp(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThingDef silver = ThingDefOf.Silver;
            Pawn p = Near(f, divers, kind, now, PerDay, null);
            if (p == null || silver == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Thing t = ThingMaker.MakeThing(silver);
            t.stackCount = Rand.RangeInclusive(ChangeMin, ChangeMax);
            GenPlace.TryPlaceThing(t, p.Position, p.Map, ThingPlaceMode.Near);
            Acted(f, p, kind, now, "*ka-ching*", Brass);
            Told(ref tillTold, "A box crab with a shell like a brass till came sidling across the store's floor to " + p.LabelShort + ", and its claws clicked like the drawer, ka-ching, and it opened and gave them their change: a little heap of silver, picked up off the shop floors over who knows how many years. Nobody has bought anything. It does not seem to mind.", t);
        }
    }
}
