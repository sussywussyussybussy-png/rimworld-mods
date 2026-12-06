// The Sounding (Ultimate; keeper's desk). A lead line coiled on the shore that returns the same depth from every
// sounding. It never moves. It needs a keeper: someone who holds the figure and does not say it.
//   Unkept: once each night it sounds a colonist. That one wakes counting under their breath, never reaching the
//   number, and walks into the sea to "the depth" (the deepest water they can reach) and stands there while the water
//   closes over them (water in the lungs; real drowning danger). Drafting stops the walk, at a cost. The figure stays
//   with them (a hediff) and pulls them back to the water every few hours until it fades.
//   Kept: the keeper's desk service hands the book to a keeper. Only the keeper pays: their sanity drains and the
//   strain of keeping grows day by day (about ten days before they break). The keeper must hand the book on (the
//   service again, with another colonist) before they die or break. If the keeper dies, breaks (mental break, madness)
//   or the strain fills, every colonist learns the figure at once: a large sanity loss and several walks into the sea.
//   A keeper carried off the map for more than a day simply loses the book (the Sounding is unkept again).
// Becoming keeper cures that colonist's own obsession. Studying it unkept puts the figure into the researcher.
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
    public class Sounding : TideBehaviour
    {
        const float StrainPerDay = 0.1f;          // ten days of keeping before the keeper breaks
        const float WalkThreshold = 0.2f;

        Pawn keeper;
        int keptSince = -1;
        float strain;
        int keeperAwaySince = -1;
        int lastNight = -1;
        int nextSounding = -1;
        int lastHour = -1;
        int soundings;
        int spills;
        Pawn lastSounded;
        bool ended;
        IntVec3 lineEnd = IntVec3.Invalid;      // not saved: where its line runs out to (looked for again now and then)
        int lineAt = -999999;

        // The line runs out from the coil into the sea, to the deepest water within its length, and the lead hangs there (BigBody.cs).
        public override void BigPose(BigPose pose)
        {
            if (!Body.Spawned) return;
            if (Now - lineAt > 2500 || Now < lineAt) { lineAt = Now; lineEnd = SoundingMind.LineEnd(Map, Body.Position); }
            if (!lineEnd.IsValid) return;
            pose.line = true;
            pose.lineTo = lineEnd.ToVector3Shifted();
        }

        public Pawn Keeper { get { return keeper; } }

        // ------------------------------------------------------------------ arrival
        public override void Arrive()
        {
            Map map = Map;
            if (TideKit.IsWater(Body.Position, map))
            {
                IntVec3 shore = TideKit.NearestShore(map, Body.Position, 30);
                if (shore.IsValid) TideKit.Teleport(Body, shore);
            }
            comp.home = Body.Position;
            lastHour = Now;
            TideKit.Play("OS_Tide_Sounding_Plumb", Body);
        }

        public override string ArrivalLetterText()
        {
            return "A lead line lies coiled on the shore, the lead still wet, the knots at each fathom swollen tight. Beside it, "
                + "a keeper's book with one entry, repeated down every page: the same depth, in the same place, every time.\n\n"
                + "Whoever wrote it stopped saying the figure aloud. They wrote that it is easier to carry if one person carries it.";
        }
        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatBig; }

        // ------------------------------------------------------------------ every second
        public override void TickInterval()
        {
            Map map = Map;
            if (map == null || ended) return;
            int now = Now;

            if (keeper != null) TendKeeper(map);
            else
            {
                comp.quietUntil = 0;
                int hour = GenLocalDate.HourOfDay(map);
                bool night = hour >= 22 || hour < 4;
                if (night && nextSounding < 0 && (lastNight < 0 || now - lastNight > 40000))
                    nextSounding = now + Rand.Range(0, 3 * Hour);
                if (nextSounding >= 0 && now >= nextSounding)
                {
                    nextSounding = -1;
                    lastNight = now;
                    SoundOne(map);
                }
            }

            if (lastHour < 0 || now - lastHour >= Hour)
            {
                lastHour = now;
                PullTheObsessed(map);
            }

            if (Rand.MTBEventOccurs(0.18f, Day, 60f)) TideKit.Play("OS_Tide_Sounding_Buoy", Body);
        }

        // ------------------------------------------------------------------ the keeper
        void TendKeeper(Map map)
        {
            Pawn k = keeper;
            if (k.Dead) { Spill(map, k.LabelShort + " is dead. ", true); return; }
            if (!TideKit.OnMap(k, map))
            {
                if (keeperAwaySince < 0) keeperAwaySince = Now;
                else if (Now - keeperAwaySince > Day)
                {
                    Messages.Message(k.LabelShortCap + " has been away from the Sounding too long. Nobody keeps the book now.", Body, MessageTypeDefOf.ThreatSmall, false);
                    Release(k, false);
                }
                return;
            }
            keeperAwaySince = -1;
            strain = Mathf.Min(1f, strain + StrainPerDay * 60f / Day);
            SoundingMind.SetKeeperHediff(k, strain);
            bool broke = k.InMentalState && (k.MentalStateDef == null || k.MentalStateDef.IsExtreme || k.MentalStateDef.IsAggro || k.MentalStateDef.defName == "VAEI_Madness");
            if (strain >= 1f || broke || TideKit.SanityOf(k) <= 0.03f)
            {
                Spill(map, k.LabelShort + " has broken under the figure. ", false);
                return;
            }
            // Settled for as long as the keeper can hold it.
            comp.quietUntil = Now + Mathf.RoundToInt((1f - strain) / StrainPerDay * Day);
            if (Rand.MTBEventOccurs(1.5f, Day, 60f) && k.Spawned) TideKit.Say(k, Rand.Element("...", "by the mark...", "and a half...", "deep..."), false, TideKit.Voice);
        }

        void Release(Pawn k, bool relief)
        {
            SoundingMind.SetKeeperHediff(k, -1f);
            if (relief && k != null && !k.Dead) TideKit.Thought(k, "OS_Tide_Sounding_HandedOn");
            keeper = null;
            nextSounding = -1;           // a sounding planned before the book was taken does not fire now
            strain = 0f;
            keptSince = -1;
            keeperAwaySince = -1;
            comp.quietUntil = 0;
        }

        // Everyone learns it at once.
        void Spill(Map map, string why, bool died)
        {
            Pawn old = keeper;
            Release(old, false);
            spills++;
            List<Pawn> all = TideKit.Colonists(map);
            foreach (Pawn p in all)
            {
                SoundingMind.Sanity(p, -0.10f, "learning the figure all at once");
                SoundingMind.Obsess(p, 0.55f);
                TideKit.Thought(p, "OS_Tide_Dread");
            }
            TideKit.PlayOnCamera("OS_Tide_Sounding_Spill", map);
            TideKit.Shake(map, 1.5f);
            all.Sort((a, b) => TideKit.SanityOf(a).CompareTo(TideKit.SanityOf(b)));
            int walkers = 0;
            if (!died && old != null && TideKit.OnMap(old, map) && Walk(old, false)) walkers++;
            foreach (Pawn p in all)
            {
                if (walkers >= 3) break;
                if (p == old) continue;
                if (Walk(p, false)) walkers++;
            }
            Find.LetterStack.ReceiveLetter("The figure is loose",
                why + "The book is unkept, and the figure it held is in everyone now. Every colonist knows the depth, and none of them "
                + "will say it.\n\n" + (walkers > 0 ? walkers + (walkers == 1 ? " of them is" : " of them are") + " already walking down to the water. Draft them.\n\n" : "")
                + "Choose a new keeper at the keeper's desk. Only one person should carry it.",
                LetterDefOf.ThreatBig, new LookTargets(Body));
        }

        // ------------------------------------------------------------------ unkept: the night's sounding
        void SoundOne(Map map)
        {
            List<Pawn> list = TideKit.Colonists(map);
            if (list.Count == 0) return;
            Pawn who = list.RandomElementByWeight(p => (p == lastSounded ? 0.3f : 1f) * (1f + 2f * (1f - TideKit.SanityOf(p))) * (p.Drafted ? 0.4f : 1f));
            lastSounded = who;
            soundings++;
            TideKit.Play("OS_Tide_Sounding_Plumb", Body);
            if (Body.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(Body.DrawPos, map, 1.6f, 3f);
            SoundingMind.Obsess(who, 0.6f);
            SoundingMind.Sanity(who, -0.08f, "being sounded");
            TideKit.Play("OS_Tide_Sounding_Count", who);
            bool walking = Walk(who, true);
            string n = who.LabelShort;
            string text = "In the night the line by the shore ran out on its own, and the lead went down, and came up wet.\n\n"
                + n + " woke counting under " + SoundingMind.His(who) + " breath, very carefully, and stops just before the number every time. "
                + (walking ? SoundingMind.HeCap(who) + " is walking down to the water now, to see how deep it is. Draft " + SoundingMind.Him(who) + "."
                           : SoundingMind.HeCap(who) + " is not walking yet.")
                + "\n\nWhile nobody keeps the book, the Sounding will take a sounding every night. Entrust it to a keeper at the keeper's desk.";
            Find.LetterStack.ReceiveLetter("The Sounding: " + n, text, soundings == 1 ? LetterDefOf.ThreatBig : LetterDefOf.ThreatSmall, new LookTargets(new Thing[] { who, Body }));
        }

        // Those with the figure in them go back to the water every few hours.
        void PullTheObsessed(Map map)
        {
            HediffDef fig = SoundingMind.Figure;
            if (fig == null) return;
            foreach (Pawn p in TideKit.Colonists(map))
            {
                if (p == keeper) continue;
                Hediff h = p.health.hediffSet.GetFirstHediffOfDef(fig, false);
                if (h == null || h.Severity < WalkThreshold) continue;
                if (Rand.Chance(0.3f)) TideKit.Play("OS_Tide_Sounding_Count", p);
                SoundingMind.Sanity(p, -0.004f, null);
                if (Rand.Chance(h.Severity * 0.35f)) Walk(p, false);
            }
        }

        bool Walk(Pawn p, bool quietMessage)
        {
            JobDef walk = SoundingMind.WalkJob;
            if (walk == null || !TideKit.OnMap(p, Map) || p.Downed || p.Drafted || p.InMentalState) return false;
            if (p.CurJob != null && p.CurJob.def == walk) return false;
            IntVec3 to;
            // they follow the line down to the lead, if they can get there; otherwise the deepest water they can reach
            if (comp.Big != null && lineEnd.IsValid && lineEnd.InBounds(Map) && p.CanReach(lineEnd, PathEndMode.OnCell, Danger.Deadly)) to = lineEnd;
            else if (!SoundingMind.FindDepth(p, out to)) return false;
            Job j = JobMaker.MakeJob(walk, to, Body);
            j.count = Rand.Range(2000, 3200);
            j.locomotionUrgency = LocomotionUrgency.Walk;
            TideKit.Force(p, j);
            if (!quietMessage)
                Messages.Message(p.LabelShortCap + " is counting under " + SoundingMind.His(p) + " breath and walking into the sea, to the depth. Draft "
                    + SoundingMind.Him(p) + " to stop it.", p, MessageTypeDefOf.ThreatSmall, false);
            return true;
        }

        // ------------------------------------------------------------------ station: the keeper's desk
        public override string ServiceLabel { get { return keeper == null ? "Entrust the book to the keeper" : "Hand the book on to the keeper"; } }
        public override bool ReadyForService(out string reason)
        {
            reason = null;
            if (ended) { reason = "The line has parted. There is nothing left to keep."; return false; }
            return true;
        }
        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            if (worker == null || worker.Dead) return false;
            nextSounding = -1;
            if (worker == keeper)
            {
                Messages.Message(worker.LabelShortCap + " already keeps the book. Another colonist must take it from " + SoundingMind.Him(worker) + ".", Body, MessageTypeDefOf.RejectInput, false);
                return false;
            }
            Pawn old = keeper;
            if (old != null)
            {
                Release(old, true);
                Messages.Message(old.LabelShortCap + " has handed the book on to " + worker.LabelShort + ", and for the first time in days says something without counting first.", worker, MessageTypeDefOf.PositiveEvent, false);
            }
            keeper = worker;
            keptSince = Now;
            strain = 0f;
            keeperAwaySince = -1;
            SoundingMind.Obsess(worker, -1f);   // the keeper holds the figure: it no longer pulls them
            SoundingMind.SetKeeperHediff(worker, 0f);
            SoundingMind.Sanity(worker, -0.03f, "taking the figure and not saying it");
            comp.quietUntil = Now + Mathf.RoundToInt(1f / StrainPerDay * Day);
            TideKit.Play("OS_Tide_Sounding_Buoy", Body);
            return true;
        }

        public override void OnStudied(Pawn studier)
        {
            if (studier == null) return;
            SoundingMind.Sanity(studier, -0.03f, "trying to read the sounding");
            if (keeper == null) { SoundingMind.Obsess(studier, 0.3f); TideKit.Play("OS_Tide_Sounding_Count", studier); }
            else strain = Mathf.Min(1f, strain + 0.03f);
        }

        // ------------------------------------------------------------------ capture, death
        public override void OnDespawned(Map map)
        {
            // Carried off to a platform: the book closes. The keeper rests while it is held, and keeps the book.
            if (!Body.Dead && keeper != null && !keeper.Dead) SoundingMind.SetKeeperHediff(keeper, -1f);
        }

        public override void OnSpawned(bool respawningAfterLoad)
        {
            if (respawningAfterLoad || !comp.arrived || keeper == null || ended) return;
            // Back from a platform. A keeper who died while it was held took the figure with them: nothing spills.
            if (keeper.Dead || keeper.Destroyed) { Release(keeper, false); return; }
            SoundingMind.SetKeeperHediff(keeper, strain);
        }

        public override void OnKilled(Map map, DamageInfo? dinfo)
        {
            if (ended) return;
            ended = true;
            if (keeper != null) { Pawn k = keeper; Release(k, true); }
            if (map != null)
            {
                HediffDef fig = SoundingMind.Figure;
                if (fig != null)
                    foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
                    {
                        Hediff h = p.health == null ? null : p.health.hediffSet.GetFirstHediffOfDef(fig, false);
                        if (h != null) h.Severity = Mathf.Max(0.01f, h.Severity - 0.5f);
                    }
                Messages.Message("The line has parted. Nobody can remember the figure, and nobody tries.", new TargetInfo(Body.PositionHeld, map), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ------------------------------------------------------------------ inspect, gizmos, mind
        public override string InspectExtra()
        {
            if (ended) return null;
            if (keeper == null)
                return "Nobody keeps the book. It will sound someone tonight." + (soundings > 0 ? "\nSoundings taken: " + soundings : "");
            string s = "Keeper: " + keeper.LabelShort + " (for " + (keptSince >= 0 ? ((Now - keptSince) / (float)Day).ToString("0.0") : "?") + " days; strain " + Mathf.RoundToInt(strain * 100f) + "%)";
            float san = TideKit.SanityOf(keeper);
            if (san < 0.999f) s += ", sanity " + Mathf.RoundToInt(san * 100f) + "%";
            if (keeperAwaySince >= 0) s += "\nThe keeper is away. The book will not wait long.";
            else if (strain >= 0.7f) s += "\nThe keeper is close to breaking. Hand the book on.";
            return s;
        }

        public override IEnumerable<Gizmo> Gizmos()
        {
            if (!Prefs.DevMode) yield break;
            yield return new Command_Action { defaultLabel = "DEV: take a sounding", action = () => SoundOne(Map) };
            if (keeper != null) yield return new Command_Action { defaultLabel = "DEV: keeper strain +30%", action = () => { strain = Mathf.Min(1f, strain + 0.3f); } };
        }

        public override string MindContext(Pawn about)
        {
            if (about == null) return null;
            if (about == keeper) return "You keep the Sounding's book: you know a depth, a single figure, and you must never say it aloud. It is getting harder to hold.";
            HediffDef fig = SoundingMind.Figure;
            if (fig != null && about.health != null && about.health.hediffSet.GetFirstHediffOfDef(fig, false) != null)
                return "You know a depth. You keep counting toward it and stopping just short. Part of you wants to walk into the sea and see.";
            return null;
        }

        public override void ExposeData()
        {
            Scribe_References.Look(ref keeper, "keeper");
            Scribe_Values.Look(ref keptSince, "keptSince", -1);
            Scribe_Values.Look(ref strain, "strain");
            Scribe_Values.Look(ref keeperAwaySince, "keeperAwaySince", -1);
            Scribe_Values.Look(ref lastNight, "lastNight", -1);
            Scribe_Values.Look(ref nextSounding, "nextSounding", -1);
            Scribe_Values.Look(ref lastHour, "lastHour", -1);
            Scribe_Values.Look(ref soundings, "soundings");
            Scribe_Values.Look(ref spills, "spills");
            Scribe_References.Look(ref lastSounded, "lastSounded");
            Scribe_Values.Look(ref ended, "ended");
        }
    }

    public static class SoundingMind
    {
        static bool looked, sanityLooked;
        static HediffDef figure, keeperDef, under;
        static JobDef walk;
        static System.Reflection.MethodInfo sanityGain;

        static void Look()
        {
            if (looked) return;
            looked = true;
            figure = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_Sounding_Figure");
            keeperDef = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_Sounding_Keeper");
            under = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_Sounding_Under");
            walk = DefDatabase<JobDef>.GetNamedSilentFail("OS_Tide_Sounding_Walk");
        }
        public static HediffDef Figure { get { Look(); return figure; } }
        public static HediffDef Under { get { Look(); return under; } }
        public static JobDef WalkJob { get { Look(); return walk; } }

        // amount < 0 removes it.
        public static void Obsess(Pawn p, float amount)
        {
            Look();
            if (figure == null || p == null || p.Dead || p.health == null) return;
            Hediff h = p.health.hediffSet.GetFirstHediffOfDef(figure, false);
            if (amount < 0f) { if (h != null) p.health.RemoveHediff(h); return; }
            if (h == null) { h = p.health.AddHediff(figure, null, null, null); if (h != null) h.Severity = amount; }
            else h.Severity = Mathf.Min(1f, Mathf.Max(h.Severity, amount) + 0.1f);
        }

        // severity < 0 removes it.
        public static void SetKeeperHediff(Pawn p, float severity)
        {
            Look();
            if (keeperDef == null || p == null || p.Dead || p.health == null) return;
            Hediff h = p.health.hediffSet.GetFirstHediffOfDef(keeperDef, false);
            if (severity < 0f) { if (h != null) p.health.RemoveHediff(h); return; }
            if (h == null) h = p.health.AddHediff(keeperDef, null, null, null);
            if (h != null) h.Severity = Mathf.Clamp(severity, 0.01f, 1f);
        }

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

        public static string His(Pawn p) { return p.gender == Gender.Male ? "his" : p.gender == Gender.Female ? "her" : "their"; }
        public static string Him(Pawn p) { return p.gender == Gender.Male ? "him" : p.gender == Gender.Female ? "her" : "them"; }
        public static string HeCap(Pawn p) { return p.gender == Gender.Male ? "He" : p.gender == Gender.Female ? "She" : "They"; }

        // "The depth": the deepest water this pawn can walk to. If there is no water it can reach, it walks to the line
        // itself and stands there counting.
        // Where the line ends: the deepest walkable water within twenty cells of the coil.
        public static IntVec3 LineEnd(Map map, IntVec3 from)
        {
            IntVec3 best = IntVec3.Invalid;
            if (map == null) return best;
            int score = int.MinValue, n = GenRadial.NumCellsInRadius(20f);
            for (int i = 1; i < n; i++)
            {
                IntVec3 c = from + GenRadial.RadialPattern[i];
                if (!c.InBounds(map) || !Bands.InSea(map, c) || !TideKit.IsWater(c, map) || !c.Walkable(map)) continue;
                int s = TideKit.DistanceToLand(map, c) * 4 + (TideKit.IsDeep(c, map) ? 60 : 0) + (TideKit.IsSea(c, map) ? 10 : 0) + (int)(c - from).LengthHorizontal;
                if (s > score) { score = s; best = c; }
            }
            return best;
        }

        public static bool FindDepth(Pawn p, out IntVec3 cell)
        {
            cell = IntVec3.Invalid;
            Map map = p.Map;
            if (map == null) return false;
            IntVec3 start = TideKit.NearestWater(map, p.Position, 56);
            if (start.IsValid)
            {
                int best = int.MinValue, checks = 0;
                int n = GenRadial.NumCellsInRadius(22);
                for (int i = 0; i < n && checks < 80; i += 2)
                {
                    IntVec3 c = start + GenRadial.RadialPattern[i];
                    if (!c.InBounds(map) || !Bands.InSea(map, c) || !TideKit.IsWater(c, map) || !c.Walkable(map)) continue;
                    int score = TideKit.DistanceToLand(map, c) * 4 + (TideKit.IsDeep(c, map) ? 60 : 0) + (TideKit.IsSea(c, map) ? 10 : 0);
                    if (score <= best) continue;
                    checks++;
                    if (!p.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) continue;
                    best = score;
                    cell = c;
                }
            }
            return cell.IsValid;
        }
    }

    // Walk to the depth and stand there until the count is done (or someone drafts you out of it).
    public class SoundingWalkDriver : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            AddFinishAction(cond =>
            {
                if (pawn == null || pawn.Dead) return;
                if (cond == JobCondition.Succeeded)
                {
                    // It took its sounding: the figure loosens a little.
                    HediffDef fig = SoundingMind.Figure;
                    Hediff h = fig == null ? null : pawn.health.hediffSet.GetFirstHediffOfDef(fig, false);
                    if (h != null) h.Severity = Mathf.Max(0.01f, h.Severity - 0.25f);
                }
                else if (pawn.Drafted) SoundingMind.Sanity(pawn, -0.02f, "being stopped short of the depth");
            });
            Toil go = Toils_Goto.GotoCell(TargetIndex.A, PathEndMode.OnCell);
            go.tickAction = () =>
            {
                if (TideTime.Due(pawn, 400) && pawn.Position.ShouldSpawnMotesAt(pawn.Map))
                    MoteMaker.ThrowText(pawn.DrawPos + new Vector3(0f, 0f, 0.6f), pawn.Map, Rand.Element("...", "by the mark...", "and a quarter...", "deep...", "..."), TideKit.Voice, 2.5f);
            };
            yield return go;
            Toil stand = ToilMaker.MakeToil("SoundingStand");
            stand.defaultCompleteMode = ToilCompleteMode.Delay;
            stand.defaultDuration = Math.Max(600, job.count);
            stand.socialMode = RandomSocialMode.Off;
            stand.tickAction = () =>
            {
                if (!TideTime.Due(pawn, 60) || !pawn.Spawned) return;
                Map map = pawn.Map;
                bool water = TideKit.IsWater(pawn.Position, map);
                if (water)
                {
                    HediffDef under = SoundingMind.Under;
                    if (under != null) HealthUtility.AdjustSeverity(pawn, under, TideKit.IsDeep(pawn.Position, map) ? 0.011f : 0.004f);
                    if (TideTime.Due(pawn, 480) && pawn.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(pawn.DrawPos, map, 0.9f, 1.2f);
                }
                if (TideTime.Due(pawn, 720)) TideKit.Play("OS_Tide_Sounding_Count", pawn);
            };
            yield return stand;
        }
    }
}
