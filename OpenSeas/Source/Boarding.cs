// Boarding by grapplers.
//  - Half of the melee fighters on a pirate ship (decided once per pawn: one who can, always can) carry a grappling
//    hook.
//  - A pirate ship with grapplers aboard closes right in on the ship it is fighting - no ramming, it comes alongside -
//    grapples it (the two hulls are locked: they do not collide, and the pirate keeps alongside if the other pulls
//    away), and its grapplers fire their hooks and swing across one by one onto the nearest part of that deck, where
//    they attack whoever is there. It lets go once every one of them over there is down.
//  - The colony's ships can be scuttled (a button, with a confirmation).
// C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI.Group;
using Verse.Sound;

namespace OpenSeas
{
    public static class Boarding
    {
        const int Reach = 10;                 // cells of water a hook can cross between two hulls
        const int RopeStays = 150;

        // a grappling hook in flight, then its rope hanging between the hulls for a while
        class Hook
        {
            public Pawn src, dst;             // the ship it is fired from, the ship it is fired at
            public Pawn who;
            public Map deck;
            public IntVec3 cell;
            public Vector3 from;
            public int fired, bites;
            public bool landed;
        }
        static readonly List<Hook> hooks = new List<Hook>();
        static readonly Dictionary<int, Lord> lords = new Dictionary<int, Lord>();       // the boarders' orders, by deck

        // ---- who can grapple
        // Only fighters with no gun: shooters stay aboard and fire from the rail.
        static bool Melee(Pawn p)
        {
            ThingWithComps w = p.equipment == null ? null : p.equipment.Primary;
            return w == null || !w.def.IsRangedWeapon;
        }

        // A melee fighter on a pirate ship has a one-in-two chance of carrying a hook, fixed for that pawn for good.
        public static bool Grappler(Pawn p)
        {
            if (p == null || p.RaceProps == null || !p.RaceProps.Humanlike || !Melee(p)) return false;
            return Rand.ValueSeeded(p.thingIDNumber ^ 0x6A9B17) < 0.5f;
        }

        static bool Flying(Pawn p)
        {
            for (int i = 0; i < hooks.Count; i++) if (!hooks[i].landed && hooks[i].who == p) return true;
            return false;
        }

        // the ship's own people on its deck, able to go across
        static List<Pawn> Grapplers(Pawn ship)
        {
            Map deck = Decks.DeckOf(ship);
            if (deck == null) return new List<Pawn>();
            return deck.mapPawns.AllPawnsSpawned.Where(p => p.Faction == ship.Faction && !p.Downed && !p.Dead && !p.InMentalState && !Flying(p) && Grappler(p)).ToList();
        }

        static Pawn ShipOfTarget(Thing t)
        {
            if (t == null || !t.Spawned) return null;
            if (Mover.IsVehicle(t)) return (Pawn)t;
            if (Decks.IsDeck(t.Map)) return Decks.ShipOf(t.Map);
            return null;
        }

        // how many cells of water lie between two hulls
        static int Gap(Pawn a, Pawn b)
        {
            CellRect ra = a.OccupiedRect(), rb = b.OccupiedRect();
            int dx = Math.Max(0, Math.Max(ra.minX - rb.maxX, rb.minX - ra.maxX) - 1);
            int dz = Math.Max(0, Math.Max(ra.minZ - rb.maxZ, rb.minZ - ra.maxZ) - 1);
            return Math.Max(dx, dz);
        }

        static bool Boardable(Pawn pirate, Pawn other)
        {
            return other != null && other != pirate && other.Spawned && !other.Dead && other.Map == pirate.Map && Mover.IsVehicle(other) && !GullVeh.IsGull(other) && Decks.DeckOf(other) != null
                && other.Faction != pirate.Faction && (other.Faction == null || pirate.Faction == null || other.Faction.HostileTo(pirate.Faction));
        }

        // ---- a boarding: the pirate ship comes alongside, grapples the other hull (the two are locked: no collisions
        // between them, and the pirate keeps alongside if it pulls away), and its grapplers go across one by one.
        class Op
        {
            public Pawn pirate, target;
            public int stage;                  // 1 closing in, 2 grappled and crossing, 3 all across, holding alongside
            public int nextCross, nextSail, started;
            public readonly List<Pawn> sent = new List<Pawn>();
        }
        static readonly Dictionary<int, Op> ops = new Dictionary<int, Op>();          // by the pirate ship
        static readonly Dictionary<int, int> cooldown = new Dictionary<int, int>();   // a boarding that failed or ended: not again soon

        public static bool Involved(Pawn ship)
        {
            if (ship == null) return false;
            if (ops.ContainsKey(ship.thingIDNumber)) return true;
            foreach (Op op in ops.Values) if (op.target == ship) return true;
            return false;
        }

        public static bool Locked(Pawn a, Pawn b)
        {
            Op op;
            if (a != null && ops.TryGetValue(a.thingIDNumber, out op) && op.target == b && op.stage >= 2) return true;
            if (b != null && ops.TryGetValue(b.thingIDNumber, out op) && op.target == a && op.stage >= 2) return true;
            return false;
        }

        // From the pirate AI while engaging: true when this ship is boarding (it then does its own steering). Only a
        // ship with grapplers aboard boards.
        public static bool Drive(Pawn ship, Thing target, Map map, int now)
        {
            Pawn tship = ShipOfTarget(target);
            if (tship == null || tship.Map != map || !Boardable(ship, tship)) return false;
            Op op;
            if (!ops.TryGetValue(ship.thingIDNumber, out op))
            {
                int cd;
                if (cooldown.TryGetValue(ship.thingIDNumber, out cd) && now < cd) return false;
                if (Grapplers(ship).Count == 0) return false;                         // no one to send across: it stands off and shoots
                op = new Op { pirate = ship, target = tship, stage = 1, started = now };
                ops[ship.thingIDNumber] = op;
            }
            if (op.stage <= 1 && Grapplers(ship).Count == 0) { ops.Remove(ship.thingIDNumber); return false; }   // its grapplers are gone
            if (op.stage <= 1 && op.target != tship) op.target = tship;
            tship = op.target;
            int gap = Gap(ship, tship);
            if (op.stage >= 2)
            {
                // alongside: keep there
                if (gap > 4 && now >= op.nextSail) { op.nextSail = now + 120; PirateShips.Sail(ship, tship.Position); }
                return true;
            }
            if (gap <= 3)
            {
                op.stage = 2;
                op.nextCross = now + 60;
                PirateShips.Halt(ship);
                Grapple(op);
                return true;
            }
            if (now >= op.nextSail) { op.nextSail = now + 90; PirateShips.Sail(ship, tship.Position); }
            if (now - op.started > 6000) { ops.Remove(ship.thingIDNumber); cooldown[ship.thingIDNumber] = now + 6000; return false; }   // never got alongside
            return true;
        }

        static void Grapple(Op op)
        {
            Map map = op.pirate.Map;
            Vector3 a = Edge(op.pirate, op.target), b = Edge(op.target, op.pirate);
            for (int i = 0; i < 3; i++) FleckMaker.ThrowDustPuff(Vector3.Lerp(a, b, Rand.Value), map, 1.2f);
            SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail("Pawn_Melee_Punch_HitBuilding_Wood");
            if (s != null) try { s.PlayOneShot(new TargetInfo(op.target.Position, map)); } catch { }
            if (op.target.Faction == Faction.OfPlayer)
                Find.LetterStack.ReceiveLetter("Boarders!", "A pirate ship" + (op.pirate.Faction != null ? " of " + op.pirate.Faction.Name : "") + " has come alongside " + op.target.LabelShort + " and grappled it. Its grapplers are swinging across to attack your people on its deck.", LetterDefOf.ThreatBig, op.target);
            else
                Messages.Message("Pirates have grappled " + op.target.LabelShort + " and are boarding it.", op.target, MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- every half second
        public static void Tick(int now)
        {
            if (ops.Count == 0) return;
            foreach (int id in ops.Keys.ToList())
            {
                Op op = ops[id];
                try
                {
                    if (op.pirate == null || op.pirate.Destroyed || !op.pirate.Spawned || op.target == null || op.target.Destroyed || !op.target.Spawned || op.pirate.Map != op.target.Map
                        || op.pirate.Faction == null || op.pirate.Faction == op.target.Faction || !PirateShips.IsPirateShip(op.pirate))
                    { ops.Remove(id); continue; }
                    if (op.stage == 2)
                    {
                        if (Gap(op.pirate, op.target) > 6) { op.stage = 1; continue; }        // pulled apart before all were across
                        if (now >= op.nextCross)
                        {
                            op.nextCross = now + 45;
                            List<Pawn> mine = Grapplers(op.pirate);
                            if (mine.Count == 0) op.stage = 3;
                            else { Pawn p = mine.RandomElement(); op.sent.Add(p); Fire(op.pirate, op.target, p, now); }
                        }
                    }
                    else if (op.stage == 3)
                    {
                        // all across: it holds alongside until every one of them on that deck is down, then lets go
                        Map deck = Decks.DeckOf(op.target);
                        bool fighting = deck != null && op.sent.Any(p => p.Spawned && p.Map == deck && !p.Downed && !p.Dead);
                        if (!fighting && !hooks.Any(k => !k.landed && k.src == op.pirate))
                        {
                            if (op.target.Faction == Faction.OfPlayer && op.sent.Count > 0) Messages.Message("The boarders on " + op.target.LabelShort + " are beaten.", op.target, MessageTypeDefOf.PositiveEvent, false);
                            ops.Remove(id);
                            cooldown[id] = now + 30000;
                        }
                    }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] boarding: " + e.Message, 0x0B0A4D01); ops.Remove(id); }
            }
        }

        // every tick (cheap when nothing is in the air)
        public static void HookTick(int now)
        {
            for (int i = hooks.Count - 1; i >= 0; i--)
            {
                Hook k = hooks[i];
                if (!k.landed && now >= k.bites)
                {
                    k.landed = true;
                    try { Land(k); } catch (Exception e) { Log.ErrorOnce("[Open Seas] boarder landing: " + e.Message, 0x0B0A4D03); }
                }
                if (k.landed && now >= k.bites + RopeStays) hooks.RemoveAt(i);
            }
        }

        // the point on a's hull nearest b, on the sea
        static Vector3 Edge(Pawn a, Pawn b)
        {
            CellRect r = a.OccupiedRect();
            IntVec3 c = r.ClosestCellTo(b.Position);
            return c.ToVector3Shifted();
        }

        // The hook goes first: fired from the grappler's hands at the nearest free spot on the other deck, it flies and
        // bites - then they go across.
        static void Fire(Pawn src, Pawn dst, Pawn p, int now)
        {
            Map deck = Decks.DeckOf(dst);
            if (deck == null) return;
            Vector3 from = Edge(src, dst);
            IntVec3 best = IntVec3.Invalid; float bd = float.MaxValue;
            foreach (IntVec3 c in Decks.Cells(deck))
            {
                if (!c.Standable(deck) || c.GetFirstPawn(deck) != null) continue;
                Vector3 sea = Decks.ToSea(deck, c.ToVector3Shifted());
                float d = (new Vector2(sea.x, sea.z) - new Vector2(from.x, from.z)).sqrMagnitude;
                if (d < bd) { bd = d; best = c; }
            }
            if (!best.IsValid) return;
            Vector3 start = p.Map == src.Map ? p.DrawPos : Decks.ToSea(p.Map, p.DrawPos);
            Vector3 end = Decks.ToSea(deck, best.ToVector3Shifted());
            float dist = (new Vector2(end.x, end.z) - new Vector2(start.x, start.z)).magnitude;
            int dur = Mathf.Clamp(Mathf.RoundToInt(10f + dist * 2.2f), 14, 50);
            hooks.Add(new Hook { src = src, dst = dst, who = p, deck = deck, cell = best, from = start, fired = now, bites = now + dur });
            if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(dur + 2, null, false, false, false);
            SoundDef shot = DefDatabase<SoundDef>.GetNamedSilentFail("Shot_Revolver");
            if (shot != null) try { shot.PlayOneShot(new TargetInfo(src.Position, src.Map)); } catch { }
        }

        // The hook has bitten: the grappler swings across onto the deck, into the fight.
        static void Land(Hook k)
        {
            Pawn p = k.who; Map deck = k.deck;
            if (p == null || p.Dead || p.Downed || !p.Spawned || deck == null || k.dst == null || !k.dst.Spawned || Decks.DeckOf(k.dst) != deck) return;
            IntVec3 cell = k.cell;
            if (!cell.Standable(deck) || (cell.GetFirstPawn(deck) != null && cell.GetFirstPawn(deck) != p))
            {
                IntVec3 alt;
                if (!CellFinder.TryFindRandomCellNear(cell, deck, 3, c => c.Standable(deck) && c.GetFirstPawn(deck) == null, out alt)) return;
                cell = alt;
            }
            try { Lord l = p.GetLord(); if (l != null) l.RemovePawn(p); } catch { }
            Decks.StepOnto(p, deck, cell);
            Vector3 at = Decks.ToSea(deck, cell.ToVector3Shifted());
            FleckMaker.ThrowDustPuff(at, k.dst.Map, 1.2f);
            SoundDef thud = DefDatabase<SoundDef>.GetNamedSilentFail("Pawn_Melee_Punch_HitBuilding_Wood");
            if (thud != null) try { thud.PlayOneShot(new TargetInfo(k.dst.Position, k.dst.Map)); } catch { }
            try
            {
                Lord lord;
                if (!lords.TryGetValue(deck.uniqueID, out lord) || lord == null || lord.Map != deck || lord.faction != p.Faction || !deck.lordManager.lords.Contains(lord))
                {
                    lord = LordMaker.MakeNewLord(p.Faction, new LordJob_AssaultColony(p.Faction, false, false, false, false, false), deck, new[] { p });
                    lords[deck.uniqueID] = lord;
                }
                else lord.AddPawn(p);
            }
            catch (Exception e) { Log.Warning("[Open Seas] boarder's orders: " + e.Message); }
        }

        // Holed and sent down - the way the ship framework sinks a ship (cargo, crews in the water and all).
        static MethodInfo startKillM;
        public static void Sink(Pawn ship)
        {
            if (ship == null || ship.Destroyed) return;
            try
            {
                if (ship.Spawned) for (int i = 0; i < 6; i++) FleckMaker.WaterSplash(ship.DrawPos + new Vector3(Rand.Range(-2f, 2f), 0f, Rand.Range(-2f, 2f)), ship.Map, 2.5f, 6f);
                ThingWithComps tw = ship as ThingWithComps;
                if (tw != null)
                    foreach (ThingComp c in tw.AllComps)
                    {
                        if (c.GetType().Name != "CompDelayedKill") continue;
                        if (startKillM == null) startKillM = AccessTools.Method(c.GetType(), "StartKillTimer");
                        if (startKillM != null) { startKillM.Invoke(c, new object[] { DestroyMode.KillFinalize, false }); return; }
                    }
                ship.Kill(new DamageInfo(DamageDefOf.Bomb, 99999f, 99f, -1f, null));
            }
            catch (Exception e) { Log.Warning("[Open Seas] sinking " + ship.LabelShort + ": " + e.Message); try { if (!ship.Destroyed) ship.Kill(null); } catch { } }
        }

        public static Gizmo ScuttleGizmo(Pawn ship)
        {
            return new Command_Action
            {
                defaultLabel = "Scuttle",
                defaultDesc = "Hole the ship and send it to the bottom. Everything aboard goes into the sea.",
                icon = TexCommand.ClearPrioritizedWork,
                action = delegate
                {
                    Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation("Scuttle " + ship.LabelShort + "? It will sink, and everyone and everything aboard goes into the sea. This cannot be undone.", delegate { Sink(ship); }, true));
                }
            };
        }

        // ---- the hooks, drawn over the view (screen space): a rope that arcs out from the grappler's hands as the hook
        // flies, sags once it bites, a streak running along it as the grappler swings across, then fades.
        static Texture2D hookTex;
        static bool hookTexTried;
        const int Streak = 10;
        public static void DrawGUI()
        {
            if (hooks.Count == 0 || Event.current.type != EventType.Repaint) return;
            Map map = Find.CurrentMap == null ? null : Decks.Root(Find.CurrentMap);
            if (map == null || RimWorld.Planet.WorldRendererUtility.WorldRendered) return;
            if (!hookTexTried) { hookTexTried = true; hookTex = ContentFinder<Texture2D>.Get("MapVehiclesOcean/Things/Apparel/ZiplineBelt/ZiplineEnd", false); }
            float cell = UI.CurUICellSize();
            float tick = Find.TickManager.TicksGame;
            foreach (Hook k in hooks)
            {
                if (k.src == null || !k.src.Spawned || k.src.Map != map || k.dst == null || !k.dst.Spawned || k.dst.Map != map) continue;
                if (k.deck == null || Decks.DeckOf(k.dst) != k.deck) continue;
                Vector3 endW = Decks.ToSea(k.deck, k.cell.ToVector3Shifted());
                Vector3 startW = k.landed ? Edge(k.src, k.dst) : k.from;
                if (!k.landed && k.who != null && k.who.Spawned) startW = k.who.Map == map ? k.who.DrawPos : Decks.ToSea(k.who.Map, k.who.DrawPos);
                Vector2 a = startW.MapToUIPosition(), b = endW.MapToUIPosition();
                Vector2 ab = b - a;
                float len = ab.magnitude;
                if (len < 1f) continue;
                float alpha = 1f, f = 1f, sag;
                Vector2 head;
                if (!k.landed)
                {
                    f = Mathf.Clamp01((tick - k.fired) / Mathf.Max(1f, k.bites - k.fired));
                    f = 1f - (1f - f) * (1f - f);                                       // shot out fast, slowing as it reaches
                    head = Vector2.Lerp(a, b, f);
                    sag = -Mathf.Sin(f * Mathf.PI) * len * 0.12f;                        // an arc up on its way
                }
                else
                {
                    head = b;
                    float since = tick - k.bites;
                    sag = len * 0.08f * Mathf.Clamp01(since / 20f);                     // the rope settles into a sag
                    alpha = 1f - Mathf.Clamp01((since - RopeStays * 0.5f) / (RopeStays * 0.5f));
                }
                if (alpha <= 0.02f) continue;
                // the rope: a curve from the hands to the hook, dark under, light over
                Vector2 ctrl = (a + head) * 0.5f + new Vector2(0f, sag);
                float w = Mathf.Max(2f, cell * 0.07f);
                Color dark = new Color(0.16f, 0.11f, 0.07f, 0.9f * alpha), rope = new Color(0.62f, 0.47f, 0.28f, alpha);
                const int Seg = 14;
                Vector2 prev = a;
                for (int i = 1; i <= Seg; i++)
                {
                    float t = i / (float)Seg;
                    Vector2 p = (1 - t) * (1 - t) * a + 2 * (1 - t) * t * ctrl + t * t * head;
                    Widgets.DrawLine(prev, p, dark, w + 2f);
                    prev = p;
                }
                prev = a;
                for (int i = 1; i <= Seg; i++)
                {
                    float t = i / (float)Seg;
                    Vector2 p = (1 - t) * (1 - t) * a + 2 * (1 - t) * t * ctrl + t * t * head;
                    Widgets.DrawLine(prev, p, rope, w);
                    prev = p;
                }
                // the grappler going across: a streak along the rope just after it bites
                if (k.landed && tick - k.bites < Streak)
                {
                    float s = (tick - k.bites) / Streak;
                    float t0 = Mathf.Clamp01(s - 0.25f), t1 = Mathf.Clamp01(s);
                    Vector2 p0 = (1 - t0) * (1 - t0) * a + 2 * (1 - t0) * t0 * ctrl + t0 * t0 * head;
                    Vector2 p1 = (1 - t1) * (1 - t1) * a + 2 * (1 - t1) * t1 * ctrl + t1 * t1 * head;
                    Widgets.DrawLine(p0, p1, new Color(1f, 0.95f, 0.8f, 0.85f), w * 2.2f);
                }
                // the hook, pointing the way it flew
                Vector2 tangent = head - ((1 - 0.9f) * (1 - 0.9f) * a + 2 * (1 - 0.9f) * 0.9f * ctrl + 0.81f * head);
                float ang = Mathf.Atan2(-tangent.y, -tangent.x) * Mathf.Rad2Deg;
                float size = Mathf.Max(14f, cell * 0.75f);
                Color old = GUI.color;
                GUI.color = new Color(1f, 1f, 1f, alpha);
                Matrix4x4 m = GUI.matrix;
                UI.RotateAroundPivot(ang + 90f, head);
                if (hookTex != null) GUI.DrawTexture(new Rect(head.x - size / 2f, head.y - size / 2f, size, size), hookTex);
                else
                {
                    // no texture: a small grapnel - a shank and three tines
                    Color iron = new Color(0.32f, 0.33f, 0.36f, alpha);
                    float s2 = size * 0.5f;
                    Widgets.DrawLine(head + new Vector2(0f, -s2), head + new Vector2(0f, s2 * 0.6f), iron, Mathf.Max(2f, w));
                    Widgets.DrawLine(head + new Vector2(0f, s2 * 0.6f), head + new Vector2(-s2 * 0.7f, 0f), iron, Mathf.Max(2f, w));
                    Widgets.DrawLine(head + new Vector2(0f, s2 * 0.6f), head + new Vector2(s2 * 0.7f, 0f), iron, Mathf.Max(2f, w));
                    Widgets.DrawLine(head + new Vector2(0f, s2 * 0.6f), head + new Vector2(0f, s2), iron, Mathf.Max(2f, w));
                }
                GUI.matrix = m;
                GUI.color = old;
                // a puff of splinters where it bites
                if (k.landed && tick - k.bites < 6)
                {
                    float r = size * (0.6f + (tick - k.bites) * 0.15f);
                    Widgets.DrawBoxSolid(new Rect(b.x - 1.5f, b.y - r, 3f, r * 0.5f), new Color(0.8f, 0.7f, 0.5f, 0.6f));
                    Widgets.DrawBoxSolid(new Rect(b.x - r, b.y - 1.5f, r * 0.5f, 3f), new Color(0.8f, 0.7f, 0.5f, 0.6f));
                    Widgets.DrawBoxSolid(new Rect(b.x + r * 0.5f, b.y - 1.5f, r * 0.5f, 3f), new Color(0.8f, 0.7f, 0.5f, 0.6f));
                }
            }
        }
    }
}
