// The backup driver for the anomalies' minds. Some mods throttle or pause the ticking of things on a map (RimExodus /
// DeltaV map tick rates, among others) while the map itself keeps ticking. An anomaly whose own tick has not run for
// a while is driven from here, on the map's tick, so it still thinks. Also the helper every anomaly uses instead of
// IsHashIntervalTick, which only fires on exact multiples of its interval and so can be skipped forever.
// And every frame it draws the long bodies (LongBody.cs) of the map being looked at: from here, not from each pawn's
// own drawing, because a pawn off the edge of the view is not drawn at all and its body may still be in it.
using System;
using System.Collections.Generic;
using Verse;

namespace OpenSeas.Tides
{
    public class TideDriver : MapComponent
    {
        public TideDriver(Map map) : base(map) { }

        readonly List<TideEntity> longs = new List<TideEntity>();
        readonly List<RimWorld.Building_HoldingPlatform> platforms = new List<RimWorld.Building_HoldingPlatform>();
        int longsAt = -9999;
        static ThingDef greatVault;
        static bool vaultLooked;

        public override void MapComponentTick()
        {
            int now = Find.TickManager.TicksGame;
            if (now % 15 != 0) return;
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (p == null || p.Dead || !p.Spawned) continue;
                TideEntity c = p.TryGetComp<TideEntity>();
                if (c == null) continue;
                if (c.lastCompTick >= 0 && now - c.lastCompTick < 45) continue;      // its own ticks are running
                c.Drive(true);
            }
        }

        public override void MapComponentUpdate()
        {
            Map viewed = Find.CurrentMap;
            if (viewed == null) return;
            try { if (viewed != map && Decks.Root(viewed) != map) return; } catch (Exception) { if (viewed != map) return; }
            if (RimWorld.Planet.WorldRendererUtility.WorldRendered) return;
            int frame = UnityEngine.Time.frameCount;
            if (frame - longsAt >= 20 || frame < longsAt)
            {
                longsAt = frame;
                longs.Clear();
                IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < pawns.Count; i++)
                {
                    Pawn p = pawns[i];
                    if (p == null || !LongBodyPatch.HasLongBody(p.def)) continue;
                    TideEntity c = p.TryGetComp<TideEntity>();
                    if (c != null && c.HasBody) longs.Add(c);
                }
                // and the ordinary holding platforms that hold one whose body is drawn there too (a spread, the bell...)
                platforms.Clear();
                List<Building> all = map.listerBuildings.allBuildingsColonist;
                for (int i = 0; i < all.Count; i++)
                {
                    RimWorld.Building_HoldingPlatform hp = all[i] as RimWorld.Building_HoldingPlatform;
                    if (hp == null || !hp.Spawned || hp.def.defName == "OS_Tide_GreatVault") continue;
                    Pawn held = hp.HeldPawn;
                    if (held != null && LongBodyPatch.HasLongBody(held.def) && LongBodyPatch.HeldBodyDrawn(held)) platforms.Add(hp);
                }
            }
            for (int i = 0; i < platforms.Count; i++)
            {
                RimWorld.Building_HoldingPlatform hp = platforms[i];
                Pawn held = hp == null || !hp.Spawned ? null : hp.HeldPawn;
                TideEntity hc = held == null ? null : held.TryGetComp<TideEntity>();
                if (hc == null) continue;
                try
                {
                    int side = Math.Max(1, Math.Min(hp.def.size.x, hp.def.size.z));
                    if (hc.Spread != null) hc.Spread.DrawHeld(hp.DrawPos, side);
                    else if (hc.Big != null && hc.Big.HeldOnAny) hc.Big.DrawHeldSmall(hp.DrawPos, side);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] " + hc.Species + " held body drawing: " + e, hc.Species.GetHashCode() ^ 0x5C); }
            }
            // those held on a great vault lie coiled on it
            if (!vaultLooked) { vaultLooked = true; greatVault = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Tide_GreatVault"); }
            if (greatVault != null)
            {
                List<Thing> vaults = map.listerThings.ThingsOfDef(greatVault);
                for (int i = 0; i < vaults.Count; i++)
                {
                    RimWorld.Building_HoldingPlatform hp = vaults[i] as RimWorld.Building_HoldingPlatform;
                    Pawn held = hp == null ? null : hp.HeldPawn;
                    if (held == null || !LongBodyPatch.HasLongBody(held.def)) continue;
                    TideEntity hc = held.TryGetComp<TideEntity>();
                    if (hc == null || !hc.HasBody) continue;
                    try
                    {
                        if (hc.Long != null) hc.Long.DrawHeld(vaults[i].DrawPos);
                        else if (hc.Big != null) hc.Big.DrawHeld(vaults[i].DrawPos, 6.4f);
                        else hc.Spread.DrawHeld(vaults[i].DrawPos, 7);
                    }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] " + hc.Species + " held body drawing: " + e, hc.Species.GetHashCode() ^ 0x5B); }
                }
            }
            for (int i = 0; i < longs.Count; i++)
            {
                TideEntity c = longs[i];
                if (c == null || c.parent == null || !c.parent.Spawned || c.parent.Map != map) continue;
                try { if (c.Long != null) c.Long.Draw(); else if (c.Big != null) c.Big.Draw(); else c.Spread.Draw(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] " + c.Species + " body drawing: " + e, c.Species.GetHashCode() ^ 0x5A); }
            }
        }
    }

    public static class TideTime
    {
        static readonly Dictionary<long, int> last = new Dictionary<long, int>();

        // True at most once per interval for this thing, and never skipped for good when ticks are skipped.
        public static bool Due(Thing t, int interval)
        {
            if (t == null) return false;
            int now = Find.TickManager.TicksGame;
            long key = ((long)t.thingIDNumber << 16) ^ interval;
            int at;
            if (!last.TryGetValue(key, out at) || at > now) { last[key] = now - (t.thingIDNumber % interval); return false; }
            if (now - at < interval) return false;
            last[key] = now;
            return true;
        }

        // The same for map-wide things (no thing to key on).
        public static bool Due(int key, int interval)
        {
            int now = Find.TickManager.TicksGame;
            long k = ((long)key << 16) ^ interval ^ 0x7ab1L << 48;
            int at;
            if (!last.TryGetValue(k, out at) || at > now) { last[k] = now; return false; }
            if (now - at < interval) return false;
            last[k] = now;
            return true;
        }
    }
}
