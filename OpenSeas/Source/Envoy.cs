// The King of Herrings: an oarfish forty-six cells long, a ribbon of mirror silver with a blood-red crest. Sailors
// have always said the oarfish is the messenger from the sea god's palace, and this one is: it goes between the
// colony and what the colony cannot reach, and it is what comes before God (Source\God.cs).
// It comes now and then, to a sea or to a level under one, swims slowly about for a day or so and goes. It breaks
// nothing and harms nobody. While it is here it will CARRY WORD: select it and choose what to send, and the nearest
// colonist calls it across the water; it comes to them, hears them out and bows. One message each time it comes:
//   - "Ask for time":       no great threat is sent against the colony for five days (EnvoyWorld.truceUntil).
//   - "Word to the lost":   every colonist's grief for their dead is lifted; they have had an answer.
//   - "Word ahead":         goodwill with every faction that will ever talk to you.
// The third time it carries word, there is an answer: it leaves the nautilus horn that calls God (it used to come
// from the Feeder). Each time it goes unharmed it sheds the end of its tail, as oarfish do: herring-silver.
// It can be killed, and then it leaves the horn at once, its crest, a great deal of silver and three of its seals
// (each is one more "ask for time"), but nobody carries word any more. Attacked, it defends itself (a lash of its
// body; a toll that takes an hour from everyone near its head, stunning them) and makes for the open sea; it
// remembers, and will carry nothing the next time it comes.
// Its health is its own; the pawns along it are only somewhere to hit and to select. C# 5.
using System;
using System.Collections.Generic;
using HarmonyLib;
using LudeonTK;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class EnvoyWorld : GameComponent
    {
        public bool slain, grudge;
        public float hp = -1f;
        public int visits, lastSeen = -999999, errands, truceUntil;

        public EnvoyWorld(Game game) { }

        public static EnvoyWorld Get { get { return Current.Game == null ? null : Current.Game.GetComponent<EnvoyWorld>(); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref slain, "slain");
            Scribe_Values.Look(ref grudge, "grudge");
            Scribe_Values.Look(ref hp, "hp", -1f);
            Scribe_Values.Look(ref visits, "visits");
            Scribe_Values.Look(ref lastSeen, "lastSeen", -999999);
            Scribe_Values.Look(ref errands, "errands");
            Scribe_Values.Look(ref truceUntil, "truceUntil");
        }
    }

    public class EnvoyPart : Pawn
    {
        public override void PreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
        {
            absorbed = true;
            EnvoySea s = EnvoySea.For(MapHeld);
            if (s != null) s.TakeHit(dinfo, this);
        }

        public override void Kill(DamageInfo? dinfo, Hediff exactCulprit = null) { }

        public override string GetInspectString()
        {
            EnvoySea s = EnvoySea.For(MapHeld);
            EnvoyWorld w = EnvoyWorld.Get;
            if (s == null || w == null || !s.active) return "";
            if (s.angry) return "The King of Herrings, attacked. Health: " + Mathf.Max(0, Mathf.CeilToInt(w.hp / Envoy.MaxHp * 100f)) + "%\nIt is making for the open sea.";
            string line = "The King of Herrings, the sea god's messenger. It harms nobody.";
            if (w.grudge) line += "\nIt keeps its distance. It was attacked the last time it came, and it will carry nothing for you this time.";
            else if (s.carried) line += "\nIt has taken your word. It carries one message each time it comes.";
            else if (s.errand != 0) line += "\nIt is listening.";
            else line += "\nIt will carry word for you: one message, this visit. Choose which.";
            line += "\nWord carried so far: " + w.errands + (w.errands < 3 ? " (the third brings an answer)" : "");
            if (Envoy.TruceOn) line += "\nTime was asked for: no great threat comes for " + ((w.truceUntil - Find.TickManager.TicksGame) / 60000f).ToString("0.0") + " more days.";
            return line;
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            EnvoySea s = EnvoySea.For(MapHeld);
            if (s == null || !s.active || s.angry) yield break;
            for (int k = 1; k <= 3; k++)
            {
                int kind = k;
                var cmd = new Command_Action
                {
                    defaultLabel = Envoy.Label(kind),
                    defaultDesc = Envoy.Desc(kind) + "\n\nThe nearest colonist calls it over and says it. The King carries one message each time it comes.",
                    icon = Envoy.Icon(kind),
                    action = delegate { s.Ask(kind); }
                };
                string no = s.CannotAsk();
                if (no != null) cmd.Disable(no);
                yield return cmd;
            }
        }
    }

    public static class Envoy
    {
        public const float MaxHp = 2400f;
        public const int TruceTicks = 5 * 60000;
        public const string SpeakJob = "OS_EnvoySpeak";
        static Texture2D[] icons;
        static int lastTruceNote = -999999;

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                System.Reflection.MethodInfo fire = AccessTools.Method(typeof(Storyteller), "TryFire");
                if (fire != null) h.Patch(fire, new HarmonyMethod(typeof(Envoy), "Truce_Pre"));
                else notes.Add("King of Herrings: the storyteller's TryFire was not found, so asking for time does nothing");
                notes.Add("King of Herrings: abroad");
            }
            catch (Exception e) { Log.Error("[Open Seas] the King of Herrings' setup: " + e); notes.Add("King of Herrings: FAILED"); }
        }

        public static bool TruceOn { get { EnvoyWorld w = EnvoyWorld.Get; return w != null && Find.TickManager.TicksGame < w.truceUntil; } }

        // While time has been asked for, the storyteller's great threats are not sent. (What a quest sends is not the
        // storyteller's, and comes all the same.)
        static bool Truce_Pre(FiringIncident fi, ref bool __result)
        {
            try
            {
                if (fi == null || fi.def == null || fi.def.category != IncidentCategoryDefOf.ThreatBig || fi.sourceQuestPart != null || !TruceOn) return true;
                int now = Find.TickManager.TicksGame;
                if (now - lastTruceNote > 2500)
                {
                    lastTruceNote = now;
                    Log.Message("[Open Seas] time was asked for: '" + fi.def.defName + "' was not sent.");
                }
                __result = false;
                return false;
            }
            catch (Exception) { return true; }
        }

        public static string Label(int kind) { return kind == 1 ? "Ask for time" : kind == 2 ? "Word to the lost" : "Word ahead"; }

        public static string Desc(int kind)
        {
            if (kind == 1) return "Send word below that the colony needs time. For five days no great threat is sent against it: no raid, no siege, nothing of that size that the storyteller would have chosen, and the Driller keeps away. (What a quest brings comes all the same.)";
            if (kind == 2) return "Send word to those the colony has lost. There is an answer by morning, and it is enough: every colonist's grief for their dead is lifted, and they carry the answer with them for a long while.";
            return "Send word ahead of you, to everyone who might ever deal with the colony. Goodwill rises with every faction that will talk at all, and more with those who are only enemies for now.";
        }

        public static Texture2D Icon(int kind)
        {
            if (icons == null)
            {
                icons = new Texture2D[4];
                icons[1] = ContentFinder<Texture2D>.Get("OpenSeas/Abilities/EnvoyTime", false);
                icons[2] = ContentFinder<Texture2D>.Get("OpenSeas/Abilities/EnvoyLost", false);
                icons[3] = ContentFinder<Texture2D>.Get("OpenSeas/Abilities/EnvoyAhead", false);
            }
            return icons[kind] ?? BaseContent.BadTex;
        }

        // ---- what the word does
        public static void Carry(int kind, Pawn by, Map map)
        {
            EnvoyWorld w = EnvoyWorld.Get;
            if (w == null) return;
            string who = by == null ? "Your word" : by.LabelShort + "'s word";
            if (kind == 1)
            {
                int now = Find.TickManager.TicksGame;
                w.truceUntil = Mathf.Max(w.truceUntil, now) + TruceTicks;
                Find.LetterStack.ReceiveLetter("Time was asked for",
                    who + " has gone down, and it was heard: for " + ((w.truceUntil - now) / 60000f).ToString("0.#") + " days nothing great will be sent against the colony.\n\n"
                    + "Small troubles come as they always do, and so does whatever a quest has promised. Use the days.",
                    LetterDefOf.PositiveEvent, by != null && by.Spawned ? new LookTargets(by) : LookTargets.Invalid);
            }
            else if (kind == 2)
            {
                ThoughtDef answer = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_WordFromBelow");
                int eased = 0, people = 0;
                foreach (Pawn p in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                {
                    if (p.needs == null || p.needs.mood == null) continue;
                    people++;
                    MemoryThoughtHandler mem = p.needs.mood.thoughts.memories;
                    List<Thought_Memory> list = mem.Memories;
                    for (int i = list.Count - 1; i >= 0; i--)
                    {
                        Thought_Memory t = list[i];
                        if (t == null || t.def == null) continue;
                        string n = t.def.defName;
                        if ((n.Contains("Died") || n.Contains("Death") || n.Contains("Lost") && n.Contains("Colonist")) && t.MoodOffset() < 0f) { mem.RemoveMemory(t); eased++; }
                    }
                    if (answer != null) mem.TryGainMemory(answer, null, null);
                }
                Find.LetterStack.ReceiveLetter("Word from the other shore",
                    who + " went down with the King of Herrings, to wherever the sea keeps those it is given, and by morning there was an answer for everyone who had asked.\n\n"
                    + "Nobody will say what theirs was. " + (eased > 0 ? "The grief the colony was carrying for its dead (" + eased + " sorrows among " + people + " people) has been set down." : "Nobody here was grieving; the answer is kept all the same."),
                    LetterDefOf.PositiveEvent, by != null && by.Spawned ? new LookTargets(by) : LookTargets.Invalid);
            }
            else
            {
                int n = 0;
                foreach (Faction f in Find.FactionManager.AllFactionsVisible)
                {
                    if (f == null || f.IsPlayer || f.def == null || f.def.permanentEnemy || f.defeated) continue;
                    int give = f.HostileTo(Faction.OfPlayer) ? 25 : 15;
                    try { if (f.TryAffectGoodwillWith(Faction.OfPlayer, give, false, true, null, null)) n++; } catch (Exception) { }
                }
                Find.LetterStack.ReceiveLetter("Word went ahead",
                    who + " reached " + n + (n == 1 ? " people" : " peoples") + " before you did. Wherever they heard it, in a harbour or a hall or the hold of a ship, they heard well of the colony, and from a mouth nobody argues with.\n\nGoodwill has risen with all of them.",
                    LetterDefOf.PositiveEvent, by != null && by.Spawned ? new LookTargets(by) : LookTargets.Invalid);
            }
            w.errands++;
        }
    }

    public class EnvoySea : MapComponent
    {
        public enum Mode { None, Glide, Attend, Bow, Leave, Fight, LashWind, TollWind, Flee, Dying }

        public const float BodyLength = EnvoyArt.BodyLength;
        public bool active;
        public Mode mode;
        public int modeTick;
        public Vector3 head, way;
        public float heading, speed;
        public List<Vector3> trail = new List<Vector3>();
        public int stayUntil;
        public Pawn speaker;
        public int errand;                  // what it has been asked to carry (1..3), not yet said
        public bool carried, angry, hornDue;
        public int fightStart, fightEnd, nextAttack;
        public float lashAt;                // where along the body it is about to lash
        public Thing target, lastAttacker;
        public float flare;                 // the crest spread: 0 streaming .. 1 wide
        public float flareTarget;
        public IntVec3 shedAt = IntVec3.Invalid;     // where it turned to go: what it leaves is left there
        public List<Pawn> parts = new List<Pawn>();
        bool partsChecked;

        static readonly Dictionary<int, EnvoySea> byMap = new Dictionary<int, EnvoySea>();
        static readonly float[] PartAt = { 1f, 7f, 13f, 19f, 25f, 31f, 37f, 43f };

        public EnvoySea(Map map) : base(map) { }

        public static EnvoySea For(Map map)
        {
            if (map == null) return null;
            EnvoySea s;
            if (byMap.TryGetValue(map.uniqueID, out s) && s.map == map) return s;
            s = map.GetComponent<EnvoySea>();
            if (s != null) byMap[map.uniqueID] = s;
            return s;
        }

        public override void FinalizeInit() { byMap[map.uniqueID] = this; }

        public Vector3 HeadDir { get { return new Vector3(Mathf.Cos(heading), 0f, Mathf.Sin(heading)); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref active, "active");
            Scribe_Values.Look(ref mode, "mode");
            Scribe_Values.Look(ref modeTick, "modeTick");
            Scribe_Values.Look(ref head, "head");
            Scribe_Values.Look(ref way, "way");
            Scribe_Values.Look(ref heading, "heading");
            Scribe_Values.Look(ref speed, "speed");
            Scribe_Values.Look(ref stayUntil, "stayUntil");
            Scribe_References.Look(ref speaker, "speaker");
            Scribe_Values.Look(ref errand, "errand");
            Scribe_Values.Look(ref carried, "carried");
            Scribe_Values.Look(ref angry, "angry");
            Scribe_Values.Look(ref hornDue, "hornDue");
            Scribe_Values.Look(ref fightStart, "fightStart");
            Scribe_Values.Look(ref fightEnd, "fightEnd");
            Scribe_Values.Look(ref nextAttack, "nextAttack");
            Scribe_Values.Look(ref lashAt, "lashAt");
            Scribe_Values.Look(ref shedAt, "shedAt", IntVec3.Invalid);
            Scribe_References.Look(ref target, "target");
            Scribe_Collections.Look(ref trail, "trail", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (trail == null) trail = new List<Vector3>();
                partsChecked = false;
            }
        }

        // ------------------------------------------------------------------ coming and going
        public override void MapComponentTick()
        {
            int tick = Find.TickManager.TicksGame;
            if (!partsChecked) { partsChecked = true; ClearStrayParts(); if (active) MakeParts(); }
            if (!active)
            {
                if (tick % 250 != 171) return;
                float f = OpenSeasMod.Settings.envoy;
                if (f <= 0.001f) return;
                bool under = Deep.Is(map);
                if (under ? !Deep.Peopled(map) : !Sea.IsSeaMap(map)) return;
                EnvoyWorld w = EnvoyWorld.Get;
                if (w == null || w.slain || tick - w.lastSeen < 180000) return;
                if (Rand.MTBEventOccurs(9f / f, 60000f, 250f)) Arrive(null);
                return;
            }
            try
            {
                Step(tick);
                if (!active) return;
                PlaceParts(tick);
                if (tick % 9 == 0) Drift();
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the King of Herrings: " + e, 81223330); }
        }

        public void Arrive(IntVec3? through)
        {
            if (active) return;
            EnvoyWorld w = EnvoyWorld.Get;
            if (w == null) return;
            CellRect r = Bands.SeaRect(map);
            Vector2 c = through.HasValue ? new Vector2(through.Value.x + 0.5f, through.Value.z + 0.5f) : new Vector2(r.minX + r.Width * Rand.Range(0.3f, 0.7f), r.minZ + r.Height * Rand.Range(0.3f, 0.7f));
            float a = Rand.Range(0f, Mathf.PI * 2f);
            Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float back = EdgeDistance(r, c, -d);
            Vector2 start = c - d * (back + 3f);
            head = new Vector3(start.x, 0f, start.y);
            way = new Vector3(c.x, 0f, c.y);
            heading = a; speed = 0.04f;
            trail.Clear();
            for (int i = 120; i >= 1; i--) trail.Add(head - new Vector3(d.x, 0f, d.y) * (i * 0.5f));
            mode = Mode.Glide; modeTick = 0;
            stayUntil = Find.TickManager.TicksGame + Rand.RangeInclusive(60000, 100000);
            speaker = null; errand = 0; carried = false; angry = false; hornDue = false; target = null; lastAttacker = null; shedAt = IntVec3.Invalid;
            flare = 0f; flareTarget = 0f;
            if (w.hp <= 0f) w.hp = Envoy.MaxHp;
            else w.hp = Mathf.Min(Envoy.MaxHp, w.hp + Envoy.MaxHp * 0.5f);
            w.visits++;
            active = true;
            MakeParts();
            Vector2 edge = c - d * back;
            IntVec3 look = new IntVec3(Mathf.Clamp(Mathf.FloorToInt(edge.x), 0, map.Size.x - 1), 0, Mathf.Clamp(Mathf.FloorToInt(edge.y), 0, map.Size.z - 1));
            Log.Message("[Open Seas] the King of Herrings comes to map " + map.uniqueID + " at (" + look.x + ", " + look.z + "), parts " + parts.Count + ".");
            string text = w.visits <= 1
                ? "Something very long and very bright is coming in from the open water: a ribbon of mirror silver the length of a street, with a red crest streaming from its head like a crown.\n\n"
                  + "Sailors call the oarfish the King of Herrings, and the old ones call it the messenger from the sea god's palace. This is the one they mean. It breaks nothing and it harms nobody. It will swim about for a day or so and go.\n\n"
                  + "While it is here it will carry word for you. Select it and choose what to send: one message each time it comes."
                : "The King of Herrings has come back." + (w.grudge ? "\n\nIt is keeping well away from you. It was attacked the last time, and it will carry nothing this time." : "\n\nIt will carry one message for you, as before. Select it and choose what to send.");
            Find.LetterStack.ReceiveLetter("The King of Herrings", text, LetterDefOf.PositiveEvent, new LookTargets(look, map));
            Deep.Play(map, "OS_Envoy_Song");
        }

        static float EdgeDistance(CellRect r, Vector2 from, Vector2 dir)
        {
            float t = float.MaxValue;
            float x0 = r.minX, x1 = r.maxX + 1, z0 = r.minZ, z1 = r.maxZ + 1;
            if (dir.x > 1e-4f) t = Mathf.Min(t, (x1 - from.x) / dir.x);
            if (dir.x < -1e-4f) t = Mathf.Min(t, (x0 - from.x) / dir.x);
            if (dir.y > 1e-4f) t = Mathf.Min(t, (z1 - from.y) / dir.y);
            if (dir.y < -1e-4f) t = Mathf.Min(t, (z0 - from.y) / dir.y);
            return t == float.MaxValue ? 0f : Mathf.Max(0f, t);
        }

        float OutBy(Vector3 p)
        {
            CellRect r = Bands.SeaRect(map);
            float o = 0f;
            if (p.x < r.minX) o = Mathf.Max(o, r.minX - p.x);
            if (p.z < r.minZ) o = Mathf.Max(o, r.minZ - p.z);
            if (p.x > r.maxX + 1) o = Mathf.Max(o, p.x - r.maxX - 1);
            if (p.z > r.maxZ + 1) o = Mathf.Max(o, p.z - r.maxZ - 1);
            return o;
        }

        void End()
        {
            active = false;
            mode = Mode.None;
            RemoveParts();
            EndSpeaking();
            target = null; lastAttacker = null;
            EnvoyWorld w = EnvoyWorld.Get;
            if (w != null) w.lastSeen = Find.TickManager.TicksGame;
        }

        // ------------------------------------------------------------------ somewhere to hit it, and to select it
        void MakeParts()
        {
            RemoveParts();
            Deep.Proof();
            PawnKindDef k = DefDatabase<PawnKindDef>.GetNamedSilentFail("OS_Envoy");
            if (k == null) { Log.ErrorOnce("[Open Seas] the King of Herrings has no pawn kind (OS_Envoy): it cannot be selected.", 81223331); return; }
            ThingDef d = k.race;
            if (d != null && d.comps != null)
            {
                d.comps.RemoveAll(cp => cp != null && cp.GetType().Name == "CompProperties_MobRank");
                if (d.inspectorTabs != null) d.inspectorTabs.RemoveAll(t => t != null && t.FullName != null && t.FullName.StartsWith("IsekaiLeveling"));
                if (d.inspectorTabsResolved != null) d.inspectorTabsResolved.RemoveAll(t => t != null && t.GetType().FullName.StartsWith("IsekaiLeveling"));
            }
            for (int i = 0; i < PartAt.Length; i++) parts.Add(PawnGenerator.GeneratePawn(k, null));
        }

        void RemoveParts()
        {
            foreach (Pawn p in parts)
            {
                if (p == null || p.Destroyed) continue;
                if (p.Spawned) p.DeSpawn(DestroyMode.Vanish);
                if (!p.Destroyed) p.Destroy(DestroyMode.Vanish);
            }
            parts.Clear();
        }

        void ClearStrayParts()
        {
            var stray = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned) if (p is EnvoyPart) stray.Add(p);
            foreach (Pawn p in stray) { if (p.Spawned) p.DeSpawn(DestroyMode.Vanish); if (!p.Destroyed) p.Destroy(DestroyMode.Vanish); }
        }

        static MentalStateDef wrath;

        void PlaceParts(int tick)
        {
            bool hostile = angry && mode != Mode.Dying;
            if (wrath == null) wrath = DefDatabase<MentalStateDef>.GetNamedSilentFail("OS_LeviathanWrath") ?? MentalStateDefOf.Manhunter;
            for (int i = 0; i < parts.Count && i < PartAt.Length; i++)
            {
                Pawn p = parts[i];
                if (p == null || p.Destroyed) continue;
                Vector3 v, t;
                Spine(PartAt[i], out v, out t);
                IntVec3 c = new IntVec3(Mathf.FloorToInt(v.x), 0, Mathf.FloorToInt(v.z));
                if (!c.InBounds(map) || !Bands.InSea(map, c) || !Deep.Water(c, map)) { if (p.Spawned) p.DeSpawn(DestroyMode.Vanish); continue; }
                if (!p.Spawned) GenSpawn.Spawn(p, c, map);
                else if (p.Position != c) { if (p.pather != null) p.pather.StopDead(); p.Position = c; }
                if (!p.Spawned || p.mindState == null) continue;
                bool is_ = p.MentalStateDef == wrath;
                if (hostile && !is_) p.mindState.mentalStateHandler.TryStartMentalState(wrath, null, true, true, false, null, true, false, false);
                else if (!hostile && p.MentalState != null) p.MentalState.RecoverFromState();
                if (tick % 120 == 11 && p.health != null && p.health.hediffSet != null && p.health.hediffSet.hediffs.Count > 0) p.health.RemoveAllHediffs();
            }
        }

        // ------------------------------------------------------------------ its shape
        public void Spine(float s, out Vector3 pos, out Vector3 tangent)
        {
            if (s < 0f) { tangent = HeadDir; pos = head + tangent * (-s); return; }
            Vector3 prev = head;
            float acc = 0f;
            for (int i = trail.Count - 1; i >= 0; i--)
            {
                Vector3 q = trail[i];
                float seg = (prev - q).magnitude;
                if (seg < 0.0001f) continue;
                if (acc + seg >= s)
                {
                    float t = (s - acc) / seg;
                    pos = Vector3.Lerp(prev, q, t);
                    tangent = (prev - q) / seg;
                    return;
                }
                acc += seg;
                prev = q;
            }
            Vector3 dir = HeadDir;
            tangent = dir;
            pos = prev - dir * (s - acc);
        }

        void Advance()
        {
            if (speed <= 0.0001f) return;
            head += HeadDir * speed;
            if (trail.Count == 0 || (trail[trail.Count - 1] - head).sqrMagnitude > 0.16f) trail.Add(head);
            if (trail.Count > 170) trail.RemoveRange(0, trail.Count - 170);
        }

        void Steer(float want, float maxTurn)
        {
            heading = Mathf.MoveTowardsAngle(heading * Mathf.Rad2Deg, want * Mathf.Rad2Deg, maxTurn * Mathf.Rad2Deg) * Mathf.Deg2Rad;
        }

        // How far it can see open water along a bearing (12 = all clear).
        float Clear(float ang)
        {
            Vector3 d = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang));
            for (float f = 2f; f <= 10f; f += 2f)
            {
                IntVec3 c = (head + d * f).ToIntVec3();
                if (c.InBounds(map) && !Deep.Water(c, map)) return f;
            }
            return 12f;
        }

        // Toward a place, but keeping to open water: with rock or land just ahead it turns to whichever side is clearer.
        void SteerClear(Vector3 to, float maxTurn)
        {
            float want = Mathf.Atan2(to.z - head.z, to.x - head.x);
            if (head.ToIntVec3().InBounds(map) && Clear(heading) < 12f)
            {
                float l = Clear(heading + 0.7f), r = Clear(heading - 0.7f);
                bool left = l == r ? Mathf.DeltaAngle(heading * Mathf.Rad2Deg, want * Mathf.Rad2Deg) >= 0f : l > r;
                want = heading + (left ? 0.9f : -0.9f);
                maxTurn = Mathf.Max(maxTurn, 0.035f);
            }
            Steer(want, maxTurn);
        }

        void SteerTo(Vector3 p, float maxTurn) { Steer(Mathf.Atan2(p.z - head.z, p.x - head.x), maxTurn); }

        // Somewhere in the water to swim to next: with a clear run of water to it if one can be found, and now and
        // then within sight of the colony.
        void PickWay()
        {
            CellRect r = Bands.SeaRect(map).ContractedBy(Mathf.Min(14, Bands.SeaRect(map).Width / 5));
            Vector3 best = new Vector3(r.CenterCell.x, 0f, r.CenterCell.z);
            float bestScore = -1f;
            IntVec3 near = IntVec3.Invalid;
            if (Rand.Chance(0.4f))
            {
                List<Pawn> cols = map.mapPawns.FreeColonistsSpawned;
                if (cols.Count > 0) near = cols[Rand.Range(0, cols.Count)].Position;
            }
            for (int k = 0; k < 28; k++)
            {
                IntVec3 c = near.IsValid ? near + new IntVec3(Rand.RangeInclusive(-24, 24), 0, Rand.RangeInclusive(-24, 24)) : r.RandomCell;
                if (!c.InBounds(map) || !r.Contains(c) || !Deep.Water(c, map)) continue;
                Vector3 to = c.ToVector3Shifted();
                float dist = (to - head).magnitude;
                if (dist < 18f) continue;
                int wet = 0, n = 0;
                for (float f = 3f; f < dist; f += 3f)
                {
                    IntVec3 q = (head + (to - head) / dist * f).ToIntVec3();
                    n++;
                    if (!q.InBounds(map) || Deep.Water(q, map)) wet++;
                }
                float score = n == 0 ? 1f : wet / (float)n;
                if (score > bestScore) { bestScore = score; best = to; if (score >= 0.95f) break; }
            }
            way = best;
        }

        // ------------------------------------------------------------------ what it does
        void Set(Mode m) { mode = m; modeTick = 0; }

        void Step(int tick)
        {
            modeTick++;
            EnvoyWorld w = EnvoyWorld.Get;
            flare = Mathf.MoveTowards(flare, flareTarget, 0.02f);
            switch (mode)
            {
                case Mode.Glide:
                    flareTarget = 0f;
                    SteerClear(way, 0.011f);
                    speed = Mathf.MoveTowards(speed, 0.036f, 0.001f);
                    Advance();
                    if ((way - head).sqrMagnitude < 49f || modeTick > 3200) { PickWay(); modeTick = 0; }
                    if (tick > stayUntil) { Depart(); break; }
                    if (errand != 0 && SpeakerOk()) Set(Mode.Attend);
                    if (tick % 900 == 300) Deep.Play(map, "OS_Envoy_Song");
                    break;

                case Mode.Attend:
                {
                    flareTarget = 0.6f;
                    if (!SpeakerOk()) { errand = 0; speaker = null; Set(Mode.Glide); break; }
                    Vector3 sp = Decks.SeaPos(speaker); sp.y = 0f;
                    float dist = (sp - head).magnitude;
                    SteerClear(sp, 0.03f);
                    speed = Mathf.MoveTowards(speed, dist > 9f ? 0.07f : 0f, 0.003f);
                    Advance();
                    if (modeTick > 2500) { errand = 0; EndSpeaking(); Set(Mode.Glide); }
                    break;
                }

                case Mode.Bow:
                    flareTarget = 1f;
                    speed = Mathf.MoveTowards(speed, 0f, 0.003f);
                    Advance();
                    if (modeTick % 6 == 0)
                    {
                        Vector3 p, t;
                        Spine(Rand.Range(0f, 10f), out p, out t);
                        if (Deep.Is(map)) Deep.Bubbles(p, map, 2f, 3); else Deep.Splash(p + new Vector3(Rand.Range(-1.5f, 1.5f), 0f, Rand.Range(-1.5f, 1.5f)), map, 1.2f, 1.5f);
                    }
                    if (modeTick >= 170) { PickWay(); Set(Mode.Glide); }
                    break;

                case Mode.Leave:
                    flareTarget = 0f;
                    SteerTo(way, 0.02f);
                    speed = Mathf.MoveTowards(speed, 0.06f, 0.002f);
                    Advance();
                    if (OutBy(head) > 4f || modeTick > 6000) Gone();
                    break;

                case Mode.Fight:
                {
                    flareTarget = 1f;
                    if (tick > fightEnd) { Set(Mode.Flee); way = ExitPoint(); break; }
                    if (!ValidTarget(target)) Retarget();
                    Vector3 aim = ValidTarget(target) ? target.DrawPos + new Vector3(Mathf.Cos(tick / 140f), 0f, Mathf.Sin(tick / 140f)) * 12f : way;
                    SteerTo(aim, 0.035f);
                    speed = Mathf.MoveTowards(speed, 0.085f, 0.003f);
                    Advance();
                    if (tick >= nextAttack && ValidTarget(target))
                    {
                        float s;
                        float d = NearestOnBody(target.DrawPos, out s);
                        float hd = (target.DrawPos - head).MagnitudeHorizontal();
                        if (d < 6f) { lashAt = s; Set(Mode.LashWind); Deep.Play(map, "OS_Envoy_Lash"); }
                        else if (hd < 19f) { Set(Mode.TollWind); Deep.Play(map, "OS_Envoy_Song"); }
                    }
                    break;
                }

                case Mode.LashWind:
                    speed = Mathf.MoveTowards(speed, 0.02f, 0.004f);
                    Advance();
                    if (modeTick >= 55) { Lash(); nextAttack = tick + Rand.RangeInclusive(150, 260); Set(Mode.Fight); }
                    break;

                case Mode.TollWind:
                    flareTarget = 1f;
                    speed = Mathf.MoveTowards(speed, 0f, 0.004f);
                    Advance();
                    if (modeTick >= 100) { Toll(); nextAttack = tick + Rand.RangeInclusive(220, 340); Set(Mode.Fight); }
                    break;

                case Mode.Flee:
                    flareTarget = 0.3f;
                    SteerTo(way, 0.04f);
                    speed = Mathf.MoveTowards(speed, 0.13f, 0.004f);
                    Advance();
                    if (OutBy(head) > 4f || modeTick > 4000) Gone();
                    break;

                case Mode.Dying:
                    flareTarget = 0f;
                    speed = Mathf.MoveTowards(speed, 0f, 0.002f);
                    heading += Mathf.Sin(modeTick * 0.3f) * 0.02f * Mathf.Clamp01(1f - modeTick / 180f);
                    Advance();
                    if (modeTick % 10 == 0)
                    {
                        Vector3 p, t;
                        Spine(Rand.Range(0f, BodyLength), out p, out t);
                        if (Deep.Is(map)) { Deep.Blood(p, map, 1.8f, 2); Deep.Bubbles(p, map, 1.5f, 4); } else Deep.Splash(p, map, 2f, 2f);
                    }
                    if (modeTick >= 200) Slain();
                    break;
            }
            if (active && mode != Mode.Dying && w != null && w.hp <= 0f) { Set(Mode.Dying); EndSpeaking(); Deep.Play(map, "OS_Envoy_Song"); }
        }

        Vector3 ExitPoint()
        {
            CellRect r = Bands.SeaRect(map);
            Vector3 d = HeadDir;
            float t = EdgeDistance(r, new Vector2(head.x, head.z), new Vector2(d.x, d.z));
            // the nearest edge, unless it is already heading for one
            float left = head.x - r.minX, right = r.maxX + 1 - head.x, down = head.z - r.minZ, up = r.maxZ + 1 - head.z;
            float m = Mathf.Min(Mathf.Min(left, right), Mathf.Min(down, up));
            if (t < m * 1.6f) return head + d * (t + 30f);
            if (m == left) return new Vector3(r.minX - 30f, 0f, head.z);
            if (m == right) return new Vector3(r.maxX + 31f, 0f, head.z);
            if (m == down) return new Vector3(head.x, 0f, r.minZ - 30f);
            return new Vector3(head.x, 0f, r.maxZ + 31f);
        }

        void Depart()
        {
            errand = 0; EndSpeaking();
            IntVec3 hc = head.ToIntVec3(), open;
            shedAt = IntVec3.Invalid;
            if (hc.InBounds(map) && CellFinder.TryFindRandomCellNear(hc, map, 12, delegate(IntVec3 c) { return c.Standable(map) && !c.Fogged(map) && Deep.Water(c, map); }, out open, -1)) shedAt = open;
            way = ExitPoint();
            Set(Mode.Leave);
        }

        // It is off the map: what it leaves behind, and gone.
        void Gone()
        {
            EnvoyWorld w = EnvoyWorld.Get;
            bool fled = mode == Mode.Flee;
            IntVec3 at = shedAt.IsValid && shedAt.InBounds(map) ? shedAt : LastCellInside();
            if (!fled && w != null && at.IsValid)
            {
                var dropped = new List<Thing>();
                string list = "";
                Drop("OS_HerringSilver", Rand.RangeInclusive(35, 60), at, dropped, ref list);
                bool horn = false;
                GodWorld gw = GodWorld.Get;
                if (hornDue && gw != null && !gw.hornGiven) { gw.hornGiven = true; horn = true; Drop(GodItems.Horn, 1, at, dropped, ref list); }
                if (horn)
                    Find.LetterStack.ReceiveLetter("There is an answer",
                        "Three times the colony has sent word down with the King of Herrings. This time something came back up with it.\n\nWhere it turned for the open sea it left the end of its tail, as it always does, and beside that a shell: a nautilus as long as an arm, bored through at the tip like a horn. It is warm. Held to the ear it does not sound like the sea. It ticks.\n\n"
                        + "You are expected. Someone could blow into it, when the colony is ready to be received." + "\n\nLeft behind:" + list,
                        LetterDefOf.PositiveEvent, dropped.Count > 0 ? new LookTargets(dropped) : LookTargets.Invalid);
                else if (dropped.Count > 0)
                    Messages.Message("The King of Herrings has gone. It shed the end of its tail where it turned, as its kind do: herring-silver.", new LookTargets(dropped), MessageTypeDefOf.PositiveEvent, false);
            }
            else if (fled)
            {
                if (w != null) w.grudge = true;
                Messages.Message("The King of Herrings has got away. It will remember this.", MessageTypeDefOf.NegativeEvent, false);
            }
            if (!fled && w != null && !angry) w.grudge = false;
            End();
        }

        IntVec3 LastCellInside()
        {
            for (float s = 0f; s < BodyLength; s += 1f)
            {
                Vector3 p, t;
                Spine(s, out p, out t);
                IntVec3 c = p.ToIntVec3();
                if (c.InBounds(map) && Bands.InSea(map, c)) return c;
            }
            return IntVec3.Invalid;
        }

        // ---- carrying word
        public string CannotAsk()
        {
            EnvoyWorld w = EnvoyWorld.Get;
            if (w == null) return "";
            if (w.grudge) return "It was attacked the last time it came. It will carry nothing for you this time.";
            if (carried) return "It has taken your word already. It carries one message each time it comes.";
            if (errand != 0) return "Someone is speaking to it.";
            if (mode != Mode.Glide && mode != Mode.Attend) return "It is leaving.";
            if (FindSpeaker() == null) return "There is nobody of yours here who can call to it.";
            return null;
        }

        Pawn FindSpeaker()
        {
            Pawn best = null;
            float bd = float.MaxValue;
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
            {
                Map mm = maps[m];
                bool here = mm == map;
                if (!here) { try { if (Decks.Root(mm) != map) continue; } catch (Exception) { continue; } }
                List<Pawn> cols = mm.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < cols.Count; i++)
                {
                    Pawn p = cols[i];
                    if (p.Downed || p.Dead || p.InMentalState || p.jobs == null || !p.health.capacities.CapableOf(PawnCapacityDefOf.Talking)) continue;
                    Vector3 sp = here ? p.DrawPos : Decks.SeaPos(p);
                    float d = (sp - head).MagnitudeHorizontalSquared();
                    if (d < bd) { bd = d; best = p; }
                }
            }
            return best;
        }

        public void Ask(int kind)
        {
            if (CannotAsk() != null) return;
            Pawn p = FindSpeaker();
            JobDef jd = DefDatabase<JobDef>.GetNamedSilentFail(Envoy.SpeakJob);
            if (p == null || jd == null) return;
            Job j = JobMaker.MakeJob(jd, p.Position);
            j.playerForced = true;
            speaker = p; errand = kind;                 // before the job starts: the job looks for them at once
            if (!p.jobs.TryTakeOrderedJob(j, JobTag.Misc, false)) { speaker = null; errand = 0; return; }
            Messages.Message(p.LabelShort + " calls to the King of Herrings: \"" + Envoy.Label(kind) + "\".", p, MessageTypeDefOf.NeutralEvent, false);
            if (mode == Mode.Glide) Set(Mode.Attend);
        }

        bool SpeakerOk()
        {
            return speaker != null && speaker.Spawned && !speaker.Dead && !speaker.Downed && speaker.jobs != null && speaker.jobs.curDriver is JobDriver_EnvoySpeak;
        }

        void EndSpeaking()
        {
            Pawn p = speaker;
            speaker = null;
            if (p != null && p.Spawned && p.jobs != null && p.jobs.curDriver is JobDriver_EnvoySpeak) p.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true);
        }

        // The speaker has said it (JobDriver_EnvoySpeak).
        public void Said(Pawn p)
        {
            if (!active || angry || errand == 0 || p != speaker) return;
            int kind = errand;
            errand = 0; speaker = null; carried = true;
            Envoy.Carry(kind, p, map);
            EnvoyWorld w = EnvoyWorld.Get;
            GodWorld gw = GodWorld.Get;
            if (w != null && w.errands >= 3 && gw != null && !gw.hornGiven) hornDue = true;
            stayUntil = Mathf.Min(stayUntil, Find.TickManager.TicksGame + 12000);
            Set(Mode.Bow);
            Deep.Play(map, "OS_Envoy_Song");
        }

        // ---- when it is attacked
        bool ValidTarget(Thing t)
        {
            if (t == null || t.Destroyed || !t.Spawned || t.Map != map || t is EnvoyPart) return false;
            Pawn p = t as Pawn;
            return p == null ? t is Building : !p.Dead && !p.Downed;
        }

        void Retarget()
        {
            if (ValidTarget(lastAttacker)) { target = lastAttacker; return; }
            Thing best = null;
            float bd = 60f * 60f;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (p.Faction != Faction.OfPlayer || !ValidTarget(p)) continue;
                float d = (p.DrawPos - head).sqrMagnitude;
                if (d < bd) { bd = d; best = p; }
            }
            target = best;
        }

        float NearestOnBody(Vector3 at, out float where)
        {
            float bd = float.MaxValue; where = 0f;
            for (float s = 2f; s <= BodyLength; s += 2f)
            {
                Vector3 p, t;
                Spine(s, out p, out t);
                float d = (p - at).MagnitudeHorizontal();
                if (d < bd) { bd = d; where = s; }
            }
            return bd;
        }

        public void TakeHit(DamageInfo dinfo, EnvoyPart part)
        {
            if (!active || mode == Mode.Dying || mode == Mode.None) return;
            if (Deep.Great(dinfo.Instigator)) return;
            if (dinfo.Def == null || !dinfo.Def.harmsHealth || dinfo.Amount <= 0f) return;
            EnvoyWorld w = EnvoyWorld.Get;
            if (w == null) return;
            float armor = dinfo.Def.armorCategory == null ? 0f : 0.25f;
            w.hp -= dinfo.Amount * (1f - 0.75f * Mathf.Max(0f, armor - dinfo.ArmorPenetrationInt));
            int tick = Find.TickManager.TicksGame;
            Thing by = dinfo.Instigator;
            if (by != null && by.Spawned && by.Map == map && !(by is EnvoyPart)) lastAttacker = by;
            if (part != null && part.Spawned && Rand.Chance(0.4f)) { if (Deep.Is(map)) Deep.Blood(part.DrawPos, map, 0.8f, 1); }
            if (!angry)
            {
                // a player's own blow, or anyone's that does real harm
                bool mine = by != null && by.Faction == Faction.OfPlayer;
                if (!mine && w.hp > Envoy.MaxHp * 0.9f) return;
                angry = true;
                w.grudge = true;
                errand = 0; EndSpeaking();
                fightStart = tick; fightEnd = tick + 2700; nextAttack = tick + 80;
                Retarget();
                Set(Mode.Fight);
                Deep.Play(map, "OS_Envoy_Lash");
                Find.LetterStack.ReceiveLetter("The messenger was attacked",
                    "The King of Herrings has been hurt. It is not a fighter: it will defend itself and make for the open sea, and if it gets there it will not carry word for this colony the next time it comes.\n\n"
                    + "If it is killed, nobody carries word again. What it has on it would be yours.",
                    LetterDefOf.NegativeEvent, new LookTargets(head.ToIntVec3(), map));
            }
            else fightEnd = Mathf.Min(fightStart + 5400, Mathf.Max(fightEnd, tick + 900));
        }

        // The body whips sideways where someone is close to it.
        void Lash()
        {
            Thing by = parts.Count > 0 ? parts[0] : null;
            var hit = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (p is EnvoyPart || p.Dead || LeviathanSea.IsPart(p) || p is DrillerPart) continue;
                for (float s = lashAt - 5f; s <= lashAt + 5f; s += 1.25f)
                {
                    if (s < 0f || s > BodyLength) continue;
                    Vector3 q, t;
                    Spine(s, out q, out t);
                    if ((q - p.DrawPos).MagnitudeHorizontalSquared() < 3.4f * 3.4f) { hit.Add(p); break; }
                }
            }
            Vector3 c, ct;
            Spine(lashAt, out c, out ct);
            if (Deep.Is(map)) { Deep.Silt(c, map, 3f, 3); Deep.Bubbles(c, map, 3f, 10); } else Deep.Splash(c, map, 4f, 4f);
            Deep.Shake(map, 1.2f);
            foreach (Pawn p in hit)
            {
                p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(14f, 22f), 0.2f, -1f, by));
                if (!p.Dead && p.Spawned && p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(90, by, false, true, false);
            }
        }

        // The toll: an hour is taken from everyone near its head. They stand where they were, and it is later.
        void Toll()
        {
            Thing by = parts.Count > 0 ? parts[0] : null;
            HediffDef lost = DefDatabase<HediffDef>.GetNamedSilentFail("OS_HourLost");
            Deep.Shake(map, 2f);
            Deep.Play(map, "OS_Envoy_Toll");
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (p is EnvoyPart || p.Dead || p.Downed || LeviathanSea.IsPart(p) || p is DrillerPart) continue;
                if ((p.DrawPos - head).MagnitudeHorizontalSquared() > 17f * 17f) continue;
                if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(200, by, false, true, false);
                if (lost != null && p.RaceProps != null && p.RaceProps.IsFlesh && p.health != null && p.health.hediffSet.GetFirstHediffOfDef(lost, false) == null) p.health.AddHediff(lost, null, null, null);
                if (Deep.Is(map)) Deep.Bubbles(p.DrawPos, map, 0.8f, 3);
            }
        }

        // What moves in the water round it while it swims.
        void Drift()
        {
            if (speed < 0.01f) return;
            Vector3 p, t;
            Spine(Rand.Range(0f, BodyLength), out p, out t);
            Vector3 side = new Vector3(-t.z, 0f, t.x) * Rand.Range(-1.3f, 1.3f);
            if (Deep.Is(map)) Deep.Bubbles(p + side, map, 0.5f, 1);
            else if (Rand.Chance(0.5f))
            {
                IntVec3 c = (p + side).ToIntVec3();
                if (c.InBounds(map) && c.ShouldSpawnMotesAt(map) && Sea.IsSeaWater(c, map)) FleckMaker.WaterRipple(p + side, map, Rand.Range(1.2f, 2.2f));
            }
        }

        void Slain()
        {
            EnvoyWorld w = EnvoyWorld.Get;
            if (w != null) { w.slain = true; w.hp = 0f; }
            IntVec3 at = LastCellInside();
            if (!at.IsValid) at = Bands.SeaCenterCell(map);
            IntVec3 open;
            if (CellFinder.TryFindRandomCellNear(at, map, 14, delegate(IntVec3 c) { return c.Standable(map) && !c.Fogged(map); }, out open, -1)) at = open;
            End();
            var dropped = new List<Thing>();
            string list = "";
            GodWorld gw = GodWorld.Get;
            if (gw != null && !gw.hornGiven) { gw.hornGiven = true; Drop(GodItems.Horn, 1, at, dropped, ref list); }
            Drop("OS_KingsCrest", 1, at, dropped, ref list);
            Drop("OS_KingsSeal", 3, at, dropped, ref list);
            Drop("OS_HerringSilver", Rand.RangeInclusive(180, 240), at, dropped, ref list);
            Find.LetterStack.ReceiveLetter("The King of Herrings is dead",
                "The messenger is dead, and its silver is going dull already. Nobody will carry word for this colony again.\n\nWhat it had on it:" + list
                + "\n\nOne of those things it was bringing to you, or to somebody. It is a nautilus shell, bored through at the tip like a horn, and it ticks.",
                LetterDefOf.NeutralEvent, dropped.Count > 0 ? new LookTargets(dropped) : LookTargets.Invalid);
        }

        void Drop(string defName, int count, IntVec3 at, List<Thing> dropped, ref string list)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if (d == null) return;
            int left = count;
            while (left > 0)
            {
                Thing t = ThingMaker.MakeThing(d);
                t.stackCount = Mathf.Min(left, d.stackLimit);
                left -= t.stackCount;
                Thing placed;
                if (GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near, out placed) && placed != null)
                {
                    placed.SetForbidden(false, false);
                    dropped.Add(placed);
                }
            }
            list += "\n  - " + (count > 1 ? count + "x " : "") + d.label;
        }

        public override void MapComponentUpdate()
        {
            if (!active || Find.CurrentMap != map) return;
            try { EnvoyDraw.Draw(this); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the King of Herrings: " + e, 81223332); }
        }
    }

    // Calling to it across the water, and saying what is to be carried.
    public class JobDriver_EnvoySpeak : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        EnvoySea Sea_()
        {
            Map m = pawn.Map;
            try { m = Decks.Root(m) ?? m; } catch (Exception) { }
            return EnvoySea.For(m);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOn(delegate { EnvoySea s = Sea_(); return s == null || !s.active || s.angry || s.speaker != pawn; });
            Toil call = ToilMaker.MakeToil("OS_EnvoySpeak");
            int said = 0;
            call.initAction = delegate { if (pawn.pather != null) pawn.pather.StopDead(); };
            call.tickAction = delegate
            {
                EnvoySea s = Sea_();
                if (s == null) return;
                if (pawn.Map == s.map) pawn.rotationTracker.FaceCell(s.head.ToIntVec3());
                // it has to come near, and then it is said
                Vector3 me = Decks.SeaPos(pawn);
                bool near = (me - s.head).MagnitudeHorizontal() < 14f || s.modeTick > 900;
                if (near) said++;
                if (pawn.IsHashIntervalTick(70)) FleckMaker.ThrowMetaIcon(pawn.Position, pawn.Map, FleckDefOf.Meditating);
                if (said >= 240) { s.Said(pawn); ReadyForNextToil(); }
            };
            call.defaultCompleteMode = ToilCompleteMode.Never;
            call.handlingFacing = true;
            yield return call;
        }
    }

    // One of its seals: "ask for time", once, without it.
    public class CompUseEffect_KingsSeal : CompUseEffect
    {
        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            EnvoyWorld w = EnvoyWorld.Get;
            if (w == null) return;
            int now = Find.TickManager.TicksGame;
            w.truceUntil = Mathf.Max(w.truceUntil, now) + Envoy.TruceTicks;
            Find.LetterStack.ReceiveLetter("The seal is broken",
                (usedBy == null ? "Someone" : usedBy.LabelShort) + " broke the King's seal, and what was under it has gone where it was addressed. For "
                + ((w.truceUntil - now) / 60000f).ToString("0.#") + " days nothing great will be sent against the colony.",
                LetterDefOf.PositiveEvent, usedBy != null && usedBy.Spawned ? new LookTargets(usedBy) : LookTargets.Invalid);
        }
    }

    public static class EnvoyDebug
    {
        [DebugAction("Open Seas", "King of Herrings: bring it here", false, false, false, false, false, 0, false, actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Summon()
        {
            EnvoySea s = EnvoySea.For(Find.CurrentMap);
            if (s == null) return;
            if (s.active) { Messages.Message("The King of Herrings is already here.", MessageTypeDefOf.RejectInput, false); return; }
            s.Arrive(UI.MouseCell());
        }

        [DebugAction("Open Seas", "King of Herrings: forget grudges, the kill and the count", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Forget()
        {
            EnvoyWorld w = EnvoyWorld.Get;
            if (w == null) return;
            w.slain = false; w.grudge = false; w.hp = Envoy.MaxHp; w.lastSeen = -999999; w.errands = 0; w.truceUntil = 0;
        }

        [DebugAction("Open Seas", "King of Herrings: count two messages carried", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Two() { EnvoyWorld w = EnvoyWorld.Get; if (w != null) w.errands = 2; }

        [DebugAction("Open Seas", "King of Herrings: send it home now", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Home() { EnvoySea s = EnvoySea.For(Find.CurrentMap); if (s != null && s.active) s.stayUntil = 0; }

        [DebugAction("Open Seas", "King of Herrings: drop its loot here", false, false, false, false, false, 0, false, actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Loot()
        {
            foreach (string n in new[] { "OS_KingsCrest", "OS_KingsSeal", "OS_HerringSilver" })
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(n);
                if (d == null) continue;
                Thing t = ThingMaker.MakeThing(d);
                if (n == "OS_HerringSilver") t.stackCount = Mathf.Min(d.stackLimit, 75);
                GenPlace.TryPlaceThing(t, UI.MouseCell(), Find.CurrentMap, ThingPlaceMode.Near);
            }
        }
    }
}
