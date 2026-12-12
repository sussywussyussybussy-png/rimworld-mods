# The drowned grand hotel (round 5), into staged/files/Defs/CesspitHotel.xml:   python defs_hotel.py
import runpy, sys, os
H = os.path.dirname(os.path.abspath(__file__))
ITEMS = [
    ("LockedDoor", "locked door", "A numbered door in a corridor of the drowned grand hotel, mahogany, a brass number, a brass handle that will not turn. Locked. Behind it, now and then, somebody moves about, and a drawer is opened and shut, and they are quiet again.", 1.0, None, None, "(1.0,1.0)"),
    ("LockedDoorDND", "locked door, do not disturb", "A numbered door in a corridor of the drowned grand hotel with a card hung on its handle: PLEASE DO NOT DISTURB. Locked. Whoever hung it out has not taken it in since the night the water came.", 1.0, None, None, "(1.0,1.0)"),
    ("BreakfastTray", "breakfast tray", "A breakfast tray left on the carpet outside a door of the drowned grand hotel, a silver dome, a pot of tea, the morning paper folded. Nobody has taken it in. The tea is still hot. The paper is the same day's every morning.", 0.1, "Standable", None),
    ("RevolvingDoor", "revolving door", "The drowned grand hotel's revolving door, four glazed wings on a brass post in a round drum. It turns by itself, slowly, as if someone were always just going in or coming out, and it gives a little push to whoever passes through.", 0.3, "PassThroughOnly", None, "(2.2,2.2)", "(2,2)"),
    ("DiningTable", "restaurant table", "A round table in the drowned grand hotel's restaurant, a white cloth, laid for two, a rose in a silver vase, the two chairs pulled out a little. A table for two, booked for eight o'clock, every night.", 0.5, None, None, "(1.6,1.6)"),
    ("BarCounter", "bar", "The mahogany bar of the drowned grand hotel, its brass foot rail, the beer pulls, glasses set out upside down on a cloth, a bottle left open. Last orders was called a long time ago and nobody went home.", 0.6, None, None, "(1.05,1.05)"),
    ("GrandPiano", "grand piano", "A black grand piano in the drowned hotel's palm court, its lid up on the stick, the music open at something light for the afternoon. Sometimes at tea time it plays a little, and the palms lean towards it.", 0.6, None, None, "(2.4,2.4)", "(2,2)"),
    ("HotelStair", "grand staircase", "The drowned grand hotel's staircase, white marble with a red carpet held down by brass rods, going up from the lobby to the first floor, which is not there. The carpet is worn in the middle, from guests coming down to dinner.", 0.0, "Standable", None, "(1.0,1.0)"),
]
sys.argv = ['make_feature_defs.py', os.path.join(H, '..', '..', 'staged', 'files', 'Defs', 'CesspitHotel.xml')]
runpy.run_path(os.path.join(H, 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': []})
