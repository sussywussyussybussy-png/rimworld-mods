// THE DROWNED TOWN HALL (round 1000), a stratum below the unbottom. A town hall sunk whole: a council chamber with a
// horseshoe of benches round the mayor's chair, the mayor's parlour, a register office, a balcony hung with bunting,
// oak parquet (OS_PitTownHallParquet), and in the porch a glass-fronted noticeboard (OS_PitFeature_Noticeboard) with
// every notice still pinned up and none of them read out. Up the stairs the town clock, stopped. By day stamp crabs,
// ballot snails and bunting jellies; at night ribbon eels, minute cuttles, and the mayor shark, which hunts. Very rarely
// the chain-of-office whale.
//  - A NOTICE READ OUT (round 1000). A diver who stands at a noticeboard (within Reach) NoticeLooks looks, once a dive
//    each (postedBy), reads out one of Notices, one the colony has not read out yet if any (PitLog.noticesRead), for
//    whoever it was for. NoticeJoy recreation and OS_PitThought_NoticeRead (+3). The first notice the colony ever reads
//    out, the stopped clock up the stairs strikes once.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitTownHall
    {
        public const string Key = "TownHall", BoardDef = "OS_PitFeature_Noticeboard", Floor = "OS_PitTownHallParquet", WhaleDef = "Fish_Pit_ChainOfOfficeWhale";
        public const float Reach = 2f, NoticeJoy = 0.15f, WhaleReach = 6f;
        public const int NoticeLooks = 2;

        // "what the notice was|who it was for": sixteen notices never read out.
        public static readonly string[] Notices =
        {
            "the opening of the new swimming baths|the whole town, admission one penny",
            "a lost dog, brown, answers to Biscuit|whoever had seen him, and somebody had",
            "the banns of marriage of a baker and a schoolteacher|anyone who knew any just cause, and nobody did",
            "the band concert in the park on Sunday|everybody, weather permitting",
            "the new bus to the next town|those who had never been further than the next town",
            "a reward for a lost wedding ring|whoever found it in the sand",
            "the flower show, with a prize for the largest marrow|the gardeners, who had been growing it all year",
            "the closing of the old mine|the men who had worked it, with the council's thanks",
            "the street party at the end of the war|every street in the town, all on the same day",
            "the rates, to be paid by the end of the month|everybody, and nobody liked it",
            "the free library, open in the evenings|anyone who wanted to read",
            "the lifeboat appeal|the town, to buy a new boat, and they did",
            "the mayor's Christmas party for the children|every child in the town",
            "a meeting about the sea wall|the people along the front, who were worried about the water",
            "the freedom of the town for the old harbour master|the harbour master, at last",
            "the notice put up on the night the water came|nobody knows: the drawing pins are still there, and the paper is gone"
        };

        public static string What(int i) { string s = Notices[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string ForWhom(int i) { string s = Notices[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BoardDef);
            if (def == null) return;
            List<Thing> boards = map.listerThings.ThingsOfDef(def);
            if (boards.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.postedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(boards, p.Position, Reach);
                if (t == null) { mem.noticeNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.noticeNear.TryGetValue(p.thingIDNumber, out n);
                mem.noticeNear[p.thingIDNumber] = ++n;
                if (n < NoticeLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a drawing pin glints*", 3f); continue; }
                mem.noticeNear.Remove(p.thingIDNumber);
                mem.postedBy.Add(p.thingIDNumber);
                ReadOut(p, t, map);
            }
        }

        // ---------------------------------------------------------------- a notice read out (round 1000)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Notices.Length; i++) if (log == null || !log.noticesRead.Contains(What(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Notices.Length);
        }

        static void ReadOut(Pawn p, Thing board, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.noticesRead.Count == 0;
            bool isNew = log != null && !log.noticesRead.Contains(What(i));
            if (isNew) log.noticesRead.Add(What(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += NoticeJoy;
            PitThoughts.Give(p, "OS_PitThought_NoticeRead");
            MoteMaker.ThrowText(board.DrawPos, map, "*hear ye*", 5f);
            Messages.Message(p.LabelShort + " opened the glass front of a noticeboard in the porch of the drowned town hall and took down a notice that was pinned up and never read out: " + What(i) + ", for " + ForWhom(i) + ". " + p.LabelShort + " read it out at last, loud and clear, into the empty porch, the way notices were read out on the steps." + (first ? " And up the stairs, in the tower, the town clock that stopped on the night the water came struck once, as if somebody had been waiting a long time for that." : "") + (isNew ? " (" + log.noticesRead.Count + " of " + Notices.Length + " notices.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
