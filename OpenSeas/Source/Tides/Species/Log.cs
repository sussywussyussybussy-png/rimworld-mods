// The Log (Advanced; covered sounding basin: submerge the ledger). A sodden ledger washed up on the shore, its pages
// filled in the handwriting of whoever last opened it. It never moves. Every dawn it writes an entry about a colonist
// and an hour later that day ("Ina went into the water at noon."), sent as a letter. At that hour, unless the ledger
// has been submerged since, the entry comes true: the colonist puts down what they are doing and walks into the sea
// (draft them to stop it, at a cost to the mind), or falls on the rocks, or chokes on brine that was never swallowed.
// Each day it stays dry another page fills in and the entries grow worse; from the fourth page it writes two a dawn.
// Whoever reads it (a colonist sent to read, a researcher studying it, or the one who strikes it) is in its handwriting
// now, and the next entry is about them: a way to choose who carries tomorrow's page.
// It shows what is coming (below, "the ink runs"): ink spreads from under it in the two hours before an entry is due,
// and in the last hour it shivers and its pages turn by themselves.
//
// The class is LogLedger, not Log: a public type named Log in this namespace would hide Verse.Log from every other
// species file.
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
    public class LogLedger : TideBehaviour
    {
        public const int FateWater = 0, FateFall = 1, FateBrine = 2;

        Pawn reader;                     // the next subject: the last one to read it
        string hand;                     // whose handwriting fills the pages
        int pages;                       // days dry since it was last submerged
        int lastDawn = -1;
        int written;
        List<LogEntry> pending = new List<LogEntry>();
        List<string> history = new List<string>();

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
            hand = null;
            if (GenLocalDate.HourOfDay(map) == 6) lastDawn = Now;   // it has already written today: nothing yet
        }

        public override string ArrivalLetterText()
        {
            return "A ledger has washed up on the shore, swollen with seawater, its boards split. It should be pulp. The pages "
                + "turn cleanly.\n\nThe early entries are weather and depths, a ship's ordinary days, in a hand nobody here "
                + "recognises. Then the hand changes. The last page is dated tomorrow, and it is blank, and the ink on the "
                + "facing page is still wet.";
        }
        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatSmall; }

        // ------------------------------------------------------------------ every second
        public override void TickInterval()
        {
            Map map = Map;
            if (map == null) return;
            int now = Now;
            if (GenLocalDate.HourOfDay(map) == 6 && (lastDawn < 0 || now - lastDawn > 40000))
            {
                lastDawn = now;
                Dawn(map);
            }
            if (pending.Count > 0) ProcessPending(map);
            if (Rand.MTBEventOccurs(0.25f, Day, 60f)) TideKit.Play("OS_Tide_Log_Page", Body);
            // the last hour before an entry: its pages turn by themselves, faster and faster
            float near = Nearing();
            if (near > 0.5f && Body.Spawned && now - lastRustle > Mathf.Lerp(900f, 180f, (near - 0.5f) * 2f))
            {
                lastRustle = now;
                TideKit.Play("OS_Tide_Log_Page", Body);
            }
        }

        // ------------------------------------------------------------------ the ink runs (a book does not walk, but it shows)
        // It never moves, so what it is about to do is shown where it lies: in the two hours before an entry comes
        // due, ink spreads on the ground from under it, wider and darker as the hour comes, pulsing; in the last hour
        // the book itself shivers and its pages turn. Wet from the basin, nothing shows (nothing will happen).
        const string InkTex = "OpenSeas/Tides/Spread/Ink";
        int lastRustle;

        // 0: nothing soon. Up to 1: an entry comes due this moment.
        float Nearing()
        {
            if (comp.Quiet || pending.Count == 0) return 0f;
            int soonest = int.MaxValue;
            for (int i = 0; i < pending.Count; i++) if (pending[i] != null && pending[i].due - Now < soonest) soonest = pending[i].due - Now;
            if (soonest >= 2 * Hour) return 0f;
            return Mathf.Clamp01(1f - soonest / (2f * Hour));
        }

        public override void LifePose(LifePose pose)
        {
            float n = Nearing();
            if (n > 0.5f) pose.shake = 0.014f * (n - 0.5f) * 2f;
        }

        public override void DrawExtra()
        {
            if (!Body.Spawned) return;
            float n = Nearing();
            if (n <= 0.03f) return;
            float t = Now / 60f, size = (2.2f + 1.6f * n) * (1f + 0.05f * Mathf.Sin(t * (2f + 4f * n)));
            Vector3 at = Body.DrawPos + new Vector3(0f, 0f, -0.25f);
            TideDraw.Quad(InkTex, Mathf.Clamp01(n * 1.3f), at, (Body.thingIDNumber * 37) % 360, size, size, AltitudeLayer.Filth.AltitudeFor() + 0.01f);
        }

        // ------------------------------------------------------------------ dawn: a new entry
        void Dawn(Map map)
        {
            if (comp.Quiet)
            {
                Messages.Message("The Log is still wet from the basin. Nothing new has been written.", Body, MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            pages++;
            int count = pages >= 4 ? 2 : 1;
            List<Pawn> chosen = new List<Pawn>();
            List<LogEntry> made = new List<LogEntry>();
            for (int k = 0; k < count; k++)
            {
                Pawn who = PickSubject(map, chosen);
                if (who == null) break;
                chosen.Add(who);
                LogEntry e = new LogEntry();
                e.subject = who;
                e.fate = PickFate();
                e.hand = hand;
                int hour = Rand.RangeInclusive(10, 21);
                float nowHour = GenLocalDate.HourFloat(map);
                e.hour = hour;
                e.due = Now + Mathf.Max(Hour, Mathf.RoundToInt((hour - nowHour) * Hour)) + Rand.Range(0, Hour / 3);
                e.written = Now;
                e.text = Compose(e);
                pending.Add(e);
                made.Add(e);
                written++;
                Remember(e.text);
                LogMind.Sanity(who, -0.03f, "reading their own name in the Log");
            }
            if (made.Count == 0) return;
            TideKit.Play("OS_Tide_Log_Quill", Body);
            TideKit.Play("OS_Tide_Log_Page", Body);

            string handText = hand.NullOrEmpty() ? "in a hand nobody here recognises" : "in " + hand + "'s handwriting";
            string body = "The Log dried overnight. Under today's date, " + handText + ":\n";
            List<Thing> look = new List<Thing>();
            foreach (LogEntry e in made) { body += "\n    \"" + e.text + "\""; look.Add(e.subject); }
            body += "\n\nThe ink is fresh. Nothing has happened yet.";
            if (pages >= 3) body += "\n\nThe ledger has stayed dry for " + pages + " days. The pages are filling faster.";
            look.Add(Body);
            Find.LetterStack.ReceiveLetter("The Log: " + (made.Count == 1 ? made[0].subject.LabelShort : "two entries"), body, LetterDefOf.ThreatSmall, new LookTargets(look));
        }

        Pawn PickSubject(Map map, List<Pawn> exclude)
        {
            if (reader != null && TideKit.Alive(reader) && !exclude.Contains(reader) && !HasPending(reader) && (reader.IsColonist || reader.IsSlaveOfColony))
            {
                Pawn r = reader;
                reader = null;
                return r;
            }
            List<Pawn> list = new List<Pawn>();
            foreach (Pawn p in TideKit.Colonists(map)) if (!exclude.Contains(p) && !HasPending(p)) list.Add(p);
            if (list.Count == 0) return null;
            return list.RandomElementByWeight(p => 1f + 2f * (1f - TideKit.SanityOf(p)) + (TideKit.ByWater(p.Position, map, 3) ? 0.5f : 0f));
        }

        bool HasPending(Pawn p) { foreach (LogEntry e in pending) if (e.subject == p) return true; return false; }

        int PickFate()
        {
            float r = Rand.Value;
            if (r < 0.45f) return FateWater;
            if (r < 0.75f) return FateFall;
            return FateBrine;
        }

        string Compose(LogEntry e)
        {
            string n = e.subject.LabelShort;
            string his = LogMind.His(e.subject);
            string at = LogMind.HourWords(e.hour);
            string s;
            if (e.fate == FateWater) s = n + " went into the water at " + at + ".";
            else if (e.fate == FateFall) s = n + " fell on the rocks at " + at + ", and lay there a long while.";
            else s = "At " + at + " " + n + " could not get the sea out of " + his + " chest.";
            if (pages >= 3) s += Rand.Element(" Nobody went after " + LogMind.Him(e.subject) + ".", " No one heard.", " The water was very cold.", " It was not the first time.");
            return s;
        }

        void Remember(string text)
        {
            history.Add(text);
            while (history.Count > 10) history.RemoveAt(0);
        }

        // ------------------------------------------------------------------ the hour comes
        void ProcessPending(Map map)
        {
            for (int i = pending.Count - 1; i >= 0; i--)
            {
                LogEntry e = pending[i];
                if (e.subject == null || e.subject.Destroyed && !e.subject.Dead) { pending.RemoveAt(i); continue; }
                if (e.subject.Dead)
                {
                    pending.RemoveAt(i);
                    Messages.Message("A line in the Log has been crossed out. It was about " + e.subject.LabelShort + ".", Body, MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                if (Now < e.due) continue;
                if (!TideKit.OnMap(e.subject, map))
                {
                    // Away: the page waits for them to come home (for two days).
                    if (Now > e.due + 2 * Day) pending.RemoveAt(i);
                    continue;
                }
                pending.RemoveAt(i);
                Fulfil(e, map);
            }
        }

        void Fulfil(LogEntry e, Map map)
        {
            Pawn p = e.subject;
            string n = p.LabelShortCap;
            float scale = 1f + 0.12f * Mathf.Min(pages, 6);
            LogMind.Sanity(p, -0.05f, "the Log's entry coming true");
            TideKit.Play("OS_Tide_Log_Fate", p);
            foreach (Pawn w in TideKit.Colonists(map))
                if (w != p && TideKit.CanSee(w) && (w.Position - p.Position).LengthHorizontalSquared <= 12 * 12) LogMind.Sanity(w, -0.01f, null);

            int fate = e.fate;
            if (fate == FateWater)
            {
                if (p.Drafted)
                {
                    LogMind.Sanity(p, -0.06f, "refusing what the Log had written");
                    Messages.Message(n + " stood rigid at the hour the Log had written, staring at the sea, and did not go. It cost "
                        + LogMind.Him(p) + " something.", p, MessageTypeDefOf.NeutralEvent, false);
                    return;
                }
                IntVec3 to;
                JobDef walk = DefDatabase<JobDef>.GetNamedSilentFail("OS_Tide_Log_Walk");
                if (walk != null && !p.Downed && LogMind.FindDeepWater(p, out to))
                {
                    Job j = JobMaker.MakeJob(walk, to, Body);
                    j.count = Rand.Range(1500, 2500);
                    j.locomotionUrgency = LocomotionUrgency.Walk;
                    TideKit.Force(p, j);
                    TideKit.Say(p, "...", false, TideKit.Voice);
                    Messages.Message(n + " has put down everything and is walking into the sea, as the Log said. Draft "
                        + LogMind.Him(p) + " to stop it.", p, MessageTypeDefOf.ThreatSmall, false);
                    return;
                }
                fate = FateFall;   // no water to walk into: the page finds another way
            }
            if (fate == FateFall)
            {
                int blows = Rand.RangeInclusive(2, 3);
                for (int k = 0; k < blows; k++) TideKit.Hurt(p, Rand.Range(4f, 7f) * scale, null, DamageDefOf.Blunt);
                TideKit.Stun(p, 240);
                if (p.Spawned && p.Position.ShouldSpawnMotesAt(map)) FleckMaker.ThrowDustPuff(p.DrawPos, map, 1.4f);
                Messages.Message(n + "'s footing went at the hour the Log had written. " + LogMind.HisCap(p) + " head struck the ground.", p, MessageTypeDefOf.NegativeEvent, false);
                return;
            }
            HediffDef brine = LogMind.Brine;
            if (brine != null) HealthUtility.AdjustSeverity(p, brine, 0.35f + 0.05f * Mathf.Min(pages, 6));
            TideKit.Stun(p, 150);
            if (p.Spawned && p.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(p.DrawPos, map, 1.2f, 2f);
            Messages.Message(n + " doubled over at the hour the Log had written and coughed up seawater. There is more of it.", p, MessageTypeDefOf.NegativeEvent, false);
        }

        // ------------------------------------------------------------------ reading it
        public void Read(Pawn by, bool letter)
        {
            if (by == null || by.Dead) return;
            reader = by;
            hand = by.LabelShort;
            LogMind.Sanity(by, -0.03f, "reading the Log");
            TideKit.Play("OS_Tide_Log_Page", Body);
            if (!letter)
            {
                Messages.Message(by.LabelShortCap + " has read the Log. The next entry will be in " + LogMind.His(by) + " hand, and about " + LogMind.Him(by) + ".", Body, MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            string text = by.LabelShort + " opened the ledger and read.";
            if (history.Count == 0) text += "\n\nApart from a ship's old weather and depths, nothing is written yet.";
            else
            {
                text += " The recent entries:\n";
                foreach (string h in history) text += "\n    \"" + h + "\"";
            }
            text += "\n\nThe pages after the last entry are blank. " + by.LabelShort + "'s fingers came away wet with ink. The next entry will be in "
                + LogMind.His(by) + " hand, and it will be about " + LogMind.Him(by) + ".";
            Find.LetterStack.ReceiveLetter(by.LabelShort + " reads the Log", text, LetterDefOf.NeutralEvent, new LookTargets(new Thing[] { by, Body }));
        }

        public override void OnStudied(Pawn studier) { Read(studier, false); }

        // Carried off to a platform (not killed): the vault's water gets into the pages and the open entries run.
        public override void OnDespawned(Map map)
        {
            if (!Body.Dead && !Body.Destroyed) pending.Clear();
        }

        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            Pawn by = dinfo.Instigator as Pawn;
            if (by == null || by == reader || !(by.IsColonist || by.IsSlaveOfColony)) return;
            reader = by;
            hand = by.LabelShort;
            TideKit.Say(Body, "the ink runs toward " + by.LabelShort, false, TideKit.Threat);
        }

        public override void OnKilled(Map map, DamageInfo? dinfo)
        {
            if (map == null) return;
            int n = pending.Count;
            pending.Clear();
            Messages.Message("The Log has come apart into pulp." + (n > 0 ? " The unfulfilled entries are unreadable." : ""), new TargetInfo(Body.PositionHeld, map), MessageTypeDefOf.PositiveEvent, false);
        }

        public override IEnumerable<Gizmo> Gizmos()
        {
            if (!Body.Spawned) yield break;
            Command_Action read = new Command_Action();
            read.defaultLabel = "Read the ledger";
            read.defaultDesc = "Send a colonist to open the Log and read the recent entries. Whoever reads it is in its handwriting: the next entry will be about them.";
            read.icon = ContentFinder<Texture2D>.Get("OpenSeas/Tides/Codex/Log", false);
            read.action = ChooseReader;
            yield return read;
            if (Prefs.DevMode)
            {
                yield return new Command_Action { defaultLabel = "DEV: write an entry now", action = () => Dawn(Map) };
                yield return new Command_Action { defaultLabel = "DEV: entries come due", action = () => { foreach (LogEntry e in pending) e.due = Now; } };
            }
        }

        void ChooseReader()
        {
            JobDef job = DefDatabase<JobDef>.GetNamedSilentFail("OS_Tide_Log_Read");
            List<FloatMenuOption> opts = new List<FloatMenuOption>();
            if (job != null)
                foreach (Pawn p in TideKit.Colonists(Map))
                {
                    Pawn who = p;
                    bool able = !who.Downed && !who.InMentalState && who.CanReach(Body, PathEndMode.Touch, Danger.Some);
                    opts.Add(new FloatMenuOption(who.LabelShortCap, able ? (Action)(() => who.jobs.TryTakeOrderedJob(JobMaker.MakeJob(job, Body))) : null));
                }
            if (opts.Count == 0) opts.Add(new FloatMenuOption("Nobody can reach it.", null));
            Find.WindowStack.Add(new FloatMenu(opts));
        }

        // ------------------------------------------------------------------ inspect
        public override string InspectExtra()
        {
            string s = "Pages filled since it was last submerged: " + pages;
            if (!hand.NullOrEmpty()) s += "\nThe newest pages are in " + hand + "'s hand.";
            if (pending.Count > 0)
            {
                LogEntry next = null;
                foreach (LogEntry e in pending) if (next == null || e.due < next.due) next = e;
                if (next != null && next.subject != null)
                    s += "\nUnfulfilled: " + pending.Count + " (next: " + next.subject.LabelShort + ", at " + LogMind.HourWords(next.hour) + ")";
                float near = Nearing();
                if (near > 0.5f) s += "\nIts pages are turning. The ink is running out from under it.";
                else if (near > 0f) s += "\nInk is spreading from under it.";
            }
            return s;
        }

        public override string MindContext(Pawn about)
        {
            foreach (LogEntry e in pending)
                if (e.subject == about) return "A sodden ledger called the Log washed up on the shore. Today it wrote, about you: \"" + e.text + "\" The hour has not come yet.";
            return null;
        }

        // ------------------------------------------------------------------ the basin
        public override string ServiceLabel { get { return "Submerge the ledger"; } }
        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            int n = pending.Count;
            pending.Clear();
            pages = 0;
            comp.Settle(26);
            LogMind.Sanity(worker, -0.01f, null);
            TideKit.Play("OS_Tide_Log_Drip", at.Position, at.Map);
            Messages.Message(worker.LabelShortCap + " held the Log under until the bubbles stopped. The ink has run" + (n > 0 ? ": " + n + " unfulfilled " + (n == 1 ? "entry is" : "entries are") + " unreadable." : "."), Body, MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        public override void ExposeData()
        {
            Scribe_References.Look(ref reader, "reader");
            Scribe_Values.Look(ref hand, "hand");
            Scribe_Values.Look(ref pages, "pages");
            Scribe_Values.Look(ref lastDawn, "lastDawn", -1);
            Scribe_Values.Look(ref written, "written");
            Scribe_Collections.Look(ref pending, "pending", LookMode.Deep);
            Scribe_Collections.Look(ref history, "history", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (pending == null) pending = new List<LogEntry>();
                if (history == null) history = new List<string>();
                pending.RemoveAll(e => e == null || e.subject == null);
            }
        }
    }

    public class LogEntry : IExposable
    {
        public Pawn subject;
        public int due, written, fate, hour;
        public string text, hand;
        public void ExposeData()
        {
            Scribe_References.Look(ref subject, "subject");
            Scribe_Values.Look(ref due, "due");
            Scribe_Values.Look(ref written, "written");
            Scribe_Values.Look(ref fate, "fate");
            Scribe_Values.Look(ref hour, "hour");
            Scribe_Values.Look(ref text, "text");
            Scribe_Values.Look(ref hand, "hand");
        }
    }

    public static class LogMind
    {
        static bool sanityLooked;
        static System.Reflection.MethodInfo sanityGain;
        static HediffDef brine;
        static bool brineLooked;

        public static HediffDef Brine
        {
            get { if (!brineLooked) { brineLooked = true; brine = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_Log_Brine"); } return brine; }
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
        public static string HisCap(Pawn p) { return p.gender == Gender.Male ? "His" : p.gender == Gender.Female ? "Her" : "Their"; }
        public static string Him(Pawn p) { return p.gender == Gender.Male ? "him" : p.gender == Gender.Female ? "her" : "them"; }

        static readonly string[] Numbers = { "twelve", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven" };
        public static string HourWords(int h)
        {
            h = ((h % 24) + 24) % 24;
            if (h == 12) return "noon";
            if (h == 0) return "midnight";
            string n = Numbers[h % 12];
            if (h < 12) return n + " in the morning";
            if (h < 18) return n + " in the afternoon";
            if (h < 21) return n + " in the evening";
            return n + " at night";
        }

        // The deepest water this pawn can walk to near the shore it is closest to (sea first, then any water).
        public static bool FindDeepWater(Pawn p, out IntVec3 cell)
        {
            cell = IntVec3.Invalid;
            Map map = p.Map;
            if (map == null) return false;
            IntVec3 start = TideKit.NearestWater(map, p.Position, 56);
            if (!start.IsValid) return false;
            int best = int.MinValue, checks = 0;
            int n = GenRadial.NumCellsInRadius(18);
            for (int i = 0; i < n && checks < 70; i += 2)
            {
                IntVec3 c = start + GenRadial.RadialPattern[i];
                if (!c.InBounds(map) || !Bands.InSea(map, c) || !TideKit.IsWater(c, map) || !c.Walkable(map)) continue;
                int score = TideKit.DistanceToLand(map, c) * 4 + (TideKit.IsDeep(c, map) ? 40 : 0) + (TideKit.IsSea(c, map) ? 10 : 0) - (c - p.Position).LengthManhattan / 8;
                if (score <= best) continue;
                checks++;
                if (!p.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) continue;
                best = score;
                cell = c;
            }
            return cell.IsValid;
        }
    }

    // Sent to read the Log: walk to it, read for a while, then the ledger knows your hand.
    public class LogReadDriver : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch, false);
            Toil read = Toils_General.Wait(360, TargetIndex.A);
            read.WithProgressBarToilDelay(TargetIndex.A);
            read.socialMode = RandomSocialMode.Off;
            yield return read;
            Toil done = ToilMaker.MakeToil("LogRead");
            done.defaultCompleteMode = ToilCompleteMode.Instant;
            done.initAction = () =>
            {
                Pawn book = job.targetA.Thing as Pawn;
                TideEntity c = book == null ? null : book.TryGetComp<TideEntity>();
                LogLedger log = c == null ? null : c.Behaviour as LogLedger;
                if (log != null) log.Read(pawn, true);
            };
            yield return done;
        }
    }

    // The page's hour: walk out into the water as far as it goes, and stand there.
    public class LogWalkDriver : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            AddFinishAction(cond =>
            {
                if (cond != JobCondition.Succeeded && pawn != null && !pawn.Dead && pawn.Drafted)
                    LogMind.Sanity(pawn, -0.04f, "being pulled back from the water");
            });
            yield return Toils_Goto.GotoCell(TargetIndex.A, PathEndMode.OnCell);
            Toil stand = ToilMaker.MakeToil("LogStand");
            stand.defaultCompleteMode = ToilCompleteMode.Delay;
            stand.defaultDuration = Math.Max(600, job.count);
            stand.socialMode = RandomSocialMode.Off;
            stand.tickAction = () =>
            {
                if (!TideTime.Due(pawn, 60) || !pawn.Spawned) return;
                Map map = pawn.Map;
                if (!TideKit.IsWater(pawn.Position, map)) return;
                HediffDef brine = LogMind.Brine;
                if (brine != null) HealthUtility.AdjustSeverity(pawn, brine, TideKit.IsDeep(pawn.Position, map) ? 0.008f : 0.003f);
                if (TideTime.Due(pawn, 600) && pawn.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(pawn.DrawPos, map, 0.8f, 1f);
            };
            yield return stand;
        }
    }
}
