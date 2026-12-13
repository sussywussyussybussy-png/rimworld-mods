# Round 392 of the perfect cesspit: the mill yard (Graphic_Random, 128x128).
#   SpentMillstones/SpentMillstones{A,B,C}.png   millstones worn out and thrown down in the yard grass: one lying flat
#                                                with its furrows worn smooth and moss round its rim; two, one
#                                                leaning on the other; one broken in two along its eye, nettles round it
#   MillMeadow/MillMeadow{A,B,C}.png             the weeds of the corn, come to the mill in the sacks and seeded round
#                                                the yard: poppies and cornflowers; corncockle and ox-eye daisies;
#                                                spilled grain come up in a green tuft with a poppy or two
#   python art_millyard.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


GRAN, GRAND, GRANL = (168, 158, 140, 255), (110, 102, 92, 255), (206, 198, 180, 255)


def grass_tufts(d, rnd, cx, cy, rx, ry, n, cols):
    for k in range(n):
        a = rnd.uniform(0, 6.28); r = math.sqrt(rnd.random())
        x, y = cx + math.cos(a) * rx * r, cy + math.sin(a) * ry * r
        for j in range(3):
            b = rnd.uniform(-2.4, -0.7); l = rnd.uniform(4, 9)
            d.line(sc([(x, y), (x + math.cos(b) * l * 0.5, y + math.sin(b) * l)]), fill=rnd.choice(cols), width=max(1, int(0.8 * S)))


def nettle(d, rnd, x, y, h=16):
    # a nettle stem with paired toothed leaves
    d.line(sc([(x, y), (x + rnd.uniform(-1, 1), y - h)]), fill=(60, 84, 44, 255), width=int(1.0 * S))
    for k in range(3):
        yy = y - h * (0.3 + 0.25 * k); l = 6 - k * 1.3
        for s in (1, -1):
            leaf = [(x, yy), (x + s * l * 0.6, yy - l * 0.5), (x + s * l, yy - l * 0.1), (x + s * l * 0.6, yy + l * 0.3)]
            d.polygon(sc(leaf), fill=(74, 110, 52, 255), outline=(40, 60, 30, 255))


def stone_disc(im, cx, cy, rx, ry, rnd, worn=0.6, eye=True):
    d = ImageDraw.Draw(im)
    # the edge of the stone, its thickness showing below the face
    d.ellipse(sc([(cx - rx, cy - ry + 5), (cx + rx, cy + ry + 5)]), fill=GRAND, outline=OL)
    d.rectangle(sc([(cx - rx, cy), (cx + rx, cy + 5)]), fill=GRAND)
    d.line(sc([(cx - rx, cy), (cx - rx, cy + 5)]), fill=OL, width=int(1 * S)); d.line(sc([(cx + rx, cy), (cx + rx, cy + 5)]), fill=OL, width=int(1 * S))
    d.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=GRAN, outline=OL)
    # speckle of the stone
    for k in range(int(rx * ry * 0.5)):
        a = rnd.uniform(0, 6.28); r = math.sqrt(rnd.random()) * 0.95
        x, y = cx + math.cos(a) * rx * r, cy + math.sin(a) * ry * r
        d.point(sc([(x, y)])[0], fill=rnd.choice([(140, 130, 116, 255), (196, 188, 170, 255), (120, 112, 100, 255)]))
    # the dressing: the harp of furrows in quarters, worn faint towards the middle where the grinding was
    lay = new(); ld = ImageDraw.Draw(lay)
    for q in range(8):
        a0 = q * math.pi / 4
        for k in range(5):
            t = 0.35 + k * 0.13
            x0, y0 = cx + math.cos(a0) * rx * 0.28, cy + math.sin(a0) * ry * 0.28
            a1 = a0 + 0.42 + k * 0.05
            x1, y1 = cx + math.cos(a1) * rx * 0.95 * t / 0.87, cy + math.sin(a1) * ry * 0.95 * t / 0.87
            ld.line(sc([(x0 + (x1 - x0) * 0.3, y0 + (y1 - y0) * 0.3), (x1, y1)]), fill=(70, 62, 54, int(200 * worn)), width=max(1, int(0.9 * S)))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    if eye:
        d.ellipse(sc([(cx - rx * 0.16, cy - ry * 0.16), (cx + rx * 0.16, cy + ry * 0.16)]), fill=(40, 34, 28, 255), outline=OL)
        for s in (1, -1):
            d.rectangle(sc([(cx + s * rx * 0.16 - 1.5, cy - 1), (cx + s * rx * 0.16 + 1.5, cy + 1)]), fill=(90, 60, 40, 255))
    # moss creeping round the rim
    lay = new(); ld = ImageDraw.Draw(lay)
    for k in range(40):
        a = rnd.uniform(0, 6.28)
        x, y = cx + math.cos(a) * rx * rnd.uniform(0.85, 1.0), cy + math.sin(a) * ry * rnd.uniform(0.85, 1.0)
        r = rnd.uniform(1.5, 4)
        ld.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=rnd.choice([(84, 120, 50, 200), (110, 140, 60, 180), (70, 96, 44, 200)]))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(0.6 * S)))


def millstones(seed, kind):
    rnd = random.Random(seed)
    im = new()
    if kind == 'one':
        shadow(im, 64, 70, 42, 26)
        grass_tufts(ImageDraw.Draw(im), rnd, 64, 72, 46, 28, 60, [(90, 120, 60, 255), (120, 146, 80, 255)])
        stone_disc(im, 64, 64, 40, 24, rnd, 0.5)
        d = ImageDraw.Draw(im)
        for x in (24, 102, 96):
            nettle(d, rnd, x, 96 if x != 96 else 92, rnd.uniform(12, 18))
    elif kind == 'two':
        shadow(im, 64, 74, 48, 28)
        grass_tufts(ImageDraw.Draw(im), rnd, 64, 78, 50, 26, 50, [(90, 120, 60, 255), (120, 146, 80, 255)])
        stone_disc(im, 52, 74, 36, 21, rnd, 0.4)
        # the second leaning up against the first, seen more on edge
        lean = new()
        stone_disc(lean, 64, 64, 34, 28, rnd, 0.8)
        lean = lean.rotate(-18, resample=Image.BICUBIC, center=(64 * S, 64 * S))
        im.alpha_composite(lean, (int(18 * S), int(-14 * S)))
        d = ImageDraw.Draw(im)
        nettle(d, rnd, 18, 100, 14); nettle(d, rnd, 108, 98, 16)
    else:
        shadow(im, 64, 70, 44, 26)
        grass_tufts(ImageDraw.Draw(im), rnd, 64, 72, 46, 28, 60, [(90, 120, 60, 255), (120, 146, 80, 255)])
        # broken in two along the eye, the halves drawn apart
        for side, dx in ((0, -5), (1, 5)):
            half = new()
            stone_disc(half, 64, 64, 40, 24, rnd, 0.7, eye=False)
            m = Image.new('L', (W, W), 0); md = ImageDraw.Draw(m)
            crack = [(60, 10), (62, 40), (58, 56), (66, 72), (62, 94), (64, 120)]
            if side == 0: md.polygon(sc([(0, 0)] + crack + [(0, 128)]), fill=255)
            else: md.polygon(sc([(128, 0)] + crack + [(128, 128)]), fill=255)
            half.putalpha(ImageChops.multiply(half.split()[3], m))
            im.alpha_composite(half, (int(dx * S), int((2 if side else -1) * S)))
        d = ImageDraw.Draw(im)
        d.line(sc([(62 - 5, 40), (58 - 5, 56)]), fill=OL, width=int(1 * S))
        for x, y in ((20, 98), (30, 104), (100, 100), (108, 94), (64, 106)):
            nettle(d, rnd, x, y, rnd.uniform(12, 18))
    return im


# ---------------------------------------------------------------- the weeds of the corn
def flower(d, x, y, r, petal, centre, n=5):
    for k in range(n):
        a = 2 * math.pi * k / n
        px, py = x + math.cos(a) * r * 0.55, y + math.sin(a) * r * 0.55
        d.ellipse(sc([(px - r * 0.55, py - r * 0.55), (px + r * 0.55, py + r * 0.55)]), fill=petal)
    d.ellipse(sc([(x - r * 0.3, y - r * 0.3), (x + r * 0.3, y + r * 0.3)]), fill=centre)


def cornflower(d, x, y, r, rnd):
    for k in range(9):
        a = 2 * math.pi * k / 9 + rnd.uniform(-0.1, 0.1)
        d.polygon(sc([(x, y), (x + math.cos(a - 0.22) * r, y + math.sin(a - 0.22) * r), (x + math.cos(a) * r * 1.15, y + math.sin(a) * r * 1.15), (x + math.cos(a + 0.22) * r, y + math.sin(a + 0.22) * r)]), fill=(70, 110, 220, 255))
    d.ellipse(sc([(x - r * 0.3, y - r * 0.3), (x + r * 0.3, y + r * 0.3)]), fill=(40, 40, 120, 255))


def meadow(seed, kind):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64, 68
    blurred(im, lambda dd: dd.ellipse(sc([(cx - 40, cy - 26), (cx + 40, cy + 26)]), fill=(60, 90, 40, 120)), 4)
    d = ImageDraw.Draw(im)
    stems = []
    # the grass and the stalks
    for k in range(120):
        a = rnd.uniform(0, 6.28); r = math.sqrt(rnd.random())
        x, y = cx + math.cos(a) * 38 * r, cy + math.sin(a) * 24 * r
        b = rnd.uniform(-2.2, -0.9); l = rnd.uniform(6, 14)
        tip = (x + math.cos(b) * l * 0.4, y + math.sin(b) * l)
        col = rnd.choice([(80, 116, 56, 255), (110, 140, 70, 255), (140, 160, 90, 255)])
        if kind == 'grain': col = rnd.choice([(150, 180, 80, 255), (120, 160, 60, 255), (190, 196, 110, 255)])
        d.line(sc([(x, y), tip]), fill=col, width=max(1, int(0.9 * S)))
        stems.append(tip)
    if kind == 'grain':
        # ears of the spilled wheat come up, some already gold
        for k in range(16):
            x, y = rnd.choice(stems)
            gold = rnd.random() < 0.5
            for j in range(5):
                d.ellipse(sc([(x - 1.4, y - j * 2.2 - 1.6), (x + 1.4, y - j * 2.2 + 1.2)]), fill=(214, 186, 100, 255) if gold else (170, 196, 100, 255), outline=(110, 90, 40, 255))
            d.line(sc([(x, y - 11), (x + 1, y - 16)]), fill=(200, 176, 100, 255), width=max(1, int(0.5 * S)))
        heads = [('poppy', 3)]
    elif kind == 'poppy':
        heads = [('poppy', 11), ('corn', 9)]
    else:
        heads = [('cockle', 10), ('daisy', 9)]
    for name, n in heads:
        for k in range(n):
            x, y = rnd.choice(stems)
            y -= rnd.uniform(1, 4)
            if name == 'poppy':
                flower(d, x, y, rnd.uniform(4.2, 5.6), (214, 40, 36, 255), (30, 20, 20, 255), 4)
            elif name == 'corn':
                cornflower(d, x, y, rnd.uniform(3.4, 4.4), rnd)
            elif name == 'cockle':
                flower(d, x, y, rnd.uniform(3.8, 4.8), (190, 70, 160, 255), (240, 220, 240, 255), 5)
            else:
                for j in range(12):
                    a = 2 * math.pi * j / 12; r = rnd.uniform(4, 5)
                    d.line(sc([(x, y), (x + math.cos(a) * r, y + math.sin(a) * r)]), fill=(250, 250, 244, 255), width=int(1.3 * S))
                d.ellipse(sc([(x - 1.7, y - 1.7), (x + 1.7, y + 1.7)]), fill=(240, 196, 40, 255))
    return im


F = 'SpentMillstones'
save(millstones(1, 'one'), F, F + 'A'); save(millstones(2, 'two'), F, F + 'B'); save(millstones(3, 'broken'), F, F + 'C')
F = 'MillMeadow'
save(meadow(4, 'poppy'), F, F + 'A'); save(meadow(5, 'cockle'), F, F + 'B'); save(meadow(6, 'grain'), F, F + 'C')
print('ok')
