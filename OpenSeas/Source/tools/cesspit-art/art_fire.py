# The drowned fire station (round 8 of the perfect cesspit): the brass poles, the great alarm bell, the buckets on their
# hooks, the watch desk and the call board, the mess table, the drill tower, the hoses hung to dry, a hydrant, the wheeled
# escape ladder, and across the road the last house they went out to: its charred beams, the hose run out across the road.
#   python art_fire.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
import math
from furniture_base import *
RED = (180, 36, 36, 255); REDD = (130, 24, 24, 255); BRASS = (214, 178, 84, 255); BRASSD = (160, 126, 50, 255)
CANVAS = (200, 186, 150, 255); BRICK = (150, 74, 56, 255); CHAR = (40, 32, 28, 255); EMBER = (200, 90, 40, 255)

c = C()   # the brass pole: down through a round hole in the ceiling, a ring of rubber mat round its foot
c.e(20, 20, 108, 108, (40, 40, 44, 255)); c.e(30, 30, 98, 98, (70, 70, 76, 255), w=1)
for a in range(0, 360, 30): x, y = 64 + 30 * math.cos(math.radians(a)), 64 + 30 * math.sin(math.radians(a)); c.l([(64, 64), (x, y)], (54, 54, 58, 255), 2)
c.e(48, 48, 80, 80, BRASS); c.e(54, 54, 70, 70, (250, 230, 150, 255), w=0)
c.save('FirePole')

c = C()   # the great alarm bell on its wall bracket, the striker, the brass gone green round the rim
c.r(8, 4, 120, 18, WOODD, rad=3); c.l([(64, 18), (64, 30)], OL, 5)
c.p([(30, 104), (36, 52), (50, 32), (78, 32), (92, 52), (98, 104)], BRASS); c.r(24, 100, 104, 112, BRASSD, rad=4)
c.l([(40, 102), (88, 102)], (90, 150, 120, 255), 3); c.l([(46, 50), (44, 94)], (250, 230, 160, 255), 3)
c.e(56, 108, 72, 124, OL, w=0)
c.save('AlarmBell')

c = C()   # the fire buckets: a row of red buckets on hooks, FIRE in white on each, sand in some, water in others
c.r(2, 10, 126, 22, WOODD, rad=2)
for i, x in enumerate((6, 46, 86)):
    c.l([(x + 18, 22), (x + 18, 34)], OL, 2); c.p([(x, 36), (x + 36, 36), (x + 32, 110), (x + 4, 110)], RED)
    c.e(x + 2, 30, x + 34, 44, (220, 200, 150, 255) if i == 1 else (120, 160, 180, 255), w=2)
    c.l([(x + 10, 70), (x + 26, 70)], (240, 240, 236, 255), 3)
c.save('FireBuckets')

c = C()   # the watch desk: the day book open, a candlestick telephone, the inkstand, the turnout bell push
c.r(4, 30, 124, 104, WOOD, rad=3); c.r(10, 36, 118, 98, (150, 108, 70, 255), w=1)
c.r(18, 44, 70, 86, (240, 234, 214, 255), w=1.5); c.l([(44, 44), (44, 86)], (150, 130, 100, 255), 1.5)
for y in range(50, 84, 6): c.l([(22, y), (40, y)], (120, 120, 140, 255), 1); c.l([(48, y), (66, y)], (120, 120, 140, 255), 1)
c.e(80, 44, 100, 64, OL); c.l([(90, 64), (90, 86)], OL, 4); c.e(82, 82, 98, 94, OL)
c.r(104, 46, 116, 58, BRASS, w=1.5); c.e(104, 74, 116, 86, RED, w=1.5)
c.save('WatchDesk')

c = C()   # the call board: a blackboard of the watch and the turnout, a map of the district with pins in it
c.r(2, 14, 126, 108, (60, 44, 32, 255), rad=2); c.r(8, 20, 66, 102, (40, 48, 44, 255), w=1)
for y in range(30, 98, 10): c.l([(12, y), (56, y - 1)], (220, 220, 210, 255), 1.5)
c.r(72, 20, 120, 102, (226, 216, 180, 255), w=1)
c.l([(76, 40), (96, 50), (116, 44)], (120, 150, 190, 255), 2); c.l([(90, 24), (86, 98)], (170, 150, 120, 255), 1.5)
for x, y in [(80, 60), (100, 72), (110, 36), (92, 88)]: c.e(x - 3, y - 3, x + 3, y + 3, RED, w=1)
c.save('CallBoard')

c = C()   # the mess table: a scrubbed table, enamel mugs, a game of draughts left half played, a newspaper
c.r(4, 30, 124, 98, (196, 170, 130, 255), rad=3); c.r(10, 36, 118, 92, (210, 186, 148, 255), w=1)
for i in range(4):
    for j in range(4): c.r(20 + i * 8, 44 + j * 8, 28 + i * 8, 52 + j * 8, (40, 36, 32, 255) if (i + j) % 2 else (230, 220, 190, 255), w=0)
for x, y, col in [(26, 52, RED), (34, 60, (240, 240, 236, 255)), (42, 44, RED)]: c.e(x - 3, y - 3, x + 3, y + 3, col, w=1)
for x in (66, 82, 98): c.e(x, 46, x + 12, 58, (230, 236, 240, 255), w=1.5); c.e(x + 3, 49, x + 9, 55, (110, 80, 50, 255), w=0)
c.r(66, 66, 110, 88, (226, 222, 210, 255), w=1); c.l([(70, 72), (106, 72)], (90, 90, 96, 255), 2)
c.save('MessTable')

c = C()   # the drill tower: a square brick tower with a hose hung down it to dry, windows for ladder drill
c.r(4, 4, 124, 124, BRICK); c.r(12, 12, 116, 116, (170, 90, 66, 255), w=1)
for y in range(16, 116, 10): c.l([(12, y), (116, y)], (130, 64, 48, 255), 1)
c.r(48, 48, 80, 80, (50, 50, 56, 255)); c.r(54, 54, 74, 74, (70, 70, 80, 255), w=1)
for x in (24, 92): c.r(x, 24, x + 12, 40, (60, 70, 80, 255), w=2); c.r(x, 88, x + 12, 104, (60, 70, 80, 255), w=2)
c.l([(64, 4), (64, 48)], CANVAS, 6); c.l([(64, 80), (64, 124)], CANVAS, 6)
c.save('DrillTower')

c = C()   # the hose rack: lengths of canvas hose hung over a rail to dry, brass couplings dangling
c.r(2, 14, 126, 24, (90, 90, 96, 255), rad=2)
for x in (16, 44, 72, 100): c.l([(x, 24), (x - 4, 116)], CANVAS, 8); c.l([(x + 10, 24), (x + 12, 112)], CANVAS, 8); c.e(x - 10, 110, x + 2, 122, BRASS, w=1.5)
c.save('HoseRack')

c = C()   # a hydrant: a red pillar hydrant at the kerb, its caps, a key left on top
c.e(30, 30, 98, 98, RED); c.e(40, 40, 88, 88, REDD, w=1); c.e(52, 52, 76, 76, BRASS)
c.r(14, 56, 30, 72, RED); c.r(98, 56, 114, 72, RED); c.l([(56, 64), (72, 64)], OL, 3)
c.save('Hydrant')

c = C()   # the wheeled escape: a long wooden ladder on two great wheels, the extensions folded down
c.e(4, 30, 30, 98, OL); c.e(10, 36, 24, 92, (110, 80, 50, 255), w=1); c.e(98, 30, 124, 98, OL); c.e(104, 36, 118, 92, (110, 80, 50, 255), w=1)
c.r(28, 4, 44, 124, (150, 104, 60, 255)); c.r(84, 4, 100, 124, (150, 104, 60, 255))
for y in range(12, 124, 10): c.l([(44, y), (84, y)], (170, 124, 76, 255), 4)
c.r(54, 50, 74, 76, RED, w=2)
c.save('EscapeLadder')

c = C()   # charred beams: a fallen roof timber burnt black, embers in the cracks that never quite go out
c.p([(6, 40), (120, 70), (114, 92), (2, 62)], CHAR); c.l([(20, 50), (100, 76)], (70, 56, 48, 255), 2)
for x, y in [(30, 54), (58, 62), (86, 72), (104, 80)]: c.e(x - 4, y - 2, x + 4, y + 4, EMBER, w=0)
c.p([(30, 100), (90, 18), (100, 26), (40, 110)], (52, 42, 36, 255))
c.save('CharredBeam')

c = C()   # the hose run out: a flat canvas hose across the ground, a coupling, a kink where it was dropped
c.l([(0, 70), (30, 64), (60, 72), (92, 60), (128, 64)], (120, 110, 90, 255), 14); c.l([(0, 70), (30, 64), (60, 72), (92, 60), (128, 64)], CANVAS, 9)
c.r(56, 62, 68, 80, BRASS, w=1.5)
c.save('HoseRun')
print('ok')

# the night versions: the watch desk with its lamp lit, the burnt house still smouldering
c = C()
c.r(4, 30, 124, 104, WOOD, rad=3); c.r(10, 36, 118, 98, (150, 108, 70, 255), w=1)
c.r(18, 44, 70, 86, (250, 240, 214, 255), w=1.5); c.l([(44, 44), (44, 86)], (150, 130, 100, 255), 1.5)
for y in range(50, 84, 6): c.l([(22, y), (40, y)], (120, 120, 140, 255), 1); c.l([(48, y), (66, y)], (120, 120, 140, 255), 1)
c.e(80, 44, 100, 64, OL); c.l([(90, 64), (90, 86)], OL, 4); c.e(82, 82, 98, 94, OL)
c.e(100, 40, 122, 62, (40, 110, 70, 255), w=1.5); c.e(106, 46, 116, 56, (255, 236, 170, 255), w=0)
c.e(104, 74, 116, 86, (230, 236, 240, 255), w=1.5)
c.save('WatchDeskLit')
c = C()
c.p([(6, 40), (120, 70), (114, 92), (2, 62)], CHAR); c.l([(20, 50), (100, 76)], (230, 120, 50, 255), 2)
for x, y in [(30, 54), (58, 62), (86, 72), (104, 80), (44, 58), (72, 68)]: c.e(x - 5, y - 3, x + 5, y + 5, (255, 150, 60, 255), w=0)
c.p([(30, 100), (90, 18), (100, 26), (40, 110)], (52, 42, 36, 255)); c.l([(40, 96), (92, 26)], (220, 100, 40, 255), 2)
c.save('CharredBeamGlow')
print('night ok')
