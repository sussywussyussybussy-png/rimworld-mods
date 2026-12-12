// CAUGHT IN THE GLASS (round 1553). The glass forest's pillars are glass at last (the layouts had made them marble since
// 9 Dec, so the glass spires of round 1171 never grew: PitPlan.Spire), and in a few of them something is caught: when
// the layer is made, three cells of spire (GenStep_CesspitLayer.caught) are OS_PitGlassSpireCaught instead, a darker
// glass with a shape in it. A colonist who comes within eight cells of one sees it ("something in the glass"; the first
// on a layer, a message), and now and then it glints while a colonist is about. Mined (or broken), it gives its pit
// glass as any spire does, and what was in it (Find): a little fish caught mid-turn in a lump of glass (OS_PitGlassFish,
// nearly half the time), a fossil (OS_PitFossil), a bubble of old air that gives back a breath to whoever is beside it
// (CesspitBody.Gulp), or a few old coins. A reason to bring a miner down to the glass forest.
// Placed from the genstep (Place); the sighting each 250 ticks from PitHunt (Tick). Per map, not saved: a loaded game
// may say "something in the glass" again. ErrorOnce 81237540 to 81237542. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    // a spire with something in it: when it is broken up, what was in it comes out
    public class Building_PitCaughtSpire : Mineable
    {
        public override void DeSpawn(DestroyMode mode = DestroyMode.Vanish)
        {
            Map map = Map;
            IntVec3 at = Position;
            base.DeSpawn(mode);
            if (mode != DestroyMode.KillFinalize || map == null) return;
            try { PitCaughtGlass.Find(map, at); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] what was caught in the glass: " + e, 81237541); }
        }
    }

    public static class PitCaughtGlass
    {
        public const string Caught = "OS_PitGlassSpireCaught", GlassFish = "OS_PitGlassFish", Fossil = "OS_PitFossil";
        public const float SeeRange = 8f, GlintRange = 14f, AirBack = 0.3f;
        static readonly HashSet<int> seen = new HashSet<int>();       // caught spires a colonist has seen
        static readonly HashSet<int> told = new HashSet<int>();       // layer maps whose first sighting had its message

        // from the genstep: a few cells of spire, each with open floor beside it, made caught ones, well apart
        public static void Place(Map map, ThingDef spire, ThingDef caught, int count)
        {
            var cand = new List<IntVec3>();
            foreach (IntVec3 c in map.AllCells)
            {
                Building b = c.GetEdifice(map);
                if (b == null || b.def != spire) continue;
                bool open = false;
                for (int i = 0; i < 4 && !open; i++)
                {
                    IntVec3 n = c + GenAdj.CardinalDirections[i];
                    if (n.InBounds(map) && n.GetEdifice(map) == null && n.Walkable(map)) open = true;
                }
                if (open) cand.Add(c);
            }
            cand.Shuffle();
            var put = new List<IntVec3>();
            for (int i = 0; i < cand.Count && put.Count < count; i++)
            {
                IntVec3 c = cand[i];
                bool close = false;
                for (int j = 0; j < put.Count; j++) if (put[j].InHorDistOf(c, 25f)) { close = true; break; }
                if (close) continue;
                Building b = c.GetEdifice(map);
                if (b != null) b.Destroy(DestroyMode.Vanish);
                GenSpawn.Spawn(caught, c, map);
                put.Add(c);
            }
        }

        // every 250 ticks on a layer: a colonist near enough sees the shape in the glass; and it glints now and then
        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Caught);
            if (def == null) return;
            List<Thing> spires = map.listerThings.ThingsOfDef(def);
            if (spires.Count == 0) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            for (int i = 0; i < spires.Count; i++)
            {
                Thing s = spires[i];
                if (!s.Spawned || s.Position.Fogged(map)) continue;
                Pawn near = null;
                bool about = false;
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn p = ours[j];
                    if (p.Dead || p.Downed || !p.Awake()) continue;
                    if (p.Position.InHorDistOf(s.Position, GlintRange)) about = true;
                    if (near == null && p.Position.InHorDistOf(s.Position, SeeRange)) near = p;
                }
                if (about && Rand.Chance(0.3f))
                    FleckMaker.ThrowDustPuffThick(s.DrawPos + new Vector3(Rand.Range(-0.3f, 0.3f), 0f, Rand.Range(-0.3f, 0.3f)), map, Rand.Range(0.4f, 0.7f), new Color(1f, 0.93f, 0.7f, 0.7f));
                if (near == null || seen.Contains(s.thingIDNumber)) continue;
                if (seen.Count > 500) seen.Clear();
                seen.Add(s.thingIDNumber);
                MoteMaker.ThrowText(s.DrawPos, map, "something in the glass", new Color(0.8f, 0.95f, 1f), 3f);
                if (told.Contains(map.uniqueID)) continue;
                told.Add(map.uniqueID);
                Messages.Message(near.LabelShort + " has seen something in one of the glass spires: a dark shape in the middle of the glass, quite still, as if the glass had set round it while it was looking the other way. Mining the spire would get it out.",
                    new LookTargets(s), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // the spire broken: what was in it
        public static void Find(Map map, IntVec3 at)
        {
            float roll = Rand.Value;
            Thing t = null;
            string what;
            if (roll < 0.45f)
            {
                ThingDef fd = DefDatabase<ThingDef>.GetNamedSilentFail(GlassFish);
                if (fd != null) t = ThingMaker.MakeThing(fd);
                what = "A little fish came out of the glass spire still in its own lump of glass, caught halfway through a turn.";
            }
            else if (roll < 0.7f)
            {
                ThingDef fd = DefDatabase<ThingDef>.GetNamedSilentFail(Fossil);
                if (fd != null) t = ThingMaker.MakeThing(fd);
                what = "In the middle of the glass spire was a fossil, a shell from a sea before this one, that the glass had kept since.";
            }
            else if (roll < 0.9f)
            {
                what = "The glass spire broke open on a bubble of old air, kept in it since the glass set. It went up in a wobbling silver ball.";
                FleckMaker.ThrowDustPuffThick(at.ToVector3Shifted(), map, 1.4f, new Color(0.9f, 0.97f, 1f, 0.8f));
                MoteMaker.ThrowText(at.ToVector3Shifted(), map, "a breath of old air", new Color(0.8f, 0.95f, 1f), 3f);
                IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count; i++)
                {
                    Pawn p = ours[i];
                    if (p.Dead || !p.Position.InHorDistOf(at, 2.5f)) continue;
                    if (CesspitBody.Gulp(p, AirBack)) { what += " " + p.LabelShort + " got a mouthful of it before it was gone."; break; }
                }
            }
            else
            {
                t = ThingMaker.MakeThing(ThingDefOf.Silver);
                t.stackCount = Rand.RangeInclusive(15, 35);
                what = "A handful of old coins fell out of the glass spire, dropped by someone when the glass was still water.";
            }
            if (t != null) GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
            if (map.mapPawns.FreeColonistsSpawnedCount > 0)
                Messages.Message(what, t != null ? new LookTargets(t) : new LookTargets(at, map), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
