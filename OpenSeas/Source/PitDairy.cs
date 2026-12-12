// THE DROWNED DAIRY (round 1070), a stratum below the unbottom. A farm dairy sunk whole: cool slate shelves with the
// milk pans still on them, the churns and the butter-worker, the separator with its handle, the pails on their hooks,
// a floor of white-glazed tiles (OS_PitDairyTiles), and in the cheese room by the press (OS_PitFeature_CheesePress)
// sixteen cheeses pressed and wrapped in cloth for somebody and never fetched, each with a name on a paper label. By
// day churn bustards, cream skylarks and curd porcupines; at night whey tadpoles, butter squirrels, and the milkmaid
// assassin bug, which hunts. Very rarely the herd aurochs.
// Redesign 44 (9 Dec): these were a crab, a jelly, a snail, an eel, a cuttle, a shark and a whale. The defNames stay.
//  - A CHEESE UNWRAPPED (round 1070). A diver who stands at the cheese press (within Reach) UnwrapLooks looks, once a
//    dive each (unwrappedBy), reads the label on one of Cheeses, one the colony has not unwrapped yet if any
//    (PitLog.cheesesUnwrapped), and unwraps it at last, for whoever it was made for, and it is perfect, ripe to the
//    rind. UnwrapJoy recreation and OS_PitThought_Unwrapped (+3). The first cheese the colony ever unwraps, every milk
//    pan on the slate shelves turns to cream at once. ErrorOnce 81224328 (the tick hook in PitHunt).
//  - The butter comes (round 1071). By day a diver who comes within ChurnReach of a churn bustard, once a dive each
//    (churnedBy), takes a turn at the churn with it, round and round the way the bustard turns, until the butter comes
//    with the slap and thud a dairymaid listens for: ChurnXp Cooking experience (the knack of knowing when it is done)
//    and OS_PitThought_ButterCame (+2). ErrorOnce 81224329.
//  - The cream of the crop (round 1072). By day a diver who comes within CreamReach of a cream skylark, once a dive each
//    (creamedBy), watches it rise slowly singing the way cream rises to the top of the pan, and comes
//    up the same: OS_PitCreamOfTheCrop for a long while (SocialImpact +0.2), so people listen to them and are won over,
//    the cream of the crop. It lasts long enough to bring home and use there. ErrorOnce 81224330.
//  - Set firm (round 1073). By day a diver who comes within CurdReach of a curd porcupine, once a dive each (curdedBy),
//    watches the milk set behind it the way rennet sets it in the vat, soft and then firm, and comes up the same:
//    OS_PitSetFirm for a good while (PainShockThreshold +0.2), so it takes far more pain to put them down, set firm
//    like a good curd. ErrorOnce 81224331.
//  - It slips away (round 1074). At night a diver who comes within WheyReach of a whey tadpole, once a dive each
//    (wheyedBy), tries to catch hold of it and it slips out of their hands and away down the dairy drain, and takes
//    with it whatever the diver had brought down from the brewery: any drunkenness (AlcoholHigh) and any hangover
//    slip away down the drain too, the old dairymaid's cure of a cup of whey. Rest +WheyRest whether or not there was
//    anything to take, and OS_PitThought_SlippedAway (+3). ErrorOnce 81224332.
//  - Smooth as butter (round 1075). At night a diver who comes within ButterReach of a butter squirrel, with a grudge
//    against anyone (a social memory that lowers their opinion of someone), once a dive each (butteredBy), watches it
//    splay itself flat on the butter-worker like the butter-hands smoothing a pat, and the worst of their grudges is
//    smoothed over and gone; OS_PitThought_SmoothAsButter (+2). A diver with no grudge is passed by and can come
//    back later. (The chemist's cough-drop dormouse clears a worry, never a grudge; this clears only a grudge.)
//    ErrorOnce 81224333.
//  - Milked dry (round 1076), the dairy's danger. The milkmaid assassin bug, when it is hunting and not stunned, comes up
//    alongside the nearest diver within MilkReach and milks them the way a milkmaid strips a cow, steady and patient,
//    until they are milked dry: rest -MilkRest and OS_PitMilkedDry for a while (moving and manipulation down), then it
//    lets them go and does not come back to them for MilkCool ticks (milkedAt, per bug). A diver set firm by a curd
//    porcupine (OS_PitSetFirm, round 1073) is spared: set curd will not come through its beak. ErrorOnce 81224334.
//  - The milking hour (round 1077). At MilkingHour (five in the morning), once a dive (milkingDone), if any awake
//    diver is within MilkingReach of the cheese press: the dairy wakes for the morning milking, and every diver there
//    is given a cup of milk warm from the pail (MilkingFood food, MilkingRest rest, the milked-dry condition gone)
//    and OS_PitThought_MilkingHour (+4), one more cheese is unwrapped for the log (PitLog.cheesesUnwrapped), and every
//    milkmaid assassin bug on the layer goes off to the milking and stops hunting. ErrorOnce 81224335.
//  - The herd aurochs (round 1078). The first time in a dive a standing diver comes within WhaleReach of it (herdSeen),
//    the herd comes in: every colonist on the layer has a cheese brought down off the shelf and unwraps it
//    (PitLog.cheesesUnwrapped; each joins unwrappedBy so the press is done with them this dive), with UnwrapJoy
//    recreation and OS_PitThought_Unwrapped, and every milkmaid assassin bug stops hunting and stands with the herd.
//    ErrorOnce 81224336.
//  - The last cheese (round 1079, the finale). When every cheese is unwrapped (PitLog.cheesesUnwrapped reaches
//    Cheeses.Length), the next time divers are on the layer the press has been unscrewed in the night by nobody, and
//    the cheese that was still in it on the night the water came is out, wrapped, and its label written at last, in
//    the dairymaid's hand, with the colony's name; and over it on the slate stands a glass cheese dome. Every hunter on
//    the layer recovers, every diver there has their recreation filled and is remembered (PitLog.dairyCrew), every
//    colonist has OS_PitThought_LastCheese (+6 there, +3 at home), and a letter tells it. The dome is given to one of
//    them, minified, as OS_PitHomeCheeseDome (Building_PitHomeCheeseDome: every day at LunchHour, whoever is awake in
//    its room lifts the dome and cuts a sliver and has OS_PitThought_CheeseDome, +3 for the dairy's crew and +2 for the
//    rest). Then the dairy is closed (PitLog.dairyClosed; Closed, a hush in PitHunt). ErrorOnce 81224337.
//  - Also (round 1517): The cheese in the press, the last of the list, is the finale's own and can no longer come up
//    before the end. Everything that picks one (Pick) picks only from the others (Ordinary); the finale comes when
//    those are all done (Known), and the last one goes into PitLog.cheesesUnwrapped at the finale. Saved lists keep them by
//    name, so an old save that already had the last one simply needs the ordinary ones it is missing.
//  - THE MILKING STOOL (round 1599, Stool). The milkmaid assassin bug keeps to the dairy's three-legged stool, and
//    butchered (PitKeepsakes), StoolOdds, it leaves it: OS_PitMilkingStool, minified, a low seat at home
//    (Building_PitMilkingStool). A colonist milking an animal within StoolReach of it is on the stool: OS_PitOnTheStool
//    for a little while (AnimalGatherSpeed +0.5, AnimalGatherYield +0.15: quicker, and a calm beast lets its milk
//    down), OS_PitThought_MilkingStool (+2) once a milking, and the stool counts its milkings. ErrorOnce 81237770.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitDairy
    {
        public const string Key = "Dairy", PressDef = "OS_PitFeature_CheesePress", Floor = "OS_PitDairyTiles", WhaleDef = "Fish_Pit_HerdWhale";
        public const float Reach = 2.5f, UnwrapJoy = 0.15f, WhaleReach = 6f;
        public const string HomeDef = "OS_PitHomeCheeseDome";
        public const int UnwrapLooks = 2;
        public const string ChurnDef = "Fish_Pit_ChurnCrab";
        public const float ChurnReach = 1.9f, ChurnXp = 1500f;
        public const string CreamDef = "Fish_Pit_CreamJelly", CropDef = "OS_PitCreamOfTheCrop";
        public const float CreamReach = 1.9f;
        public const string CurdDef = "Fish_Pit_CurdSnail", FirmDef = "OS_PitSetFirm";
        public const float CurdReach = 1.9f;
        public const string WheyDef = "Fish_Pit_WheyEel";
        public const float WheyReach = 1.9f, WheyRest = 0.2f;
        public const string ButterDef = "Fish_Pit_ButterCuttle";
        public const float ButterReach = 1.9f;
        public const string SharkDef = "Fish_Pit_MilkmaidShark", DryDef = "OS_PitMilkedDry";
        public const float MilkReach = 2.5f, MilkRest = 0.3f;
        public const int MilkCool = 3000;
        public const int MilkingHour = 5;
        public const float MilkingReach = 6f, MilkingFood = 0.25f, MilkingRest = 0.15f;
        public const string StoolDef = "OS_PitMilkingStool", OnStoolDef = "OS_PitOnTheStool";
        public const float StoolOdds = 0.5f, StoolReach = 7.9f;

        // "whose it was|what it was for"
        public static readonly string[] Cheeses = {
            "the vicar's wife|the church fete, to be cut in front of everyone at the cake stall",
            "the farmer's eldest|her wedding breakfast, a whole truckle, the best of the year",
            "the shepherd up on the hill|to see him through the lambing, when he never comes down",
            "the agricultural show|the cheese class, which the farm had never once won",
            "the old cowman|his retirement, after fifty years of milking the same herd",
            "the carrier|to take to market on Thursday, and be paid in silver",
            "a little boy|the cheese he helped to make himself, with his name on the label in crayon",
            "the doctor|in place of his fee, for seeing the farmer through the winter",
            "the hunt breakfast|on the lawn, with the hounds about everyone's feet",
            "the dairymaid's mother|at the almshouse, who used to make them herself",
            "the harvest supper|to go with the bread and the pickles and the beer",
            "the squire's cook|who said nobody made a cheese like this farm's, and was right",
            "the soldier son|to be sent out to him in a parcel, by the post, wherever he was",
            "the miller|in fair exchange for the flour, as every year",
            "the dairymaid herself|the first cheese she ever made on her own, for keeping",
            "the night the water came|a cheese still in the press, its label not yet written"
        };

        public static string Whose(int i) { string s = Cheeses[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string ForWhat(int i) { string s = Cheeses[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The cheese in the press (the last of Cheeses) only comes at the end; everything else picks from the others (round 1517).
        public static int Ordinary { get { return Cheeses.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Ordinary; i++) if (log.cheesesUnwrapped.Contains(Whose(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.dairyClosed && Known(fin) >= Ordinary) { LastCheese(map, fin); return; }
            if (!PitBiomes.NightNow())
            {
                try { Churn(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitDairy.Churn: " + e, 81224329); } catch { } }
                try { Cream(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitDairy.Cream: " + e, 81224330); } catch { } }
                try { Curd(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitDairy.Curd: " + e, 81224331); } catch { } }
            }
            else
            {
                try { Whey(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitDairy.Whey: " + e, 81224332); } catch { } }
                try { Butter(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitDairy.Butter: " + e, 81224333); } catch { } }
            }
            if (!mem.herdSeen)
            {
                try { HerdWhale(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitDairy.HerdWhale: " + e, 81224336); } catch { } }
            }
            try { Milk(map, mem); }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitDairy.Milk: " + e, 81224334); } catch { } }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(PressDef);
            if (def == null) return;
            List<Thing> presses = map.listerThings.ThingsOfDef(def);
            if (presses.Count == 0) return;
            if (!mem.milkingDone && GenLocalDate.HourOfDay(map) == MilkingHour)
            {
                try { MilkingTime(map, mem, presses); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitDairy.MilkingTime: " + e, 81224335); } catch { } }
            }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.unwrappedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(presses, p.Position, Reach);
                if (t == null) { mem.cheesePressNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.cheesePressNear.TryGetValue(p.thingIDNumber, out n);
                mem.cheesePressNear[p.thingIDNumber] = ++n;
                if (n < UnwrapLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a name on a paper label*", 3f); continue; }
                mem.cheesePressNear.Remove(p.thingIDNumber);
                mem.unwrappedBy.Add(p.thingIDNumber);
                Unwrap(p, t, map);
            }
        }

        // ---------------------------------------------------------------- the butter comes (round 1071)
        static void Churn(Map map, PitMapMemory mem)
        {
            List<Pawn> crabs = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.churnedBy.Contains(p.thingIDNumber)) continue;
                if (crabs == null) { crabs = PitLido.Alive(map, ChurnDef); if (crabs.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, ChurnReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                mem.churnedBy.Add(p.thingIDNumber);
                if (p.skills != null) p.skills.Learn(SkillDefOf.Cooking, ChurnXp, false);
                PitThoughts.Give(p, "OS_PitThought_ButterCame");
                MoteMaker.ThrowText(c.DrawPos, map, "*slap, thud*", 4f);
                Messages.Message(p.LabelShort + " found a churn bustard turned inside out into a ball of white feathers, turning round and round on the floor of the drowned dairy, and took a turn at the old churn beside it, round and round in time with it, the way the dairymaid did of a morning, until the butter came, with the slap and thud she used to listen for. " + p.LabelShort + " has the knack of it now, knowing when a thing is done.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the cream of the crop (round 1072)
        static void Cream(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(CropDef);
            if (hd == null) return;
            List<Pawn> jellies = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.creamedBy.Contains(p.thingIDNumber)) continue;
                if (jellies == null) { jellies = PitLido.Alive(map, CreamDef); if (jellies.Count == 0) return; }
                Pawn j = null;
                for (int i = 0; i < jellies.Count; i++) if (jellies[i].Position.InHorDistOf(p.Position, CreamReach)) { j = jellies[i]; break; }
                if (j == null) continue;
                mem.creamedBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(j.DrawPos, map, "*rises singing*", 4f);
                Messages.Message("A cream skylark rose slowly up singing past " + p.LabelShort + " in the drowned dairy, cream with a buttercup throat, higher and higher, the way the cream rises to the top of a pan of milk left to stand overnight, and " + p.LabelShort + " has come up the same: the cream of the crop. People will listen to them, for a while, and be won over.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- set firm (round 1073)
        static void Curd(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(FirmDef);
            if (hd == null) return;
            List<Pawn> snails = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.curdedBy.Contains(p.thingIDNumber)) continue;
                if (snails == null) { snails = PitLido.Alive(map, CurdDef); if (snails.Count == 0) return; }
                Pawn s = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, CurdReach)) { s = snails[i]; break; }
                if (s == null) continue;
                mem.curdedBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(s.DrawPos, map, "*it sets*", 4f);
                Messages.Message(p.LabelShort + " followed a curd porcupine waddling along the slate shelves of the drowned dairy and watched the milk in the pans set behind it, the way the rennet sets it in the vat, soft at first and then firm enough to cut. " + p.LabelShort + " has come up the same: set firm. It will take a great deal more pain to put them down, for a good while.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- it slips away (round 1074)
        static void Whey(Map map, PitMapMemory mem)
        {
            List<Pawn> eels = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.wheyedBy.Contains(p.thingIDNumber)) continue;
                if (eels == null) { eels = PitLido.Alive(map, WheyDef); if (eels.Count == 0) return; }
                Pawn e = null;
                for (int i = 0; i < eels.Count; i++) if (eels[i].Position.InHorDistOf(p.Position, WheyReach)) { e = eels[i]; break; }
                if (e == null) continue;
                mem.wheyedBy.Add(p.thingIDNumber);
                bool took = false;
                string[] gone = { "AlcoholHigh", "Hangover" };
                for (int k = 0; k < gone.Length; k++)
                {
                    HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(gone[k]);
                    if (hd == null) continue;
                    Hediff h = p.health.hediffSet.GetFirstHediffOfDef(hd);
                    if (h != null) { p.health.RemoveHediff(h); took = true; }
                }
                if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel += WheyRest;
                PitThoughts.Give(p, "OS_PitThought_SlippedAway");
                MoteMaker.ThrowText(e.DrawPos, map, "*slips away*", 4f);
                Messages.Message(p.LabelShort + " tried to catch hold of a whey tadpole sliding along the drains of the drowned dairy, and it slipped straight out of their hands and away down the drain" + (took ? ", and took with it every drop of the brewery that " + p.LabelShort + " had brought down: the drink and the sore head after it slipped away down the drain as well, like the old dairymaid's cup of whey of a morning." : ", and the tiredness of the dive slipped away down the drain with it.") + " " + p.LabelShort + " feels lighter for it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- smooth as butter (round 1075)
        static void Butter(Map map, PitMapMemory mem)
        {
            List<Pawn> cuttles = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.needs == null || p.needs.mood == null || mem.butteredBy.Contains(p.thingIDNumber)) continue;
                if (cuttles == null) { cuttles = PitLido.Alive(map, ButterDef); if (cuttles.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < cuttles.Count; i++) if (cuttles[i].Position.InHorDistOf(p.Position, ButterReach)) { c = cuttles[i]; break; }
                if (c == null) continue;
                MemoryThoughtHandler mh = p.needs.mood.thoughts.memories;
                Thought_MemorySocial worst = null;
                float least = 0f;
                foreach (Thought_Memory m in mh.Memories)
                {
                    Thought_MemorySocial s = m as Thought_MemorySocial;
                    if (s == null || s.otherPawn == null) continue;
                    float o = s.OpinionOffset();
                    if (o < least) { least = o; worst = s; }
                }
                if (worst == null) continue;
                mem.butteredBy.Add(p.thingIDNumber);
                string what = worst.LabelCap;
                string who = worst.otherPawn.LabelShort;
                mh.RemoveMemory(worst);
                PitThoughts.Give(p, "OS_PitThought_SmoothAsButter");
                MoteMaker.ThrowText(c.DrawPos, map, "*smooth as butter*", 4f);
                Messages.Message(p.LabelShort + " watched a butter squirrel in the drowned dairy lie down splayed flat on the cool old butter-worker, slow and soft, the way the butter-hands smooth a pat flat, and something in " + p.LabelShort + " smoothed over the same way: the grudge they had been keeping against " + who + " (\"" + what + "\") has gone smooth as butter, and they cannot find the edge of it now.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- milked dry (round 1076)
        static void Milk(Map map, PitMapMemory mem)
        {
            List<Pawn> sharks = PitLido.Alive(map, SharkDef);
            if (sharks.Count == 0) return;
            HediffDef dry = DefDatabase<HediffDef>.GetNamedSilentFail(DryDef);
            HediffDef firm = DefDatabase<HediffDef>.GetNamedSilentFail(FirmDef);
            int now = Find.TickManager.TicksGame;
            for (int k = 0; k < sharks.Count; k++)
            {
                Pawn s = sharks[k];
                if (!Hunting(s) || s.Downed) continue;
                if (s.stances != null && s.stances.stunner != null && s.stances.stunner.Stunned) continue;
                int at;
                if (mem.milkedAt.TryGetValue(s.thingIDNumber, out at) && now - at < MilkCool) continue;
                Pawn d = null; float best = MilkReach * MilkReach + 0.01f;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead || p.health == null) continue;
                    float dd = p.Position.DistanceToSquared(s.Position);
                    if (dd <= best) { best = dd; d = p; }
                }
                if (d == null) continue;
                mem.milkedAt[s.thingIDNumber] = now;
                if (firm != null && d.health.hediffSet.HasHediff(firm))
                {
                    MoteMaker.ThrowText(d.DrawPos, map, "*set firm*", 4f);
                    Messages.Message("The milkmaid assassin bug came up alongside " + d.LabelShort + " in the drowned dairy, patient as a milkmaid on her stool, and put its beak in, and got nothing: " + d.LabelShort + " was set firm by a curd porcupine, and set curd will not come through its beak. It gave up and stalked away.", new LookTargets(d), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                if (d.needs != null && d.needs.rest != null) d.needs.rest.CurLevel = Math.Max(0f, d.needs.rest.CurLevel - MilkRest);
                if (dry != null)
                {
                    Hediff old = d.health.hediffSet.GetFirstHediffOfDef(dry);
                    if (old != null) d.health.RemoveHediff(old);
                    d.health.AddHediff(dry);
                }
                MoteMaker.ThrowText(d.DrawPos, map, "*milked dry*", 4f);
                Messages.Message("The milkmaid assassin bug came up alongside " + d.LabelShort + " in the drowned dairy and put its beak in and drew, steady and patient, the way a milkmaid strips a cow at dawn, until there was nothing left: " + d.LabelShort + " is milked dry, worn out and slow and clumsy with it. (A diver set firm by a curd porcupine would have given it nothing.)", new LookTargets(d), MessageTypeDefOf.NegativeEvent, false);
            }
        }

        // ---------------------------------------------------------------- the last cheese (round 1079, the finale)
        static void LastCheese(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.dairyClosed = true;
            if (!log.cheesesUnwrapped.Contains(Whose(Cheeses.Length - 1))) log.cheesesUnwrapped.Add(Whose(Cheeses.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitDairy.LastCheese: " + e, 81224337); } catch { } }
            }
            var names = new List<string>();
            foreach (Pawn p in there)
            {
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
                names.Add(p.LabelShort);
                if (!log.dairyCrew.Contains(p.LabelShort)) log.dairyCrew.Add(p.LabelShort);
            }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastCheese", c.Map == map ? 1 : 0);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomeDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            MoteMaker.ThrowText(by.DrawPos, map, "*ripe to the rind*", 6f);
            Find.LetterStack.ReceiveLetter("The last cheese", col + " has unwrapped every cheese on the slate shelf of the drowned dairy now, from " + Whose(0) + "'s, for " + ForWhat(0) + ", to " + Whose(Cheeses.Length - 2) + "'s, and fetched every one of them at last, late as it was.\n\nAll but one, it seemed: the cheese that was still in the press on the night the water came, its label not yet written. When " + names.ToCommaList(true) + " came down, the press had been unscrewed in the night by nobody, and the cheese was out, wrapped in a clean cloth, and its paper label written at last in the dairymaid's round careful hand: " + col + ". Over it on the slate stood a glass cheese dome, polished.\n\nThe milkmaid assassin bug lay down by the milking stool and did not hunt anyone. The churn bustards stopped turning. Somewhere far off the herd lowed once, the way it does when it has been milked and turned out, and the dairy went quiet for good, and " + by.LabelShort + " lifted the dome and brought it up, with the cheese under it.\n\nAt home, every day at one, the hour the dairymaid stopped for her bread and cheese, whoever is about lifts the dome and cuts a sliver.\n\nThe dairy is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.dairyClosed;
        }

        // ---------------------------------------------------------------- the herd aurochs (round 1078)
        static void HerdWhale(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.herdSeen = true;
                PitLog log = PitLog.Get;
                var done = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.cheesesUnwrapped.Contains(Whose(i));
                    if (isNew) log.cheesesUnwrapped.Add(Whose(i));
                    if (!mem.unwrappedBy.Contains(p.thingIDNumber)) mem.unwrappedBy.Add(p.thingIDNumber);
                    mem.cheesePressNear.Remove(p.thingIDNumber);
                    done.Add(p.LabelShort + " unwrapped " + Whose(i) + "'s" + (isNew ? " (new)" : ""));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += UnwrapJoy;
                    PitThoughts.Give(p, "OS_PitThought_Unwrapped");
                }
                int off = 0;
                foreach (Pawn s in PitLido.Alive(map, SharkDef))
                {
                    if (s.MentalState != null) { s.MentalState.RecoverFromState(); off++; }
                    MoteMaker.ThrowText(s.DrawPos, map, "*stands with the herd*", 4f);
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*the herd comes in*", 6f);
                Messages.Message("The herd aurochs came slowly up to the door of the drowned dairy, vast and creamy-white and patched black like the best cow in the herd, its great horns curving forward, the way the herd comes in of its own accord at milking time, and as it came every cheese on the slate shelves loosened in its cloth. Everyone down there took one down and unwrapped it at last: " + string.Join("; ", done.ToArray()) + "." + (log != null ? " (" + Known(log) + " of " + Ordinary + " cheeses.)" : "") + (off > 0 ? " And the milkmaid assassin bug left off hunting and stood with the herd, the way a milkmaid will." : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the milking hour (round 1077)
        static void MilkingTime(Map map, PitMapMemory mem, List<Thing> presses)
        {
            var hands = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                if (!p.Downed && p.Awake() && Near(presses, p.Position, MilkingReach) != null) hands.Add(p);
            if (hands.Count == 0) return;
            mem.milkingDone = true;
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.cheesesUnwrapped.Contains(Whose(i));
            if (isNew) log.cheesesUnwrapped.Add(Whose(i));
            HediffDef dry = DefDatabase<HediffDef>.GetNamedSilentFail(DryDef);
            var names = new List<string>();
            foreach (Pawn p in hands)
            {
                names.Add(p.LabelShort);
                if (p.needs != null && p.needs.food != null) p.needs.food.CurLevel += MilkingFood;
                if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel += MilkingRest;
                if (dry != null && p.health != null)
                {
                    Hediff h = p.health.hediffSet.GetFirstHediffOfDef(dry);
                    if (h != null) p.health.RemoveHediff(h);
                }
                PitThoughts.Give(p, "OS_PitThought_MilkingHour");
            }
            int off = 0;
            foreach (Pawn s in PitLido.Alive(map, SharkDef))
            {
                if (s.MentalState != null) { s.MentalState.RecoverFromState(); off++; }
                MoteMaker.ThrowText(s.DrawPos, map, "*off to the milking*", 3f);
            }
            Thing at = Near(presses, hands[0].Position, MilkingReach);
            MoteMaker.ThrowText(at.DrawPos, map, "*the milking hour*", 5f);
            Messages.Message("Five o'clock in the morning in the drowned dairy, and it is the milking hour: the pails rattle on their hooks, the separator handle turns by itself, and the cool slate shelves fill with pans. " + names.ToCommaList(true) + (hands.Count == 1 ? " was" : " were") + " given a cup of milk still warm from the pail, the way the dairymaid gave one to whoever was up early enough, and a cheese came down off the shelf by the press for the occasion: " + Whose(i) + "'s, made for " + ForWhat(i) + "." + (isNew ? " (" + Known(log) + " of " + Ordinary + " cheeses.)" : "") + (off > 0 ? " And the milkmaid assassin bug went off to the milking, as a milkmaid must, and has stopped hunting." : ""), new LookTargets(at), MessageTypeDefOf.PositiveEvent, false);
        }

        static bool Hunting(Pawn f) { return f != null && !f.Dead && f.Spawned && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent; }

        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Ordinary; i++) if (log == null || !log.cheesesUnwrapped.Contains(Whose(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Ordinary);
        }

        static void Unwrap(Pawn p, Thing press, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.cheesesUnwrapped.Count == 0;
            bool isNew = log != null && !log.cheesesUnwrapped.Contains(Whose(i));
            if (isNew) log.cheesesUnwrapped.Add(Whose(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += UnwrapJoy;
            PitThoughts.Give(p, "OS_PitThought_Unwrapped");
            MoteMaker.ThrowText(press.DrawPos, map, "*ripe to the rind*", 5f);
            Messages.Message(p.LabelShort + " took a cheese down off the slate shelf by the press in the drowned dairy, wrapped in its cloth, and read the paper label: " + Whose(i) + ", for " + ForWhat(i) + ". Made for them and never fetched. " + p.LabelShort + " unwrapped it, and it was perfect, ripe right through to the rind, the best the dairy ever made, and they cut a sliver off for whoever it was meant for, and ate it. Fetched at last." + (first ? " And as the first cheese was unwrapped, every pan of milk on the cool slate shelves turned to cream at once, thick and yellow, as if it had stood the night." : "") + (isNew ? " (" + Known(log) + " of " + Ordinary + " cheeses.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }

        // ---------------------------------------------------------------- the milking stool (round 1599)
        // butchered, the milkmaid assassin bug now and then leaves the stool it kept to (from PitKeepsakes)
        public static void Stool(List<Thing> made)
        {
            if (!Rand.Chance(StoolOdds)) return;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(StoolDef);
            if (td == null) return;
            Thing t = ThingMaker.MakeThing(td, td.MadeFromStuff ? GenStuff.DefaultStuffFor(td) : null);
            made.Add(td.Minifiable ? MinifyUtility.MakeMinified(t) : t);
        }
    }

    // the dairymaid's three-legged stool, from under a milkmaid assassin bug (round 1599); not built, only found. A
    // colonist milking an animal within StoolReach of it milks from it: quicker, and the beast stands calm and lets
    // its milk down (OS_PitOnTheStool), and is "milked from the old stool" once a milking.
    public class Building_PitMilkingStool : Building
    {
        int milkings;
        readonly List<int> seen = new List<int>();

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref milkings, "osMilkingStoolMilkings", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(PitDairy.OnStoolDef);
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    Job job = p.CurJob;
                    if (job == null || job.def != JobDefOf.Milk || p.health == null) continue;
                    if (!p.Position.InHorDistOf(Position, PitDairy.StoolReach)) continue;
                    if (hd != null)
                    {
                        Hediff old = p.health.hediffSet.GetFirstHediffOfDef(hd);
                        if (old != null) p.health.RemoveHediff(old);
                        p.health.AddHediff(hd);
                    }
                    if (seen.Contains(job.loadID)) continue;
                    seen.Add(job.loadID);
                    if (seen.Count > 20) seen.RemoveAt(0);
                    milkings++;
                    PitThoughts.Give(p, "OS_PitThought_MilkingStool");
                    Pawn beast = job.targetA.Thing as Pawn;
                    MoteMaker.ThrowText(beast != null && beast.Spawned ? beast.DrawPos : p.DrawPos, Map, "*steady, steady*", 3f);
                }
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the dairy's milking stool: " + e, 81237770); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            string mine = "Milkings from it: " + milkings;
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }

    // the dairy's cheese dome, given at the last cheese (round 1079); not built, only given
    public class Building_PitHomeCheeseDome : Building
    {
        public const int LunchHour = 13;
        int lastDay = -1, lunches;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeCheeseDomeDay", -1);
            Scribe_Values.Look(ref lunches, "osHomeCheeseDomeLunches", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != LunchHour) return;
                lastDay = day;
                lunches++;
                MoteMaker.ThrowText(DrawPos, Map, "*ripe to the rind*", 4f);
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                PitLog log = PitLog.Get;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    bool crew = log != null && log.dairyCrew.Contains(p.LabelShort);
                    PitThoughts.Give(p, "OS_PitThought_CheeseDome", crew ? 1 : 0);
                }
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the dairy's cheese dome: " + e, 81237039); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Lunchtimes it has been lifted: " + lunches + (log != null ? "\nThe dairy's crew: " + log.dairyCrew.Count : "");
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
