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
// DIVER-TOURISTS (Reader; Column, columnDivers, columnPaper). When a reviewer prints a column about the cesspit
// (Reviewers.Column), the next pilgrims come within a day or so and one or two of them are the column's readers, in
// pit helmets: they tip 40% of the plate, and the pit bar's host, asked all about the hole over supper, has
// OS_PitThought_ToldTheTourists (+3).
// THE NAME DRAWS THEM (cloud bar round, 13 Dec; Interval, WordOfMouth, sent). The pit bar's reputation brings them
// oftener: every four to seven days from a name of 50, every three to five from 75, and from 75 one more of them comes
// each time. A pilgrim who goes home from a plate of four and a half stars or better sends others: the next party comes
// within a day or two (sent counts them, for the bar's inspect pane).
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
        public const int Diver = 0, Collector = 1, Seeker = 2, Reader = 3;
        const int Day = 60000;

        Dictionary<int, int> pilgrims = new Dictionary<int, int>();         // thing id -> kind
        int next = -1;
        int columnDivers;                   // DIVER-TOURISTS: readers of a column on the cesspit still to come
        string columnPaper;                 // the paper that printed it
        public int sent;                    // THE NAME DRAWS THEM: parties hurried along by a happy pilgrim's word

        public PitPilgrims(Game g) { }
        public static PitPilgrims Get { get { return Current.Game == null ? null : Current.Game.GetComponent<PitPilgrims>(); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref next, "osPitPilgrimsNext", -1);
            Scribe_Collections.Look(ref pilgrims, "osPitPilgrims", LookMode.Value, LookMode.Value);
            if (pilgrims == null) pilgrims = new Dictionary<int, int>();
            Scribe_Values.Look(ref columnDivers, "osPitPilgrimsColumnDivers");
            Scribe_Values.Look(ref columnPaper, "osPitPilgrimsColumnPaper");
            Scribe_Values.Look(ref sent, "osPitPilgrimsSent");
        }

        // A reviewer's column about the cesspit (Reviewers.Column): n readers will come, sooner than pilgrims would.
        public static void Column(string paper, int n)
        {
            PitPilgrims g = Get;
            if (g == null || n <= 0) return;
            g.columnDivers = Math.Min(3, g.columnDivers + n);
            g.columnPaper = paper;
            int now = Find.TickManager.TicksGame;
            if (g.next < 0 || g.next - now > Day) g.next = now + Rand.Range(Day / 3, Day);
        }

        public override void GameComponentTick()
        {
            int now = Find.TickManager.TicksGame;
            if (now % 2500 != 77) return;
            try
            {
                if (next < 0) { next = now + Interval(); return; }
                if (next - now > Day)       // TODAY'S CATCH (round 1282): a rare dish on the board brings them sooner
                {
                    Building_SushiBar b0 = Bar();
                    if (b0 != null && PitCatchBoard.Line(b0.Map) != null) next = now + Rand.Range(Day / 4, Day);
                }
                if (now < next) return;
                Building_SushiBar bar = Bar();
                if (bar == null) return;
                if (Come(bar)) next = now + Interval();
                else next = now + Day / 4;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] pit pilgrims: " + e, 81224451); next = now + Day; }
        }

        // the best name among the colony's pit bars
        public static float BestRep()
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(PitBar.BarDef);
            float best = 0f;
            if (def == null) return 0f;
            foreach (Map m in Find.Maps)
                foreach (Thing t in m.listerThings.ThingsOfDef(def))
                {
                    Building_SushiBar b = t as Building_SushiBar;
                    if (b != null && b.Faction == Faction.OfPlayer && b.reputation > best) best = b.reputation;
                }
            return best;
        }
        public static int Interval()
        {
            float r = BestRep();
            return r >= 75f ? Rand.Range(3 * Day, 5 * Day) : r >= 50f ? Rand.Range(4 * Day, 7 * Day) : Rand.Range(5 * Day, 9 * Day);
        }
        public static string Line()
        {
            PitPilgrims g = Get;
            float r = BestRep();
            string every = r >= 75f ? "every three to five days, and more of them" : r >= 50f ? "every four to seven days" : "every five to nine days (oftener once its name is 50)";
            return "Pilgrims come " + every + "." + (g != null && g.sent > 0 ? " Parties sent by a happy pilgrim's word: " + g.sent + "." : "");
        }
        // a pilgrim goes home pleased: the next party comes sooner. What the review adds.
        public static string WordOfMouth(float stars)
        {
            PitPilgrims g = Get;
            if (g == null || stars < 4.5f) return "";
            int now = Find.TickManager.TicksGame, soon = now + Rand.Range(Day, 2 * Day);
            if (g.next >= 0 && g.next <= soon) return "";
            g.next = soon;
            g.sent++;
            return ", and will send others";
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
            int readers = columnDivers;
            int n = readers > 0 ? readers + Rand.RangeInclusive(0, 1) : Rand.RangeInclusive(1, 3) + (catchLine != null ? 1 : 0) + (bar.reputation >= 75f ? 1 : 0);
            var party = new List<Pawn>();
            int[] count = new int[4];
            for (int i = 0; i < n; i++)
            {
                PawnKindDef kind = f.RandomPawnKind();
                if (kind == null) continue;
                Pawn p = PawnGenerator.GeneratePawn(kind, f);
                if (p == null) continue;
                GenSpawn.Spawn(p, CellFinder.RandomClosewalkCellNear(edge, map, 4), map);
                int k = party.Count < readers ? Reader : Rand.RangeInclusive(0, 2);
                if (k == Diver || k == Reader) Helmet(p);
                pilgrims[p.thingIDNumber] = k;
                count[k]++;
                party.Add(p);
            }
            if (party.Count == 0) return false;
            string paper = columnPaper ?? "the papers";
            if (count[Reader] > 0) { columnDivers = 0; columnPaper = null; }
            LordMaker.MakeNewLord(f, new LordJob_VisitColony(f, bar.InteractionCell, Rand.Range(7000, 12000)), map, party);
            var who = new List<string>();
            if (count[Reader] > 0) who.Add(count[Reader] == 1 ? "a diver-tourist with a helmet under their arm who read about the cesspit in " + paper : count[Reader] + " diver-tourists with helmets under their arms who read about the cesspit in " + paper);
            if (count[Diver] > 0) who.Add(count[Diver] == 1 ? "a diver come to see water that goes down further than any sea" : count[Diver] + " divers come to see water that goes down further than any sea");
            if (count[Collector] > 0) who.Add(count[Collector] == 1 ? "a collector of strange plates who wants to say they have eaten here" : count[Collector] + " collectors of strange plates who want to say they have eaten here");
            if (count[Seeker] > 0) who.Add(count[Seeker] == 1 ? "someone who has heard that the deepest fish there is comes up this hole" : count[Seeker] + " people who have heard that the deepest fish there is comes up this hole");
            string list = who[0];
            for (int i = 1; i < who.Count; i++) list += (i == who.Count - 1 ? ", and " : ", ") + who[i];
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
            float share = k == Collector ? 0.5f : k == Reader ? 0.4f : k == Seeker && d != null && d.deepest >= 8 ? 1f : 0.3f;
            int tip = Mathf.Max(1, Mathf.RoundToInt(silver * share));
            if (k == Reader)
            {
                why = ", and " + tip + " silver more from a diver-tourist who read about the cesspit in the paper and asked the host everything about it over supper";
                try { if (bar.host != null && bar.host.Spawned && bar.host.Map == bar.Map) PitThoughts.Give(bar.host, "OS_PitThought_ToldTheTourists"); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a diver-tourist and the host: " + e, 81237152); }
                return tip;
            }
            why = k == Diver ? ", and " + tip + " silver more from a pilgrim diver who stood a long while looking down the hole"
                : k == Collector ? ", and " + tip + " silver more from a pilgrim collector who will tell everyone they ate here"
                : share >= 1f ? ", and " + tip + " silver more from a pilgrim who came for the deepest fish there is, and believes they had it"
                : ", and " + tip + " silver more from a pilgrim who came for the deepest fish there is, and wonders if the colony has really gone deep enough";
            return tip;
        }
    }
}
