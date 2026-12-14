// SPECIES EVENTS, II (13 Dec). More things that happen in the cesspit because of one kind of creature and no other, the
// same way as the first five (PitSpeciesEvents.cs): rare, seen at most once a dive (once a creature, where it says so),
// and only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved: a
// new dive can see it all again.
//
//  - THE PUNCH (the mantis shrimp, the reef): a mantis shrimp within eight cells of a diver, one check in twenty-five,
//    strikes. Its club moves so fast the water boils and flashes behind it. If there is a wild crab within six cells of
//    it, the crab is cracked open and killed (its body left there for the taking); if not, it strikes the diver's gear
//    instead: one worn thing loses up to eight hit points (never the last). Once a shrimp. A message.
//  - THE BLOOM (the moon jelly, the moon layer): at night (21 to 4), a moon jelly within twelve cells of a diver, one
//    check in twenty, and the bloom comes up: four to six moon jellies (the smallest grade) round it. Once a dive. A
//    message.
//  - THE CARRION HERD (the sea pig, the deep plain): with a sea pig anywhere on the layer, a rotting wild animal's body
//    within fifteen cells of a diver, one check in fifteen: the herd comes and eats it to nothing. Never a leviathan's,
//    never a colonist's or a tame animal's, never a fresh one. Once a body. A message.
//  - THE OFFERING (the leopard seal, the ice shelf): a leopard seal within ten cells of a diver, one check in
//    twenty-five, catches a small wild creature within twenty cells of it (body size 0.6 or less, never a leviathan)
//    and brings it to the diver, and leaves it at their feet. Once a seal. A message.
//  - THE CLOAK (the vampire squid, the black water): a vampire squid within eight cells of a diver, one check in
//    twenty, turns itself inside out and throws a cloud of glowing blue from its arm tips: every diver within eight
//    cells is the better for it (OS_PitThought_SawVampireGlow, +3, half a day). Once a squid. A message.
//
// ErrorOnce 81241165 (81241166 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsII
    {
        public const string Mantis = "Fish_Pit_MantisShrimp", MoonJelly = "Fish_Pit_MoonJelly", SeaPig = "Fish_Pit_SeaPig",
            LeopardSeal = "Fish_Pit_LeopardSeal", Vampire = "Fish_Pit_VampireSquid", GlowThought = "OS_PitThought_SawVampireGlow";
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1250; return; }    // half a check after the first file's
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            List<FishPawn> mantis = null, jellies = null, seals = null, vampires = null; bool pigs = false;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                string d = f.Fish.defName;
                if (d == Mantis) Add(ref mantis, f);
                else if (d == MoonJelly) Add(ref jellies, f);
                else if (d == LeopardSeal) Add(ref seals, f);
                else if (d == Vampire) Add(ref vampires, f);
                else if (d == SeaPig) pigs = true;
            }
            try
            {
                if (mantis != null) Punch(map, mantis, divers);
                if (jellies != null) Bloom(map, jellies, divers);
                if (pigs) Carrion(map, divers);
                if (seals != null) Offering(map, seals, divers);
                if (vampires != null) Cloak(map, vampires, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (II): " + e, 81241165); }
        }

        static void Add(ref List<FishPawn> list, FishPawn f)
        {
            if (list == null) list = new List<FishPawn>();
            list.Add(f);
        }

        static Pawn Near(List<Pawn> divers, IntVec3 c, float r)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (p != null && p.Spawned && !p.Dead && !p.Downed && p.Position.InHorDistOf(c, r)) return p;
            }
            return null;
        }

        static bool Wild(Pawn q)
        {
            FishPawn f = q as FishPawn;
            return f != null && f.Spawned && !f.Dead && f.Fish != null && f.Faction == null && !PitLeviathan.Is(f.Fish.defName);
        }

        // ---- the punch
        static void Punch(Map map, List<FishPawn> shrimps, List<Pawn> divers)
        {
            for (int i = 0; i < shrimps.Count; i++)
            {
                FishPawn s = shrimps[i];
                string key = "punch" + s.thingIDNumber;
                if (seen.Contains(key)) continue;
                Pawn who = Near(divers, s.Position, 8f);
                if (who == null || !Rand.Chance(1f / 25f)) continue;
                seen.Add(key);
                FishPawn crab = null; float best = 37f;
                IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
                for (int k = 0; k < all.Count; k++)
                {
                    FishPawn q = all[k] as FishPawn;
                    if (q == null || q == s || !Wild(q) || q.Downed || q.Fish.defName.IndexOf("Crab", StringComparison.Ordinal) < 0) continue;
                    float d2 = (q.Position - s.Position).LengthHorizontalSquared;
                    if (d2 < best) { best = d2; crab = q; }
                }
                FleckMaker.ThrowLightningGlow(s.DrawPos, map, 1.4f);
                MoteMaker.ThrowText(s.DrawPos, map, "*CRACK*", new Color(1f, 0.95f, 0.7f), 3f);
                if (crab != null)
                {
                    string what = crab.LabelShort;
                    IntVec3 at = crab.Position;
                    crab.Kill(new DamageInfo(DamageDefOf.Blunt, 99f, 0f, -1f, s));
                    Messages.Message(who.LabelShort + " heard a crack like a shot under the water and saw a little flash of light: a mantis shrimp had struck the " + what + " beside it, its club moving so fast that the water boiled behind it, and cracked it open like a nut. It is dead there, and the shrimp is in no hurry.",
                        new LookTargets(at, map), MessageTypeDefOf.NeutralEvent, false);
                    return;
                }
                Apparel hit = null;
                if (who.apparel != null)
                {
                    List<Apparel> worn = who.apparel.WornApparel;
                    if (worn.Count > 0) hit = worn.RandomElement();
                }
                string tail = ".";
                if (hit != null && hit.def.useHitPoints && hit.HitPoints > 1)
                {
                    int loss = Mathf.Min(8, hit.HitPoints - 1);
                    hit.HitPoints -= loss;
                    tail = ", and the " + hit.LabelNoCount + " has a dent in it now.";
                }
                Messages.Message("A mantis shrimp took " + who.LabelShort + " for a crab and struck: a crack like a shot, a little flash of light where the water boiled behind its club" + tail + " It looked very pleased with itself.",
                    new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
        }

        // ---- the bloom
        static void Bloom(Map map, List<FishPawn> jellies, List<Pawn> divers)
        {
            if (seen.Contains("bloom")) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour > 4 && hour < 21) return;
            for (int i = 0; i < jellies.Count; i++)
            {
                FishPawn j = jellies[i];
                Pawn who = Near(divers, j.Position, 12f);
                if (who == null) continue;
                if (!Rand.Chance(1f / 20f)) return;
                seen.Add("bloom");
                FishInfo info = FishKinds.OfFish(j.Fish);
                if (info == null || info.kind == null) return;
                int n = Rand.RangeInclusive(4, 6), made = 0;
                for (int k = 0; k < n; k++)
                {
                    IntVec3 at;
                    if (!CellFinder.TryFindRandomCellNear(j.Position, map, 4, delegate(IntVec3 c) { return c.Standable(map) && c.GetFirstPawn(map) == null; }, out at)) continue;
                    Pawn young = PawnGenerator.GeneratePawn(info.kind, null);
                    if (young == null) continue;
                    FishGrade.Give(young, 0, FishGrade.RollLook(0));
                    GenSpawn.Spawn(young, at, map, Rot4.Random);
                    FleckMaker.ThrowLightningGlow(at.ToVector3Shifted(), map, 0.6f);
                    made++;
                }
                if (made == 0) return;
                MoteMaker.ThrowText(j.DrawPos, map, "*the bloom*", new Color(0.8f, 0.85f, 1f), 4f);
                Messages.Message("In the dark round " + who.LabelShort + ", where there had been one moon jelly there were suddenly " + (made + 1) + ", pale rings pulsing slowly, coming up out of the floor's dust one after another as if the moon had let go of them. A bloom: they come all at once, or not at all.",
                    new LookTargets(j), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---- the carrion herd
        static void Carrion(Map map, List<Pawn> divers)
        {
            List<Thing> bodies = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            for (int i = 0; i < bodies.Count; i++)
            {
                Corpse c = bodies[i] as Corpse;
                if (c == null || !c.Spawned || c.InnerPawn == null) continue;
                Pawn inner = c.InnerPawn;
                if (inner.RaceProps.Humanlike || inner.Faction != null) continue;
                FishPawn f = inner as FishPawn;
                if (f != null && f.Fish != null && PitLeviathan.Is(f.Fish.defName)) continue;
                if (c.GetRotStage() != RotStage.Rotting) continue;
                string key = "carrion" + c.thingIDNumber;
                if (seen.Contains(key)) continue;
                Pawn who = Near(divers, c.Position, 15f);
                if (who == null || !Rand.Chance(1f / 15f)) continue;
                seen.Add(key);
                string what = inner.LabelShort;
                IntVec3 at = c.Position;
                MoteMaker.ThrowText(c.DrawPos, map, "*the herd*", new Color(1f, 0.8f, 0.85f), 3.5f);
                FleckMaker.ThrowDustPuffThick(c.DrawPos, map, 1.6f, new Color(0.55f, 0.5f, 0.45f));
                c.Destroy(DestroyMode.Vanish);
                Messages.Message("The sea pigs came for the " + what + ": " + who.LabelShort + " saw them come walking across the floor on their little tube legs, a pink herd of them, out of nowhere, to the smell of it, and they ate it down to nothing and walked away again. Nothing goes to waste down there for long.",
                    new LookTargets(at, map), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
        }

        // ---- the offering
        static void Offering(Map map, List<FishPawn> seals, List<Pawn> divers)
        {
            for (int i = 0; i < seals.Count; i++)
            {
                FishPawn s = seals[i];
                string key = "offering" + s.thingIDNumber;
                if (seen.Contains(key)) continue;
                Pawn who = Near(divers, s.Position, 10f);
                if (who == null || !Rand.Chance(1f / 25f)) continue;
                seen.Add(key);
                FishPawn prey = null; float best = 401f;
                IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
                for (int k = 0; k < all.Count; k++)
                {
                    FishPawn q = all[k] as FishPawn;
                    if (q == null || q == s || !Wild(q) || q.BodySize > 0.6f || q.Fish.defName == LeopardSeal) continue;
                    float d2 = (q.Position - s.Position).LengthHorizontalSquared;
                    if (d2 < best) { best = d2; prey = q; }
                }
                if (prey == null) return;
                string what = prey.LabelShort;
                prey.Kill(new DamageInfo(DamageDefOf.Bite, 99f, 0f, -1f, s));
                Corpse body = prey.Corpse;
                if (body != null && body.Spawned)
                {
                    body.DeSpawn();
                    if (!GenPlace.TryPlaceThing(body, who.Position, map, ThingPlaceMode.Near)) GenPlace.TryPlaceThing(body, s.Position, map, ThingPlaceMode.Near);
                }
                MoteMaker.ThrowText(s.DrawPos, map, "*an offering*", new Color(0.85f, 0.95f, 1f), 3.5f);
                Messages.Message("A leopard seal went off after a " + what + ", caught it, and brought it back to " + who.LabelShort + " and let it go at " + who.Possessive() + " feet, and watched. When " + who.Possessive() + " hands didn't take it, it nudged it closer. They do this: as if a diver were a very poor seal that had to be fed, or taught.",
                    new LookTargets(body != null && body.Spawned ? (Thing)body : who), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---- the cloak
        static void Cloak(Map map, List<FishPawn> vampires, List<Pawn> divers)
        {
            for (int i = 0; i < vampires.Count; i++)
            {
                FishPawn v = vampires[i];
                string key = "cloak" + v.thingIDNumber;
                if (seen.Contains(key)) continue;
                Pawn who = Near(divers, v.Position, 8f);
                if (who == null || !Rand.Chance(1f / 20f)) continue;
                seen.Add(key);
                FleckMaker.ThrowLightningGlow(v.DrawPos, map, 2.2f);
                for (int k = 0; k < 5; k++)
                    FleckMaker.ThrowLightningGlow(v.DrawPos + new Vector3(Rand.Range(-1.5f, 1.5f), 0f, Rand.Range(-1.5f, 1.5f)), map, Rand.Range(0.5f, 1.1f));
                MoteMaker.ThrowText(v.DrawPos, map, "*a glowing cloud*", new Color(0.6f, 0.8f, 1f), 3.5f);
                ThoughtDef saw = DefDatabase<ThoughtDef>.GetNamedSilentFail(GlowThought);
                if (saw != null)
                    for (int k = 0; k < divers.Count; k++)
                    {
                        Pawn p = divers[k];
                        if (p == null || p.Dead || !p.Spawned || !p.RaceProps.Humanlike || p.needs == null || p.needs.mood == null) continue;
                        if (p.Position.InHorDistOf(v.Position, 8f)) p.needs.mood.thoughts.memories.TryGainMemory(saw);
                    }
                Messages.Message("A vampire squid, " + who.LabelShort + " too close to it, pulled its webbed arms up over its own head, turning itself inside out into a spiny black ball, and threw a cloud of glowing blue out of its arm tips that hung in the water, sparkling, a long time after it had gone. It isn't a vampire. It eats snow.",
                    new LookTargets(v), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }
    }
}
