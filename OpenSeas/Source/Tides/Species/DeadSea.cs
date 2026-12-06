// The Dead Sea (replaces "the Wrong Shore"). Not a creature: a condition of the water itself, on ANY map with water
// (sea, lake, river, marsh). For one and a half to three days all water on the map is black and it whispers. Anyone
// (colonist, visitor, raider, animal) standing in water is taken by "the hands": a hediff that grows every second
// they stay in water and fades slowly out of it, slowing them, crushing them (real injuries), and finally killing
// them. Pale drowned hands are drawn gripping the pawn, more of them as it grows. Whatever dies in the water is
// dragged down and deleted (a letter for the colony's own). The source is a "drowned mouth" in the deepest water:
// studiable (Advanced knowledge, Ultimate entry) and destroyable, which ends the condition early; it is in the water,
// so whoever goes to it is taken too, and hurting it makes the hands grip harder.
//
// Cost: the water is drawn by one section layer (built once when the condition starts or the terrain changes; one
// quad per water cell, nothing per frame but a texture scroll); the hands are drawn only for pawns that have them.
// Every second the condition scans PAWNS (and corpses), never cells.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas.Tides.Species
{
    // ------------------------------------------------------------------ the condition
    public class DeadSeaCondition : GameCondition
    {
        public Thing mouth;
        public bool ended;                      // the mouth was destroyed: the manager ends it on its next tick

        // Not saved: rebuilt by the next scan.
        readonly List<Pawn> gripped = new List<Pawn>();
        readonly Dictionary<int, int> warned = new Dictionary<int, int>();
        readonly List<Corpse> sinking = new List<Corpse>();
        readonly List<int> sinkingSince = new List<int>();
        Sustainer whispers;
        bool layerBuilt;
        int nextWords;

        public override bool Expired { get { return ended || base.Expired; } }

        public override void Init()
        {
            base.Init();
            Map map = SingleMap;
            if (map == null) return;
            DeadSea.Regenerate(map);
            layerBuilt = true;
            TideKit.PlayOnCamera("OS_Tide_DeadSea_Onset", map);
            TideKit.Shake(map, 2f);
        }

        public override void End()
        {
            Map map = SingleMap;
            if (whispers != null && !whispers.Ended) whispers.End();
            whispers = null;
            if (mouth != null && mouth.Spawned) { if (mouth.Position.ShouldSpawnMotesAt(mouth.Map)) FleckMaker.WaterSplash(mouth.DrawPos, mouth.Map, 4f, 6f); mouth.Destroy(DestroyMode.Vanish); }
            base.End();
            if (map != null)
            {
                DeadSea.Regenerate(map);
                TideKit.PlayOnCamera("OS_Tide_DeadSea_Clear", map);
            }
        }

        public override void GameConditionTick()
        {
            base.GameConditionTick();
            Map map = SingleMap;
            if (map == null) return;
            if (!layerBuilt) { layerBuilt = true; DeadSea.Regenerate(map); }      // after a load
            if (Find.CurrentMap == map)
            {
                if (whispers == null || whispers.Ended)
                {
                    SoundDef d = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Tide_DeadSea_Whispers");
                    if (d != null) whispers = d.TrySpawnSustainer(SoundInfo.OnCamera(MaintenanceType.PerTick));
                }
                if (whispers != null && !whispers.Ended) whispers.Maintain();
            }
            int tick = Find.TickManager.TicksGame;
            if (tick % 60 == 37) Scan(map, tick);
            if (tick >= nextWords) { nextWords = tick + Rand.Range(500, 1300); Words(map); }
        }

        // Once a second: every pawn in water is held a little harder; the dead in the water go under.
        void Scan(Map map, int tick)
        {
            HediffDef hands = DeadSea.Hands;
            gripped.Clear();
            List<Pawn> pawns = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            foreach (Pawn p in pawns)
            {
                if (p.Dead || !p.Spawned || !DeadSea.Affects(p)) continue;
                Hediff h = hands == null ? null : p.health.hediffSet.GetFirstHediffOfDef(hands, false);
                bool inWater = DeadSea.InBlackWater(p.Position, map);
                if (inWater && hands != null)
                {
                    float before = h != null ? h.Severity : 0f;
                    float rate = TideKit.IsDeep(p.Position, map) ? 0.026f : 0.018f;
                    if (p.Downed) rate *= 1.5f;
                    HealthUtility.AdjustSeverity(p, hands, rate);
                    if (h == null) h = p.health.hediffSet.GetFirstHediffOfDef(hands, false);
                    float now = h != null ? h.Severity : 0f;
                    if (before < 0.05f && now >= 0.05f) FirstGrip(p, tick);
                    // The grip crushes: real injuries, more as it grows.
                    if (h != null && now >= 0.3f && Rand.Chance(0.35f) && !p.Dead)
                        p.TakeDamage(new DamageInfo(DamageDefOf.Crush, Mathf.Max(1f, Mathf.Round(1f + now * 4f)), 1f, -1f, mouth));
                    if (p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike) TideKit.Sanity(p, -0.004f);
                }
                else if (p.IsColonist && TideKit.CanHear(p) && TideKit.ByWater(p.Position, map, 3))
                {
                    TideKit.Sanity(p, -0.00015f);   // softened by the lead
                    if (Rand.Chance(0.02f)) TideKit.Thought(p, "OS_Tide_DeadSea_HeardWhispers");
                }
                if (!p.Dead && h != null && h.Severity > 0.02f) gripped.Add(p);
            }
            // Aboard a ship (its deck is a map of its own): afloat on the black water, with only planks between them
            // and the whispering. The hands cannot reach them there, but they hear it more than anyone on the shore.
            List<Map> decks = null;
            try { decks = OpenSeas.Decks.MapsOver(map); } catch (Exception) { }
            if (decks != null)
                foreach (Map deck in decks)
                {
                    if (deck == map) continue;
                    foreach (Pawn p in new List<Pawn>(deck.mapPawns.AllPawnsSpawned))
                    {
                        if (p.Dead || !p.IsColonist || !TideKit.CanHear(p)) continue;
                        TideKit.Sanity(p, -0.0004f);
                        if (Rand.Chance(0.03f)) TideKit.Thought(p, "OS_Tide_DeadSea_HeardWhispers");
                    }
                }
            SinkTheDead(map, tick);
        }

        void FirstGrip(Pawn p, int tick)
        {
            TideKit.Play("OS_Tide_DeadSea_Grip", p);
            if (p.Position.ShouldSpawnMotesAt(p.Map)) FleckMaker.WaterSplash(p.DrawPos, p.Map, 1.6f, 2f);
            if (p.RaceProps.Humanlike) TideKit.Thought(p, "OS_Tide_DeadSea_Gripped");
            int last;
            if ((p.Faction == Faction.OfPlayer || p.IsPrisonerOfColony || p.IsSlaveOfColony) && (!warned.TryGetValue(p.thingIDNumber, out last) || tick - last > 15000))
            {
                warned[p.thingIDNumber] = tick;
                Messages.Message("Hands have taken hold of " + p.LabelShort + " in the black water. Get them out.", new LookTargets(p), MessageTypeDefOf.ThreatBig, false);
            }
        }

        // Anything dead in the water is dragged down after a moment, and is gone.
        void SinkTheDead(Map map, int tick)
        {
            foreach (Thing t in map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse))
            {
                Corpse c = t as Corpse;
                if (c == null || !c.Spawned || !DeadSea.InBlackWater(c.Position, map) || sinking.Contains(c)) continue;
                if (c.InnerPawn != null && c.InnerPawn.TryGetComp<TideEntity>() != null) continue;
                sinking.Add(c);
                sinkingSince.Add(tick);
                if (c.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(c.DrawPos, map, 2f, 3f);
            }
            for (int i = sinking.Count - 1; i >= 0; i--)
            {
                Corpse c = sinking[i];
                bool stillThere = c != null && !c.Destroyed && c.Spawned && c.Map == map && DeadSea.InBlackWater(c.Position, map);
                if (stillThere && tick - sinkingSince[i] < 150) continue;
                sinking.RemoveAt(i);
                sinkingSince.RemoveAt(i);
                if (!stillThere) continue;
                Pawn who = c.InnerPawn;
                TideKit.Play("OS_Tide_DeadSea_Under", c.Position, map);
                string text = who == null ? null : who.LabelShortCap + " was dragged down into the black water. The hands did not let go of the body, and nothing came back up.";
                TideKit.PullUnder(c, text);
            }
        }

        // Words in the water near the living.
        void Words(Map map)
        {
            if (Find.CurrentMap != map) return;
            List<Pawn> cols = TideKit.Colonists(map);
            if (cols.Count == 0) return;
            Pawn p = cols.RandomElement();
            IntVec3 w = TideKit.NearestWater(map, p.Position, 10);
            if (!w.IsValid || !w.ShouldSpawnMotesAt(map)) return;
            string[] words = { "come down", "it's warm down here", "stay", "we kept your place", "lower", "you can rest", "...", "we have your name", "don't struggle", "closer" };
            MoteMaker.ThrowText(w.ToVector3Shifted(), map, words[Rand.Range(0, words.Length)], new Color(0.55f, 0.6f, 0.68f), 3.5f);
        }

        // ------------------------------------------------------------------ the hands, drawn on the pawn
        public override void GameConditionDraw(Map map)
        {
            base.GameConditionDraw(map);
            if (map != SingleMap || gripped.Count == 0) return;
            HediffDef hands = DeadSea.Hands;
            float t = Time.realtimeSinceStartup;
            for (int i = 0; i < gripped.Count; i++)
            {
                Pawn p = gripped[i];
                if (p == null || p.Dead || !p.Spawned || p.Map != map || hands == null) continue;
                Hediff h = p.health.hediffSet.GetFirstHediffOfDef(hands, false);
                if (h == null) continue;
                DeadSea.DrawHands(p, h.Severity, t);
            }
        }

        public override string TooltipString
        {
            get
            {
                string s = base.TooltipString;
                if (mouth != null && mouth.Spawned) s += "\n\nThe source is a drowned mouth in the deepest water. Destroying it ends this.";
                return s;
            }
        }

        public override void ExposeData()
        {
            if (Scribe.mode == LoadSaveMode.Saving && mouth != null && mouth.Destroyed) { if (conditionCauser == mouth) conditionCauser = null; mouth = null; }
            base.ExposeData();
            Scribe_References.Look(ref mouth, "mouth");
            Scribe_Values.Look(ref ended, "ended");
        }
    }

    // ------------------------------------------------------------------ the source
    public class DeadSeaMouth : Building
    {
        int nextRipple;

        protected override void Tick()
        {
            base.Tick();
            if (!Spawned) return;
            int now = Find.TickManager.TicksGame;
            if (now >= nextRipple)
            {
                nextRipple = now + Rand.Range(90, 200);
                if (Position.ShouldSpawnMotesAt(Map)) FleckMaker.Static(DrawPos + new Vector3(Rand.Range(-1.2f, 1.2f), 0f, Rand.Range(-1.2f, 1.2f)), Map, FleckDefOf.WaterRipple, Rand.Range(1.5f, 3f));
            }
            if (now >= nextSpit) Spit(now);
            // It is as wide as a rowing boat: the whole of it can be struck (BigBody.cs), and whoever stands in it is bitten.
            if (cells.Count == 0) { cellMap = Map; BigBody.Enter(this, Map, Position, 2.6f, 2.6f, 0f, 0f, cells); }
            if (now % 60 == thingIDNumber % 60)
                foreach (Pawn p in new List<Pawn>(Map.mapPawns.AllPawnsSpawned))
                {
                    if (p.Dead || !p.Position.InHorDistOf(Position, 1.9f) || !DeadSea.Affects(p)) continue;
                    if (DeadSea.Hands != null) HealthUtility.AdjustSeverity(p, DeadSea.Hands, 0.1f);
                    p.TakeDamage(new DamageInfo(DamageDefOf.Bite, Rand.Range(6f, 11f), 0.3f, -1f, this));
                }
        }

        // It fights back: arcs of black tar at whoever hurt it (first) or anyone close (within 30 tiles).
        int nextSpit, angryUntil;
        Thing attacker;
        static ThingDef tarDef;

        void Spit(int now)
        {
            bool angry = now < angryUntil;
            nextSpit = now + (angry ? Rand.Range(90, 150) : Rand.Range(200, 320));
            if (tarDef == null) tarDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Tide_DeadSea_TarSpit");
            if (tarDef == null) return;
            Thing target = null;
            if (angry && attacker != null && attacker.Spawned && attacker.Map == Map && attacker.Position.InHorDistOf(Position, 45f) && !(attacker is Pawn && ((Pawn)attacker).Dead)) target = attacker;
            if (target == null)
            {
                float best = 30f * 30f;
                foreach (Pawn p in Map.mapPawns.AllPawnsSpawned)
                {
                    if (p.Dead || p.Downed || !DeadSea.Affects(p) || p.Position.Fogged(Map)) continue;
                    if (p.Faction != Faction.OfPlayer && !p.HostileTo(Faction.OfPlayer) && !angry) continue;
                    float d = (p.Position - Position).LengthHorizontalSquared;
                    if (d < best) { best = d; target = p; }
                }
            }
            if (target == null) return;
            int shots = angry ? Rand.RangeInclusive(1, 2) : 1;
            for (int i = 0; i < shots; i++)
            {
                IntVec3 aim = target.Position + new IntVec3(Rand.RangeInclusive(-1, 1), 0, Rand.RangeInclusive(-1, 1));
                if (!aim.InBounds(Map)) aim = target.Position;
                Projectile proj = (Projectile)GenSpawn.Spawn(tarDef, Position, Map);
                proj.Launch(this, DrawPos, new LocalTargetInfo(aim), new LocalTargetInfo(target), ProjectileHitFlags.IntendedTarget, false, null, null);
            }
            TideKit.Play("OS_Tide_DeadSea_Grip", this);
        }

        // Hurting it makes every hand in the water grip harder.
        public override void PostApplyDamage(DamageInfo dinfo, float totalDamageDealt)
        {
            base.PostApplyDamage(dinfo, totalDamageDealt);
            if (dinfo.Instigator != null && dinfo.Instigator != this) { attacker = dinfo.Instigator; angryUntil = Find.TickManager.TicksGame + 2500; }
            if (!Spawned || DeadSea.Hands == null || totalDamageDealt <= 0f) return;
            foreach (Pawn p in new List<Pawn>(Map.mapPawns.AllPawnsSpawned))
                if (!p.Dead && DeadSea.Affects(p) && DeadSea.InBlackWater(p.Position, Map) && p.Position.InHorDistOf(Position, 14f))
                    HealthUtility.AdjustSeverity(p, DeadSea.Hands, 0.04f);
            if (Rand.Chance(0.3f)) TideKit.Play("OS_Tide_DeadSea_Grip", this);
        }

        public override void Notify_Studied(Pawn studier, float amount, KnowledgeCategoryDef category)
        {
            base.Notify_Studied(studier, amount, category);
            if (studier == null) return;
            TideKit.Sanity(studier, -0.03f);
            if (DeadSea.Hands != null && studier.Spawned && DeadSea.InBlackWater(studier.Position, studier.Map)) HealthUtility.AdjustSeverity(studier, DeadSea.Hands, 0.08f);
            if (studier.Spawned) TideKit.Say(studier, "(something below takes the pen)", false, new Color(0.55f, 0.6f, 0.68f));
        }

        readonly List<IntVec3> cells = new List<IntVec3>();
        Map cellMap;

        public override void DeSpawn(DestroyMode mode = DestroyMode.Vanish)
        {
            BigBody.Leave(this, cellMap, cells);
            base.DeSpawn(mode);
        }

        public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
        {
            Map map = MapHeld;
            base.Destroy(mode);
            if (mode == DestroyMode.Vanish || map == null) return;
            DeadSeaCondition c = DeadSea.ConditionOn(map);
            if (c == null || c.ended) return;
            c.ended = true;
            c.suppressEndMessage = true;
            Find.LetterStack.ReceiveLetter("The mouth has closed", "The drowned mouth has been destroyed. The black is draining out of the water like ink out of cloth, and the whispering has stopped mid-word.\n\nThe hands still on anyone will loosen over the next hours.", LetterDefOf.PositiveEvent, new LookTargets(Position, map));
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            DeadSeaCondition c = Spawned ? DeadSea.ConditionOn(Map) : null;
            if (c != null && !c.Permanent)
            {
                string left = "The water stays black for " + (c.TicksLeft / 2500f).ToString("0") + " more hours, unless this is destroyed.";
                s = s.NullOrEmpty() ? left : s + "\n" + left;
            }
            return s;
        }
    }

    // The mouth's tar: a blunt splash that gums whoever it lands on (slower, clumsier), leaves black tar on the
    // ground, and in the black water makes the hands grip harder.
    public class DeadSeaTarSpit : Projectile
    {
        protected override void Impact(Thing hitThing, bool blockedByShield = false)
        {
            Map map = Map;
            IntVec3 c = Position;
            base.Impact(hitThing, blockedByShield);
            if (map == null || !c.InBounds(map)) return;
            HediffDef tarred = DefDatabase<HediffDef>.GetNamedSilentFail("OS_Tide_DeadSea_Tarred");
            ThingDef filth = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Tide_DeadSea_Tar");
            foreach (Thing t in GenRadial.RadialDistinctThingsAround(c, map, 1.9f, true))
            {
                Pawn p = t as Pawn;
                if (p == null || p.Dead || !DeadSea.Affects(p)) continue;
                p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(5f, 9f), 0f, -1f, launcher));
                if (p.Dead) continue;
                if (tarred != null) HealthUtility.AdjustSeverity(p, tarred, 0.3f);
                if (DeadSea.Hands != null && p.Spawned && DeadSea.InBlackWater(p.Position, map)) HealthUtility.AdjustSeverity(p, DeadSea.Hands, 0.08f);
            }
            if (filth != null)
                for (int i = 0; i < 4; i++)
                {
                    IntVec3 f = c + GenRadial.RadialPattern[Rand.Range(0, 9)];
                    if (f.InBounds(map) && !map.terrainGrid.TerrainAt(f).IsWater) FilthMaker.TryMakeFilth(f, map, filth, 1, FilthSourceFlags.None, true);
                }
            if (c.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(c.ToVector3Shifted(), map, 2.5f, 4f);
            TideKit.Play("OS_Tide_DeadSea_Grip", c, map);
        }
    }

    // ------------------------------------------------------------------ the black water
    public class DeadSeaWaterLayer : SectionLayer
    {
        static Material mat;

        public DeadSeaWaterLayer(Section section) : base(section) { relevantChangeTypes = (ulong)MapMeshFlagDefOf.Terrain; }

        public override void DrawLayer()
        {
            Map map = Map;
            if (map == null || !DeadSea.ActiveOnCached(map)) return;
            Material m = Mat;
            float t = Time.realtimeSinceStartup;
            m.mainTextureOffset = new Vector2(t * 0.0035f, Mathf.Sin(t * 0.05f) * 0.02f);
            base.DrawLayer();
        }

        public override void Regenerate()
        {
            ClearSubMeshes(MeshParts.All);
            Map map = Map;
            if (map == null || !DeadSea.ActiveOn(map)) return;
            LayerSubMesh sm = GetSubMesh(Mat);
            float y = AltitudeLayer.TerrainScatter.AltitudeFor() + 0.0040f;      // over the water and the swell layers
            foreach (IntVec3 c in section.CellRect)
            {
                if (!DeadSea.Water(c, map)) continue;
                int i = sm.verts.Count;
                Vert(sm, map, c.x, c.z, y);
                Vert(sm, map, c.x + 1, c.z, y);
                Vert(sm, map, c.x + 1, c.z + 1, y);
                Vert(sm, map, c.x, c.z + 1, y);
                sm.tris.Add(i); sm.tris.Add(i + 2); sm.tris.Add(i + 1);
                sm.tris.Add(i); sm.tris.Add(i + 3); sm.tris.Add(i + 2);
            }
            FinalizeMesh(MeshParts.All);
        }

        // Corner alpha from the four cells that share it: soft at the bank, opaque black in open water.
        static void Vert(LayerSubMesh sm, Map map, int x, int z, float y)
        {
            int n = 0;
            if (DeadSea.Water(new IntVec3(x - 1, 0, z - 1), map)) n++;
            if (DeadSea.Water(new IntVec3(x, 0, z - 1), map)) n++;
            if (DeadSea.Water(new IntVec3(x - 1, 0, z), map)) n++;
            if (DeadSea.Water(new IntVec3(x, 0, z), map)) n++;
            float a = n == 4 ? 0.88f : 0.25f + 0.15f * n;
            sm.verts.Add(new Vector3(x, y, z));
            sm.colors.Add(new Color32(255, 255, 255, (byte)(a * 255f)));
            sm.uvs.Add(new Vector3(x / 9f, z / 9f, 0f));
        }

        static Material Mat
        {
            get
            {
                if (mat != null) return mat;
                // An oily, almost black surface: blurred noise in near-black with a faint cold sheen, tiled.
                const int S = 64;
                var rnd = new System.Random(4471);
                float[] v = new float[S * S];
                for (int i = 0; i < v.Length; i++) v[i] = (float)rnd.NextDouble();
                for (int pass = 0; pass < 3; pass++)
                {
                    float[] b = new float[v.Length];
                    for (int yy = 0; yy < S; yy++)
                        for (int xx = 0; xx < S; xx++)
                        {
                            float sum = 0f;
                            for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) sum += v[((yy + dy) & (S - 1)) * S + ((xx + dx) & (S - 1))];
                            b[yy * S + xx] = sum / 9f;
                        }
                    v = b;
                }
                float lo = 1f, hi = 0f;
                foreach (float f in v) { if (f < lo) lo = f; if (f > hi) hi = f; }
                var px = new Color32[S * S];
                for (int i = 0; i < px.Length; i++)
                {
                    float k = (v[i] - lo) / Mathf.Max(0.0001f, hi - lo);
                    float sheen = Mathf.Pow(k, 6f) * 0.22f;          // rare oily highlights
                    px[i] = new Color32((byte)(6 + sheen * 120f), (byte)(7 + sheen * 130f), (byte)(10 + sheen * 150f), 255);
                }
                var tex = new Texture2D(S, S, TextureFormat.RGBA32, false);
                tex.wrapMode = TextureWrapMode.Repeat;
                tex.filterMode = FilterMode.Bilinear;
                tex.SetPixels32(px);
                tex.Apply(false, false);
                mat = new Material(ShaderDatabase.TransparentPostLight);
                mat.mainTexture = tex;
                mat.renderQueue = 2512;
                return mat;
            }
        }
    }

    // ------------------------------------------------------------------ shared helpers, the incident, the dev summon
    public static class DeadSea
    {
        public const string ConditionDefName = "OS_Tide_DeadSea", MouthDefName = "OS_Tide_DeadSeaMouth", HandsDefName = "OS_Tide_DeadSea_Hands";
        static GameConditionDef conditionDef;
        static HediffDef hands;
        static bool looked;

        public static GameConditionDef ConditionDef { get { Look(); return conditionDef; } }
        public static HediffDef Hands { get { Look(); return hands; } }
        static void Look()
        {
            if (looked) return;
            looked = true;
            conditionDef = DefDatabase<GameConditionDef>.GetNamedSilentFail(ConditionDefName);
            hands = DefDatabase<HediffDef>.GetNamedSilentFail(HandsDefName);
        }

        public static DeadSeaCondition ConditionOn(Map map)
        {
            if (map == null || map.gameConditionManager == null || ConditionDef == null) return null;
            return map.gameConditionManager.GetActiveCondition(ConditionDef) as DeadSeaCondition;
        }
        public static bool ActiveOn(Map map) { DeadSeaCondition c = ConditionOn(map); return c != null && !c.ended; }

        static int cacheFrame = -1, cacheMap = -1;
        static bool cacheActive;
        public static bool ActiveOnCached(Map map)
        {
            int f = Time.frameCount;
            if (f != cacheFrame || map.uniqueID != cacheMap) { cacheFrame = f; cacheMap = map.uniqueID; cacheActive = ActiveOn(map); }
            return cacheActive;
        }

        public static void Regenerate(Map map)
        {
            if (map == null || map.mapDrawer == null) return;
            cacheFrame = -1;
            try { map.mapDrawer.RegenerateLayerNow(typeof(DeadSeaWaterLayer)); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Dead Sea layer: " + e, 81229001); }
        }

        public static bool Water(IntVec3 c, Map map)
        {
            if (!c.InBounds(map)) return false;
            TerrainDef t = map.terrainGrid.TerrainAt(c);
            return t != null && t.IsWater;
        }

        // In the water and not on a dock or a deck standing over it.
        public static bool InBlackWater(IntVec3 c, Map map)
        {
            if (!Water(c, map)) return false;
            Building e = c.GetEdifice(map);
            return e == null || e.def.passability == Traversability.Impassable || e is DeadSeaMouth;
        }

        // Flesh that stands in water: colonists, visitors, raiders, animals. Not the sea's own, not machines, not fliers.
        public static bool Affects(Pawn p)
        {
            if (p == null || p.RaceProps == null || !p.RaceProps.IsFlesh || p.health == null) return false;
            if (p.Flying || Mover.IsVehicle(p) || LeviathanSea.IsPart(p) || p.TryGetComp<TideEntity>() != null) return false;
            return true;
        }

        // ------------------------------------------------------------------ drawing the hands
        static Material[,] handMats;
        public static void DrawHands(Pawn p, float severity, float time)
        {
            if (handMats == null)
            {
                handMats = new Material[3, 4];
                for (int s = 0; s < 3; s++)
                    for (int a = 0; a < 4; a++)
                        handMats[s, a] = MaterialPool.MatFrom("OpenSeas/Tides/DeadSea/Hands" + (s + 1), ShaderDatabase.Transparent, new Color(1f, 1f, 1f, 0.55f + 0.15f * a));
            }
            int stage = severity < 0.3f ? 0 : severity < 0.65f ? 1 : 2;
            int alpha = Mathf.Clamp(Mathf.FloorToInt(severity * 4f), 0, 3);
            float size = 1.55f * Mathf.Sqrt(Mathf.Clamp(p.BodySize, 0.3f, 4f));
            float tremble = 0.02f + 0.04f * severity;
            float ph = (p.thingIDNumber % 97) * 0.37f;
            Vector3 pos = p.DrawPos;
            pos.x += Mathf.Sin(time * 11f + ph) * tremble;
            pos.z += Mathf.Cos(time * 9f + ph * 1.3f) * tremble * 0.6f - 0.08f;
            pos.y = AltitudeLayer.PawnUnused.AltitudeFor();
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(pos, Quaternion.identity, new Vector3(size, 1f, size)), handMats[stage, alpha], 0);
        }

        // ------------------------------------------------------------------ starting it
        static readonly Dictionary<int, int> waterCount = new Dictionary<int, int>();
        static readonly Dictionary<int, int> waterCountAt = new Dictionary<int, int>();

        public static int WaterCells(Map map)
        {
            int n, at, now = Find.TickManager.TicksGame;
            if (waterCount.TryGetValue(map.uniqueID, out n) && waterCountAt.TryGetValue(map.uniqueID, out at) && now - at < 30000 && now >= at) return n;
            n = 0;
            TerrainGrid g = map.terrainGrid;
            foreach (IntVec3 c in map.AllCells) { TerrainDef t = g.TerrainAt(c); if (t != null && t.IsWater) n++; }
            waterCount[map.uniqueID] = n;
            waterCountAt[map.uniqueID] = now;
            return n;
        }

        // The deepest water: farthest from any land (deep terrain first), unfogged if possible, free of buildings.
        public static IntVec3 Deepest(Map map)
        {
            IntVec3 best = IntVec3.Invalid; float bestScore = -1f;
            foreach (IntVec3 c in map.AllCells)
            {
                if (!Water(c, map) || c.GetEdifice(map) != null) continue;
                float score = Mathf.Min(16f, SwellField.DistanceToLand(map, c)) + (c.Walkable(map) ? 12f : -40f) + (TideKit.IsDeep(c, map) ? 4f : 0f) + (c.Fogged(map) ? -30f : 0f) + (Bands.InSea(map, c) ? 2f : 0f) + Rand.Value * 0.5f;
                if (score > bestScore) { bestScore = score; best = c; }
            }
            return best;
        }

        public static DeadSeaCondition Begin(Map map, int durationTicks)
        {
            if (map == null || ConditionDef == null) return null;
            DeadSeaCondition existing = ConditionOn(map);
            if (existing != null) return existing;
            if (WaterCells(map) == 0) { Messages.Message("There is no water here for the Dead Sea to take.", MessageTypeDefOf.RejectInput, false); return null; }
            IntVec3 at = Deepest(map);
            Thing mouth = null;
            ThingDef md = DefDatabase<ThingDef>.GetNamedSilentFail(MouthDefName);
            if (md != null && at.IsValid) mouth = GenSpawn.Spawn(ThingMaker.MakeThing(md), at, map, WipeMode.Vanish);
            DeadSeaCondition cond = (DeadSeaCondition)GameConditionMaker.MakeCondition(ConditionDef, durationTicks);
            cond.mouth = mouth;
            cond.conditionCauser = mouth;
            map.gameConditionManager.RegisterCondition(cond);
            return cond;
        }

        public static void EndOn(Map map)
        {
            DeadSeaCondition c = ConditionOn(map);
            if (c != null) c.ended = true;
        }
    }

    public class DeadSeaIncident : IncidentWorker
    {
        protected override bool CanFireNowSub(IncidentParms parms)
        {
            Map map = parms.target as Map;
            if (!base.CanFireNowSub(parms) || map == null || DeadSea.ConditionDef == null) return false;
            if (map.mapPawns.FreeColonistsSpawnedCount == 0 || DeadSea.ActiveOn(map)) return false;
            return DeadSea.WaterCells(map) >= 60;
        }

        protected override bool TryExecuteWorker(IncidentParms parms)
        {
            Map map = parms.target as Map;
            if (map == null) return false;
            int duration = Mathf.RoundToInt(Rand.Range(1.5f, 3f) * 60000f);
            DeadSeaCondition c = DeadSea.Begin(map, duration);
            if (c == null) return false;
            LookTargets look = c.mouth != null ? new LookTargets(c.mouth) : LookTargets.Invalid;
            SendStandardLetter(def.letterLabel, def.letterText, def.letterDef ?? LetterDefOf.ThreatBig, parms, look, new NamedArgument[0]);
            return true;
        }
    }

    [StaticConstructorOnStartup]
    public static class DeadSeaDebug
    {
        static DeadSeaDebug()
        {
            TideDebug.Extra.Add(new KeyValuePair<string, Action<Map>>("[Ultimate] the Dead Sea (start, 2 days)", map =>
            {
                DeadSeaCondition c = DeadSea.Begin(map, 120000);
                if (c != null) Find.LetterStack.ReceiveLetter("The Dead Sea", "The water has gone black. (dev)", LetterDefOf.ThreatBig, c.mouth != null ? new LookTargets(c.mouth) : LookTargets.Invalid);
            }));
            TideDebug.Extra.Add(new KeyValuePair<string, Action<Map>>("[Ultimate] the Dead Sea (end now)", DeadSea.EndOn));
        }
    }
}
