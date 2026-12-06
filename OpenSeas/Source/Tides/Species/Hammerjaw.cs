// Hammerjaw (Advanced; black basin: "lower the dampers"). A mantis-shrimp-like thing with a mineral club that holds a
// stretch of shallows. It patrols the shoreline slowly. Anything that comes within seven cells of it is struck from
// range: the club is drawn back (a ratchet of clicks), a cavitation FLASH lands on the target, and a beat later the
// SNAP: blunt concussion and a stun to everything within two cells of the flash, ringing ears, and every colonist who
// saw the flash before the noise is rattled. A pawn that hears the ratchet and leaves the reach, or steps out of the
// flash before the noise arrives, is spared. If the target is behind a wall or a door it breaks the wall or the door;
// boats are struck like anything else. It is neutral until someone is inside its range and goes back to neutral after
// an hour without targets. Shot at from beyond its reach, it comes along the water to close the distance.
using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas.Tides.Species
{
    public class Hammerjaw : TideBehaviour
    {
        public const float Reach = 9f;          // strike range from the Hammerjaw
        const float Blast = 2.6f;               // concussion radius around the flash
        const float HuntShips = 45f;            // a ship within this far is gone after
        const float DrawSize = 4.4f;            // as the def's bodyGraphicData
        // where the club sits on the body sprite at rest (Source/Art/Tides/HammerjawSplit.ps1 cut it from there)
        static readonly Vector3 ClubRest = new Vector3(0.2871f * DrawSize, 0f, -0.0801f * DrawSize);
        const float ClubSize = 0.4688f * DrawSize;
        static Material clubMat, sinewMat;
        int snappedAt = -9999;                  // drawing only: the club coming home
        const int Cooldown = 240;               // 4 s between strikes
        const int WindUp = 32;                  // the club drawn back: ratchet -> flash
        const int Gap = 18;                     // flash -> snap (the noise "a beat later")
        const int CalmAfter = 2500;             // an hour without targets: neutral again
        const int PatrolRadius = 14;

        // saved state
        int phase;                              // 0 idle, 1 cocked (flash pending), 2 flashed (snap pending)
        int phaseAt;
        IntVec3 aim = IntVec3.Invalid;
        Thing aimThing;
        int nextStrike;
        int lastThreat = -999999;
        int strikes;
        IntVec3 patrol = IntVec3.Invalid;
        Pawn grudge;                            // someone who hurt it from beyond its reach
        int grudgeUntil;

        static HediffDef ringing;
        static HediffDef Ringing { get { if (ringing == null) ringing = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_Hammerjaw_Ringing"); return ringing; } }

        // ------------------------------------------------------------------ arrival
        public override void Arrive()
        {
            nextStrike = Now + 600;             // a moment to notice it before it notices you
            patrol = PickShoreWater();
        }

        public override string ArrivalLetterText()
        {
            return "Something heavy has settled into the shallows. The water there clicks to itself: a dry ratchet under the lap of the waves, like a clock being wound.\n\n"
                + "A gull came down to the surface a few paces from it. There was a flash, white as a lamp bulb, and then the noise, and then there was no gull.\n\n"
                + "It does not come ashore. It does not seem to want anything from the colony. It only wants room.";
        }
        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatBig; }

        // ------------------------------------------------------------------ the strike, tick-precise
        public override void Tick()
        {
            if (phase == 0) return;
            if (Body.Downed || comp.Quiet || !Body.Spawned) { phase = 0; aimThing = null; return; }
            if (Now < phaseAt) return;
            if (phase == 1) Flash();
            else Snap();
        }

        public override void TickInterval()
        {
            int now = Now;
            if (grudge != null && (!TideKit.OnMap(grudge, Map) || now > grudgeUntil || grudge.Downed)) grudge = null;
            if (comp.Quiet)
            {
                if (TideKit.Hostile(Body)) TideKit.MakeNeutral(Body);
                grudge = null;
                return;
            }
            if (phase != 0) return;
            Thing target = FindTarget();
            if (target != null)
            {
                lastThreat = now;
                if (!TideKit.Hostile(Body)) { TideKit.MakeHostile(Body); TideKit.Play("OS_Tide_Hammerjaw_Hiss", Body); }
                if (now >= nextStrike) BeginStrike(target);
            }
            else if (TideKit.Hostile(Body) && grudge == null && now - lastThreat > CalmAfter)
            {
                TideKit.MakeNeutral(Body);
            }
        }

        // The nearest pawn within reach; if the line to it is blocked, the wall or door in the way.
        Thing FindTarget()
        {
            Map map = Map;
            IntVec3 me = Body.Position;
            Pawn best = null; float bd = float.MaxValue;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (p == Body || p.Dead || p.Downed || TideIntegration.IsTide(p) || Mover.IsFish(p)) continue;
                if (!Bands.InSea(map, p.Position)) continue;
                float d = comp.BodyDistance(p.Position);                 // reach is measured from its body, not its middle
                if (d > Reach || d >= bd) continue;
                if (ModsConfig.AnomalyActive && InvisibilityUtility.IsPsychologicallyInvisible(p)) continue;
                best = p; bd = d;
            }
            if (best == null) return null;
            if (GenSight.LineOfSight(me, best.Position, map)) return best;
            foreach (IntVec3 c in GenSight.PointsOnLineOfSight(me, best.Position))
            {
                if (c == me || !c.InBounds(map)) continue;
                Building b = c.GetEdifice(map);
                if (b != null && b.def.useHitPoints && !b.Destroyed && (b.def.IsDoor || !c.CanBeSeenOver(map))) return b;
            }
            return null;
        }

        void BeginStrike(Thing target)
        {
            aimThing = target;
            aim = target.Position;
            phase = 1;
            phaseAt = Now + WindUp;
            nextStrike = Now + Cooldown;
            if (Body.pather != null && Body.pather.Moving) Body.pather.StopDead();
            Body.rotationTracker.FaceCell(aim);
            TideKit.Force(Body, TideKit.Wait(WindUp + Gap + 20));
            TideKit.Play("OS_Tide_Hammerjaw_Cock", Body);
        }

        void Flash()
        {
            Map map = Map;
            // The flash lands where the target is NOW; a target that has left the reach is spared (it heard the ratchet).
            if (aimThing != null && aimThing.Spawned && aimThing.Map == map)
            {
                if (comp.BodyDistance(aimThing.Position) > Reach + 1.5f) { Fizzle(); return; }
                aim = aimThing.Position;
            }
            if (!aim.IsValid || !aim.InBounds(map)) { Fizzle(); return; }
            Body.rotationTracker.FaceCell(aim);
            Vector3 at = aim.ToVector3Shifted();
            if (aim.ShouldSpawnMotesAt(map))
            {
                FleckMaker.Static(aim, map, FleckDefOf.ExplosionFlash, 4.5f);
                FleckMaker.ThrowLightningGlow(at, map, 3f);
                FleckMaker.ConnectingLine(Body.DrawPos, at, FleckDefOf.LineEMP, map, 1.2f);
                if (TideKit.IsWater(aim, map)) FleckMaker.WaterSplash(at, map, 1.6f, 2f);
            }
            // The flash comes first: everyone who saw it waits for the noise.
            foreach (Pawn p in TideKit.Colonists(map))
            {
                if (!p.Position.InHorDistOf(aim, 30f) || !TideKit.CanSee(p)) continue;
                if (!GenSight.LineOfSight(p.Position, aim, map)) continue;
                TideKit.Sanity(p, -0.012f);
                TideKit.Thought(p, "OS_Tide_Hammerjaw_Flash");
            }
            phase = 2;
            phaseAt = Now + Gap;
        }

        void Snap()
        {
            Map map = Map;
            phase = 0;
            snappedAt = Now;
            IntVec3 c = aim;
            aimThing = null;
            if (!c.IsValid || !c.InBounds(map)) return;
            strikes++;
            TideKit.Play("OS_Tide_Hammerjaw_Snap", c, map);
            if (Find.CurrentMap == map && Find.CameraDriver != null && Find.CameraDriver.CurrentViewRect.ExpandedBy(8).Contains(c)) TideKit.Shake(map, 1.4f);
            Vector3 at = c.ToVector3Shifted();
            if (c.ShouldSpawnMotesAt(map))
            {
                if (TideKit.IsWater(c, map)) FleckMaker.WaterSplash(at, map, 3.2f, 6f);
                else FleckMaker.ThrowDustPuff(c, map, 1.6f);
                FleckMaker.Static(c, map, FleckDefOf.PsycastAreaEffect, Blast * 2f);
            }
            List<Thing> hit = GenRadial.RadialDistinctThingsAround(c, map, Blast, true).ToList();
            foreach (Thing t in hit)
            {
                if (t == null || t.Destroyed || t == Body) continue;
                Pawn p = t as Pawn;
                if (p != null && Mover.IsVehicle(p))
                {
                    // a hull takes the club itself: a heavy blow, and the ship is knocked away from it
                    if (p.Dead) continue;
                    p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(70f, 120f), 1f, -1f, Body));
                    if (p.Spawned)
                    {
                        Vector3 away = p.DrawPos - Body.DrawPos; away.y = 0f;
                        if (away.sqrMagnitude > 0.01f) try { OpenSeas.ShipPhysics.Impulse(p, new Vector2(away.x, away.z).normalized * 4f); } catch { }
                    }
                    continue;
                }
                if (p != null)
                {
                    if (p.Dead || TideIntegration.IsTide(p)) continue;
                    TideKit.Hurt(p, Rand.Range(8f, 14.99f), Body, DamageDefOf.Blunt);
                    if (p.Dead || p.Destroyed || !p.Spawned) continue;
                    TideKit.Stun(p, 90, Body);
                    if (Ringing != null && p.RaceProps.IsFlesh) HealthUtility.AdjustSeverity(p, Ringing, 0.6f);
                    if (p.IsColonist) TideKit.Sanity(p, -0.03f);
                    continue;
                }
                Building b = t as Building;
                if (b != null && b.def.useHitPoints && b.Spawned)
                    b.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(22, 37), 0f, -1f, Body));
            }
        }

        void Fizzle()
        {
            phase = 0;
            aimThing = null;
            nextStrike = Now + Cooldown / 2;
            TideKit.Play("OS_Tide_Hammerjaw_Call", Body);
        }

        // ------------------------------------------------------------------ movement
        public override Job TryGiveJob()
        {
            if (Body.Downed) return null;
            if (phase != 0) return TideKit.Wait(20);
            Map map = Map;
            if (!comp.Quiet)
            {
                // Someone right against it while the club recharges: the claw spike.
                // (Its body covers the cells round its middle, so whoever stands against it is measured from the shell's
                // edge, and the spike is dealt directly: its own melee would need reach from its middle.)
                if (TideKit.Hostile(Body) && TideTime.Due(Body, 120))
                {
                    foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
                    {
                        if (p == Body || p.Dead || p.Downed || TideIntegration.IsTide(p) || Mover.IsFish(p) || !p.Position.InHorDistOf(Body.Position, 6f)) continue;
                        if (comp.BodyDistance(p.Position) > 1.5f) continue;
                        Body.rotationTracker.FaceCell(p.Position);
                        TideKit.Hurt(p, Rand.Range(10f, 16f), Body, DamageDefOf.Stab);
                        TideKit.Play("Pawn_Melee_BigBash_HitPawn", Body);
                        break;
                    }
                }
                // A ship on its water: it goes after it, to bring it within reach of the club.
                Pawn ship = NearestShip();
                if (ship != null && !ship.Position.InHorDistOf(Body.Position, Reach - 2f))
                {
                    IntVec3 w = TideKit.NearestWater(map, ship.Position, 10);
                    if (w.IsValid && w != Body.Position && Body.CanReach(w, PathEndMode.OnCell, Danger.Deadly)) return TideKit.Goto(w, LocomotionUrgency.Jog, 400);
                }
                // Hurt from beyond its reach: come along the water toward whoever did it.
                if (grudge != null && !grudge.Position.InHorDistOf(Body.Position, Reach - 1f))
                {
                    IntVec3 w = TideKit.NearestWater(map, grudge.Position, 12);
                    if (w.IsValid && w != Body.Position && Body.CanReach(w, PathEndMode.OnCell, Danger.Deadly)) return TideKit.Goto(w, LocomotionUrgency.Jog, 600);
                }
            }
            if (!patrol.IsValid || Body.Position == patrol || !TideKit.IsWater(patrol, map) || Rand.Chance(0.2f)) patrol = PickShoreWater();
            if (!patrol.IsValid || Rand.Chance(0.35f)) return TideKit.Wait(Rand.Range(240, 600));
            if (patrol == Body.Position) return TideKit.Wait(Rand.Range(240, 600));
            return TideKit.Goto(patrol, LocomotionUrgency.Amble, 1500);
        }

        Pawn NearestShip()
        {
            Map map = Map;
            Pawn best = null; float bd = HuntShips;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (p.Dead || !Mover.IsVehicle(p) || !Bands.InSea(map, p.Position)) continue;
                float d = (p.Position - Body.Position).LengthHorizontal;
                if (d < bd) { bd = d; best = p; }
            }
            return best;
        }

        // A water cell on the shoreline (touching land) near its home, reachable through the water.
        IntVec3 PickShoreWater()
        {
            if (!Body.Spawned) return IntVec3.Invalid;
            Map map = Map;
            IntVec3 home = comp.home.IsValid ? comp.home : Body.Position;
            Pawn me = Body;
            IntVec3 c;
            if (CellFinder.TryFindRandomCellNear(home, map, PatrolRadius, x => Bands.InSea(map, x) && TideKit.IsWater(x, map) && x.Walkable(map) && Shoreline(x, map)
                && me.CanReach(x, PathEndMode.OnCell, Danger.Deadly), out c)) return c;
            if (TideKit.TryWaterCellNear(map, home, 10, me, out c)) return c;
            return IntVec3.Invalid;
        }

        static bool Shoreline(IntVec3 c, Map map)
        {
            foreach (IntVec3 d in GenAdj.AdjacentCells)
            {
                IntVec3 n = c + d;
                if (n.InBounds(map) && !TideKit.IsWater(n, map)) return true;
            }
            return false;
        }

        // ------------------------------------------------------------------ reactions
        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            Pawn by = dinfo.Instigator as Pawn;
            // Shot by a turret or a mortar: it is under attack all the same (it stays roused, and comes for the gunners).
            if (by == null && dinfo.Instigator is Building && !Body.Dead)
            {
                lastThreat = Now;
                if (comp.Quiet) comp.quietUntil = Now;
                if (!TideKit.Hostile(Body)) { TideKit.MakeHostile(Body); TideKit.Play("OS_Tide_Hammerjaw_Hiss", Body); }
                return;
            }
            if (by == null || by == Body || TideIntegration.IsTide(by) || Body.Dead) return;
            int now = Now;
            lastThreat = now;
            if (comp.Quiet) comp.quietUntil = now;          // the dampers do not hold against a beating
            if (!TideKit.Hostile(Body)) { TideKit.MakeHostile(Body); TideKit.Play("OS_Tide_Hammerjaw_Hiss", Body); }
            if (!by.Position.InHorDistOf(Body.Position, Reach)) { grudge = by; grudgeUntil = now + 2500; }
            if (nextStrike > now + 40) nextStrike = now + 40;
        }

        public override void OnDowned() { phase = 0; aimThing = null; grudge = null; }

        public override void OnStudied(Pawn studier)
        {
            // Whoever leans over it to study is inside its reach: the club twitches in the vault.
            if (studier == null) return;
            if (studier.Spawned) TideKit.Play("OS_Tide_Hammerjaw_Cock", studier);
            TideKit.Sanity(studier, -0.01f);
        }

        // ------------------------------------------------------------------ the black basin: lower the dampers
        public override string ServiceLabel { get { return "Lower the dampers"; } }
        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            comp.Settle(24);
            phase = 0; aimThing = null; grudge = null;
            TideKit.MakeNeutral(Body);
            TideKit.Play("OS_Tide_Hammerjaw_Call", Body);
            return true;
        }

        public override string InspectExtra()
        {
            if (!Body.Spawned) return null;
            string s;
            if (comp.Quiet) s = "The club rests in its socket.";
            else if (phase != 0) s = "The club is drawn back.";
            else if (TideKit.Hostile(Body)) s = "Defending its shallows: anything within " + (int)Reach + " cells is struck.";
            else s = "Holds the shallows around it (" + (int)Reach + " cells).";
            if (strikes > 0) s += " Strikes: " + strikes + ".";
            return s;
        }

        public override string MindContext(Pawn about)
        {
            if (about == null || !Body.Spawned || about.Map != Map) return null;
            return "A Hammerjaw holds the shallows" + (about.Position.InHorDistOf(Body.Position, Reach + 3f) ? " right beside you" : "") + ": anything that comes within nine cells of it is struck by a flash and a bang, and it hunts ships.";
        }

        public override void DrawExtra()
        {
            if (!Body.Spawned) return;
            DrawClub();
            if (Find.Selector != null && Find.Selector.IsSelected(Body)) GenDraw.DrawRadiusRing(Body.Position, Reach);
            if (phase == 2 && aim.IsValid) GenDraw.DrawCircleOutline(aim.ToVector3Shifted(), Blast);
        }

        // The club is its own piece: at rest in its socket; drawn back and shaking while it winds up; thrown out on a
        // sinew to the flash; dragged home after the snap.
        void DrawClub()
        {
            if (Body.Dead) return;
            if (clubMat == null)
            {
                clubMat = MaterialPool.MatFrom("OpenSeas/Tides/Hammerjaw_Claw", ShaderDatabase.Cutout);
                sinewMat = MaterialPool.MatFrom(GenDraw.LineTexPath, ShaderDatabase.Transparent, new Color(0.45f, 0.18f, 0.2f, 0.95f));
            }
            Vector3 body = Body.DrawPos;
            Vector3 rest = body + (comp.Big != null ? comp.Big.Rotation * new Vector3(0.95f, 0f, 2.3f) : ClubRest);      // its socket, beside the head
            Vector3 at = rest;
            float ang = 0f;
            float now = Find.TickManager.TicksGame;
            Vector3 aimAt = aim.IsValid ? aim.ToVector3Shifted() : rest;
            Vector3 toAim = aimAt - rest; toAim.y = 0f;
            Vector3 dir = toAim.sqrMagnitude > 0.01f ? toAim.normalized : Vector3.right;
            bool sinew = false;
            if (phase == 1)
            {
                float f = Mathf.Clamp01(1f - (phaseAt - now) / (float)WindUp);
                at = rest - dir * 0.45f * f;                                          // cocked: drawn back
                at += new Vector3(Mathf.Sin(now * 2.7f), 0f, Mathf.Cos(now * 3.1f)) * 0.04f * f;   // the ratchet
                ang = -18f * f;
            }
            else if (phase == 2)
            {
                float f = Mathf.Clamp01(1f - (phaseAt - now) / (float)Gap);
                float out_ = Mathf.Min(1f, f * 3f);                                     // thrown fast, held there
                at = Vector3.Lerp(rest, aimAt, out_);
                ang = 25f * out_;
                sinew = true;
            }
            else if (now - snappedAt < 30 && aim.IsValid)
            {
                float f = (now - snappedAt) / 30f;
                at = Vector3.Lerp(aimAt, rest, f * f);                                  // hauled home
                ang = 25f * (1f - f);
                sinew = f < 0.95f;
            }
            at.y = body.y + 0.02f;
            if (sinew)
            {
                Vector3 a = rest, b = at; a.y = b.y = body.y + 0.015f;
                GenDraw.DrawLineBetween(a, b, sinewMat, 0.12f);
            }
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, Quaternion.AngleAxis(ang, Vector3.up), new Vector3(ClubSize, 1f, ClubSize)), clubMat, 0);
        }

        public override void ExposeData()
        {
            if (Scribe.mode == LoadSaveMode.Saving)
            {
                if (aimThing != null && aimThing.Destroyed) aimThing = null;
                if (grudge != null && (grudge.Destroyed || grudge.Dead)) grudge = null;
            }
            Scribe_Values.Look(ref phase, "phase");
            Scribe_Values.Look(ref phaseAt, "phaseAt");
            Scribe_Values.Look(ref aim, "aim", IntVec3.Invalid);
            Scribe_References.Look(ref aimThing, "aimThing");
            Scribe_Values.Look(ref nextStrike, "nextStrike");
            Scribe_Values.Look(ref lastThreat, "lastThreat", -999999);
            Scribe_Values.Look(ref strikes, "strikes");
            Scribe_Values.Look(ref patrol, "patrol", IntVec3.Invalid);
            Scribe_References.Look(ref grudge, "grudge");
            Scribe_Values.Look(ref grudgeUntil, "grudgeUntil");
        }
    }
}
