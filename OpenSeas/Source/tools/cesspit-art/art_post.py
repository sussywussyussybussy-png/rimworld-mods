# The sea's post office (round 17 of the perfect cesspit): the counter with its brass grille, a rack of
# parcels, and the writing desk, its lamp lit at night when the letters are answered.
#   python art_post.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *

WOOD = (98, 64, 40, 255); WOODD = (70, 44, 28, 255); BRASS = (206, 168, 84, 255); BRASSD = (150, 116, 52, 255)
RED = (190, 36, 36, 255); REDD = (130, 20, 22, 255); PAPER = (236, 228, 206, 255); BROWN = (176, 134, 86, 255)
STRING = (230, 220, 190, 255); GREEN = (54, 92, 66, 255)

def counter():
    c = C()
    c.r(2, 70, 126, 124, WOOD, rad=3); c.r(2, 64, 126, 74, WOODD)
    c.r(8, 8, 120, 66, (40, 44, 50, 120), ol=BRASSD, w=3)            # the window behind the grille
    for x in range(14, 120, 9): c.l([(x, 10), (x, 64)], BRASS, 3)
    c.l([(8, 24), (120, 24)], BRASS, 3); c.e(50, 44, 78, 66, (30, 30, 34, 255), ol=BRASSD, w=2)   # the gap to pass things through
    c.r(16, 84, 40, 100, PAPER, w=2); c.r(88, 82, 112, 104, BROWN, w=2); c.l([(100, 82), (100, 104)], STRING, 2)
    c.save('PostCounter')

def pillar_box():
    c = C()
    c.e(30, 4, 98, 34, RED, w=3)                                      # the cap
    c.r(32, 18, 96, 120, RED, rad=6)
    c.r(28, 112, 100, 124, REDD, rad=3)
    c.r(44, 40, 84, 48, (30, 20, 20, 255), w=2)                       # the slot
    c.r(46, 60, 82, 84, PAPER, w=2)                                    # the collection times
    for y in (66, 72, 78): c.l([(52, y), (76, y)], (120, 110, 100, 255), 2)
    c.e(58, 92, 70, 104, (230, 190, 90, 255), w=2)                     # the crown
    c.save('PillarBox')

def parcel_rack():
    c = C()
    c.r(4, 6, 124, 122, WOODD, rad=2)
    for y in (40, 80): c.r(6, y, 122, y + 5, WOOD, w=2)
    import random; random.seed(7)
    for y0, y1 in ((10, 40), (46, 80), (86, 118)):
        x = 8
        while x < 112:
            w = random.randint(16, 30); h = random.randint(16, y1 - y0 - 2)
            col = random.choice([BROWN, (196, 156, 104, 255), (160, 120, 80, 255), PAPER])
            c.r(x, y1 - h, min(x + w, 120), y1, col, w=2)
            c.l([(x + w // 2, y1 - h), (x + w // 2, y1)], STRING, 2); c.l([(x, y1 - h // 2), (min(x + w, 120), y1 - h // 2)], STRING, 2)
            if random.random() < 0.4: c.r(x + 3, y1 - h + 3, x + 9, y1 - h + 9, RED, ol=None, w=0)   # the stamps
            x += w + 3
    c.save('ParcelRack')

def writing_desk(lit):
    c = C()
    if lit: c.e(60, 0, 128, 60, (255, 230, 160, 70), ol=None, w=0)
    c.r(4, 40, 124, 112, WOOD, rad=4); c.r(10, 46, 118, 106, GREEN, ol=None, w=0)   # the leather top
    c.r(26, 54, 74, 100, PAPER, w=2)                                    # the letter
    lines = 6 if lit else 3
    for i in range(lines): c.l([(32, 62 + i * 6), (68 - (i % 3) * 6, 62 + i * 6)], (60, 60, 90, 255), 2)
    c.e(84, 70, 98, 84, (30, 30, 40, 255), ol=BRASSD, w=2)               # the inkwell
    if lit: c.l([(70, 92), (92, 60)], (40, 40, 60, 255), 3)               # the pen, on the page, moving
    else: c.l([(86, 76), (110, 52)], (40, 40, 60, 255), 3)                # the pen, in the well
    c.l([(108, 40), (108, 18)], BRASSD, 3); c.p([(96, 18), (120, 18), (114, 6), (102, 6)], (60, 100, 70, 255) if not lit else (250, 220, 120, 255), w=2)   # the lamp
    c.save('WritingDeskLit' if lit else 'WritingDesk')

counter(); parcel_rack()   # (the pillar box is CesspitBarber's own, already drawn); writing_desk(False); writing_desk(True)
print('ok')
