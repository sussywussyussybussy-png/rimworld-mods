// The Witnessed: a wet mark that rose out of the water. Whatever has been described about it is true; the rest is
// still undecided. Every colonist (or prisoner, or slave) who SEES it (line of sight, within 20 cells, and either in
// light or within 6 cells) "describes" it: its definition rises, the describer loses a little sanity, and now and then
// a new line is written ("the left hand has too many knuckles") and becomes true.
//   - under 10: amorphous and slow. While anyone looks at it, it holds perfectly still (it is being drawn). While
//     nobody looks, it creeps toward the nearest colonist and stands over the ones who are asleep or in the dark,
//     leaving a wet mark on them.
//   - 10: the described parts harden into bone (armour).
//   - 30: it has a reach (a bone lash that strikes 3-4 cells away) and it HUNTS the colonist who described it most.
//   - 60: fully defined: fast, and it attacks anyone.
// Unwatched for a day, it loses definition. Study (it describes it best of all) adds 5. The keeper's desk "seal the
// notes" takes 20 away and keeps it unobserved for half a day. Its whisper repeats the last thing written about it.
//
// What is described takes up room. It GROWS with its definition (BigBody.cs, a square: BigPose below):
//   - under 30: one tile (a wet mark under 10, boned from 10). Small enough to stand over a sleeper indoors;
//   - 30 (it has a reach): two tiles by two. It no longer fits where it stood: whoever is standing where it grows
//     is pushed out of the way. Its lash is measured from the edge of what it covers and is a cell longer (5);
//   - 60 (fully described): three by three, a lash of nearly six, and its body itself strikes and throws back
//     enemies who stand against it (the def's <lash>).
// It shrinks again as it is forgotten (five points under each mark, so it does not flicker at the line).
// Something bigger is seen from further off and from more places: it counts as watched from 20 / 24 / 28 cells by
// size (6 / 8 / 10 in the dark), and by anyone who can see ANY tile of it, not only its middle.
// Held: it fits an ordinary 3x3 platform at every size, exactly at its last. Study describes it, so it goes on
// growing there; once it fills the platform the colony is warned, and the next study after that it stands up out of
// it (escapes). A great vault has room for all of it.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas.Tides.Species
{
    public class Witnessed : TideBehaviour
    {
        public const float Bone = 10f, Reach = 30f, Defined = 60f, Gain = 0.1f;
        static readonly Color Ink = new Color(0.78f, 0.80f, 0.86f);
        static readonly string[] Lines =
        {
            "a wet outline, taller than it should be",
            "it leans forward when it is looked at",
            "a hinge where the jaw should be",
            "ribs that close like fingers",
            "the left hand has too many knuckles",
            "teeth, in rows, behind the teeth",
            "the eyes are lower than a face's eyes",
            "a spine like a row of thumbs",
            "its reach is longer than its arm",
            "the mouth is drawn open in every sketch",
            "it is standing closer in the newer drawings",
            "it knows which of us is writing",
            "it has the face of the one who looks longest",
            "there is nothing left to describe"
        };

        float count;
        List<Pawn> describers = new List<Pawn>();
        List<float> tallies = new List<float>();
        List<string> written = new List<string>();
        int lastObserved = -1, nextLash, nextWhisper, nextCreep, nextScratch;
        int linesWritten, arrivedAt;
        bool hunting;
        bool observedNow;
        Pawn creepTo;
        List<Pawn> marked = new List<Pawn>();
        List<int> markedAt = new List<int>();

        // ------------------------------------------------------------------ its size
        int size;                               // tiles on a side: 1, 2 or 3 (0: not worked out yet)
        bool outgrown;                          // held on an ordinary platform at full size: the colony has been warned
        float shownScale;                       // the picture's size, eased (not saved)
        static readonly float[] PicScale = { 0.42f, 0.42f, 0.7f, 1f };     // of a picture 4.2 cells wide: 1.8, 2.9, 4.2

        public int Size { get { return size > 0 ? Mathf.Clamp(size, 1, 3) : (count >= Defined ? 3 : count >= Reach ? 2 : 1); } }

        public override void BigPose(BigPose pose)
        {
            int s = Size;
            pose.square = s;
            pose.noLash = s < 3;                 // the body itself strikes only at its full size
            pose.variant = s == 3 ? 3 : s == 2 ? 2 : count >= Bone ? 1 : 0;
            if (!Body.Spawned || shownScale <= 0f) shownScale = PicScale[s];       // (held: nothing eases it)
            pose.scale = shownScale;
        }

        // Up at 30 and at 60; down again only five points under each.
        void Resize()
        {
            int want = size;
            if (want <= 0) want = count >= Defined ? 3 : count >= Reach ? 2 : 1;
            if (want < 3 && count >= Defined) want = 3;
            else if (want < 2 && count >= Reach) want = 2;
            if (want == 3 && count < Defined - 5f) want = 2;
            if (want == 2 && count < Reach - 5f) want = 1;
            if (want == size) return;
            bool first = size <= 0, bigger = want > size;
            size = want;
            if (want < 3) outgrown = false;
            if (first || !Body.Spawned) return;
            if (comp.Big != null) comp.Big.Refresh();
            if (bigger)
            {
                MakeRoom();
                Messages.Message("The Witnessed is bigger than it was: " + want + " tiles across. Enough has been written that it no longer fits on the ground it stood on.", new LookTargets(Body), MessageTypeDefOf.ThreatSmall, false);
            }
            else Messages.Message("There is less of the Witnessed than there was. It has drawn in to " + (want == 1 ? "a single tile." : want + " tiles across."), new LookTargets(Body), MessageTypeDefOf.PositiveEvent, false);
        }

        // Whoever is standing where it has just grown is pushed out of the way.
        void MakeRoom()
        {
            if (comp.Big == null) return;
            Map map = Map;
            List<IntVec3> cells = comp.Big.Registered;
            foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
            {
                if (p == Body || p.Dead || TideIntegration.IsTide(p) || Mover.IsVehicle(p) || !cells.Contains(p.Position)) continue;
                IntVec3 away = p.Position + (p.Position - Body.Position) * 3;
                if (away == p.Position) away = p.Position + new IntVec3(3, 0, 0);
                TideKit.Drag(p, away, 2, 40);
            }
        }

        // ------------------------------------------------------------------ definition
        public float Count { get { return count; } }

        void Add(float amount, Pawn by)
        {
            float before = count;
            count = Mathf.Clamp(count + amount, 0f, 100f);
            Resize();
            if (by != null && amount > 0f)
            {
                int i = describers.IndexOf(by);
                if (i < 0) { describers.Add(by); tallies.Add(0f); i = describers.Count - 1; }
                tallies[i] += amount;
            }
            SyncHediff();
            Thresholds(before, count, by);
        }

        void Thresholds(float before, float after, Pawn by)
        {
            // A new line every 5 points, written by whoever is describing it now.
            int lines = Mathf.FloorToInt(after / 5f);
            while (linesWritten < lines && by != null)
            {
                string line = Lines[Mathf.Min(linesWritten, Lines.Length - 1)];
                linesWritten++;
                written.Add(line);
                if (written.Count > 6) written.RemoveAt(0);
                if (by.Spawned) TideKit.Say(by, "\"" + line + "\"", false, Ink);
                TideKit.Thought(by, "OS_Tide_Witnessed_Described");
                TideKit.Sanity(by, -0.02f);
                if (Body.Spawned) TideKit.Play("OS_Tide_Witnessed_Bone", Body);
            }
            if (after < before) linesWritten = Mathf.Min(linesWritten, lines);
            if (!Body.Spawned) return;
            if (before < Bone && after >= Bone)
                Messages.Message("The Witnessed has hardened. The parts already described have turned to bone.", new LookTargets(Body), MessageTypeDefOf.ThreatSmall, false);
            if (before < Reach && after >= Reach)
            {
                Pawn top = TopDescriber(false);
                Find.LetterStack.ReceiveLetter("The Witnessed reaches", "Enough has been written down. The Witnessed has a reach now, longer than its arm, and it has turned toward "
                    + (top != null ? top.LabelShort + ", who described it more than anyone" : "the colony") + ".\n\nLooking at it makes it more real. Sealing the notes at the keeper's desk takes some of it back.",
                    LetterDefOf.ThreatBig, new LookTargets(Body));
                TideKit.Play("OS_Tide_Witnessed_Bone", Body);
            }
            if (before < Defined && after >= Defined)
                Messages.Message("The Witnessed is fully described. It moves like something that has always existed.", new LookTargets(Body), MessageTypeDefOf.ThreatBig, false);
            if (before >= Reach - 5f && after < Reach - 5f && hunting)
                Messages.Message("The Witnessed is losing its edges. Nobody has looked at it for a long time.", new LookTargets(Body), MessageTypeDefOf.PositiveEvent, false);
        }

        void SyncHediff()
        {
            HediffDef def = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_Witnessed_Definition");
            if (def == null || Body.health == null) return;
            Hediff h = Body.health.hediffSet.GetFirstHediffOfDef(def, false);
            if (h == null) h = Body.health.AddHediff(def, null, null, null);
            if (h != null) h.Severity = Mathf.Max(0.001f, count / 100f);
        }

        Pawn TopDescriber(bool mustBeHere)
        {
            Pawn best = null; float bt = 0f;
            for (int i = 0; i < describers.Count; i++)
            {
                Pawn p = describers[i];
                if (p == null || p.Dead || p.Destroyed) continue;
                if (mustBeHere && (!TideKit.OnMap(p, Map) || !Body.CanReach(p, PathEndMode.Touch, Danger.Deadly))) continue;
                if (tallies[i] > bt) { bt = tallies[i]; best = p; }
            }
            return best;
        }

        // ------------------------------------------------------------------ arrival
        public override void Arrive()
        {
            TideKit.MakeNeutral(Body);
            arrivedAt = Now;
            nextWhisper = Now + Rand.Range(Hour, Hour * 3);
            SyncHediff();
        }

        public override string ArrivalLetterText()
        {
            return "Something has come up out of the water and is standing on the shore. It is hard to say what it looks like. Nobody has looked at it properly yet.\n\n"
                + "When it is watched, it holds very still, the way a sitter holds still for a portrait. When it is not watched, it moves.\n\n"
                + "Whoever describes it first should be careful with their words.";
        }
        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatBig; }

        // ------------------------------------------------------------------ mind
        public override void TickInterval()
        {
            Map map = Map;
            Observe(map);
            Whisper(map);
            if (comp.Quiet) { SetHunting(false); return; }
            if (!hunting && count >= Reach) SetHunting(true);
            else if (hunting && count < Reach - 5f) SetHunting(false);
            if (count >= Reach && Now >= nextLash) Lash(map);
            if (!hunting && !observedNow && creepTo != null) CheckWetMark(map);
        }

        // Between thinks (every 60 ticks) it would walk on for up to a second after someone looks at it. So every 10
        // ticks it checks whether anyone sees it (the same test as Observe, without describing anything) and, while
        // it is seen, it does not move at all.
        int lastGlance = -9999;
        public override void Tick()
        {
            if (!Body.Spawned || Body.Dead) return;
            // (it grows and shrinks over a couple of seconds, not at once)
            if (size <= 0) Resize();
            shownScale = shownScale <= 0f ? PicScale[Size] : Mathf.MoveTowards(shownScale, PicScale[Size], 0.0035f);
            if (hunting || comp.Quiet) return;
            int now = Now;
            if (now - lastGlance >= 10 || now < lastGlance)
            {
                lastGlance = now;
                bool seen = Seen(Map);
                if (seen && !observedNow) { observedNow = true; lastObserved = now; creepTo = null; Replan(); }
            }
            if (observedNow && Body.pather != null && Body.pather.Moving) Body.pather.StopDead();
        }

        // The bigger it is, the further off it is seen: 20 / 24 / 28 cells in light, 6 / 8 / 10 in the dark, measured
        // to the nearest tile of it.
        bool InSight(Pawn p, bool lit)
        {
            float d = comp.BodyDistance(p.Position);
            return d <= 20f + 4f * (Size - 1) && (lit || d <= 6f + 2f * (Size - 1));
        }

        // Seeing any tile of it is seeing it.
        bool InView(Pawn p, Map map)
        {
            if (GenSight.LineOfSight(p.Position, Body.Position, map)) return true;
            if (Size <= 1 || comp.Big == null) return false;
            List<IntVec3> cells = comp.Big.Registered;
            for (int i = 0; i < cells.Count; i++) if (GenSight.LineOfSight(p.Position, cells[i], map)) return true;
            return false;
        }

        bool Seen(Map map)
        {
            bool lit = map.glowGrid.GroundGlowAt(Body.Position, false, false) >= 0.3f;
            foreach (Pawn p in TideKit.PlayerPawns(map))
            {
                if (!p.RaceProps.Humanlike || p.Downed || !RestUtility.Awake(p) || !TideKit.CanSee(p)) continue;
                if (!InSight(p, lit)) continue;
                if (InView(p, map)) return true;
            }
            return false;
        }

        void Observe(Map map)
        {
            observedNow = false;
            if (comp.Quiet) return;                         // the notes are sealed: looking does not count
            bool lit = map.glowGrid.GroundGlowAt(Body.Position, false, false) >= 0.3f;
            int n = 0;
            foreach (Pawn p in TideKit.PlayerPawns(map))
            {
                if (!p.RaceProps.Humanlike || p.Downed || !RestUtility.Awake(p) || !TideKit.CanSee(p)) continue;
                if (!InSight(p, lit)) continue;
                if (!InView(p, map)) continue;
                n++;
                if (n > 3) continue;                      // a crowd describes it no faster than three people
                Add(Gain * (count >= Reach ? 0.6f : 1f), p);
                TideKit.Sanity(p, -0.0002f);   // softened by the lead: about -0.2 a day for someone who watches it all day
            }
            if (n > 0)
            {
                observedNow = true;
                lastObserved = Now;
                creepTo = null;
                if (Now >= nextScratch) { nextScratch = Now + Rand.Range(200, 420); TideKit.Play("OS_Tide_Witnessed_Scratch", Body); }
                if (!hunting && !(Body.CurJob != null && Body.CurJob.def == JobDefOf.Wait)) Replan();     // hold still
            }
            else if (lastObserved >= 0 && Now - lastObserved > Day && count > 0f) Add(-0.012f, null);   // ~18 a day
            else if (lastObserved < 0 && Now - arrivedAt > Day && count > 0f) Add(-0.012f, null);
        }

        void Whisper(Map map)
        {
            if (Now < nextWhisper) return;
            nextWhisper = Now + Rand.Range(Hour, Hour * 3);
            string line = written.Count > 0 ? written[written.Count - 1] : "...";
            TideKit.Say(Body, "..." + line + "...", false, Ink);
            TideKit.Play("OS_Tide_Witnessed_Whisper", Body);
            foreach (Pawn p in TideKit.Colonists(map))
                if (TideKit.CanHear(p) && p.Position.InHorDistOf(Body.Position, 25f)) TideKit.Sanity(p, -0.01f);
        }

        void SetHunting(bool on)
        {
            if (hunting == on) return;
            hunting = on;
            if (on) TideKit.MakeHostile(Body); else TideKit.MakeNeutral(Body);
            Replan();
        }

        // The reach: a bone lash at someone 2-4 cells away (the top describer first).
        void Lash(Map map)
        {
            Pawn top = TopDescriber(true);
            Pawn target = null;
            if (top != null && InReach(top, map)) target = top;
            else
                foreach (Pawn p in TideKit.PlayerPawns(map))
                    if (InReach(p, map) && (count >= Defined || describers.Contains(p) || p == Body.mindState.enemyTarget)) { target = p; break; }
            if (target == null) return;
            nextLash = Now + (count >= Defined ? 180 : 260);
            float dmg = Rand.Range(10f, 16f) * (count >= Defined ? 1.35f : 1f);
            TideKit.Play("OS_Tide_Witnessed_Lash", Body);
            if (target.Position.ShouldSpawnMotesAt(map)) FleckMaker.ConnectingLine(comp.Big != null ? comp.Big.Middle : Body.DrawPos, target.DrawPos, FleckDefOf.LineEMP, map, 0.4f + 0.15f * (Size - 1));
            if (Body.rotationTracker != null) Body.rotationTracker.FaceTarget(target);
            target.TakeDamage(new DamageInfo(DamageDefOf.Stab, Mathf.Round(dmg), 0.35f, -1f, Body));
            TideKit.Stun(target, 30, Body);
        }

        bool InReach(Pawn p, Map map)
        {
            if (p == null || p.Dead || !p.Spawned || p.Map != map) return false;
            // from the edge of what it covers; the more of it there is, the longer its arm (4.2 / 5 / 5.8)
            float d = comp.BodyDistance(p.Position);
            return d >= 1.5f && d <= 4.2f + 0.8f * (Size - 1) && InView(p, map);
        }

        // Unwatched, it stands over sleepers and those in the dark.
        void CheckWetMark(Map map)
        {
            Pawn p = creepTo;
            if (!TideKit.OnMap(p, map) || !p.Position.InHorDistOf(Body.Position, 1.6f)) return;
            int i = marked.IndexOf(p);
            if (i >= 0 && Now - markedAt[i] < Day) { creepTo = null; nextCreep = Now + Hour; return; }   // marked already today: it goes elsewhere
            if (i < 0) { marked.Add(p); markedAt.Add(Now); } else markedAt[i] = Now;
            TideKit.Thought(p, "OS_Tide_Witnessed_WetMark");
            TideKit.Sanity(p, -0.03f);
            ThingDef slime = DefDatabase<ThingDef>.GetNamedSilentFail("Filth_Slime");
            if (slime != null) FilthMaker.TryMakeFilth(p.Position, map, slime, 2, FilthSourceFlags.None, true);
            TideKit.Play("OS_Tide_Witnessed_Whisper", Body);
            if (p.Faction == Faction.OfPlayer)
                Messages.Message("Something wet stood over " + p.LabelShort + " for a while. There is a mark on the floor where it was.", new LookTargets(p), MessageTypeDefOf.NegativeEvent, false);
            creepTo = null;
            nextCreep = Now + Hour * 2;
            Replan();
        }

        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            // Being struck by someone who can see it is being described, roughly.
            Pawn by = dinfo.Instigator as Pawn;
            if (by != null && by.RaceProps.Humanlike && (by.Faction == Faction.OfPlayer || by.IsPrisonerOfColony || by.IsSlaveOfColony)) Add(0.4f, by);
            if (by != null && !hunting && by.Position.InHorDistOf(Body.Position, 2.5f) && !comp.Quiet) { TideKit.MakeHostile(Body); retaliate = by; retaliateUntil = Now + 600; Replan(); }
        }
        Pawn retaliate;
        int retaliateUntil;

        public override void OnStudied(Pawn studier)
        {
            Add(5f, studier);
            if (studier != null && studier.Spawned) TideKit.Say(studier, "(writes it all down)", false, Ink);
            Outgrow();
        }

        // Held, it still grows with every study of it. An ordinary platform is three tiles across; at its full size
        // the Witnessed is exactly that. The colony is warned when it fills the platform; the next description after
        // that and it does not fit: it stands up out of it. A great vault has room.
        // Loose again (it broke out, or was let out): a warning given on its last platform is not one for the next.
        public override void OnSpawned(bool respawningAfterLoad) { if (!respawningAfterLoad) outgrown = false; }

        void Outgrow()
        {
            if (Body.Spawned || Size < 3) return;
            Building_HoldingPlatform hp = Body.ParentHolder as Building_HoldingPlatform;
            if (hp == null || !hp.Spawned || hp.def.size.x > 3 || hp.def.size.z > 3) { outgrown = false; return; }     // (a great vault has room: the warning is off)
            if (!outgrown)
            {
                outgrown = true;
                Find.LetterStack.ReceiveLetter("The Witnessed fills its platform",
                    "Every study of the Witnessed is a description, and it has been described until it covers the whole of the platform that holds it, edge to edge.\n\n"
                    + "One more description and it will not fit. Stop the study, or move it to a great holding vault, which has room for all of it.",
                    LetterDefOf.ThreatSmall, new LookTargets(hp));
                return;
            }
            outgrown = false;
            CompHoldingPlatformTarget held = Body.TryGetComp<CompHoldingPlatformTarget>();
            if (held == null) return;
            Messages.Message("The Witnessed no longer fits its platform. It has stood up out of it.", new LookTargets(hp), MessageTypeDefOf.ThreatBig, false);
            try { held.Escape(true); }
            catch (Exception e) { Log.Warning("[Open Seas] the Witnessed could not leave its platform: " + e.Message); }
        }

        void Replan()
        {
            Pawn b = Body;
            if (b.Spawned && !b.Downed && b.jobs != null && b.CurJob != null) b.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true);
        }

        public override Job TryGiveJob()
        {
            Pawn b = Body;
            if (b.Downed) return null;
            if (retaliate != null && retaliateUntil > Now && TideKit.OnMap(retaliate, Map) && !retaliate.Downed) return Hunt(retaliate, 300);
            if (!hunting && TideKit.Hostile(b) && retaliateUntil <= Now) TideKit.MakeNeutral(b);
            if (comp.Quiet) return TideKit.Wait(300);
            if (hunting)
            {
                Pawn top = TopDescriber(true);
                if (top == null && count >= Defined)
                {
                    float bd = float.MaxValue;
                    foreach (Pawn p in TideKit.PlayerPawns(Map))
                    {
                        float d = (p.Position - b.Position).LengthHorizontalSquared;
                        if (d < bd && b.CanReach(p, PathEndMode.Touch, Danger.Deadly)) { bd = d; top = p; }
                    }
                }
                if (top != null) return Hunt(top, 400);
                return null;                                    // drifts
            }
            if (observedNow) return TideKit.Wait(120);         // a sitter for a portrait: it does not even turn its head
            // Unwatched: creep toward the nearest colonist.
            if (Now >= nextCreep)
            {
                Pawn near = null; float nd = float.MaxValue;
                foreach (Pawn p in TideKit.Colonists(Map))
                {
                    float d = (p.Position - b.Position).LengthHorizontalSquared;
                    if (d < nd && b.CanReach(p, PathEndMode.Touch, Danger.Deadly)) { nd = d; near = p; }
                }
                if (near != null)
                {
                    creepTo = near;
                    // Standing over them already: CheckWetMark does the rest (a Goto to its own cell ends at once and
                    // loops the think tree: "started 10 jobs in one tick").
                    if (b.Position.InHorDistOf(near.Position, 1.6f)) return Face(TideKit.Wait(90), near);
                    return TideKit.Goto(near.Position, LocomotionUrgency.Amble, 600);
                }
            }
            // Wait in the water it came from.
            IntVec3 c;
            if (!b.Position.InHorDistOf(comp.home, 8f) && TideKit.TryWaterCellNear(Map, comp.home, 6, b, out c)) return TideKit.Goto(c, LocomotionUrgency.Amble, 1500);
            return null;
        }

        static Job Hunt(Thing t, int expiry)
        {
            Job j = TideKit.Attack(t, expiry);
            j.canBashDoors = true;
            j.attackDoorIfTargetLost = true;
            return j;
        }

        Job Face(Job j, Pawn at)
        {
            if (at != null && at.Spawned && at.Map == Map && Body.rotationTracker != null) Body.rotationTracker.FaceTarget(at);
            return j;
        }

        // ------------------------------------------------------------------ inspect, station, save
        public override string InspectExtra()
        {
            string stage = count >= Defined ? "fully described" : count >= Reach ? "it has a reach" : count >= Bone ? "boned" : "amorphous";
            string s = "Described: " + count.ToString("0") + " (" + stage + "; " + (Size == 1 ? "one tile" : Size + " tiles across") + ")";
            if (outgrown) s += ". It fills its platform: one more study and it will not fit";
            Pawn top = TopDescriber(false);
            if (top != null) s += ". Described most by " + top.LabelShort;
            if (hunting && top != null) s += ", whom it hunts";
            s += ".";
            if (written.Count > 0) s += "\nLast written: \"" + written[written.Count - 1] + "\"";
            return s;
        }

        public override string ServiceLabel { get { return "Seal the field notes"; } }
        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            float before = count;
            count = Mathf.Max(0f, count - 20f);
            float k = before > 0.01f ? count / before : 0f;
            for (int i = 0; i < tallies.Count; i++) tallies[i] *= k;
            linesWritten = Mathf.Min(linesWritten, Mathf.FloorToInt(count / 5f));
            if (written.Count > 0) written.RemoveAt(written.Count - 1);
            Resize();
            SyncHediff();
            Thresholds(before, count, null);
            comp.Settle(12);
            SetHunting(false);
            TideKit.Say(Body, "(the edges blur)", false, Ink);
            return true;
        }

        public override string MindContext(Pawn about)
        {
            int i = describers.IndexOf(about);
            if (i < 0) return null;
            return "There is a thing on the shore that becomes more real the more it is looked at. You have described it in your notes" + (TopDescriber(false) == about ? " more than anyone else, and it knows." : ".");
        }

        public override void ExposeData()
        {
            if (Scribe.mode == LoadSaveMode.Saving)
            {
                for (int i = describers.Count - 1; i >= 0; i--)
                    if (describers[i] == null || describers[i].Dead || describers[i].Destroyed) { describers.RemoveAt(i); tallies.RemoveAt(i); }
                for (int i = marked.Count - 1; i >= 0; i--)
                    if (marked[i] == null || marked[i].Dead || marked[i].Destroyed) { marked.RemoveAt(i); markedAt.RemoveAt(i); }
                if (creepTo != null && (creepTo.Dead || creepTo.Destroyed)) creepTo = null;
                if (retaliate != null && (retaliate.Dead || retaliate.Destroyed)) retaliate = null;
            }
            Scribe_Values.Look(ref count, "count");
            Scribe_Values.Look(ref size, "size");
            Scribe_Values.Look(ref outgrown, "outgrown");
            Scribe_Collections.Look(ref describers, "describers", LookMode.Reference);
            Scribe_Collections.Look(ref tallies, "tallies", LookMode.Value);
            Scribe_Collections.Look(ref written, "written", LookMode.Value);
            Scribe_Values.Look(ref lastObserved, "lastObserved", -1);
            Scribe_Values.Look(ref nextLash, "nextLash");
            Scribe_Values.Look(ref nextWhisper, "nextWhisper");
            Scribe_Values.Look(ref nextCreep, "nextCreep");
            Scribe_Values.Look(ref linesWritten, "linesWritten");
            Scribe_Values.Look(ref arrivedAt, "arrivedAt");
            Scribe_Values.Look(ref hunting, "hunting");
            Scribe_References.Look(ref creepTo, "creepTo");
            Scribe_Collections.Look(ref marked, "marked", LookMode.Reference);
            Scribe_Collections.Look(ref markedAt, "markedAt", LookMode.Value);
            Scribe_References.Look(ref retaliate, "retaliate");
            Scribe_Values.Look(ref retaliateUntil, "retaliateUntil");
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (describers == null) describers = new List<Pawn>();
                if (tallies == null) tallies = new List<float>();
                if (written == null) written = new List<string>();
                if (marked == null) marked = new List<Pawn>();
                if (markedAt == null) markedAt = new List<int>();
                // References that did not resolve come back as null: keep the parallel lists aligned.
                while (tallies.Count < describers.Count) tallies.Add(0f);
                while (tallies.Count > describers.Count) tallies.RemoveAt(tallies.Count - 1);
                for (int i = describers.Count - 1; i >= 0; i--) if (describers[i] == null) { describers.RemoveAt(i); tallies.RemoveAt(i); }
                while (markedAt.Count < marked.Count) markedAt.Add(0);
                while (markedAt.Count > marked.Count) markedAt.RemoveAt(markedAt.Count - 1);
                for (int i = marked.Count - 1; i >= 0; i--) if (marked[i] == null) { marked.RemoveAt(i); markedAt.RemoveAt(i); }
            }
        }
    }
}
