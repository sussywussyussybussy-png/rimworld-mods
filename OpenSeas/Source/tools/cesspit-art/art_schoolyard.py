# Round 420 of the perfect cesspit: the drowned school's playground (PitPlaces3.cs, the end of SchoolLayout).
#   Conkers A/B/C     two or three glossy brown horse chestnuts, each with the pale patch on top, threaded on knotted
#                     bootlaces, one split where it was hit
#   PaperDart A/B/C   a paper dart folded from an exercise-book page, ruled lines, pencil sums on the wings and a red
#                     tick, gone soft and grey in the water, its nose still sharp
#   128x128 each, drawn at 4x and brought down.
#   python art_schoolyard.py "<staged Textures>/OpenSeas/Cesspit/Features"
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



INK = (34, 28, 24, 255)


def conker(im, x, y, r, rnd, split=False):
    shadow(im, x, y, r, r * 0.9, 110)
    d = ImageDraw.Draw(im)
    pts = []
    for k in range(24):
        a = k / 24 * 2 * math.pi
        rr = r * (1 + 0.07 * math.sin(a * 3 + rnd.random() * 6))
        pts.append((x + math.cos(a) * rr, y + math.sin(a) * rr * 0.92))
    d.polygon(sc(pts), fill=(120, 56, 30, 255), outline=INK)
    # the grain of the shell: darker streaks swirling round
    for k in range(7):
        a0 = rnd.uniform(0, 2 * math.pi)
        arc = [(x + math.cos(a0 + t * 0.25) * r * (0.35 + 0.08 * k), y + math.sin(a0 + t * 0.25) * r * (0.32 + 0.07 * k)) for t in range(6)]
        d.line(sc(arc), fill=(84, 36, 20, 255), width=max(1, int(0.7 * S)))
    # the pale patch (the hilum) on top, and the gloss
    ha = rnd.uniform(0, 2 * math.pi)
    hx, hy = x + math.cos(ha) * r * 0.35, y + math.sin(ha) * r * 0.35
    d.ellipse(sc([(hx - r * 0.45, hy - r * 0.32), (hx + r * 0.45, hy + r * 0.32)]), fill=(196, 170, 120, 255), outline=(110, 80, 50, 255))
    d.ellipse(sc([(x - r * 0.55, y - r * 0.6), (x - r * 0.15, y - r * 0.3)]), fill=(236, 190, 150, 180))
    d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=(30, 20, 14, 255))      # the hole the lace goes through
    if split:
        d.line(sc([(x - r * 0.2, y - r * 0.9), (x + r * 0.1, y - r * 0.1), (x - r * 0.1, y + r * 0.4), (x + r * 0.15, y + r * 0.9)]), fill=(232, 212, 168, 255), width=int(1.2 * S))
        d.line(sc([(x - r * 0.2, y - r * 0.9), (x + r * 0.1, y - r * 0.1), (x - r * 0.1, y + r * 0.4), (x + r * 0.15, y + r * 0.9)]), fill=INK, width=max(1, int(0.4 * S)))


def lace(d, pts):
    d.line(sc(spline(pts, 8)), fill=INK, width=int(2.0 * S), joint='curve')
    d.line(sc(spline(pts, 8)), fill=(210, 200, 176, 255), width=int(1.0 * S), joint='curve')
    x, y = pts[-1]
    d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=(210, 200, 176, 255), outline=INK)       # the knot at the end


def conkers(seed):
    rnd = random.Random(seed)
    im = new()
    n = 2 + (seed % 2)
    spots = []
    for k in range(n):
        for _ in range(40):
            x, y = rnd.uniform(36, 92), rnd.uniform(36, 92)
            if all((x - a) ** 2 + (y - b) ** 2 > 26 ** 2 for a, b in spots): break
        spots.append((x, y))
    d = ImageDraw.Draw(im)
    for x, y in spots:                                                        # the laces first, wandering off from each
        a = rnd.uniform(0, 2 * math.pi); pts = [(x, y)]
        for _ in range(4):
            a += rnd.uniform(-0.8, 0.8)
            pts.append((min(118, max(10, pts[-1][0] + math.cos(a) * 10)), min(118, max(10, pts[-1][1] + math.sin(a) * 10))))
        lace(d, pts)
    for k, (x, y) in enumerate(spots):
        conker(im, x, y, rnd.uniform(11, 13), rnd, split=(k == 0 and seed % 3 != 1))
    return im


def dart(seed):
    rnd = random.Random(seed)
    im = new()
    a = rnd.uniform(0, 2 * math.pi)
    ca, sa = math.cos(a), math.sin(a)
    R = lambda px, py: (64 + px * ca - py * sa, 64 + px * sa + py * ca)
    paper, fold = (204, 204, 194), (170, 170, 160)
    L, Wg = 58, 38
    nose = R(L / 2, 0)
    lw = [nose, R(-L / 2, -Wg / 2), R(-L / 2 + 4, -2), R(-L / 2 + 2, 0)]
    rw = [nose, R(-L / 2, Wg / 2), R(-L / 2 + 4, 2), R(-L / 2 + 2, 0)]
    blurred(im, lambda dd: dd.polygon(sc([(x + 2, y + 3) for x, y in lw + rw[::-1]]), fill=(30, 26, 18, 100)), 2)
    d = ImageDraw.Draw(im)
    for w, sh in ((lw, paper), (rw, lerp(paper, (150, 150, 140), 0.25))):
        d.polygon(sc(w), fill=sh + (255,), outline=INK)
    # the ruled lines of the page running across the wings, a margin line in red
    for k in range(-5, 6):
        y = k * 2.6
        if abs(y) < 2.5: continue
        x0 = -L / 2 + 3; x1 = L / 2 - abs(y) * (L / Wg) - 1
        if x1 <= x0: continue
        d.line(sc([R(x0, y), R(x1, y)]), fill=(140, 160, 190, 200), width=max(1, int(0.4 * S)))
    d.line(sc([R(-L / 2 + 8, -Wg / 2 + 3), R(-L / 2 + 8, Wg / 2 - 3)]), fill=(200, 110, 110, 200), width=max(1, int(0.5 * S)))
    # pencil sums and a red tick
    for k in range(3):
        y = -Wg / 2 + 5 + k * 2.6
        for j in range(4):
            x = -L / 2 + 10 + j * 3.2
            if x > L / 2 - abs(y) * (L / Wg) - 4: break
            d.line(sc([R(x, y - 0.6), R(x + 1.6, y + 0.4)]), fill=(80, 80, 86, 230), width=max(1, int(0.5 * S)))
    tx, ty = -L / 2 + 14, Wg / 2 - 7
    d.line(sc([R(tx, ty), R(tx + 2, ty + 2), R(tx + 6, ty - 3)]), fill=(200, 40, 40, 255), width=int(0.9 * S))
    # the centre fold, raised: a darker keel along the middle
    d.polygon(sc([nose, R(-L / 2 + 2, -1.6), R(-L / 2 + 2, 1.6)]), fill=fold + (255,), outline=INK)
    return im


for i, Lt in enumerate('ABC'):
    save(conkers(4200 + i), 'Conkers', 'Conkers' + Lt)
    save(dart(4203 + i), 'PaperDart', 'PaperDart' + Lt)
print('ok')
