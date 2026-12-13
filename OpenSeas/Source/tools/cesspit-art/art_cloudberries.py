# Round 286 of the perfect cesspit: cloudberries grown on the tops of the drowned sky's cloudbanks, three ways
# (Graphic_Random). 1x1.
#   CloudberryPatch/CloudberryPatchA.png  a low clump of round lobed leaves, three amber berries standing up out of it.
#   CloudberryPatch/CloudberryPatchB.png  a wider patch, ripe amber berries and hard red unripe ones among the leaves.
#   CloudberryPatch/CloudberryPatchC.png  a clump still in white bloom at one side, berries at the other, one pecked.
#   python art_cloudberries.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'CloudberryPatch')
S = 4
OL = (26, 34, 24, 255)
LEAF, LEAF2, LEAF3 = (96, 150, 72, 255), (66, 112, 52, 255), (146, 190, 110, 255)
STEM = (90, 110, 60, 255)
RIPE, RIPE2, RIPE3 = (236, 156, 52, 255), (198, 112, 34, 255), (255, 214, 130, 255)
RAW, RAW2 = (206, 62, 52, 255), (150, 40, 36, 255)
PETAL, PETAL2, EYE = (250, 250, 244, 255), (214, 214, 206, 255), (236, 204, 90, 255)
SHADOW = (40, 50, 60, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def leaf(d, x, y, r, a):
    # a round leaf of five shallow lobes, its veins out from the stalk
    pts = []
    for k in range(40):
        t = k / 40 * 2 * math.pi
        rr = r * (1 + 0.12 * math.cos(5 * t))
        pts.append((x + math.cos(t + a) * rr, y + math.sin(t + a) * rr * 0.8))
    d.polygon(sc(pts), fill=LEAF, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(x - r * 0.6, y - r * 0.6), (x + r * 0.1, y - r * 0.05)]), fill=LEAF3)
    for k in range(5):
        t = k / 5 * 2 * math.pi + a
        d.line(sc([(x, y), (x + math.cos(t) * r * 0.8, y + math.sin(t) * r * 0.64)]), fill=LEAF2, width=int(1 * S))


def berry(d, x, y, r, ripe=True, pecked=False):
    d.line(sc([(x, y + r), (x + 1, y + r + 6)]), fill=STEM, width=int(1.4 * S))
    c1, c2 = (RIPE, RIPE2) if ripe else (RAW, RAW2)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=c2, outline=OL, width=int(1.2 * S))
    for (dx, dy) in ((-0.4, -0.4), (0.3, -0.45), (-0.45, 0.25), (0.35, 0.3), (0, 0)):
        rr = r * 0.42
        d.ellipse(sc([(x + dx * r - rr, y + dy * r - rr), (x + dx * r + rr, y + dy * r + rr)]), fill=c1)
    d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x - r * 0.15, y - r * 0.25)]), fill=RIPE3 if ripe else (240, 130, 110, 255))
    if pecked:
        d.pieslice(sc([(x - r, y - r), (x + r, y + r)]), -40, 40, fill=(232, 200, 140, 255), outline=OL, width=int(1 * S))


def bloom(d, x, y, r):
    for k in range(5):
        t = k / 5 * 2 * math.pi - math.pi / 2
        px, py = x + math.cos(t) * r * 0.55, y + math.sin(t) * r * 0.55
        d.ellipse(sc([(px - r * 0.5, py - r * 0.5), (px + r * 0.5, py + r * 0.5)]), fill=PETAL, outline=OL, width=int(1 * S))
    d.ellipse(sc([(x - r * 0.3, y - r * 0.3), (x + r * 0.3, y + r * 0.3)]), fill=EYE, outline=OL, width=int(0.8 * S))


def clump(d, rnd, cx, cy, n, spread, lr):
    d.ellipse(sc([(cx - spread - 8, cy - spread * 0.5), (cx + spread + 10, cy + spread * 0.9 + 8)]), fill=SHADOW)
    leaves = [(cx + rnd.uniform(-spread, spread), cy + rnd.uniform(-spread * 0.6, spread * 0.6), lr * rnd.uniform(0.8, 1.15), rnd.uniform(0, 6.3)) for _ in range(n)]
    for x, y, r, a in sorted(leaves, key=lambda l: l[1]):
        leaf(d, x, y, r, a)


def a():
    im, d = new()
    clump(d, random.Random(1), 64, 72, 7, 24, 15)
    berry(d, 52, 48, 8); berry(d, 74, 44, 9); berry(d, 88, 62, 7)
    return im


def b():
    im, d = new()
    clump(d, random.Random(4), 64, 70, 11, 36, 13)
    for (x, y, ripe) in ((34, 56, True), (56, 46, False), (78, 52, True), (96, 66, True), (46, 80, False), (70, 84, True)):
        berry(d, x, y, 7 if ripe else 5.6, ripe)
    return im


def c():
    im, d = new()
    clump(d, random.Random(8), 64, 72, 9, 30, 14)
    bloom(d, 40, 54, 12); bloom(d, 54, 80, 10)
    berry(d, 84, 50, 8); berry(d, 96, 72, 8, pecked=True)
    return im


save(a(), 'CloudberryPatchA')
save(b(), 'CloudberryPatchB')
save(c(), 'CloudberryPatchC')
print('ok')
