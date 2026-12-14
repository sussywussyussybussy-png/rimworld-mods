# Round 543 (14 Dec): the kelp cathedral's frond runner, urchin rosettes, abalone nacre and holdfast rolls (PitPlacesG.cs, KelpLayout).
#   python art_kelp543.py <OpenSeas Textures>/Cesspit/Features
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


import colorsys


def rot(pts, cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + x * ca - y * sa, cy + x * sa + y * ca) for x, y in pts]


def fronds(seed):
    rnd = random.Random(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    a0 = rnd.uniform(-0.5, 0.5) + math.pi / 2
    for k in range(rnd.randint(6, 8)):
        a = a0 + rnd.uniform(-0.35, 0.35)
        x, y = rnd.uniform(40, 88), rnd.uniform(40, 88)
        L = rnd.uniform(46, 64); w = rnd.uniform(5.5, 8.5)
        bend = rnd.uniform(-5, 5)
        top, bot = [], []
        for i in range(13):
            t = i / 12.0
            u = -L / 2 + t * L
            ww = w * math.sin(math.pi * min(1, t * 1.3 + 0.08)) * (1 + 0.25 * math.sin(t * 17 + k))
            off = bend * math.sin(t * math.pi)
            top.append((u, off - ww)); bot.append((u, off + ww))
        pts = rot(top + bot[::-1], x, y, a)
        col = rnd.choice([(196, 150, 60, 255), (176, 128, 50, 255), (210, 168, 80, 255)])
        d.polygon(sc(pts), fill=col, outline=OL)
        mid = rot([(-L / 2, bend * 0), (0, bend), (L / 2, 0)], x, y, a)
        d.line(sc(rot([(-L / 2 + 2, 0), (L / 2 - 4, bend * 0.4)], x, y, a)), fill=(150, 104, 40, 255), width=max(1, int(0.6 * S)))
        for i in range(3):       # the ripple at the edge, lighter
            u = -L / 2 + (i + 1) * L / 4
            d.line(sc(rot([(u - 2, -w * 0.5), (u + 2, -w * 0.7)], x, y, a)), fill=(232, 196, 110, 255), width=max(1, int(0.6 * S)))
        bx, by = rot([(-L / 2 - 2.5, 0)], x, y, a)[0]   # the gas bladder at its foot
        d.ellipse(sc([(bx - 3, by - 3), (bx + 3, by + 3)]), fill=(150, 112, 46, 255), outline=OL)
        d.ellipse(sc([(bx - 1.6, by - 2), (bx - 0.2, by - 0.6)]), fill=(222, 190, 120, 255))
    drop_shadow(im, lay, 70, 1, 1.2, 1.0)
    return im


def urchin(d, x, y, r, rnd, col):
    spine = (max(0, col[0] - 50), max(0, col[1] - 40), max(0, col[2] - 30), 255)
    for k in range(26):
        a = k * 2 * math.pi / 26 + rnd.uniform(-0.1, 0.1)
        L = r * rnd.uniform(1.6, 2.1)
        d.line(sc([(x + math.cos(a) * r * 0.6, y + math.sin(a) * r * 0.6), (x + math.cos(a) * L, y + math.sin(a) * L)]), fill=OL, width=max(1, int(1.1 * S)))
        d.line(sc([(x + math.cos(a) * r * 0.6, y + math.sin(a) * r * 0.6), (x + math.cos(a) * (L - 0.6), y + math.sin(a) * (L - 0.6))]), fill=spine, width=max(1, int(0.55 * S)))
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col, outline=OL)
    d.ellipse(sc([(x - r * 0.25, y - r * 0.25), (x + r * 0.25, y + r * 0.25)]), fill=(40, 24, 40, 255))
    d.arc(sc([(x - r * 0.75, y - r * 0.75), (x + r * 0.75, y + r * 0.75)]), 200, 280, fill=(min(255, col[0] + 60), min(255, col[1] + 50), min(255, col[2] + 60), 255), width=max(1, int(0.8 * S)))


def rosette(seed):
    rnd = random.Random(seed)
    im = new()
    shadow(im, 64, 68, 40, 32, 60)
    d = ImageDraw.Draw(im)
    n = rnd.randint(7, 9)
    R = rnd.uniform(24, 28)
    a0 = rnd.uniform(0, 1)
    spots = [(64 + math.cos(a0 + k * 2 * math.pi / n) * R, 64 + math.sin(a0 + k * 2 * math.pi / n) * R * 0.85) for k in range(n)]
    spots.append((64, 64))
    spots.sort(key=lambda t: t[1])
    for i, (x, y) in enumerate(spots):
        centre = (x, y) == (64, 64)
        col = (96, 48, 110, 255) if centre else rnd.choice([(120, 56, 120, 255), (140, 70, 128, 255), (104, 50, 96, 255)])
        if not centre and rnd.random() < 0.15: col = (200, 96, 60, 255)      # a red one among them
        urchin(d, x, y, 6.5 if centre else rnd.uniform(4.2, 5.2), rnd, col)
    return im


def abalone(seed):
    rnd = random.Random(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    shells = []
    for k in range(rnd.randint(2, 3)):
        for t in range(30):
            x, y = rnd.uniform(40, 88), rnd.uniform(42, 86)
            if all((x - a) ** 2 + (y - b) ** 2 > 32 ** 2 for a, b, c in shells): break
        shells.append((x, y, rnd.random() < 0.5))
    outl = []
    for x, y, up in shells:
        a = rnd.uniform(0, 2 * math.pi)
        pts = rot([(math.cos(t) * 18 * (1 + 0.18 * math.cos(t)), math.sin(t) * 12.5) for t in [i * 2 * math.pi / 40 for i in range(40)]], x, y, a)
        d.polygon(sc(pts), fill=(120, 100, 80, 255), outline=OL)
        outl.append((x, y, up, a, pts))
    drop_shadow(im, lay, 70, 1, 1.5, 1.0)
    d = ImageDraw.Draw(im)
    for x, y, up, a, pts in outl:
        if up:                   # face up: the inside, all nacre
            for i in range(9, 0, -1):
                f = i / 9.0
                h = 0.42 + 0.3 * f + 0.06 * math.sin(i * 2.3)
                r, g, b = colorsys.hsv_to_rgb(h, 0.3, 0.92 - 0.1 * (1 - f))
                inner = rot([(math.cos(t) * 16.2 * f * (1 + 0.18 * math.cos(t)) + 1.8 * (1 - f), math.sin(t) * 10.8 * f) for t in [j * 2 * math.pi / 40 for j in range(40)]], x, y, a)
                d.polygon(sc(inner), fill=(int(r * 255), int(g * 255), int(b * 255), 255))
            d.arc(sc([(x - 8, y - 6), (x + 6, y + 4)]), 200, 300, fill=(255, 255, 250, 255), width=max(1, int(0.9 * S)))
        else:                    # face down: the rough outside, and its row of holes
            for i in range(7):
                u = -12 + i * 4
                q = rot([(u, -6 - 0.03 * u * u + 2)], x, y, a)[0]
                d.ellipse(sc([(q[0] - 1.6, q[1] - 1.6), (q[0] + 1.6, q[1] + 1.6)]), fill=(150, 130, 108, 255), outline=OL)
                if i > 3: d.ellipse(sc([(q[0] - 0.8, q[1] - 0.8), (q[0] + 0.8, q[1] + 0.8)]), fill=(30, 26, 24, 255))
            for k in range(5):
                q = rot([(rnd.uniform(-10, 10), rnd.uniform(-2, 7))], x, y, a)[0]
                rr = rnd.uniform(1.2, 2.6)
                d.ellipse(sc([(q[0] - rr, q[1] - rr), (q[0] + rr, q[1] + rr)]), fill=rnd.choice([(150, 90, 80, 255), (96, 120, 80, 255), (140, 120, 100, 255)]))
    return im


def holdfast(seed):
    rnd = random.Random(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    for b in range(rnd.randint(2, 3)):
        x, y = rnd.uniform(44, 84), rnd.uniform(46, 82)
        r = rnd.uniform(9, 13)
        # the tangle of haptera, branching
        for k in range(16):
            a = rnd.uniform(0, 2 * math.pi)
            px, py = x, y
            for s in range(4):
                a += rnd.uniform(-0.6, 0.6)
                L = r * rnd.uniform(0.35, 0.55)
                nx, ny = px + math.cos(a) * L, py + math.sin(a) * L * 0.85
                w = max(1, int((2.6 - s * 0.5) * S))
                d.line(sc([(px, py), (nx, ny)]), fill=OL, width=w + int(0.9 * S))
                d.line(sc([(px, py), (nx, ny)]), fill=rnd.choice([(120, 84, 40, 255), (140, 100, 50, 255), (104, 72, 36, 255)]), width=w)
                px, py = nx, ny
        for k in range(rnd.randint(3, 5)):   # pebbles it tore up with it
            a = rnd.uniform(0, 2 * math.pi); rr = r * rnd.uniform(0.1, 0.6)
            q = (x + math.cos(a) * rr, y + math.sin(a) * rr)
            s2 = rnd.uniform(1.8, 3.2)
            d.ellipse(sc([(q[0] - s2, q[1] - s2 * 0.8), (q[0] + s2, q[1] + s2 * 0.8)]), fill=rnd.choice([(150, 150, 140, 255), (120, 124, 120, 255), (180, 170, 150, 255)]), outline=OL)
        # the stump of the stipe, cut by the current
        a = rnd.uniform(0, 2 * math.pi)
        tx, ty = x + math.cos(a) * r * 1.2, y + math.sin(a) * r
        d.line(sc([(x, y), (tx, ty)]), fill=OL, width=int(4.4 * S))
        d.line(sc([(x, y), (tx, ty)]), fill=(170, 130, 60, 255), width=int(3 * S))
        d.ellipse(sc([(tx - 2, ty - 2), (tx + 2, ty + 2)]), fill=(220, 190, 120, 255), outline=OL)
    drop_shadow(im, lay, 70, 1, 1.2, 1.0)
    return im


for i, L in enumerate('ABC'):
    save(fronds(5430 + i), 'FrondRunner', 'FrondRunner' + L)
    save(rosette(5433 + i), 'UrchinRosette', 'UrchinRosette' + L)
    save(abalone(5436 + i), 'AbaloneNacre', 'AbaloneNacre' + L)
    save(holdfast(5439 + i), 'HoldfastRolls', 'HoldfastRolls' + L)
print('ok')
