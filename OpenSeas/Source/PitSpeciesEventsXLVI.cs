// SPECIES EVENTS, XLVI (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first forty-five sets (PitSpeciesEvents.cs, II to XLV): rare, seen at most once a dive, and only
// while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. Three are for
// the amber trench, two for the brinicle field, one for the fallen stars and one for wherever the orthocone swims.
//
//  - THE ROUND MOUTH (the anomalocaris, by day): an anomalocaris within four cells of a diver, one check in six: it
//    catches a shrimp in its two spiked arms and folds them in to the ring of plates that is its mouth, and the mouth
//    cannot crack it, and after a while it lets the shrimp go; the diver has watched the first hunter that ever was,
//    and how little it had to hunt with (Intellectual, MouthXp). A message.
//  - THE RISING SHELL (the orthocone): an orthocone within six cells of a diver, one check in eight: it pumps the water
//    out of the chambers of its shell and rises straight up out of the silt like a mast being stepped, and the silt it
//    lifts uncovers the fossil of one of its own kind, the same straight shell, turned to stone (OS_PitFossil). A
//    message.
//  - THE IRON MOULT (the ironclaw scorpion, by night): an ironclaw scorpion within five cells of a diver, one check in
//    six: the diver finds what they took for a second scorpion lying still beside it, and it is its old skin, every
//    plate and claw and joint, split down the back where it climbed out, and as hard as iron (Steel, MoultSteel). A
//    message.
//  - THE SCENT OF BLOOD (the liopleurodon, by night): a liopleurodon within twelve cells of a diver who is hurt, one
//    check in six: it lifts its long head and turns it, slowly, nostrils working, until it is pointing straight at
//    them, and holds it there; it smelled them from across the trench (OS_PitThought_Scented, -3, a day). A message.
//  - THE SALT SHAPE (the frost ray, by day): a frost ray within four cells of a diver, one check in six: it lifts off
//    the salt it was lying invisible on and glides away, and leaves its own exact outline behind in clean white salt,
//    which the diver scrapes up (OS_SeaSalt, ShapeSalt). A message.
//  - THE FROST FLOWERS (the rime serpent, by night): a rime serpent within five cells of a diver, one check in six: it
//    winds itself round a brinicle and holds there, so cold that frost flowers open all along the ice where it touches,
//    and when it lets go the diver breaks off the flowered ice (OS_IceBlock, FlowerIce). A message.
//  - THE WORM'S CONSTELLATION (the nebula eel, by night): a nebula eel within eight cells of a diver, one check in
//    eight: it lies down on the dust in a long loose curve, and its lights are the stars of a constellation the diver
//    knows from the sky over home, every one in its place (OS_PitThought_WormStars, +2, a day; Intellectual, StarsXp).
//    A message.
//
// ErrorOnce 81241497 (81241498 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXLVI
    {
        public const string Anomalo = "Fish_Pit_Anomalocaris", Ortho = "Fish_Pit_Orthocone", Ironclaw = "Fish_Pit_IronclawScorpion",
            Lio = "Fish_Pit_Liopleurodon", FrostRay = "Fish_Pit_FrostRay", Rime = "Fish_Pit_RimeSerpent", Nebula = "Fish_Pit_NebulaEel";
        public const string ScentThought = "OS_PitThought_Scented", StarsThought = "OS_PitThought_WormStars",
            FossilDef = "OS_PitFossil", SaltDef = "OS_SeaSalt", IceDef = "OS_IceBlock";
        public const float MouthXp = 250f, StarsXp = 200f;
        public const int MoultSteel = 6, ShapeSalt = 5, FlowerIce = 2;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1900; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn anom = null, ortho = null, iron = null, lio = null, ray = null, rime = null, neb = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Anomalo) { if (anom == null || Nearest(divers, f) < Nearest(divers, anom)) anom = f; }
                else if (d == Ortho) { if (ortho == null || Nearest(divers, f) < Nearest(divers, ortho)) ortho = f; }
                else if (d == Ironclaw) { if (iron == null || Nearest(divers, f) < Nearest(divers, iron)) iron = f; }
                else if (d == Lio) { if (lio == null || Nearest(divers, f) < Nearest(divers, lio)) lio = f; }
                else if (d == FrostRay) { if (ray == null || Nearest(divers, f) < Nearest(divers, ray)) ray = f; }
                else if (d == Rime) { if (rime == null || Nearest(divers, f) < Nearest(divers, rime)) rime = f; }
                else if (d == Nebula) { if (neb == null || Nearest(divers, f) < Nearest(divers, neb)) neb = f; }
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (anom != null && day) RoundMouth(map, anom, divers);
                if (ortho != null) RisingShell(map, ortho, divers);
                if (iron != null && !day) IronMoult(map, iron, divers);
                if (lio != null && !day) ScentOfBlood(map, lio, divers);
                if (ray != null && day) SaltShape(map, ray, divers);
                if (rime != null && !day) FrostFlowers(map, rime, divers);
                if (neb != null && !day) WormsConstellation(map, neb, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XLVI): " + e, 81241497); }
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

        // ---- the round mouth
        static void RoundMouth(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("anom")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("anom");
            Learn(who, MouthXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*click... click...*", new Color(1f, 0.75f, 0.6f), 3.5f);
            Messages.Message(who.LabelShort + " watched an anomalocaris catch a shrimp in its two spiked arms and fold them in to the ring of plates that is its mouth, and work at it, and work at it, and the mouth could not crack it; after a while it let the shrimp go. The first hunter there ever was, and how little it had to hunt with. " + who.LabelShort + " has learned something from it.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the rising shell
        static void RisingShell(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("ortho")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("ortho");
            FleckMaker.ThrowDustPuffThick(f.DrawPos, map, 2.4f, new Color(0.6f, 0.55f, 0.45f));
            Give(map, f.Position, FossilDef, 1);
            Messages.Message("An orthocone pumped the water out of the chambers of its long straight shell and rose up out of the silt like a mast being stepped, slowly, the whole length of it, and the silt it lifted came down off a stone that is the same straight shell, the same chambers, turned to rock: one of its own kind, from a sea before this one. " + who.LabelShort + " can take it.",
                new LookTargets(f.Position, map), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the iron moult
        static void IronMoult(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("iron")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("iron");
            Give(map, who.Position, "Steel", MoultSteel);
            MoteMaker.ThrowText(f.DrawPos, map, "*an empty skin*", new Color(0.75f, 0.75f, 0.8f), 3.5f);
            Messages.Message(who.LabelShort + " found what they took for a second ironclaw scorpion lying very still beside the first, and it was its old skin: every plate, every claw and joint, every bristle, split down the back where it climbed out, and as hard as iron. The scorpion beside it is soft and pale and very bad-tempered. The skin is worth taking.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the scent of blood
        static void ScentOfBlood(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("lio")) return;
            Pawn who = null; float bd = 13f;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || p.health == null || p.health.hediffSet == null || !p.health.hediffSet.HasNaturallyHealingInjury()) continue;
                float dd = (p.Position - f.Position).LengthHorizontal;
                if (dd <= 12f && dd < bd) { who = p; bd = dd; }
            }
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("lio");
            Remember(who, ScentThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*sniff*", new Color(0.9f, 0.5f, 0.45f), 3.5f);
            Messages.Message("A liopleurodon out in the trench lifted its long head and turned it, slowly, the water pulling in and out of the nostrils on its snout, until it was pointing straight at " + who.LabelShort + ", and held it there. It smelled their wound from across the trench. It has not come yet.",
                new LookTargets(who), MessageTypeDefOf.NegativeEvent, false);
        }

        // ---- the salt shape
        static void SaltShape(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("ray")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("ray");
            Give(map, f.Position, SaltDef, ShapeSalt);
            FleckMaker.ThrowDustPuffThick(f.DrawPos, map, 1.4f, new Color(0.95f, 0.97f, 1f));
            Messages.Message("A frost ray " + who.LabelShort + " had not seen, lying on the salt as if it were part of it, lifted off and glided away, and left its own exact outline behind in clean white salt, wings, tail and all, where it had kept the silt off. " + who.LabelShort + " scrapes it up. It seems a shame.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the frost flowers
        static void FrostFlowers(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("rime")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("rime");
            Give(map, f.Position, IceDef, FlowerIce);
            MoteMaker.ThrowText(f.DrawPos, map, "*crackle*", new Color(0.85f, 0.95f, 1f), 3.5f);
            Messages.Message("A rime serpent wound itself round a brinicle and held there, red eyes half shut, so cold that frost flowers opened all along the ice wherever its coils touched, white and feathered and fine as lace. When it let go and slid away, " + who.LabelShort + " broke off the flowered ice to take back.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the worm's constellation
        static void WormsConstellation(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("neb")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("neb");
            Remember(who, StarsThought);
            Learn(who, StarsXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*the stars*", new Color(0.8f, 0.7f, 1f), 4f);
            Messages.Message("A nebula eel lay down on the dust in a long loose curve and stayed there, and " + who.LabelShort + " saw that its lights were the stars of a constellation they knew from the sky over home, every one of them in its place, the bright one and the faint ones. Then it moved, and they were only lights.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
