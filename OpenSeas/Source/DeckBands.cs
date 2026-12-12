// Nobody stands on a deck's copied level (the user, 12 Dec: "this guy is teleporting all over the place after he
// got on a raft ... now he's walking on the ocean").
//
// A ship's deck made before DeckLevels was stacked into levels by As Above, So Below: the raft's deck is 27 x 128 in
// two levels, the real deck and a copy of it 64 cells off. A pawn put in the copy (a level crossing, a teleport, Perspective
// Shift's walking) is on the deck map but drawn far out over the sea from the ship, walks on the water there and finds
// no path anywhere. Every quarter second, whoever (and whatever) is on a deck outside the deck's own level is put back on the same
// spot of the real deck, or the nearest place to stand on it. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class DeckBands
    {
        static readonly HashSet<int> told = new HashSet<int>();
        static readonly List<Thing> stray = new List<Thing>();

        public static void Tick(int now)
        {
            if (now % 15 != 0) return;
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
            {
                Map m = maps[i];
                try { if (Decks.IsDeck(m) && Bands.IsBanded(m)) Gather(m); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] keeping a deck's people on its own level: " + e.Message, 0x0DEC4B5); }
            }
        }

        static void Gather(Map deck)
        {
            CellRect floor = Bands.SeaRect(deck);
            if (floor.Width <= 0 || floor.Height <= 0 || (floor.Width >= deck.Size.x && floor.Height >= deck.Size.z)) return;
            stray.Clear();
            foreach (Pawn p in deck.mapPawns.AllPawnsSpawned)
                if (!floor.Contains(p.Position) && p.GetType().Name.IndexOf("Vehicle", StringComparison.Ordinal) < 0) stray.Add(p);
            foreach (Thing t in deck.listerThings.ThingsInGroup(ThingRequestGroup.HaulableEver))
                if (t.Spawned && !floor.Contains(t.Position)) stray.Add(t);
            for (int k = 0; k < stray.Count; k++)
            {
                Thing t = stray[k];
                IntVec3 to = Bands.ToSurface(deck, t.Position);
                if (!Stand(deck, floor, ref to)) continue;
                Pawn p = t as Pawn;
                if (p != null)
                {
                    if (p.pather != null) p.pather.StopDead();
                    p.Position = to;
                    p.Notify_Teleported(true, false);
                    if (p.jobs != null && p.jobs.curJob != null && p.Drafted) p.jobs.EndCurrentJob(JobCondition.InterruptForced, false);
                }
                else
                {
                    t.DeSpawn();
                    GenPlace.TryPlaceThing(t, to, deck, ThingPlaceMode.Near);
                }
                if (!told.Contains(deck.uniqueID))
                {
                    told.Add(deck.uniqueID);
                    Log.Message("[Open Seas] " + t.LabelShort + " was on a copy of a ship's deck (map " + deck.uniqueID + ", " + deck.Size.x + "x" + deck.Size.z
                        + ", stacked by As Above, So Below before it was kept off decks) and is put back on the deck itself at " + to + ". Shown once per deck.");
                }
            }
            stray.Clear();
        }

        // the cell itself if one can stand there on the real deck, else the nearest such cell
        static bool Stand(Map deck, CellRect floor, ref IntVec3 c)
        {
            if (floor.Contains(c) && c.Standable(deck)) return true;
            for (int i = 1; i < GenRadial.NumCellsInRadius(30f); i++)
            {
                IntVec3 q = c + GenRadial.RadialPattern[i];
                if (floor.Contains(q) && q.InBounds(deck) && q.Standable(deck)) { c = q; return true; }
            }
            return false;
        }
    }
}
