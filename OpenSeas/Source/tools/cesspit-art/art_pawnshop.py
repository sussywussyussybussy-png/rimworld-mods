# The drowned pawnshop (round 30 of the perfect cesspit): the sorting table in the stores, pledges set down on it to be
# shelved, each with its ticket tied on with string.
#   python art_pawnshop.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *

WOOD = (120, 78, 44, 255); WOODD = (84, 52, 28, 255); PAPER = (196, 168, 120, 255); TICKET = (236, 224, 190, 255)
GOLD = (220, 182, 80, 255); STR = (170, 150, 120, 255)

def table():
    c = C()
    c.r(6, 30, 122, 104, WOOD, rad=3)
    c.r(6, 98, 122, 106, WOODD, rad=2)
    for x in (12, 112): c.r(x, 104, x + 6, 120, WOODD, w=1)
    c.r(14, 38, 50, 66, PAPER, w=2); c.l([(14, 52), (50, 52)], STR, 1); c.l([(32, 38), (32, 66)], STR, 1)      # a parcel
    c.r(58, 44, 84, 90, (60, 48, 40, 255), rad=3); c.e(64, 50, 78, 64, (110, 90, 60, 255))                       # a mantel clock
    c.e(90, 40, 116, 66, GOLD); c.e(96, 46, 110, 60, (240, 220, 160, 255))                                        # a watch
    c.l([(104, 40), (104, 30)], GOLD, 2)
    c.e(24, 72, 40, 88, None, ol=GOLD, w=3)                                                                       # a ring
    for x, y in ((48, 66), (86, 90), (112, 66), (40, 86)):                                                       # the tickets on their strings
        c.r(x, y, x + 10, y + 14, TICKET, w=1); c.l([(x + 5, y), (x + 1, y - 6)], STR, 1)
    c.save('PawnSortingTable')

table()
print('ok')
