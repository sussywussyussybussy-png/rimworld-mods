# Round 298 of the perfect cesspit: honesty on the mirror floor's glass sand, the plant whose seed pods dry to discs of
# silver you can see through, three ways (Graphic_Random). 1x1.
#   Honesty/HonestyA.png  a clump of dry stems hung all over with the silver discs.
#   Honesty/HonestyB.png  the same, the outer husks peeling off the discs, the dark seeds showing through.
#   Honesty/HonestyC.png  a green plant in purple flower, the young pods on it still green.
#   python art_honesty.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'Honesty')
S = 4
OL = (36, 30, 34, 255)
DRY, DRY2 = (176, 150, 112, 255), (132, 108, 78, 255)
DISC, DISC2, DISC3 = (214, 218, 226, 190), (252, 252, 255, 255), (170, 176, 192, 210)
HUSK = (160, 128, 90, 255)
SEED = (70, 52, 40, 255)
GREEN, GREEN2, GREEN3 = (92, 140, 70, 255), (64, 104, 52, 255), (140, 184, 100, 255)
PURPLE, PURPLE2 = (150, 84, 170, 255), (196, 140, 210, 255)
SHADOW = (0, 0, 0, 55)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def stems(d, rnd, x, foot, n, h, col, col2):
    # stems fanning up from one root, side shoots off them; returns the points pods hang from
    hangs = []
    for k in range(n):
        a = -math.pi / 2 + (k - (n - 1) / 2) * 0.22 + rnd.uniform(-0.08, 0.08)
        l = h * rnd.uniform(0.8, 1.05)
        pts = [(x, foot)]
        cx, cy = x, foot
        for i in range(5):
            a += rnd.uniform(-0.08, 0.08)
            cx += math.cos(a) * l / 5; cy += math.sin(a) * l / 5
            pts.append((cx, cy))
        d.line(sc(pts), fill=OL, width=int(2.6 * S), joint='curve')
        d.line(sc(pts), fill=col, width=int(1.2 * S), joint='curve')
        for (px, py) in pts[2:]:
            for sg in (-1, 1):
                if rnd.random() < 0.7:
                    qx, qy = px + sg * rnd.uniform(5, 9), py + rnd.uniform(-3, 2)
                    d.line(sc([(px, py), (qx, qy)]), fill=OL, width=int(2.2 * S))
                    d.line(sc([(px, py), (qx, qy)]), fill=col2, width=int(1 * S))
                    hangs.append((qx, qy))
        hangs.append(pts[-1])
    return hangs


def disc(d, x, y, r, peel=False):
    # a flat oval of silvery skin you can see through, the seeds faint inside it
    w, h = r * 0.95, r * 1.25
    d.ellipse(sc([(x - w, y - h), (x + w, y + h)]), fill=DISC, outline=(120, 122, 132, 255), width=int(0.9 * S))
    for k in (-1, 0, 1):
        d.ellipse(sc([(x + k * w * 0.4 - 1, y + k * 0.6 - 1.2), (x + k * w * 0.4 + 1, y + k * 0.6 + 1.2)]), fill=DISC3)
    d.line(sc([(x - w * 0.5, y - h * 0.55), (x - w * 0.15, y - h * 0.75)]), fill=DISC2, width=int(1.2 * S))
    d.line(sc([(x, y - h), (x, y + h)]), fill=DISC3, width=int(0.6 * S))
    if peel:
        d.chord(sc([(x - w, y - h), (x + w, y + h)]), 90, 270, fill=HUSK, outline=OL, width=int(0.8 * S))
        for k in (-1, 0, 1):
            d.ellipse(sc([(x - w * 0.45 - 1.2, y + k * h * 0.45 - 1.2), (x - w * 0.45 + 1.2, y + k * h * 0.45 + 1.2)]), fill=SEED)


def a():
    im, d = new(); rnd = random.Random(31)
    d.ellipse(sc([(30, 98), (100, 114)]), fill=SHADOW)
    hangs = stems(d, rnd, 64, 106, 6, 80, DRY, DRY2)
    rnd.shuffle(hangs)
    for (x, y) in hangs[:30]: disc(d, x, y, rnd.uniform(3.8, 5))
    return im


def b():
    im, d = new(); rnd = random.Random(32)
    d.ellipse(sc([(30, 98), (100, 114)]), fill=SHADOW)
    hangs = stems(d, rnd, 62, 106, 5, 72, DRY, DRY2)
    rnd.shuffle(hangs)
    for (x, y) in hangs[:26]: disc(d, x, y, rnd.uniform(3.8, 5), peel=rnd.random() < 0.5)
    # husks fallen at the foot
    for k in range(5):
        x, y = rnd.uniform(36, 96), rnd.uniform(100, 112)
        d.ellipse(sc([(x - 3.5, y - 1.6), (x + 3.5, y + 1.6)]), fill=HUSK, outline=OL, width=int(0.8 * S))
    return im


def c():
    im, d = new(); rnd = random.Random(33)
    d.ellipse(sc([(30, 98), (100, 114)]), fill=SHADOW)
    # the rosette of broad toothed leaves at the foot
    for k in range(7):
        a = math.pi + k * math.pi / 6 + rnd.uniform(-0.1, 0.1)
        x, y = 64 + math.cos(a) * 16, 104 + math.sin(a) * 6
        d.ellipse(sc([(x - 9, y - 6), (x + 9, y + 6)]), fill=GREEN2, outline=OL, width=int(1.2 * S))
        d.ellipse(sc([(x - 6, y - 4), (x + 2, y + 1)]), fill=GREEN)
    hangs = stems(d, rnd, 64, 102, 5, 72, GREEN2, GREEN)
    rnd.shuffle(hangs)
    for (x, y) in hangs[:10]:
        d.ellipse(sc([(x - 3.6, y - 3.2), (x + 3.6, y + 3.2)]), fill=GREEN3, outline=OL, width=int(0.9 * S))
    for (x, y) in hangs[10:]:
        for j in range(4):
            aa = j * math.pi / 2 + 0.4
            px, py = x + math.cos(aa) * 2.2, y + math.sin(aa) * 2.2
            d.ellipse(sc([(px - 2, py - 2), (px + 2, py + 2)]), fill=PURPLE, outline=OL, width=int(0.6 * S))
        d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=PURPLE2)
    return im


save(a(), 'HonestyA')
save(b(), 'HonestyB')
save(c(), 'HonestyC')
print('ok')
