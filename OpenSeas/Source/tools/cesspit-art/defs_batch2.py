# Batch 2 defs: library, lost property office, clockworks, nursery, fairground, menagerie.
#   python defs_batch2.py "<...>/Source/staged/files/Defs/Cesspit.xml"
import runpy, os, sys, re
P = "PassThroughOnly"
ITEMS = [
    ("ReadingDesk", "reading desk", "A desk in the round reading room, its leather top gone soft, a green-shaded lamp still lit and a book left open at a page nobody can read. The chair has been pushed back as if the reader had only gone to fetch another.", 0.5, None, "(120,220,140,0)"),
    ("CardCatalogue", "card catalogue", "A cabinet of a hundred small drawers, each with a brass pull and a card in a slot. Pull one out and the cards are all there, swollen together into a single block, every book in the library catalogued in a hand that has run.", 0.7, None, None),
    ("FallenBooks", "toppled bookcase", "A bookcase gone over on its face, and its books fanned out across the floor where they slid. They are swollen but whole. Somebody has started to pick them up and stack them, and stopped.", 0.3, P, None),
    ("LibraryLadder", "library ladder", "A tall oak ladder on a brass rail, for the shelves nobody can reach. It has been pushed along to the end of the aisle, and it rolls back a little on its own when the water moves.", 0.3, None, None),
    ("CounterBell", "counter bell", "A brass bell on the long counter of the lost property office, and a card beside it: PLEASE RING FOR ATTENTION. It rings very clearly, even down here. Nobody comes.", 0.6, None, None),
    ("Bench", "bench", "A plain wooden bench with a slatted back, the varnish worn pale where people sat and waited. They waited a long time, by the look of it.", 0.3, P, None),
    ("LostHeap", "heap of lost things", "A heap of things the sea took and nobody has come for: a suitcase, an umbrella, one boot, a hat, a teddy bear, each with a brown paper tag tied on with string, each tag written up in the same patient hand.", 0.6, None, None),
    ("UmbrellaStand", "umbrella stand", "An iron stand crammed with lost umbrellas and walking sticks, every one tagged. The tags say where each was found: a tram, a pier, a funeral, the sea.", 0.4, None, None),
    ("LedgerDesk", "clerk's desk", "A clerk's high desk with a sloping top, a fat ledger open on it in columns of small writing, an inkwell and a dipped pen laid in the gutter. The last line is half written.", 0.5, None, None),
    ("GearWheel", "great wheel", "A brass gear wheel as broad as a barn, lying on its arbor, its teeth worn bright where they bit. It turns, very slowly, a tooth an hour, and everything else turns with it.", 0.9, None, None, "(5.6,5.6)", "(5,5)"),
    ("Escapement", "escapement", "The escape wheel and the anchor rocking over it, tick and tock, one pallet and then the other, letting the whole great clock go one tooth at a time. Stand close and it ticks in your teeth.", 0.8, None, None, "(3.4,3.4)", "(3,3)"),
    ("PendulumBob", "pendulum bob", "The bob of a pendulum as long as a street: a brass disc taller than a man on the end of its rod, swinging so slowly that you only see it has moved when you look away and look back.", 0.9, None, None, "(3.4,3.4)", "(3,3)"),
    ("Cog", "loose cog", "A cog wheel that came out of the clockworks somewhere and was never put back. It lies on the brass floor, its teeth clean, waiting for whatever it was taken out of to notice.", 0.3, P, None),
    ("RockingChair", "nursing chair", "A low nursing chair on rockers with a shawl over one arm, set where the nursemaid could see every cradle. It rocks a little when nobody is in it, in time with them.", 0.3, P, None),
    ("ToyChest", "toy chest", "A painted toy chest with its lid up: a teddy bear, a drum, wooden blocks with letters on them. Everything is put away tidily, as if somebody had been told to before bed.", 0.5, None, None),
    ("NurseryFire", "nursery fire", "A small coal fire in a tiled fireplace, with a brass fireguard round it that a child could not climb. The coals are still red under all that water, and there are little socks drying on the guard.", 0.6, None, "(255,140,70,0)"),
    ("ClothesHorse", "clothes horse", "A wooden clothes horse hung with little vests and nappies and a christening gown, airing. They have been airing for a very long time.", 0.4, None, None),
    ("TinBath", "tin bath", "A tin bath set out on the nursery floor with a jug and a folded towel beside it, the water in it the same as the water everywhere else, and still, somehow, just warm enough.", 0.4, None, None),
    ("BigWheel", "big wheel", "The big wheel of the drowned fairground, its lights all on, its little painted gondolas swinging empty, turning in the current so slowly that it seems to stop at the top, every time, to let somebody look out.", 0.9, None, "(255,230,150,0)", "(10,10)", "(7,2)"),
    ("PrizeStall", "prize stall", "A stall under a red and white striped canopy, its shelves full of prizes: goldfish in bowls, plaster dogs, teddy bears, china ladies. Three throws a penny. The pennies are still in the tin.", 0.7, None, None, "(3.4,3.4)", "(3,2)"),
    ("FairOrgan", "fairground organ", "A gilded fairground organ with its pipes and drums and little carved figures that strike the bells, playing three notes over and over, very softly, as if it had forgotten the rest of the tune.", 0.8, None, None),
    ("Dodgem", "dodgem car", "A dodgem car with its pole up to the dark, its rubber bumper perished, the steering wheel turned hard over. It moves an inch now and then, as if somebody were still trying to get out of a corner.", 0.6, None, None),
    ("TicketBooth", "ticket booth", "A little striped kiosk with a window and a roll of pink tickets on the sill, ADMIT ONE. The ticket seller's stool is still warm. There is no ticket seller.", 0.7, None, None),
    ("ShowmansWagon", "showman's wagon", "The showman's living van, painted green and gold, with its chimney and its little steps and lace at the windows. The lamp inside is lit. Through the window you can see a table laid for one.", 0.9, None, None, "(3.6,3.6)", "(3,2)"),
    ("StrawBale", "straw bale", "A bale of straw for the cages, its strings cut and half of it spread already. It has not rotted. Nothing down here rots the way it should.", 0.5, None, None),
    ("WaterTrough", "water trough", "A long wooden trough for the animals, full of green water that is somehow not the sea, though the sea is all around it.", 0.5, None, None),
]
LAYERS_TO_ZERO = ["OS_CesspitLayer9_" + k for k in ("Library", "Lost", "Clock", "Nursery", "Fair", "Menagerie")]
runpy.run_path(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': LAYERS_TO_ZERO})
# chairs and booths are sat on, not walked round: let them be passed through, like the other seats
p = sys.argv[1]; t = open(p, encoding='utf-8', newline='').read(); NL = '\r\n' if '\r\n' in t else '\n'
for n in ("WireChair", "Booth"):
    i = t.index('<defName>OS_PitFeature_%s</defName>' % n); j = t.index('</ThingDef>', i)
    if '<passability>' not in t[i:j]:
        k = t.index('<fillPercent>', i); t = t[:k] + '<passability>PassThroughOnly</passability>' + NL + '    ' + t[k:]
open(p, 'w', encoding='utf-8', newline='').write(t)
