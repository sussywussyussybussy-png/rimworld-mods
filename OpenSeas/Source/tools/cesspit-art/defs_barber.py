# The drowned barber's (round 7), into staged/files/Defs/CesspitBarber.xml:   python defs_barber.py
# Also the hotel's taxicabs (round 5 used the garage's car), day and night (PitNightShift swaps them).
import runpy, sys, os
H = os.path.dirname(os.path.abspath(__file__))
ITEMS = [
    ("BarberPole", "barber's pole", "A barber's pole on its bracket by the door, the red and white spiral in its glass case turning slowly upward for ever and never getting anywhere. The motor that turned it is rusted solid.", 0.2, "PassThroughOnly", None),
    ("BarberTill", "till", "A little brass till on the end of the counter, the drawer out, a saucer of change beside it. The last price rung up is sixpence: a short back and sides. The sixpence is in the drawer.", 0.5, None, None),
    ("TowelSteamer", "towel steamer", "A copper urn on legs with hot towels rolled in its rack, and it is still steaming, and the towels are still hot, a long way under the cold water. It smells of bay rum.", 0.5, None, "(255,190,120,0)"),
    ("ShavingStand", "shaving stand", "A marble-topped washstand with a basin and jug, the customers' own shaving mugs in a row with their names on in gold, the brushes standing in them, and the strop hanging from its hook, worn to a shine.", 0.5, None, None),
    ("WaitingTable", "waiting table", "A low table by the waiting bench with the magazines fanned out on it, a year of them, all the same year, and an ashtray with a cigarette in it that has never quite gone out.", 0.4, None, None),
    ("CapPegs", "cap pegs", "A board of brass pegs by the door of the barber's, a flat cap, a trilby, a schoolboy's cap and a muffler hung on them, each waiting for somebody who was next.", 0.2, "PassThroughOnly", None),
    ("Dustbin", "dustbin", "A galvanised dustbin with its lid on crooked, full of cut hair swept up and tipped in, all colours, a whole town's worth.", 0.4, None, None),
    ("PillarBox", "pillar box", "A red pillar box at the kerb, the times of collection on its little enamel plate. The last collection never came. If you put your ear to the slot you can hear the letters shifting about inside.", 0.4, None, None),
    ("ReflectedChair", "chair in the mirror", "A barber's chair the wrong way round, the leather gone green and cold to touch, in the shop on the other side of the glass. Everything in here is the wrong way round. Nothing in here was ever sat in.", 0.5, None, None),
    ("ReflectedSitter", "somebody in the mirror", "A barber's chair in the shop on the other side of the glass, and at night somebody is sitting in it under a white cape, very still, with their face to the mirror, waiting to be seen to. In the morning the chair is empty.", 0.5, None, "(170,220,210,0)"),
    ("Taxicab", "taxicab", "A black taxicab on the rank outside the drowned hotel, its flag up for hire, a rug folded on the back seat. The meter has stopped at one and nine. The driver has gone in for a cup of tea.", 0.8, None, None, "(5.2,5.2)", "(3,5)"),
    ("TaxicabLit", "taxicab, for hire", "A black taxicab on the rank outside the drowned hotel at night, the little FOR HIRE lamp lit on its roof and its headlamps on. Nobody is in it. It is ready to take you anywhere at all.", 0.8, None, "(255,220,140,0)", "(5.2,5.2)", "(3,5)"),
    ("ShopBlind", "shop, closed", "A shop across the street from the drowned barber's with its blind pulled down and a CLOSED card hung on a string in the door. It was early closing day. It has been early closing day ever since, all down the street.", 1.0, None, None, "(1.0,1.0)"),
]
sys.argv = ['make_feature_defs.py', os.path.join(H, '..', '..', 'staged', 'files', 'Defs', 'CesspitBarber.xml')]
runpy.run_path(os.path.join(H, 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': []})
