# The assembly rooms round the drowned ballroom (round 4 of the perfect cesspit): the supper table, the card table, the
# punch bowl, a settee for the retiring room, the terrace balustrade, the garden fountain, clipped box for the parterre,
# the ballroom stair.
#   python art_ballroom.py "<...>/Source/staged/files/Textures/OpenSeas/Cesspit/Features"
import math
from furniture_base import *
CLOTH = (240, 238, 232, 255); SILVER = (200, 204, 212, 255); GILT = (214, 178, 84, 255); BAIZE = (48, 110, 72, 255)
RED = (150, 34, 44, 255); STONE = (214, 208, 196, 255); STONED = (170, 164, 152, 255); BOX = (52, 92, 54, 255); WATER = (110, 160, 190, 255)

c = C()   # supper table: a long table under a white cloth, silver, glasses, a candelabrum, the jellies still standing
c.r(2, 30, 126, 98, CLOTH, rad=3); c.l([(2, 92), (126, 92)], (220, 216, 208, 255), 2)
for x in range(14, 120, 22):
    c.e(x - 7, 36, x + 7, 50, SILVER, w=1.5); c.e(x - 7, 76, x + 7, 90, SILVER, w=1.5)
    c.e(x + 8, 52, x + 13, 57, (220, 230, 240, 255), w=1)
c.l([(64, 46), (64, 82)], GILT, 3); c.l([(52, 56), (76, 56)], GILT, 2)
for x in (52, 64, 76): c.r(x - 2, 46 if x == 64 else 50, x + 2, 56, CREAM, w=1); c.e(x - 2, 42 if x == 64 else 46, x + 2, 48 if x == 64 else 52, (255, 210, 120, 255), w=0)
c.e(30, 58, 44, 72, (200, 60, 80, 255), w=1); c.e(84, 58, 98, 72, (230, 190, 70, 255), w=1)
c.save('SupperTable')

c = C()   # card table: green baize, a hand of whist dealt for four, the cards face down, a pencil and the scores
c.e(14, 14, 114, 114, (110, 70, 40, 255)); c.e(22, 22, 106, 106, BAIZE, w=1.5)
for i, (x, y, a) in enumerate([(64, 30, 0), (98, 64, 90), (64, 98, 0), (30, 64, 90)]):
    for k in range(4):
        dx, dy = (k * 4 - 6, 0) if a == 0 else (0, k * 4 - 6)
        c.r(x + dx - 5 if a == 0 else x - 8, y - 8 if a == 0 else y + dy - 5, x + dx + 5 if a == 0 else x + 8, y + 8 if a == 0 else y + dy + 5, (150, 40, 50, 255) if i % 2 else (40, 60, 130, 255), w=1)
c.r(50, 54, 78, 74, CREAM, w=1); c.l([(54, 60), (72, 60)], (90, 90, 96, 255), 1); c.l([(54, 66), (68, 66)], (90, 90, 96, 255), 1)
c.save('CardTable')

c = C()   # punch bowl: a great cut-glass bowl on a stand, the ladle in it, glass cups round it on a cloth
c.r(6, 20, 122, 108, CLOTH, rad=4)
c.e(30, 34, 98, 94, (200, 220, 236, 255)); c.e(38, 42, 90, 86, (190, 60, 70, 255), w=1)
for a in range(0, 360, 30): c.l([(64, 64), (64 + 30 * math.cos(math.radians(a)), 64 + 30 * math.sin(math.radians(a)))], (230, 240, 250, 180), 1)
c.l([(64, 60), (96, 40)], SILVER, 3)
for x, y in [(16, 30), (16, 96), (112, 30), (112, 96), (64, 28), (64, 100)]: c.e(x - 5, y - 5, x + 5, y + 5, (214, 230, 240, 255), w=1)
c.save('PunchBowl')

c = C()   # settee: a little gilt settee in rose silk, a fan left on it, a dance card with all the dances taken
c.r(8, 30, 120, 104, GILT, rad=10); c.r(14, 36, 114, 70, (200, 120, 130, 255), rad=6); c.r(14, 66, 114, 98, (214, 140, 150, 255), rad=6)
for x in range(30, 110, 20): c.e(x - 2, 50, x + 2, 54, GILT, w=0)
c.p([(30, 74), (50, 70), (46, 92)], (240, 230, 220, 255), w=1); c.r(76, 76, 92, 94, CREAM, w=1)
c.save('Settee')

c = C()   # stone balustrade: a run of turned balusters under a coping, a little lichen
c.r(0, 40, 128, 54, STONE, w=1.5); c.r(0, 92, 128, 104, STONE, w=1.5)
for x in range(8, 128, 16): c.p([(x - 5, 54), (x + 5, 54), (x + 3, 64), (x + 6, 76), (x + 3, 92), (x - 3, 92), (x - 6, 76), (x - 3, 64)], STONED)
c.e(84, 42, 94, 50, (130, 160, 100, 255), w=0)
c.save('StoneBalustrade')

c = C()   # garden fountain: a round stone basin, a dolphin on the column in the middle, the water still running
c.e(4, 4, 124, 124, STONED); c.e(12, 12, 116, 116, WATER, w=2)
for r in (40, 30, 20): c.e(64 - r, 64 - r, 64 + r, 64 + r, (130, 176, 204, 255), w=1)
c.e(50, 50, 78, 78, STONE); c.p([(58, 70), (60, 52), (70, 46), (74, 56), (66, 60), (70, 70)], (120, 150, 140, 255), w=1.5)
c.save('GardenFountain')

c = C()   # box hedge: clipped box, square and dark, for a parterre
c.r(4, 4, 124, 124, BOX, rad=10); c.r(12, 12, 116, 116, (66, 110, 64, 255), rad=8, w=0)
for x, y in [(30, 30), (70, 40), (44, 80), (90, 88), (96, 26)]: c.e(x - 6, y - 6, x + 6, y + 6, (80, 126, 76, 255), w=0)
c.save('BoxHedge')

c = C()   # ballroom stair: a white marble stair sweeping up, its red carpet, gilt rails; up to the gallery that isn't there
c.r(10, 4, 118, 124, (236, 232, 224, 255), rad=2)
for y in range(10, 124, 10): c.l([(10, y), (118, y)], (200, 196, 188, 255), 1.5)
c.r(38, 4, 90, 124, RED); 
for y in range(10, 124, 10): c.l([(38, y), (90, y)], GILT, 1.5)
c.l([(12, 4), (12, 124)], GILT, 4); c.l([(116, 4), (116, 124)], GILT, 4)
c.save('BallroomStair')
print('ok')

c = C()   # evening cloaks: the cloakroom rail, cloaks and opera hats on it, each with its numbered ticket
c.l([(6, 20), (122, 20)], GILT, 4); c.l([(10, 20), (10, 120)], GILT, 3); c.l([(118, 20), (118, 120)], GILT, 3)
cols = [(30, 30, 34, 255), (90, 20, 34, 255), (30, 30, 34, 255), (40, 50, 90, 255), (30, 30, 34, 255)]
for i, x in enumerate(range(22, 112, 18)):
    c.l([(x, 20), (x, 28)], (60, 60, 66, 255), 1.5)
    c.p([(x - 6, 28), (x + 6, 28), (x + 9, 108), (x - 9, 108)], cols[i]); c.l([(x - 6, 30), (x + 6, 30)], (200, 40, 50, 255) if i % 2 else (200, 200, 210, 255), 2)
    c.r(x - 4, 40, x + 4, 48, CREAM, w=1); c.l([(x - 2, 44), (x + 2, 44)], OL, 1)
c.r(26, 108, 46, 118, (30, 30, 34, 255), rad=2); c.r(82, 108, 102, 118, (30, 30, 34, 255), rad=2)
c.save('EveningCloaks')
print('cloaks ok')
