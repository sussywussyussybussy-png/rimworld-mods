# Round 525 of the perfect cesspit: the mill's leat, its track and the open ground (PitPlacesD.cs, MillLayout).
#   Watercress A/B/C   clumps of dark round-leaved watercress on the wet leat bed, white flower tips, leat stones
#   SpiltGrain A/B/C   gold drifts of grain in two wheel ruts, a split sack, a hoof pick
#   Cowslips A/B/C     a rosette of crinkled leaves and pale stalks with nodding heads of yellow bells
#   128x128 each, drawn at 4x and brought down.
#   python art_mill525.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




def leaf(d, x, y, r, col, rnd):
    d.ellipse(sc([(x - r - 0.6, y - r * 0.85 - 0.6), (x + r + 0.6, y + r * 0.85 + 0.6)]), fill=OL)
    d.ellipse(sc([(x - r, y - r * 0.85), (x + r, y + r * 0.85)]), fill=col)
    d.ellipse(sc([(x - r * 0.7, y - r * 0.7), (x + r * 0.1, y - r * 0.05)]), fill=lerp(col, (200, 230, 150, 255), 0.4))
    d.line(sc([(x - r * 0.6, y + r * 0.2), (x + r * 0.5, y - r * 0.3)]), fill=lerp(col, (20, 40, 20, 255), 0.5), width=int(0.5 * S))


def watercress(seed):
    rnd = random.Random(seed)
    im = new()
    # the wet bed
    blurred(im, lambda d: d.ellipse(sc([(20, 36), (108, 100)]), fill=(70, 80, 62, 120)), 8)
    d = ImageDraw.Draw(im)
    for k in range(5):                                                                                      # leat stones
        x, y = rnd.uniform(18, 110), rnd.uniform(36, 102)
        r = rnd.uniform(4, 7)
        shadow(im, x, y, r, r * 0.7, 80)
        d = ImageDraw.Draw(im)
        d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=(150, 146, 134, 255), outline=OL)
        d.ellipse(sc([(x - r * 0.6, y - r * 0.55), (x, y - r * 0.1)]), fill=(190, 186, 172, 255))
    for c in range(3 + seed % 2):
        cx, cy = 34 + rnd.uniform(0, 60), 46 + rnd.uniform(0, 44)
        shadow(im, cx, cy, 16, 10, 70)
        d = ImageDraw.Draw(im)
        for k in range(26):
            a = rnd.uniform(0, 6.28); rr = rnd.uniform(0, 13)
            x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.7
            col = rnd.choice([(46, 100, 50, 255), (58, 120, 56, 255), (36, 84, 44, 255), (70, 132, 62, 255)])
            leaf(d, x, y, rnd.uniform(2.6, 4), col, rnd)
        for k in range(5):                                                                                   # the white flower tips
            x, y = cx + rnd.uniform(-9, 9), cy + rnd.uniform(-8, 4)
            for j in range(4):
                fx, fy = x + rnd.uniform(-2, 2), y + rnd.uniform(-2, 2)
                d.ellipse(sc([(fx - 1.1, fy - 1.1), (fx + 1.1, fy + 1.1)]), fill=(250, 250, 244, 255), outline=(120, 130, 110, 255))
    return im


def grain(seed):
    rnd = random.Random(seed)
    im = new()
    d = ImageDraw.Draw(im)
    ang = rnd.uniform(-0.25, 0.25)
    for off in (-14, 14):                                                                                   # the ruts
        p0 = (10, 64 + off + math.tan(ang) * -54); p1 = (118, 64 + off + math.tan(ang) * 54)
        blurred(im, lambda dd, p0=p0, p1=p1: dd.line(sc([p0, p1]), fill=(80, 66, 46, 120), width=int(7 * S)), 1.5)
    d = ImageDraw.Draw(im)
    for off in (-14, 14):
        for k in range(240):
            t = rnd.uniform(0.05, 0.95)
            x = 10 + 108 * t
            y = 64 + off + math.tan(ang) * (x - 64) + rnd.gauss(0, 1.8)
            if rnd.random() < 0.35 + 0.4 * math.sin(t * 9 + seed) ** 2:
                a = rnd.uniform(0, 3.14)
                col = rnd.choice([(226, 186, 96, 255), (210, 164, 72, 255), (240, 206, 120, 255), (186, 140, 60, 255)])
                d.ellipse(sc([(x - 1.2, y - 0.7), (x + 1.2, y + 0.7)]), fill=col)
    # the split sack
    if seed % 3 != 1:
        sx, sy = 30 + rnd.uniform(0, 50), 64 + rnd.uniform(-6, 6)
        shadow(im, sx, sy, 15, 9, 100)
        d = ImageDraw.Draw(im)
        sack = [(sx - 14, sy - 6), (sx - 4, sy - 10), (sx + 10, sy - 8), (sx + 15, sy + 2), (sx + 6, sy + 9), (sx - 10, sy + 8), (sx - 15, sy + 1)]
        d.polygon(sc(sack), fill=(196, 172, 128, 255), outline=OL)
        for k in range(5):
            d.line(sc([(sx - 12 + k * 5, sy - 8), (sx - 10 + k * 5, sy + 7)]), fill=(170, 146, 104, 255), width=int(0.6 * S))
        d.polygon(sc([(sx + 12, sy - 4), (sx + 22, sy - 2), (sx + 24, sy + 6), (sx + 13, sy + 4)]), fill=(226, 190, 104, 255), outline=OL)   # the grain out of the split
    if seed % 3 == 2:                                                                                       # a hoof pick
        hx, hy = 86 + rnd.uniform(-6, 6), 92 + rnd.uniform(-4, 4)
        d.line(sc([(hx - 8, hy + 2), (hx + 6, hy - 3)]), fill=OL, width=int(3.2 * S))
        d.line(sc([(hx - 8, hy + 2), (hx + 6, hy - 3)]), fill=(120, 80, 46, 255), width=int(2 * S))
        d.line(sc([(hx + 6, hy - 3), (hx + 10, hy - 2), (hx + 11, hy + 2)]), fill=(150, 150, 150, 255), width=int(1.3 * S))
    return im


def cowslip(im, x, y, rnd):
    shadow(im, x, y + 3, 9, 4, 70)
    d = ImageDraw.Draw(im)
    for k in range(6):                                                                                       # the rosette
        a = k / 6 * 6.28 + rnd.uniform(-0.2, 0.2)
        L = rnd.uniform(7, 10)
        pts = [(x, y + 2), (x + math.cos(a) * L * 0.5 + math.cos(a + 1.5) * 2.5, y + 2 + math.sin(a) * L * 0.35 + math.sin(a + 1.5) * 1.5),
               (x + math.cos(a) * L, y + 2 + math.sin(a) * L * 0.6), (x + math.cos(a) * L * 0.5 - math.cos(a + 1.5) * 2.5, y + 2 + math.sin(a) * L * 0.35 - math.sin(a + 1.5) * 1.5)]
        d.polygon(sc(pts), fill=rnd.choice([(96, 140, 70, 255), (110, 156, 80, 255)]), outline=OL)
        d.line(sc([(x, y + 2), pts[2]]), fill=(150, 190, 120, 255), width=int(0.5 * S))
    for s in range(rnd.randint(1, 3)):                                                                        # the stalks and their heads
        hx, hy = x + rnd.uniform(-5, 5), y - rnd.uniform(10, 15)
        d.line(sc([(x, y), (hx, hy)]), fill=OL, width=int(1.8 * S))
        d.line(sc([(x, y), (hx, hy)]), fill=(170, 200, 140, 255), width=int(1.0 * S))
        for b in range(5):
            a = math.radians(200 + b * 35)
            bx, by = hx + math.cos(a) * 3.2, hy + math.sin(a) * 2 + 2.5
            d.line(sc([(hx, hy), (bx, by)]), fill=(150, 180, 110, 255), width=int(0.6 * S))
            d.ellipse(sc([(bx - 2.1, by - 1.4), (bx + 2.1, by + 2.4)]), fill=(250, 210, 50, 255), outline=OL)
            d.ellipse(sc([(bx - 0.8, by + 0.6), (bx + 0.8, by + 1.8)]), fill=(240, 140, 40, 255))


def cowslips(seed):
    rnd = random.Random(seed)
    im = new()
    spots = []
    for k in range(60):
        if len(spots) >= 3 + seed % 2: break
        x, y = rnd.uniform(26, 102), rnd.uniform(40, 100)
        if all((x - a) ** 2 + (y - b) ** 2 > 22 ** 2 for a, b in spots): spots.append((x, y))
    spots.sort(key=lambda p: p[1])
    for x, y in spots: cowslip(im, x, y, rnd)
    return im


for i, L in enumerate('ABC'):
    save(watercress(5250 + i), 'Watercress', 'Watercress' + L)
    save(grain(5253 + i), 'SpiltGrain', 'SpiltGrain' + L)
    save(cowslips(5256 + i), 'Cowslips', 'Cowslips' + L)
