// THE STRATUM'S NEW LIFE, XLII (sea-life variety round, 14 Dec). A fifth creature by day for four more of the places
// most dived, the second layer's sunken city, whale fall and brinicle field and the third's twilight shelf, each with
// a use of its own to a diver, the same way as XLI (PitStratumLifeXLI.cs). Every 250 ticks on a cesspit layer, from
// PitHunt. Kept while the layer is (not saved).
//
//  - THE MUDLARK CRAB (the sunken city, by day): a little grey crab that sifts the city's gutters and drains for
//    anything bright and carries it about. A diver within five cells is brought what it found: silver MudlarkMin to
//    MudlarkMax, or one time in MudlarkPearl a sea pearl, put down at their feet, "*clink*". Once a quarter of a day to
//    each diver. The first time, a message.
//  - THE CARRION AMPHIPOD (the whale fall, by day): a swarm of pale amphipods, each no bigger than a grain of rice and
//    a million of them, that strips anything dead to the bone in an hour. Whatever has begun to rot within SwarmReach
//    of it (a creature's body, not a person's, not a leviathan's, not one in a stockpile) is stripped and gone, two at
//    most at a time, "*the swarm strips it*". The first time, a message.
//  - THE SALMON SHARK (the brinicle field, by day): a stout little shark that keeps its own body warm in the coldest
//    water there is, and comes up against a cold diver like a stove. A diver within five cells who is chilled
//    (hypothermia) is warmed (severity less SharkWarm), "*warm*". Once in WarmGap ticks to each diver. The first time,
//    a message.
//  - THE SPOOKFISH (the twilight shelf, by day): a little fish whose eyes have mirrors in them, which gather the faint
//    blue light from below and focus it, the only eyes in the sea that work so. A diver within five cells, seeing the
//    light caught in its eyes, understands something about lenses (Intellectual +SpookXp), "*glint*". Once a quarter
//    of a day to each diver. The first time, a message.
//
// ErrorOnce 81241415 (81241416 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXLII
    {
        public const string Mudlark = "Fish_Pit_MudlarkCrab", Amphipod = "Fish_Pit_CarrionAmphipod", Shark = "Fish_Pit_SalmonShark", Spook = "Fish_Pit_Spookfish";
        public const float Reach = 5f, SwarmReach = 6f, SharkWarm = 0.12f, SpookXp = 150f;
        public const int PerQuarter = 15000, WarmGap = 2500, FishRest = 2500, Idle = 250, SwarmRest = 600, MudlarkMin = 2, MudlarkMax = 6, MudlarkPearl = 6, SwarmMost = 2;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool mudTold, swarmTold, sharkTold, spookTold;
        static Map last;

        static readonly Color Silver = new Color(0.85f, 0.88f, 0.92f), Bone = new Color(0.9f, 0.85f, 0.75f), Warm = new Color(1f, 0.7f, 0.5f), Blue = new Color(0.6f, 0.75f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); mudTold = swarmTold = sharkTold = spookTold = false; last = map; }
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
                    if (d == Mudlark) Found(f, divers, now, 2);
                    else if (d == Amphipod) Stripped(f, now);
                    else if (d == Shark) Warmed(f, divers, now, 4);
                    else if (d == Spook) Taught(f, divers, now, 5, SkillDefOf.Intellectual, SpookXp, "*glint*", Blue, ref spookTold, "On the twilight shelf, where the only light is the faint blue coming up from below, a little fish turned to look at {0}, and they saw the light caught in its eyes and gathered and sent back, the way a lamp's mirror does it; there are mirrors in its eyes, and it is the only thing in the sea that sees that way. A spookfish. {0} has been drawing lenses ever since.");
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XLII (" + d + "): " + e, 81241415); }
            }
        }

        static bool Mine(string d) { return d == Mudlark || d == Amphipod || d == Shark || d == Spook; }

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

        static void Told(ref bool told, string text, Pawn p)
        {
            if (told) return;
            told = true;
            Messages.Message(text, new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Acted(FishPawn f, Pawn p, int kind, int now, string mote, Color col)
        {
            Served(p, kind, now);
            rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
            MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
        }

        // ---- the spookfish: something learnt
        static void Taught(FishPawn f, List<Pawn> divers, int now, int kind, SkillDef skill, float xp, string mote, Color col, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(skill);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(xp, true);
                Acted(f, p, kind, now, mote, col);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the mudlark crab: what it found in the drains
        static void Found(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter)) continue;
                bool pearl = Rand.RangeInclusive(1, MudlarkPearl) == 1;
                ThingDef what = pearl ? DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaPearl") : ThingDefOf.Silver;
                if (what == null) { what = ThingDefOf.Silver; pearl = false; }
                Thing t = ThingMaker.MakeThing(what);
                t.stackCount = pearl ? 1 : Rand.RangeInclusive(MudlarkMin, MudlarkMax);
                GenPlace.TryPlaceThing(t, p.Position, f.Map, ThingPlaceMode.Near);
                Acted(f, p, kind, now, "*clink*", Silver);
                Told(ref mudTold, "A little grey crab came sidling out of a drain in the sunken city with something bright held up in its claw, and put it down at " + p.LabelShort + "'s feet, and went back for more: " + (pearl ? "a pearl" : "a few old coins") + ", out of the gutters of a town nobody has a name for. A mudlark crab. It sifts the whole city.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the carrion amphipod: what has begun to rot, stripped
        static void Stripped(FishPawn f, int now)
        {
            Map map = f.Map;
            int n = 0;
            List<Thing> corpses = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            for (int i = corpses.Count - 1; i >= 0 && n < SwarmMost; i--)
            {
                Corpse c = corpses[i] as Corpse;
                if (c == null || !c.Spawned || c.InnerPawn == null || !c.Position.InHorDistOf(f.Position, SwarmReach)) continue;
                if (c.InnerPawn.RaceProps.Humanlike || PitLeviathan.Of(c.InnerPawn) != null || c.IsInAnyStorage()) continue;
                if (c.GetRotStage() == RotStage.Fresh) continue;
                MoteMaker.ThrowText(c.DrawPos, map, "*the swarm strips it*", Bone, 3f);
                Pawn near = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (p.Position.InHorDistOf(c.Position, 20f)) { near = p; break; }
                if (near != null) Told(ref swarmTold, "A pale cloud came down over a rotting body at the whale fall, a million amphipods each no bigger than a grain of rice, and when it lifted again there was nothing there but clean bone, and then not even that. Carrion amphipods. Nothing lies about long at the whale fall.", near);
                c.Destroy(DestroyMode.Vanish);
                n++;
            }
            rest[f.thingIDNumber] = now + (n > 0 ? SwarmRest : Idle);
        }

        // ---- the salmon shark: a chilled diver warmed
        static void Warmed(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, WarmGap)) continue;
                Hediff cold = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
                if (cold == null) continue;
                cold.Severity = Mathf.Max(0f, cold.Severity - SharkWarm);
                if (cold.Severity <= 0.001f) p.health.RemoveHediff(cold);
                Acted(f, p, kind, now, "*warm*", Warm);
                Told(ref sharkTold, "Out in the brinicle field, shaking with cold, " + p.LabelShort + " felt something heavy come up against them out of the blue, and it was warm, as warm as a stove: a stout little shark that keeps its own blood hot in the coldest water there is, and it stayed there, pressed against them, till they had stopped shaking. A salmon shark.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
