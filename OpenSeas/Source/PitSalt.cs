// THE SALT CATHEDRAL (round 610), a stratum below the unbottom: a nave cut out of a mountain of rock salt, its pillars
// lit from inside, some of them worn into the shapes of people looking back. Every 250 ticks on a cesspit layer, from
// PitHunt:
//  - NOTHING ROTS HERE. Anything that would rot (a corpse, a catch, a meal) lying on the layer keeps: its rot is held
//    where it was when it came down.
//  - CATHEDRAL SALT. A diver standing at a salt pillar (within a step) chips at it, one chance in six every few seconds,
//    and brings away a handful of cathedral salt (OS_PitSalt), once a pillar. At the sushi bar a pinch goes over a plate
//    with no roe on it, a quarter-star better (PitFeast.Caviar).
//  - LIGHT THROUGH THE SALT. From eleven to one, divers who can see a pillar are glad of it (+5).
//  - THE PILLARS THAT WERE PEOPLE (round 611). A diver who stays by the same pillar a while (ten looks, about forty
//    seconds) hears it: a voice in the salt, one of the old town's divers, who says who they were and how they came to
//    be standing here (Voices). Each pillar speaks once. What it says is the next piece of what the cesspit remembers
//    (PitHistory.Learn), and the diver is shaken by it (-2) or not, as they are.
//  - WIL AND WENNA DRAYE (round 1302). Once Wil's pillar has spoken, the next pillar heard is Wenna's, beside him, and
//    she argues: it was him. The colony says which of them looked back first (a dialog with three answers). Whoever is
//    believed laughs through the salt and lets a handful fall at the diver's feet; "together" quiets them both, and
//    the diver is glad of it (+3). Kept in the Pit Log (draye).
//  - SALT-BAKED (round 612): a dish at the pit sushi counter: any creature of the cesspit, baked whole in a crust of
//    cathedral salt, cracked open at the table (+4 for whoever eats it).
//  - THE SEA HARE'S TONGUE (round 1606). By day the salt sea hares go from pillar to pillar licking them, and a pillar
//    a diver has chipped they lick smooth again (once a pillar a dive): the face is whole, and it can be chipped once
//    more (mem.chipped, mem.licked). A diver who can see one at it is glad of it (+2). ErrorOnce 81237801.
// What it remembers is kept with the layer (PitMapMemory: the pillars already chipped, and heard). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitSalt
    {
        public const string Key = "Salt", Pillar = "OS_PitFeature_SaltPillar", Salt = "OS_PitSalt";
        public const float ChipChance = 1f / 6f, Light = 6f;
        // SALT-BAKED (round 612): a dish at the pit sushi counter, any cesspit creature baked whole in cathedral salt. Its
        // bill is open to every creature (PitImagine's general-dish filler fills its first filter). Whoever eats it has
        // the crust cracked at the table, and is glad of it (PitFeast.Ate -> Cracked).
        public const string BakeRecipe = "OS_PitSaltBake_Make", Baked = "OS_PitSaltBaked";

        public static void Cracked(Pawn p, Thing eaten)
        {
            if (p == null || eaten == null || eaten.def.defName != Baked) return;
            PitThoughts.Give(p, "OS_PitThought_SaltCracked");
            // SALT-BAKING A RARE VISITOR (round 1303): the crust keeps something of it, and the next time the diner
            // sleeps they dream of where it came from (HediffComp_SaltDream)
            try
            {
                CompDish d = ((ThingWithComps)eaten).GetComp<CompDish>();
                if (d == null || d.fish == null || !PitBiomes.IsRare(d.fish.defName) || p.health == null) return;
                PitBiome home = PitBiomes.HomeOf(d.fish.defName);
                HediffDef dream = DefDatabase<HediffDef>.GetNamedSilentFail(Dreaming);
                if (home == null || dream == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(dream);
                if (had == null) { had = HediffMaker.MakeHediff(dream, p); p.health.AddHediff(had); }
                HediffComp_SaltDream c = had.TryGetComp<HediffComp_SaltDream>();
                if (c != null) { c.home = home.key; c.creature = d.fish.label; }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a salt-baked rare visitor: " + e, 81224518); }
        }

        public const string Dreaming = "OS_PitSaltDreaming";

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            Keep(map);
            ThingDef pillarDef = DefDatabase<ThingDef>.GetNamedSilentFail(Pillar);
            if (pillarDef == null) return;
            try { Face(map, mem, pillarDef); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the look-back pillar: " + e, 81237081); }
            List<Thing> pillars = map.listerThings.ThingsOfDef(pillarDef);
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            ThingDef saltDef = DefDatabase<ThingDef>.GetNamedSilentFail(Salt);
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.Downed || p.InMentalState || saltDef == null) continue;
                for (int i = 0; i < pillars.Count; i++)
                {
                    Thing s = pillars[i];
                    if (mem.chipped.Contains(s.thingIDNumber) || !s.Position.InHorDistOf(p.Position, 1.5f)) continue;
                    if (!Rand.Chance(ChipChance)) break;
                    mem.chipped.Add(s.thingIDNumber);
                    Thing salt = ThingMaker.MakeThing(saltDef);
                    salt.stackCount = Rand.RangeInclusive(4, 9);
                    if (GenPlace.TryPlaceThing(salt, p.Position, map, ThingPlaceMode.Near))
                        Messages.Message(p.LabelShort + " chips at a salt pillar and brings away a handful of cathedral salt, rose and white." + (mem.chipped.Count == 1 ? " Close to, the pillar has a face." : ""), new LookTargets(salt), MessageTypeDefOf.PositiveEvent, false);
                    break;
                }
            }
            try { Listen(map, pillars, ours, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the salt pillars' voices: " + e, 81224004); }
            int hour = GenLocalDate.HourOfDay(PitBiomes.Clock() ?? map);
            try { if (hour >= 6 && hour < 19) Hares(map, pillars, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the salt sea hares at the pillars: " + e, 81237801); }
            if (hour >= 11 && hour < 13)
                for (int i = 0; i < pillars.Count; i++) PitThoughts.Near(map, pillars[i].Position, Light, "OS_PitThought_SaltLight");
        }

        // ------------------------------------------------------------------ the sea hare's tongue (round 1606)
        public const string SeaHare = "Fish_Pit_SaltSunfish";
        public const float HareSeeks = 30f, HareWanders = 15f, HareWatched = 6f;

        static void Hares(Map map, List<Thing> pillars, PitMapMemory mem)
        {
            if (pillars.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Faction != null || f.InMentalState || f.Fish == null || f.Fish.defName != SeaHare) continue;
                if (f.mindState != null && f.mindState.lastHarmTick > 0 && now - f.mindState.lastHarmTick < 2500) continue;   // frightened: it has inked and gone
                Job j = f.CurJob;
                if (j != null && (j.def == JobDefOf.Flee || j.def == JobDefOf.FleeAndCower || j.def == JobDefOf.AttackMelee)) continue;
                Thing at = null;
                for (int k = 0; k < pillars.Count; k++)
                    if (pillars[k].Spawned && pillars[k].Position.InHorDistOf(f.Position, 1.5f)) { at = pillars[k]; break; }
                if (at != null)
                {
                    Lick(map, f, at, mem);
                    continue;
                }
                if (j != null && j.def == JobDefOf.Goto) continue;
                if (!Rand.Chance(0.25f)) continue;
                // a chipped pillar it can find, the nearest; else any pillar near by
                Thing to = null;
                float best = HareSeeks * HareSeeks;
                for (int k = 0; k < pillars.Count; k++)
                {
                    if (!mem.chipped.Contains(pillars[k].thingIDNumber) || mem.licked.Contains(pillars[k].thingIDNumber)) continue;
                    float d = (pillars[k].Position - f.Position).LengthHorizontalSquared;
                    if (d < best) { best = d; to = pillars[k]; }
                }
                if (to == null)
                {
                    Thing any = pillars[Rand.Range(0, pillars.Count)];
                    if (any.Position.InHorDistOf(f.Position, HareWanders)) to = any;
                }
                if (to == null) continue;
                IntVec3 c;
                IntVec3 p0 = to.Position;
                if (!CellFinder.TryFindRandomReachableNearbyCell(p0, map, 2, TraverseParms.For(f), x => x.Standable(map) && x.InHorDistOf(p0, 1.5f), null, out c)) continue;
                Job go = JobMaker.MakeJob(JobDefOf.Goto, c);
                go.locomotionUrgency = LocomotionUrgency.Walk;
                f.jobs.StartJob(go, JobCondition.InterruptForced);
            }
        }

        static void Lick(Map map, FishPawn f, Thing pillar, PitMapMemory mem)
        {
            if (Rand.Chance(0.3f)) MoteMaker.ThrowText(f.DrawPos, map, "lick", new Color(0.95f, 0.85f, 0.88f), 1.5f);
            PitThoughts.Near(map, f.Position, HareWatched, "OS_PitThought_SeaHareLicks");
            if (!mem.chipped.Contains(pillar.thingIDNumber) || mem.licked.Contains(pillar.thingIDNumber)) return;
            mem.chipped.Remove(pillar.thingIDNumber);
            mem.licked.Add(pillar.thingIDNumber);                    // once a pillar a dive: the salt does not grow back faster than that
            Messages.Message("A salt sea hare has licked a chipped pillar smooth again. The face on it is whole, and there is salt in it to chip once more.", new LookTargets(pillar), MessageTypeDefOf.NeutralEvent, false);
        }

        public const int Hear = 10;
        // who has been standing by which pillar, and for how many looks: not saved, a load starts the listening again
        static readonly Dictionary<int, KeyValuePair<int, int>> listening = new Dictionary<int, KeyValuePair<int, int>>();

        public static readonly string[] Voices =
        {
            "My name was Ysolde Marr. I dived for the town nineteen years and I was never afraid of the water. On the last dive I heard the bells ring behind me, and I looked back.",
            "I was Tamsin Odd, the bell-ringer's girl. I came down to fetch my father up. I found his chain and I followed it, and when I looked back up it, it went on for ever.",
            "Hob Veller. I carried the books down for the library, a crate at a time. On the last trip I heard one of them reading itself aloud behind me. I looked back.",
            "I was a fishmonger. I never dived. I came down once, to see where it all came from, and a diver told me not to look back, and I laughed.",
            "My name is gone. The salt had it first. I remember the town on the hill and the well, and I remember that I wanted to see the bottom, and that there isn't one.",
            "Corra Fenn. I was the last diver the town sent down, the night it left. I was to see if the water would spill. I looked back to tell them it would not, and they had already gone.",
            "I was a child. I fell. Everybody thinks the cesspit took me. It didn't; I walked. It is very beautiful down here. I only looked back once, for my mother.",
            "Abel Thorne, diver, of the square. I found the egg orchard, and the one who tends it. It turned round. I was not looking back, that time. I was looking at it.",
            "I was nobody's diver. I came down on my own to steal the fish. I filled my bag and I heard my name called behind me, in my own voice, and I looked back.",
            "Nell Asker. I tasted the salt off this floor, and it was so good that I stayed to taste it again, and again, and I am still tasting it.",
            "We were two. Wil and Wenna Draye, brother and sister. Wenna is the pillar beside me. Ask her which of us looked back first. She says it was me.",
            "I dived for the town in the dry summer. I am the one who saw the open eye, and I am the one who told them, and they did not believe me. I looked back at them. That is all.",
        };

        static void Listen(Map map, List<Thing> pillars, IReadOnlyList<Pawn> ours, PitMapMemory mem)
        {
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                Thing at = null;
                for (int i = 0; i < pillars.Count; i++)
                    if (!mem.heard.Contains(pillars[i].thingIDNumber) && pillars[i].Position.InHorDistOf(p.Position, 1.5f)) { at = pillars[i]; break; }
                if (at == null || p.Downed) { listening.Remove(p.thingIDNumber); continue; }
                KeyValuePair<int, int> was;
                int n = listening.TryGetValue(p.thingIDNumber, out was) && was.Key == at.thingIDNumber ? was.Value + 1 : 1;
                if (n < Hear) { listening[p.thingIDNumber] = new KeyValuePair<int, int>(at.thingIDNumber, n); continue; }
                listening.Remove(p.thingIDNumber);
                mem.heard.Add(at.thingIDNumber);
                PitLog log = PitLog.Get;
                if (log != null && log.draye == 1)
                {
                    log.draye = 2;
                    Wenna(p, at);
                    if (p.story == null || p.story.traits == null || !p.story.traits.HasTrait(TraitDefOf.Psychopath)) PitThoughts.Give(p, "OS_PitThought_SaltVoice");
                    continue;
                }
                int k = log == null ? Rand.Range(0, Voices.Length) : log.voices++;
                string voice = Voices[k % Voices.Length];
                if (log != null && log.draye == 0 && k % Voices.Length == WilVoice) log.draye = 1;
                bool last = log != null && k == Voices.Length - 1;      // the last voice asks something of whoever heard it (round 1402)
                if (last) log.lookBackId = p.thingIDNumber;
                Find.LetterStack.ReceiveLetter("A voice in the salt",
                    p.LabelShort + " has stood by one of the salt cathedral's pillars long enough to hear it. The voice comes through the salt, slow and dry, from about the height of a person's mouth:\n\n\"" + voice + "\"\n\n" + (last
                        ? "Then, after a long while, it speaks again, and this time it is speaking to " + p.LabelShort + ":\n\n\"You have heard all of us now. Every one. So you know. On your way up, whatever you hear behind you, don't look back.\""
                        : "It does not say anything else."),
                    LetterDefOf.NeutralEvent, new LookTargets(at));
                if (p.story == null || p.story.traits == null || !p.story.traits.HasTrait(TraitDefOf.Psychopath)) PitThoughts.Give(p, "OS_PitThought_SaltVoice");
                try { PitHistory.Learn(p, "heard from a salt pillar"); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the salt pillars' history: " + e, 81224005); }
            }
        }

        // ------------------------------------------------------------------ the look-back pillar (round 1402)
        // the last voice asks its listener not to look back on the way up; one who surfaces with something
        // hunting them close behind has looked back, and the next salt cathedral has a new pillar with their face
        public static void Ascending(Pawn p, Map from)
        {
            PitLog log = PitLog.Get;
            if (log == null || p == null || from == null || log.lookBackId != p.thingIDNumber) return;
            log.lookBackId = -1;
            IReadOnlyList<Pawn> all = from.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn h = all[i];
                if (h == p || h.Dead || h.Downed || !h.Position.InHorDistOf(p.Position, 15f)) continue;
                if ((h.InMentalState && h.MentalStateDef == MentalStateDefOf.Manhunter) || h.HostileTo(p))
                {
                    log.lookedBackFace = p.LabelShort;
                    Messages.Message(p.LabelShort + " comes up the hole at a run, with something close behind. Halfway up, they hear their own name called, and they turn round.", p, MessageTypeDefOf.NeutralEvent, false);
                    return;
                }
            }
            if (!p.Dead && p.RaceProps.Humanlike) PitThoughts.Give(p, "OS_PitThought_DidntLookBack");
        }

        static void Face(Map map, PitMapMemory mem, ThingDef pillarDef)
        {
            PitLog log = PitLog.Get;
            if (log == null || string.IsNullOrEmpty(log.lookedBackFace) || mem.faceStood) return;
            List<Thing> pillars = map.listerThings.ThingsOfDef(pillarDef);
            IntVec3 near = pillars.Count > 0 ? pillars[Rand.Range(0, pillars.Count)].Position : map.Center;
            IntVec3 at = IntVec3.Invalid;
            for (int i = 0; i < 60 && !at.IsValid; i++)
            {
                IntVec3 c = near + GenRadial.RadialPattern[Rand.Range(9, GenRadial.NumCellsInRadius(5f))];
                if (c.InBounds(map) && c.Standable(map) && c.GetFirstPawn(map) == null && c.GetFirstItem(map) == null && !c.Fogged(map)) at = c;
            }
            if (!at.IsValid) return;
            mem.faceStood = true;
            string who = log.lookedBackFace;
            log.lookedBackFace = null;
            Thing t = GenSpawn.Spawn(ThingMaker.MakeThing(pillarDef), at, map);
            mem.heard.Add(t.thingIDNumber);                         // it does not speak; not yet
            Find.LetterStack.ReceiveLetter("A new pillar",
                "There is a pillar in the salt cathedral that was not there last time. It is a little shorter than the others, and the salt on it is still white and sharp, not yet worn smooth by the drip.\n\nIt has " + who + "'s face, turned to look over its shoulder.\n\nIt does not speak. Not yet.",
                LetterDefOf.NeutralEvent, new LookTargets(t));
        }

        // ------------------------------------------------------------------ Wil and Wenna Draye (round 1302)
        public const int WilVoice = 10;
        const string WennaVoice = "Wenna Draye. Did my brother tell you it was me? It was him. Mother called down from the top of the well, and he turned round to answer her, and I turned round to stop him, and that is two of us standing here. Ask him again. No. You say. You weren't there, but you say. Which of us looked back first?";

        static void Wenna(Pawn p, Thing at)
        {
            Map map = p.Map;
            string who = p.LabelShort;
            DiaNode root = new DiaNode(who + " has stood by the pillar beside Wil Draye's long enough to hear it. The voice in the salt is a woman's, quick and cross:\n\n\"" + WennaVoice + "\"\n\nBoth pillars are waiting.");
            DiaOption wil = new DiaOption("\"Wil looked back first.\"");
            wil.action = delegate { Settle(p, map, 3); };
            wil.link = new DiaNode("The pillar beside her gives a dry little crack, like somebody laughing through their teeth. \"There,\" says Wenna. \"Somebody finally said it.\" A handful of salt slides off her shoulder and lands at " + who + "'s feet. Wil's pillar says nothing at all.");
            wil.link.options.Add(DiaOption.DefaultOK);
            DiaOption wenna = new DiaOption("\"Wenna looked back first.\"");
            wenna.action = delegate { Settle(p, map, 4); };
            wenna.link = new DiaNode("Wil's pillar laughs, a long dry rattle through the salt, and a handful of it shakes loose and lands at " + who + "'s feet. \"Told you,\" he says. Wenna's pillar does not speak again.");
            wenna.link.options.Add(DiaOption.DefaultOK);
            DiaOption both = new DiaOption("\"You turned round together.\"");
            both.action = delegate { Settle(p, map, 5); };
            both.link = new DiaNode("Neither pillar says anything for a long time. Then, very quietly, both of them at once: \"Yes.\"\n\nThey do not argue again. " + who + " stands there a little longer than they need to.");
            both.link.options.Add(DiaOption.DefaultOK);
            root.options.Add(wil);
            root.options.Add(wenna);
            root.options.Add(both);
            Find.WindowStack.Add(new Dialog_NodeTree(root, true, false, "Wil and Wenna Draye"));
        }

        static void Settle(Pawn p, Map map, int verdict)
        {
            try
            {
                PitLog log = PitLog.Get;
                if (log != null) log.draye = verdict;
                if (verdict == 5) { if (p != null && !p.Dead) PitThoughts.Give(p, "OS_PitThought_DrayeTogether"); return; }
                ThingDef salt = DefDatabase<ThingDef>.GetNamedSilentFail(Salt);
                if (salt == null || p == null || map == null || !p.Spawned || p.Map != map) return;
                Thing t = ThingMaker.MakeThing(salt);
                t.stackCount = 6;
                GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Wil and Wenna Draye: " + e, 81224517); }
        }

        // nothing rots: each rottable thing loses the rot it gained since the last look (a rare tick, 250 ticks)
        static void Keep(Map map)
        {
            List<Thing> all = map.listerThings.ThingsInGroup(ThingRequestGroup.HaulableEver);
            for (int i = 0; i < all.Count; i++)
            {
                ThingWithComps t = all[i] as ThingWithComps;
                if (t == null) continue;
                CompRottable rot = t.GetComp<CompRottable>();
                if (rot != null && rot.RotProgress > 0f) rot.RotProgress = Mathf.Max(0f, rot.RotProgress - 250f);
            }
        }
    }

    // ------------------------------------------------------------------ the dream of a salt-baked rare visitor (round 1303)
    public class HediffComp_SaltDream : HediffComp
    {
        public string home, creature;

        public override void CompExposeData()
        {
            base.CompExposeData();
            Scribe_Values.Look(ref home, "osSaltDreamHome");
            Scribe_Values.Look(ref creature, "osSaltDreamCreature");
        }

        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);
            Pawn p = Pawn;
            if (p == null || !p.Spawned || !p.IsHashIntervalTick(250) || p.Awake()) return;
            try
            {
                PitBiome b = PitBiomes.Named(home);
                if (b != null)
                {
                    PitThoughts.Give(p, "OS_PitThought_SaltDream");
                    if (p.Faction == Faction.OfPlayer)
                        Find.LetterStack.ReceiveLetter("A dream of " + b.name,
                            p.LabelShort + " is asleep, and dreaming of somewhere they have never been. The salt crust kept something of the " + (creature ?? "creature") + " they ate, and it has gone home, and taken them with it:\n\n" + b.about,
                            LetterDefOf.NeutralEvent, p);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the salt dream: " + e, 81224519); }
            severityAdjustment = -999f;
        }
    }

    public class HediffCompProperties_SaltDream : HediffCompProperties
    {
        public HediffCompProperties_SaltDream() { compClass = typeof(HediffComp_SaltDream); }
    }
}
