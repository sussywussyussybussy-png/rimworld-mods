// THE SEA'S POST OFFICE (round 690), a stratum below the unbottom. A long dim hall with a counter and brass grilles,
// scales for parcels, and racks of pigeonholes to the ceiling (OS_PitFeature_Pigeonholes), stuffed with every letter
// anyone ever wrote to someone the sea had taken. By day stamp mudskippers stick themselves to letters, franking
// paddlefish thump their paddles on everything they pass, and envelope mussels lie shut on the linoleum; at night
// sealing-wax fireworms seal the open letters, inkwell fanworms write on the desks, and the dead-letter ray guards what could not be delivered and
// hunts divers (the night roster). The rare visitor is the postmaster, a vast old pelican who sorts the post.
// Every 250 ticks on a cesspit layer, from PitHunt:
//  - SORTING THE POST. By day, a diver who stays by a rack of pigeonholes (within a step and a half) two looks running
//    (PitMapMemory.sorting) finds a letter that can still be read (OS_PitDrownedLetter: one of Letters, kept on it by
//    CompPitLetter, its label the first words). One letter from each rack a dive (sortedHoles), three a dive at most.
//    At home any colonist can read it once (the readers are kept): "read a letter to the drowned" (+1). By night the
//    hall is too dark to read the addresses (a message the first time, toldPost).
//  - WRITING BACK (round 691). A colonist who reads a letter to the drowned writes one of their own to the colony's
//    longest-dead colonist they have not written to (OS_PitOwnLetter; PitLog.written). A diver carrying it to the
//    pigeonholes by day, or setting it down on the floor beside a rack, posts it (PitLog.posted, postedHere). On a later dive the first letter sorted is the answer, in
//    the dead colonist's voice: a letter, "an answer from" them (+6) for the writer, and their grief wears off faster.
//  - THE POSTMASTER, ALIVE (round 692, Hands). While he is on the layer, up, a rack takes one look to sort, and every
//    diver who comes within three cells of him is handed a letter from home, from the colonist at home who thinks best
//    of them: "a letter from home" (+4 for a day). Once a dive for each diver (postmasterGave).
//  - THE POSTMASTER, DEAD (round 693). Butchered, he leaves his pouch (OS_PitPostmasterShell, PitKeepsakes); with
//    steel it makes a post box at home (OS_PitPostBox, Building_PitPostBox, behind the bar unlock): every five days at
//    midday a parcel comes in it, from nobody knows where: silver, medicine, a sea pearl, fine meals, or a letter.
//  - THE DEAD-LETTER RAY'S STOMACH (round 694, Stomach). Butchered, it gives up one or two letters to the drowned,
//    and one time in three a dead letter addressed to a colonist by name, from somebody they left behind: read by
//    them, "a letter for me, from the deep" (+5, two days).
//  - LETTERS ON THE COUNTER (round 695, Counter, from SushiBar's review). Letters to the drowned set out within the
//    bar's reach, three or more different (+0.1) or six or more (+0.2): diners read them while they wait, and the
//    review quotes one.
//  - BY NIGHT (round 696). A sealing-wax fireworm within four cells of a diver posting the colony's letter at night seals
//    it and takes it express: the answer comes back at once. An inkwell fanworm followed three looks writes the diver's
//    fortune (Inkwells; once a dive each): good seven times in ten (+3), else ominous (-1).
//  - THE MAILBAG (round 697). Every twentieth letter sorted, ever (PitLog.sortedLetters), turns up instead a sodden
//    mailbag from a back room behind the racks: opened, it spills four letters, the postage in silver and one parcel.
//  - THE STAMP ALBUM (round 698). A stamp mudskipper butchered peels off as a drowned stamp, one of twelve designs (the Last
//    Letter rare); stuck into the colony's album (PitLog.stamps, each once) for "a new stamp for the album" (+2).
//  - THE FULL ALBUM (round 699). The twelfth stamp in: "the stamp album is full" (+5) for everyone on the map, a
//    letter, and the album framed (OS_PitStampFrame, minified), which near the sushi bar adds +0.15 to its review.
//  - RETURN TO SENDER (round 1457, Trunks). The lost luggage from the drowned railway station has a name and address
//    on its label. By day, a trunk carried to a rack of pigeonholes (or set down beside one) is handed in: the post
//    office takes it, pays the finder's reward (TrunkReward silver), and the one who brought it is "returned lost
//    luggage" (+3).
//  - THE ENVELOPE MUSSEL (round 1575). By day an envelope mussel lies shut on the floor like an unopened envelope. A
//    diver who stands over one (within MusselReach) MusselLooks looks running, once a dive each and once for each
//    mussel (musselNear, musselOpened), sees it open: inside on the mother-of-pearl is a letter to the drowned addressed
//    to them by name, in their own handwriting, which they do not remember writing (Self; CompPitLetter.self). Read at
//    home by them: "a letter from myself" (OS_PitThought_LetterFromMyself, +4, three days); by anyone else, as any
//    letter. One time in MusselPearl there is a sea pearl in with it. ErrorOnce 81237650.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    // a letter to the drowned (round 690): which one it is, and who has read it
    public class CompPitLetter : ThingComp
    {
        public int which = -1;
        public List<int> readers = new List<int>();
        public string custom;               // round 694: a dead letter from a shark's stomach addressed to a colonist
        public int addressee = -1;
        public bool self;                   // round 1575: out of an envelope mussel, in the addressee's own hand

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref which, "osLetter", -1);
            Scribe_Values.Look(ref custom, "osLetterCustom", null);
            Scribe_Values.Look(ref addressee, "osLetterTo", -1);
            Scribe_Values.Look(ref self, "osLetterSelf", false);
            Scribe_Collections.Look(ref readers, "osLetterReaders", LookMode.Value);
            if (readers == null) readers = new List<int>();
        }

        public string Text { get { if (!custom.NullOrEmpty()) return custom; return which >= 0 && which < PitPost.Letters.Length ? PitPost.Letters[which] : null; } }

        public override string TransformLabel(string label)
        {
            string t = Text;
            if (t == null) return label;
            int cut = t.IndexOf(',');
            return label + " (\"" + (cut > 0 && cut < 24 ? t.Substring(0, cut) : t.Substring(0, Math.Min(18, t.Length)) + "...") + "\")";
        }

        public override string CompInspectStringExtra()
        {
            string t = Text;
            return t == null ? null : "\"" + t + "\"";
        }
    }

    public class CompProperties_PitLetter : CompProperties { public CompProperties_PitLetter() { compClass = typeof(CompPitLetter); } }

    public class CompUseEffect_PitLetter : CompUseEffect
    {
        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            CompPitLetter c = parent.TryGetComp<CompPitLetter>();
            if (c != null && c.readers.Contains(p.thingIDNumber)) return "Has already read this letter.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                CompPitLetter c = parent.TryGetComp<CompPitLetter>();
                if (c != null) c.readers.Add(usedBy.thingIDNumber);
                bool mine = c != null && c.addressee == usedBy.thingIDNumber;
                PitThoughts.Give(usedBy, mine ? (c.self ? "OS_PitThought_LetterFromMyself" : "OS_PitThought_DeadLetterMine") : "OS_PitThought_DrownedLetter");
                try { PitPost.Write(usedBy); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] writing to the dead: " + e, 81224081); }
                string t = c != null ? c.Text : null;
                Messages.Message(usedBy.LabelShort + " has read a letter to the drowned" + (t != null ? ": \"" + t + "\"" : "."), new LookTargets(usedBy), MessageTypeDefOf.NeutralEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reading a letter to the drowned: " + e, 81224080); }
        }
    }

    // a letter a colonist has written to one of the colony's own dead (round 691), waiting to be posted
    public class CompPitOwnLetter : ThingComp
    {
        public int writer = -1, dead = -1;
        public string writerName, deadName;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref writer, "osOwnWriter", -1);
            Scribe_Values.Look(ref dead, "osOwnDead", -1);
            Scribe_Values.Look(ref writerName, "osOwnWriterName", null);
            Scribe_Values.Look(ref deadName, "osOwnDeadName", null);
        }

        public override string TransformLabel(string label) { return deadName.NullOrEmpty() ? label : label + " to " + deadName; }

        public override string CompInspectStringExtra()
        {
            if (deadName.NullOrEmpty()) return null;
            return "From " + (writerName ?? "someone") + " to " + deadName + ". A diver carrying it to the pigeonholes of the sea's post office, by day, posts it.";
        }
    }

    public class CompProperties_PitOwnLetter : CompProperties { public CompProperties_PitOwnLetter() { compClass = typeof(CompPitOwnLetter); } }

    // the post box (round 693): the postmaster's pouch on an iron post, at home; every Every days, at midday, a parcel
    // comes in it from nobody knows where, and is set down beside it (Parcel)
    public class Building_PitPostBox : Building
    {
        public const int Every = 5;
        int next = -1;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref next, "osPostBoxNext", -1);
        }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            if (next < 0) next = Find.TickManager.TicksGame + Every * GenDate.TicksPerDay;
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned || Find.TickManager.TicksGame < next || GenLocalDate.HourOfDay(Map) < 12) return;
                next = Find.TickManager.TicksGame + Every * GenDate.TicksPerDay;
                Parcel();
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the post box: " + e, 81224083); }
        }

        void Parcel()
        {
            var things = new List<Thing>(); string what;
            int roll = Rand.Range(0, 5);
            if (roll == 0) { Thing t = ThingMaker.MakeThing(ThingDefOf.Silver); t.stackCount = Rand.Range(80, 161); things.Add(t); what = t.stackCount + " silver, in old coins, wrapped in brown paper"; }
            else if (roll == 1) { Thing t = ThingMaker.MakeThing(ThingDefOf.MedicineIndustrial); t.stackCount = 3; things.Add(t); what = "a little tin of medicine, three doses, with a card that says GET WELL"; }
            else if (roll == 2)
            {
                ThingDef pearl = DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaPearl");
                if (pearl != null) things.Add(ThingMaker.MakeThing(pearl));
                what = pearl != null ? "a sea pearl, in a matchbox, packed in sand" : "an empty matchbox, packed in sand";
            }
            else if (roll == 3) { Thing t = ThingMaker.MakeThing(ThingDefOf.MealFine); t.stackCount = 4; things.Add(t); what = "four fine meals in a tin, still warm, which is impossible"; }
            else
            {
                ThingDef ld = DefDatabase<ThingDef>.GetNamedSilentFail(PitPost.LetterDef);
                if (ld != null) { Thing t = ThingMaker.MakeThing(ld); CompPitLetter c = t.TryGetComp<CompPitLetter>(); if (c != null) c.which = Rand.Range(0, PitPost.Letters.Length); things.Add(t); }
                what = "a letter to the drowned, readdressed, in a different hand, to the colony";
            }
            for (int i = 0; i < things.Count; i++) GenPlace.TryPlaceThing(things[i], Position, Map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(DrawPos, Map, "*post!*", 3.5f);
            Messages.Message("Post! The post box has a parcel in it, damp and well wrapped, with stamps from nowhere anybody has heard of: " + what + ".", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            int days = next < 0 ? Every : Math.Max(0, (next - Find.TickManager.TicksGame) / GenDate.TicksPerDay);
            string mine = days <= 0 ? "Post due today, at midday." : "Next post in about " + days + (days == 1 ? " day." : " days.");
            return s.NullOrEmpty() ? mine : s + "\n" + mine;
        }
    }

    public static class PitPost
    {
        public const string ShellDef = "OS_PitPostmasterShell", BoxDef = "OS_PitPostBox";

        // BY NIGHT (round 696). A sealing-wax fireworm within EelReach of a diver posting the colony's letter at the
        // pigeonholes seals it and takes it away into the dark, express, and the answer comes back within the hour, on
        // the same dive. And an inkwell fanworm, followed (within InkReach) three looks running, writes the diver's
        // fortune on the desk in its looping hand: once a dive each (fortuned); seven times in ten a good one
        // ("the inkwell wrote my fortune", +3), else an ominous one (-1).
        public const string WaxEelDef = "Fish_Pit_SealingWaxEel", InkDef = "Fish_Pit_InkwellSnail";
        public const float EelReach = 4f, InkReach = 2f;
        public const int InkLooks = 3;
        static readonly string[] Good = { "you will eat well tomorrow", "someone is about to forgive you", "the next fish is a big one", "you were right, and they will say so", "keep the blue one", "you will sleep like a stone" };
        static readonly string[] Ill = { "mind the stairs", "not that one", "they know what you did", "count your fingers after" };

        // A FORTUNE THAT COMES TRUE (round 1331). Two of the inkwell's fortunes are kept (PitLog.fortunes) until they
        // happen. "You will sleep like a stone": the next time they are asleep in a bed at home (hourly, Fortunes, from
        // PitBottles) they wake fully rested, and know it was foretold (+3). "Mind the stairs": the next time they go up or
        // down a layer of the cesspit (Stairs, from CesspitDive) they miss a step on the way and bark a shin (a small
        // bruise), and a message says so.
        public const string Stone = "you will sleep like a stone", StairsText = "mind the stairs";

        public static void Fortunes()
        {
            PitLog log = PitLog.Get;
            if (log == null || log.fortunes.Count == 0) return;
            foreach (Map map in Find.Maps)
            {
                if (!map.IsPlayerHome) continue;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    string f;
                    if (!log.fortunes.TryGetValue(p.thingIDNumber, out f) || f != Stone) continue;
                    if (p.Awake() || p.CurrentBed() == null || p.needs == null || p.needs.rest == null) continue;
                    log.fortunes.Remove(p.thingIDNumber);
                    p.needs.rest.CurLevel = 1f;
                    PitThoughts.Give(p, "OS_PitThought_FortuneTrue");
                    Messages.Message(p.LabelShort + " is sleeping like a stone, deep and still, just as the inkwell fanworm wrote on the desk in the sea's post office. They will wake fully rested.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
            }
        }

        public static void Stairs(List<Pawn> party)
        {
            PitLog log = PitLog.Get;
            if (log == null || party == null || log.fortunes.Count == 0) return;
            for (int i = 0; i < party.Count; i++)
            {
                Pawn p = party[i];
                string f;
                if (p == null || p.Dead || !log.fortunes.TryGetValue(p.thingIDNumber, out f) || f != StairsText) continue;
                log.fortunes.Remove(p.thingIDNumber);
                BodyPartRecord shin = null;
                foreach (BodyPartRecord b in p.health.hediffSet.GetNotMissingParts())
                    if (b.def.defName == "Leg") { shin = b; break; }
                p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, 2f, 0f, -1f, null, shin));
                Messages.Message(p.LabelShort + " missed a step on the way through the cesspit's hole and barked a shin, hard. The inkwell fanworm did say: mind the stairs.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // THE SEA'S HANDWRITING (round 1332). At night an inkwell fanworm, dragging its tube across the post office, now
        // and then leaves a line of its looping writing on the floor behind it (OS_PitSeaHandwriting, a filth; at most
        // HandMax at once). It stays till mopped, by day too. A diver who comes within two cells of a line, awake, reads
        // it, once a dive each (readHand): a line out of somebody's letter, "read the sea's handwriting" (+1).
        public const string HandDef = "OS_PitSeaHandwriting";
        public const int HandMax = 8;
        public const float HandChance = 0.08f, HandReach = 2f;
        static readonly string[] Hand = { "...and the roses came up after all, the yellow ones you put in...", "...tell your brother the boat is sold and he is not to be cross...", "...I still set two cups out, I know, I know...", "...it rained all week, and I thought of you, out there in it...", "...the dog waits by the door at six, the way he did...", "...come home if you can. And if you can't, write...", "...we named the baby after you, I hope you don't mind...", "...the sea was flat as a plate the day you went, I keep thinking of that..." };

        static void Handwriting(Map map, PitMapMemory mem, bool night)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(HandDef);
            if (def == null) return;
            List<Thing> lines = map.listerThings.ThingsOfDef(def);
            if (night && lines.Count < HandMax)
            {
                foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
                {
                    FishPawn f = x as FishPawn;
                    if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != InkDef || !Rand.Chance(HandChance)) continue;
                    IntVec3 c = f.Position;
                    if (c.InBounds(map) && c.Standable(map) && c.GetFirstThing(map, def) == null) FilthMaker.TryMakeFilth(c, map, def, 1);
                }
                lines = map.listerThings.ThingsOfDef(def);
            }
            if (lines.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !p.Awake() || mem.readHand.Contains(p.thingIDNumber)) continue;
                Thing line = null;
                for (int i = 0; i < lines.Count; i++) if (lines[i].Spawned && lines[i].Position.InHorDistOf(p.Position, HandReach)) { line = lines[i]; break; }
                if (line == null) continue;
                mem.readHand.Add(p.thingIDNumber);
                PitThoughts.Give(p, "OS_PitThought_SeaHandwriting");
                MoteMaker.ThrowText(line.DrawPos, map, "*...*", 3f);
                Messages.Message(p.LabelShort + " has stopped over a line of looping writing on the post office floor, left by an inkwell fanworm, and read it: \"" + Hand.RandomElement() + "\" It is somebody's letter, copied out by the sea from memory.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ---------------------------------------------------------------- the envelope mussel (round 1575)
        public const string MusselDef = "Fish_Pit_EnvelopeRay";
        public const float MusselReach = 1.5f;
        public const int MusselLooks = 2, MusselPearl = 4;
        static readonly string[] Self =
        {
            "Dear {C}, it is me, you, later on. It turns out all right, mostly. Wear the warm socks. You know the ones. {C}",
            "{C}, you will want to give up in the spring. Don't. The summer is worth it. Yours, from further on, {C}",
            "Dear {C}, I can't say much, they read the post down here. But the thing you are worried about never happens. {C}",
            "{C}, be kinder to yourself. I have had a long time to think about it and that is the only advice I have. {C}",
            "Dear {C}, I am writing from a long way off and a long time on. You were right to go down. Come back up, too. {C}",
            "{C}, you will lose the good knife. It is behind the stove. You are welcome. {C}"
        };

        static void Mussels(Map map, PitMapMemory mem)
        {
            ThingDef ld = DefDatabase<ThingDef>.GetNamedSilentFail(LetterDef);
            if (ld == null) return;
            var mussels = new List<Pawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == MusselDef && !mem.musselOpened.Contains(f.thingIDNumber)) mussels.Add(f);
            }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (mussels.Count == 0) return;
                if (p.Downed || !p.RaceProps.Humanlike || mem.musselOpened.Contains(p.thingIDNumber)) continue;
                Pawn m = null;
                for (int i = 0; i < mussels.Count; i++) if (mussels[i].Position.InHorDistOf(p.Position, MusselReach)) { m = mussels[i]; break; }
                if (m == null) { mem.musselNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.musselNear.TryGetValue(p.thingIDNumber, out n);
                mem.musselNear[p.thingIDNumber] = ++n;
                if (n < MusselLooks) { MoteMaker.ThrowText(m.DrawPos, map, "*shut tight*", 2.5f); continue; }
                mem.musselNear.Remove(p.thingIDNumber);
                mem.musselOpened.Add(p.thingIDNumber);
                mem.musselOpened.Add(m.thingIDNumber);
                mussels.Remove(m);
                Thing t = ThingMaker.MakeThing(ld);
                CompPitLetter c = t.TryGetComp<CompPitLetter>();
                if (c != null) { c.custom = Self[Rand.Range(0, Self.Length)].Replace("{C}", p.LabelShort); c.addressee = p.thingIDNumber; c.self = true; }
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
                bool pearl = false;
                ThingDef pd = DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaPearl");
                if (pd != null && Rand.Chance(1f / MusselPearl))
                {
                    Thing pt = ThingMaker.MakeThing(pd);
                    if (p.inventory == null || !p.inventory.innerContainer.TryAdd(pt)) GenPlace.TryPlaceThing(pt, p.PositionHeld, map, ThingPlaceMode.Near);
                    pearl = true;
                }
                MoteMaker.ThrowText(m.DrawPos, map, "*for " + p.LabelShort + "*", 4f);
                Messages.Message("An envelope mussel lying shut on the floor of the sea's post office, cream and flat as an envelope nobody has opened, has opened a crack for " + p.LabelShort + ", who stood over it long enough. On the mother-of-pearl inside was a letter addressed to " + p.LabelShort + ", by name, in their own handwriting. They do not remember writing it." + (pearl ? " There was a pearl in with it, like a seal." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        static FishPawn Near(Map map, string defName, IntVec3 at, float within)
        {
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == defName && f.Position.InHorDistOf(at, within)) return f;
            }
            return null;
        }

        static void Inkwells(Map map, PitMapMemory mem)
        {
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.fortuned.Contains(p.thingIDNumber)) continue;
                FishPawn ink = Near(map, InkDef, p.Position, InkReach);
                if (ink == null) { mem.inkFollow.Remove(p.thingIDNumber); continue; }
                int n;
                mem.inkFollow.TryGetValue(p.thingIDNumber, out n);
                mem.inkFollow[p.thingIDNumber] = ++n;
                if (n < InkLooks) { MoteMaker.ThrowText(ink.DrawPos, map, "*scritch*", 2f); continue; }
                mem.inkFollow.Remove(p.thingIDNumber);
                mem.fortuned.Add(p.thingIDNumber);
                bool good = Rand.Chance(0.7f);
                string text = good ? Good[Rand.Range(0, Good.Length)] : Ill[Rand.Range(0, Ill.Length)];
                PitThoughts.Give(p, "OS_PitThought_Fortune", good ? 0 : 1);
                PitLog flog = PitLog.Get;
                if (flog != null && (text == Stone || text == StairsText)) flog.fortunes[p.thingIDNumber] = text;     // round 1331: it will come true
                MoteMaker.ThrowText(ink.DrawPos, map, "*" + text + "*", 4f);
                Messages.Message(p.LabelShort + " has followed an inkwell fanworm across a desk in the sea's post office, dragging its black tube, and watched its feathered crown, which writes as it goes, in a looping hand. Tonight it wrote " + p.LabelShort + "'s name, and under it: \"" + text + ".\"", new LookTargets(p), good ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // LETTERS ON THE COUNTER (round 695), from the sushi bar's review: letters to the drowned set out within the bar's
        // reach, three or more different ones (+0.1), six or more (+0.2): diners read them while they wait
        public static float Counter(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            float framed = 0f;
            ThingDef fd = DefDatabase<ThingDef>.GetNamedSilentFail(FrameDef);
            if (fd != null)
            {
                List<Thing> frames = bar.Map.listerThings.ThingsOfDef(fd);
                for (int i = 0; i < frames.Count; i++)
                    if (frames[i].Spawned && frames[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius))
                    {
                        framed = FrameStars;
                        why += ", and the diners kept getting up to look at the framed stamps from the bottom of the sea (\"" + Stamps[Rand.Range(0, Stamps.Length)] + "\")";
                        break;
                    }
            }
            return framed + OnCounter(bar, ref why);
        }

        static float OnCounter(Building_SushiBar bar, ref string why)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LetterDef);
            if (def == null) return 0f;
            var seen = new List<string>();
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                CompPitLetter c = all[i].TryGetComp<CompPitLetter>();
                string t = c != null ? c.Text : null;
                if (t != null && !seen.Contains(t)) seen.Add(t);
            }
            if (seen.Count < 3) return 0f;
            string one = seen[Rand.Range(0, seen.Count)];
            int cut = one.IndexOf('.');
            string bit = cut > 0 && cut < 70 ? one.Substring(0, cut + 1) : one;
            if (seen.Count >= 6)
            {
                why += ", with the counter papered in letters to the drowned (" + seen.Count + "), which the diners read while they waited, and some of them wept into their soup, in a good way (\"" + bit + "\")";
                return 0.2f;
            }
            why += ", with a few letters to the drowned on the counter to read while they waited (\"" + bit + "\")";
            return 0.1f;
        }

        // THE DEAD-LETTER RAY'S STOMACH (round 694, from PitKeepsakes): butchered, it gives up the letters it
        // swallowed, one or two letters to the drowned; and one time in three, a dead letter addressed to one of the
        // colonists by name, from somebody they left behind long ago (Old). Read by the one it is for: "a letter for
        // me, from the deep" (+5, two days).
        static readonly string[] Old =
        {
            "Dear {C}, you left without saying where. I'm not angry. I only want to know you're all right. Write if you can. Your old friend",
            "{C}, your mother kept your room as it was. She's gone now. She said to tell you she was proud. Your sister",
            "Dear {C}, I still have the knife you lent me. I'll give it back when you come home. You'd better come home. B.",
            "{C}, the dog waited at the gate for a year. Then she went looking. I like to think she found you. Love always"
        };

        public static void Stomach(List<Thing> made, string where = "in the dead-letter ray's stomach")
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LetterDef);
            if (def == null) return;
            int n = Rand.Range(1, 3);
            for (int i = 0; i < n; i++)
            {
                Thing t = ThingMaker.MakeThing(def);
                CompPitLetter c = t.TryGetComp<CompPitLetter>();
                if (c != null) c.which = Rand.Range(0, Letters.Length);
                made.Add(t);
            }
            if (!Rand.Chance(1f / 3f)) return;
            var ours = new List<Pawn>();
            foreach (Map m in Find.Maps) foreach (Pawn p in m.mapPawns.FreeColonistsSpawned) if (p.RaceProps.Humanlike) ours.Add(p);
            if (ours.Count == 0) return;
            Pawn to = ours[Rand.Range(0, ours.Count)];
            Thing mine = ThingMaker.MakeThing(def);
            CompPitLetter mc = mine.TryGetComp<CompPitLetter>();
            if (mc != null) { mc.custom = Old[Rand.Range(0, Old.Length)].Replace("{C}", to.LabelShort); mc.addressee = to.thingIDNumber; }
            made.Add(mine);
            Messages.Message("There was a letter " + where + " addressed to " + to.LabelShort + ", by name, in a hand " + to.LabelShort + " might remember.", new LookTargets(to), MessageTypeDefOf.PositiveEvent, false);
        }
        // WRITING BACK (round 691). A colonist who reads a letter to the drowned, when the colony has dead of its own
        // they have not written to yet, writes one: OS_PitOwnLetter, "letter to <the dead>" (the one longest gone first).
        // A diver carrying it to a rack of pigeonholes by day posts it (PitLog.posted; postedHere for this dive). On a
        // later dive, the first letter sorted out of the pigeonholes is the answer: a letter in the dead colonist's
        // voice, "an answer from <them>" (+6, four days) for the writer, and the grief for them wears off faster
        // (PitLost.Soften).
        public const string OwnDef = "OS_PitOwnLetter";
        public static readonly string[] Answers =
        {
            "Dear {W}, I got your letter. It's quiet here, and not as cold as you'd think. Stop worrying about me and eat something. {D}",
            "{W}, of course I'm not angry. I never was. Look after the others for me. All my love, {D}",
            "Dear {W}, thank you for writing. I read it three times. There are fish here that glow; you'd like them. {D}",
            "{W}, I'm fine. Better than fine. Go to bed at a decent hour. I mean it. {D}",
            "Dear {W}, I keep your letter in the pocket over my heart, which still works, just about. Don't come down too soon. {D}"
        };

        static Pawn Find_(int id, bool dead)
        {
            foreach (Pawn p in PawnsFinder.AllMapsWorldAndTemporary_AliveOrDead)
                if (p != null && p.thingIDNumber == id && p.Dead == dead) return p;
            return null;
        }

        public static void Write(Pawn reader)
        {
            PitLog log = PitLog.Get;
            if (log == null || reader.MapHeld == null || !reader.RaceProps.Humanlike) return;
            Pawn to = null;
            foreach (Pawn p in PawnsFinder.AllMapsWorldAndTemporary_AliveOrDead)
            {
                if (p == null || !p.Dead || p.Faction != Faction.OfPlayer || !p.RaceProps.Humanlike) continue;
                if (log.written.Contains(reader.thingIDNumber + "|" + p.thingIDNumber)) continue;
                if (to == null || p.thingIDNumber < to.thingIDNumber) to = p;
            }
            if (to == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(OwnDef);
            if (def == null) return;
            log.written.Add(reader.thingIDNumber + "|" + to.thingIDNumber);
            Thing t = ThingMaker.MakeThing(def);
            CompPitOwnLetter c = t.TryGetComp<CompPitOwnLetter>();
            if (c != null) { c.writer = reader.thingIDNumber; c.dead = to.thingIDNumber; c.writerName = reader.LabelShort; c.deadName = to.LabelShort; }
            GenPlace.TryPlaceThing(t, reader.PositionHeld, reader.MapHeld, ThingPlaceMode.Near);
            Messages.Message(reader.LabelShort + " has put down the letter to the drowned and sat a while, and then written one of their own: to " + to.LabelShort + ". A diver can post it in the sea's post office.", new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE POSTMASTER, ALIVE (round 692): while he is on the layer, up, he knows where everything is, so a rack takes
        // one look to sort; and every diver who comes within MasterReach of him is handed a letter addressed to them,
        // from home: from the colonist at home who thinks best of them ("a letter from home", +4 for a day). Once a dive
        // for each diver (postmasterGave).
        public const string MasterDef = "Fish_Pit_Postmaster";
        public const float MasterReach = 3f;
        static readonly string[] FromHome =
        {
            "Dear {D}, come home safe. Don't do anything brave. {H}",
            "{D}, I'm keeping your dinner warm. It will be ruined. Come home anyway. {H}",
            "Dear {D}, the place is too quiet without you. Bring back something shiny. {H}",
            "{D}, if you see anything with too many teeth, swim the other way. That's all. Love, {H}",
            "Dear {D}, I didn't say goodbye properly. So: goodbye properly, and hello again soon. {H}"
        };

        static FishPawn Postmaster(Map map)
        {
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == MasterDef) return f;
            }
            return null;
        }

        static void Hands(Map map, PitMapMemory mem, FishPawn master)
        {
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.postmasterGave.Contains(p.thingIDNumber) || !p.Position.InHorDistOf(master.Position, MasterReach)) continue;
                mem.postmasterGave.Add(p.thingIDNumber);
                Pawn from = null; int best = int.MinValue;
                foreach (Map home in Find.Maps)                 // anyone up top, at the colony or at the cesspit's edge
                {
                    if (home == map || home.mapPawns == null) continue;
                    foreach (Pawn h in home.mapPawns.FreeColonistsSpawned)
                    {
                        if (h == p || h.relations == null) continue;
                        int o = h.relations.OpinionOf(p);
                        if (o > best) { best = o; from = h; }
                    }
                }
                string sender = from != null ? from.LabelShort : "everyone at home";
                string text = FromHome[Rand.Range(0, FromHome.Length)].Replace("{D}", p.LabelShort).Replace("{H}", sender);
                PitThoughts.Give(p, "OS_PitThought_FromHome");
                MoteMaker.ThrowText(master.DrawPos, map, "*post!*", 3f);
                Messages.Message("The postmaster, the vast old pelican of the sea's post office, has looked " + p.LabelShort + " up and down, and reached into his pouch without looking, and handed them a letter addressed to them: \"" + text + "\"", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- return to sender (round 1457)
        static readonly IntRange TrunkReward = new IntRange(40, 90);
        static readonly string[] Owners = { "Mrs E. Pargeter", "Capt. H. Lowe", "Miss Dora Fennimore", "Mr A. Quayle", "the Rev. T. Sallow", "Mr & Mrs Bunce", "Prof. L. Ormerod", "Master Peter Wick" };
        static readonly string[] Streets = { "4 Kelp Street, Undertown", "The Old Pier House, Saltings Halt", "17 Fathom Terrace, Bellwether", "Flat 2, Grey Haven Sidings", "Rose Cottage, Lowmarsh", "c/o the Harbourmaster, the Sunken Quay" };

        static void Trunks(Map map, List<Thing> holes)
        {
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.inventory == null) continue;
                bool by = false;
                for (int i = 0; i < holes.Count; i++) if (holes[i].Position.InHorDistOf(p.Position, Reach)) { by = true; break; }
                if (!by) continue;
                ThingOwner<Thing> inv = p.inventory.innerContainer;
                for (int i = inv.Count - 1; i >= 0; i--)
                    if (inv[i].def.defName == PitStation.TrunkDef) { Returned(inv[i], p, map); return; }
            }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(PitStation.TrunkDef);
            if (def == null) return;
            List<Thing> lying = map.listerThings.ThingsOfDef(def);
            for (int i = lying.Count - 1; i >= 0; i--)
            {
                Thing t = lying[i];
                if (!t.Spawned) continue;
                for (int k = 0; k < holes.Count; k++)
                {
                    if (!holes[k].Position.InHorDistOf(t.Position, Reach + 1f)) continue;
                    Pawn near = null;
                    float best = 99999f;
                    foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    {
                        float d = (p.Position - t.Position).LengthHorizontalSquared;
                        if (d < best) { best = d; near = p; }
                    }
                    Returned(t, near, map);
                    return;
                }
            }
        }

        static void Returned(Thing trunk, Pawn by, Map map)
        {
            IntVec3 at = by != null ? by.Position : trunk.PositionHeld;
            string owner = Owners[Rand.Range(0, Owners.Length)], street = Streets[Rand.Range(0, Streets.Length)];
            if (trunk.stackCount > 1) trunk.SplitOff(1).Destroy(DestroyMode.Vanish); else trunk.Destroy(DestroyMode.Vanish);
            Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
            silver.stackCount = TrunkReward.RandomInRange;
            GenPlace.TryPlaceThing(silver, at, map, ThingPlaceMode.Near);
            if (by != null) PitThoughts.Give(by, "OS_PitThought_ReturnedLuggage");
            MoteMaker.ThrowText(at.ToVector3Shifted(), map, "*thump* *thump*", 3.5f);
            Messages.Message((by != null ? by.LabelShort + " handed in" : "Somebody handed in") + " the lost trunk from the drowned railway station at the counter of the sea's post office. A franking paddlefish read the label, " + owner.ToUpper() + ", " + street.ToUpper() + ", stamped it twice, thump, thump, RETURN TO SENDER, and it went off on a trolley into the back. There is a finder's reward: " + silver.stackCount + " silver, in old coins, counted out under the grille.", new LookTargets(silver), MessageTypeDefOf.PositiveEvent, false);
        }

        // a diver at the pigeonholes with a letter of the colony's own in their pocket posts it
        static bool Post(Pawn p, Map map, PitMapMemory mem)
        {
            if (p.inventory == null) return false;
            ThingOwner<Thing> inv = p.inventory.innerContainer;
            for (int i = 0; i < inv.Count; i++)
            {
                if (inv[i].TryGetComp<CompPitOwnLetter>() == null) continue;
                Posted(inv[i], p.DrawPos, map, mem, p.LabelShort);
                return true;
            }
            return false;
        }

        // or one set down on the floor by a rack (round 691): it is posted all the same
        static void Dropped(Map map, PitMapMemory mem, List<Thing> holes)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(OwnDef);
            if (def == null) return;
            List<Thing> lying = map.listerThings.ThingsOfDef(def);
            for (int i = lying.Count - 1; i >= 0; i--)
            {
                Thing t = lying[i];
                if (!t.Spawned) continue;
                for (int k = 0; k < holes.Count; k++)
                    if (holes[k].Position.InHorDistOf(t.Position, Reach + 1f)) { Posted(t, t.DrawPos, map, mem, null); break; }
            }
        }

        static void Posted(Thing letter, UnityEngine.Vector3 at, Map map, PitMapMemory mem, string by)
        {
            CompPitOwnLetter c = letter.TryGetComp<CompPitOwnLetter>();
            PitLog log = PitLog.Get;
            if (c != null && log != null) log.posted.Add(c.dead + "|" + c.writer + "|" + c.deadName + "|" + c.writerName);
            mem.postedHere = true;
            try { ReturnToSender.Posted(map, at.ToIntVec3()); }       // something is going out the right way (PitReturnToSender.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Return to Sender's posting: " + e, 81241795); }
            string to = c != null && c.deadName != null ? c.deadName : "the dead";
            letter.Destroy(DestroyMode.Vanish);
            MoteMaker.ThrowText(at, map, "*posted*", 3f);
            Messages.Message((by != null ? by + " has posted" : "The pigeonholes have taken") + " the colony's letter to " + to + " in the sea's post office. It went in among the thousands, and was gone. Come back another time.", MessageTypeDefOf.PositiveEvent, false);
        }

        // the answer, sorted out of the pigeonholes on a later dive
        static bool Answer(Pawn p, Map map, PitMapMemory mem)
        {
            PitLog log = PitLog.Get;
            if (log == null || mem.postedHere || log.posted.Count == 0) return false;
            string[] f = log.posted[0].Split('|');
            log.posted.RemoveAt(0);
            if (f.Length < 4) return false;
            int deadId, writerId;
            int.TryParse(f[0], out deadId); int.TryParse(f[1], out writerId);
            string text = Answers[Rand.Range(0, Answers.Length)].Replace("{W}", f[3]).Replace("{D}", f[2]);
            Pawn writer = Find_(writerId, false), dead = Find_(deadId, true);
            if (writer != null)
            {
                PitThoughts.Give(writer, "OS_PitThought_Answered");
                if (dead != null) PitLost.Soften(writer, dead);
            }
            MoteMaker.ThrowText(p.DrawPos, map, "*an answer*", 4f);
            Find.LetterStack.ReceiveLetter("An answer from " + f[2], p.LabelShort + " was sorting through the pigeonholes of the sea's post office and found a letter addressed to " + f[3] + ", at the colony, in a hand everyone knows:\n\n\"" + text + "\"" + (writer == null ? "\n\n" + f[3] + " is not there to read it." : ""), LetterDefOf.PositiveEvent, new LookTargets(p));
            return true;
        }

        public const string Key = "Post", HolesDef = "OS_PitFeature_Pigeonholes", LetterDef = "OS_PitDrownedLetter";
        public const float Reach = 1.9f;
        public const int Looks = 2, PerDive = 3;

        public static readonly string[] Letters =
        {
            "Dear Tom, the roof is fixed and the goat had twins. I keep your boots by the door. Love, Mags",
            "Pa, I got the job at the mill. You said I would. I wish you'd been right in person. Your Jen",
            "To whoever has my brother: he snores, he can't cook, and he's the best man I know. Please give him back",
            "Dear Ollie, I planted the apple seeds from your pocket. Two came up. I'm calling them Ollie and Also Ollie",
            "Mum, I'm not angry about the last thing I said. I hope you're not either. I'll say it better next time",
            "Captain, the crew are all home but you. We drank to you. Hal fell in the harbour. You'd have laughed",
            "Dear Sea, I know you didn't mean it. But I'd like him back when you're finished with him. Annie, aged 7",
            "Lew, it's been ten years and I still set two cups out some mornings. I've stopped minding. Ruth",
            "Dear Grandad, the dog still waits at the end of the jetty at four o'clock every day. So do I, sometimes",
            "To my wife, who swims better than me and still drowned, which I'm told is unfair. It is. All my love, Ben",
            "Sis, I finished the boat. She floats. I named her after you, so she'd better. Kit",
            "Dear Mr Abernathy, your library book is now 31 years overdue. The fine has been waived. We miss you",
            "Fen, the baby has your ears. I'm sorry about that. She'll grow into them, like you did. Love, Dee",
            "Dear Sam, there's a fish here that comes up to the harbour wall every evening. I've decided it's you",
            "Papa, they say you were brave at the end. I knew that already. Your Lise",
            "Whoever reads this: if you see a tall man with a red scarf down there, tell him I kept the scarf warm"
        };

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(HolesDef);
            if (def == null) return;
            List<Thing> holes = map.listerThings.ThingsOfDef(def);
            if (holes.Count == 0) return;
            bool night = PitBiomes.NightNow();
            if (!night) Dropped(map, mem, holes);
            if (!night)
            {
                try { Trunks(map, holes); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] lost luggage at the post office: " + e, 81237137); }
            }
            FishPawn master = Postmaster(map);
            if (master != null)
            {
                try { Hands(map, mem, master); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the postmaster: " + e, 81224082); }
            }
            if (!night)
            {
                try { Frank(map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a franking paddlefish: " + e, 81224539); }
                try { Cancel(map, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a franking paddlefish cancelling stamps: " + e, 81224561); }
                try { Mussels(map, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] an envelope mussel: " + e, 81237650); }
            }
            try { DeadLetters(map, mem, master, night); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the dead-letter office: " + e, 81224541); }
            try { Scales(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the parcel scales: " + e, 81224540); }
            try { Handwriting(map, mem, night); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the sea's handwriting: " + e, 81224538); }
            int looks = master != null ? 1 : Looks;
            if (night)
            {
                try { Inkwells(map, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] an inkwell fanworm's fortune: " + e, 81224085); }
            }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                if (!night)
                {
                    bool by = false;
                    for (int i = 0; i < holes.Count; i++) if (holes[i].Position.InHorDistOf(p.Position, Reach)) { by = true; break; }
                    if (by && Post(p, map, mem)) continue;
                }
                else
                {
                    bool by = false;
                    for (int i = 0; i < holes.Count; i++) if (holes[i].Position.InHorDistOf(p.Position, Reach)) { by = true; break; }
                    FishPawn eel = by ? Near(map, WaxEelDef, p.Position, EelReach) : null;
                    if (eel != null && Post(p, map, mem))
                    {
                        mem.postedHere = false;             // sealed and sent express: the answer comes back at once
                        MoteMaker.ThrowText(eel.DrawPos, map, "*seals it*", 3f);
                        Answer(p, map, mem);
                        continue;
                    }
                }
                Thing rack = null;
                for (int i = 0; i < holes.Count; i++)
                    if (holes[i].Position.InHorDistOf(p.Position, Reach) && !mem.sortedHoles.Contains(holes[i].thingIDNumber)) { rack = holes[i]; break; }
                if (rack == null || mem.sortedHoles.Count >= PerDive) { mem.sorting.Remove(p.thingIDNumber); continue; }
                if (night)
                {
                    if (!mem.toldPost)
                    {
                        mem.toldPost = true;
                        Messages.Message(p.LabelShort + " has put a hand into the sea's post office's pigeonholes, which are full of letters, thousands of them. In the dark there is no reading the addresses. By day they could be sorted.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    continue;
                }
                int n;
                mem.sorting.TryGetValue(p.thingIDNumber, out n);
                mem.sorting[p.thingIDNumber] = ++n;
                if (n < looks) { MoteMaker.ThrowText(rack.DrawPos, map, "*sorting*", 2f); continue; }
                mem.sorting.Remove(p.thingIDNumber);
                mem.sortedHoles.Add(rack.thingIDNumber);
                try { ReturnToSender.Sorted(map, rack.Position); }       // the letters are its own (PitReturnToSender.cs)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] Return to Sender's sorting: " + e, 81241791); }
                if (Answer(p, map, mem)) continue;
                PitLog log = PitLog.Get;
                if (log != null && ++log.sortedLetters % BagEvery == 0)
                {
                    try { Bag(p, map, log.sortedLetters); continue; }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the post office's mailbag: " + e, 81224086); }
                }
                Letter(p, map);
            }
        }

        // THE MAILBAG (round 697). Every BagEvery-th letter ever sorted (PitLog.sortedLetters), the diver's hand goes
        // through the back of the rack into a little back room, and comes out with a sodden canvas mailbag that never
        // went out. Opened (CompUseEffect_PitMailbag) it spills BagLetters drowned letters, some silver that was
        // postage, and one parcel, whatever someone was sending to someone: one of Parcels.
        public const string BagDef = "OS_PitMailbag";
        public const int BagEvery = 20, BagLetters = 4;
        public static readonly string[] Parcels = { "Chocolate", "MedicineIndustrial", "ComponentIndustrial", "Gold", "Jade", "Pemmican", "Cloth", "Beer" };

        static void Bag(Pawn p, Map map, int count)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BagDef);
            if (def == null) { Letter(p, map); return; }
            GenPlace.TryPlaceThing(ThingMaker.MakeThing(def), p.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(p.DrawPos, map, "*a mailbag*", 4f);
            Messages.Message(p.LabelShort + " has reached to the back of a rack of pigeonholes in the sea's post office, and the back of the rack wasn't there. Behind it is a little back room, and in it, slumped against the wall, a canvas mailbag still buckled shut, that never went out. That's " + count + " letters sorted, all told.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE STAMP ALBUM (round 698). A stamp mudskipper butchered peels off flat as a drowned stamp (OS_PitStamp), one of the
        // twelve Stamps, a design each (CompPitStamp.design). Stuck into the colony's album (CompUseEffect_PitStamp;
        // PitLog.stamps, each design once; a duplicate won't go in and is only worth selling), a new one gives the
        // sticker "a new stamp for the album" (+2) and says how many of the twelve the album has.
        public const string StampDef = "OS_PitStamp";
        public static readonly string[] Stamps =
        {
            "the Drowned Queen, violet, one halfpenny",
            "the Lighthouse, green, one penny",
            "the Whale's Eye, black, twopence",
            "the Bell Under the Sea, blue, threepence",
            "the Post Office by Night, grey, fourpence",
            "the Kelp Forest, olive, fivepence",
            "the Sunken Bandstand, gold, sixpence",
            "the Postmaster, sepia, ninepence",
            "the Great Cradle, pink, one shilling",
            "the Twelve Constellations, indigo, two shillings",
            "the Shark's Shadow, red, misprinted upside down, five shillings",
            "the Last Letter, white, no value printed, never issued"
        };

        // THE FULL ALBUM (round 699), the post office's finale. The twelfth stamp in, the album is full: every colonist
        // on the map is told and gets "the stamp album is full" (+5, two days), and the album, taken out of its covers,
        // goes behind glass in a frame (OS_PitStampFrame, minified, beside the one who finished it). The frame set
        // within the sushi bar's reach adds to the bar's review (Counter, +0.15): the diners get up to look at it.
        public const string FrameDef = "OS_PitStampFrame";
        public const float FrameStars = 0.15f;

        public const int MisprintDesigns = 10;
        public const float MisprintOdds = 0.2f;

        // THE SECOND ALBUM (round 1401): all ten ordinary designs as misprints, and the colony has a second album, framed
        // like the first (OS_PitStampFrame), the rarer of the two; everyone is delighted (the album-full thought again).
        public static void MisprintsFull(Pawn by)
        {
            Map map = by.MapHeld;
            if (map == null) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) PitThoughts.Give(p, "OS_PitThought_AlbumFull");
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(FrameDef);
            if (def != null)
            {
                Thing frame = ThingMaker.MakeThing(def, def.MadeFromStuff ? GenStuff.DefaultStuffFor(def) : null);
                Thing mini = def.Minifiable ? MinifyUtility.MakeMinified(frame) : frame;
                GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            Find.LetterStack.ReceiveLetter("The album of misprints", by.LabelShort + " has stuck the last misprint into the colony's second album: all ten of the drowned post office's designs, every one wrong, upside down, back to front, the queen in green, the sea in red. A collector would give anything for one of them. The colony has all ten.\n\nLike the first, it has come out of its covers and gone behind glass.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static void Full(Pawn by)
        {
            Map map = by.MapHeld;
            if (map == null) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) PitThoughts.Give(p, "OS_PitThought_AlbumFull");
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(FrameDef);
            if (def != null)
            {
                Thing frame = ThingMaker.MakeThing(def, def.MadeFromStuff ? GenStuff.DefaultStuffFor(def) : null);
                Thing mini = def.Minifiable ? MinifyUtility.MakeMinified(frame) : frame;
                GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            Find.LetterStack.ReceiveLetter("The album is full", by.LabelShort + " has stuck the last stamp into the colony's album, the twelfth, and there it is, every one, from the Drowned Queen at a halfpenny to the Last Letter that was never issued, from the bottom of the sea, lined up in their little squares.\n\nNobody wanted to shut it again. So the pages have come out of the covers and gone behind glass, in a frame, to be hung up where people can look at it. Put it near the sushi bar, and the diners will get up from their soup to look.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static void Peel(List<Thing> made)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(StampDef);
            if (def == null) return;
            Thing t = ThingMaker.MakeThing(def);
            CompPitStamp c = t.TryGetComp<CompPitStamp>();
            if (c != null) c.design = Rand.Chance(0.05f) ? Stamps.Length - 1 : Rand.Range(0, Stamps.Length - 1);   // the Last Letter is rare
            // MISPRINTS (round 1401): a stampfish dressed at night now and then gives a misprint, printed upside down or in
            // the wrong colour, of one of the ten ordinary designs: for the second album.
            if (c != null && c.design < MisprintDesigns && PitBiomes.NightNow() && Rand.Chance(MisprintOdds)) c.misprint = true;
            made.Add(t);
        }

        // FRANKED (round 1333). By day a franking paddlefish that comes within FrankReach of a drowned mailbag, lying on
        // the floor or carried by a diver, brings its paddle down on it, thump: franked (CompPitMailbag.franked). The
        // postage is paid at last, and a franked bag, opened, gives twice the coins, a second parcel, and a drowned stamp.
        public const float FrankReach = 2f, AddressedOdds = 1f / 3f;

        static void Frank(Map map)
        {
            ThingDef bag = DefDatabase<ThingDef>.GetNamedSilentFail(BagDef);
            if (bag == null) return;
            var bags = new List<Thing>();
            foreach (Thing t in map.listerThings.ThingsOfDef(bag)) bags.Add(t);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.inventory != null) foreach (Thing t in p.inventory.innerContainer) if (t.def == bag) bags.Add(t);
                if (p.carryTracker != null && p.carryTracker.CarriedThing != null && p.carryTracker.CarriedThing.def == bag) bags.Add(p.carryTracker.CarriedThing);
            }
            if (bags.Count == 0) return;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != "Fish_Pit_FrankingCrab") continue;
                for (int i = 0; i < bags.Count; i++)
                {
                    CompPitMailbag c = bags[i].TryGetComp<CompPitMailbag>();
                    if (c == null || c.franked || !bags[i].PositionHeld.InHorDistOf(f.Position, FrankReach)) continue;
                    c.franked = true;
                    MoteMaker.ThrowText(f.DrawPos, map, "*THUMP*", 3f);
                    Pawn holder = bags[i].ParentHolder as Pawn;
                    if (holder == null && bags[i].ParentHolder is Pawn_InventoryTracker) holder = ((Pawn_InventoryTracker)bags[i].ParentHolder).pawn;
                    if (holder == null && bags[i].ParentHolder is Pawn_CarryTracker) holder = ((Pawn_CarryTracker)bags[i].ParentHolder).pawn;
                    Messages.Message("A franking paddlefish has nosed up to the drowned mailbag" + (holder != null ? " " + holder.LabelShort + " is carrying" : "") + " and brought its paddle down on it, thump: a round dark mark across the buckle. Franked. The postage is paid, after all this time.", holder != null ? new LookTargets(holder) : new LookTargets(bags[i].PositionHeld, map), MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
            }
        }

        // CANCELLED STAMPS (round 1363): the franking paddlefish franks anything with postage on it, including the stamps in
        // a diver's pocket. By day, now and then (CancelOdds a look), one near a diver (within FrankReach) carrying clean
        // stamps brings its paddle down on one: a round dark mark across it, cancelled (CompPitStamp.cancelled). A cancelled
        // stamp is worth half (it still goes in the album). A nuisance: keep stamps away from the paddlefish.
        public const float CancelOdds = 0.25f;

        static void Cancel(Map map, PitMapMemory mem)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(StampDef);
            if (def == null) return;
            var crabs = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == "Fish_Pit_FrankingCrab") crabs.Add(f);
            }
            if (crabs.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.inventory == null) continue;
                FishPawn by = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, FrankReach)) { by = crabs[i]; break; }
                if (by == null || !Rand.Chance(CancelOdds)) continue;
                ThingOwner<Thing> inv = p.inventory.innerContainer;
                Thing clean = null;
                for (int i = 0; i < inv.Count; i++)
                {
                    CompPitStamp c = inv[i].def == def ? inv[i].TryGetComp<CompPitStamp>() : null;
                    if (c != null && !c.cancelled) { clean = inv[i]; break; }
                }
                if (clean == null) continue;
                Thing one = clean.SplitOff(1);
                CompPitStamp oc = one.TryGetComp<CompPitStamp>();
                if (oc != null) oc.cancelled = true;
                if (!inv.TryAdd(one)) GenPlace.TryPlaceThing(one, p.Position, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(by.DrawPos, map, "*thump*", 3f);
                if (!mem.toldCancelled)
                {
                    mem.toldCancelled = true;
                    Messages.Message("A franking paddlefish has nosed into " + p.LabelShort + "'s pocket and brought its paddle down, thump, on one of the stamps in it: cancelled, a round dark mark right across the picture. A used stamp is worth half. The paddlefish frank anything with postage on it; keep the stamps away from them.", new LookTargets(p), MessageTypeDefOf.NegativeEvent, false);
                }
                return;
            }
        }

        // THE PHILATELIST (round 1367): word of a full album of the sea's stamps gets round. Once, some afternoon after the
        // album is framed and standing at home (spawned), a philatelist turns up at the door with a magnifying glass and
        // offers a fortune for it: PhilatelistOffer silver, less the more it has faded (CompPitAlbumFade). The colony
        // chooses: sell (the frame goes, the silver is left where it stood) or keep it ("refused the philatelist", +3 to all).
        public const int PhilatelistOffer = 4000;
        public const float PhilatelistHourly = 1f / 192f;      // about one afternoon in eight

        public static void Philatelist()
        {
            PitLog log = PitLog.Get;
            if (log == null || log.philatelistCame || log.stamps.Count < Stamps.Length) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(FrameDef);
            if (def == null) return;
            Thing frame = null;
            foreach (Map m in Find.Maps)
            {
                if (!m.IsPlayerHome) continue;
                List<Thing> all = m.listerThings.ThingsOfDef(def);
                if (all.Count > 0) { frame = all[0]; break; }
            }
            if (frame == null) return;
            int h = GenLocalDate.HourOfDay(frame.Map);
            if (h < 13 || h > 17 || !Rand.Chance(PhilatelistHourly)) return;
            log.philatelistCame = true;
            CompPitAlbumFade fc = frame.TryGetComp<CompPitAlbumFade>();
            float fade = fc != null ? fc.Fade : 0f;
            int offer = (int)(PhilatelistOffer * (1f - 0.75f * fade));
            Map map = frame.Map;
            IntVec3 at = frame.Position;
            string state = fade < 0.05f ? "every colour as bright as the day it was printed" : fade < 0.5f ? "a little faded, which he tuts at" : "faded, badly, which nearly makes him weep";
            DiaNode root = new DiaNode("A thin man in a long coat has come to the door with a magnifying glass on a ribbon round his neck. A philatelist: he has heard, he will not say how, that the colony has a complete set of the stamps from the bottom of the sea, framed, the Shark's Shadow upside down and the Last Letter that was never issued.\n\nHe has looked at it for a long time, very close, " + state + ". He offers " + offer + " silver for it, frame and all, at once.");
            DiaOption sell = new DiaOption("Sell him the album (" + offer + " silver)");
            sell.action = delegate
            {
                try
                {
                    if (frame.Destroyed) return;
                    frame.Destroy(DestroyMode.Vanish);
                    Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
                    silver.stackCount = offer;
                    GenPlace.TryPlaceThing(silver, at, map, ThingPlaceMode.Near);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] selling the album: " + e, 81224563); }
            };
            sell.link = new DiaNode("He counts it out on the table, coin by coin, and wraps the frame in a blanket as if it were a child, and goes off down the road with it under his arm, not looking back. The wall where it stood looks very bare.");
            sell.link.options.Add(DiaOption.DefaultOK);
            DiaOption keep = new DiaOption("Keep it");
            keep.action = delegate
            {
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) PitThoughts.Give(p, "OS_PitThought_KeptAlbum");
            };
            keep.link = new DiaNode("He looks at it a little longer, and sighs, and puts the magnifying glass back inside his coat. \"Quite right,\" he says. \"Quite right. I wouldn't either.\" And he goes. Everyone looks at the album a little differently afterwards.");
            keep.link.options.Add(DiaOption.DefaultOK);
            root.options.Add(sell);
            root.options.Add(keep);
            Find.WindowStack.Add(new Dialog_NodeTree(root, true, false, "The philatelist"));
        }

        // THE DEAD-LETTER OFFICE (round 1336). At the start of a dive a door with a frosted glass panel, DEAD LETTERS on
        // it in gold, stands by a wall (OS_PitFeature_DeadLetterDoor). It is locked: the postmaster has the key, and at
        // night the dead-letter ray has the run of the room. It opens to a diver who stands at it DoorLooks looks, once a
        // dive (deadOpened), while the postmaster is on the layer and up (he lets them in), or at night when there is no
        // dead-letter ray alive on the layer. Inside, the letters whose answers never came, piled to the ceiling: two
        // handfuls of them (as from the ray's stomach, and so perhaps one to a colonist by name) and a sodden mailbag.
        // Locked, it says so once (toldDeadDoor).
        public const string DeadDoorDef = "OS_PitFeature_DeadLetterDoor", RayDef = "Fish_Pit_DeadLetterShark";
        public const int DoorLooks = 2;

        static void SpawnByWall(ThingDef def, Map map)
        {
            for (int tries = 0; tries < 400; tries++)
            {
                IntVec3 c = CellFinder.RandomCell(map);
                if (!c.Standable(map) || c.GetEdifice(map) != null || c.GetFirstItem(map) != null) continue;
                bool wall = false;
                for (int i = 0; i < 4; i++) { IntVec3 n = c + GenAdj.CardinalDirections[i]; if (n.InBounds(map) && !n.Walkable(map)) wall = true; }
                if (!wall && tries < 300) continue;
                GenSpawn.Spawn(def, c, map);
                return;
            }
        }

        static void DeadLetters(Map map, PitMapMemory mem, FishPawn master, bool night)
        {
            ThingDef dd = DefDatabase<ThingDef>.GetNamedSilentFail(DeadDoorDef);
            if (dd == null || mem.deadOpened) return;
            if (!mem.deadDoorPlaced) { mem.deadDoorPlaced = true; SpawnByWall(dd, map); return; }
            List<Thing> doors = map.listerThings.ThingsOfDef(dd);
            if (doors.Count == 0) return;
            Thing door = doors[0];
            bool open = master != null || (night && Near(map, RayDef, door.Position, 9999f) == null);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !p.Position.InHorDistOf(door.Position, 1.9f)) { mem.deadNear.Remove(p.thingIDNumber); continue; }
                if (!open)
                {
                    if (!mem.toldDeadDoor)
                    {
                        mem.toldDeadDoor = true;
                        Messages.Message(p.LabelShort + " has tried the door marked DEAD LETTERS in the sea's post office. Locked. The postmaster has the key, and at night, they say, the dead-letter ray has the run of the room behind it.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    continue;
                }
                int n;
                mem.deadNear.TryGetValue(p.thingIDNumber, out n);
                mem.deadNear[p.thingIDNumber] = ++n;
                if (n < DoorLooks) { MoteMaker.ThrowText(door.DrawPos, map, "*click*", 2f); continue; }
                mem.deadOpened = true;
                var made = new List<Thing>();
                Stomach(made, "in the dead-letter office");
                Stomach(made, "in the dead-letter office");
                ThingDef bag = DefDatabase<ThingDef>.GetNamedSilentFail(BagDef);
                if (bag != null) made.Add(ThingMaker.MakeThing(bag));
                for (int i = 0; i < made.Count; i++) GenPlace.TryPlaceThing(made[i], p.Position, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(door.DrawPos, map, "*creeeak*", 4f);
                Find.LetterStack.ReceiveLetter("The dead-letter office", (master != null ? "The postmaster waddled over, took a key from somewhere in his pouch, and unlocked the door marked DEAD LETTERS for " + p.LabelShort + ", and stood aside." : "With the dead-letter ray gone from the hall, the door marked DEAD LETTERS was not locked after all, only stuck, and " + p.LabelShort + " put a shoulder to it.")
                    + "\n\nBehind it, a long room piled to the ceiling with letters whose answers never came: tied in bundles, sorted by nobody, waiting. " + p.LabelShort + " has brought out what they could carry, and a mailbag that was never opened.", LetterDefOf.PositiveEvent, new LookTargets(p));
                return;
            }
        }

        // THE PARCEL SCALES (round 1335). At the start of a dive a set of brass parcel scales stands by a wall
        // (OS_PitFeature_PostScales, scalesPlaced). A diver who stands at them ScalesLooks looks, once a dive each
        // (posted), sets down the heaviest thing in their pack (not medicine, drugs or food: what they dive on), the
        // needle swings, a stamp mudskipper sticks itself on, and the post office sends it home: it is gone, and is lying
        // by the cesspit's hole up on the beach (or anywhere on the surface if the hole is not found). Nothing to post: a
        // message once.
        public const string ScalesDef = "OS_PitFeature_PostScales";
        public const int ScalesLooks = 2;

        static void Scales(Map map, PitMapMemory mem)
        {
            ThingDef sd = DefDatabase<ThingDef>.GetNamedSilentFail(ScalesDef);
            if (sd == null) return;
            if (!mem.scalesPlaced)
            {
                mem.scalesPlaced = true;
                SpawnByWall(sd, map);
                return;
            }
            List<Thing> scales = map.listerThings.ThingsOfDef(sd);
            if (scales.Count == 0) return;
            Thing sc = scales[0];
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.posted.Contains(p.thingIDNumber) || !p.Position.InHorDistOf(sc.Position, 1.9f)) { mem.scalesNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.scalesNear.TryGetValue(p.thingIDNumber, out n);
                mem.scalesNear[p.thingIDNumber] = ++n;
                if (n < ScalesLooks) continue;
                mem.scalesNear.Remove(p.thingIDNumber);
                mem.posted.Add(p.thingIDNumber);
                Thing best = null; float most = 0f;
                if (p.inventory != null)
                    foreach (Thing t in p.inventory.innerContainer)
                    {
                        if (t.def.IsMedicine || t.def.IsDrug || t.def.IsNutritionGivingIngestible) continue;
                        float m = t.GetStatValue(StatDefOf.Mass) * t.stackCount;
                        if (m > most) { most = m; best = t; }
                    }
                if (best == null)
                {
                    MoteMaker.ThrowText(sc.DrawPos, map, "*nothing to post*", 3f);
                    Messages.Message(p.LabelShort + " has stood at the brass parcel scales on the post office counter, but has nothing in their pack to post home, only what they dive on.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                Map home = CesspitDiving.Surface();
                if (home == null) continue;
                p.inventory.innerContainer.Remove(best);
                Thing hole = CesspitDiving.HoleOn(home);
                IntVec3 at = hole != null ? hole.Position : home.Center;
                if (!GenPlace.TryPlaceThing(best, at, home, ThingPlaceMode.Near)) { GenPlace.TryPlaceThing(best, p.Position, map, ThingPlaceMode.Near); continue; }
                // round 1375: the stampfish price it too, a row of them stuck along it as a price tag, so the diver
                // learns what it would fetch before it goes.
                float worth = best.MarketValue * best.stackCount;
                MoteMaker.ThrowText(sc.DrawPos, map, "*" + most.ToString("0.#") + " kg, " + worth.ToString("0") + " silver*", 4f);
                Messages.Message(p.LabelShort + " has set " + best.LabelCap + " on the brass scales of the sea's post office. The needle swung round to " + most.ToString("0.#") + " kg, a stamp mudskipper flopped up onto it and stuck itself on for the postage, and a row of stampfish stuck themselves along it as a price tag: " + worth.ToString("0") + " silver, " + (worth >= 1000f ? "and the clerk sent it registered." : worth >= 200f ? "a fair price, they all agreed." : "which the stampfish seemed to think was generous.") + " The counter took it in. It is waiting for them at home, by the hole on the beach.", new LookTargets(best), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public static Thing MakeStamp()
        {
            var made = new List<Thing>();
            Peel(made);
            return made.Count > 0 ? made[0] : null;
        }

        public static Thing MakeLetter()
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LetterDef);
            if (def == null) return null;
            Thing t = ThingMaker.MakeThing(def);
            CompPitLetter c = t.TryGetComp<CompPitLetter>();
            if (c != null) c.which = Rand.Range(0, Letters.Length);
            return t;
        }

        static void Letter(Pawn p, Map map)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LetterDef);
            if (def == null) return;
            Thing t = ThingMaker.MakeThing(def);
            CompPitLetter c = t.TryGetComp<CompPitLetter>();
            int which = Rand.Range(0, Letters.Length);
            if (c != null) c.which = which;
            GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(p.DrawPos, map, "*a letter*", 3f);
            Messages.Message(p.LabelShort + " has sorted through a rack of pigeonholes in the sea's post office and found a letter that can still be read: \"" + Letters[which] + "\"", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }
    }

    public class CompUseEffect_PitMailbag : CompUseEffect
    {
        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                Map map = usedBy.MapHeld;
                if (map == null) return;
                IntVec3 at = usedBy.PositionHeld;
                for (int i = 0; i < PitPost.BagLetters; i++)
                {
                    Thing l = PitPost.MakeLetter();
                    if (l != null) GenPlace.TryPlaceThing(l, at, map, ThingPlaceMode.Near);
                }
                CompPitMailbag mb = parent.TryGetComp<CompPitMailbag>();
                bool franked = mb != null && mb.franked;         // round 1333: postage paid
                Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
                silver.stackCount = Rand.Range(20, 61) * (franked ? 2 : 1);
                GenPlace.TryPlaceThing(silver, at, map, ThingPlaceMode.Near);
                string parcel = null;
                for (int k = 0; k < (franked ? 2 : 1); k++)
                {
                    ThingDef pd = DefDatabase<ThingDef>.GetNamedSilentFail(PitPost.Parcels[Rand.Range(0, PitPost.Parcels.Length)]);
                    if (pd == null) continue;
                    Thing t = ThingMaker.MakeThing(pd, pd.MadeFromStuff ? GenStuff.DefaultStuffFor(pd) : null);
                    t.stackCount = Mathf.Max(1, Mathf.Min(pd.stackLimit, Rand.Range(3, 11)));
                    GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
                    parcel = parcel == null ? t.LabelNoCount : parcel + " (and a second parcel, of " + t.LabelNoCount + ")";
                }
                // ADDRESSED (round 1334): one parcel in three is addressed, in faded ink, to somebody with the same name
                // as one of the colony's: they get an odd feeling about it ("a parcel with my name on it", +2)
                string addressed = "";
                if (parcel != null && Rand.Chance(PitPost.AddressedOdds))
                {
                    var named = new List<Pawn>();
                    foreach (Pawn c in map.mapPawns.FreeColonistsSpawned) if (c.Name != null) named.Add(c);
                    if (named.Count > 0)
                    {
                        Pawn who = named.RandomElement();
                        string first = who.Name is NameTriple ? ((NameTriple)who.Name).First : who.Name.ToStringShort;
                        PitThoughts.Give(who, "OS_PitThought_ParcelMyName");
                        addressed = " The label on the parcel, in faded ink, says: \"For " + first + ", to be kept until called for.\" It is not the same " + first + ". " + who.LabelShort + " has gone very quiet.";
                    }
                }
                if (franked)
                {
                    Thing stamp = PitPost.MakeStamp();
                    if (stamp != null) GenPlace.TryPlaceThing(stamp, at, map, ThingPlaceMode.Near);
                }
                Messages.Message(usedBy.LabelShort + " has unbuckled the drowned mailbag. Out slide " + PitPost.BagLetters + " letters, a slither of coins that was the postage, and " + (parcel != null ? "a parcel done up in string, with " + parcel + " inside, sent by somebody to somebody, and never got there." : "a parcel done up in string, empty.") + (franked ? " It was franked, so the postage is all there, twice over, and a stamp that never got stuck on." : "") + addressed, new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] opening the mailbag: " + e, 81224087); }
        }
    }

    // a drowned mailbag's franking (round 1333)
    public class CompPitMailbag : ThingComp
    {
        public bool franked;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref franked, "osBagFranked", false);
        }

        // franked and unfranked bags never stack (the franked mark was lost in the merge), and a bag split off a stack
        // keeps the mark (round 1369)
        public override bool AllowStackWith(Thing other)
        {
            CompPitMailbag o = other.TryGetComp<CompPitMailbag>();
            return o != null && o.franked == franked && base.AllowStackWith(other);
        }

        public override void PostSplitOff(Thing piece)
        {
            base.PostSplitOff(piece);
            CompPitMailbag c = piece.TryGetComp<CompPitMailbag>();
            if (c != null && c != this) c.franked = franked;
        }

        public override string CompInspectStringExtra() { return (franked ? "Franked: a round dark mark across the buckle.\n" : "") + "Still sealed. A collector would give more for it as it is than whatever is inside."; }

        // SEALED, FOR COLLECTORS (round 1365): a drowned mailbag, unopened, sells for more than its contents (SealedWorth
        // times its base value), and a franked one, postage paid after all these years, for twice that again.
        public const float SealedWorth = 3f;

        public override float GetStatFactor(StatDef stat)
        {
            if (stat != StatDefOf.MarketValue) return 1f;
            return franked ? SealedWorth * 2f : SealedWorth;
        }
    }

    public class CompProperties_PitMailbag : CompProperties { public CompProperties_PitMailbag() { compClass = typeof(CompPitMailbag); } }

    // THE ALBUM FADES IN THE LIGHT (round 1366): the framed stamp album, stood somewhere bright (ground light at Bright
    // or more, sun or lamp), fades, slowly: fully pale after FadeDays days of it. A faded album is less to look at (Beauty
    // down by up to FadeBeauty). Kept in a dim room it keeps its colours. It never comes back.
    public class CompPitAlbumFade : ThingComp
    {
        public const float Bright = 0.6f, FadeDays = 60f, FadeBeauty = 0.7f;
        float fade;
        public float Fade { get { return fade; } }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref fade, "osAlbumFade", 0f);
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            if (!parent.Spawned || fade >= 1f) return;
            if (parent.Map.glowGrid.GroundGlowAt(parent.Position, false, false) < Bright) return;
            fade = Math.Min(1f, fade + 250f / (FadeDays * GenDate.TicksPerDay));
        }

        public override float GetStatFactor(StatDef stat)
        {
            return stat == StatDefOf.Beauty ? 1f - FadeBeauty * fade : 1f;
        }

        public override string CompInspectStringExtra()
        {
            bool lit = parent.Spawned && parent.Map.glowGrid.GroundGlowAt(parent.Position, false, false) >= Bright;
            string s = fade < 0.05f ? "The stamps are as bright as the day they were printed." : fade < 0.5f ? "The stamps have begun to fade." : fade < 1f ? "The stamps have faded pale." : "The stamps have faded almost white.";
            return s + (lit && fade < 1f ? " The light here is fading them." : "");
        }
    }

    public class CompProperties_PitAlbumFade : CompProperties { public CompProperties_PitAlbumFade() { compClass = typeof(CompPitAlbumFade); } }

    // a drowned stamp, one of PitPost.Stamps (round 698)
    public class CompPitStamp : ThingComp
    {
        public int design = -1;
        public bool cancelled;       // franked by a paddlefish: worth half (round 1363)
        public bool misprint;        // printed wrong: for the second album, worth four times (round 1401)

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref design, "osStampDesign", -1);
            Scribe_Values.Look(ref cancelled, "osStampCancelled", false);
            Scribe_Values.Look(ref misprint, "osStampMisprint", false);
        }

        // WHAT A STAMP FETCHES (round 1364): each design is worth what a collector would pay for it, by its face value,
        // the rarer the dearer: the misprinted Shark's Shadow ten times a plain stamp, and the Last Letter, never issued, six.
        static readonly float[] Worth = { 1f, 1f, 1.2f, 1.3f, 1.4f, 1.5f, 1.7f, 2f, 2.2f, 2.5f, 10f, 6f };

        public override float GetStatFactor(StatDef stat)
        {
            if (stat != StatDefOf.MarketValue) return 1f;
            float f = design >= 0 && design < Worth.Length ? Worth[design] : 1f;
            if (misprint) f *= 4f;
            return cancelled ? f * 0.5f : f;
        }

        // a stamp split off a stack keeps its design (and its mark): without this a split stamp had none (round 1363)
        public override void PostSplitOff(Thing piece)
        {
            base.PostSplitOff(piece);
            CompPitStamp c = piece.TryGetComp<CompPitStamp>();
            if (c != null && c != this) { c.design = design; c.cancelled = cancelled; c.misprint = misprint; }
        }

        public string Name { get { return design >= 0 && design < PitPost.Stamps.Length ? PitPost.Stamps[design] : null; } }

        public override bool AllowStackWith(Thing other)
        {
            CompPitStamp o = other.TryGetComp<CompPitStamp>();
            return o != null && o.design == design && o.cancelled == cancelled && o.misprint == misprint && base.AllowStackWith(other);
        }

        public override string TransformLabel(string label)
        {
            if (Name == null) return label;
            int comma = Name.IndexOf(',');
            return label + ": " + (comma > 0 ? Name.Substring(0, comma) : Name) + (misprint ? " (misprint)" : "") + (cancelled ? " (cancelled)" : "");
        }

        public override string CompInspectStringExtra()
        {
            if (Name == null) return null;
            PitLog log = PitLog.Get;
            if (misprint)
            {
                bool hasM = log != null && log.misprints.Contains(design);
                return "Design: " + Name + ", misprinted: upside down, or in the wrong colours. Collectors would give a great deal for it.\n" + (hasM ? "The album of misprints already has this one." : "The album of misprints hasn't got this one.") + (log != null ? " Misprints: " + log.misprints.Count + " of " + PitPost.MisprintDesigns + "." : "");
            }
            bool has = log != null && log.stamps.Contains(design);
            return "Design: " + Name + "." + (design == 10 ? " A misprint: collectors would give a great deal for it." : design == 11 ? " Never issued: collectors would give a good deal for it." : "") + "\n" + (has ? "The colony's album already has this one." : "The colony's album hasn't got this one.") + (log != null ? " The album: " + log.stamps.Count + " of " + PitPost.Stamps.Length + "." : "");
        }
    }

    public class CompUseEffect_PitStamp : CompUseEffect
    {
        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            CompPitStamp c = parent.TryGetComp<CompPitStamp>();
            PitLog log = PitLog.Get;
            if (c == null || c.Name == null || log == null) return "This stamp has been licked once too often.";
            if (c.misprint) return log.misprints.Contains(c.design) ? "The album of misprints already has that one." : (AcceptanceReport)true;
            if (log.stamps.Contains(c.design)) return "The album already has " + c.Name + ".";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                CompPitStamp c = parent.TryGetComp<CompPitStamp>();
                PitLog log = PitLog.Get;
                if (c == null || log == null) return;
                if (c.misprint)
                {
                    if (log.misprints.Contains(c.design)) return;
                    log.misprints.Add(c.design);
                    PitThoughts.Give(usedBy, "OS_PitThought_Stamp");
                    Messages.Message(usedBy.LabelShort + " has stuck a misprinted drowned stamp, " + c.Name + ", printed all wrong, into the colony's second album, the album of misprints. That's " + log.misprints.Count + " of the " + PitPost.MisprintDesigns + ".", new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
                    if (log.misprints.Count >= PitPost.MisprintDesigns && !log.misprintsFull) { log.misprintsFull = true; PitPost.MisprintsFull(usedBy); }
                    return;
                }
                if (log.stamps.Contains(c.design)) return;
                log.stamps.Add(c.design);
                PitThoughts.Give(usedBy, "OS_PitThought_Stamp");
                Messages.Message(usedBy.LabelShort + " has licked the back of a drowned stamp, " + c.Name + ", and stuck it in the colony's album, in its own little square. That's " + log.stamps.Count + " of the " + PitPost.Stamps.Length + ".", new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
                if (log.stamps.Count >= PitPost.Stamps.Length) PitPost.Full(usedBy);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] sticking a stamp in the album: " + e, 81224088); }
        }
    }
}
