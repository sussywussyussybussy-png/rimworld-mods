# Round 504 of the perfect cesspit: the twilight shelf's upper and lowest shelves (PitPlacesG.cs, the end of
# TwilightLayout).
#   PaleUrchins A/B/C    on the upper shelf: a loose herd of pale lilac sea urchins grazing the snow off the slate,
#                        short blunt spines, five-rayed tops, and the cleaner tracks behind them
#   LanternScales A/B/C  on the lowest shelf: a drift of shed lanternfish scales, thin silver flakes, a few with the
#                        little blue lamp still set in them
#   128x128 each, drawn at 4x and brought down.
#   python art_twilight504.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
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




def urchins(seed):
    rng = random.Random(seed)
    im = new()
    n = rng.randint(3, 5)
    spots = []
    for k in range(80):
        if len(spots) >= n: break
        x, y = 64 + rng.uniform(-30, 30), 64 + rng.uniform(-30, 30)
        r = rng.uniform(5.5, 8)
        if all(math.hypot(x - a, y - b) > r + c + 3 for a, b, c in spots): spots.append((x, y, r))
    def tracks(dd):                                                          # the cleaner tracks behind them, darker slate
        for x, y, r in spots:
            a = rng.uniform(0, 6.28)
            pts = [(x, y)]
            for k in range(5):
                a += rng.uniform(-0.6, 0.6)
                pts.append((pts[-1][0] + math.cos(a) * 6, pts[-1][1] + math.sin(a) * 6))
            dd.line(sc(spline(pts, 6)), fill=(60, 64, 76, 70), width=int(r * 1.4 * S), joint='curve')
    blurred(im, tracks, 1.5)
    lay = new(); d = ImageDraw.Draw(lay)
    for x, y, r in spots:
        for k in range(54):                                                  # the spines, all round, lilac to the tips
            a = k * 6.283 / 54 + rng.uniform(-0.04, 0.04)
            L = r * rng.uniform(1.45, 1.8)
            d.line(sc([(x + math.cos(a) * r * 0.5, y + math.sin(a) * r * 0.5), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=OL, width=max(1, int(1.5 * S)))
        for k in range(54):
            a = k * 6.283 / 54 + rng.uniform(-0.04, 0.04)
            L = r * rng.uniform(1.35, 1.7)
            d.line(sc([(x + math.cos(a) * r * 0.5, y + math.sin(a) * r * 0.5), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=rng.choice([(196, 170, 214, 255), (176, 150, 200, 255), (214, 196, 228, 255)]), width=max(1, int(0.8 * S)))
        r *= 0.8
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(196, 182, 206, 255), outline=OL)
        for k in range(5):                                                   # the five rays of the test
            a = k * 6.283 / 5 + rng.uniform(0, 0.3)
            d.line(sc([(x, y), (x + math.cos(a) * r * 0.85, y + math.sin(a) * r * 0.85)]), fill=(150, 132, 170, 255), width=max(1, int(1.0 * S)))
            for j in (0.35, 0.6):
                px, py = x + math.cos(a + 0.3) * r * j, y + math.sin(a + 0.3) * r * j
                d.point((px * S, py * S), fill=(226, 216, 234, 255))
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=(90, 74, 100, 255))
        d.arc(sc([(x - r * 0.8, y - r * 0.8), (x + r * 0.4, y + r * 0.4)]), 190, 280, fill=(240, 234, 246, 200), width=max(1, int(0.9 * S)))
    drop_shadow(im, lay, a=90, dy=1.8, blur=1.4)
    return im


def scales(seed):
    rng = random.Random(seed)
    im = new()
    cx, cy = 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6)
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(rng.randint(26, 38)):
        x, y = cx + rng.gauss(0, 15), cy + rng.gauss(0, 11)
        a = rng.uniform(0, 6.28); r = rng.uniform(2.2, 3.8)
        pts = [(x + math.cos(a + t) * r * (1.0 if abs(t) < 2 else 0.8), y + math.sin(a + t) * r * 0.7) for t in [i * 6.283 / 8 - 3.14 for i in range(8)]]
        col = rng.choice([(206, 214, 224, 255), (184, 196, 210, 255), (224, 230, 236, 255), (168, 180, 198, 255)])
        d.polygon(sc(pts), fill=col, outline=(80, 90, 110, 255))
        d.arc(sc([(x - r * 0.6, y - r * 0.4), (x + r * 0.6, y + r * 0.4)]), math.degrees(a) + 180, math.degrees(a) + 300, fill=(255, 255, 255, 230), width=max(1, int(0.6 * S)))
    im.alpha_composite(lay)
    lamps = new(); ld = ImageDraw.Draw(lamps)
    for k in range(rng.randint(3, 5)):                                        # the little blue lamps still set in a few
        x, y = cx + rng.gauss(0, 12), cy + rng.gauss(0, 9)
        ld.ellipse(sc([(x - 3.2, y - 3.2), (x + 3.2, y + 3.2)]), fill=(90, 170, 255, 110))
    im.alpha_composite(lamps.filter(ImageFilter.GaussianBlur(1.5 * S)))
    dots = new(); dd = ImageDraw.Draw(dots)
    rng2 = random.Random(seed + 99)
    for k in range(rng.randint(3, 5)):
        x, y = cx + rng2.gauss(0, 12), cy + rng2.gauss(0, 9)
        dd.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=(170, 225, 255, 255), outline=(40, 70, 120, 255))
    im.alpha_composite(dots)
    return im


for n, sd in zip('ABC', (5041, 5042, 5043)):
    save(urchins(sd), 'PaleUrchins', 'PaleUrchins' + n)
    save(scales(sd + 10), 'LanternScales', 'LanternScales' + n)
print('ok')
