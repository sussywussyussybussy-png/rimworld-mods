# Round 285 of the perfect cesspit: metal nodules lying out on the vents' far plains, three ways (Graphic_Random). 1x1.
#   NoduleField/NoduleFieldA.png  a spread of black knobbly nodules half sunk in the silt, like a field of dug potatoes.
#   NoduleField/NoduleFieldB.png  a few big ones, one broken open to show its rings, a brittle star lying over another.
#   NoduleField/NoduleFieldC.png  a dense patch with a glass sponge on a stalk rooted on the largest nodule.
#   python art_nodulefield.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'NoduleField')
S = 4
OL = (16, 16, 20, 255)
NOD, NOD2, NOD3 = (56, 52, 56, 255), (38, 36, 40, 255), (96, 90, 92, 255)
RUST = (120, 76, 52, 255)
RING, RING2 = (140, 110, 80, 255), (90, 70, 56, 255)
SILT = (150, 140, 120, 120)
STAR, STAR2 = (222, 150, 110, 255), (186, 108, 78, 255)
SPONGE, SPONGE2 = (232, 230, 214, 255), (196, 192, 170, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def nodule(d, rnd, x, y, r):
    # a knobbly lump: a ring of bumps round a body, a silt rim where it sits in the floor
    d.ellipse(sc([(x - r * 1.2, y - r * 0.4), (x + r * 1.2, y + r * 1.05)]), fill=SILT)
    pts = []
    n = 11
    for k in range(n):
        a = k * 2 * math.pi / n
        rr = r * rnd.uniform(0.82, 1.08)
        pts.append((x + math.cos(a) * rr, y + math.sin(a) * rr * 0.85))
    d.polygon(sc(pts), fill=NOD, outline=OL, width=int(1.4 * S))
    for k in range(3):
        bx, by = x + rnd.uniform(-r * 0.5, r * 0.4), y + rnd.uniform(-r * 0.5, r * 0.3)
        br = r * rnd.uniform(0.22, 0.34)
        d.ellipse(sc([(bx - br, by - br), (bx + br, by + br)]), fill=NOD3 if k == 0 else NOD2)
    if rnd.random() < 0.4:
        d.ellipse(sc([(x + r * 0.2, y + r * 0.2), (x + r * 0.55, y + r * 0.5)]), fill=RUST)


def a():
    im, d = new()
    rnd = random.Random(2)
    pts = []
    for k in range(60):
        x, y = rnd.uniform(18, 110), rnd.uniform(20, 108)
        if all((x - u) ** 2 + (y - v) ** 2 > 196 for u, v in pts):
            pts.append((x, y))
    for x, y in sorted(pts, key=lambda p: p[1]):
        nodule(d, rnd, x, y, rnd.uniform(4.5, 7.5))
    return im


def b():
    im, d = new()
    rnd = random.Random(5)
    for (x, y, r) in ((32, 36, 10), (96, 40, 8), (30, 96, 7), (100, 98, 9)):
        nodule(d, rnd, x, y, r)
    # one broken open: its rings of metal grown round a core
    x, y, r = 64, 70, 16
    d.ellipse(sc([(x - r * 1.2, y - r * 0.4), (x + r * 1.2, y + r * 1.05)]), fill=SILT)
    d.ellipse(sc([(x - r, y - r * 0.85), (x + r, y + r * 0.85)]), fill=RING2, outline=OL, width=int(1.6 * S))
    for k in (0.8, 0.6, 0.4):
        d.ellipse(sc([(x - r * k, y - r * k * 0.85), (x + r * k, y + r * k * 0.85)]), outline=RING if k != 0.6 else NOD, width=int(1.6 * S))
    d.ellipse(sc([(x - 3, y - 2.6), (x + 3, y + 2.6)]), fill=(210, 200, 180, 255), outline=OL, width=int(1 * S))
    # a brittle star sprawled over the big one at top left
    sx, sy = 34, 36
    for k in range(5):
        a0 = k * 2 * math.pi / 5 + 0.3
        pts = [(sx + math.cos(a0 + math.sin(t * 0.5) * 0.4 * (1 if k % 2 else -1)) * t, sy + math.sin(a0 + math.sin(t * 0.5) * 0.4 * (1 if k % 2 else -1)) * t) for t in range(0, 20, 2)]
        d.line(sc(pts), fill=OL, width=int(3.2 * S), joint='curve')
        d.line(sc(pts), fill=STAR, width=int(1.8 * S), joint='curve')
    d.ellipse(sc([(sx - 4.4, sy - 4.4), (sx + 4.4, sy + 4.4)]), fill=STAR2, outline=OL, width=int(1.2 * S))
    return im


def c():
    im, d = new()
    rnd = random.Random(9)
    pts = []
    for k in range(80):
        x, y = rnd.uniform(16, 112), rnd.uniform(40, 112)
        if all((x - u) ** 2 + (y - v) ** 2 > 130 for u, v in pts):
            pts.append((x, y))
    for x, y in sorted(pts, key=lambda p: p[1]):
        nodule(d, rnd, x, y, rnd.uniform(3.6, 6))
    nodule(d, rnd, 64, 70, 12)
    # a glass sponge on a stalk rooted on it: a pale vase of lattice
    d.line(sc([(64, 66), (64, 44)]), fill=OL, width=int(3 * S))
    d.line(sc([(64, 66), (64, 44)]), fill=SPONGE2, width=int(1.6 * S))
    vase = [(54, 18), (74, 18), (70, 44), (58, 44)]
    d.polygon(sc(vase), fill=SPONGE, outline=OL, width=int(1.6 * S))
    for k in range(1, 4):
        yy = 18 + k * 6.5
        d.line(sc([(54 + k * 1.1, yy), (74 - k * 1.1, yy)]), fill=SPONGE2, width=int(1 * S))
    for k in range(5):
        d.line(sc([(56 + k * 4, 18), (59 + k * 2.6, 44)]), fill=SPONGE2, width=int(1 * S))
    d.ellipse(sc([(55, 15), (73, 21)]), fill=(150, 146, 130, 255), outline=OL, width=int(1.2 * S))
    return im


save(a(), 'NoduleFieldA')
save(b(), 'NoduleFieldB')
save(c(), 'NoduleFieldC')
print('ok')
