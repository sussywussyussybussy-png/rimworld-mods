# Round 317 of the perfect cesspit: a buried supper on the vents' warm crust, the vent cooks' way of cooking without
# fire: a hole dug in the hot ground, the food let down in it in a basket, wet sacking over, and the heat does the rest,
# three ways (Graphic_Random). 1x1.
#   BuriedSupper/BuriedSupperA.png  the mound of wet sacking, weighted with stones, steam leaking at its edges, a marker stick.
#   BuriedSupper/BuriedSupperB.png  the sacking turned back: a basket in the hole, parcels of leaves done up in string.
#   BuriedSupper/BuriedSupperC.png  two small mounds side by side, one marker between them with a rag tied on.
#   python art_buriedsupper.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = os.path.join(sys.argv[1], 'BuriedSupper')
S = 4
OL = (30, 22, 18, 255)
SACK1, SACK2, SACK3 = (108, 94, 76, 255), (136, 120, 98, 255), (84, 72, 58, 255)
CRUST = (150, 84, 60, 255)
HOLE = (46, 24, 18, 255)
STONE, STONE2 = (110, 108, 104, 255), (146, 144, 138, 255)
STICK = (120, 88, 52, 255)
RAG = (178, 60, 50, 255)
WICKER, WICKER2 = (176, 134, 74, 255), (138, 100, 52, 255)
LEAF, LEAF2 = (74, 112, 54, 255), (104, 146, 70, 255)
STRING = (220, 206, 170, 255)
SHADOW = (0, 0, 0, 55)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def steam(im, puffs):
    over = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(over)
    for (x, y, r, a) in puffs:
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(246, 246, 242, min(255, int(a * 1.6))))
    im.alpha_composite(over.filter(ImageFilter.GaussianBlur(2.4 * S)))


def mound(d, rnd, x, y, rx, ry):
    d.ellipse(sc([(x - rx * 1.15, y - ry * 0.6), (x + rx * 1.15, y + ry * 1.05)]), fill=CRUST, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(x - rx * 0.8, y + ry * 0.55), (x + rx * 1.3, y + ry * 1.2)]), fill=SHADOW)
    pts = []
    for k in range(24):
        a = 2 * math.pi * k / 24
        f = 1 + rnd.uniform(-0.06, 0.06)
        pts.append((x + math.cos(a) * rx * f, y + math.sin(a) * ry * f - (ry * 0.25 if math.sin(a) < 0 else 0)))
    d.polygon(sc(pts), fill=SACK1, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(x - rx * 0.7, y - ry * 0.95), (x + rx * 0.3, y - ry * 0.1)]), fill=SACK2)
    # the folds where it sags into the hole, and the coarse weave
    for (fx, fy, fr, a0, a1) in ((-0.35, 0.05, 0.5, 200, 330), (0.3, 0.2, 0.45, 190, 320), (0.0, 0.45, 0.6, 210, 330)):
        cx, cy = x + fx * rx, y + fy * ry
        d.arc(sc([(cx - rx * fr, cy - ry * fr), (cx + rx * fr, cy + ry * fr)]), a0, a1, fill=SACK3, width=int(1.3 * S))
    for k in range(int(rx * 0.6)):
        a = rnd.uniform(0, 2 * math.pi); r = math.sqrt(rnd.random()) * 0.8
        tx, ty = x + math.cos(a) * rx * r, y + math.sin(a) * ry * r - ry * 0.1
        d.line(sc([(tx - 1.2, ty), (tx + 1.2, ty)]), fill=SACK3, width=int(0.6 * S))
        d.line(sc([(tx, ty - 1), (tx, ty + 1)]), fill=SACK2, width=int(0.6 * S))
    # stones on the corners to hold it down
    for a in (0.5, 2.4, 3.9, 5.5):
        sx, sy = x + math.cos(a) * rx * 0.98, y + math.sin(a) * ry * 0.95
        d.ellipse(sc([(sx - 4, sy - 3), (sx + 4, sy + 3)]), fill=STONE, outline=OL, width=S)
        d.ellipse(sc([(sx - 2.6, sy - 2.4), (sx + 0.6, sy - 0.2)]), fill=STONE2)


def marker(d, x, y, h, rag=True):
    d.line(sc([(x, y), (x + 1.5, y - h)]), fill=OL, width=int(2.6 * S))
    d.line(sc([(x, y), (x + 1.5, y - h)]), fill=STICK, width=int(1.4 * S))
    if rag:
        d.polygon(sc([(x + 1.4, y - h + 2), (x + 10, y - h + 4), (x + 8, y - h + 8), (x + 1.2, y - h + 6)]), fill=RAG, outline=OL, width=S)


def parcel(d, x, y, r):
    d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=LEAF, outline=OL, width=S)
    d.ellipse(sc([(x - r * 0.7, y - r * 0.55), (x + r * 0.1, y)]), fill=LEAF2)
    d.line(sc([(x - r, y), (x + r, y)]), fill=STRING, width=int(0.8 * S))
    d.line(sc([(x, y - r * 0.7), (x, y + r * 0.7)]), fill=STRING, width=int(0.8 * S))


def a():
    im, d = new(); rnd = random.Random(11)
    mound(d, rnd, 62, 74, 32, 20)
    marker(d, 98, 70, 36)
    steam(im, [(34, 66, 6, 90), (30, 56, 5, 60), (90, 80, 6, 80), (94, 68, 4, 50), (60, 54, 5, 50)])
    return im


def b():
    im, d = new(); rnd = random.Random(12)
    x, y = 62, 72
    d.ellipse(sc([(x - 36, y - 18), (x + 36, y + 24)]), fill=CRUST, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(x - 22, y - 10), (x + 22, y + 16)]), fill=HOLE, outline=OL, width=int(1.2 * S))
    # the basket in the hole
    d.ellipse(sc([(x - 18, y - 8), (x + 18, y + 13)]), fill=WICKER, outline=OL, width=int(1.2 * S))
    for k in range(-4, 5):
        d.line(sc([(x + k * 3.8, y - 7), (x + k * 3.8, y + 12)]), fill=WICKER2, width=int(0.7 * S))
    for (px, py, r) in ((x - 8, y, 7), (x + 7, y - 1, 7.5), (x, y + 6, 6)): parcel(d, px, py, r)
    # the sacking turned back over the far side
    fold = [(x - 34, y - 12), (x - 20, y - 15), (x - 4, y - 12), (x + 12, y - 16), (x + 30, y - 14), (x + 28, y - 24), (x + 18, y - 30), (x + 2, y - 26), (x - 14, y - 31), (x - 30, y - 26)]
    d.polygon(sc(fold), fill=SACK1, outline=OL, width=int(1.4 * S))
    d.line(sc([(x - 24, y - 17), (x - 10, y - 24), (x + 6, y - 20), (x + 22, y - 22)]), fill=SACK2, width=int(2 * S), joint='curve')
    d.line(sc([(x - 18, y - 27), (x - 2, y - 22), (x + 14, y - 26)]), fill=SACK3, width=int(1 * S), joint='curve')
    steam(im, [(x - 4, y - 4, 7, 110), (x + 2, y - 16, 6, 70), (x + 6, y - 28, 5, 40)])
    return im


def c():
    im, d = new(); rnd = random.Random(13)
    mound(d, rnd, 36, 80, 20, 13)
    mound(d, rnd, 88, 76, 22, 14)
    marker(d, 62, 76, 34)
    steam(im, [(20, 74, 4, 70), (104, 70, 5, 70), (88, 64, 4, 40)])
    return im


save(a(), 'BuriedSupperA')
save(b(), 'BuriedSupperB')
save(c(), 'BuriedSupperC')
print('ok')
