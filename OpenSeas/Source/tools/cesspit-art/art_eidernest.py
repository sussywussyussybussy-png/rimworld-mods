# Round 302 of the perfect cesspit: eider nests on the aurora shelf's dark floor, hollows lined with the grey down the
# ducks pluck from their own breasts, three ways (Graphic_Random). 1x1.
#   EiderNest/EiderNestA.png  the hollow ringed with down, four olive eggs in it.
#   EiderNest/EiderNestB.png  the brown barred hen sitting tight on it, only the down showing round her.
#   EiderNest/EiderNestC.png  a nest the gatherers have taken the down from, a few tufts and shell left.
#   python art_eidernest.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'EiderNest')
S = 4
OL = (30, 26, 24, 255)
HOLLOW, HOLLOW2 = (64, 58, 52, 255), (44, 40, 36, 255)
DOWN, DOWN2, DOWN3 = (176, 170, 160, 255), (140, 132, 122, 255), (214, 210, 202, 255)
EGG, EGG2 = (150, 162, 116, 255), (186, 196, 150, 255)
HEN, HEN2, HEN3 = (122, 86, 54, 255), (84, 58, 36, 255), (160, 120, 80, 255)
BILL = (90, 96, 84, 255)
SHELL = (200, 206, 176, 255)
SHADOW = (0, 0, 0, 55)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def tufts(d, rnd, cx, cy, rx, ry, n, inner=0.62):
    # a ring of soft down: overlapping puffs, outlined as one
    puffs = []
    for k in range(n):
        a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(inner, 1.0)
        puffs.append((cx + math.cos(a) * rx * r, cy + math.sin(a) * ry * r, rnd.uniform(3.2, 5.6), rnd.choice((DOWN, DOWN, DOWN2, DOWN3))))
    for x, y, s, c in puffs:
        d.ellipse(sc([(x - s - 0.9, y - s * 0.8 - 0.9), (x + s + 0.9, y + s * 0.8 + 0.9)]), fill=OL)
    for x, y, s, c in puffs:
        d.ellipse(sc([(x - s, y - s * 0.8), (x + s, y + s * 0.8)]), fill=c)
    for x, y, s, c in puffs[: n // 3]:
        d.ellipse(sc([(x - s * 0.6, y - s * 0.6), (x, y - s * 0.1)]), fill=DOWN3)


def nest(d, rnd, cx, cy, rx, ry, n=70):
    d.ellipse(sc([(cx - rx * 1.15, cy - ry * 0.7), (cx + rx * 1.25, cy + ry * 1.3)]), fill=SHADOW)
    tufts(d, rnd, cx, cy, rx, ry, n)
    d.ellipse(sc([(cx - rx * 0.58, cy - ry * 0.52), (cx + rx * 0.58, cy + ry * 0.52)]), fill=HOLLOW, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(cx - rx * 0.5, cy - ry * 0.3), (cx + rx * 0.45, cy + ry * 0.5)]), fill=HOLLOW2)


def egg(d, x, y, a=0.0):
    w, h = 6.4, 8.6
    d.ellipse(sc([(x - w, y - h * 0.7), (x + w, y + h * 0.7)]), fill=EGG, outline=OL, width=int(1 * S))
    d.ellipse(sc([(x - w * 0.6, y - h * 0.5), (x, y - h * 0.05)]), fill=EGG2)


def a():
    im, d = new(); rnd = random.Random(61)
    nest(d, rnd, 64, 66, 44, 34)
    for (x, y) in ((55, 60), (72, 60), (58, 74), (74, 74)): egg(d, x, y)
    tufts(d, rnd, 64, 66, 22, 16, 6, inner=0.8)
    return im


def b():
    im, d = new(); rnd = random.Random(62)
    nest(d, rnd, 64, 70, 40, 28)
    # the hen, seen from above: a long brown body, barred, head and wedge bill to one side
    d.ellipse(sc([(36, 50), (90, 86)]), fill=HEN, outline=OL, width=int(1.6 * S))
    for k in range(7):
        y = 56 + k * 4.2
        d.arc(sc([(40, y - 6), (86, y + 6)]), 200, 340, fill=HEN2, width=int(1.2 * S))
    d.ellipse(sc([(44, 54), (66, 66)]), fill=HEN3)
    d.ellipse(sc([(82, 56), (102, 72)]), fill=HEN, outline=OL, width=int(1.4 * S))
    d.polygon(sc([(100, 60), (112, 64), (100, 68)]), fill=BILL, outline=OL, width=int(1 * S))
    d.ellipse(sc([(91, 59), (94, 62)]), fill=OL)
    tufts(d, rnd, 64, 70, 40, 28, 18, inner=0.9)
    return im


def c():
    im, d = new(); rnd = random.Random(63)
    d.ellipse(sc([(22, 50), (110, 96)]), fill=SHADOW)
    d.ellipse(sc([(40, 56), (88, 84)]), fill=HOLLOW, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(44, 62), (84, 84)]), fill=HOLLOW2)
    tufts(d, rnd, 64, 70, 36, 24, 12, inner=0.7)
    for (x, y, a) in ((60, 72, 0.3), (72, 68, 2.0)):
        d.chord(sc([(x - 5, y - 4), (x + 5, y + 4)]), int(a * 57), int(a * 57) + 180, fill=SHELL, outline=OL, width=int(1 * S))
    return im


save(a(), 'EiderNestA')
save(b(), 'EiderNestB')
save(c(), 'EiderNestC')
print('ok')
