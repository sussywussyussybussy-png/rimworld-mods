// The Beachcomber under the sea (Deep.Is: Ocean Floor's sea floor, Ocean Overhaul's seabed, a level made by a dive).
//
// Down there there is no shore to come up on and no deep water to rise out of: all of it is sea floor, and he is
// simply there, whole, walking on it. So:
//   - he walks IN from beyond the edge of the level, along the floor, to open ground near your people (CrabNav:
//     FloorNear, RimCell), and goes out the same way. Where the rim cannot be reached from there (a closed cavern)
//     he digs himself up out of the silt instead, and down into it again, as he does on a beach with no deep water;
//   - he keeps out of rock and out of everything the colony has built: his middle stays four cells clear of both,
//     so he never comes into your rooms, and what he trades for is only what lies out on the open floor;
//   - he comes less often than at the surface (DeepRate), only to a level your people are on, and only colonists
//     who can be out in the water are asked to his dance;
//   - the fight is the fight of the surface (none of it ever needed air), kept to what water and rock allow: the
//     shock of the drop and his bubbles stop at rock, walls and shut doors, and he bursts up out of the floor only
//     where he could have walked;
//   - nothing splashes: silt and bubbles instead (Deep).
// Everything here is used only on such a level; at the surface nothing of it runs.
// C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public partial class CrabSea
    {
        public const float DeepRate = 0.4f;         // how often he comes under the sea, of how often he comes ashore
        const float OffMap = 12f;                    // how far beyond the edge of the level he starts, and ends

        public bool Under { get { return Deep.Is(map); } }

        // Going, he sinks into the ground he stands on: at the surface when he is up on the sand, under the sea when
        // he could not walk out over the rim.
        bool SinksIn { get { return Under ? Cell.InBounds(map) : emerge > 0.4f; } }

        // ------------------------------------------------------------------ when
        // The hour of the day. A level under the sea mostly has no place on the world of its own (a seabase settled
        // on the world has): then the sea over it is asked.
        float HourHere()
        {
            if (!Under) return GenLocalDate.HourFloat(map);
            try { if (map.Tile.Valid) return GenLocalDate.HourFloat(map); } catch (Exception) { }
            try { Map up = Diving.Above(map); if (up != null) return GenLocalDate.HourFloat(up); } catch (Exception) { }
            try { Map home = Find.AnyPlayerHomeMap; if (home != null && home != map && !Deep.Is(home)) return GenLocalDate.HourFloat(home); } catch (Exception) { }
            return GenDate.HourFloat(Find.TickManager.TicksAbs, 0f);
        }

        // Driven off, or shooed away, on the sea over this level: he is not seen under it either until he is over it.
        bool SulkingAbove(int tick)
        {
            try
            {
                CrabSea up = For(Diving.Above(map));
                return up != null && tick < up.quietUntil;
            }
            catch (Exception) { return false; }
        }

        // ------------------------------------------------------------------ where
        // Out of his reach as a trader: under a roof. Under the sea much of the open floor may be roofed with rock
        // as well, so there it is a roofed room that is closed and no bigger than a hall.
        bool Sheltered(IntVec3 c)
        {
            if (!c.Roofed(map)) return false;
            if (!Under) return true;
            Room r = c.GetRoom(map);
            return r == null || (r.ProperRoom && r.CellCount <= 900);
        }

        static Vector3 Middle(IntVec3 c) { return new Vector3(c.x + 0.5f, 0f, c.z + 0.5f); }

        // Where what he drops is laid: his own cell. Under the sea his middle can be beyond the edge of the level
        // (walking in, or out) while a claw of his is still on it and can be hit: then the nearest cell of the map.
        IntVec3 DropCell
        {
            get
            {
                IntVec3 c = Cell;
                if (!Under || c.InBounds(map)) return c;
                IntVec3 open = nav == null || nav.ok == null ? IntVec3.Invalid : nav.NearestOk(c, 8);      // the open floor he came in over
                if (open.IsValid) return open;
                return new IntVec3(Mathf.Clamp(c.x, 2, Mathf.Max(2, map.Size.x - 3)), 0, Mathf.Clamp(c.z, 2, Mathf.Max(2, map.Size.z - 3)));
            }
        }

        // A route that begins (or ends) at the rim of the level is carried on beyond the edge of the map, so that he
        // is seen to walk in, and out.
        void LeadIn(List<Vector3> p, IntVec3 rim)
        {
            Vector3 o = nav.Outward(rim);
            if (o.sqrMagnitude > 0.5f) p.Insert(0, Middle(rim) + o * (nav.ToEdge(rim) + OffMap));
        }

        void LeadOut(List<Vector3> p, IntVec3 rim)
        {
            Vector3 o = nav.Outward(rim);
            if (o.sqrMagnitude > 0.5f) p.Add(Middle(rim) + o * (nav.ToEdge(rim) + OffMap));
        }

        // The way in for a visit: open floor near `near` (or near your people), and a walk to it from the rim. If no
        // such place can be reached from the rim he comes up out of the floor at one that cannot. False if the level
        // has no room for him at all.
        bool DeepRoute(IntVec3 near, bool onlyCrablings)
        {
            IntVec3 like = near.IsValid ? near : ColonyMiddle();
            IntVec3 first = IntVec3.Invalid;
            for (int k = 0; k < 8; k++)
            {
                IntVec3 b = nav.FloorNear(like, near.IsValid ? 0f : 16f + 3f * k);
                if (!b.IsValid) break;
                if (!first.IsValid) first = b;
                if (onlyCrablings) break;
                nav.Flood(b);
                IntVec3 rim = nav.RimCell(false);
                if (!rim.IsValid) continue;
                List<Vector3> p = nav.PathTo(rim);
                if (p == null || p.Count < 1) continue;
                p.Reverse();
                LeadIn(p, rim);
                path = p;
                pos = path[0];
                return true;
            }
            if (!first.IsValid) return false;
            fromSand = true;
            pos = Middle(first);
            path.Add(pos);
            return true;
        }

        // Passing by: in over the rim on one side of the level, across it, and out on another.
        bool PassRouteDeep()
        {
            for (int k = 0; k < 6; k++)
            {
                IntVec3 a = nav.AnyRim();
                if (!a.IsValid) return false;
                nav.Flood(a);
                IntVec3 b = nav.RimCell(true);
                if (!b.IsValid || nav.Dist(b) < 30) continue;
                List<Vector3> p = nav.PathTo(b);
                if (p == null || p.Count < 20) continue;
                LeadIn(p, a);
                LeadOut(p, b);
                path = p;
                pos = path[0];
                peekAt = path.Count / 2;
                // he waves where you can see it: the point of the route nearest your people
                Vector3 mid = ColonyMiddle().ToVector3Shifted();
                float best = float.MaxValue;
                for (int i = 8; i < path.Count - 8; i++)
                {
                    float d = (path[i] - mid).sqrMagnitude;
                    if (d < best) { best = d; peekAt = i; }
                }
                return true;
            }
            return false;
        }

        // After a Flood from where he stands: the way out, to the rim and over it. Null if he cannot get there.
        List<Vector3> RimRoute()
        {
            IntVec3 rim = nav.RimCell(false);
            if (!rim.IsValid) return null;
            List<Vector3> p = nav.PathTo(rim);
            if (p == null || p.Count == 0) return null;
            p[0] = pos;
            LeadOut(p, rim);
            return p;
        }

        // Where he can come up out of the floor near c: only where he could have walked to.
        IntVec3 DeepBurstSpot(IntVec3 c)
        {
            IntVec3 here = nav.NearestOk(Cell, 6);
            if (!here.IsValid) return IntVec3.Invalid;
            nav.Flood(here);
            return nav.NearestReached(c, 8);
        }

        // ------------------------------------------------------------------ rock
        // A hitbox whose place is inside rock or a wall is drawn in towards his middle until it is in the open (his
        // middle always is). One that is off the map is left where it is: Place takes it off.
        Vector3 ClearOfRock(Vector3 v)
        {
            IntVec3 c = CellOf(v);
            if (!c.InBounds(map) || !Deep.Solid(c, map)) return v;
            for (int k = 2; k >= 0; k--)
            {
                Vector3 q = pos + (v - pos) * (k / 3f);
                c = CellOf(q);
                if (c.InBounds(map) && !Deep.Solid(c, map)) return q;
            }
            return new Vector3(-1000f, 0f, -1000f);
        }

        // How far along the way from a to b the water is open: rock, a wall or a shut door stops what goes that way.
        float OpenAlong(Vector3 a, Vector3 b)
        {
            Vector3 d = b - a; d.y = 0f;
            float len = d.magnitude;
            if (len < 0.6f) return len;
            d /= len;
            for (float s = 0.5f; s < len; s += 0.5f)
            {
                IntVec3 c = CellOf(a + d * s);
                if (Deep.Solid(c, map)) return s - 0.5f;
                Building_Door door = c.GetDoor(map);
                if (door != null && !door.Open) return s - 0.5f;
            }
            return len;
        }

        bool ClearLine(Vector3 a, Vector3 b)
        {
            Vector3 d = b - a; d.y = 0f;
            return OpenAlong(a, b) >= d.magnitude - 0.01f;
        }

        // A bubble blown at something behind rock bursts against the rock.
        Vector3 BubbleEnd(Vector3 from, Vector3 to)
        {
            Vector3 d = to - from; d.y = 0f;
            float len = d.magnitude, open = OpenAlong(from, to);
            if (len < 0.6f || open >= len - 0.01f) return to;
            return from + d / len * Mathf.Max(0.5f, open - 1f);       // a cell short of it: what bursts does not reach through a wall
        }

        // ------------------------------------------------------------------ who can dance out there
        static bool fitTried;
        static MethodInfo fitFloor, fitBreath;

        // Can this colonist be out in the water of this level? Whichever sea floor mod made the level is asked, the
        // way a dive asks (Diving.cs). Nobody to ask: yes.
        public bool DeepSafe(Pawn p)
        {
            if (!fitTried)
            {
                fitTried = true;
                try
                {
                    Type brief = AccessTools.TypeByName("Depths.Dialog_DiveBriefing");
                    fitFloor = brief == null ? null : AccessTools.Method(brief, "FitForShelf");
                    Type api = AccessTools.TypeByName("Mermaid.Api.ReefkinApi");
                    fitBreath = api == null ? null : AccessTools.Method(api, "GetWaterBreathing", new[] { typeof(Pawn) });
                }
                catch (Exception e) { Log.Warning("[Open Seas] crab: reading the sea floor mods: " + e.Message); }
            }
            try
            {
                if (fitFloor != null && Diving.KindOf(map) == Diving.OceanFloor)
                {
                    object[] a = { p, null };
                    return (bool)fitFloor.Invoke(null, a);
                }
                if (fitBreath != null) return (float)fitBreath.Invoke(null, new object[] { p }) >= 1f;
            }
            catch (Exception) { }
            return true;
        }

        // ------------------------------------------------------------------ bubbles
        // His breath, and at the dance the whole floor fizzing in time.
        void DeepBreath(int tick)
        {
            if (Find.CurrentMap != map || Hidden || presence < 0.5f) return;
            if (tick % 55 == 0) Deep.Bubbles(ToWorld(Rand.Range(-0.7f, 0.7f), 4.3f), map, 0.5f, Rand.RangeInclusive(1, 3));
            if (moving > 0.02f && tick % 24 == 0) Deep.Silt(ToWorld(Rand.Range(-6f, 6f), Rand.Range(-3.5f, 3f)), map, 1.1f, 1);
        }

        void RaveBubbles()
        {
            if (Find.CurrentMap != map) return;
            float k = RaveK;
            if (k < 0.05f) return;
            float beat = Beat;
            if (modeTick % 4 != 0 || beat - Mathf.Floor(beat) > 0.3f) return;       // a burst on each beat
            for (int i = 0; i < 3; i++)
            {
                float a = Rand.Range(0f, 6.2832f), r = Rand.Range(3f, 14f);
                Deep.Bubbles(pos + new Vector3(Mathf.Sin(a) * r, 0f, Mathf.Cos(a) * r), map, 0.9f, crablingsOnly ? 2 : 3);
            }
        }

        // ------------------------------------------------------------------ what the player is told
        void AnnounceDeep(Visit v, CrabWorld w)
        {
            // where he is bound for (crossing, where he will stop and wave): the end of a crossing is off the map
            Vector3 at = pos;
            if (path.Count > 0) at = path[v == Visit.Pass ? Mathf.Clamp(peekAt, 0, path.Count - 1) : path.Count - 1];
            LookTargets look = new LookTargets(CellOf(at), map);
            switch (v)
            {
                case Visit.Comb:
                    if (!w.seenComb)
                    {
                        w.seenComb = true;
                        Find.LetterStack.ReceiveLetter("The Beachcomber",
                            "Something the size of a barn is walking in along the sea floor, sideways, out of the dark at the edge of the level: a crab, eleven tiles across the shell, hung with barnacles, weed, an anchor and what looks like somebody's sea chest. It clicks its claws at you, twice, and starts turning over the silt.\n\n" +
                            "This is the Beachcomber. He means no harm. He digs things up (and loses interest in half of them), eats bodies that are not yours, and TRADES: he takes things left lying out on the open floor, sticks them on his shell, and leaves something of his own in their place. Keep what you treasure inside your rooms: he is far too big to come in.\n\n" +
                            "Select him to see what he is up to, or to shoo him away. Do not hurt him unless you mean it.",
                            LetterDefOf.NeutralEvent, look);
                    }
                    else Messages.Message(w.grudge > 0 ? "The Beachcomber is back, down here on the sea floor. He has not forgiven you: he will take what he likes and leave nothing." : "The Beachcomber is walking in along the sea floor to comb it.", look, MessageTypeDefOf.NeutralEvent, false);
                    break;
                case Visit.Rave:
                    if (!w.seenRave)
                    {
                        w.seenRave = true;
                        Find.LetterStack.ReceiveLetter("Something is coming along the sea floor, clicking",
                            "The Beachcomber is walking in out of the dark water, and he is not alone: the floor around his legs is alive with crablings, hundreds of them, every one clicking in time.\n\n" +
                            "He has come to dance. Colonists who can be out in the water and have nothing better to do will go and join in, and everyone near enough to watch will be the happier for it for days.",
                            LetterDefOf.PositiveEvent, look);
                    }
                    else Messages.Message("The Beachcomber is coming along the sea floor with his crablings. There will be dancing.", look, MessageTypeDefOf.PositiveEvent, false);
                    break;
                case Visit.Molt:
                    if (!w.seenMolt)
                    {
                        w.seenMolt = true;
                        Find.LetterStack.ReceiveLetter("The Beachcomber has outgrown his shell",
                            "The Beachcomber is hauling himself across the sea floor towards your people, slowly, and his shell has gone dull and split along the back.\n\n" +
                            "He has come to shed it. The old shell will be left where it falls - take it apart for its chitin - and everything he has stuck to it over the years comes off with it. Until his new shell hardens he is soft, slow and easy to kill. He is trusting you.",
                            LetterDefOf.PositiveEvent, look);
                    }
                    else Messages.Message("The Beachcomber is coming along the sea floor to shed his shell.", look, MessageTypeDefOf.PositiveEvent, false);
                    break;
                case Visit.Pass:
                    if (!w.seenPass)
                    {
                        w.seenPass = true;
                        Find.LetterStack.ReceiveLetter("Something is walking on the sea floor",
                            "A crab the size of a barn is crossing the level: wide, flat, eight-legged, and walking sideways. It is not hunting. It seems to be going somewhere.\n\nIt may stop to look at you on its way.",
                            LetterDefOf.NeutralEvent, look);
                    }
                    else Messages.Message("The Beachcomber is crossing the sea floor, on his way somewhere else.", look, MessageTypeDefOf.NeutralEvent, false);
                    break;
            }
        }
    }
}
