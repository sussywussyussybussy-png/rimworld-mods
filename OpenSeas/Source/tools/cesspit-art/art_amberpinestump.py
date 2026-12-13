# Round 342 of the perfect cesspit: the amber forest's pine stumps on the amber trench floor, three ways (Graphic_Random). 1x1.
#   AmberPineStump/AmberPineStumpA.png  a tall stump snapped off jagged, gone brown-black, tears of amber down its flank.
#   AmberPineStump/AmberPineStumpB.png  a low stump with a flat top showing its rings, roots spread, beads of amber at them.
#   AmberPineStump/AmberPineStumpC.png  a stump and a length of its trunk lying by it, cracked into blocks like coal.
#   python art_amberpinestump.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'AmberPineStump')
S = 4
OL = (22, 14, 10, 255)
LG, LGH, LGD = (92, 66, 46, 255), (128, 96, 66, 255), (62, 44, 32, 255)
RING = (150, 116, 80, 255)
AM, AMH, AMD = (232, 150, 40, 255), (255, 214, 120, 255), (178, 96, 24, 255)
SH = (0, 0, 0, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def tear(d, x, y, r=2.2, drip=3.0):
    pts = [(x, y - drip), (x + r, y), (x + r * 0.7, y + r * 0.8), (x, y + r), (x - r * 0.7, y + r * 0.8), (x - r, y)]
    d.polygon(sc(pts), fill=OL)
    d.line(sc(pts + [pts[0]]), fill=OL, width=int(1.4 * S))
    d.polygon(sc(pts), fill=AM)
    d.ellipse(sc([(x - r * 0.55, y - r * 0.3), (x - r * 0.05, y + r * 0.3)]), fill=AMH)


def stump(d, rnd, cx, base, w, h, top='jagged'):
    """a trunk w wide at (cx, base) rising h, flaring into roots at the foot"""
    left, right = [], []
    for i in range(11):
        t = i / 10
        y = base - t * h
        flare = (1 - t) ** 3 * w * 0.55
        ww = w / 2 + flare
        left.append((cx - ww + math.sin(i * 1.7) * 0.6, y))
        right.append((cx + ww + math.sin(i * 2.3) * 0.6, y))
    if top == 'jagged':
        tops = []
        n = 7
        for k in range(n + 1):
            x = cx - w / 2 + w * k / n
            tops.append((x, base - h - (rnd.uniform(4, 11) if k % 2 else rnd.uniform(0, 3))))
        pts = left + tops + right[::-1]
    else:
        pts = left + right[::-1]
    # roots spreading out at the foot
    roots = []
    for (sx, ang, l) in ((-1, 200, w * 0.9), (1, -20, w * 0.95), (-0.4, 150, w * 0.6), (0.5, 30, w * 0.6)):
        x0, y0 = cx + sx * w * 0.45, base - 1
        x1, y1 = x0 + math.cos(math.radians(ang)) * l, y0 - math.sin(math.radians(ang)) * l * 0.35 + 3
        roots.append(((x0, y0), (x1, y1)))
    for (a, b) in roots:
        d.line(sc([a, b]), fill=OL, width=int(7.0 * S))
    d.polygon(sc(pts), fill=OL)
    d.line(sc(pts + [pts[0]]), fill=OL, width=int(2.4 * S))
    for (a, b) in roots:
        d.line(sc([a, b]), fill=LG, width=int(4.4 * S))
        d.line(sc([(a[0], a[1] - 1), (b[0], b[1] - 1)]), fill=LGH, width=int(1.2 * S))
    d.polygon(sc(pts), fill=LG)
    # the lit left side, the shaded right, the cracks up the bark
    d.polygon(sc([(px * 0.5 + cx * 0.5 - w * 0.1, py) for (px, py) in left] + [(cx - w * 0.1, base - h), (cx - w * 0.1, base)]), fill=LGH)
    d.polygon(sc([(px * 0.55 + cx * 0.45 + w * 0.12, py) for (px, py) in right] + [(cx + w * 0.12, base - h), (cx + w * 0.12, base)]), fill=LGD)
    for k in range(4):
        x = cx - w * 0.3 + k * w * 0.2 + rnd.uniform(-1, 1)
        d.line(sc([(x, base - 2), (x + rnd.uniform(-1, 1), base - h * rnd.uniform(0.5, 0.9))]), fill=LGD, width=int(0.8 * S))
    if top == 'flat':
        d.ellipse(sc([(cx - w / 2 - 1.4, base - h - w * 0.22 - 1.4), (cx + w / 2 + 1.4, base - h + w * 0.22 + 1.4)]), fill=OL)
        d.ellipse(sc([(cx - w / 2, base - h - w * 0.22), (cx + w / 2, base - h + w * 0.22)]), fill=RING)
        for k in range(1, 5):
            f = k / 5
            d.ellipse(sc([(cx - w / 2 * f, base - h - w * 0.22 * f), (cx + w / 2 * f, base - h + w * 0.22 * f)]), outline=LGD, width=int(0.8 * S))
        # a crack across the top
        d.line(sc([(cx - w * 0.1, base - h), (cx + w * 0.35, base - h - w * 0.12)]), fill=OL, width=int(1.0 * S))


def a():
    im, d = new(); rnd = random.Random(421)
    d.ellipse(sc([(24, 96), (104, 114)]), fill=SH)
    stump(d, rnd, 64, 104, 26, 58, 'jagged')
    tear(d, 56, 70, 2.6, 4)
    tear(d, 72, 84, 2.2, 3)
    tear(d, 60, 94, 3.0, 4)
    tear(d, 40, 106, 2.4, 2)
    return im


def b():
    im, d = new(); rnd = random.Random(422)
    d.ellipse(sc([(16, 90), (112, 114)]), fill=SH)
    stump(d, rnd, 64, 102, 40, 22, 'flat')
    for (x, y, r) in ((30, 104, 2.6), (36, 108, 2.0), (92, 106, 2.8), (98, 102, 2.0), (66, 96, 2.4), (52, 92, 1.8)):
        tear(d, x, y, r, 2)
    return im


def c():
    im, d = new(); rnd = random.Random(423)
    d.ellipse(sc([(12, 82), (116, 114)]), fill=SH)
    stump(d, rnd, 88, 92, 24, 34, 'jagged')
    # the fallen length of trunk, cracked across and along into blocks, as brown coal goes
    x0, x1, yc, r = 14, 70, 102, 8
    body = [(x0, yc - r), (x1, yc - r - 2), (x1 + 2, yc - 1), (x1, yc + r - 1), (x0, yc + r)]
    d.polygon(sc(body), fill=OL)
    d.line(sc(body + [body[0]]), fill=OL, width=int(2.4 * S))
    d.polygon(sc(body), fill=LG)
    d.polygon(sc([(x0, yc - r), (x1, yc - r - 2), (x1, yc - 3), (x0, yc - 2)]), fill=LGH)
    for k in range(1, 6):
        x = x0 + (x1 - x0) * k / 6 + rnd.uniform(-1.5, 1.5)
        d.line(sc([(x, yc - r - 0.4), (x + rnd.uniform(-1, 1), yc + r - 0.4)]), fill=OL, width=int(1.2 * S))
    d.line(sc([(x0 + 2, yc + 1), (x1 - 2, yc - 0.6)]), fill=OL, width=int(1.0 * S))
    # its end, showing the rings
    d.ellipse(sc([(x0 - 4 - 1.4, yc - r - 1.4), (x0 + 4 + 1.4, yc + r + 1.4)]), fill=OL)
    d.ellipse(sc([(x0 - 4, yc - r), (x0 + 4, yc + r)]), fill=RING)
    for k in range(1, 4):
        f = k / 4
        d.ellipse(sc([(x0 - 4 * f, yc - r * f), (x0 + 4 * f, yc + r * f)]), outline=LGD, width=int(0.7 * S))
    tear(d, 44, 92, 2.4, 3)
    tear(d, 80, 70, 2.2, 3)
    tear(d, 96, 96, 2.6, 2)
    return im


save(a(), 'AmberPineStumpA')
save(b(), 'AmberPineStumpB')
save(c(), 'AmberPineStumpC')
print('ok')
