# The drowned ballroom's assembly rooms (round 4), into staged/files/Defs/CesspitBallroom.xml:
#   python defs_ballroom.py
import runpy, sys, os
H = os.path.dirname(os.path.abspath(__file__))
ITEMS = [
    ("SupperTable", "supper table", "A long table in the supper room of the drowned ballroom under a white cloth, the silver laid, the glasses out, a candelabrum lit, the jellies still standing in their moulds. Supper was to be at midnight. It is always a little before midnight here.", 0.5, None, None),
    ("CardTable", "card table", "A card table in the drowned ballroom's card room, green baize, a hand of whist dealt for four, the cards face down, the scores kept in pencil on a card. It is somebody's turn. It has been somebody's turn for a long time.", 0.5, None, None, "(1.6,1.6)"),
    ("PunchBowl", "punch bowl", "A great cut-glass punch bowl on a white cloth in the drowned supper room, the ladle in it, the little cups set round. The punch is still red. Nobody would drink it, and every evening there is a little less of it.", 0.5, None, None),
    ("Settee", "settee", "A little gilt settee in rose silk in the drowned ballroom's retiring room, for sitting out a dance. Somebody left a fan on it, and a dance card with every dance taken, all in the same hand.", 0.5, None, None, "(1.8,1.8)"),
    ("StoneBalustrade", "balustrade", "A stone balustrade along the drowned ballroom's terrace, turned balusters under a coping worn smooth by elbows. People came out here to cool down between the dances, and lean, and look at the garden.", 0.4, None, None, "(1.05,1.05)"),
    ("GardenFountain", "garden fountain", "A stone fountain in the middle of the drowned ballroom's garden, a round basin and a dolphin on a column. The water still runs from the dolphin's mouth into the basin, which is impossible, down here, and very peaceful.", 0.6, None, None, "(3.4,3.4)", "(3,3)"),
    ("BoxHedge", "box hedge", "A clipped box hedge round a bed of the drowned garden, low and square, its corners still sharp. Somebody has kept it clipped. There are never any clippings.", 0.5, None, None, "(1.05,1.05)"),
    ("BallroomStair", "grand staircase", "The grand staircase in the drowned ballroom's foyer, white marble with a red carpet held down by gilt rods, sweeping up to a gallery that is not there any more. Everyone came down it to be announced.", 0.0, "Standable", None, "(1.0,1.0)"),
    ("EveningCloaks", "evening cloaks", "A rail in the drowned ballroom's cloakroom, hung with evening cloaks and opera hats, each with its numbered ticket. Every ticket is still on its peg. Everybody who came is still here.", 0.4, None, None),
]
sys.argv = ['make_feature_defs.py', os.path.join(H, '..', '..', 'staged', 'files', 'Defs', 'CesspitBallroom.xml')]
runpy.run_path(os.path.join(H, 'make_feature_defs.py'), init_globals={'ITEMS': ITEMS, 'LAYERS_TO_ZERO': []})
