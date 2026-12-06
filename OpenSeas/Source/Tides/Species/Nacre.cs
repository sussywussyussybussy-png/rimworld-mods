// The Nacre (Advanced; offering platform: stone grit). A huge shell holding half of a diver turned to pearl. It never
// moves. Everything with flesh within 12 cells slowly turns to nacre (a hediff that stiffens the joints; at 1.0 the
// pawn IS pearl: a pearl figure stands where it was, the body sealed inside it). The shell opens and closes on its own
// clock; while it is open the effect is three times as strong, the air shimmers and a soft chord hangs over it.
// Being near it feels good ("pearl stillness"), and the ones whose minds are failing (low sanity) or whose bodies are
// already half pearl walk to it and sit beside it, very still, while it sheds pearl at their feet. Struck, it snaps
// shut (armoured) and pinches whoever is in reach; striking it while it is open sprays nacre on the attacker.
// Stone grit on the offering platform keeps it shut for a day.
using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas.Tides.Species
{
    public class Nacre : TideBehaviour
    {
        public const float Radius = 12f;
        const float BaseRate = 0.0005f;          // nacre severity per 60 ticks at mid range, shell closed
        const float OpenFactor = 3f;
        const int MaxSitters = 2;

        bool open;
        int nextToggle = -1;
        int clampedUntil = -1;
        int lastHour = -1;
        int lastMood = -1;
        int pearled;
        string lastPearled;
        Pawn lastAttacker;
        int lastAttackTick = -1;

        Sustainer chord;                          // not saved: recreated while open

        public bool Open { get { return open; } }

        // ------------------------------------------------------------------ arrival
        public override void Arrive()
        {
            Map map = Map;
            IntVec3 here = Body.Position;
            // It rests on the shore or in the shallows, never out in deep water.
            if (TideKit.IsDeep(here, map))
            {
                IntVec3 shore = TideKit.NearestShore(map, here, 30);
                if (shore.IsValid) TideKit.Teleport(Body, shore);
            }
            comp.home = Body.Position;
            open = false;
            nextToggle = Now + Rand.Range(Hour, 2 * Hour);
            lastHour = Now;
        }

        public override string ArrivalLetterText()
        {
            return "A great shell has come to rest at the waterline. Half of a diver is set inside it, the brass helmet and the "
                + "near arm already pearl, the rest of him still and grey and patient.\n\nThose who have gone down to look at it "
                + "came back calm. One of them said it was the most peaceful she had felt in years. Her fingers were stiff that "
                + "evening, and she could not say why.\n\nIt opens and closes on its own. It does not seem to want anything.";
        }
        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatSmall; }

        // ------------------------------------------------------------------ the shell
        void SetOpen(bool value, bool loud)
        {
            if (open == value) return;
            open = value;
            nextToggle = Now + (open ? Rand.Range(2 * Hour, 4 * Hour) : Rand.Range(2 * Hour, 5 * Hour));
            if (Body.Spawned)
            {
                TideKit.Play(open ? "OS_Tide_Nacre_Open" : "OS_Tide_Nacre_Close", Body);
                if (Body.Position.ShouldSpawnMotesAt(Map))
                {
                    if (open) FleckMaker.ThrowLightningGlow(Body.DrawPos, Map, 1.6f);
                    else FleckMaker.ThrowDustPuff(Body.DrawPos, Map, 1.2f);
                }
                if (loud) TideKit.Say(Body, open ? "the shell opens" : "the shell closes", false, NacreMind.Lustre);
            }
            if (!open) EndChord();
        }

        public override void Tick()
        {
            if (!open || comp.Quiet || Body.Downed || Find.CurrentMap != Map) { EndChord(); return; }
            if (chord == null || chord.Ended)
            {
                SoundDef d = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Tide_Nacre_OpenLoop");
                if (d != null) chord = d.TrySpawnSustainer(SoundInfo.InMap(new TargetInfo(Body), MaintenanceType.PerTick));
            }
            if (chord != null && !chord.Ended) chord.Maintain();
        }

        void EndChord() { if (chord != null && !chord.Ended) chord.End(); chord = null; }

        public override void OnDespawned(Map map) { EndChord(); }

        // ------------------------------------------------------------------ every second
        public override void TickInterval()
        {
            Map map = Map;
            if (map == null) return;
            int now = Now;

            if (comp.Quiet)
            {
                if (open) SetOpen(false, true);
                ReleaseSitters(map, false);
                return;
            }

            if (nextToggle < 0) nextToggle = now + Hour;
            if (now >= nextToggle && now >= clampedUntil) SetOpen(!open, true);

            Retaliate();

            bool hourly = lastHour < 0 || now - lastHour >= Hour;
            if (hourly) lastHour = now;
            bool mood = lastMood < 0 || now - lastMood >= 600;
            if (mood) lastMood = now;

            HediffDef nacre = NacreMind.NacreHediff;
            int sitters = 0;
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            List<Pawn> toPearl = null;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (!NacreMind.Susceptible(p) || !Bands.InSea(map, p.Position)) continue;
                float dist = comp.Big != null ? Mathf.Max(0f, (p.Position - Body.Position).LengthHorizontal - 2f) : (p.Position - Body.Position).LengthHorizontal;      // from the shell's edge
                if (dist > Radius) continue;
                bool sitting = IsSitter(p);
                if (sitting) sitters++;

                if (nacre != null)
                {
                    float rate = BaseRate * Mathf.Lerp(1.4f, 0.5f, dist / Radius);
                    if (open) rate *= OpenFactor;
                    if (sitting) rate *= 2f;
                    Hediff h = p.health.hediffSet.GetFirstHediffOfDef(nacre, false);
                    int before = h == null ? -1 : h.CurStageIndex;
                    HealthUtility.AdjustSeverity(p, nacre, rate);
                    if (h == null) h = p.health.hediffSet.GetFirstHediffOfDef(nacre, false);
                    if (h != null)
                    {
                        if (h.Severity >= 0.999f) { if (toPearl == null) toPearl = new List<Pawn>(); toPearl.Add(p); }
                        else if (h.CurStageIndex > before && before >= 0) Stiffened(p, h);
                    }
                }

                if (p.RaceProps.Humanlike)
                {
                    if (mood) TideKit.Thought(p, "OS_Tide_Lustre");
                    // The stillness is pleasant, and it costs: a little of the mind goes with each hour beside it.
                    if (hourly) NacreMind.Sanity(p, sitting ? -0.02f : (open ? -0.006f : -0.002f), sitting ? "sitting very still by the Nacre" : null);
                }
            }

            if (toPearl != null) foreach (Pawn p in toPearl) Pearl(p);

            if (hourly)
            {
                if (sitters > 0) ShedPearl(sitters);
                TryCompel(map);
                if (Rand.Chance(open ? 0.5f : 0.15f)) TideKit.Play("OS_Tide_Nacre_Song", Body);
            }
        }

        bool IsSitter(Pawn p)
        {
            return p.CurJob != null && p.CurJob.def == NacreMind.SitJob && p.CurJob.targetA.Thing == Body;
        }

        void Stiffened(Pawn p, Hediff h)
        {
            TideKit.Play("OS_Tide_Nacre_Crackle", p);
            if (p.Faction == Faction.OfPlayer || p.IsPrisonerOfColony)
            {
                string what = h.CurStageIndex >= 3 ? "is mostly pearl now. It no longer seems to mind."
                    : h.CurStageIndex == 2 ? "has pearl in the joints of the hands and knees."
                    : "has a hard, bright crust at the corners of the mouth.";
                Messages.Message(p.LabelShortCap + " " + what, p, h.CurStageIndex >= 2 ? MessageTypeDefOf.ThreatSmall : MessageTypeDefOf.NegativeEvent, false);
                NacreMind.Sanity(p, -0.02f, "feeling the pearl set in the joints");
            }
        }

        // ------------------------------------------------------------------ turned to pearl
        void Pearl(Pawn p)
        {
            if (!TideKit.Alive(p) || !p.Spawned) return;
            Map map = p.Map;
            IntVec3 at = p.Position;
            string name = p.LabelShort;
            bool colonist = p.Faction == Faction.OfPlayer || p.IsPrisonerOfColony || p.IsSlaveOfColony;
            bool humanlike = p.RaceProps.Humanlike;
            try { if (humanlike) p.Strip(true); } catch (Exception) { }

            Hediff culprit = NacreMind.NacreHediff == null ? null : p.health.hediffSet.GetFirstHediffOfDef(NacreMind.NacreHediff, false);
            p.Kill(null, culprit);
            pearled++;
            lastPearled = name;

            Corpse corpse = p.Corpse;
            ThingDef figDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Tide_Nacre_Figure");
            NacreFigure fig = figDef == null ? null : ThingMaker.MakeThing(figDef, null) as NacreFigure;
            if (fig != null)
            {
                fig.who = name;
                fig.wasColonist = colonist;
                IntVec3 cell;
                if (!CellFinder.TryFindRandomCellNear(at, map, 3, c => c.Standable(map) && c.GetEdifice(map) == null && Bands.InSea(map, c), out cell)) cell = at;
                if (corpse != null && corpse.Spawned) { corpse.DeSpawn(DestroyMode.Vanish); fig.Seal(corpse); }
                GenSpawn.Spawn(fig, cell, map, WipeMode.VanishOrMoveAside);
                if (colonist) fig.SetFaction(Faction.OfPlayer);
                if (cell.ShouldSpawnMotesAt(map)) { FleckMaker.ThrowLightningGlow(fig.DrawPos, map, 2.2f); FleckMaker.ThrowDustPuff(fig.DrawPos, map, 1.5f); }
            }

            if (colonist)
            {
                TideKit.PlayOnCamera("OS_Tide_Nacre_Pearled", map);
                Find.LetterStack.ReceiveLetter("Pearl: " + name,
                    name + " sat down by the shell and did not get up. Where " + name + " sat there is now a figure of pearl, "
                    + "smooth and lustrous and very still, with the face turned toward the water.\n\nIt would sell for a great deal.",
                    LetterDefOf.Death, new LookTargets(fig != null && fig.Spawned ? (Thing)fig : Body));
            }
            else TideKit.Play("OS_Tide_Nacre_Pearled", at, map);

            foreach (Pawn w in TideKit.Colonists(map))
            {
                if (w == p || !TideKit.CanSee(w) || (w.Position - at).LengthHorizontalSquared > 15 * 15) continue;
                NacreMind.Sanity(w, humanlike ? -0.05f : -0.02f, "watching someone turn to pearl");
                TideKit.Thought(w, "OS_Tide_Dread");
            }
        }

        // While someone sits beside it, it sheds: the colony profits for a little while.
        void ShedPearl(int sitters)
        {
            Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver, null);
            silver.stackCount = Rand.Range(3, 8) * sitters;
            Map map = Map;
            GenPlace.TryPlaceThing(silver, Body.Position, map, ThingPlaceMode.Near, null, c => !TideKit.IsDeep(c, map), null, 1);
        }

        // ------------------------------------------------------------------ the pull
        void TryCompel(Map map)
        {
            JobDef sit = NacreMind.SitJob;
            if (sit == null) return;
            int sitting = 0;
            List<Pawn> candidates = new List<Pawn>();
            foreach (Pawn p in TideKit.Colonists(map))
            {
                if (IsSitter(p)) { sitting++; continue; }
                if (p.Drafted || p.Downed || p.InMentalState || p.IsBurning()) continue;
                if (p.CurJob != null && (p.CurJob.def == JobDefOf.Rescue || p.CurJob.def.defName.StartsWith("OS_Tide_"))) continue;
                float sanity = TideKit.SanityOf(p);
                Hediff h = NacreMind.NacreHediff == null ? null : p.health.hediffSet.GetFirstHediffOfDef(NacreMind.NacreHediff, false);
                float pearl = h == null ? 0f : h.Severity;
                float chance = 0f;
                if (sanity < 0.35f) chance = 0.25f + (0.35f - sanity);
                if (pearl >= 0.45f) chance = Mathf.Max(chance, 0.15f + pearl * 0.4f);
                if (!open) chance *= 0.5f;
                if (chance > 0f && Rand.Chance(chance)) candidates.Add(p);
            }
            foreach (Pawn p in candidates)
            {
                if (sitting >= MaxSitters) break;
                IntVec3 seat;
                if (!FindSeat(p, out seat)) continue;
                Job j = JobMaker.MakeJob(sit, Body, seat);
                j.count = Rand.Range(2 * Hour, 3 * Hour);
                j.locomotionUrgency = LocomotionUrgency.Walk;
                TideKit.Force(p, j);
                sitting++;
                TideKit.Play("OS_Tide_Nacre_Song", p);
                Messages.Message(p.LabelShortCap + " has put everything down and is walking to the Nacre, smiling. Draft "
                    + p.LabelShort + " to break the pull.", new LookTargets(new TargetInfo[] { p, Body }), MessageTypeDefOf.ThreatSmall, false);
            }
        }

        bool FindSeat(Pawn p, out IntVec3 seat)
        {
            seat = IntVec3.Invalid;
            Map map = Map;
            int best = int.MaxValue;
            // beside the shell: round its rim, not on it
            int rim = GenRadial.NumCellsInRadius(comp.Big != null ? 3.7f : 1.5f);
            for (int ci = 1; ci < rim; ci++)
            {
                IntVec3 c = Body.Position + GenRadial.RadialPattern[ci];
                if (!c.InBounds(map) || !c.Standable(map) || !Bands.InSea(map, c)) continue;
                if (comp.Big != null) { float bd = comp.BodyDistance(c); if (bd < 0.9f || bd > 1.9f) continue; }
                Pawn there = c.GetFirstPawn(map);
                if (there != null && there != p) continue;
                if (!p.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) continue;
                int d = (c - p.Position).LengthHorizontalSquared + (TideKit.IsDeep(c, map) ? 400 : 0);
                if (d < best) { best = d; seat = c; }
            }
            return seat.IsValid;
        }

        void ReleaseSitters(Map map, bool message)
        {
            foreach (Pawn p in TideKit.Colonists(map))
            {
                if (!IsSitter(p)) continue;
                p.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true);
                if (message) Messages.Message(p.LabelShortCap + " blinks, and stands up from beside the shell.", p, MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ------------------------------------------------------------------ struck
        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            Pawn by = dinfo.Instigator as Pawn;
            bool wasOpen = open;
            if (open) { SetOpen(false, true); Snap(by); }
            clampedUntil = Now + 2 * Hour;
            nextToggle = Mathf.Max(nextToggle, clampedUntil);
            NacreMind.Clamp(Body, true);
            if (by != null && by != Body)
            {
                lastAttacker = by;
                lastAttackTick = Now;
                // Struck while open, it spits nacre into the face of whoever is close enough to touch it.
                if (wasOpen && NacreMind.Susceptible(by) && comp.BodyDistance(by.Position) <= 1.7f && NacreMind.NacreHediff != null)
                {
                    HealthUtility.AdjustSeverity(by, NacreMind.NacreHediff, 0.07f);
                    TideKit.Play("OS_Tide_Nacre_Crackle", by);
                    if (by.Position.ShouldSpawnMotesAt(Map)) FleckMaker.ThrowLightningGlow(by.DrawPos, Map, 1f);
                }
            }
        }

        void Retaliate()
        {
            if (Now >= clampedUntil) { NacreMind.Clamp(Body, false); return; }
            Pawn t = lastAttacker;
            if (t == null || !TideKit.Alive(t) || !t.Spawned || t.Map != Map || t.Downed || Now - lastAttackTick > 1200) return;
            if (comp.BodyDistance(t.Position) > 1.7f) return;
            // a pinch from the shell's lip (its own melee would need reach from its middle, under the shell)
            if (!TideTime.Due(Body, 150)) return;
            TideKit.Hurt(t, Rand.Range(9f, 15f), Body, DamageDefOf.Cut);
            TideKit.Play("OS_Tide_Nacre_Close", Body);
        }

        public override void OnKilled(Map map, DamageInfo? dinfo)
        {
            EndChord();
            if (map == null) return;
            // With the shell dead the deposits stop holding: they flake away faster.
            if (NacreMind.NacreHediff != null)
                foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
                {
                    Hediff h = p.health == null ? null : p.health.hediffSet.GetFirstHediffOfDef(NacreMind.NacreHediff, false);
                    if (h != null) h.Severity = Mathf.Max(0.01f, h.Severity - 0.25f);
                }
            Messages.Message("The Nacre has cracked open and gone dull. The pearl in the colonists' joints is beginning to flake.", new TargetInfo(Body.PositionHeld, map), MessageTypeDefOf.PositiveEvent, false);
        }

        public override void OnStudied(Pawn studier)
        {
            // To study it is to stay beside it, looking.
            if (NacreMind.NacreHediff != null && NacreMind.Susceptible(studier)) HealthUtility.AdjustSeverity(studier, NacreMind.NacreHediff, open ? 0.06f : 0.03f);
            NacreMind.Sanity(studier, -0.01f, null);
            TideKit.Thought(studier, "OS_Tide_Lustre");
        }

        // ------------------------------------------------------------------ inspect, draw, gizmos
        public override string InspectExtra()
        {
            if (!Body.Spawned) return null;
            string s = open ? "The shell is open: the air above it shimmers." : "The shell is closed.";
            if (!comp.Quiet && nextToggle > Now) s += " (" + (open ? "closes" : "opens") + " in about " + Mathf.Max(1, (nextToggle - Now) / Hour) + " h)";
            if (pearled > 0) s += "\nTurned to pearl: " + pearled + (lastPearled != null ? " (last: " + lastPearled + ")" : "");
            return s;
        }

        public override void BigPose(BigPose pose) { pose.open = open ? 1f : 0f; }

        // It snaps shut on whatever is on it or leaning over it.
        void Snap(Pawn but)
        {
            if (comp.Big == null || !Body.Spawned) return;
            foreach (Pawn p in new List<Pawn>(Map.mapPawns.AllPawnsSpawned))
            {
                if (p == Body || p.Dead || TideIntegration.IsTide(p) || !p.Position.InHorDistOf(Body.Position, 4f) || comp.BodyDistance(p.Position) > 1.1f) continue;
                TideKit.Hurt(p, Rand.Range(9f, 15f), Body, DamageDefOf.Blunt);
                if (TideKit.Alive(p) && p.Spawned) TideKit.Stun(p, 90, Body);
            }
        }

        public override void DrawExtra()
        {
            if (!open || comp.Quiet || !Body.Spawned) return;
            Material m = NacreMind.LustreMat(Time.realtimeSinceStartup);
            if (m == null) return;
            Vector3 pos = Body.DrawPos;
            pos.y += 0.06f;
            float s = (comp.Big != null ? 4.8f : 3.2f) + 0.25f * Mathf.Sin(Time.realtimeSinceStartup * 0.9f);
            // one shared unit plane, scaled: MeshPool.GridPlane caches a new mesh for every distinct size, and s changes every frame
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(pos, Quaternion.identity, new Vector3(s, 1f, s)), m, 0);
        }

        public override IEnumerable<Gizmo> Gizmos()
        {
            if (!Prefs.DevMode) yield break;
            yield return new Command_Action { defaultLabel = "DEV: " + (open ? "close" : "open") + " the shell", action = () => SetOpen(!open, true) };
            yield return new Command_Action { defaultLabel = "DEV: pull the nearest colonist", action = CompelNearest };
        }

        void CompelNearest()
        {
            Pawn p = TideKit.Nearest(TideKit.Colonists(Map), Body.Position);
            IntVec3 seat;
            if (p == null || NacreMind.SitJob == null || !FindSeat(p, out seat)) return;
            Job j = JobMaker.MakeJob(NacreMind.SitJob, Body, seat);
            j.count = 2 * Hour;
            j.locomotionUrgency = LocomotionUrgency.Walk;
            TideKit.Force(p, j);
        }

        // ------------------------------------------------------------------ the offering platform
        public override string ServiceLabel { get { return "Feed it grit"; } }
        public override IEnumerable<KeyValuePair<string, int>> ServiceOptions()
        {
            yield return new KeyValuePair<string, int>("Feed it grit (2 stone chunks)", 0);
            yield return new KeyValuePair<string, int>("Feed it grit (25 stone blocks)", 1);
        }
        public override bool Pay(ShoreStation at, int reply)
        {
            if (reply == 1) return TideKit.TakeNear(at, t => t.def.thingCategories != null && t.def.thingCategories.Contains(ThingCategoryDefOf.StoneBlocks), 25, "stone blocks");
            return TideKit.TakeNear(at, t => t.def.thingCategories != null && t.def.thingCategories.Contains(ThingCategoryDefOf.StoneChunks), 2, "stone chunks");
        }
        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            comp.Settle(24);
            SetOpen(false, true);
            if (Map != null) ReleaseSitters(Map, true);
            TideKit.Play("OS_Tide_Nacre_Crackle", Body);
            return true;
        }

        public override string MindContext(Pawn about)
        {
            if (about == null || !about.Spawned || about.Map != Map) return null;
            float d = (about.Position - Body.Position).LengthHorizontal;
            if (d > Radius + 8) return null;
            return "A great shell called the Nacre rests by the water nearby; being near it feels calm and still, and people who stay near it slowly stiffen and turn to pearl.";
        }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref open, "open");
            Scribe_Values.Look(ref nextToggle, "nextToggle", -1);
            Scribe_Values.Look(ref clampedUntil, "clampedUntil", -1);
            Scribe_Values.Look(ref lastHour, "lastHour", -1);
            Scribe_Values.Look(ref pearled, "pearled");
            Scribe_Values.Look(ref lastPearled, "lastPearled");
            Scribe_References.Look(ref lastAttacker, "lastAttacker");
            Scribe_Values.Look(ref lastAttackTick, "lastAttackTick", -1);
        }
    }

    // ------------------------------------------------------------------ helpers private to the Nacre
    public static class NacreMind
    {
        public static readonly Color Lustre = new Color(0.93f, 0.90f, 0.98f);
        static HediffDef nacre, clamp;
        static JobDef sit;
        static bool looked, sanityLooked;
        static System.Reflection.MethodInfo sanityGain;
        static readonly Material[] lustre = new Material[8];
        static bool lustreLooked;

        static void Look()
        {
            if (looked) return;
            looked = true;
            nacre = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_Nacre_Pearl");
            clamp = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_Nacre_Clamped");
            sit = DefDatabase<JobDef>.GetNamedSilentFail("OS_Tide_Nacre_Sit");
        }
        public static HediffDef NacreHediff { get { Look(); return nacre; } }
        public static JobDef SitJob { get { Look(); return sit; } }

        // Flesh that can turn: people and animals, never the anomalies, mechanoids or vehicles.
        public static bool Susceptible(Pawn p)
        {
            return p != null && !p.Dead && p.Spawned && p.health != null && p.RaceProps != null && p.RaceProps.IsFlesh
                && !p.RaceProps.IsAnomalyEntity && p.TryGetComp<TideEntity>() == null && !Mover.IsVehicle(p);
        }

        public static void Clamp(Pawn body, bool on)
        {
            Look();
            if (clamp == null || body == null || body.Dead) return;
            Hediff h = body.health.hediffSet.GetFirstHediffOfDef(clamp, false);
            if (on && h == null) body.health.AddHediff(clamp, null, null, null);
            else if (!on && h != null) body.health.RemoveHediff(h);
        }

        // VAE Insanity with a reason (shown in the need's tooltip, and as a message for losses of 2% or more).
        public static void Sanity(Pawn p, float delta, string reason)
        {
            if (p == null || p.Dead || delta == 0f) return;
            if (!sanityLooked)
            {
                sanityLooked = true;
                Type u = AccessTools.TypeByName("VAEInsanity.Utils");
                if (u != null) sanityGain = AccessTools.Method(u, "SanityGain", new Type[] { typeof(Pawn), typeof(float), typeof(string) });
            }
            if (sanityGain != null && reason != null)
            {
                try { sanityGain.Invoke(null, new object[] { p, delta, reason }); return; } catch (Exception) { }
            }
            TideKit.Sanity(p, delta);
        }

        // The open shell's shimmer: eight cached alpha steps of one soft glow.
        public static Material LustreMat(float t)
        {
            if (!lustreLooked)
            {
                lustreLooked = true;
                Texture2D tex = ContentFinder<Texture2D>.Get("OpenSeas/Tides/Nacre/Lustre", false);
                if (tex == null) return null;
                for (int i = 0; i < lustre.Length; i++)
                {
                    Color c = Lustre;
                    c.a = 0.18f + 0.06f * i;
                    lustre[i] = MaterialPool.MatFrom(tex, ShaderDatabase.MoteGlow, c);
                }
            }
            if (lustre[0] == null) return null;
            int k = Mathf.Clamp(Mathf.RoundToInt((0.5f + 0.5f * Mathf.Sin(t * 1.3f)) * (lustre.Length - 1)), 0, lustre.Length - 1);
            return lustre[k];
        }
    }

    // The colonist who sat by the shell: walks to a seat beside it and stays, facing it, until the time is up, the shell
    // is settled or dies, or the player drafts them.
    public class NacreSitDriver : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            this.FailOn(() =>
            {
                Pawn shell = job.targetA.Thing as Pawn;
                if (shell == null || shell.Dead || shell.Downed) return true;
                TideEntity c = shell.TryGetComp<TideEntity>();
                return c == null || c.Quiet;
            });
            yield return Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell);
            Toil sit = ToilMaker.MakeToil("NacreSit");
            sit.defaultCompleteMode = ToilCompleteMode.Delay;
            sit.defaultDuration = Math.Max(600, job.count);
            sit.socialMode = RandomSocialMode.Off;
            sit.handlingFacing = true;
            sit.tickAction = () =>
            {
                pawn.rotationTracker.FaceTarget(job.targetA);
                if (TideTime.Due(pawn, 900) && pawn.Position.ShouldSpawnMotesAt(pawn.Map))
                    MoteMaker.ThrowText(pawn.DrawPos + new Vector3(0f, 0f, 0.6f), pawn.Map, Rand.Element("...", "so still", "...", "it is warm here"), NacreMind.Lustre, 3f);
            };
            sit.AddFinishAction(() => { if (pawn != null && !pawn.Dead) TideKit.Thought(pawn, "OS_Tide_Lustre"); });
            yield return sit;
        }
    }

    // What is left of someone who sat by the shell too long. The body is sealed inside: break the pearl and it falls out.
    public class NacreFigure : Building, IThingHolder
    {
        public string who;
        public bool wasColonist;
        ThingOwner<Thing> inner;

        public NacreFigure() { inner = new ThingOwner<Thing>(this, false, LookMode.Deep, true); }

        public void Seal(Thing t) { if (t != null) inner.TryAdd(t, true); }
        public ThingOwner GetDirectlyHeldThings() { return inner; }
        public void GetChildHolders(List<IThingHolder> outChildren) { ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, GetDirectlyHeldThings()); }

        public override string LabelNoCount { get { return who.NullOrEmpty() ? base.LabelNoCount : "pearl figure of " + who; } }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            string mine = who.NullOrEmpty() ? "Smooth, lustrous, and very still." : "It was " + who + ". The face is turned toward the water.";
            if (inner.Count > 0) mine += "\nSomething is sealed inside. Breaking the pearl would free it.";
            return s.NullOrEmpty() ? mine : s + "\n" + mine;
        }

        public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
        {
            if (Spawned && inner.Count > 0)
            {
                Map map = Map;
                IntVec3 at = Position;
                inner.TryDropAll(at, map, ThingPlaceMode.Near, null, null, true);
                if (wasColonist) Messages.Message("The pearl breaks. " + (who ?? "Someone") + " is inside it, half pearl and half not.", new TargetInfo(at, map), MessageTypeDefOf.NegativeEvent, false);
            }
            base.Destroy(mode);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref who, "who");
            Scribe_Values.Look(ref wasColonist, "wasColonist");
            Scribe_Deep.Look(ref inner, "inner", this);
            if (inner == null) inner = new ThingOwner<Thing>(this, false, LookMode.Deep, true);
        }
    }
}
