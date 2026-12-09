// THE DROWNED WAXWORKS (round 940), a stratum below the unbottom. A waxworks sunk whole: red carpet gone dark with the
// water and spotted with drips (OS_PitWaxworksCarpet), velvet ropes on brass posts, and a long gallery of wax figures
// on low plinths (OS_PitFeature_WaxFigure) of people nobody remembers any more, their faces gone soft and running,
// with a faded card at the feet of each; glass eyes in a tray, a chamber of horrors behind a curtain, and a workshop at
// the back where the heads were made. By day wick crabs walk about with a little flame on their backs, drip jellies
// hang like drops of candle wax and seal snails creep along the ropes; at night mould squid, likeness cuttles that take
// a face, and the curtain shark, which hunts from behind the curtain. Very rarely the effigy whale goes by, slowly, as
// if it had been made.
//  - A FIGURE NAMED (round 940). A diver who stands at a wax figure (within Reach) FigureLooks looks, once a dive each
//    (figuredBy), stoops to read the faded card at its feet, and makes out a name, and who they were: one of Figures,
//    one the colony has not named yet if any (PitLog.figuresNamed). Somebody remembers them now. NameJoy recreation and
//    OS_PitThought_Named (+3).
//  - STOCK STILL (round 941). A diver who stands stock still within StillReach of a wax figure, for StillTicks or
//    more (stillSince), is taken for one of the figures: nothing that hunts starts a hunt on them while they keep still
//    (PitWaxworks.Still, per pair, in PitHunt). All but the curtain shark, which lives in the chamber of horrors among
//    the figures, and knows every one of them, and knows which one is new.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitWaxworks
    {
        public const string Key = "Waxworks", FigureDef = "OS_PitFeature_WaxFigure", Floor = "OS_PitWaxworksCarpet", WhaleDef = "Fish_Pit_EffigyWhale";
        public const float Reach = 1.5f, NameJoy = 0.15f;
        public const int FigureLooks = 2;
        public const string SharkDef = "Fish_Pit_CurtainShark";
        public const float StillReach = 2f;
        public const int StillTicks = 300;

        // "who they were|what the card says they did": sixteen wax figures whose names the water washed off.
        public static readonly string[] Figures =
        {
            "Captain Ada Merriweather|who brought the lifeboat in through the great storm, three times in one night",
            "Signor Tullio, the Human Cannonball|who was fired across the harbour every Sunday for eleven summers and never once got wet",
            "Old Bess|who sold whelks on the front for sixty years, and gave the last of them away free",
            "Doctor Penhallow|who went out in every weather to every house, and never sent a bill to anyone who could not pay",
            "The Infant Prodigy|who played the church organ at four years old, with her feet nowhere near the pedals",
            "Harold Strand, Champion Swimmer|who swam the bay in fog, for a bet, and won a pork pie",
            "Mrs Agnes Pike|who taught three generations of the town to read, and would not hear a word against any of them",
            "Bruno the Strongman|who lifted a horse, and the cart, and the driver, and set them all down very gently",
            "The Carnival Queen|crowned every summer, a different girl each year, the same paper crown",
            "Constable Fry|who never arrested anybody in thirty years, and talked them all round instead",
            "Madame Zora|who read palms on the pier and told everyone they would live a long and happy life",
            "The Unknown Sailor|who came ashore one winter with no name, and stayed forty years, and was loved",
            "Lord Mayor Twelvetrees|who opened the pier, and cut the ribbon, and fell off the end of it",
            "Little Tom Lantern|who found the children lost in the caves and led them out singing",
            "The Lighthouse Keeper's Wife|who kept the lamp lit for a month alone while he was ill, and told nobody",
            "The Last Figure|who was still being made on the night the water came; nobody knows yet whose face it was to have"
        };

        public static string Name(int i) { string s = Figures[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Card(int i) { string s = Figures[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(FigureDef);
            if (def == null) return;
            List<Thing> figures = map.listerThings.ThingsOfDef(def);
            if (figures.Count == 0) return;
            StandStill(map, mem, figures);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.figuredBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(figures, p.Position, Reach);
                if (t == null) { mem.figureNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.figureNear.TryGetValue(p.thingIDNumber, out n);
                mem.figureNear[p.thingIDNumber] = ++n;
                if (n < FigureLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*drip*", 3f); continue; }
                mem.figureNear.Remove(p.thingIDNumber);
                mem.figuredBy.Add(p.thingIDNumber);
                NameFigure(p, t, map);
            }
        }

        // ---------------------------------------------------------------- a figure named (round 940)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Figures.Length; i++) if (log == null || !log.figuresNamed.Contains(Name(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Figures.Length);
        }

        static void NameFigure(Pawn p, Thing figure, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.figuresNamed.Contains(Name(i));
            if (isNew) log.figuresNamed.Add(Name(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += NameJoy;
            PitThoughts.Give(p, "OS_PitThought_Named");
            MoteMaker.ThrowText(figure.DrawPos, map, "*" + Name(i) + "*", 5f);
            Messages.Message(p.LabelShort + " stood a while in front of a wax figure in the drowned waxworks, its face gone soft and running, and stooped to read the faded card at its feet, and made it out at last: " + Name(i) + ", " + Card(i) + ". Somebody remembers them now." + (isNew ? " (" + log.figuresNamed.Count + " of " + Figures.Length + " figures.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- stock still (round 941)
        static void StandStill(Map map, PitMapMemory mem, List<Thing> figures)
        {
            int now = Find.TickManager.TicksGame;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                bool still = !p.Downed && (p.pather == null || !p.pather.Moving) && Near(figures, p.Position, StillReach) != null;
                if (!still) { mem.stillSince.Remove(p.thingIDNumber); continue; }
                int since;
                if (!mem.stillSince.TryGetValue(p.thingIDNumber, out since)) { mem.stillSince[p.thingIDNumber] = now; continue; }
                if (now - since >= StillTicks && !mem.stillTold.Contains(p.thingIDNumber))
                {
                    mem.stillTold.Add(p.thingIDNumber);
                    MoteMaker.ThrowText(p.DrawPos, map, "*stock still*", 4f);
                    Messages.Message(p.LabelShort + " has stood stock still among the wax figures of the drowned waxworks long enough to be taken for one of them. While they keep still, nothing hunting down here will know them from the rest: nothing but the curtain shark, which knows every figure in the place.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                }
            }
        }

        // True while a diver has stood still among the figures for StillTicks, against anything but the curtain shark.
        public static bool Still(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null || f.def.defName == SharkDef) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            if (d.pather != null && d.pather.Moving) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int since;
            return mem != null && mem.stillSince.TryGetValue(d.thingIDNumber, out since) && Find.TickManager.TicksGame - since >= StillTicks;
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
