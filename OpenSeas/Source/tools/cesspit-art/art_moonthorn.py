# Round 296 of the perfect cesspit: moon thorn, the pale blackthorn of the hollow moon's highlands, the bush the man in
# the moon was sent up there for cutting, three ways (Graphic_Random). 1x1.
#   MoonThorn/MoonThornA.png  a low dome of grey thorn, the sloes on it dusty blue.
#   MoonThorn/MoonThornB.png  a thorn half cut back, a faggot of its sticks bound and left at its foot.
#   MoonThorn/MoonThornC.png  a young thorn, sparse, in white flower on bare stems.
#   python art_moonthorn.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'MoonThorn')
S = 4
OL = (26, 24, 30, 255)
STEM, STEM2, STEM3 = (120, 112, 116, 255), (84, 78, 84, 255), (170, 164, 166, 255)
LEAF, LEAF2, LEAF3 = (112, 132, 122, 255), (80, 100, 92, 255), (160, 182, 170, 255)
SLOE, SLOE2 = (64, 72, 132, 255), (168, 176, 216, 255)
PETAL, EYE = (246, 244, 236, 255), (220, 196, 110, 255)
CORD = (170, 140, 90, 255)
SHADOW = (0, 0, 0, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def branch(d, rnd, x, y, a, l, w, depth, tips):
    # a zigzag thorn branch, spurs off it at each kink
    pts = [(x, y)]
    cx, cy = x, y
    for k in range(4):
        a += rnd.uniform(-0.45, 0.45)
        cx += math.cos(a) * l / 4; cy += math.sin(a) * l / 4
        pts.append((cx, cy))
    d.line(sc(pts), fill=OL, width=int((w + 1.6) * S), joint='curve')
    d.line(sc(pts), fill=STEM, width=int(w * S), joint='curve')
    for (px, py) in pts[1:]:
        sa = a + rnd.choice((-1, 1)) * rnd.uniform(0.7, 1.2)
        d.line(sc([(px, py), (px + math.cos(sa) * 3.2, py + math.sin(sa) * 3.2)]), fill=OL, width=int(1 * S))
    tips.append((cx, cy))
    if depth > 0:
        for k in range(2):
            i = rnd.randint(1, 3)
            branch(d, rnd, pts[i][0], pts[i][1], a + rnd.choice((-1, 1)) * rnd.uniform(0.5, 0.9), l * 0.6, max(1.2, w * 0.65), depth - 1, tips)


def leaves(d, rnd, pts, n):
    for k in range(n):
        x, y = rnd.choice(pts)
        x += rnd.uniform(-5, 5); y += rnd.uniform(-5, 5)
        a = rnd.uniform(0, math.pi * 2)
        ca, sa = math.cos(a), math.sin(a)
        poly = [(x + ca * 3.4, y + sa * 3.4), (x - sa * 1.6, y + ca * 1.6), (x - ca * 3.4, y - sa * 3.4), (x + sa * 1.6, y - ca * 1.6)]
        d.polygon(sc(poly), fill=rnd.choice((LEAF, LEAF, LEAF2, LEAF3)), outline=OL, width=int(0.8 * S))


def sloes(d, rnd, pts, n):
    for k in range(n):
        x, y = rnd.choice(pts)
        x += rnd.uniform(-4, 4); y += rnd.uniform(-4, 4)
        d.ellipse(sc([(x - 2.8, y - 2.8), (x + 2.8, y + 2.8)]), fill=SLOE, outline=OL, width=int(0.9 * S))
        d.ellipse(sc([(x - 1.6, y - 1.8), (x - 0.2, y - 0.4)]), fill=SLOE2)


def flowers(d, rnd, pts, n):
    for k in range(n):
        x, y = rnd.choice(pts)
        x += rnd.uniform(-3, 3); y += rnd.uniform(-3, 3)
        for j in range(5):
            a = j * 2 * math.pi / 5 + 0.3
            px, py = x + math.cos(a) * 2.2, y + math.sin(a) * 2.2
            d.ellipse(sc([(px - 1.7, py - 1.7), (px + 1.7, py + 1.7)]), fill=PETAL, outline=OL, width=int(0.6 * S))
        d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=EYE)


def canopy(d, rnd, cx, cy, rx, ry, n=16):
    # the leaf mass: overlapping lumps, outlined as one, lit from the upper left
    lumps = []
    for k in range(n):
        a = rnd.uniform(0, 2 * math.pi); r = math.sqrt(rnd.uniform(0, 1))
        lumps.append((cx + math.cos(a) * rx * 0.7 * r, cy + math.sin(a) * ry * 0.7 * r, rnd.uniform(0.32, 0.45) * rx))
    for x, y, r in lumps:
        d.ellipse(sc([(x - r - 1.6, y - r * 0.8 - 1.6), (x + r + 1.6, y + r * 0.8 + 1.6)]), fill=OL)
    for x, y, r in lumps:
        d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=LEAF2)
    for x, y, r in lumps:
        d.ellipse(sc([(x - r * 0.85 - 1, y - r * 0.75 - 1), (x + r * 0.5 - 1, y + r * 0.35 - 1)]), fill=LEAF)
    for x, y, r in lumps[: n // 2]:
        d.ellipse(sc([(x - r * 0.6 - 2, y - r * 0.6 - 2), (x - r * 0.05 - 2, y - r * 0.15 - 2)]), fill=LEAF3)
    return [(x, y) for x, y, r in lumps]


def twigs(d, rnd, cx, cy, rx, ry, n):
    # thorny twigs poking out past the leaves
    for k in range(n):
        a = rnd.uniform(-math.pi * 0.95, -math.pi * 0.05) if k % 3 else rnd.uniform(0, math.pi)
        x0, y0 = cx + math.cos(a) * rx * 0.7, cy + math.sin(a) * ry * 0.7
        x1, y1 = cx + math.cos(a) * rx * 1.05, cy + math.sin(a) * ry * 1.05
        d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int(2.6 * S))
        d.line(sc([(x0, y0), (x1, y1)]), fill=STEM, width=int(1.2 * S))
        for t in (0.45, 0.8):
            px, py = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
            sa = a + rnd.choice((-1, 1)) * 0.9
            d.line(sc([(px, py), (px + math.cos(sa) * 2.6, py + math.sin(sa) * 2.6)]), fill=OL, width=int(0.9 * S))


def stems(d, cx, foot, top, n, w):
    for k in range(n):
        o = (k - (n - 1) / 2) * w * 1.4
        d.line(sc([(cx + o * 0.4, foot), (cx + o, top)]), fill=OL, width=int((w + 1.8) * S))
        d.line(sc([(cx + o * 0.4, foot), (cx + o, top)]), fill=STEM2, width=int(w * S))


def a():
    im, d = new(); rnd = random.Random(11)
    d.ellipse(sc([(18, 84), (114, 112)]), fill=SHADOW)
    stems(d, 64, 100, 80, 3, 3)
    twigs(d, rnd, 64, 62, 46, 34, 10)
    pts = canopy(d, rnd, 64, 62, 46, 34, 18)
    sloes(d, rnd, pts, 24)
    return im


def b():
    im, d = new(); rnd = random.Random(12)
    d.ellipse(sc([(14, 76), (90, 104)]), fill=SHADOW)
    stems(d, 48, 92, 72, 2, 3)
    twigs(d, rnd, 48, 56, 34, 28, 8)
    pts = canopy(d, rnd, 48, 56, 34, 28, 12)
    sloes(d, rnd, pts, 10)
    # the stumps of what was cut back
    for x, y in ((74, 84), (80, 78), (70, 92)):
        d.line(sc([(x, y + 3), (x, y)]), fill=OL, width=int(4 * S)); d.line(sc([(x, y + 3), (x, y)]), fill=STEM2, width=int(2.4 * S))
        d.ellipse(sc([(x - 2.2, y - 1.4), (x + 2.2, y + 1.4)]), fill=STEM3, outline=OL, width=int(0.9 * S))
    # the faggot: a bound bundle of cut thorn sticks lying at the foot
    x0, y0, x1, y1 = 66, 112, 116, 98
    d.ellipse(sc([(62, 102), (120, 120)]), fill=SHADOW)
    for k in range(9):
        o = (k - 4) * 1.3
        e = rnd.uniform(-2, 3)
        d.line(sc([(x0 + o * 0.3 - e, y0 + o), (x1 + o * 0.3 + e, y1 + o)]), fill=OL, width=int(3.4 * S))
    for k in range(9):
        o = (k - 4) * 1.3
        d.line(sc([(x0 + o * 0.3, y0 + o), (x1 + o * 0.3, y1 + o)]), fill=rnd.choice((STEM, STEM3, STEM3)), width=int(1.8 * S))
    for t in (0.3, 0.7):
        bx, by = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
        d.line(sc([(bx - 1, by - 7), (bx + 1, by + 7)]), fill=OL, width=int(3.4 * S))
        d.line(sc([(bx - 1, by - 7), (bx + 1, by + 7)]), fill=CORD, width=int(2 * S))
    return im


def c():
    im, d = new(); rnd = random.Random(13)
    d.ellipse(sc([(30, 86), (100, 108)]), fill=SHADOW)
    tips = []
    for k in range(5):
        a = -math.pi / 2 + (k - 2) * 0.42 + rnd.uniform(-0.1, 0.1)
        branch(d, rnd, 64 + rnd.uniform(-2, 2), 96, a, rnd.uniform(28, 40), 3.2, 1, tips)
    flowers(d, rnd, tips + tips + tips, 30)
    return im


save(a(), 'MoonThornA')
save(b(), 'MoonThornB')
save(c(), 'MoonThornC')
print('ok')
