# Round 456 of the perfect cesspit: the drowned clockworks' brass plate (PitPlaces2.cs, the end of ClockLayout).
#   PivotOil A/B/C      under the great wheels: black clock oil dripped off the pivots overhead, a puddle and its
#                       splashes, a sheen of colours on it
#   BrassFilings A/B/C  on the open plate: bright brass filings and curled shavings where something was trued and
#                       never swept, a small lost screw among them
#   Hairsprings A/B/C   now and then: a hairspring sprung out of a balance, a tangle of fine blue steel still trying to
#                       coil, sometimes with its little brass balance wheel
#   128x128 each, drawn at 4x and brought down.
#   python art_clockplate.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def drop_shadow(im, lay, a=80, dx=1, dy=1.5, blur=1.2):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(blur * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(dx * S), int(dy * S))
    im.alpha_composite(sh); im.alpha_composite(lay)


def oil(seed):
    rng = random.Random(seed)
    im = new()
    cx, cy = 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6)
    lay = new(); d = ImageDraw.Draw(lay)
    R = rng.uniform(14, 19)
    pts = [(cx + math.cos(t) * R * rng.uniform(0.8, 1.15), cy + math.sin(t) * R * rng.uniform(0.7, 1.0)) for t in [i * 6.283 / 14 for i in range(14)]]
    d.polygon(sc(spline(pts + [pts[0]], 4)), fill=(22, 18, 14, 235))
    for k in range(rng.randint(7, 12)):                                       # the splashes round it, and a run
        a = rng.uniform(0, 6.28); r = R + rng.uniform(3, 16); s = rng.uniform(0.8, 2.6)
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.85
        d.ellipse(sc([(x - s, y - s), (x + s, y + s)]), fill=(22, 18, 14, 235))
    sheen = new(); sd = ImageDraw.Draw(sheen)
    cols = [(120, 60, 150, 120), (40, 110, 150, 120), (60, 140, 80, 110), (170, 130, 40, 110)]
    for k in range(4):                                                        # the sheen: bands of colour lying on it
        r = R * (0.75 - k * 0.15)
        sd.arc(sc([(cx - r - 2, cy - r * 0.8), (cx + r - 2, cy + r * 0.8)]), 180 + k * 10, 330 - k * 10, fill=cols[k], width=int(2.4 * S))
    sheen = sheen.filter(ImageFilter.GaussianBlur(1.2 * S))
    sheen.putalpha(ImageChops.multiply(sheen.split()[3], lay.split()[3]))
    lay.alpha_composite(sheen)
    d = ImageDraw.Draw(lay)
    d.ellipse(sc([(cx - R * 0.4 - 2, cy - R * 0.35 - 1), (cx - R * 0.4 + 2, cy - R * 0.35 + 1)]), fill=(255, 255, 255, 150))     # the light on it
    im.alpha_composite(lay)
    return im


def filings(seed):
    rng = random.Random(seed)
    im = new()
    cx, cy = 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6)
    lay = new(); d = ImageDraw.Draw(lay)
    brass = [(214, 176, 80, 255), (236, 204, 110, 255), (180, 140, 56, 255)]
    for k in range(140):                                                      # the dust of it
        x, y = cx + rng.gauss(0, 10), cy + rng.gauss(0, 7)
        r = rng.uniform(0.3, 0.8)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rng.choice(brass))
    for k in range(rng.randint(4, 7)):                                        # the curled shavings
        x, y = cx + rng.uniform(-18, 18), cy + rng.uniform(-14, 14)
        a0 = rng.uniform(0, 6.28); r0 = rng.uniform(3, 5)
        pts = []
        for i in range(40):
            t = i / 39.0
            a = a0 + t * 6.283 * rng.uniform(1.4, 2.2) if i == 0 else a0 + t * 11
            r = r0 * (1 - 0.6 * t)
            pts.append((x + math.cos(a) * r + t * 6, y + math.sin(a) * r * 0.6))
        d.line(sc(pts), fill=OL, width=int(1.8 * S), joint='curve')
        d.line(sc(pts), fill=rng.choice(brass), width=int(1.0 * S), joint='curve')
    sx, sy = cx + rng.uniform(-8, 8), cy + rng.uniform(-6, 6)                 # the screw
    a = rng.uniform(0, 6.28)
    ca, sa = math.cos(a), math.sin(a)
    d.line(sc([(sx, sy), (sx + ca * 7, sy + sa * 7)]), fill=OL, width=int(2.6 * S))
    d.line(sc([(sx, sy), (sx + ca * 7, sy + sa * 7)]), fill=(150, 156, 170, 255), width=int(1.6 * S))
    for i in range(4):
        u = 2 + i * 1.4
        d.line(sc([(sx + ca * u - sa * 1, sy + sa * u + ca * 1), (sx + ca * (u + 0.7) + sa * 1, sy + sa * (u + 0.7) - ca * 1)]), fill=(90, 96, 110, 255), width=max(1, int(0.5 * S)))
    d.ellipse(sc([(sx - 2.2, sy - 2.2), (sx + 2.2, sy + 2.2)]), fill=(170, 176, 190, 255), outline=OL)
    d.line(sc([(sx - sa * 1.6, sy + ca * 1.6), (sx + sa * 1.6, sy - ca * 1.6)]), fill=OL, width=max(1, int(0.6 * S)))
    drop_shadow(im, lay, 70, 0.6, 0.8, 0.8)
    return im


def hairspring(seed):
    rng = random.Random(seed)
    im = new()
    cx, cy = 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6)
    lay = new(); d = ImageDraw.Draw(lay)
    BLUE = (70, 90, 170, 255)
    # a spiral still mostly coiled, sprung out at one end into loose loops
    pts = []
    for i in range(260):
        t = i / 259.0
        a = t * 6.283 * 6
        r = 2 + t * 16
        pts.append((cx + math.cos(a) * r, cy + math.sin(a) * r * 0.9))
    x, y = pts[-1]
    a = rng.uniform(0, 6.28)
    for i in range(120):                                                      # the sprung end, in loops
        a += rng.uniform(0.1, 0.35) * (1 if (i // 30) % 2 == 0 else -1)
        x += math.cos(a) * 0.8; y += math.sin(a) * 0.8
        pts.append((x, y))
    d.line(sc(pts), fill=(20, 22, 40, 200), width=int(1.3 * S), joint='curve')
    d.line(sc(pts), fill=BLUE, width=int(0.7 * S), joint='curve')
    if seed % 3 != 2:                                                         # the balance wheel it came out of
        bx, by = cx + rng.uniform(-24, 24), cy + rng.uniform(-24, 24)
        while math.hypot(bx - cx, by - cy) < 22: bx, by = cx + rng.uniform(-28, 28), cy + rng.uniform(-28, 28)
        d.ellipse(sc([(bx - 9, by - 9), (bx + 9, by + 9)]), outline=OL, width=int(3.2 * S))
        d.ellipse(sc([(bx - 9, by - 9), (bx + 9, by + 9)]), outline=(214, 176, 80, 255), width=int(2.0 * S))
        for k in range(3):
            a = k * 2.094 + rng.uniform(0, 1)
            d.line(sc([(bx, by), (bx + math.cos(a) * 8, by + math.sin(a) * 8)]), fill=(214, 176, 80, 255), width=int(1.2 * S))
        d.ellipse(sc([(bx - 1.6, by - 1.6), (bx + 1.6, by + 1.6)]), fill=(200, 40, 60, 255), outline=OL)
        for k in range(8):
            a = k * 0.785
            d.ellipse(sc([(bx + math.cos(a) * 9 - 0.9, by + math.sin(a) * 9 - 0.9), (bx + math.cos(a) * 9 + 0.9, by + math.sin(a) * 9 + 0.9)]), fill=(236, 204, 110, 255))
    drop_shadow(im, lay, 70, 0.6, 0.8, 0.8)
    return im


for n, sd in zip('ABC', (4561, 4562, 4563)):
    save(oil(sd), 'PivotOil', 'PivotOil' + n)
    save(filings(sd + 10), 'BrassFilings', 'BrassFilings' + n)
    save(hairspring(sd + 20), 'Hairsprings', 'Hairsprings' + n)
print('ok')
