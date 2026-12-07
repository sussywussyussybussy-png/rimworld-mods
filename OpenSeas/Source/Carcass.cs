// What a leviathan leaves when it dies: not a pile of loot, but itself. A carcass is a huge building lying where the
// creature died, drawn in the creature's own skin gone dull. It does nothing until it is broken: it does not rot,
// the sea does not move it (it is a building, and Tsunami.cs leaves it alone), and it is worth nothing to a raider's
// eye until it is opened. It is broken by carving it (a long job: the Carve button, or right-click) or by taking it
// apart or destroying it. Either way it gives up everything the creature used to drop on the spot, and a great
// stack of that creature's sashimi (Defs\Carcass.xml), which is the best raw fish there is (Part 3 cooks it).
//
// How the creatures use it: where a creature used to drop its loot it now calls Carcass.Open(...), drops its loot
// exactly as before through Carcass.Place (which, while a carcass is open, writes the thing down in the carcass
// instead of putting it on the map), and calls Carcass.Close(). What a carcass holds is a list of defs and counts,
// not things: nothing in it ticks, rots or counts as wealth until it is opened.
// Mother Carey already left a body of her own (CareyRemains, CareyLoot.cs); hers is handled there. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    // PULL THE IRON (CompOldIron on OS_OldIronTrophy; LeviathanCarcass.PullIron, from Spill). The scarred Devil
    // Whale carries the harpoons that once drove it off (LeviathanDrawer: OLD IRON). When its carcass is carved
    // or broken open, one of them is cut out with the rest: an old iron, boxed, to be installed as a trophy. It
    // is beautiful and worth a good deal, and it is engraved: the inspect pane and the description give how
    // many times the whale came, rose and was driven off before it died (OceanWorld's record at that moment).
    // An unscarred whale has no iron in it.
    public class CompOldIron : ThingComp
    {
        public int seen, risen, driven;
        // THE CIRCLE COUNTED (Leviathan.cs): colonists who have watched the kin circle off this iron's shore, the
        // one who saw it twice and said so, and the circles there have been.
        public List<int> circleIds = new List<int>();
        public string countedBy;
        public int circles;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref seen, "osIronSeen");
            Scribe_Values.Look(ref risen, "osIronRisen");
            Scribe_Values.Look(ref driven, "osIronDriven");
            Scribe_Collections.Look(ref circleIds, "osIronCircleIds", LookMode.Value);
            Scribe_Values.Look(ref countedBy, "osIronCountedBy");
            Scribe_Values.Look(ref circles, "osIronCircles");
            if (Scribe.mode == LoadSaveMode.PostLoadInit && circleIds == null) circleIds = new List<int>();
        }

        public string Engraving
        {
            get { return "Engraved: it came " + seen + (seen == 1 ? " time" : " times") + ", rose " + risen + ", and was driven off " + driven + " before it was killed."; }
        }

        public string CircleLine
        {
            get { return countedBy.NullOrEmpty() ? null : "Its kin circle offshore when they pass: " + countedBy + " counted it twice and said so (" + circles + (circles == 1 ? " circle" : " circles") + " seen)."; }
        }

        public override string CompInspectStringExtra() { return CircleLine == null ? Engraving : Engraving + "\n" + CircleLine; }

        // a little beauty, once it has been said aloud
        public override float GetStatOffset(StatDef stat)
        {
            return stat == StatDefOf.Beauty && !countedBy.NullOrEmpty() ? 15f : 0f;
        }

        public override string GetDescriptionPart() { return Engraving; }
    }

    public class LeviathanCarcass : Building
    {
        public float heading;               // radians: the way its head points
        public bool scarred;
        public int variant;                 // the Beachcomber's skin (CrabPaint.Old / Fresh / Soft)
        public int seed;
        public List<string> lootDefs = new List<string>();
        public List<int> lootCounts = new List<int>();
        bool opened;

        public string Kind { get { return Carcass.KindOf(def); } }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref heading, "heading");
            Scribe_Values.Look(ref scarred, "scarred");
            Scribe_Values.Look(ref seed, "seed");
            Scribe_Values.Look(ref variant, "variant");
            Scribe_Collections.Look(ref lootDefs, "lootDefs", LookMode.Value);
            Scribe_Collections.Look(ref lootCounts, "lootCounts", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (lootDefs == null) lootDefs = new List<string>();
                if (lootCounts == null) lootCounts = new List<int>();
                while (lootCounts.Count < lootDefs.Count) lootCounts.Add(1);
            }
        }

        // The colony's to take apart (so it can be deconstructed), with its hit points whole.
        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            try
            {
                if (Faction != Faction.OfPlayer && Faction.OfPlayer != null) SetFaction(Faction.OfPlayer);
                if (def.useHitPoints && HitPoints <= 0) HitPoints = MaxHitPoints;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a carcass: " + e.Message, 81223350); }
        }

        public void Hold(ThingDef d, int count)
        {
            if (d == null || count <= 0) return;
            int i = lootDefs.IndexOf(d.defName);
            if (i >= 0 && i < lootCounts.Count) lootCounts[i] += count;
            else { lootDefs.Add(d.defName); lootCounts.Add(count); }
        }

        // Taken apart, or broken open by blows: everything in it spills out where it lay.
        public override void Destroy(DestroyMode mode = DestroyMode.Vanish)
        {
            bool spill = Spawned && !opened && (mode == DestroyMode.Deconstruct || mode == DestroyMode.KillFinalize);
            Map map = MapHeld;
            IntVec3 at = PositionHeld;
            string label = Label;
            base.Destroy(mode);
            if (!spill || map == null) return;
            opened = true;
            Thing first = null;
            try { first = Spill(map, at); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] what a carcass held: " + e, 81223351); }
            Messages.Message(mode == DestroyMode.Deconstruct
                ? "The " + label + " has been taken apart. What was in it is on the ground where it lay."
                : "The " + label + " has been broken open. What was in it is on the ground where it lay.",
                first != null ? new LookTargets(first) : new LookTargets(at, map), MessageTypeDefOf.PositiveEvent, false);
        }

        // Carved (CompUseEffect_CarveCarcass): the same, done properly.
        public void Carved(Pawn by)
        {
            if (opened || !Spawned) return;
            opened = true;
            Map map = Map;
            IntVec3 at = Position;
            string label = Label;
            Thing first = null;
            try { first = Spill(map, at); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] carving a carcass: " + e, 81223352); }
            if (by != null && by.skills != null) { try { by.skills.Learn(SkillDefOf.Cooking, 3000f, false, false); } catch (Exception) { } }
            if (!Destroyed) Destroy(DestroyMode.Vanish);
            Find.LetterStack.ReceiveLetter("The carcass is carved",
                (by != null ? by.LabelShort + " has" : "Your people have") + " finished carving the " + label + ". Everything that was in it is laid out where it lay, and beside it the best of its flesh, cut for eating raw.\n\n"
                + "The flesh will not keep the way the carcass did. Get it cold, or get it cooked.",
                LetterDefOf.PositiveEvent, first != null ? new LookTargets(first) : new LookTargets(at, map));
        }

        // PULL THE IRON: the scarred whale's carcass gives up one of its harpoons, engraved with its record.
        void PullIron(Map map, IntVec3 at)
        {
            if (Kind != "Whale" || !scarred) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_OldIronTrophy");
            if (def == null) return;
            Thing iron = ThingMaker.MakeThing(def);
            CompOldIron c = iron.TryGetComp<CompOldIron>();
            OceanWorld w = OceanWorld.Get;
            if (c != null && w != null) { c.seen = w.whaleSeen; c.risen = w.whaleRisen; c.driven = w.whaleDriven; }
            Thing boxed = def.Minifiable ? (Thing)MinifyUtility.MakeMinified(iron) : iron;
            GenPlace.TryPlaceThing(boxed, at, map, ThingPlaceMode.Near);
            Messages.Message("An old harpoon has been cut out of the Devil Whale's back: somebody else's iron, from a fight it won. It will hang well on a wall.", new LookTargets(at, map), MessageTypeDefOf.PositiveEvent, false);
        }

        Thing Spill(Map map, IntVec3 at)
        {
            Thing first = null;
            for (int i = 0; i < lootDefs.Count && i < lootCounts.Count; i++)
            {
                Thing t = Carcass.Give(map, at, DefDatabase<ThingDef>.GetNamedSilentFail(lootDefs[i]), lootCounts[i]);
                if (first == null) first = t;
            }
            lootDefs.Clear(); lootCounts.Clear();
            try { PullIron(map, at); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] pulling the iron: " + e, 81223554); }
            Carcass.Spec sp = Carcass.SpecOf(Kind);
            if (sp != null)
            {
                Thing s = Carcass.Give(map, at, DefDatabase<ThingDef>.GetNamedSilentFail(sp.sashimi), scarred ? Mathf.RoundToInt(sp.sashimiCount * 1.5f) : sp.sashimiCount);
                if (first == null) first = s;
            }
            return first;
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            if (!s.NullOrEmpty()) s += "\n";
            s += "It will not rot, and the sea will not move it. Carve it, or break it open, for what is in it.";
            int n = 0;
            for (int i = 0; i < lootCounts.Count; i++) n += lootCounts[i];
            Carcass.Spec sp = Carcass.SpecOf(Kind);
            s += "\nInside: " + (n > 0 ? lootDefs.Count + (lootDefs.Count == 1 ? " kind of thing" : " kinds of thing") + " it carried, and " : "") + "its flesh" + (sp != null ? " (about " + (scarred ? Mathf.RoundToInt(sp.sashimiCount * 1.5f) : sp.sashimiCount) + " sashimi)" : "") + ".";
            return s;
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            LeviathanCarcass me = this;
            var cmd = new Command_Action
            {
                defaultLabel = "Carve",
                defaultDesc = "Send the nearest colonist who can to carve this carcass. It is long work. When it is done, everything the creature carried is laid out here, with a great stack of its flesh cut as sashimi.\n\nTaking the carcass apart or breaking it open gives the same.",
                icon = Carcass.CarveIcon,
                action = delegate { Carcass.OrderCarve(me); }
            };
            if (Carcass.FindCarver(this) == null) cmd.Disable("There is nobody of yours here who can reach it and work.");
            yield return cmd;
        }
    }

    // The end of the carving (the work itself is the game's own "use" job, with the def's useDuration).
    public class CompUseEffect_CarveCarcass : CompUseEffect
    {
        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            LeviathanCarcass c = parent as LeviathanCarcass;
            if (c != null) c.Carved(usedBy);
        }
    }

    public static class Carcass
    {
        public class Spec
        {
            public string kind, def, sashimi;
            public int sashimiCount;
            public float front, end, total, width;      // the body texture covers front .. front + total along the spine; the carcass shows front .. end
            public bool quad;                           // not a long body: one square of skin, across by along
            public float across, along;
        }

        static readonly Spec[] specs =
        {
            new Spec { kind = "Whale", def = "OS_Carcass_Whale", sashimi = "OS_Sashimi_Whale", sashimiCount = 300, front = LeviathanArt.Snout, end = LeviathanArt.BodyLength, total = LeviathanArt.Total, width = LeviathanArt.MeshWidth },
            new Spec { kind = "Feeder", def = "OS_Carcass_Feeder", sashimi = "OS_Sashimi_Feeder", sashimiCount = 400, front = FeederArt.BodyStart, end = FeederArt.BrightEnd, total = FeederArt.BrightEnd - FeederArt.BodyStart, width = 0f },
            new Spec { kind = "Driller", def = "OS_Carcass_Driller", sashimi = "OS_Sashimi_Driller", sashimiCount = 180, front = 0f, end = DrillerArt.Total, total = DrillerArt.Total, width = DrillerArt.MeshWidth },
            new Spec { kind = "Envoy", def = "OS_Carcass_Envoy", sashimi = "OS_Sashimi_Envoy", sashimiCount = 150, front = EnvoyArt.Front, end = EnvoyArt.BodyLength + 0.4f, total = EnvoyArt.Total, width = EnvoyArt.MeshWidth },
            new Spec { kind = "Crab", def = "OS_Carcass_Crab", sashimi = "OS_Sashimi_Crab", sashimiCount = 220, quad = true, across = CrabArt.MeshHalf * 2f, along = CrabArt.MeshLen },
            // God's shell is seventy-two cells across while he lives. What he leaves has let go of most of that.
            new Spec { kind = "God", def = "OS_Carcass_God", sashimi = "OS_Sashimi_God", sashimiCount = 600, quad = true, across = GodPaint.ShellRect[2] * GodScale, along = GodPaint.ShellRect[3] * GodScale }
        };
        public const float GodScale = 0.4f;

        static LeviathanCarcass open;
        static Texture2D carveIcon;

        public static Spec SpecOf(string kind)
        {
            for (int i = 0; i < specs.Length; i++) if (specs[i].kind == kind) return specs[i];
            return null;
        }

        public static string KindOf(ThingDef d)
        {
            if (d == null) return "";
            for (int i = 0; i < specs.Length; i++) if (specs[i].def == d.defName) return specs[i].kind;
            return "";
        }

        public static Texture2D CarveIcon
        {
            get
            {
                if (carveIcon == null) carveIcon = ContentFinder<Texture2D>.Get("OpenSeas/Carcass/Carve", false) ?? BaseContent.BadTex;
                return carveIcon;
            }
        }

        public static bool IsOpen { get { return open != null; } }

        // The carcass is put down, and until Close() whatever goes through Place is written down in it. Null if it
        // could not be put down (the def is missing, or there is no room): then the loot falls on the map as it used to.
        public static LeviathanCarcass Open(Map map, IntVec3 at, string kind, float heading, bool scarred)
        {
            open = null;
            try
            {
                Spec sp = SpecOf(kind);
                ThingDef def = sp == null ? null : DefDatabase<ThingDef>.GetNamedSilentFail(sp.def);
                if (map == null || def == null) return null;
                at = new IntVec3(Mathf.Clamp(at.x, 2, map.Size.x - 3), 0, Mathf.Clamp(at.z, 2, map.Size.z - 3));
                var c = (LeviathanCarcass)ThingMaker.MakeThing(def);
                c.heading = heading; c.scarred = scarred; c.seed = Rand.Range(0, 100000);
                GenSpawn.Spawn(c, at, map, WipeMode.Vanish);
                if (c.Spawned) open = c;
            }
            catch (Exception e) { Log.Warning("[Open Seas] the carcass could not be put down: " + e.Message); open = null; }
            return open;
        }

        public static void Close() { open = null; }

        // Where a body lies, from where its head and its tail were: the middle of it, and the way its head points.
        public static void Lie(Vector3 headAt, Vector3 tailAt, out IntVec3 at, out float heading)
        {
            Vector3 mid = (headAt + tailAt) * 0.5f;
            at = new IntVec3(Mathf.FloorToInt(mid.x), 0, Mathf.FloorToInt(mid.z));
            Vector3 d = headAt - tailAt;
            heading = d.MagnitudeHorizontalSquared() < 0.01f ? 0f : Mathf.Atan2(d.z, d.x);
        }

        // In place of GenPlace.TryPlaceThing where a creature drops what it leaves. While a carcass is open the thing
        // is written down in it and "placed" is the carcass itself (so a letter that points at what was dropped
        // points at the carcass).
        public static bool Place(Thing t, IntVec3 at, Map map, out Thing placed)
        {
            if (open != null && open.Spawned && t != null)
            {
                open.Hold(t.def, t.stackCount);
                if (!t.Destroyed) t.Destroy(DestroyMode.Vanish);
                placed = open;
                return true;
            }
            return GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near, out placed);
        }

        // A line for the death letter, while a carcass is open.
        public static string Note
        {
            get
            {
                return open == null ? "" : "\n\nIts carcass lies where it died, and all of that is still in it. The carcass will not rot and the sea will not carry it off. Select it and carve it, or break it open, when you are ready.";
            }
        }

        public static Thing Give(Map map, IntVec3 at, ThingDef d, int count)
        {
            if (d == null || map == null) return null;
            Thing last = null;
            while (count > 0)
            {
                Thing t = ThingMaker.MakeThing(d, d.MadeFromStuff ? GenStuff.DefaultStuffFor(d) : null);
                t.stackCount = Mathf.Min(count, Mathf.Max(1, d.stackLimit));
                count -= t.stackCount;
                Thing placed;
                if (GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near, out placed)) last = placed ?? t;
                else break;
            }
            if (last != null) last.SetForbidden(false, false);
            return last;
        }

        // ---- carving
        public static Pawn FindCarver(LeviathanCarcass c)
        {
            if (c == null || !c.Spawned) return null;
            Pawn best = null;
            float bd = float.MaxValue;
            List<Pawn> cols = c.Map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < cols.Count; i++)
            {
                Pawn p = cols[i];
                if (p.Downed || p.Dead || p.InMentalState || p.jobs == null || p.WorkTagIsDisabled(WorkTags.ManualDumb)) continue;
                if (!p.CanReach(c, PathEndMode.Touch, Danger.Deadly)) continue;
                float d = (p.Position - c.Position).LengthHorizontalSquared;
                if (d < bd) { bd = d; best = p; }
            }
            return best;
        }

        public static void OrderCarve(LeviathanCarcass c)
        {
            Pawn p = FindCarver(c);
            if (p == null) return;
            Job j = JobMaker.MakeJob(DefDatabase<JobDef>.GetNamed("UseItem"), c);
            j.playerForced = true;
            if (p.jobs.TryTakeOrderedJob(j, JobTag.Misc, false))
                Messages.Message(p.LabelShort + " goes to carve the " + c.Label + ".", p, MessageTypeDefOf.NeutralEvent, false);
        }

        // ------------------------------------------------------------------ drawing them
        static readonly Dictionary<int, Mesh> meshes = new Dictionary<int, Mesh>();
        static readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
        static List<ThingDef> defs;
        const int N = 30;

        static Material MatFor(string key, Texture2D tex)
        {
            Material m;
            if (mats.TryGetValue(key, out m) && m != null) return m;
            if (tex == null) return null;
            // dead: the colour has gone out of it
            m = Deep.MakeMat(tex, ShaderDatabase.Transparent, 2900);
            m.color = new Color(0.66f, 0.68f, 0.7f, 1f);
            mats[key] = m;
            return m;
        }

        public static void DrawAll(Map map)
        {
            if (defs == null)
            {
                defs = new List<ThingDef>();
                for (int i = 0; i < specs.Length; i++)
                {
                    ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(specs[i].def);
                    if (d != null) defs.Add(d);
                }
            }
            for (int k = 0; k < defs.Count; k++)
            {
                List<Thing> list = map.listerThings.ThingsOfDef(defs[k]);
                for (int i = 0; i < list.Count; i++)
                {
                    LeviathanCarcass c = list[i] as LeviathanCarcass;
                    if (c != null && c.Spawned) Draw(c);
                }
            }
        }

        static void Draw(LeviathanCarcass c)
        {
            Spec sp = SpecOf(c.Kind);
            if (sp == null) return;
            Texture2D body = null, extra = null;
            float extraAcross = 0f, extraAlong = 0f, extraS = 0f;
            if (sp.kind == "Whale") body = LeviathanDrawer.CarcassTex(c.scarred);
            else if (sp.kind == "Feeder")
            {
                body = FeederDrawer.CarcassTex(c.scarred, false);
                extra = FeederDrawer.CarcassTex(c.scarred, true);
                extraAcross = FeederArt.HammerSpan; extraAlong = FeederArt.HammerThick; extraS = FeederArt.Snout + FeederArt.HammerThick * 0.5f;
            }
            else if (sp.kind == "Driller")
            {
                body = DrillerDraw.CarcassTex(false);
                extra = DrillerDraw.CarcassTex(true);
                extraAcross = DrillerArt.SawMesh; extraAlong = DrillerArt.SawTo - DrillerArt.SawFrom; extraS = (DrillerArt.SawFrom + DrillerArt.SawTo) * 0.5f;
            }
            else if (sp.kind == "Envoy") body = EnvoyDraw.CarcassTex();
            else if (sp.kind == "Crab") body = CrabDrawer.CarcassTex(c.variant);
            else if (sp.kind == "God") body = GodDraw.CarcassTex();
            Material mat = MatFor(sp.kind + (c.scarred ? "S" : "") + (sp.kind == "Crab" ? c.variant.ToString() : ""), body);
            if (mat == null) return;
            float y = AltitudeLayer.Building.AltitudeFor() + 0.02f;
            if (sp.quad)
            {
                Vector3 centre = c.TrueCenter();
                Vector3 dir = new Vector3(Mathf.Cos(c.heading), 0f, Mathf.Sin(c.heading));
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(centre.x, y, centre.z), Quaternion.LookRotation(dir), new Vector3(sp.across, 1f, sp.along)), mat, 0);
                return;
            }
            Mesh mesh;
            if (!meshes.TryGetValue(c.thingIDNumber, out mesh) || mesh == null)
            {
                mesh = Build(c, sp, y);
                meshes[c.thingIDNumber] = mesh;
                if (meshes.Count > 64) meshes.Clear();
            }
            Graphics.DrawMesh(mesh, Matrix4x4.identity, mat, 0);
            if (extra != null)
            {
                Material em = MatFor(sp.kind + "X" + (c.scarred ? "S" : ""), extra);
                if (em != null)
                {
                    Vector3 side;
                    Vector3 p = At(c, sp, extraS, out side);
                    Vector3 fwd = new Vector3(side.z, 0f, -side.x);
                    Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(new Vector3(p.x, y + 0.004f, p.z), Quaternion.LookRotation(fwd), new Vector3(extraAcross, 1f, extraAlong)), em, 0);
                }
            }
        }

        // Where the dead body lies at s along its spine: straight out from the middle of the carcass along its
        // heading, with one slack bend in it, the way a long thing settles.
        static Vector3 At(LeviathanCarcass c, Spec sp, float s, out Vector3 side)
        {
            Vector3 centre = c.TrueCenter(); centre.y = 0f;
            Vector3 dir = new Vector3(Mathf.Cos(c.heading), 0f, Mathf.Sin(c.heading));
            Vector3 across = new Vector3(-dir.z, 0f, dir.x);
            float len = sp.end - sp.front;
            float f = Mathf.Clamp01((s - sp.front) / len);
            float ph = (c.seed % 628) * 0.01f;
            float amp = Mathf.Min(3.2f, len * 0.07f);
            float bend = amp * Mathf.Sin(f * 2.7f + ph) * f;
            float slope = amp * (Mathf.Cos(f * 2.7f + ph) * 2.7f * f + Mathf.Sin(f * 2.7f + ph)) / len;
            Vector3 p = centre + dir * (len * 0.5f - (s - sp.front)) + across * bend;
            Vector3 tangent = (dir - across * slope).normalized;
            side = new Vector3(-tangent.z, 0f, tangent.x);
            return p;
        }

        static Mesh Build(LeviathanCarcass c, Spec sp, float y)
        {
            var v = new Vector3[N * 2];
            var uv = new Vector2[N * 2];
            var tris = new int[(N - 1) * 6];
            for (int i = 0; i < N; i++)
            {
                float s = sp.front + (sp.end - sp.front) * i / (N - 1);
                Vector3 side;
                Vector3 p = At(c, sp, s, out side);
                float w = (sp.width > 0f ? sp.width : FeederArt.WidthAt(s)) * 0.5f;
                v[i * 2] = new Vector3(p.x - side.x * w, y, p.z - side.z * w);
                v[i * 2 + 1] = new Vector3(p.x + side.x * w, y, p.z + side.z * w);
                float vv = Mathf.Clamp01((s - sp.front) / sp.total);
                uv[i * 2] = new Vector2(0f, 1f - vv);
                uv[i * 2 + 1] = new Vector2(1f, 1f - vv);
            }
            for (int i = 0; i < N - 1; i++)
            {
                int a = i * 2;
                tris[i * 6] = a; tris[i * 6 + 1] = a + 2; tris[i * 6 + 2] = a + 1;
                tris[i * 6 + 3] = a + 1; tris[i * 6 + 4] = a + 2; tris[i * 6 + 5] = a + 3;
            }
            var mesh = new Mesh();
            mesh.vertices = v;
            mesh.uv = uv;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
            return mesh;
        }
    }

    // Draws the carcasses on its map, every frame.
    public class CarcassMap : MapComponent
    {
        public CarcassMap(Map map) : base(map) { }

        public override void MapComponentUpdate()
        {
            if (Find.CurrentMap != map) return;
            try { Carcass.DrawAll(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing a carcass: " + e, 81223353); }
        }
    }
}
