# Round 402 of the perfect cesspit: the aurora shelf's frost flowers and beluga rubbings (PitPlacesG.cs, AuroraLayout).
#   FrostFlowers A/B/C     in the dark hollows of abyssal grit, where the coldest water lies still: rosettes of
#                          feathery ice grown up out of the floor, the tips of them holding the curtains' green and rose
#   BelugaRubbings A/B/C   out on the dark silt: gravel the belugas have dragged themselves over to rub their old skin
#                          off, long scrapes through it and the skin left lying in pale curled sheets
#   128x128 each, drawn at 4x and brought down.
#   python art_aurorafrost.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




ABYSS = (41, 46, 61)
SILT = (77, 97, 122)
ICE, ICEL, ICED = (214, 236, 246), (250, 254, 255), (150, 186, 210)
GREEN, ROSE = (120, 255, 170), (255, 150, 200)


def blurred_on(im, fn, r, bg):
    lay = Image.new('RGBA', (W, W), bg + (0,)); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))


def frond(d, x, y, a, l, rng, depth=0):
    # a feather of ice: a spine with little barbs off both sides, and sometimes a smaller feather off it
    ex, ey = x + math.cos(a) * l, y + math.sin(a) * l
    d.line(sc([(x, y), (ex, ey)]), fill=ICE + (240,), width=max(1, int((1.3 - depth * 0.4) * S)))
    n = int(l / 2.2)
    for k in range(1, n):
        t = k / n; bx, by = x + (ex - x) * t, y + (ey - y) * t
        bl = l * 0.28 * (1 - t) + 1.2
        for s in (1, -1):
            ba = a + s * 0.85
            d.line(sc([(bx, by), (bx + math.cos(ba) * bl, by + math.sin(ba) * bl)]), fill=ICEL + (200,), width=max(1, int(0.6 * S)))
    if depth == 0 and l > 9:
        for s in (1, -1):
            if rng.random() < 0.6:
                t = rng.uniform(0.35, 0.6)
                frond(d, x + (ex - x) * t, y + (ey - y) * t, a + s * rng.uniform(0.6, 0.9), l * 0.45, rng, 1)
    return ex, ey


def rosette(im, cx, cy, r, rng):
    blurred_on(im, lambda d: d.ellipse(sc([(cx - r * 0.8, cy - r * 0.7), (cx + r * 0.8, cy + r * 0.7)]), fill=(180, 220, 240, 60)), 3, ABYSS)
    lay = new(); d = ImageDraw.Draw(lay)
    tips = []
    k = rng.randint(6, 9)
    for i in range(k):
        a = 2 * math.pi * i / k + rng.uniform(-0.2, 0.2)
        tips.append(frond(d, cx, cy, a, r * rng.uniform(0.7, 1.0), rng))
    shadow = lay.copy(); shadow = shadow.filter(ImageFilter.GaussianBlur(1.2 * S))
    sa = shadow.split()[3].point(lambda v: int(v * 0.5))
    sh = Image.new('RGBA', (W, W), (12, 14, 22, 0)); sh.putalpha(sa)
    im.alpha_composite(sh, (S * 2, S * 2))
    im.alpha_composite(lay)
    g = new(); gd = ImageDraw.Draw(g)
    for x, y in tips:                                                     # the curtains' colours caught in the tips
        col = GREEN if rng.random() < 0.65 else ROSE
        gd.ellipse(sc([(x - 2.4, y - 2.4), (x + 2.4, y + 2.4)]), fill=col + (220,))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(1.0 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 1.6, cy - 1.6), (cx + 1.6, cy + 1.6)]), fill=ICEL + (255,))


def frost():
    rng = random.Random(402)
    im = new(); rosette(im, 60, 62, 26, rng); rosette(im, 98, 96, 12, rng); rosette(im, 28, 100, 9, rng); save(im, 'FrostFlowers', 'FrostFlowersA')
    im = new()
    for cx, cy, r in [(40, 44, 16), (84, 50, 14), (62, 86, 18), (100, 98, 9), (24, 84, 8)]: rosette(im, cx, cy, r, rng)
    save(im, 'FrostFlowers', 'FrostFlowersB')
    im = new(); rosette(im, 66, 64, 34, rng); save(im, 'FrostFlowers', 'FrostFlowersC')


GRAVEL = [(120, 126, 134), (92, 98, 108), (150, 150, 146), (70, 76, 88)]
SKIN, SKIND = (236, 238, 232), (188, 194, 196)


def gravel_bed(im, cx, cy, rx, ry, rng, scrapes):
    blurred_on(im, lambda d: d.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=(60, 74, 92, 120)), 4, SILT)
    def segd(x, y, x0, y0, x1, y1):
        vx, vy = x1 - x0, y1 - y0; t = max(0, min(1, ((x - x0) * vx + (y - y0) * vy) / (vx * vx + vy * vy)))
        return math.hypot(x - x0 - vx * t, y - y0 - vy * t)
    for (x0, y0, x1, y1) in scrapes:                                       # the scrapes: lanes dragged clear, a ridge of grit each side
        blurred_on(im, lambda d: d.line(sc([(x0, y0), (x1, y1)]), fill=(66, 84, 106, 200), width=int(7 * S)), 1.5, SILT)
    d = ImageDraw.Draw(im)
    for _ in range(int(rx * ry * 0.6)):
        a = rng.uniform(0, 2 * math.pi); rr = math.sqrt(rng.random())
        x, y = cx + math.cos(a) * rx * rr, cy + math.sin(a) * ry * rr
        near = min([segd(x, y, *sg) for sg in scrapes] + [99])
        if near < 3.2: continue
        if near < 5 and rng.random() < 0.3: continue
        s = rng.uniform(1.0, 2.6)
        col = rng.choice(GRAVEL)
        d.ellipse(sc([(x - s, y - s * 0.8), (x + s, y + s * 0.8)]), fill=col + (255,), outline=(40, 44, 54, 255))
        d.ellipse(sc([(x - s * 0.5, y - s * 0.6), (x, y - s * 0.2)]), fill=(200, 204, 206, 180))


def sheet(im, cx, cy, w, h, ang, rng):
    pts = []
    for k in range(18):
        a = 2 * math.pi * k / 18
        rr = 1 + rng.uniform(-0.25, 0.15)
        x, y = math.cos(a) * w * rr, math.sin(a) * h * rr
        pts.append((cx + x * math.cos(ang) - y * math.sin(ang), cy + x * math.sin(ang) + y * math.cos(ang)))
    blurred_on(im, lambda d: d.polygon(sc([(x + 1.5, y + 2) for x, y in pts]), fill=(30, 36, 46, 110)), 1.2, SILT)
    d = ImageDraw.Draw(im)
    d.polygon(sc(pts), fill=SKIN + (175,), outline=SKIND + (220,))
    d.polygon(sc([(cx + (x - cx) * 0.6, cy + (y - cy) * 0.6) for x, y in pts]), fill=(255, 255, 255, 70))
    for k in range(3):                                                     # the curl of an edge
        i = rng.randrange(18)
        x, y = pts[i]
        d.arc(sc([(x - 3, y - 3), (x + 3, y + 3)]), rng.randint(0, 180), rng.randint(200, 360), fill=SKIND + (255,), width=int(1.2 * S))
    for k in range(4):                                                     # faint wrinkles
        t = (k + 1) / 5.0
        x0, y0 = cx - math.cos(ang) * w * 0.7 + math.sin(ang) * h * (t - 0.5) * 1.4, cy - math.sin(ang) * w * 0.7 - math.cos(ang) * h * (t - 0.5) * 1.4
        d.line(sc(spline([(x0, y0), (x0 + math.cos(ang) * w * 0.65 + rng.uniform(-1.5, 1.5), y0 + math.sin(ang) * w * 0.65 + rng.uniform(-1.5, 1.5)), (x0 + math.cos(ang) * w * 1.3, y0 + math.sin(ang) * w * 1.3)], 5)), fill=SKIND + (150,), width=int(0.6 * S))


def rubbings():
    rng = random.Random(4020)
    im = new(); gravel_bed(im, 64, 64, 46, 36, rng, [(26, 52, 100, 72), (30, 76, 96, 92)])
    sheet(im, 54, 60, 16, 8, 0.3, rng); sheet(im, 88, 84, 9, 5, -0.2, rng); save(im, 'BelugaRubbings', 'BelugaRubbingsA')
    im = new(); gravel_bed(im, 60, 66, 40, 40, rng, [(30, 36, 92, 92)])
    sheet(im, 70, 56, 12, 7, 0.8, rng); sheet(im, 44, 82, 10, 6, 0.6, rng); sheet(im, 84, 92, 6, 4, 1.2, rng); save(im, 'BelugaRubbings', 'BelugaRubbingsB')
    im = new(); gravel_bed(im, 64, 66, 50, 30, rng, [(18, 60, 108, 64), (22, 74, 104, 80), (30, 50, 96, 52)])
    sheet(im, 62, 66, 20, 9, 0.05, rng); save(im, 'BelugaRubbings', 'BelugaRubbingsC')


frost()
rubbings()
