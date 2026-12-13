// LAYER THREE'S NEW LIFE (sea-life variety round, 13 Dec: "some layers still have too little variety of sea life"). Four
// creatures join the third layer, one to each of its seasons, and each one does a thing of its own. Every 250 ticks on
// a cesspit layer, from PitHunt. Kept while the layer is (not saved), like layer two's.
//
//  - THE DUMBO OCTOPUS (the twilight shelf, at night). A soft pale-pink octopus the size of a fist that flies with two
//    fins like ears. It is drawn to a diver's lamp: a diver who stands still with one within a cell and a half may
//    have it settle on their helmet and sit there flapping ("sat on the helmet"), which they will not forget: a good
//    memory for a day (OS_PitDumboVisit, +6). Once a day a diver; the first time in a dive, a message.
//  - THE BLANKET OCTOPUS (the bloom, by day). A female trailing a cape of violet and blue many times her length. She
//    tears the arms off the bloom's stinging jellies and keeps them: a man o' war or lantern jelly within three cells
//    is torn up and gone ("torn up"), and for the next ten minutes or so she is armed with its threads: a hunter that
//    comes within two cells of her is lashed (6 burn, a three-second stun, "lashed"), at most once every ten seconds.
//    The first time she arms herself, a message.
//  - THE PLACODUS (the amber sea, by day, when the ammonites are out). A reptile from the oldest seas, a stout
//    lizard with paddle legs and a mouth paved with flat teeth like cobbles, that eats shellfish. It goes after the
//    shelled things (whatever pulls into a shell when hurt, no bigger than half as big again as itself): it swims to
//    one within eight cells and crushes it ("CRUNCH", 30 crush), which leaves the meat for the taking. Once every
//    forty seconds or so. The first time, a message.
//  - THE NARWHAL (the aurora, by day, in a pod). A grey-spotted whale with one long spiral tusk. A pod keeps its own:
//    when a hunter is within three cells of a diver and a narwhal within eight of the hunter, the narwhal drives at
//    it with the tusk (14 stab, a two-second stun, "tusked"). Once every half a minute or so each; the first time, a
//    message.
//
// ErrorOnce 81241090 to 81241091. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitLayerThreeLife
    {
        public const string Dumbo = "Fish_Pit_DumboOctopus", Blanket = "Fish_Pit_BlanketOctopus", Placodus = "Fish_Pit_Placodus", Narwhal = "Fish_Pit_Narwhal";
        public const string DumboMemory = "OS_PitDumboVisit";
        public const float Beside = 1.5f, SitChance = 0.2f, TearReach = 3f, LashReach = 2f, CrushSmell = 8f, Bite = 1.6f, GuardReach = 3f, PodReach = 8f;
        public const int SitRest = 60000, ArmedFor = 2500, TearRest = 3000, LashRest = 600, LashStun = 180, LashDamage = 6;
        public const int CrushRest = 2500, CrushDamage = 30, TuskRest = 1800, TuskDamage = 14, TuskStun = 120;
        static readonly string[] Stingers = { "Fish_Pit_ManOWar", "Fish_Pit_LanternJelly" };
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> sat = new Dictionary<int, int>();        // diver id -> tick a dumbo last sat on them
        static readonly Dictionary<int, int> armed = new Dictionary<int, int>();      // blanket octopus id -> tick her threads are spent
        static bool sitTold, armTold, crushTold, tuskTold;
        static Map last;

        static readonly Color Pink = new Color(1f, 0.78f, 0.82f), Violet = new Color(0.8f, 0.6f, 1f), Bone = new Color(0.95f, 0.85f, 0.6f), Tusk = new Color(0.92f, 0.95f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); sat.Clear(); armed.Clear(); lastLash.Clear(); sitTold = armTold = crushTold = tuskTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                string d = f.Fish.defName;
                if (d != Dumbo && d != Blanket && d != Placodus && d != Narwhal) continue;
                if (mine == null) mine = new List<FishPawn>();
                mine.Add(f);
            }
            if (mine == null) return;
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < mine.Count; i++)
            {
                FishPawn f = mine[i];
                if (!f.Spawned || f.Dead || f.Downed || Stunned(f)) continue;
                string d = f.Fish.defName;
                try
                {
                    if (d == Blanket) Lash(f, all, now);              // her threads work whatever she is resting from
                    int at;
                    if (rest.TryGetValue(f.thingIDNumber, out at) && now < at) continue;
                    if (d == Dumbo) Sit(f, all, now);
                    else if (d == Blanket) Tear(f, all, now);
                    else if (d == Placodus) Crush(f, all, now);
                    else Guard(f, all, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] layer three's new life (" + d + "): " + e, 81241090); }
            }
        }

        static bool Diver(Pawn p)
        {
            return p != null && !p.Dead && !p.Downed && p.Spawned && p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike;
        }

        static bool Still(Pawn p)
        {
            return p.pather == null || !p.pather.Moving;
        }

        static bool Stunned(Pawn p)
        {
            return p.stances != null && p.stances.stunner != null && p.stances.stunner.Stunned;
        }

        static bool Wild(FishPawn f)
        {
            return f != null && !f.Dead && !f.Downed && f.Spawned && f.Fish != null && f.Faction == null;
        }

        // a hunter: a wild predator that is not a leviathan
        static bool Hunter(FishPawn f)
        {
            return Wild(f) && f.RaceProps.predator && PitLeviathan.Of(f) == null;
        }

        static Pawn DiverNear(IReadOnlyList<Pawn> all, IntVec3 at, float r)
        {
            for (int i = 0; i < all.Count; i++) if (Diver(all[i]) && all[i].Position.InHorDistOf(at, r)) return all[i];
            return null;
        }

        static void Stun(Pawn p, int ticks, Thing by)
        {
            if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(ticks, by, false, true, false);
        }

        // ---- the dumbo octopus: settles on the helmet of a diver who stands still
        static void Sit(FishPawn o, IReadOnlyList<Pawn> all, int now)
        {
            ThoughtDef memory = DefDatabase<ThoughtDef>.GetNamedSilentFail(DumboMemory);
            if (memory == null) return;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (!Diver(p) || !Still(p) || !p.Position.InHorDistOf(o.Position, Beside) || p.needs == null || p.needs.mood == null) continue;
                int t;
                if (sat.TryGetValue(p.thingIDNumber, out t) && now - t < SitRest) continue;
                rest[o.thingIDNumber] = now + 600;
                if (!Rand.Chance(SitChance)) return;
                sat[p.thingIDNumber] = now;
                p.needs.mood.thoughts.memories.TryGainMemory(memory);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "sat on the helmet", Pink, 3f);
                if (!sitTold)
                {
                    sitTold = true;
                    Messages.Message("A dumbo octopus, drawn to the lamp, came down out of the twilight flapping its ear fins and settled on " + p.LabelShort + "'s helmet, and sat there a while. " + p.LabelShort + " will not forget it.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
        }

        // ---- the blanket octopus: tears up a stinging jelly and keeps its threads
        static void Tear(FishPawn b, IReadOnlyList<Pawn> all, int now)
        {
            FishPawn jelly = null;
            for (int i = 0; i < all.Count && jelly == null; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f == b || !Wild(f) || Array.IndexOf(Stingers, f.Fish.defName) < 0) continue;
                if (f.Position.InHorDistOf(b.Position, TearReach)) jelly = f;
            }
            if (jelly == null) return;
            rest[b.thingIDNumber] = now + TearRest;
            armed[b.thingIDNumber] = now + ArmedFor;
            string what = jelly.LabelShort;
            Map map = b.Map;
            jelly.Destroy(DestroyMode.Vanish);
            MoteMaker.ThrowText(b.DrawPos, map, "torn up", Violet, 3f);
            if (!armTold)
            {
                armTold = true;
                Messages.Message("A blanket octopus in the bloom tore a " + what + " apart and is holding its stinging threads in her arms like whips. For a while, whatever hunts too close to her will be lashed.",
                    new LookTargets(b), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        static readonly Dictionary<int, int> lastLash = new Dictionary<int, int>();

        static void Lash(FishPawn b, IReadOnlyList<Pawn> all, int now)
        {
            int until, t;
            if (!armed.TryGetValue(b.thingIDNumber, out until) || now >= until) return;
            if (lastLash.TryGetValue(b.thingIDNumber, out t) && now - t < LashRest) return;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f == b || !Hunter(f) || !f.Position.InHorDistOf(b.Position, LashReach)) continue;
                lastLash[b.thingIDNumber] = now;
                MoteMaker.ThrowText(f.DrawPos, b.Map, "lashed", Violet, 2.5f);
                f.TakeDamage(new DamageInfo(DamageDefOf.Burn, LashDamage, 0f, -1f, b));
                if (!f.Dead && f.Spawned) Stun(f, LashStun, b);
                return;
            }
        }

        // ---- the placodus: swims to a shelled thing and crushes it
        static void Crush(FishPawn k, IReadOnlyList<Pawn> all, int now)
        {
            if (k.InMentalState || k.jobs == null || k.CurJobDef == JobDefOf.Flee || k.CurJobDef == JobDefOf.AttackMelee) return;
            FishPawn prey = null; float pd = 1e9f;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f == k || !Wild(f) || PitLeviathan.Of(f) != null || (PitWays.Of(f.Fish.defName) & PitWays.ShellUp) == 0) continue;
                if (f.BodySize > k.BodySize * 1.5f) continue;
                float dd = (f.Position - k.Position).LengthHorizontalSquared;
                if (dd > CrushSmell * CrushSmell || dd >= pd) continue;
                prey = f; pd = dd;
            }
            if (prey == null) return;
            if (!prey.Position.InHorDistOf(k.Position, Bite))
            {
                if (k.CurJobDef != JobDefOf.Goto && Rand.Chance(0.6f) && k.CanReach(prey, PathEndMode.Touch, Danger.Deadly))
                    k.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, prey.Position), JobCondition.InterruptForced);
                return;
            }
            rest[k.thingIDNumber] = now + CrushRest;
            string what = prey.LabelShort;
            Map map = k.Map;
            if (k.rotationTracker != null) k.rotationTracker.FaceTarget(prey);
            MoteMaker.ThrowText(prey.DrawPos, map, "CRUNCH", Bone, 3f);
            prey.TakeDamage(new DamageInfo(DamageDefOf.Crush, CrushDamage, 1f, -1f, k));
            if (!crushTold)
            {
                crushTold = true;
                Messages.Message("A placodus in the amber sea took a " + what + " in its mouth of flat cobble teeth and crushed it, shell and all. Where it feeds there is shell meat lying about for the taking.",
                    new LookTargets(k), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ---- the narwhal: drives its tusk into a hunter that is on a diver
        static void Guard(FishPawn n, IReadOnlyList<Pawn> all, int now)
        {
            FishPawn hunter = null; Pawn guarded = null;
            for (int i = 0; i < all.Count && hunter == null; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || !Hunter(f) || !f.Position.InHorDistOf(n.Position, PodReach)) continue;
                Pawn d = DiverNear(all, f.Position, GuardReach);
                if (d == null) continue;
                hunter = f; guarded = d;
            }
            if (hunter == null) return;
            rest[n.thingIDNumber] = now + TuskRest;
            Map map = n.Map;
            string what = hunter.LabelShort;
            if (n.rotationTracker != null) n.rotationTracker.FaceTarget(hunter);
            MoteMaker.ThrowText(hunter.DrawPos, map, "tusked", Tusk, 3f);
            hunter.TakeDamage(new DamageInfo(DamageDefOf.Stab, TuskDamage, 1f, -1f, n));
            if (!hunter.Dead && hunter.Spawned) Stun(hunter, TuskStun, n);
            if (!tuskTold)
            {
                tuskTold = true;
                Messages.Message("A narwhal of the pod in the aurora drove its long tusk into the " + what + " that was going for " + guarded.LabelShort + ". The pod keeps its own, and it seems to count the diver among them.",
                    new LookTargets(guarded), MessageTypeDefOf.PositiveEvent, false);
            }
        }
    }
}
