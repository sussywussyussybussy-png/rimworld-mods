// The Marrow Choir (Basic, cold cradle). A barnacled knot of bone lodged in the shallows; it cannot move. It sings a
// low chord that is always heard near it. The living who pass within its radius get "resonance" (bone ache: pain,
// slower legs, a slow sanity drain through the hediff), animals shy away from it, and anyone whose sanity has
// sunk below 0.35 (or, without VAE Insanity, whose bones ring too loudly) is compelled to walk to it and stand
// singing, growing barnacles, until they finish or are drafted away. When something dies near it the choir adds the
// voice: louder, and its radius grows by 2. A powered cold cradle settles it to a murmur with no compulsion; if the
// cradle loses power the choir wakes at once.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas.Tides.Species
{
    public class MarrowChoir : TideBehaviour
    {
        const int MaxVoices = 6;
        const int MaxSingers = 3;
        public const string SingJob = "OS_Tide_MarrowChoir_Sing";

        int voices;
        int intervals;
        int lastRetaliate = -9999;
        int singers;
        List<int> counted = new List<int>();                    // corpses already sung into it (thingIDNumber)
        Dictionary<Pawn, int> rest = new Dictionary<Pawn, int>(); // no new compulsion before this tick
        List<Pawn> restKeys; List<int> restVals;

        Sustainer song;
        SoundDef songDef;

        static HediffDef resonance;
        static JobDef singDef;
        static SoundDef choirSound, murmurSound;
        static bool looked, vae;

        static void Look()
        {
            if (looked) return;
            looked = true;
            choirSound = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Tide_MarrowChoir_Choir");
            murmurSound = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Tide_MarrowChoir_Murmur");
            resonance = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_MarrowChoir_Resonance");
            singDef = DefDatabase<JobDef>.GetNamedSilentFail(SingJob);
            vae = DefDatabase<NeedDef>.GetNamedSilentFail("VAEI_Sanity") != null;
        }

        public float Radius { get { return 10f + 2f * voices; } }

        // ------------------------------------------------------------------ arrival
        // The tide lodges it in the shallows the colony uses, not on some far beach (a dev summon placed near the
        // colonists stays where it was put).
        public override void Arrive()
        {
            List<Pawn> cols = TideKit.Colonists(Map);
            Pawn closest = TideKit.Nearest(cols, Body.Position);
            if (cols.Count == 0 || closest.Position.InHorDistOf(Body.Position, 40f)) return;
            int x = 0, z = 0;
            foreach (Pawn p in cols) { x += p.Position.x; z += p.Position.z; }
            IntVec3 shore = TideKit.NearestShore(Map, new IntVec3(x / cols.Count, 0, z / cols.Count), 56);
            if (!shore.IsValid) return;
            IntVec3 spot = IntVec3.Invalid;
            for (int i = 1; i < GenRadial.NumCellsInRadius(4f); i++)
            {
                IntVec3 c = shore + GenRadial.RadialPattern[i];
                if (c.InBounds(Map) && Bands.InSea(Map, c) && TideKit.IsWater(c, Map) && c.Walkable(Map) && c.GetFirstPawn(Map) == null) { spot = c; break; }
            }
            if (spot.IsValid && TideKit.Teleport(Body, spot)) comp.home = spot;
        }

        public override string ArrivalLetterText()
        {
            return "A knot of bone has come in with the tide and lodged in the shallows. Barnacles have rooted in every joint of it. It is singing.\n\n"
                + "The chord is low and patient. Those who work near it say their bones ache, and catch themselves humming it afterwards.\n\n"
                + "It cannot move. It has never needed to.";
        }

        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatSmall; }

        // ------------------------------------------------------------------ the chord (always heard near it)
        public override void Tick()
        {
            if (Body.Downed || Find.CurrentMap != Map) { EndSong(); return; }
            Look();
            SoundDef want = comp.Quiet ? murmurSound : choirSound;
            if (want == null) return;
            if (song != null && (song.Ended || songDef != want)) { if (!song.Ended) song.End(); song = null; }
            if (song == null)
            {
                song = want.TrySpawnSustainer(SoundInfo.InMap(new TargetInfo(Body), MaintenanceType.PerTick));
                songDef = want;
                if (song == null) return;
            }
            song.info.volumeFactor = comp.Quiet ? 1f : Mathf.Min(1.9f, 0.8f + 0.16f * voices + 0.12f * singers);
            song.Maintain();
        }

        void EndSong()
        {
            if (song != null && !song.Ended) song.End();
            song = null;
        }

        public override void OnDespawned(Map map) { EndSong(); singers = 0; }
        public override void OnKilled(Map map, DamageInfo? dinfo)
        {
            EndSong();
            if (map != null) Messages.Message("The Marrow Choir has fallen silent. One voice holds the note a moment longer than the others.", MessageTypeDefOf.PositiveEvent, false);
        }

        // ------------------------------------------------------------------ the mind
        public override void TickInterval()
        {
            Look();
            intervals++;
            if (comp.Quiet) { CheckCradle(); singers = 0; return; }

            float r = Radius, r2 = r * r;
            IntVec3 at = Body.Position;
            int nowSinging = 0;
            List<Pawn> all = new List<Pawn>(Map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == Body || p.Dead || !Bands.InSea(Map, p.Position) || TideIntegration.IsTide(p)) continue;
                if (singDef != null && p.CurJobDef == singDef && p.CurJob.targetA.Thing == Body) nowSinging++;
                float d2 = (p.Position - at).LengthHorizontalSquared;
                if (d2 > r2) continue;
                if (p.RaceProps.Humanlike && !p.IsMutant && p.RaceProps.IsFlesh)
                {
                    if (resonance != null) HealthUtility.AdjustSeverity(p, resonance, 0.006f + 0.010f * (1f - Mathf.Sqrt(d2) / r));
                }
                else if (p.RaceProps.Animal && d2 <= r2 * 0.81f && !Mover.IsFish(p)) Shoo(p, r);
            }
            singers = nowSinging;
            HearTheDead(at, r);
            if (intervals % 4 == 0) Compel(at, nowSinging);
        }

        // The doesntMove race never needs a job of its own.
        public override Job TryGiveJob() { return null; }

        // Animals will not stay near it.
        void Shoo(Pawn a, float r)
        {
            if (a.Downed || a.InMentalState || a.CarriedBy != null || a.jobs == null || !RestUtility.Awake(a)) return;
            if (a.CurJobDef == JobDefOf.Flee) return;
            IntVec3 dest = CellFinderLoose.GetFleeDest(a, new List<Thing> { Body }, r + 8f);
            if (!dest.IsValid || dest == a.Position) return;
            Job j = JobMaker.MakeJob(JobDefOf.Flee, dest, Body);
            TideKit.Force(a, j);
        }

        // A death within its radius adds the voice.
        void HearTheDead(IntVec3 at, float r)
        {
            List<Thing> corpses = Map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            for (int i = 0; i < corpses.Count; i++)
            {
                Corpse c = corpses[i] as Corpse;
                if (c == null || c.InnerPawn == null || Now - c.timeOfDeath > 600) continue;
                if (!c.Position.InHorDistOf(at, r) || counted.Contains(c.thingIDNumber)) continue;
                Pawn dead = c.InnerPawn;
                if (!dead.RaceProps.IsFlesh || TideIntegration.IsTide(dead)) continue;
                counted.Add(c.thingIDNumber);
                if (counted.Count > 40) counted.RemoveAt(0);
                AddVoice(dead);
            }
        }

        void AddVoice(Pawn dead)
        {
            if (voices < MaxVoices) voices++;
            TideKit.Play("OS_Tide_MarrowChoir_Swell", Body);
            TideKit.Play("OS_Tide_MarrowChoir_Crack", Body);
            if (FleckDefOf.PsycastAreaEffect != null && Body.Position.ShouldSpawnMotesAt(Map)) FleckMaker.Static(Body.DrawPos, Map, FleckDefOf.PsycastAreaEffect, Radius);
            bool person = dead.RaceProps.Humanlike;
            if (person)
                Messages.Message("The Marrow Choir sings with one more voice. Those who knew " + dead.LabelShort + " say it is the highest one.", new LookTargets(Body), MessageTypeDefOf.NegativeEvent, false);
            else
                Messages.Message("The Marrow Choir's chord deepens.", new LookTargets(Body), MessageTypeDefOf.NeutralEvent, false);
            foreach (Pawn p in TideKit.Colonists(Map))
            {
                if (!p.Position.InHorDistOf(Body.Position, Radius + 12f) || !TideKit.CanHear(p)) continue;
                TideKit.Sanity(p, person ? -0.015f : -0.005f);
                if (person) TideKit.Thought(p, "OS_Tide_MarrowChoir_NewVoice");
            }
        }

        // The low in mind walk to it and sing.
        void Compel(IntVec3 at, int nowSinging)
        {
            if (singDef == null || nowSinging >= MaxSingers) return;
            List<Pawn> cols = TideKit.Colonists(Map);
            for (int i = 0; i < cols.Count && nowSinging < MaxSingers; i++)
            {
                Pawn p = cols[i];
                if (p.Downed || p.Drafted || p.InMentalState || p.CarriedBy != null || !RestUtility.Awake(p) || !TideKit.CanHear(p)) continue;
                if (p.CurJobDef == singDef || (p.CurJob != null && p.CurJob.playerForced)) continue;
                if (!p.Position.InHorDistOf(at, 50f)) continue;
                int until;
                if (rest.TryGetValue(p, out until) && Now < until) continue;
                Hediff h = resonance == null ? null : p.health.hediffSet.GetFirstHediffOfDef(resonance, false);
                float sev = h == null ? 0f : h.Severity;
                bool drawn = (vae && TideKit.SanityOf(p) < 0.35f) || (!vae && sev >= 0.55f) || sev >= 0.85f;
                if (!drawn) continue;
                IntVec3 spot;
                if (!SingingSpot(p, out spot)) continue;
                Job j = JobMaker.MakeJob(singDef, Body, spot);
                j.count = Rand.Range(2500, 5000);
                j.locomotionUrgency = LocomotionUrgency.Walk;
                TideKit.Force(p, j);
                if (p.CurJobDef != singDef) continue;
                rest[p] = Now + 6 * Hour;
                nowSinging++;
                Messages.Message(p.LabelShortCap + " has put down what they were doing and is walking toward the Marrow Choir, humming.", new LookTargets(p), MessageTypeDefOf.NegativeEvent, false);
            }
        }

        bool SingingSpot(Pawn p, out IntVec3 spot)
        {
            Map map = Map;
            Pawn self = Body;
            return CellFinder.TryFindRandomCellNear(self.Position, map, comp.Big != null ? Mathf.CeilToInt(2.6f + 0.45f * voices) : 2, c => c != self.Position && c.InBounds(map) && (comp.Big == null || comp.BodyDistance(c) >= 1f) && Bands.InSea(map, c) && c.Standable(map)
                && c.GetFirstPawn(map) == null && p.CanReach(c, PathEndMode.OnCell, Danger.Deadly), out spot);
        }

        // ------------------------------------------------------------------ the singers (called by MarrowChoirSing)
        internal void Sing(Pawn p, int ticks)
        {
            if (!p.Spawned || p.Dead) return;
            if (resonance != null) HealthUtility.AdjustSeverity(p, resonance, 0.02f);
            TideKit.Sanity(p, -0.001f);
            if (ticks % 300 == 0 && p.Position.ShouldSpawnMotesAt(p.Map))
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 0.6f), p.Map, Rand.Element("...ooooh...", "...aaah...", "...mmmm...", "...ooo..."), TideKit.Voice, 2.5f);
            if (ticks % 600 == 0)
            {
                DamageDef barnacle = DefDatabase<DamageDef>.GetNamedSilentFail("OS_Tide_MarrowChoir_Barnacle") ?? DamageDefOf.Scratch;
                p.TakeDamage(new DamageInfo(barnacle, Rand.Range(1.5f, 3f), 0f, -1f, null));
                TideKit.Play("OS_Tide_MarrowChoir_Crack", p);
            }
        }

        internal void DoneSinging(Pawn p, bool completed)
        {
            if (p == null || p.Dead) return;
            rest[p] = Now + (completed ? 8 : 4) * Hour;
            if (completed) TideKit.Thought(p, "OS_Tide_MarrowChoir_Sang");
            else TideKit.Sanity(p, -0.01f);   // torn out of the chord
        }

        // ------------------------------------------------------------------ hurt, studied
        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            if (Body.Dead) return;
            Pawn by = dinfo.Instigator as Pawn;
            // the barnacles bite back at anything close enough to strike it
            if (by != null && !by.Dead && by.Spawned && dinfo.Def != null && !dinfo.Def.isRanged && !dinfo.Def.isExplosive
                && comp.BodyDistance(by.Position) <= 1.7f && Now - lastRetaliate > 120)
            {
                lastRetaliate = Now;
                by.TakeDamage(new DamageInfo(DamageDefOf.Stab, Rand.Range(6f, 9f), 0.2f, -1f, Body));
            }
            TideKit.Play("OS_Tide_MarrowChoir_Crack", Body);
            // a wound makes the chord crack: everyone in its radius rings with it
            if (resonance == null) return;
            foreach (Pawn p in TideKit.Colonists(Map))
                if (p.Position.InHorDistOf(Body.Position, Radius)) HealthUtility.AdjustSeverity(p, resonance, 0.04f);
        }

        public override void OnStudied(Pawn studier)
        {
            Look();
            if (studier == null || studier.Dead || resonance == null) return;
            HealthUtility.AdjustSeverity(studier, resonance, 0.15f);
        }

        // ------------------------------------------------------------------ the cold cradle
        public override string ServiceLabel { get { return "Chill it in the cradle (2 days)"; } }
        public override bool StationOperational(ShoreStation at) { return at != null && at.Powered; }
        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            comp.Settle(48);
            EndSong();
            Messages.Message("Frost creeps over the Marrow Choir. The chord sinks to a murmur.", new LookTargets(Body), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        // While settled: if the cradle loses power (or is gone) it wakes at once.
        void CheckCradle()
        {
            ShoreStation st = comp.station;
            if (st == null) return;
            if (st.Spawned && !st.Destroyed && st.Map == Map && st.Powered && st.Position.InHorDistOf(Body.Position, ShoreStation.Reach)) return;
            comp.quietUntil = Now;
            TideKit.Play("OS_Tide_MarrowChoir_Swell", Body);
            Messages.Message("The cradle's cold has failed. The Marrow Choir lifts its voice again.", new LookTargets(Body), MessageTypeDefOf.ThreatSmall, false);
        }

        // ------------------------------------------------------------------ inspect, mind, save
        public override string InspectExtra()
        {
            string s = voices == 0 ? "It sings with no borrowed voices." : "It sings with " + voices + " borrowed voice" + (voices == 1 ? "" : "s") + ".";
            if (singers > 0) s += " " + singers + " singing with it.";
            return s;
        }

        public override string MindContext(Pawn about)
        {
            if (about == null || !about.Spawned || about.Map != Map || !about.Position.InHorDistOf(Body.Position, Radius + 10f)) return null;
            return "A chord of many voices comes from a knot of bone in the shallows. Your bones ache with it, and part of you wants to go and stand beside it and sing.";
        }

        // Every voice it adds makes the knot bigger (BigBody.cs).
        public override void BigPose(BigPose pose) { pose.scale = 1f + 0.2f * voices; }

        public override void ExposeData()
        {
            if (Scribe.mode == LoadSaveMode.Saving)
            {
                var dead = new List<Pawn>();
                foreach (KeyValuePair<Pawn, int> kv in rest) if (kv.Key == null || kv.Key.Dead || kv.Key.Discarded || kv.Value < Now) dead.Add(kv.Key);
                foreach (Pawn p in dead) rest.Remove(p);
            }
            Scribe_Values.Look(ref voices, "voices");
            Scribe_Values.Look(ref lastRetaliate, "lastRetaliate", -9999);
            Scribe_Collections.Look(ref counted, "counted", LookMode.Value);
            Scribe_Collections.Look(ref rest, "rest", LookMode.Reference, LookMode.Value, ref restKeys, ref restVals, false, false, false);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (counted == null) counted = new List<int>();
                if (rest == null) rest = new Dictionary<Pawn, int>();
                // (no rest.Remove(null): Dictionary.Remove throws on a null key, and the loader already skips
                // entries whose pawn could not be resolved)
            }
        }
    }

    // The compelled song: walk to the Marrow Choir, stand beside it facing it and sing for job.count ticks.
    // Drafting (or any player order) ends it.
    public class MarrowChoirSing : JobDriver
    {
        int sung;

        MarrowChoir Choir
        {
            get
            {
                Pawn c = job.targetA.Thing as Pawn;
                TideEntity e = c == null ? null : c.TryGetComp<TideEntity>();
                return e == null ? null : e.Behaviour as MarrowChoir;
            }
        }

        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOn(delegate
            {
                Pawn c = job.targetA.Thing as Pawn;
                if (c == null || !c.Spawned || c.Dead || c.Downed || c.Map != pawn.Map) return true;
                TideEntity e = c.TryGetComp<TideEntity>();
                return e == null || e.Quiet;
            });
            yield return Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell);
            Toil sing = ToilMaker.MakeToil("MarrowChoirSing");
            sing.initAction = delegate
            {
                pawn.pather.StopDead();
                TideKit.Play("OS_Tide_MarrowChoir_Swell", pawn);
            };
            sing.tickAction = delegate
            {
                if (pawn.rotationTracker != null) pawn.rotationTracker.FaceTarget(job.targetA);
                sung++;
                if (sung % 60 == 0) { MarrowChoir c = Choir; if (c != null) c.Sing(pawn, sung); }
                if (sung >= Math.Max(600, job.count)) ReadyForNextToil();
            };
            sing.handlingFacing = true;
            sing.defaultCompleteMode = ToilCompleteMode.Never;
            sing.socialMode = RandomSocialMode.Off;
            sing.AddFinishAction(delegate { MarrowChoir c = Choir; if (c != null) c.DoneSinging(pawn, sung >= Math.Max(600, job.count)); });
            yield return sing;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref sung, "sung");
        }
    }
}
