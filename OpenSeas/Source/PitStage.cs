// THE DROWNED THEATRE (round 650), a stratum below the unbottom. A theatre sunk whole: red velvet seats going back into
// the dark, gilt boxes, a painted ceiling, and the stage (OS_PitFeature_Stage), under a hanging curtain, with footlights.
// By day the creatures of the place come in and take their seats; at night the stage is empty but for the ghost light,
// and the understudy (a hunter, the night roster) patrols it. Every 250 ticks on a cesspit layer, from PitHunt:
//  - THE PERFORMANCE. By day, a diver standing on or beside a stage (within a step and a half) is performing: a look at a
//    time (PitMapMemory.onStage), and after eight looks running (about half an hour on the boards; stepping off ends
//    the show unfinished, round 669) they bow. Whatever creatures are in the house then (alive, within fourteen steps) are the audience:
//      - three or more: a standing ovation at the bottom of the sea (+7 for two days), a good deal of recreation, and
//        Social and Artistic learned, more for a bigger house; a message counting the house and naming who was in it.
//      - one or two: a polite smattering (a little recreation, a little Social).
//      - nobody at all: "played to an empty house" (-3 for a day).
//    And if a prompt crab is in its box (within four steps of the performer) when they bow, they never missed a line:
//    more Social learned, and the message says so. Once a dive for each diver (PitMapMemory.bowed).
//  - BOUQUETS (round 651, Bouquet). After a standing ovation the house throws things onto the stage, at the performer's
//    feet: a bouquet of sea flowers (OS_PitBouquet: kelp roses and glass anemones tied with a curtain jelly's gold
//    fringe; set down at home, it makes a room lovelier, Beauty 20, and slowly wilts), a few coins, and a fish or two of
//    whatever kind was most of the house, which threw one of its own. A house of eight or more throws a sea pearl too.
//  - THE DUET (round 652, Duet, Dusk). If the diva (the rare visitor) is on the layer, alive, when a diver bows to a
//    house of three or more, she has come up onto the stage beside them, and sung: a duet. In place of the ovation,
//    "sang with the diva" (+10 for five days) and a great deal of Artistic learned; the house weeps. And the diver comes
//    home knowing her song (PitLog.duet): every evening at seven, on a home map, they sing it, and every colonist awake
//    within twelve steps stops to listen ("heard the diva's song", +3 for a day). The first time, a message.
//  - THE GHOST LIGHT. At night the stage does nothing; the first night a diver stands on one, a message about the ghost
//    light, and the understudy.
//  - THE UNDERSTUDY'S BIG NIGHT (round 653, Understudy). At night the understudy, when it is not hunting and is near a
//    stage (within six steps), performs: every part it has ever learned, alone, to an empty house. A diver who sits in
//    the house and watches (within ten steps of it, not on the stage themselves) for six looks, about a quarter of an
//    hour, is the first audience it has ever had. It takes its bow; the diver applauds (the understudy is a margay since redesign 81; the curtain jellies pheasant bettas since redraw 583, the prompt
//    crab a mockingbird (a croaking gourami since redraw 581), the ghost-light jelly a fennec and the footlight snails fireflies); and it is a different shark. It
//    never hunts again this dive (PitMapMemory.understudyApplauded; any hunting it starts is given up), the diver feels
//    it ("the understudy's big night", +5 for three days), and it leaves them what it had: three pots of greasepaint
//    (OS_PitGreasepaint). At home a colonist can put some on and give a show (an hour): every colonist awake within ten
//    steps is entertained (recreation, and +3), and the performer learns Artistic. Once a dive.
//  - THE STAR AT THE BAR (round 654, Star). Word gets round. A colonist with a standing ovation still fresh (the
//    applause thought, two days) or, better, who has sung with the diva (five days) is a star; if one is at the sushi bar
//    (within the bar's stock radius) when a diner reviews, the diner is star-struck: a better review ("the star of the
//    drowned theatre was at the bar", or "the one who sang with the diva"), and they ask for an autograph: the star signs
//    a napkin (a little Social, and a mote). The diva's partner counts for more.
//  - PROGRAMMES (round 655, Usher, Programme, CompPitProgramme). By day, an usherfish that a diver comes near (within
//    two and a half steps) hands them the programme for the night's show, once a dive (PitMapMemory.programmed): a
//    printed sheet, damp, named for one of the drowned theatre's plays (OS_PitProgramme, its title in its label; Beauty
//    3, a nice thing to keep). It goes in their pocket. A diver who performs with a programme on them has read it, and
//    knows the play by heart: the house counts as three more for the ovation and what is learned, and the message says
//    so ("knew The Barnacle King by heart").
//  - THE INTERVAL (round 656, Interval). At noon (the twelfth hour) the curtain jellies sink, slowly, all at once, and
//    the house lights come up: the interval, an hour long. A message when it begins. Any diver within three steps of a
//    curtain jelly during the interval is handed a little tub of drowned ice cream (OS_PitIntervalIce: sea salt and
//    something green, with a flat wooden spoon; good to eat, a little joy), once a dive (PitMapMemory.iced). It melts
//    in a day unless it is kept frozen.
//  - THE DROWNED COMPANY (round 657, Company). Every programme handed out adds its play to the colony's collection
//    (PitLog.plays; a message for each new one, "6 of 14"). At seven different plays the drowned theatre's company
//    comes up: that evening at eight, on the cesspit's beach, they perform for the whole colony, every colonist awake
//    there gets "the drowned company came to us" (+6 for three days) and some recreation, and a letter. At all
//    fourteen, the full season, a gala: the same, but the diva sings from the crystal water too (+10 for five days).
//  - FOOTLIGHTS AT HOME (round 658, Footlit). A footlight snail, butchered, leaves its shell, still glowing
//    (OS_PitFootlightShell, PitKeepsakes). Two make a footlight (OS_PitFootlight, Furniture, once the cesspit is known):
//    a shell on a little brass stand that glows amber and needs no power, anywhere at home. Three or more in reach of
//    a sushi bar (its stock radius) and the bar is lit like a stage: a little better review ("lit from below by
//    footlights, like a stage").
//  - THE GHOSTS (round 659, Ghosts). A theatre's ghost light is left on so the ghosts can see to perform. At night, a
//    diver within five steps of a ghost-light jelly that hangs by a stage (within six steps of one) sees them, once a
//    dive (PitMapMemory.ghosted). If the colony has dead (one the diver is grieving for, first; else any colonist who
//    died), one of them is up there among the ghosts, in costume, taking a bow, and looks straight at the diver:
//    "saw them on the ghost-lit stage" (+4 for three days), and the diver's grief for that one wears off half again as
//    fast (PitLost.Soften). If the colony has no dead, it is the theatre's own old company, and only a message.
//  - THE HOUSE (round 1498, InTheHouse, CompPitStageHouse). A creature that is downed or out hunting is not in the house:
//    it no longer counts at the bow or calls for an encore. A stage's inspect line shows the house by day (how many,
//    whether that is enough for an ovation, the prompt gourami in its box), who is on the boards and which scene of
//    Looks they are at (or their curtain call), the ghost light at night, and the programmes collected. ErrorOnce 81237272.
//  - THE FOOTLIGHTS (round 1594, Footlights). The footlight fireflies had nothing of their own on the layer. At night a
//    diver on the stage calls them in out of the dark (up to FootCall within FootFrom walk over and settle along its
//    front); with FootNeed or more there for FootLooks looks, their lanterns come up one after another and the diver,
//    lit from below, gives a soliloquy to the black house: "in the footlights" (OS_PitThought_Footlights, +3), Artistic
//    and a little recreation, once a dive (PitMapMemory.footlit). The stage's night inspect line counts the fireflies.
//    ErrorOnce 81237745.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitStage
    {
        public const string Key = "Stage", StageDef = "OS_PitFeature_Stage", PromptDef = "Fish_Pit_PromptCrab";
        public const float Reach = 1.9f, House = 14f;
        public const int Looks = 8;

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(StageDef);
            if (def == null) return;
            List<Thing> stages = map.listerThings.ThingsOfDef(def);
            if (stages.Count == 0) return;
            bool night = PitBiomes.NightNow();
            try { if (!night) Interval(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the interval: " + e, 81224049); }
            try { Scenery(map, mem, stages); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] scenery for the company: " + e, 81237079); }
            try { if (!night) Tray(map, mem, stages); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] dishes from a tray at the interval: " + e, 81224555); }
            try { if (!night) Bell(map, mem, stages); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the interval bell: " + e, 81224545); }
            try { if (night) Ghosts(map, mem, stages); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the ghosts on the stage: " + e, 81224052); }
            try { Recognise(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the understudy knowing its colours: " + e, 81224552); }
            try { Understudy(map, mem, stages, night); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the understudy's big night: " + e, 81224045); }
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (!night && !mem.programmed.Contains(p.thingIDNumber))
                {
                    try { Usher(p, map, mem); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] an usherfish's programme: " + e, 81224048); }
                }
                Thing stage = null;
                for (int i = 0; i < stages.Count; i++) if (stages[i].Position.InHorDistOf(p.Position, Reach)) { stage = stages[i]; break; }
                if (stage == null)
                {
                    int had;
                    if (!night && mem.onStage.TryGetValue(p.thingIDNumber, out had) && mem.onStage.Remove(p.thingIDNumber))
                    {
                        MoteMaker.ThrowText(p.DrawPos, map, "*exits, pursued*", 2f);     // round 669: off the boards, the show is over
                        if (had >= 2 && !mem.bowed.Contains(p.thingIDNumber))
                        {
                            try { GoesOn(p, map, mem, stages); }
                            catch (Exception e) { Log.ErrorOnce("[Open Seas] the understudy going on: " + e, 81224554); }
                        }
                    }
                    continue;
                }
                if (night)
                {
                    if (mem.understudyApplauded == -1) mem.understudyWatched = 0;     // on the stage, not in the house
                    if (!mem.toldGhostLight)
                    {
                        mem.toldGhostLight = true;
                        Messages.Message(p.LabelShort + " is standing on the drowned theatre's stage in the dark. There is one light on it, as there always is in a theatre at night, so that nobody falls into the pit, and so that the ghosts can see to perform. Nobody comes to watch at night. Except the understudy, who wants this part.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    try { Footlights(p, stage, map, mem); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the footlight fireflies: " + e, 81237745); }
                    continue;
                }
                if (mem.bowed.Contains(p.thingIDNumber))
                {
                    try { Encore(p, map, mem); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the encore: " + e, 81224546); }
                    continue;
                }
                int n;
                mem.onStage.TryGetValue(p.thingIDNumber, out n);
                n++;
                mem.onStage[p.thingIDNumber] = n;
                if (!mem.toldStage)
                {
                    mem.toldStage = true;
                    Messages.Message(p.LabelShort + " has climbed up onto the drowned theatre's stage, and the pheasant bettas under the curtain rail have shuffled apart. Out in the dark, things are coming in and taking their seats. If they stay up there a while, they will have to do something.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                }
                if (n == 1 && !mem.guestsCame)
                {
                    try { Guests(p, stage, map, mem); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the play's own audience: " + e, 81224548); }
                }
                if (n < Looks)
                {
                    MoteMaker.ThrowText(p.DrawPos, map, n == Looks - 1 ? "*the last scene*" : Line(), 2.5f);
                    continue;
                }
                mem.onStage.Remove(p.thingIDNumber);
                mem.bowed.Add(p.thingIDNumber);
                if (Bow(p, stage, map) && !mem.ovation.Contains(p.thingIDNumber))
                {
                    mem.ovation.Add(p.thingIDNumber);
                    PitLog log = PitLog.Get;
                    if (log != null) log.notices[p.thingIDNumber] = Programme(p) ?? "";
                }
            }
        }

        static readonly string[] Lines = { "to be, or...", "alas!", "*a little dance*", "*juggles shells*", "a horse!", "*sings, badly*", "*mimes a wall*", "out, out!", "*a long pause*", "*a pratfall*" };
        static string Line() { return Lines[Rand.Range(0, Lines.Length)]; }

        // THE HOUSE (round 1498): the creatures watching, within House of a spot. A creature that is down, or out hunting,
        // is not watching anybody's show, and no longer counts at the bow or calls for an encore.
        public static List<FishPawn> InTheHouse(Map map, IntVec3 at)
        {
            var house = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null || Hunting(f) || !f.Position.InHorDistOf(at, House)) continue;
                house.Add(f);
            }
            return house;
        }

        // the show is over: who was in the house
        static bool Bow(Pawn p, Thing stage, Map map)
        {
            var house = new List<FishPawn>();
            bool prompted = false;
            foreach (FishPawn f in InTheHouse(map, p.Position))
            {
                house.Add(f);
                if (f.Fish.defName == PromptDef && f.Position.InHorDistOf(p.Position, 4f)) prompted = true;
            }
            MoteMaker.ThrowText(p.DrawPos, map, "*bows*", 3f);
            if (house.Count == 0)
            {
                PitThoughts.Give(p, "OS_PitThought_EmptyHouse");
                Messages.Message(p.LabelShort + " has finished their performance on the drowned stage and bowed, to an empty house. Not even a fish.", new LookTargets(p), MessageTypeDefOf.NegativeEvent, false);
                return false;
            }
            string play = Programme(p);
            int counted = house.Count + (play != null ? 3 : 0);
            float scale = Math.Min(3f, counted / 3f);
            if (p.skills != null)
            {
                p.skills.Learn(SkillDefOf.Social, (counted >= 3 ? 1500f : 300f) * scale + (prompted ? 1000f : 0f), true);
                if (counted >= 3) p.skills.Learn(SkillDefOf.Artistic, 1500f * scale, true);
            }
            if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(counted >= 3 ? 0.35f : 0.1f, JoyKindDefOf.Social);
            string prompt = prompted ? " The prompt gourami in its box sang them every line, a little too loudly; they never missed one." : "";
            if (play != null) prompt += " They had read the programme, and knew " + play + " by heart.";
            if (counted < 3)
            {
                Messages.Message(p.LabelShort + " has finished their performance on the drowned stage and bowed, to a polite smattering from " + Names(house) + "." + prompt, new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return false;
            }
            FishPawn diva = Diva(map);
            if (diva != null)
            {
                PitThoughts.Give(p, "OS_PitThought_Duet");
                if (p.skills != null) p.skills.Learn(SkillDefOf.Artistic, 6000f, true);
                PitLog log = PitLog.Get;
                if (log != null && !log.duet.Contains(p.thingIDNumber)) log.duet.Add(p.thingIDNumber);
                if (log != null && log.duetDay < 0) { log.duetDay = GenLocalDate.DayOfYear(map); log.divaYear = GenLocalDate.Year(map); }
                MoteMaker.ThrowText(diva.DrawPos, map, "*sings*", 4f);
                prompt += " And the diva herself came up onto the stage beside them and sang, and they sang with her, a duet, and the whole house wept. " + p.LabelShort + " will remember her song for the rest of their life.";
            }
            else PitThoughts.Give(p, "OS_PitThought_Applause");
            FleckMaker.WaterSplash(stage.DrawPos, map, 3f, 6f);
            string thrown = "";
            try { thrown = Bouquet(p, house, map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] bouquets on the stage: " + e, 81224043); }
            Messages.Message(p.LabelShort + " has finished their performance on the drowned stage and bowed, and the house is on its fins: " + house.Count + " creatures, " + Names(house) + ", all flapping at once. A standing ovation at the bottom of the sea." + prompt + thrown, new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        // A CURTAIN CALL (round 1348): a diver who had a standing ovation and stays on the stage after the bow hears the
        // house call for more ("*encore!*" from one of the audience each look). After EncoreLooks more looks they give an
        // encore: OS_PitThought_Encore (+4), a little more joy and Artistic. Once a dive (PitMapMemory.encored).
        public const int EncoreLooks = 3;
        static readonly string[] Encores = { "*encore!*", "*more!*", "*bravo!*", "*again!*" };

        static void Encore(Pawn p, Map map, PitMapMemory mem)
        {
            int id = p.thingIDNumber;
            if (!mem.ovation.Contains(id) || mem.encored.Contains(id)) return;
            List<FishPawn> house = InTheHouse(map, p.Position);
            if (house.Count == 0) return;
            int n;
            mem.onStage.TryGetValue(id, out n);
            n++;
            if (n < EncoreLooks)
            {
                mem.onStage[id] = n;
                FishPawn caller = house[Rand.Range(0, house.Count)];
                MoteMaker.ThrowText(caller.DrawPos, map, Encores[Rand.Range(0, Encores.Length)], 2.5f);
                return;
            }
            mem.onStage.Remove(id);
            mem.encored.Add(id);
            MoteMaker.ThrowText(p.DrawPos, map, "*an encore*", 3f);
            PitThoughts.Give(p, "OS_PitThought_Encore");
            if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(0.15f, JoyKindDefOf.Social);
            if (p.skills != null) p.skills.Learn(SkillDefOf.Artistic, 1000f, true);
            Messages.Message(p.LabelShort + " has stayed on the drowned stage after their bow, and the house would not let them go: " + Names(house) + ", all calling for more. So " + p.LabelShort + " has given them an encore, the best bit again, and bowed a second time, lower.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            try { Asked(p); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] asked to join the drowned company: " + e, 81237080); }
        }

        // JOINING THE COMPANY (round 1399). A colonist who has given the drowned house JoinEncores encores, over any number of
        // dives (PitLog.encoreTally), is asked, once, by the whole company, to stay: to go down for good and play with them
        // every night. A choice. Stay: they leave the colony for ever (their pack left on the stage; PitLog.joinedCompany),
        // everyone at home is proud of them (+3), and from then on they are in the leading part whenever the company comes
        // up to the beach. Not yet: nobody asks again.
        public const int JoinEncores = 3;

        static void Asked(Pawn p)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.joinedCompany != null) return;
            log.encoreTally.Add(p.thingIDNumber);
            int n = 0;
            for (int i = 0; i < log.encoreTally.Count; i++) if (log.encoreTally[i] == p.thingIDNumber) n++;
            if (n != JoinEncores) return;
            DiaNode root = new DiaNode("After " + p.LabelShort + "'s third encore the curtain has come down and gone up again, and the whole drowned company is on the stage around them: the usherfish, the pheasant bettas of the curtain, the prompt gourami out of its box, the ghosts of the old company, pale and in costume, at the back.\n\nThey are asking " + p.LabelShort + " to stay. Not for a night: for good. To go down with them, and play every night, to a full house, for ever. There is a part for them. There has always been a part for them.");
            DiaOption stay = new DiaOption(p.LabelShort + " stays with the company (they leave the colony for good)");
            stay.action = delegate { Join(p); };
            stay.link = new DiaNode(p.LabelShort + " has said yes. They took their bow with the company, all of them in a row, and the curtain came down, and when it went up again they were gone into the wings with the rest. Their pack is on the stage where they stood.\n\nWhen the company comes up to the beach, they will be with them.");
            stay.link.options.Add(DiaOption.DefaultOK);
            DiaOption no = new DiaOption("Not yet");
            no.link = new DiaNode(p.LabelShort + " has said not yet, not now, and the company bows, all together, very low, and does not ask again. The house claps anyway.");
            no.link.options.Add(DiaOption.DefaultOK);
            root.options.Add(stay);
            root.options.Add(no);
            Find.WindowStack.Add(new Dialog_NodeTree(root, true, false, "The drowned company asks"));
        }

        static void Join(Pawn p)
        {
            PitLog log = PitLog.Get;
            if (log == null || p == null || p.Dead || !p.Spawned) return;
            Map map = p.Map;
            if (p.inventory != null) p.inventory.DropAllNearPawn(p.Position, false, false);
            MoteMaker.ThrowText(p.DrawPos, map, "*exit, stage left*", 4f);
            log.joinedCompany = p;
            if (p.Faction != null) p.SetFaction(null);
            p.DeSpawn();
            Find.WorldPawns.PassToWorld(p, RimWorld.Planet.PawnDiscardDecideMode.KeepForever);
            foreach (Map m in Find.Maps)
                foreach (Pawn c in m.mapPawns.FreeColonistsSpawned) PitThoughts.Give(c, "OS_PitThought_JoinedCompany");
        }

        public const string UnderstudyDef = "Fish_Pit_Understudy", PaintDef = "OS_PitGreasepaint";
        static readonly string[] Soliloquy = { "*a soliloquy*", "*dies, at length*", "*both parts at once*", "*a curtsey*", "*weeps*", "*the king's speech*" };

        // THE UNDERSTUDY GOES ON (round 1355): a diver who walks off the stage by day halfway through their show (two
        // looks or more, no bow) leaves the part going spare, and if the understudy is in the house it is up there at
        // once: it finishes the show, and the house applauds it, not them. The diver is "upstaged by the understudy" (-1,
        // a day). Once a dive (PitMapMemory.understudyWentOn). A hunting understudy is too busy.
        static void GoesOn(Pawn p, Map map, PitMapMemory mem, List<Thing> stages)
        {
            if (mem.understudyWentOn) return;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != UnderstudyDef || Hunting(f)) continue;
                bool near = false;
                for (int i = 0; i < stages.Count && !near; i++) near = stages[i].Position.InHorDistOf(f.Position, House);
                if (!near) continue;
                mem.understudyWentOn = true;
                MoteMaker.ThrowText(f.DrawPos, map, "*goes on*", 3.5f);
                for (int i = 0; i < stages.Count; i++) FleckMaker.WaterSplash(stages[i].DrawPos, map, 2f, 4f);
                PitThoughts.Give(p, "OS_PitThought_Upstaged");
                Messages.Message(p.LabelShort + " has walked off the drowned stage halfway through, and before they were down the steps the understudy was up them, in the part, word-perfect, as if it had been waiting its whole life for this. It finished the show. The house gave it a standing ovation.", new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
        }

        // THE UNDERSTUDY KNOWS ITS COLOURS (round 1353): a colonist who has put on the understudy's greasepaint at home
        // (within PaintDays) goes down wearing its own tawny and black. The understudy never hunts them (PitHunt.Watch),
        // and the first time each dive it sees them (within 8, in sight) it comes and plays a scene with them, as one of
        // the company: OS_PitThought_UnderstudyKnew (+3), some Artistic, and it stops hunting anyone else just then.
        public const int PaintDays = 5;

        public static bool Greasepainted(Pawn d)
        {
            PitLog log = PitLog.Get;
            int at;
            return d != null && log != null && log.greasepainted.TryGetValue(d.thingIDNumber, out at) && Find.TickManager.TicksGame - at < PaintDays * GenDate.TicksPerDay;
        }

        public static float Painted(Pawn d, FishPawn f)
        {
            if (f == null || f.Fish == null || f.Fish.defName != UnderstudyDef) return 1f;
            return Greasepainted(d) ? 0f : 1f;
        }

        static void Recognise(Map map, PitMapMemory mem)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.greasepainted.Count == 0) return;
            FishPawn us = null;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == UnderstudyDef) { us = f; break; }
            }
            if (us == null) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.understudyKnew.Contains(p.thingIDNumber) || !Greasepainted(p)) continue;
                if (!p.Position.InHorDistOf(us.Position, 8f) || !GenSight.LineOfSight(us.Position, p.Position, map)) continue;
                mem.understudyKnew.Add(p.thingIDNumber);
                if (Hunting(us)) us.mindState.mentalStateHandler.CurState.RecoverFromState();
                MoteMaker.ThrowText(us.DrawPos, map, "*knows its colours*", 3.5f);
                MoteMaker.ThrowText(p.DrawPos, map, Line(), 2.5f);
                PitThoughts.Give(p, "OS_PitThought_UnderstudyKnew");
                if (p.skills != null) p.skills.Learn(SkillDefOf.Artistic, 800f, true);
                Messages.Message("The understudy has seen " + p.LabelShort + " in the dark, in its own tawny and black greasepaint, and stopped, and looked, and come over, not hunting: it took them for one of the company. It gave them a cue, and " + p.LabelShort + " took it, and the two of them played a scene together, there in the water, to nobody.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        static bool Hunting(Pawn f)
        {
            return f.MentalStateDef == MentalStateDefOf.Manhunter || f.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
        }

        // at night the understudy performs alone; watch it to the end and it is a different shark (round 653)
        static void Understudy(Map map, PitMapMemory mem, List<Thing> stages, bool night)
        {
            FishPawn us = null;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == UnderstudyDef && (mem.understudyApplauded == -1 || f.thingIDNumber == mem.understudyApplauded)) { us = f; break; }
            }
            if (us == null) return;
            if (mem.understudyApplauded == us.thingIDNumber || mem.understudyStepped)
            {
                if (Hunting(us)) us.mindState.mentalStateHandler.CurState.RecoverFromState();
                return;
            }
            if (!night || Hunting(us) || us.Downed) return;
            bool near = false;
            for (int i = 0; i < stages.Count && !near; i++) near = stages[i].Position.InHorDistOf(us.Position, 6f);
            if (!near) return;
            if (Rand.Chance(0.4f)) MoteMaker.ThrowText(us.DrawPos, map, Soliloquy[Rand.Range(0, Soliloquy.Length)], 2.5f);
            Pawn watcher = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !p.Position.InHorDistOf(us.Position, 10f) || !GenSight.LineOfSight(p.Position, us.Position, map)) continue;
                bool onStage = false;
                for (int i = 0; i < stages.Count && !onStage; i++) onStage = stages[i].Position.InHorDistOf(p.Position, Reach);
                if (!onStage) { watcher = p; break; }
            }
            if (watcher == null) return;
            if (++mem.understudyWatched < 6) return;
            mem.understudyApplauded = us.thingIDNumber;
            PitLog applause = PitLog.Get;
            if (applause != null) applause.understudyApplause++;
            MoteMaker.ThrowText(us.DrawPos, map, "*bows*", 4f);
            MoteMaker.ThrowText(watcher.DrawPos, map, "*applauds*", 4f);
            PitThoughts.Give(watcher, "OS_PitThought_Understudy");
            ThingDef paint = DefDatabase<ThingDef>.GetNamedSilentFail(PaintDef);
            string left = "";
            if (paint != null)
            {
                Thing t = ThingMaker.MakeThing(paint);
                t.stackCount = Math.Min(paint.stackLimit, 3);
                if (GenPlace.TryPlaceThing(t, us.Position, map, ThingPlaceMode.Near)) left = " Where it bowed it has left the only things it had: three little pots of greasepaint.";
            }
            Messages.Message("All night the understudy has been performing on the empty stage, every part it ever learned, to nobody, and " + watcher.LabelShort + " has sat in the house and watched it to the end. It has taken its bow, and " + watcher.LabelShort + " has applauded, the first applause it has ever had. It will not hunt anybody again tonight." + left, new LookTargets(us), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE UNDERSTUDY FOLLOWS THE APPLAUSE HOME (round 1354): applauded on ApplauseHome different dives, the understudy
        // comes up the cesspit once, at ten at night, to the beach, and gives the colony every part it knows, the way it
        // gives them to the empty stage. Every colonist awake there: OS_PitThought_UnderstudyCame (+4), some recreation; a
        // letter, and it leaves its greasepaint on the sand. Once (PitLog.understudyCame).
        public const int ApplauseHome = 3;

        public static void UnderstudyUp()
        {
            PitLog log = PitLog.Get;
            if (log == null || log.understudyCame > 0 || log.understudyApplause < ApplauseHome) return;
            Map m = CesspitDiving.Surface();
            if (m == null || GenLocalDate.HourOfDay(m) != 22) return;
            Thing hole = CesspitDiving.HoleOn(m);
            if (hole == null) return;
            log.understudyCame = 1;
            IntVec3 c = CellFinder.StandableCellNear(hole.Position, m, 8f);
            if (!c.IsValid) c = hole.Position;
            MoteMaker.ThrowText(c.ToVector3Shifted(), m, Soliloquy[Rand.Range(0, Soliloquy.Length)], 4f);
            foreach (Pawn p in m.mapPawns.FreeColonistsSpawned)
            {
                if (!p.Awake()) continue;
                PitThoughts.Give(p, "OS_PitThought_UnderstudyCame");
                if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(0.3f, JoyKindDefOf.Social);
            }
            string left = "";
            ThingDef paint = DefDatabase<ThingDef>.GetNamedSilentFail(PaintDef);
            if (paint != null)
            {
                Thing t = ThingMaker.MakeThing(paint);
                t.stackCount = Math.Min(paint.stackLimit, 3);
                if (GenPlace.TryPlaceThing(t, c, m, ThingPlaceMode.Near)) left = "\n\nWhere it had stood there were three little pots of greasepaint on the sand.";
            }
            Find.LetterStack.ReceiveLetter("The understudy came up", "Tonight, at ten, something tawny and black came up out of the cesspit and stood on the beach in the light from the colony's windows: the understudy, the margay from the drowned theatre, that the colony has applauded, dive after dive.\n\nIt did not hunt anybody. It gave them every part it knows, one after another, the kings and the drowned brides and both sisters at once, and died at length, twice, and bowed, very low, and went back down the hole before anybody could clap." + left, LetterDefOf.PositiveEvent, new LookTargets(new TargetInfo(c, m)));
        }

        // a star of the drowned theatre at the sushi bar (round 654)
        public static float Star(Building_SushiBar bar, Pawn diner, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThoughtDef duet = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_PitThought_Duet"), ovation = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_PitThought_Applause");
            Pawn star = null;
            bool sang = false;
            foreach (Pawn p in bar.Map.mapPawns.FreeColonistsSpawned)
            {
                if (p == diner || p.needs == null || p.needs.mood == null || !p.Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                var mem = p.needs.mood.thoughts.memories;
                if (duet != null && mem.GetFirstMemoryOfDef(duet) != null) { star = p; sang = true; break; }
                if (star == null && ovation != null && mem.GetFirstMemoryOfDef(ovation) != null) star = p;
            }
            if (star == null) return 0f;
            MoteMaker.ThrowText(star.DrawPos, star.Map, "*signs a napkin*", 3f);
            try { Napkin(star, diner, bar); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a signed napkin: " + e, 81224556); }
            if (star.skills != null) star.skills.Learn(SkillDefOf.Social, 150f, true);
            why += sang ? ", and " + star.LabelShort + ", who sang with the diva at the bottom of the sea, was right there at the bar, and signed a napkin" : ", and the star of the drowned theatre was at the bar, and signed a napkin";
            return sang ? 0.4f : 0.2f;
        }

        // A SIGNED NAPKIN (round 1357): once a day a star's signature at the bar is a real napkin (OS_PitSignedNapkin,
        // CompPitSigned names the star), and the diner keeps it: in their pocket, or on the counter if they have none. A
        // colonist diner gets "a signed napkin" (+2); a visitor takes it home.
        public const string NapkinDef = "OS_PitSignedNapkin";

        static void Napkin(Pawn star, Pawn diner, Building_SushiBar bar)
        {
            PitLog log = PitLog.Get;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(NapkinDef);
            if (log == null || def == null) return;
            int day = GenDate.DaysPassed, last;
            if (log.napkinDay.TryGetValue(star.thingIDNumber, out last) && last == day) return;
            log.napkinDay[star.thingIDNumber] = day;
            Thing napkin = ThingMaker.MakeThing(def);
            CompPitSigned c = napkin.TryGetComp<CompPitSigned>();
            if (c != null) c.signer = star.LabelShort;
            if (diner == null || diner.inventory == null || !diner.inventory.innerContainer.TryAdd(napkin)) GenPlace.TryPlaceThing(napkin, bar.Position, bar.Map, ThingPlaceMode.Near);
            if (diner != null && diner.IsColonist) PitThoughts.Give(diner, "OS_PitThought_SignedNapkin");
            FansFor();
            if (diner != null && !diner.IsColonist && diner.Spawned && diner.Map == star.Map && !diner.HostileTo(Faction.OfPlayer))
                fans.Add(new Fan { fan = diner, star = star, until = Find.TickManager.TicksGame + FanTicks });
        }

        // THE STAR'S FANS (round 1377). A visitor who took a signed napkin home from the bar does not go straight home:
        // for half a day they trail after the star wherever they go on the cesspit's beach, keeping a few steps off
        // (a walk, every few seconds, when they fall behind). If the star walks down into the crystal water to dive, the
        // fan waves them off from the shore, and the star is glad of it (OS_PitThought_SeenOff, +3). Short-lived, so
        // kept in memory only: a load forgets them, which is harmless.
        public const int FanTicks = 30000;
        public const string SeenOffThought = "OS_PitThought_SeenOff";
        class Fan { public Pawn fan, star; public int until; public bool waved; }
        static readonly List<Fan> fans = new List<Fan>();
        static Game fansGame;       // round 1400: the fans belong to one game; loading another forgets them

        static void FansFor()
        {
            if (fansGame == Current.Game) return;
            fans.Clear();
            fansGame = Current.Game;
        }

        public static void Fans()
        {
            FansFor();
            if (fans.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            for (int i = fans.Count - 1; i >= 0; i--)
            {
                Fan f = fans[i];
                Pawn p = f.fan, s = f.star;
                if (now > f.until || p == null || s == null || !p.Spawned || p.Dead || p.Downed || p.InMentalState || p.HostileTo(Faction.OfPlayer) || s.Dead)
                { fans.RemoveAt(i); continue; }
                if (!s.Spawned || s.Map != p.Map) continue;
                Map map = s.Map;
                bool shore = Cesspit.IsSurface(map) && CesspitFish.IsCrystal(s.Position, map);
                if (shore && !f.waved)
                {
                    f.waved = true;
                    MoteMaker.ThrowText(p.DrawPos, map, "*waves*", 4f);
                    PitThoughts.Give(s, SeenOffThought);
                    Messages.Message(p.LabelShort + ", who got " + s.LabelShort + "'s autograph at the bar, has followed them all the way down to the beach, and stands at the edge of the crystal water waving them off.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                if (shore || p.Position.InHorDistOf(s.Position, 5f) || p.CurJobDef == JobDefOf.Goto) continue;
                IntVec3 c = CellFinder.RandomClosewalkCellNear(s.Position, map, 3, delegate(IntVec3 x) { return !CesspitFish.IsCrystal(x, map); });
                if (!c.IsValid || !p.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) continue;
                Job j = JobMaker.MakeJob(JobDefOf.Goto, c);
                j.locomotionUrgency = LocomotionUrgency.Walk;
                p.jobs.StartJob(j, JobCondition.InterruptForced);
                if (Rand.Chance(0.3f)) MoteMaker.ThrowText(p.DrawPos, map, Rand.Bool ? "*hurries after*" : "*clutches napkin*", 2.5f);
            }
        }

        public const string UsherDef = "Fish_Pit_Usherfish", ProgrammeDef = "OS_PitProgramme";
        public static readonly string[] Plays = { "The Barnacle King", "Whale Overboard!", "The Kelp Duchess", "Three Sisters and an Eel", "The Last Bath of Lady Gristle",
            "Dinner for a Hundred Fathoms", "Low Tide at the Opera", "The Lighthouse Keeper's Other Wife", "Salt: a Tragedy", "A Crab in Every Port", "The Drowning of Mr Plum",
            "Seven Wet Weddings", "The Understudy Goes On", "Night of the Ghost Light" };

        // THE PLAY'S OWN AUDIENCE (round 1350): a diver who climbs onto the stage with a programme on them is putting on that
        // play, and word gets round the cesspit. Each play has its own following, harmless creatures from other layers
        // (the bathhouse comes for The Last Bath of Lady Gristle, the crabs for A Crab in Every Port): two of them come in
        // and take seats in the house, where they count at the bow like anyone else. Once a dive (PitMapMemory.guestsCame).
        static readonly string[] Following = { "Fish_Pit_FrankingCrab", "Fish_Pit_TowelRay", "Fish_Pit_Lensfish", "Fish_Pit_LullabyEel",
            "Fish_Pit_LoofahCrab", "Fish_Pit_Stampfish", "Fish_Pit_MoonSnail", "Fish_Pit_NightlightSnail", "Fish_Pit_Soapfish", "Fish_Pit_TickCrab",
            "Fish_Pit_PlugSnail", "Fish_Pit_CradleFry", "Fish_Pit_RattleCrab", "Fish_Pit_Cogfish" };
        public const int GuestCount = 2;

        static void Guests(Pawn p, Thing stage, Map map, PitMapMemory mem)
        {
            string play = Programme(p);
            if (play == null) return;
            int k = Array.IndexOf(Plays, play);
            if (k < 0 || k >= Following.Length) return;
            mem.guestsCame = true;
            string defName = Following[k];
            if (PitCreatures.Sight(defName, false) > 0f) return;     // never bring a hunter into the house
            ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            FishInfo info = fish == null ? null : FishKinds.OfFish(fish);
            if (info == null || info.kind == null) return;
            int made = 0;
            for (int i = 0; i < GuestCount; i++)
            {
                IntVec3 c = CellFinder.RandomClosewalkCellNear(stage.Position, map, 9);
                if (!c.IsValid || c.InHorDistOf(stage.Position, 3f)) c = CellFinder.StandableCellNear(stage.Position + IntVec3.South * 6, map, 4f);
                if (!c.IsValid) continue;
                Pawn g = PawnGenerator.GeneratePawn(info.kind, null);
                if (g == null) continue;
                int grade = FishGrade.RollGrade();
                FishGrade.Give(g, grade, FishGrade.RollLook(grade));
                GenSpawn.Spawn(g, c, map, Rot4.Random);
                MoteMaker.ThrowText(g.DrawPos, map, "*takes a seat*", 3f);
                made++;
            }
            if (made == 0) return;
            Messages.Message("Word has got round the cesspit that tonight it is " + play + ", and it has its following: " + (made == 1 ? "a " + fish.label + " has" : made + " " + Find.ActiveLanguageWorker.Pluralize(fish.label, made) + " have") + " come down from somewhere far off in the dark and taken seats in the house, for " + p.LabelShort + ".", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
        }

        // an usherfish nearby hands a diver tonight's programme (round 655)
        static void Usher(Pawn p, Map map, PitMapMemory mem)
        {
            FishPawn usher = null;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == UsherDef && f.Position.InHorDistOf(p.Position, 2.5f)) { usher = f; break; }
            }
            if (usher == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ProgrammeDef);
            if (def == null) return;
            mem.programmed.Add(p.thingIDNumber);
            Thing t = ThingMaker.MakeThing(def);
            CompPitProgramme c = t.TryGetComp<CompPitProgramme>();
            if (c != null) c.play = Plays[Rand.Range(0, Plays.Length)];
            if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(usher.DrawPos, map, "*a programme*", 2.5f);
            PitLog log = PitLog.Get;
            if (log != null && c != null && !log.plays.Contains(c.play))
            {
                log.plays.Add(c.play);
                Messages.Message("A new play for the colony's collection of drowned theatre programmes: " + c.play + " (" + log.plays.Count + " of " + Plays.Length + ")." + (log.plays.Count == 7 ? " That is half a season. Word of it will have got round, down there." : log.plays.Count == Plays.Length ? " The whole season." : ""), new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
            if (!mem.toldProgramme)
            {
                mem.toldProgramme = true;
                Messages.Message("An usherfish has swum up to " + p.LabelShort + " and pressed a damp printed sheet into their hand: the programme for tonight's show, " + (c != null ? c.play : "a play") + ". Somebody performing it on the stage would do well to have read it.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // the drowned company comes up and performs on the beach, at half a season and at the full one (round 657)
        public static void Company()
        {
            PitLog log = PitLog.Get;
            if (log == null) return;
            int due = log.plays.Count >= Plays.Length ? 2 : log.plays.Count >= 7 ? 1 : 0;
            if (due <= log.company) return;
            Map m = CesspitDiving.Surface();
            if (m == null || GenLocalDate.HourOfDay(m) != 20) return;
            log.company = due;
            bool gala = due == 2;
            IntVec3 c;
            if (!CellFinder.TryFindRandomCell(m, x => CesspitFish.IsCrystal(x, m), out c)) c = m.Center;
            FleckMaker.WaterSplash(c.ToVector3Shifted(), m, 5f, 8f);
            MoteMaker.ThrowText(c.ToVector3Shifted(), m, gala ? "*the gala*" : "*the drowned company*", 5f);
            int n = 0;
            foreach (Pawn p in m.mapPawns.FreeColonistsSpawned)
            {
                if (!p.Awake()) continue;
                PitThoughts.Give(p, gala ? "OS_PitThought_Gala" : "OS_PitThought_Company");
                if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(gala ? 0.5f : 0.35f, JoyKindDefOf.Social);
                n++;
            }
            string text = gala
                ? "Tonight the whole drowned theatre has come up the cesspit: the usherfish showing everyone to places on the sand, the pheasant bettas hung along the driftwood like a proscenium, footlight fireflies all along the shore, the prompt gourami in a rock pool, and on the stage of the water the whole season, all fourteen plays, one after another, into the small hours. And at the end the diva rose out of the crystal water, white as a powdered face, and sang, and the beach wept.\n\nThe colony collected every programme. This was for them."
                : "Tonight, at eight, the drowned theatre's company came up the cesspit: usherfish, pheasant bettas, a prompt gourami in a rock pool, footlight fireflies along the edge of the crystal water, and they played for the colony on the beach. Nobody knew the words. It did not matter.\n\nThe colony has collected seven of the drowned theatre's programmes, half a season. Collect all fourteen and they may come again, with somebody special.";
            if (log.joinedCompany != null) text += "\n\nAnd in the leading part, in costume, older now and very happy, " + log.joinedCompany.LabelShort + ", who stayed with the company. They looked for the colony's faces in the crowd on the sand, and found them, and waved.";
            LookTargets at = new LookTargets(new TargetInfo(c, m));
            if (gala)
            {
                try
                {
                    Thing left = SeasonFrame(m, c);
                    if (left != null) { text += "\n\nWhen they had gone, there was something left on the sand where they had played: the whole season, all fourteen programmes, behind glass in a gilt frame. The colony's to keep."; at = new LookTargets(left); }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the framed season: " + e, 81224549); }
            }
            Find.LetterStack.ReceiveLetter(gala ? "The gala" : "The drowned company", text, LetterDefOf.PositiveEvent, at);
        }

        // THE PROSCENIUM (round 1380). After the gala, some of the curtain jellies (pheasant bettas since redraw 583) do
        // not go back down: they stay in the crystal water off the cesspit's beach, a living proscenium, for good. Each
        // evening at six, if fewer than ProsceniumSize are about on the surface, one more comes up the cesspit to take
        // its place in the row (once a day, prosceniumDay); the first evening after the gala they all come at once.
        public const int ProsceniumSize = 4;

        // the proscenium's curtain jellies on the surface are not part of its day or night: they never slip away (round 1381)
        public static bool Stays(string fish, Map map)
        {
            if (!Cesspit.IsSurface(map)) return false;
            PitLog log = PitLog.Get;
            if (log == null) return false;
            if (fish == PitClock.GrandfatherDef) return log.grandfatherHome;      // the grandfather on the beach (round 1382)
            return fish == CurtainDef && log.company >= 2;
        }

        public static void Proscenium()
        {
            PitLog log = PitLog.Get;
            if (log == null || log.company < 2) return;
            Map m = CesspitDiving.Surface();
            if (m == null || GenLocalDate.HourOfDay(m) != 18 || log.prosceniumDay == GenDate.DaysPassed) return;
            log.prosceniumDay = GenDate.DaysPassed;
            int have = 0;
            foreach (Pawn x in m.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == CurtainDef) have++;
            }
            if (have >= ProsceniumSize) return;
            bool first = have == 0;
            int come = first ? ProsceniumSize : 1;
            IntVec3 last = IntVec3.Invalid;
            for (int i = 0; i < come; i++)
            {
                IntVec3 c;
                if (!CellFinder.TryFindRandomCell(m, x => CesspitFish.IsCrystal(x, m) && x.Standable(m), out c)) break;
                FishPawn f = PitMenagerie.Spawn(CurtainDef, m, c);
                if (f == null) break;
                last = f.Position;
                FleckMaker.WaterSplash(f.DrawPos, m, 1.5f, 3f);
                MoteMaker.ThrowText(f.DrawPos, m, first ? "*the curtain stays*" : "*takes its place*", 3.5f);
            }
            if (!last.IsValid) return;
            if (first)
                Messages.Message("At six this evening the pheasant bettas of the drowned theatre's curtain came up out of the cesspit again, without the company, and settled along the crystal water in a row, the way they hung for the gala: a proscenium, around nothing, for the beach. They seem to mean to stay.", new LookTargets(new TargetInfo(last, m)), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE FRAMED SEASON (round 1351): after the gala the company leaves the whole season behind glass on the beach
        // (OS_PitSeasonFrame, minified, near where they played): Beauty for any room at home. Won, not built.
        public const string SeasonFrameDef = "OS_PitSeasonFrame";

        static Thing SeasonFrame(Map m, IntVec3 c)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(SeasonFrameDef);
            if (def == null) return null;
            IntVec3 dry = CellFinder.StandableCellNear(c, m, 12f);
            if (!dry.IsValid) return null;
            Thing frame = ThingMaker.MakeThing(def, def.MadeFromStuff ? GenStuff.DefaultStuffFor(def) : null);
            Thing mini = def.Minifiable ? MinifyUtility.MakeMinified(frame) : frame;
            return GenPlace.TryPlaceThing(mini, dry, m, ThingPlaceMode.Near) ? mini : null;
        }

        // THE MORNING PAPER (round 1352): a standing ovation on the drowned stage gets a notice. At seven the next morning a
        // drowned newspaper washes up by the cesspit's hole (OS_PitTheatreReview, CompPitReview: who, and in what), with a
        // review of the performance, and the performer, if they are alive, reads it: "a good notice" (+4, three days).
        public const string ReviewDef = "OS_PitTheatreReview";
        static readonly string[] Raves = { "TRIUMPH AT THE DROWNED THEATRE", "THE HOUSE ON ITS FINS", "A STAR IS DROWNED", "NOT A DRY SEAT IN THE HOUSE", "BRAVO, FROM THE BOTTOM OF THE SEA" };

        public static void Notices()
        {
            PitLog log = PitLog.Get;
            if (log == null || log.notices.Count == 0) return;
            Map m = CesspitDiving.Surface();
            if (m == null || GenLocalDate.HourOfDay(m) != 7) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ReviewDef);
            Thing hole = CesspitDiving.HoleOn(m);
            if (def == null || hole == null) return;
            var due = new List<KeyValuePair<int, string>>(log.notices);
            log.notices.Clear();
            foreach (KeyValuePair<int, string> kv in due)
            {
                Pawn star = null;
                foreach (Pawn w in PawnsFinder.AllMapsWorldAndTemporary_AliveOrDead)
                    if (w.thingIDNumber == kv.Key) { star = w; break; }
                if (star == null) continue;
                Thing paper = ThingMaker.MakeThing(def);
                CompPitReview c = paper.TryGetComp<CompPitReview>();
                if (c != null)
                {
                    c.star = star.LabelShort;
                    c.play = kv.Value;
                    c.headline = Raves[Rand.Range(0, Raves.Length)];
                }
                if (!GenPlace.TryPlaceThing(paper, hole.Position, m, ThingPlaceMode.Near)) continue;
                string inWhat = kv.Value.NullOrEmpty() ? "" : " in " + kv.Value;
                if (!star.Dead) PitThoughts.Give(star, "OS_PitThought_GoodNotice");
                Messages.Message("A drowned newspaper has come up the cesspit in the night and lies by the hole this morning, soaked, still readable: \"" + (c != null ? c.headline : "TRIUMPH AT THE DROWNED THEATRE") + "\", and a whole column about " + star.LabelShort + inWhat + ". The critic was a lobster. It was a rave.", new LookTargets(paper), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // the play on a programme the diver is carrying, or null
        static string Programme(Pawn p)
        {
            if (p.inventory == null) return null;
            ThingOwner<Thing> inv = p.inventory.innerContainer;
            for (int i = 0; i < inv.Count; i++)
            {
                CompPitProgramme c = inv[i].TryGetComp<CompPitProgramme>();
                if (c != null && !c.play.NullOrEmpty()) return c.play;
            }
            return null;
        }

        public const string CurtainDef = "Fish_Pit_CurtainJelly", IceDef = "OS_PitIntervalIce";

        // at noon the curtain jellies sink: the interval, and ice cream (round 656)
        static void Interval(Map map, PitMapMemory mem)
        {
            if (GenLocalDate.HourOfDay(map) != 12) return;
            int day = GenDate.DaysPassed;
            var curtains = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == CurtainDef) curtains.Add(f);
            }
            if (mem.intervalDay != day)
            {
                mem.intervalDay = day;
                for (int i = 0; i < curtains.Count; i++) MoteMaker.ThrowText(curtains[i].DrawPos, map, "*comes down*", 3f);
                Messages.Message("Noon in the drowned theatre: the pheasant bettas are coming down off the curtain rail, slowly, all at once, and the house lights are coming up. The interval. The bettas go round the house with something on their backs.", MessageTypeDefOf.NeutralEvent, false);
            }
            ThingDef ice = DefDatabase<ThingDef>.GetNamedSilentFail(IceDef);
            if (ice == null || curtains.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (mem.iced.Contains(p.thingIDNumber)) continue;
                FishPawn by = null;
                for (int i = 0; i < curtains.Count; i++) if (curtains[i].Position.InHorDistOf(p.Position, 3f)) { by = curtains[i]; break; }
                if (by == null) continue;
                mem.iced.Add(p.thingIDNumber);
                Thing t = ThingMaker.MakeThing(ice);
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(by.DrawPos, map, "*an ice cream*", 2.5f);
            }
        }

        // DISHES FROM A TRAY (round 1356): at the interval (noon) a diver in the house (within House of the stage) with the
        // colony's sea dishes in their pockets goes along the rows selling them like ices: up to TrayMax, each for twice what
        // it is worth, in old wet coins from the seats' pockets. "sold dishes at the interval" (+2). Once a dive.
        public const int TrayMax = 3;
        public const float TrayMarkup = 2f;

        // SCENERY (round 1398). The drowned company is always short of scenery. A diver in the house carrying one of the
        // drowned menagerie's painted boards (minified, in their pack) is found by the prompt gourami, who wants it
        // very badly for the third act of something, and the company pays for it out of the seats' pockets
        // (SceneryPrice silver, more for THE SEA SERPENT or THE MERMAID (GENUINE), which they have always wanted). Once a dive.
        public const int SceneryPrice = 90;

        static void Scenery(Map map, PitMapMemory mem, List<Thing> stages)
        {
            if (mem.sceneryBought) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.inventory == null) continue;
                bool inHouse = false;
                for (int i = 0; i < stages.Count && !inHouse; i++) inHouse = stages[i].Position.InHorDistOf(p.Position, House);
                if (!inHouse) continue;
                ThingOwner<Thing> inv = p.inventory.innerContainer;
                for (int i = 0; i < inv.Count; i++)
                {
                    MinifiedThing mt = inv[i] as MinifiedThing;
                    Building_PitMenagerieBoard b = mt == null ? null : mt.InnerThing as Building_PitMenagerieBoard;
                    if (b == null) continue;
                    string words = b.words ?? "a painted board";
                    int price = SceneryPrice * (words == "THE SEA SERPENT" || words == "THE MERMAID (GENUINE)" ? 2 : 1);
                    mem.sceneryBought = true;
                    Thing sold = mt.stackCount > 1 ? mt.SplitOff(1) : mt;
                    if (sold == mt) inv.Remove(mt);
                    sold.Destroy(DestroyMode.Vanish);
                    Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
                    silver.stackCount = price;
                    if (!inv.TryAdd(silver)) GenPlace.TryPlaceThing(silver, p.Position, map, ThingPlaceMode.Near);
                    MoteMaker.ThrowText(p.DrawPos, map, "*for the third act!*", 3.5f);
                    Messages.Message("The prompt gourami has spotted the menagerie board in " + p.LabelShort + "'s pack (" + words + ") and come darting out of the prompt box, beside itself: the drowned company needs it, for the third act of something. They have bought it off " + p.LabelShort + " for " + price + " old wet coins out of the seats' pockets and carried it off into the wings.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
            }
        }

        static void Tray(Map map, PitMapMemory mem, List<Thing> stages)
        {
            if (GenLocalDate.HourOfDay(map) != 12) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.inventory == null || mem.trayed.Contains(p.thingIDNumber)) continue;
                bool inHouse = false;
                for (int i = 0; i < stages.Count && !inHouse; i++) inHouse = stages[i].Position.InHorDistOf(p.Position, House);
                if (!inHouse) continue;
                int sold = 0;
                float paid = 0f;
                ThingOwner<Thing> inv = p.inventory.innerContainer;
                for (int i = inv.Count - 1; i >= 0 && sold < TrayMax; i--)
                {
                    Thing t = inv[i];
                    if (!Dishes.IsDish(t.def)) continue;
                    int n = Math.Min(t.stackCount, TrayMax - sold);
                    paid += t.MarketValue * n * TrayMarkup;
                    sold += n;
                    Thing gone = t.SplitOff(n);
                    gone.Destroy(DestroyMode.Vanish);
                }
                if (sold == 0) continue;
                mem.trayed.Add(p.thingIDNumber);
                int coins = Math.Max(1, (int)paid);
                Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
                silver.stackCount = coins;
                if (!inv.TryAdd(silver)) GenPlace.TryPlaceThing(silver, p.Position, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(p.DrawPos, map, "*dishes! sea dishes!*", 3f);
                PitThoughts.Give(p, "OS_PitThought_IntervalTray");
                Messages.Message("It is the interval, and " + p.LabelShort + " has gone along the rows of the drowned theatre with the colony's dishes like an ice-cream seller, and sold " + (sold == 1 ? "one" : sold.ToString()) + " to the house for " + coins + " old wet coins out of the seats' pockets. The usherfish did not approve.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // THE INTERVAL BELL (round 1347): at one o'clock the interval is over and a bell rings somewhere in the wreck. Any
        // diver who had an ice cream (was in the house at the interval) and is not back within House of the stage gets
        // glared at by an usherfish, the nearest one, wherever it is: OS_PitThought_UsherGlare (-1). Those back in their
        // seats get nothing but the second half. Once a day.
        static void Bell(Map map, PitMapMemory mem, List<Thing> stages)
        {
            if (GenLocalDate.HourOfDay(map) != 13 || mem.bellDay == GenDate.DaysPassed) return;
            mem.bellDay = GenDate.DaysPassed;
            var ushers = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == UsherDef) ushers.Add(f);
            }
            var late = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (!mem.iced.Contains(p.thingIDNumber)) continue;
                bool seated = false;
                for (int i = 0; i < stages.Count; i++) if (stages[i].Position.InHorDistOf(p.Position, House)) { seated = true; break; }
                if (!seated) late.Add(p);
            }
            for (int i = 0; i < stages.Count; i++) MoteMaker.ThrowText(stages[i].DrawPos, map, "*ding-ding*", 3f);
            if (late.Count == 0 || ushers.Count == 0)
            {
                Messages.Message("One o'clock in the drowned theatre: a bell rings somewhere in the wreck, twice, and the pheasant bettas are going back up to the curtain rail. The second half.", MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            var names = new List<string>();
            for (int j = 0; j < late.Count; j++)
            {
                Pawn p = late[j];
                FishPawn near = ushers[0];
                for (int i = 1; i < ushers.Count; i++)
                    if (ushers[i].Position.DistanceToSquared(p.Position) < near.Position.DistanceToSquared(p.Position)) near = ushers[i];
                MoteMaker.ThrowText(near.DrawPos, map, "*glares*", 3f);
                PitThoughts.Give(p, "OS_PitThought_UsherGlare");
                names.Add(p.LabelShort);
            }
            Messages.Message("One o'clock in the drowned theatre: a bell rings somewhere in the wreck, twice, and the interval is over, and " + GenText.ToCommaList(names, true) + (late.Count == 1 ? " is" : " are") + " not back in " + (late.Count == 1 ? "their seat" : "their seats") + ". Across the whole house an usherfish has turned, very slowly, and is looking at them.", new LookTargets(late[0]), MessageTypeDefOf.NeutralEvent, false);
        }

        public const string ShellDef = "OS_PitFootlightShell", FootlightDef = "OS_PitFootlight";

        // a sushi bar lit by footlights (round 658)
        public static float Footlit(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(FootlightDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            int n = 0;
            for (int i = 0; i < all.Count; i++) if (all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) n++;
            if (n < 3) return 0f;
            why += ", and the bar was lit from below by footlights, like a stage";
            return 0.15f;
        }

        // ---------------------------------------------------------------- the footlights (round 1594)
        // At night a diver on the stage calls the footlight fireflies in out of the dark (up to FootCall of them within
        // FootFrom come and settle along its front). With FootNeed or more within FootReach of the stage for FootLooks
        // looks, their lanterns come up one after another and the diver, lit from below, gives a soliloquy to the dark
        // house: OS_PitThought_Footlights (+3), Artistic and a little recreation. Once a dive (PitMapMemory.footlit).
        public const string FireflyDef = "Fish_Pit_FootlightSnail";
        public const int FootNeed = 2, FootLooks = 3, FootCall = 4;
        public const float FootReach = 3.5f, FootFrom = 30f, FootArtistic = 1500f, FootJoy = 0.2f;
        static readonly string[] Soliloquies =
        {
            "the one about the sea, and what it keeps",
            "the one where the king forgives everybody, too late",
            "the one about a lighthouse keeper who forgot what the light was for",
            "the one that is mostly a list of people who are not coming back",
            "the one that ends, \"and so to bed\"",
            "the one about a drowned town, and the bells that still ring in it on Sundays",
        };

        public static List<FishPawn> Fireflies(Map map, IntVec3 at, float r)
        {
            var near = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != FireflyDef || Hunting(f)) continue;
                if (f.Position.InHorDistOf(at, r)) near.Add(f);
            }
            return near;
        }

        static void Footlights(Pawn p, Thing stage, Map map, PitMapMemory mem)
        {
            int id = p.thingIDNumber;
            if (p.Downed || mem.footlit.Contains(id)) return;
            List<FishPawn> lit = Fireflies(map, stage.Position, FootReach);
            if (lit.Count < FootNeed)
            {
                mem.footLooks.Remove(id);
                int called = 0;
                foreach (FishPawn f in Fireflies(map, stage.Position, FootFrom))
                {
                    if (called >= FootCall) break;
                    if (f.Position.InHorDistOf(stage.Position, FootReach)) continue;
                    if (f.CurJob != null && f.CurJob.def == JobDefOf.Goto && f.CurJob.targetA.Cell.InHorDistOf(stage.Position, FootReach)) { called++; continue; }
                    IntVec3 to;
                    if (!CellFinder.TryFindRandomReachableNearbyCell(stage.Position, map, 2.5f, TraverseParms.For(f), c => c.Standable(map) && c.GetFirstPawn(map) == null, null, out to)) continue;
                    Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
                    job.locomotionUrgency = LocomotionUrgency.Walk;
                    f.jobs.StartJob(job, JobCondition.InterruptForced);
                    MoteMaker.ThrowText(f.DrawPos, map, "*flicker*", 2f);
                    called++;
                }
                return;
            }
            int n;
            mem.footLooks.TryGetValue(id, out n);
            mem.footLooks[id] = ++n;
            for (int i = 0; i < lit.Count; i++) if (i < n * 2) MoteMaker.ThrowText(lit[i].DrawPos, map, "*glow*", 2f);
            if (n < FootLooks) return;
            mem.footLooks.Remove(id);
            mem.footlit.Add(id);
            PitThoughts.Give(p, "OS_PitThought_Footlights");
            if (p.skills != null) p.skills.Learn(SkillDefOf.Artistic, FootArtistic, true);
            if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(FootJoy, JoyKindDefOf.Meditative);
            MoteMaker.ThrowText(p.DrawPos, map, "*a soliloquy*", 4f);
            bool fennec = false;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == GhostLightDef && f.Position.InHorDistOf(stage.Position, 6f)) { fennec = true; break; }
            }
            Messages.Message("The footlight fireflies have come in out of the dark and settled along the front of the drowned stage, " + lit.Count + " of them, and one after another their lanterns came up amber, the whole line, the way footlights come up before a play. " + p.LabelShort + " stood in the light of them, lit from below, the house beyond gone quite black, and gave a soliloquy to nobody: " + Soliloquies[Rand.Range(0, Soliloquies.Length)] + ", the long kind that a play stops for." + (fennec ? " Out by the ghost light two eyes shone, and did not blink until it was over." : "") + " Nobody clapped. It did not matter.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        public const string GhostLightDef = "Fish_Pit_GhostLightJelly";
        static readonly string[] Parts = { "a crown of paper", "a ruff", "a sailor's cap", "a wig of seaweed", "a cloak of red velvet", "a fool's motley", "a long white gown" };

        // at night by the ghost light, the dead perform (round 659)
        static void Ghosts(Map map, PitMapMemory mem, List<Thing> stages)
        {
            var lights = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Fish == null || f.Fish.defName != GhostLightDef) continue;
                for (int i = 0; i < stages.Count; i++) if (stages[i].Position.InHorDistOf(f.Position, 6f)) { lights.Add(f); break; }
            }
            if (lights.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (mem.ghosted.Contains(p.thingIDNumber) || p.Downed) continue;
                FishPawn light = null;
                for (int i = 0; i < lights.Count; i++) if (lights[i].Position.InHorDistOf(p.Position, 5f)) { light = lights[i]; break; }
                if (light == null) continue;
                mem.ghosted.Add(p.thingIDNumber);
                Pawn dead = Mourned(p);
                MoteMaker.ThrowText(light.DrawPos, map, "*the ghosts perform*", 4f);
                if (dead == null)
                {
                    if (!mem.toldGhosts)
                    {
                        mem.toldGhosts = true;
                        Messages.Message("By the ghost light, " + p.LabelShort + " has seen the ghosts of the drowned theatre's old company, pale and in costume, playing to the empty house. They do not seem to mind being watched.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    continue;
                }
                PitThoughts.Give(p, "OS_PitThought_GhostStage");
                PitLost.Soften(p, dead);
                string aside = "";
                try { aside = StepAside(p, dead, map, mem, stages); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the understudy stepping aside: " + e, 81224547); }
                Messages.Message("By the ghost light, " + p.LabelShort + " has seen the ghosts of the drowned theatre performing on the empty stage, pale, in costume, and among them, in " + Parts[Rand.Range(0, Parts.Length)] + ", " + dead.LabelShort + ", who died. They took a bow, and looked straight at " + p.LabelShort + ", and smiled." + aside, new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // THE UNDERSTUDY STEPS ASIDE (round 1349): if the understudy is by the stage (within 6) when a diver sees their own
        // dead among the ghosts, it knows that part is taken. It stops, bows to the ghost, and goes off into the wings: it
        // does not hunt again this dive (PitMapMemory.understudyStepped; Understudy calms it like an applauded one).
        static string StepAside(Pawn p, Pawn dead, Map map, PitMapMemory mem, List<Thing> stages)
        {
            if (mem.understudyStepped) return "";
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != UnderstudyDef) continue;
                bool near = false;
                for (int i = 0; i < stages.Count && !near; i++) near = stages[i].Position.InHorDistOf(f.Position, 6f);
                if (!near) continue;
                mem.understudyStepped = true;
                if (Hunting(f)) f.mindState.mentalStateHandler.CurState.RecoverFromState();
                MoteMaker.ThrowText(f.DrawPos, map, "*steps aside*", 3.5f);
                return " The understudy, who had been in the wings all night wanting every part there is, looked at " + dead.LabelShort + " for a long moment, and bowed to them, and stepped back into the dark. It knows when a part is taken. It will not hunt anybody else this dive.";
            }
            return "";
        }

        // a dead colonist the diver grieves for, or any dead colonist, or null
        public static Pawn Mourned(Pawn p)
        {
            if (p.needs != null && p.needs.mood != null)
                foreach (Thought_Memory m in p.needs.mood.thoughts.memories.Memories)
                    if (m.otherPawn != null && m.otherPawn.Dead && m.otherPawn.RaceProps.Humanlike && m.otherPawn.Faction == Faction.OfPlayer) return m.otherPawn;
            var dead = new List<Pawn>();
            foreach (Pawn w in Find.WorldPawns.AllPawnsDead)
                if (w.RaceProps.Humanlike && w.Faction == Faction.OfPlayer) dead.Add(w);
            return dead.Count == 0 ? null : dead[Rand.Range(0, dead.Count)];
        }

        public const string DivaDef = "Fish_Pit_Diva";   // the diva indri (redesign 91; was a great pale singing whale)

        // the diva, alive on the layer, or null (round 652)
        static FishPawn Diva(Map map)
        {
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == DivaDef) return f;
            }
            return null;
        }

        // at seven in the evening, whoever sang with the diva sings her song at home (round 652)
        public static void Dusk()
        {
            PitLog log = PitLog.Get;
            if (log == null || log.duet.Count == 0) return;
            try { DivaRises(log); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the diva on the beach: " + e, 81224527); }
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
            {
                Map map = maps[m];
                if (!map.IsPlayerHome || GenLocalDate.HourOfDay(map) != 19) continue;
                Pawn singer = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    if (log.duet.Contains(p.thingIDNumber) && p.Awake() && !p.Downed) { singer = p; break; }
                if (singer == null) continue;
                // IN HARMONY (round 1316): a second colonist who sang with the diva, awake within twelve steps of the
                // first, takes the other part, and the song is sung as she sang it, in two voices: it carries further
                // (eighteen steps) and is heard the better for it (+6 in place of +3); the two singers are glad too.
                Pawn second = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    if (p != singer && log.duet.Contains(p.thingIDNumber) && p.Awake() && !p.Downed && p.Position.InHorDistOf(singer.Position, 12f)) { second = p; break; }
                MoteMaker.ThrowText(singer.DrawPos, map, "*sings the diva's song*", 4f);
                if (second != null) MoteMaker.ThrowText(second.DrawPos, map, "*takes the other part*", 4f);
                float reach = second != null ? 18f : 12f;
                int heard = 0;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p == singer || p == second || !p.Awake()) continue;
                    if (!p.Position.InHorDistOf(singer.Position, reach) && (second == null || !p.Position.InHorDistOf(second.Position, reach))) continue;
                    PitThoughts.Give(p, second != null ? "OS_PitThought_HeardHarmony" : "OS_PitThought_HeardDiva");
                    heard++;
                }
                if (second != null)
                {
                    PitThoughts.Give(singer, "OS_PitThought_SangHarmony");
                    PitThoughts.Give(second, "OS_PitThought_SangHarmony");
                    if (!log.harmonyTold)
                    {
                        log.harmonyTold = true;
                        Messages.Message(singer.LabelShort + " and " + second.LabelShort + " both sang with the diva once, and tonight, for the first time, they have sung her song together, each taking a part, the way she sang it at the bottom of the sea. It carries a long way.", new LookTargets(singer), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
                if (!log.duetTold && heard > 0)
                {
                    log.duetTold = true;
                    Messages.Message("As the sun goes down, " + singer.LabelShort + " has started to sing the song the diva sang with them at the bottom of the sea. Everyone near enough has stopped what they were doing to listen. They will sing it every evening.", new LookTargets(singer), MessageTypeDefOf.PositiveEvent, false);
                }
            }
        }

        // THE DIVA ON THE BEACH (round 1317): once a year, on the day of the colony's first duet with her, when her song
        // is sung at dusk on the cesspit's beach, the diva hears it, all the way down, and comes up the cesspit to answer
        // it: she rises out of the crystal water and sings it back. Everyone awake on the beach map is moved (+8 for
        // three days), and a letter. Older saves start counting from the day the song is first sung after this round.
        static void DivaRises(PitLog log)
        {
            Map m = CesspitDiving.Surface();
            if (m == null || !m.IsPlayerHome || GenLocalDate.HourOfDay(m) != 19) return;
            int day = GenLocalDate.DayOfYear(m), year = GenLocalDate.Year(m);
            if (log.duetDay < 0) { log.duetDay = day; log.divaYear = year; return; }
            if (day != log.duetDay || year <= log.divaYear) return;
            Pawn singer = null;
            foreach (Pawn p in m.mapPawns.FreeColonistsSpawned)
                if (log.duet.Contains(p.thingIDNumber) && p.Awake() && !p.Downed) { singer = p; break; }
            if (singer == null) return;
            log.divaYear = year;
            IntVec3 c;
            Thing hole = CesspitDiving.HoleOn(m);
            IntVec3 near = hole != null ? hole.Position : singer.Position;
            if (!CellFinder.TryFindRandomCellNear(near, m, 12, x => CesspitFish.IsCrystal(x, m), out c) && !CellFinder.TryFindRandomCell(m, x => CesspitFish.IsCrystal(x, m), out c)) c = near;
            FleckMaker.WaterSplash(c.ToVector3Shifted(), m, 4f, 6f);
            MoteMaker.ThrowText(c.ToVector3Shifted(), m, "*the diva sings*", new UnityEngine.Color(0.85f, 0.75f, 1f), 6f);
            int n = 0;
            foreach (Pawn p in m.mapPawns.FreeColonistsSpawned)
            {
                if (!p.Awake() || p.Dead) continue;
                PitThoughts.Give(p, "OS_PitThought_DivaOnTheBeach");
                n++;
            }
            Find.LetterStack.ReceiveLetter("The diva on the beach",
                "A year ago today, at the bottom of the sea, the diva sang with " + (log.duet.Count > 1 ? "one of the colony" : "a diver of the colony") + " on the drowned theatre's stage. Tonight, when " + singer.LabelShort + " began her song at dusk as they always do, the crystal water went quite still, and then she came up out of it, all the way up the cesspit, streaming, enormous, and sang it back.\n\nShe sang it through once, to the whole beach, and went down again. " + (n > 1 ? "Everyone who heard it" : singer.LabelShort) + " will remember it. She will come again, on this day, as long as somebody here sings her song.",
                LetterDefOf.PositiveEvent, new LookTargets(c, m));
        }

        public const string BouquetDef = "OS_PitBouquet";

        // the house throws things onto the stage (round 651); says what, for the message
        static string Bouquet(Pawn p, List<FishPawn> house, Map map)
        {
            var found = new List<string>();
            ThingDef bq = DefDatabase<ThingDef>.GetNamedSilentFail(BouquetDef);
            if (bq != null && GenPlace.TryPlaceThing(ThingMaker.MakeThing(bq), p.Position, map, ThingPlaceMode.Near)) found.Add("a bouquet of sea flowers");
            Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
            silver.stackCount = Rand.RangeInclusive(2, 4) * house.Count;
            if (GenPlace.TryPlaceThing(silver, p.Position, map, ThingPlaceMode.Near)) found.Add(silver.stackCount + " coins");
            var count = new Dictionary<ThingDef, int>();
            ThingDef most = null;
            for (int i = 0; i < house.Count; i++)
            {
                ThingDef k = house[i].Fish;
                int c;
                count.TryGetValue(k, out c);
                count[k] = ++c;
                if (most == null || c > count[most]) most = k;
            }
            if (most != null)
            {
                Thing fish = ThingMaker.MakeThing(most);
                fish.stackCount = Math.Min(most.stackLimit, count[most] >= 3 ? 2 : 1);
                if (GenPlace.TryPlaceThing(fish, p.Position, map, ThingPlaceMode.Near))
                    found.Add(fish.stackCount == 1 ? Find.ActiveLanguageWorker.WithIndefiniteArticle(most.label) + " (the " + Find.ActiveLanguageWorker.Pluralize(most.label) + " threw one of their own)" : "two " + Find.ActiveLanguageWorker.Pluralize(most.label) + " (the " + Find.ActiveLanguageWorker.Pluralize(most.label) + " threw some of their own)");
            }
            ThingDef pearl = DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaPearl");
            if (pearl != null && house.Count >= 8 && GenPlace.TryPlaceThing(ThingMaker.MakeThing(pearl), p.Position, map, ThingPlaceMode.Near)) found.Add("a sea pearl");
            if (found.Count == 0) return "";
            string list = found.Count == 1 ? found[0] : string.Join(", ", found.GetRange(0, found.Count - 1).ToArray()) + " and " + found[found.Count - 1];
            return " Things come flying onto the stage at their feet: " + list + ".";
        }

        // "two usherfish, a curtain jelly and a towel flatworm"
        static string Names(List<FishPawn> house)
        {
            var count = new Dictionary<string, int>();
            var order = new List<string>();
            for (int i = 0; i < house.Count; i++)
            {
                string l = house[i].Fish.label;
                if (!count.ContainsKey(l)) { count[l] = 0; order.Add(l); }
                count[l]++;
            }
            var parts = new List<string>();
            for (int i = 0; i < order.Count && i < 5; i++)
                parts.Add(count[order[i]] == 1 ? Find.ActiveLanguageWorker.WithIndefiniteArticle(order[i]) : count[order[i]] + " " + Find.ActiveLanguageWorker.Pluralize(order[i], count[order[i]]));
            if (order.Count > 5) parts.Add("others");
            if (parts.Count == 1) return parts[0];
            return string.Join(", ", parts.GetRange(0, parts.Count - 1).ToArray()) + " and " + parts[parts.Count - 1];
        }
    }

    // THE HOUSE (round 1498): a drowned stage's inspect line says how the house stands: by day who is in it (the
    // creatures PitStage.InTheHouse counts at the bow), whether the prompt gourami is in its box, and who is on the
    // boards, how far into their show; at night, the ghost light; and the colony's programmes.
    public class CompProperties_PitStageHouse : CompProperties
    {
        public CompProperties_PitStageHouse() { compClass = typeof(CompPitStageHouse); }
    }

    public class CompPitStageHouse : ThingComp
    {
        public override string CompInspectStringExtra()
        {
            try
            {
                if (!parent.Spawned) return null;
                Map map = parent.Map;
                CesspitDive cd = CesspitDive.Get;
                if (cd == null || cd.layer != map || cd.biome != PitStage.Key) return null;
                PitMapMemory mem = PitMapMemory.Of(map);
                if (mem == null) return null;
                var lines = new List<string>();
                if (PitBiomes.NightNow())
                {
                    int flies = PitStage.Fireflies(map, parent.Position, PitStage.FootReach).Count;      // round 1594
                    lines.Add("Night: the ghost light is on, and nobody comes to watch." + (flies == 0 ? "" : " Footlight fireflies along the front: " + flies + (flies >= PitStage.FootNeed ? ", enough to light a soliloquy" : "")));
                }
                else
                {
                    List<FishPawn> house = PitStage.InTheHouse(map, parent.Position);
                    bool prompt = false;
                    for (int i = 0; i < house.Count; i++) if (house[i].Fish.defName == PitStage.PromptDef && house[i].Position.InHorDistOf(parent.Position, 4f + PitStage.Reach)) prompt = true;
                    string h = house.Count == 0 ? "In the house: nobody, not even a fish" : "In the house: " + house.Count + (house.Count == 1 ? " creature" : " creatures") + (house.Count >= 3 ? ", enough for an ovation" : ", a smattering at most");
                    lines.Add(h + (prompt ? "; the prompt gourami is in its box" : ""));
                    foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    {
                        int n;
                        if (!p.Position.InHorDistOf(parent.Position, PitStage.Reach) || !mem.onStage.TryGetValue(p.thingIDNumber, out n)) continue;
                        lines.Add(mem.bowed.Contains(p.thingIDNumber) ? "On the boards: " + p.LabelShort + ", taking a curtain call" : "On the boards: " + p.LabelShort + ", scene " + Math.Min(n, PitStage.Looks) + " of " + PitStage.Looks);
                    }
                }
                PitLog log = PitLog.Get;
                if (log != null) lines.Add("Programmes collected: " + log.plays.Count + " of " + PitStage.Plays.Length);
                return string.Join("\n", lines.ToArray());
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned stage's house: " + e, 81237272); return null; }
        }
    }

    // a pot of the understudy's greasepaint: put some on and give a show at home (round 653)
    public class CompUseEffect_PitGreasepaint : CompUseEffect
    {
        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            if (p.MapHeld == null || !p.MapHeld.IsPlayerHome) return "Only at home, where there is an audience.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                Map map = usedBy.Map;
                if (map == null) return;
                int n = 0;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p == usedBy || !p.Awake() || !p.Position.InHorDistOf(usedBy.Position, 10f)) continue;
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(0.15f, JoyKindDefOf.Social);
                    PitThoughts.Give(p, "OS_PitThought_GreasepaintShow");
                    n++;
                }
                if (usedBy.skills != null) usedBy.skills.Learn(SkillDefOf.Artistic, 1500f, true);
                PitLog log = PitLog.Get;
                if (log != null) log.greasepainted[usedBy.thingIDNumber] = Find.TickManager.TicksGame;     // round 1353: the understudy will know its colours
                MoteMaker.ThrowText(usedBy.DrawPos, map, n > 0 ? "*a show, for " + n + "*" : "*a show, for nobody*", 3f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a greasepaint show: " + e, 81224046); }
        }
    }

    // a programme from the drowned theatre, and the play on it (round 655)
    public class CompPitProgramme : ThingComp
    {
        public string play;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref play, "osPlay", null);
        }

        public override string TransformLabel(string label) { return play.NullOrEmpty() ? label : label + ": " + play; }

        public override string CompInspectStringExtra()
        {
            return play.NullOrEmpty() ? null : "Tonight: " + play + ", at the drowned theatre.";
        }
    }

    public class CompProperties_PitProgramme : CompProperties { public CompProperties_PitProgramme() { compClass = typeof(CompPitProgramme); } }

    // a napkin from the sushi bar signed by a star of the drowned theatre (round 1357)
    public class CompPitSigned : ThingComp
    {
        public string signer;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref signer, "osSigner", null);
        }

        public override string TransformLabel(string label) { return signer.NullOrEmpty() ? label : label + " (" + signer + ")"; }

        public override string CompInspectStringExtra() { return signer.NullOrEmpty() ? null : "Signed by " + signer + ", star of the drowned theatre."; }
    }

    public class CompProperties_PitSigned : CompProperties { public CompProperties_PitSigned() { compClass = typeof(CompPitSigned); } }

    // a drowned newspaper's review of a performance on the drowned stage (round 1352)
    public class CompPitReview : ThingComp
    {
        public string star, play, headline;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref star, "osStar", null);
            Scribe_Values.Look(ref play, "osPlay", null);
            Scribe_Values.Look(ref headline, "osHeadline", null);
        }

        public override string TransformLabel(string label) { return star.NullOrEmpty() ? label : label + " (" + star + ")"; }

        public override string CompInspectStringExtra()
        {
            if (star.NullOrEmpty()) return null;
            return (headline.NullOrEmpty() ? "" : headline + ": ") + star + (play.NullOrEmpty() ? "" : " in " + play) + ", reviewed.";
        }
    }

    public class CompProperties_PitReview : CompProperties { public CompProperties_PitReview() { compClass = typeof(CompPitReview); } }

    // THE GHOST LIGHT (round 1315): the ghost-light fennec, butchered, gives up the bare bulb it carried about the
    // drowned theatre at night (OS_PitGhostBulb). On a pole at home (OS_PitGhostLight) it is a theatre's ghost light:
    // it needs no power, and like the one on the drowned stage it burns only at night, from dusk to dawn.
    public class CompProperties_PitNightGlower : CompProperties_Glower
    {
        public CompProperties_PitNightGlower() { compClass = typeof(CompPitNightGlower); }
    }

    public class CompPitNightGlower : CompGlower
    {
        bool wasNight;

        static bool Night(Map map)
        {
            if (map == null) return false;
            int h = GenLocalDate.HourOfDay(map);
            return h >= 19 || h < 5;
        }

        protected override bool ShouldBeLitNow
        {
            get { return parent.Spawned && Night(parent.Map); }
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            if (!parent.Spawned) return;
            bool n = Night(parent.Map);
            if (n == wasNight) return;
            wasNight = n;
            try { UpdateLit(parent.Map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the ghost light: " + e, 81224526); }
        }
    }
}
