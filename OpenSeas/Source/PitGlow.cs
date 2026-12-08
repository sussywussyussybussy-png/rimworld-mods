// DISHES THAT GLOW (round 614). The cesspit's creatures that make their own light keep it for a while after they are
// cooked: every imagined dish of one (PitImagine's dish maker, MakeOne) is given a small glow in the creature's own
// colour, so a plate of firefly squid lights the table it is set on. Whoever eats one is glad of it (+3, PitFeast.Ate),
// and the impresario counts a plate that glows as theatre (Reviewers.Judge). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitGlow
    {
        // creature -> the colour of its light (r, g, b)
        static readonly Dictionary<string, ColorInt> Lights = new Dictionary<string, ColorInt>
        {
            { "Fish_Pit_Lumenfish", new ColorInt(170, 230, 255, 0) },
            { "Fish_Pit_EmberGoby", new ColorInt(255, 140, 60, 0) },
            { "Fish_Pit_Drifter", new ColorInt(200, 200, 255, 0) },
            { "Fish_Pit_AuroraLongneck", new ColorInt(110, 255, 170, 0) },
            { "Fish_Pit_MirrorStar", new ColorInt(230, 240, 255, 0) },
            { "Fish_Pit_FrostKrill", new ColorInt(160, 220, 255, 0) },
            { "Fish_Pit_AuroraStar", new ColorInt(120, 255, 190, 0) },
            { "Fish_Pit_CinderCrab", new ColorInt(255, 120, 50, 0) },
            { "Fish_Pit_LavaNewt", new ColorInt(255, 110, 40, 0) },
            { "Fish_Pit_SulphurBell", new ColorInt(240, 230, 110, 0) },
            { "Fish_Pit_VeilJelly", new ColorInt(190, 150, 255, 0) },
            { "Fish_Pit_CloakSquid", new ColorInt(150, 120, 255, 0) },
            { "Fish_Pit_CometCrab", new ColorInt(200, 230, 255, 0) },
            { "Fish_Pit_AuroraOrca", new ColorInt(110, 255, 180, 0) },
            { "Fish_Pit_EmberIsopod", new ColorInt(255, 130, 60, 0) },
            { "Fish_Pit_MagmaWyrm", new ColorInt(255, 100, 30, 0) },
            { "Fish_Pit_ChainSiphon", new ColorInt(170, 140, 255, 0) },
            { "Fish_Pit_DeepAngler", new ColorInt(150, 255, 220, 0) },
            { "Fish_Pit_SeaAngel", new ColorInt(200, 220, 255, 0) },
            { "Fish_Pit_RainJelly", new ColorInt(160, 200, 255, 0) },
            { "Fish_Pit_Hatchetfish", new ColorInt(140, 200, 255, 0) },
            { "Fish_Pit_Dragonfish", new ColorInt(255, 90, 90, 0) },
            { "Fish_Pit_Cookiecutter", new ColorInt(120, 230, 200, 0) },
            { "Fish_Pit_FireflySquid", new ColorInt(110, 180, 255, 0) },
            { "Fish_Pit_Lanternfish", new ColorInt(140, 220, 255, 0) },
            { "Fish_Pit_Loosejaw", new ColorInt(255, 80, 80, 0) },
            { "Fish_Pit_CrystalJelly", new ColorInt(140, 255, 220, 0) },
            { "Fish_Pit_MeteorSnail", new ColorInt(255, 200, 120, 0) },
            { "Fish_Pit_Earthshine", new ColorInt(140, 200, 255, 0) },
            { "Fish_Pit_Jewelfish", new ColorInt(255, 170, 230, 0) },
            { "Fish_Pit_GoldenManta", new ColorInt(255, 220, 120, 0) },
            { "Fish_Pit_LanternWhaleShark", new ColorInt(255, 220, 140, 0) },
            { "Fish_Pit_WishingStar", new ColorInt(255, 240, 170, 0) },
            { "Fish_Pit_CenserJelly", new ColorInt(255, 110, 60, 0) },
        };

        public const float Radius = 2.5f;

        public static bool Glows(ThingDef fish) { return fish != null && Lights.ContainsKey(fish.defName); }

        // called while an imagined dish's def is being made, before the game resolves it
        public static void Light(ThingDef dish, ThingDef fish)
        {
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

        public static void Ate(Pawn p, Thing eaten)
        {
            if (p != null && eaten != null && Lit(eaten.def)) PitThoughts.Give(p, "OS_PitThought_GlowDish");
        }
    }
}
