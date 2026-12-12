# Round 184 of the perfect cesspit: the bone choir gets the people who came down to catch its hum. 128x128 each.
#   HornRecorder.png  (1x1, drawn at 1.5) a wax-cylinder recorder on a wooden box, on three splayed legs, a big brass
#                     horn flaring out of it towards the choir, the wax cylinder on its spindle, a crank at the side.
#   TuningForks.png   (1x1, drawn at 1.3) an open wooden case lined with red velvet holding a row of steel tuning forks
#                     from big to small, two of them out of their places lying beside it.
#   python art_bone.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (30, 24, 22, 255)
WOOD, WOOD2, WOOD3 = (120, 78, 48, 255), (86, 54, 32, 255), (152, 104, 66, 255)
BRASS, BRASS2, BRASS3 = (214, 168, 70, 255), (170, 124, 46, 255), (246, 214, 130, 255)
WAX = (120, 84, 50, 255)
STEEL, STEEL2, STEEL3 = (170, 174, 182, 255), (120, 124, 132, 255), (226, 230, 236, 255)
VELVET, VELVET2 = (150, 30, 40, 255), (104, 18, 28, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


# ---------------------------------------------------------------- the horn recorder
im, d = canvas()
d.ellipse(sc([(14, 104), (112, 124)]), fill=(20, 18, 18, 100))
for x0, x1 in ((40, 22), (56, 60), (70, 92)):                                                  # the three legs
    d.line(sc([(x0 + 6, 70), (x1, 116)]), fill=OL, width=int(5 * S))
    d.line(sc([(x0 + 6, 70), (x1, 116)]), fill=WOOD3, width=int(3 * S))
d.polygon(sc([(30, 56), (82, 56), (86, 74), (34, 74)]), fill=WOOD, outline=OL, width=3 * S)     # the box
d.polygon(sc([(30, 56), (82, 56), (88, 48), (36, 48)]), fill=WOOD3, outline=OL, width=3 * S)
d.polygon(sc([(82, 56), (88, 48), (90, 66), (86, 74)]), fill=WOOD2, outline=OL, width=3 * S)
d.rectangle(sc([(42, 60), (70, 68)]), outline=BRASS2, width=int(1.4 * S))                        # a brass plate
# the cylinder on its spindle, on top
d.rounded_rectangle(sc([(42, 34), (70, 46)]), radius=5 * S, fill=WAX, outline=OL, width=2 * S)
for x in range(46, 68, 4):
    d.line(sc([(x, 35), (x, 45)]), fill=(150, 110, 70, 255), width=S)
d.line(sc([(38, 40), (74, 40)]), fill=OL, width=int(2 * S))
# the crank
d.line(sc([(84, 62), (96, 62), (96, 52)]), fill=OL, width=int(3.4 * S))
d.line(sc([(84, 62), (96, 62), (96, 52)]), fill=STEEL, width=int(1.8 * S))
d.ellipse(sc([(92, 46), (100, 54)]), fill=WOOD3, outline=OL, width=2 * S)
# the horn, flaring up and out to the left
neck = [(46, 46), (42, 38), (36, 32), (30, 28)]
d.line(sc(neck), fill=OL, width=int(7 * S), joint='curve')
d.line(sc(neck), fill=BRASS2, width=int(4.4 * S), joint='curve')
bell = [(26, 26), (14, 34), (4, 30), (2, 14), (8, 2), (20, 4), (28, 14)]
d.polygon(sc([(32, 30), (14, 42), (8, 28), (12, 12), (24, 6), (38, 18)]), fill=BRASS, outline=OL, width=3 * S)
d.ellipse(sc([(6, 8), (24, 40)]), fill=BRASS2, outline=OL, width=3 * S)                         # the mouth of the bell
d.ellipse(sc([(10, 14), (20, 34)]), fill=(70, 50, 24, 255))
d.line(sc([(26, 12), (34, 20)]), fill=BRASS3, width=int(2 * S))
save(im, 'HornRecorder')

# ---------------------------------------------------------------- the tuning forks
im, d = canvas()
d.ellipse(sc([(8, 98), (120, 122)]), fill=(20, 18, 18, 100))
d.polygon(sc([(10, 50), (102, 40), (118, 92), (24, 104)]), fill=WOOD, outline=OL, width=3 * S)   # the case
d.polygon(sc([(18, 56), (98, 47), (110, 88), (30, 97)]), fill=VELVET, outline=OL, width=2 * S)
d.polygon(sc([(10, 50), (102, 40), (100, 30), (8, 40)]), fill=WOOD2, outline=OL, width=3 * S)     # the lid, open behind
for k in range(6):                                                                              # the forks in their places
    t = k / 5.0
    x0, y0 = 26 + t * 70, 92 - t * 8
    ln = 38 - k * 4
    ang = math.radians(-76)
    x1, y1 = x0 + ln * math.cos(ang) * 0.3, y0 - ln
    d.polygon(sc([(x0 - 3, y0 + 2), (x0 + 3, y0 + 2), (x0 + 2, y0 - 8), (x0 - 2, y0 - 8)]), fill=VELVET2)
    d.line(sc([(x0, y0), (x0, y0 - 8)]), fill=OL, width=int(3.4 * S))
    d.line(sc([(x0, y0), (x0, y0 - 8)]), fill=STEEL, width=int(1.8 * S))
    for dx in (-2.6, 2.6):
        d.line(sc([(x0 + dx, y0 - 8), (x0 + dx, y0 - 8 - ln * 0.7)]), fill=OL, width=int(3.2 * S))
        d.line(sc([(x0 + dx, y0 - 8), (x0 + dx, y0 - 8 - ln * 0.7)]), fill=STEEL3 if dx < 0 else STEEL2, width=int(1.6 * S))
    d.arc(sc([(x0 - 2.6, y0 - 11), (x0 + 2.6, y0 - 5)]), 0, 180, fill=OL, width=int(1.4 * S))
# two out, lying beside the case
for x, y, ln in ((40, 112, 34), (78, 116, 26)):
    d.line(sc([(x - ln / 2, y), (x - ln / 2 + 8, y)]), fill=OL, width=int(3.4 * S))
    d.line(sc([(x - ln / 2, y), (x - ln / 2 + 8, y)]), fill=STEEL, width=int(1.8 * S))
    for dy in (-2.4, 2.4):
        d.line(sc([(x - ln / 2 + 8, y + dy), (x + ln / 2, y + dy)]), fill=OL, width=int(3.2 * S))
        d.line(sc([(x - ln / 2 + 8, y + dy), (x + ln / 2, y + dy)]), fill=STEEL3 if dy < 0 else STEEL2, width=int(1.6 * S))
save(im, 'TuningForks')
print('ok')
