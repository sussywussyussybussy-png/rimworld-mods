// SPECIES EVENTS, XII (13 Dec). More things that happen in the cesspit because of one kind of creature and no other, the
// same way as the first eleven sets (PitSpeciesEvents.cs, II to XI): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These four had no
// ways of their own before.
//
//  - THE DUSK DANCE (the mandarinfish, the prism caves): two mandarinfish within six cells of each other and a diver
//    within six, one check in ten: the pair rise together off the crystal, belly to belly, blue and orange swirling,
//    and let go their spawn at the top of the rise. The diver draws it after (Artistic +DanceXp). A message.
//  - THE SPINE (the chimaera, the bone choir): a chimaera within three cells of a diver, one check in eight: it turns,
//    and the venomous spine at the front of its back fin pricks the diver (SpineDamage, a stab) and its venom goes in
//    (SpineVenom of toxic buildup). They remember it (OS_PitThought_ChimaeraSpine, -2, a day). A message.
//  - THE PEARL (the pearlfish, the pearl beds): a pearlfish within four cells of a diver, one check in ten: the diver
//    opens a dead clam it came out of and finds one of its kind that went in and never came out, coated over in
//    mother-of-pearl, whole, a fish in a pearl; it sells (PearlSilverMin to PearlSilverMax silver at the diver's feet).
//    A message.
//  - THE VANISHING (the lookdown, the mirror floor): a lookdown within five cells of a diver, one check in ten: it
//    turns edge-on to the diver's lamp and is gone, a fish there and then not, and turns back and is there again. The
//    diver remembers it (OS_PitThought_LookdownVanish, +2, half a day). A message.
//
// ErrorOnce 81241245 (81241246 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXII
    {
        public const string Mandarin = "Fish_Pit_Mandarinfish", Chimaera = "Fish_Pit_Chimaera", Pearl = "Fish_Pit_Pearlfish", Lookdown = "Fish_Pit_Lookdown";
        public const string SpineThought = "OS_PitThought_ChimaeraSpine", VanishThought = "OS_PitThought_LookdownVanish";
        public const float DanceXp = 200f, SpineDamage = 2f, SpineVenom = 0.06f;
        public const int PearlSilverMin = 8, PearlSilverMax = 15;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1300; return; }       // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn chim = null, pearl = null, look = null; List<FishPawn> mandarins = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Chimaera) { if (chim == null || Nearest(divers, f) < Nearest(divers, chim)) chim = f; }
                else if (d == Pearl) { if (pearl == null || Nearest(divers, f) < Nearest(divers, pearl)) pearl = f; }
                else if (d == Lookdown) { if (look == null || Nearest(divers, f) < Nearest(divers, look)) look = f; }
                else if (d == Mandarin) { if (mandarins == null) mandarins = new List<FishPawn>(); mandarins.Add(f); }
            }
            try
            {
                if (mandarins != null && mandarins.Count >= 2) DuskDance(map, mandarins, divers);
                if (chim != null) Spine(map, chim, divers);
                if (pearl != null) PearlFound(map, pearl, divers);
                if (look != null) Vanish(map, look, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XII): " + e, 81241245); }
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

        // ---- the dusk dance
        static void DuskDance(Map map, List<FishPawn> fish, List<Pawn> divers)
        {
            if (seen.Contains("dance")) return;
            FishPawn a = null;
            for (int i = 0; i < fish.Count && a == null; i++)
                for (int j = 0; j < fish.Count; j++)
                    if (j != i && fish[j].Position.InHorDistOf(fish[i].Position, 6f)) { a = fish[i]; break; }
            if (a == null) return;
            Pawn who = Near(divers, a.Position, 6f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("dance");
            if (who.skills != null)
            {
                SkillRecord sk = who.skills.GetSkill(SkillDefOf.Artistic);
                if (sk != null && !sk.TotallyDisabled) sk.Learn(DanceXp, true);
            }
            MoteMaker.ThrowText(a.DrawPos, map, "*blue and orange, rising*", new Color(1f, 0.6f, 0.3f), 3.5f);
            Messages.Message("Two mandarinfish came up off the prism caves' crystal in front of " + who.LabelShort + ", no bigger than a thumb each and painted all over in swirls of electric blue and orange like a dragon on a plate, and rose together, belly to belly, slowly, the female resting on the male's fin, up and up until at the top of the rise they let go a little cloud of spawn and parted and dropped back down. " + who.LabelShort + " has been trying to draw the swirls ever since.",
                new LookTargets(a), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the spine
        static void Spine(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("spine")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("spine");
            who.TakeDamage(new DamageInfo(DamageDefOf.Stab, SpineDamage, 0f, -1f, f));
            HealthUtility.AdjustSeverity(who, HediffDefOf.ToxicBuildup, SpineVenom);
            Remember(who, SpineThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*a spine*", new Color(0.7f, 1f, 0.7f), 3.5f);
            Messages.Message("A chimaera came gliding over the bone choir's sand at " + who.LabelShort + ", pale as a ghost, with great green eyes like a rabbit's and a tail like a whip, and turned away from them at the last, and as it turned the spine at the front of its back fin went into " + who.LabelShort + "'s hand. It is venomous. The hand has been throbbing since.",
                new LookTargets(who), MessageTypeDefOf.NegativeEvent, false);
        }

        // ---- the pearl
        static void PearlFound(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("pearl")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("pearl");
            Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
            silver.stackCount = Rand.RangeInclusive(PearlSilverMin, PearlSilverMax);
            GenPlace.TryPlaceThing(silver, who.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(f.DrawPos, map, "*a fish in a pearl*", new Color(0.95f, 0.92f, 1f), 3.5f);
            Messages.Message("A pearlfish slid out of a dead clam in the pearl beds past " + who.LabelShort + ", thin and clear as glass, and " + who.LabelShort + " looked in after it. Inside, stuck to the shell, was another one that had gone in once and never come out, and the clam had coated it over in mother-of-pearl, fins and all: a little fish in a pearl. Somebody will pay for that.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the vanishing
        static void Vanish(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("vanish")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("vanish");
            Remember(who, VanishThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*gone*", new Color(0.9f, 0.95f, 1f), 3.5f);
            Messages.Message("A lookdown hung over the mirror floor in " + who.LabelShort + "'s lamp, a thin silver fish shaped like a lozenge with a high sad forehead, looking down its nose; and then it turned edge-on to the light and was gone, not swum off but gone, nothing there, and turned back and was there again. Its skin throws the light back the way the water does. " + who.LabelShort + " watched it do it four more times.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
