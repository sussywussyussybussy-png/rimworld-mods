# Batch C defs: the bandstand (park), the waxworks, the pawnshop, the weather station, the motor garage.
#   python defs_batchC.py "<...>/Source/staged/files/Defs/CesspitPlacesC.xml"
# Its own defs file (RimWorld loads every xml under Defs). No layer counts are changed here: see the batch report.
import runpy, os, sys
P = "PassThroughOnly"; S = "Standable"
ITEMS = [
    # the park and its bandstand
    ("Deckchair", "deckchair", "A deckchair in a row of deckchairs facing the bandstand, its striped canvas gone soft and pale. There is a ticket for it tucked in the frame, twopence, and the date has washed off.", 0.3, P, None),
    ("MusicStand", "music stand", "A folding iron music stand on the bandstand, the sheet music still clipped to it and lifting in the current, page by page, as if somebody were reading it through to the end.", 0.3, P, None),
    ("RowingBoat", "rowing boat", "One of the park's rowing boats, number painted on the bow, oars shipped, drawn up where the lake used to be. Somebody's hour was up a very long time ago.", 0.6, None, None, "(4.2,4.2)", "(2,4)"),
    ("LawnMower", "lawn mower", "The park keeper's push mower, its grass box full, left at the end of a stripe. The stripes are still in the grass, all the way down to it, and none after.", 0.4, None, None),
    ("FlowerUrn", "flower urn", "A stone urn on a plinth at the corner of a bed, its geraniums gone to weed and to something else, flowers nobody planted, opening a little when the band plays.", 0.5, None, None),
    ("IronLamppost", "lamp post", "A cast-iron lamp post, its glass clean and its lamp lit, though there is no gas down here and never was. Small fish wait under it in the evenings, as if for somebody.", 0.3, None, "(255,224,150,0)"),
    # the waxworks
    ("RopePost", "rope post", "A brass post and a swag of red velvet rope, to keep the public back from the figures. Nobody has touched the figures. The rope has been moved, though, a little further back each time.", 0.2, P, None),
    ("HorrorsCurtain", "black curtain", "A heavy velvet curtain across a doorway, and a card pinned to it: CHAMBER OF HORRORS, NOT SUITABLE FOR CHILDREN OR NERVOUS PERSONS. It sways a little, as if somebody had just gone through.", 0.1, S, None),
    ("HeadShelf", "shelf of wax heads", "Shelves of wax heads waiting for their bodies, each with its glass eyes in and its hair half pinned, each with a name on a slip under it. Several of the names are of people still living. One is yours.", 0.6, None, None),
    ("WaxPot", "wax pot", "A great iron pot of wax on its burner, still warm, still liquid, a ladle standing in it. A skin forms on it and breaks and forms again, like breathing.", 0.6, None, "(255,170,90,0)"),
    ("EyeTray", "tray of glass eyes", "A velvet-lined tray of glass eyes, sorted by colour, blue and green and brown and grey. They all look the same way, whichever way you turn the tray.", 0.4, None, None),
    ("WaxBench", "modeller's bench", "The modeller's bench, a half-finished head on its turntable, one eye in, the other socket waiting. The spatulas are laid out in order. The wax on them has the print of a thumb.", 0.5, None, None),
    ("CellTableau", "horror tableau", "A scene behind bars: a man in a prison cell with a lantern, waiting to be hanged for something everybody has forgotten. His wax face has run in the water until he looks as if he is sorry.", 0.8, None, None),
    # the pawnshop
    ("ThreeBalls", "three brass balls", "The pawnbroker's sign, three brass balls hanging from a bracket over the door, gone green. They swing very slightly, out of time with each other.", 0.3, None, None),
    ("PledgeShelf", "shelf of pledges", "Shelves to the ceiling of things pledged and never redeemed: a fiddle, a clock, a box of buttons, a doll with a china face, each with its ticket tied on with string, each ticket made out to a name.", 0.7, None, None),
    ("PledgedCoats", "rail of Sunday coats", "A rail of Sunday coats pawned on a Monday to be fetched back on a Saturday, each with its ticket on the sleeve. These were never fetched back. They still smell faintly of church.", 0.5, None, None),
    ("FiddleRack", "rack of fiddles", "Fiddles and a banjo hung up by their scrolls on the wall, pledged by men who played on the piers and the boats. The strings are slack. Now and then one of them hums.", 0.5, None, None),
    ("WindowDisplay", "window display", "The shop window: wedding rings and pocket watches laid out on purple velvet, every one forfeit, the price tickets turned face down. The glass is still clean on the inside.", 0.6, None, None),
    ("PawnSafe", "pawnbroker's safe", "A green iron safe, its door shut, its dial at nought. Whatever was too dear to put on the shelves is in there. It has never been opened, and it ticks.", 0.8, None, None),
    ("BrokersShelf", "the broker's shelf", "A shelf of parcels in brown paper, each tied with string and with a name on it. The broker redeemed these himself, out of his own pocket, and kept them for the people who pawned them.", 0.5, None, None),
    # the weather station
    ("RainGauge", "rain gauge", "A copper rain gauge sunk in the turf, its funnel full to the brim with sea, its measuring glass beside it. The last reading in the book is a little under a tenth of an inch.", 0.3, None, None),
    ("Anemometer", "anemometer", "Three cups on a white mast, turning in the current, the counter in its box still clicking off the miles of wind. A small red vane beside it points out to sea.", 0.4, None, None),
    ("Barometer", "barometer", "A banjo barometer on the station wall, its needle steady between CHANGE and FAIR, the brass set-hand left where somebody last tapped the glass and set it, as if to see.", 0.4, None, None),
    ("ChartChest", "chart drawers", "A plan chest of shallow drawers full of weather charts, isobars drawn on them in blue pencil day after day, and one chart half pulled out with a low drawn on it that never arrived.", 0.6, None, None),
    ("ForecastDesk", "forecaster's desk", "The desk with the forecast book open on it, every forecast written out in a careful hand, wind and weather and visibility, and none of them ever read out. The pen is still wet.", 0.5, None, "(150,220,160,0)"),
    ("SunshineRecorder", "sunshine recorder", "A glass ball on a stone pillar, that burns a line on a card when the sun is out. The card in it now is scorched in a short bright stripe, a little after noon, on a day down here.", 0.4, None, None),
    ("StormCone", "storm cone", "The signal mast, with a black canvas cone hoisted on it point down: gale expected from the south. It has been hoisted for a very long time. The gale has not come.", 0.3, None, None),
    ("WirelessSet", "wireless set", "The station's wireless in its walnut cabinet, its dial lit, tuned between stations. Very faintly, if you put your ear to the cloth, there are the pips before the shipping forecast, and then nothing.", 0.6, None, "(255,220,150,0)"),
    # the motor garage
    ("MotorCar", "motor car", "A motor car booked in for a service and never collected, its paint gone dull, a cardboard tag on the steering wheel with the owner's name and BRAKES, CLUTCH, SEE ME.", 0.9, None, None, "(5.2,5.2)", "(3,5)"),
    ("CarOnRamp", "car on the ramp", "A car still up on the ramp, its wheels hanging, its sump drained into a tray underneath. The work on it is half done. The spanner is still on the nut.", 0.9, None, None, "(5.2,5.2)", "(3,5)"),
    ("TyreStack", "stack of tyres", "A stack of motor tyres, some new with their paper still on and some worn bald, waiting to go on cars that are never coming in.", 0.6, None, None),
    ("OilDrum", "oil drum", "A forty-gallon drum of engine oil with a funnel in the bung. The oil has not mixed with the sea. It lies in the drum, black and patient, under the water.", 0.6, None, None),
    ("MechanicsBench", "mechanic's bench", "The mechanic's bench, every spanner laid out in order of size on the board behind it, a vice at the end with a part still in its jaws, and a mug of tea gone cold, very cold.", 0.6, None, None),
    # second round: pieces of our own where a borrowed one's words belonged to another place
    ("BandInstruments", "the band's instruments", "The band's instruments, left on their chairs on the bandstand as if for the interval: a euphonium, a cornet, a side drum with its sticks crossed on the skin. The interval has gone on a long time.", 0.4, None, None),
    ("KeepersTools", "rack of tools", "A rake, a broom, a hoe and a spade hung up on their pegs in order, a ball of twine on a nail at the end. Each one has a name burnt into the handle, and it is the same name.", 0.4, None, None),
    ("WaxThrone", "wax king's throne", "A gilt throne at the end of the hall of kings, its red plush gone dark, a paste crown left on the seat. The king who sat on it has been taken down for mending, the card says, and will return shortly.", 0.6, None, None),
    ("JobBoard", "job board", "The garage's job board, a card on a hook for every car booked in: the name, the make, what wants doing, the day it was promised for. Every card is still on its hook.", 0.4, None, None),
    ("LookoutGlass", "lookout glass", "The coastguard's long glass on its tripod at the lookout window, trained out to sea on a bearing written on a card beside it. Whatever it was watching for has not come in sight yet.", 0.4, None, None),
    ("Gramophone", "pledged gramophone", "A gramophone with a green horn, pledged with a record still on it, its ticket tied to the crank. Wind it and it plays a dance tune at the wrong speed, slower and slower, and does not quite stop.", 0.5, None, None),
    ("MantelClocks", "shelf of mantel clocks", "A shelf of pledged mantel clocks, every one ticking and every one telling a different time, as if they had been pawned on different days and were each still waiting for theirs.", 0.6, None, None),
    ("SquareClock", "square clock", "The clock on its iron pillar in the middle of the square, where people said they would meet. Both its faces say the same time, and it is not the time.", 0.4, None, None),
]
LAYERS_TO_ZERO = []      # do NOT edit Cesspit.xml from here: the merge zeroes the layer counts
runpy.run_path(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': LAYERS_TO_ZERO})
