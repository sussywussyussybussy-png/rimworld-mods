# Round 538 (14 Dec): the drowned sky's fish rain, sky lanterns and meteorites (PitPlacesH.cs, DrownedSkyLayout).
#   python art_drownedsky538.py <OpenSeas Textures>/Cesspit/Features
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (26, 24, 20, 255)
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



def drop_shadow(im, lay, a=80, dx=1, dy=1.5, blur=1.2):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(blur * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(dx * S), int(dy * S))
    im.alpha_composite(sh); im.alpha_composite(lay)




def enlarge(im, f):
    w = int(W * f); big = im.resize((w, w), Image.LANCZOS)
    out = new(); o = (W - w) // 2
    out.alpha_composite(big.crop((-o, -o, -o + W, -o + W)) if o < 0 else big, (0, 0) if o < 0 else (o, o))
    return out




def rot(pts, cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + x * ca - y * sa, cy + x * sa + y * ca) for x, y in pts]


def wob(cx, cy, rx, ry, rnd, n=28, amp=0.12):
    ph = [rnd.uniform(0, 6.3) for _ in range(3)]
    out = []
    for i in range(n):
        a = 2 * math.pi * i / n
        k = 1 + amp * (math.sin(2 * a + ph[0]) * 0.5 + math.sin(3 * a + ph[1]) * 0.3 + math.sin(5 * a + ph[2]) * 0.2)
        out.append((cx + math.cos(a) * rx * k, cy + math.sin(a) * ry * k))
    return out


def a_fish(d, rnd, x, y, L, a):
    # a little silver fish lying on its side: body, forked tail, a dark back, an eye
    h = L * 0.28
    body = [(-L * 0.5 + L * t, (h if s > 0 else -h) * math.sin(math.pi * min(1, t * 1.1)) ** 0.8 * s) for s in (1,) for t in [i / 10 for i in range(11)]]
    under = [(-L * 0.5 + L * t, -h * math.sin(math.pi * min(1, t * 1.1)) ** 0.8) for t in [i / 10 for i in range(10, -1, -1)]]
    tail = [(-L * 0.45, 0), (-L * 0.75, -h * 0.9), (-L * 0.62, 0), (-L * 0.75, h * 0.9)]
    silver = rnd.choice([(196, 204, 210, 255), (184, 196, 204, 255), (206, 210, 204, 255)])
    d.polygon(sc(rot(tail, x, y, a)), fill=lerp(silver, (90, 104, 120, 255), 0.4), outline=OL)
    d.polygon(sc(rot(body + under, x, y, a)), fill=silver, outline=OL)
    back = [(-L * 0.45 + L * 0.9 * t, -h * 0.75 * math.sin(math.pi * t)) for t in [i / 8 for i in range(9)]]
    d.line(sc(rot(back, x, y, a)), fill=(80, 100, 122, 255), width=int(1.4 * S))
    stripe = [(-L * 0.4, 0.5), (L * 0.35, 0.2)]
    d.line(sc(rot(stripe, x, y, a)), fill=(240, 246, 250, 230), width=max(1, int(0.7 * S)))
    ex, ey = rot([(L * 0.33, -h * 0.15)], x, y, a)[0]
    d.ellipse(sc([(ex - 1.3, ey - 1.3), (ex + 1.3, ey + 1.3)]), fill=(20, 20, 24, 255))


def fishrain(seed):
    rnd = random.Random(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    blurred(im, lambda dd: dd.ellipse(sc([(cx - 44, cy - 30), (cx + 44, cy + 30)]), fill=(120, 140, 150, 40)), 6)   # the wet where they fell
    n = rnd.randint(14, 20)
    spots = []
    for i in range(n * 6):
        if len(spots) >= n: break
        r = 40 * math.sqrt(rnd.random()); t = rnd.uniform(0, 2 * math.pi)
        x, y = cx + math.cos(t) * r, cy + math.sin(t) * r * 0.75
        if all((x - a) ** 2 + (y - b) ** 2 > 90 for a, b in spots): spots.append((x, y))
    for x, y in spots: a_fish(d, rnd, x, y, rnd.uniform(13, 19), rnd.uniform(0, 2 * math.pi))
    drop_shadow(im, lay, 70, 0.8, 1.2, 0.8)
    return im


def a_lantern(lay, rnd, x, y, a, col):
    # a paper lantern lying on its side, crumpled: its mouth with the wire hoop and the wax cup towards the bottom end
    d = ImageDraw.Draw(lay)
    L, w0, w1 = rnd.uniform(30, 38), rnd.uniform(9, 11), rnd.uniform(14, 17)
    top, bot = [], []
    for i in range(11):
        t = i / 10
        w = (w0 + (w1 - w0) * t ** 0.7) * (1 + rnd.uniform(-0.07, 0.07))
        top.append((-L / 2 + L * t, -w)); bot.append((-L / 2 + L * t, w))
    shape = top + [(L / 2 + 3, 0)] + bot[::-1]
    d.polygon(sc(rot(shape, x, y, a)), fill=col, outline=OL)
    for k in range(1, 5):                                              # the bamboo ribs show through the paper
        t = k / 5
        xx = -L / 2 + L * t
        w = (w0 + (w1 - w0) * t ** 0.7)
        d.line(sc(rot([(xx, -w * 0.96), (xx + 1.5, 0), (xx, w * 0.96)], x, y, a)), fill=lerp(col, (90, 50, 30, 255), 0.35), width=max(1, int(0.6 * S)))
    hi = [(-L / 2 + 3, -w0 * 0.55), (L / 2 - 4, -w1 * 0.6)]
    d.line(sc(rot(hi, x, y, a)), fill=lerp(col, (255, 255, 240, 255), 0.55), width=int(1.6 * S))
    # the open end: the hoop and the burnt-out wax cup on its cross-wires
    hx, hy = rot([(-L / 2, 0)], x, y, a)[0]
    ring = rot([(math.cos(t) * 2.2, math.sin(t) * w0 * 1.02) for t in [i * math.pi / 12 for i in range(25)]], hx, hy, 0)
    ring = rot([(math.cos(t) * 2.2, math.sin(t) * w0 * 1.02) for t in [i * math.pi / 12 for i in range(25)]], hx, hy, a)
    d.line(sc(ring), fill=(110, 84, 50, 255), width=int(1.1 * S))
    wx, wy = rot([(-L / 2 - 3, 0)], x, y, a)[0]
    d.line(sc(rot([(-L / 2, -w0), (-L / 2 - 3, 0), (-L / 2, w0)], x, y, a)), fill=(120, 120, 120, 255), width=max(1, int(0.5 * S)))
    d.ellipse(sc([(wx - 2.4, wy - 2.4), (wx + 2.4, wy + 2.4)]), fill=(232, 220, 180, 255), outline=OL)
    d.ellipse(sc([(wx - 0.9, wy - 0.9), (wx + 0.9, wy + 0.9)]), fill=(40, 30, 24, 255))


def lanterns(seed):
    rnd = random.Random(seed)
    im = new(); lay = new()
    cols = [(214, 66, 52, 255), (236, 196, 92, 255), (240, 232, 214, 255), (226, 120, 60, 255)]
    n = rnd.choice([1, 2, 2, 3])
    spots = {1: [(64, 64)], 2: [(46, 52), (82, 80)], 3: [(42, 46), (88, 54), (62, 90)]}[n]
    for x, y in spots: shadow(im, x, y + 5, 20, 10, 60)
    for x, y in spots: a_lantern(lay, rnd, x + rnd.uniform(-4, 4), y + rnd.uniform(-4, 4), rnd.uniform(0, 2 * math.pi), rnd.choice(cols))
    drop_shadow(im, lay, 70, 1, 1.5, 1.0)
    return im


def a_stone(im, rnd, x, y, r):
    lay = new(); d = ImageDraw.Draw(lay)
    pts = wob(x, y, r, r * rnd.uniform(0.7, 0.85), rnd, 30, 0.16)
    d.polygon(sc(pts), fill=(46, 42, 44, 255), outline=OL)
    for k in range(rnd.randint(5, 8)):                                 # the thumbprints the air pressed into it
        a = rnd.uniform(0, 2 * math.pi); rr = r * math.sqrt(rnd.uniform(0.0, 0.55))
        px, py = x + math.cos(a) * rr, y + math.sin(a) * rr * 0.75
        s = r * rnd.uniform(0.18, 0.3)
        d.ellipse(sc([(px - s, py - s * 0.8), (px + s, py + s * 0.8)]), fill=(30, 28, 32, 255))
        d.arc(sc([(px - s, py - s * 0.8), (px + s, py + s * 0.8)]), 20, 160, fill=(92, 88, 96, 255), width=max(1, int(0.6 * S)))
    # the fused skin: a glassy sheen along the top
    d.arc(sc([(x - r * 0.8, y - r * 0.7), (x + r * 0.7, y + r * 0.5)]), 200, 300, fill=(150, 160, 190, 220), width=int(1.3 * S))
    d.arc(sc([(x - r * 0.5, y - r * 0.55), (x + r * 0.3, y + r * 0.2)]), 215, 270, fill=(220, 226, 240, 220), width=max(1, int(0.8 * S)))
    drop_shadow(im, lay, 90, 1.2, 1.8, 1.2)


def meteorites(seed):
    rnd = random.Random(seed)
    im = new()
    n = rnd.choice([1, 2, 3])
    spots = {1: [(64, 64, 15)], 2: [(52, 56, 13), (82, 80, 8)], 3: [(46, 50, 10), (84, 58, 12), (60, 88, 7)]}[n]
    for x, y, r in spots:
        # the little crater it made: a ring of floor thrown up pale round a dark scorch
        blurred(im, lambda dd: dd.ellipse(sc([(x - r * 2.1, y - r * 1.6), (x + r * 2.1, y + r * 1.6)]), fill=(70, 60, 50, 70)), 3)
        lay = new(); dd = ImageDraw.Draw(lay)
        dd.ellipse(sc([(x - r * 1.9, y - r * 1.45), (x + r * 1.9, y + r * 1.45)]), outline=(236, 230, 214, 150), width=int(2.2 * S))
        im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(1.0 * S)))
        for k in range(rnd.randint(4, 7)):                             # bits of floor thrown out
            a = rnd.uniform(0, 2 * math.pi); rr = r * rnd.uniform(2.1, 2.9)
            px, py = x + math.cos(a) * rr, y + math.sin(a) * rr * 0.75
            s = rnd.uniform(1.2, 2.2)
            ImageDraw.Draw(im).ellipse(sc([(px - s, py - s), (px + s, py + s)]), fill=(214, 206, 186, 230), outline=(120, 110, 96, 200))
    for x, y, r in spots: a_stone(im, rnd, x + rnd.uniform(-1, 1), y + rnd.uniform(-1, 1), r)
    return im


for i, L in enumerate('ABC'):
    save(fishrain(5380 + i), 'FishRain', 'FishRain' + L)
    save(lanterns(5383 + i), 'SkyLanterns', 'SkyLanterns' + L)
    save(meteorites(5386 + i), 'Meteorites', 'Meteorites' + L)
print('ok')
