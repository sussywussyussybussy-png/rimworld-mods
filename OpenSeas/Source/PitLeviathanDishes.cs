// THE LEVIATHANS AT THE SUSHI BARS (Design/PitLeviathans.md). Each cesspit leviathan's meat makes dishes found nowhere
// else, at either sushi counter (the pit counter takes the sushi counter's recipes), by a cook of Cooking 10:
//  - THE LANTERN THIEF: thief's lantern nigiri (OS_Dish_Signature_LanternThief, raw; it still glows blue on the plate,
//    a glower of its own) and black broth (OS_Dish_Signature_LanternBroth, cooked, also on a stove). Whoever drinks the
//    broth has the thief's eyes (OS_PitThiefsEyes) for a day: the dark neither slows nor troubles them and the layers'
//    hunters do not see them at night (PitGlow.SeesInDark), and a Lantern Thief looks straight through them (it does
//    not stalk them, lure them, count their lamp or swallow them).
//  - AT A BAR (Review, in the review chain): a diner served a leviathan's dish thinks DishStars better of it, and the
//    review names the leviathan. The first time each bar serves each leviathan's dishes, word goes round: its name
//    rises by FirstFame, and a message says so (barServed, saved in PitLeviathans).
//  - ITS LURE AT A BAR (LureDraw, in the seating chance): the Lantern Thief's lure (OS_PitLanternLure) in a bar's
//    reach after dark (18h to 6h) draws diners in as it drew divers: seats fill LureDraw times as fast.
//  - A diner's special request asks for a leviathan's dish only once that leviathan has been slain (Known).
//  - THE GROTTO BULL: grotto bull tartare (OS_Dish_Signature_GrottoBull, raw, on a block of ice) and ice-hole stew
//    (OS_Dish_Signature_IceHoleStew, cooked, also on a stove). Whoever eats the stew is warmed through: any chill
//    (hypothermia) goes, and for a day they have the bull's warmth (OS_PitIceHoleWarmth, comfortable 25 degrees
//    colder).
//  - ITS TUSKS AT A BAR (Tusks, in the review chain): the Grotto Bull's tusks (OS_PitGrottoTusks) in a bar's reach are
//    looked at by every diner: TuskStars better, TuskWinter in winter, when the story is told with the snow outside,
//    and the review says so.
//  - THE IRONFOOT: ironfoot escargot (OS_Dish_Signature_Ironfoot, cooked, also on a stove: rounds of the foot in garlic
//    butter in an iron dish) and vent-smoked foot (OS_Dish_Signature_VentSmokedFoot, cooked, also on a stove). The
//    escargot is full of the iron the Ironfoot grazed off the vents: blood loss eases at once by EscargotBlood, and for a
//    day (OS_PitIronBlood, Hediff_PitIronBlood) the blood comes back IronMend faster every 250 ticks. Whoever eats the
//    smoked foot has the Ironfoot's hide for a day (OS_PitIronfootFirm: it takes a little less damage).
//  - ITS OPERCULUM AT A BAR (Operculum, in the review chain): the door of its shell (OS_PitIronfootOperculum) in a
//    bar's reach: OperculumStars better, OperculumRound on the day of the Ironfoot's round, when the scraping can
//    almost be heard through the floor, and the review says so.
//  - THE AMBER SLEEPER: amber-cured sashimi (OS_Dish_Signature_AmberSleeper, raw: thin slices of meat the amber has kept
//    since before the seas, on a sliver of the amber itself) and first-sea soup (OS_Dish_Signature_FirstSeaSoup, cooked,
//    also on a stove). Whoever eats the sashimi has a calm older than the sea for a day (OS_PitOlderCalm: much harder to
//    break); whoever eats the soup has the first sea's health in them for a day (OS_PitFirstSeaHale: their body fights
//    off sickness faster, and is a little quicker to mend).
//  - ITS AMBER AT A BAR (LivingAmber, in the review chain): the lump of living amber (OS_PitLivingAmber) in a bar's
//    reach: AmberStars better, AmberLamplit after dark (18h to 6h), when the lamps shine through it and every diner
//    swears the small thing in it moved, and the review says so.
//  - THE WRECK-BORER: borer sashimi (OS_Dish_Signature_WreckBorer, raw: its long white flesh cut in ribbons and laid
//    out on a plank of old ship's oak) and keel-smoked borer (OS_Dish_Signature_KeelSmoked, cooked, also on a stove:
//    smoked over the wood of the keel it was boring, which wants two logs of wood besides the meat). Whoever eats the
//    sashimi has the borer's grind for a day (OS_PitBorerGrind: they dig through rock faster); whoever eats the smoked
//    borer has a shipwright's hands for a day (OS_PitShipwrightHands: they build faster).
//  - ITS SHELL-BLADES AT A BAR (Blades, in the tip): the Wreck-Borer's shell-blades (OS_PitBorerBlades) in a bar's reach:
//    every diner asks about them, and the story of the wrecks is worth BladesTip more in the tip.
//  - THE LASH VIPER: lash viper sashimi (OS_Dish_Signature_LashViper, raw: the pale gold flesh cut thin and laid in a
//    coil, a bead of its venom in the middle touched to every slice) and lash viper hotpot (OS_Dish_Signature_ViperHotpot,
//    cooked, also on a stove: one vial of its venom, OS_PitViperVenom, cooked down in the pot until only the numbness is
//    left). Whoever eats the sashimi has the viper's quickness for a day (OS_PitViperQuick: surer in melee, harder to
//    hit); whoever eats the hotpot is numbed for a day (OS_PitVenomNumb: pain counts half).
//  - ITS HEAD AT A BAR (ViperStare, in PatienceAt): the Lash Viper's head (OS_PitViperHead) in a bar's reach: seated
//    diners stand and stare at it longer than they mean to, and their patience runs ViperPatience longer.
//  - THE STEEPLE CRAB (13 Dec): steeple crab nigiri (OS_Dish_Signature_SteepleCrab, raw: its leg meat tied to rice with
//    seaweed, in a row on a slate off its spire) and bell-copper claw (OS_Dish_Signature_BellClaw, cooked, also on a
//    stove: a length of the great claw boiled with two of sea salt and cracked at the table). Whoever eats the nigiri has
//    a house on their back for a day (OS_PitHouseOnBack: they carry 40 more); whoever eats the claw has a voice like a
//    bell for a day (OS_PitBellVoice: social impact +0.3, negotiation +0.15).
//  - THE OLD JAW (13 Dec): old jaw usuzukuri (OS_Dish_Signature_OldJaw, raw: its flesh cut paper-thin and laid in an
//    ammonite's coil on a slab of the fossil bed) and plate-roasted Old Jaw (OS_Dish_Signature_PlateRoast, cooked, also on
//    a stove: a piece of the flank roasted in a plate of its own helmet, with one of sea salt). Whoever eats the usuzukuri
//    has deep time for a day (OS_PitDeepTime: learning +0.25); whoever eats the roast a hide like a helmet for a day
//    (OS_PitBoneHide: sharp and blunt armour +0.12).
//  - THE LISTENER (13 Dec): listener ika-somen (OS_Dish_Signature_Listener, raw: its white flesh cut into threads as fine as
//    noodles and piled in a grey stoneware bowl shaped like a crater, a yolk in the middle for the moon) and the ear
//    crisp (OS_Dish_Signature_EarCrisp, cooked, also on a stove: a fan of its ear fried into a crackling pink crisp with
//    one of sea salt). Whoever eats the somen is hushed for a day (OS_PitHushed: a Listener cannot hear them make a
//    sound, Listener.Noise, and their hands are steadier, aim +0.03); whoever eats the crisp is a good listener for a day
//    (OS_PitGoodListener: social impact +0.15, trade prices +0.06).
//  - THE ZODIAC RAY (14 Dec, the first summoned): zodiac hoshi-zukuri (OS_Dish_Signature_ZodiacRay, raw: her flesh in
//    slices so thin they are dark glass, laid on a round black slate in the shape of her own constellation, a fleck of
//    gold leaf at each of the four great stars) and comet kushiyaki (OS_Dish_Signature_CometSkewer, cooked, also on a
//    stove: her wing edge on one long skewer, glazed and grilled, laid across a plate with a streak of salt behind it
//    for the comet's tail). Taken before her fight the way a potion is before a boss: whoever eats the hoshi-zukuri
//    reads the stars for a day (OS_PitStarRead: her stars do StarReadHurt as much to them and stun them half as long,
//    ZodiacRay.EveryTick; research +0.15); whoever eats the skewer is fleet as a comet for a day (OS_PitCometFoot: move
//    speed +0.4).
//  - THE ZODIAC RAY'S CHART AT A BAR (Chart, in the review chain): her back stretched on driftwood, the star chart of a
//    sky that never was. By night the diners pick out its constellations and argue over them: ChartNight stars better;
//    by day ChartDay. (14 Dec)
//  - THE OTHER (14 Dec, summoned): kagami-zukuri (OS_Dish_Signature_TheOther, raw: two fans of its pale flesh laid the
//    one the mirror of the other on a silvered plate, a line of black sesame down the middle for the seam) and silverskin
//    tempura (OS_Dish_Signature_SilverskinTempura, cooked, also on a stove: its silvered skin fried in shards as bright as
//    broken glass). Before its fight: whoever eats the kagami-zukuri has no reflection for a day (OS_PitUnreflected:
//    the Other cannot watch them while it has anyone else to watch, and its echo cannot follow them, TheOther.Watched
//    and EveryTick; mental break threshold -0.05); whoever eats the tempura is silver-skinned for a day (OS_PitSilverskin:
//    sharp armour +0.15, and its glass cuts).
//  - ITS FACE AT A BAR (OtherFace, in the review chain): every diner looks into it and sees their own face: FaceStars;
//    one in FaceOdds sees someone else's face behind theirs and turns round, and there is nobody: FaceSaw, and once a
//    day at a bar a message. (14 Dec)
//  - THE HOARDMOTHER (14 Dec): the pearl flower (OS_Dish_Signature_Hoardmother, raw: her white flesh scored in a fine
//    crosshatch so each piece opens like a petal, eight for her eight arms, round a single sea pearl on black lacquer, a
//    dot of her ink in a saucer) and garden takoyaki (OS_Dish_Signature_Takoyaki, cooked, also on a stove: balls of
//    batter turned golden in a cast-iron pan, a piece of her arm in each, with one of sea salt). Before her fight:
//    whoever eats the pearl flower is ink-slick for a day (OS_PitInkSlick: her grasp slides off them and her ink cannot
//    blind them, Hoardmother.Slick; move speed +0.1); whoever eats the takoyaki has many hands for a day
//    (OS_PitManyHands: work speed +0.15).
//  - THE STORMWING (14 Dec): storm usuzukuri (OS_Dish_Signature_Stormwing, raw: its pale close-grained flesh cut so
//    thin the plate shows through, fanned in a ring like a cloudbank on grey slate, a pinch of sansho that tingles on
//    the tongue like the air before a storm) and storm ei-hire (OS_Dish_Signature_EiHire, cooked, also on a stove: its
//    wing dried in the wind on the banks and grilled over charcoal till it curls, torn in strips, with sea salt).
//    Before its fight: whoever eats the usuzukuri is grounded for a day (OS_PitGrounded: heat armour +0.4, so its
//    lightning goes through them into the floor); whoever eats the ei-hire is windborne for a day (OS_PitWindborne:
//    move speed +0.15, and its gust cannot throw them, Stormwing.Windborne).
//  - THE CANTOR (14 Dec): choir usuzukuri (OS_Dish_Signature_Cantor, raw: its white throat cut thin and laid in rows like
//    the choir's stalls) steadies its eater for a day (OS_PitSteadied: blunt armour +0.35, against its notes); choir broth
//    (OS_Dish_Signature_ChoirBroth, cooked, a stove too, with sea salt: its bones boiled a day till the broth goes white)
//    puts them in tune with it (OS_PitInTune: its hymn hurts them half as much and never makes them flinch, Cantor.InTune / CantorHell; social impact +0.15).
//  - THE LIGHTCATCHER (14 Dec): glass sashimi (OS_Dish_Signature_Lightcatcher, raw: its clear flesh cut in cubes like cut crystal and
//    set on shaved ice) makes its eater clear-eyed for a day (OS_PitClearEyed: sight +0.15, and the glass spires do not
//    throw its light at them, Lightcatcher.ClearEyed); smoked-glass yaki (OS_Dish_Signature_SmokedGlass, cooked, a stove too,
//    with sea salt: grilled over charcoal till it goes dark and smoky like smoked glass) smokes them like a lens for a
//    day (OS_PitSmokedGlass: heat armour +0.35, against its beams).
//  - THE PITCH WYRM (14 Dec): black sashimi (OS_Dish_Signature_PitchWyrm, raw: its white flesh cut with the jet-black
//    skin left on, on black rice) gives its eater a pitch skin for a day (OS_PitPitchSkin: no tar holds them, its gobs'
//    or the pools', and so its fire has nothing on them to catch, PitchWyrm.PitchSkin); kabayaki
//    (OS_Dish_Signature_WyrmKabayaki, cooked, a stove too, with sea salt: grilled and glazed as eel is, eaten for
//    stamina on the hottest day) gives them a day's stamina (OS_PitWyrmStamina: rest falls a third slower, work a tenth
//    faster).
//  - THE SMASHER (14 Dec): rainbow sashimi (OS_Dish_Signature_Smasher, raw: its sweet flesh cut and laid on the shell
//    plates in the order of their colours) lets its eater see sixteen colours for a day (OS_PitSixteenColours: sight
//    +0.15, and its flash cannot dazzle them, Smasher.SeesColours); the club cracked and grilled with butter
//    (OS_Dish_Signature_SmasherClaw, cooked, a stove too, with sea salt) gives them its fist for a day
//    (OS_PitSmasherFist: melee damage x1.3).
//  - THE SHROUD (14 Dec): phantom jelly salad (OS_Dish_Signature_Shroud, raw: its bell cut in crunchy ribbons and dressed
//    cold with sesame and black vinegar) leaves its eater light as a drifting jelly for a day (OS_PitShroudDrift: move
//    speed +0.35); curtain noodles (OS_Dish_Signature_ShroudNoodles, cooked, a stove too, with sea salt: its arms cut long
//    like noodles in a hot chilli broth) numb them for a day the way its sting does (OS_PitShroudNumb: pain shock
//    threshold +0.25).
//  - THE VESPER (14 Dec): vesper sashimi (OS_Dish_Signature_Vesper, raw: its mantle sliced thin, black-red, flecked with
//    the blue of its lights) gives its eater eyes like its own for a day (OS_PitVesperEyes: sight +0.2); braised cloak
//    (OS_Dish_Signature_VesperCloak, cooked, a stove too, with sea salt: its webbing braised slow and soft in red wine)
//    gives them its slow blood for a day, the slowest of any squid's (OS_PitVesperSlow: hunger rate x0.6).
//  - THE CLEARBLOOD (14 Dec): clearblood sashimi (OS_Dish_Signature_Clearblood, raw: its flesh sliced so thin and clear
//    the plate shows through) gives its eater its cold blood for a day (OS_PitClearbloodCold: comfortable in the cold,
//    ComfyTemperatureMin -20); salt-baked clearblood (OS_Dish_Signature_ClearbloodSalt, cooked, a stove too, with two
//    sea salt: a side baked whole in a crust of brine salt) gives them its slow heart, which nothing hurries
//    (OS_PitClearbloodHeart: mental break threshold -0.08).
//  - THE FLEECEWORM (14 Dec): fleeceworm plume sashimi (OS_Dish_Signature_Fleeceworm, raw: its blood-red gill plumes,
//    feathered, laid on ice) gives its eater its great breath for a day (OS_PitFleecewormBreath: breathing +0.15);
//    spring-boiled fleeceworm (OS_Dish_Signature_FleecewormBoiled, cooked, a stove too, with two sulphur crystals in a
//    bag in the pot, as the bath-house keepers boiled their eggs) gives them its fleece, which keeps the heat off
//    (OS_PitFleecewormFleece: ComfyTemperatureMax +20).
//  - THE SKYGAZER (14 Dec): skygazer sashimi (OS_Dish_Signature_Skygazer, raw: the cheek, the sweetest cut of any
//    stargazer, sliced and laid on black slate speckled with salt like its hide) gives its eater its eyes for a day
//    (OS_PitSkygazerSight: sight +0.15); star-crusted skygazer (OS_Dish_Signature_SkygazerCrust, cooked, a stove too,
//    with two sea salt: a side baked whole in a crust of salt and black star dust, cracked open at the table) gives
//    them its spark for a day (OS_PitSkygazerSpark: global work speed +0.12).
//  - THE BARRENMAKER (14 Dec): barrenmaker uni (OS_Dish_Signature_Barrenmaker, raw: its golden roe as gunkan maki in a
//    band of nori) gives its eater its grip for a day (OS_PitBarrenmakerGrip: manipulation +0.10); barrenmaker roe
//    steamed in its test (OS_Dish_Signature_BarrenmakerSteamed, cooked, a stove too, with two bell kelp, in a cup cut
//    from its shell) gives them its prickles (OS_PitBarrenmakerSpines: ArmorRating_Sharp +0.10).
//  - THE CINDER IGUANA (14 Dec): cinder iguana tataki (OS_Dish_Signature_CinderIguana, seared on a hot stone, raw
//    inside, sliced) gives its eater its warmth for a day (OS_PitCinderIguanaWarmth: ComfyTemperatureMin -20); cinder
//    iguana smoked over smoke fern (OS_Dish_Signature_CinderIguanaSmoked, cooked, a stove too, with two smoke fern)
//    gives them its basking calm (OS_PitCinderIguanaCalm: MentalBreakThreshold -0.06).
//  - THE CHAINMOTHER (14 Dec): chainmother jellyfish salad (OS_Dish_Signature_Chainmother, its bells cut into ribbons,
//    crisp, dressed cold) gives its eater the curtain's light for a day (OS_PitChainmotherLight: Sight +0.15);
//    chainmother shabu-shabu (OS_Dish_Signature_ChainmotherShabu, cooked, a stove too, swished in a broth of two bell
//    kelp) gives them its many hands (OS_PitChainmotherHands: WorkSpeedGlobal +0.1).
//  - THE MILLSTONE (14 Dec): quern usuzukuri (OS_Dish_Signature_Quern, its wing sliced as thin as paper, raw,
//    fanned on a plate) gives its eater its glide for a day (OS_PitQuernGlide: MoveSpeed +0.3); quern eihire
//    (OS_Dish_Signature_QuernEihire, its wing fin dried and grilled over charcoal, cooked, a stove too) gives them
//    its grind (OS_PitQuernGrind: MiningSpeed +0.2).
//  - THE GLORY (14 Dec): glory tokoroten (OS_Dish_Signature_Glory, its clear flesh pushed through a wooden press into
//    cold noodles, raw) gives its eater its colours for a day (OS_PitGloryColours: SocialImpact +0.25); glory nikogori
//    (OS_Dish_Signature_GloryNikogori, simmered and set cold in its own clear jelly, cooked, a stove too) gives them its
//    clear sight of how light bends (OS_PitGloryClear: ResearchSpeed +0.25).
//  - THE UNDERTAKER (14 Dec): undertaker hakarl (OS_Dish_Signature_Undertaker, its flesh buried and cured for months,
//    hung to dry, cut in cubes, with a glass of clear spirit; raw) gives its eater a stomach nothing can poison for a
//    day (OS_PitUndertakerStomach: ToxicResistance +0.4); thrice-boiled undertaker (OS_Dish_Signature_UndertakerBoiled,
//    boiled in three changes of water, cooked, a stove too) gives them something of its four hundred years
//    (OS_PitUndertakerYears: ImmunityGainSpeed +0.25).
//  - OLD FOURLEGS (14 Dec): fourlegs rollmops (OS_Dish_Signature_Fourlegs, its fillets cured in its own lake's brine
//    and rolled round onion on picks; raw) keep their eater for a day as the lake keeps what lies in it
//    (OS_PitFourlegsKept: hunger rate x0.6); potted fourlegs (OS_Dish_Signature_FourlegsPotted, a side cooked slowly in its own
//    oil and sealed in a pickler's crock under it, spread on dark bread; cooked, a stove too) puts four feet under them for a day
//    (OS_PitFourlegsFooting: Moving +0.12).
//  - THE WIDOWER (14 Dec): widower amaebi (OS_Dish_Signature_Widower, its tail peeled cold and laid in pairs over rice
//    with its roe; raw) makes its eater warm to everybody for a day (OS_PitWidowerWarm: SocialImpact +0.2); fried
//    widower heads (OS_Dish_Signature_WidowerHeads, shell and all, dusted and fried crisp as glass; cooked, a stove too)
//    and blades glance off them for a day (OS_PitWidowerShell: ArmorRating_Sharp +0.1).
//  - THE TONGUE (14 Dec): tongue nigiri (OS_Dish_Signature_Tongue, its tail meat raw, sweet as lobster, over rice tied
//    with a band of nori; raw) and for a day its eater's tongue is silver (OS_PitTongueSilver: Talking +0.15); maw ramen
//    (OS_Dish_Signature_TongueRamen, split and boiled in its own shell to a rich white broth, noodles in it; cooked, a stove
//    too) and for a day they eat like the maw (OS_PitTongueAppetite: EatingSpeed +0.4).
//  - THE GROUNDSKEEPER (14 Dec): dressed groundskeeper (OS_Dish_Signature_Groundskeeper, its meat picked and dressed back
//    in the shell with garden herbs; cooked, a stove too) gives its eater green fingers for a day (OS_PitGroundskeeperFingers:
//    PlantWorkSpeed +0.25); claw sashimi (OS_Dish_Signature_GroundskeeperClaw, its great claw raw in long strands over
//    shaved ice; raw) and the garden gives them more for a day (OS_PitGroundskeeperYield: PlantHarvestYield +0.1).
//  - THE SKYHORN (14 Dec): seared skyhorn (OS_Dish_Signature_Skyhorn, its dark loin seared at the edges and sliced; cooked,
//    a stove too) and its eater's aim is quick for a day (OS_PitSkyhornAim: AimingDelayFactor -0.25); skyhorn muktuk
//    (OS_Dish_Signature_SkyhornMuktuk, the skin and the fat under it raw in cubes; raw) and they hunt unseen for a day
//    (OS_PitSkyhornStealth: HuntingStealth +0.3).
//  - THE SOUNDER (14 Dec): sounder aspic (OS_Dish_Signature_Sounder, its flesh simmered down into its own clear jelly and
//    set cold; cooked, a stove too) and its eater sleeps as deep as the unbottom for a day (OS_PitSounderSleep:
//    RestRateMultiplier +0.25); sounder sashimi (OS_Dish_Signature_SounderSashimi, raw on chilled slate; raw) and whatever
//    they dig out of the rock gives more for a day (OS_PitSounderYield: MiningYield +0.15).
//  - THE ROAD-MOTHER (14 Dec): road-mother roast (OS_Dish_Signature_RoadMother, a round of her tail roasted on the bone,
//    the gold scales left on to crackle; cooked, a stove too) and its eater enjoys whatever they do more for a day
//    (OS_PitRoadMotherJoy: JoyGainFactor +0.3); road-mother tartare (OS_Dish_Signature_RoadMotherTartare, her dark
//    flesh chopped raw with a yolk in one of her scales; raw) and animals take to its eater for a day
//    (OS_PitRoadMotherTame: TameAnimalChance +0.15).
//  - THE BLOODLETTER (14 Dec): bloodletter black pudding (OS_Dish_Signature_Bloodletter, its blood set with oats and
//    fat in its own skin, sliced and fried; cooked, a stove too) and its eater's heart beats stronger for a day
//    (OS_PitBloodletterPudding: BloodPumping +0.15); bloodletter carpaccio (OS_Dish_Signature_BloodletterCarpaccio, its
//    pale flesh sliced thin as paper, raw, with lemon; raw) and its eater bleeds half as fast for a day
//    (OS_PitBloodletterThin: totalBleedFactor 0.5).
//  - THE SHUSHER (14 Dec): shusher silver tempura (OS_Dish_Signature_Shusher, strips of it in their silver scales,
//    battered and fried; cooked, a stove too) and its eater learns faster for a day (OS_PitShusherTempura:
//    GlobalLearningFactor +0.3); shusher sashimi (OS_Dish_Signature_ShusherSashimi, its grey translucent flesh, raw and
//    very cold; raw) and its eater is hard to upset for a day (OS_PitShusherHush: MentalBreakThreshold -0.08).
//  - OLD MIDNIGHT (14 Dec): old midnight braised in its own chamber (OS_Dish_Signature_Midnight, its arms and hood
//    braised slow in one of its shell's own chambers; cooked, a stove too) and its eater keeps good time at any work for
//    a day (OS_PitMidnightBraise: WorkSpeedGlobal +0.15); midnight sashimi (OS_Dish_Signature_MidnightSashimi, the hood
//    raw, sliced and laid round the plate like the hours of a dial; raw) and its eater can stay up past midnight for a
//    day (OS_PitMidnightAwake: rest falls 30% slower).
//  - OLD BLUE (14 Dec): old blue thermidor (OS_Dish_Signature_OldBlue, its tail meat back in its own half-shell under
//    a mustard cream, browned; cooked, a stove too) and its eater cooks a third faster for a day (OS_PitOldBlueThermidor:
//    CookSpeed +0.3); old blue odori (OS_Dish_Signature_OldBlueOdori, the tail raw, sliced in the shell, still blue;
//    raw) and its eater has a shell of their own for a day (OS_PitOldBlueShell: ArmorRating_Blunt +0.15).
//  - THE LAST EXPRESS (14 Dec): last express kabayaki (OS_Dish_Signature_LastExpress, long pieces on skewers, grilled and
//    glazed dark, laid like sleepers; cooked, a stove too) and its eater keeps to time for a day (OS_PitLastExpressTime:
//    MoveSpeed +0.4); last express usuzukuri (OS_Dish_Signature_LastExpressUsu, sliced thin as tickets and fanned on a black
//    plate; raw) and its eater has its headlamp for a day (OS_PitLastExpressHeadlamp: Sight +0.1).
//  - THE OLD LIGHT (14 Dec): old light ikayaki (OS_Dish_Signature_OldLight, rings of it grilled on skewers and brushed with
//    soy; cooked, a stove too) and its eater keeps the night watch for a day (OS_PitOldLightWatch: rest falls at three
//    fifths the rate); old light ika somen (OS_Dish_Signature_OldLightSomen, its mantle cut raw into threads as fine as
//    rays of light; raw) and its eater has its eye for a day (OS_PitOldLightEye: Sight +0.12).
//  - THE KNELL (14 Dec): knell nabe (OS_Dish_Signature_Knell, the bell's flesh simmered with tofu and greens in a riveted
//    iron pot; cooked, a stove too) and its eater is steadied for a day (OS_PitKnellHum: mental break threshold -0.06);
//    knell kurage (OS_Dish_Signature_KnellKurage, crisp raw strips with ponzu and sesame; raw) and its eater moves to the
//    beat for a day (OS_PitKnellBeat: move speed +0.3).
//  - THE SHOWCASE (14 Dec): showcase kani korokke (OS_Dish_Signature_Showcase, its claw meat in a white sauce, crumbed
//    and fried; cooked, a stove too) and its eater is the star of the collection for a day (OS_PitShowcaseStar: social
//    impact +0.2); showcase kani sashimi (OS_Dish_Signature_ShowcaseSashimi, the claw meat raw in long strands on shaved
//    ice; raw) and its eater sees as if through clean glass for a day (OS_PitShowcaseGlass: sight +0.12).
//  - THE OLD SOAK (14 Dec): old soak nabe (OS_Dish_Signature_OldSoak, its dark meat in a hot pot bubbling in a black
//    iron pot with tofu, leeks and shiitake; cooked, a stove too) and its eater is warm through for a day and throws off
//    a cold (OS_PitOldSoakWarm: immunity gain speed +0.15); old soak sashimi (OS_Dish_Signature_OldSoakSashimi, the dark
//    meat raw in slices on a frosted wave tile, ginger and soy; raw), a cold plunge after the hot, and its eater is
//    thick-skinned for a day (OS_PitOldSoakHide: pain shock threshold +0.1).
//  - THE HIGH DIVER (14 Dec): high diver ei-hire (OS_Dish_Signature_HighDiver, its wing cut in strips, dried on the lido's
//    terraces and grilled over charcoal till it curls, with mayonnaise and shichimi; cooked, a stove too) and its eater
//    has a spring in their step for a day (OS_PitHighDiverSpring: move speed +0.25); high diver sashimi
//    (OS_Dish_Signature_HighDiverSashimi, the wing raw, sliced across the grain to show its fan of rays, on crushed ice
//    with ponzu and yuzu; raw) and its eater has a high diver's nerve for a day (OS_PitHighDiverNerve: mental break
//    threshold -0.05).
//  - THE LEADING LADY (14 Dec): leading lady karaage (OS_Dish_Signature_LeadingLady, fillets dusted in potato starch and
//    fried, the spines snipped, the fried fins fanned round the plate like her costume, with ponzu; cooked, a stove too)
//    and its eater has star quality for a day (OS_PitLeadingLadyLimelight: social impact +0.2); leading lady usuzukuri
//    (OS_Dish_Signature_LeadingLadyUsu, the white flesh sliced so thin the plate shows through, laid in a fan, with
//    momiji oroshi and ponzu; raw) and its eater knows how to work a room for a day (OS_PitLeadingLadyPoise:
//    negotiation ability +0.15).
//  - THE PAINTED MARE (14 Dec): painted mare kabayaki (OS_Dish_Signature_PaintedMare, her flesh split and grilled over
//    charcoal in a sweet soy glaze, laid over rice in a lacquer box, with sansho; cooked, a stove too) and its eater goes
//    at everything at a gallop for a day (OS_PitPaintedMareGallop: moving +0.1); painted mare namerou
//    (OS_Dish_Signature_PaintedMareNamerou, her raw flesh chopped on the board with miso, ginger, spring onion and shiso
//    until it holds together; raw) and its eater would go round again for a day (OS_PitPaintedMareRound: mental break
//    threshold -0.04).
//  - THE ORCHARD FATHER (14 Dec): orchard father legs, steamed (OS_Dish_Signature_OrchardFather, his long legs steamed in
//    the shell and cracked, the meat pulled out in one white length and laid on ice with ponzu and grated daikon; cooked,
//    a stove too) and its eater has the long reach of a thing that tends a whole orchard for a day
//    (OS_PitOrchardFatherReach: manipulation +0.06); orchard father roe gunkan (OS_Dish_Signature_OrchardFatherGunkan, the
//    pink eggs off his egg-legs on rice in a band of nori; raw) and its eater shrugs off what would lay them low for a day
//    (OS_PitOrchardFatherBrood: immunity gain speed +0.15).
//  - THE CHAPERONE (14 Dec): the chaperone, salt-scrubbed and grilled (OS_Dish_Signature_Chaperone, her bitter slime
//    scrubbed off with coarse salt again and again, the flesh grilled over charcoal and glazed with sweet miso; cooked, a
//    stove too) and its eater has a voice that carries across a ballroom for a day (OS_PitChaperoneVoice: talking +0.1);
//    chaperone brocade nigiri (OS_Dish_Signature_ChaperoneNigiri, thin slices of her blue and orange skin cured in salt
//    to draw the bitterness, on rice; raw) and its eater carries themselves for a day as if a chaperone's eye were on
//    them (OS_PitChaperonePoise: social impact +0.15).
//  - THE MOURNER (14 Dec): mourner soup (OS_Dish_Signature_Mourner, her flesh boiled down with ginger and old wine
//    until the venom in the spines' roots cooks to nothing and only the sweetness is left; cooked, a stove too) and its
//    eater feels pain for a day as if through stone (OS_PitMournerNumb: pain x0.8); mourner usuzukuri
//    (OS_Dish_Signature_MournerSashimi, sliced so thin the plate shows through, fanned, with her blanched skin and her
//    liver; raw) and its eater has the stillness of stone for a day (OS_PitMournerStill: mental break threshold -0.04).
//  - THE BISHOP (14 Dec): salt-baked bishop (OS_Dish_Signature_Bishop, a whole side of him packed in a crust of the
//    cathedral's own salt and baked, the crust cracked open at the table; cooked, a stove too) and its eater's blood
//    keeps itself clean for a day the way nothing rots in the cathedral (OS_PitBishopPreserved: blood filtration +0.1);
//    bishop kobujime (OS_Dish_Signature_BishopKobujime, his white flesh cured between sheets of kelp until it takes a
//    faint rose, sliced thin; raw) and its eater takes everything in for a day like a novice at the catechism
//    (OS_PitBishopCatechism: learning +0.1).
//  - THE GLAZIER (14 Dec): glazed glazier (OS_Dish_Signature_Glazier, her arms grilled and brushed with tare again
//    and again until the lacquer is as hard and clear as the garden's glass; cooked, a stove too) and its eater sees
//    for a day as clearly as through her (OS_PitGlazierClear: sight +0.1); glazier sashimi
//    (OS_Dish_Signature_GlazierSashimi, her arms sliced raw and laid on a sheet of glass with yuzu, so clear only the
//    glint shows them; raw) and its eater has the glassblower's hands for a day (OS_PitGlazierHands: manipulation +0.08).
//  - THE SWALLOW (14 Dec): sea swallow tempura (OS_Dish_Signature_Swallow, its cerata stripped of the stings, every
//    finger battered and fried crisp and fanned out like a wing; cooked, a stove too) and its eater shrugs off poison for
//    a day the way it shrugs off a man o' war's (OS_PitSwallowProof: toxic resistance +0.1); swallow somen
//    (OS_Dish_Signature_SwallowSomen, its blue flesh cut into noodles fine as fishing line, in iced water; raw) and its
//    eater moves as light as a swallow for a day (OS_PitSwallowLight: moving +0.06).
//  - THE UNCLAIMED (14 Dec): unclaimed thermidor (OS_Dish_Signature_Unclaimed, the meat of its great claw baked back in
//    the claw with mustard and cheese and served in a hat box; cooked, a stove too) and its eater feels found for a day,
//    the way a lost thing does when it is claimed (OS_PitUnclaimedFound: mental break threshold -0.04); lost and found
//    chirashi (OS_Dish_Signature_UnclaimedChirashi, its soft tail meat raw over rice with everything else scattered
//    across it, never two of a kind; raw) and its eater takes in whatever they come across for a day
//    (OS_PitUnclaimedFoundAgain: learning +0.08).
//  - THE FIRMAMENT (14 Dec): star roe gunkan (OS_Dish_Signature_FirmamentGunkan, the gold roe from the root of each of
//    its five arms, raw, in a ring of nori round rice, five to a plate like the points of a star; raw) and its eater
//    sees as the stars do for a day (OS_PitFirmamentSight: sight +0.1); firmament tempura (OS_Dish_Signature_Firmament,
//    its fine curled arm tips battered and fried and scattered over a black plate like a night sky; cooked, a stove too)
//    and its eater's mind runs out among the stars for a day (OS_PitFirmamentMind: research +0.12).
//  - OLD BOGEY (14 Dec): old bogey kawa (OS_Dish_Signature_OldBogeyKawa, its loose grey skin, raw, sliced thin as paper
//    with ponzu and grated daikon; raw) and nothing in the dark frightens its eater for a day (OS_PitOldBogeyNerve:
//    mental break threshold -0.06); old bogey anko nabe (OS_Dish_Signature_OldBogey, its liver steamed and melted into
//    a hotpot of its own flesh with leeks and tofu; cooked, a stove too) and its eater sleeps like a child in a cradle
//    for a day (OS_PitOldBogeySleep: rest rate +25%).
//  - RETURN TO SENDER (14 Dec): return to sender usuzukuri (OS_Dish_Signature_ReturnToSenderUsu, its black pouch, raw,
//    sliced so thin the plate shows through and laid in a fan like envelopes; raw) and for a day whatever its eater
//    says reaches who it was meant for (OS_PitReturnToSenderWord: social impact +0.15); return to sender kabayaki
//    (OS_Dish_Signature_ReturnToSender, its long body split, grilled and glazed over charcoal, on rice in a lacquer box;
//    cooked, a stove too) and its eater walks like a postman with a round to finish for a day (OS_PitReturnToSenderRound:
//    move speed +0.4).
//  - THE OLD JAW'S HELMET AT A BAR (Helm, in the review chain): people stand in front of it and go quiet, critics too.
//    With the helmet (OS_PitOldJawHelm) in a bar's reach every diner thinks HelmStars better of the place; a critic or
//    a reviewer from the papers, who came to find fault, cannot bring themselves to give less than HelmFloor stars,
//    and the review says they stood in front of it a long time.
//  - THE LISTENER'S EAR AT A BAR (EarMusic, in MusicPct; Ear, in the review chain): the room goes quieter round it.
//    While the musician plays, the ear carries every note to every seat: diners wait EarMusic times as much longer
//    for the music. While nobody plays, the room is so still that the diners put their own ears to it and hear the
//    hollow moon: EarQuiet stars better, and the review says so. (13 Dec)
//  - ITS BELL AT A BAR (in Review): the Steeple Crab's bell (OS_PitSteepleBell) in a bar's reach is rung for every dish of
//    a leviathan served there: BellStars more, and the bar's name rises BellFame each time, and the review says so.
//  - THE LEVIATHAN MORIAWASE (cloud bar round, 13 Dec): a board of three portions (OS_Dish_Signature_Moriawase, at
//    either sushi counter, Cooking 12), each any leviathan's meat; the board keeps which went in (CompIngredients), and a
//    board of three different ones is the thing itself. Whoever eats it has a taste of each leviathan on it: that
//    leviathan's raw dish's gift for a quarter of a day (TasteTicks; a gift of that kind already running is left as it
//    was; the dishes' own messages held back, quiet), and a memory by how many (OS_PitThought_Moriawase, +4/+7/+10). At
//    a bar (Served in Serve, PlatterReview after Review): PlatterStars for each leviathan on the board, named in the
//    review; the first board of three a bar serves raises its name by PlatterFame; the Steeple Crab's bell is rung for
//    each. A diner asks for it only once three leviathans have been slain (Known).
// ErrorOnce 81241068-70, 81241077-78, 81241086-87 (87 in SushiBar.cs), 81241094-95 (95 in SushiBar.cs), 81241102-03
// (103 in SushiBar.cs), 81241109-10 (110 in SushiBar.cs), 81241119-20, 81241125, 81241134, 81241135-39 (all in
// SushiBar.cs), 81241162-63 (in SushiBar.cs), 81241164. Not tested in game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public static class PitLeviathanDishes
    {
        public const float DishStars = 0.75f, FirstFame = 4f, LureDraw = 1.4f;
        public const string ThiefsEyesDef = "OS_PitThiefsEyes", BrothDef = "OS_Dish_Signature_LanternBroth", LureDef = "OS_PitLanternLure";
        public const string StewDef = "OS_Dish_Signature_IceHoleStew", WarmthDef = "OS_PitIceHoleWarmth", TusksDef = "OS_PitGrottoTusks";
        public const float TuskStars = 0.2f, TuskWinter = 0.4f;
        public const string EscargotDef = "OS_Dish_Signature_Ironfoot", SmokedFootDef = "OS_Dish_Signature_VentSmokedFoot", IronBloodDef = "OS_PitIronBlood", FirmDef = "OS_PitIronfootFirm", OperculumDef = "OS_PitIronfootOperculum";
        public const float EscargotBlood = 0.25f, IronMend = 0.006f, OperculumStars = 0.2f, OperculumRound = 0.4f;
        public const string AmberSashimiDef = "OS_Dish_Signature_AmberSleeper", FirstSeaSoupDef = "OS_Dish_Signature_FirstSeaSoup", OlderCalmDef = "OS_PitOlderCalm", HaleDef = "OS_PitFirstSeaHale", LivingAmberDef = "OS_PitLivingAmber";
        public const float AmberStars = 0.2f, AmberLamplit = 0.4f;
        public const string BorerSashimiDef = "OS_Dish_Signature_WreckBorer", KeelSmokedDef = "OS_Dish_Signature_KeelSmoked", GrindDef = "OS_PitBorerGrind", HandsDef = "OS_PitShipwrightHands", BladesDef = "OS_PitBorerBlades";
        public const float BladesTip = 1.15f;
        public const string ViperSashimiDef = "OS_Dish_Signature_LashViper", HotpotDef = "OS_Dish_Signature_ViperHotpot", QuickDef = "OS_PitViperQuick", NumbDef = "OS_PitVenomNumb", ViperHeadDef = "OS_PitViperHead";
        public const float ViperPatience = 1.25f;
        public const string CrabNigiriDef = "OS_Dish_Signature_SteepleCrab", BellClawDef = "OS_Dish_Signature_BellClaw", HouseDef = "OS_PitHouseOnBack", BellVoiceDef = "OS_PitBellVoice", SteepleBellDef = "OS_PitSteepleBell";
        public const float BellStars = 0.3f, BellFame = 0.25f;
        public const string JawHelmDef = "OS_PitOldJawHelm", ListenerEarDef = "OS_PitListenerEar";
        public const float HelmStars = 0.2f, HelmFloor = 3f, EarMusic = 1.5f, EarQuiet = 0.3f;
        public const string JawRawDef = "OS_Dish_Signature_OldJaw", PlateRoastDef = "OS_Dish_Signature_PlateRoast", DeepTimeDef = "OS_PitDeepTime", BoneHideDef = "OS_PitBoneHide";
        public const string HoshiDef = "OS_Dish_Signature_ZodiacRay", CometSkewerDef = "OS_Dish_Signature_CometSkewer", StarReadDef = "OS_PitStarRead", CometFootDef = "OS_PitCometFoot", ZodiacChartDef = "OS_PitZodiacChart";
        public const float StarReadHurt = 0.5f, ChartNight = 0.4f, ChartDay = 0.15f;
        public const string KagamiDef = "OS_Dish_Signature_TheOther", TempuraDef = "OS_Dish_Signature_SilverskinTempura", UnreflectedDef = "OS_PitUnreflected", SilverskinDef = "OS_PitSilverskin", OtherFaceDef = "OS_PitOtherFace";
        public const float FaceStars = 0.15f, FaceSaw = 0.5f, FaceOdds = 8f;
        public const string PearlFlowerDef = "OS_Dish_Signature_Hoardmother", TakoyakiDef = "OS_Dish_Signature_Takoyaki", InkSlickDef = "OS_PitInkSlick", ManyHandsDef = "OS_PitManyHands";
        public const string StormSashimiDef = "OS_Dish_Signature_Stormwing", EiHireDef = "OS_Dish_Signature_EiHire", GroundedDef = "OS_PitGrounded", WindborneDef = "OS_PitWindborne";
        public const string ChoirSashimiDef = "OS_Dish_Signature_Cantor", ChoirBrothDef = "OS_Dish_Signature_ChoirBroth", SteadiedDef = "OS_PitSteadied", InTuneDef = "OS_PitInTune";
        public const string GlassSashimiDef = "OS_Dish_Signature_Lightcatcher", SmokedGlassDef = "OS_Dish_Signature_SmokedGlass", ClearEyedDef = "OS_PitClearEyed", SmokedLensDef = "OS_PitSmokedGlass";
        public const string BlackSashimiDef = "OS_Dish_Signature_PitchWyrm", KabayakiDef = "OS_Dish_Signature_WyrmKabayaki", PitchSkinDef = "OS_PitPitchSkin", WyrmStaminaDef = "OS_PitWyrmStamina";
        public const string RainbowSashimiDef = "OS_Dish_Signature_Smasher", ClubGrillDef = "OS_Dish_Signature_SmasherClaw", SixteenColoursDef = "OS_PitSixteenColours", SmasherFistDef = "OS_PitSmasherFist";
        public const string VesperSashimiDef = "OS_Dish_Signature_Vesper", BraisedCloakDef = "OS_Dish_Signature_VesperCloak", VesperEyesDef = "OS_PitVesperEyes", VesperSlowDef = "OS_PitVesperSlow";
        public const string ClearSashimiDef = "OS_Dish_Signature_Clearblood", SaltBakedDef = "OS_Dish_Signature_ClearbloodSalt", ClearColdDef = "OS_PitClearbloodCold", ClearHeartDef = "OS_PitClearbloodHeart";
        public const string PlumeSashimiDef = "OS_Dish_Signature_Fleeceworm", SpringBoiledDef = "OS_Dish_Signature_FleecewormBoiled", FleeceBreathDef = "OS_PitFleecewormBreath", FleeceHeatDef = "OS_PitFleecewormFleece";
        public const string TatakiDef = "OS_Dish_Signature_CinderIguana", FernSmokedDef = "OS_Dish_Signature_CinderIguanaSmoked", IguanaWarmDef = "OS_PitCinderIguanaWarmth", IguanaCalmDef = "OS_PitCinderIguanaCalm";
        public const string KurageDef = "OS_Dish_Signature_Chainmother", ShabuDef = "OS_Dish_Signature_ChainmotherShabu", ChainLightDef = "OS_PitChainmotherLight", ChainHandsDef = "OS_PitChainmotherHands";
        public const string UsuDef = "OS_Dish_Signature_Quern", EihireDef = "OS_Dish_Signature_QuernEihire", QuernGlideDef = "OS_PitQuernGlide", QuernGrindDef = "OS_PitQuernGrind";
        public const string TokorotenDef = "OS_Dish_Signature_Glory", NikogoriDef = "OS_Dish_Signature_GloryNikogori", GloryColoursDef = "OS_PitGloryColours", GloryClearDef = "OS_PitGloryClear";
        public const string RollmopsDef = "OS_Dish_Signature_Fourlegs", PottedDef = "OS_Dish_Signature_FourlegsPotted", FourlegsKeptDef = "OS_PitFourlegsKept", FourlegsFootingDef = "OS_PitFourlegsFooting";
        public const string TongueNigiriDef = "OS_Dish_Signature_Tongue", MawRamenDef = "OS_Dish_Signature_TongueRamen", TongueSilverDef = "OS_PitTongueSilver", TongueAppetiteDef = "OS_PitTongueAppetite";
        public const string DressedDef = "OS_Dish_Signature_Groundskeeper", ClawSashimiDef = "OS_Dish_Signature_GroundskeeperClaw", GroundskeeperFingersDef = "OS_PitGroundskeeperFingers", GroundskeeperYieldDef = "OS_PitGroundskeeperYield";
        public const string SkySearedDef = "OS_Dish_Signature_Skyhorn", MuktukDef = "OS_Dish_Signature_SkyhornMuktuk", SkyhornAimDef = "OS_PitSkyhornAim", SkyhornStealthDef = "OS_PitSkyhornStealth";
        public const string SounderAspicDef = "OS_Dish_Signature_Sounder", SounderSashimiDef = "OS_Dish_Signature_SounderSashimi", SounderSleepDef = "OS_PitSounderSleep", SounderYieldDef = "OS_PitSounderYield";
        public const string RoadRoastDef = "OS_Dish_Signature_RoadMother", RoadTartareDef = "OS_Dish_Signature_RoadMotherTartare", RoadJoyDef = "OS_PitRoadMotherJoy", RoadTameDef = "OS_PitRoadMotherTame";
        public const string OldBlueThermidorDef = "OS_Dish_Signature_OldBlue", OldBlueOdoriDef = "OS_Dish_Signature_OldBlueOdori", OldBlueCookDef = "OS_PitOldBlueThermidor", OldBlueShellDef = "OS_PitOldBlueShell";
        public const string OldLightYakiDef = "OS_Dish_Signature_OldLight", OldLightSomenDef = "OS_Dish_Signature_OldLightSomen", OldLightWatchDef = "OS_PitOldLightWatch", OldLightEyeDef = "OS_PitOldLightEye";
        public const string KnellNabeDef = "OS_Dish_Signature_Knell", KnellKurageDef = "OS_Dish_Signature_KnellKurage", KnellHumDef = "OS_PitKnellHum", KnellBeatDef = "OS_PitKnellBeat";
        public const string ShowcaseKorokkeDef = "OS_Dish_Signature_Showcase", ShowcaseSashimiDef = "OS_Dish_Signature_ShowcaseSashimi", ShowcaseStarDef = "OS_PitShowcaseStar", ShowcaseGlassDef = "OS_PitShowcaseGlass";
        public const string PaintedMareKabayakiDef = "OS_Dish_Signature_PaintedMare", PaintedMareNamerouDef = "OS_Dish_Signature_PaintedMareNamerou", PaintedMareGallopDef = "OS_PitPaintedMareGallop", PaintedMareRoundDef = "OS_PitPaintedMareRound";
        public const string SwallowTempuraDef = "OS_Dish_Signature_Swallow", SwallowSomenDef = "OS_Dish_Signature_SwallowSomen", SwallowProofDef = "OS_PitSwallowProof", SwallowLightDef = "OS_PitSwallowLight";
        public const string UnclaimedThermidorDef = "OS_Dish_Signature_Unclaimed", UnclaimedChirashiDef = "OS_Dish_Signature_UnclaimedChirashi", UnclaimedFoundDef = "OS_PitUnclaimedFound", UnclaimedAgainDef = "OS_PitUnclaimedFoundAgain";
        public const string FirmamentTempuraDef = "OS_Dish_Signature_Firmament", FirmamentGunkanDef = "OS_Dish_Signature_FirmamentGunkan", FirmamentSightDef = "OS_PitFirmamentSight", FirmamentMindDef = "OS_PitFirmamentMind";
        public const string SenderKabayakiDef = "OS_Dish_Signature_ReturnToSender", SenderUsuDef = "OS_Dish_Signature_ReturnToSenderUsu", SenderWordDef = "OS_PitReturnToSenderWord", SenderRoundDef = "OS_PitReturnToSenderRound";
        public const string BogeyNabeDef = "OS_Dish_Signature_OldBogey", BogeyKawaDef = "OS_Dish_Signature_OldBogeyKawa", BogeyNerveDef = "OS_PitOldBogeyNerve", BogeySleepDef = "OS_PitOldBogeySleep";
        public const string GlazierGlazedDef = "OS_Dish_Signature_Glazier", GlazierSashimiDef = "OS_Dish_Signature_GlazierSashimi", GlazierClearDef = "OS_PitGlazierClear", GlazierHandsDef = "OS_PitGlazierHands";
        public const string BishopBakedDef = "OS_Dish_Signature_Bishop", BishopKobujimeDef = "OS_Dish_Signature_BishopKobujime", BishopPreservedDef = "OS_PitBishopPreserved", BishopCatechismDef = "OS_PitBishopCatechism";
        public const string MournerSoupDef = "OS_Dish_Signature_Mourner", MournerSashimiDef = "OS_Dish_Signature_MournerSashimi", MournerNumbDef = "OS_PitMournerNumb", MournerStillDef = "OS_PitMournerStill";
        public const string ChaperoneGrillDef = "OS_Dish_Signature_Chaperone", ChaperoneNigiriDef = "OS_Dish_Signature_ChaperoneNigiri", ChaperoneVoiceDef = "OS_PitChaperoneVoice", ChaperonePoiseDef = "OS_PitChaperonePoise";
        public const string OrchardFatherLegsDef = "OS_Dish_Signature_OrchardFather", OrchardFatherGunkanDef = "OS_Dish_Signature_OrchardFatherGunkan", OrchardFatherReachDef = "OS_PitOrchardFatherReach", OrchardFatherBroodDef = "OS_PitOrchardFatherBrood";
        public const string LeadingLadyKaraageDef = "OS_Dish_Signature_LeadingLady", LeadingLadyUsuDef = "OS_Dish_Signature_LeadingLadyUsu", LeadingLadyLimelightDef = "OS_PitLeadingLadyLimelight", LeadingLadyPoiseDef = "OS_PitLeadingLadyPoise";
        public const string HighDiverEihireDef = "OS_Dish_Signature_HighDiver", HighDiverSashimiDef = "OS_Dish_Signature_HighDiverSashimi", HighDiverSpringDef = "OS_PitHighDiverSpring", HighDiverNerveDef = "OS_PitHighDiverNerve";
        public const string OldSoakNabeDef = "OS_Dish_Signature_OldSoak", OldSoakSashimiDef = "OS_Dish_Signature_OldSoakSashimi", OldSoakWarmDef = "OS_PitOldSoakWarm", OldSoakHideDef = "OS_PitOldSoakHide";
        public const string LastExpressKabayakiDef = "OS_Dish_Signature_LastExpress", LastExpressUsuDef = "OS_Dish_Signature_LastExpressUsu", LastExpressTimeDef = "OS_PitLastExpressTime", LastExpressLampDef = "OS_PitLastExpressHeadlamp";
        public const string MidnightBraiseDef = "OS_Dish_Signature_Midnight", MidnightSashimiDef = "OS_Dish_Signature_MidnightSashimi", MidnightWorkDef = "OS_PitMidnightBraise", MidnightAwakeDef = "OS_PitMidnightAwake";
        public const string ShusherTempuraDef = "OS_Dish_Signature_Shusher", ShusherSashimiDef = "OS_Dish_Signature_ShusherSashimi", ShusherLearnDef = "OS_PitShusherTempura", ShusherHushDef = "OS_PitShusherHush";
        public const string PuddingDef = "OS_Dish_Signature_Bloodletter", CarpaccioDef = "OS_Dish_Signature_BloodletterCarpaccio", BloodPuddingDef = "OS_PitBloodletterPudding", BloodThinDef = "OS_PitBloodletterThin";
        public const string AmaebiDef = "OS_Dish_Signature_Widower", WidowerHeadsDef = "OS_Dish_Signature_WidowerHeads", WidowerWarmDef = "OS_PitWidowerWarm", WidowerShellDef = "OS_PitWidowerShell";
        public const string HakarlDef = "OS_Dish_Signature_Undertaker", ThriceBoiledDef = "OS_Dish_Signature_UndertakerBoiled", UndertakerStomachDef = "OS_PitUndertakerStomach", UndertakerYearsDef = "OS_PitUndertakerYears";
        public const string UniDef = "OS_Dish_Signature_Barrenmaker", TestSteamedDef = "OS_Dish_Signature_BarrenmakerSteamed", UrchinGripDef = "OS_PitBarrenmakerGrip", UrchinSpinesDef = "OS_PitBarrenmakerSpines";
        public const string CheekSashimiDef = "OS_Dish_Signature_Skygazer", StarCrustDef = "OS_Dish_Signature_SkygazerCrust", SkyEyesDef = "OS_PitSkygazerSight", SkySparkDef = "OS_PitSkygazerSpark";
        public const string JellySaladDef = "OS_Dish_Signature_Shroud", CurtainNoodlesDef = "OS_Dish_Signature_ShroudNoodles", ShroudDriftDef = "OS_PitShroudDrift", ShroudNumbDef = "OS_PitShroudNumb";
        public const string SomenDef = "OS_Dish_Signature_Listener", EarCrispDef = "OS_Dish_Signature_EarCrisp", HushedDef = "OS_PitHushed", GoodListenerDef = "OS_PitGoodListener";
        static readonly Dictionary<string, string> owner = new Dictionary<string, string>
        {
            { "OS_Dish_Signature_LanternThief", "LanternThief" },
            { "OS_Dish_Signature_LanternBroth", "LanternThief" },
            { "OS_Dish_Signature_GrottoBull", "GrottoBull" },
            { "OS_Dish_Signature_IceHoleStew", "GrottoBull" },
            { "OS_Dish_Signature_Ironfoot", "Ironfoot" },
            { "OS_Dish_Signature_VentSmokedFoot", "Ironfoot" },
            { "OS_Dish_Signature_AmberSleeper", "AmberSleeper" },
            { "OS_Dish_Signature_FirstSeaSoup", "AmberSleeper" },
            { "OS_Dish_Signature_WreckBorer", "WreckBorer" },
            { "OS_Dish_Signature_KeelSmoked", "WreckBorer" },
            { "OS_Dish_Signature_LashViper", "LashViper" },
            { "OS_Dish_Signature_ViperHotpot", "LashViper" },
            { "OS_Dish_Signature_SteepleCrab", "SteepleCrab" },
            { "OS_Dish_Signature_BellClaw", "SteepleCrab" },
            { "OS_Dish_Signature_OldJaw", "OldJaw" },
            { "OS_Dish_Signature_PlateRoast", "OldJaw" },
            { "OS_Dish_Signature_Listener", "Listener" },
            { "OS_Dish_Signature_EarCrisp", "Listener" },
            { "OS_Dish_Signature_ZodiacRay", "ZodiacRay" },
            { "OS_Dish_Signature_CometSkewer", "ZodiacRay" },
            { "OS_Dish_Signature_TheOther", "TheOther" },
            { "OS_Dish_Signature_SilverskinTempura", "TheOther" },
            { "OS_Dish_Signature_Hoardmother", "Hoardmother" },
            { "OS_Dish_Signature_Takoyaki", "Hoardmother" },
            { "OS_Dish_Signature_Stormwing", "Stormwing" },
            { "OS_Dish_Signature_EiHire", "Stormwing" },
            { "OS_Dish_Signature_Cantor", "Cantor" },
            { "OS_Dish_Signature_ChoirBroth", "Cantor" },
            { "OS_Dish_Signature_CantorNigiri", "Cantor" }, { "OS_Dish_Signature_CantorTataki", "Cantor" },      // THE CANTOR'S TABLE (PitCantorDishes.cs)
            { "OS_Dish_Signature_CantorMarrow", "Cantor" }, { "OS_Dish_Signature_CantorNabe", "Cantor" },
            { "OS_Dish_Signature_CantorConsomme", "Cantor" }, { "OS_Dish_Signature_CantorAspic", "Cantor" },
            { "OS_Dish_Signature_CantorRequiem", "Cantor" },
            { "OS_Dish_Signature_Lightcatcher", "Lightcatcher" },
            { "OS_Dish_Signature_SmokedGlass", "Lightcatcher" },
            { "OS_Dish_Signature_PitchWyrm", "PitchWyrm" },
            { "OS_Dish_Signature_WyrmKabayaki", "PitchWyrm" },
            { "OS_Dish_Signature_Smasher", "Smasher" },
            { "OS_Dish_Signature_SmasherClaw", "Smasher" },
            { "OS_Dish_Signature_Shroud", "Shroud" },
            { "OS_Dish_Signature_ShroudNoodles", "Shroud" },
            { "OS_Dish_Signature_Vesper", "Vesper" },
            { "OS_Dish_Signature_VesperCloak", "Vesper" },
            { "OS_Dish_Signature_Clearblood", "Clearblood" },
            { "OS_Dish_Signature_ClearbloodSalt", "Clearblood" },
            { "OS_Dish_Signature_Fleeceworm", "Fleeceworm" },
            { "OS_Dish_Signature_FleecewormBoiled", "Fleeceworm" },
            { "OS_Dish_Signature_Skygazer", "Skygazer" },
            { "OS_Dish_Signature_SkygazerCrust", "Skygazer" },
            { "OS_Dish_Signature_Barrenmaker", "Barrenmaker" },
            { "OS_Dish_Signature_BarrenmakerSteamed", "Barrenmaker" },
            { "OS_Dish_Signature_CinderIguana", "CinderIguana" },
            { "OS_Dish_Signature_CinderIguanaSmoked", "CinderIguana" },
            { "OS_Dish_Signature_Chainmother", "Chainmother" },
            { "OS_Dish_Signature_ChainmotherShabu", "Chainmother" },
            { "OS_Dish_Signature_Quern", "Quern" },
            { "OS_Dish_Signature_QuernEihire", "Quern" },
            { "OS_Dish_Signature_Glory", "Glory" },
            { "OS_Dish_Signature_GloryNikogori", "Glory" },
            { "OS_Dish_Signature_Undertaker", "Undertaker" },
            { "OS_Dish_Signature_UndertakerBoiled", "Undertaker" },
            { "OS_Dish_Signature_Fourlegs", "Fourlegs" },
            { "OS_Dish_Signature_FourlegsPotted", "Fourlegs" },
            { "OS_Dish_Signature_Widower", "Widower" },
            { "OS_Dish_Signature_WidowerHeads", "Widower" },
            { "OS_Dish_Signature_RoadMother", "RoadMother" },
            { "OS_Dish_Signature_RoadMotherTartare", "RoadMother" },
            { "OS_Dish_Signature_Bloodletter", "Bloodletter" },
            { "OS_Dish_Signature_BloodletterCarpaccio", "Bloodletter" },
            { "OS_Dish_Signature_Shusher", "Shusher" },
            { "OS_Dish_Signature_ShusherSashimi", "Shusher" },
            { "OS_Dish_Signature_Midnight", "Midnight" },
            { "OS_Dish_Signature_OldBlue", "OldBlue" },
            { "OS_Dish_Signature_OldBlueOdori", "OldBlue" },
            { "OS_Dish_Signature_LastExpress", "LastExpress" },
            { "OS_Dish_Signature_LastExpressUsu", "LastExpress" },
            { "OS_Dish_Signature_OldLight", "OldLight" },
            { "OS_Dish_Signature_OldLightSomen", "OldLight" },
            { "OS_Dish_Signature_Knell", "Knell" },
            { "OS_Dish_Signature_KnellKurage", "Knell" },
            { "OS_Dish_Signature_Showcase", "Showcase" },
            { "OS_Dish_Signature_ShowcaseSashimi", "Showcase" },
            { "OS_Dish_Signature_OldSoak", "OldSoak" },
            { "OS_Dish_Signature_OldSoakSashimi", "OldSoak" },
            { "OS_Dish_Signature_HighDiver", "HighDiver" },
            { "OS_Dish_Signature_HighDiverSashimi", "HighDiver" },
            { "OS_Dish_Signature_LeadingLady", "LeadingLady" },
            { "OS_Dish_Signature_LeadingLadyUsu", "LeadingLady" },
            { "OS_Dish_Signature_PaintedMare", "PaintedMare" },
            { "OS_Dish_Signature_PaintedMareNamerou", "PaintedMare" },
            { "OS_Dish_Signature_OrchardFather", "OrchardFather" },
            { "OS_Dish_Signature_OrchardFatherGunkan", "OrchardFather" },
            { "OS_Dish_Signature_Chaperone", "Chaperone" },
            { "OS_Dish_Signature_Bishop", "Bishop" },
            { "OS_Dish_Signature_BishopKobujime", "Bishop" },
            { "OS_Dish_Signature_Glazier", "Glazier" },
            { "OS_Dish_Signature_GlazierSashimi", "Glazier" },
            { "OS_Dish_Signature_Swallow", "Swallow" },
            { "OS_Dish_Signature_SwallowSomen", "Swallow" },
            { "OS_Dish_Signature_Unclaimed", "Unclaimed" },
            { "OS_Dish_Signature_UnclaimedChirashi", "Unclaimed" },
            { "OS_Dish_Signature_Firmament", "Firmament" },
            { "OS_Dish_Signature_FirmamentGunkan", "Firmament" },
            { "OS_Dish_Signature_OldBogey", "OldBogey" },
            { "OS_Dish_Signature_OldBogeyKawa", "OldBogey" },
            { "OS_Dish_Signature_ReturnToSender", "ReturnToSender" },
            { "OS_Dish_Signature_ReturnToSenderUsu", "ReturnToSender" },
            { "OS_Dish_Signature_Mourner", "Mourner" },
            { "OS_Dish_Signature_MournerSashimi", "Mourner" },
            { "OS_Dish_Signature_ChaperoneNigiri", "Chaperone" },
            { "OS_Dish_Signature_MidnightSashimi", "Midnight" },
            { "OS_Dish_Signature_Sounder", "Sounder" },
            { "OS_Dish_Signature_SounderSashimi", "Sounder" },
            { "OS_Dish_Signature_Skyhorn", "Skyhorn" },
            { "OS_Dish_Signature_SkyhornMuktuk", "Skyhorn" },
            { "OS_Dish_Signature_Groundskeeper", "Groundskeeper" },
            { "OS_Dish_Signature_GroundskeeperClaw", "Groundskeeper" },
            { "OS_Dish_Signature_Tongue", "Tongue" },
            { "OS_Dish_Signature_TongueRamen", "Tongue" },
        };

        public static PitLeviathan Of(ThingDef dish)
        {
            string key;
            if (dish == null || !owner.TryGetValue(dish.defName, out key)) return null;
            for (int i = 0; i < PitLeviathan.All.Count; i++) if (PitLeviathan.All[i].Key == key) return PitLeviathan.All[i];
            return null;
        }

        public static bool Known(ThingDef dish)
        {
            if (dish != null && dish.defName == PlatterDef)      // THE LEVIATHAN MORIAWASE: asked for once three of them have been slain
            {
                int slain = 0;
                for (int i = 0; i < PitLeviathan.All.Count; i++) { PitLeviathanRecord rec = PitLeviathans.Rec(PitLeviathan.All[i].Key); if (rec != null && rec.slain > 0) slain++; }
                return slain >= 3;
            }
            PitLeviathan l = Of(dish);
            if (l == null) return true;
            PitLeviathanRecord r = PitLeviathans.Rec(l.Key);
            return r != null && r.slain > 0;
        }

        public static float Review(Building_SushiBar bar, ThingDef dish, float stars, ref string why)
        {
            PitLeviathan l = Of(dish);
            if (l == null || bar == null) return stars;
            why += ", a dish of " + l.Name + ", which almost nobody alive has eaten";
            PitLeviathans g = PitLeviathans.Get;
            if (g != null)
            {
                if (g.barServed == null) g.barServed = new List<string>();
                string k = bar.thingIDNumber + ":" + l.Key;
                if (!g.barServed.Contains(k))
                {
                    g.barServed.Add(k);
                    bar.reputation = Mathf.Min(100f, bar.reputation + FirstFame);
                    Messages.Message(bar.LabelCap + " has served its first dish of " + l.Name + ". Word goes round faster than the plates: its name rises by " + FirstFame.ToString("0") + ".", new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            try       // the Steeple Crab's bell, rung for every dish of a leviathan
            {
                if (bar.Spawned && bar.InReach(SteepleBellDef) != null)
                {
                    why += ", and the Steeple Crab's bell by the counter was rung for the plate, as it is for every dish of a leviathan";
                    bar.reputation = Mathf.Min(100f, bar.reputation + BellFame);
                    SoundDef bell = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Bar_Bell");
                    if (bell != null) bell.PlayOneShot(new TargetInfo(bar.Position, bar.Map));
                    stars += BellStars;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Steeple Crab's bell at a bar: " + e, 81241120); }
            try { stars += CantorDishes.Review(bar, dish, ref why); }      // THE CANTOR'S TABLE (PitCantorDishes.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Cantor's table at a bar: " + e, 81241822); }
            return stars + DishStars;
        }

        public static void Ate(Pawn p, Thing eaten)
        {
            if (p == null || eaten == null || p.health == null) return;
            if (eaten.def.defName == PlatterDef) { PlatterAte(p, eaten); return; }      // THE LEVIATHAN MORIAWASE
            AteDef(p, eaten.def.defName);
        }

        // what eating a leviathan's dish does, by the dish's defName (the moriawase calls it for each leviathan on it)
        static void AteDef(Pawn p, string dn)
        {
            if (dn == StewDef) { Warmed(p); return; }
            if (dn == EscargotDef || dn == SmokedFootDef) { IronfootAte(p, dn == EscargotDef); return; }
            if (dn == AmberSashimiDef || dn == FirstSeaSoupDef) { SleeperAte(p, dn == AmberSashimiDef); return; }
            if (dn == BorerSashimiDef || dn == KeelSmokedDef) { BorerAte(p, dn == BorerSashimiDef); return; }
            if (dn == ViperSashimiDef || dn == HotpotDef) { ViperAte(p, dn == ViperSashimiDef); return; }
            if (dn == CrabNigiriDef || dn == BellClawDef) { CrabAte(p, dn == CrabNigiriDef); return; }
            if (dn == JawRawDef || dn == PlateRoastDef) { JawAte(p, dn == JawRawDef); return; }
            if (dn == SomenDef || dn == EarCrispDef) { ListenerAte(p, dn == SomenDef); return; }
            if (dn == HoshiDef || dn == CometSkewerDef) { RayAte(p, dn == HoshiDef); return; }
            if (dn == KagamiDef || dn == TempuraDef) { OtherAte(p, dn == KagamiDef); return; }
            if (dn == PearlFlowerDef || dn == TakoyakiDef) { HoardAte(p, dn == PearlFlowerDef); return; }
            if (dn == StormSashimiDef || dn == EiHireDef) { StormAte(p, dn == StormSashimiDef); return; }
            if (dn == ChoirSashimiDef || dn == ChoirBrothDef) { CantorAte(p, dn == ChoirSashimiDef); CantorDishes.Ate(p, dn, quiet); return; }
            if (CantorDishes.Is(dn)) { CantorDishes.Ate(p, dn, quiet); return; }      // THE CANTOR'S TABLE (PitCantorDishes.cs)
            if (dn == GlassSashimiDef || dn == SmokedGlassDef) { LightcatcherAte(p, dn == GlassSashimiDef); return; }
            if (dn == BlackSashimiDef || dn == KabayakiDef) { WyrmAte(p, dn == BlackSashimiDef); return; }
            if (dn == RainbowSashimiDef || dn == ClubGrillDef) { SmasherAte(p, dn == RainbowSashimiDef); return; }
            if (dn == JellySaladDef || dn == CurtainNoodlesDef) { ShroudAte(p, dn == JellySaladDef); return; }
            if (dn == VesperSashimiDef || dn == BraisedCloakDef) { VesperAte(p, dn == VesperSashimiDef); return; }
            if (dn == ClearSashimiDef || dn == SaltBakedDef) { ClearbloodAte(p, dn == ClearSashimiDef); return; }
            if (dn == PlumeSashimiDef || dn == SpringBoiledDef) { FleecewormAte(p, dn == PlumeSashimiDef); return; }
            if (dn == CheekSashimiDef || dn == StarCrustDef) { SkygazerAte(p, dn == CheekSashimiDef); return; }
            if (dn == UniDef || dn == TestSteamedDef) { BarrenmakerAte(p, dn == UniDef); return; }
            if (dn == TatakiDef || dn == FernSmokedDef) { IguanaAte(p, dn == TatakiDef); return; }
            if (dn == KurageDef || dn == ShabuDef) { ChainmotherAte(p, dn == KurageDef); return; }
            if (dn == UsuDef || dn == EihireDef) { QuernAte(p, dn == UsuDef); return; }
            if (dn == TokorotenDef || dn == NikogoriDef) { GloryAte(p, dn == TokorotenDef); return; }
            if (dn == HakarlDef || dn == ThriceBoiledDef) { UndertakerAte(p, dn == HakarlDef); return; }
            if (dn == RollmopsDef || dn == PottedDef) { FourlegsAte(p, dn == RollmopsDef); return; }
            if (dn == AmaebiDef || dn == WidowerHeadsDef) { WidowerAte(p, dn == AmaebiDef); return; }
            if (dn == RoadRoastDef || dn == RoadTartareDef) { RoadMotherAte(p, dn == RoadTartareDef); return; }
            if (dn == PuddingDef || dn == CarpaccioDef) { BloodletterAte(p, dn == CarpaccioDef); return; }
            if (dn == ShusherTempuraDef || dn == ShusherSashimiDef) { ShusherAte(p, dn == ShusherSashimiDef); return; }
            if (dn == MidnightBraiseDef || dn == MidnightSashimiDef) { MidnightAte(p, dn == MidnightSashimiDef); return; }
            if (dn == OldBlueThermidorDef || dn == OldBlueOdoriDef) { OldBlueAte(p, dn == OldBlueOdoriDef); return; }
            if (dn == LastExpressKabayakiDef || dn == LastExpressUsuDef) { LastExpressAte(p, dn == LastExpressUsuDef); return; }
            if (dn == OldLightYakiDef || dn == OldLightSomenDef) { OldLightAte(p, dn == OldLightSomenDef); return; }
            if (dn == KnellNabeDef || dn == KnellKurageDef) { KnellAte(p, dn == KnellKurageDef); return; }
            if (dn == ShowcaseKorokkeDef || dn == ShowcaseSashimiDef) { ShowcaseAte(p, dn == ShowcaseSashimiDef); return; }
            if (dn == OldSoakNabeDef || dn == OldSoakSashimiDef) { OldSoakAte(p, dn == OldSoakSashimiDef); return; }
            if (dn == HighDiverEihireDef || dn == HighDiverSashimiDef) { HighDiverAte(p, dn == HighDiverSashimiDef); return; }
            if (dn == LeadingLadyKaraageDef || dn == LeadingLadyUsuDef) { LeadingLadyAte(p, dn == LeadingLadyUsuDef); return; }
            if (dn == PaintedMareKabayakiDef || dn == PaintedMareNamerouDef) { PaintedMareAte(p, dn == PaintedMareNamerouDef); return; }
            if (dn == OrchardFatherLegsDef || dn == OrchardFatherGunkanDef) { OrchardFatherAte(p, dn == OrchardFatherGunkanDef); return; }
            if (dn == SwallowTempuraDef || dn == SwallowSomenDef) { SwallowAte(p, dn == SwallowSomenDef); return; }
            if (dn == UnclaimedThermidorDef || dn == UnclaimedChirashiDef) { UnclaimedAte(p, dn == UnclaimedChirashiDef); return; }
            if (dn == FirmamentTempuraDef || dn == FirmamentGunkanDef) { FirmamentAte(p, dn == FirmamentGunkanDef); return; }
            if (dn == BogeyNabeDef || dn == BogeyKawaDef) { OldBogeyAte(p, dn == BogeyKawaDef); return; }
            if (dn == SenderKabayakiDef || dn == SenderUsuDef) { ReturnToSenderAte(p, dn == SenderUsuDef); return; }
            if (dn == GlazierGlazedDef || dn == GlazierSashimiDef) { GlazierAte(p, dn == GlazierSashimiDef); return; }
            if (dn == BishopBakedDef || dn == BishopKobujimeDef) { BishopAte(p, dn == BishopKobujimeDef); return; }
            if (dn == MournerSoupDef || dn == MournerSashimiDef) { MournerAte(p, dn == MournerSashimiDef); return; }
            if (dn == ChaperoneGrillDef || dn == ChaperoneNigiriDef) { ChaperoneAte(p, dn == ChaperoneNigiriDef); return; }
            if (dn == SounderAspicDef || dn == SounderSashimiDef) { SounderAte(p, dn == SounderSashimiDef); return; }
            if (dn == SkySearedDef || dn == MuktukDef) { SkyhornAte(p, dn == MuktukDef); return; }
            if (dn == DressedDef || dn == ClawSashimiDef) { GroundskeeperAte(p, dn == ClawSashimiDef); return; }
            if (dn == TongueNigiriDef || dn == MawRamenDef) { TongueAte(p, dn == TongueNigiriDef); return; }
            if (dn != BrothDef) return;
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(ThiefsEyesDef);
            if (h == null) return;
            Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
            if (had != null) p.health.RemoveHediff(had);
            p.health.AddHediff(h);
            if (p.Spawned && !quiet) Messages.Message(p.LabelShort + " has the thief's eyes: for a day the dark is nothing to them, and a Lantern Thief would look straight through them.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
        }

        // ice-hole stew: the chill goes, and the bull's warmth stays a day
        static void Warmed(Pawn p)
        {
            try
            {
                Hediff cold = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
                if (cold != null) p.health.RemoveHediff(cold);
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(WarmthDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (p.Spawned && !quiet) Messages.Message(p.LabelShort + " has eaten ice-hole stew and is warm to the bones: for a day the cold will not get into them" + (cold != null ? ", and the chill they had is gone." : "."), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] ice-hole stew warming: " + e, 81241077); }
        }

        // the Ironfoot's dishes: the escargot's iron for the blood, the smoked foot's firmness
        static void IronfootAte(Pawn p, bool escargot)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(escargot ? IronBloodDef : FirmDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!escargot)
                {
                    if (p.Spawned && !quiet) Messages.Message(p.LabelShort + " has eaten the Ironfoot's smoked foot, and for a day something of its hide is in them: blows land a little softer.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
                Hediff lost = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.BloodLoss);
                if (lost != null) lost.Severity = Mathf.Max(0f, lost.Severity - EscargotBlood);
                if (p.Spawned && !quiet) Messages.Message(p.LabelShort + " has eaten ironfoot escargot, and the iron the Ironfoot grazed off the vents is in their blood: for a day what blood they lose comes back fast" + (lost != null ? ", and they are less pale already." : "."), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Ironfoot's dishes: " + e, 81241086); }
        }

        // the Amber Sleeper's dishes: the sashimi's calm, the soup's health
        // the Wreck-Borer's dishes: the sashimi's grind, the smoked borer's hands
        static void BorerAte(Pawn p, bool sashimi)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(sashimi ? GrindDef : HandsDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (sashimi) Messages.Message(p.LabelShort + " has eaten borer sashimi, and for a day they have the borer's grind in them: rock gives before them as oak gave before it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten keel-smoked borer, smoked over the keel it was boring, and for a day they have a shipwright's hands.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Wreck-Borer's dishes: " + e, 81241102); }
        }

        // the Lash Viper's dishes: the sashimi's quickness, the hotpot's numbness
        static void ViperAte(Pawn p, bool sashimi)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(sashimi ? QuickDef : NumbDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (sashimi) Messages.Message(p.LabelShort + " has eaten lash viper sashimi, a touch of its venom on every slice, and their lips have gone quiet: for a day they have something of the viper's quickness.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten lash viper hotpot, its venom cooked down to nothing but the numbness, and for a day what hurts hurts much less.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Lash Viper's dishes: " + e, 81241109); }
        }

        // the Steeple Crab's dishes: the nigiri's strong back, the claw's voice
        static void CrabAte(Pawn p, bool nigiri)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(nigiri ? HouseDef : BellVoiceDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (nigiri) Messages.Message(p.LabelShort + " has eaten steeple crab nigiri off a slate from its spire, and for a day they could carry a house on their back: they carry half as much again.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten the Steeple Crab's claw, cracked at the table with a blow that rang like a bell, and for a day they talk the way it rang: people listen.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Steeple Crab's dishes: " + e, 81241119); }
        }

        // the Hoardmother's dishes: the pearl flower's slickness, the takoyaki's many hands
        static void HoardAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? InkSlickDef : ManyHandsDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten the Hoardmother's pearl flower, eight scored petals of her round a single pearl, and for a day they are as slick as she is: her arms cannot keep hold of them and her ink cannot blind them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten garden takoyaki, a piece of the Hoardmother's arm in every ball, and for a day it is as if they had more hands than two: they work faster at everything.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Hoardmother's dishes: " + e, 81241381); }
        }

        // the Stormwing's dishes: the usuzukuri grounds them, the ei-hire makes them windborne
        static void StormAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? GroundedDef : WindborneDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten storm usuzukuri, the Stormwing cut so thin the plate shows through, and their tongue still tingles with it: for a day they are grounded, and lightning goes through them into the floor.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten storm ei-hire, the Stormwing's wing dried in the wind and grilled till it curled, and for a day they are windborne: quicker on their feet, and no gust can throw them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Stormwing's dishes: " + e, 81241389); }
        }

        // the Cantor's dishes: the usuzukuri steadies them, the broth puts them in tune with it
        static void CantorAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? SteadiedDef : InTuneDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten choir usuzukuri, the Cantor's white throat cut thin and laid in rows like the stalls, and for a day they are steadied: its notes go through them and do not shake them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has drunk choir broth, the Cantor's bones boiled for a day till the broth went white, and for a day they are in tune with it: its breath cannot draw them in, and they sing better than they ever have.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Cantor's dishes: " + e, 81241398); }
        }

        // the Lightcatcher's dishes: the sashimi makes them clear-eyed, the yaki smokes them like a lens
        static void LightcatcherAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? ClearEyedDef : SmokedLensDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten glass sashimi, the Lightcatcher's clear flesh cut in cubes like cut crystal on shaved ice, and for a day they are clear-eyed: they see the light coming before it comes, and the glass spires do not throw it at them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten smoked-glass yaki, the Lightcatcher's flesh grilled over charcoal till it went dark and smoky like a smoked lens, and for a day the light goes through them dimmed: its beams burn them less.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Lightcatcher's dishes: " + e, 81241404); }
        }

        // the Pitch Wyrm's dishes: the black sashimi's pitch skin, the kabayaki's stamina
        static void WyrmAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? PitchSkinDef : WyrmStaminaDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (raw)
                {
                    HediffDef stuck = DefDatabase<HediffDef>.GetNamedSilentFail(PitchWyrm.StuckDef);
                    Hediff on = stuck == null ? null : p.health.hediffSet.GetFirstHediffOfDef(stuck);
                    if (on != null) p.health.RemoveHediff(on);
                }
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten black sashimi, the Pitch Wyrm's white flesh cut with the jet-black skin left on, and for a day they have a pitch skin: no tar holds them, and the wyrm's fire has nothing on them to catch.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten the Pitch Wyrm's kabayaki, grilled and glazed as eel is on the hottest day of the year, and for a day they have the stamina of it: they tire a third slower and work a tenth faster.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Pitch Wyrm's dishes: " + e, 81241414); }
        }

        // the Smasher's dishes: the rainbow sashimi's sixteen colours, the grilled club's fist
        static void SmasherAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? SixteenColoursDef : SmasherFistDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten rainbow sashimi, the Smasher's sweet flesh laid out on the plates of its shell in the order of their colours, and for a day they see sixteen colours where they saw three: its flash cannot dazzle them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten the Smasher's club, cracked open and grilled with butter, and for a day they have its fist: what they hit, they hit the harder.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Smasher's dishes: " + e, 81241421); }
        }

        // the Shroud's dishes: the jelly salad's drift, the curtain noodles' numbness
        static void ShroudAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? ShroudDriftDef : ShroudNumbDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten phantom jelly salad, the Shroud's bell cut in crunchy ribbons and dressed cold with sesame and black vinegar, and for a day they are as light as a drifting jelly: they move the faster for it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten the Shroud's curtain noodles, its arms cut long in a hot chilli broth, and for a day they are numb the way its sting leaves a diver: pain does not drop them so easily.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Shroud's dishes: " + e, 81241431); }
        }

        // the Vesper's dishes: the sashimi's eyes, the braised cloak's slow blood
        static void VesperAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? VesperEyesDef : VesperSlowDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten vesper sashimi, the Vesper's mantle sliced thin and flecked with the blue of its lights, and for a day they have eyes like its own: they see the further and the sharper for it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten the Vesper's cloak, braised slow in red wine until it is soft, and for a day they have its slow blood, the slowest of any squid's: they hardly get hungry at all.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Vesper's dishes: " + e, 81241439); }
        }

        // the Clearblood's dishes: the sashimi's cold blood, the salt-baked side's slow heart
        static void ClearbloodAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? ClearColdDef : ClearHeartDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten clearblood sashimi, sliced so thin the plate showed through, and for a day they have the Clearblood's cold blood, with antifreeze in it: they do not mind the cold.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten salt-baked clearblood, the crust cracked open at the table, and for a day they have the Clearblood's slow heart, which beats twice a minute and which nothing hurries: they are hard to upset.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Clearblood's dishes: " + e, 81241455); }
        }

        // the Fleeceworm's dishes: the plume sashimi's great breath, the spring-boiled length's fleece
        static void FleecewormAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? FleeceBreathDef : FleeceHeatDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten the Fleeceworm's red plumes raw, feathered and cold on the ice, and for a day they have its great breath: they breathe deep and slow and never run short.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten spring-boiled fleeceworm, that smelt of struck matches in the pot and tastes of nothing of the kind, and for a day they have its fleece: the heat does not get at them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Fleeceworm's dishes: " + e, 81241465); }
        }

        // the Skygazer's dishes: the cheek sashimi's eyes, the star crust's spark
        static void SkygazerAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? SkyEyesDef : SkySparkDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten the Skygazer's cheek raw, sweet as crab on its black slate speckled with salt, and for a day they have its eyes: they see a long way, and in the dark.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten star-crusted skygazer, cracked out of its black crust at the table, and for a day they have its spark: their hands are quick, and something behind their eyes hums.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Skygazer's dishes: " + e, 81241475); }
        }

        // the Barrenmaker's dishes: the uni's grip, the steamed roe's prickles
        static void BarrenmakerAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? UrchinGripDef : UrchinSpinesDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten the Barrenmaker's roe raw, golden and soft as custard in its band of nori, and tasting of the whole sea at once, and for a day they have its grip: what they take hold of stays held.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten barrenmaker roe steamed in a cup of its own violet shell, with kelp, and for a day they have its prickles: whatever cuts at them finds them hard to get at.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Barrenmaker's dishes: " + e, 81241485); }
        }

        // the Quern's dishes: the usuzukuri's glide, the eihire's grind
        // Old Fourlegs' dishes: the rollmops keep their eater, the potted flesh puts four feet under them
        static void FourlegsAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? FourlegsKeptDef : FourlegsFootingDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten fourlegs rollmops, Old Fourlegs' fillets cured in its own lake's brine and rolled round onion, and for a day the brine keeps them as it keeps everything: they will hardly be hungry.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten potted fourlegs, Old Fourlegs' flesh cooked slowly in its own oil and sealed in a pickler's crock, spread thick on dark bread, and for a day they walk as if they had four feet under them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Old Fourlegs' dishes: " + e, 81241543); }
        }

        // the Tongue's dishes: the nigiri's silver tongue, the ramen's appetite
        static void TongueAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? TongueSilverDef : TongueAppetiteDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten tongue nigiri, the Tongue's tail meat raw over rice, sweet as lobster, and for a day their own tongue is silver: whatever they say comes out right.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten maw ramen, the Tongue boiled in its own shell to a white broth, and for a day they eat like the black maw, everything that comes in going down fast.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Tongue's dishes: " + e, 81241561); }
        }

        // the Groundskeeper's dishes: the claw's yield, the dressed crab's green fingers
        static void GroundskeeperAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? GroundskeeperYieldDef : GroundskeeperFingersDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten groundskeeper claw sashimi, the great claw's meat raw over ice, sweet and cold, and for a day whatever they grow gives them more.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten dressed groundskeeper, its meat picked and dressed back in the shell with garden herbs, and for a day they have green fingers.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Groundskeeper's dishes: " + e, 81241570); }
        }

        // the Skyhorn's dishes: the muktuk's stealth, the seared loin's quick aim
        static void SkyhornAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? SkyhornStealthDef : SkyhornAimDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten skyhorn muktuk, the skin and the fat under it raw in cubes, the old food of the far north, and for a day they hunt the way the watchers did, unseen.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten seared skyhorn, the dark loin seared at the edges and sliced, and for a day their aim is quick.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Skyhorn's dishes: " + e, 81241580); }
        }

        // the Sounder's dishes: the sashimi's yield, the aspic's deep sleep
        static void SounderAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? SounderYieldDef : SounderSleepDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten sounder sashimi, the raw flesh so soft and clear it melted on the slate, and for a day whatever they dig out of the rock gives them more.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten sounder aspic, the leviathan set in its own clear jelly, trembling on the plate, and for a day they will sleep as deep as the unbottom.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Sounder's dishes: " + e, 81241589); }
        }

        // Old Blue's dishes: the thermidor's quick hands, the odori's shell
        static void OldBlueAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? OldBlueShellDef : OldBlueCookDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten old blue odori, raw in the shell and still blue, and for a day they have a shell of their own: knocks glance off them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten old blue thermidor in its own half-shell, and for a day they cook a third faster, as if the whole kitchen were behind them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Old Blue's dishes: " + e, 81241641); }
        }

        // the Last Express's dishes: the kabayaki's keeping to time, the usuzukuri's headlamp
        static void LastExpressAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? LastExpressLampDef : LastExpressTimeDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten last express usuzukuri, sliced thin as tickets, and for a day they have its headlamp: they see further, and clearer.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten last express kabayaki, grilled and glazed and laid like sleepers, and for a day they keep to time: they get everywhere quicker.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Last Express's dishes: " + e, 81241648); }
        }

        // the Old Light's dishes: the ikayaki's night watch, the somen's eye
        static void OldLightAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? OldLightEyeDef : OldLightWatchDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten old light ika somen, cut into threads as fine as rays of light, and for a day they have its eye: they see further, and clearer, the way a keeper does from the gallery.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten old light ikayaki, grilled in rings and brushed with soy, and for a day they keep the night watch: they tire slower, the way a keeper does who sits up with the lamp.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Old Light's dishes: " + e, 81241657); }
        }

        // the Knell's dishes: the nabe's long hum, the kurage's beat
        static void KnellAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? KnellBeatDef : KnellHumDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten knell kurage, the bell's flesh cut raw into crisp strips with ponzu, and for a day they move to the beat of it, quick and even, the way a ringer's feet keep time.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten knell nabe, simmered in the riveted iron pot with tofu and greens, and for a day they are steadied, the way a bell's long hum steadies everyone who hears it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Knell's dishes: " + e, 81241664); }
        }

        // the Old Soak's dishes: the nabe's warmth, the sashimi's thick skin
        static void OldSoakAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? OldSoakHideDef : OldSoakWarmDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten old soak sashimi, the dark meat raw in slices on a frosted tile, a cold plunge after the hot, and for a day they are thick-skinned: it takes a lot more to knock them down.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten old soak nabe, the dark meat bubbling in an iron pot with tofu, leeks and shiitake, and for a day they are warm right through, the way a long hot soak leaves you, and any cold they had is on its way out.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Old Soak's dishes: " + e, 81241682); }
        }

        // the High Diver's dishes: the ei-hire's spring, the sashimi's nerve
        static void HighDiverAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? HighDiverNerveDef : HighDiverSpringDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten high diver sashimi, the wing raw and sliced across the grain so every slice shows its fan of rays, on crushed ice with ponzu, and for a day they have a high diver's nerve: they do not look down.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten high diver ei-hire, strips of the wing dried in the sun and grilled till they curl, with mayonnaise and shichimi, and for a day they have a spring in their step, as if they were always about to go off the top board.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the High Diver's dishes: " + e, 81241689); }
        }

        // the Swallow's dishes: the tempura's proof against poison, the somen's lightness
        static void SwallowAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? SwallowLightDef : SwallowProofDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten swallow somen, its blue flesh cut into noodles as fine as fishing line, and for a day they move as light as a swallow.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten sea swallow tempura, its fingers stripped of the stings and fried crisp, and for a day poison runs off them the way a man o' war's runs off a swallow.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Swallow's dishes: " + e, 81241758); }
        }

        // the Unclaimed's dishes: the thermidor's being found, the chirashi's taking in
        static void UnclaimedAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? UnclaimedAgainDef : UnclaimedFoundDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten lost and found chirashi, the Unclaimed's soft tail raw over rice with everything else scattered across it, never two of a kind, and for a day they take in whatever they come across.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten unclaimed thermidor, the meat of its great claw baked back in the claw with mustard and cheese and brought to them in a hat box, and for a day they feel found, the way a lost thing does when somebody comes for it at last.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Unclaimed's dishes: " + e, 81241766); }
        }

        // the Firmament's dishes: the gunkan's starsight, the tempura's mind among the stars
        static void FirmamentAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? FirmamentSightDef : FirmamentMindDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten star roe gunkan, the Firmament's gold roe in a ring of nori, five to a plate like the points of a star, and for a day they see as the stars do.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten firmament tempura, the Firmament's curled arm tips fried and scattered over a black plate like a night sky, and for a day their mind runs out among the stars.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Firmament's dishes: " + e, 81241775); }
        }

        // Old Bogey's dishes: the kawa's nerve in the dark, the nabe's sleep like a child's
        static void OldBogeyAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? BogeyNerveDef : BogeySleepDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten old bogey kawa, the thing under the bed's grey skin sliced thin as paper with ponzu, and for a day nothing in the dark frightens them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten old bogey anko nabe, its liver melted into a hotpot of its own flesh, and for a day they will sleep like a child in a cradle.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Old Bogey's dishes: " + e, 81241786); }
        }

        // Return to Sender's dishes: the usuzukuri's word that arrives, the kabayaki's postman's round
        static void ReturnToSenderAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? SenderWordDef : SenderRoundDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten return to sender usuzukuri, its black pouch sliced so thin the plate shows through, and for a day whatever they say reaches who it was meant for.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten return to sender kabayaki, its long body grilled and glazed on rice, and for a day they walk like a postman with a round to finish.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Return to Sender's dishes: " + e, 81241796); }
        }

        // the Glazier's dishes: the glaze's clear sight, the sashimi's glassblower's hands
        static void GlazierAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? GlazierHandsDef : GlazierClearDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten glazier sashimi, her arms sliced raw and laid on a sheet of glass so clear only the glint shows them, and for a day they have the glassblower's hands.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten glazed glazier, her arms lacquered with tare until the glaze is as hard and clear as glass, and for a day they see as clearly as through her.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Glazier's dishes: " + e, 81241750); }
        }

        // the Bishop's dishes: the salt-baked side's clean blood, the kobujime's catechism
        static void BishopAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? BishopCatechismDef : BishopPreservedDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten bishop kobujime, his white flesh cured rose between sheets of kelp and sliced thin, and for a day they take everything in like a novice at the catechism.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten salt-baked bishop, the crust of the cathedral's salt cracked open at the table, and for a day their blood keeps itself as clean as the cathedral, where nothing rots.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Bishop's dishes: " + e, 81241742); }
        }

        // the Mourner's dishes: the soup's stone numbness, the usuzukuri's stillness
        static void MournerAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? MournerStillDef : MournerNumbDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten mourner usuzukuri, sliced so thin the plate's pattern shows through, and for a day they have the stillness of the stone divers in the drowned hall.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten mourner soup, boiled long with ginger and old wine until only the sweetness was left, and for a day pain reaches them as if through stone.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Mourner's dishes: " + e, 81241733); }
        }

        // the Chaperone's dishes: the grill's carrying voice, the brocade nigiri's poise
        static void ChaperoneAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? ChaperonePoiseDef : ChaperoneVoiceDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten chaperone brocade nigiri, her blue and orange skin cured in salt and sliced thin on rice, and for a day they carry themselves as if a chaperone's eye were on them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten the chaperone, salt-scrubbed and grilled over charcoal with sweet miso, and for a day their voice carries across a ballroom.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Chaperone's dishes: " + e, 81241724); }
        }

        // the Orchard Father's dishes: the steamed legs' long reach, the roe gunkan's brood
        static void OrchardFatherAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? OrchardFatherBroodDef : OrchardFatherReachDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten orchard father roe gunkan, the pink eggs off his egg-legs on rice in a band of nori, and for a day they shrug off what would lay them low.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten orchard father legs, steamed in the shell and pulled out in one white length with ponzu, and for a day they have the long reach of a thing that tends a whole orchard.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Orchard Father's dishes: " + e, 81241715); }
        }

        // the Painted Mare's dishes: the kabayaki's gallop, the namerou's going round again
        static void PaintedMareAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? PaintedMareRoundDef : PaintedMareGallopDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten painted mare namerou, her raw flesh chopped on the board with miso and ginger until it held together, and for a day nothing much upsets them: they would go round again.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten painted mare kabayaki, grilled in a sweet glaze over rice in a lacquer box, and for a day they go at everything at a gallop.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Painted Mare's dishes: " + e, 81241706); }
        }

        // the Leading Lady's dishes: the karaage's limelight, the usuzukuri's poise
        static void LeadingLadyAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? LeadingLadyPoiseDef : LeadingLadyLimelightDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten leading lady usuzukuri, her white flesh sliced so thin the plate shows through, laid out in a fan like hers, and for a day they know how to work a room: when they ask for something, they get it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten leading lady karaage, fried, with the crisp fins fanned out round the plate like a costume, and for a day they have star quality: when they speak, people turn to listen.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Leading Lady's dishes: " + e, 81241698); }
        }

        // the Showcase's dishes: the korokke's star turn, the sashimi's clean glass
        static void ShowcaseAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? ShowcaseGlassDef : ShowcaseStarDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten showcase kani sashimi, the great claw's meat pulled raw into long sweet strands on shaved ice, and for a day they see as if through clean glass, every edge sharp.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten showcase kani korokke, the claw meat in white sauce, crumbed and fried, on a paper doily, and for a day they are the star of the collection: everyone wants to hear about it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Showcase's dishes: " + e, 81241673); }
        }

        // Old Midnight's dishes: the braise's good time, the sashimi's late night
        static void MidnightAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? MidnightAwakeDef : MidnightWorkDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten midnight sashimi, laid round the plate like the hours of a dial, and for a day they could stay up past midnight and not feel it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten old midnight braised in its own chamber, and for a day they keep good time at whatever they do.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Old Midnight's dishes: " + e, 81241634); }
        }

        // the Shusher's dishes: the tempura's quick learning, the sashimi's hush
        static void ShusherAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? ShusherHushDef : ShusherLearnDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten shusher sashimi, its grey flesh raw and very cold, and for a day there is a library hush in them that nothing much upsets.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten shusher silver tempura, strips of it fried in their silver scales, and for a day they take things in the way it took in books.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Shusher's dishes: " + e, 81241624); }
        }

        // the Bloodletter's dishes: the carpaccio's thin blood, the pudding's strong heart
        static void BloodletterAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? BloodThinDef : BloodPuddingDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten bloodletter carpaccio, its pale flesh sliced thin as paper with lemon, and for a day they bleed half as fast, the way its bites closed over.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten bloodletter black pudding, its blood set with oats and fat and fried in slices, and for a day their heart beats stronger.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Bloodletter's dishes: " + e, 81241615); }
        }

        // the Road-Mother's dishes: the tartare's way with animals, the roast's joy
        static void RoadMotherAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? RoadTameDef : RoadJoyDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten road-mother tartare, her dark flesh chopped raw with a yolk and served in one of her own scales, and for a day animals take to them the way the serpents followed her.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten road-mother roast, a round of her tail roasted on the bone with the gold scales left on to crackle, and for a day they will enjoy whatever they do more.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Road-Mother's dishes: " + e, 81241598); }
        }

        // the Widower's dishes: the amaebi's warmth, the fried heads' shell
        static void WidowerAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? WidowerWarmDef : WidowerShellDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten widower amaebi, the Widower's tail laid in pairs over rice, sweet as sugar, and for a day they are warm towards everybody, as if they had somebody to go home to.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten fried widower heads, shell and all, crisp as glass, and for a day blades glance off them as they glanced off that shell for a hundred years.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Widower's dishes: " + e, 81241552); }
        }

        // the Undertaker's dishes: the hakarl's iron stomach, the thrice-boiled flesh's four hundred years
        static void UndertakerAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? UndertakerStomachDef : UndertakerYearsDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten undertaker hakarl, the Undertaker's flesh buried and cured for months and cut in cubes, and washed it down with a glass of something strong; after that, they say, nothing can poison them for a day.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten thrice-boiled undertaker, the Undertaker's flesh boiled three times in three changes of water, and for a day something of its four hundred years is in them: whatever sickness comes, they outlast it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Undertaker's dishes: " + e, 81241533); }
        }

        // the Glory's dishes: the tokoroten's colours, the nikogori's clear sight
        static void GloryAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? GloryColoursDef : GloryClearDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten glory tokoroten, the Glory's clear flesh pushed through a press into cold noodles, and for a day its colours run over them when they move: everyone they speak to watches the rainbows and listens.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten glory nikogori, the Glory's flesh set cold in its own clear jelly, and for a day they see as it saw: how light bends, and why, and what that means for everything else.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Glory's dishes: " + e, 81241524); }
        }

        static void QuernAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? QuernGlideDef : QuernGrindDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten the Quern's wing, sliced so thin the plate's pattern showed through it, and for a day they have its glide: they go about as if the air held them up.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten quern eihire, its fin dried and grilled over charcoal and torn into strips, and chewed it a long time, and for a day they have its grind: rock gives way to them like shell.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Quern's dishes: " + e, 81241516); }
        }

        // the Chainmother's dishes: the salad's light, the shabu-shabu's many hands
        static void ChainmotherAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? ChainLightDef : ChainHandsDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten the Chainmother's bells, cut into ribbons and dressed cold, crisp as glass, and for a day they have the curtain's light: a faint glow behind the eyes, and they see further for it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten chainmother shabu-shabu, each slice swished through the bell kelp broth until it went pale, and for a day they have its many hands: everything they do goes quicker, as if a hundred of them were doing it together.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Chainmother's dishes: " + e, 81241506); }
        }

        // the Cinder Iguana's dishes: the tataki's warmth, the fern-smoked side's calm
        static void IguanaAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? IguanaWarmDef : IguanaCalmDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten the Cinder Iguana's tataki, seared black on a stone from the gardens and red inside, and for a day they have its warmth: the cold does not get into them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten cinder iguana smoked over smoke fern, slow, the way it basks, and for a day they have its calm: nothing much bothers them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Cinder Iguana's dishes: " + e, 81241495); }
        }

        // the Old Jaw's dishes: the usuzukuri's deep time, the plate roast's hide
        static void JawAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? DeepTimeDef : BoneHideDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten old jaw usuzukuri, laid in an ammonite's coil on a slab of the fossil bed, and for a day they think in ages: they learn a quarter as fast again.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten the Old Jaw's flank roasted in a plate of its own helmet, and for a day blows land on them a little softer.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Old Jaw's dishes: " + e, 81241125); }
        }

        // the Listener's dishes: the somen's hush, the ear crisp's good ear
        static void ListenerAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? HushedDef : GoodListenerDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten listener ika-somen out of a bowl like a crater, the yolk in the middle for the moon, and for a day they are as quiet as the hollow moon: a Listener would not hear them, and their hands are very steady.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten a crisp of the Listener's ear, pink and crackling, and for a day they hear what people mean, not only what they say.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Listener's dishes: " + e, 81241134); }
        }

        // the Zodiac Ray's dishes: the hoshi-zukuri's star-reading, the skewer's comet feet
        static void RayAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? StarReadDef : CometFootDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten zodiac hoshi-zukuri, her flesh laid out on black slate in the shape of her own constellation, and for a day they read the stars: they see where a star will fall before it falls, and the Zodiac Ray's stars hurt them half as much.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten comet kushiyaki, her wing edge glazed and grilled on one long skewer, and for a day they are fleet as a comet.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Zodiac Ray's dishes: " + e, 81241310); }
        }

        // the Other's dishes: the kagami-zukuri takes the eater's reflection away, the tempura silvers their skin
        static void OtherAte(Pawn p, bool raw)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(raw ? UnreflectedDef : SilverskinDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (raw) Messages.Message(p.LabelShort + " has eaten kagami-zukuri, two fans of the Other's flesh laid the one the mirror of the other, and for a day they have no reflection: still water and glass show the room behind them, and the Other could not find them in the mirror floor.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has eaten silverskin tempura, the Other's skin fried in shards as bright as broken glass, and for a day their own skin has a sheen of silver on it that glass does not cut easily.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Other's dishes: " + e, 81241314); }
        }

        // whoever has eaten the kagami-zukuri today: the Other cannot find them (TheOther.Watched, EveryTick)
        static HediffDef unreflected;
        public static bool Unreflected(Pawn p)
        {
            if (unreflected == null) unreflected = DefDatabase<HediffDef>.GetNamedSilentFail(UnreflectedDef);
            return unreflected != null && p != null && p.health != null && p.health.hediffSet.HasHediff(unreflected);
        }

        // the Other's face by the counter: every diner sees their own face in it, and now and then someone else's behind
        static readonly Dictionary<int, int> faceTold = new Dictionary<int, int>();
        public static float OtherFace(Building_SushiBar bar, Pawn diner, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned || bar.InReach(OtherFaceDef) == null) return stars;
            if (!Rand.Chance(1f / FaceOdds))
            {
                why += ", and their own face looking back at them out of the Other's face by the counter";
                return stars + FaceStars;
            }
            why += ", and in the Other's face by the counter they saw someone else's face behind their own, and turned round, and there was nobody there; they have been telling people since";
            int now = Find.TickManager.TicksGame, last;
            if (diner != null && (!faceTold.TryGetValue(bar.thingIDNumber, out last) || now - last > GenDate.TicksPerDay))
            {
                faceTold[bar.thingIDNumber] = now;
                Messages.Message(diner.LabelShort + " looked into the Other's face by the counter at " + bar.LabelCap + " and saw, behind their own face, someone else's; and turned round, and there was nobody there.", new LookTargets(bar), MessageTypeDefOf.NeutralEvent, false);
            }
            return stars + FaceSaw;
        }

        // whoever has eaten the hoshi-zukuri today: the Zodiac Ray's stars hurt them less (ZodiacRay.EveryTick)
        static HediffDef starRead;
        public static bool StarRead(Pawn p)
        {
            if (starRead == null) starRead = DefDatabase<HediffDef>.GetNamedSilentFail(StarReadDef);
            return starRead != null && p != null && p.health != null && p.health.hediffSet.HasHediff(starRead);
        }

        // the Zodiac Ray's chart on the wall: by night the diners pick out its constellations and argue over them
        public static float Chart(Building_SushiBar bar, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned || bar.InReach(ZodiacChartDef) == null) return stars;
            int h = GenLocalDate.HourOfDay(bar.Map);
            if (h >= 20 || h < 5)
            {
                why += ", under the Zodiac Ray's star chart, picking out the constellations of a sky that never was and arguing over their names";
                return stars + ChartNight;
            }
            why += ", and the Zodiac Ray's star chart on the wall";
            return stars + ChartDay;
        }

        // whoever has eaten the somen today: a Listener cannot hear them (Listener.Noise)
        static HediffDef hushed;
        public static bool Hushed(Pawn p)
        {
            if (hushed == null) hushed = DefDatabase<HediffDef>.GetNamedSilentFail(HushedDef);
            return hushed != null && p != null && p.health != null && p.health.hediffSet.HasHediff(hushed);
        }

        // the Lash Viper's head by the counter: the seated diners stand and stare at it, and wait the longer for it
        public static float ViperStare(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned || bar.InReach(ViperHeadDef) == null) return 1f;
            return ViperPatience;
        }

        // the Wreck-Borer's shell-blades by the counter: every diner asks, and the story is worth a better tip
        public static float Blades(Building_SushiBar bar, float tip, ref string why)
        {
            if (bar == null || !bar.Spawned || bar.InReach(BladesDef) == null) return tip;
            why += ", asking about the shell-blades by the counter and the wrecks they came out of";
            return Mathf.Max(tip, 0.1f) * BladesTip;
        }

        static void SleeperAte(Pawn p, bool sashimi)
        {
            try
            {
                HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(sashimi ? OlderCalmDef : HaleDef);
                if (h == null) return;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(h);
                if (!p.Spawned || quiet) return;
                if (sashimi) Messages.Message(p.LabelShort + " has eaten amber-cured sashimi, meat kept since before the seas, and for a day there is a calm in them older than the sea: it will take a great deal to break them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                else Messages.Message(p.LabelShort + " has drunk first-sea soup, and for a day the health of a sea that had no sickness in it yet is in them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Amber Sleeper's dishes: " + e, 81241094); }
        }

        public static bool Lamplit(Map map)
        {
            if (map == null) return false;
            int h = GenLocalDate.HourOfDay(map);
            return h >= 18 || h < 6;
        }

        // the Amber Sleeper's living amber by the counter: every diner looks, and after dark, with the lamps behind it, more
        public static float LivingAmber(Building_SushiBar bar, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned || bar.InReach(LivingAmberDef) == null) return stars;
            bool lit = Lamplit(bar.Map);
            why += lit ? ", and the living amber by the counter with the lamps shining through it, and the small thing in it that moved" : ", and the living amber by the counter";
            return stars + (lit ? AmberLamplit : AmberStars);
        }

        // the Ironfoot's operculum by the counter: every diner looks, and on the day of its round the story is better
        public static float Operculum(Building_SushiBar bar, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned || bar.InReach(OperculumDef) == null) return stars;
            bool round = Ironfoot.OnItsDay;
            why += round ? ", and the Ironfoot's door by the counter, on the very day of its round, with the story told" : ", and the Ironfoot's door by the counter";
            return stars + (round ? OperculumRound : OperculumStars);
        }

        // the Old Jaw's helmet by the counter: everybody goes quiet in front of it, and a critic cannot bring themselves
        // to give less than HelmFloor
        public static float Helm(Building_SushiBar bar, Pawn diner, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned || bar.InReach(JawHelmDef) == null) return stars;
            stars += HelmStars;
            bool judge = diner != null && (Critic.Is(diner) || Reviewers.Is(diner));
            if (judge && stars < HelmFloor)
            {
                why += ", and the Old Jaw's helmet by the counter, which they stood in front of a long time and could not find fault with";
                return HelmFloor;
            }
            why += ", and the Old Jaw's helmet by the counter, older than anything";
            return stars;
        }

        // the Listener's ear by the counter: it carries the music to every seat, and with no music the room is so still
        // the diners hear the hollow moon in it
        public static int EarMusicPct(Building_SushiBar bar, int pct)
        {
            if (bar == null || !bar.Spawned || bar.InReach(ListenerEarDef) == null) return pct;
            return Mathf.RoundToInt(pct * EarMusic);
        }

        public static float Ear(Building_SushiBar bar, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned || bar.MusicNow || bar.InReach(ListenerEarDef) == null) return stars;
            why += ", in a room so quiet round the Listener's ear that they put their own ear to it and heard the hollow moon";
            return stars + EarQuiet;
        }

        // the Grotto Bull's tusks over the counter: every diner looks, and in winter the story is better
        public static bool Winter(Map map)
        {
            if (map == null) return false;
            Season s = GenLocalDate.Season(map);
            return s == Season.Winter || s == Season.PermanentWinter;
        }

        public static float Tusks(Building_SushiBar bar, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned || bar.InReach(TusksDef) == null) return stars;
            bool winter = Winter(bar.Map);
            why += winter ? ", and the Grotto Bull's tusks over the counter, with the snow outside and the story told" : ", and the Grotto Bull's tusks over the counter";
            return stars + (winter ? TuskWinter : TuskStars);
        }

        static HediffDef eyesDef;
        public static bool ThiefsEyes(Pawn p)
        {
            if (p == null || p.health == null) return false;
            if (eyesDef == null) eyesDef = DefDatabase<HediffDef>.GetNamedSilentFail(ThiefsEyesDef);
            return eyesDef != null && p.health.hediffSet.HasHediff(eyesDef);
        }

        // ---- THE LEVIATHAN MORIAWASE (cloud bar round, 13 Dec): a board of three portions, each of a leviathan's meat
        public const string PlatterDef = "OS_Dish_Signature_Moriawase", PlatterThoughtDef = "OS_PitThought_Moriawase";
        public const float PlatterStars = 0.35f, PlatterFame = 6f, OrderStars = 0.25f;
        public const int TasteTicks = 15000;
        static bool quiet;      // the dishes' own messages are held back while the moriawase gives its tastes
        static readonly Dictionary<string, string> tasteOf = new Dictionary<string, string>
        {
            { "LanternThief", BrothDef }, { "GrottoBull", StewDef }, { "Ironfoot", EscargotDef }, { "AmberSleeper", AmberSashimiDef },
            { "WreckBorer", BorerSashimiDef }, { "LashViper", ViperSashimiDef }, { "SteepleCrab", CrabNigiriDef }, { "OldJaw", JawRawDef },
            { "Listener", SomenDef }, { "ZodiacRay", HoshiDef }, { "TheOther", KagamiDef },
            { "Hoardmother", PearlFlowerDef }, { "Stormwing", StormSashimiDef }, { "Cantor", ChoirSashimiDef }, { "Lightcatcher", GlassSashimiDef },
            { "PitchWyrm", BlackSashimiDef }, { "Smasher", RainbowSashimiDef }, { "Shroud", JellySaladDef }, { "Vesper", VesperSashimiDef },
            { "Clearblood", ClearSashimiDef }, { "Fleeceworm", PlumeSashimiDef }, { "Skygazer", CheekSashimiDef },
            { "Barrenmaker", UniDef }, { "CinderIguana", TatakiDef }, { "Chainmother", KurageDef }, { "Quern", UsuDef }, { "Glory", TokorotenDef }, { "Undertaker", HakarlDef }, { "Fourlegs", RollmopsDef }, { "Widower", AmaebiDef }, { "RoadMother", RoadTartareDef }, { "Bloodletter", CarpaccioDef }, { "Shusher", ShusherSashimiDef }, { "Midnight", MidnightSashimiDef }, { "OldBlue", OldBlueOdoriDef }, { "LastExpress", LastExpressUsuDef }, { "OldLight", OldLightSomenDef }, { "Knell", KnellKurageDef }, { "Showcase", ShowcaseSashimiDef }, { "OldSoak", OldSoakSashimiDef }, { "HighDiver", HighDiverSashimiDef }, { "LeadingLady", LeadingLadyUsuDef }, { "PaintedMare", PaintedMareNamerouDef }, { "OrchardFather", OrchardFatherGunkanDef }, { "Chaperone", ChaperoneNigiriDef }, { "Mourner", MournerSashimiDef }, { "Bishop", BishopKobujimeDef }, { "Glazier", GlazierSashimiDef }, { "Swallow", SwallowSomenDef }, { "Unclaimed", UnclaimedChirashiDef }, { "Firmament", FirmamentGunkanDef }, { "OldBogey", BogeyKawaDef }, { "ReturnToSender", SenderUsuDef }, { "Sounder", SounderSashimiDef }, { "Skyhorn", MuktukDef }, { "Groundskeeper", ClawSashimiDef }, { "Tongue", TongueNigiriDef }
        };
        static readonly Dictionary<int, List<PitLeviathan>> platterFor = new Dictionary<int, List<PitLeviathan>>();     // diner id -> the leviathans on the board served them

        // the leviathans whose meat went into this board, in the order they went in (CompIngredients)
        public static List<PitLeviathan> OnBoard(Thing dish)
        {
            var on = new List<PitLeviathan>();
            CompIngredients ci = dish == null ? null : dish.TryGetComp<CompIngredients>();
            if (ci == null || ci.ingredients == null) return on;
            for (int i = 0; i < ci.ingredients.Count; i++)
                for (int k = 0; k < PitLeviathan.All.Count; k++)
                    if (ci.ingredients[i] != null && PitLeviathan.All[k].Fish == ci.ingredients[i].defName && !on.Contains(PitLeviathan.All[k])) on.Add(PitLeviathan.All[k]);
            return on;
        }

        // THE BOARD IN ORDER (backlog 321): the leviathans on a board in the order they were first slain. Those slain before
        // the order was kept (firstSlainTick -1) come first, in the order of PitLeviathan.All; those never slain last.
        public static List<PitLeviathan> InSlainOrder(List<PitLeviathan> on)
        {
            var sorted = new List<PitLeviathan>(on);
            sorted.Sort(delegate(PitLeviathan a, PitLeviathan b)
            {
                int c = SlainKey(a).CompareTo(SlainKey(b));
                return c != 0 ? c : PitLeviathan.All.IndexOf(a).CompareTo(PitLeviathan.All.IndexOf(b));
            });
            return sorted;
        }

        static long SlainKey(PitLeviathan l)
        {
            PitLeviathanRecord r = PitLeviathans.Rec(l.Key);
            if (r == null || r.slain <= 0) return long.MaxValue;
            return r.firstSlainTick < 0 ? -1L : r.firstSlainTick;
        }

        public static string Names(List<PitLeviathan> on)
        {
            if (on.Count == 0) return "no leviathan anyone could name";
            if (on.Count == 1) return on[0].Name;
            string s = "";
            for (int i = 0; i < on.Count; i++) s += (i == 0 ? "" : i == on.Count - 1 ? " and " : ", ") + on[i].Name;
            return s;
        }

        // Eaten: a taste of each leviathan's raw dish, its gift for a quarter of a day (a gift of that kind already running
        // is left as it was), and a memory by how many leviathans were on the board.
        static void PlatterAte(Pawn p, Thing eaten)
        {
            List<PitLeviathan> on = InSlainOrder(OnBoard(eaten));
            var hadDefs = new HashSet<HediffDef>();
            var before = new HashSet<Hediff>();
            for (int i = 0; i < p.health.hediffSet.hediffs.Count; i++) { hadDefs.Add(p.health.hediffSet.hediffs[i].def); before.Add(p.health.hediffSet.hediffs[i]); }
            quiet = true;
            try
            {
                for (int i = 0; i < on.Count; i++)
                {
                    string d;
                    if (tasteOf.TryGetValue(on[i].Key, out d)) AteDef(p, d);
                }
            }
            finally { quiet = false; }
            List<Hediff> now = p.health.hediffSet.hediffs;
            for (int i = 0; i < now.Count; i++)
            {
                if (before.Contains(now[i]) || hadDefs.Contains(now[i].def)) continue;
                HediffComp_Disappears gone = now[i].TryGetComp<HediffComp_Disappears>();
                if (gone != null && gone.ticksToDisappear > TasteTicks) gone.ticksToDisappear = TasteTicks;
            }
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(PlatterThoughtDef);
            if (t != null && on.Count > 0 && p.needs != null && p.needs.mood != null)
            {
                Thought_Memory m = (Thought_Memory)ThoughtMaker.MakeThought(t, Mathf.Clamp(on.Count, 1, 3) - 1);
                p.needs.mood.thoughts.memories.TryGainMemory(m);
            }
            if (p.Spawned && p.Faction == Faction.OfPlayer)
                Messages.Message(p.LabelShort + " has eaten a leviathan moriawase, a mouthful each of " + Names(on) + ", and for a few hours something of " + (on.Count == 1 ? "it" : "each of them") + " is in them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // Served at a bar (Building_SushiBar.Serve, before the plate is gone): which leviathans were on the board, for the review.
        public static void Served(Pawn diner, Thing dish)
        {
            if (diner == null || dish == null || dish.def.defName != PlatterDef) return;
            if (platterFor.Count > 40) platterFor.Clear();
            platterFor[diner.thingIDNumber] = OnBoard(dish);
        }

        // In the review: PlatterStars for each leviathan on the board, named; the first board of three a bar serves raises
        // its name by PlatterFame (saved in PitLeviathans.barServed as "<bar>:Moriawase").
        public static float PlatterReview(Building_SushiBar bar, Pawn diner, ThingDef dish, float stars, ref string why)
        {
            if (bar == null || diner == null || dish == null || dish.defName != PlatterDef) return stars;
            List<PitLeviathan> on;
            if (!platterFor.TryGetValue(diner.thingIDNumber, out on)) on = new List<PitLeviathan>();
            platterFor.Remove(diner.thingIDNumber);
            on = InSlainOrder(on);       // named, and laid out, in the order they fell
            try { CountBoard(bar); Remember(bar, diner); }      // THE BONES OF THE BOARD (backlog 322), A CARD FOR THE JAR (333)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the jar of stick cards: " + e, 81241187); }
            why += on.Count == 0 ? ", a leviathan moriawase, though nobody could say of what" : ", a leviathan moriawase of " + Names(on) + ", which nobody alive has eaten all together";
            stars += PlatterStars * Mathf.Min(3, on.Count);
            // THE BOARD IN ORDER (backlog 321): the card on its stick says which fell first; a regular knows the story and asks
            // for the board laid out so, and it is the better for it.
            if (on.Count >= 2 && Regulars.Is(diner))
            {
                stars += OrderStars;
                why += ", laid out in the order they fell, " + on[0].Name + " first, as a regular knows to ask for it";
            }
            if (on.Count >= 3)
            {
                PitLeviathans g = PitLeviathans.Get;
                if (g != null)
                {
                    if (g.barServed == null) g.barServed = new List<string>();
                    string k = bar.thingIDNumber + ":Moriawase";
                    if (!g.barServed.Contains(k))
                    {
                        g.barServed.Add(k);
                        bar.reputation = Mathf.Min(100f, bar.reputation + PlatterFame);
                        Messages.Message(bar.LabelCap + " has served a board of three leviathans at once: " + Names(on) + ". It is talked of up and down the coast, and its name rises by " + PlatterFame.ToString("0") + ".", new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
            }
            try
            {
                if (bar.Spawned && bar.InReach(SteepleBellDef) != null && on.Count > 0)
                {
                    why += ", and the Steeple Crab's bell was rung once for each of them";
                    bar.reputation = Mathf.Min(100f, bar.reputation + BellFame * on.Count);
                    stars += BellStars;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Steeple Crab's bell for a moriawase: " + e, 81241164); }
            return stars;
        }

        // THE BONES OF THE BOARD (13 Dec, backlog 322). The stick cards off every leviathan moriawase a bar serves are kept
        // (Building_SushiBar.boardsServed, saved); at JarAt boards they fill a jar, and the jar (OS_PitBoardJar) is put
        // down by the bar with a message. Kept in the stock ring, it is a thing a curious guest asks to see: one diner in
        // five (JarCurious), not at a feast, is shown it, JarStars more, and the review counts the cards.
        public const string JarDef = "OS_PitBoardJar";
        public const int JarAt = 25;
        public const float JarStars = 0.25f, JarCurious = 0.2f;

        static void CountBoard(Building_SushiBar bar)
        {
            bar.boardsServed++;
            if (bar.boardsServed != JarAt || !bar.Spawned) return;
            ThingDef jd = DefDatabase<ThingDef>.GetNamedSilentFail(JarDef);
            if (jd == null) return;
            Thing jar = ThingMaker.MakeThing(jd);
            GenPlace.TryPlaceThing(jar, bar.InteractionCell, bar.Map, ThingPlaceMode.Near);
            Messages.Message("The stick cards off " + JarAt + " leviathan boards served at " + bar.LabelCap + ", each with the three names on it in the cook's hand, have filled a jar. Keep it by the bar: the guests will want to see it.", new LookTargets(jar), MessageTypeDefOf.PositiveEvent, false);
        }

        public static float Jar(Building_SushiBar bar, Pawn diner, ref string why)
        {
            if (bar == null || !bar.Spawned || diner == null || !Rand.Chance(JarCurious)) return 0f;
            if (bar.InReach(JarDef) == null) return 0f;
            why += ", and shown the jar behind the bar, the stick cards of " + Mathf.Max(JarAt, bar.boardsServed) + " leviathan boards in it, the names on each in the cook's hand";
            return JarStars;
        }

        // THE JAR AT THE FESTIVAL (13 Dec, backlog 330). The jar of stick cards (JarDef), kept in the stock ring on a festival
        // night, is set out on the stall: when the night is over, if the stall sold anything, the passers-by who stopped
        // read the cards, and the bar's name rises JarFestivalFame more on a night of fireworks, half that on a night
        // without, with a message. The festival itself is SushiBar.Festival.
        public const float JarFestivalFame = 1.5f;

        public static void JarAtFestival(Building_SushiBar bar, bool fireworks)
        {
            if (bar == null || !bar.Spawned || bar.stallSold <= 0 || bar.InReach(JarDef) == null) return;
            float fame = fireworks ? JarFestivalFame : JarFestivalFame * 0.5f;
            bar.reputation = Mathf.Min(100f, bar.reputation + fame);
            int cards = Mathf.Max(JarAt, bar.boardsServed), read = Mathf.Min(bar.stallSold, cards);
            string found = "";
            try { found = FindNames(bar); }      // A CARD FOR THE JAR (backlog 333)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] names found in the jar: " + e, 81241202); }
            Messages.Message("The jar of stick cards stood on the stall outside " + bar.Label + " all the festival night, and " + (read == 1 ? "one passer-by" : read + " of the passers-by") + " who stopped for a plate took the cards out and read them, the names of the leviathans and of everyone who ate off each board, " + cards + " boards of it, and put them back. " + (fireworks ? "With the fireworks, the bar's name went further than it would have." : "There were no fireworks, but people talked about the jar.") + found + " (+" + fame.ToString("0.#") + " to the bar's name)",
                new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // A CARD FOR THE JAR (13 Dec, backlog 333; PitCardInJar.cs)
        public const int BoardEatersKept = 40, FindMost = 2, FoundTicks = 30000;
        public const float FindChance = 0.5f, FoundStars = 0.5f;
        static readonly Dictionary<int, int> foundAt = new Dictionary<int, int>();       // pawn id -> tick they found their name

        static void Remember(Building_SushiBar bar, Pawn diner)
        {
            if (diner == null) return;
            if (bar.boardEaters == null) bar.boardEaters = new List<Pawn>();
            bar.boardEaters.Remove(diner);
            bar.boardEaters.Add(diner);
            while (bar.boardEaters.Count > BoardEatersKept) bar.boardEaters.RemoveAt(0);
        }

        // visitors on the map tonight who once ate a board here, and find their own name on a card; for the message
        static string FindNames(Building_SushiBar bar)
        {
            if (bar.boardEaters == null || bar.boardEaters.Count == 0 || bar.Map == null) return "";
            int now = Find.TickManager.TicksGame;
            List<string> who = new List<string>();
            for (int i = bar.boardEaters.Count - 1; i >= 0 && who.Count < FindMost; i--)
            {
                Pawn p = bar.boardEaters[i];
                if (p == null || p.Dead || !p.Spawned || p.Map != bar.Map || p.Faction == Faction.OfPlayer || p.HostileTo(Faction.OfPlayer)) continue;
                if (!Rand.Chance(FindChance)) continue;
                foundAt[p.thingIDNumber] = now;
                who.Add(p.LabelShort);
            }
            if (who.Count == 0) return "";
            if (foundAt.Count > 60) foundAt.Clear();
            return " " + (who.Count == 1 ? who[0] + " found their own name" : who[0] + " and " + who[1] + " found their own names") + " on a card, from the night they ate a board at the bar, and " + (who.Count == 1 ? "is" : "are") + " coming in to eat again.";
        }

        // the next plate a visitor who found their name is served here, that night: a seat kept, and the stars for it
        public static float FoundName(Building_SushiBar bar, Pawn diner, ref string why)
        {
            if (bar == null || diner == null || foundAt.Count == 0) return 0f;
            int at;
            if (!foundAt.TryGetValue(diner.thingIDNumber, out at)) return 0f;
            foundAt.Remove(diner.thingIDNumber);
            if (Find.TickManager.TicksGame - at > FoundTicks) return 0f;
            why += ", and they had found their own name on a stick card in the jar on the festival stall, from the night they ate a leviathan board here, and came in to eat again, and a seat was kept for them at the counter";
            return FoundStars;
        }

        // LEVIATHAN BUSHI (13 Dec). Leviathan meat rots like any other; smoked and dried hard as wood at the sushi counter
        // (OS_PitMake_LeviathanBushi: half a portion of any leviathan makes ten blocks) it keeps all year. A block kept in
        // a bar's stock ring is shaved over a plate, one a plate, never over a leviathan's own dish or a feast: BushiStars on
        // the review, which names the leviathan it was (CompIngredients, as the moriawase).
        public const string BushiDef = "OS_PitLeviathanBushi";
        public const float BushiStars = 0.2f;

        public static float Shave(Building_SushiBar bar, ThingDef dish, ref string why)
        {
            return Shave(bar, dish, null, ref why);
        }

        public static float Shave(Building_SushiBar bar, ThingDef dish, Pawn diner, ref string why)
        {
            if (bar == null || !bar.Spawned || dish == null) return 0f;
            if (Of(dish) != null || dish.defName == PlatterDef) return 0f;          // a leviathan's own dish needs none
            Thing b = bar.InReach(BushiDef);
            if (b == null) return 0f;
            List<PitLeviathan> on = InSlainOrder(OnBoard(b));
            bool planed = bar.InReach(PlaneDef) != null;
            float extra = 0f;
            // with the plane a block goes twice as far: every other plate leaves the block where it was
            bool spare = false;
            if (planed)
            {
                bool half;
                halfShaved.TryGetValue(bar.thingIDNumber, out half);
                spare = !half;
                halfShaved[bar.thingIDNumber] = !half;
            }
            if (!spare)
            {
                Thing one = b.stackCount > 1 ? b.SplitOff(1) : b;
                if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            }
            if (planed)
            {
                why += ", with leviathan bushi planed over it, " + (on.Count == 0 ? "a leviathan nobody could name" : Names(on)) + " smoked hard as wood and shaved so thin the lamp showed through the flakes, which curled up on the rice like something alive and made it taste of the deep";
                try
                {
                    ThoughtDef curl = DefDatabase<ThoughtDef>.GetNamedSilentFail(CurlThought);
                    if (curl != null && diner != null && !diner.Dead && diner.needs != null && diner.needs.mood != null)
                        diner.needs.mood.thoughts.memories.TryGainMemory(curl);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the curl of the bushi: " + e, 81241180); }
                try { extra += Hand(bar, ref why); }                                  // THE PLANE PASSED DOWN (PitBushiPlane.cs)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the plane passed down: " + e, 81241191); }
            }
            else why += ", with leviathan bushi shaved over it, " + (on.Count == 0 ? "a leviathan nobody could name" : Names(on)) + " smoked hard as wood, the flakes curling in the heat of the rice, which made it taste of the deep";
            return BushiStars + extra + OfTheYear(on, ref why);
        }

        // the plane counts the plate to the host's hand; in the hand it is worn to it shaves better, in another's the
        // review says whose it was
        static float Hand(Building_SushiBar bar, ref string why)
        {
            Thing pl = bar.InReach(PlaneDef);
            CompBushiPlane c = pl != null ? pl.TryGetComp<CompBushiPlane>() : null;
            Pawn cook = bar.host;
            if (c == null || cook == null) return 0f;
            c.PassOn(bar.apprentice);                                                      // THE PLANE LEFT TO THE APPRENTICE (backlog 331)
            string from = c.TakeHeirFrom();
            c.Drew(cook);
            if (from != null)
            {
                why += ", the plane drawn for the first time since it was " + from + "'s, and " + cook.LabelShort + " said " + from + "'s name over the first flake, the way " + from + " had taught them";
                return CompBushiPlane.HandStars;
            }
            if (!c.Worn) return 0f;
            if (c.IsOwner(cook))
            {
                why += ", " + cook.LabelShort + " drawing it, " + (c.Name != null ? "\"" + c.Name + "\", the plane with its name chalked on its side," : "the plane") + " worn to their hand by " + c.total + " plates so that it went over the block like a breath";
                try { if (c.Name != null) Visitor(bar, c, cook); }      // THE PLANE'S OWN NAME (backlog 334)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a visiting cook tries the plane: " + e, 81241206); }
                return CompBushiPlane.HandStars;
            }
            why += ", though the plane was " + c.OwnerName + "'s, worn to " + c.OwnerName + "'s hand and not to " + cook.LabelShort + "'s, and it showed a little in the flakes";
            return 0f;
        }

        // THE PLANE'S OWN NAME (13 Dec, backlog 334; PitBushiPlane.cs). Now and then, when a named plane is drawn by its own
        // hand, a visiting cook at the bar (not of the colony, a Cooking of TryCooking or better, within TryReach of the
        // counter, once each while the game runs) asks to try it, shaves a flake, and goes away with a better opinion of the
        // house: the bar's name rises TryFame, and they think better of the cook (OS_PitThought_TriedThePlane, social).
        public const float TryChance = 0.1f, TryFame = 1f, TryReach = 15f;
        public const int TryCooking = 6;
        public const string TriedThought = "OS_PitThought_TriedThePlane";
        static readonly HashSet<int> tried = new HashSet<int>();

        static void Visitor(Building_SushiBar bar, CompBushiPlane c, Pawn cook)
        {
            if (bar.Map == null || !Rand.Chance(TryChance)) return;
            IReadOnlyList<Pawn> all = bar.Map.mapPawns.AllPawnsSpawned;
            Pawn v = null;
            for (int i = 0; i < all.Count && v == null; i++)
            {
                Pawn o = all[i];
                if (o == null || o.Dead || o.Downed || !o.RaceProps.Humanlike || o.Faction == Faction.OfPlayer || o.HostileTo(Faction.OfPlayer)) continue;
                if (tried.Contains(o.thingIDNumber) || !o.Position.InHorDistOf(bar.Position, TryReach) || o.skills == null) continue;
                SkillRecord sk = o.skills.GetSkill(SkillDefOf.Cooking);
                if (sk == null || sk.TotallyDisabled || sk.Level < TryCooking) continue;
                v = o;
            }
            if (v == null) return;
            tried.Add(v.thingIDNumber);
            bar.reputation = Mathf.Min(100f, bar.reputation + TryFame);
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(TriedThought);
            if (t != null && v.needs != null && v.needs.mood != null) v.needs.mood.thoughts.memories.TryGainMemory(t, cook);
            Messages.Message(v.LabelShort + ", a cook " + (v.Faction != null ? "of " + v.Faction.Name : "from elsewhere") + " visiting " + bar.Label + ", heard the name chalked on the bushi plane, \"" + c.Name + "\", and asked " + cook.LabelShort + " if they might try it. They drew one flake off the block, and looked at it against the light a long time, and gave the plane back with both hands. They will tell people about this house. (+" + TryFame.ToString("0") + " to the bar's name)",
                new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE BUSHI PLANE (13 Dec, backlog 324). A plane made at the smithy (OS_PitMake_BushiPlane: steel, oak and a tenth
        // of a portion of any leviathan for the bone of its knob and sole) and kept in a bar's stock ring with the bushi:
        // a block shaved with it lasts two plates in place of one (the bar remembers which plate is the second, not saved:
        // a reload costs at most one flake), the review says it was planed, and the diner who watched takes
        // OS_PitThought_BushiCurl.
        public const string PlaneDef = "OS_PitBushiPlane";
        public const string CurlThought = "OS_PitThought_BushiCurl";
        static readonly Dictionary<int, bool> halfShaved = new Dictionary<int, bool>();

        // LEVIATHAN HIREZAKE (13 Dec). The way a fugu's fin is done: a leviathan's fin, cut and dried and toasted over the
        // coals until it curls and goes amber (OS_PitMake_LeviathanFin: a quarter portion of any leviathan makes eight), is
        // dropped into a cup of sake warmed at the fire, the cup lidded a minute, and the fumes lit with a match so they burn
        // off blue. At either bar, a diner poured hot sake while a fin is in the stock ring gets their sake so, one fin a
        // cup: HirezakeStars, the review naming the leviathan (CompIngredients). Not at a feast (hot sake is not poured at a
        // banquet in any case).
        public const string FinDef = "OS_PitLeviathanFin";
        public const float HirezakeStars = 0.5f;
        // THE FIN RE-STEEPED (13 Dec, backlog 326). Four diners in ten given hirezake ask for tsugizake: the cup topped up
        // with hot sake over the same fin (Building_SushiBar.Tsugizake: another sake from the stock ring, paid at half a
        // snack sake's price), TsugiStars more. The fin goes with the cup either way: it was spent after the second pour
        // rather than before.
        public const float TsugiChance = 0.4f, TsugiStars = 0.25f;

        public static float Hirezake(Building_SushiBar bar, ref string why)
        {
            return Hirezake(bar, null, ref why);
        }

        public static float Hirezake(Building_SushiBar bar, Pawn diner, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            try { float kept = KeptFinFor(bar, diner, ref why); if (kept >= 0f) return kept; }      // THE FIN SAVED FOR A FRIEND
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a fin kept for a friend: " + e, 81241194); }
            float round = 0f;
            try { round = FinWentRound(bar, diner, ref why); }                                      // THE FIN THAT WENT ROUND
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a fin that went round: " + e, 81241199); }
            Thing f = bar.InReach(FinDef);
            if (f == null) return round;
            List<PitLeviathan> on = InSlainOrder(OnBoard(f));
            float cup = PitFinCup.Pour(bar, diner, ref why);                                        // THE FIN'S OWN CUP
            Thing one = f.stackCount > 1 ? f.SplitOff(1) : f;
            if (!one.Destroyed) one.Destroy(DestroyMode.Vanish);
            why += ", made hirezake: a toasted fin of " + (on.Count == 0 ? "a leviathan nobody could name" : Names(on)) + " dropped in the hot cup and the lid put on, then the fumes lit with a match and burned off blue, and the sake gone amber and smoky and tasting of the deep";
            float extra = 0f;
            try
            {
                int paid;
                if (diner != null && Rand.Chance(TsugiChance) && bar.Tsugizake(diner, out paid))
                {
                    extra = TsugiStars;
                    why += "; and then tsugizake, the cup topped up hot over the same fin for " + paid + " silver, paler and gentler the second time, the fin given up at last";
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] tsugizake: " + e, 81241183); }
            if (extra == 0f)
            {
                try { MaybeKeep(bar, diner, on.Count == 0 ? "a leviathan nobody could name" : Names(on), ref why); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] keeping a fin for a friend: " + e, 81241195); }
            }
            return HirezakeStars + extra + round + cup;
        }

        // THE FIN SAVED FOR A FRIEND (13 Dec, backlog 328; PitKeptFin.cs)
        public const float KeepChance = 0.5f, KeptStars = 0.5f;
        public const int KeptDays = 3, KeptMost = 6;
        public const string KeptThought = "OS_PitThought_FinKeptForMe", GaveThought = "OS_PitThought_FinPassedOn";

        // the fin kept back for this diner, if there is one: into their cup, and the stars for it; or -1
        static float KeptFinFor(Building_SushiBar bar, Pawn diner, ref string why)
        {
            if (diner == null || bar.keptFins == null || bar.keptFins.Count == 0) return -1f;
            int now = Find.TickManager.TicksGame;
            Tidy(bar);
            for (int i = bar.keptFins.Count - 1; i >= 0; i--)
            {
                KeptFin k = bar.keptFins[i];
                if (k.back || k.friend != diner) continue;
                bar.keptFins.RemoveAt(i);
                string who = k.giver != null ? k.giver.LabelShort : (k.giverName ?? "a friend");
                why += ", made hirezake with a fin kept back for them: " + who + " had it in their own cup " + (now - k.tick < GenDate.TicksPerDay * 3 / 2 ? "the night before" : "a night or two before") + " and asked for it to be dried and saved, a toasted fin of " + (k.names ?? "a leviathan nobody could name") + ", and it went into the hot cup with " + who + "'s name said over it, and burned off blue";
                Gain(diner, KeptThought);
                if (k.giver != null && !k.giver.Dead) Gain(k.giver, GaveThought);
                float cup = PitFinCup.Pour(bar, diner, ref why);                                    // THE FIN'S OWN CUP
                PitFinCup.Mark(bar, diner, false, ref why);
                return HirezakeStars + KeptStars + cup;
            }
            return -1f;
        }

        // THE FIN THAT WENT ROUND (13 Dec, backlog 332; PitKeptFin.cs)
        public const float RoundStars = 0.25f, StrangerReach = 12f;
        public const string StrangerThought = "OS_PitThought_FinFromStranger";

        // a kept fin whose friend never came, or died, goes back to the one who kept it, if they are still about; a fin that
        // has come back and waited KeptDays more is thrown out
        static void Tidy(Building_SushiBar bar)
        {
            int now = Find.TickManager.TicksGame, span = KeptDays * GenDate.TicksPerDay;
            for (int i = bar.keptFins.Count - 1; i >= 0; i--)
            {
                KeptFin k = bar.keptFins[i];
                if (k == null) { bar.keptFins.RemoveAt(i); continue; }
                if (k.back)
                {
                    if (k.giver == null || k.giver.Dead || now - k.tick > span) bar.keptFins.RemoveAt(i);
                    continue;
                }
                if (k.friend != null && !k.friend.Dead && now - k.tick <= span) continue;
                if (k.giver == null || k.giver.Dead) { bar.keptFins.RemoveAt(i); continue; }
                k.back = true; k.tick = now;
            }
        }

        // the diner's own fin come back to them: given to a stranger at the counter, or pocketed; the stars for it
        static float FinWentRound(Building_SushiBar bar, Pawn diner, ref string why)
        {
            if (diner == null || bar.keptFins == null || bar.keptFins.Count == 0) return 0f;
            Tidy(bar);
            KeptFin k = null;
            for (int i = 0; i < bar.keptFins.Count; i++) if (bar.keptFins[i].back && bar.keptFins[i].giver == diner) { k = bar.keptFins[i]; break; }
            if (k == null) return 0f;
            bar.keptFins.Remove(k);
            string fin = "the fin of " + (k.names ?? "a leviathan nobody could name") + " they had kept back for " + (k.friend != null ? k.friend.LabelShort : "a friend");
            Pawn s = Stranger(bar, diner);
            if (s == null)
            {
                why += "; and the host gave them back " + fin + ", dry and curled, with a note saying the friend never came, and they put it in their pocket";
                return 0f;
            }
            why += "; and the host gave them back " + fin + ", dry and curled, with a note saying the friend never came, and they dropped it in the cup of " + s.LabelShort + ", a stranger at the counter, instead, and the two of them watched it burn off blue";
            GainOf(s, StrangerThought, diner);
            GainOf(diner, StrangerThought, s);
            PitFinCup.Mark(bar, diner, true, ref why);                                              // THE FIN'S OWN CUP
            return RoundStars;
        }

        // somebody at the bar the diner neither likes nor dislikes much, nor they the diner: a visitor if there is one
        static Pawn Stranger(Building_SushiBar bar, Pawn diner)
        {
            if (bar.Map == null || diner.relations == null) return null;
            List<Pawn> near = new List<Pawn>(), visitors = new List<Pawn>();
            IReadOnlyList<Pawn> all = bar.Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn o = all[i];
                if (o == diner || o.Dead || o.Downed || !o.RaceProps.Humanlike || o.relations == null || o.HostileTo(diner)) continue;
                if (!o.Position.InHorDistOf(bar.Position, StrangerReach)) continue;
                int a = diner.relations.OpinionOf(o), b = o.relations.OpinionOf(diner);
                if (a >= 20 || b >= 20 || a <= -20 || b <= -20) continue;
                if (PawnRelationUtility.GetMostImportantRelation(diner, o) != null) continue;           // kin and lovers are no strangers
                near.Add(o);
                if (o.Faction != Faction.OfPlayer) visitors.Add(o);
            }
            if (visitors.Count > 0) return visitors.RandomElement();
            return near.Count > 0 ? near.RandomElement() : null;
        }

        static void GainOf(Pawn p, string def, Pawn other)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            if (t != null && p != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t, other);
        }

        static void MaybeKeep(Building_SushiBar bar, Pawn diner, string names, ref string why)
        {
            if (diner == null || !Regulars.Is(diner) || !Rand.Chance(KeepChance)) return;
            if (bar.keptFins == null) bar.keptFins = new List<KeptFin>();
            if (bar.keptFins.Count >= KeptMost) return;
            for (int i = 0; i < bar.keptFins.Count; i++) if (bar.keptFins[i] != null && bar.keptFins[i].giver == diner) return;     // one at a time
            Pawn friend = AbsentFriend(bar, diner);
            if (friend == null) return;
            KeptFin k = new KeptFin();
            k.friend = friend; k.giver = diner; k.giverName = diner.LabelShort; k.names = names; k.tick = Find.TickManager.TicksGame;
            bar.keptFins.Add(k);
            why += "; and afterwards " + diner.LabelShort + " fished the fin out and asked for it to be kept back dry for " + friend.LabelShort + ", who was not there that night";
        }

        // a friend of the diner's, each thinking well of the other, who is not at the bar tonight and has no fin waiting
        static Pawn AbsentFriend(Building_SushiBar bar, Pawn diner)
        {
            if (diner.relations == null) return null;
            List<Pawn> cands = new List<Pawn>();
            BarWorld w = BarWorld.Get;
            if (w != null && w.regulars != null) cands.AddRange(w.regulars);
            if (bar.Map != null) cands.AddRange(bar.Map.mapPawns.FreeColonistsSpawned);
            Pawn best = null; int most = 19;
            for (int i = 0; i < cands.Count; i++)
            {
                Pawn o = cands[i];
                if (o == null || o == diner || o.Dead || o.Destroyed || o.relations == null || !o.RaceProps.Humanlike) continue;
                if (o.Spawned && o.Map == bar.Map && o.Position.InHorDistOf(bar.Position, 12f)) continue;          // here tonight
                bool waiting = false;
                for (int j = 0; j < bar.keptFins.Count; j++) if (bar.keptFins[j] != null && bar.keptFins[j].friend == o) waiting = true;
                if (waiting) continue;
                int a = diner.relations.OpinionOf(o), b = o.relations.OpinionOf(diner);
                if (a < 20 || b < 20 || Mathf.Min(a, b) <= most) continue;
                best = o; most = Mathf.Min(a, b);
            }
            return best;
        }

        static void Gain(Pawn p, string def)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            if (t != null && p != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        // BUSHI OF THE YEAR (13 Dec, backlog 323): bushi of a leviathan slain within the year is the year's bushi, chalked up
        // on the menu stand as such, YearStars more. A leviathan slain in more than one year (its first slaying over a year
        // before its last) has been tasted in more than one year too, and the diner says which year's was better.
        public const float YearStars = 0.25f;

        static float OfTheYear(List<PitLeviathan> on, ref string why)
        {
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < on.Count; i++)
            {
                PitLeviathanRecord r = PitLeviathans.Rec(on[i].Key);
                if (r == null || r.lastSlainTick < 0 || now - r.lastSlainTick >= GenDate.TicksPerYear) continue;
                why += ", and it was this year's, chalked up on the menu stand as the bushi of the year";
                if (r.firstSlainTick >= 0 && r.lastSlainTick - r.firstSlainTick >= GenDate.TicksPerYear)
                {
                    bool better = Rand.ValueSeeded(r.lastSlainTick ^ 0x5b17) < 0.6f;
                    why += better
                        ? " (better than the old year's, the diner said, who had tasted both: rounder, the smoke gone further in)"
                        : " (not a patch on the old year's, the diner said, who had tasted both, though they ate every flake)";
                }
                return YearStars;
            }
            return 0f;
        }

        // THE LEVIATHAN ABROAD (13 Dec), at a pit sushi bar only, which stands on the cesspit's own beach: while a leviathan
        // is up somewhere in the cesspit (Here), or an omen of one has been seen (Omen), the whole bar is listening for it,
        // AbroadStars. On the night one is slain (within a day of it), the bar raises its glasses to the divers who did it,
        // SlainNightStars, and the first plate served that night raises the bar's name by SlainNightFame (once a slaying,
        // kept in PitLeviathans.barServed as "<bar>:Slain:<tick>").
        public const float AbroadStars = 0.3f, SlainNightStars = 0.4f, SlainNightFame = 1f;

        public static float Abroad(Building_SushiBar bar, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned || bar.def.defName != PitBar.BarDef) return stars;
            int now = Find.TickManager.TicksGame;
            PitLeviathan up = null, slain = null;
            PitLeviathanRecord upRec = null, slainRec = null;
            for (int i = 0; i < PitLeviathan.All.Count; i++)
            {
                PitLeviathan l = PitLeviathan.All[i];
                PitLeviathanRecord r = PitLeviathans.Rec(l.Key);
                if (r == null) continue;
                if (r.lastSlainTick >= 0 && now - r.lastSlainTick < GenDate.TicksPerDay && (slainRec == null || r.lastSlainTick > slainRec.lastSlainTick)) { slain = l; slainRec = r; }
                if ((r.state == PitLeviathanRecord.Here || r.state == PitLeviathanRecord.Omen) && (upRec == null || r.state == PitLeviathanRecord.Here)) { up = l; upRec = r; }
            }
            if (slain != null)
            {
                why += ", on the night " + slain.Name + " was slain, every glass in the place raised to the divers who did it";
                stars += SlainNightStars;
                PitLeviathans g = PitLeviathans.Get;
                if (g != null)
                {
                    if (g.barServed == null) g.barServed = new List<string>();
                    string k = bar.thingIDNumber + ":Slain:" + slainRec.lastSlainTick;
                    if (!g.barServed.Contains(k))
                    {
                        g.barServed.Add(k);
                        bar.reputation = Mathf.Min(100f, bar.reputation + SlainNightFame);
                        Messages.Message("At " + bar.LabelCap + " on the cesspit's beach they have heard that " + slain.Name + " is slain, and the whole bar is on its feet, glasses up, for the divers who went down and did it. Its name rises.", new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
                return stars;
            }
            if (up != null)
            {
                why += upRec.state == PitLeviathanRecord.Here
                    ? ", with " + up.Name + " abroad in the cesspit below tonight, and the whole bar half listening for it"
                    : ", with an omen of " + up.Name + " seen below, and talk of nothing else at the counter";
                stars += AbroadStars;
            }
            return stars;
        }

        public static float Lure(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned) return 1f;
            int h = GenLocalDate.HourOfDay(bar.Map);
            if (h >= 6 && h < 18) return 1f;
            return bar.InReach(LureDef) != null ? LureDraw : 1f;
        }
    }

    // IRON IN THE BLOOD (ironfoot escargot): for a day, blood loss eases IronMend faster every 250 ticks.
    public class Hediff_PitIronBlood : HediffWithComps
    {
        public override void Tick()
        {
            base.Tick();
            if (pawn == null || pawn.health == null || !pawn.IsHashIntervalTick(250)) return;
            Hediff lost = pawn.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.BloodLoss);
            if (lost != null) lost.Severity = Mathf.Max(0f, lost.Severity - PitLeviathanDishes.IronMend);
        }
    }
}
