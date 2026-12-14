// SPECIES EVENTS, XLVIII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first forty-seven sets (PitSpeciesEvents.cs, II to XLVII): rare, seen at most once a dive, and
// only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. All
// seven are for the natural layers: the kraken's garden, the fossil bed, the leviathan's road, the black maw, the
// twilight shelf, the sulphur springs and the garden.
//
//  - THE GREAT EYE (the colossal squid, by night): a colossal squid within six cells of a diver, one check in six: it
//    turns one eye on them, as big as a dinner plate, and holds it there, lit from inside, and the diver understands
//    that they have been looked at by the biggest eye in the sea (OS_PitThought_TheGreatEye, +2, a day). A message.
//  - THE OLD SHAPE (the cladoselache, by day): a cladoselache within five cells of a diver, one check in six: it noses
//    along a fossil of its own kind in the rock of the fossil bed, the same shape exactly, and the diver sees how little
//    a shark has needed to change (Intellectual, ShapeXp). A message.
//  - THE RIDE (the basking shark, by night): a basking shark within four cells of a diver, one check in six: the diver
//    catches hold of its fin as it goes by, mouth open, and is carried a long way down the leviathan's road and let go
//    (OS_PitThought_SharkRide, +4, a day; joy +RideJoy). A message.
//  - THE TONGUE (the tongue-biter, by day): a tongue-biter within three cells of a diver, one check in eight: it gets in
//    at the neck of the suit and goes for their mouth, and they spit it out, but it was in (OS_PitThought_TongueBitten,
//    -3, a day). A message.
//  - THE FALSE STARS (the lumenfish, by night): a lumenfish within eight cells of a diver, one check in six: a whole
//    school comes round them so close and so many that it is like standing in the night sky above, and every diver near
//    feels it (OS_PitThought_StoodInStars, +2, a day). A message.
//  - THE IRON SHED (the scaly-foot, by night): a scaly-foot within four cells of a diver, one check in six: it sheds the
//    old iron scales off its foot like a knight unbuckling, and they lie there in the sulphur, real iron (Steel,
//    IronScales). A message.
//  - THE FIRST SIGHT (the coral-eye snapper, by day): a coral-eye snapper within ten cells of a diver, one check in six:
//    the diver turns and finds its great gold eye on them, and knows it has been watching them all along, and learns
//    from it to look before they are looked at (Shooting, SightXp). A message.
//
// ErrorOnce 81241525 (81241526 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXLVIII
    {
        public const string Squid = "Fish_Pit_ColossalSquid", Clado = "Fish_Pit_Cladoselache", Basker = "Fish_Pit_BaskingShark",
            Tongue = "Fish_Pit_TongueBiter", Lumen = "Fish_Pit_Lumenfish", Scaly = "Fish_Pit_ScalyFoot", Snapper = "Fish_Pit_CoralEyeSnapper";
        public const string EyeThought = "OS_PitThought_TheGreatEye", RideThought = "OS_PitThought_SharkRide", TongueThought = "OS_PitThought_TongueBitten", StarsThought = "OS_PitThought_StoodInStars";
        public const float ShapeXp = 220f, SightXp = 220f, RideJoy = 0.3f;
        public const int IronScales = 6;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 2300; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn squid = null, clado = null, basker = null, tongue = null, lumen = null, scaly = null, snapper = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Squid) { if (squid == null || Nearest(divers, f) < Nearest(divers, squid)) squid = f; }
                else if (d == Clado) { if (clado == null || Nearest(divers, f) < Nearest(divers, clado)) clado = f; }
                else if (d == Basker) { if (basker == null || Nearest(divers, f) < Nearest(divers, basker)) basker = f; }
                else if (d == Tongue) { if (tongue == null || Nearest(divers, f) < Nearest(divers, tongue)) tongue = f; }
                else if (d == Lumen) { if (lumen == null || Nearest(divers, f) < Nearest(divers, lumen)) lumen = f; }
                else if (d == Scaly) { if (scaly == null || Nearest(divers, f) < Nearest(divers, scaly)) scaly = f; }
                else if (d == Snapper) { if (snapper == null || Nearest(divers, f) < Nearest(divers, snapper)) snapper = f; }
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (squid != null && !day) GreatEye(map, squid, divers);
                if (clado != null && day) OldShape(map, clado, divers);
                if (basker != null && !day) Ride(map, basker, divers);
                if (tongue != null && day) TongueIn(map, tongue, divers);
                if (lumen != null && !day) FalseStars(map, lumen, divers);
                if (scaly != null && !day) IronShed(map, scaly, divers);
                if (snapper != null && day) FirstSight(map, snapper, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XLVIII): " + e, 81241525); }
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

        // ---- the great eye
        static void GreatEye(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("squid")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("squid");
            Remember(who, EyeThought);
            FleckMaker.ThrowLightningGlow(f.DrawPos, map, 1.4f);
            MoteMaker.ThrowText(f.DrawPos, map, "*an eye*", new Color(1f, 0.85f, 0.5f), 3.5f);
            Messages.Message("A colossal squid hanging in the kraken's garden turned one eye on " + who.LabelShort + ", an eye as big as a dinner plate, lit from inside by a light of its own, and held it on them for a long, long time without blinking. They have been looked at by the biggest eye in the sea, and it has seen them. They will think about it for a day.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the old shape
        static void OldShape(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("clado")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("clado");
            Learn(who, ShapeXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*the same shape*", new Color(0.8f, 0.8f, 0.75f), 3.5f);
            Messages.Message("A cladoselache, one of the first of all the sharks, slim and grey with its mouth at the very front, nosed along the rock of the fossil bed near " + who.LabelShort + " and stopped over a fossil of its own kind, and lay there along it: the same shape exactly, fin for fin, one of them alive and one of them four hundred million years in the stone. " + who.LabelShort + " sees how little a shark has ever needed to change, and why.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the ride
        static void Ride(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("basker")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("basker");
            Remember(who, RideThought);
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + RideJoy);
            MoteMaker.ThrowText(who.DrawPos, map, "*whoosh*", new Color(0.8f, 0.9f, 1f), 3.5f);
            Messages.Message("A basking shark as long as a boat came down the leviathan's road with its great white mouth open, eating nothing bigger than shrimp, and " + who.LabelShort + " caught hold of its fin as it went past and was carried along, a long way down the road in the dark, faster than they have ever moved under water, before they let go and it went on without them. They are laughing.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the tongue
        static void TongueIn(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("tongue")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("tongue");
            Remember(who, TongueThought);
            MoteMaker.ThrowText(who.DrawPos, map, "*ptoo!*", new Color(1f, 0.85f, 0.8f), 3.5f);
            Messages.Message("A pale tongue-biter crawled off the black maw's teeth and in at the neck of " + who.LabelShort + "'s suit, and went straight for their mouth, the way it goes for a fish's to eat the tongue and take its place. They spat it out, and it is gone, but it was in their mouth, on their tongue, with all its legs.",
                new LookTargets(who), MessageTypeDefOf.NegativeEvent, false);
        }

        // ---- the false stars
        static void FalseStars(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("lumen")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("lumen");
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i]) && divers[i].Position.InHorDistOf(f.Position, 10f)) Remember(divers[i], StarsThought);
            for (int k = 0; k < 6; k++) MoteMaker.ThrowText(f.DrawPos + new Vector3(Rand.Range(-2f, 2f), 0f, Rand.Range(-2f, 2f)), map, "*", new Color(0.7f, 0.85f, 1f), 2.5f);
            Messages.Message("A school of lumenfish came round " + who.LabelShort + " on the twilight shelf, so close and so many that every way they looked there were little blue lights, near and far, slowly turning; it was like standing in the middle of the night sky, the one up there above the sea that most of them have not seen for a long time.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the iron shed
        static void IronShed(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("scaly")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("scaly");
            Give(map, f.Position, "Steel", IronScales);
            MoteMaker.ThrowText(f.DrawPos, map, "*clink*", new Color(0.7f, 0.7f, 0.75f), 3.5f);
            Messages.Message("A scaly-foot snail came out over the sulphur springs near " + who.LabelShort + " and shed the old scales off its red foot, one by one, like a knight unbuckling, and left them lying in the yellow crust: little plates of real iron, grown out of the springs. " + who.LabelShort + " picks them up; they ring when they knock together.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the first sight
        static void FirstSight(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("snapper")) return;
            Pawn who = Near(divers, f.Position, 10f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("snapper");
            if (who.skills != null) who.skills.Learn(SkillDefOf.Shooting, SightXp, true);
            MoteMaker.ThrowText(f.DrawPos, map, "*it saw you first*", new Color(1f, 0.8f, 0.4f), 3.5f);
            Messages.Message(who.LabelShort + " turned round in the garden and found a coral-red snapper hanging in the water ten paces off with its great gold eye on them, and knew from the stillness of it that it had been watching them all along, since long before they came. They have learned something from it about looking: first, and from far off, and before you are looked at.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
