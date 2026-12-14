# Round 386 of the perfect cesspit, the blazing reef: garden eels on the lagoon's open sand. 128x128.
#   GardenEels/GardenEels{A,B,C}.png   a colony of garden eels, each standing up out of its own burrow like a stalk of
#   grass, all leaning the same way into the current with their heads hooked over to snap at what it brings. Pale eels
#   with black spots and a dark eye patch; in C a few of the orange kind with white bands among them. Each burrow is a
#   dark hole in a little raised rim of sand; empty ones show where an eel has gone down.
#   A: a loose field of them all up. B: a shadow has passed: most are half down or only their heads show, many holes.
#   C: a dense knot of them, spotted and orange together.
#   python art_gardeneels.py "<Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
N = 128 * S
OUT = os.path.join(D, 'GardenEels')
os.makedirs(OUT, exist_ok=True)
OL = (30, 26, 24, 255)
PALE, PALE2 = (236, 230, 214), (196, 188, 170)
SPOT = (36, 32, 30)
ORANGE, ORANGE2, BAND = (236, 120, 44), (190, 84, 30), (250, 240, 228)
RIM, RIM2, HOLE = (234, 206, 196), (200, 170, 160), (40, 30, 30)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(OUT, name + '.png'))


def layer(): return Image.new('RGBA', (N, N), (0, 0, 0, 0))


def burrow(im, x, y, empty):
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(x - 3.8, y - 2.4), (x + 3.8, y + 2.4)]), fill=RIM2 + (200,))
    d.ellipse(sc([(x - 3.6, y - 2.4), (x + 3.0, y + 1.6)]), fill=RIM + (235,))
    r = 1.9 if empty else 1.6
    d.ellipse(sc([(x - r, y - r * 0.62), (x + r, y + r * 0.62)]), fill=HOLE + (255,))


def path(x, y, h, lean, sway):
    # from the burrow up: a stalk leaning into the current, the head hooked over forwards
    pts = []
    n = 18
    for i in range(n + 1):
        t = i / n
        px = x + lean * h * 0.42 * t ** 1.6 + sway * math.sin(t * math.pi) * 1.4
        py = y - h * t + lean * h * 0.08 * t ** 3
        pts.append((px, py))
    hx, hy = pts[-1]
    pts.append((hx + lean * 1.5, hy + 0.1))
    pts.append((hx + lean * 2.7, hy + 0.6))
    return pts


def eel(im, sh, x, y, h, lean, sway, kind, rnd):
    pts = path(x, y, h, lean, sway)
    # a soft shadow laid down-right on the sand, light from the upper left
    sd = ImageDraw.Draw(sh)
    sd.line(sc([(x + 0.5 + k * 0.55 * h / 18, y + 0.4 + k * 0.32 * h / 18) for k in range(19)]), fill=(20, 16, 16, 90), width=int(2.2 * S))
    d = ImageDraw.Draw(im)
    n = len(pts)

    def wid(i):
        t = i / (n - 1)
        return 1.1 - 0.2 * t + (0.3 if i >= n - 3 else 0)
    for i, (px, py) in enumerate(pts):
        w = wid(i) + 0.55
        d.ellipse(sc([(px - w, py - w), (px + w, py + w)]), fill=OL)
    base, shade = (PALE, PALE2) if kind == 0 else (ORANGE, ORANGE2)
    for i, (px, py) in enumerate(pts):
        w = wid(i)
        d.ellipse(sc([(px - w, py - w), (px + w, py + w)]), fill=shade + (255,))
        d.ellipse(sc([(px - w * 0.9 - 0.2, py - w * 0.9), (px + w * 0.5, py + w * 0.6)]), fill=base + (255,))
    if kind == 0:
        for i in range(1, n - 3):
            px, py = pts[i]
            if rnd.random() < 0.75:
                o = rnd.uniform(-0.6, 0.6)
                r = rnd.uniform(0.3, 0.5)
                d.ellipse(sc([(px + o - r, py - r), (px + o + r, py + r)]), fill=SPOT + (255,))
    else:
        for i in range(3, n - 4, 4):
            px, py = pts[i]
            w = wid(i)
            d.line(sc([(px - w, py), (px + w, py)]), fill=BAND + (255,), width=int(0.9 * S))
    # the head: a dark patch round the big eye, the mouth turned up
    hx, hy = pts[-2]
    d.ellipse(sc([(hx - 1.1, hy - 1.2), (hx + 1.1, hy + 0.9)]), fill=(46, 40, 38, 255) if kind == 0 else ORANGE2 + (255,))
    d.ellipse(sc([(hx - 0.55, hy - 0.75), (hx + 0.55, hy + 0.35)]), fill=(250, 250, 240, 255))
    d.ellipse(sc([(hx - 0.25, hy - 0.45), (hx + 0.25, hy + 0.05)]), fill=(10, 10, 10, 255))


def field(rnd, n_up, n_half, n_holes, orange=0.0, spread=40, cx=64, cy=70):
    im = layer()
    sh = layer()
    spots = []
    tries = 0
    total = n_up + n_half + n_holes
    while len(spots) < total and tries < 2000:
        tries += 1
        a = rnd.uniform(0, 2 * math.pi)
        r = spread * math.sqrt(rnd.random())
        x, y = cx + r * math.cos(a), cy + r * math.sin(a) * 0.72
        if x < 14 or x > 112 or y < 40 or y > 114:
            continue
        if any((x - a2) ** 2 + ((y - b2) * 1.4) ** 2 < 70 for (a2, b2) in spots):
            continue
        spots.append((x, y))
    spots.sort(key=lambda s: s[1])
    roles = ['up'] * n_up + ['half'] * n_half + ['hole'] * n_holes
    rnd.shuffle(roles)
    rd = ImageDraw.Draw(im)
    for k in range(5):
        yy = cy - spread * 0.5 + k * spread * 0.26 + rnd.uniform(-2, 2)
        rd.arc(sc([(cx - spread * 0.9, yy - 6), (cx + spread * 0.9, yy + 6)]), 200, 340, fill=RIM2 + (70,), width=int(0.8 * S))
    for (x, y) in spots:
        burrow(im, x, y, False)
    lean = 1.0
    eels = []
    for (x, y), role in zip(spots, roles):
        if role == 'hole':
            burrow(im, x, y, True)
            continue
        kind = 1 if rnd.random() < orange else 0
        h = rnd.uniform(16, 30) if role == 'up' else rnd.uniform(4, 9)
        eels.append((y, x, h, kind))
    eels.sort()
    out = layer()
    out.alpha_composite(im)
    out.alpha_composite(sh.filter(ImageFilter.GaussianBlur(1.6 * S)))
    for (y, x, h, kind) in eels:
        e = layer()
        eel(e, sh, x, y, h, lean * rnd.uniform(0.8, 1.15), rnd.uniform(-1, 1), kind, rnd)
        out.alpha_composite(e)
    return out


def piece_a(rnd): return field(rnd, 10, 1, 3, 0.0, 42)


def piece_b(rnd):
    im = field(rnd, 3, 7, 6, 0.0, 44)
    # the passing shadow that sent them down
    sh = layer()
    ImageDraw.Draw(sh).ellipse(sc([(20, 50), (70, 72)]), fill=(10, 14, 22, 60))
    sh = sh.filter(ImageFilter.GaussianBlur(6 * S))
    out = layer()
    out.alpha_composite(sh)
    out.alpha_composite(im)
    return out


def piece_c(rnd): return field(rnd, 12, 2, 2, 0.3, 34)


for seed, name, f in ((3, 'GardenEelsA', piece_a), (8, 'GardenEelsB', piece_b), (21, 'GardenEelsC', piece_c)):
    save(f(random.Random(seed)), name)
