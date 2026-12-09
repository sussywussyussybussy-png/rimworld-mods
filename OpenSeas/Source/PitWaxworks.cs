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
//  - A LIKENESS (round 942). At night, when something is hunting within LikeWatch of a diver who is within LikeReach
//    of a likeness cuttle, once a dive each cuttle (likenessUsed), the cuttle looks at the diver for a long moment and
//    its skin takes on their face, exactly, and it turns and swims off down the gallery with it: and everything that was
//    hunting within LikeWatch of the diver stops (RecoverFromState) and goes after the face instead (a Goto job to
//    where the cuttle went, LikeLead cells beyond it). The diver is saved by it, and does not like it at all:
//    OS_PitThought_MyFace (-1). ErrorOnce 81224228.
//  - BEHIND THE CURTAIN (round 943). The curtain shark lives behind the curtain of the chamber of horrors, in the
//    dark, and it cannot abide a light: it will not start a hunt on a diver who is within CandleReach of a wick crab,
//    whose waxy shells give off a little warm glow, like a candle just lit (PitWaxworks.Candlelit, per pair, in
//    PitHunt; only the curtain shark). The first time one is hunting on the layer in a dive (curtainWarned), the divers
//    are told: keep near the wick crabs.
//  - SOFT WAX (round 944). Once a dive (softDone), at SoftHour, if a diver is on the layer, a warm current comes through
//    the drowned waxworks and every figure in the place goes soft, and slumps, and runs, and the floor between them is
//    all soft wax: every hunter on the layer is stuck in it, OS_PitWaxed, much slower for a while. But while the
//    figures are slumped (softUntil, SoftTicks), a diver standing up straight among them is plain to see, and standing
//    still fools nothing (PitWaxworks.Still is off). ErrorOnce 81224229.
//  - SET IN PLASTER (round 945). At night a hunter that comes within MouldReach of a mould squid while a diver is within
//    MouldWatch, once a dive each squid (mouldUsed), has the squid wrap its chalky arms round it as if to take a cast,
//    and let go, and leave it set in a plaster mould: it cannot move for CastStun (stunned), and when it cracks its way
//    out there is a perfect hollow cast of it left on the floor, for a moment, before it crumbles. ErrorOnce 81224230.
//  - THE GLASS EYES (round 946). Every wax figure has glass eyes, and they turn. When something starts a hunt on a diver
//    who is within EyesReach of a wax figure, the glass eyes of the figures all swivel, click, to look at it, and the
//    diver sees them do it and knows where to look: they are forewarned (OS_PitForewarned, as from the type crabs),
//    quicker on their feet for a while (PitWaxworks.EyesTurn, called from PitHunt when a hunt starts).
//  - THE SEAL (round 947). By day a diver who comes within SnailReach of a seal snail, once a dive each snail
//    (sealUsed), can pick it up, and it is warm, and soft on the underside as sealing wax just melted; and if there is a
//    wax figure within SealReach they press it to the faded card at the figure's feet, as you would seal a letter, and
//    when they lift it the card has come up clear: a figure named, one the colony has not named yet if any
//    (PitLog.figuresNamed), and OS_PitThought_Named.
//  - THE EFFIGY (round 948). The first time a diver comes within WhaleReach of the effigy whale in a dive (effigySeen),
//    it goes by along the gallery so slowly and so still that it might have been made, and as it passes every figure it
//    goes by turns its head to watch it, and the faded cards at their feet come up clear in its pale light: every diver
//    on the layer reads one, one each, one the colony has not named yet if any (the quickest way through the sixteen).
//    NameJoy and OS_PitThought_Named for each.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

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
        public const string CuttleDef = "Fish_Pit_LikenessCuttle";
        public const float LikeReach = 3f, LikeWatch = 15f;
        public const int LikeLead = 12;
        public const string CrabDef = "Fish_Pit_WickCrab";
        public const float CandleReach = 4f;
        public const int SoftHour = 13, SoftTicks = 5000;
        public const string WaxedDef = "OS_PitWaxed";
        public const string SquidDef = "Fish_Pit_MouldSquid";
        public const float MouldReach = 3f, MouldWatch = 12f;
        public const int CastStun = 1500;
        public const float EyesReach = 6f;
        public const string SnailDef = "Fish_Pit_SealSnail";
        public const float SnailReach = 1.5f, SealReach = 8f;
        public const float WhaleReach = 6f;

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
            if (PitBiomes.NightNow()) { Likeness(map, mem); Mould(map, mem); }
            if (!mem.curtainWarned) CurtainWarn(map, mem);
            if (!mem.effigySeen) Effigy(map, mem);
            if (!mem.softDone && GenLocalDate.HourOfDay(map) == SoftHour) SoftWax(map, mem);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(FigureDef);
            if (def == null) return;
            List<Thing> figures = map.listerThings.ThingsOfDef(def);
            if (figures.Count == 0) return;
            StandStill(map, mem, figures);
            if (!PitBiomes.NightNow()) Seal(map, mem, figures);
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

        // ---------------------------------------------------------------- a likeness (round 942)
        static bool Hunting(Pawn f)
        {
            return f != null && !f.Dead && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
        }

        static void Likeness(Map map, PitMapMemory mem)
        {
            List<Pawn> cuttles = PitLido.Alive(map, CuttleDef);
            if (cuttles.Count == 0) return;
            List<Pawn> hunters = null;
            foreach (Pawn c in cuttles)
            {
                if (mem.likenessUsed.Contains(c.thingIDNumber)) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(c.Position, LikeReach)) { d = p; break; }
                if (d == null) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
                    if (hunters.Count == 0) return;
                }
                var after = new List<Pawn>();
                foreach (Pawn h in hunters) if (h.Position.InHorDistOf(d.Position, LikeWatch)) after.Add(h);
                if (after.Count == 0) continue;
                mem.likenessUsed.Add(c.thingIDNumber);
                Pawn diver = d;
                IntVec3 away;
                if (!CellFinder.TryFindRandomCellNear(c.Position, map, LikeLead * 2, x => x.Standable(map) && !x.InHorDistOf(diver.Position, LikeLead), out away)) away = c.Position;
                foreach (Pawn h in after)
                {
                    hunters.Remove(h);
                    try
                    {
                        h.MentalState.RecoverFromState();
                        if (h.jobs != null) h.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, away), JobCondition.InterruptForced);
                    }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitWaxworks.Likeness: " + e, 81224228); } catch { } }
                }
                PitThoughts.Give(diver, "OS_PitThought_MyFace");
                MoteMaker.ThrowText(c.DrawPos, map, "*" + diver.LabelShort + "?*", 5f);
                Messages.Message("A likeness cuttle in the drowned waxworks looked at " + diver.LabelShort + " for a long moment, and its skin took on their face, exactly, and it turned and swam off down the gallery with it. " + (after.Count == 1 ? "The thing that was hunting " + diver.LabelShort + " went" : "The " + after.Count + " things that were hunting near " + diver.LabelShort + " went") + " after the face. " + diver.LabelShort + " is safe, and did not like it at all.", new LookTargets(diver), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the effigy (round 948)
        static void Effigy(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.effigySeen = true;
                PitLog log = PitLog.Get;
                var read = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.figuresNamed.Contains(Name(i));
                    if (isNew) log.figuresNamed.Add(Name(i));
                    read.Add(p.LabelShort + " read " + Name(i) + (isNew ? " (new)" : ""));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += NameJoy;
                    PitThoughts.Give(p, "OS_PitThought_Named");
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*the effigy*", 6f);
                Messages.Message("The effigy whale went by along the gallery of the drowned waxworks, so slowly and so still that it might have been made, and as it passed, every wax figure turned its head to watch it go, and the faded cards at their feet came up clear in its pale light, and everyone down there read one. " + string.Join("; ", read.ToArray()) + "." + (log != null ? " (" + log.figuresNamed.Count + " of " + Figures.Length + " figures.)" : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the seal (round 947)
        static void Seal(Map map, PitMapMemory mem, List<Thing> figures)
        {
            List<Pawn> snails = PitLido.Alive(map, SnailDef);
            if (snails.Count == 0) return;
            foreach (Pawn s in snails)
            {
                if (mem.sealUsed.Contains(s.thingIDNumber)) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(s.Position, SnailReach)) { d = p; break; }
                if (d == null) continue;
                Thing fig = Near(figures, d.Position, SealReach);
                if (fig == null) continue;
                mem.sealUsed.Add(s.thingIDNumber);
                int i = Pick();
                PitLog log = PitLog.Get;
                bool isNew = log != null && !log.figuresNamed.Contains(Name(i));
                if (isNew) log.figuresNamed.Add(Name(i));
                PitThoughts.Give(d, "OS_PitThought_Named");
                MoteMaker.ThrowText(fig.DrawPos, map, "*" + Name(i) + "*", 5f);
                Messages.Message(d.LabelShort + " picked up a seal snail in the drowned waxworks, warm and soft underneath as sealing wax just melted, and pressed it to the faded card at the feet of a wax figure, as you would seal a letter; and when they lifted it the card had come up clear: " + Name(i) + ", " + Card(i) + "." + (isNew ? " (" + log.figuresNamed.Count + " of " + Figures.Length + " figures.)" : ""), new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the glass eyes (round 946)
        public static void EyesTurn(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null || d.health == null) return;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(FigureDef);
            if (def == null) return;
            Thing fig = Near(map.listerThings.ThingsOfDef(def), d.Position, EyesReach);
            if (fig == null) return;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(PitPrinter.ForewarnedDef);
            if (hd != null && !d.health.hediffSet.HasHediff(hd)) d.health.AddHediff(hd);
            MoteMaker.ThrowText(fig.DrawPos, map, "*click*", 4f);
            Messages.Message("The glass eyes of every wax figure near " + d.LabelShort + " swivelled, click, all at once, to look at " + f.LabelShort + ", and " + d.LabelShort + " saw them do it and knew where to look. They are forewarned, and quicker on their feet for a while.", new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---------------------------------------------------------------- set in plaster (round 945)
        static void Mould(Map map, PitMapMemory mem)
        {
            List<Pawn> squids = PitLido.Alive(map, SquidDef);
            if (squids.Count == 0) return;
            List<Pawn> hunters = null;
            foreach (Pawn s in squids)
            {
                if (mem.mouldUsed.Contains(s.thingIDNumber)) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
                    if (hunters.Count == 0) return;
                }
                Pawn f = null;
                for (int i = 0; i < hunters.Count; i++) if (hunters[i].Position.InHorDistOf(s.Position, MouldReach)) { f = hunters[i]; break; }
                if (f == null) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(f.Position, MouldWatch)) { d = p; break; }
                if (d == null) continue;
                mem.mouldUsed.Add(s.thingIDNumber);
                hunters.Remove(f);
                try { if (f.stances != null) f.stances.stunner.StunFor(CastStun, s, false, false); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitWaxworks.Mould: " + e, 81224230); } catch { } }
                FleckMaker.ThrowDustPuff(f.Position, map, 2f);
                MoteMaker.ThrowText(f.DrawPos, map, "*set in plaster*", 5f);
                Messages.Message("A mould squid in the drowned waxworks wrapped its chalky arms round " + f.LabelShort + " as it came for " + d.LabelShort + ", as if to take a cast of it, and let go, and left it set fast in a plaster mould. It will be a while cracking its way out.", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- soft wax (round 944)
        static void SoftWax(Map map, PitMapMemory mem)
        {
            Pawn by = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) { by = p; break; }
            if (by == null) return;
            mem.softDone = true;
            mem.softUntil = Find.TickManager.TicksGame + SoftTicks;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(WaxedDef);
            int stuck = 0;
            if (hd != null)
                foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
                {
                    if (!Hunting(a) || a.health == null || a.health.hediffSet.HasHediff(hd)) continue;
                    try { a.health.AddHediff(hd); stuck++; }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitWaxworks.SoftWax: " + e, 81224229); } catch { } }
                }
            MoteMaker.ThrowText(by.DrawPos, map, "*the wax runs*", 5f);
            Messages.Message("A warm current came through the drowned waxworks at midday, and every figure in the place went soft, and slumped, and ran, kings and lifeboatmen and the famous swimmer all sliding down into their own coats, and the floor between them went to soft wax" + (stuck > 0 ? ": " + (stuck == 1 ? "the one thing that was hunting is" : "the " + stuck + " things that were hunting are") + " stuck in it, and slow" : "") + ". But with the figures slumped, a diver standing up straight among them is plain to see: standing still will fool nothing until the wax sets again.", new LookTargets(by), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---------------------------------------------------------------- behind the curtain (round 943)
        static void CurtainWarn(Map map, PitMapMemory mem)
        {
            foreach (Pawn s in PitLido.Alive(map, SharkDef))
            {
                if (!Hunting(s)) continue;
                mem.curtainWarned = true;
                Messages.Message("The curtain of the chamber of horrors in the drowned waxworks has moved, and the curtain shark has come out from behind it, hunting. It lives in the dark back there and cannot abide a light: it will not go after anyone near a wick crab, whose waxy shells glow a little, like a candle just lit. Keep near the wick crabs.", new LookTargets(s), MessageTypeDefOf.ThreatSmall, false);
                return;
            }
        }

        // True if the hunter is the curtain shark and the diver is within CandleReach of a wick crab's glow.
        public static bool Candlelit(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null || f.def.defName != SharkDef) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            foreach (Pawn c in PitLido.Alive(map, CrabDef)) if (c.Position.InHorDistOf(d.Position, CandleReach)) return true;
            return false;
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
            if (mem != null && Find.TickManager.TicksGame < mem.softUntil) return false;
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
