# The drowned cottage hospital (round 6 of the perfect cesspit): the operating table and the theatre lamp, a wheelchair,
# a child's cot, the ward table with its flowers, the old motor ambulance.
#   python art_hospital.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
import math
from furniture_base import *
WHITE = (236, 238, 236, 255); ENAMEL = (220, 226, 222, 255); CHROME = (190, 196, 200, 255); IRON = (70, 74, 78, 255)
CREAMG = (226, 222, 200, 255); GREENH = (120, 160, 130, 255); RED = (180, 40, 40, 255); WOODL = (170, 130, 86, 255)

c = C()   # operating table: a long white table on its column, the straps, a folded sheet, the head rest
c.r(40, 4, 88, 124, CHROME, rad=6); c.r(44, 8, 84, 120, WHITE, rad=4, w=1)
c.e(52, 10, 76, 30, ENAMEL, w=1); c.l([(44, 60), (84, 60)], (110, 90, 70, 255), 3); c.l([(44, 92), (84, 92)], (110, 90, 70, 255), 3)
c.r(48, 98, 80, 114, (210, 230, 220, 255), w=1)
c.e(56, 54, 72, 70, IRON, w=0)
c.save('OperatingTable')

c = C()   # theatre lamp: the great round lamp on its stand over the table, still lit
c.l([(64, 124), (64, 70)], IRON, 5); c.r(44, 118, 84, 126, IRON, rad=2)
c.e(14, 14, 114, 114, CHROME); c.e(22, 22, 106, 106, (255, 246, 210, 255), w=1.5)
for a in range(0, 360, 60): x, y = 64 + 26 * math.cos(math.radians(a)), 64 + 26 * math.sin(math.radians(a)); c.e(x - 8, y - 8, x + 8, y + 8, (255, 252, 236, 255), w=1)
c.e(56, 56, 72, 72, (255, 252, 236, 255), w=1)
c.save('TheatreLamp')

c = C()   # wheelchair: a cane-backed bath chair on big wheels, a tartan rug folded on the seat
c.e(4, 30, 30, 104, IRON); c.e(98, 30, 124, 104, IRON); c.e(8, 34, 26, 100, (110, 110, 116, 255), w=1); c.e(102, 34, 120, 100, (110, 110, 116, 255), w=1)
c.r(28, 24, 100, 104, WOODL, rad=6); c.r(34, 30, 94, 56, (200, 170, 110, 255), w=1)
for x in range(38, 92, 6): c.l([(x, 30), (x, 56)], (170, 140, 90, 255), 1)
c.r(34, 60, 94, 98, (130, 40, 40, 255), rad=3); c.l([(34, 72), (94, 72)], (40, 90, 60, 255), 3); c.l([(34, 86), (94, 86)], (40, 90, 60, 255), 3)
c.e(56, 110, 72, 126, IRON)
c.save('Wheelchair')

c = C()   # hospital cot: a small iron cot with high sides, a knitted blanket, a woollen rabbit
c.r(20, 8, 108, 120, WHITE, rad=4); c.r(28, 16, 100, 112, (230, 230, 236, 255), w=1)
for x in range(28, 104, 8): c.l([(x, 8), (x, 16)], CHROME, 2); c.l([(x, 112), (x, 120)], CHROME, 2)
c.r(30, 50, 98, 110, (200, 160, 200, 255), w=1)
for y in range(56, 108, 8): c.l([(30, y), (98, y)], (180, 140, 180, 255), 1)
c.e(44, 22, 84, 44, WHITE, w=1)
c.e(70, 28, 82, 40, (200, 190, 170, 255), w=1); c.l([(74, 22), (72, 30)], (200, 190, 170, 255), 3); c.l([(80, 22), (80, 30)], (200, 190, 170, 255), 3)
c.save('HospitalCot')

c = C()   # ward table: a scrubbed table down the middle of the ward, a vase of flowers, a water jug and glasses, the post
c.r(6, 34, 122, 94, (200, 176, 140, 255), rad=3); c.r(12, 40, 116, 88, (214, 192, 158, 255), w=1)
c.e(20, 50, 44, 78, (200, 220, 236, 200), w=1.5)
for x, y, col in [(26, 54, (220, 70, 90, 255)), (36, 52, (240, 200, 70, 255)), (30, 64, (230, 230, 240, 255)), (40, 62, (200, 90, 160, 255))]: c.e(x - 5, y - 5, x + 5, y + 5, col, w=1)
c.r(60, 46, 76, 74, (210, 230, 240, 200), w=1.5); for_x = [84, 96]
for x in for_x: c.e(x - 5, 52, x + 5, 62, (220, 236, 244, 200), w=1)
c.r(84, 70, 110, 86, CREAMG, w=1); c.l([(88, 76), (106, 76)], (90, 90, 96, 255), 1)
c.save('WardTable')

c = C()   # motor ambulance: a square cream van with a red cross, its back doors shut, its bell on the bonnet
c.r(18, 2, 110, 126, CREAMG, rad=8); c.r(24, 8, 104, 34, (180, 190, 196, 255), w=1.5)
c.r(24, 40, 104, 120, (234, 230, 210, 255), w=1)
c.r(56, 62, 72, 102, RED, w=0); c.r(44, 74, 84, 90, RED, w=0)
c.e(58, 12, 70, 24, (214, 178, 84, 255), w=1)
for x, y in [(14, 24), (114, 24), (14, 100), (114, 100)]: c.r(x - 6, y - 12, x + 6, y + 12, IRON, rad=3)
c.save('Ambulance')
print('ok')

c = C()   # chapel pew: a plain oak pew, a hymn book left on it, a hassock on the floor
c.r(4, 40, 124, 92, (150, 110, 70, 255), rad=3); c.r(4, 34, 124, 46, (120, 86, 54, 255), rad=2)
c.r(4, 40, 12, 96, (110, 78, 50, 255)); c.r(116, 40, 124, 96, (110, 78, 50, 255))
c.r(60, 56, 76, 72, (40, 50, 90, 255), w=1); c.r(30, 96, 46, 108, (150, 40, 50, 255), rad=3)
c.save('ChapelPew')
c = C()   # chapel altar: a small altar under a white cloth, a brass cross, two candles, a vase of lilies
c.r(10, 40, 118, 100, (236, 234, 226, 255), rad=2); c.r(10, 86, 118, 100, (200, 170, 90, 255))
c.l([(64, 42), (64, 78)], (214, 178, 84, 255), 4); c.l([(54, 54), (74, 54)], (214, 178, 84, 255), 4)
for x in (30, 98): c.r(x - 3, 52, x + 3, 74, (240, 236, 220, 255), w=1); c.e(x - 3, 46, x + 3, 54, (255, 210, 120, 255), w=0)
c.e(40, 70, 52, 82, (220, 230, 236, 255), w=1); c.e(38, 60, 46, 68, (250, 250, 250, 255), w=1); c.e(46, 60, 54, 68, (250, 250, 250, 255), w=1)
c.save('ChapelAltar')
c = C()   # washing line: a line between two props, sheets pegged out, stirring
c.l([(4, 30), (124, 30)], (90, 90, 96, 255), 1.5); c.l([(4, 20), (4, 124)], (150, 120, 80, 255), 4); c.l([(124, 20), (124, 124)], (150, 120, 80, 255), 4)
for x0 in (10, 50, 90): c.p([(x0, 30), (x0 + 32, 30), (x0 + 34, 96), (x0 + 16, 100), (x0 - 2, 94)], (244, 244, 240, 255))
for x in (10, 42, 50, 82, 90, 122): c.r(x - 2, 26, x + 2, 34, (150, 120, 80, 255))
c.save('WashingLine')
print('chapel ok')
