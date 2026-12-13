# Round 334 of the perfect cesspit: knitbone (comfrey) in the bone sand round the choir, three ways (Graphic_Random). 1x1.
#   Knitbone/KnitboneA.png  a clump of great rough leaves, three stems of hanging mauve bells.
#   Knitbone/KnitboneB.png  a cream-flowered clump grown up round an old bleached long bone half in the sand.
#   Knitbone/KnitboneC.png  a clump cut back to stubs and young leaves, the cut leaves lying by it in a tied bundle.
#   python art_knitbone.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'Knitbone')
S = 4
OL = (22, 28, 22, 255)
LF, LFH, LFD = (70, 112, 62, 255), (104, 146, 84, 255), (52, 84, 48, 255)
VEIN = (132, 168, 108, 255)
STEM = (88, 120, 70, 255)
MV, MVH = (150, 96, 168, 255), (196, 150, 206, 255)
CR, CRH = (226, 214, 160, 255), (246, 240, 204, 255)
BONE, BONEH, BONED = (222, 212, 186, 255), (244, 238, 220, 255), (176, 164, 138, 255)
TWINE = (168, 132, 80, 255)
SH = (0, 0, 0, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def leaf_pts(x, y, ang, length, width, bend):
    """a long rough lance: a curved spine, broadest a third of the way out, wavy edged"""
    left, right, spine = [], [], []
    n = 18
    for i in range(n + 1):
        t = i / n
        a = ang + bend * t
        sx = x + math.cos(ang) * length * t + math.cos(a + math.pi / 2) * bend * length * 0.15 * t * t
        sy = y + math.sin(ang) * length * t + math.sin(a + math.pi / 2) * bend * length * 0.15 * t * t
        w = width * 0.5 * math.sin(math.pi * t) ** 0.6 * (1.0 - 0.3 * t)
        w *= 1.0 + (0.05 if i % 2 else -0.03)
        spine.append((sx, sy))
        left.append((sx + math.cos(a + math.pi / 2) * w, sy + math.sin(a + math.pi / 2) * w))
        right.append((sx - math.cos(a + math.pi / 2) * w, sy - math.sin(a + math.pi / 2) * w))
    return left + right[::-1], spine


def leaves(d, items):
    """items: (x, y, ang, length, width, bend, shade); outlined all first, then filled, far ones first"""
    polys = [leaf_pts(*it[:6]) + (it[6],) for it in items]
    for p, sp, sh in polys:
        d.polygon(sc(p), fill=OL)
        d.line(sc(p + [p[0]]), fill=OL, width=int(2.4 * S))
    for p, sp, sh in polys:
        d.polygon(sc(p), fill=LFD if sh else LF)
        # the lit half of the blade
        half = p[:len(p) // 2]
        mid = sp[::-1]
        d.polygon(sc(half + mid), fill=LF if sh else LFH)
        d.line(sc(sp[:-2]), fill=VEIN, width=int(1.0 * S))
        for k in range(3, len(sp) - 4, 4):
            sx, sy = sp[k]
            nx, ny = sp[k + 2]
            ax, ay = nx - sx, ny - sy
            for side in (-1, 1):
                ex, ey = sx + ax * 0.8 - ay * side * 0.55, sy + ay * 0.8 + ax * side * 0.55
                d.line(sc([(sx, sy), (ex, ey)]), fill=LFD if not sh else (42, 70, 40, 255), width=int(0.7 * S))


def bell(d, x, y, col, colh, stage, size=1.0):
    w, h = 3.2 * size, 6.0 * size
    pts = [(x - w * 0.6, y), (x + w * 0.6, y), (x + w, y + h * 0.8), (x + w * 0.5, y + h), (x - w * 0.5, y + h), (x - w, y + h * 0.8)]
    if stage == 0:
        d.polygon(sc(pts), fill=OL)
        d.line(sc(pts + [pts[0]]), fill=OL, width=int(2.0 * S))
    else:
        d.polygon(sc(pts), fill=col)
        d.line(sc([(x - w * 0.3, y + 0.8), (x - w * 0.5, y + h * 0.75)]), fill=colh, width=int(0.9 * S))


def spray(d, x0, y0, x1, y1, col, colh, nb=6, curl=1):
    """a stem up from the clump, ending in a curled cyme of hanging bells"""
    mx, my = (x0 + x1) / 2 + curl * 3, (y0 + y1) / 2
    stem = [(x0, y0), (mx, my), (x1, y1)]
    curlpts = []
    for k in range(nb):
        t = k / max(1, nb - 1)
        a = -math.pi / 2 + curl * (t * 2.4)
        r = 9 - t * 3.5
        curlpts.append((x1 + curl * 5 + math.cos(a) * r, y1 + 6 + math.sin(a) * r))
    for stage in (0, 1):
        d.line(sc(stem), fill=OL if stage == 0 else STEM, width=int((3.0 if stage == 0 else 1.3) * S), joint='curve')
        d.line(sc([(x1, y1)] + curlpts), fill=OL if stage == 0 else STEM, width=int((2.6 if stage == 0 else 1.0) * S), joint='curve')
        for i, (bx, by) in enumerate(curlpts):
            bell(d, bx, by, col, colh, stage, 1.0 - i * 0.06)


def clump(d, rnd, cx, cy, n, length, shade_back=True):
    items = []
    for k in range(n):
        side = -1 if k % 2 == 0 else 1
        spread = (k // 2 + 1) / (n // 2 + 1)
        ang = -math.pi / 2 + side * (0.25 + spread * 1.25) + rnd.uniform(-0.12, 0.12)
        dx, dy = math.cos(ang), math.sin(ang) * 0.72
        items.append((cx, cy, math.atan2(dy, dx), length * rnd.uniform(0.75, 1.0) * (1.08 - 0.25 * spread),
                      19 + rnd.uniform(-2, 3), side * rnd.uniform(0.15, 0.4), shade_back and spread < 0.45))
    items.sort(key=lambda q: -abs(q[2] + math.pi / 2))      # the upright ones are the far ones: drawn... last? no: outer first
    items = items[::-1]
    return items


def a():
    im, d = new(); rnd = random.Random(341)
    d.ellipse(sc([(22, 88), (106, 112)]), fill=SH)
    items = clump(d, rnd, 64, 100, 9, 60)
    leaves(d, items[:5])
    spray(d, 60, 90, 40, 36, MV, MVH, 7, -1)
    spray(d, 66, 90, 70, 26, MV, MVH, 7, 1)
    spray(d, 66, 92, 90, 44, MV, MVH, 6, 1)
    leaves(d, items[5:])
    return im


def bone(d, x0, y0, x1, y1, r):
    """a long bone with knobbed ends"""
    for stage in (0, 1):
        o = 1.4 if stage == 0 else 0
        col = OL if stage == 0 else BONE
        d.line(sc([(x0, y0), (x1, y1)]), fill=col, width=int((r * 1.3 + o * 2) * S))
        for (x, y) in ((x0, y0), (x1, y1)):
            for dd in (-1, 1):
                ax, ay = (y1 - y0), -(x1 - x0)
                l = math.hypot(ax, ay)
                px, py = x + ax / l * r * 0.55 * dd, y + ay / l * r * 0.55 * dd
                d.ellipse(sc([(px - r * 0.62 - o, py - r * 0.62 - o), (px + r * 0.62 + o, py + r * 0.62 + o)]), fill=col)
    d.line(sc([(x0 + 3, y0 - 1.4), (x1 - 3, y1 - 1.4)]), fill=BONEH, width=int(1.0 * S))
    d.line(sc([(x0 + 3, y0 + 1.8), (x1 - 3, y1 + 1.8)]), fill=BONED, width=int(0.9 * S))


def b():
    im, d = new(); rnd = random.Random(342)
    d.ellipse(sc([(18, 86), (110, 112)]), fill=SH)
    items = clump(d, rnd, 66, 96, 8, 54)
    leaves(d, items[:4])
    spray(d, 62, 88, 46, 36, CR, CRH, 7, -1)
    spray(d, 70, 88, 84, 40, CR, CRH, 6, 1)
    leaves(d, items[4:])
    bone(d, 22, 104, 74, 94, 5.2)          # the bone it grew up round, lying across the foot of it
    # two young leaves come up in front of the bone
    leaves(d, [(40, 106, -2.0, 22, 11, -0.3, False), (56, 104, -1.1, 20, 10, 0.3, False)])
    return im


def c():
    im, d = new(); rnd = random.Random(343)
    d.ellipse(sc([(34, 78), (98, 100)]), fill=SH)
    # the cut stubs, then a few young leaves
    stubs = [(54, 86), (60, 84), (66, 85), (72, 86), (62, 88)]
    for stage in (0, 1):
        for (x, y) in stubs:
            if stage == 0:
                d.line(sc([(x, y + 4), (x, y - 5)]), fill=OL, width=int(4.2 * S))
                d.ellipse(sc([(x - 2.6, y - 7), (x + 2.6, y - 3.4)]), fill=OL)
            else:
                d.line(sc([(x, y + 4), (x, y - 5)]), fill=STEM, width=int(2.0 * S))
                d.ellipse(sc([(x - 1.6, y - 6.2), (x + 1.6, y - 4.2)]), fill=(186, 206, 150, 255))
    spray(d, 66, 86, 76, 44, MV, MVH, 5, 1)
    leaves(d, [(62, 90, -1.9, 30, 14, -0.3, True), (64, 90, -1.25, 28, 14, 0.3, False), (63, 91, -2.7, 26, 13, -0.2, False),
               (65, 91, -0.45, 26, 13, 0.25, True)])
    # the bundle of cut leaves, tied, lying to the front
    bl = [(16, 110, -0.16, 54, 16, 0.06, True), (18, 114, -0.3, 50, 15, -0.04, False), (20, 112, -0.04, 48, 15, 0.1, False)]
    leaves(d, bl)
    for stage in (0, 1):
        d.line(sc([(36, 97), (38, 116)]), fill=OL if stage == 0 else TWINE, width=int((3.2 if stage == 0 else 1.4) * S))
    return im


save(a(), 'KnitboneA')
save(b(), 'KnitboneB')
save(c(), 'KnitboneC')
print('ok')
