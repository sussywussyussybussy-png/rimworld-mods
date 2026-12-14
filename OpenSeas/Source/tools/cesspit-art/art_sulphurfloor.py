# Round 425 of the perfect cesspit: the sulphur springs' open floor (PitPlacesG.cs, the end of SulphurLayout).
#   SulphurFrost A/B/C    where gas seeps up through the yellow, the sulphur has grown out of it in feathery flowers like
#                         frost on a window: a stain of pale lemon with orange at the heart, fronds branching out of it
#   SpringBubbles A/B/C   on the floor of a spring's basin, trains of gas bubbles rising off a few pinholes in the grey,
#                         each pinhole rimmed white, the bubbles silver, bigger as they rise and drift
#   128x128 each, drawn at 4x and brought down.
#   python art_sulphurfloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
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





def blurred_on(im, fn, r, bg):
    lay = Image.new('RGBA', (W, W), bg + (0,)); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))



INK = (30, 24, 24, 255)


def frond(d, x, y, a, L, depth, rnd, col, w):
    pts = [(x, y)]
    cx, cy = x, y
    for k in range(6):
        a += rnd.uniform(-0.25, 0.25)
        cx += math.cos(a) * L / 6; cy += math.sin(a) * L / 6
        pts.append((cx, cy))
    d.line(sc(pts), fill=col, width=max(1, int(w * S)), joint='curve')
    if depth > 0:
        for j in range(2, 6):
            for s in (-1, 1):
                if rnd.random() < 0.7:
                    frond(d, pts[j][0], pts[j][1], a + s * rnd.uniform(0.6, 1.0), L * (0.45 - j * 0.04), depth - 1, rnd, col, w * 0.7)


def frost(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    # the stain: lemon fading out, orange at the heart
    blurred(im, lambda d: d.ellipse(sc([(cx - 42, cy - 36), (cx + 42, cy + 36)]), fill=(250, 236, 120, 80)), 7)
    blurred(im, lambda d: d.ellipse(sc([(cx - 12, cy - 10), (cx + 12, cy + 10)]), fill=(236, 150, 40, 120)), 4)
    lay = new(); d = ImageDraw.Draw(lay)
    n = rnd.randint(5, 7)
    for k in range(n):
        a = 2 * math.pi * k / n + rnd.uniform(-0.3, 0.3)
        frond(d, cx, cy, a, rnd.uniform(36, 50), 2, rnd, (255, 248, 170, 230), 2.2)
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(0.3 * S)))
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(n):
        a = 2 * math.pi * k / n + rnd.uniform(-0.3, 0.3)
        frond(d, cx, cy, a, rnd.uniform(18, 26), 1, rnd, (255, 200, 70, 220), 1.8)
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 2.4, cy - 2), (cx + 2.4, cy + 2)]), fill=(90, 60, 30, 230))          # the seep itself
    return im


def bubbles(seed):
    rnd = random.Random(seed)
    im = new()
    holes = []
    for _ in range(rnd.randint(3, 5)):
        for t in range(30):
            x, y = rnd.uniform(28, 100), rnd.uniform(40, 104)
            if all((x - a) ** 2 + (y - b) ** 2 > 400 for a, b in holes): holes.append((x, y)); break
    d = ImageDraw.Draw(im)
    for x, y in holes:                                                         # the pinholes, rimmed white
        blurred(im, lambda dd: dd.ellipse(sc([(x - 6, y - 4), (x + 6, y + 4)]), fill=(236, 236, 220, 110)), 1.5)
        d = ImageDraw.Draw(im)
        d.ellipse(sc([(x - 1.8, y - 1.2), (x + 1.8, y + 1.2)]), fill=(40, 40, 36, 230))
    drift = rnd.uniform(-0.25, 0.25)
    lay = new(); ld = ImageDraw.Draw(lay)
    for x, y in holes:                                                         # the trains of bubbles going up (up the picture)
        bx, by = x, y - 4
        for k in range(rnd.randint(5, 8)):
            r = 1.2 + k * 0.45 + rnd.uniform(-0.2, 0.3)
            ld.ellipse(sc([(bx - r, by - r), (bx + r, by + r)]), fill=(210, 230, 236, 120), outline=(250, 255, 255, 220), width=max(1, int(0.6 * S)))
            ld.ellipse(sc([(bx - r * 0.5, by - r * 0.6), (bx - r * 0.1, by - r * 0.2)]), fill=(255, 255, 255, 230))
            by -= r * 2 + rnd.uniform(1.5, 4); bx += drift * 8 + rnd.uniform(-1.5, 1.5)
            if by < 8: break
    im.alpha_composite(lay)
    return im


for i, L in enumerate('ABC'):
    save(frost(4250 + i), 'SulphurFrost', 'SulphurFrost' + L)
    save(bubbles(4253 + i), 'SpringBubbles', 'SpringBubbles' + L)
print('ok')
