// PIT PILGRIMS (round 1227). Once a pit sushi bar stands on the cesspit's beach, every five to eight days (while its
// map is loaded and the bar is open, in its hours, with a host) one to three people of a friendly faction walk in
// to it, and to nowhere else: they have heard of a bar at the top of a hole with no bottom. Each is one of three:
//  - a DIVER, in a pit helmet, come to see the water that goes down further than any sea (tips 30% of the plate);
//  - a COLLECTOR of strange plates, come to say they have eaten here (tips half the plate);
//  - a SEEKER of the deepest fish there is: they tip the whole plate again if the colony has been eight layers down
//    or more, and 30% otherwise.
// They are ordinary visitors in every other way (a visiting lord, seated like anyone), so the bar serves them as it
// does all its guests; the tip is added in Building_SushiBar's bill (SushiBar.cs, PitPilgrims.Tip). Who is a pilgrim
// (by thing id) and when the next ones come are saved here. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace OpenSeas
{
    public class PitPilgrims : GameComponent
    {
        public const int Diver = 0, Collector = 1, Seeker = 2;
        const int Day = 60000;

        Dictionary<int, int> pilgrims = new Dictionary<int, int>();         // thing id -> kind
        int next = -1;

        public PitPilgrims(Game g) { }
        public static PitPilgrims Get { get { return Current.Game == null ? null : Current.Game.GetComponent<PitPilgrims>(); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref next, "osPitPilgrimsNext", -1);
            Scribe_Collections.Look(ref pilgrims, "osPitPilgrims", LookMode.Value, LookMode.Value);
            if (pilgrims == null) pilgrims = new Dictionary<int, int>();
        }

        public override void GameComponentTick()
        {
            int now = Find.TickManager.TicksGame;
            if (now % 2500 != 77) return;
            try
            {
                if (next < 0) { next = now + Rand.Range(5, 9) * Day; return; }
                if (next - now > Day)       // TODAY'S CATCH (round 1282): a rare dish on the board brings them sooner
                {
                    Building_SushiBar b0 = Bar();
                    if (b0 != null && PitCatchBoard.Line(b0.Map) != null) next = now + Rand.Range(Day / 4, Day);
                }
                if (now < next) return;
                Building_SushiBar bar = Bar();
                if (bar == null) return;
                if (Come(bar)) next = now + Rand.Range(5, 9) * Day;
                else next = now + Day / 4;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] pit pilgrims: " + e, 81224451); next = now + Day; }
        }

        static Building_SushiBar Bar()
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(PitBar.BarDef);
            if (def == null) return null;
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
            {
                if (!Cesspit.IsSurface(maps[m])) continue;
                List<Thing> all = maps[m].listerThings.ThingsOfDef(def);
                for (int i = 0; i < all.Count; i++)
                {
                    Building_SushiBar b = all[i] as Building_SushiBar;
                    if (b != null && b.Spawned && b.Faction == Faction.OfPlayer && b.open && b.Hours && b.HostAvailable) return b;
                }
            }
            return null;
        }

        static Faction PickFaction()
        {
            var fs = new List<Faction>();
            foreach (Faction f in Find.FactionManager.AllFactionsVisible)
                if (f != null && !f.IsPlayer && !f.defeated && !f.Hidden && !f.temporary && f.def != null && f.def.humanlikeFaction && !f.HostileTo(Faction.OfPlayer)) fs.Add(f);
            return fs.Count == 0 ? null : fs.RandomElement();
        }

        bool Come(Building_SushiBar bar)
        {
            Map map = bar.Map;
            Faction f = PickFaction();
            if (f == null) return false;
            IntVec3 edge;
            TraverseParms walk = TraverseParms.For(TraverseMode.PassDoors);
            if (!RCellFinder.TryFindRandomPawnEntryCell(out edge, map, CellFinder.EdgeRoadChance_Neutral) || !map.reachability.CanReach(edge, bar.InteractionCell, PathEndMode.OnCell, walk)) return false;
            string catchLine = PitCatchBoard.Line(map);
            int n = Rand.RangeInclusive(1, 3) + (catchLine != null ? 1 : 0);
            var party = new List<Pawn>();
            int[] count = new int[3];
            for (int i = 0; i < n; i++)
            {
                PawnKindDef kind = f.RandomPawnKind();
                if (kind == null) continue;
                Pawn p = PawnGenerator.GeneratePawn(kind, f);
                if (p == null) continue;
                GenSpawn.Spawn(p, CellFinder.RandomClosewalkCellNear(edge, map, 4), map);
                int k = Rand.RangeInclusive(0, 2);
                if (k == Diver) Helmet(p);
                pilgrims[p.thingIDNumber] = k;
                count[k]++;
                party.Add(p);
            }
            if (party.Count == 0) return false;
            LordMaker.MakeNewLord(f, new LordJob_VisitColony(f, bar.InteractionCell, Rand.Range(7000, 12000)), map, party);
            var who = new List<string>();
            if (count[Diver] > 0) who.Add(count[Diver] == 1 ? "a diver come to see water that goes down further than any sea" : count[Diver] + " divers come to see water that goes down further than any sea");
            if (count[Collector] > 0) who.Add(count[Collector] == 1 ? "a collector of strange plates who wants to say they have eaten here" : count[Collector] + " collectors of strange plates who want to say they have eaten here");
            if (count[Seeker] > 0) who.Add(count[Seeker] == 1 ? "someone who has heard that the deepest fish there is comes up this hole" : count[Seeker] + " people who have heard that the deepest fish there is comes up this hole");
            string list = who.Count == 1 ? who[0] : who.Count == 2 ? who[0] + ", and " + who[1] : who[0] + ", " + who[1] + ", and " + who[2];
            Messages.Message("Pit pilgrims of " + f.Name + " have come to " + bar.Label + " and nowhere else: " + list + "."
                + (catchLine != null ? " They have heard what is on today's board: " + catchLine + "." : ""), new LookTargets(party[0]), MessageTypeDefOf.PositiveEvent, false);
            Tidy();
            return true;
        }

        static void Helmet(Pawn p)
        {
            try
            {
                ThingDef h = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitHelmet");
                if (h == null || p.apparel == null || !ApparelUtility.HasPartsToWear(p, h)) return;
                Apparel a = ThingMaker.MakeThing(h, h.MadeFromStuff ? GenStuff.DefaultStuffFor(h) : null) as Apparel;
                if (a != null) p.apparel.Wear(a, true);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a pit pilgrim's helmet: " + e, 81224452); }
        }

        // forget pilgrims who are gone from every map
        void Tidy()
        {
            if (pilgrims.Count < 30) return;
            var here = new HashSet<int>();
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
            {
                IReadOnlyList<Pawn> all = maps[m].mapPawns.AllPawnsSpawned;
                for (int i = 0; i < all.Count; i++) here.Add(all[i].thingIDNumber);
            }
            var gone = new List<int>();
            foreach (KeyValuePair<int, int> kv in pilgrims) if (!here.Contains(kv.Key)) gone.Add(kv.Key);
            for (int i = 0; i < gone.Count; i++) pilgrims.Remove(gone[i]);
        }

        // The extra a pilgrim leaves at the pit bar for a plate that cost them `silver` (0 for anyone else, or elsewhere).
        // Once per pilgrim: they are struck off when they tip.
        public static int Tip(Building_SushiBar bar, Pawn diner, int silver, out string why)
        {
            why = null;
            PitPilgrims g = Get;
            int k;
            if (g == null || bar == null || diner == null || silver <= 0 || bar.def.defName != PitBar.BarDef || !g.pilgrims.TryGetValue(diner.thingIDNumber, out k)) return 0;
            g.pilgrims.Remove(diner.thingIDNumber);
            CesspitDive d = CesspitDive.Get;
            float share = k == Collector ? 0.5f : k == Seeker && d != null && d.deepest >= 8 ? 1f : 0.3f;
            int tip = Mathf.Max(1, Mathf.RoundToInt(silver * share));
            why = k == Diver ? ", and " + tip + " silver more from a pilgrim diver who stood a long while looking down the hole"
                : k == Collector ? ", and " + tip + " silver more from a pilgrim collector who will tell everyone they ate here"
                : share >= 1f ? ", and " + tip + " silver more from a pilgrim who came for the deepest fish there is, and believes they had it"
                : ", and " + tip + " silver more from a pilgrim who came for the deepest fish there is, and wonders if the colony has really gone deep enough";
            return tip;
        }
    }
}
