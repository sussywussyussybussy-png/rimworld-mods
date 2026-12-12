// THE DROWNED PHOTOGRAPHER'S STUDIO (round 840), a stratum below the unbottom. A portrait studio sunk whole: dark
// polished boards (OS_PitStudioBoards) under painted backdrops gone soft with the water, a velvet chair, a potted palm,
// and big wooden portrait cameras on tripods (OS_PitFeature_PortraitCamera) with black cloths over their backs, their
// brass lenses all turned on the chair. On the walls, in frames, photographs of people nobody knows. By day tripod giraffes
// stand stock still among the stands, flashbulb ostracods drift and go off, and sepia moths fade everything they
// settle on; at night negative zebras stand among the drying prints, darkroom moles glow red over the trays, and the
// shutter owl hunts in the flash. Very rarely the sepia thylacine comes in, which is not so much a thylacine as a
// photograph of one.
// Redesign 21 (9 Dec): these were a crab, a jelly, a snail, a squid, a cuttle, a shark and a whale. The defNames stay.
//  - SITTING FOR A PORTRAIT (round 840). A diver who stands at a camera (within Reach) CameraLooks looks sits for a
//    portrait, once a dive each (satForPortrait): the cloth lifts by itself, a flash, and a photograph slides out of the
//    back of the camera, already developed, and it is of the diver, but as they never were: one of Portraits, one the
//    colony has not been given yet if any (PitLog.portraitsTaken). They keep it: OS_PitPhotograph, new art.
//    OS_PitThought_SatForAPortrait (+3). ErrorOnce 81224179.
//  - THE FLASH (round 841). By day each flashbulb ostracod, once a dive (flashGone), goes off when a diver comes within
//    FlashReach of it: a white flash and a pop. The diver is dazzled (stunned FlashStunDiver ticks), but so is every wild
//    creature within FlashBlind cells, for FlashStunHunter ticks, and any of them that was hunting loses the trail and
//    gives up the hunt. OS_PitThought_Flashbulb stage 1 (+2, saved by the flash) if a hunter was dazzled, else stage 0
//    (-1, seeing spots).
//  - THE DARKROOM (round 842). At night a darkroom mole that comes within FixReach of a diver carrying a photograph from
//    the studio, once a dive each (photoFixed), goes over it with its nose glowing red, like a safelight over a tray, and fixes it:
//    the photograph is gone, and in its place a framed portrait, OS_PitFramedPortrait (new art), a minified piece of
//    furniture for home, beautiful (Beauty). PitLog.portraitsFramed. OS_PitThought_RedLight (+2).
//  - AN OLD PHOTOGRAPH (round 843). A diver within SepiaReach of the sepia thylacine and in sight of it, once a dive each
//    (sepiaSeen), goes brown and cream at the edges, like everything near it, and for a moment is inside an old
//    photograph: of a colonist who died (PitStage.Mourned), as they were, OS_PitThought_OldPhotograph stage 1 (+4); or,
//    if there is nobody to mourn, of the diver themselves as a child, by their childhood backstory, stage 0 (+3).
//  - THE GROUP PHOTOGRAPH (round 844). By day, once a dive (groupTaken), when every diver on the layer, at least two,
//    stands within GroupReach of the same tripod giraffe, it braces its legs and holds very still, and so do they, a long
//    exposure (each stunned GroupHold ticks): a group photograph. Every diver gets a photograph (OS_PitPhotograph,
//    which a darkroom mole will frame), OS_PitThought_GroupPhoto (+3), and thinks the better of every other diver in
//    it (OS_PitThought_InThePhotoWithMe, an opinion memory, +5 for 10 days). PitLog.groupPhotos.
//  - IN THE FLASH (round 845). The shutter owl is the one thing the flash does not blind: when a flashbulb ostracod goes
//    off, a shutter owl within FlashBlind shuts its great eyes with a click (it is not stunned and does not give up a
//    hunt), and for ShutterTicks after any flash on the layer (shutterUntil) every shutter owl sees ShutterSight times
//    as far, in the white afterglow when nothing else can see (PitStudio.InTheFlash, in PitHunt's sight check). The
//    flash's message says so when one heard it. Since the ostracods are day life and the owls night life and they only
//    meet in the changeover hours, a camera's flash counts too: a diver who sits for a portrait at night sets off the
//    afterglow (shutterUntil), and the shutter owls come looking.
//  - VINTAGE (round 846). By day a sepia moth that comes within SnailReach of a diver, once a dive each (sepiaFaded),
//    settles on the plainest thing they are wearing that has a quality (the lowest quality, Legendary excepted) and
//    fades it to sepia: it is a step finer (quality +1), as old things are, and older (VintageWear of its hit points
//    gone). OS_PitThought_Vintage (+1). A diver wearing nothing it can fade is only settled on.
//  - IN NEGATIVE (round 847). At night a negative zebra that comes within NegativeReach of a diver, once a dive each
//    (negativeTurned), turns them inside out, like itself: for NegativeTicks they are a negative, dark where they were
//    pale and pale where they were dark (inverted, diver -> until), and in the dark of the studio hunters take them for a
//    gap in the dark and do not start after them (PitStudio.InNegative, in PitHunt), all but the shutter owl, which
//    reads negatives. OS_PitThought_InNegative (-1).
//  - A FACE ON THE WALL (round 848). Framed portraits (round 842) within a sushi bar's stock radius are a face on the
//    wall for the diners: FaceStars, and FacePerFrame more for every frame there, at most FaceMax; the review names one
//    of the portraits the colony has been given. PitStudio.Faces, ErrorOnce 81224180.
//  - THE PHOTOGRAPHER (round 849, the studio finished). When the colony has been given all sixteen portraits
//    (PitLog.portraitsTaken), the next time a diver is on the layer the photographer comes out from under the black
//    cloth of the biggest camera: a great old anglerfish whose lure is a flashbulb and whose one eye is a brass lens.
//    It takes one last photograph, of every diver there and every colonist who ever sat, and the lights go out. Every
//    hunt on the layer ends; every colonist has OS_PitThought_ThePhotographer (+6 there, +3 elsewhere); a letter; and a
//    diver is given its camera, OS_PitStudioCamera (Building_PitStudioCamera, new art): every CamDays days, at CamHour,
//    it goes off by itself, and every colonist awake in its room has OS_PitThought_SatForTheCamera (+2), and a photograph
//    lies beside it (unless CamKeep are there already). From then on nothing hunts in the studio (PitStudio.PackedUp, in
//    PitHunt). PitLog.studioPacked. ErrorOnce 81224181.
//  - HOME IN THE TRAY (round 1533). At night a darkroom mole that comes within FixReach of a diver with no photograph for
//    it to fix, once a dive each (trayShown, and not a diver it fixed one for that dive), goes along a developing tray
//    with its nose glowing, and the picture that comes up is home, now (the player home map with the most colonists):
//    hostiles coming in at the edge of the print, smoke over the roofs, a colonist down or not themselves, if any of
//    that is so (OS_PitThought_HomeInTheTray stage 1, -3, a negative message); otherwise one colonist at home doing
//    what they are doing, in that weather, or the empty colony waiting (stage 0, +2). ErrorOnce 81237441.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitStudio
    {
        public const string Key = "Studio", CameraDef = "OS_PitFeature_PortraitCamera", Boards = "OS_PitStudioBoards", WhaleDef = "Fish_Pit_SepiaWhale";
        public const string PhotoDef = "OS_PitPhotograph";
        public const float Reach = 1.5f;
        public const int CameraLooks = 2;
        public const string FlashDef = "Fish_Pit_FlashbulbJelly";
        public const float FlashReach = 3f, FlashBlind = 8f;
        public const int FlashStunDiver = 60, FlashStunHunter = 300;
        public const string CuttleDef = "Fish_Pit_DarkroomCuttle", FrameDef = "OS_PitFramedPortrait";
        public const float FixReach = 2f;
        public const float SepiaReach = 6f;
        public const string TripodDef = "Fish_Pit_TripodCrab";
        public const float GroupReach = 5f;
        public const int GroupHold = 120;
        public const string SharkDef = "Fish_Pit_ShutterShark";
        public const int ShutterTicks = 1500;
        public const float ShutterSight = 2f;
        public const string SnailDef = "Fish_Pit_SepiaSnail";
        public const float SnailReach = 1.5f, VintageWear = 0.15f;
        public const string SquidDef = "Fish_Pit_NegativeSquid";
        public const float NegativeReach = 2f;
        public const int NegativeTicks = 2500;
        public const float FaceStars = 0.03f, FacePerFrame = 0.02f, FaceMax = 0.1f;
        public const string HomeCameraDef = "OS_PitStudioCamera";

        // The portraits the cameras take: "the portrait|what it shows". Every one is of the diver, as they never were.
        public static readonly string[] Portraits =
        {
            "the bathing belle|{0} on a striped beach in an old-fashioned bathing suit, a long time ago, squinting into a sun that went down before they were born",
            "the wedding|{0} in a wedding photograph, at the front, beaming, beside someone whose face the water has taken off the print",
            "the sailor|{0} in the uniform of a navy that never was, very young, very serious, a cap with a ribbon that names a ship nobody has heard of",
            "the old one|{0} very old, in a high-backed chair, a blanket on their knees, and around them, children, and children's children, none of whom anyone knows",
            "the school photograph|{0} as a child, in the second row, hair combed flat, the only one in the whole school who is not looking at the camera",
            "the explorer|{0} in furs on a glacier, one boot on a sledge, a flag behind them of a country with no name",
            "the strongman|{0} in a leotard and a curled moustache, holding up a barbell with two round weights, in front of a painted circus",
            "the portrait with a fish|{0} in a fine coat, holding up a fish as long as they are, which is looking at the camera, and smiling, which fish do not do",
            "the séance|{0} at a round table in a dark room, hands joined with strangers', and behind them a faint pale shape in the air that is a little like the sea",
            "the family|{0} in the middle of a family group, all of them dressed for church, all of them with the same eyes as {0}, on a doorstep the colony has never seen",
            "the aviator|{0} in a leather helmet and goggles on the wing of a little biplane, waving, the propeller a blur",
            "the soldier|{0} in a trench, in the mud, smoking, laughing at something just out of the frame, in a war that was never fought",
            "the dancer|{0} in mid-leap on a stage, a blur of white, the only sharp thing in the picture their face",
            "the twins|{0}, twice, side by side, in matching coats, one smiling and one not, and nobody can say which one is the real one",
            "the empty chair|the velvet chair in the studio, with nobody in it, and on the back, in pencil, in {0}'s own handwriting, the word: soon",
            "the diver|{0} exactly as they are now, at the bottom of the cesspit, in front of the camera, and behind them, much too close, something very large and very dark",
        };
        public static string Name(int i) { string s = Portraits[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Shows(int i, Pawn p) { string s = Portraits[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1).Replace("{0}", p.LabelShort); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.studioPacked && fin.portraitsTaken.Count >= Portraits.Length) { Photographer(map, fin); return; }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(CameraDef);
            if (def == null) return;
            Flash(map, mem);
            Darkroom(map, mem);
            Tray(map, mem);
            Sepia(map, mem);
            if (!mem.groupTaken) Group(map, mem);
            Vintage(map, mem);
            Negative(map, mem);
            List<Thing> cameras = map.listerThings.ThingsOfDef(def);
            if (cameras.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.satForPortrait.Contains(p.thingIDNumber)) continue;
                Thing c = Near(cameras, p.Position, Reach);
                if (c == null) { mem.cameraNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.cameraNear.TryGetValue(p.thingIDNumber, out n);
                mem.cameraNear[p.thingIDNumber] = ++n;
                if (n < CameraLooks) { MoteMaker.ThrowText(c.DrawPos, map, "*hold still*", 3f); continue; }
                mem.cameraNear.Remove(p.thingIDNumber);
                mem.satForPortrait.Add(p.thingIDNumber);
                Sit(p, c, map);
            }
        }

        // ---------------------------------------------------------------- sitting for a portrait (round 840)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Portraits.Length; i++) if (log == null || !log.portraitsTaken.Contains(Name(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Portraits.Length);
        }

        static void Sit(Pawn p, Thing camera, Map map)
        {
            bool night = PitBiomes.NightNow();
            PitMapMemory mem = PitMapMemory.Of(map);
            if (night && mem != null) mem.shutterUntil = Find.TickManager.TicksGame + ShutterTicks;     // a flash in the dark (round 845)
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.portraitsTaken.Contains(Name(i));
            if (isNew) log.portraitsTaken.Add(Name(i));
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(PhotoDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            PitThoughts.Give(p, "OS_PitThought_SatForAPortrait");
            MoteMaker.ThrowText(camera.DrawPos, map, "*FLASH*", 4f);
            Messages.Message(p.LabelShort + " stood in front of a portrait camera in the drowned studio, and the black cloth over its back lifted by itself as if someone were under it, and somebody who was not there said, very softly, hold still. A flash. And out of a slot in the back of the camera slid a photograph, already developed, brown and cream: " + Name(i) + ". It is " + Shows(i, p) + "." + (night ? " The flash lit up the whole dark studio, and somewhere out in it, something went click." : "") + (isNew ? " (" + log.portraitsTaken.Count + " of " + Portraits.Length + " portraits.)" : ""), new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---------------------------------------------------------------- the flash (round 841)
        static void Flash(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> jellies = PitLido.Alive(map, FlashDef);
            for (int j = 0; j < jellies.Count; j++)
            {
                Pawn jelly = jellies[j];
                if (mem.flashGone.Contains(jelly.thingIDNumber)) continue;
                Pawn diver = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    if (!p.Downed && p.Position.InHorDistOf(jelly.Position, FlashReach)) { diver = p; break; }
                if (diver == null) continue;
                mem.flashGone.Add(jelly.thingIDNumber);
                try { if (diver.stances != null && diver.stances.stunner != null) diver.stances.stunner.StunFor(FlashStunDiver, jelly, false, false); } catch { }
                int dazzled = 0;
                bool clicked = false;
                mem.shutterUntil = Find.TickManager.TicksGame + ShutterTicks;
                IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < all.Count; i++)
                {
                    FishPawn f = all[i] as FishPawn;
                    if (f == null || f == jelly || f.Dead || f.Faction != null || !f.Position.InHorDistOf(jelly.Position, FlashBlind)) continue;
                    if (f.Fish != null && f.Fish.defName == SharkDef) { clicked = true; continue; }     // the shutter owl shuts its eye (round 845)
                    try { if (f.stances != null && f.stances.stunner != null) f.stances.stunner.StunFor(FlashStunHunter, jelly, false, false); } catch { }
                    if (f.InMentalState && f.MentalState != null) { f.MentalState.RecoverFromState(); dazzled++; }
                }
                PitThoughts.Give(diver, "OS_PitThought_Flashbulb", dazzled > 0 ? 1 : 0);
                MoteMaker.ThrowText(jelly.DrawPos, map, "*FLASH* *pop*", 5f);
                Messages.Message("A flashbulb ostracod went off in " + diver.LabelShort + "'s face in the drowned studio, a white flash that filled the whole room and then a pop, and for a moment they could see nothing at all but the shape of it." + (dazzled > 0 ? " Neither could anything else. When the spots cleared, whatever had been coming after them had lost the trail and given up." : "") + (clicked ? " But somewhere close, in the middle of the flash, something went click, like a shutter, and when the white went out of the room it was looking straight at them." : ""), new LookTargets(diver), dazzled > 0 ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ---------------------------------------------------------------- the darkroom (round 842)
        static void Darkroom(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> cuttles = PitLido.Alive(map, CuttleDef);
            if (cuttles.Count == 0) return;
            ThingDef fd = DefDatabase<ThingDef>.GetNamedSilentFail(FrameDef);
            if (fd == null) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.inventory == null || mem.photoFixed.Contains(p.thingIDNumber)) continue;
                Pawn c = null;
                for (int i = 0; i < cuttles.Count; i++) if (cuttles[i].Position.InHorDistOf(p.Position, FixReach)) { c = cuttles[i]; break; }
                if (c == null) continue;
                Thing photo = null;
                foreach (Thing t in p.inventory.innerContainer) if (t.def.defName == PhotoDef) { photo = t; break; }
                if (photo == null) continue;
                mem.photoFixed.Add(p.thingIDNumber);
                if (photo.stackCount > 1) photo.SplitOff(1).Destroy(); else photo.Destroy();
                Thing frame = ThingMaker.MakeThing(fd);
                Thing mini = fd.Minifiable ? MinifyUtility.MakeMinified(frame) : frame;
                if (!p.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, p.PositionHeld, map, ThingPlaceMode.Near);
                PitLog log = PitLog.Get;
                if (log != null) log.portraitsFramed++;
                PitThoughts.Give(p, "OS_PitThought_RedLight");
                MoteMaker.ThrowText(c.DrawPos, map, "*a red glow*", 4f);
                Messages.Message("A darkroom mole came up out of the boards of the drowned studio and went over " + p.LabelShort + "'s pack, the star on the end of its nose glowing deep red, like the safelight over a developing tray, and the photograph in their pack grew warm, and when they took it out it was fixed: deeper, sharper, done, and in a heavy dark frame that had not been there before. A portrait for a wall at home." + (log != null ? " (" + log.portraitsFramed + " framed.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- home in the tray (round 1533)
        static void Tray(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> moles = PitLido.Alive(map, CuttleDef);
            if (moles.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                int id = p.thingIDNumber;
                if (p.Downed || mem.trayShown.Contains(id) || mem.photoFixed.Contains(id)) continue;
                Pawn m = null;
                for (int i = 0; i < moles.Count; i++) if (moles[i].Position.InHorDistOf(p.Position, FixReach)) { m = moles[i]; break; }
                if (m == null) continue;
                bool carrying = false;
                if (p.inventory != null) foreach (Thing t in p.inventory.innerContainer) if (t.def.defName == PhotoDef) { carrying = true; break; }
                if (carrying) continue;     // that one is for the darkroom proper (round 842)
                Map home = null;
                int most = -1;
                foreach (Map h in Find.Maps)
                {
                    if (h == map || !h.IsPlayerHome) continue;
                    int n = h.mapPawns.FreeColonistsSpawnedCount;
                    if (n > most) { most = n; home = h; }
                }
                if (home == null) return;
                mem.trayShown.Add(id);
                try { ShowHome(p, m, map, home); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitStudio.Tray: " + e, 81237441); } catch { } }
            }
        }

        static void ShowHome(Pawn p, Pawn mole, Map map, Map home)
        {
            int hour = GenLocalDate.HourOfDay(home);
            string when = hour >= 5 && hour < 12 ? "this morning" : hour >= 12 && hour < 18 ? "this afternoon" : hour >= 18 && hour < 22 ? "this evening" : "tonight";
            WeatherDef w = home.weatherManager != null ? home.weatherManager.curWeather : null;
            string weather = w == null || w.defName == "Clear" || string.IsNullOrEmpty(w.label) ? "" : ", in the " + w.label;
            string scene = null;
            int hostiles = 0;
            foreach (Pawn a in home.mapPawns.AllPawnsSpawned) if (!a.Dead && !a.Downed && GenHostility.IsActiveThreatToPlayer(a, false)) hostiles++;
            if (hostiles > 0) scene = "the roofs, the fields, the gate, all as it should be, and at the edge of the print, coming in, " + (hostiles == 1 ? "a figure that should not be there" : hostiles + " figures that should not be there");
            if (scene == null && home.listerThings.ThingsOfDef(ThingDefOf.Fire).Count > 0) scene = "the roofs, and over one of them, smoke, going straight up, and somebody running";
            var at = new List<Pawn>(home.mapPawns.FreeColonistsSpawned);
            at.Shuffle();
            if (scene == null)
                foreach (Pawn c in at) if (c.Downed && !c.InBed()) { scene = c.LabelShort + ", lying on the ground where they fell, and nobody with them yet"; break; }
            if (scene == null)
                foreach (Pawn c in at) if (c.InMentalState) { scene = c.LabelShort + ", standing in the middle of the colony with a face on them that is not their face at all"; break; }
            bool trouble = scene != null;
            if (!trouble)
            {
                if (at.Count == 0) scene = "the colony with nobody in it, the doors shut, everything waiting for you to come home";
                else
                {
                    Pawn c = at[0];
                    string doing = "standing very still, as if they knew";
                    try { if (c.jobs != null && c.jobs.curDriver != null) { string rep = c.jobs.curDriver.GetReport(); if (!string.IsNullOrEmpty(rep)) doing = rep.TrimEnd('.').ToLower(); } }
                    catch { }
                    scene = c.LabelShort + ", " + doing + ", not knowing anyone was looking";
                }
            }
            PitThoughts.Give(p, "OS_PitThought_HomeInTheTray", trouble ? 1 : 0);
            MoteMaker.ThrowText(mole.DrawPos, map, "*coming up*", 4f);
            Messages.Message(p.LabelShort + " went past the developing trays of the drowned studio in the dark, and a darkroom mole came up out of the boards beside them and went along the nearest tray with the star on its nose glowing red, and a picture came up in the water, slowly, the way they do. Not a portrait. Home, " + when + weather + ": " + scene + "." + (trouble ? " Then it went on darkening, the way a print does that is left too long in the tray, until there was nothing to see at all." : " Nobody had fixed it, and it went dark again, the way prints do, but they had seen it."), new LookTargets(p), trouble ? MessageTypeDefOf.NegativeEvent : MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- an old photograph (round 843)
        static void Sepia(Map map, PitMapMemory mem)
        {
            List<Pawn> whales = PitLido.Alive(map, WhaleDef);
            if (whales.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.sepiaSeen.Contains(p.thingIDNumber)) continue;
                Pawn w = null;
                for (int i = 0; i < whales.Count; i++)
                    if (whales[i].Position.InHorDistOf(p.Position, SepiaReach) && GenSight.LineOfSight(whales[i].Position, p.Position, map)) { w = whales[i]; break; }
                if (w == null) continue;
                mem.sepiaSeen.Add(p.thingIDNumber);
                Pawn dead = PitStage.Mourned(p);
                string text;
                if (dead != null)
                {
                    PitThoughts.Give(p, "OS_PitThought_OldPhotograph", 1);
                    text = "The sepia thylacine paced slowly past in the drowned studio, and everything near it went brown and cream and soft at the edges, " + p.LabelShort + " too, and for a moment they were inside an old photograph, and " + dead.LabelShort + " was in it with them, alive, exactly as they were, squinting into a sun, about to say something. Then the thylacine paced on, and the colour came back, and " + dead.LabelShort + " did not.";
                }
                else
                {
                    PitThoughts.Give(p, "OS_PitThought_OldPhotograph", 0);
                    string child = p.story != null && p.story.Childhood != null ? p.story.Childhood.TitleShortFor(p.gender) : null;
                    text = "The sepia thylacine paced slowly past in the drowned studio, and everything near it went brown and cream and soft at the edges, " + p.LabelShort + " too, and for a moment they were inside an old photograph, and in it they were a child" + (string.IsNullOrEmpty(child) ? "" : ("aeiou".IndexOf(char.ToLower(child[0])) >= 0 ? ", an " : ", a ") + child.ToLower() + ", just as they were then") + ", looking straight out at themselves, as if to ask how it all turned out.";
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*a long time ago*", 5f);
                Messages.Message(text, new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ---------------------------------------------------------------- the group photograph (round 844)
        static void Group(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            var divers = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) divers.Add(p);
            if (divers.Count < 2) return;
            List<Pawn> crabs = PitLido.Alive(map, TripodDef);
            for (int c = 0; c < crabs.Count; c++)
            {
                bool all = true;
                for (int i = 0; i < divers.Count && all; i++) if (!divers[i].Position.InHorDistOf(crabs[c].Position, GroupReach)) all = false;
                if (!all) continue;
                mem.groupTaken = true;
                ThingDef pd = DefDatabase<ThingDef>.GetNamedSilentFail(PhotoDef);
                ThoughtDef od = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_PitThought_InThePhotoWithMe");
                var names = new List<string>();
                for (int i = 0; i < divers.Count; i++)
                {
                    Pawn p = divers[i];
                    names.Add(p.LabelShort);
                    try { if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(GroupHold, crabs[c], false, false); } catch { }
                    if (pd != null)
                    {
                        Thing t = ThingMaker.MakeThing(pd);
                        if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
                    }
                    PitThoughts.Give(p, "OS_PitThought_GroupPhoto");
                    if (od != null && p.needs != null && p.needs.mood != null)
                        for (int j = 0; j < divers.Count; j++) if (j != i) p.needs.mood.thoughts.memories.TryGainMemory(od, divers[j]);
                }
                PitLog log = PitLog.Get;
                if (log != null) log.groupPhotos++;
                MoteMaker.ThrowText(crabs[c].DrawPos, map, "*nobody move*", 5f);
                Messages.Message("A tripod giraffe in the drowned studio braced its long legs and went very still, and somehow " + string.Join(", ", names.ToArray()) + " were all standing round it, and somehow they knew to go still too, and they held it, a long time, the way people used to have to, nobody breathing, until something far off said, there. Each of them found a photograph in their pack afterwards, all of them together, standing very straight, not smiling, in a studio none of them would ever have chosen. They look like a family.", new LookTargets(divers[0]), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- vintage (round 846)
        static void Vintage(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> snails = PitLido.Alive(map, SnailDef);
            if (snails.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.apparel == null || mem.sepiaFaded.Contains(p.thingIDNumber)) continue;
                Pawn s = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, SnailReach)) { s = snails[i]; break; }
                if (s == null) continue;
                mem.sepiaFaded.Add(p.thingIDNumber);
                Apparel plain = null;
                CompQuality pq = null;
                foreach (Apparel a in p.apparel.WornApparel)
                {
                    CompQuality q = a.TryGetComp<CompQuality>();
                    if (q == null || q.Quality >= QualityCategory.Legendary) continue;
                    if (pq == null || q.Quality < pq.Quality) { plain = a; pq = q; }
                }
                MoteMaker.ThrowText(s.DrawPos, map, "*fading*", 3f);
                if (plain == null)
                {
                    Messages.Message("A sepia moth fluttered slowly over " + p.LabelShort + " in the drowned studio, and everything it settled on went a little brown, a little faded, and then, when it had gone, came back.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                pq.SetQuality(pq.Quality + 1, ArtGenerationContext.Colony);
                if (plain.def.useHitPoints) plain.HitPoints = Math.Max(1, plain.HitPoints - (int)(plain.MaxHitPoints * VintageWear));
                PitThoughts.Give(p, "OS_PitThought_Vintage");
                Messages.Message("A sepia moth settled softly on " + p.LabelShort + "'s " + plain.def.label + " in the drowned studio, and where it went the colour went brown and cream and soft, like something in an old photograph, and when it had gone it stayed that way: older, a little worn, and somehow finer than it was (" + pq.Quality.GetLabel() + " now). Vintage.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- in negative (round 847)
        static void Negative(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> squid = PitLido.Alive(map, SquidDef);
            if (squid.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.negativeTurned.Contains(p.thingIDNumber)) continue;
                Pawn s = null;
                for (int i = 0; i < squid.Count; i++) if (squid[i].Position.InHorDistOf(p.Position, NegativeReach)) { s = squid[i]; break; }
                if (s == null) continue;
                mem.negativeTurned.Add(p.thingIDNumber);
                mem.inverted[p.thingIDNumber] = now + NegativeTicks;
                PitThoughts.Give(p, "OS_PitThought_InNegative");
                MoteMaker.ThrowText(s.DrawPos, map, "*inside out*", 4f);
                Messages.Message("A negative zebra stood in front of " + p.LabelShort + " among the drying prints in the drowned studio, black where a zebra should be white and white where it should be black, its pale eyes looking, and when it went " + p.LabelShort + " was like it: a negative of themselves, dark where they had been pale and pale where they had been dark. For an hour the things that hunt in the dark will take them for a hole in it, and pass by. All but one, that reads negatives.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // a diver in negative is a gap in the dark: no hunter but a shutter owl starts after them
        public static bool InNegative(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null) return false;
            FishPawn fp = f as FishPawn;
            if (fp != null && fp.Fish != null && fp.Fish.defName == SharkDef) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int until;
            return mem != null && mem.inverted.TryGetValue(d.thingIDNumber, out until) && Find.TickManager.TicksGame < until;
        }

        // ---------------------------------------------------------------- the photographer (round 849)
        static void Photographer(Map map, PitLog log)
        {
            Pawn by = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) { by = p; break; }
            if (by == null) return;
            log.studioPacked = true;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && f.InMentalState && f.MentalState != null) f.MentalState.RecoverFromState();
            }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_ThePhotographer", c.Map == map ? 1 : 0);
            ThingDef cd = DefDatabase<ThingDef>.GetNamedSilentFail(CameraDef);
            if (cd != null) foreach (Thing c in map.listerThings.ThingsOfDef(cd)) MoteMaker.ThrowText(c.DrawPos, map, "*FLASH*", 6f);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomeCameraDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            Find.LetterStack.ReceiveLetter("The photographer", "Every portrait the drowned studio had to give, " + col + " has been given now, all sixteen of them: the bathing belle and the sailor and the twins and the empty chair, every one of you as you never were.\n\nAnd then the black cloth over the back of the biggest camera lifted, and out from under it came the photographer. A great old anglerfish, slow and courteous, and the lure that hung in front of its face was a flashbulb, and its one eye was a brass lens that opened and shut with a click. It looked at the divers for a long time, the way photographers do. Then it arranged them, gently, with its fins, a little to the left, chin up, and went back under the cloth, and said, quite clearly: one more.\n\nThe flash filled the whole studio, every camera at once, and when the white went out of the room every frame on every wall had the same photograph in it: the colony, all of it, everyone who ever sat, the living and the dead, standing together very straight, not smiling, in a studio none of them would ever have chosen.\n\nThe photographer came out from under the cloth one last time, and folded up its little travelling camera, and put it in " + by.LabelShort + "'s hands, and turned off the lights.\n\nAt home, every few days, of an evening, the camera goes off by itself, and there is a photograph beside it.\n\nThe studio is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool PackedUp(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.studioPacked;
        }

        // ---------------------------------------------------------------- a face on the wall (round 848)
        public static float Faces(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef fd = DefDatabase<ThingDef>.GetNamedSilentFail(FrameDef);
            if (fd == null) return 0f;
            int n = 0;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(fd);
            for (int i = 0; i < all.Count; i++) if (all[i].Spawned && all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) n++;
            if (n == 0) return 0f;
            PitLog log = PitLog.Get;
            string which = log != null && log.portraitsTaken.Count > 0 ? log.portraitsTaken[Rand.Range(0, log.portraitsTaken.Count)] : "a portrait";
            why += ", eaten under " + (n == 1 ? "a framed photograph" : n + " framed photographs") + " from the drowned studio, " + which + ", whose eyes follow you round the room in a way the diners found they liked";
            return Math.Min(FaceMax, FaceStars + FacePerFrame * (n - 1));
        }

        // ---------------------------------------------------------------- in the flash (round 845)
        public static bool InTheFlash(Pawn f, Map map)
        {
            if (f == null || map == null) return false;
            FishPawn fp = f as FishPawn;
            if (fp == null || fp.Fish == null || fp.Fish.defName != SharkDef) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && Find.TickManager.TicksGame < mem.shutterUntil;
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // The photographer's camera at home (round 849): every CamDays days at CamHour it goes off by itself.
    public class Building_PitStudioCamera : Building
    {
        public const int CamDays = 3, CamHour = 18, CamKeep = 3;
        public const float CamReach = 2f;
        int lastDay = -1, lastShot = -1000, shots;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osStudioCamDay", -1);
            Scribe_Values.Look(ref lastShot, "osStudioCamShot", -1000);
            Scribe_Values.Look(ref shots, "osStudioCamShots", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != CamHour) return;
                lastDay = day;
                if (day - lastShot < CamDays) return;
                lastShot = day;
                shots++;
                Room room = this.GetRoom();
                var sat = new List<string>();
                if (room != null && !room.PsychologicallyOutdoors)
                    foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                    {
                        if (!p.Awake() || p.GetRoom() != room) continue;
                        PitThoughts.Give(p, "OS_PitThought_SatForTheCamera");
                        sat.Add(p.LabelShort);
                    }
                MoteMaker.ThrowText(DrawPos, Map, "*FLASH*", 4f);
                ThingDef pd = DefDatabase<ThingDef>.GetNamedSilentFail(PitStudio.PhotoDef);
                if (pd == null) return;
                int there = 0;
                foreach (Thing t in Map.listerThings.ThingsOfDef(pd)) if (t.Position.InHorDistOf(Position, CamReach)) there += t.stackCount;
                if (there >= CamKeep) return;
                GenPlace.TryPlaceThing(ThingMaker.MakeThing(pd), Position, Map, ThingPlaceMode.Near);
                if (sat.Count > 0) Messages.Message("The photographer's camera went off by itself, and beside it there is a photograph of " + string.Join(", ", sat.ToArray()) + ", just as they are, for once.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the photographer's camera: " + e, 81224181); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Portraits from the drowned studio: " + (log != null ? log.portraitsTaken.Count : 0) + " of " + PitStudio.Portraits.Length + "\nPhotographs it has taken by itself: " + shots;
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
