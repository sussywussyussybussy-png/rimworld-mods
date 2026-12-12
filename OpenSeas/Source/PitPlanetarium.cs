// THE DROWNED PLANETARIUM (round 760), a stratum below the unbottom, the drowned observatory's twin. A great dark dome
// over rows of tip-up seats in a ring (OS_PitDomeCarpet), and in the middle the star projectors
// (OS_PitFeature_StarProjector), black iron, two globes on a stalk studded with lenses, still turning and throwing stars
// onto the dome: not our stars, the stars of a sky that never was. By day usher pineconefish (torches on their jaws) show
// divers to their seats, dome larvaceans drift in their houses under the ceiling and orrery whirligigs (beetles) circle
// the projectors; at night projector stargazers sit on the lenses, meteor arrow worms shoot across the dome, and the
// blackout jaguar, a hole in the sky going by, hunts. Very rarely the crater puffer hangs under the dome and is the moon.
// Redesign 14 (9 Dec): these were a crab, a jelly, a fish, an octopus, an eel, a shark and a whale; the defNames stay.
//  - THE SKY THAT NEVER WAS (round 760). A diver who stands by a projector (within Reach) LookLooks looks looks up,
//    once a dive each (skyRead), and sees one of Constellations on the dome (one they have not seen first, if there is
//    one; PitLog.skySeen keeps those seen, ever). A new one: "a sky that never was" (+2), and a message with how many
//    of the sky's constellations the colony has seen so far.
//  - WISHING (round 761). The first time in a dive (wished) a diver sees a meteor arrow worm go across (within WishSight, in
//    the line of sight), they make a wish: an inspiration, if one is to be had ("wished on a shooting star"), and if
//    not, "wished on a shooting star" (+3) anyway, because it might still come true.
//  - THE TIP-UP SEATS (round 762). A diver who keeps beside an usher pineconefish (within Reach + 1) UsherLooks looks is shown
//    to a seat, once a dive each (seated): they tip back, look up, and doze under the stars of the sky that never was
//    (rest + SeatRest), "a nap under the stars" (+2). At home, a dome larvacean in stock by the sushi bar hangs over the
//    dining room like a night sky (Dome, a review hook): DomeStars.
//  - THE CELESTIAL GLOBE (round 763). When the colony has seen GlobeAt of the constellations, the next diver to look
//    up is given, once ever (PitLog.neverGlobe), the planetarium's celestial globe of the sky that never was
//    (OS_PitNeverGlobe, minified, Building_PitNeverGlobe): dark blue, gold stars, on a brass stand. At home it shows the
//    constellations the colony has seen, gold, and the rest are blank; set near a sushi bar it adds GlobeStarEach stars
//    a constellation seen (Globe, a review hook), up to GlobeStarMax.
//  - THE MOON (round 764). While the crater puffer (the rare visitor) is alive on the layer it is the moon: the first
//    time in a dive (moonRose) every diver is "a moon under the sea" (+3), and while it hangs there no blackout jaguar
//    hunts anyone (Moonlit, from PitHunt): a hole in the sky is no use with the moon up.
//  - A PIECE OF THE MOON (round 765). The crater puffer, butchered (PitKeepsakes), leaves a piece of the moon
//    (OS_PitMoonPiece): a pale pocked stone that gives off moonlight, wherever it is set down, and is beautiful.
//  - THE SHOW (round 766). At ShowHour, once a dive (showOn), the projectors dim and a voice from the dome tells the
//    story of a constellation the colony has not seen (Endings close it), while it is drawn across the dome: every
//    diver on the layer sees it (it counts as seen) and is "the planetarium show" (+2).
//  - STARS ON THE CEILING (round 767). A projector stargazer, butchered, now and then (LensOdds) leaves the lens it sat
//    on (OS_PitProjectorLens, minified, Building_PitProjectorLens): set down in a room at home it throws the sky that
//    never was onto the ceiling, a faint blue light, and every colonist asleep in that room is "stars on the ceiling"
//    (+3).
//  - THE SUN (round 768). A diver who stands still with OrbitFish or more orrery whirligigs about them (within OrbitReach)
//    OrbitLooks looks is taken for the projector: the fish go round them instead, and for a while they are the sun of a
//    small system, once a dive each (sunned): "the sun of a small system" (+2), and recreation (+OrbitJoy).
//  - THE TWENTY-FIFTH CONSTELLATION (round 769, the end of the planetarium). Every look up is counted for whoever
//    looked (PitLog.skyLooks). When the colony has seen all of Constellations, once ever (PitLog.skyNamed), the dome
//    goes dark and the projectors draw a new one, never there before, in the shape of the colonist who looked up most:
//    and the voice names it after them (PitLog.skyName). A letter; every colonist is "a constellation of our own" (+5),
//    and that colonist is "I am in the sky" (+10). The celestial globe shows it from then on, and a sushi bar by it
//    gets NamedStars more.
//  - THANK YOU (round 1469, Show). When the show's constellation is one the colony has seen before, WrongOdds the voice
//    names it wrong, and a diver who has looked up at the dome before calls out the right name: it stops, crackles,
//    says "...thank you", and starts again. The diver is "put the planetarium right" (+2).
//  - MOONLIT GARDENS (round 1468, Resting_Post). At home, plants within MoonGarden of a piece of the moon set down do
//    not rest at night: they go on growing by its light as if it were day.
//  - THE METEOR SHOWER (round 1477, Shower). Once a season (PitLog.showerSeason, a quadrum), the first night hour
//    (ShowerFrom to ShowerTo) a dive is in the planetarium, the dome fills with meteor arrow worms: ShowerWorms of them
//    shoot in across it (spawned, they stay), and every diver makes a wish at once (Wish: an inspiration if one is to be
//    had) and is "a night of shooting stars" (+4, three days). A letter. It counts as their wish for the dive.
//  - SPINNING THE GLOBE (round 1478, Fortune). At home, the celestial globe has "Spin the globe": a colonist chosen goes
//    and spins it and stops it with a finger (JobDriver_PitSpinGlobe), once a day each (Building_PitNeverGlobe.spunDay).
//    Under the finger is one of the twenty-four (or, once named, the twenty-fifth, one chance in twenty-five): if the
//    colony has seen it, it is gold and gives its fortune for the day (Fortunes: good +3, fair +1, poor -1); if not,
//    it is blank, "an unwritten fortune" (+1); the twenty-fifth, the colony's own, +4. OS_PitThought_GlobeFortune.
//  - DREAMS UNDER THE LENS (round 1593, LensDream). A projector lens at home counts the nights each colonist sleeps in
//    its room (Building_PitProjectorLens.nights, once a night each, between ten at night and six in the morning); after
//    LensNights they dream one of the constellations the colony has not seen, and it counts as seen ("dreamed a
//    constellation", +2), or, with all seen, an old one (+1). The lens's inspect line shows the nights. ErrorOnce 81237740-1.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using HarmonyLib;
using Verse.AI;
using System.Reflection;

namespace OpenSeas
{
    public static class PitPlanetarium
    {
        public const string Key = "Planetarium", ProjectorDef = "OS_PitFeature_StarProjector", Carpet = "OS_PitDomeCarpet", WhaleDef = "Fish_Pit_CraterWhale";
        public const float Reach = 1.5f;
        public const int LookLooks = 2, ShowHour = 19;
        public const string LensDef = "OS_PitProjectorLens";
        public const float LensOdds = 0.5f;
        public const string OrreryDef = "Fish_Pit_OrreryFish";
        public const int OrbitFish = 2, OrbitLooks = 2;
        public const float OrbitReach = 3f, OrbitJoy = 0.3f;
        public const float NamedStars = 0.05f;
        static readonly string[] Endings =
        {
            "and nobody has ever said what happened after that, and the stars do not say either",
            "and that is why, on clear nights in the sky that never was, the fishermen would not put out",
            "and the children of the sky that never was were told it at bedtime, and slept well",
            "and they say it will happen again, when the projector stops turning, which it never will",
            "and it was the first thing anyone there ever learned to find, and the last thing they forgot",
            "and the voice stopped there, as if it had been about to say more, and had thought better of it",
        };
        public const string MeteorDef = "Fish_Pit_MeteorEel";
        public const float WishSight = 9f;
        public const string UsherDef = "Fish_Pit_UsherCrab", DomeJellyDef = "Fish_Pit_DomeJelly";
        public const int UsherLooks = 2;
        public const float SeatRest = 0.35f, DomeStars = 0.1f;
        public const string GlobeDef = "OS_PitNeverGlobe", BlackoutDef = "Fish_Pit_BlackoutShark", MoonPieceDef = "OS_PitMoonPiece";

        // ---------------------------------------------------------------- moonlit gardens (round 1468)
        // Plants within MoonGarden of a piece of the moon do not rest at night: they keep growing by its light.
        public const float MoonGarden = 5f, WrongOdds = 0.3f;

        public static void PatchMoon(Harmony h, List<string> notes)
        {
            MethodInfo m = AccessTools.PropertyGetter(typeof(Plant), "Resting");
            if (m != null) h.Patch(m, null, new HarmonyMethod(typeof(PitPlanetarium), "Resting_Post"));
            else notes.Add("moonlit gardens: plants' night rest was not found, so a piece of the moon does not keep them growing");
        }

        static ThingDef moonDef;
        static void Resting_Post(Plant __instance, ref bool __result)
        {
            if (!__result) return;
            try
            {
                if (__instance == null || !__instance.Spawned) return;
                if (moonDef == null) moonDef = DefDatabase<ThingDef>.GetNamedSilentFail(MoonPieceDef);
                if (moonDef == null) return;
                List<Thing> moons = __instance.Map.listerThings.ThingsOfDef(moonDef);
                for (int i = 0; i < moons.Count; i++)
                    if (moons[i].Spawned && moons[i].Position.InHorDistOf(__instance.Position, MoonGarden)) { __result = false; return; }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a moonlit garden: " + e, 81237146); }
        }
        public const int GlobeAt = 6;
        public const float GlobeStarEach = 0.01f, GlobeStarMax = 0.2f;

        // The constellations of the sky that never was: a name, and what it is said to mean.
        public static readonly string[] Constellations =
        {
            "the Kettle|seven stars in a squat ring with a spout; when it rises, someone is coming home",
            "the Drowned Horse|a long neck of faint stars going down into nothing; it is never seen whole",
            "the Lesser Spoon|four stars and a handle; it stirs the other stars round, very slowly",
            "the Two Lamplighters|two bright stars that never quite meet, crossing the dome all night",
            "the Hat|three stars and a brim; it is said to belong to the Swimmer, who lost it",
            "the Lost Mitten|five stars in a lump, and one off on its own, which is the thumb",
            "the Ladder Going Down|nine stars in a line that go down past the edge of the dome and do not stop",
            "the Fish That Got Away|a curve of stars, and a gap where the biggest one should be",
            "the Long Table|twelve stars in two rows, one place always empty",
            "the Sleeping Aunt|a long shape of dim stars lying along the bottom of the dome; do not wake her",
            "the Wrong Turning|a bend of stars that goes one way and then, for no reason, another",
            "the Bell Jar|a round of stars with one bright star caught inside it",
            "the Great Ladle|the biggest of them, eleven stars; it pours the morning out",
            "the Unfinished Letter|stars in rows like handwriting, stopping halfway across",
            "the Swimmer|a figure of stars with its arms out, doing lengths across the dark",
            "the Cellar Door|four stars in a square and a fifth, dim, that is the keyhole",
            "the Second Moon|a ring of stars with nothing in the middle, where a moon was meant to go",
            "the Bucket|three stars and a handle; it goes down the well every night and comes up empty",
            "the Dog That Waits|a small shape of stars sitting by the Cellar Door, always",
            "the Open Umbrella|a spray of stars like spokes; it is meant to be lucky, which nobody believes",
            "the Lighthouse Keeper|one steady star, and a sweep of faint ones going round it",
            "the Small Crab|six stars, scuttling; it is a different shape every time anyone draws it",
            "the Pair of Scissors|two lines of stars crossing; it cuts the year in half",
            "the Empty Chair|four stars and a back, and nobody in it, and everybody knows whose it is",
        };

        public static string Name(string c) { int i = c.IndexOf('|'); return i < 0 ? c : c.Substring(0, i); }
        public static string Meaning(string c) { int i = c.IndexOf('|'); return i < 0 ? "" : c.Substring(i + 1); }

        // ---------------------------------------------------------------- spinning the globe (round 1478)
        // A fortune for the day for each constellation, in the same order: g good, f fair, p poor.
        static readonly string[] Fortunes =
        {
            "g|someone is coming home; put the kettle on, and a second cup out",
            "p|something lost a long time ago is still going down; let it",
            "f|things will be stirred round today, slowly, and come out much the same",
            "f|you will nearly meet someone; tomorrow, perhaps",
            "f|you will find something that belongs to someone else; give it back",
            "p|one thing today will be off on its own, and it may be you",
            "p|do not go down any further than you have to",
            "p|the best of it will get away; the rest is still good to eat",
            "f|a place will be kept for you, whether you come or not",
            "f|keep your voice down today, and all will be well",
            "f|you will go the wrong way at least once, and it will be the more interesting way",
            "f|you will be looked at today, and kept safe, and not let out",
            "g|the morning will be poured out for you, and there will be plenty",
            "p|something will be left halfway; it is not your fault",
            "g|keep your arms out and you will not go under",
            "f|there is a door you have not opened; not today",
            "p|something meant to be there will not be; the ring round it is still pretty",
            "p|you will go down for something and come up with nothing, and go down again tomorrow",
            "g|someone is waiting for you, and does not mind how long",
            "g|today is lucky, which nobody believes, which does not stop it",
            "g|keep one steady thing, and let the rest go round",
            "f|you will be a different shape by evening, and nobody will mind",
            "f|half of something is behind you now",
            "p|everybody knows whose it is; sit in it a while, it will not mind",
        };
        public const string FortuneThought = "OS_PitThought_GlobeFortune", SpinJob = "OS_PitSpinGlobe";
        public const int SpinTicks = 150;

        // The colonist has spun the globe and stopped it with a finger.
        public static void Fortune(Pawn p, Building_PitNeverGlobe globe)
        {
            if (p == null || globe == null || !globe.Spawned) return;
            int today = GenDate.DaysPassed;
            if (globe.SpunToday(p)) return;
            globe.spunDay[p.thingIDNumber] = today;
            PitLog log = PitLog.Get;
            bool named = log != null && log.skyNamed && !string.IsNullOrEmpty(log.skyName);
            int r = Rand.Range(0, Constellations.Length + (named ? 1 : 0));
            int stage; string text;
            if (r >= Constellations.Length)
            {
                stage = 4;
                text = p.LabelShort + " spun the celestial globe and stopped it with a finger, and under the finger was " + log.skyName + ", the twenty-fifth, the one that is one of us, in gold. Its fortune for today, as far as anyone can read it: you are in the sky, all of you, and that will do.";
            }
            else
            {
                string c = Constellations[r];
                bool gold = log != null && log.skySeen.Contains(Name(c));
                if (!gold)
                {
                    stage = 3;
                    text = p.LabelShort + " spun the celestial globe and stopped it with a finger, and under the finger there was only blank blue, where a constellation the colony has not seen yet is waiting to be drawn in. No fortune today, then: nothing written, and so nothing decided.";
                }
                else
                {
                    string f = r < Fortunes.Length ? Fortunes[r] : "f|much the same as yesterday";
                    stage = f[0] == 'g' ? 0 : f[0] == 'p' ? 2 : 1;
                    text = p.LabelShort + " spun the celestial globe and stopped it with a finger, and under the finger was " + Name(c) + ", in gold. Its fortune for today: " + Meaning(f) + ".";
                }
            }
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(FortuneThought);
            if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.RemoveMemoriesOfDef(t);
            PitThoughts.Give(p, FortuneThought, stage);
            MoteMaker.ThrowText(globe.DrawPos, globe.Map, stage == 3 ? "*blank*" : stage == 4 ? "*you*" : "*tick*", 3f);
            Messages.Message(text, new LookTargets(p), stage == 2 ? MessageTypeDefOf.NeutralEvent : MessageTypeDefOf.PositiveEvent, false);
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ProjectorDef);
            if (def == null) return;
            if (!mem.showOn && GenLocalDate.HourOfDay(map) == ShowHour)
            {
                mem.showOn = true;
                try { Show(map, Projectors(map)); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the planetarium show: " + e, 81224149); }
            }
            if (!mem.matinee && GenLocalDate.HourOfDay(map) == MatineeHour)
            {
                mem.matinee = true;
                try { Matinee(map, Projectors(map)); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the planetarium matinee: " + e, 81237147); }
            }
            try { Shower(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the meteor shower: " + e, 81237160); }
            if (!mem.moonRose && Whale(map) != null)
            {
                mem.moonRose = true;
                foreach (Pawn d in map.mapPawns.FreeColonistsSpawned) PitThoughts.Give(d, "OS_PitThought_SeaMoon");
                Pawn w = Whale(map);
                MoteMaker.ThrowText(w.DrawPos, map, "*the moon*", 4f);
                Messages.Message("Something vast and pale has come up under the dome of the drowned planetarium and hung there, quite still, round and grey-white and pocked all over: the crater puffer, blown up round. It is the moon, for as long as it stays. Its light lies over all the tip-up seats, and the blackout jaguars, which are holes in the sky, are no use at all with the moon up.", new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
            }
            try { Orbits(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the orrery whirligigs: " + e, 81224151); }
            try { Seats(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] an usher pineconefish: " + e, 81224146); }
            try { Wishes(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] wishing on a meteor arrow worm: " + e, 81224145); }
            List<Thing> projectors = map.listerThings.ThingsOfDef(def);
            if (projectors.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.skyRead.Contains(p.thingIDNumber)) continue;
                Thing proj = Near(projectors, p.Position, Reach);
                if (proj == null) { mem.skyNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.skyNear.TryGetValue(p.thingIDNumber, out n);
                mem.skyNear[p.thingIDNumber] = ++n;
                if (n < LookLooks) { MoteMaker.ThrowText(proj.DrawPos, map, "*whirr*", 2f); continue; }
                mem.skyNear.Remove(p.thingIDNumber);
                mem.skyRead.Add(p.thingIDNumber);
                LookUp(p, map);
            }
        }

        static void LookUp(Pawn p, Map map)
        {
            PitLog log = PitLog.Get;
            var unseen = new List<string>();
            for (int i = 0; i < Constellations.Length; i++)
                if (log == null || !log.skySeen.Contains(Name(Constellations[i]))) unseen.Add(Constellations[i]);
            string c = unseen.Count > 0 ? unseen.RandomElement() : Constellations[Rand.Range(0, Constellations.Length)];
            bool fresh = log != null && !log.skySeen.Contains(Name(c));
            if (fresh) log.skySeen.Add(Name(c));
            if (fresh) PitThoughts.Give(p, "OS_PitThought_NeverSky");
            if (log != null)
            {
                int had;
                log.skyLooks.TryGetValue(p.thingIDNumber, out had);
                log.skyLooks[p.thingIDNumber] = had + 1;
            }
            GlobeCheck(p, map, log);
            try { TwentyFifth(p, map, log); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the twenty-fifth constellation: " + e, 81224152); }
            MoteMaker.ThrowText(p.DrawPos, map, "*" + Name(c) + "*", 4f);
            int seen = log != null ? log.skySeen.Count : 0;
            Messages.Message(p.LabelShort + " has stood by the star projector in the drowned planetarium and looked up, and on the dome, among stars nobody knows, there was a constellation: " + Name(c) + ", " + Meaning(c) + "." + (fresh ? " The colony has seen " + seen + " of the " + Constellations.Length + " constellations of the sky that never was." : " The colony has seen it before."), new LookTargets(p), fresh ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
        }

        // ---------------------------------------------------------------- the moon (round 764)
        static Pawn Whale(Map map)
        {
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == WhaleDef) return f;
            }
            return null;
        }

        // From PitHunt: true if this hunter is a blackout jaguar and the moon is up.
        public static bool Moonlit(FishPawn f, Map map)
        {
            if (f == null || f.Fish == null || f.Fish.defName != BlackoutDef || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            return Whale(map) != null;
        }

        // ---------------------------------------------------------------- the sun (round 768)
        static void Orbits(Map map, PitMapMemory mem)
        {
            var fish = new List<Pawn>();
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == OrreryDef) fish.Add(f);
            }
            if (fish.Count < OrbitFish) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.sunned.Contains(p.thingIDNumber)) continue;
                int round = 0;
                for (int i = 0; i < fish.Count; i++) if (fish[i].Position.InHorDistOf(p.Position, OrbitReach)) round++;
                if (round < OrbitFish || (p.pather != null && p.pather.Moving)) { mem.orbitNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.orbitNear.TryGetValue(p.thingIDNumber, out n);
                mem.orbitNear[p.thingIDNumber] = ++n;
                if (n < OrbitLooks) continue;
                mem.orbitNear.Remove(p.thingIDNumber);
                mem.sunned.Add(p.thingIDNumber);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Math.Min(1f, p.needs.joy.CurLevel + OrbitJoy);
                PitThoughts.Give(p, "OS_PitThought_SmallSun");
                MoteMaker.ThrowText(p.DrawPos, map, "*round and round*", 3f);
                Messages.Message(p.LabelShort + " stood still in the drowned planetarium, and the orrery whirligigs, which go round the projector, went round " + p.LabelShort + " instead, " + round + " of them, slowly, each in its own circle, near ones fast and far ones slow, as if " + p.LabelShort + " were the sun, and for a while they were.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the matinee (round 1470)
        // At two in the afternoon, once a dive, a short show for the day creatures: the usher pineconefish sit in the
        // seats themselves, and a diver who is in among them (within Reach + 1 of one) when it ends is applauded.
        public const int MatineeHour = 14;
        static void Matinee(Map map, List<Thing> projectors)
        {
            var ushers = new List<Pawn>();
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == UsherDef) ushers.Add(f);
            }
            if (ushers.Count == 0) return;
            string c = Constellations[Rand.Range(0, Constellations.Length)];
            for (int i = 0; i < projectors.Count; i++) MoteMaker.ThrowText(projectors[i].DrawPos, map, "*matinee*", 4f);
            var clapped = new List<string>();
            Pawn first = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                bool among = false;
                for (int i = 0; i < ushers.Count; i++) if (ushers[i].Position.InHorDistOf(p.Position, Reach + 1f)) { among = true; break; }
                if (!among) continue;
                if (first == null) first = p;
                clapped.Add(p.LabelShort);
                PitThoughts.Give(p, "OS_PitThought_Matinee");
                MoteMaker.ThrowText(p.DrawPos, map, "*applause*", 4f);
            }
            for (int i = 0; i < ushers.Count; i++) MoteMaker.ThrowText(ushers[i].DrawPos, map, clapped.Count > 0 ? "*clap clap*" : "*click*", 3f);
            if (clapped.Count == 0) return;
            Messages.Message("Two o'clock in the drowned planetarium: the matinee. The ushers put their little jaw-torches out and sat down in the tip-up seats themselves, a whole row of pineconefish, and the dome showed " + Name(c) + " in the daytime, faintly, for them. " + string.Join(", ", clapped.ToArray()) + (clapped.Count == 1 ? " was sitting in among them" : " were sitting in among them") + ", and when the stars went out the ushers turned round in their seats and clapped, with their fins, at " + (clapped.Count == 1 ? "them" : "them all") + ", as if they had been the show.", new LookTargets(first), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the tip-up seats (round 762)
        static void Seats(Map map, PitMapMemory mem)
        {
            var ushers = new List<Pawn>();
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == UsherDef) ushers.Add(f);
            }
            if (ushers.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.seated.Contains(p.thingIDNumber)) continue;
                Pawn u = null;
                for (int i = 0; i < ushers.Count; i++) if (ushers[i].Position.InHorDistOf(p.Position, Reach + 1f)) { u = ushers[i]; break; }
                if (u == null) { mem.usherNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.usherNear.TryGetValue(p.thingIDNumber, out n);
                mem.usherNear[p.thingIDNumber] = ++n;
                if (n < UsherLooks) { MoteMaker.ThrowText(u.DrawPos, map, "*this way*", 2f); continue; }
                mem.usherNear.Remove(p.thingIDNumber);
                mem.seated.Add(p.thingIDNumber);
                if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel = Math.Min(1f, p.needs.rest.CurLevel + SeatRest);
                PitThoughts.Give(p, "OS_PitThought_StarNap");
                MoteMaker.ThrowText(p.DrawPos, map, "*zzz*", 3f);
                string dream = "";
                try { dream = Dream(p, map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a dream in a tip-up seat: " + e, 81237148); }
                Messages.Message("An usher pineconefish in the drowned planetarium blinked the little torch on its jaw at " + p.LabelShort + ", and showed them along a row to a seat, very particular about which one, and they sat, and it tipped back, and they looked up at the stars of a sky that never was going slowly round, and they fell asleep. They woke up rested." + dream, new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // A diver asleep in a tip-up seat dreams one constellation the colony has not seen, and it counts as seen (round 1471).
        static string Dream(Pawn p, Map map)
        {
            PitLog log = PitLog.Get;
            if (log == null) return "";
            var unseen = new List<string>();
            for (int i = 0; i < Constellations.Length; i++)
                if (!log.skySeen.Contains(Name(Constellations[i]))) unseen.Add(Constellations[i]);
            if (unseen.Count == 0) return "";
            string c = unseen.RandomElement();
            log.skySeen.Add(Name(c));
            PitThoughts.Give(p, "OS_PitThought_NeverSky");
            MoteMaker.ThrowText(p.DrawPos, map, "*" + Name(c) + "*", 4f);
            try { TwentyFifth(p, map, log); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the twenty-fifth constellation: " + e, 81224152); }
            return " And asleep they dreamed of stars the dome had never shown anyone: " + Name(c) + ", " + Meaning(c) + ". When they told it, nobody doubted them. The colony has seen " + log.skySeen.Count + " of the " + Constellations.Length + ".";
        }

        public static float Globe(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            PitLog log = PitLog.Get;
            if (log == null || log.skySeen.Count == 0) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(GlobeDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                why += ", and by the window stood a celestial globe of a sky that never was, " + log.skySeen.Count + " of its constellations picked out in gold, which the diners turned and turned between courses" + (log.skyNamed ? ", looking for " + log.skyName + ", and finding them" : "");
                return Math.Min(GlobeStarMax, GlobeStarEach * log.skySeen.Count) + (log.skyNamed ? NamedStars : 0f);
            }
            return 0f;
        }

        public static float Dome(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(DomeJellyDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                why += ", and the house of a dome larvacean from the drowned planetarium was hung over the dining room, clear and deep blue, its fine threads joining up the lamps like stars on a chart, so that they ate under a night sky";
                return DomeStars;
            }
            return 0f;
        }

        // ---------------------------------------------------------------- wishing (round 761)
        static void Wishes(Map map, PitMapMemory mem)
        {
            var eels = new List<Pawn>();
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == MeteorDef) eels.Add(f);
            }
            if (eels.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.wished.Contains(p.thingIDNumber)) continue;
                Pawn eel = null;
                for (int i = 0; i < eels.Count; i++)
                    if (eels[i].Position.InHorDistOf(p.Position, WishSight) && GenSight.LineOfSight(eels[i].Position, p.Position, map)) { eel = eels[i]; break; }
                if (eel == null) continue;
                mem.wished.Add(p.thingIDNumber);
                MoteMaker.ThrowText(eel.DrawPos, map, "*whoosh*", 3f);
                PitThoughts.Give(p, "OS_PitThought_WishedOnStar");
                bool came = Wish(p, p.LabelShort + " saw a meteor arrow worm shoot across the dome of the drowned planetarium, and made a wish, quickly, before it was gone.");
                if (!came) Messages.Message(p.LabelShort + " saw a meteor arrow worm shoot across the dome of the drowned planetarium, white and fast, from one side to the other, and made a wish before it was gone. Nothing has happened yet. It might still.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // A wish on a shooting star: an inspiration, if one is to be had. True if it came.
        static bool Wish(Pawn p, string reason)
        {
            bool came = false;
            if (p.mindState != null && p.mindState.inspirationHandler != null && !p.mindState.inspirationHandler.Inspired)
            {
                InspirationDef d = p.mindState.inspirationHandler.GetRandomAvailableInspirationDef();
                came = d != null && p.mindState.inspirationHandler.TryStartInspiration(d, reason);
            }
            PitWishes.Write(p, null, "on a shooting star under the dome of the drowned planetarium, not out loud", -1, came);     // the wish book (round 1631)
            return came;
        }

        // ---------------------------------------------------------------- the meteor shower (round 1477)
        // Once a season, on the first night hour of a dive in the planetarium, the dome fills with meteor arrow worms and
        // every diver wishes at once.
        public const int ShowerFrom = 22, ShowerTo = 4, ShowerWorms = 6;
        public const float ShowerSpread = 12f;
        static void Shower(Map map, PitMapMemory mem)
        {
            PitLog log = PitLog.Get;
            if (log == null) return;
            int season = GenDate.DaysPassed / GenDate.DaysPerQuadrum;
            if (log.showerSeason == season) return;
            int h = GenLocalDate.HourOfDay(map);
            if (h < ShowerFrom && h >= ShowerTo) return;
            var divers = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) divers.Add(p);
            if (divers.Count == 0) return;
            log.showerSeason = season;
            int came = 0;
            for (int i = 0; i < ShowerWorms; i++)
            {
                Pawn by = divers[i % divers.Count];
                IntVec3 at = CellFinder.RandomClosewalkCellNear(by.Position, map, (int)ShowerSpread);
                FishPawn w = PitMenagerie.Spawn(MeteorDef, map, at);
                if (w == null) continue;
                came++;
                MoteMaker.ThrowText(w.DrawPos, map, "*whoosh*", 3f);
            }
            var names = new List<string>();
            var lucky = new List<string>();
            foreach (Pawn p in divers)
            {
                if (!mem.wished.Contains(p.thingIDNumber)) mem.wished.Add(p.thingIDNumber);
                PitThoughts.Give(p, "OS_PitThought_MeteorShower");
                names.Add(p.LabelShort);
                if (Wish(p, p.LabelShort + " was under the dome of the drowned planetarium on the night of the meteor shower, and made a wish with everyone else.")) lucky.Add(p.LabelShort);
                MoteMaker.ThrowText(p.DrawPos, map, "*a wish*", 4f);
            }
            string who = names.Count == 1 ? names[0] : string.Join(", ", names.GetRange(0, names.Count - 1).ToArray()) + " and " + names[names.Count - 1];
            string luck = lucky.Count == 0 ? "Nothing has come of any of the wishes yet. There is no hurry; they keep."
                : string.Join(", ", lucky.ToArray()) + (lucky.Count == 1 ? " has already felt something come of theirs." : " have already felt something come of theirs.") + " The rest are still waiting, which is allowed.";
            Find.LetterStack.ReceiveLetter("A meteor shower", "Late in the night, under the dome of the drowned planetarium, the first meteor arrow worm went over, white and fast, one side to the other. Then another. Then " + (came > 2 ? "the whole dome was full of them" : "more") + ", glass-clear with their white streaks, the trails crossing and fading, as if the sky that never was had saved them up all season for tonight.\n\n" + who + (names.Count == 1 ? " stood and wished" : " all stood and wished") + ", not out loud, and nobody asked anyone else what for. That is the rule.\n\n" + luck + (came > 0 ? "\n\nSome of the worms have stayed, going round and round the dome." : ""), LetterDefOf.PositiveEvent, new LookTargets(divers[0]));
        }

        // ---------------------------------------------------------------- the show (round 766)
        static List<Thing> Projectors(Map map)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ProjectorDef);
            return def == null ? new List<Thing>() : map.listerThings.ThingsOfDef(def);
        }

        static void Show(Map map, List<Thing> projectors)
        {
            PitLog log = PitLog.Get;
            var unseen = new List<string>();
            for (int i = 0; i < Constellations.Length; i++)
                if (log == null || !log.skySeen.Contains(Name(Constellations[i]))) unseen.Add(Constellations[i]);
            string c = unseen.Count > 0 ? unseen.RandomElement() : Constellations[Rand.Range(0, Constellations.Length)];
            bool fresh = log != null && !log.skySeen.Contains(Name(c));
            if (fresh) log.skySeen.Add(Name(c));
            for (int i = 0; i < projectors.Count; i++) MoteMaker.ThrowText(projectors[i].DrawPos, map, "*" + Name(c) + "*", 5f);
            var watched = new List<string>();
            Pawn first = null;
            foreach (Pawn d in map.mapPawns.FreeColonistsSpawned)
            {
                if (d.Downed) continue;
                PitThoughts.Give(d, "OS_PitThought_PlanetariumShow");
                watched.Add(d.LabelShort);
                if (first == null) first = d;
            }
            if (first != null && log != null) GlobeCheck(first, map, log);
            if (first != null && log != null)
            {
                try { TwentyFifth(first, map, log); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the twenty-fifth constellation: " + e, 81224152); }
            }
            string ending = Endings[Rand.Range(0, Endings.Length)];
            // the voice gets it wrong now and then, and a diver who has looked up before puts it right (round 1469)
            Pawn fixer = null;
            if (!fresh && log != null && Rand.Chance(WrongOdds))
                foreach (Pawn d in map.mapPawns.FreeColonistsSpawned)
                {
                    int looked;
                    if (!d.Downed && log.skyLooks.TryGetValue(d.thingIDNumber, out looked) && looked > 0) { fixer = d; break; }
                }
            if (fixer != null)
            {
                string wrong = c;
                for (int k = 0; k < 10 && wrong == c; k++) wrong = Constellations[Rand.Range(0, Constellations.Length)];
                PitThoughts.Give(fixer, "OS_PitThought_CorrectedSky");
                MoteMaker.ThrowText(fixer.DrawPos, map, "*that's " + Name(c) + "*", 4f);
                Messages.Message("Seven o'clock in the drowned planetarium: the show. The projectors dimmed and the voice came down out of the dome: \"This is " + Name(wrong) + "...\" and the stars it drew were not " + Name(wrong) + " at all. " + fixer.LabelShort + ", who has looked up at that dome before, called out into the dark: \"No, that's " + Name(c) + ".\" The voice stopped. There was a long crackle. And then, quite quietly: \"...Thank you.\" And it began again, right this time: \"" + Meaning(c).CapitalizeFirst() + ", " + ending + ".\"", new LookTargets(fixer), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            Messages.Message("Seven o'clock in the drowned planetarium: the show. The projectors dimmed, the dome went dark, and a voice came down out of it, warm and slow, like a recording played a great many times: \"This is " + Name(c) + ". " + Meaning(c).CapitalizeFirst() + ", " + ending + ".\" And the stars of it were drawn across the dome, one by one, and joined up." + (watched.Count > 0 ? " " + string.Join(", ", watched.ToArray()) + (watched.Count == 1 ? " watched it from a tip-up seat." : " watched it from the tip-up seats.") : "") + (fresh && log != null ? " The colony has seen " + log.skySeen.Count + " of the " + Constellations.Length + "." : ""), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the twenty-fifth constellation (round 769)
        static void TwentyFifth(Pawn by, Map map, PitLog log)
        {
            if (log == null || log.skyNamed || log.skySeen.Count < Constellations.Length) return;
            Pawn star = null; int most = -1;
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
            {
                int n;
                log.skyLooks.TryGetValue(c.thingIDNumber, out n);
                if (n > most) { most = n; star = c; }
            }
            if (star == null) star = by;
            log.skyNamed = true;
            log.skyName = "the " + star.LabelShort;
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, c == star ? "OS_PitThought_IAmInTheSky" : "OS_PitThought_OwnConstellation");
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            Find.LetterStack.ReceiveLetter("The twenty-fifth constellation", "The colony has seen every constellation of the sky that never was, all twenty-four. And when " + by.LabelShort + " looked up again in the drowned planetarium the dome went dark, all of it, every star out; and then the projectors began to draw, slowly, one star at a time, a new one, that had never been there before.\n\nIt was a person. It was " + star.LabelShort + ", who has stood under that dome and looked up more than anyone: the set of the shoulders, the way they stand, the tilt of the head looking up. Drawn in stars.\n\nThe voice came down out of the dome, warm and slow, and this time it did not sound like a recording at all. \"This is " + log.skyName + ". It is new. " + col + " found every star in our sky, and so we have put one of them in it.\"\n\nIt is on the celestial globe now, in gold, the twenty-fifth.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        static void GlobeCheck(Pawn p, Map map, PitLog log)
        {
            if (log == null || log.neverGlobe || log.skySeen.Count < GlobeAt) return;
            log.neverGlobe = true;
            ThingDef gd = DefDatabase<ThingDef>.GetNamedSilentFail(GlobeDef);
            if (gd != null)
            {
                Thing g = ThingMaker.MakeThing(gd, gd.MadeFromStuff ? GenStuff.DefaultStuffFor(gd) : null);
                Thing mini = gd.Minifiable ? MinifyUtility.MakeMinified(g) : g;
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, p.PositionHeld, map, ThingPlaceMode.Near);
                Find.LetterStack.ReceiveLetter("The celestial globe", "When " + p.LabelShort + " looked down again from the dome of the drowned planetarium there was an usher pineconefish at their feet, and behind it, on a little trolley, a globe: dark blue, on a brass stand, a globe not of a world but of a sky, the sky that never was, with its constellations drawn on it in gold. Some of them. The ones the colony has seen. The rest are blank, waiting.\n\n" + p.LabelShort + " has it. At home, it fills in as the colony sees more of the sky; and near a sushi bar it is a thing to dine by.", LetterDefOf.PositiveEvent, new LookTargets(p));
            }
        }

        // ---------------------------------------------------------------- dreams under the lens (round 1593)
        // A colonist who has slept LensNights nights in a room with a projector lens dreams, the last of them, one of the
        // constellations the colony has not seen, and it counts as seen. With all twenty-four seen, they dream one they
        // know, or the twenty-fifth. The celestial globe and the twenty-fifth wait for the next look up at the dome.
        public const int LensNights = 5;
        public const string LensDreamThought = "OS_PitThought_LensDream";

        public static void LensDream(Pawn p, Building lens)
        {
            if (p == null || lens == null || !lens.Spawned) return;
            PitLog log = PitLog.Get;
            if (log == null) return;
            var unseen = new List<string>();
            for (int i = 0; i < Constellations.Length; i++)
                if (!log.skySeen.Contains(Name(Constellations[i]))) unseen.Add(Constellations[i]);
            if (unseen.Count == 0)
            {
                string known = log.skyNamed && !string.IsNullOrEmpty(log.skyName) && Rand.Chance(0.3f) ? log.skyName : Name(Constellations[Rand.Range(0, Constellations.Length)]);
                PitThoughts.Give(p, LensDreamThought, 1);
                MoteMaker.ThrowText(lens.DrawPos, lens.Map, "*" + known + "*", 3f);
                Messages.Message(p.LabelShort + " has slept five nights now under the projector lens, and last night dreamed of " + known + ", going slowly over. Nothing new: the colony has seen every star in that sky. It was like dreaming of an old street, and they woke up pleased with it.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            string c = unseen.RandomElement();
            log.skySeen.Add(Name(c));
            PitThoughts.Give(p, LensDreamThought, 0);
            MoteMaker.ThrowText(lens.DrawPos, lens.Map, "*" + Name(c) + "*", 4f);
            Messages.Message(p.LabelShort + " has slept five nights now under the projector lens, with the sky that never was going round on the ceiling, and last night, asleep, they saw a constellation it had never thrown up there: " + Name(c) + ", " + Meaning(c) + ". They knew its name before they woke. It counts: the colony has seen " + log.skySeen.Count + " of the " + Constellations.Length + ".", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // The celestial globe of the sky that never was (round 763): shows the constellations the colony has seen.
    public class Building_PitNeverGlobe : Building
    {
        public Dictionary<int, int> spunDay = new Dictionary<int, int>();   // colonist -> the day they last spun it (round 1478)

        public bool SpunToday(Pawn p)
        {
            int d;
            return p != null && spunDay.TryGetValue(p.thingIDNumber, out d) && d == GenDate.DaysPassed;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref spunDay, "osGlobeSpunDay", LookMode.Value, LookMode.Value);
            if (spunDay == null) spunDay = new Dictionary<int, int>();
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (Faction != Faction.OfPlayer || !Spawned) yield break;
            Command_Action spin = new Command_Action();
            spin.defaultLabel = "Spin the globe";
            spin.defaultDesc = "Choose a colonist to spin the celestial globe and stop it with a finger, for a fortune for the day from whatever constellation is under it. Once a day each.";
            spin.icon = def.uiIcon != null ? def.uiIcon : BaseContent.BadTex;
            spin.action = delegate
            {
                try
                {
                    var opts = new List<FloatMenuOption>();
                    JobDef jd = DefDatabase<JobDef>.GetNamedSilentFail(PitPlanetarium.SpinJob);
                    foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                    {
                        Pawn who = p;
                        if (who.Downed || jd == null) continue;
                        if (SpunToday(who)) { opts.Add(new FloatMenuOption(who.LabelShort + " (has had today's fortune)", null)); continue; }
                        if (!who.CanReach(this, PathEndMode.Touch, Danger.Deadly)) { opts.Add(new FloatMenuOption(who.LabelShort + " (cannot reach it)", null)); continue; }
                        opts.Add(new FloatMenuOption(who.LabelShort, delegate
                        {
                            Job j = JobMaker.MakeJob(jd, this);
                            who.jobs.TryTakeOrderedJob(j, JobTag.Misc);
                        }));
                    }
                    if (opts.Count == 0) opts.Add(new FloatMenuOption("Nobody here can spin it", null));
                    Find.WindowStack.Add(new FloatMenu(opts));
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] spinning the celestial globe: " + e, 81237161); }
            };
            yield return spin;
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            int n = log != null ? log.skySeen.Count : 0;
            string mine = "Constellations in gold: " + n + " of " + PitPlanetarium.Constellations.Length;
            if (n > 0 && log != null) mine += "\n" + string.Join(", ", log.skySeen.ToArray());
            if (log != null && log.skyNamed && !string.IsNullOrEmpty(log.skyName)) mine += "\nAnd a twenty-fifth, new: " + log.skyName;
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }

    // A projector lens from the drowned planetarium (round 767): the sky that never was on the ceiling of a room.
    // Round 1593: every night a colonist sleeps under it is counted for them (nights, once a night each, lastNight), and
    // after PitPlanetarium.LensNights of them they dream one of the constellations the colony has not seen (LensDream).
    public class Building_PitProjectorLens : Building
    {
        public Dictionary<int, int> nights = new Dictionary<int, int>();      // colonist -> nights slept under it since the last dream
        public Dictionary<int, int> lastNight = new Dictionary<int, int>();   // colonist -> the night last counted

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref nights, "osLensNights", LookMode.Value, LookMode.Value);
            Scribe_Collections.Look(ref lastNight, "osLensLastNight", LookMode.Value, LookMode.Value);
            if (nights == null) nights = new Dictionary<int, int>();
            if (lastNight == null) lastNight = new Dictionary<int, int>();
        }

        // The night it is, as a number: an hour after midnight still belongs to the evening before.
        int NightNow()
        {
            int h = GenLocalDate.HourOfDay(Map);
            if (h >= 6 && h < 22) return -1;
            int day = GenLocalDate.Year(Map) * 60 + GenLocalDate.DayOfYear(Map);
            return h < 12 ? day - 1 : day;
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                int night = NightNow();
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Awake() || p.GetRoom() != room) continue;
                    PitThoughts.Give(p, "OS_PitThought_CeilingStars");
                    if (night < 0) continue;
                    int id = p.thingIDNumber, last;
                    if (lastNight.TryGetValue(id, out last) && last == night) continue;
                    lastNight[id] = night;
                    int n;
                    nights.TryGetValue(id, out n);
                    n++;
                    if (n < PitPlanetarium.LensNights) { nights[id] = n; continue; }
                    nights[id] = 0;
                    try { PitPlanetarium.LensDream(p, this); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] a dream under the projector lens: " + e, 81237740); }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a projector lens: " + e, 81224150); }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            var under = new List<string>();
            try
            {
                if (Spawned)
                {
                    Room room = this.GetRoom();
                    foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                    {
                        int n;
                        if (!nights.TryGetValue(p.thingIDNumber, out n) && (room == null || p.GetRoom() != room)) continue;
                        under.Add(p.LabelShort + " " + n + " of " + PitPlanetarium.LensNights);
                    }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a projector lens's inspect line: " + e, 81237741); }
            if (under.Count == 0) return b;
            string mine = "Nights asleep under it: " + string.Join(", ", under.ToArray());
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }

    // Spinning the celestial globe for a fortune (round 1478).
    public class JobDriver_PitSpinGlobe : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            Toil spin = ToilMaker.MakeToil("SpinGlobe");
            spin.defaultCompleteMode = ToilCompleteMode.Delay;
            spin.defaultDuration = PitPlanetarium.SpinTicks;
            spin.tickAction = delegate
            {
                pawn.rotationTracker.FaceTarget(job.targetA);
                if (pawn.IsHashIntervalTick(50) && job.targetA.Thing != null) MoteMaker.ThrowText(job.targetA.Thing.DrawPos, pawn.Map, "*whirr*", 1.5f);
            };
            spin.handlingFacing = true;
            spin.WithProgressBarToilDelay(TargetIndex.A);
            yield return spin;
            Toil stop = ToilMaker.MakeToil("StopGlobe");
            stop.defaultCompleteMode = ToilCompleteMode.Instant;
            stop.initAction = delegate
            {
                try { PitPlanetarium.Fortune(pawn, job.targetA.Thing as Building_PitNeverGlobe); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a fortune from the celestial globe: " + e, 81237162); }
            };
            yield return stop;
        }
    }
}
