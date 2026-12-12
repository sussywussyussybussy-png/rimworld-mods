# Round 197 of the perfect cesspit: the beating heart gets the physician who came down to listen to it. 128x128.
#   ListeningTrumpet.png (1x1, drawn at 1.4) a brass ear trumpet as tall as a person on a wooden stand, its bell
#                        turned to the wall, a three-legged stool behind its earpiece and a notebook dropped by it.
#   DoctorsBag.png       (1x1, drawn at 1.2) a black leather physician's bag left open, rolled bandages, brown
#                        bottles and a bunch of dried herbs showing.
#   python art_heart.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (30, 18, 20, 255)
BRASS, BRASS2, BRASS3 = (214, 170, 72, 255), (170, 126, 44, 255), (246, 216, 140, 255)
WOOD, WOOD2, WOOD3 = (132, 96, 60, 255), (98, 70, 44, 255), (166, 128, 86, 255)
LEATHER, LEATHER2 = (46, 40, 42, 255), (76, 66, 66, 255)
PAPER = (236, 226, 204, 255)
BANDAGE = (240, 236, 226, 255)
BOTTLE = (120, 70, 36, 255)
HERB, HERB2 = (110, 138, 70, 255), (150, 170, 90, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def stick(d, a, b, w, col):
    d.line(sc([a, b]), fill=OL, width=int((w + 2.6) * S))
    d.line(sc([a, b]), fill=col, width=int(w * S))


# ---------------------------------------------------------------- the trumpet
im, d = canvas()
d.ellipse(sc([(8, 100), (120, 124)]), fill=(60, 10, 14, 90))
# the stool behind
for a, b in (((12, 112), (20, 90)), ((30, 114), (24, 90)), ((22, 118), (22, 90))):
    stick(d, a, b, 2.4, WOOD2)
d.ellipse(sc([(8, 84), (36, 94)]), fill=WOOD3, outline=OL, width=2 * S)
# the stand
for a in ((56, 114), (80, 114), (68, 120)):
    stick(d, a, (68, 74), 2.6, WOOD)
# the horn: a narrow tube from the earpiece widening to the bell, curving up and over
tube = [(30, 78), (44, 70), (60, 64), (76, 58), (88, 50)]
for k in range(len(tube) - 1):
    w = 3 + k * 2.6
    d.line(sc([tube[k], tube[k + 1]]), fill=OL, width=int((w + 3) * S))
for k in range(len(tube) - 1):
    w = 3 + k * 2.6
    d.line(sc([tube[k], tube[k + 1]]), fill=BRASS, width=int(w * S))
d.line(sc([(32, 76), (86, 48)]), fill=BRASS3, width=int(1.4 * S))
# the bell, facing away to the right, its mouth an ellipse
d.polygon(sc([(84, 44), (110, 14), (124, 60), (90, 58)]), fill=BRASS2, outline=OL, width=3 * S)
d.ellipse(sc([(102, 12), (126, 62)]), fill=BRASS, outline=OL, width=3 * S)
d.ellipse(sc([(108, 20), (122, 54)]), fill=(120, 80, 30, 255))
d.ellipse(sc([(26, 74), (34, 82)]), fill=BRASS2, outline=OL, width=2 * S)                     # the earpiece
# the notebook dropped by the stool
d.polygon(sc([(34, 104), (52, 100), (56, 112), (38, 116)]), fill=PAPER, outline=OL, width=2 * S)
for k in range(3):
    d.line(sc([(38 + k * 0.6, 106 + k * 3), (51 + k * 0.6, 103 + k * 3)]), fill=(80, 40, 40, 255), width=S)
save(im, 'ListeningTrumpet')

# ---------------------------------------------------------------- the bag
im, d = canvas()
d.ellipse(sc([(10, 98), (118, 124)]), fill=(60, 10, 14, 90))
# the back of the open mouth
d.polygon(sc([(20, 50), (108, 46), (100, 64), (28, 68)]), fill=LEATHER2, outline=OL, width=3 * S)
# what shows out of it
for (x, h) in ((40, 26), (52, 30), (90, 24)):
    d.rectangle(sc([(x - 5, 60 - h), (x + 5, 66)]), fill=BOTTLE, outline=OL, width=2 * S)
    d.rectangle(sc([(x - 3, 54 - h), (x + 3, 60 - h)]), fill=(200, 170, 120, 255), outline=OL, width=S)
d.ellipse(sc([(60, 40), (80, 64)]), fill=BANDAGE, outline=OL, width=2 * S)
d.ellipse(sc([(66, 47), (74, 57)]), outline=(200, 196, 186, 255), width=S)
for k in range(5):                                                                            # the dried herbs
    a = -60 - k * 14
    x1, y1 = 98 + 26 * math.cos(math.radians(a)), 58 + 26 * math.sin(math.radians(a))
    d.line(sc([(98, 58), (x1, y1)]), fill=OL, width=int(3 * S))
    d.line(sc([(98, 58), (x1, y1)]), fill=HERB, width=int(1.6 * S))
    d.ellipse(sc([(x1 - 4, y1 - 3), (x1 + 4, y1 + 3)]), fill=HERB2, outline=OL, width=S)
# the body of the bag
d.polygon(sc([(16, 62), (112, 58), (116, 108), (14, 112)]), fill=LEATHER, outline=OL, width=3 * S)
d.line(sc([(16, 66), (112, 62)]), fill=(150, 150, 160, 255), width=int(3 * S))                # the clasp frame
for x in (40, 88):
    d.rectangle(sc([(x - 4, 60), (x + 4, 70)]), fill=BRASS, outline=OL, width=S)
d.arc(sc([(44, 30), (84, 70)]), 200, 340, fill=OL, width=int(5 * S))                            # the handle
d.arc(sc([(44, 30), (84, 70)]), 200, 340, fill=LEATHER2, width=int(2.4 * S))
d.line(sc([(24, 104), (104, 100)]), fill=LEATHER2, width=int(1.4 * S))
save(im, 'DoctorsBag')
print('ok')
