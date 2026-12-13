# Round 320 of the perfect cesspit: the ossifrage's stones by the leviathan's road, the flat rocks the bone-breaker
# drops its bones on from a height to split them for the marrow, littered with splinters, three ways (Graphic_Random). 1x1.
#   OssifrageStone/OssifrageStoneA.png  a broad flat slab, a long bone just split open on it, splinters round.
#   OssifrageStone/OssifrageStoneB.png  a tilted slab worn pale in the middle, a heap of splinters at its foot, a feather.
#   OssifrageStone/OssifrageStoneC.png  two slabs together, knuckle bones and a cracked vertebra on them.
#   python art_ossifragestone.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'OssifrageStone')
S = 4
OL = (26, 24, 26, 255)
R1, R2, R3 = (104, 102, 108, 255), (136, 134, 140, 255), (74, 72, 80, 255)
WORN = (166, 162, 160, 255)
B1, B2, B3 = (226, 218, 196, 255), (246, 240, 224, 255), (180, 168, 140, 255)
MARROW = (170, 80, 70, 255)
FEATH, FEATH2 = (50, 44, 40, 255), (96, 84, 70, 255)
SHADOW = (0, 0, 0, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def slab(d, rnd, cx, cy, rx, ry, h=4, worn=False):
    top = []
    for k in range(12):
        a = 2 * math.pi * k / 12 + rnd.uniform(-0.18, 0.18)
        f = 1 + rnd.uniform(-0.22, 0.1)
        top.append((cx + math.cos(a) * rx * f, cy + math.sin(a) * ry * f))
    d.polygon(sc([(x + 4, y + h + 3) for (x, y) in top]), fill=SHADOW)
    d.polygon(sc([(x, y + h) for (x, y) in top]), fill=R3, outline=OL, width=int(1.4 * S))
    # the side faces: join the lower half of the outline down to the base
    for i in range(len(top)):
        x0, y0 = top[i]; x1, y1 = top[(i + 1) % len(top)]
        if (y0 + y1) / 2 >= cy - ry * 0.2:
            d.polygon(sc([(x0, y0), (x1, y1), (x1, y1 + h), (x0, y0 + h)]), fill=R3, outline=OL, width=S)
    d.polygon(sc(top), fill=R1, outline=OL, width=int(1.4 * S))
    d.polygon(sc([(cx + (x - cx) * 0.6 - rx * 0.12, cy + (y - cy) * 0.55 - ry * 0.12) for (x, y) in top]), fill=R2)
    if worn: d.ellipse(sc([(cx - rx * 0.35, cy - ry * 0.3), (cx + rx * 0.3, cy + ry * 0.3)]), fill=WORN)
    for k in range(3):
        a = rnd.uniform(0, 2 * math.pi); l = rnd.uniform(0.3, 0.6)
        d.line(sc([(cx + math.cos(a) * rx * 0.2, cy + math.sin(a) * ry * 0.2), (cx + math.cos(a) * rx * l, cy + math.sin(a) * ry * l)]), fill=R3, width=int(0.8 * S))


def splinter(d, x, y, ang, l, w=1.6):
    ca, sa = math.cos(ang), math.sin(ang)
    pts = [(x - ca * l / 2, y - sa * l / 2), (x + ca * l / 2 - sa * w, y + sa * l / 2 + ca * w), (x + ca * l / 2, y + sa * l / 2), (x - ca * l / 2 + sa * w * 0.6, y - sa * l / 2 - ca * w * 0.6)]
    d.polygon(sc(pts), fill=B1, outline=OL, width=int(0.9 * S))
    d.line(sc([pts[0], pts[2]]), fill=B2, width=int(0.8 * S))


def splinters(d, rnd, cx, cy, n, spread):
    for k in range(n):
        a = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(0.2, 1) * spread
        splinter(d, cx + math.cos(a) * r, cy + math.sin(a) * r * 0.6, rnd.uniform(0, math.pi), rnd.uniform(7, 13), rnd.uniform(2.4, 3.8))


def longbone(d, x0, y0, x1, y1, split=True):
    d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int(6.4 * S))
    d.line(sc([(x0, y0), (x1, y1)]), fill=B1, width=int(4.2 * S))
    for (x, y) in ((x0, y0), (x1, y1)):
        d.ellipse(sc([(x - 4.4, y - 3.6), (x + 4.4, y + 3.6)]), fill=B2, outline=OL, width=int(1.2 * S))
    if split:
        mx, my = (x0 + x1) / 2, (y0 + y1) / 2
        d.line(sc([(mx - 6, my - 1), (mx, my + 1), (mx + 6, my - 1)]), fill=OL, width=int(1.6 * S))
        d.ellipse(sc([(mx - 2.4, my - 1.2), (mx + 2.4, my + 1.6)]), fill=MARROW)


def feather(d, x, y, ang, l):
    ca, sa = math.cos(ang), math.sin(ang)
    tip = (x + ca * l, y + sa * l)
    pts = [(x, y), (x + ca * l * 0.5 - sa * 3.4, y + sa * l * 0.5 + ca * 3.4), tip, (x + ca * l * 0.5 + sa * 2.6, y + sa * l * 0.5 - ca * 2.6)]
    d.polygon(sc(pts), fill=FEATH, outline=OL, width=S)
    d.line(sc([(x, y), tip]), fill=FEATH2, width=int(0.8 * S))


def a():
    im, d = new(); rnd = random.Random(71)
    slab(d, rnd, 62, 62, 40, 24)
    longbone(d, 40, 58, 84, 66)
    splinters(d, rnd, 62, 66, 10, 30)
    splinters(d, rnd, 70, 96, 6, 18)
    return im


def b():
    im, d = new(); rnd = random.Random(72)
    slab(d, rnd, 60, 54, 36, 22, h=7, worn=True)
    splinters(d, rnd, 56, 50, 4, 14)
    splinters(d, rnd, 66, 94, 14, 22)
    feather(d, 92, 96, -0.4, 22)
    return im


def c():
    im, d = new(); rnd = random.Random(73)
    slab(d, rnd, 42, 58, 26, 18)
    slab(d, rnd, 86, 74, 24, 16)
    for (x, y) in ((38, 54), (48, 62), (82, 70)):
        d.ellipse(sc([(x - 3.6, y - 3), (x + 3.6, y + 3)]), fill=B1, outline=OL, width=S)
        d.ellipse(sc([(x - 2, y - 2), (x, y)]), fill=B2)
    # a cracked vertebra: a ring with two wings
    vx, vy = 92, 72
    d.polygon(sc([(vx - 11, vy - 1), (vx - 4, vy - 3), (vx + 4, vy - 3), (vx + 11, vy - 1), (vx + 4, vy + 2), (vx - 4, vy + 2)]), fill=B1, outline=OL, width=S)
    d.ellipse(sc([(vx - 5, vy - 5), (vx + 5, vy + 4)]), fill=B2, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(vx - 2, vy - 2), (vx + 2, vy + 1.5)]), fill=OL)
    d.line(sc([(vx + 1, vy - 5), (vx + 3, vy + 4)]), fill=OL, width=int(1 * S))
    splinters(d, rnd, 64, 92, 10, 26)
    return im


save(a(), 'OssifrageStoneA')
save(b(), 'OssifrageStoneB')
save(c(), 'OssifrageStoneC')
print('ok')
