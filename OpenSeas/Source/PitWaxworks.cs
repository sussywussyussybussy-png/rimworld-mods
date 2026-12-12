// THE DROWNED WAXWORKS (round 940), a stratum below the unbottom. A waxworks sunk whole: red carpet gone dark with the
// water and spotted with drips (OS_PitWaxworksCarpet), velvet ropes on brass posts, and a long gallery of wax figures
// on low plinths (OS_PitFeature_WaxFigure) of people nobody remembers any more, their faces gone soft and running,
// with a faded card at the feet of each; glass eyes in a tray, a chamber of horrors behind a curtain, and a workshop at
// the back where the heads were made. By day wick candlefish swim about with a little flame on their backs, drip
// mealybugs hang like drops of candle wax and seal hyraxes creep along the ropes; at night mould house martins, likeness
// shield bugs that take a face, and the curtain Tasmanian devil, which hunts from behind the curtain. Very rarely the
// effigy moa goes by, slowly, as if it had been made.
// Redesign 31 (9 Dec): these were a crab, a jelly, a snail, a squid, a cuttle, a shark and a whale. The defNames stay.
//  - A FIGURE NAMED (round 940). A diver who stands at a wax figure (within Reach) FigureLooks looks, once a dive each
//    (figuredBy), stoops to read the faded card at its feet, and makes out a name, and who they were: one of Figures,
//    one the colony has not named yet if any (PitLog.figuresNamed). Somebody remembers them now. NameJoy recreation and
//    OS_PitThought_Named (+3).
//  - STOCK STILL (round 941). A diver who stands stock still within StillReach of a wax figure, for StillTicks or
//    more (stillSince), is taken for one of the figures: nothing that hunts starts a hunt on them while they keep still
//    (PitWaxworks.Still, per pair, in PitHunt). All but the curtain Tasmanian devil, which lives in the chamber of horrors among
//    the figures, and knows every one of them, and knows which one is new.
//  - A LIKENESS (round 942). At night, when something is hunting within LikeWatch of a diver who is within LikeReach
//    of a likeness shield bug, once a dive each bug (likenessUsed), the bug looks at the diver for a long moment and
//    the face on its back becomes their face, exactly, and it flies off down the gallery with it: and everything that was
//    hunting within LikeWatch of the diver stops (RecoverFromState) and goes after the face instead (a Goto job to
//    where the bug went, LikeLead cells beyond it). The diver is saved by it, and does not like it at all:
//    OS_PitThought_MyFace (-1). ErrorOnce 81224228.
//  - BEHIND THE CURTAIN (round 943). The curtain Tasmanian devil lives behind the curtain of the chamber of horrors, in the
//    dark, and it cannot abide a light: it will not start a hunt on a diver who is within CandleReach of a wick candlefish,
//    whose little flame gives off a warm glow, like a candle just lit (PitWaxworks.Candlelit, per pair, in
//    PitHunt; only the curtain Tasmanian devil). The first time one is hunting on the layer in a dive (curtainWarned), the divers
//    are told: keep near the wick candlefish.
//  - SOFT WAX (round 944). Once a dive (softDone), at SoftHour, if a diver is on the layer, a warm current comes through
//    the drowned waxworks and every figure in the place goes soft, and slumps, and runs, and the floor between them is
//    all soft wax: every hunter on the layer is stuck in it, OS_PitWaxed, much slower for a while. But while the
//    figures are slumped (softUntil, SoftTicks), a diver standing up straight among them is plain to see, and standing
//    still fools nothing (PitWaxworks.Still is off). ErrorOnce 81224229.
//  - SET IN PLASTER (round 945). At night a hunter that comes within MouldReach of a mould house martin while a diver is within
//    MouldWatch, once a dive each martin (mouldUsed), has the martins flock round it and plaster it all over
//    with wet plaster, a beakful at a time, as martins build a nest, and leave it set in a plaster mould: it cannot move for CastStun (stunned), and when it cracks its way
//    out there is a perfect hollow cast of it left on the floor, for a moment, before it crumbles. ErrorOnce 81224230.
//  - THE GLASS EYES (round 946). Every wax figure has glass eyes, and they turn. When something starts a hunt on a diver
//    who is within EyesReach of a wax figure, the glass eyes of the figures all swivel, click, to look at it, and the
//    diver sees them do it and knows where to look: they are forewarned (OS_PitForewarned, as from the type packrats),
//    quicker on their feet for a while (PitWaxworks.EyesTurn, called from PitHunt when a hunt starts).
//  - THE SEAL (round 947). By day a diver who comes within SnailReach of a seal hyrax, once a dive each hyrax
//    (sealUsed), can pick it up, and it is warm, and its foot pads soft as sealing wax just melted; and if there is a
//    wax figure within SealReach they press its foot to the faded card at the figure's feet, as you would seal a letter, and
//    when they lift it the card has come up clear: a figure named, one the colony has not named yet if any
//    (PitLog.figuresNamed), and OS_PitThought_Named.
//  - THE EFFIGY (round 948). The first time a diver comes within WhaleReach of the effigy moa in a dive (effigySeen),
//    it goes by along the gallery so slowly and so still that it might have been made, and as it passes every figure it
//    goes by turns its head to watch it, and the faded cards at their feet come up clear in its pale light: every diver
//    on the layer reads one, one each, one the colony has not named yet if any (the quickest way through the sixteen).
//    NameJoy and OS_PitThought_Named for each.
//  - THE LAST FIGURE (round 949, the waxworks finished). When the colony has named all sixteen figures
//    (PitLog.figuresNamed), the next time a diver is on the layer the workshop door at the back of the gallery opens by
//    itself, and on the bench there is the last figure, the one that was still being made on the night the water came,
//    and its face is finished now, and it is the face of the diver who came in first. Every hunt on the layer ends;
//    every diver there has their recreation filled; every colonist has OS_PitThought_LastFigure (+6 there, +3
//    elsewhere); a letter; and that diver is given a little wax figure of themselves, OS_PitHomeFigure
//    (Building_PitHomeFigure, new art), which keeps their name: every evening at Building_PitHomeFigure.WatchHour
//    everyone awake in its room gets OS_PitThought_WaxLikeness (+2), or, if the one it is of has died, its second
//    stage (+4), for having their likeness still. From then on nothing hunts in the waxworks (PitWaxworks.Closed, in
//    PitHunt). PitLog.waxworksClosed. ErrorOnce 81224232.
//  - WARM WAX (round 1508). The drip mealybugs were only scenery. Now by day a diver who comes within DripReach of a
//    cluster of them, once a dive each diver (dripBy), holds out their cold hands, and the mealybugs let fall drops of
//    warm wax over them, slowly, until both hands are gloved in it: OS_PitThought_WarmWaxHands (+2, half a day), and
//    the cold eased (Hypothermia less by Thaw). The drops that missed have set on the carpet into a little wax flower,
//    which the diver picks (OS_PitWaxFlower, new art; a curio that never wilts). ErrorOnce 81237320.
//  - A CANDLE TO CARRY (round 1547). The wick candlefish are day life, and slip away at dusk, just as the curtain
//    Tasmanian devil comes out: "keep near the wick candlefish" was no help after dark. Now by day a diver who comes
//    within WickReach of one, once a dive each diver (wickBy), cups their hands and it lets itself be lifted, and keeps
//    by their shoulder for the rest of the dive (wickWith, diver -> candlefish): whenever it is more than WickKeep
//    behind it swims back to them, by day and by night, and since nothing slips away with a diver near, it stays after
//    dusk; Candlelit then keeps the curtain devil off that diver all night. It is lost if they get WickLost away from
//    it, or it dies. OS_PitThought_CandleCarried (+2). ErrorOnce 81237510.
//  - HOLDING A POSE (round 1562). Standing stock still fooled everything but the curtain Tasmanian devil, which knows
//    every figure in the place. But a diver with an artist's eye (Artistic PoseSkill or more) who has stood still
//    among the figures for StillTicks is not only standing still: they are holding a pose, chin up, one hand just so,
//    and the first time the curtain devil sees them so (PitWaxworks.Still, now also for it), it stops, and looks, and
//    goes by, taking them for a figure it had somehow missed; and while they hold the pose it does not start after
//    them (poseHeld). Once a dive each: when they move the pose is broken (poseSpent), and the devil is not fooled by
//    them twice. OS_PitThought_HeldAPose (+3) and PoseXp Artistic. Soft wax still gives everyone away. ErrorOnce 81237581.
//  - Also (round 1517): The Last Figure, the last of the list, is the finale's own and can no longer come up
//    before the end. Everything that picks one (Pick) picks only from the others (Ordinary); the finale comes when
//    those are all done (Known), and the last one goes into PitLog.figuresNamed at the finale. Saved lists keep them by
//    name, so an old save that already had the last one simply needs the ordinary ones it is missing.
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
        public const string HomeDef = "OS_PitHomeFigure";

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

        // The Last Figure (the last of Figures) only comes at the end; everything else picks from the others (round 1517).
        public static int Ordinary { get { return Figures.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Ordinary; i++) if (log.figuresNamed.Contains(Name(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.waxworksClosed && Known(fin) >= Ordinary) { LastFigure(map, fin); return; }
            if (PitBiomes.NightNow()) { Likeness(map, mem); Mould(map, mem); }
            if (!mem.curtainWarned) CurtainWarn(map, mem);
            if (!mem.effigySeen) Effigy(map, mem);
            if (!mem.softDone && GenLocalDate.HourOfDay(map) == SoftHour) SoftWax(map, mem);
            if (!PitBiomes.NightNow())
            {
                try { Drip(map, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] PitWaxworks.Drip: " + e, 81237320); }
            }
            try { Carry(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] PitWaxworks.Carry: " + e, 81237510); }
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

        // ---------------------------------------------------------------- the last figure (round 949)
        static void LastFigure(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.waxworksClosed = true;
            if (!log.figuresNamed.Contains(Name(Figures.Length - 1))) log.figuresNamed.Add(Name(Figures.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitWaxworks.LastFigure: " + e, 81224232); } catch { } }
            }
            foreach (Pawn p in there) if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastFigure", c.Map == map ? 1 : 0);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomeDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Building_PitHomeFigure fig = t as Building_PitHomeFigure;
                if (fig != null) fig.SetSubject(by);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            var names = new List<string>();
            foreach (Pawn p in there) names.Add(p.LabelShort);
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            MoteMaker.ThrowText(by.DrawPos, map, "*the last figure*", 6f);
            Find.LetterStack.ReceiveLetter("The last figure", col + " has named every figure in the gallery of the drowned waxworks now, all fifteen of them that had faces, from Captain Ada Merriweather to Little Tom Lantern, and somebody remembers every one of them again.\n\nAnd when " + string.Join(", ", names.ToArray()) + " came down, the door of the workshop at the back of the gallery opened by itself, and on the bench, under a lamp, there was the last figure, the one that was still being made on the night the water came, whose face nobody had ever seen. It was finished now. It was " + by.LabelShort + ".\n\nNot a likeness. " + by.LabelShort + ", exactly, down to the way they stand, in wax, with a card at its feet that said their name, and under it, in a careful hand: who came down here, and remembered us.\n\nEvery figure in the gallery turned its head to look. The curtain of the chamber of horrors was drawn back and tied, and the curtain Tasmanian devil lay along the bottom of it and did not hunt anyone. And on the bench beside the last figure there was a little one, no bigger than a doll, of " + by.LabelShort + " too, which somebody, nobody, put into " + by.LabelShort + "'s hands.\n\nAt home, every evening, it keeps watch.\n\nThe waxworks is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.waxworksClosed;
        }

        // ---------------------------------------------------------------- a figure named (round 940)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Ordinary; i++) if (log == null || !log.figuresNamed.Contains(Name(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Ordinary);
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
            Messages.Message(p.LabelShort + " stood a while in front of a wax figure in the drowned waxworks, its face gone soft and running, and stooped to read the faded card at its feet, and made it out at last: " + Name(i) + ", " + Card(i) + ". Somebody remembers them now." + (isNew ? " (" + Known(log) + " of " + Ordinary + " figures.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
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
                Messages.Message("A likeness shield bug in the drowned waxworks looked at " + diver.LabelShort + " for a long moment, and the face on its back became their face, exactly, and it opened its wings and flew off down the gallery with it. " + (after.Count == 1 ? "The thing that was hunting " + diver.LabelShort + " went" : "The " + after.Count + " things that were hunting near " + diver.LabelShort + " went") + " after the face. " + diver.LabelShort + " is safe, and did not like it at all.", new LookTargets(diver), MessageTypeDefOf.PositiveEvent, false);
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
                Messages.Message("The effigy moa went by along the gallery of the drowned waxworks, so slowly and so still that it might have been made, and as it passed, every wax figure turned its head to watch it go, and the faded cards at their feet came up clear in its pale light, and everyone down there read one. " + string.Join("; ", read.ToArray()) + "." + (log != null ? " (" + Known(log) + " of " + Ordinary + " figures.)" : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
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
                Messages.Message(d.LabelShort + " picked up a seal hyrax in the drowned waxworks, warm, with foot pads as soft as sealing wax just melted, and pressed its foot to the faded card at the feet of a wax figure, as you would seal a letter; and when they lifted it the card had come up clear: " + Name(i) + ", " + Card(i) + "." + (isNew ? " (" + Known(log) + " of " + Ordinary + " figures.)" : ""), new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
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
                Messages.Message("The mould house martins in the drowned waxworks flew round " + f.LabelShort + " as it came for " + d.LabelShort + " and plastered it all over with wet plaster from the workshop, a beakful at a time, as martins build a nest, and left it set fast in a plaster mould. It will be a while cracking its way out.", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- warm wax (round 1508)
        public const string DripDef = "Fish_Pit_DripJelly", FlowerDef = "OS_PitWaxFlower";
        public const float DripReach = 2f, Thaw = 0.15f;

        static void Drip(Map map, PitMapMemory mem)
        {
            List<Pawn> bugs = PitLido.Alive(map, DripDef);
            if (bugs.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.dripBy.Contains(p.thingIDNumber)) continue;
                Pawn b = null;
                for (int i = 0; i < bugs.Count; i++) if (bugs[i].Position.InHorDistOf(p.Position, DripReach)) { b = bugs[i]; break; }
                if (b == null) continue;
                mem.dripBy.Add(p.thingIDNumber);
                bool thawed = false;
                if (p.health != null)
                {
                    Hediff cold = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
                    if (cold != null) { cold.Severity -= Thaw; thawed = true; if (cold.Severity <= 0.001f) p.health.RemoveHediff(cold); }
                }
                PitThoughts.Give(p, "OS_PitThought_WarmWaxHands");
                ThingDef fd = DefDatabase<ThingDef>.GetNamedSilentFail(FlowerDef);
                if (fd != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(fd), p.Position, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(b.DrawPos, map, "*warm wax*", 3f);
                Messages.Message(p.LabelShort + " held out their cold hands under a cluster of drip mealybugs in the drowned waxworks, and the mealybugs let fall drops of warm wax over them, slowly, one after another, until both hands were gloved in it and warm right through" + (thawed ? ", and the worst of the cold went out of them" : "") + ". When it set they peeled it off whole. The drops that missed had set on the carpet into little white flowers" + (fd != null ? ", and " + p.LabelShort + " picked one." : "."), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- a candle to carry (round 1547)
        public const float WickReach = 1.5f, WickKeep = 2.5f, WickLost = 20f;

        static void Carry(Map map, PitMapMemory mem)
        {
            List<Pawn> fish = PitLido.Alive(map, CrabDef);
            if (mem.wickWith.Count > 0)
            {
                var done = new List<int>();
                foreach (KeyValuePair<int, int> kv in mem.wickWith)
                {
                    Pawn p = null, c = null;
                    foreach (Pawn d in map.mapPawns.FreeColonistsSpawned) if (d.thingIDNumber == kv.Key) { p = d; break; }
                    foreach (Pawn f in fish) if (f.thingIDNumber == kv.Value) { c = f; break; }
                    if (p == null || c == null) { done.Add(kv.Key); continue; }
                    if (!c.Position.InHorDistOf(p.Position, WickLost))
                    {
                        done.Add(kv.Key);
                        MoteMaker.ThrowText(c.DrawPos, map, "*a little light, going*", 3f);
                        Messages.Message(p.LabelShort + " went on too far and too fast through the drowned waxworks for the wick candlefish that was keeping by them, and it has lost them, and its little flame has gone off on its own among the figures.", new LookTargets(c), MessageTypeDefOf.NeutralEvent, false);
                        continue;
                    }
                    Keep(p, c, map);
                }
                foreach (int k in done) mem.wickWith.Remove(k);
            }
            if (PitBiomes.NightNow() || fish.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.wickBy.Contains(p.thingIDNumber)) continue;
                Pawn c = null;
                foreach (Pawn f in fish)
                {
                    if (mem.wickWith.ContainsValue(f.thingIDNumber) || !f.Position.InHorDistOf(p.Position, WickReach)) continue;
                    c = f; break;
                }
                if (c == null) continue;
                mem.wickBy.Add(p.thingIDNumber);
                mem.wickWith[p.thingIDNumber] = c.thingIDNumber;
                PitThoughts.Give(p, "OS_PitThought_CandleCarried");
                MoteMaker.ThrowText(c.DrawPos, map, "*a little light*", 4f);
                Messages.Message(p.LabelShort + " cupped their hands in the drowned waxworks, and a wick candlefish swam into them and let itself be lifted, its little flame no bigger than a fingernail, and did not swim off again when they opened them. It keeps by " + p.LabelShort + "'s shoulder now, and will for the rest of the dive, after dark as well; and the curtain Tasmanian devil, which cannot abide a light, will not start after anyone it keeps by.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                Keep(p, c, map);
            }
        }

        // The candlefish swims back to its diver's shoulder whenever it falls more than WickKeep behind.
        static void Keep(Pawn p, Pawn c, Map map)
        {
            if (c.jobs == null || c.Position.InHorDistOf(p.Position, WickKeep))
            {
                if (Rand.Chance(0.04f)) MoteMaker.ThrowText(c.DrawPos, map, "*flicker*", 2f);
                return;
            }
            IntVec3 to = CellFinder.RandomClosewalkCellNear(p.Position, map, 1);
            if (!to.IsValid || to == c.Position) return;
            if (c.CurJob != null && c.CurJob.def == JobDefOf.Goto && c.CurJob.targetA.Cell.InHorDistOf(p.Position, WickKeep)) return;
            if (!c.CanReach(to, PathEndMode.OnCell, Danger.Deadly)) return;
            Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
            job.locomotionUrgency = LocomotionUrgency.Jog;
            c.jobs.StartJob(job, JobCondition.InterruptForced);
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
                Messages.Message("The curtain of the chamber of horrors in the drowned waxworks has moved, and the curtain Tasmanian devil has come out from behind it, hunting. It lives in the dark back there and cannot abide a light: it will not go after anyone near a wick candlefish, whose little flames glow warm, like candles just lit. Keep near the wick candlefish, or have one by you: one lifted by day keeps by its diver after dark.", new LookTargets(s), MessageTypeDefOf.ThreatSmall, false);
                return;
            }
        }

        // True if the hunter is the curtain Tasmanian devil and the diver is within CandleReach of a wick candlefish's glow.
        public static bool Candlelit(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null || PitHunt.FishName(f) != SharkDef) return false;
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
                if (!still)
                {
                    mem.stillSince.Remove(p.thingIDNumber);
                    if (mem.poseHeld.Remove(p.thingIDNumber))                   // the pose is broken (round 1562)
                    {
                        mem.poseSpent.Add(p.thingIDNumber);
                        MoteMaker.ThrowText(p.DrawPos, map, "*breathes out*", 3f);
                    }
                    continue;
                }
                int since;
                if (!mem.stillSince.TryGetValue(p.thingIDNumber, out since)) { mem.stillSince[p.thingIDNumber] = now; continue; }
                if (now - since >= StillTicks && !mem.stillTold.Contains(p.thingIDNumber))
                {
                    mem.stillTold.Add(p.thingIDNumber);
                    MoteMaker.ThrowText(p.DrawPos, map, "*stock still*", 4f);
                    Messages.Message(p.LabelShort + " has stood stock still among the wax figures of the drowned waxworks long enough to be taken for one of them. While they keep still, nothing hunting down here will know them from the rest: nothing but the curtain Tasmanian devil, which knows every figure in the place." + (Artist(p) && !mem.poseSpent.Contains(p.thingIDNumber) ? " But " + p.LabelShort + " has an artist's eye, and is not just standing still: they are holding a pose, chin up, one hand just so, as good as any figure in the gallery. That might fool even the curtain devil, once." : ""), new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                }
            }
        }

        // True while a diver has stood still among the figures for StillTicks, against anything but the curtain Tasmanian
        // devil; against the devil too while an artist holds a pose, the first time it sees them so in a dive (round 1562).
        public static bool Still(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            if (d.pather != null && d.pather.Moving) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null || Find.TickManager.TicksGame < mem.softUntil) return false;
            int since;
            if (!mem.stillSince.TryGetValue(d.thingIDNumber, out since) || Find.TickManager.TicksGame - since < StillTicks) return false;
            if (PitHunt.FishName(f) != SharkDef) return true;
            return Posed(d, f, map, mem);
        }

        // ---------------------------------------------------------------- holding a pose (round 1562)
        public const int PoseSkill = 8;
        public const float PoseXp = 400f;

        static bool Artist(Pawn p)
        {
            if (p.skills == null) return false;
            SkillRecord art = p.skills.GetSkill(SkillDefOf.Artistic);
            return art != null && !art.TotallyDisabled && art.Level >= PoseSkill;
        }

        static bool Posed(Pawn d, Pawn f, Map map, PitMapMemory mem)
        {
            int id = d.thingIDNumber;
            if (mem.poseHeld.Contains(id)) return true;
            if (mem.poseSpent.Contains(id) || !Artist(d)) return false;
            mem.poseHeld.Add(id);
            try
            {
                d.skills.Learn(SkillDefOf.Artistic, PoseXp);
                PitThoughts.Give(d, "OS_PitThought_HeldAPose");
                MoteMaker.ThrowText(f.DrawPos, map, "*sniff... sniff*", 4f);
                Messages.Message("The curtain Tasmanian devil came along the gallery of the drowned waxworks the way it does, looking at every figure for the new one, and stopped in front of " + d.LabelShort + ", who was holding a pose at the end of a row, chin up, one hand just so, not breathing. It looked for a long time. It sniffed at the card. And it went by, as if it had found a figure it had somehow missed all these years, and was a little ashamed. While " + d.LabelShort + " holds the pose it will not start after them; but it will not be fooled by them twice.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] PitWaxworks.Posed: " + e, 81237581); }
            return true;
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // A little wax figure from the drowned waxworks, at home (round 949): it is of the diver who found the last figure,
    // and keeps their name; every evening at WatchHour everyone awake in its room is glad to have their likeness, and
    // gladder still if they have died.
    public class Building_PitHomeFigure : Building
    {
        public const int WatchHour = 20;
        int lastDay = -1, evenings, subjectId = -1;
        string subjectName;

        public void SetSubject(Pawn p)
        {
            if (p == null) return;
            subjectId = p.thingIDNumber;
            subjectName = p.LabelShort;
        }

        public override string Label
        {
            get { return string.IsNullOrEmpty(subjectName) ? base.Label : "little wax " + subjectName; }
        }

        bool SubjectAlive()
        {
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists) if (c.thingIDNumber == subjectId) return true;
            return false;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeFigureDay", -1);
            Scribe_Values.Look(ref evenings, "osHomeFigureEvenings", 0);
            Scribe_Values.Look(ref subjectId, "osHomeFigureSubjectId", -1);
            Scribe_Values.Look(ref subjectName, "osHomeFigureSubjectName", null);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != WatchHour) return;
                lastDay = day;
                evenings++;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                bool alive = subjectId < 0 || SubjectAlive();
                var there = new List<string>();
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    PitThoughts.Give(p, "OS_PitThought_WaxLikeness", alive ? 0 : 1);
                    there.Add(p.LabelShort);
                }
                string who = string.IsNullOrEmpty(subjectName) ? "somebody" : subjectName;
                MoteMaker.ThrowText(DrawPos, Map, "*" + who + "*", 4f);
                if (there.Count > 0) Messages.Message(alive ? "The little wax " + who + " from the drowned waxworks kept watch over the room this evening, as it does, and " + string.Join(", ", there.ToArray()) + " said goodnight to it." : "The little wax " + who + " from the drowned waxworks kept watch over the room this evening, as it does, and " + string.Join(", ", there.ToArray()) + " stopped in front of it, and remembered " + who + ", and were glad to have their likeness still.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the little wax figure: " + e, 81237010); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            string mine = (string.IsNullOrEmpty(subjectName) ? "A little wax figure." : "A little wax figure of " + subjectName + (subjectId >= 0 && !SubjectAlive() ? ", who is gone now." : ".")) + "\nEvenings it has kept watch: " + evenings;
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
