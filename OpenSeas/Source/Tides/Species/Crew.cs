// The Crew: three pressure suits that support one another. One sees (the Lookout), one feeds (the Feeder), one
// gives orders (the Speaker). They are THREE pawns of one arrival (one group), each with its own race, sprite and
// mind, and they only work together:
//   - the Speaker stands back in the shallows and talks over a muffled radio. It names colonists out loud (sanity),
//     chooses where the Crew waits (the shallow water nearest its mark) and never fights unless cornered;
//   - the Lookout climbs to a dry vantage point near the shore and MARKS a colonist it can see (line of sight; a pale
//     lamp beam shows the player who). A mark it cannot see for a while is lost;
//   - the Feeder hunts the mark, GRABS them and drags them to the Speaker in the water, where it feeds. Hurt it
//     enough and it lets go. A body it finishes is taken aboard: pulled under and gone.
// The rules that make them beatable: if the Speaker is downed, captured, settled (cold cradle) or dead, the other two
// FREEZE where they stand, defenceless, until it can speak again (dead: they wait two days, then walk into the sea).
// If the Lookout is lost, the Feeder goes blind (weaker) and attacks whatever is nearest. If the Feeder is lost, the
// Speaker and the Lookout withdraw into the sea and leave.
// One class per role (Crew = the Speaker and the shared parts, CrewLookout, CrewFeeder); every body keeps references
// to the other two, so a body held on a platform is still known to the others.
// They stay the size of people. What shows their state (Life.cs, <life> in their defs; LifePose and DrawExtra below):
// they walk with a slow roll and stand in rings in the shallows; the Speaker's chest lamp flares with each word
// and is dark while it cannot speak; a suit without orders stands dead still; the Feeder shakes while it feeds.
using System;
using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas.Tides.Species
{
    public enum CrewRole { Speaker, Lookout, Feeder }

    // ------------------------------------------------------------------ the Speaker (and what all three share)
    public class Crew : TideBehaviour
    {
        public const string SpeakerKind = "OS_Tide_Crew", LookoutKind = "OS_Tide_CrewLookout", FeederKind = "OS_Tide_CrewFeeder";
        public static readonly Color RadioColor = new Color(0.62f, 0.86f, 0.66f);

        public virtual CrewRole Role { get { return CrewRole.Speaker; } }

        // The group (every body keeps them; references to the dead are dropped on save, the flags remember).
        public Pawn speaker, lookout, feeder;
        public bool speakerDead, lookoutDead, feederDead;
        public bool retreating;                 // Feeder lost: Speaker + Lookout leave
        public int retreatSince = -1;
        public int orphanSince = -1;            // Speaker dead: the others wait, then go
        protected Pawn attacker;                // cornered logic (all three)
        protected int lastHurt = -99999;

        // The Speaker's own state (the others read it through SpeakerMind).
        public Pawn mark;                       // chosen by the Lookout
        public int markSeen = -1;               // last tick the Lookout saw the mark
        public Pawn ignore;                     // a mark the Feeder could not reach, skipped for a while
        public int ignoreUntil;
        public int fedUntil;                    // after a meal the Crew rests
        IntVec3 post = IntVec3.Invalid;
        int nextPost, nextRadio, lastRadioEvent = -99999;
        bool cornered;
        IntVec3 offshore = IntVec3.Invalid;

        // ------------------------------------------------------------------ how they carry themselves (Life.cs)
        // Heavy suits: a slow rolling walk, rings round them in the shallows. A suit that has lost its orders does
        // not breathe or sway at all: it stands like a thing somebody put down, a little sunk (that is how the
        // player sees, from across the map, that the Crew is frozen). The Feeder shakes while it feeds.
        public override void LifePose(LifePose pose)
        {
            if (Role != CrewRole.Speaker && SpeakerSilence != null) { pose.still = true; pose.sink = 0.03f; }
        }

        // The lamp on the Speaker's chest: it flares with every word over the radio, glows low between them, and is
        // dark while the Speaker cannot speak (down, or settled in the cold cradle).
        const string LampTex = "OpenSeas/Tides/Spread/Lamp";
        public override void DrawExtra()
        {
            if (Role != CrewRole.Speaker || !Body.Spawned || Body.Downed || comp.Quiet) return;
            int since = Now - lastRadioEvent;
            float a = 0.22f + 0.08f * Mathf.Sin(Now / 60f * 2.2f);
            if (since >= 0 && since < 150) a = Mathf.Max(a, (1f - 0.7f * since / 150f) * (0.75f + 0.25f * Mathf.Sin(Now * 0.9f)));
            Vector3 at = TideLife.DrawPos(comp) + new Vector3(0.12f, 0f, -0.25f);
            TideDraw.Quad(TideDraw.Glow(LampTex, a), at, 0f, 0.75f, 0.75f, AltitudeLayer.MoteOverhead.AltitudeFor());
        }

        // ------------------------------------------------------------------ group helpers
        public static Crew MindOf(Pawn p)
        {
            if (p == null) return null;
            TideEntity c = p.TryGetComp<TideEntity>();
            return c == null ? null : c.Behaviour as Crew;
        }
        // Dead, destroyed, discarded, or out in the world (a body that walked into the sea, a mark away in a caravan).
        public static bool Gone(Pawn p) { return p == null || p.Dead || p.Destroyed || p.Discarded || (!p.SpawnedOrAnyParentSpawned && Find.WorldPawns.Contains(p)); }
        // Present and acting on this map (not captured, not carried, not dead).
        protected bool Here(Pawn p) { return !Gone(p) && p.Spawned && p.Map == Map; }

        public Crew SpeakerMind { get { return Role == CrewRole.Speaker ? this : MindOf(speaker); } }

        // Why the others are not moving: null = the Speaker is giving orders.
        public string SpeakerSilence
        {
            get
            {
                if (Role == CrewRole.Speaker) return null;
                if (speakerDead || Gone(speaker)) return "the speaker is dead";
                if (!speaker.Spawned || speaker.Map != Map) return "the speaker is not here";
                if (speaker.Downed) return "the speaker is down";
                TideEntity c = speaker.TryGetComp<TideEntity>();
                if (c != null && c.Quiet) return "the speaker is silent";
                return null;
            }
        }

        // Fills in missing references from the group on the map (after a summon or an old save).
        protected void Link()
        {
            if (Map == null) return;
            if ((speaker == null && !speakerDead) || (lookout == null && !lookoutDead) || (feeder == null && !feederDead))
                foreach (Pawn p in TideKit.Group(Map, comp.groupId))
                {
                    Crew m = MindOf(p);
                    if (m == null) continue;
                    if (m.Role == CrewRole.Speaker && speaker == null && !speakerDead) speaker = p;
                    if (m.Role == CrewRole.Lookout && lookout == null && !lookoutDead) lookout = p;
                    if (m.Role == CrewRole.Feeder && feeder == null && !feederDead) feeder = p;
                }
            if (Role == CrewRole.Speaker) speaker = Body;
            if (Role == CrewRole.Lookout) lookout = Body;
            if (Role == CrewRole.Feeder) feeder = Body;
            if (speaker != null && speaker.Dead) speakerDead = true;
            if (lookout != null && lookout.Dead) lookoutDead = true;
            if (feeder != null && feeder.Dead) feederDead = true;
        }

        void ShareGroup()
        {
            foreach (Pawn p in new[] { speaker, lookout, feeder })
            {
                Crew m = MindOf(p);
                if (m == null || m == this) continue;
                if (m.speaker == null) m.speaker = speaker;
                if (m.lookout == null) m.lookout = lookout;
                if (m.feeder == null) m.feeder = feeder;
            }
        }

        // ------------------------------------------------------------------ arrival
        public override void Arrive()
        {
            // Spawned without the incident (vanilla dev "spawn pawn", another mod): no group yet. Without one, Link()
            // finds nobody, every new suit brings the other two again, and the spawning never ends (stack overflow).
            if (comp.groupId < 0) comp.groupId = TideKit.NewGroup();
            Link();
            IntVec3 at = Body.Position;
            // Whatever body arrived first brings the missing ones (the incident brings the Speaker; a dev summon of a
            // single suit still makes a whole Crew). Link again after each: the new body's own Arrive may bring more.
            if (speaker == null && !speakerDead) { Spawn(SpeakerKind, at); Link(); }
            if (lookout == null && !lookoutDead) { Spawn(LookoutKind, at); Link(); }
            if (feeder == null && !feederDead) { Spawn(FeederKind, at); Link(); }
            ShareGroup();
            if (Role == CrewRole.Speaker) { nextRadio = Now + Rand.Range(600, 1500); nextPost = 0; }
            TideKit.MakeNeutral(Body);
        }

        void Spawn(string kind, IntVec3 at)
        {
            PawnKindDef k = DefDatabase<PawnKindDef>.GetNamedSilentFail(kind);
            if (k != null) TideKit.SpawnBody(k, Map, at, comp.groupId);
        }

        public override string ArrivalLetterText()
        {
            return "Three figures in old pressure suits have walked up out of the water. Their helmets are fogged from the inside.\n\n"
                + "One of them carries a radio. The set hisses, and something that is not quite a voice is reading out a list. Another has gone looking for higher ground, where it can see the whole colony. The third, the heavy one, stands in the shallows and waits to be told.\n\n"
                + "They behave like a crew that has done this many times. Someone is giving the orders.";
        }
        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatBig; }

        // ------------------------------------------------------------------ the Speaker's mind
        public override void TickInterval()
        {
            Link();
            UpdateCornered();
            // The cold cradle only holds while it has power.
            if (comp.Quiet && comp.station != null && !comp.station.Powered) { comp.quietUntil = Now; TideKit.Say(Body, "...the cold is gone. Resume.", false, RadioColor); }
            if (comp.Quiet) { if (Rand.MTBEventOccurs(0.3f, 2500f, 60f)) Static(); return; }
            if (mark != null && !Here(mark)) mark = null;

            if (!retreating && (feederDead || Gone(feeder) || !feeder.Spawned || feeder.Map != Map))
            {
                BeginRetreat();
                Radio("Feeder is gone. All hands, back to the water.", null, true);
            }
            if (retreating) { TickRetreat(); return; }

            if (Now >= nextPost) ChoosePost();
            if (Now >= nextRadio) Chatter();
        }

        void ChoosePost()
        {
            nextPost = Now + Hour * 3;
            IntVec3 from = mark != null && Here(mark) ? mark.Position : ColonyCenter(Map);
            if (!from.IsValid) from = Body.Position;
            IntVec3 c = ShallowNear(Map, from, 45, Body);
            if (c.IsValid) post = c;
            else if (!post.IsValid) post = Body.Position;
        }

        // Radio chatter on a timer: names, counts, orders.
        void Chatter()
        {
            nextRadio = Now + (Night(Map) ? Rand.Range(1200, 2500) : Rand.Range(2000, 4500));
            List<Pawn> cols = TideKit.Colonists(Map);
            CrewFeeder fd = MindOf(feeder) as CrewFeeder;
            if (fedUntil > Now) { Radio(Pick("Not yet. Let it settle.", "Hold. Hold.", "Counted. One fewer.", "Rest. We have time."), null, false); return; }
            if (lookoutDead || Gone(lookout)) { Radio(Pick("Lookout. Lookout, respond.", "Lookout, report. ...Lookout?", "No eyes. Feeder, use your hands."), null, false); return; }
            if (mark != null && Here(mark))
            {
                string n = mark.LabelShort;
                if (fd != null && fd.held == mark)
                    Radio(Pick("Good. Down. Bring " + n + " down.", n + " is coming aboard.", "Easy. " + n + " will not feel the cold for long."), mark, true);
                else
                    Radio(Pick(n + ". " + n + ". Bring " + n + " down to me.", "Contact. " + n + ". By the water.", n + ", do you copy? We can see you, " + n + ".", "Feeder, " + n + ". Go."), mark, true);
                return;
            }
            if (cols.Count == 0) { Radio("...no contact.", null, false); return; }
            Pawn named = cols.RandomElement();
            string nm = named.LabelShort;
            Radio(Pick("Count them again. ..." + nm + ".", nm + "... " + nm + ", do you copy?", "Lookout, report. Is " + nm + " still there?", "Roll call. " + nm + ". " + cols.Count + " on the list."), named, false);
        }

        // The muffled radio: words above the Speaker, the radio sound, and every name costs sanity.
        public void Radio(string words, Pawn named, bool message)
        {
            if (!Body.Spawned) return;
            lastRadioEvent = Now;
            TideKit.Say(Body, words, false, RadioColor);
            TideKit.Play("OS_Tide_Crew_Radio", Body);
            if (message && named != null && named.Faction == Faction.OfPlayer)
                Messages.Message("The Crew's radio: \"" + words + "\"", new LookTargets(Body), MessageTypeDefOf.ThreatSmall, false);
            foreach (Pawn p in TideKit.Colonists(Map))
            {
                if (!TideKit.CanHear(p) || !p.Position.InHorDistOf(Body.Position, 55f)) continue;
                if (p == named) { TideKit.Sanity(p, -0.035f); TideKit.Thought(p, "OS_Tide_Crew_Named"); }
                else TideKit.Sanity(p, -0.008f);
            }
        }

        protected void Static()
        {
            if (!Body.Spawned) return;
            TideKit.Play("OS_Tide_Crew_Static", Body);
            if (Rand.Chance(0.4f)) TideKit.Say(Body, Pick("(static)", "...", "(an open channel)", "...waiting..."), false, RadioColor);
        }
        protected static string Pick(params string[] s) { return s[Rand.Range(0, s.Length)]; }

        // Called by the Lookout.
        public void SetMark(Pawn p)
        {
            if (p == mark) { if (p != null) markSeen = Now; return; }
            bool had = mark != null;
            mark = p;
            markSeen = Now;
            nextPost = Now;                                     // move closer to the new mark
            if (p != null) Radio(Pick("Contact. " + p.LabelShort + ".", "Lookout has " + p.LabelShort + ". Feeder, go.", p.LabelShort + ". Mark " + p.LabelShort + "."), p, true);
            else if (had && Now - lastRadioEvent > 600) Radio(Pick("Lost contact.", "Lookout, where did it go?", "Hold position."), null, false);
            Crew fd = MindOf(feeder);
            if (fd != null && fd != this) fd.Replan();
        }

        public void Fed(Pawn victim)
        {
            fedUntil = Now + Mathf.RoundToInt(Day * 1.5f);
            mark = null;
            Radio(victim.LabelShort + " is aboard.", null, false);
        }

        void BeginRetreat()
        {
            foreach (Pawn p in new[] { speaker, lookout })
            {
                Crew m = MindOf(p);
                if (m == null || !Here(p)) continue;
                m.retreating = true;
                m.retreatSince = Now;
                TideKit.MakeNeutral(p);
                m.Replan();
            }
        }

        // ------------------------------------------------------------------ leaving (retreat, or orphaned)
        protected void TickRetreat()
        {
            IntVec3 t = OffshoreTarget();
            bool there = t.IsValid && Body.Position.InHorDistOf(t, 2.1f);
            bool late = retreatSince >= 0 && Now - retreatSince > Day / 2 && TideKit.IsWater(Body.Position, Map);
            bool stuck = retreatSince >= 0 && Now - retreatSince > Day;
            if (there || late || stuck) Vanish();
            else if (!(Body.CurJob != null && Body.CurJob.def == JobDefOf.Goto)) Replan();
        }

        protected IntVec3 OffshoreTarget()
        {
            if (offshore.IsValid && TideKit.IsWater(offshore, Map)) return offshore;
            IntVec3 deep = TideKit.Offshore(Map, Body.Position, 8);
            IntVec3 c;
            if (deep.IsValid && TideKit.TryWaterCellNear(Map, deep, 6, Body, out c)) offshore = c;
            else if (TideKit.TryWaterCellNear(Map, Body.Position, 20, Body, out c)) offshore = c;
            return offshore;
        }

        protected Job RetreatJob()
        {
            IntVec3 t = OffshoreTarget();
            // Arrived: TickRetreat takes it under on the next second (a Goto to its own cell would end at once and loop).
            if (t.IsValid && Body.Position.InHorDistOf(t, 2.1f)) return TideKit.Wait(60);
            return t.IsValid ? TideKit.Goto(t, LocomotionUrgency.Walk, 1500) : TideKit.Wait(240);
        }

        protected void Vanish()
        {
            Pawn b = Body;
            if (!b.Spawned) return;
            Map m = b.Map;
            if (b.Position.ShouldSpawnMotesAt(m)) FleckMaker.WaterSplash(b.DrawPos, m, 2.5f, 4f);
            TideKit.Play("OS_Tide_Crew_Static", b);
            Messages.Message(b.LabelCap + " walks down into the water and does not come up.", new LookTargets(b.Position, m), MessageTypeDefOf.NeutralEvent, false);
            b.DeSpawn(DestroyMode.Vanish);
            if (!b.Destroyed && !Find.WorldPawns.Contains(b)) Find.WorldPawns.PassToWorld(b, PawnDiscardDecideMode.Discard);
        }

        // ------------------------------------------------------------------ cornered (all three)
        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            Pawn by = dinfo.Instigator as Pawn;
            if (by == null || by == Body) return;
            attacker = by;
            lastHurt = Now;
        }

        protected void UpdateCornered()
        {
            bool was = cornered;
            cornered = attacker != null && Here(attacker) && !attacker.Downed && Now - lastHurt < 900 && attacker.Position.InHorDistOf(Body.Position, 2.5f);
            if (cornered && !was) { TideKit.MakeHostile(Body); Replan(); }
            if (!cornered && Role != CrewRole.Feeder && Now - lastHurt > Hour && TideKit.Hostile(Body)) TideKit.MakeNeutral(Body);
        }
        protected bool Cornered { get { return cornered; } }

        public void Replan()
        {
            Pawn b = Body;
            if (b.Spawned && !b.Downed && b.jobs != null && b.CurJob != null) b.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true);
        }

        // ------------------------------------------------------------------ jobs
        public override Job TryGiveJob()
        {
            if (Body.Downed) return null;
            if (Cornered) return TideKit.Attack(attacker, 300);
            if (comp.Quiet) return TideKit.Wait(240);
            if (retreating) return RetreatJob();
            // While the Feeder brings someone, the Speaker stands and waits for it.
            CrewFeeder fd = MindOf(feeder) as CrewFeeder;
            if (fd != null && fd.held != null) return Face(TideKit.Wait(240), fd.held);
            if (!post.IsValid) ChoosePost();
            if (post.IsValid && !Body.Position.InHorDistOf(post, 1.5f) && Body.CanReach(post, PathEndMode.OnCell, Danger.Deadly))
                return TideKit.Goto(post, LocomotionUrgency.Walk, 1500);
            return Face(TideKit.Wait(Rand.Range(240, 480)), mark);
        }

        protected Job Face(Job j, Pawn at)
        {
            if (at != null && at.Spawned && at.Map == Map && Body.rotationTracker != null) Body.rotationTracker.FaceTarget(at);
            return j;
        }

        // ------------------------------------------------------------------ inspect, station, save
        public override string InspectExtra()
        {
            if (!Body.Spawned) return null;
            string role = Role == CrewRole.Speaker ? "The speaker" : Role == CrewRole.Lookout ? "The lookout" : "The feeder";
            string why = SpeakerSilence;
            if (why != null) return role + ": frozen, waiting for an order (" + why + ").";
            if (retreating) return role + ": withdrawing to the sea.";
            if (Role == CrewRole.Speaker)
            {
                string m = mark != null && Here(mark) ? "Marked: " + mark.LabelShort + "." : "No mark.";
                if (fedUntil > Now) m += " Resting after a meal.";
                return "The speaker. " + m;
            }
            return null;
        }

        public override string ServiceLabel { get { return "Chill the speaker's suit"; } }
        public override bool ReadyForService(out string reason)
        {
            reason = null;
            if (Role != CrewRole.Speaker) { reason = "Only the speaker answers to the cradle."; return false; }
            return true;
        }
        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            comp.Settle(24);
            mark = null;
            foreach (Pawn p in new[] { lookout, feeder }) { Crew m = MindOf(p); if (m != null && Here(p)) m.Replan(); }
            Replan();
            TideKit.Say(Body, "...cold. Cold. All hands, hold.", true, RadioColor);
            return true;
        }

        public override string MindContext(Pawn about)
        {
            Crew s = SpeakerMind;
            if (s != null && s.mark == about) return "Three figures in pressure suits are on the shore. Their radio keeps saying your name, and one of them is watching you from the high ground.";
            return null;
        }

        public override void OnKilled(Map map, DamageInfo? dinfo)
        {
            if (Role == CrewRole.Speaker && map != null)
                Messages.Message("The speaker is dead. The other suits stand where they are, waiting for an order that will not come.", MessageTypeDefOf.PositiveEvent, false);
        }

        public override void ExposeData()
        {
            if (Scribe.mode == LoadSaveMode.Saving)
            {
                if (speaker != null && speaker.Dead) speakerDead = true;
                if (lookout != null && lookout.Dead) lookoutDead = true;
                if (feeder != null && feeder.Dead) feederDead = true;
                if (Gone(speaker)) speaker = null;
                if (Gone(lookout)) lookout = null;
                if (Gone(feeder)) feeder = null;
                if (Gone(mark)) mark = null;
                if (Gone(ignore)) ignore = null;
                if (Gone(attacker)) attacker = null;
            }
            Scribe_References.Look(ref speaker, "speaker");
            Scribe_References.Look(ref lookout, "lookout");
            Scribe_References.Look(ref feeder, "feeder");
            Scribe_Values.Look(ref speakerDead, "speakerDead");
            Scribe_Values.Look(ref lookoutDead, "lookoutDead");
            Scribe_Values.Look(ref feederDead, "feederDead");
            Scribe_Values.Look(ref retreating, "retreating");
            Scribe_Values.Look(ref retreatSince, "retreatSince", -1);
            Scribe_Values.Look(ref orphanSince, "orphanSince", -1);
            Scribe_References.Look(ref attacker, "attacker");
            Scribe_Values.Look(ref lastHurt, "lastHurt", -99999);
            Scribe_References.Look(ref mark, "mark");
            Scribe_Values.Look(ref markSeen, "markSeen", -1);
            Scribe_References.Look(ref ignore, "ignore");
            Scribe_Values.Look(ref ignoreUntil, "ignoreUntil");
            Scribe_Values.Look(ref fedUntil, "fedUntil");
            Scribe_Values.Look(ref post, "post", IntVec3.Invalid);
            Scribe_Values.Look(ref nextPost, "nextPost");
            Scribe_Values.Look(ref nextRadio, "nextRadio");
        }

        // ------------------------------------------------------------------ static helpers
        public static bool Night(Map map) { int h = GenLocalDate.HourOfDay(map); return h >= 21 || h < 5; }

        public static IntVec3 ColonyCenter(Map map)
        {
            List<Pawn> cols = TideKit.Colonists(map);
            if (cols.Count == 0) return IntVec3.Invalid;
            int x = 0, z = 0;
            foreach (Pawn p in cols) { x += p.Position.x; z += p.Position.z; }
            return new IntVec3(x / cols.Count, 0, z / cols.Count);
        }

        // Standable shallow water (anyone can be dragged into it) near `from`, reachable by `who`.
        public static IntVec3 ShallowNear(Map map, IntVec3 from, int radius, Pawn who)
        {
            int n = GenRadial.NumCellsInRadius(Mathf.Min(radius, 56));
            IntVec3 fallback = IntVec3.Invalid;
            int tries = 0;
            for (int i = 0; i < n; i++)
            {
                IntVec3 c = from + GenRadial.RadialPattern[i];
                if (!c.InBounds(map) || !Bands.InSea(map, c) || !TideKit.IsWater(c, map) || !c.Walkable(map)) continue;
                if (who != null && !who.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) { if (++tries > 300) break; continue; }
                if (!TideKit.IsDeep(c, map)) return c;
                if (!fallback.IsValid) fallback = c;
            }
            return fallback;
        }

        protected bool Orphaned()
        {
            if (!(speakerDead || Gone(speaker))) { orphanSince = -1; return false; }
            if (orphanSince < 0) orphanSince = Now;
            if (Now - orphanSince > Day * 2 && !retreating) { retreating = true; retreatSince = Now; Replan(); }
            return true;
        }
    }

    // ------------------------------------------------------------------ the Lookout
    public class CrewLookout : Crew
    {
        public override CrewRole Role { get { return CrewRole.Lookout; } }
        IntVec3 perch = IntVec3.Invalid;
        int nextPerch, nextStatic;
        static Material beam;

        public override void TickInterval()
        {
            Link();
            if (!retreating && SpeakerSilence != null) { Frozen(); return; }     // frozen first: a still suit does not get cornered
            UpdateCornered();
            Orphaned();
            if (retreating) { TickRetreat(); return; }
            if (SpeakerSilence != null) { Frozen(); return; }
            Crew s = SpeakerMind;
            if (s != null && s.retreating) { retreating = true; retreatSince = Now; Replan(); return; }
            if (Now >= nextPerch || !perch.IsValid) ChoosePerch();
            Watch(s);
        }

        void Frozen()
        {
            if (TideKit.Hostile(Body)) TideKit.MakeNeutral(Body);   // defenceless while frozen: the Wait job must not strike back
            if (Now >= nextStatic) { nextStatic = Now + Rand.Range(900, 2400); Static(); }
            if (Body.CurJob == null || Body.CurJob.def != JobDefOf.Wait) Replan();
        }

        // Looks for colonists in line of sight; keeps the current mark while it can see them.
        void Watch(Crew s)
        {
            if (s == null) return;
            bool night = Night(Map);
            Pawn keep = null, best = null;
            float bestScore = float.MaxValue;
            IntVec3 water = s.Body.Position;
            foreach (Pawn p in TideKit.Colonists(Map))
            {
                if (!Sees(p, night)) continue;
                if (p == s.mark) { keep = p; continue; }
                if (p == s.ignore && s.ignoreUntil > Now) continue;
                float score = p.Position.DistanceTo(water) + (p.Drafted ? 25f : 0f) + (p.Position.Roofed(Map) ? 15f : 0f) - (p.Downed ? 10f : 0f);
                if (score < bestScore) { bestScore = score; best = p; }
            }
            if (keep != null) { s.SetMark(keep); return; }
            if (s.mark != null && Now - s.markSeen < Hour * 3 / 2 && Here(s.mark)) return;   // still searching for it
            if (best != null && s.fedUntil <= Now)
            {
                TideKit.Play("OS_Tide_Crew_Spot", Body);
                if (Body.Position.ShouldSpawnMotesAt(Map)) FleckMaker.Static(Body.DrawPos, Map, FleckDefOf.LightningGlow, 1.2f);
                if (Body.rotationTracker != null) Body.rotationTracker.FaceTarget(best);
                TideKit.Thought(best, "OS_Tide_Crew_Watched");
                s.SetMark(best);
            }
            else if (s.mark != null) s.SetMark(null);
        }

        bool Sees(Pawn p, bool night)
        {
            if (!TideKit.OnMap(p, Map) || !TideKit.CanSee(Body)) return false;
            float range = 36f;
            if (night && Map.glowGrid.GroundGlowAt(p.Position, false, false) < 0.3f) range = 20f;   // its lamp reaches 20 cells
            if (!p.Position.InHorDistOf(Body.Position, range)) return false;
            return GenSight.LineOfSight(Body.Position, p.Position, Map);
        }

        // A dry vantage point near the water from which the most colonists are in sight.
        void ChoosePerch()
        {
            nextPerch = Now + Hour * 4;
            Crew s = SpeakerMind;
            IntVec3 center = s != null && s.Body.Spawned ? s.Body.Position : Body.Position;
            List<Pawn> cols = TideKit.Colonists(Map);
            Map map = Map;
            IntVec3 best = IntVec3.Invalid; float bestScore = -1f;
            for (int i = 0; i < 40; i++)
            {
                IntVec3 c;
                if (!CellFinder.TryFindRandomCellNear(center, map, 22, x => Bands.InSea(map, x) && x.Standable(map) && !TideKit.IsWater(x, map) && !x.Roofed(map), out c)) continue;
                if (!Body.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) continue;
                float score = 0f;
                foreach (Pawn p in cols)
                    if (p.Position.InHorDistOf(c, 36f) && GenSight.LineOfSight(c, p.Position, map)) score += 1f;
                if (TideKit.ByWater(c, map, 6)) score += 0.5f;
                if (AdjacentRock(c)) score += 0.4f;                  // up against the rocks: the "high ground"
                if (score > bestScore) { bestScore = score; best = c; }
            }
            if (best.IsValid) perch = best;
            else if (!perch.IsValid) perch = Body.Position;
        }

        bool AdjacentRock(IntVec3 c)
        {
            foreach (IntVec3 d in GenAdj.AdjacentCells)
            {
                IntVec3 a = c + d;
                Building e = a.InBounds(Map) ? a.GetEdifice(Map) : null;
                if (e != null && e.def.building != null && e.def.building.isNaturalRock) return true;
            }
            return false;
        }

        public override Job TryGiveJob()
        {
            if (Body.Downed) return null;
            if (retreating) return RetreatJob();
            if (SpeakerSilence != null) return TideKit.Wait(300);                 // frozen, defenceless
            if (Cornered) return TideKit.Attack(attacker, 240);
            if (!perch.IsValid) ChoosePerch();
            if (perch.IsValid && !Body.Position.InHorDistOf(perch, 1.5f) && Body.CanReach(perch, PathEndMode.OnCell, Danger.Deadly))
                return TideKit.Goto(perch, LocomotionUrgency.Jog, 1500);
            Crew s = SpeakerMind;
            return Face(TideKit.Wait(Rand.Range(180, 360)), s != null ? s.mark : null);
        }

        // The lamp beam on the mark: shows the player who has been chosen.
        public override void DrawExtra()
        {
            Crew s = SpeakerMind;
            if (s == null || s.mark == null || !Body.Spawned || retreating || SpeakerSilence != null) return;
            Pawn m = s.mark;
            if (!m.Spawned || m.Map != Map || Now - s.markSeen > 300) return;
            if (beam == null) { beam = new Material(ShaderDatabase.MoteGlow); beam.mainTexture = BaseContent.WhiteTex; beam.color = new Color(0.55f, 0.5f, 0.3f, 0.5f); }
            Vector3 a = Body.DrawPos, b = m.DrawPos;
            a.y = b.y = AltitudeLayer.MoteOverheadLow.AltitudeFor();
            GenDraw.DrawLineBetween(a, b, beam, 0.35f);
        }

        public override string InspectExtra()
        {
            string b = base.InspectExtra();
            if (b != null || !Body.Spawned) return b;
            Crew s = SpeakerMind;
            if (s != null && s.mark != null && Here(s.mark))
                return "The lookout. Watching " + s.mark.LabelShort + (Now - s.markSeen > 120 ? " (lost sight " + ((Now - s.markSeen) / 2500f).ToString("0.0") + " h ago)." : ".");
            return "The lookout. Watching the colony.";
        }

        // Shot at on its perch: it finds another one.
        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            base.OnDamaged(dinfo, amount);
            if (nextPerch > Now + 300) nextPerch = Now + 300;
        }

        public override void OnKilled(Map map, DamageInfo? dinfo)
        {
            Crew s = SpeakerMind;
            if (s != null && s != this && s.Body.Spawned && !s.Body.Downed) s.Radio("Lookout? Lookout, respond.", null, false);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref perch, "perch", IntVec3.Invalid);
            Scribe_Values.Look(ref nextPerch, "nextPerch");
        }
    }

    // ------------------------------------------------------------------ the Feeder
    public class CrewFeeder : Crew
    {
        public override CrewRole Role { get { return CrewRole.Feeder; } }
        public Pawn held;                       // being dragged / fed on
        int nextBite, regrabAfter, lastHunt = -99999, unreachable, nextStatic;
        float hurtWhileHolding;
        bool blind;
        Sustainer chew;

        bool Feeding
        {
            get
            {
                Crew s = SpeakerMind;
                return held != null && s != null && s != this && s.Body.Spawned && s.Body.Map == Map && Body.Position.InHorDistOf(s.Body.Position, 3.2f);
            }
        }

        public override void LifePose(LifePose pose)
        {
            base.LifePose(pose);
            if (!pose.still && held != null && Body.Spawned && !Body.Downed && Feeding) pose.shake = 0.014f;
        }

        public override void Tick()
        {
            if (held != null && Body.Spawned && !Body.Downed && Feeding)
            {
                if (chew == null || chew.Ended)
                {
                    SoundDef d = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Tide_Crew_Chew");
                    if (d != null) chew = d.TrySpawnSustainer(SoundInfo.InMap(Body, MaintenanceType.PerTick));
                }
                if (chew != null && !chew.Ended) chew.Maintain();
            }
            else if (chew != null) { if (!chew.Ended) chew.End(); chew = null; }
        }

        public override void TickInterval()
        {
            Link();
            if (!retreating && SpeakerSilence != null) { Frozen(); return; }     // frozen first: a still suit does not get cornered
            UpdateCornered();
            Orphaned();
            if (retreating) { if (held != null) Release(null); TickRetreat(); return; }
            if (SpeakerSilence != null) { Frozen(); return; }
            Crew s = SpeakerMind;
            if (!blind && (lookoutDead || Gone(lookout) || !lookout.Spawned || lookout.Map != Map))
            {
                blind = true;
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_Crew_Blind");
                if (h != null && Body.health.hediffSet.GetFirstHediffOfDef(h, false) == null) Body.health.AddHediff(h, null, null, null);
                TideKit.Say(Body, "(it turns its helmet from side to side)", false, TideKit.Threat);
                if (held != null) Release(null);
                TideKit.MakeHostile(Body);
                Replan();
            }
            if (held != null) { TickHolding(s); return; }

            Pawn target = Target(s);
            if (target != null)
            {
                lastHunt = Now;
                if (!TideKit.Hostile(Body)) { TideKit.MakeHostile(Body); Replan(); }
                if (!blind && Now >= regrabAfter && Body.Position.InHorDistOf(target.Position, 1.6f) && !Stunned(Body)) Grab(target);
                else if (!(Body.CurJob != null && Body.CurJob.def == JobDefOf.AttackMelee && Body.CurJob.targetA.Thing == target)) Replan();
            }
            else if (!blind && TideKit.Hostile(Body) && Now - lastHunt > Hour / 2 && !Cornered) TideKit.MakeNeutral(Body);
        }

        void Frozen()
        {
            if (held != null) Release("The feeder lets go and stands still.");
            if (TideKit.Hostile(Body)) TideKit.MakeNeutral(Body);   // defenceless while frozen: the Wait job must not strike back
            if (Now >= nextStatic) { nextStatic = Now + Rand.Range(1200, 3000); Static(); }
            if (Body.CurJob == null || Body.CurJob.def != JobDefOf.Wait) Replan();
        }

        // Who to go for: the mark (after a meal: nobody); blind: whatever is nearest.
        Pawn Target(Crew s)
        {
            if (blind)
            {
                Pawn best = null; float bd = 30f * 30f;
                foreach (Pawn p in TideKit.PlayerPawns(Map))
                {
                    if (p.Dead || !p.Spawned) continue;
                    float d = (p.Position - Body.Position).LengthHorizontalSquared;
                    if (d < bd) { bd = d; best = p; }
                }
                return best;
            }
            if (s == null || s == this || s.fedUntil > Now) return null;
            Pawn m = s.mark;
            if (m == null || !Here(m)) return null;
            if (!Body.CanReach(m, PathEndMode.Touch, Danger.Deadly))
            {
                if (++unreachable > 10) { unreachable = 0; s.ignore = m; s.ignoreUntil = Now + Hour * 2; s.SetMark(null); }
                return null;
            }
            unreachable = 0;
            return m;
        }

        void Grab(Pawn victim)
        {
            held = victim;
            hurtWhileHolding = 0f;
            nextBite = Now + 180;
            TideKit.Play("OS_Tide_Crew_Grab", Body);
            TideKit.Stun(victim, 120, Body);
            TideKit.Say(Body, "(it takes hold of " + victim.LabelShort + ")", false, TideKit.Threat);
            if (victim.Faction == Faction.OfPlayer)
                Messages.Message("The Crew's feeder has seized " + victim.LabelShort + " and is dragging them toward the speaker in the water.", new LookTargets(victim), MessageTypeDefOf.ThreatBig, false);
            TideKit.Sanity(victim, -0.05f);
            Crew s = SpeakerMind;
            if (s != null && s != this) { s.Radio(Pick("Good. Bring " + victim.LabelShort + " down.", "Down. Down. Down."), victim, false); s.Replan(); }
            Replan();
        }

        void TickHolding(Crew s)
        {
            if (held.Dead) { Consume(s); return; }
            if (held.Destroyed || !held.Spawned || held.Map != Map) { Release(null); return; }
            if (held.Position.DistanceTo(Body.Position) > 4.5f) { Release(held.LabelShort + " has slipped free of the feeder."); return; }
            if (hurtWhileHolding >= 30f || Stunned(Body)) { Release("The feeder lets go of " + held.LabelShort + "."); return; }
            if (!held.Position.InHorDistOf(Body.Position, 1.5f)) TideKit.Drag(held, Body.Position, 3, 90);
            else TideKit.Stun(held, 90, Body);
            if (Feeding && Now >= nextBite)
            {
                nextBite = Now + Rand.Range(150, 240);
                TideKit.Play("OS_Tide_Crew_Grab", Body);
                TideKit.Hurt(held, Rand.Range(9f, 14f), Body, DamageDefOf.Bite);
                foreach (Pawn w in TideKit.Colonists(Map))
                    if (w != held && TideKit.CanSee(w) && w.Position.InHorDistOf(Body.Position, 18f) && GenSight.LineOfSight(w.Position, Body.Position, Map)) TideKit.Sanity(w, -0.01f);
                if (held != null && held.Dead) Consume(s);
            }
        }

        // The body is taken aboard: pulled under and gone (only by the water; on dry land it is dropped).
        void Consume(Crew s)
        {
            Pawn v = held;
            held = null;
            Corpse c = v.Corpse;
            if (c != null && c.Spawned && (Feeding || TideKit.ByWater(c.Position, Map, 2)))
            {
                TideKit.Play("OS_Tide_Crew_Grab", Body);
                TideKit.PullUnder(c, v.LabelShortCap + " was taken aboard by the Crew. The feeder pulled the body down into the water, and the radio read the name out once more, quietly, as if crossing it off a list.");
                if (s != null && s != this) s.Fed(v);
            }
            regrabAfter = Now + 900;
            TideKit.MakeNeutral(Body);
            Replan();
        }

        void Release(string why)
        {
            if (held != null && !why.NullOrEmpty()) Messages.Message(why, new LookTargets(Body), MessageTypeDefOf.PositiveEvent, false);
            held = null;
            regrabAfter = Now + 900;
            Replan();
        }

        static bool Stunned(Pawn p) { return p.stances != null && p.stances.stunner != null && p.stances.stunner.Stunned; }

        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            base.OnDamaged(dinfo, amount);
            if (held != null) hurtWhileHolding += amount;
            if (!TideKit.Hostile(Body) && dinfo.Instigator is Pawn && SpeakerSilence == null) { TideKit.MakeHostile(Body); lastHunt = Now; }
        }

        public override void OnDowned() { if (held != null) Release(null); }

        public override Job TryGiveJob()
        {
            if (Body.Downed) return null;
            if (retreating) return RetreatJob();
            if (SpeakerSilence != null) return TideKit.Wait(300);                 // frozen, defenceless
            if (Cornered && held == null) return TideKit.Attack(attacker, 240);
            Crew s = SpeakerMind;
            if (held != null)
            {
                if (s == null || s == this || !s.Body.Spawned || Feeding) return Face(TideKit.Wait(120), held);
                IntVec3 to;
                if (!TideKit.TryWaterCellNear(Map, s.Body.Position, 2, Body, out to)) to = s.Body.Position;
                return TideKit.Goto(to, LocomotionUrgency.Amble, 240);       // slow: it is dragging someone
            }
            Pawn target = Target(s);
            if (target != null) { Job hunt = TideKit.Attack(target, 300); hunt.canBashDoors = true; hunt.attackDoorIfTargetLost = true; return hunt; }
            // Idle: stand in the water beside the Speaker, waiting to be told.
            if (s != null && s != this && s.Body.Spawned && !Body.Position.InHorDistOf(s.Body.Position, 4f))
            {
                IntVec3 c;
                if (TideKit.TryWaterCellNear(Map, s.Body.Position, 3, Body, out c)) return TideKit.Goto(c, LocomotionUrgency.Walk, 900);
            }
            return Face(TideKit.Wait(Rand.Range(240, 420)), s != null ? s.mark : null);
        }

        public override string InspectExtra()
        {
            string b = base.InspectExtra();
            if (b != null || !Body.Spawned) return b;
            Crew s = SpeakerMind;
            if (held != null) return "The feeder. Holding " + held.LabelShort + (Feeding ? ", feeding." : ", dragging them to the speaker.");
            if (blind) return "The feeder. Blind: attacking whatever is nearest.";
            if (s != null && s.fedUntil > Now) return "The feeder. Fed; resting.";
            if (s != null && s.mark != null && Here(s.mark)) return "The feeder. Hunting " + s.mark.LabelShort + ".";
            return "The feeder. Waiting for an order.";
        }

        public override void OnKilled(Map map, DamageInfo? dinfo) { held = null; }

        public override void ExposeData()
        {
            base.ExposeData();
            if (Scribe.mode == LoadSaveMode.Saving && Gone(held)) held = null;
            Scribe_References.Look(ref held, "held");
            Scribe_Values.Look(ref nextBite, "nextBite");
            Scribe_Values.Look(ref regrabAfter, "regrabAfter");
            Scribe_Values.Look(ref lastHunt, "lastHunt", -99999);
            Scribe_Values.Look(ref hurtWhileHolding, "hurtWhileHolding");
            Scribe_Values.Look(ref blind, "blind");
        }
    }
}
