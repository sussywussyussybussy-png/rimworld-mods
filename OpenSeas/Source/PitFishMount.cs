// THE STUFFED FISH DISPLAY (round 1263; the user, 11 Dec: "replace the stuffed coelacanth with a stuffed fish display
// that allows for ANY fish corpse to be mounted. The effects of the board and the strength of them depends on what it
// mounted and what rarity it is", "and have it actually display the fish corpse!"). A dark board with a brass plate
// (OS_PitFishMount, Building_FishMount). Its button lists the fresh fish corpses lying unforbidden within twelve cells
// (any fish that is also an animal: the sea's, other mods', the cesspit's), and the one picked is mounted where it
// lies, as on the trophy board: the corpse itself goes into the board (kept, so it never rots) and its own picture is
// drawn on the board, side on, bigger for a bigger fish (PitFishMountDraw). "Take the fish down" gives it back.
//  - Score(): what it is worth on the wall: 6 + 14 x the square root of its body size, times its rarity (common 1,
//    uncommon 1.6, rare 2.6, epic 4, legendary 7), times 1.35 for any odd look (1.8 for a giant or colossal one),
//    times 1.25 for a fish of the cesspit. Beauty is raised by the score and market value by fifteen silver a point
//    (StatPart_FishMount). A legendary giant tuna is a room's centrepiece; a common guppy is a curiosity.
//  - Uncommon or better, it is admired: a colonist who comes within six cells and can see it gets OS_FishMountAdmired,
//    its stage by the fish's rarity (+1, +2, +4, +6), every Rare tick.
// LEGENDARY ONES GO ON THE TROPHY BOARD (the user, 11 Dec: "legendary fish can ONLY be put on trophy boards and all
// other fish can only be put on stuffed boards. The beauty and stats still depend entirely on what type of fish it
// is"). This board lists no legendary corpse; the trophy board (TrophyBoard.cs) takes only legendary fish, and is now
// scored the same way (FishMounts.Score, with its rarity at 7), raised in beauty and value by the same StatPart,
// admired at +6, and draws its fish's own picture on it (BarMap.DrawTrophies, SushiBar.cs).
// The old stuffed coelacanth is no longer built; those already standing are kept. ErrorOnce 81224486.
// Round 1626: a board deconstructed or destroyed drops its fish first (DeSpawn); before, the corpse went with it.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class Building_FishMount : Building, IThingHolder
    {
        public const string DefName = "OS_PitFishMount", Admired = "OS_FishMountAdmired";
        public const float Reach = 12f, Sees = 6f;
        ThingOwner<Thing> held;
        float score = -1f;

        public Building_FishMount() { held = new ThingOwner<Thing>(this, true, LookMode.Deep); }

        public Corpse Fish { get { return held.Count > 0 ? held[0] as Corpse : null; } }
        public Pawn Inner { get { Corpse c = Fish; return c == null ? null : c.InnerPawn; } }
        public bool Mounted { get { return Inner != null; } }

        public ThingOwner GetDirectlyHeldThings() { return held; }
        public void GetChildHolders(List<IThingHolder> outChildren) { ThingOwnerUtility.AppendThingHoldersFromThings(outChildren, GetDirectlyHeldThings()); }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Deep.Look(ref held, "osMountHeld", this);
            if (held == null) held = new ThingOwner<Thing>(this, true, LookMode.Deep);
            if (Scribe.mode == LoadSaveMode.PostLoadInit) score = -1f;
        }

        public int Grade { get { Hediff_FishGrade g = FishGrade.Of(Inner); return g == null ? FishGrade.Common : g.Grade; } }
        public int Look { get { Hediff_FishGrade g = FishGrade.Of(Inner); return g == null ? FishGrade.Plain : g.look; } }

        public static float Rarity(int grade)
        {
            return grade >= FishGrade.Legendary ? 7f : grade == FishGrade.Epic ? 4f : grade == FishGrade.Rare ? 2.6f : grade == FishGrade.Uncommon ? 1.6f : 1f;
        }

        public float Score
        {
            get
            {
                if (score >= 0f) return score;
                Pawn p = Inner;
                if (p == null) return 0f;
                FishInfo info = FishKinds.OfRace(p.def);
                score = FishMounts.Score(info == null ? null : info.fish, p.BodySize, Grade, Look);
                return score;
            }
        }

        public string FishWords
        {
            get
            {
                Pawn p = Inner;
                if (p == null) return "";
                FishInfo info = FishKinds.OfRace(p.def);
                string name = info != null && info.fish != null ? info.fish.label : p.def.label;
                return FishGrade.Prefix(Grade, Look) + " " + name;
            }
        }

        public override string LabelNoCount { get { return Mounted ? "stuffed " + FishWords : base.LabelNoCount; } }

        static bool IsFish(Corpse c)
        {
            return c != null && c.InnerPawn != null && FishKinds.OfRace(c.InnerPawn.def) != null;
        }

        List<Corpse> Candidates()
        {
            var l = new List<Corpse>();
            if (!Spawned) return l;
            List<Thing> all = Map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            for (int i = 0; i < all.Count; i++)
            {
                Corpse c = all[i] as Corpse;
                if (!IsFish(c) || !c.Spawned || c.IsForbidden(Faction.OfPlayer) || !c.Position.InHorDistOf(Position, Reach)) continue;
                if (c.GetRotStage() != RotStage.Fresh) continue;
                Hediff_FishGrade g = FishGrade.Of(c.InnerPawn);
                if (g != null && g.Grade >= FishGrade.Legendary) continue;        // a legendary one goes on a trophy board
                l.Add(c);
            }
            l.Sort(delegate(Corpse a, Corpse b) { return (a.Position - Position).LengthHorizontalSquared.CompareTo((b.Position - Position).LengthHorizontalSquared); });
            return l;
        }

        void Mount(Corpse c)
        {
            if (c == null || !c.Spawned || Mounted) return;
            c.DeSpawn();
            if (!held.TryAdd(c)) { GenPlace.TryPlaceThing(c, Position, Map, ThingPlaceMode.Near); return; }
            score = -1f;
            DirtyMapMesh(Map);
            FleckMaker.ThrowDustPuff(DrawPos, Map, 1f);
            Messages.Message("Stuffed, varnished and mounted: a " + FishWords + ".", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        void TakeDown()
        {
            Corpse c = Fish;
            if (c == null) return;
            Thing dropped;
            held.TryDrop(c, Position, Map, ThingPlaceMode.Near, out dropped);
            score = -1f;
        }

        // round 1626: a board deconstructed, burnt or broken lets its fish fall rather than taking it into nowhere
        // (uninstalled and carried, the fish stays on the board, inside the packed thing)
        public override void DeSpawn(DestroyMode mode = DestroyMode.Vanish)
        {
            try { if (mode != DestroyMode.Vanish && mode != DestroyMode.WillReplace && Spawned && Mounted) TakeDown(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] taking a fish off a board as it comes down: " + e, 81237901); }
            base.DeSpawn(mode);
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (Faction != Faction.OfPlayer) yield break;
            Texture2D icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitFishMount", false) ?? BaseContent.BadTex;
            if (!Mounted)
            {
                Command_Action mount = new Command_Action();
                mount.defaultLabel = "Mount a fish";
                mount.defaultDesc = "Choose a fresh fish corpse lying unforbidden within " + (int)Reach + " cells to stuff and mount here. The bigger and rarer the fish, the finer the display. A legendary fish belongs on a trophy board instead.";
                mount.icon = icon;
                mount.action = delegate
                {
                    try
                    {
                        List<Corpse> l = Candidates();
                        var opts = new List<FloatMenuOption>();
                        for (int i = 0; i < l.Count && i < 30; i++)
                        {
                            Corpse c = l[i];
                            Hediff_FishGrade g = FishGrade.Of(c.InnerPawn);
                            FishInfo info = FishKinds.OfRace(c.InnerPawn.def);
                            string what = FishGrade.Prefix(g == null ? FishGrade.Common : g.Grade, g == null ? FishGrade.Plain : g.look) + " " + (info != null && info.fish != null ? info.fish.label : c.InnerPawn.def.label);
                            opts.Add(new FloatMenuOption(what, delegate { Mount(c); }, c.InnerPawn.def, null, false, MenuOptionPriority.Default, null, null, 0f, null));
                        }
                        if (opts.Count == 0) opts.Add(new FloatMenuOption("No fresh, unforbidden fish corpse (short of legendary) lies within " + (int)Reach + " cells", null));
                        Find.WindowStack.Add(new FloatMenu(opts));
                    }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] mounting a fish: " + e, 81224486); }
                };
                yield return mount;
            }
            else
            {
                Command_Action down = new Command_Action();
                down.defaultLabel = "Take the fish down";
                down.defaultDesc = "Take the " + FishWords + " off the board and set it down, to make room for another.";
                down.icon = icon;
                down.action = delegate { TakeDown(); };
                yield return down;
            }
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            string mine = Mounted ? "Mounted: a " + FishWords + " (beauty +" + Mathf.RoundToInt(Score) + ")." : "Empty: a fresh fish corpse can be mounted here.";
            return s.NullOrEmpty() ? mine : s + "\n" + mine;
        }

        public override void TickRare()
        {
            base.TickRare();
            if (Spawned && Mounted) FishMounts.Admire(this, Grade);
        }
    }

    public static class FishMounts
    {
        // what a mounted fish is worth on the wall, in beauty
        public static float Score(ThingDef fish, float bodySize, int grade, int look)
        {
            float s = 6f + 14f * Mathf.Sqrt(Mathf.Max(0.02f, bodySize));
            s *= Building_FishMount.Rarity(grade);
            if (look == FishGrade.Giant || look == FishGrade.Colossal) s *= 1.8f;
            else if (look != FishGrade.Plain) s *= 1.35f;
            if (fish != null && CesspitFish.IsPitFish(fish)) s *= 1.25f;
            return s;
        }

        // uncommon or better: those who come near and see it admire it, more for a rarer fish
        public static void Admire(Thing board, int grade)
        {
            try
            {
                if (grade < FishGrade.Uncommon) return;
                ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(Building_FishMount.Admired);
                if (t == null) return;
                int stage = Mathf.Clamp(grade - FishGrade.Uncommon, 0, t.stages.Count - 1);
                Map map = board.Map;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.needs == null || p.needs.mood == null || p.Downed || !p.Position.InHorDistOf(board.Position, Building_FishMount.Sees)) continue;
                    if (!GenSight.LineOfSight(p.Position, board.Position, map, true)) continue;
                    Thought_Memory old = p.needs.mood.thoughts.memories.GetFirstMemoryOfDef(t);
                    if (old != null && old.CurStageIndex >= stage) continue;
                    if (old != null) p.needs.mood.thoughts.memories.RemoveMemory(old);
                    Thought_Memory m = (Thought_Memory)ThoughtMaker.MakeThought(t);
                    m.SetForcedStage(stage);
                    p.needs.mood.thoughts.memories.TryGainMemory(m);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] admiring a mounted fish: " + e, 81237052); }
        }

        // a fish kind's own side-on picture
        public static Material Side(PawnKindDef kind)
        {
            if (kind == null || kind.lifeStages == null || kind.lifeStages.Count == 0) return null;
            PawnKindLifeStage ls = kind.lifeStages[kind.lifeStages.Count - 1];
            if (ls == null || ls.bodyGraphicData == null || ls.bodyGraphicData.Graphic == null) return null;
            return ls.bodyGraphicData.Graphic.MatAt(Rot4.East);
        }

        // draw it `width` cells across, from a picture the creature fills `share` of
        public static void Draw(Material mat, Vector3 at, float y, float width, float share)
        {
            float side = width / Mathf.Max(0.2f, share);
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y, at.z), Quaternion.identity, new Vector3(side, 1f, side)), mat, 0);
        }
    }

    // beauty and value by what hangs on the board
    public class StatPart_FishMount : StatPart
    {
        public float perPoint = 1f;

        public override void TransformValue(StatRequest req, ref float val)
        {
            float sc = Of(req.Thing);
            if (sc > 0f) val += sc * perPoint;
        }

        public override string ExplanationPart(StatRequest req)
        {
            float sc = Of(req.Thing);
            if (sc <= 0f) return null;
            return "Mounted fish: +" + (sc * perPoint).ToString("0");
        }

        static float Of(Thing t)
        {
            Building_FishMount m = t as Building_FishMount;
            if (m != null) return m.Mounted ? m.Score : 0f;
            Building_TrophyBoard b = t as Building_TrophyBoard;
            return b != null && b.Mounted ? b.Score : 0f;
        }
    }

    [StaticConstructorOnStartup]
    public static class PitFishMountSetup
    {
        static PitFishMountSetup()
        {
            try
            {
                Add(StatDefOf.Beauty, 1f);
                Add(StatDefOf.MarketValue, 15f);
            }
            catch (Exception e) { Log.Error("[Open Seas] the stuffed fish display's stats: " + e); }
        }

        static void Add(StatDef s, float per)
        {
            if (s.parts == null) s.parts = new List<StatPart>();
            var part = new StatPart_FishMount();
            part.parentStat = s;
            part.perPoint = per;
            s.parts.Add(part);
        }
    }

    // the mounted fish drawn on its board, from its own picture, side on
    public class PitFishMountDraw : MapComponent
    {
        static ThingDef def;
        static bool looked;

        public PitFishMountDraw(Map map) : base(map) { }

        public override void MapComponentUpdate()
        {
            if (Find.CurrentMap != map || WorldRendererUtility.WorldRendered) return;
            if (!looked) { looked = true; def = DefDatabase<ThingDef>.GetNamedSilentFail(Building_FishMount.DefName); }
            if (def == null) return;
            List<Thing> boards = map.listerThings.ThingsOfDef(def);
            if (boards.Count == 0) return;
            CellRect view = Find.CameraDriver.CurrentViewRect.ExpandedBy(2);
            float y = AltitudeLayer.BuildingOnTop.AltitudeFor() + 0.01f;
            for (int i = 0; i < boards.Count; i++)
            {
                Building_FishMount b = boards[i] as Building_FishMount;
                if (b == null || !b.Spawned || !view.Contains(b.Position) || b.Position.Fogged(map)) continue;
                try { Draw(b, y); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing a mounted fish: " + e, 81237053); }
            }
        }

        static void Draw(Building_FishMount b, float y)
        {
            Pawn p = b.Inner;
            if (p == null) return;
            Material mat = null;
            PawnKindLifeStage ls = p.ageTracker != null ? p.ageTracker.CurKindLifeStage : null;
            if (ls != null && ls.bodyGraphicData != null && ls.bodyGraphicData.Graphic != null) mat = ls.bodyGraphicData.Graphic.MatAt(Rot4.East);
            if (mat == null) mat = FishMounts.Side(p.kindDef);
            if (mat == null) return;
            FishInfo info = FishKinds.OfRace(p.def);
            float share = FishFill.Share(info != null && info.fish != null ? info.fish.defName : null);
            float want = Mathf.Lerp(0.8f, 1.5f, Mathf.Clamp01(p.BodySize / 2f));      // how wide the fish is across the board
            Vector3 at = b.DrawPos;
            at.z += 0.05f;
            FishMounts.Draw(mat, at, y, want, share);
        }
    }
}
