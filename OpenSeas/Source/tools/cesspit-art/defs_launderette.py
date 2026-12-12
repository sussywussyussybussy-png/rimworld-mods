# The drowned launderette (round 10), into staged/files/Defs/CesspitLaunderette.xml:   python defs_launderette.py
import runpy, sys, os
H = os.path.dirname(os.path.abspath(__file__))
ITEMS = [
    ("TumbleDryer", "tumble dryer", "A tumble dryer in the row along the back wall of the launderette, its door shut on a load nobody came back for, the drum still, the glass misted from inside. Thirty minutes for a shilling.", 0.9, None, None),
    ("TumbleDryerOn", "tumble dryer, going", "A tumble dryer at night, lit inside and going round by itself, somebody's shirts and a red jumper and one sock tumbling over and over in the warm, and the whole row of them going, a soft roaring, like a sea.", 0.9, None, "(255,200,130,0)"),
    ("BigDryer", "the biggest dryer", "The big drum dryer in the corner, for blankets and eiderdowns, twice the size of the rest, its door ajar and something big and warm and brown asleep inside it, breathing slowly. Let it sleep.", 1.0, None, None, "(2.2,2.2)", "(2,2)"),
    ("SoapDispenser", "soap machine", "A red vending machine of little boxes of soap powder behind glass, a sixpence a box, one box dropped in the tray and never taken. The powder smells of a clean that is not quite like anything else.", 0.8, None, None),
    ("ChangeMachine", "change machine", "A steel change machine on the wall that took a ten-shilling note and gave back shillings for the machines, and the cup is full of them, cold and heavy, nobody's.", 0.6, None, None),
    ("NoticeBoard", "notice board", "The cork board by the door with its cards: ironing done, reasonable; room to let, no pets; cat lost, answers to Sixpence; and one in a child's writing: FOUND, ONE SOCK, BLUE, ASK AT COUNTER.", 0.2, "PassThroughOnly", None),
    ("ServiceWashBags", "service wash", "The service-wash counter, the bags of laundry on it washed and dried and folded, each with its ticket and a name, waiting to be collected. Some of the names are of people in the colony.", 0.6, None, None),
    ("Boiler", "boiler", "The launderette's boiler in its back room, copper and iron, the pressure gauge just in the green, the pilot light blue in its little window. It keeps every machine in the place hot, and it has never once gone out.", 1.0, None, None),
    ("RollerShutter", "shop, shuttered", "A shop on the parade with its roller shutter down and padlocked, a bill half torn off it, hopscotch chalked at its foot. It is Sunday on the parade, and it has been Sunday for a very long time.", 1.0, None, None, "(1.0,1.0)"),
    ("BelishaBeacon", "Belisha beacon", "An amber globe on a black-and-white pole at the zebra crossing, blinking slowly on and off, on and off, for nobody crossing.", 0.2, "PassThroughOnly", "(250,170,40,0)"),
    ("PhoneBox", "telephone box", "A red telephone box on the corner by the launderette, the directory on its shelf, the receiver on its hook. It takes four pennies. There are four pennies on the shelf.", 0.8, None, None),
    ("PhoneBoxLit", "telephone box, lit", "The red telephone box at night, lit up inside, and the telephone in it ringing and ringing. If anybody answered it, it would be for them.", 0.8, None, "(255,236,170,0)"),
    ("BusShelter", "bus shelter", "A glass bus shelter with a bench in it and the timetable in its frame. The last bus was the 11.10. A ticket from it is lying on the floor, clipped.", 0.4, "PassThroughOnly", None, "(1.5,1.5)"),
]
sys.argv = ['make_feature_defs.py', os.path.join(H, '..', '..', 'staged', 'files', 'Defs', 'CesspitLaunderette.xml')]
runpy.run_path(os.path.join(H, 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': []})
