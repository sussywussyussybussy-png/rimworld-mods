// DISHES THAT GLOW (round 614). The cesspit's creatures that make their own light keep it for a while after they are
// cooked: every imagined dish of one (PitImagine's dish maker, MakeOne) is given a small glow in the creature's own
// colour, so a plate of firefly squid lights the table it is set on. Whoever eats one is glad of it (+3, PitFeast.Ate),
// and the impresario counts a plate that glows as theatre (Reviewers.Judge).
//
// A LANTERN SUPPER (round 615, Supper, from the sushi bar's review). After dark, if no lamp is lit in the bar's room
// (nothing that glows but the dishes) and there are three or more glowing dishes within the bar's reach, a diner eats
// by no light but the dishes' own: half a star better, and they remember it (+4). The impresario takes another half
// star for it. Put the lights out and stock the counter with firefly squid.
//
// THE LIGHT-EATER'S DISH (round 616). The light-eater drinks light, and its dishes go on doing it: one in the bar's
// reach puts a lantern supper out (no supper while it is there). Whoever eats one has eyes as black as the slug's
// for a day (hediff OS_PitLightEaten): darkness does not slow them and does not trouble them (patched: the glow stat
// part and the dark thought ignore them). The impresario thinks a plate nobody can see is the most daring thing a
// kitchen ever sent out (+1). At night on a cesspit layer, the hunters on sight cannot see them (round 617, Unseen).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitGlow
    {
        // the colour of a creature's own light, or null if it makes none (PitLiveLight, round 1155)
        public static ColorInt? LightOf(string defName)
        {
            ColorInt c;
            if (defName != null && Lights.TryGetValue(defName, out c)) return c;
            return null;
        }

        // creature -> the colour of its light (r, g, b)
        static readonly Dictionary<string, ColorInt> Lights = new Dictionary<string, ColorInt>
        {
            { "Fish_Pit_Lumenfish", new ColorInt(170, 230, 255, 0) },
            { "Fish_Pit_EmberGoby", new ColorInt(255, 140, 60, 0) },
            { "Fish_Pit_Drifter", new ColorInt(200, 200, 255, 0) },
            { "Fish_Pit_LampJaw", new ColorInt(255, 220, 110, 0) },        // its little lamp (round 1133)
            { "Fish_Pit_AuroraLongneck", new ColorInt(110, 255, 170, 0) },
            { "Fish_Pit_MirrorStar", new ColorInt(230, 240, 255, 0) },      // a mirror urchin (redesign 57)
            { "Fish_Pit_FrostKrill", new ColorInt(160, 220, 255, 0) },
            { "Fish_Pit_LanternJelly", new ColorInt(255, 200, 120, 0) },      // round 1155: its lantern
            { "Fish_Pit_Sunsucker", new ColorInt(255, 196, 90, 0) },         // round 1158: the sun it drank
            { "Fish_Pit_LamplighterOctopus", new ColorInt(255, 214, 140, 0) },     // round 1155: the lamps it carries
            { "Fish_Pit_AuroraStar", new ColorInt(120, 255, 190, 0) },
            { "Fish_Pit_CinderCrab", new ColorInt(255, 120, 50, 0) },      // a cinder pistol shrimp (redesign 54, redraw 584)
            { "Fish_Pit_LavaNewt", new ColorInt(255, 110, 40, 0) },
            { "Fish_Pit_SulphurBell", new ColorInt(240, 230, 110, 0) },     // a sulphur lantern squid (redesign 55, redraw 584)
            { "Fish_Pit_VeilJelly", new ColorInt(190, 150, 255, 0) },       // a veil gossamer worm (redesign 59)
            { "Fish_Pit_CloakSquid", new ColorInt(150, 120, 255, 0) },      // a cloak spectral bat: the curtain's light on it (redesign 59)
            { "Fish_Pit_CometCrab", new ColorInt(200, 230, 255, 0) },
            { "Fish_Pit_AuroraOrca", new ColorInt(110, 255, 180, 0) },
            { "Fish_Pit_EmberIsopod", new ColorInt(255, 130, 60, 0) },
            { "Fish_Pit_MagmaWyrm", new ColorInt(255, 100, 30, 0) },       // a magma giant centipede (redesign 54)
            { "Fish_Pit_ChainSiphon", new ColorInt(170, 140, 255, 0) },
            { "Fish_Pit_DeepAngler", new ColorInt(150, 255, 220, 0) },
            { "Fish_Pit_SeaAngel", new ColorInt(200, 220, 255, 0) },
            { "Fish_Pit_RainJelly", new ColorInt(160, 200, 255, 0) },     // the rain pitohui (redesign 70): the blue sheen on its feathers
            { "Fish_Pit_Hatchetfish", new ColorInt(140, 200, 255, 0) },
            { "Fish_Pit_Dragonfish", new ColorInt(255, 90, 90, 0) },
            { "Fish_Pit_Cookiecutter", new ColorInt(120, 230, 200, 0) },
            { "Fish_Pit_FireflySquid", new ColorInt(110, 180, 255, 0) },
            { "Fish_Pit_Lanternfish", new ColorInt(140, 220, 255, 0) },
            { "Fish_Pit_Loosejaw", new ColorInt(255, 80, 80, 0) },
            { "Fish_Pit_CrystalJelly", new ColorInt(140, 255, 220, 0) },
            { "Fish_Pit_MeteorSnail", new ColorInt(255, 200, 120, 0) },
            { "Fish_Pit_Earthshine", new ColorInt(140, 200, 255, 0) },
            { "Fish_Pit_Jewelfish", new ColorInt(170, 230, 90, 0) },      // a jewel treehopper since redesign 74: its green-gold helmet
            { "Fish_Pit_GoldenManta", new ColorInt(255, 220, 120, 0) },
            { "Fish_Pit_LanternWhaleShark", new ColorInt(255, 220, 140, 0) },
            { "Fish_Pit_WishingStar", new ColorInt(255, 240, 170, 0) },   // the wishing tanuki's coal-glow (redesign 89)
            { "Fish_Pit_CenserJelly", new ColorInt(255, 110, 60, 0) },
        };

        public const float Radius = 2.5f;

        public static bool Glows(ThingDef fish) { return fish != null && Lights.ContainsKey(fish.defName); }

        // called while an imagined dish's def is being made, before the game resolves it
        // the light-eater has been an aye-aye since redesign 74 (9 Dec); it still drinks the light, and its dish does too
        public const string LightEater = "Fish_Pit_Lighteater", Eaten = "OS_PitLightEaten";

        public static bool Dark(ThingDef dish)
        {
            ThingDef c = null;
            try { c = PitFeast.CreatureOf(dish); } catch (Exception) { }
            return c != null && c.defName == LightEater;
        }

        public static void Light(ThingDef dish, ThingDef fish)
        {
            if (dish != null && fish != null && fish.defName == LightEater)
                dish.description = (dish.description ?? "") + "\n\nIt drinks the light around it, the way the aye-aye does: a plate of it in the bar's reach puts out a supper lit by glowing dishes. Whoever eats it sees in the dark for a day.";
            ColorInt c;
            if (dish == null || fish == null || !Lights.TryGetValue(fish.defName, out c)) return;
            if (dish.comps == null) dish.comps = new List<CompProperties>();
            dish.comps.Add(new CompProperties_Glower { glowRadius = Radius, glowColor = c });
            dish.description = (dish.description ?? "") + "\n\nIt glows on the plate, in the " + fish.label + "'s own light, for as long as it lasts.";
        }

        public static bool Lit(ThingDef dish)
        {
            ThingDef c = null;
            try { c = PitFeast.CreatureOf(dish); } catch (Exception) { }
            return Glows(c);
        }

        public const int SupperDishes = 3;

        public static float Supper(Building_SushiBar bar, Pawn diner, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            Map map = bar.Map;
            int h = GenLocalDate.HourOfDay(map);
            if (h >= 5 && h < 19) return 0f;
            Room room = null;
            try { room = bar.BarRoom(); } catch (Exception) { }
            if (room == null || room.PsychologicallyOutdoors) return 0f;
            foreach (Thing t in room.ContainedAndAdjacentThings)
            {
                ThingWithComps tw = t as ThingWithComps;
                if (tw == null || Lit(t.def)) continue;
                CompGlower g = tw.GetComp<CompGlower>();
                if (g != null && g.Glows) return 0f;          // a lamp is lit: not a lantern supper
            }
            int n = 0;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(bar.Position, Building_SushiBar.StockRadius, true))
            {
                if (!c.InBounds(map)) continue;
                List<Thing> here = c.GetThingList(map);
                for (int i = 0; i < here.Count; i++)
                {
                    if (Dark(here[i].def)) return 0f;          // the light-eater's dish drinks it all (round 616)
                    if (Lit(here[i].def)) n++;
                }
            }
            if (n < SupperDishes) return 0f;
            why += ", by no light but the glowing dishes' own";
            if (diner != null) PitThoughts.Give(diner, "OS_PitThought_LanternSupper");
            float s = 0.5f;
            if (Reviewers.Impresario(diner)) { s += 0.5f; why += " (the impresario stood up and applauded the lighting)"; }
            return s;
        }

        public static void Ate(Pawn p, Thing eaten)
        {
            if (p != null && eaten != null && Lit(eaten.def)) PitThoughts.Give(p, "OS_PitThought_GlowDish");
            if (p != null && eaten != null && Dark(eaten.def) && p.health != null)
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(Eaten);
                if (h != null)
                {
                    Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                    if (had != null) p.health.RemoveHediff(had);
                    p.health.AddHediff(h);
                    if (p.Spawned) Messages.Message(p.LabelShort + "'s eyes have gone black as the light-eater's. For a day the dark is nothing to them.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                }
            }
        }

        // ---------------------------------------------------------------- patches: the light-eater's eyes
        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                MethodInfo glow = AccessTools.Method(typeof(StatPart_Glow), "ActiveFor");
                if (glow != null) h.Patch(glow, null, new HarmonyMethod(typeof(PitGlow), "Glow_Post"));
                else notes.Add("the light-eater's eyes: the glow stat part was not found, so darkness still slows them");
                MethodInfo dark = AccessTools.Method(typeof(ThoughtWorker_Dark), "CurrentStateInternal");
                if (dark != null) h.Patch(dark, null, new HarmonyMethod(typeof(PitGlow), "Dark_Post"));
                else notes.Add("the light-eater's eyes: the dark thought was not found, so darkness still troubles them");
            }
            catch (Exception e) { notes.Add("the light-eater's eyes: NOT made: " + e.Message); }
        }

        static HediffDef eatenDef;
        static bool SeesInDark(Pawn p)
        {
            if (p == null || p.health == null) return false;
            if (eatenDef == null) eatenDef = DefDatabase<HediffDef>.GetNamedSilentFail(Eaten);
            return eatenDef != null && p.health.hediffSet.HasHediff(eatenDef) || PitLeviathanDishes.ThiefsEyes(p);      // or the thief's eyes (black broth)
        }

        // the light-eater's eyes at night: a hunter on sight does not see the diver (PitHunt.Watch, round 617)
        public static bool Unseen(Pawn d, Pawn hunter, Map map)
        {
            if (!SeesInDark(d)) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem != null && !mem.toldDark)
            {
                mem.toldDark = true;
                Messages.Message(d.LabelShort + " goes past the " + hunter.LabelNoCount + " in the dark with eyes as black as the water, and it never sees them.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
            }
            return true;
        }

        static void Glow_Post(Thing __0, ref bool __result) { if (__result && SeesInDark(__0 as Pawn)) __result = false; }
        static void Dark_Post(Pawn __0, ref ThoughtState __result) { if (__result.Active && (SeesInDark(__0) || BogeyTooth(__0))) __result = ThoughtState.Inactive; }

        // round 1324: a bogey shark's tooth in the room (under the pillow, on the sill): whoever is in there is not
        // afraid of the dark, because the thing that lived in the dark is dead and here is its tooth to prove it
        public const string BogeyToothDef = "OS_PitBogeyTooth";
        static ThingDef toothDef;
        static bool BogeyTooth(Pawn p)
        {
            if (p == null || p.Map == null) return false;
            if (toothDef == null) toothDef = DefDatabase<ThingDef>.GetNamedSilentFail(BogeyToothDef);
            if (toothDef == null) return false;
            List<Thing> teeth = p.Map.listerThings.ThingsOfDef(toothDef);
            if (teeth.Count == 0) return false;
            Room room = p.GetRoom();
            if (room == null || room.PsychologicallyOutdoors) return false;
            for (int i = 0; i < teeth.Count; i++)
                if (teeth[i].Spawned && teeth[i].GetRoom() == room) return true;
            return false;
        }
    }

    // ------------------------------------------------------------------ squinting by day (round 1304)
    // With the light-eater's eyes, the full surface sun is too much: out under the open sky in bright daylight they
    // squint (OS_PitSquinting, sight -25% for a few seconds at a time, renewed while they stay in it, -3), and back down
    // in the cesspit they are glad of the dark (+3, ThoughtWorker_DarkBelow).
    public class HediffComp_Squint : HediffComp
    {
        public const string Squinting = "OS_PitSquinting";
        public const float Bright = 0.7f;

        public override void CompPostTick(ref float severityAdjustment)
        {
            base.CompPostTick(ref severityAdjustment);
            Pawn p = Pawn;
            if (p == null || !p.Spawned || !p.IsHashIntervalTick(250) || !p.Awake()) return;
            try
            {
                Map map = p.Map;
                if (CesspitLayers.DepthOf(map) >= 1 || p.Position.Roofed(map)) return;
                if (map.glowGrid.GroundGlowAt(p.Position, false, false) < Bright) return;
                HediffDef sq = DefDatabase<HediffDef>.GetNamedSilentFail(Squinting);
                if (sq == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(sq);
                if (had == null) p.health.AddHediff(sq);
                else
                {
                    HediffComp_Disappears gone = had.TryGetComp<HediffComp_Disappears>();
                    if (gone != null) gone.ticksToDisappear = 500;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] squinting by day: " + e, 81224520); }
        }
    }

    public class HediffCompProperties_Squint : HediffCompProperties
    {
        public HediffCompProperties_Squint() { compClass = typeof(HediffComp_Squint); }
    }

    public class ThoughtWorker_DarkBelow : ThoughtWorker
    {
        protected override ThoughtState CurrentStateInternal(Pawn p)
        {
            if (p == null || !p.Spawned || p.health == null) return ThoughtState.Inactive;
            HediffDef eyes = DefDatabase<HediffDef>.GetNamedSilentFail(PitGlow.Eaten);
            if (eyes == null || !p.health.hediffSet.HasHediff(eyes)) return ThoughtState.Inactive;
            return CesspitLayers.DepthOf(p.Map) >= 1 ? ThoughtState.ActiveDefault : ThoughtState.Inactive;
        }
    }
}
