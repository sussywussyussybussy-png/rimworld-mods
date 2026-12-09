// THE DROWNED PAWNSHOP (round 960), a stratum below the unbottom. A pawnbroker's shop sunk whole: worn boards
// (OS_PitPawnshopBoards), three brass balls over the door gone green, a long counter with a brass grille and a little
// window in it (OS_PitFeature_PawnCounter), the broker's ledger open on the counter, and shelves to the ceiling of things
// pledged and never redeemed, each with a pledge ticket tied on with string. By day ticket crabs, ledger snails and
// three-ball jellies like the sign over the door; at night grille eels, tallow cuttles banded with candle-light, and the
// broker shark, which hunts. Very rarely the pledge whale, ledger-green and spotted with gold.
//  - A PLEDGE REDEEMED (round 960). A diver who stands at the counter (within Reach) CounterLooks looks, once a dive each
//    (redeemedBy), finds the ticket for one of the things on the shelves in the ledger, one of Pledges, one the colony has
//    not redeemed yet if any (PitLog.pledgesRedeemed), and redeems it, with nothing, since nobody is there to pay, and
//    takes it down and holds it a moment, and puts it back for whoever pawned it. RedeemJoy recreation and
//    OS_PitThought_Redeemed (+3).
//  - THE GRILLE (round 961). A diver at the counter (within GrilleReach) is behind the brass grille, and anything hunting
//    that comes within GrilleBite of them puts its teeth into the grille instead: CLANG, and it hangs off the brass,
//    stunned for GrilleStun ticks. Each hunter only once every GrilleCool ticks (grilleBit), so a diver can stand there a
//    while but not for ever.
//  - THE BROKER'S EYE (round 962). The broker shark prices whatever it hunts: what a diver is wearing, carrying and holding
//    (Worth, market value). A diver worth less than CheapBelow is not worth its trouble, and it sees them only CheapSight
//    as well; a diver worth more than DearAbove it wants, and sees DearSight as well. The first time it prices each diver
//    in a dive (brokerValued) the player is told which, so a diver can go down with little on them.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitPawnshop
    {
        public const string Key = "Pawnshop", CounterDef = "OS_PitFeature_PawnCounter", Floor = "OS_PitPawnshopBoards", WhaleDef = "Fish_Pit_PledgeWhale";
        public const float Reach = 2f, RedeemJoy = 0.15f;
        public const int CounterLooks = 2;
        public const float GrilleReach = 1.5f, GrilleBite = 2.5f;
        public const int GrilleStun = 240, GrilleCool = 1500;
        public const string SharkDef = "Fish_Pit_BrokerShark";
        public const float CheapBelow = 400f, DearAbove = 2500f, CheapSight = 0.3f, DearSight = 1.5f;

        // "what was pawned|by whom, and why": sixteen pledges on the shelves that nobody ever came back for.
        public static readonly string[] Pledges =
        {
            "a wedding ring|pawned by a young wife to pay the doctor, the winter the baby was ill, and the baby got better",
            "a fiddle in a cardboard case|pawned by a street player for the rent, who meant to have it back by Saturday",
            "a medal for gallantry|pawned by an old sailor to bury his brother properly, with a stone",
            "a good Sunday coat|pawned every Monday and redeemed every Saturday for nine years, until one Saturday it was not",
            "a set of carpenter's tools|pawned by a man who had found work in another town and needed the fare to get there",
            "a child's christening cup|pawned by a grandmother to buy her grandson his first pair of boots",
            "a pocket watch with a cracked glass|pawned by a clerk who could not afford to be late, and was, ever after",
            "a box of letters|pawned for almost nothing by a woman who could not bear to burn them and could not bear to keep them",
            "a sea chest|pawned by a boy going to sea, to buy the things the sea chest was for",
            "a bird in a cage, stuffed|pawned by a widow, who had loved it when it sang",
            "a pair of dancing shoes|pawned by a girl the night before her first dance, to buy the dress",
            "a brass telescope|pawned by an astronomer who swore he would want it back when the comet came",
            "a mangle|pawned by a washerwoman to pay a fine for her son, who had done nothing",
            "a doll with a china face|pawned by a little girl herself, who stood on tiptoe at the counter, for her mother",
            "a wedding dress, folded in paper|pawned the week after a wedding that did not happen",
            "the broker's own keys|left on the counter on the night the water came, with the shop unlocked, and a note: back soon"
        };

        public static string What(int i) { string s = Pledges[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Why(int i) { string s = Pledges[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(CounterDef);
            if (def == null) return;
            List<Thing> counters = map.listerThings.ThingsOfDef(def);
            if (counters.Count == 0) return;
            Grille(map, mem, counters);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.redeemedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(counters, p.Position, Reach);
                if (t == null) { mem.pawnNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.pawnNear.TryGetValue(p.thingIDNumber, out n);
                mem.pawnNear[p.thingIDNumber] = ++n;
                if (n < CounterLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a ticket*", 3f); continue; }
                mem.pawnNear.Remove(p.thingIDNumber);
                mem.redeemedBy.Add(p.thingIDNumber);
                Redeem(p, t, map);
            }
        }

        // ---------------------------------------------------------------- a pledge redeemed (round 960)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Pledges.Length; i++) if (log == null || !log.pledgesRedeemed.Contains(What(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Pledges.Length);
        }

        static void Redeem(Pawn p, Thing counter, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.pledgesRedeemed.Contains(What(i));
            if (isNew) log.pledgesRedeemed.Add(What(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += RedeemJoy;
            PitThoughts.Give(p, "OS_PitThought_Redeemed");
            MoteMaker.ThrowText(counter.DrawPos, map, "*redeemed*", 5f);
            Messages.Message(p.LabelShort + " stood at the counter of the drowned pawnshop and found a pledge in the broker's ledger that was never redeemed: " + What(i) + ", " + Why(i) + ". " + p.LabelShort + " took it down from the shelf and held it a while, and wrote REDEEMED across the ticket, and put it back for whoever pawned it, in case they come." + (isNew ? " (" + log.pledgesRedeemed.Count + " of " + Pledges.Length + " pledges.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the grille (round 961)
        static bool Hunting(Pawn f)
        {
            return f != null && !f.Dead && f.Spawned && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
        }

        static void Grille(Map map, PitMapMemory mem, List<Thing> counters)
        {
            List<Pawn> behind = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                if (!p.Downed && Near(counters, p.Position, GrilleReach) != null) { if (behind == null) behind = new List<Pawn>(); behind.Add(p); }
            if (behind == null) return;
            int now = Find.TickManager.TicksGame;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                if (!Hunting(a)) continue;
                int last;
                if (mem.grilleBit.TryGetValue(a.thingIDNumber, out last) && now - last < GrilleCool) continue;
                Pawn d = null;
                for (int i = 0; i < behind.Count; i++) if (behind[i].Position.InHorDistOf(a.Position, GrilleBite)) { d = behind[i]; break; }
                if (d == null) continue;
                mem.grilleBit[a.thingIDNumber] = now;
                try { if (a.stances != null) a.stances.stunner.StunFor(GrilleStun, d, false, false); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPawnshop.Grille: " + e, 81224243); } catch { } }
                MoteMaker.ThrowText(a.DrawPos, map, "*CLANG*", 4f);
                Messages.Message("Something hunting came for " + d.LabelShort + " at the counter of the drowned pawnshop, and got the brass grille in its teeth instead, as a good many people must once have wanted to, and hung there off it, stunned.", new LookTargets(a), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the broker's eye (round 962)
        public static float Worth(Pawn d)
        {
            float v = 0f;
            if (d.apparel != null) foreach (Apparel a in d.apparel.WornApparel) v += a.MarketValue;
            if (d.equipment != null) foreach (ThingWithComps t in d.equipment.AllEquipmentListForReading) v += t.MarketValue;
            if (d.inventory != null) foreach (Thing t in d.inventory.innerContainer) v += t.MarketValue * t.stackCount;
            return v;
        }

        public static float Priced(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null || f.def.defName != SharkDef) return 1f;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return 1f;
            float w = Worth(d);
            float m = w < CheapBelow ? CheapSight : w > DearAbove ? DearSight : 1f;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem != null && !mem.brokerValued.Contains(d.thingIDNumber))
            {
                mem.brokerValued.Add(d.thingIDNumber);
                MoteMaker.ThrowText(f.DrawPos, map, "*" + ((int)w).ToString() + "*", 4f);
                Messages.Message("The broker shark in the drowned pawnshop looked " + d.LabelShort + " over with its cold eye, the way the broker must have looked over everything that came across the counter, and priced them at " + ((int)w).ToString() + " silver for what they had on and about them. " + (m < 1f ? "Not worth its trouble: it will hardly look at them." : m > 1f ? "It wants that: it will be watching for them." : "Worth a look, no more."), new LookTargets(d), m > 1f ? MessageTypeDefOf.ThreatSmall : MessageTypeDefOf.NeutralEvent, false);
            }
            return m;
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
