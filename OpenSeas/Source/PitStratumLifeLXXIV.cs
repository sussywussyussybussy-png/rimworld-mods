// THE STRATUM'S NEW LIFE, LXXIV (sea-life variety round, 14 Dec). After LXXIII every natural place had five creatures by
// night, but 45 of the strata and the town under them still had four. The first four of them in the list, the drowned
// sky, the beating heart, the drowned hall and the glass garden, each get a fifth, with a use of its own to a diver, the
// same way as LI to LXXIII. They are in the night lists (PitBiomes.cs), so each is only about at night. Every 250 ticks
// on a cesspit layer, from PitHunt. Kept while the layer is (not saved). 41 strata are left with four.
//
//  - THE KITEFIN (the drowned sky, by night): a stout chocolate-brown shark with thick lips, big green eyes and a faint
//    glow in its belly, that holds its broad pectorals out flat like a kite's wings and trails a thread from its tail
//    tied with little bows; it lets a diver who is low (joy under DullBelow) take hold of the thread and flies them
//    round in the pale water like a kite on a summer day (joy +Lift, and any chill warmed off by Warmth), "*flown like
//    a kite*". Once a day to each diver. The first time, a message.
//  - THE VELVET WHALEFISH (the beating heart, by night): a red velvet whalefish, soft and blunt, red as the floor and
//    velvet to the touch, with a huge mouth, a tiny eye, a heart-shaped blush on its flank that beats with the layer;
//    it presses itself against a diver who has lost blood and the layer's beat runs into them (blood loss -Transfuse),
//    "*the heart's blood*". Once a day to each diver. The first time, a message.
//  - THE ARMORHEAD (the drowned hall, by night): a pelagic armorhead, a deep grey-bronze fish whose head is cased in
//    rough bony plates like an old diving helmet, with its eye looking out of a round faceplate; it noses the silt off
//    the tablet at a stone diver's feet and waits while a diver reads the name aloud (Intellectual +Names xp), "*a name
//    read aloud*". Once a day to each diver. The first time, a message.
//  - THE GLASSFISH (the glass garden, by night): a little fish you can see straight through, spine and ribs and a
//    silver gut, that carries glass beads in its mouth from the flowers' cups; it drops them at a diver's feet (pit
//    glass GlassMin-GlassMax), "*a glass seed*". Once a day to each diver. The first time, a message.
//
// ErrorOnce 81241743 (81241744 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXXIV
    {
        public const string Kite = "Fish_Pit_Kitefin", Velvet = "Fish_Pit_VelvetWhalefish", Armor = "Fish_Pit_Armorhead", Glass = "Fish_Pit_Glassfish";
        public const float Reach = 5f, DullBelow = 0.7f, Lift = 0.2f, Warmth = 0.15f, Transfuse = 0.15f, Names = 300f;
        public const int GlassMin = 3, GlassMax = 6;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool kiteTold, velvetTold, armorTold, glassTold;
        static Map last;

        static readonly Color Sky = new Color(0.7f, 0.85f, 1f), Blood = new Color(1f, 0.35f, 0.4f), Bronze = new Color(0.85f, 0.7f, 0.4f), Clear = new Color(0.6f, 0.95f, 0.85f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); kiteTold = velvetTold = armorTold = glassTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                if (!Mine(f.Fish.defName)) continue;
                if (mine == null) mine = new List<FishPawn>();
                mine.Add(f);
            }
            if (mine == null) return;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < mine.Count; i++)
            {
                FishPawn f = mine[i];
                if (!f.Spawned || f.Dead || f.Downed || (f.stances != null && f.stances.stunner != null && f.stances.stunner.Stunned)) continue;
                string d = f.Fish.defName;
                try
                {
                    int at;
                    if (rest.TryGetValue(f.thingIDNumber, out at) && now < at) continue;
                    if (d == Kite) Kite_(f, divers, now, 1);
                    else if (d == Velvet) HeartsBlood(f, divers, now, 2);
                    else if (d == Armor) NameRead(f, divers, now, 3);
                    else if (d == Glass) GlassSeed(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXXIV (" + d + "): " + e, 81241743); }
            }
        }

        static bool Mine(string d) { return d == Kite || d == Velvet || d == Armor || d == Glass; }

        static bool Diver(Pawn p)
        {
            return p != null && !p.Dead && !p.Downed && p.Spawned && p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike && p.health != null;
        }

        static bool Recently(Pawn p, int kind, int now, int within)
        {
            int at;
            return helped.TryGetValue(p.thingIDNumber * 8 + kind, out at) && now - at < within;
        }
        static void Served(Pawn p, int kind, int now) { helped[p.thingIDNumber * 8 + kind] = now; }

        static void Told(ref bool told, string text, Thing at)
        {
            if (told) return;
            told = true;
            Messages.Message(text, new LookTargets(at), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Acted(FishPawn f, Pawn p, int kind, int now, string mote, Color col)
        {
            Served(p, kind, now);
            rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
            MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
        }

        static Pawn Near(FishPawn f, List<Pawn> divers, int kind, int now, int within, Predicate<Pawn> wants)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (Diver(p) && p.Position.InHorDistOf(f.Position, Reach) && !Recently(p, kind, now, within) && (wants == null || wants(p))) return p;
            }
            return null;
        }

        // ---- the kitefin: flown like a kite
        static void Kite_(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.needs != null && q.needs.joy != null && q.needs.joy.CurLevel < DullBelow; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + Lift);
            Hediff chill = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
            if (chill != null) chill.Severity = Mathf.Max(0f, chill.Severity - Warmth);
            Acted(f, p, kind, now, "*flown like a kite*", Sky);
            Told(ref kiteTold, "A stout brown shark with big green eyes came down out of the pale water of the drowned sky holding its fins out flat like a kite's wings, a thread trailing from its tail with little bows tied along it, and it let " + p.LabelShort + " take hold of the thread, and flew them round and round up there in the light like a kite on a summer day, and let them go again a little warmer and a good deal happier.", p);
        }

        // ---- the velvet whalefish: the heart's blood
        static void HeartsBlood(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.BloodLoss) != null; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Hediff loss = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.BloodLoss);
            if (loss == null) { rest[f.thingIDNumber] = now + Idle; return; }
            loss.Severity = Mathf.Max(0f, loss.Severity - Transfuse);
            Acted(f, p, kind, now, "*the heart's blood*", Blood);
            Told(ref velvetTold, "A soft blunt red fish, velvet to the touch, with a huge mouth and a tiny eye and a heart-shaped blush on its side that beat in time with the floor, pressed itself against " + p.LabelShort + ", who had lost blood, and held there through a dozen beats of the layer; and with every beat " + p.LabelShort + " felt it come back into them, warm.", p);
        }

        // ---- the armorhead: a name read aloud
        static void NameRead(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, delegate(Pawn q) { return q.skills != null && q.skills.GetSkill(SkillDefOf.Intellectual) != null && !q.skills.GetSkill(SkillDefOf.Intellectual).TotallyDisabled; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.skills.Learn(SkillDefOf.Intellectual, Names, true);
            Acted(f, p, kind, now, "*a name read aloud*", Bronze);
            Told(ref armorTold, "A deep grey fish with its head cased in bony bronze plates like an old diving helmet, its eye looking out through a round faceplate, came to the foot of one of the stone divers in the drowned hall and nosed the silt off the tablet there, and waited, looking at " + p.LabelShort + ", until they read the name on it aloud. Then it went to the next.", p);
        }

        // ---- the glassfish: a glass seed
        static void GlassSeed(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, PerDay, null);
            ThingDef glass = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitGlass");
            if (p == null || glass == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Thing t = ThingMaker.MakeThing(glass);
            t.stackCount = Rand.RangeInclusive(GlassMin, GlassMax);
            GenPlace.TryPlaceThing(t, p.Position, f.Map, ThingPlaceMode.Near);
            Acted(f, p, kind, now, "*a glass seed*", Clear);
            Told(ref glassTold, "A little fish so clear that " + p.LabelShort + " could see its spine and every rib and its silver gut came out of the glass flowers with something bright in its mouth, and spat it out at their feet and went back for more: beads of glass from the flowers' cups, still faintly lit, like seeds.", p);
        }
    }
}
