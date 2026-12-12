# The drowned printing works' newsroom (round 25 of the perfect cesspit): a reporter's desk with its typewriter, dark by
# day, and at night with its green lamp lit and a story going into the machine; and a news-stand for the street.
#   python art_print.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *

WOOD = (120, 84, 50, 255); WOODD = (84, 56, 32, 255); BLACK = (34, 34, 38, 255); KEY = (220, 216, 200, 255)
PAPER = (240, 236, 220, 255); GREEN = (40, 110, 70, 255); INK = (40, 40, 60, 255)

def desk(lit):
    c = C()
    if lit: c.e(64, -4, 128, 56, (210, 255, 200, 60), ol=None, w=0)
    c.r(4, 40, 124, 112, WOOD, rad=3); c.r(4, 104, 124, 116, WOODD)
    c.r(24, 52, 80, 96, BLACK, rad=4)                                      # the typewriter
    for r in range(3):
        for k in range(6): c.e(30 + k * 8 + r * 2, 72 + r * 7, 35 + k * 8 + r * 2, 77 + r * 7, KEY, ol=None, w=0)
    paper_h = 34 if lit else 18
    c.r(34, 52 - paper_h, 70, 56, PAPER, w=2)                               # the sheet in the roller
    for i in range((paper_h - 6) // 6): c.l([(38, 52 - paper_h + 6 + i * 6), (64 - (i % 2) * 8, 52 - paper_h + 6 + i * 6)], INK, 2)
    c.r(20, 52, 84, 58, (70, 70, 76, 255), ol=None, w=0)                    # the carriage
    c.r(88, 70, 118, 100, PAPER, w=1); c.r(90, 74, 120, 102, PAPER, w=1)    # notes, spiked
    c.l([(104, 66), (104, 104)], (150, 150, 160, 255), 2)
    shade = (90, 200, 120, 255) if lit else GREEN
    c.l([(108, 46), (108, 20)], (180, 150, 70, 255), 3)                     # the lamp
    c.p([(92, 22), (124, 22), (118, 8), (98, 8)], shade, w=2)
    c.save('NewsDeskLit' if lit else 'NewsDesk')

def stand():
    c = C()
    c.r(10, 30, 118, 122, (60, 90, 70, 255), rad=4)
    c.r(16, 8, 112, 30, (200, 40, 40, 255), rad=3)
    c.r(22, 12, 106, 26, PAPER, w=1)
    for x in range(28, 100, 10): c.l([(x, 17), (x + 6, 21)], INK, 2)        # the bill: LATEST, in letters nobody can read
    for i, y in enumerate((40, 64, 88)):
        for k in range(4):
            c.r(18 + k * 24, y, 38 + k * 24, y + 20, PAPER, w=1)
            c.l([(20 + k * 24, y + 5), (36 + k * 24, y + 5)], INK, 3)
            c.l([(20 + k * 24, y + 12), (32 + k * 24, y + 12)], (120, 120, 130, 255), 1)
    c.save('NewsStand')

desk(False); desk(True); stand()
print('ok')
