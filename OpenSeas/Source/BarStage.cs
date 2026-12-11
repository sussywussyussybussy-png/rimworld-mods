// THE MUSIC STAGE (round 1289, from the user's request). A new zone on the Zone tab, "Music stage": a part of the floor
// set aside for musicians to play on.
//  - Guests, diners and every other pawn not of the colony go round it rather than through it (a path cost on its
//    cells for their paths only: they may still step on it when there is no other way).
//  - RIGHT-CLICK IT with a colonist selected: "Start playing on ..." and they go and play until told otherwise; the
//    same right-click on the stage then offers "Stop playing". Any other order or a draft ends it too.
//  - RECREATION: colonists with a passion for art, or Artistic 6 or more, now and then go and play on a stage by
//    themselves for fun (a joy giver), whether anybody is listening or not.
//  - THE BAND: a sushi bar's "Musicians" button now takes as many musicians as the player likes. With a music stage
//    belonging to the bar (one in the bar's room, or within 14 cells of it), every musician plays on the stage from
//    the moment they are picked until they are picked again (unassigned), as the waiter waits tables: they step
//    away only to eat when urgently hungry, to sleep when exhausted, or for a wound that wants bed rest. With no stage
//    the first musician plays by the bar of an evening as before, and the others wait for a stage.
//  - INSTRUMENTS: a musician takes up a free instrument on or beside the stage (the bar's shamisen, any instrument
//    of the game's or another mod's that is a musical instrument building, and the stage instruments of StageKit.cs);
//    without one they play a battered shamisen of their own.
//  - THE PERFORMANCE has a standing from the players' Artistic, the quality of their instruments, how many play
//    together and how many different instruments there are. Everybody within earshot (12 cells, the same room or
//    both out of doors), colonists, guests and diners alike, gains recreation and a mood ("heard a performance", by
//    its standing), and the players gain recreation and learn Artistic as they play.
//  - DINERS do not expect music, so nothing is lost without it; but a diner served while the bar's stage is playing
//    adds up to a star and a quarter to their review by the performance's standing, and waits more patiently.
// Every 250 ticks from MusicStageMap (MapComponent). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Unity.Collections;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas
{
    // ---------------------------------------------------------------- the zone
    public class Zone_MusicStage : Zone
    {
        public Zone_MusicStage() { }
        public Zone_MusicStage(string label, ZoneManager zm) : base(label, zm) { }

        protected override Color NextZoneColor { get { return new Color(0.72f, 0.42f, 0.95f, 0.09f); } }
        public override bool IsMultiselectable { get { return true; } }

        public override void AddCell(IntVec3 c) { base.AddCell(c); MusicStage.Dirty(Map); }
        public override void RemoveCell(IntVec3 c) { base.RemoveCell(c); MusicStage.Dirty(Map); }
        public override void PostRegister() { base.PostRegister(); MusicStage.Dirty(Map); }
        public override void PostDeregister() { base.PostDeregister(); MusicStage.Dirty(Map); }

        public override string GetInspectString()
        {
            string s = "";
            try { s = MusicStage.Inspect(this); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a music stage's inspect pane: " + e, 81224505); }
            return s;
        }

        public override IEnumerable<FloatMenuOption> GetFloatMenuOptions(Pawn selPawn)
        {
            foreach (FloatMenuOption o in base.GetFloatMenuOptions(selPawn)) yield return o;
            FloatMenuOption mine = null;
            try { mine = MusicStage.Option(this, selPawn); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a music stage's right-click: " + e, 81224506); }
            if (mine != null) yield return mine;
        }
    }

    public class Designator_ZoneAdd_MusicStage : Designator_ZoneAdd
    {
        public Designator_ZoneAdd_MusicStage()
        {
            zoneTypeToPlace = typeof(Zone_MusicStage);
            defaultLabel = "Music stage";
            defaultDesc = "Set aside floor for musicians to play on. Guests and diners walk round it. A stage in a sushi bar's room, or within 14 cells of the bar, is that bar's: its musicians play there. Right-click it with a colonist selected to have them play; artistic colonists also play on it for fun.";
            icon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/MusicStage", false) ?? BaseContent.BadTex;
        }

        protected override string NewZoneLabel { get { return "Music stage"; } }
        protected override Zone MakeNewZone() { return new Zone_MusicStage(NewZoneLabel, Find.CurrentMap.zoneManager); }

        public override AcceptanceReport CanDesignateCell(IntVec3 c)
        {
            AcceptanceReport r = base.CanDesignateCell(c);
            if (!r.Accepted) return r;
            if (!c.Standable(Map)) return false;
            return true;
        }
    }

    // ---------------------------------------------------------------- what a stage is doing
    public class MusicStageMap : MapComponent
    {
        public NativeArray<ushort> grid;
        public bool gridMade, dirty = true;
        readonly List<NativeArray<ushort>> old = new List<NativeArray<ushort>>();
        readonly Dictionary<int, float> nextSound = new Dictionary<int, float>();

        public MusicStageMap(Map map) : base(map) { }

        public override void MapComponentTick()
        {
            if (Find.TickManager.TicksGame % 250 != 0) return;
            try { MusicStage.Tick(map, this); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the music stages: " + e, 81224507); }
        }

        public override void MapRemoved()
        {
            base.MapRemoved();
            try
            {
                if (gridMade) grid.Dispose();
                for (int i = 0; i < old.Count; i++) old[i].Dispose();
                old.Clear();
                gridMade = false;
            }
            catch { }
        }

        // the cost grid for guests' paths: rebuilt as a new array whenever a stage changes (a path being worked out on
        // another thread may still be reading the last one, so it is kept until the map goes)
        public NativeArray<ushort> Grid()
        {
            if (gridMade && !dirty) return grid;
            dirty = false;
            if (gridMade) old.Add(grid);
            grid = new NativeArray<ushort>(map.cellIndices.NumGridCells, Allocator.Persistent);
            gridMade = true;
            List<Zone> zs = map.zoneManager.AllZones;
            for (int i = 0; i < zs.Count; i++)
            {
                Zone_MusicStage z = zs[i] as Zone_MusicStage;
                if (z == null) continue;
                for (int k = 0; k < z.Cells.Count; k++) grid[map.cellIndices.CellToIndex(z.Cells[k])] = MusicStage.GuestCost;
            }
            return grid;
        }

        public bool SoundDue(Zone z)
        {
            float real = Time.realtimeSinceStartup, at;
            if (nextSound.TryGetValue(z.ID, out at) && real < at) return false;
            nextSound[z.ID] = real + 4.8f;
            return true;
        }
    }

    public class StageGuestCost : PathRequest.IPathGridCustomizer
    {
        readonly MusicStageMap of;
        public StageGuestCost(MusicStageMap m) { of = m; }
        public NativeArray<ushort> GetOffsetGrid() { return of.Grid(); }
        public void Dispose() { }      // the grid is the map's, kept between paths
    }

    [StaticConstructorOnStartup]
    public static class MusicStage
    {
        public const ushort GuestCost = 600;
        public const float Earshot = 12f, BarReach = 14f;
        public const int Recreation = 0, Forced = 1, Band = 2;

        static MusicStage()
        {
            var h = new Harmony("local.openseas.stage");
            try
            {
                MethodInfo req = AccessTools.Method(typeof(Pawn_PathFollower), "GenerateNewPathRequest");
                if (req != null) h.Patch(req, null, new HarmonyMethod(typeof(MusicStage), "Request_Post"));
                else Log.Warning("[Open Seas] music stage: Pawn_PathFollower.GenerateNewPathRequest was not found; guests will walk across stages.");
            }
            catch (Exception e) { Log.Warning("[Open Seas] music stage: guests' paths NOT patched: " + e.Message); }
            try
            {
                MethodInfo next = AccessTools.Method(typeof(Pawn_JobTracker), "DetermineNextJob");
                if (next != null) h.Patch(next, null, new HarmonyMethod(typeof(MusicStage), "NextJob_Post"));
            }
            catch (Exception e) { Log.Warning("[Open Seas] music stage: the band's think tree NOT patched: " + e.Message); }
        }

        static JobDef playDef;
        public static JobDef PlayDef { get { if (playDef == null) playDef = DefDatabase<JobDef>.GetNamedSilentFail("OS_PlayOnStage"); return playDef; } }

        public static void Dirty(Map map)
        {
            if (map == null) return;
            MusicStageMap m = map.GetComponent<MusicStageMap>();
            if (m != null) m.dirty = true;
        }

        public static List<Zone_MusicStage> Stages(Map map)
        {
            var list = new List<Zone_MusicStage>();
            if (map == null || map.zoneManager == null) return list;
            List<Zone> zs = map.zoneManager.AllZones;
            for (int i = 0; i < zs.Count; i++) { Zone_MusicStage z = zs[i] as Zone_MusicStage; if (z != null && z.CellCount > 0) list.Add(z); }
            return list;
        }

        // ---- guests go round
        static void Request_Post(Pawn ___pawn, PathRequest __result)
        {
            try
            {
                Pawn p = ___pawn;
                if (__result == null || __result.customizer != null || p == null || p.Map == null || p.Faction == Faction.OfPlayer) return;
                if (p.RaceProps == null || !p.RaceProps.Humanlike || p.IsPrisonerOfColony) return;
                MusicStageMap m = p.Map.GetComponent<MusicStageMap>();
                if (m == null || Stages(p.Map).Count == 0) return;
                __result.customizer = new StageGuestCost(m);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] guests round the music stage: " + e, 81224508); }
        }

        // ---- the band's think tree: the stage is their whole job, as the tables are the waiter's
        static void NextJob_Post(Pawn ___pawn, ref ThinkResult __result)
        {
            try
            {
                Pawn p = ___pawn;
                if (p == null || !p.Spawned || !p.IsColonist || __result.SourceNode == null) return;
                Building_SushiBar bar = BandOf(p);
                if (bar == null) return;
                Job j = bar.StageJobFor(p);
                if (j != null && j != __result.Job) __result = new ThinkResult(j, __result.SourceNode, null, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the band's next job: " + e, 81224509); }
        }

        public static Building_SushiBar BandOf(Pawn p)
        {
            if (p == null || p.Map == null) return null;
            BarMap bm = BarMap.Of(p.Map);
            if (bm == null || bm.bars == null) return null;
            for (int i = 0; i < bm.bars.Count; i++)
            {
                Building_SushiBar b = bm.bars[i];
                if (b != null && b.Spawned && b.InBand(p)) return b;
            }
            return null;
        }

        // the bar a stage belongs to: one whose room it shares, or the nearest within BarReach
        public static Building_SushiBar BarOf(Zone_MusicStage z)
        {
            if (z == null || z.Map == null || z.CellCount == 0) return null;
            BarMap bm = BarMap.Of(z.Map);
            if (bm == null || bm.bars == null) return null;
            Building_SushiBar best = null;
            float bestD = 9999f;
            for (int i = 0; i < bm.bars.Count; i++)
            {
                Building_SushiBar b = bm.bars[i];
                if (b == null || !b.Spawned) continue;
                Room br = b.InteractionCell.GetRoom(b.Map);
                for (int k = 0; k < z.Cells.Count; k++)
                {
                    IntVec3 c = z.Cells[k];
                    float dist = c.DistanceTo(b.Position);
                    bool room = br != null && !br.PsychologicallyOutdoors && c.GetRoom(z.Map) == br;
                    if ((room || dist <= BarReach) && dist < bestD) { bestD = dist; best = b; }
                }
            }
            return best;
        }

        public static bool CanPlay(Pawn p)
        {
            if (p == null || p.skills == null || p.RaceProps == null || !p.RaceProps.Humanlike) return false;
            SkillRecord art = p.skills.GetSkill(SkillDefOf.Artistic);
            return art != null && !art.TotallyDisabled;
        }

        // ---- instruments
        public static bool IsInstrument(Thing t)
        {
            if (t == null || t.def == null) return false;
            return t is Building_MusicalInstrument || t.def.defName == "OS_Shamisen" || t.def.HasModExtension<StageInstrument>();
        }

        public static List<Thing> Instruments(Zone_MusicStage z)
        {
            var list = new List<Thing>();
            Map map = z.Map;
            for (int k = 0; k < z.Cells.Count; k++)
            {
                foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(new TargetInfo(z.Cells[k], map)))
                {
                    if (!c.InBounds(map)) continue;
                    List<Thing> here = c.GetThingList(map);
                    for (int i = 0; i < here.Count; i++) if (IsInstrument(here[i]) && !list.Contains(here[i])) list.Add(here[i]);
                }
                List<Thing> on = z.Cells[k].GetThingList(map);
                for (int i = 0; i < on.Count; i++) if (IsInstrument(on[i]) && !list.Contains(on[i])) list.Add(on[i]);
            }
            return list;
        }

        public static Pawn PlayerOf(Thing inst)
        {
            if (inst == null || !inst.Spawned) return null;
            IReadOnlyList<Pawn> ours = inst.Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.CurJobDef == PlayDef && p.CurJob != null && p.CurJob.targetB.Thing == inst) return p;
            }
            return null;
        }

        public static List<Pawn> Players(Zone_MusicStage z)
        {
            var list = new List<Pawn>();
            if (z == null || z.Map == null || PlayDef == null) return list;
            IReadOnlyList<Pawn> all = z.Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p.CurJobDef != PlayDef || p.CurJob == null) continue;
                JobDriver_PlayOnStage d = p.jobs.curDriver as JobDriver_PlayOnStage;
                if (d != null && d.Playing && z.ContainsCell(p.CurJob.targetA.Cell)) list.Add(p);
            }
            return list;
        }

        public static Zone_MusicStage StageAt(IntVec3 c, Map map)
        {
            if (map == null || !c.IsValid || !c.InBounds(map)) return null;
            return map.zoneManager.ZoneAt(c) as Zone_MusicStage;
        }

        // a place on the stage for p: by a free instrument if there is one, else any free cell
        public static Job JobOn(Zone_MusicStage z, Pawn p, int mode)
        {
            if (z == null || p == null || PlayDef == null) return null;
            Map map = z.Map;
            Thing inst = null;
            IntVec3 at = IntVec3.Invalid;
            List<Thing> insts = Instruments(z);
            insts.Sort(delegate(Thing a, Thing b) { return Rank(b).CompareTo(Rank(a)); });
            for (int i = 0; i < insts.Count && inst == null; i++)
            {
                Thing t = insts[i];
                Pawn by = PlayerOf(t);
                if (by != null && by != p) continue;
                IntVec3 c = Spot(t, z, p);
                if (c.IsValid) { inst = t; at = c; }
            }
            if (!at.IsValid)
            {
                List<IntVec3> cells = new List<IntVec3>(z.Cells);
                cells.Shuffle();
                for (int i = 0; i < cells.Count && !at.IsValid; i++)
                    if (Free(cells[i], map, p)) at = cells[i];
            }
            if (!at.IsValid) return null;
            Job j = JobMaker.MakeJob(PlayDef, at, inst);
            j.count = mode;
            if (mode == Forced) j.playerForced = true;
            return j;
        }

        static IntVec3 Spot(Thing inst, Zone_MusicStage z, Pawn p)
        {
            Map map = z.Map;
            // the player stands on the stage: at the instrument's own place if that is on it, else beside it
            if (inst.def.hasInteractionCell && z.ContainsCell(inst.InteractionCell) && Free(inst.InteractionCell, map, p)) return inst.InteractionCell;
            foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(inst))
                if (z.ContainsCell(c) && Free(c, map, p)) return c;
            return IntVec3.Invalid;
        }

        static bool Free(IntVec3 c, Map map, Pawn p)
        {
            if (!c.InBounds(map) || !c.Standable(map) || c.IsForbidden(p)) return false;
            if (!p.CanReach(c, PathEndMode.OnCell, Danger.Some)) return false;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn o = all[i];
                if (o == p) continue;
                if (o.CurJobDef == PlayDef && o.CurJob != null && o.CurJob.targetA.Cell == c) return false;
            }
            Pawn stand = c.GetFirstPawn(map);
            return stand == null || stand == p;
        }

        // 0 awful .. 6 legendary; -1 the player's own battered shamisen
        public static int Rank(Thing inst)
        {
            if (inst == null) return -1;
            QualityCategory q;
            return inst.TryGetQuality(out q) ? (int)q : 2;
        }

        // ---- the performance's standing: 0 (nothing) up to about 25
        public static float Standing(List<Pawn> players)
        {
            if (players == null || players.Count == 0) return 0f;
            float sum = 0f;
            var kinds = new HashSet<ThingDef>();
            for (int i = 0; i < players.Count; i++)
            {
                Pawn p = players[i];
                SkillRecord art = p.skills == null ? null : p.skills.GetSkill(SkillDefOf.Artistic);
                float lvl = art == null ? 0f : art.Level;
                if (art != null && art.passion == Passion.Major) lvl += 2f; else if (art != null && art.passion == Passion.Minor) lvl += 1f;
                Thing inst = p.CurJob == null ? null : p.CurJob.targetB.Thing;
                int r = Rank(inst);
                float f = r < 0 ? 0.7f : 0.8f + 0.1f * r;
                StageInstrument ext = inst == null ? null : inst.def.GetModExtension<StageInstrument>();
                if (ext != null) f *= ext.factor;
                sum += lvl * f;
                if (inst != null) kinds.Add(inst.def);
            }
            float avg = sum / players.Count;
            float ensemble = 1f + 0.15f * Mathf.Min(players.Count - 1, 4) + 0.08f * Mathf.Max(0, kinds.Count - 1);
            return avg * ensemble;
        }

        static readonly string[] words = { "a rough", "a decent", "a fine", "a rousing", "an unforgettable" };
        public static int Grade(float standing)
        {
            if (standing < 6f) return 0;
            if (standing < 10f) return 1;
            if (standing < 14f) return 2;
            if (standing < 19f) return 3;
            return 4;
        }
        public static string Words(float standing) { return words[Grade(standing)]; }

        // up to a star and a quarter on a diner's review
        public static float Stars(float standing)
        {
            if (standing <= 0f) return 0f;
            return Mathf.Clamp(standing / 16f, 0.1f, 1.25f);
        }

        static bool Hears(IntVec3 from, Pawn p, Map map)
        {
            if (!p.Position.InHorDistOf(from, Earshot)) return false;
            Room a = from.GetRoom(map), b = p.GetRoom();
            if (a == b) return true;
            return (a == null || a.PsychologicallyOutdoors) && (b == null || b.PsychologicallyOutdoors);
        }

        static JoyKindDef musicJoy;
        public static JoyKindDef Joy { get { if (musicJoy == null) musicJoy = DefDatabase<JoyKindDef>.GetNamedSilentFail("OS_Music") ?? JoyKindDefOf.Social; return musicJoy; } }

        // the voice of the instrument p is playing, if it has one of its own
        static SoundDef Voice(Pawn p)
        {
            Thing inst = p.CurJob == null ? null : p.CurJob.targetB.Thing;
            StageInstrument ext = inst == null ? null : inst.def.GetModExtension<StageInstrument>();
            return ext == null || ext.sound.NullOrEmpty() ? null : DefDatabase<SoundDef>.GetNamedSilentFail(ext.sound);
        }

        static readonly string[] tunes = { "OS_Bar_Shamisen", "OS_Bar_ShamisenSlow", "OS_Bar_ShamisenBright" };

        // ---- every 250 ticks
        public static void Tick(Map map, MusicStageMap mc)
        {
            List<Zone_MusicStage> stages = Stages(map);
            if (stages.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            ThoughtDef heard = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_HeardStage");
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int s = 0; s < stages.Count; s++)
            {
                Zone_MusicStage z = stages[s];
                List<Pawn> players = Players(z);
                if (players.Count == 0) continue;
                float standing = Standing(players);
                IntVec3 mid = players[0].Position;
                for (int i = 0; i < all.Count; i++)
                {
                    Pawn p = all[i];
                    if (p == null || p.Dead || !p.Awake() || p.RaceProps == null || !p.RaceProps.Humanlike || players.Contains(p)) continue;
                    bool near = false;
                    for (int k = 0; k < players.Count && !near; k++) near = Hears(players[k].Position, p, map);
                    if (!near) continue;
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(0.012f + 0.002f * Grade(standing), Joy);
                    if (heard != null && now % 1000 < 250 && p.needs != null && p.needs.mood != null)
                    {
                        Thought_Memory m = (Thought_Memory)ThoughtMaker.MakeThought(heard);
                        m.SetForcedStage(Grade(standing));
                        p.needs.mood.thoughts.memories.TryGainMemory(m);
                    }
                }
                // the stage's own voice: one of the players' instruments in turn (round 1291, StageAudio.py), or the
                // shamisen's tunes; while the bar's own musician plays the bar's tunes, only the other instruments join in
                Building_SushiBar bar = BarOf(z);
                bool barTunes = bar != null && bar.MusicNow;
                if (!mc.SoundDue(z)) continue;
                var voices = new List<Pawn>();
                for (int k = 0; k < players.Count; k++) if (Voice(players[k]) != null) voices.Add(players[k]);
                SoundDef sd = null;
                IntVec3 from = mid;
                if (voices.Count > 0 && (barTunes || Rand.Chance(0.75f)))
                {
                    Pawn v = voices.RandomElement();
                    sd = Voice(v); from = v.Position;
                }
                else if (!barTunes) sd = DefDatabase<SoundDef>.GetNamedSilentFail(tunes[Rand.Range(0, tunes.Length)]);
                if (sd != null) sd.PlayOneShot(new TargetInfo(from, map));
            }
        }

        // "Ann on the taiko, Bo on a battered shamisen of their own"
        public static string Lineup(List<Pawn> players)
        {
            var parts = new List<string>();
            for (int i = 0; i < players.Count; i++)
            {
                Thing inst = players[i].CurJob == null ? null : players[i].CurJob.targetB.Thing;
                parts.Add(players[i].LabelShort + " on " + (inst != null ? "the " + inst.LabelNoCount : "a battered shamisen of their own"));
            }
            return string.Join(", ", parts.ToArray());
        }

        // ---- the right-click
        public static FloatMenuOption Option(Zone_MusicStage z, Pawn p)
        {
            if (p == null || !p.IsColonistPlayerControlled || p.Map != z.Map || PlayDef == null) return null;
            if (p.CurJobDef == PlayDef && p.CurJob != null && z.ContainsCell(p.CurJob.targetA.Cell))
            {
                Pawn who = p;
                return new FloatMenuOption("Stop playing", delegate { who.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true); });
            }
            if (!CanPlay(p)) return new FloatMenuOption("Start playing: " + p.LabelShort + " is incapable of art", null);
            Job j = JobOn(z, p, Forced);
            if (j == null) return new FloatMenuOption("Start playing: no free place on " + z.label, null);
            Pawn me = p;
            Thing inst = j.targetB.Thing;
            return new FloatMenuOption("Start playing on " + z.label + (inst != null ? " (" + inst.LabelShortCap + ")" : ""), delegate { me.jobs.TryTakeOrderedJob(j, JobTag.Misc); });
        }

        // ---- the inspect pane
        public static string Inspect(Zone_MusicStage z)
        {
            var sb = new System.Text.StringBuilder();
            Building_SushiBar bar = BarOf(z);
            sb.Append(bar != null ? "The stage of " + bar.Label + "." : "No sushi bar near: colonists play here for themselves.");
            List<Thing> insts = Instruments(z);
            if (insts.Count > 0)
            {
                sb.Append("\nInstruments: ");
                for (int i = 0; i < insts.Count; i++) sb.Append((i > 0 ? ", " : "") + insts[i].LabelNoCount);
            }
            else sb.Append("\nNo instruments: players bring a battered shamisen of their own.");
            List<Pawn> players = Players(z);
            if (players.Count > 0)
            {
                float st = Standing(players);
                sb.Append("\nPlaying now: " + Lineup(players));
                sb.Append(" (" + Words(st) + " performance" + (bar != null ? ", worth up to " + Stars(st).ToString("0.##") + " stars on a diner's review" : "") + ")");
            }
            return sb.ToString();
        }
    }

    // A building that is a stage instrument (StageKit.cs), and how much it lifts the playing.
    public class StageInstrument : DefModExtension
    {
        public float factor = 1f;
        public string doing;        // for the pawn's report: "beating the taiko"
        public string sound;        // its own voice on the stage (a SoundDef), when it has one
    }

    // ---------------------------------------------------------------- playing on a stage
    // target A: the cell to play on; target B: the instrument, if any; job.count: 0 recreation, 1 ordered, 2 the band.
    public class JobDriver_PlayOnStage : JobDriver
    {
        public bool Playing { get { return CurToilIndex >= 1; } }

        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOn(delegate { return MusicStage.StageAt(job.targetA.Cell, pawn.Map) == null; });
            yield return Toils_Goto.GotoCell(TargetIndex.A, PathEndMode.OnCell);
            Toil play = ToilMaker.MakeToil("OS_PlayOnStage");
            play.tickAction = delegate
            {
                Thing inst = job.targetB.Thing;
                if (inst != null && inst.Spawned) pawn.rotationTracker.FaceTarget(inst);
                if (pawn.skills != null) pawn.skills.Learn(SkillDefOf.Artistic, 0.04f);
                if (job.count == MusicStage.Recreation)
                    JoyUtility.JoyTickCheckEnd(pawn, 1, JoyTickFullJoyAction.EndJob, 1f, inst as Building);
                else if (pawn.needs != null && pawn.needs.joy != null)
                    pawn.needs.joy.GainJoy(0.00012f, MusicStage.Joy);
                if (job.count == MusicStage.Band && pawn.IsHashIntervalTick(250))
                {
                    Building_SushiBar bar = MusicStage.BandOf(pawn);
                    if (bar == null || !bar.StageWanted(pawn)) { EndJobWith(JobCondition.Succeeded); return; }
                }
                if (pawn.IsHashIntervalTick(1100) && pawn.Map != null && Rand.Chance(0.35f))
                    MoteMaker.ThrowText(pawn.DrawPos, pawn.Map, Line(inst), new Color(0.85f, 0.75f, 1f), 3f);
            };
            play.handlingFacing = true;
            if (job.count == MusicStage.Recreation)
            {
                play.defaultCompleteMode = ToilCompleteMode.Delay;
                play.defaultDuration = job.def.joyDuration;
            }
            else play.defaultCompleteMode = ToilCompleteMode.Never;
            yield return play;
        }

        static readonly string[] airs = { "A slow air", "A sea shanty", "Something bright", "An old tune", "A lament", "A jig", "A tune from home" };
        static string Line(Thing inst)
        {
            return airs[Rand.Range(0, airs.Length)];
        }

        public override string GetReport()
        {
            Thing inst = job.targetB.Thing;
            StageInstrument ext = inst == null ? null : inst.def.GetModExtension<StageInstrument>();
            if (ext != null && !ext.doing.NullOrEmpty()) return ext.doing + " on the stage.";
            return "playing " + (inst != null ? "the " + inst.LabelNoCount : "a battered shamisen") + " on the stage.";
        }
    }

    // RECREATION: artistic colonists play on a stage now and then for the fun of it.
    public class JoyGiver_PlayOnStage : JoyGiver
    {
        public override Job TryGiveJob(Pawn pawn)
        {
            if (!MusicStage.CanPlay(pawn) || pawn.Map == null) return null;
            SkillRecord art = pawn.skills.GetSkill(SkillDefOf.Artistic);
            if (art.passion == Passion.None && art.Level < 6) return null;
            List<Zone_MusicStage> stages = MusicStage.Stages(pawn.Map);
            if (stages.Count == 0) return null;
            stages.Shuffle();
            for (int i = 0; i < stages.Count; i++)
            {
                Job j = MusicStage.JobOn(stages[i], pawn, MusicStage.Recreation);
                if (j != null) return j;
            }
            return null;
        }
    }

    // ---------------------------------------------------------------- the bar's band
    public partial class Building_SushiBar
    {
        public List<Pawn> band = new List<Pawn>();      // musicians after the first (who is `musician`)
        HashSet<int> bandStepping = new HashSet<int>();
        int bandStepTold = -999999;

        // THE CONCERTGOERS (round 1292, BarParties.Concert): a party that comes for the music on the bar's stage. They are
        // the one kind of diner who expects it: served while the stage plays, the stage's stars count half again for
        // them; served with the stage quiet, they mark the bar down a star and a half.
        public List<int> concertgoers = new List<int>();

        void BandScribe()
        {
            Scribe_Collections.Look(ref band, "osBand", LookMode.Reference);
            Scribe_Collections.Look(ref concertgoers, "osConcertgoers", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && concertgoers == null) concertgoers = new List<int>();
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (band == null) band = new List<Pawn>();
                band.RemoveAll(delegate(Pawn p) { return p == null; });
                if (bandStepping == null) bandStepping = new HashSet<int>();
            }
        }

        public bool InBand(Pawn p) { return p != null && (p == musician || band.Contains(p)); }

        public Zone_MusicStage Stage()
        {
            if (!Spawned) return null;
            List<Zone_MusicStage> all = MusicStage.Stages(Map);
            for (int i = 0; i < all.Count; i++) if (MusicStage.BarOf(all[i]) == this) return all[i];
            return null;
        }

        // the lead plays at the bar's stage: the bar's music is on
        public bool LeadOnStage
        {
            get
            {
                if (musician == null || !Spawned || musician.Map != Map || musician.CurJobDef != MusicStage.PlayDef || musician.CurJob == null) return false;
                Zone_MusicStage z = MusicStage.StageAt(musician.CurJob.targetA.Cell, Map);
                return z != null && MusicStage.BarOf(z) == this && musician.Position == musician.CurJob.targetA.Cell;
            }
        }

        public float StageStanding()
        {
            Zone_MusicStage z = Stage();
            return z == null ? 0f : MusicStage.Standing(MusicStage.Players(z));
        }

        // still wanted on the stage (checked by the job now and then)
        public bool StageWanted(Pawn p)
        {
            if (!InBand(p) || Stage() == null) return false;
            if (p == musician && snapStopped && snapDay == GenDate.DaysPassed) return false;      // A STRING BREAKS: not tonight
            if (HealthAIUtility.ShouldSeekMedicalRest(p)) return false;
            bool food;
            return !BarTables.Needy(p, out food);
        }

        // What a band member should be doing now; null leaves it to the game.
        public Job StageJobFor(Pawn p)
        {
            if (!InBand(p) || MusicStage.PlayDef == null || !Spawned) return null;
            if (p.Dead || p.Downed || p.Drafted || p.InMentalState || !p.Spawned || p.Map != Map) return null;
            if (p == waiter || p == host) return null;
            Zone_MusicStage z = Stage();
            if (z == null) return null;
            if (p == musician && snapStopped && snapDay == GenDate.DaysPassed) return null;
            if (HealthAIUtility.ShouldSeekMedicalRest(p)) return null;
            Job cur = p.CurJob;
            bool food;
            bool needy = BarTables.Needy(p, out food);
            bool atNeed = cur != null && (cur.def == JobDefOf.Ingest || cur.def == JobDefOf.LayDown);
            if (atNeed && (needy || bandStepping.Contains(p.thingIDNumber))) return null;
            if (cur != null && cur.playerForced) return null;
            if (needy)
            {
                Job n = BarTables.NeedJob(p, food);
                if (n != null)
                {
                    bandStepping.Add(p.thingIDNumber);
                    int now = Find.TickManager.TicksGame;
                    if (now - bandStepTold > 2500 || now < bandStepTold)
                    {
                        bandStepTold = now;
                        Messages.Message(p.LabelShort + " steps off the stage to " + (food ? "eat" : "sleep") + ", and will be back.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    return n;
                }
            }
            bandStepping.Remove(p.thingIDNumber);
            if (cur != null && cur.def == MusicStage.PlayDef && cur.count == MusicStage.Band && z.ContainsCell(cur.targetA.Cell)) return cur;
            return MusicStage.JobOn(z, p, MusicStage.Band);
        }

        // every 250 ticks from BarTick: drop the gone, and put back any band member the think tree has not
        public float stageStandingNow;      // not saved: the stage's performance, looked at every 250 ticks
        public int stagePlayersNow;
        void BandTick()
        {
            band.RemoveAll(delegate(Pawn p) { return p == null || p.Dead || p.Destroyed || p.Faction != Faction.OfPlayer; });
            stageStandingNow = 0f; stagePlayersNow = 0;
            Zone_MusicStage z = Stage();
            if (z == null) return;
            List<Pawn> players = MusicStage.Players(z);
            stagePlayersNow = players.Count;
            stageStandingNow = MusicStage.Standing(players);
            var all = new List<Pawn>(band);
            if (musician != null) all.Insert(0, musician);
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (!Fit(p, Map) || p.CurJobDef == MusicStage.PlayDef) continue;
                if (p.CurJob != null && (p.CurJob.playerForced || p.CurJob.def == JobDefOf.Ingest || p.CurJob.def == JobDefOf.LayDown)) continue;
                Job j = StageJobFor(p);
                if (j != null && j != p.CurJob) p.jobs.StartJob(j, JobCondition.InterruptForced, null, true, true);
            }
        }

        void PickMusicians()
        {
            var opts = new List<FloatMenuOption>();
            bool stage = Stage() != null;
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
            {
                Pawn who = p;
                if (who == host || who == apprentice || who == waiter || !CanPlay(who)) continue;
                int art = who.skills.GetSkill(SkillDefOf.Artistic).Level;
                bool on = InBand(who);
                string label = (on ? "Unassign " : "") + who.LabelShort + " (Artistic " + art + ")" + (!on && musician != null && !stage ? ": plays only on a music stage" : "");
                opts.Add(new FloatMenuOption(label, delegate { ToggleMusician(who); }));
            }
            if (musician != null) opts.Add(new FloatMenuOption("Unassign all", delegate
            {
                Pawn[] was = band.ToArray();
                Pawn lead = musician;
                band.Clear(); musician = null;
                EndStage(lead);
                for (int i = 0; i < was.Length; i++) EndStage(was[i]);
            }));
            if (opts.Count == 0) opts.Add(new FloatMenuOption("Nobody here has a passion for art", null));
            Find.WindowStack.Add(new FloatMenu(opts));
        }

        void ToggleMusician(Pawn who)
        {
            if (who == musician)
            {
                musician = band.Count > 0 ? band[0] : null;
                if (band.Count > 0) band.RemoveAt(0);
                EndStage(who);
                return;
            }
            if (band.Remove(who)) { EndStage(who); return; }
            if (musician == null) musician = who;
            else band.Add(who);
        }

        static void EndStage(Pawn p)
        {
            if (p != null && p.Spawned && p.CurJobDef == MusicStage.PlayDef && p.CurJob != null && p.CurJob.count == MusicStage.Band)
                p.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true);
        }

        string MusiciansLabel()
        {
            if (musician == null) return "Pick musicians";
            return "Musicians: " + musician.LabelShort + (band.Count > 0 ? " +" + band.Count : "");
        }

        string StageInspect()
        {
            Zone_MusicStage z = Stage();
            if (z == null) return band.Count > 0 ? "Musicians waiting for a music stage: " + band.Count + "." : null;
            List<Pawn> players = MusicStage.Players(z);
            string off = Offstage();
            if (players.Count == 0) return "Music stage: " + z.label + ", quiet." + off;
            float st = MusicStage.Standing(players);
            return "Music stage: " + MusicStage.Words(st) + " performance (up to +" + MusicStage.Stars(st).ToString("0.##") + " stars on a review): " + MusicStage.Lineup(players) + "." + off;
        }

        // band members who are not on the stage just now, and why
        string Offstage()
        {
            var all = new List<Pawn>(band);
            if (musician != null) all.Insert(0, musician);
            var parts = new List<string>();
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.CurJobDef == MusicStage.PlayDef) continue;
                string why = !p.Spawned || p.Map != Map ? "away" : p.Downed ? "down" : p.Drafted ? "drafted" : !p.Awake() ? "asleep" : p.CurJobDef == JobDefOf.Ingest ? "eating" : p.CurJobDef == JobDefOf.LayDown ? "resting" : "on the way";
                parts.Add(p.LabelShort + " " + why);
            }
            return parts.Count == 0 ? "" : " Off the stage: " + string.Join(", ", parts.ToArray()) + ".";
        }

        // for a diner's review: the stars the stage adds, and the words for it
        float StageStars(Pawn diner, out string why)
        {
            why = "";
            bool came = diner != null && concertgoers.Remove(diner.thingIDNumber);
            if (concertgoers.Count > 60) concertgoers.RemoveRange(0, concertgoers.Count - 60);
            if (stagePlayersNow == 0 || stageStandingNow <= 0f)
            {
                if (!came) return 0f;
                why = ", having come for the music, to a stage with nobody on it";
                return -1.5f;
            }
            float st = stageStandingNow;
            why = (came ? ", having come for the music and got " : ", with ") + MusicStage.Words(st) + " performance on the stage" + (stagePlayersNow > 1 ? " by " + stagePlayersNow + " players" : "");
            return MusicStage.Stars(st) * (came ? 1.5f : 1f);
        }
    }
}
