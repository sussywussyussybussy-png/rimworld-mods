// THE DROWNED TAILOR'S SHOP (round 900), a stratum below the unbottom. A tailor's shop sunk whole: honey-coloured boards
// dusted with chalk (OS_PitTailorBoards), bolts of cloth stacked to the ceiling, tailor's dummies standing about in
// half-finished suits with the tacking still in, tape measures on every hook, a fitting room at the back with a
// three-way mirror, and here and there a long cutting table with cloth and chalk and shears on it
// (OS_PitFeature_CuttingTable). By day pin crabs potter under the tables, tape-measure jellies drift about trailing
// their tapes and thimble snails creep along the table edges; at night shears squid snip along lines nobody can see,
// chalk cuttles draw lines across the floor, and the needle shark hunts along the seams. Very rarely the bolt whale
// swims between the shelves as if it were unrolling.
//  - A FITTING (round 900). A diver who waits at a cutting table (within Reach) FittingLooks looks is measured, by
//    nobody, once a dive each (fittedFor), and from the rail at the back comes one of Suits, made to measure for
//    somebody who never came back to collect it, one the colony has not been fitted with yet if any
//    (PitLog.suitsMeasured); it is let out and taken in until it fits them. They cannot carry it up, so the shop does
//    the next best thing: the worst-worn thing they have on is mended to its full hit points along every seam, and if
//    it is below MendUpTo it is made one quality better. OS_PitThought_Fitted (+3).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitTailor
    {
        public const string Key = "Tailor", TableDef = "OS_PitFeature_CuttingTable", Floor = "OS_PitTailorBoards", WhaleDef = "Fish_Pit_BoltWhale";
        public const float Reach = 1.5f;
        public const int FittingLooks = 2;
        public const QualityCategory MendUpTo = QualityCategory.Masterwork;

        // "the suit|who it was for": sixteen suits made to measure for customers who never came back to collect them.
        public static readonly string[] Suits =
        {
            "a charcoal worsted three-piece|for a Mr Abernethy, who was to be married on the Saturday",
            "a summer suit in cream linen|for somebody who was going abroad, and went",
            "a bottle-green velvet smoking jacket|for a gentleman who gave up smoking the week after he ordered it",
            "a navy blazer with brass buttons|for a boy who was going to sea",
            "a tweed shooting coat with a pocket for everything|for a Colonel Ruddle, who never said what for",
            "a dove-grey morning coat|for a wedding that was called off",
            "a black tailcoat|for a conductor who had one concert left",
            "a waistcoat in gold brocade|for a Mrs Pell, who said it was for a party and never said whose",
            "an overcoat with a velvet collar|for the coldest winter anybody could remember, which never came",
            "a pinstripe double-breasted|for a young man who was going to be somebody in the city",
            "a plain brown suit|for a clerk who wanted, just once, something that fitted",
            "a riding habit in fawn|for a Miss Carrow, who rode every morning, until she didn't",
            "a midnight-blue dinner jacket|for a dance at the end of the pier",
            "a reefer jacket in pilot cloth|for the harbour pilot, measured twice because he could not stand still",
            "a christening gown, very small|the only thing the shop ever made for nothing",
            "The Last Suit|cut to a pattern in the book with no name against it",
        };
        public static string Suit(int i) { string s = Suits[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string For(int i) { string s = Suits[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(TableDef);
            if (def == null) return;
            List<Thing> tables = map.listerThings.ThingsOfDef(def);
            if (tables.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.fittedFor.Contains(p.thingIDNumber)) continue;
                Thing t = Near(tables, p.Position, Reach);
                if (t == null) { mem.fittingNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.fittingNear.TryGetValue(p.thingIDNumber, out n);
                mem.fittingNear[p.thingIDNumber] = ++n;
                if (n < FittingLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*snip*", 3f); continue; }
                mem.fittingNear.Remove(p.thingIDNumber);
                mem.fittedFor.Add(p.thingIDNumber);
                Fitting(p, t, map);
            }
        }

        // ---------------------------------------------------------------- a fitting (round 900)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Suits.Length; i++) if (log == null || !log.suitsMeasured.Contains(Suit(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Suits.Length);
        }

        // The worst-worn thing a pawn has on (lowest share of its hit points), or null.
        static Apparel Worst(Pawn p)
        {
            if (p.apparel == null) return null;
            Apparel worst = null; float least = 2f;
            foreach (Apparel a in p.apparel.WornApparel)
            {
                if (a == null || !a.def.useHitPoints || a.MaxHitPoints <= 0) continue;
                float f = (float)a.HitPoints / a.MaxHitPoints;
                if (f < least) { least = f; worst = a; }
            }
            return worst;
        }

        // Mends a garment to full and makes it one quality better below MendUpTo. Says what was done, or "".
        static string Mend(Apparel a)
        {
            if (a == null) return "";
            bool torn = a.HitPoints < a.MaxHitPoints;
            a.HitPoints = a.MaxHitPoints;
            bool better = false;
            CompQuality q = a.TryGetComp<CompQuality>();
            if (q != null && q.Quality < MendUpTo) { q.SetQuality((QualityCategory)((int)q.Quality + 1), ArtGenerationContext.Colony); better = true; }
            if (!torn && !better) return "";
            return " and while they stood there their " + a.LabelNoCount + " was taken off the hanger behind the curtain " + (torn ? "mended along every seam" : "pressed") + (better ? ", and better made than it ever was" : "") + ".";
        }

        static void Fitting(Pawn p, Thing table, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.suitsMeasured.Contains(Suit(i));
            if (isNew) log.suitsMeasured.Add(Suit(i));
            string mended = Mend(Worst(p));
            PitThoughts.Give(p, "OS_PitThought_Fitted");
            MoteMaker.ThrowText(table.DrawPos, map, "*" + Suit(i) + "*", 4f);
            Messages.Message(p.LabelShort + " stood at the cutting table in the drowned tailor's shop, and the tape measure on it uncurled by itself and went round them, chest and waist and inside leg, and the chalk wrote it down, and from the rail at the back came " + Suit(i) + ", made to measure " + For(i) + ", who never came back to collect it. It was let out and taken in, there and then, until it fitted " + p.LabelShort + " exactly; they could not carry it up, so it went back on the rail" + (mended.Length > 0 ? ";" + mended : ".") + (isNew ? " (" + log.suitsMeasured.Count + " of " + Suits.Length + " suits.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
