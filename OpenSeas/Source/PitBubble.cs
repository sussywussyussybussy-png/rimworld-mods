// THE BUBBLE CARP'S BUBBLE (round 1154). The bubble carp of the crystal shallows blows a bubble when it is threatened,
// and it was said never to work. Once, it does: the first shot fired at each bubble carp from range (a ranged weapon)
// is lost in its bubble, "pop!" and a puff of bubbles, and does it no harm; after that the bubble is gone. Melee, and
// anything not from a ranged weapon, is not stopped. Called from FishPawn.PreApplyDamage. Kept per game session, not
// saved. Not tested in the game. C# 5.
// THE CARP HIDES BEHIND ITS BUBBLE (round 1607). The bubble carp was the one fish of the shallows with nothing to do
// while nobody was shooting at it. Now, on the cesspit's own sea by day (6 to 19 o'clock), each 250 ticks from PitHunt:
// a wild bubble carp in the water with an awake colonist within Near cells, in sight, may (HideChance) take fright at
// them and blow its bubble: a clear ball of air with a soap-film rim (PitCarpBubble.png, drawn over it by the map
// component PitCarpBubbles, swelling up and wobbling), "blub", a little run of bloops (OS_Pit_CarpBubbleBlow), and it
// keeps perfectly still inside, hidden, it believes, for HideMin to HideMax ticks. The colonist who frightened it has
// "the carp hid behind its bubble" (OS_PitThought_CarpBubbleHid, +2 for half a day), once a day each. The bubble
// pops (OS_Pit_CarpBubblePop, "pop", a puff) when its time is up, when anyone walks within PopNear of it, or when the
// carp is hurt or moves off; then the carp goes about its business as if nothing had happened. One bubble a carp at a
// time, and a carp that has hidden waits Rest ticks before it hides again. Sounds from
// Source/AudioGen/cloud/PitShoreAudio.py, art from PitArt_ShoreSurface.py. Not saved. ErrorOnce 81237810 to
// 81237812. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas
{
    public static class PitBubble
    {
        public const string Carp = "Fish_Pit_BubbleCarp";
        public const string Hid = "OS_PitThought_CarpBubbleHid", BlowSound = "OS_Pit_CarpBubbleBlow", PopSound = "OS_Pit_CarpBubblePop";
        public const float Near = 5f, HideChance = 0.3f, PopNear = 1.5f;
        public const int HideMin = 700, HideMax = 1500, Rest = 2500;
        static readonly HashSet<int> popped = new HashSet<int>();
        static readonly Dictionary<int, int> seen = new Dictionary<int, int>();        // colonist id -> day they last had it
        static readonly Dictionary<int, int> rested = new Dictionary<int, int>();      // carp id -> tick it may hide again

        // true if the bubble took this shot
        public static bool Takes(FishPawn f, DamageInfo d)
        {
            if (f == null || f.Fish == null || f.Fish.defName != Carp || !f.Spawned || f.Dead) return false;
            PitCarpBubbles shown = f.Map.GetComponent<PitCarpBubbles>();
            bool once = d.Weapon != null && d.Weapon.IsRangedWeapon && !popped.Contains(f.thingIDNumber);
            if (shown != null && shown.Has(f)) shown.Pop(f, !once);                   // whatever hurts it, the bubble it hides in bursts
            if (!once) return false;
            if (popped.Count > 2000) popped.Clear();
            popped.Add(f.thingIDNumber);
            MoteMaker.ThrowText(f.DrawPos, f.Map, "pop!", new Color(0.8f, 0.92f, 1f), 2f);
            for (int i = 0; i < 3; i++) FleckMaker.ThrowDustPuffThick(f.DrawPos, f.Map, 0.7f, new Color(0.82f, 0.94f, 1f, 0.8f));
            return true;
        }

        // every 250 ticks from PitHunt
        public static void Tick(Map map)
        {
            if (map == null || !Cesspit.IsSurface(map)) return;
            int h = GenLocalDate.HourOfDay(map);
            if (h < 6 || h > 18) return;
            PitCarpBubbles shown = map.GetComponent<PitCarpBubbles>();
            if (shown == null) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            int now = Find.TickManager.TicksGame, r;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.InMentalState || f.Fish == null || f.Fish.defName != Carp || f.Faction != null || f.jobs == null) continue;
                if (shown.Has(f) || (rested.TryGetValue(f.thingIDNumber, out r) && now < r) || !f.Position.GetTerrain(map).IsWater) continue;
                Pawn who = null;
                for (int j = 0; j < ours.Count && who == null; j++)
                {
                    Pawn p = ours[j];
                    if (p.Awake() && !p.Downed && p.Position.InHorDistOf(f.Position, Near) && !p.Position.InHorDistOf(f.Position, PopNear + 1f)
                        && GenSight.LineOfSight(p.Position, f.Position, map)) who = p;
                }
                if (who == null || !Rand.Chance(HideChance)) continue;
                Blow(f, who, shown, now);
            }
        }

        static void Blow(FishPawn f, Pawn who, PitCarpBubbles shown, int now)
        {
            int lasts = Rand.RangeInclusive(HideMin, HideMax);
            if (rested.Count > 500) rested.Clear();
            rested[f.thingIDNumber] = now + lasts + Rest;
            shown.Add(f, now + lasts);
            Job still = JobMaker.MakeJob(JobDefOf.Wait);                            // keeping perfectly still, hidden
            still.expiryInterval = lasts;
            f.jobs.StartJob(still, JobCondition.InterruptForced);
            MoteMaker.ThrowText(f.DrawPos, f.Map, "blub", new Color(0.95f, 0.8f, 0.9f), 2.5f);
            SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(BlowSound);
            if (s != null) try { s.PlayOneShot(new TargetInfo(f.Position, f.Map)); } catch { }
            int day = GenDate.DaysPassed, d;
            if (seen.TryGetValue(who.thingIDNumber, out d) && d == day) return;
            seen[who.thingIDNumber] = day;
            if (who.needs != null && who.needs.mood != null) PitThoughts.Give(who, Hid);
        }

        public static void PopFx(Pawn f, Vector3 at, Map map)
        {
            MoteMaker.ThrowText(at, map, "pop", new Color(0.85f, 0.94f, 1f), 1.8f);
            for (int i = 0; i < 3; i++) FleckMaker.ThrowDustPuffThick(at + new Vector3(Rand.Range(-0.3f, 0.3f), 0f, Rand.Range(-0.3f, 0.3f)), map, 0.6f, new Color(0.86f, 0.95f, 1f, 0.7f));
            SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(PopSound);
            if (s != null) try { s.PlayOneShot(new TargetInfo(at.ToIntVec3(), map)); } catch { }
        }
    }

    // The bubbles the carp are hiding in on one map: drawn every frame over each carp while it is on screen, and
    // popped (every PopEvery ticks) when their time is up, when anyone walks into one, or when the carp has gone.
    public class PitCarpBubbles : MapComponent
    {
        class Blown { public Pawn carp; public IntVec3 at; public int born, until; public float wob; }
        public const int PopEvery = 20, Swell = 45;
        readonly List<Blown> up = new List<Blown>();
        static Material mat;
        static bool looked;

        public PitCarpBubbles(Map map) : base(map) { }

        public bool Has(Pawn f)
        {
            for (int i = 0; i < up.Count; i++) if (up[i].carp == f) return true;
            return false;
        }

        public void Add(Pawn f, int until)
        {
            up.Add(new Blown { carp = f, at = f.Position, born = Find.TickManager.TicksGame, until = until, wob = Rand.Range(0f, 10f) });
        }

        public void Pop(Pawn f, bool fx)
        {
            for (int i = up.Count - 1; i >= 0; i--)
            {
                if (up[i].carp != f) continue;
                up.RemoveAt(i);
                if (f.Spawned && f.Map == map)
                {
                    if (fx) PitBubble.PopFx(f, f.DrawPos, map);
                    if (!f.Dead && f.jobs != null && f.CurJobDef == JobDefOf.Wait) f.jobs.EndCurrentJob(JobCondition.InterruptForced);
                }
            }
        }

        public override void MapComponentTick()
        {
            if (up.Count == 0 || Find.TickManager.TicksGame % PopEvery != 0) return;
            try
            {
                int now = Find.TickManager.TicksGame;
                for (int i = up.Count - 1; i >= 0; i--)
                {
                    Blown b = up[i];
                    Pawn f = b.carp;
                    if (f == null || f.Destroyed || !f.Spawned || f.Map != map || f.Dead) { up.RemoveAt(i); continue; }
                    if (now >= b.until || f.Downed || !f.Position.InHorDistOf(b.at, 1.5f) || Touched(f)) Pop(f, true);
                }
            }
            catch (System.Exception e) { up.Clear(); Log.ErrorOnce("[Open Seas] the bubble carp's bubbles: " + e, 81237810); }
        }

        bool Touched(Pawn f)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == f || p.Dead || p is FishPawn || !p.Position.InHorDistOf(f.Position, PitBubble.PopNear)) continue;
                return true;
            }
            return false;
        }

        public override void MapComponentUpdate()
        {
            if (up.Count == 0 || Find.CurrentMap != map) return;
            try
            {
                if (!looked)
                {
                    looked = true;
                    if (ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitCarpBubble", false) != null)
                        mat = MaterialPool.MatFrom("OpenSeas/Cesspit/PitCarpBubble", ShaderDatabase.Transparent);
                }
                if (mat == null) return;
                CellRect view = Find.CameraDriver.CurrentViewRect.ExpandedBy(2);
                int now = Find.TickManager.TicksGame;
                float clock = Time.realtimeSinceStartup;
                float y = AltitudeLayer.PawnState.AltitudeFor();
                for (int i = 0; i < up.Count; i++)
                {
                    Blown b = up[i];
                    Pawn f = b.carp;
                    if (f == null || !f.Spawned || f.Map != map || !view.Contains(f.Position)) continue;
                    float size = 1.2f;
                    if (f.ageTracker != null && f.ageTracker.CurKindLifeStage != null && f.ageTracker.CurKindLifeStage.bodyGraphicData != null)
                        size = Mathf.Max(0.9f, f.ageTracker.CurKindLifeStage.bodyGraphicData.drawSize.x * 1.15f);
                    float grow = Mathf.Clamp01((now - b.born) / (float)Swell);
                    grow = 1f - (1f - grow) * (1f - grow);
                    float w = Mathf.Sin((clock + b.wob) * 3.1f) * 0.05f;
                    Vector3 at = f.DrawPos; at.y = y;
                    Vector3 scale = new Vector3(size * grow * (1f + w), 1f, size * grow * (1f - w));
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, Quaternion.identity, scale), mat, 0);
                }
            }
            catch (System.Exception e) { Log.ErrorOnce("[Open Seas] drawing the bubble carp's bubbles: " + e, 81237811); }
        }
    }
}
