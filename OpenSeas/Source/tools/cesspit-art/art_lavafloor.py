# Round 434 of the perfect cesspit: the lava field's open plates (PitPlacesG.cs, the end of LavaLayout).
#   PeleTears A/B/C  on the black glass, drops of lava thrown up in the fountain that froze in the air and fell as glass:
#                    black teardrops the size of a fingertip, glossy, each with its thread of tail, a few still joined
#                    to a whisker of glass hair
#   AshDrifts A/B/C  in the hollows, grey volcanic ash settled out of the water into drifts: soft rippled mounds of grey,
#                    darker in the troughs, a few cinders lying on top
#   128x128 each, drawn at 4x and brought down.
#   python art_lavafloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def tear(im, x, y, a, r, rnd):
    ca, sa = math.cos(a), math.sin(a)
    pts = []
    for k in range(36):                                     # the drop: round at the head, drawn to a short point behind
        b = k / 36 * 2 * math.pi
        u = math.cos(b) * r * (1.0 if math.cos(b) > 0 else 1.9)
        w = math.sin(b) * r * (1.0 if math.cos(b) > 0 else (1.0 + math.cos(b) * 0.85))
        pts.append((x + ca * u - sa * w, y + sa * u + ca * w))
    blurred(im, lambda dd: dd.polygon(sc([(px + 1.2, py + 1.8) for px, py in pts]), fill=(0, 0, 0, 150)), 1)
    d = ImageDraw.Draw(im)
    body = rnd.choice([(34, 40, 36, 255), (40, 32, 30, 255), (30, 32, 42, 255)])
    d.polygon(sc(pts), fill=body, outline=(8, 8, 10, 255))
    lay = new(); dl = ImageDraw.Draw(lay)                   # a sheen across the glass, green-gold, and a hard white glint
    dl.ellipse(sc([(x - r * 0.9, y - r * 0.9), (x + r * 0.4, y + r * 0.2)]), fill=(150, 170, 120, 120))
    lay = lay.filter(ImageFilter.GaussianBlur(r * 0.3 * S))
    m = Image.new('L', (W, W), 0); ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    lay.putalpha(ImageChops.multiply(lay.split()[3], m)); im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(x - r * 0.55, y - r * 0.6), (x - r * 0.1, y - r * 0.2)]), fill=(240, 244, 236, 240))
    d.line(sc([(x + r * 0.2, y + r * 0.55), (x + r * 0.6, y + r * 0.2)]), fill=(120, 130, 120, 200), width=max(1, int(0.6 * S)))


def tears(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    blurred(im, lambda dd: dd.ellipse(sc([(cx - 34, cy - 28), (cx + 34, cy + 28)]), fill=(150, 130, 100, 60)), 8)   # the grit they fell into
    out = []
    for _ in range(rnd.randint(7, 11)):
        for t in range(60):
            x, y = cx + rnd.gauss(0, 18), cy + rnd.gauss(0, 15)
            r = rnd.uniform(3.6, 6.4)
            if 18 < x < 110 and 18 < y < 110 and all(math.hypot(x - a, y - b) > r + rb + 5 for a, b, rb in out):
                out.append((x, y, r)); break
    out.sort(key=lambda q: q[1])
    for x, y, r in out:
        if rnd.random() < 0.25:                             # a whisker of glass hair still on it
            a = rnd.uniform(0, 2 * math.pi)
            ps = spline([(x, y), (x + math.cos(a) * 9, y + math.sin(a) * 9 + rnd.uniform(-3, 3)), (x + math.cos(a) * 20, y + math.sin(a) * 20 + rnd.uniform(-4, 4))], 6)
            ImageDraw.Draw(im).line(sc(ps), fill=(214, 190, 130, 220), width=max(1, int(0.6 * S)))
        tear(im, x, y, rnd.uniform(0, 2 * math.pi), r, rnd)
    d = ImageDraw.Draw(im)
    for _ in range(rnd.randint(8, 14)):                     # broken bits
        x, y = cx + rnd.gauss(0, 22), cy + rnd.gauss(0, 18)
        if 10 < x < 118 and 10 < y < 118:
            s2 = rnd.uniform(0.8, 1.6)
            d.polygon(sc([(x - s2, y), (x, y - s2), (x + s2, y + s2 * 0.4)]), fill=(40, 44, 40, 255), outline=(150, 160, 140, 200))
    return im


def ash(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    a = rnd.uniform(0, math.pi); ca, sa = math.cos(a), math.sin(a)
    m = Image.new('L', (W, W), 0); md = ImageDraw.Draw(m)
    for _ in range(rnd.randint(9, 14)):                      # an uneven spread of ash, lumpy at the edge
        x, y = cx + rnd.gauss(0, 15), cy + rnd.gauss(0, 13)
        r = rnd.uniform(8, 15)
        md.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=255)
    m = m.filter(ImageFilter.GaussianBlur(3 * S)).point(lambda v: 255 if v > 110 else int(v * 2.3))
    sh = Image.new('RGBA', (W, W), (20, 18, 18, 0)); sh.putalpha(m.point(lambda v: v * 0.45))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)), (S, 2 * S))
    base = Image.new('RGBA', (W, W), (140, 138, 134, 0)); base.putalpha(m); im.alpha_composite(base)
    lay = new(); dl = ImageDraw.Draw(lay)                    # short broken ripples, crosswise to the current
    for _ in range(70):
        x, y = cx + rnd.gauss(0, 18), cy + rnd.gauss(0, 16)
        L = rnd.uniform(4, 10)
        p0 = (x - sa * L, y + ca * L); p1 = (x + sa * L, y - ca * L)
        mid = ((p0[0] + p1[0]) / 2 + ca * 1.2, (p0[1] + p1[1]) / 2 + sa * 1.2)
        dl.line(sc(spline([p0, mid, p1], 5)), fill=(86, 84, 82, 200), width=int(1.2 * S))
        dl.line(sc([(px + ca * 1.3, py + sa * 1.3) for px, py in spline([p0, mid, p1], 5)]), fill=(196, 194, 188, 170), width=int(0.9 * S))
    lay = lay.filter(ImageFilter.GaussianBlur(0.4 * S))
    lay.putalpha(ImageChops.multiply(lay.split()[3], m.filter(ImageFilter.GaussianBlur(2 * S)))); im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    for _ in range(rnd.randint(5, 9)):                       # cinders on top
        x, y = cx + rnd.gauss(0, 14), cy + rnd.gauss(0, 11)
        if m.getpixel((int(x * S), int(y * S))) < 200: continue
        s2 = rnd.uniform(1.4, 2.8)
        P = [(x + math.cos(b) * s2 * rnd.uniform(0.7, 1.2), y + math.sin(b) * s2 * rnd.uniform(0.7, 1.2)) for b in [k / 6 * 2 * math.pi for k in range(6)]]
        d.polygon(sc([(px + 0.5, py + 0.7) for px, py in P]), fill=(10, 8, 8, 140))
        d.polygon(sc(P), fill=rnd.choice([(52, 40, 38, 255), (70, 44, 36, 255), (40, 36, 36, 255)]))
    return im


for i, L in enumerate('ABC'):
    save(tears(4340 + i), 'PeleTears', 'PeleTears' + L)
    save(ash(4343 + i), 'AshDrifts', 'AshDrifts' + L)
print('ok')
