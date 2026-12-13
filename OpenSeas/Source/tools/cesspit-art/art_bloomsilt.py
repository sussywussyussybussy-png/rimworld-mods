# Round 440 of the perfect cesspit: the jellyfish bloom's open silt (PitPlacesG.cs, the end of BloomLayout).
#   StingerSkeins A/B/C  on the pale silt of the arms, the stinging threads the bloom sheds as it turns: fine lilac and
#                        pink strands drifted together into loose tangled skeins like a dropped hank of silk, beaded here
#                        and there with the little stinging knots
#   SalpChains A/B/C     on the pink silt between the arms, chains of salps come down out of the bloom: clear little
#                        barrels linked end to end, each with its orange gut-spot and ribs of muscle, lying in broken
#                        loops like a glass-bead necklace dropped
#   128x128 each, drawn at 4x and brought down.
#   python art_bloomsilt.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def skein(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-5, 5), 64 + rnd.uniform(-5, 5)
    blurred(im, lambda dd: dd.ellipse(sc([(cx - 34, cy - 22), (cx + 34, cy + 22)]), fill=(230, 180, 220, 40)), 8)
    lay = new(); d = ImageDraw.Draw(lay)
    a0 = rnd.uniform(0, math.pi)
    for k in range(26):                                      # the threads: long loose curves, mostly one way, looping
        pts = []
        x, y = cx + rnd.gauss(0, 10), cy + rnd.gauss(0, 7)
        a = a0 + rnd.gauss(0, 0.5)
        for s in range(rnd.randint(14, 24)):
            a += rnd.gauss(0, 0.35) + (0.35 if k % 5 == 0 else 0)
            x += math.cos(a) * 2.4; y += math.sin(a) * 2.0
            pts.append((x, y))
        col = rnd.choice([(214, 170, 236), (240, 170, 200), (200, 190, 250), (250, 210, 236)])
        d.line(sc(pts), fill=col + (rnd.randint(150, 220),), width=max(1, int(0.75 * S)), joint='curve')
        for s in range(3, len(pts), rnd.randint(8, 12)):           # the stinging knots
            px, py = pts[s]
            d.ellipse(sc([(px - 0.6, py - 0.6), (px + 0.6, py + 0.6)]), fill=(255, 236, 250, 230))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(lay.split()[3].point(lambda v: int(v * 0.35)))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(0.8 * S)), (int(0.5 * S), int(1.0 * S)))
    glow = lay.filter(ImageFilter.GaussianBlur(1.2 * S)); glow.putalpha(glow.split()[3].point(lambda v: int(v * 0.5)))
    im.alpha_composite(glow)
    im.alpha_composite(lay)
    return im


def salp(d, x, y, a, s, rnd):
    ca, sa = math.cos(a), math.sin(a)
    def T(u, v): return (x + ca * u * s - sa * v * s, y + sa * u * s + ca * v * s)
    body = [T(-5, -2.6), T(-2, -3.3), T(2, -3.3), T(5, -2.4), T(5.6, 0), T(5, 2.4), T(2, 3.3), T(-2, 3.3), T(-5, 2.6), T(-5.6, 0)]
    d.polygon(sc(body), fill=(226, 244, 250, 90), outline=(244, 252, 255, 240))
    hi = [T(-3.6, -2.2), T(2.6, -2.6), T(3.2, -1.8), T(-3.2, -1.4)]
    d.polygon(sc(hi), fill=(255, 255, 255, 120))
    for u in (-3, -1, 1, 3): d.line(sc([T(u, -3.0), T(u + 0.6, 3.0)]), fill=(190, 226, 236, 170), width=max(1, int(0.4 * S)))   # muscle bands
    g = T(1.8, 0.4)
    d.ellipse(sc([(g[0] - 1.3 * s, g[1] - 1.3 * s), (g[0] + 1.3 * s, g[1] + 1.3 * s)]), fill=(236, 130, 40, 255))           # the gut spot
    h = T(-2.8, -1.4)
    d.ellipse(sc([(h[0] - 0.5, h[1] - 0.5), (h[0] + 0.5, h[1] + 0.5)]), fill=(255, 255, 255, 230))


def salps(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64, 64
    blurred(im, lambda dd: dd.ellipse(sc([(cx - 36, cy - 26), (cx + 36, cy + 26)]), fill=(250, 200, 200, 26)), 10)
    lay = new(); d = ImageDraw.Draw(lay)
    for ch in range(rnd.randint(2, 3)):                      # a few broken loops of chain
        x, y = cx + rnd.gauss(0, 14), cy + rnd.gauss(0, 10)
        a = rnd.uniform(0, 2 * math.pi); turn = rnd.uniform(0.08, 0.22) * rnd.choice([-1, 1])
        for k in range(rnd.randint(5, 8)):
            if not (16 < x < 112 and 16 < y < 112): break
            salp(d, x, y, a, 1.7, rnd)
            a += turn + rnd.gauss(0, 0.08)
            x += math.cos(a) * 14; y += math.sin(a) * 14
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(lay.split()[3].point(lambda v: int(v * 0.22)))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(1.4 * S)), (int(0.8 * S), int(1.6 * S)))
    im.alpha_composite(lay)
    return im


for i, L in enumerate('ABC'):
    save(skein(4400 + i), 'StingerSkeins', 'StingerSkeins' + L)
    save(salps(4403 + i), 'SalpChains', 'SalpChains' + L)
print('ok')
