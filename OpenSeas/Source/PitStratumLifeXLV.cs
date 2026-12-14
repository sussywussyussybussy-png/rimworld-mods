// THE STRATUM'S NEW LIFE, XLV (sea-life variety round, 14 Dec). A fifth creature by day for four more places that had
// only eight, the pressing dark, the curtain of light, the brine lake and the fossil bed, each with a use of its own to
// a diver, the same way as XLIV (PitStratumLifeXLIV.cs). Every 250 ticks on a cesspit layer, from PitHunt. Kept while
// the layer is (not saved).
//
//  - THE WHIPNOSE (the pressing dark, by day): an anglerfish that swims upside down, its belly to the ceiling, trailing
//    a lure four times its own length along the floor with a little blue light at the end. A diver within five cells
//    who sees the light go by has a good mood for a day (OS_PitThought_WhipnoseLight, +2), "*a light, upside down*".
//    Once a quarter of a day to each diver. The first time, a message.
//  - THE TUBESHOULDER (the curtain, by day): a little dark fish with a tube on each shoulder that squirts a cloud of
//    blue light when something comes for it. It squirts for divers too: a creature closing on a diver within TubeNear
//    of it is blinded and held still for TubeHold ticks, "*a cloud of blue light*". Then it rests TubeRest. The first
//    time, a message.
//  - THE CUSK EEL (the brine lake, by day): a pale soft eel-shaped fish of the deepest floors there are, that burrows
//    head first into the salt mud at the lake's edge. What it throws up is salt: a diver within five cells can pick up
//    CuskSaltMin to CuskSaltMax sea salt, "*salt mud*". Once a quarter of a day to each diver. The first time, a message.
//  - THE SEA SCORPION (the fossil bed, by day): a eurypterid, as long as a man's arm, older than the fish, that digs
//    with its two broad paddles in the soft stone for worms. One time in ScorpFossil what it digs out is a fossil (one
//    OS_PitFossil), else a diver within five cells who watched it learns where the bed is soft (Mining +ScorpXp),
//    "*it digs*". Once a quarter of a day to each diver. The first time, a message.
//
// ErrorOnce 81241457 (81241458 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXLV
    {
        public const string Whip = "Fish_Pit_Whipnose", Tube = "Fish_Pit_Tubeshoulder", Cusk = "Fish_Pit_CuskEel", Scorp = "Fish_Pit_Eurypterid";
        public const string WhipThought = "OS_PitThought_WhipnoseLight", Salt = "OS_SeaSalt", Fossil = "OS_PitFossil";
        public const float Reach = 5f, TubeNear = 6f, TubeSees = 4f, ScorpXp = 200f;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250, TubeHold = 180, TubeRest = 1200, CuskSaltMin = 2, CuskSaltMax = 4, ScorpFossil = 3;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool whipTold, tubeTold, cuskTold, scorpTold;
        static Map last;

        static readonly Color Lure = new Color(0.6f, 0.8f, 1f), Cloud = new Color(0.5f, 0.75f, 1f), SaltMud = new Color(0.95f, 0.92f, 0.85f), Stone = new Color(0.85f, 0.75f, 0.55f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); whipTold = tubeTold = cuskTold = scorpTold = false; last = map; }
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
                    if (d == Whip) Lit(f, divers, now, 1);
                    else if (d == Tube) Squirted(f, all, divers, now);
                    else if (d == Cusk) Burrowed(f, divers, now, 3);
                    else if (d == Scorp) Dug(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XLV (" + d + "): " + e, 81241457); }
            }
        }

        static bool Mine(string d) { return d == Whip || d == Tube || d == Cusk || d == Scorp; }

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

        static void Give(Map map, IntVec3 at, ThingDef def, int n)
        {
            if (def == null || n <= 0) return;
            Thing t = ThingMaker.MakeThing(def);
            t.stackCount = Mathf.Min(n, def.stackLimit);
            GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
        }

        // ---- the whipnose: a little light going by upside down
        static void Lit(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail(WhipThought);
            if (th == null) { rest[f.thingIDNumber] = now + PerQuarter; return; }
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(th);
                Acted(f, p, kind, now, "*a light, upside down*", Lure);
                Told(ref whipTold, "In the pressing dark a little blue light came along the floor past " + p.LabelShort + ", bobbing, at the end of a line; and the line went up and up, four times longer than anything should be, to an anglerfish swimming upside down with its belly to the ceiling, trailing its lure along the bottom like a child with a toy on a string. A whipnose. " + p.LabelShort + " laughed out loud in their helmet.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the tubeshoulder: a cloud of blue light between a diver and what is coming for them
        static void Squirted(FishPawn t, IReadOnlyList<Pawn> all, List<Pawn> divers, int now)
        {
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn w = all[i] as FishPawn;
                if (w == null || w == t || w.Dead || w.Downed || !w.Spawned || w.Fish == null || w.Faction != null) continue;
                if (Mine(w.Fish.defName) || PitLeviathan.Is(w.Fish.defName)) continue;
                if (w.stances == null || w.stances.stunner == null || w.stances.stunner.Stunned) continue;
                if (!w.Position.InHorDistOf(t.Position, TubeNear)) continue;
                Pawn near = null;
                for (int k = 0; k < divers.Count && near == null; k++)
                    if (Diver(divers[k]) && divers[k].Position.InHorDistOf(w.Position, TubeSees) && w.mindState != null && w.mindState.enemyTarget == divers[k]) near = divers[k];
                if (near == null) continue;
                w.stances.stunner.StunFor(TubeHold, t, false, false);
                rest[t.thingIDNumber] = now + TubeRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(t.DrawPos, t.Map, "*a cloud of blue light*", Cloud, 3f);
                Told(ref tubeTold, "In the curtain a little dark fish shot between " + near.LabelShort + " and the " + w.LabelShort + " that was coming for them, and squeezed: a cloud of blue light burst out of a tube on its shoulder, so bright the " + w.LabelShort + " stopped dead in it, blind. A tubeshoulder. By the time the light faded the little fish was gone.", w);
                return;
            }
            rest[t.thingIDNumber] = now + Idle;
        }

        // ---- the cusk eel: the salt mud it throws up
        static void Burrowed(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThingDef salt = DefDatabase<ThingDef>.GetNamedSilentFail(Salt);
            if (salt == null) { rest[f.thingIDNumber] = now + PerQuarter; return; }
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                Give(f.Map, p.Position, salt, Rand.RangeInclusive(CuskSaltMin, CuskSaltMax));
                Acted(f, p, kind, now, "*salt mud*", SaltMud);
                Told(ref cuskTold, "By the brine lake's edge a pale soft fish like an eel with a beard under its chin put its head down into the mud beside " + p.LabelShort + " and went in, wriggling, all the way, and the mud it threw up behind it dried white in a moment: salt. A cusk eel, of the deepest floors there are. " + p.LabelShort + " scraped up a handful.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the sea scorpion: it digs in the soft stone, and sometimes what it digs out is old
        static void Dug(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                ThingDef fossil = DefDatabase<ThingDef>.GetNamedSilentFail(Fossil);
                bool found = fossil != null && Rand.RangeInclusive(1, ScorpFossil) == 1;
                if (found) Give(f.Map, p.Position, fossil, 1);
                else
                {
                    if (p.skills == null) continue;
                    SkillRecord sk = p.skills.GetSkill(SkillDefOf.Mining);
                    if (sk == null || sk.TotallyDisabled) continue;
                    sk.Learn(ScorpXp, true);
                }
                Acted(f, p, kind, now, "*it digs*", Stone);
                Told(ref scorpTold, "In the fossil bed something as long as " + p.LabelShort + "'s arm came walking over the stone on six legs, armoured, with two broad paddles at the back and a spike of a tail, and began to dig with the paddles in the soft stone for worms. A sea scorpion, older than the fish. " + (found ? "Out of the hole it made rolled a stone with a shell in it, and it did not want it." : p.LabelShort + " watched where it dug, and learned where the bed is soft."), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
