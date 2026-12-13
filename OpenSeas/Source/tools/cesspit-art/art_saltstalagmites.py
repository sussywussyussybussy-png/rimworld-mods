# Round 341 of the perfect cesspit: salt stalagmites in the salt cathedral's old workings, three ways (Graphic_Random). 1x1.
#   SaltStalagmites/SaltStalagmitesA.png  three white cones of salt grown up under the drips, a skin of brine at their feet.
#   SaltStalagmites/SaltStalagmitesB.png  rose cones, one broken off by the miners, its stump showing the crystal inside.
#   SaltStalagmites/SaltStalagmitesC.png  a low cauliflower mound of salt with thin straws standing up out of it.
#   python art_saltstalagmites.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'SaltStalagmites')
S = 4
OL = (52, 40, 44, 255)
WH, WHH, WHD = (236, 232, 226, 255), (252, 250, 246, 255), (196, 190, 186, 255)
RO, ROH, ROD = (232, 188, 182, 255), (248, 222, 216, 255), (196, 146, 142, 255)
BRINE = (128, 116, 118, 150)
SH = (0, 0, 0, 55)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def cone(d, rnd, x, y, h, w, pal, broken=False):
    """a knobbly cone of salt standing at (x, y): drawn as stacked lumps narrowing upward, with drip rings"""
    c, ch, cd = pal
    top = h * (0.62 if broken else 1.0)
    # outline: left edge up to the tip and down the right, wobbly
    left, right = [], []
    n = 12
    for i in range(n + 1):
        t = i / n
        if t * h > top: t = top / h
        yy = y - t * h
        ww = w * (1 - t) ** 0.85 * 0.5 + 0.8
        wob = math.sin(i * 1.9 + x) * 0.9 + (1.2 if i % 3 == 0 else 0)
        left.append((x - ww - wob, yy))
        right.append((x + ww + wob * 0.7, yy))
    if broken:
        tipline = [(x - w * (1 - top / h) * 0.5 - 0.6, y - top), (x - 1, y - top - 2), (x + 1.5, y - top + 0.6), (x + w * (1 - top / h) * 0.5 + 0.6, y - top - 1.2)]
        pts = left + tipline + right[::-1]
    else:
        pts = left + [(x, y - h - 1.6)] + right[::-1]
    d.polygon(sc(pts), fill=OL)
    d.line(sc(pts + [pts[0]]), fill=OL, width=int(2.2 * S))
    d.polygon(sc(pts), fill=c)
    # the lit left flank and the shaded right
    lit = left + [(x - 0.4, y - top)] + [(x - 0.4, y)]
    d.polygon(sc([(px * 0.55 + x * 0.45, py) for (px, py) in left] + [(x - 0.6, y - top), (x - 0.6, y)]), fill=ch)
    d.polygon(sc([(px * 0.6 + x * 0.4, py) for (px, py) in right] + [(x + 0.6, y - top), (x + 0.6, y)]), fill=cd)
    # drip rings across the cone
    for i in range(2, n, 3):
        t = i / n
        if t * h > top - 2: break
        yy = y - t * h
        ww = w * (1 - t) ** 0.85 * 0.5 + 0.6
        d.arc(sc([(x - ww, yy - 1.6), (x + ww, yy + 1.6)]), 10, 170, fill=cd, width=int(0.8 * S))
    if broken:
        # the snapped face: the clear crystal inside, faceted
        fy = y - top
        fw = w * (1 - top / h) * 0.5
        face = [(x - fw, fy), (x, fy - 1.8), (x + fw, fy - 0.4), (x, fy + 1.4)]
        d.polygon(sc(face), fill=(250, 246, 250, 255))
        d.line(sc([(x - fw * 0.5, fy - 0.2), (x + fw * 0.4, fy - 0.6)]), fill=(210, 220, 236, 255), width=int(0.8 * S))
    else:
        d.ellipse(sc([(x - 0.9, y - h - 0.2), (x + 0.9, y - h + 1.6)]), fill=(250, 250, 255, 255))      # a drop on the tip


def brine(d, cx, cy, w, h):
    d.ellipse(sc([(cx - w, cy - h), (cx + w, cy + h)]), fill=BRINE)
    d.arc(sc([(cx - w, cy - h), (cx + w, cy + h)]), 200, 330, fill=(200, 196, 200, 170), width=int(0.9 * S))


def a():
    im, d = new(); rnd = random.Random(411)
    d.ellipse(sc([(22, 90), (110, 112)]), fill=SH)
    brine(d, 66, 102, 34, 7)
    cone(d, rnd, 70, 100, 62, 22, (WH, WHH, WHD))
    cone(d, rnd, 42, 104, 40, 18, (WH, WHH, WHD))
    cone(d, rnd, 94, 104, 30, 15, (WH, WHH, WHD))
    return im


def b():
    im, d = new(); rnd = random.Random(412)
    d.ellipse(sc([(20, 88), (110, 112)]), fill=SH)
    brine(d, 62, 102, 36, 7)
    cone(d, rnd, 50, 100, 70, 24, (RO, ROH, ROD))
    cone(d, rnd, 84, 102, 52, 22, (RO, ROH, ROD), broken=True)
    cone(d, rnd, 30, 106, 26, 13, (WH, WHH, WHD))
    # the broken-off tip lying by it
    for st in (0, 1):
        pts = [(92, 110), (110, 104), (112, 106), (94, 113)]
        if st == 0:
            d.polygon(sc(pts), fill=OL); d.line(sc(pts + [pts[0]]), fill=OL, width=int(2.0 * S))
        else:
            d.polygon(sc(pts), fill=RO); d.line(sc([(94, 110), (109, 105)]), fill=ROH, width=int(0.9 * S))
    return im


def c():
    im, d = new(); rnd = random.Random(413)
    d.ellipse(sc([(18, 84), (112, 112)]), fill=SH)
    brine(d, 64, 102, 40, 8)
    # the cauliflower mound: overlapping lumps, outlined together, then lit
    lumps = []
    for k in range(26):
        a = rnd.uniform(0, math.pi)
        r = rnd.uniform(0, 1) ** 0.7
        lx, ly = 64 + math.cos(a) * r * 36, 98 - math.sin(a) * r * 20
        lumps.append((lx, ly, rnd.uniform(5, 9) * (1.1 - r * 0.4)))
    lumps.sort(key=lambda q: q[1])
    for (lx, ly, lr) in lumps:
        d.ellipse(sc([(lx - lr - 1.6, ly - lr * 0.8 - 1.6), (lx + lr + 1.6, ly + lr * 0.8 + 1.6)]), fill=OL)
    for (lx, ly, lr) in lumps:
        pal = RO if rnd.random() < 0.3 else WH
        d.ellipse(sc([(lx - lr, ly - lr * 0.8), (lx + lr, ly + lr * 0.8)]), fill=pal)
        d.ellipse(sc([(lx - lr * 0.7, ly - lr * 0.7), (lx, ly - lr * 0.1)]), fill=WHH)
    # thin straws standing up out of it
    for (sx, sy, h) in ((50, 88, 26), (62, 82, 34), (74, 86, 22), (84, 92, 16)):
        for st in (0, 1):
            d.line(sc([(sx, sy), (sx + 0.6, sy - h)]), fill=OL if st == 0 else WH, width=int((3.2 if st == 0 else 1.4) * S))
        d.ellipse(sc([(sx - 0.6, sy - h - 1.2), (sx + 1.6, sy - h + 0.8)]), fill=(250, 250, 255, 255))
    return im


save(a(), 'SaltStalagmitesA')
save(b(), 'SaltStalagmitesB')
save(c(), 'SaltStalagmitesC')
print('ok')
