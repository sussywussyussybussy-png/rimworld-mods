# Round 493 of the perfect cesspit: the reef (PitPlacesG.cs, the end of ReefLayout).
#   BlackCoralWhips A/B/C   out over the drop-off: single bare stems as tall as a diver, pale yellow-green, curling over
#                           at the tip like a crook, all leaning one way, a dark holdfast at the foot
#   GiantClams A/B/C        round the hole: heavy fluted white shells sat in the sand, open, the mantle between the lips
#                           blue and green and gold in swirls, spotted with little clear windows
#   CushionStars A/B/C      in the lagoon's gaps: fat five-cornered starfish, orange and red, knobbed cream on top, and
#                           pale star prints in the sand where others have lain
#   128x128 each, drawn at 4x and brought down.
#   python art_reef493.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def drop(lay, im, a=70):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(1.2 * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(1 * S), int(1.5 * S))
    im.alpha_composite(sh); im.alpha_composite(lay)


def wob(cx, cy, rx, ry, rng, n=28, w=0.12, rot=0.0):
    pts = []
    for i in range(n):
        a = i * 6.283 / n
        k = 1 + rng.uniform(-w, w)
        x, y = math.cos(a) * rx * k, math.sin(a) * ry * k
        pts.append((cx + x * math.cos(rot) - y * math.sin(rot), cy + x * math.sin(rot) + y * math.cos(rot)))
    return pts


def rotp(pts, cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + (x - cx) * ca - (y - cy) * sa, cy + (x - cx) * sa + (y - cy) * ca) for x, y in pts]




def darker(c, k): return tuple(max(0, v - k) for v in c[:3]) + (255,)


def whips(seed):
    rng = random.Random(seed)
    im = new()
    lean = rng.uniform(-0.5, 0.5)
    for k in range(rng.randint(4, 6)):
        bx, by = rng.uniform(30, 98), rng.uniform(70, 108)
        h = rng.uniform(46, 70)
        tipx = bx + math.sin(lean) * h * 0.6 + rng.uniform(-6, 6)
        pts = spline([(bx, by), (bx + (tipx - bx) * 0.3, by - h * 0.45), (tipx, by - h * 0.85), (tipx + 7 * (1 if lean >= 0 else -1), by - h), (tipx + 9 * (1 if lean >= 0 else -1), by - h + 8)], 10)
        lay = new(); d = ImageDraw.Draw(lay)
        d.ellipse(sc([(bx - 4, by - 2.5), (bx + 4, by + 2.5)]), fill=(26, 22, 20, 255))                  # the holdfast
        d.line(sc(pts), fill=OL, width=int(5.4 * S), joint='curve')
        d.line(sc(pts), fill=(186, 196, 110, 255), width=int(3.6 * S), joint='curve')
        d.line(sc([(x - 0.5, y) for x, y in pts]), fill=(226, 232, 160, 255), width=int(0.9 * S), joint='curve')
        for j in range(4, len(pts) - 4, 3):                                                             # polyps, little pale dots
            x, y = pts[j]
            x += rng.uniform(-1, 1)
            d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(240, 240, 200, 255))
        drop(lay, im, 80)
    return im


def clams(seed):
    rng = random.Random(seed)
    im = new()
    spots = []
    for k in range(rng.randint(1, 3)):
        for t in range(30):
            cx, cy = rng.uniform(34, 94), rng.uniform(34, 94)
            if all((cx - a) ** 2 + (cy - b) ** 2 > 44 ** 2 for a, b in spots): break
        spots.append((cx, cy))
        a = rng.uniform(0, 6.283); L, Wd = rng.uniform(23, 29), rng.uniform(13, 16)
        lay = new(); d = ImageDraw.Draw(lay)
        # the shell: scalloped, fluted
        outer = []
        for i in range(60):
            t = i / 60 * 6.283
            r = 1 + 0.08 * abs(math.sin(t * 5))
            outer.append((cx + math.cos(t) * L * r, cy + math.sin(t) * Wd * r))
        outer = rotp(outer, cx, cy, a)
        d.polygon(sc(outer), fill=(226, 222, 206, 255), outline=OL)
        for i in range(10):                                                                             # the flutes
            t = (i + 0.5) / 10 * 3.1416
            p0 = rotp([(cx + math.cos(t) * L * 0.3, cy - Wd * 0.1)], cx, cy, a)[0]
            p1 = rotp([(cx + math.cos(t) * L * 1.04, cy - math.sin(t) * Wd * 1.04)], cx, cy, a)[0]
            p2 = rotp([(cx + math.cos(t) * L * 1.04, cy + math.sin(t) * Wd * 1.04)], cx, cy, a)[0]
            d.line(sc([p0, p1]), fill=(176, 170, 150, 255), width=int(0.8 * S)); d.line(sc([p0, p2]), fill=(176, 170, 150, 255), width=int(0.8 * S))
        # the mantle, between the lips
        mant = []
        for i in range(40):
            t = i / 40 * 6.283
            mant.append((cx + math.cos(t) * L * 0.86, cy + math.sin(t) * Wd * 0.42 * (1 + 0.15 * math.sin(t * 7))))
        mant = rotp(mant, cx, cy, a)
        g = new(); gd = ImageDraw.Draw(g)
        gd.polygon(sc(mant), fill=(40, 110, 170, 255))
        for i in range(6):
            x0 = cx - L + i * L / 3
            sw = rotp(spline([(x0, cy - Wd * 0.5), (x0 + 3, cy), (x0 - 2, cy + Wd * 0.5)], 6), cx, cy, a)
            gd.line(sc(sw), fill=[(60, 190, 140, 255), (230, 196, 70, 255), (90, 150, 230, 255)][i % 3], width=int(2.2 * S))
        mk = Image.new('L', (W, W), 0); ImageDraw.Draw(mk).polygon(sc(mant), fill=255)
        g.putalpha(ImageChops.multiply(g.split()[3], mk))
        lay.alpha_composite(g)
        d = ImageDraw.Draw(lay)
        d.line(sc(mant + [mant[0]]), fill=OL, width=int(0.9 * S))
        for i in range(rng.randint(5, 9)):                                                              # the clear windows
            t = rng.uniform(0, 6.283); rr = rng.uniform(0.2, 0.7)
            x, y = rotp([(cx + math.cos(t) * L * 0.8 * rr, cy + math.sin(t) * Wd * 0.3 * rr)], cx, cy, a)[0]
            d.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=(200, 240, 240, 255))
        drop(lay, im, 90)
    return im


def star_pts(cx, cy, r, inner, a):
    pts = []
    for i in range(50):
        t = i / 50 * 6.283
        k = inner + (1 - inner) * (0.5 + 0.5 * math.cos(5 * t)) ** 1.6
        pts.append((cx + math.cos(t + a) * r * k, cy + math.sin(t + a) * r * k))
    return pts


def stars(seed):
    rng = random.Random(seed)
    im = new()
    for k in range(rng.randint(2, 3)):                                                                  # prints in the sand
        cx, cy, r = rng.uniform(26, 102), rng.uniform(26, 102), rng.uniform(9, 13)
        blurred(im, lambda d: d.polygon(sc(star_pts(cx, cy, r, 0.72, rng.uniform(0, 1.3))), fill=(248, 240, 220, 110)), 1.2)
    spots = []
    for k in range(rng.randint(2, 4)):
        for t in range(30):
            cx, cy = rng.uniform(26, 102), rng.uniform(26, 102)
            if all((cx - a) ** 2 + (cy - b) ** 2 > 26 ** 2 for a, b in spots): break
        spots.append((cx, cy))
        r = rng.uniform(10, 14); a = rng.uniform(0, 1.3)
        col = rng.choice([(232, 112, 40, 255), (214, 70, 46, 255), (240, 150, 50, 255)])
        lay = new(); d = ImageDraw.Draw(lay)
        body = star_pts(cx, cy, r, 0.74, a)
        d.polygon(sc(body), fill=col, outline=OL)
        g = new(); gd = ImageDraw.Draw(g)
        gd.polygon(sc(star_pts(cx - 1.5, cy - 1.5, r * 0.6, 0.7, a)), fill=lerp(col, (255, 220, 160, 255), 0.35))
        lay.alpha_composite(g.filter(ImageFilter.GaussianBlur(2 * S)))
        d = ImageDraw.Draw(lay)
        for i in range(5):                                                                              # the ridges to the arm tips
            t = a + i * 6.283 / 5
            d.line(sc([(cx, cy), (cx + math.cos(t) * r * 0.85, cy + math.sin(t) * r * 0.85)]), fill=darker(col, 50), width=int(0.9 * S))
        for i in range(rng.randint(14, 22)):                                                            # the cream knobs
            t, rr = rng.uniform(0, 6.283), rng.uniform(0, 0.75)
            x, y = cx + math.cos(t) * r * rr, cy + math.sin(t) * r * rr
            d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(250, 236, 200, 255))
        drop(lay, im, 80)
    return im


for i, n in enumerate('ABC'):
    save(whips(4930 + i), 'BlackCoralWhips', 'BlackCoralWhips' + n)
    save(clams(4940 + i), 'GiantClams', 'GiantClams' + n)
    save(stars(4950 + i), 'CushionStars', 'CushionStars' + n)
print('ok')
