# Batch B defs: greenhouse, photographer's studio, roller rink, chemist's shop, tailor's shop.
#   python defs_batchB.py "<...>/Source/staged/files/Defs/CesspitPlacesB.xml"
# LAYERS_TO_ZERO stays empty here (that would edit Cesspit.xml); the layers whose random <features> must become 0 are
# OS_CesspitLayer9_Greenhouse, _Studio, _Rink, _Chemist, _Tailor (their layouts place PottingBench, PortraitCamera,
# SkateHire, DispensingCounter and CuttingTable themselves).
import runpy, os
P = "PassThroughOnly"
ITEMS = [
    # the greenhouse
    ("GlassPane", "greenhouse pane", "A pane of the drowned greenhouse, still in its white glazing bars, gone green right through with years of water. Something has written a word in the green on the inside with one finger, and the word has grown over.", 0.5, None, None, "(1.1,1.1)"),
    ("BeanCanes", "bean canes", "A wigwam of bean canes tied at the top with garden string, and the runner beans have gone on climbing past the top of it into the water, flowering scarlet, with pods hanging that nobody will ever pick.", 0.3, None, None, "(1.5,1.5)"),
    ("TomatoVines", "tomato vines", "Tomato plants tied to their canes, grown higher than a diver, heavy with fruit, most of it green and some of it red. They smell, when you brush them, exactly as tomato plants smell in a greenhouse in August.", 0.3, None, None, "(1.5,1.5)"),
    ("WaterButt", "water butt", "A wooden water butt with iron hoops, full to the brim with water that is, somehow, rainwater, soft and cold, with a dented tin dipper floating in it.", 0.5, None, None, "(1.3,1.3)"),
    ("Wheelbarrow", "wheelbarrow", "A wooden wheelbarrow, half full of good dark soil, with a garden fork laid across it. It was left by the shed to be finished after lunch.", 0.4, None, None, "(1.4,1.4)"),
    # the photographer's studio
    ("BackdropBalustrade", "painted backdrop", "A painted backdrop on its roller: a stone balustrade and a pale sky, the full moon over it painted a little too large. The canvas has gone soft and wavy with the water and the balustrade seems to sway.", 0.2, None, None, "(5.4,5.4)", "(5,1)"),
    ("BackdropGarden", "painted backdrop", "A painted backdrop on its roller: a garden path between clipped trees, roses at its edges, going off to a gate that is not there. Every family in the town once stood in front of it, very still.", 0.2, None, None, "(5.4,5.4)", "(5,1)"),
    ("BackdropSea", "painted backdrop", "A painted backdrop on its roller: a calm sea and one small sailing boat going away, and a sun low over it. It is the only sea down here that is not the real one.", 0.2, None, None, "(5.4,5.4)", "(5,1)"),
    ("VelvetChair", "velvet chair", "A carved gilt chair upholstered in red velvet, its nap worn pale where hundreds of people sat very still for a count of ten. Every camera in the studio is turned on it. It is empty.", 0.3, P, None, "(1.5,1.5)"),
    ("PhotoFrames", "framed photographs", "Photographs in oval frames and square ones, of people nobody knows, in their best clothes, looking out. A wedding, a baby, a man with a bicycle, a girl with a ribbon. None of them is smiling, and all of them are looking at you.", 0.3, None, None, "(1.4,1.4)"),
    ("FlashStand", "flash stand", "A tripod holding up a tray of magnesium powder on a rod, the tray black with old flashes. Now and then, somewhere, there is a flash, and a smell of something burnt, and nothing in the tray has changed.", 0.3, None, None, "(1.5,1.5)"),
    ("DevelopingTrays", "developing trays", "Three white enamel trays on a bench under the red safelight, a print floating face up in each. The faces are still coming up out of the paper, very slowly, as they have been for years.", 0.5, None, "(200,40,30,0)", "(1.4,1.4)"),
    ("RetouchingDesk", "retouching desk", "A sloping glass desk lit from underneath, a glass negative on it and a fine brush beside, a magnifier on a brass stalk. Somebody was taking the lines out of an old woman's face, very gently, one at a time.", 0.5, None, "(240,236,200,0)", "(1.5,1.5)"),
    # the roller rink
    ("RinkRail", "rink rail", "The low rail round the rink, its top worn smooth and pale by hands, the hands of people going round and round holding on, and letting go, and catching hold again.", 0.4, None, None, "(1.15,1.15)"),
    ("HangingMirrorball", "mirrorball", "A mirrorball hanging dark from the roof, every little square of mirror gone dull. Now and then one of them catches something, a light that is not there, and throws it round the rink once.", 0.1, "Standable", None, "(2,2)"),
    ("SkateRack", "skate rack", "Wooden pigeonholes behind the skate-hire counter, a pair of old roller skates in each, laces trailing, a number chalked on the side. The wheels of one pair are still turning, slowly.", 0.6, None, None, "(1.4,1.4)"),
    ("RinkOrgan", "rink organ", "A band organ against the rink wall, red and gold, its pipes full of sea and its little carved drummers holding their sticks up, waiting for the next waltz. Sometimes it gets as far as the first bar.", 0.8, None, None, "(3.4,3.4)", "(3,2)"),
    # the chemist's shop
    ("ApothecaryDrawers", "apothecary drawers", "Little wooden drawers to the ceiling, hundreds of them, each with a porcelain label in faded gold: Rad. Rhei, Pulv. Ipecac, Flor. Sulph, and one that only says FOR SORROW. That one is locked.", 0.8, None, None, "(1.4,1.4)"),
    ("CarboyRed", "red carboy", "A great glass carboy of red water in the window, on its turned stand, still throwing its red light across the dark boards of the floor, as it did across the wet street outside, to say: here is the chemist's.", 0.5, None, "(220,50,60,0)", "(1.5,1.5)"),
    ("CarboyGreen", "green carboy", "A great glass carboy of green water in the window, on its turned stand, still throwing its green light across the dark boards of the floor. It has not lost any of its colour. Nothing knows what is in it.", 0.5, None, "(50,200,110,0)", "(1.5,1.5)"),
    ("CarboyBlue", "blue carboy", "A great glass carboy of blue water in the window, on its turned stand, its blue light lying on the floor like a pool you could step into. People used to walk a long way at night just to see it lit.", 0.5, None, "(60,110,230,0)", "(1.5,1.5)"),
    ("WeighingMachine", "weighing machine", "A brass weighing machine you stand on, a great round dial, and in gold letters YOUR WEIGHT AND YOUR FORTUNE, ONE PENNY. Stand on it and the needle moves, a little, as if you weighed almost nothing.", 0.5, None, None, "(1.5,1.5)"),
    ("JarShelf", "shelf of jars", "Rows of stoppered jars on dark shelves, things in them nobody can name: dried roots, little seeds, a powder the colour of rust, something curled up asleep. The labels have all come off and lie in the bottoms of the jars.", 0.6, None, None, "(1.4,1.4)"),
    ("RetortBench", "retort bench", "A bench of glass retorts and flasks on their stands in the back room, tubes running from one to the next, and a spirit lamp still burning blue under one of them. Whatever it is making is nearly done.", 0.5, None, None, "(1.5,1.5)"),
    # the tailor's shop
    ("ClothBolts", "bolts of cloth", "Bolts of cloth on deep shelves to the ceiling, serge and tweed and worsted and barathea, every colour gone grey with the water, each with a little card pinned to it: the name, the weight, the price a yard.", 0.7, None, None, "(1.4,1.4)"),
    ("HalfSuitDummy", "dummy in a half-finished suit", "A tailor's dummy standing in a suit that was never finished, one sleeve only pinned on, the tacking still in in white thread. It is cut for somebody broad in the shoulder who stooped a little. They never came for the second fitting.", 0.4, None, None, "(1.5,1.5)"),
    ("TapeMeasures", "tape measures", "Tape measures hanging from a row of brass hooks, yellow and white, one of them fallen to the floor in a coil. They sway in the water as if somebody had just taken one down.", 0.3, None, None, "(1.3,1.3)"),
    ("SewingMachine", "sewing machine", "A black and gold sewing machine on its iron treadle table, a waistcoat half through it under the foot. Now and then it runs for a moment, a few stitches, and stops.", 0.5, None, None, "(1.4,1.4)"),
    ("FittingCurtain", "fitting-room curtain", "The fitting-room curtain, heavy green velvet on brass rings, drawn halfway across. Behind it you can see the edge of a mirror, and in the mirror the edge of somebody.", 0.2, P, None, "(1.4,1.4)"),
    ("ThreeWayMirror", "three-way mirror", "Three tall gilt-framed mirrors hinged together and angled in, in the fitting room at the back. Stand in the middle and you see yourself from the front and both sides at once, as nobody ever does.", 0.6, None, None, "(1.9,1.9)"),
    # shared by batch B's shops
    ("BentwoodChair", "bentwood chair", "A customer's chair of steamed beech, its cane seat sagging in the middle, set where people waited to be seen to. It has been waiting so long itself that it creaks when nobody sits down.", 0.3, P, None, "(1.3,1.3)"),
    ("RinkTable", "rink-side table", "A little round tin table by the snack bar, two mugs of cocoa gone cold on it and a skate key between them. Whoever they were, they meant to come back after one more go round.", 0.4, None, None, "(1.4,1.4)"),
    ("GardenTools", "garden tools", "Spades and forks, a rake and a hoe, each hung on its own nail along a board, their handles worn dark where the hands went. The spade is still clean. Nobody has dug anything since it was put away.", 0.4, None, None, "(1.4,1.4)"),
    ("ChevalGlass", "cheval glass", "A tall swing mirror on a mahogany stand, tipped a little back, for seeing yourself whole before you went in to be looked at. It shows the room just as it is, which is worse.", 0.4, None, None, "(1.5,1.5)"),
    ("CostumeRail", "costume rail", "A rail of things to be photographed in: a sailor suit, a christening gown, a soldier's tunic with gold frogging, a fur tippet. Somebody's whole life could be dressed from it, one picture at a time.", 0.5, None, None, "(1.4,1.4)"),
]
LAYERS_TO_ZERO = []
runpy.run_path(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': LAYERS_TO_ZERO})
