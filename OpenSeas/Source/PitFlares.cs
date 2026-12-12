// FLARES (round 1189). A diver on a cesspit layer with a flare in their pack (OS_PitFlare, three made at a machining
// table from chemfuel and steel) has a button, "Light a flare": it burns red where they stand for an hour
// (OS_PitFlareLight, a glower of radius 9) and the smaller hunters (body size under 2) keep away from it. On lighting,
// every small wild creature within the light that was hunting stops, is startled a moment, and runs from it; for the
// hour, PitHunt does not let a small hunter within the light turn on anyone. The big ones do not care.
// Kept per map, not saved: a flare lit before a save is put out on load (PitHunt's 250-tick list sweeps strays).
// ErrorOnce 81224430 and 81224431. Not tested in the game. C# 5.
// KEPT OUT OF THE LIGHT (round 1636). The smaller hunters were only turned at the moment a flare was struck; one that
// came into its light later, already hunting, kept on. Now, each 250 ticks while it burns, a small hunter that is
// hunting within a flare's light breaks off, is startled and runs from it, as at the striking. And in the red light a
// lure is only a little lamp (PitLure, InLight): the deep angler cannot lead on a diver standing in a flare's light,
// and a diver in it who comes up to a lamp-jaw or an angler sees the teeth behind the lamp ("*teeth*") and is not
// struck first. The flares now belong to one game: loading another forgets them (a reload used to keep the old
// flares' light working, unseen). ErrorOnce 81237951.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas
{
    public static class PitFlares
    {
        public const string FlareDef = "OS_PitFlare", LightDef = "OS_PitFlareLight";
        public const int Burns = 2500;
        public const float Reach = 9f, SmallUnder = 2f;

        class Lit { public Thing light; public IntVec3 at; public int until; }
        static readonly Dictionary<int, List<Lit>> lit = new Dictionary<int, List<Lit>>();     // map id -> flares burning
        static Game game;                                       // round 1636: the game the flares belong to

        static void Fresh()
        {
            if (Current.Game != game) { game = Current.Game; lit.Clear(); }
        }

        // round 1636: within the light of a flare still burning
        public static bool InLight(IntVec3 c, Map map)
        {
            List<Lit> here;
            if (map == null || !c.IsValid) return false;
            Fresh();
            if (!lit.TryGetValue(map.uniqueID, out here)) return false;
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < here.Count; i++) if (here[i].until > now && here[i].light != null && here[i].light.Spawned && c.InHorDistOf(here[i].at, Reach)) return true;
            return false;
        }

        static Thing Carried(Pawn p)
        {
            if (p.inventory == null) return null;
            foreach (Thing t in p.inventory.innerContainer) if (t.def.defName == FlareDef) return t;
            Thing c = p.carryTracker == null ? null : p.carryTracker.CarriedThing;
            return c != null && c.def.defName == FlareDef ? c : null;
        }

        public static Command Button(Pawn p)
        {
            if (p == null || !p.Spawned || !p.IsColonistPlayerControlled || CesspitLayers.DepthOf(p.Map) < 1) return null;
            if (Carried(p) == null) return null;
            var c = new Command_Action
            {
                defaultLabel = "Light a flare",
                defaultDesc = "Strike a flare and drop it where " + p.LabelShort + " stands. It burns red for about an hour, and the smaller hunters keep out of its light. The big ones do not care. In its red glare a lure is only a little lamp, with teeth behind it.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitFlare", false) ?? BaseContent.BadTex,
                action = delegate
                {
                    try { Light(p); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] lighting a flare: " + e, 81237044); }
                }
            };
            if (p.Downed) c.Disable(p.LabelShort + " cannot reach the flare.");
            return c;
        }

        static void Light(Pawn p)
        {
            Thing f = Carried(p);
            ThingDef ld = DefDatabase<ThingDef>.GetNamedSilentFail(LightDef);
            if (f == null || ld == null || !p.Spawned) return;
            Fresh();
            Map map = p.Map;
            if (f.stackCount > 1) f.SplitOff(1).Destroy(DestroyMode.Vanish);
            else f.Destroy(DestroyMode.Vanish);
            Thing light = GenSpawn.Spawn(ThingMaker.MakeThing(ld), p.Position, map);
            List<Lit> here;
            if (!lit.TryGetValue(map.uniqueID, out here)) { here = new List<Lit>(); lit[map.uniqueID] = here; }
            here.Add(new Lit { light = light, at = p.Position, until = Find.TickManager.TicksGame + Burns });
            FleckMaker.ThrowLightningGlow(p.DrawPos, map, 2f);
            FleckMaker.ThrowHeatGlow(p.Position, map, 1.5f);
            MoteMaker.ThrowText(p.DrawPos, map, "*hiss*", 3f);
            SoundDef hiss = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Pit_FlareHiss");      // heard (round 1197, PitGearAudio.py)
            if (hiss != null) try { hiss.PlayOneShot(new TargetInfo(p.Position, map)); } catch { }
            int n = 0;
            var all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn x = all[i] as FishPawn;
                if (x == null || x.Dead || x.Downed || x.Faction != null || x.BodySize >= SmallUnder || !x.Position.InHorDistOf(p.Position, Reach)) continue;
                if (Scare(x, light, map)) n++;
            }
            if (n > 0) Messages.Message("The flare's light sends " + n + (n == 1 ? " hunter" : " hunters") + " off into the dark.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // startled by the light and off out of it; true if it was hunting
        static bool Scare(FishPawn x, Thing light, Map map)
        {
            bool hunting = x.InMentalState;
            if (hunting) x.mindState.mentalStateHandler.CurState.RecoverFromState();
            if (x.stances != null && x.stances.stunner != null) x.stances.stunner.StunFor(90, null, false, false, false);
            IntVec3 to = CellFinderLoose.GetFleeDest(x, new List<Thing> { light }, 14f);
            if (to.IsValid && to != x.Position) x.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Flee, to, light), JobCondition.InterruptForced);
            if (hunting) MoteMaker.ThrowText(x.DrawPos, map, "*startled*", 3f);
            return hunting;
        }

        // round 1636: a small hunter that comes into the light already hunting breaks off too
        static void Sweep(Map map, Lit l)
        {
            List<Pawn> all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn x = all[i] as FishPawn;
                if (x == null || x.Dead || x.Downed || !x.Spawned || x.Faction != null || !x.InMentalState || x.BodySize >= SmallUnder || !x.Position.InHorDistOf(l.at, Reach)) continue;
                Scare(x, l.light, map);
            }
        }

        // PitHunt: a small hunter within a burning flare's light does not turn on anyone
        public static bool Keeps(FishPawn f, Map map)
        {
            return f != null && map != null && f.BodySize < SmallUnder && InLight(f.Position, map);
        }

        // from PitHunt's 250-tick list: put out flares that have burned down, and any not known (lit before a load)
        public static void Tick(Map map)
        {
            ThingDef ld = DefDatabase<ThingDef>.GetNamedSilentFail(LightDef);
            if (map == null || ld == null) return;
            Fresh();
            List<Lit> here;
            lit.TryGetValue(map.uniqueID, out here);
            int now = Find.TickManager.TicksGame;
            if (here != null)
                for (int i = here.Count - 1; i >= 0; i--)
                {
                    if (here[i].until > now && here[i].light != null && here[i].light.Spawned)
                    {
                        try { Sweep(map, here[i]); }
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] a flare keeping the hunters out: " + e, 81237951); }
                        continue;
                    }
                    if (here[i].light != null && here[i].light.Spawned) here[i].light.Destroy(DestroyMode.Vanish);
                    here.RemoveAt(i);
                }
            List<Thing> on = map.listerThings.ThingsOfDef(ld);
            for (int i = on.Count - 1; i >= 0; i--)
            {
                bool known = false;
                if (here != null) for (int j = 0; j < here.Count && !known; j++) if (here[j].light == on[i]) known = true;
                if (!known) on[i].Destroy(DestroyMode.Vanish);
                else if (Rand.Chance(0.5f)) FleckMaker.ThrowHeatGlow(on[i].Position, map, 0.8f);
            }
        }
    }
}
