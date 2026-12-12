# The drowned bathhouse (round 14), into staged/files/Defs/CesspitBath.xml:   python defs_bath.py
import runpy, sys, os
H = os.path.dirname(os.path.abspath(__file__))
ITEMS = [
    ("BathLockers", "bath lockers", "A rank of wooden lockers in a bathhouse changing room, brass numbers on the doors, and in one of them a key on a red rubber wristband, waiting for whoever has the number. Nobody has come back for their clothes.", 0.6, None, None),
    ("SlipperBath", "slipper bath", "A deep enamel bath in a cubicle of its own, high at one end like a slipper, the taps on the wall outside where the attendant turned them. You paid for hot, and said \"more hot in number six\" through the door, and he did it.", 0.6, "PassThroughOnly", None),
    ("MassageSlab", "massage slab", "A marble slab on a plinth in the hot room, warm to the touch even now, with a wooden headrest worn smooth. A bucket and a brush stand by it. Somebody here was very good with the brush.", 0.5, "PassThroughOnly", None),
    ("TowelStack", "towel shelves", "Slatted shelves of folded towels, white with a green stripe, the bathhouse's own, stacked by somebody careful. They are wet through, of course, and still folded.", 0.5, None, None),
    ("RestCouch", "rest couch", "A cane couch in the cooling room with a folded sheet on it, for lying down after the hot room and thinking about nothing. It still has the shape of the last person who did.", 0.4, None, None),
    ("SteamVent", "steam vent", "A brass grating in the bathhouse floor with steam coming up through it from the pipes below, in white threads that go up and up and do not stop, even down here. The tiles round it are warm.", 0.3, None, "(255,220,190,0)"),
    ("ColdVent", "cold vent", "A brass grating in the bathhouse floor, cold at night, with rime round its bars. Down under it the pipes are knocking, slowly, in a pattern, as if somebody down there were trying to say something.", 0.3, None, None),
]
sys.argv = ['make_feature_defs.py', os.path.join(H, '..', '..', 'staged', 'files', 'Defs', 'CesspitBath.xml')]
runpy.run_path(os.path.join(H, 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': []})
