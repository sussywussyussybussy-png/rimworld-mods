// THE STRATUM'S NEW LIFE, I (sea-life variety round, 13 Dec). The places of the ninth layer, the stratum below the
// unbottom, each had three creatures a side. These are the first of the ones joining them, one to a place, each with
// a use of its own to a diver: the places most recently worked on come first. Every 250 ticks on a cesspit layer, from
// PitHunt. Kept while the layer is (not saved).
//
//  - THE USHER (the drowned cinema, at night): a splitfin flashlight fish, black, with a light like a torch under each
//    eye that it shutters on and off by turning it down into a pocket of skin, the way an usher's torch goes on and off
//    along the rows. It goes along the rows with it. Any ambusher lying hidden within eight cells of it is caught in the
//    torch and seen (PitAmbush.Reveal), "*the usher's torch finds it*". Once every twenty seconds or so each.
//  - THE WEATHERFISH (the drowned watermill, by day): a long brown loach with barbels round its mouth, that lives in the
//    meal on the mill's flagstones and hoovers it up, and the dust and the muck with it. Up to three bits of filth
//    within four cells of it are gone each time ("swept"). Once every ten seconds or so each.
//  - THE PONYFISH (the drowned lighthouse, at night): a small silver fish with a light inside it that it shows through a
//    window in its side, in flashes, like the lamp. When a hunter within ten cells of it goes for a diver, it flashes,
//    and the diver sees it coming: OS_PitBeamWarned (they move faster for about ten seconds), "*a flash: look out*".
//    Once every twenty seconds or so each, and not twice to the same diver within forty. The first time, a message.
//  - THE GLASS CATFISH (the glass garden, by day): a shoal of little catfish as clear as the garden's glass, the bones
//    and the gut showing through and nothing else. A diver standing in among them (within three cells) is as hard to
//    see as they are: a hunter going for them loses them and stops (its hunt is ended), "*lost in the glass shoal*".
//    Once every fifteen seconds or so each, and not twice for the same diver within forty. The first time, a message.
//
// ErrorOnce 81241126 (81241127 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitStratumLife
    {
        public const string Usher = "Fish_Pit_TorchUsher", Loach = "Fish_Pit_Weatherfish", Pony = "Fish_Pit_Ponyfish", Glass = "Fish_Pit_GlassCatfish";
        public const string WarnedDef = "OS_PitBeamWarned";
        public const float TorchReach = 8f, SweepReach = 4f, WarnReach = 10f, ShoalReach = 3f, HuntReach = 12f;
        public const int TorchRest = 1200, SweepRest = 600, SweepMost = 3, WarnRest = 1200, ShoalRest = 900, PerDiver = 2400;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id -> tick last warned or hidden
        static bool warnTold, shoalTold;
        static Map last;

        static readonly Color Torch = new Color(0.75f, 1f, 0.95f), Meal = new Color(0.95f, 0.9f, 0.8f), Beam = new Color(1f, 0.95f, 0.7f), Clear = new Color(0.85f, 0.95f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); warnTold = shoalTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                string d = f.Fish.defName;
                if (d != Usher && d != Loach && d != Pony && d != Glass) continue;
                if (mine == null) mine = new List<FishPawn>();
                mine.Add(f);
            }
            if (mine == null) return;
            for (int i = 0; i < mine.Count; i++)
            {
                FishPawn f = mine[i];
                if (!f.Spawned || f.Dead || f.Downed || (f.stances != null && f.stances.stunner != null && f.stances.stunner.Stunned)) continue;
                string d = f.Fish.defName;
                try
                {
                    int at;
                    if (rest.TryGetValue(f.thingIDNumber, out at) && now < at) continue;
                    if (d == Usher) TorchOn(f, all, now);
                    else if (d == Loach) Sweep(f, now);
                    else if (d == Pony) Flash(f, all, now);
                    else Shoal(f, all, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life (" + d + "): " + e, 81241126); }
            }
        }

        static bool Diver(Pawn p)
        {
            return p != null && !p.Dead && !p.Downed && p.Spawned && p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike;
        }

        // a wild hunter going for this diver
        static bool HuntingDiver(Pawn h, out Pawn diver)
        {
            diver = null;
            FishPawn f = h as FishPawn;
            if (f == null || f.Dead || f.Downed || !f.Spawned || f.Faction != null || !f.RaceProps.predator || PitLeviathan.Of(f) != null) return false;
            Job j = f.CurJob;
            if (j == null || (j.def != JobDefOf.AttackMelee && j.def != JobDefOf.PredatorHunt)) return false;
            diver = j.targetA.Thing as Pawn;
            return Diver(diver);
        }

        static bool Recently(Pawn p, int now)
        {
            int at;
            return helped.TryGetValue(p.thingIDNumber, out at) && now - at < PerDiver;
        }

        // ---- the usher: its torch finds whatever lies hidden near it
        static void TorchOn(FishPawn u, IReadOnlyList<Pawn> all, int now)
        {
            bool found = false;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn h = all[i];
                if (h == u || !h.Spawned || h.Dead || !PitAmbush.Hidden(h) || !h.Position.InHorDistOf(u.Position, TorchReach)) continue;
                PitAmbush.Reveal(h);
                MoteMaker.ThrowText(h.DrawPos, h.Map, "*the usher's torch finds it*", Torch, 3f);
                found = true;
            }
            if (found) rest[u.thingIDNumber] = now + TorchRest + Rand.Range(-200, 200);
        }

        // ---- the weatherfish: it hoovers the meal and the muck off the flagstones
        static void Sweep(FishPawn w, int now)
        {
            Map map = w.Map;
            int gone = 0;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(w.Position, SweepReach, true))
            {
                if (!c.InBounds(map)) continue;
                List<Thing> here = c.GetThingList(map);
                for (int k = here.Count - 1; k >= 0 && gone < SweepMost; k--)
                {
                    Thing t = here[k];
                    if (t == null || t.def.category != ThingCategory.Filth) continue;
                    t.Destroy(DestroyMode.Vanish);
                    gone++;
                }
                if (gone >= SweepMost) break;
            }
            rest[w.thingIDNumber] = now + SweepRest + Rand.Range(-100, 100);
            if (gone > 0) MoteMaker.ThrowText(w.DrawPos, map, "swept", Meal, 2f);
        }

        // ---- the ponyfish: it flashes when a hunter goes for a diver, and the diver sees it coming
        static void Flash(FishPawn f, IReadOnlyList<Pawn> all, int now)
        {
            HediffDef warned = DefDatabase<HediffDef>.GetNamedSilentFail(WarnedDef);
            if (warned == null) return;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn diver;
                if (!HuntingDiver(all[i], out diver) || !all[i].Position.InHorDistOf(f.Position, WarnReach) || Recently(diver, now) || diver.health == null) continue;
                helped[diver.thingIDNumber] = now;
                Hediff had = diver.health.hediffSet.GetFirstHediffOfDef(warned);
                if (had != null) diver.health.RemoveHediff(had);
                diver.health.AddHediff(warned);
                rest[f.thingIDNumber] = now + WarnRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*a flash*", Beam, 2.5f);
                MoteMaker.ThrowText(diver.DrawPos, diver.Map, "look out", Beam, 2.5f);
                if (!warnTold)
                {
                    warnTold = true;
                    Messages.Message("A little ponyfish in the drowned lighthouse flashed the light inside it, once, like the lamp going round, just as " + all[i].LabelShort + " went for " + diver.LabelShort + ", and " + diver.LabelShort + " saw it coming. For a little while they move quickly.",
                        new LookTargets(diver), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
        }

        // ---- the glass catfish: a diver in among the shoal is lost to a hunter
        static void Shoal(FishPawn g, IReadOnlyList<Pawn> all, int now)
        {
            for (int i = 0; i < all.Count; i++)
            {
                Pawn diver;
                Pawn h = all[i];
                if (!HuntingDiver(h, out diver) || !diver.Position.InHorDistOf(g.Position, ShoalReach) || !h.Position.InHorDistOf(diver.Position, HuntReach) || Recently(diver, now)) continue;
                helped[diver.thingIDNumber] = now;
                if (h.jobs != null) h.jobs.EndCurrentJob(JobCondition.InterruptForced);
                rest[g.thingIDNumber] = now + ShoalRest + Rand.Range(-150, 150);
                MoteMaker.ThrowText(diver.DrawPos, diver.Map, "*lost in the glass shoal*", Clear, 3f);
                if (!shoalTold)
                {
                    shoalTold = true;
                    Messages.Message(h.LabelShort + " went for " + diver.LabelShort + " in the glass garden, and " + diver.LabelShort + " was standing in a shoal of glass catfish, every one of them as clear as the garden's glass, and between them and the glass flowers and the glass sand it lost them and turned away.",
                        new LookTargets(diver), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
        }
    }
}
