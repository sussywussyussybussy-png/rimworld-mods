# Round 437 of the perfect cesspit: the tar pits' dry ground (PitPlacesG.cs, the end of TarLayout).
#   TarBalls A/B/C      on the shingle, pitch that oozed up and was rolled by the water into balls the size of a walnut
#                       or a plum, black and glossy, with pebbles and bits of shell stuck into them as they rolled
#   PitchSeeps A/B/C    on the dark silt, places where the pitch is still weeping up out of the ground: a wet black
#                       puddle with an oily rainbow sheen on it, a bubble or two pushing up and a crack it came out of
#   128x128 each, drawn at 4x and brought down.
#   python art_targround.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def pebble(d, x, y, r, rnd, col=None):
    col = col or rnd.choice([(170, 160, 140, 255), (140, 136, 128, 255), (196, 186, 166, 255), (120, 110, 100, 255)])
    P = [(x + math.cos(b) * r * rnd.uniform(0.8, 1.1), y + math.sin(b) * r * 0.8 * rnd.uniform(0.8, 1.1)) for b in [k / 9 * 2 * math.pi for k in range(9)]]
    d.polygon(sc(P), fill=col, outline=tuple(max(0, c - 60) for c in col[:3]) + (255,))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.5), (x - r * 0.05, y - r * 0.15)]), fill=tuple(min(255, c + 40) for c in col[:3]) + (200,))


def tarball(im, x, y, r, rnd):
    P = [(x + math.cos(b) * r * rnd.uniform(0.85, 1.1), y + math.sin(b) * r * rnd.uniform(0.85, 1.1)) for b in [k / 14 * 2 * math.pi for k in range(14)]]
    blurred(im, lambda dd: dd.polygon(sc([(px + 1.2, py + 1.8) for px, py in P]), fill=(0, 0, 0, 140)), 1)
    d = ImageDraw.Draw(im)
    d.polygon(sc(P), fill=(18, 16, 16, 255), outline=(4, 4, 4, 255))
    for _ in range(rnd.randint(1, 4)):                        # pebbles and shell stuck in as it rolled
        a = rnd.uniform(0, 2 * math.pi); rr = r * rnd.uniform(0.3, 0.8)
        px, py = x + math.cos(a) * rr, y + math.sin(a) * rr
        if rnd.random() < 0.3:
            d.polygon(sc([(px - 1.6, py), (px, py - 1.4), (px + 1.8, py + 0.6), (px, py + 1.2)]), fill=(236, 226, 214, 255), outline=(150, 140, 130, 255))
        else: pebble(d, px, py, rnd.uniform(0.9, 1.6), rnd)
    lay = new(); dl = ImageDraw.Draw(lay)
    dl.ellipse(sc([(x - r * 0.7, y - r * 0.75), (x - r * 0.05, y - r * 0.2)]), fill=(150, 156, 170, 150))
    lay = lay.filter(ImageFilter.GaussianBlur(r * 0.2 * S))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x - r * 0.25, y - r * 0.38)]), fill=(240, 244, 250, 230))


def balls(seed):
    rnd = random.Random(seed)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    for _ in range(rnd.randint(12, 20)):                      # the shingle round them
        x, y = cx + rnd.gauss(0, 22), cy + rnd.gauss(0, 18)
        if 10 < x < 118 and 10 < y < 118: pebble(d, x, y, rnd.uniform(1.4, 3), rnd)
    out = []
    for _ in range(rnd.randint(4, 7)):
        for t in range(50):
            r = rnd.uniform(3.4, 7.5)
            x, y = cx + rnd.gauss(0, 16), cy + rnd.gauss(0, 13)
            if 14 < x < 114 and 14 < y < 114 and all(math.hypot(x - a, y - b) > r + rb + 2 for a, b, rb in out):
                out.append((x, y, r)); break
    out.sort(key=lambda q: q[1])
    for x, y, r in out: tarball(im, x, y, r, rnd)
    return im


def seep(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    m = Image.new('L', (W, W), 0); md = ImageDraw.Draw(m)
    for _ in range(rnd.randint(12, 18)):
        x, y = cx + rnd.gauss(0, 14), cy + rnd.gauss(0, 11)
        r = rnd.uniform(4, 9)
        md.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=255)
    m = m.filter(ImageFilter.GaussianBlur(2.5 * S)).point(lambda v: 255 if v > 120 else 0)
    wet = m.filter(ImageFilter.MaxFilter(int(5 * S) | 1)).filter(ImageFilter.GaussianBlur(3 * S))   # the darkened silt round it
    sh = Image.new('RGBA', (W, W), (14, 10, 8, 0)); sh.putalpha(wet.point(lambda v: int(v * 0.55))); im.alpha_composite(sh)
    pool = Image.new('RGBA', (W, W), (12, 10, 12, 0)); pool.putalpha(m); im.alpha_composite(pool)
    # the sheen: thin-film rainbow bands swirled over the pitch
    import numpy as np
    yy, xx = np.mgrid[0:W, 0:W].astype(float) / S
    ph = rnd.uniform(0, 6)
    t = np.sin((xx - cx) * 0.16 + np.sin((yy - cy) * 0.12 + ph) * 2.2 + ph) * 0.5 + 0.5
    band = np.exp(-((np.sin((xx * 0.13 + yy * 0.07) * 3 + np.cos(yy * 0.09 + ph) * 3 + np.sin(xx * 0.05) * 2) - 0.6) ** 2) * 14)
    rgb = np.zeros((W, W, 3))
    rgb[..., 0] = 255 * np.clip(1.5 - abs(t - 0.15) * 4, 0, 1)
    rgb[..., 1] = 255 * np.clip(1.5 - abs(t - 0.5) * 4, 0, 1)
    rgb[..., 2] = 255 * np.clip(1.5 - abs(t - 0.85) * 4, 0, 1)
    rgb = rgb * 0.5 + 120
    inner = np.array(m.filter(ImageFilter.MinFilter(int(3 * S) | 1)).filter(ImageFilter.GaussianBlur(1.5 * S))) / 255.0
    alpha = (band * inner * 90).astype('uint8')
    sheen = Image.fromarray(np.dstack([rgb.astype('uint8'), alpha]), 'RGBA').filter(ImageFilter.GaussianBlur(0.8 * S))
    im.alpha_composite(sheen)
    d = ImageDraw.Draw(im)
    a = rnd.uniform(0, 2 * math.pi)                           # the crack it weeps from
    crack = [(cx + math.cos(a) * k * 5 + rnd.uniform(-1.5, 1.5), cy + math.sin(a) * k * 5 + rnd.uniform(-1.5, 1.5)) for k in range(-1, 4)]
    d.line(sc(crack), fill=(4, 4, 4, 255), width=int(1.4 * S))
    for _ in range(rnd.randint(1, 3)):                        # bubbles pushing up
        x, y = cx + rnd.uniform(-8, 8), cy + rnd.uniform(-6, 6)
        r = rnd.uniform(1.8, 3.6)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(24, 22, 26, 255), outline=(70, 70, 80, 255))
        d.ellipse(sc([(x - r * 0.6, y - r * 0.7), (x - r * 0.1, y - r * 0.3)]), fill=(230, 236, 246, 230))
    return im


for i, L in enumerate('ABC'):
    save(balls(4370 + i), 'TarBalls', 'TarBalls' + L)
    save(seep(4373 + i), 'PitchSeeps', 'PitchSeeps' + L)
print('ok')
