// Mother Carey at her nest: where storm gull eggs come from.
//
// This is the small part of her that is built (Design/briefs/mother-carey.md has the whole of her: the fight, the
// mourning storm, the raids are not here). Now and then a wild storm gull builds a nest on the map, away from the
// colony, and lays one egg in it. She circles high over it for as long as it is there. Two things can happen:
//   it is left alone   in a few days it hatches, she leaves with her chick, and she leaves the colony a gift
//                      (RocWorld.careyFriend).
//   it is taken        she knows at once (RocWorld.careyRobbed). While the egg is out under the open sky she stoops
//                      on whoever has it, again and again, and knocks it out of their hands; an egg left lying in
//                      the open she takes back to the nest. Under a roof, or on a ship's deck, it is out of her
//                      reach, and after about a day of that she gives up and goes. The egg is then yours to hatch
//                      (RocYoung.cs).
// She cannot be hurt here: she never comes lower than a stoop, and nothing targets her.
// Her fight is in CareyFight.cs.
// Dev menu (Open Seas): "Mother Carey: fly in over the mouse", "stoop at the mouse" (the stoop hurts), "hunt the egg"
// (spawns one at the mouse if the map has none), "send her away"; and "Storm gull: nest at the mouse".
using System;
using System.Collections.Generic;
using LudeonTK;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public partial class CareySea : MapComponent
    {
        public const int None = 0, Nesting = 1, Robbed = 2, Leaving = 3, Visiting = 4;     // Visiting: called in from the dev menu, circling a spot
        const int Circling = 0, Stooping = 1, Climbing = 2;
        const float Radius = 12f, Speed = 0.17f, Scale = 1.12f;

        public int stage, stageTick, stoops, nextStoop, outOfReach, loose, mode;
        public Thing nest, egg;
        public IntVec3 nestCell = IntVec3.Invalid;
        public Vector2 pos, to;
        public float heading, alt = 2f;
        public bool reclaim, warned;
        float turning;
        bool hitNext;                                                                   // the next stoop hurts, whatever brought it (dev menu)

        public CareySea(Map map) : base(map) { }

        public static CareySea For(Map map) { return map == null ? null : map.GetComponent<CareySea>(); }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref stage, "stage");
            Scribe_Values.Look(ref stageTick, "stageTick");
            Scribe_Values.Look(ref stoops, "stoops");
            Scribe_Values.Look(ref nextStoop, "nextStoop");
            Scribe_Values.Look(ref outOfReach, "outOfReach");
            Scribe_Values.Look(ref loose, "loose");
            Scribe_Values.Look(ref mode, "mode");
            Scribe_References.Look(ref nest, "nest");
            Scribe_References.Look(ref egg, "egg");
            Scribe_Values.Look(ref nestCell, "nestCell", IntVec3.Invalid);
            Scribe_Values.Look(ref pos, "pos");
            Scribe_Values.Look(ref to, "to");
            Scribe_Values.Look(ref heading, "heading");
            Scribe_Values.Look(ref alt, "alt", 2f);
            Scribe_Values.Look(ref reclaim, "reclaim");
            Scribe_Values.Look(ref warned, "warned");
            ExposeFight();
        }

        // ------------------------------------------------------------------ the nest
        public static bool FindNestCell(Map map, out IntVec3 cell)
        {
            cell = IntVec3.Invalid;
            List<Building> built = map.listerBuildings.allBuildingsColonist;
            IntVec3 fallback = IntVec3.Invalid;
            for (int tries = 0; tries < 400; tries++)
            {
                CellRect sky = Bands.SeaRect(map);
                IntVec3 c = new IntVec3(Rand.RangeInclusive(sky.minX, sky.maxX), 0, Rand.RangeInclusive(sky.minZ, sky.maxZ));
                if (c.x < sky.minX + 12 || c.z < sky.minZ + 12 || c.x > sky.maxX - 12 || c.z > sky.maxZ - 12) continue;
                bool ok = true;
                for (int dx = -1; dx <= 1 && ok; dx++)
                    for (int dz = -1; dz <= 1 && ok; dz++)
                    {
                        IntVec3 x = new IntVec3(c.x + dx, 0, c.z + dz);
                        if (!x.Standable(map) || x.Roofed(map) || x.Fogged(map) || Powers.IsWater(x, map) || x.GetEdifice(map) != null) ok = false;
                    }
                if (!ok) continue;
                for (int i = 0; i < built.Count && ok; i++) if ((built[i].Position - c).LengthHorizontalSquared < 20 * 20) ok = false;
                if (!ok) continue;
                // she likes to see the sea from it
                bool shore = false;
                for (int i = 0; i < 16 && !shore; i++)
                {
                    Vector2 d = RocFlight.Dir(i * 22.5f) * 7f;
                    shore = Powers.IsWater(new IntVec3(c.x + Mathf.RoundToInt(d.x), 0, c.z + Mathf.RoundToInt(d.y)), map);
                }
                if (shore) { cell = c; return true; }
                if (!fallback.IsValid) fallback = c;
            }
            cell = fallback;
            return cell.IsValid;
        }

        public static bool MakeNest(Map map, IntVec3 at)
        {
            CareySea s = For(map);
            ThingDef nestDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_GullNest"), eggDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_GullEgg");
            if (s == null || s.stage != None || nestDef == null || eggDef == null) return false;
            if (!at.IsValid && !FindNestCell(map, out at)) return false;
            Thing n = GenSpawn.Spawn(ThingMaker.MakeThing(nestDef), at, map);
            Thing e = GenSpawn.Spawn(ThingMaker.MakeThing(eggDef), at, map);
            try { e.SetForbidden(true, false); } catch { }
            CompGullEgg comp = e.TryGetComp<CompGullEgg>();
            if (comp != null) { comp.progress = Rand.Range(0.15f, 0.3f); comp.brooded = true; }
            s.nest = n; s.egg = e; s.nestCell = at;
            s.stage = Nesting; s.stageTick = 0; s.stoops = 0; s.outOfReach = 0; s.loose = 0; s.mode = Circling; s.warned = false; s.reclaim = false;
            s.ComeIn(RocFlight.Mid(at));
            Find.LetterStack.ReceiveLetter("A storm gull is nesting",
                "A storm gull has come in off the sea - a gull the size of a ship - and built a nest on this coast. There is one egg in it. She will circle over it until it hatches, in a few days.\n\nLeave it alone, and she will leave in peace when it has hatched, and remember that she was let be.\n\nTake the egg, and it can be hatched and raised: a storm gull of your own, big enough to carry a howdah. She will know at once. She will stoop on whoever carries it for as long as it is under the open sky, and take it back if it is dropped. Under a roof it is out of her reach.",
                LetterDefOf.NeutralEvent, new LookTargets(at, map));
            return true;
        }

        // In from the edge of her sky nearest the spot, high.
        void ComeIn(Vector2 mid)
        {
            CellRect sky = Bands.SeaRect(map);
            float w = mid.x - sky.minX, ea = sky.maxX + 1 - mid.x, so = mid.y - sky.minZ, no = sky.maxZ + 1 - mid.y, m = Mathf.Min(Mathf.Min(w, ea), Mathf.Min(so, no));
            pos = m == w ? new Vector2(sky.minX + 2f, mid.y) : (m == ea ? new Vector2(sky.maxX - 1f, mid.y) : (m == so ? new Vector2(mid.x, sky.minZ + 2f) : new Vector2(mid.x, sky.maxZ - 1f)));
            heading = RocFlight.Bearing(mid - pos);
            alt = 2f; mode = Circling; turning = 0f;
        }

        // The egg in her nest has hatched under her. True if it was hers to hatch.
        public bool HatchedInNest(Thing e)
        {
            if (stage != Nesting || e == null || e != egg) return false;
            RocWorld w = RocWorld.Get;
            if (w != null) w.careyFriend = true;
            try
            {
                Thing gold = ThingMaker.MakeThing(ThingDefOf.Gold); gold.stackCount = Rand.RangeInclusive(40, 60);
                GenPlace.TryPlaceThing(gold, nestCell, map, ThingPlaceMode.Near);
                Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver); silver.stackCount = Rand.RangeInclusive(300, 450);
                GenPlace.TryPlaceThing(silver, nestCell, map, ThingPlaceMode.Near);
            }
            catch { }
            egg = null;
            stage = Leaving; stageTick = 0; mode = Circling;
            Find.LetterStack.ReceiveLetter("The egg has hatched",
                "The storm gull's egg hatched in the nest, and nobody touched it. She has taken her chick out to sea.\n\nShe left the nest behind, and what was woven into it: the bright things a gull that size picks up along a coast. She will remember that she was let be here.",
                LetterDefOf.PositiveEvent, new LookTargets(nestCell, map));
            return true;
        }

        // The egg she was robbed of has hatched in the colony's hands: there is nothing left for her to take back.
        public void HatchedAway(Thing e)
        {
            if (stage != Robbed || e == null || e != egg) return;
            egg = null;
            Leave("The egg has hatched, and the storm gull heard it. Her chick will not know her now. She circled once, low, and went out to sea. She will remember this coast.");
        }

        // ------------------------------------------------------------------ the tick
        public override void MapComponentTick()
        {
            if (!partsChecked) { partsChecked = true; try { ClearStrayParts(); } catch { } }
            if (stage == None)
            {
                if (parts.Count > 0) RemoveParts();
                if (Find.TickManager.TicksGame % 2500 == 1234)
                    try { MaybeReturn(); MaybeGift(); } catch (Exception e) { Log.ErrorOnce("[Open Seas] Mother Carey coming back: " + e, 81223317); }
                return;
            }
            try { Step(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the nesting storm gull: " + e, 81223311); }
        }

        void Step()
        {
            int now = Find.TickManager.TicksGame;
            stageTick++;
            if (stage == Fighting)
            {
                FightStep(now);
                if (stage == Fighting) PlaceParts(now);
                return;
            }
            Fly();
            if (stage != None && stage != Leaving) PlaceParts(now); else if (parts.Count > 0) RemoveParts();
            if (now % 30 != 0) return;
            if (stage == Nesting) Watch();
            else if (stage == Robbed) Rage(now);
        }

        Vector2 Around()
        {
            if (stage == Robbed && egg != null && !egg.Destroyed && egg.MapHeld == map) return RocFlight.Mid(egg.PositionHeld);
            return nestCell.IsValid ? RocFlight.Mid(nestCell) : RocFlight.Mid(Bands.SeaCenterCell(map));
        }

        void Fly()
        {
            float turn = 0f, speed = Speed, wantAlt = 2f;
            if (stage == Leaving)
            {
                // out over the nearest edge
                CellRect sky = Bands.SeaRect(map);
                float w = pos.x - sky.minX, e = sky.maxX + 1 - pos.x, s = pos.y - sky.minZ, n = sky.maxZ + 1 - pos.y, m = Mathf.Min(Mathf.Min(w, e), Mathf.Min(s, n));
                float want = m == w ? 270f : (m == e ? 90f : (m == s ? 180f : 0f));
                turn = Turn(want, 2.5f);
                speed = 0.24f;
                if (m < 2.5f || stageTick > 2500) { stage = None; nest = null; egg = null; Gone(); return; }
            }
            else if (mode == Stooping)
            {
                Vector2 r = to - pos;
                float d = r.magnitude;
                turn = Turn(RocFlight.Bearing(r), 4.5f);
                speed = 0.26f;
                if (d < 11f) wantAlt = 0.25f;
                if (d < 1.2f || (d < 3.5f && Vector2.Dot(r, RocFlight.Dir(heading)) < 0f)) { StoopLands(); mode = Climbing; }
            }
            else
            {
                Vector2 c = Around();
                Vector2 r = pos - c;
                float d = r.magnitude;
                Vector2 rn = d > 0.01f ? r / d : RocFlight.Dir(heading);
                Vector2 tan = new Vector2(rn.y, -rn.x);
                Vector2 want = tan + rn * Mathf.Clamp((Radius - d) / Radius, -1f, 1f) * 1.3f;
                turn = Turn(RocFlight.Bearing(want), 2.4f);
                if (mode == Climbing && alt > 1.6f) mode = Circling;
            }
            turning = Mathf.Lerp(turning, turn, 0.08f);
            alt = Mathf.MoveTowards(alt, wantAlt, mode == Stooping ? 0.03f : 0.014f);
            pos += RocFlight.Dir(heading) * speed;
            pos = RocFlight.Clamp(map, pos, 1f);
        }

        float Turn(float want, float rate)
        {
            float d = Mathf.DeltaAngle(heading, want);
            float step = Mathf.Clamp(d, -rate, rate);
            heading = Mathf.Repeat(heading + step, 360f);
            return step / rate;
        }

        // ------------------------------------------------------------------ over the nest
        void Watch()
        {
            bool inNest = egg != null && !egg.Destroyed && egg.Spawned && egg.Map == map && (egg.Position - nestCell).LengthHorizontalSquared <= 2;
            if (nest == null || nest.Destroyed || !inNest) { BeRobbed(); return; }
            CompGullEgg comp = egg.TryGetComp<CompGullEgg>();
            if (comp != null) comp.brooded = true;
            // Someone of the colony by her nest: a warning, then (if they stay) a peck, then the fight.
            Pawn by = null;
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (p.Faction != Faction.OfPlayer || !p.RaceProps.Humanlike || p.Dead || (p.Position - nestCell).LengthHorizontalSquared > 36) continue;
                by = p;
                break;
            }
            if (by == null) { linger = Mathf.Max(0, linger - 30); return; }
            if (!warned)
            {
                warned = true;
                Messages.Message("The storm gull has seen " + by.LabelShort + " by her nest, and come lower. She will let them look, for a while.", new LookTargets(by), MessageTypeDefOf.CautionInput, false);
            }
            int before = linger;
            linger += 30;
            if (before < 1500 && linger >= 1500 && !by.Position.Roofed(map))
            {
                to = RocFlight.Mid(by.Position); mode = Stooping; reclaim = false; hitNext = true;
                Messages.Message("The storm gull has had enough of " + by.LabelShort + " at her nest, and is coming down to peck them. Get away from it.", new LookTargets(by), MessageTypeDefOf.ThreatSmall, false);
            }
            if (linger >= 3000) { linger = 0; StartFight(Fair, by); }
        }

        void BeRobbed()
        {
            RocWorld w = RocWorld.Get;
            if (w != null) w.careyRobbed = true;
            if (egg != null && !egg.Destroyed)
            {
                CompGullEgg comp = egg.TryGetComp<CompGullEgg>();
                if (comp != null) comp.brooded = false;
            }
            stage = Robbed; stageTick = 0; stoops = 0; outOfReach = 0; loose = 0;
            nextStoop = Find.TickManager.TicksGame + 150;
            RocFx.Sound("OS_Gull_Cry", map, nestCell);
            Find.LetterStack.ReceiveLetter("She saw",
                "The egg is gone from the storm gull's nest, and she saw it go.\n\nWhile it is under the open sky she will stoop on whoever has it. If it is dropped she will take it back. Get it under a roof, or onto a ship, and keep it there: about a day out of her reach and she will give it up.",
                LetterDefOf.ThreatBig, egg != null && !egg.Destroyed ? new LookTargets(egg.PositionHeld, map) : new LookTargets(nestCell, map));
        }

        void Rage(int now)
        {
            if (egg == null || egg.Destroyed) { Leave("The egg is destroyed. The storm gull circled the empty nest for a long time, and then went out to sea. She will remember this coast."); return; }
            IntVec3 c = egg.PositionHeld;
            bool reach = egg.MapHeld == map && c.InBounds(map) && !c.Roofed(map);
            if (!reach)
            {
                outOfReach += 30; loose = 0;
                if (outOfReach >= 60000) Leave("The storm gull cannot get at her egg, and she has given it up. She went out to sea screaming. She will remember this coast.\n\nThe egg is yours. Kept warm, it will hatch.");
                return;
            }
            outOfReach = Mathf.Max(0, outOfReach - 30);
            loose = egg.Spawned ? loose + 30 : 0;
            if (mode != Circling || now < nextStoop) return;
            to = RocFlight.Mid(c);
            reclaim = egg.Spawned && loose >= 240;
            mode = Stooping;
            nextStoop = now + 480;
        }

        void StoopLands()
        {
            RocFx.Dust(map, to, 3.5f);
            RocFx.Sound("OS_Gull_Cry", map, RocFlight.Cell(to));
            bool hurt = hitNext;
            hitNext = false;
            if (stage != Robbed && !hurt) return;
            if (stage == Robbed && reclaim && egg != null && !egg.Destroyed && egg.Spawned && egg.Map == map && (RocFlight.Mid(egg.Position) - to).sqrMagnitude < 9f)
            {
                egg.DeSpawn(DestroyMode.Vanish);
                GenSpawn.Spawn(egg, nestCell, map);
                try { egg.SetForbidden(true, false); } catch { }
                CompGullEgg comp = egg.TryGetComp<CompGullEgg>();
                if (comp != null) comp.brooded = true;
                if (nest == null || nest.Destroyed)
                {
                    ThingDef nestDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_GullNest");
                    if (nestDef != null) nest = GenSpawn.Spawn(ThingMaker.MakeThing(nestDef), nestCell, map);
                }
                stage = Nesting; stageTick = 0; reclaim = false;
                Messages.Message("The storm gull has taken her egg back to the nest.", new LookTargets(nestCell, map), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            if (stage == Robbed) stoops++;
            var hit = new List<Pawn>();
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (p == null || p.Dead || Mover.IsVehicle(p) || RocStrike.IsBossPart(p) || p.Position.Roofed(map)) continue;
                if ((RocFlight.Mid(p.Position) - to).sqrMagnitude > 2.4f * 2.4f) continue;
                hit.Add(p);
            }
            for (int i = 0; i < hit.Count; i++)
            {
                Pawn p = hit[i];
                try
                {
                    Thing dropped;
                    if (p.carryTracker != null && p.carryTracker.CarriedThing == egg) p.carryTracker.TryDropCarriedThing(p.Position, ThingPlaceMode.Near, out dropped);
                    for (int h = 0; h < 2 && !p.Dead && !p.Destroyed; h++)
                        p.TakeDamage(new DamageInfo(DamageDefOf.Cut, Rand.Range(13f, 19f), 0.4f, -1f, null));
                    if (!p.Dead && p.Spawned) CrabPincer.Stun(p, 150, null);
                }
                catch { }
            }
            if (stage == Robbed && stoops >= 14) Leave("The storm gull has worn herself out on the colony, and gone out to sea. She will remember this coast.\n\nThe egg is yours. Kept warm, it will hatch.");
        }

        void Leave(string text)
        {
            // Robbed of her egg, she does not forgive it: she comes back with the next storm (CareyFight.cs).
            RocWorld w = RocWorld.Get;
            if (stage == Robbed && w != null && !w.careySlain)
            {
                w.careyVendetta = true;
                text += "\n\nShe will come back with a storm. She will not be the same bird.";
            }
            stage = Leaving; stageTick = 0; mode = Circling;
            Find.LetterStack.ReceiveLetter("The storm gull has gone", text, LetterDefOf.NeutralEvent, new LookTargets(nestCell, map));
        }

        // ------------------------------------------------------------------ the frame
        public override void MapComponentUpdate()
        {
            if (WorldRendererUtility.WorldRendered) return;
            if (remainsDef == null) remainsDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_CareyRemains");
            List<Thing> bodies = remainsDef != null ? map.listerThings.ThingsOfDef(remainsDef) : null;
            bool anyBody = bodies != null && bodies.Count > 0;
            if (stage == None && petrelsUntil <= Find.TickManager.TicksGame && !anyBody) return;
            Map cur = Find.CurrentMap;
            if (cur == null || (cur != map && Decks.Root(cur) != map)) return;
            try
            {
                if (!RocDrawer.Ensure()) return;
                float rt = Time.realtimeSinceStartup;
                // her body, where she came down: folded, the head turned over, never to look at anyone again
                if (anyBody)
                    for (int i = 0; i < bodies.Count; i++)
                    {
                        CareyRemains r = bodies[i] as CareyRemains;
                        if (r == null || !r.Spawned) continue;
                        Vector3 c = r.TrueCenter(); c.y = 0f;
                        RocDrawer.Draw(c, r.heading, Scale, RocPose.Folded, 62f, r.mourning ? RocPaint.Mourning : RocPaint.Fair, false, 0f, RocDrawer.YUnder, RocDrawer.YUnder);
                    }
                if (petrelsUntil > Find.TickManager.TicksGame) DrawPetrels(petrelsAt, 14, 3.2f, rt, false);
                if (stage == None) return;
                if (stage == Fighting || (stage == Leaving && fight != NoFight)) { DrawFight(rt); return; }
                RocPose pose;
                if (mode == Stooping && alt < 1.7f) pose = RocPose.Lerp(RocPose.Stoop, RocPose.Brake, Mathf.Clamp01((0.7f - alt) / 0.45f));
                else
                {
                    bool climbing = mode == Climbing;
                    float beat = 0.5f + 0.5f * Mathf.Sin(rt * (climbing ? 5.2f : 1.4f) + 2.1f);
                    pose = RocPose.Lerp(RocPose.Soar, RocPose.Up, beat * (climbing ? 0.85f : 0.16f));
                }
                RocDrawer.Draw(new Vector3(pos.x, 0f, pos.y), heading, Scale, pose, 22f * turning, stage == Robbed ? RocPaint.Mourning : RocPaint.Fair, false, alt, RocDrawer.YBody, RocDrawer.YBody);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the nesting storm gull: " + e, 81223312); }
        }

        [DebugAction("Open Seas", "Storm gull: nest at the mouse", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevNest()
        {
            Map map = Find.CurrentMap;
            if (map == null) return;
            map = Decks.Root(map) ?? map;
            CareySea s = For(map);
            if (s != null && s.stage != None) { s.stage = None; if (s.nest != null && !s.nest.Destroyed) s.nest.Destroy(DestroyMode.Vanish); }
            if (!MakeNest(map, UI.MouseCell())) Messages.Message("No nest could be made there.", MessageTypeDefOf.RejectInput, false);
        }

        // ------------------------------------------------------------------ dev menu: Mother Carey herself
        // Only what is built of her: she circles, stoops and hunts an egg. She cannot be hurt or fought (the fight in
        // Design/briefs/mother-carey.md sections 4 to 8 is not built).
        static CareySea DevHere(out IntVec3 at)
        {
            at = IntVec3.Invalid;
            Map map = Find.CurrentMap;
            if (map == null) return null;
            map = Decks.Root(map) ?? map;
            at = UI.MouseCell();
            if (!RocFlight.InSky(map, at)) at = Bands.ToSurface(map, at);
            if (!at.InBounds(map)) at = Bands.SeaCenterCell(map);
            return For(map);
        }

        // She comes in (or is already here) and circles the spot. False if she is busy at a nest.
        bool DevVisit(IntVec3 at)
        {
            if (stage == Nesting || stage == Robbed || stage == Fighting) return false;
            bool fresh = stage == None;
            stage = Visiting; stageTick = 0; nest = null; egg = null; nestCell = at;
            stoops = 0; outOfReach = 0; loose = 0; warned = false; reclaim = false;
            if (fresh) ComeIn(RocFlight.Mid(at)); else if (mode == Stooping) mode = Climbing;
            return true;
        }

        [DebugAction("Open Seas", "Mother Carey: fly in over the mouse", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevCome()
        {
            IntVec3 at;
            CareySea s = DevHere(out at);
            if (s == null) return;
            if (!s.DevVisit(at)) { Messages.Message("Mother Carey is at her nest. Use \"Mother Carey: send her away\" first.", MessageTypeDefOf.RejectInput, false); return; }
            Messages.Message("Mother Carey is coming in off the sea to circle there.", new LookTargets(at, s.map), MessageTypeDefOf.NeutralEvent, false);
        }

        [DebugAction("Open Seas", "Mother Carey: stoop at the mouse", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevStoop()
        {
            IntVec3 at;
            CareySea s = DevHere(out at);
            if (s == null) return;
            if (s.stage == Fighting) { s.Begin(AStoopMark); return; }
            if (s.stage == None || s.stage == Leaving) s.DevVisit(at);
            s.to = RocFlight.Mid(at); s.mode = Stooping; s.reclaim = false; s.hitNext = true;
        }

        [DebugAction("Open Seas", "Mother Carey: hunt the egg", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevHunt()
        {
            IntVec3 at;
            CareySea s = DevHere(out at);
            if (s == null) return;
            ThingDef eggDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_GullEgg");
            if (eggDef == null) { Messages.Message("The storm gull egg (OS_GullEgg) is not loaded.", MessageTypeDefOf.RejectInput, false); return; }
            Thing e = s.egg != null && !s.egg.Destroyed && s.egg.MapHeld == s.map ? s.egg : null;
            if (e == null)
            {
                List<Thing> eggs = s.map.listerThings.ThingsOfDef(eggDef);
                for (int i = 0; i < eggs.Count && e == null; i++) if (eggs[i] != null && !eggs[i].Destroyed) e = eggs[i];
            }
            if (e == null) e = GenSpawn.Spawn(ThingMaker.MakeThing(eggDef), at, s.map);
            if (s.stage == None) s.ComeIn(RocFlight.Mid(e.PositionHeld));
            else if (s.mode == Stooping) s.mode = Climbing;
            s.egg = e;
            if (!s.nestCell.IsValid || s.stage == None || s.stage == Leaving || s.stage == Visiting) s.nestCell = e.PositionHeld;
            s.BeRobbed();
        }

        [DebugAction("Open Seas", "Mother Carey: send her away", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void DevAway()
        {
            IntVec3 at;
            CareySea s = DevHere(out at);
            if (s == null || s.stage == None) { Messages.Message("Mother Carey is not here.", MessageTypeDefOf.RejectInput, false); return; }
            s.stage = Leaving; s.stageTick = 0; s.mode = Circling; s.hitNext = false;
        }
    }

    public class IncidentWorker_GullNest : IncidentWorker
    {
        protected override bool CanFireNowSub(IncidentParms parms)
        {
            Map map = parms.target as Map;
            if (map == null || Decks.IsDeck(map)) return false;
            CareySea s = CareySea.For(map);
            IntVec3 c;
            RocWorld w = RocWorld.Get;
            if (w != null && (w.careySlain || w.careyVendetta || Find.TickManager.TicksGame < w.careyAwayUntil)) return false;     // dead, at war with you, or keeping away
            return s != null && s.stage == CareySea.None && !RocStrike.GodIsHere(map) && CareySea.FindNestCell(map, out c);
        }

        protected override bool TryExecuteWorker(IncidentParms parms)
        {
            Map map = parms.target as Map;
            return map != null && CareySea.MakeNest(map, IntVec3.Invalid);
        }
    }
}
