// SPECIES EVENTS, XLVII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first forty-six sets (PitSpeciesEvents.cs, II to XLVI): rare, seen at most once a dive, and only
// while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. Two are for
// the glowing curtain, two for the pearl beds, two for the unbottom and one for the brine lake.
//
//  - THE BURGLAR ALARM (the atolla, by night): an atolla within six cells of a diver, one check in six: something small
//    takes hold of it, and it throws a wheel of blue light round and round its rim, as bright as it can, and out of the
//    dark something much bigger comes for whatever was holding it, and it is let go; the diver has seen a jelly call
//    for help (Intellectual, AlarmXp). A message.
//  - THE CAST CLOAK (the cloak squid, by night): a cloak squid within five cells of a diver, one check in six: it pulls
//    its arms in under the web between them and turns the whole cloak inside out over its head, black side out, and
//    when it has gone the diver finds the old skin of the web it has shed, fine as silk (Cloth, CloakCloth). A message.
//  - THE HELD BREATH (the coffinfish, by day): a coffinfish within four cells of a diver, one check in six: it fills its
//    gill chambers until it is round as a ball and holds them, and the diver holds theirs with it, and it goes on
//    holding its breath long after they have had to let theirs go (OS_PitThought_HeldBreath, +2, a day). A message.
//  - THE ROUND BITE (the cookiecutter, by day): a cookiecutter within three cells of a diver, one check in eight: it
//    fastens its lips to them, spins, and takes out a plug as round as a coin, through the suit and a little of what is
//    under it (a cut of BiteDamage; OS_PitThought_BittenRound, -2, a day). A message.
//  - THE OLD MONEY (the cowrie, by night): a cowrie within five cells of a diver, one check in six: it draws its mantle
//    back off its shell to move, and the diver finds beside it a shell of its own kind that is empty, polished like a
//    pebble in a pocket, the kind that was money once (Silver, CowrieSilver). A message.
//  - THE SQUADRON (the eagle ray, by day): an eagle ray within eight cells of a diver, one check in eight: it is one of a
//    whole squadron, and they come over the diver in formation, wingtip to wingtip, beating as one, and are gone
//    (OS_PitThought_RaySquadron, +3, a day). A message.
//  - THE GLASS HEART (the snailfish, by day): a snailfish within four cells of a diver, one check in six: it rests on the
//    diver's glove, so clear that they can see its heart beating through it and the blood going round, and they learn
//    how a heart is made (Medicine, HeartXp). A message.
//
// ErrorOnce 81241508 (81241509 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXLVII
    {
        public const string Atolla = "Fish_Pit_Atolla", Cloak = "Fish_Pit_CloakSquid", Coffin = "Fish_Pit_Coffinfish",
            Cookie = "Fish_Pit_Cookiecutter", Cowrie = "Fish_Pit_Cowrie", Eagle = "Fish_Pit_EagleRay", Snail = "Fish_Pit_Snailfish";
        public const string BreathThought = "OS_PitThought_HeldBreath", BittenThought = "OS_PitThought_BittenRound", SquadronThought = "OS_PitThought_RaySquadron";
        public const float AlarmXp = 220f, HeartXp = 220f;
        public const int CloakCloth = 6, CowrieSilver = 10, BiteDamage = 4;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 2100; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn atolla = null, cloak = null, coffin = null, cookie = null, cowrie = null, eagle = null, snail = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Atolla) { if (atolla == null || Nearest(divers, f) < Nearest(divers, atolla)) atolla = f; }
                else if (d == Cloak) { if (cloak == null || Nearest(divers, f) < Nearest(divers, cloak)) cloak = f; }
                else if (d == Coffin) { if (coffin == null || Nearest(divers, f) < Nearest(divers, coffin)) coffin = f; }
                else if (d == Cookie) { if (cookie == null || Nearest(divers, f) < Nearest(divers, cookie)) cookie = f; }
                else if (d == Cowrie) { if (cowrie == null || Nearest(divers, f) < Nearest(divers, cowrie)) cowrie = f; }
                else if (d == Eagle) { if (eagle == null || Nearest(divers, f) < Nearest(divers, eagle)) eagle = f; }
                else if (d == Snail) { if (snail == null || Nearest(divers, f) < Nearest(divers, snail)) snail = f; }
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (atolla != null && !day) BurglarAlarm(map, atolla, divers);
                if (cloak != null && !day) CastCloak(map, cloak, divers);
                if (coffin != null && day) HeldBreath(map, coffin, divers);
                if (cookie != null && day) RoundBite(map, cookie, divers);
                if (cowrie != null && !day) OldMoney(map, cowrie, divers);
                if (eagle != null && day) Squadron(map, eagle, divers);
                if (snail != null && day) GlassHeart(map, snail, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XLVII): " + e, 81241508); }
        }

        static bool Wild(FishPawn f) { return f != null && !f.Dead && f.Spawned && f.Fish != null && f.Faction == null; }

        static bool Able(Pawn p) { return p != null && p.Spawned && !p.Dead && !p.Downed && p.RaceProps.Humanlike; }

        static float Nearest(List<Pawn> divers, Thing t)
        {
            float best = 9999f;
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i])) best = Mathf.Min(best, (divers[i].Position - t.Position).LengthHorizontal);
            return best;
        }

        static Pawn Near(List<Pawn> divers, IntVec3 c, float r)
        {
            Pawn best = null; float bd = r + 1f;
            for (int i = 0; i < divers.Count; i++)
            {
                if (!Able(divers[i])) continue;
                float dd = (divers[i].Position - c).LengthHorizontal;
                if (dd <= r && dd < bd) { best = divers[i]; bd = dd; }
            }
            return best;
        }

        static void Remember(Pawn p, string def)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        static void Give(Map map, IntVec3 at, string def, int n)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            if (d == null || n <= 0) return;
            while (n > 0)
            {
                Thing t = ThingMaker.MakeThing(d);
                t.stackCount = Mathf.Min(n, d.stackLimit);
                n -= t.stackCount;
                GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
            }
        }

        static void Learn(Pawn p, float xp)
        {
            if (p.skills != null) p.skills.Learn(SkillDefOf.Intellectual, xp, true);
        }

        // ---- the burglar alarm
        static void BurglarAlarm(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("atolla")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("atolla");
            Learn(who, AlarmXp);
            FleckMaker.ThrowLightningGlow(f.DrawPos, map, 2.2f);
            MoteMaker.ThrowText(f.DrawPos, map, "*a wheel of light*", new Color(0.4f, 0.6f, 1f), 3.5f);
            Messages.Message("Something small took hold of an atolla in the dark near " + who.LabelShort + ", and the jelly threw a wheel of blue light round and round its rim, as bright as it could, over and over; and out of the dark something much bigger came for whatever was holding it, and the atolla was let go. It had called for help, and help had come, and had been hungry. " + who.LabelShort + " has learned something from it.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the cast cloak
        static void CastCloak(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("cloak")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("cloak");
            Give(map, f.Position, "Cloth", CloakCloth);
            MoteMaker.ThrowText(f.DrawPos, map, "*inside out*", new Color(0.6f, 0.4f, 0.5f), 3.5f);
            Messages.Message("A cloak squid near " + who.LabelShort + " pulled its arms in under the web between them and turned the whole of it inside out over its head, black side out, and was gone into the dark like a dropped umbrella. Where it had been, the old skin of its web was drifting down, shed, as fine as silk. " + who.LabelShort + " gathers it up.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the held breath
        static void HeldBreath(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("coffin")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("coffin");
            Remember(who, BreathThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*puff*", new Color(1f, 0.6f, 0.5f), 3.5f);
            Messages.Message("A coffinfish sitting on the brine near " + who.LabelShort + " filled its gill chambers until it was as round as a ball, and held them, and " + who.LabelShort + " held their own breath with it to see; and it went on holding long after they had had to let theirs go, its little eyes on them the whole time, and then let its out all at once and walked off on its fins.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the round bite
        static void RoundBite(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("cookie")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("cookie");
            who.TakeDamage(new DamageInfo(DamageDefOf.Cut, BiteDamage, 0f, -1f, f));
            Remember(who, BittenThought);
            MoteMaker.ThrowText(who.DrawPos, map, "*a round bite*", new Color(1f, 0.4f, 0.4f), 3.5f);
            Messages.Message("A cookiecutter shark no longer than a hand fastened its lips to " + who.LabelShort + ", spun on itself once, and was gone, and there is a hole in their suit as round as a coin, and in a little of what was under it. It is a very neat hole.",
                new LookTargets(who), MessageTypeDefOf.NegativeEvent, false);
        }

        // ---- the old money
        static void OldMoney(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("cowrie")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("cowrie");
            Give(map, f.Position, "Silver", CowrieSilver);
            MoteMaker.ThrowText(f.DrawPos, map, "*a polished shell*", new Color(0.95f, 0.85f, 0.7f), 3.5f);
            Messages.Message("A cowrie drew its mantle back off its shell to move, and the shell under it shone like a pebble kept in a pocket; and beside it in the sand " + who.LabelShort + " found another of its kind, empty, just as polished, the kind of shell that was money once, in a lot of places. Somebody will still take it as money.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the squadron
        static void Squadron(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("eagle")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("eagle");
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i]) && divers[i].Position.InHorDistOf(f.Position, 12f)) Remember(divers[i], SquadronThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*a squadron*", new Color(0.7f, 0.85f, 1f), 3.5f);
            Messages.Message("An eagle ray came over " + who.LabelShort + ", and it was one of a whole squadron of them, dozens, flying in formation wingtip to wingtip and beating as one, their spotted backs all turning together, and the shadow of them went over everyone near and was gone over the pearl beds.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the glass heart
        static void GlassHeart(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("snail")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("snail");
            if (who.skills != null) who.skills.Learn(SkillDefOf.Medicine, HeartXp, true);
            MoteMaker.ThrowText(f.DrawPos, map, "*ba-dum*", new Color(1f, 0.75f, 0.8f), 3.5f);
            Messages.Message("A snailfish came and rested on " + who.LabelShort + "'s glove, soft as jelly and so clear that they could see its heart beating through it, and the blood going round from it and back, every little vessel. They kept very still and watched it for a long time, and they know better now how a heart is made.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
