// WHAT COMES FOR THE SCRAPS (cloud bar round, 13 Dec). The pit sushi bar stands at the edge of a sea that goes
// down further than any other, and at closing its host tips the night's scraps into the crystal water. On a night
// when the bar has served at least MinPlates since the last time, with its host on the map and up, there is a chance
// (ComeChance, a little more for each plate past MinPlates, at most ComeMost) that something comes up for them: a
// long dark head under the clear water, far bigger than any boat, rising slowly in front of the bar
// (PitScrapsTaker.png, drawn by this map component, faded in and out), with a deep groan from below (OS_Pit_DeepGroan).
// It looks at the bar a while, takes the scraps and goes down again, and leaves something on the sand at the
// water's edge: a sea pearl, a few pieces of old gold, or a bottle with one of the old divers' notes in it
// (OS_PitBottle, read as any washed-up bottle). Everyone awake within SeeRange who can see the water has
// OS_PitThought_ScrapsTaker ("something came for the scraps", +4 for a day), and if any of them was a guest, word
// goes round and the bar's name rises by a point. On other nights the scraps just go down: a splash and nothing.
// Once a day a bar. Only the pit sushi bar, only on the cesspit's beach. The rising itself is not saved (a reload
// mid-rising loses the picture, never the gift, which is left at the start). Art from
// Source/AudioGen/cloud/PitArt_SushiBar.py (scrapstaker). ErrorOnce 81241001, 81241002. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public class PitScraps : MapComponent
    {
        public const int MinPlates = 3;
        public const float ComeChance = 0.25f, ComePerPlate = 0.02f, ComeMost = 0.6f, SeeRange = 18f, WaterReach = 14f;
        public const string Seen = "OS_PitThought_ScrapsTaker", Groan = "OS_Pit_DeepGroan";
        public const int Rise = 240, Stay = 360, Sink = 300;

        class Rising { public Vector3 at; public int born; public float turn; }
        readonly List<Rising> up = new List<Rising>();
        Dictionary<int, int> lastDay = new Dictionary<int, int>();       // bar id -> the day it last tipped its scraps
        Dictionary<int, int> lastServed = new Dictionary<int, int>();    // bar id -> its plates served at that time
        static Material mat;
        static bool looked;

        public PitScraps(Map map) : base(map) { }

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref lastDay, "osPitScrapsDay", LookMode.Value, LookMode.Value);
            Scribe_Collections.Look(ref lastServed, "osPitScrapsServed", LookMode.Value, LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (lastDay == null) lastDay = new Dictionary<int, int>();
                if (lastServed == null) lastServed = new Dictionary<int, int>();
            }
        }

        public override void MapComponentTick()
        {
            if (Find.TickManager.TicksGame % 250 != 113) return;
            try
            {
                if (up.Count > 0) up.RemoveAll(r => Find.TickManager.TicksGame - r.born > Rise + Stay + Sink);
                if (!PitBar.Unlocked || !Cesspit.IsSurface(map)) return;
                int hour = GenLocalDate.HourOfDay(map), day = GenDate.DaysPassed;
                foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                {
                    if (bar == null || !bar.Spawned || bar.def.defName != PitBar.BarDef || hour != bar.closeHour % 24) continue;
                    int d;
                    if (lastDay.TryGetValue(bar.thingIDNumber, out d) && d == day) continue;
                    lastDay[bar.thingIDNumber] = day;
                    int before;
                    if (!lastServed.TryGetValue(bar.thingIDNumber, out before)) before = Mathf.Max(0, bar.served - MinPlates);
                    lastServed[bar.thingIDNumber] = bar.served;
                    int plates = bar.served - before;
                    Pawn host = bar.host;
                    if (plates < MinPlates || host == null || !host.Spawned || host.Map != map || host.Downed || host.Dead) continue;
                    Tip(bar, host, plates);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] what comes for the pit bar's scraps: " + e, 81241001); }
        }

        void Tip(Building_SushiBar bar, Pawn host, int plates)
        {
            IntVec3 water;
            if (!Water(bar, out water)) return;
            Vector3 at = water.ToVector3Shifted();
            for (int i = 0; i < 3; i++)
                FleckMaker.ThrowDustPuffThick(at + new Vector3(Rand.Range(-0.4f, 0.4f), 0f, Rand.Range(-0.4f, 0.4f)), map, 0.8f, new Color(0.82f, 0.94f, 1f, 0.7f));
            float chance = Mathf.Min(ComeMost, ComeChance + ComePerPlate * (plates - MinPlates));
            if (!Rand.Chance(chance))
            {
                MoteMaker.ThrowText(at, map, "the scraps go down", new Color(0.8f, 0.9f, 1f), 3f);
                return;
            }
            up.Add(new Rising { at = at, born = Find.TickManager.TicksGame, turn = Rand.Range(-25f, 25f) });
            MoteMaker.ThrowText(at, map, "something comes up for them...", new Color(0.75f, 0.85f, 1f), 5f);
            SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(Groan);
            if (s != null) try { s.PlayOneShot(new TargetInfo(water, map)); } catch { }

            // what it leaves on the sand
            Thing gift = null;
            string what;
            float r = Rand.Value;
            ThingDef pearl = DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaPearl"), bottle = DefDatabase<ThingDef>.GetNamedSilentFail(PitBottles.Bottle);
            if (r < 0.45f && pearl != null) { gift = ThingMaker.MakeThing(pearl); what = "a sea pearl, put down as neatly as a tip"; }
            else if (r < 0.75f || bottle == null) { gift = ThingMaker.MakeThing(ThingDefOf.Gold); gift.stackCount = Rand.RangeInclusive(3, 6); what = gift.stackCount + " pieces of old gold, green from the water"; }
            else { gift = ThingMaker.MakeThing(bottle); what = "a bottle with a note in it, from one of the old divers"; }
            IntVec3 sand = Sand(water);
            if (sand.IsValid) GenPlace.TryPlaceThing(gift, sand, map, ThingPlaceMode.Near);
            else GenPlace.TryPlaceThing(gift, bar.InteractionCell, map, ThingPlaceMode.Near);

            // who saw it
            bool guest = false;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || !p.RaceProps.Humanlike || !p.Awake() || p.HostileTo(Faction.OfPlayer)) continue;
                if (!p.Position.InHorDistOf(water, SeeRange) || !GenSight.LineOfSight(p.Position, water, map, true)) continue;
                PitThoughts.Give(p, Seen);
                if (p.Faction != Faction.OfPlayer) guest = true;
            }
            if (guest) bar.reputation = Mathf.Min(100f, bar.reputation + 1f);
            string sign = PitBarSign.Name();
            Messages.Message("At closing " + host.LabelShort + " tipped the night's scraps from " + (sign ?? bar.Label) + " into the crystal water, and something came up for them: a long dark head under the water, bigger than a boat, with one pale eye that looked at the bar a while. It took the scraps and went down, and left " + what + " on the sand." + (guest ? " The guests who saw it will talk of nothing else." : ""),
                new LookTargets(gift.Spawned ? (Thing)gift : bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // the nearest crystal water to the bar, within reach
        bool Water(Building_SushiBar bar, out IntVec3 found)
        {
            found = IntVec3.Invalid;
            float best = 1e9f;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(bar.Position, WaterReach, false))
            {
                if (!c.InBounds(map)) continue;
                TerrainDef t = c.GetTerrain(map);
                if (t == null || !t.IsWater) continue;
                float dd = (c - bar.Position).LengthHorizontalSquared;
                if (CesspitFish.IsCrystal(c, map)) dd -= 4f;                 // the crystal water first
                if (dd < best) { best = dd; found = c; }
            }
            return found.IsValid;
        }

        // dry ground next to the water, where the gift is left
        IntVec3 Sand(IntVec3 water)
        {
            foreach (IntVec3 c in GenRadial.RadialCellsAround(water, 4f, false))
            {
                if (!c.InBounds(map) || !c.Standable(map)) continue;
                TerrainDef t = c.GetTerrain(map);
                if (t != null && !t.IsWater) return c;
            }
            return IntVec3.Invalid;
        }

        public override void MapComponentUpdate()
        {
            if (up.Count == 0 || Find.CurrentMap != map) return;
            try
            {
                if (!looked)
                {
                    looked = true;
                    if (ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitScrapsTaker", false) != null)
                        mat = MaterialPool.MatFrom("OpenSeas/Cesspit/PitScrapsTaker", ShaderDatabase.Transparent);
                }
                if (mat == null) return;
                int now = Find.TickManager.TicksGame;
                float y = AltitudeLayer.Terrain.AltitudeFor() + 0.04f;
                float clock = Time.realtimeSinceStartup;
                for (int i = 0; i < up.Count; i++)
                {
                    Rising r = up[i];
                    int age = now - r.born;
                    float a;
                    if (age < Rise) a = age / (float)Rise;
                    else if (age < Rise + Stay) a = 1f;
                    else a = 1f - (age - Rise - Stay) / (float)Sink;
                    a = Mathf.Clamp01(a);
                    if (a <= 0f) continue;
                    float size = 4.2f + 0.6f * a;                                       // it seems to grow as it comes up
                    float drift = 0.15f * Mathf.Sin(clock * 0.7f + r.turn);
                    Vector3 at = r.at + new Vector3(drift, 0f, -0.4f * (1f - a));
                    Material m = FadedMaterialPool.FadedVersionOf(mat, 0.85f * a);
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(at.x, y, at.z), Quaternion.AngleAxis(r.turn, Vector3.up), new Vector3(size, 1f, size * 0.5f)), m, 0);
                }
            }
            catch (Exception e) { up.Clear(); Log.ErrorOnce("[Open Seas] drawing what comes for the scraps: " + e, 81241002); }
        }
    }
}
