// KEEPSAKES OF THE RARE VISITORS (round 582). Some of the cesspit's rare visitors (PitBiomes.Rares) leave something
// besides their flesh when they are butchered (from FishPawn.ButcherProducts in FishSwim.cs):
//  - the crowned crab: the lumps of gold its shell grew;
//  - the tooth fairy: the little silver coin there always is in its belly (a few silver);
//  - the pearl dragon: the pearls it took from the pearl beds, still in its crop;
//  - the barnacle shark (a barnacle bison since redesign 90): one of the old harpoon guns' shafts still in its back, and the gun, rusted, on its line;
//  - the wishing star (a wishing tanuki since redesign 89): no thing at all, but whoever cuts it up makes a wish without meaning to, and it comes true
//    (an inspiration, if one is to be had).
// Round 586, three that are not rare: the meteor chiton's iron plates (steel), the money cowrie's shell (a little
// silver) and the brass ostrich's swallowed brass (steel; it was the brass crab's helmet scrap before redesign 75).
// Round 602, roe: the asphalt sturgeon gives six jars of pitch caviar, and the egg mother ten of mother's roe: luxury
// food eaten raw (a treat, and worth a great deal to traders).
// Round 606: the stockpot turtle (a stockpot donkey since redesign 88) gives what was simmering in its pot: four fine meals and two lavish ones.
// Round 642: the soapfish and the loofah star give bath salts (OS_PitBathSalts).
// Round 627: the turnkey crab gives up its key (OS_PitTankKey), which opens a dry tank on the upturned aquarium.
// Round 1151: a sea otter butchered has its pearl on it one time in three (and PitOtter.cs: one may give a diver one).
// Round 1187: the scaly-foot snail's iron scales (steel) and the megalodon's teeth (OS_PitMegalodonTooth).
// Round 1188: the shelled ones' shells, whole: the pearl nautilus, the amber ammonite and the orthocone (a trophy).
// Round 1191: the lava newt's hide (OS_PitNewtHide, PitNewtHide.cs).
// Round 1192: the reef prowler's teeth (OS_PitProwlerTooth, PitToothNecklace.cs).
// Round 1294: the chorister's singing bones (OS_PitSingingBone), which build the stage's bone xylophone.
// Round 1433: the tail-lamp glowworm's lamp (OS_PitTailLamp, CompPitTailLamp in PitStation.cs).
// Round 1599: the milkmaid assassin bug's milking stool (OS_PitMilkingStool, Building_PitMilkingStool in PitDairy.cs).
// Round 1626: the three shells at home (ThoughtWorker_PitShellsByBed, below): kept in a colonist's own bedroom, the
// nautilus, ammonite and orthocone shells are a comfort at night (OS_PitThought_ShellsByBed): one kind +1, two +2,
// all three +4.
// Round 1641: the megalodon's tooth at home (PitMegalodonTooth.cs): by a butcher's block, butchering goes 20% quicker.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitKeepsakes
    {
        public static void FromBody(Pawn body, Pawn butcher, List<Thing> made)
        {
            FishPawn f = body as FishPawn;
            if (f == null || f.Fish == null) return;
            switch (f.Fish.defName)
            {
                // round 1187: the scaly-foot snail's iron scales come away as steel; the megalodon's mouth has a tooth or two loose in it
                case "Fish_Pit_ScalyFoot": Add(made, ThingDefOf.Steel, 10); break;
                case "Fish_Pit_Megalodon": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitMegalodonTooth"), Rand.RangeInclusive(1, 2)); break;
                // round 1188: the shells of the shelled ones, whole and emptied, to keep
                // round 1191: the lava newt's hide, which keeps its heat (PitNewtHide)
                case "Fish_Pit_LavaNewt": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitNewtHide.HideDef), 1); break;
                // round 1192: the reef prowler's teeth, for a necklace (PitToothNecklace)
                case "Fish_Pit_ReefProwler": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitToothNecklace.ToothDef), Rand.RangeInclusive(2, 4)); break;
                case "Fish_Pit_Chorister": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitSingingBone"), Rand.RangeInclusive(2, 3)); break;      // round 1294: its hollow bones, for the bone xylophone (BarStage.xml)
                case "Fish_Pit_ChoirmasterAngler": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitChoirBaton"), 1); break;      // round 1286: its bone baton
                case "Fish_Pit_InkSquid": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitInk"), Rand.RangeInclusive(3, 6)); break;      // round 1239: its ink sac
                case "Fish_Pit_Quillfish": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitInk"), Rand.RangeInclusive(1, 2)); break;     // and the black in its nib
                case "Fish_Pit_BasketShrimp": if (Rand.Chance(0.5f)) Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitShrimpSponge.Def), 1); break;     // round 1266: the sponge the pair lived in
                case "Fish_Pit_Bookworm": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitBookwormSkin.SkinDef), 1); break;     // round 1248: its skin, with a tale on it
                case "Fish_Pit_ManOWar": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFloat"), 1); break;     // round 1243: its float, for a lamp
                case "Fish_Pit_Parrotfish": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitPrismSand"), Rand.RangeInclusive(10, 20)); break;     // round 1224: its gut is full of crystal ground to sand
                case "Fish_Pit_Nautilus": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitNautilusShell"), 1); break;
                case "Fish_Pit_AmberAmmonite": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitAmmoniteShell"), 1); break;
                case "Fish_Pit_Orthocone": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitOrthoconeShell"), 1); break;
                case "Fish_Pit_CrownedCrab": Add(made, ThingDefOf.Gold, 6); break;
                case "Fish_Pit_ToothFairy": Add(made, ThingDefOf.Silver, 12); break;
                case "Fish_Pit_PearlDragon": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaPearl"), 3); break;
                // round 1151: the sea otter keeps the pearls of the clams it breaks; one in three still has one on it
                case "Fish_Pit_SeaOtter": if (Rand.Chance(1f / 3f)) Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaPearl"), 1); break;
                case "Fish_Pit_BarnacleShark": OldHarpoon(made); break;
                case "Fish_Pit_WishingStar": Wish(butcher); break;
                // round 619: the coins in the penny shark's stomach, some with nothing on them yet (a penny gharial since redesign 79)
                case "Fish_Pit_PennyShark": Add(made, ThingDefOf.Silver, 15); Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitWishes.Coin), 2); PitWishes.Swallowed(butcher); break;     // round 1305: perhaps the colony's own wish
                case "Fish_Pit_PennyTurtle": Add(made, ThingDefOf.Silver, 60); Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitWishes.Coin), 3); break;
                // round 642: the soapfish's lather and the loofah star's skin, dried: bath salts
                case "Fish_Pit_Soapfish": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitBath.SaltsDef), 3); break;
                case "Fish_Pit_LoofahCrab": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitBath.SaltsDef), 2); break;
                // round 668: the cog limpet's brass shell-teeth, which come away as cogs
                case "Fish_Pit_Cogfish": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitClock.CogDef), 2); break;
                // round 666: the tick firefly's shell, still clicking once a second
                case "Fish_Pit_TickCrab": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitClock.TimerDef), 1); break;
                // round 663: the pale sand inside the hourglass peanut worm
                case "Fish_Pit_HourglassSnail": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitClock.SandDef), 2); break;
                // round 661: the gold pocket watch the grandfather swallowed long ago, still going
                // round 673: the astronomer's eye, a great grey lens; with steel, a star lamp
                // round 677: the moon abalone's shell, which goes on waxing and waning
                // round 683: the nursemaid's whiskers, a brush that hums her lullaby
                case "Fish_Pit_Nursemaid": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitNursery.WhiskersDef), 1); break;
                // round 684: the nightlight oyster's shell, still glowing
                case "Fish_Pit_NightlightSnail": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitNursery.NightlightDef), 1); break;
                // round 686: the rattle boxfish's box, a rattle
                case "Fish_Pit_RattleCrab": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitNursery.RattleDef), 1); break;
                // round 693: the postmaster's pouch, which makes a post box
                // round 704: the calliope iguana's nose-pipe, which still plays one note
                // round 713: old jumbo's whiskers, bound into a broom
                case "Fish_Pit_DeckchairCrab": PitLido.Plaice(made); break;     // a deckchair, or a windbreak (round 1485)
                case "Fish_Pit_Lifeguard": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitLido.WhistleDef), 1); break;
                case "Fish_Pit_DrainShark": PitLido.LostProperty(body, made); break;
                case "Fish_Pit_TurnstileEel": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitLido.CoinBoxDef), 1); break;     // round 1463
                case "Fish_Pit_MilkmaidShark": PitDairy.Stool(made); break;     // round 1599: the dairymaid's three-legged stool
                case "Fish_Pit_FloorwalkerShark": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitStore.BadgeDef), 1); break;
                case "Fish_Pit_GrottoSeal": PitStore.Sack(body, made); break;
                case "Fish_Pit_ProjectorOctopus": if (Rand.Chance(PitPlanetarium.LensOdds)) { ThingDef ld = DefDatabase<ThingDef>.GetNamedSilentFail(PitPlanetarium.LensDef); if (ld != null) made.Add(MinifyUtility.MakeMinified(ThingMaker.MakeThing(ld))); } break;
                case "Fish_Pit_OddSockCrab": PitLaunderette.CrabSock(body, made); break;
                case "Fish_Pit_PottingCrab": PitGreenhouse.CrabPacket(body, made); break;
                case "Fish_Pit_ReelSnail": PitCinema.SnailReel(body, made); break;
                case "Fish_Pit_MaskCuttle": if (Rand.Chance(PitBallroom.MaskOdds)) Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitBallroom.MaskDef), 1); break;
                case "Fish_Pit_CraterWhale": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitPlanetarium.MoonPieceDef), 1); break;
                case "Fish_Pit_HatboxSnail": if (Rand.Chance(PitStore.HatboxOdds)) Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitStore.HatboxDef), 1); break;
                case "Fish_Pit_Wickfish": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitLighthouse.WickDef), 1); break;
                case "Fish_Pit_WreckerAngler": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitLighthouse.LureDef), 1); break;
                case "Fish_Pit_LensJelly": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitLighthouse.LensDef), 1); break;
                case "Fish_Pit_CoalEel": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitStation.CoalDef), 1); break;
                case "Fish_Pit_TailLampSnail": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitStation.TailLampDef), 1); break;     // round 1433
                case "Fish_Pit_Escapologist": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitMenagerie.InkDef), 1); break;       // round 1460
                case "Fish_Pit_BarsEel": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitMenagerie.EelBarDef), 1); break;          // round 1459
                case "Fish_Pit_NightMail": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitPost.BagDef), 1); Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitStation.SeasonDef), 1); break;
                case "Fish_Pit_SeaElephant": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitMenagerie.BroomDef), 1); break;
                case "Fish_Pit_CalliopeWhale": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitFair.PipeDef), 1); Add(made, ThingDefOf.Gold, 3); break;
                case "Fish_Pit_Postmaster": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitPost.ShellDef), 1); break;
                // round 694: the letters in the dead-letter ray's stomach
                case "Fish_Pit_DeadLetterShark": PitPost.Stomach(made); break;
                // round 698: a stamp mudskipper peels off as a stamp, still sticky
                case "Fish_Pit_Stampfish": PitPost.Peel(made); break;
                case "Fish_Pit_MoonSnail": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitStars.MoonShellDef), 1); break;
                case "Fish_Pit_Astronomer": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitStars.EyeDef), 1); break;
                case "Fish_Pit_Grandfather": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitClock.WatchDef), 1); Add(made, ThingDefOf.Gold, 4); break;
                // round 658: the footlight snail's shell, still glowing: two make a footlight at home (a firefly's lantern since redesign 81)
                case "Fish_Pit_FootlightSnail": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitStage.ShellDef), 1); break;
                case "Fish_Pit_MirrorCarp": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitHandMirror"), 1); break;     // round 1345: its plates, polished, a hand mirror
                case "Fish_Pit_MobileJelly": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitBarnacleMobile"), 1); break;     // round 1330: its driftwood, for over a bed
                case "Fish_Pit_BogeyShark": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitBogeyTooth"), Rand.RangeInclusive(2, 3)); break;     // round 1324: its teeth, for under a pillow
                case "Fish_Pit_GhostLightJelly": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitGhostBulb"), 1); break;     // round 1315: the bulb it carried
                // round 627: the key the turnkey crab carries (a turnkey dimetrodon since redesign 80, the key in its jaws)
                case "Fish_Pit_Turnkey": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail(PitAquarium.KeyDef), 1); break;
                // round 586: not rare, but they leave something too
                case "Fish_Pit_MeteorSnail": Add(made, ThingDefOf.Steel, 4); break;       // its plates are iron from the sky
                case "Fish_Pit_Cowrie": Add(made, ThingDefOf.Silver, 3); break;           // the money cowrie's shell, traded as coin
                case "Fish_Pit_BrassCrab": Add(made, ThingDefOf.Steel, 3); break;         // the brass it has swallowed (a brass ostrich since redesign 75)
                // round 602: roe
                case "Fish_Pit_AsphaltSturgeon": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitCaviar"), 6); break;
                case "Fish_Pit_EggMother": Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitGoldRoe"), 10); break;
                // round 606: what was simmering in the stockpot donkey's pot (the stockpot turtle until redesign 88), a hundred years, still good
                case "Fish_Pit_StockpotTurtle": Add(made, ThingDefOf.MealFine, 4); Add(made, DefDatabase<ThingDef>.GetNamedSilentFail("MealLavish"), 2); break;
            }
        }

        static void Add(List<Thing> made, ThingDef def, int n)
        {
            if (def == null || n <= 0) return;
            while (n > 0)
            {
                Thing t = ThingMaker.MakeThing(def);
                t.stackCount = Math.Min(n, Math.Max(1, def.stackLimit));
                n -= t.stackCount;
                made.Add(t);
            }
        }

        static void OldHarpoon(List<Thing> made)
        {
            ThingDef gun = DefDatabase<ThingDef>.GetNamedSilentFail("OS_HarpoonGun");
            if (gun == null) return;
            Thing t = ThingMaker.MakeThing(gun, gun.MadeFromStuff ? GenStuff.DefaultStuffFor(gun) : null);
            CompQuality q = t.TryGetComp<CompQuality>();
            if (q != null) q.SetQuality(QualityCategory.Poor, ArtGenerationContext.Outsider);
            if (t.def.useHitPoints) t.HitPoints = Math.Max(1, t.MaxHitPoints / 3);
            made.Add(t);
        }

        public static void Wish(Pawn butcher)
        {
            if (butcher == null || butcher.Dead || butcher.mindState == null || butcher.mindState.inspirationHandler == null) return;
            InspirationDef d = butcher.mindState.inspirationHandler.GetRandomAvailableInspirationDef();
            if (d != null && butcher.mindState.inspirationHandler.TryStartInspiration(d, butcher.LabelShort + " cut up the wishing tanuki, and made a wish without meaning to."))
                return;
            Messages.Message(butcher.LabelShort + " cut up the wishing tanuki and made a wish; nothing came of it, this time.", butcher, MessageTypeDefOf.NeutralEvent, false);
        }
    }

    // round 1626: the shelled ones' shells kept by the bed, in a colonist's own room. Held to the ear the nautilus
    // sounds like the pearl beds at night; the three together are the whole bottom of the cesspit in a row, emptied.
    public class ThoughtWorker_PitShellsByBed : ThoughtWorker
    {
        static readonly string[] Shells = { "OS_PitNautilusShell", "OS_PitAmmoniteShell", "OS_PitOrthoconeShell" };
        static ThingDef[] defs;

        protected override ThoughtState CurrentStateInternal(Pawn p)
        {
            if (p == null || p.ownership == null || !p.RaceProps.Humanlike) return ThoughtState.Inactive;
            Building_Bed bed = p.ownership.OwnedBed;
            if (bed == null || !bed.Spawned || bed.Map != p.MapHeld) return ThoughtState.Inactive;
            Room room = p.ownership.OwnedRoom;
            if (room == null || room.PsychologicallyOutdoors) return ThoughtState.Inactive;
            if (defs == null)
            {
                defs = new ThingDef[Shells.Length];
                for (int i = 0; i < Shells.Length; i++) defs[i] = DefDatabase<ThingDef>.GetNamedSilentFail(Shells[i]);
            }
            int kinds = 0;
            for (int i = 0; i < defs.Length; i++)
            {
                if (defs[i] == null) continue;
                List<Thing> all = bed.Map.listerThings.ThingsOfDef(defs[i]);
                for (int j = 0; j < all.Count; j++)
                    if (all[j].Spawned && all[j].GetRoom() == room) { kinds++; break; }
            }
            return kinds <= 0 ? ThoughtState.Inactive : ThoughtState.ActiveAtStage(Math.Min(kinds, 3) - 1);
        }
    }
}
