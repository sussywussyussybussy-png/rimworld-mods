# The wishing floor (round 13), into staged/files/Defs/CesspitWishes.xml:   python defs_wishes.py
import runpy, sys, os
H = os.path.dirname(os.path.abspath(__file__))
ITEMS = [
    ("WellStones", "well-stones", "Dressed stones from the coping of a well, curved to fit a ring, moss still on their tops. The well they came from is up there somewhere, in somebody's yard, a stone short.", 0.4, "PassThroughOnly", None),
    ("CoinHeap", "heap of coins", "The coins heaped up knee-deep under a well, where they land: green copper, black silver, brass that was thrown this week. A child's wish is lighter than a grown man's, they say, and lands on top.", 0.5, "PassThroughOnly", None),
    ("FallenWellRoof", "fallen well roof", "The little pitched roof off a wishing well, shingles and all, lying on the coins with the windlass still on it and the handle sticking out. It came down whole, as if somebody up there had wished too hard.", 0.6, "PassThroughOnly", None, "(1.6,1.6)"),
    ("WellDoll", "doll", "A china doll lying face up on the coins in a dress gone grey, with one shoe. Dropped down a well a long time ago, and somebody cried about it, and somebody said she would be all right down there.", 0.3, None, None),
    ("EmptyRope", "rope", "A rope hanging down out of the dark over the coins, frayed at the end, with nothing on it. Every so often it twitches, as if somebody up there has picked it up and then put it down again.", 0.2, None, None),
    ("RopeLantern", "lantern on a rope", "A lantern let down on a rope out of the dark, at night, turning slowly over the coins: somebody up there looking for something they dropped down their well. It goes up again before morning, and whatever it was, it is still here.", 0.2, None, "(255,200,110,0)"),
]
sys.argv = ['make_feature_defs.py', os.path.join(H, '..', '..', 'staged', 'files', 'Defs', 'CesspitWishes.xml')]
runpy.run_path(os.path.join(H, 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': []})
