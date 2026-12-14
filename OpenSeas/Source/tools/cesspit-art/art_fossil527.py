# Round 527 of the perfect cesspit: the fossil bed's dig grid and trace fossils (PitPlacesH.cs, FossilLayout).
#   DigGrid A/B/C        a square of white string on iron pegs, the stone inside picked down and brushed, a numbered
#                        card under a pebble, and the diggers' things: a pointing trowel, a soft brush, a sieve
#   TraceFossils A/B/C   raised in the bedding plane: a trackway of little paired prints wandering across, the looping
#                        tunnels of worms; one trackway ends at a scuffed hollow
#   128x128 each, drawn at 4x and brought down.
#   python art_fossil527.py "<staged Textures>/OpenSeas/Cesspit/Features"
#   python art_hollow526.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




STR, PEG, WOOD, STEEL = (246, 244, 236, 255), (70, 66, 64, 255), (150, 104, 60, 255), (170, 176, 184, 255)


def trowel(d, x, y, a):
    ca, sa = math.cos(a), math.sin(a)
    def r(px, py): return (x + px * ca - py * sa, y + px * sa + py * ca)
    d.polygon(sc([r(0, 0), r(12, -5), r(22, 0), r(12, 5)]), fill=STEEL, outline=OL)
    d.line(sc([r(0, 0), r(-6, 0)]), fill=OL, width=int(1.4 * S))
    d.line(sc([r(-6, 0), r(-16, 0)]), fill=OL, width=int(4.2 * S))
    d.line(sc([r(-6, 0), r(-16, 0)]), fill=WOOD, width=int(3 * S))
    d.line(sc([r(4, -1), r(16, -3)]), fill=(220, 226, 232, 255), width=int(0.8 * S))


def brush(d, x, y, a):
    ca, sa = math.cos(a), math.sin(a)
    def r(px, py): return (x + px * ca - py * sa, y + px * sa + py * ca)
    d.line(sc([r(-14, 0), r(2, 0)]), fill=OL, width=int(4 * S))
    d.line(sc([r(-14, 0), r(2, 0)]), fill=(186, 60, 40, 255), width=int(2.8 * S))
    d.polygon(sc([r(2, -3), r(12, -4.5), r(12, 4.5), r(2, 3)]), fill=(70, 50, 34, 255), outline=OL)
    for k in range(4): d.line(sc([r(4, -2.5 + k * 1.6), r(12, -3.5 + k * 2.2)]), fill=(120, 92, 60, 255), width=int(0.5 * S))


def sieve(im, x, y, r):
    shadow(im, x, y, r, r * 0.8, 90)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=(170, 130, 86, 255), outline=OL, width=int(1 * S))
    d.ellipse(sc([(x - r + 2.5, y - r * 0.8 + 2.2), (x + r - 2.5, y + r * 0.8 - 2.2)]), fill=(120, 112, 100, 255))
    for k in range(-int(r), int(r), 2):
        d.line(sc([(x + k, y - r * 0.6), (x + k, y + r * 0.6)]), fill=(80, 76, 70, 255), width=int(0.4 * S))
        d.line(sc([(x - r * 0.75, y + k * 0.7), (x + r * 0.75, y + k * 0.7)]), fill=(80, 76, 70, 255), width=int(0.4 * S))
    rnd = random.Random(int(x * 7 + y))
    for k in range(10):
        gx, gy = x + rnd.uniform(-r * 0.5, r * 0.5), y + rnd.uniform(-r * 0.35, r * 0.35)
        d.ellipse(sc([(gx - 0.9, gy - 0.7), (gx + 0.9, gy + 0.7)]), fill=(214, 200, 170, 255))


def grid(seed):
    rnd = random.Random(seed)
    im = new()
    x0, y0, x1, y1 = 24 + rnd.uniform(-3, 3), 22 + rnd.uniform(-3, 3), 100 + rnd.uniform(-3, 3), 98 + rnd.uniform(-3, 3)
    blurred_on(im, lambda d: d.rectangle(sc([(x0 + 2, y0 + 2), (x1 - 2, y1 - 2)]), fill=(150, 138, 112, 120)), 1.2, (150, 138, 112))   # picked down
    d = ImageDraw.Draw(im)
    for k in range(26):                                                                                     # brush strokes
        x, y = rnd.uniform(x0 + 6, x1 - 10), rnd.uniform(y0 + 6, y1 - 6)
        d.line(sc([(x, y), (x + rnd.uniform(5, 10), y + rnd.uniform(-1, 1))]), fill=(214, 204, 178, 120), width=int(0.8 * S))
    if seed % 3 == 1:                                                                                       # a bone half-cleared
        bx, by = (x0 + x1) / 2 + rnd.uniform(-8, 8), (y0 + y1) / 2 + rnd.uniform(-8, 8)
        d.line(sc([(bx - 16, by + 4), (bx + 14, by - 4)]), fill=OL, width=int(6.6 * S))
        d.line(sc([(bx - 16, by + 4), (bx + 14, by - 4)]), fill=(236, 226, 200, 255), width=int(5 * S))
        for ex, ey in ((bx - 16, by + 4), (bx + 14, by - 4)):
            d.ellipse(sc([(ex - 4.4, ey - 4.4), (ex + 4.4, ey + 4.4)]), fill=(236, 226, 200, 255), outline=OL)
    for (a, b) in (((x0, y0), (x1, y0)), ((x1, y0), (x1, y1)), ((x1, y1), (x0, y1)), ((x0, y1), (x0, y0))):     # the string
        d.line(sc([a, b]), fill=(90, 84, 76, 120), width=int(1.4 * S))
        d.line(sc([(a[0], a[1] - 0.6), (b[0], b[1] - 0.6)]), fill=STR, width=int(0.9 * S))
    for (x, y) in ((x0, y0), (x1, y0), (x1, y1), (x0, y1)):                                                  # the pegs
        d.ellipse(sc([(x - 2.4, y - 2.4), (x + 2.4, y + 2.4)]), fill=PEG, outline=OL)
        d.ellipse(sc([(x - 1, y - 1.4), (x + 0.4, y)]), fill=(150, 146, 140, 255))
    cx, cy = x0 + 10 + rnd.uniform(0, 8), y1 - 14                                                           # the numbered card under a pebble
    d.rectangle(sc([(cx - 7, cy - 5), (cx + 7, cy + 5)]), fill=(250, 248, 240, 255), outline=OL)
    d.line(sc([(cx - 5, cy - 2), (cx + 4, cy - 2)]), fill=(40, 40, 60, 255), width=int(0.8 * S))
    d.line(sc([(cx - 5, cy + 1), (cx + 1, cy + 1)]), fill=(40, 40, 60, 255), width=int(0.8 * S))
    d.ellipse(sc([(cx + 3, cy + 1), (cx + 9, cy + 6)]), fill=(120, 116, 108, 255), outline=OL)
    if seed % 3 != 2: trowel(d, x1 + 6, y0 + 20 + rnd.uniform(-4, 4), rnd.uniform(1.2, 2.0))
    if seed % 3 != 0: brush(d, x0 + 30 + rnd.uniform(-6, 6), y0 + 14, rnd.uniform(-0.3, 0.3))
    if seed % 3 == 2: sieve(im, x1 - 4, y1 + 4, 13)
    return im


def ridge(im, pts, w, rnd):
    blurred_on(im, lambda d: d.line(sc([(x + 1.2, y + 1.6) for x, y in pts]), fill=(120, 110, 90, 150), width=int((w + 1) * S)), 0.8, (120, 110, 90))
    lay = new(); ld = ImageDraw.Draw(lay)
    ld.line(sc(pts), fill=(216, 206, 178, 255), width=int(w * S))
    ld.line(sc([(x - 0.6, y - 0.8) for x, y in pts]), fill=(236, 230, 210, 255), width=int(w * 0.35 * S))
    im.alpha_composite(lay)


def prints(im, pts, rnd):
    d = ImageDraw.Draw(im)
    for k in range(1, len(pts) - 1):
        x0, y0 = pts[k - 1]; x1, y1 = pts[k + 1]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        x, y = pts[k]
        for s in (-1, 1):
            px, py = x + nx * s * 3.2, y + ny * s * 3.2
            d.ellipse(sc([(px - 1.5, py - 1.1), (px + 1.5, py + 1.1)]), fill=(130, 120, 98, 220))
            d.ellipse(sc([(px - 1.0, py - 0.9), (px + 0.6, py + 0.3)]), fill=(232, 226, 204, 200))


def traces(seed):
    rnd = random.Random(seed)
    im = new()
    for k in range(2 + seed % 2):                                                                          # worm burrows, looping
        x, y = rnd.uniform(24, 104), rnd.uniform(24, 104)
        a = rnd.uniform(0, 6.28)
        pts = []
        for j in range(16):
            a += rnd.uniform(-0.7, 0.7)
            x = min(118, max(10, x + math.cos(a) * 4)); y = min(118, max(10, y + math.sin(a) * 4))
            pts.append((x, y))
        ridge(im, spline(pts, 4), 3.0, rnd)
    # the trackway, wandering across
    y0 = rnd.uniform(40, 88)
    pts = [(8 + t * 7, y0 + 10 * math.sin(t * 0.5 + seed) + rnd.uniform(-1, 1)) for t in range(16)]
    if seed % 3 == 2:
        pts = pts[:9]
        hx, hy = pts[-1]
        blurred_on(im, lambda d: d.ellipse(sc([(hx - 4, hy - 9), (hx + 14, hy + 9)]), fill=(150, 138, 112, 170)), 1.6, (150, 138, 112))   # the scuffed hollow
        d = ImageDraw.Draw(im)
        for k in range(8):
            a = rnd.uniform(0, 6.28)
            d.line(sc([(hx + 5 + math.cos(a) * 3, hy + math.sin(a) * 3), (hx + 5 + math.cos(a) * 9, hy + math.sin(a) * 7)]), fill=(130, 120, 98, 200), width=int(0.8 * S))
    prints(im, pts[::1], rnd)
    return im


for i, L in enumerate('ABC'):
    save(grid(5270 + i), 'DigGrid', 'DigGrid' + L)
    save(traces(5273 + i), 'TraceFossils', 'TraceFossils' + L)
print('ok')
