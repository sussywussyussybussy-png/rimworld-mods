# Round 441 of the perfect cesspit: the drowned weather station's headland (PitPlacesC.cs, the end of WeatherLayout).
#   FairyRings A/B/C   on the headland turf, a fairy ring: a circle of darker, lusher grass where the fungus under it
#                      feeds it, a paler starved band just inside, and the tan toadstools of the fairy ring champignon
#                      standing round it
#   BlownCharts A/B/C  on the rough ground, the station's weather charts blown out of the office: a sheet or two of
#                      printed chart, isobars and fronts and the coast, crumpled and weighted down by a stone
#   128x128 each, drawn at 4x and brought down.
#   python art_weatherheadland.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def toadstool(d, x, y, r, rnd):
    d.ellipse(sc([(x - r * 0.9 + 0.6, y - r * 0.7 + 1.2), (x + r * 0.9 + 0.6, y + r * 0.7 + 1.2)]), fill=(20, 30, 10, 110))
    d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=(206, 168, 116, 255), outline=(130, 96, 56, 255))
    d.ellipse(sc([(x - r * 0.35, y - r * 0.3), (x + r * 0.35, y + r * 0.3)]), fill=(176, 128, 76, 255))    # the boss
    d.ellipse(sc([(x - r * 0.7, y - r * 0.6), (x - r * 0.2, y - r * 0.2)]), fill=(240, 214, 170, 200))


def fairyring(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-4, 4), 64 + rnd.uniform(-4, 4)
    R = rnd.uniform(30, 38)
    def ring(dd, r0, r1, col):
        pts_o = [(cx + math.cos(t) * r1 * (1 + 0.035 * math.sin(t * 3 + seed) + 0.02 * math.sin(t * 7 + seed * 2)), cy + math.sin(t) * r1 * (1 + 0.035 * math.sin(t * 3 + seed) + 0.02 * math.sin(t * 7 + seed * 2))) for t in [k * math.pi / 60 for k in range(121)]]
        pts_i = [(cx + math.cos(t) * r0 * (1 + 0.035 * math.sin(t * 3 + seed) + 0.02 * math.sin(t * 7 + seed * 2)), cy + math.sin(t) * r0 * (1 + 0.035 * math.sin(t * 3 + seed) + 0.02 * math.sin(t * 7 + seed * 2))) for t in [k * math.pi / 60 for k in range(121)]]
        dd.polygon(sc(pts_o + pts_i[::-1]), fill=col)
    blurred(im, lambda dd: ring(dd, R - 14, R - 6, (196, 196, 120, 90)), 2.5)        # the starved band inside, paler
    blurred(im, lambda dd: ring(dd, R - 5, R + 6, (30, 76, 24, 170)), 2.5)           # the lush dark ring
    lay = new(); d = ImageDraw.Draw(lay)
    for _ in range(240):                                                            # the long grass blades in the ring
        t = rnd.uniform(0, 2 * math.pi); r = R + rnd.gauss(0, 3.2)
        x, y = cx + math.cos(t) * r, cy + math.sin(t) * r
        a = rnd.uniform(0, 2 * math.pi); L = rnd.uniform(2, 4)
        d.line(sc([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=rnd.choice([(48, 104, 36, 220), (70, 130, 50, 220), (36, 84, 28, 220)]), width=max(1, int(0.6 * S)))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    stools = []
    for _ in range(rnd.randint(14, 22)):
        t = rnd.uniform(0, 2 * math.pi); r = R + rnd.gauss(0, 2.2)
        stools.append((cy + math.sin(t) * r, cx + math.cos(t) * r, rnd.uniform(2.2, 3.6)))
    for y, x, r in sorted(stools): toadstool(d, x, y, r, rnd)
    return im


def chartsheet(im, cx, cy, a, rnd):
    w, h = 30, 22
    ca, sa = math.cos(a), math.sin(a)
    def T(u, v): return (cx + ca * u - sa * v, cy + sa * u + ca * v)
    lay = new(); d = ImageDraw.Draw(lay)
    corners = [T(-w, -h), T(w * 0.2, -h - 1.5), T(w, -h + 1), T(w + 1, h * 0.1), T(w - 1, h), T(-w * 0.3, h + 1.5), T(-w, h)]
    d.polygon(sc(corners), fill=(238, 232, 212, 255), outline=(170, 160, 136, 255))
    paper = lay.split()[3].filter(ImageFilter.MinFilter(5))
    ink = new(); base = d; d = ImageDraw.Draw(ink)
    for k, (u0, v0) in enumerate([(-w * 0.3, -h), (w * 0.4, -h)]):              # crumple creases
        d.line(sc([T(u0, v0), T(u0 + 6, h)]), fill=(200, 192, 170, 255), width=max(1, int(0.6 * S)))
    coast = [T(-w + 4 + k * 3.2, 8 + 6 * math.sin(k * 0.9 + a * 3)) for k in range(18)]   # the coast
    d.line(sc(coast), fill=(120, 140, 110, 255), width=max(1, int(0.8 * S)))
    lx, ly = rnd.uniform(-10, 4), rnd.uniform(-10, -2)
    for k in range(4):                                                              # the isobars round a low
        r = 5 + k * 5
        pts = [T(lx + math.cos(t) * r * 1.3, ly + math.sin(t) * r) for t in [i * math.pi / 20 for i in range(41)]]
        pts = [p for p in pts if True]
        d.line(sc(pts), fill=(90, 90, 110, 200), width=max(1, int(0.5 * S)))
    d.text(sc([T(lx - 1.5, ly - 3)])[0], "L", fill=(180, 40, 40, 255))
    front = [T(-w + 6 + k * 3, -h + 6 + k * 1.8) for k in range(14)]                # a cold front with its teeth
    d.line(sc(front), fill=(40, 70, 170, 255), width=max(1, int(0.9 * S)))
    for k in range(1, 13, 3):
        p0 = front[k]; p1 = front[k + 1]
        nx, ny = -(p1[1] - p0[1]), (p1[0] - p0[0]); L = math.hypot(nx, ny) or 1
        d.polygon(sc([p0, p1, ((p0[0] + p1[0]) / 2 + nx / L * 2.2, (p0[1] + p1[1]) / 2 + ny / L * 2.2)]), fill=(40, 70, 170, 255))
    ink.putalpha(ImageChops.multiply(ink.split()[3], paper))
    lay.alpha_composite(ink)
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(lay.split()[3].point(lambda v: int(v * 0.45)))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(1.2 * S)), (int(1.0 * S), int(1.6 * S)))
    im.alpha_composite(lay)
    return T


def stone(im, x, y, r, rnd):
    pts = [(x + math.cos(t) * r * rnd.uniform(0.85, 1.1), y + math.sin(t) * r * 0.75 * rnd.uniform(0.85, 1.1)) for t in [k * math.pi / 6 for k in range(12)]]
    blurred(im, lambda dd: dd.polygon(sc([(px + 1.2, py + 2) for px, py in pts]), fill=(0, 0, 0, 120)), 1.5)
    d = ImageDraw.Draw(im)
    d.polygon(sc(pts), fill=(128, 124, 118, 255), outline=(80, 78, 74, 255))
    d.ellipse(sc([(x - r * 0.6, y - r * 0.55), (x, y - r * 0.1)]), fill=(170, 166, 160, 255))


def charts(seed):
    rnd = random.Random(seed)
    im = new()
    n = rnd.choice([1, 2, 2])
    for k in range(n):
        T = chartsheet(im, 64 + rnd.uniform(-12, 12) + (k - 0.5) * 14 * (n - 1), 64 + rnd.uniform(-10, 10), rnd.uniform(-0.6, 0.6), rnd)
    sx, sy = T(rnd.uniform(-18, 18), rnd.uniform(-10, 10))
    stone(im, sx, sy, rnd.uniform(6, 8), rnd)
    return im


for i, L in enumerate('ABC'):
    save(fairyring(4410 + i), 'FairyRings', 'FairyRings' + L)
    save(charts(4413 + i), 'BlownCharts', 'BlownCharts' + L)
print('ok')
