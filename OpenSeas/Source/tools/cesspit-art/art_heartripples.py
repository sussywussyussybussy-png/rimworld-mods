# Round 401 of the perfect cesspit: the beating heart's clots and pulse ripples (PitPlacesH.cs, HeartLayout).
#   Clots A/B/C           beside the veins, where one runs close under the floor: blood that seeped up and set, dark
#                         glossy lumps of it in a web of pale fibrin threads, one smeared out where something dragged
#                         through it
#   PulseRipples A/B/C    out on the open flesh, away from the veins: rings of raised flesh round a dimple, where the
#                         beat comes up through the floor and the floor holds the shape of it a moment too long
#   128x128 each, drawn at 4x and brought down.
#   python art_heartripples.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (28, 26, 24, 255)


def save(im, folder, name):
    os.makedirs(os.path.join(ROOT, folder), exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, folder, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))


def lerp(a, b, t):
    t = max(0.0, min(1.0, t))
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(len(a)))


def blurred(im, fn, r):
    lay = new(); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))


def shadow(im, cx, cy, rx, ry, a=110):
    blurred(im, lambda d: d.ellipse(sc([(cx - rx + 2, cy - ry + 3), (cx + rx + 2, cy + ry + 3)]), fill=(30, 26, 18, a)), 2)


def spline(ps, n=10):
    out = []
    P = [ps[0]] + list(ps) + [ps[-1]]
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]
        for k in range(n):
            t = k / n; t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in (0, 1)))
    out.append(ps[-1])
    return out


def ribbon(pts, w0, w1):
    top, bot = [], []
    n = len(pts)
    for i in range(n):
        x0, y0 = pts[max(0, i - 1)]; x1, y1 = pts[min(n - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        t = i / max(1, n - 1); w = (w0 + (w1 - w0) * t) / 2
        top.append((pts[i][0] - nx * w, pts[i][1] - ny * w)); bot.append((pts[i][0] + nx * w, pts[i][1] + ny * w))
    return top + bot[::-1]




FLESH = (158, 41, 51)
CLOT, CLOTD, GLOSS = (92, 12, 22), (44, 4, 10), (236, 150, 150)
FIBRIN = (236, 214, 170)


def blurred_on(im, fn, r, bg):
    # blur on a layer of the floor's own colour at nothing, so the edges fade to the floor and not to black
    lay = Image.new('RGBA', (W, W), bg + (0,)); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))


def lump(im, cx, cy, rx, ry, rng):
    pts = []
    for k in range(28):
        a = 2 * math.pi * k / 28
        w = 1 + 0.12 * math.sin(3 * a + rng.uniform(0, 6)) + rng.uniform(-0.05, 0.05)
        pts.append((cx + math.cos(a) * rx * w, cy + math.sin(a) * ry * w))
    blurred_on(im, lambda d: d.polygon(sc([(x + 1.5, y + 2) for x, y in pts]), fill=(60, 8, 14, 120)), 1.5, FLESH)
    d = ImageDraw.Draw(im)
    d.polygon(sc(pts), fill=CLOT + (255,))
    blurred_on(im, lambda d: d.ellipse(sc([(cx - rx * 0.7, cy - ry * 0.1), (cx + rx * 0.9, cy + ry * 0.95)]), fill=CLOTD + (200,)), 2, CLOT)
    d = ImageDraw.Draw(im)
    d.polygon(sc(pts), outline=(36, 4, 8, 255), width=S)
    d.ellipse(sc([(cx - rx * 0.5, cy - ry * 0.6), (cx - rx * 0.1, cy - ry * 0.3)]), fill=GLOSS + (210,))
    d.ellipse(sc([(cx + rx * 0.15, cy - ry * 0.5), (cx + rx * 0.3, cy - ry * 0.38)]), fill=GLOSS + (150,))


def fibrin(im, cx, cy, r, rng, n=16):
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(n):
        a = rng.uniform(0, 2 * math.pi); l = r * rng.uniform(0.6, 1.2)
        p0 = (cx + math.cos(a) * r * 0.5, cy + math.sin(a) * r * 0.45)
        p1 = (cx + math.cos(a + rng.uniform(-0.4, 0.4)) * l, cy + math.sin(a + rng.uniform(-0.4, 0.4)) * l * 0.9)
        d.line(sc(spline([p0, ((p0[0] + p1[0]) / 2 + rng.uniform(-3, 3), (p0[1] + p1[1]) / 2 + rng.uniform(-3, 3)), p1], 6)), fill=FIBRIN + (rng.randint(110, 190),), width=int(0.7 * S))
    im.alpha_composite(lay)


def clots():
    rng = random.Random(401)
    im = new(); fibrin(im, 64, 64, 40, rng, 20)
    for cx, cy, rx, ry in [(56, 58, 20, 14), (80, 74, 12, 9), (44, 80, 8, 6)]: lump(im, cx, cy, rx, ry, rng)
    save(im, 'Clots', 'ClotsA')
    im = new(); fibrin(im, 64, 64, 34, rng, 14)
    for cx, cy, rx, ry in [(40, 46, 11, 8), (74, 54, 14, 10), (60, 84, 10, 8), (90, 86, 7, 5)]: lump(im, cx, cy, rx, ry, rng)
    save(im, 'Clots', 'ClotsB')
    im = new()
    smear = spline([(22, 98), (44, 86), (70, 72), (96, 54), (108, 40)], 10)          # dragged out
    blurred_on(im, lambda d: d.line(sc(smear), fill=CLOT + (170,), width=int(9 * S), joint='curve'), 1.2, FLESH)
    d = ImageDraw.Draw(im)
    d.line(sc(smear), fill=CLOTD + (200,), width=int(4 * S), joint='curve')
    for k in range(6):
        x, y = smear[k * 6]
        d.line(sc([(x - 3, y + 5), (x + 4, y - 4)]), fill=GLOSS + (90,), width=int(0.8 * S))
    fibrin(im, 100, 44, 22, rng, 10)
    lump(im, 100, 44, 15, 11, rng); lump(im, 30, 96, 8, 6, rng)
    save(im, 'Clots', 'ClotsC')


RIDGE, RIDGEL, GROOVE = (192, 70, 78), (230, 128, 128), (104, 20, 30)


def ripples(im, cx, cy, n, gap, sq, rng):
    # rings of raised flesh: each a dark groove outside a pale-topped ridge, lit from the upper left
    for k in range(n, 0, -1):
        r = k * gap + rng.uniform(-1, 1)
        a = max(60, 200 - k * 34)
        blurred_on(im, lambda d, r=r, a=a: d.ellipse(sc([(cx - r - 2, cy - r * sq - 1), (cx + r + 2, cy + r * sq + 3)]), outline=GROOVE + (a,), width=int(3.2 * S)), 1.2, FLESH)
        blurred_on(im, lambda d, r=r, a=a: d.ellipse(sc([(cx - r, cy - r * sq), (cx + r, cy + r * sq)]), outline=RIDGE + (a,), width=int(2.6 * S)), 0.8, FLESH)
        blurred_on(im, lambda d, r=r, a=a: d.arc(sc([(cx - r, cy - r * sq - 0.8), (cx + r, cy + r * sq - 0.8)]), 160, 300, fill=RIDGEL + (int(a * 0.9),), width=int(1.2 * S)), 0.6, FLESH)
    # the dimple in the middle
    blurred_on(im, lambda d: d.ellipse(sc([(cx - 5, cy - 5 * sq), (cx + 5, cy + 5 * sq)]), fill=GROOVE + (220,)), 1.5, FLESH)
    blurred_on(im, lambda d: d.arc(sc([(cx - 5, cy - 5 * sq), (cx + 5, cy + 5 * sq)]), 20, 150, fill=RIDGEL + (200,), width=int(1.2 * S)), 0.6, FLESH)


def pulses():
    rng = random.Random(4010)
    im = new(); ripples(im, 64, 64, 5, 10, 0.92, rng); save(im, 'PulseRipples', 'PulseRipplesA')
    im = new(); ripples(im, 50, 54, 4, 9, 0.9, rng); ripples(im, 92, 90, 2, 8, 0.9, rng); save(im, 'PulseRipples', 'PulseRipplesB')
    im = new(); ripples(im, 62, 66, 3, 13, 0.8, rng); save(im, 'PulseRipples', 'PulseRipplesC')


clots()
pulses()
