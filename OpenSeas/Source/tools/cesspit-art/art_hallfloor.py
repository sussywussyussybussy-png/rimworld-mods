# Round 452 of the perfect cesspit: the drowned hall's floor (PitPlaces13.cs, the end of HallLayout).
#   MarbleChips A/B/C   where the hall has fallen, more of them the further out: flakes and chips knocked off the
#                       stone divers and the columns, white marble gone the grey of old teeth, in their own dust, and
#                       here and there a piece that was carved: a stone finger, a helmet's bolt, a curl of a lip
#   HallWreaths A/B/C   on the inlaid bands of the rings and down the avenues: wreaths laid for the drowned, of kelp
#                       and sea lavender, dried brown, the ribbon gone to rags, one come apart where something ate it
#   BrazierAsh A/B/C    round the braziers: what they drop, grey-white ash spilled and trodden, black lumps of
#                       charcoal, cinders, a few unburnt ends
#   128x128 each, drawn at 4x and brought down.
#   python art_hallfloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def chip(d, rng, cx, cy, s, col):
    # an angular flake of stone: a few corners, a lit face and a dark one
    n = rng.randint(4, 6); a0 = rng.uniform(0, 6.28)
    pts = []
    for i in range(n):
        a = a0 + i * 6.283 / n + rng.uniform(-0.3, 0.3); r = s * rng.uniform(0.6, 1.1)
        pts.append((cx + math.cos(a) * r, cy + math.sin(a) * r * rng.uniform(0.6, 1.0)))
    d.polygon(sc(pts), fill=col, outline=OL)
    k = rng.randint(0, n - 1)
    light = tuple(min(255, c + 22) for c in col[:3]) + (255,)
    dark = tuple(max(0, c - 34) for c in col[:3]) + (255,)
    d.polygon(sc([pts[k], pts[(k + 1) % n], (cx, cy)]), fill=light)
    d.polygon(sc([pts[(k + n // 2) % n], pts[(k + n // 2 + 1) % n], (cx, cy)]), fill=dark)


def finger(d, cx, cy, a, L, w, col):
    # a stone finger broken off at the knuckle: a capsule, two creases, a nail
    ca, sa = math.cos(a), math.sin(a)
    def P(u, v): return (cx + ca * u - sa * v, cy + sa * u + ca * v)
    pts = [P(-L / 2, -w / 2), P(L / 2 - w / 2, -w / 2)]
    for i in range(1, 8):
        t = -1.57 + i * 3.14 / 8
        pts.append(P(L / 2 - w / 2 + math.cos(t) * w / 2, math.sin(t) * w / 2))
    pts += [P(L / 2 - w / 2, w / 2), P(-L / 2, w / 2), P(-L / 2 - 1.2, w * 0.15), P(-L / 2 + 0.8, -w * 0.1)]
    d.polygon(sc(pts), fill=col, outline=OL)
    dark = tuple(max(0, c - 40) for c in col[:3]) + (255,)
    for u in (-L * 0.12, L * 0.18):
        d.line(sc([P(u, -w * 0.4), P(u + 0.6, w * 0.4)]), fill=dark, width=max(1, int(0.5 * S)))
    d.polygon(sc([P(L / 2 - w * 0.9, -w * 0.28), P(L / 2 - w * 0.2, -w * 0.25), P(L / 2 - w * 0.2, w * 0.05), P(L / 2 - w * 0.9, w * 0.05)]), fill=tuple(min(255, c + 18) for c in col[:3]) + (255,), outline=dark)
    d.line(sc([P(-L / 2 + 1, -w * 0.3), P(L / 2 - w, -w * 0.3)]), fill=(255, 255, 255, 90), width=max(1, int(0.8 * S)))


def bolt(d, cx, cy, r, col):
    # a helmet's wing-bolt, carved in stone like the rest of the suit
    dark = tuple(max(0, c - 40) for c in col[:3]) + (255,)
    d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=col, outline=OL)
    d.polygon(sc([(cx - r * 1.9, cy - r * 0.35), (cx + r * 1.9, cy - r * 0.35), (cx + r * 1.9, cy + r * 0.35), (cx - r * 1.9, cy + r * 0.35)]), fill=dark, outline=OL)
    d.ellipse(sc([(cx - r * 0.45, cy - r * 0.45), (cx + r * 0.45, cy + r * 0.45)]), fill=col, outline=OL)


def chips(seed):
    rng = random.Random(seed)
    im = new()
    # the dust they lie in
    def dust(dd):
        for k in range(7):
            x, y = 64 + rng.uniform(-22, 22), 64 + rng.uniform(-22, 22); r = rng.uniform(10, 20)
            dd.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=(214, 208, 196, 80))
    blurred(im, dust, 4)
    lay = new(); d = ImageDraw.Draw(lay)
    marbles = [(220, 214, 200, 255), (200, 196, 186, 255), (230, 226, 216, 255), (186, 180, 170, 255)]
    big = [(64 + rng.uniform(-14, 14), 64 + rng.uniform(-14, 14)) for k in range(3)]
    for k in range(rng.randint(16, 22)):
        bx, by = rng.choice(big)
        r = rng.uniform(0, 28) ** 1.0
        a = rng.uniform(0, 6.28)
        x, y = bx + math.cos(a) * r, by + math.sin(a) * r * 0.8
        s = rng.uniform(1.6, 3.4) if r > 12 else rng.uniform(3, 7)
        chip(d, rng, x, y, s, rng.choice(marbles))
    kind = seed % 3
    x, y = 64 + rng.uniform(-10, 10), 64 + rng.uniform(-10, 10)
    if kind == 0: finger(d, x, y, rng.uniform(0, 6.28), 20, 7, (216, 210, 196, 255))
    elif kind == 1: bolt(d, x, y, 4.5, (196, 192, 182, 255))
    else:                                                                     # a curl of a carved lip, and the line of a chin
        a = rng.uniform(0, 6.28)
        pts = [(x + math.cos(a + t) * 11, y + math.sin(a + t) * 7) for t in [i * 0.2 for i in range(-6, 7)]]
        thick = ribbon(pts, 4.5, 2.5)
        d.polygon(sc(thick), fill=(210, 204, 190, 255), outline=OL)
        d.line(sc(pts), fill=(150, 144, 132, 255), width=max(1, int(0.8 * S)))
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(1.2 * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * 80 // 255))
    sh = ImageChops.offset(sh, int(1 * S), int(1.5 * S))
    im.alpha_composite(sh); im.alpha_composite(lay)
    return im


def leafy(d, rng, cx, cy, a, L, col):
    ca, sa = math.cos(a), math.sin(a)
    def P(u, v): return (cx + ca * u - sa * v, cy + sa * u + ca * v)
    w = L * 0.32
    d.polygon(sc([P(-L / 2, 0), P(-L * 0.1, -w), P(L * 0.3, -w * 0.7), P(L / 2, 0), P(L * 0.3, w * 0.7), P(-L * 0.1, w)]), fill=col, outline=OL)
    d.line(sc([P(-L / 2, 0), P(L * 0.45, 0)]), fill=tuple(max(0, c - 35) for c in col[:3]) + (255,), width=max(1, int(0.5 * S)))


def wreath(seed):
    rng = random.Random(seed)
    im = new()
    cx, cy = 64 + rng.uniform(-4, 4), 62 + rng.uniform(-4, 4)
    R = rng.uniform(24, 28)
    broken = seed % 3 == 2
    lay = new(); d = ImageDraw.Draw(lay)
    # the ring of bound kelp under it all
    gap = rng.uniform(0, 6.28)
    def missing(t): return broken and abs(((t - gap + 3.14) % 6.28) - 3.14) < 0.75
    for i in range(72):
        t = i * 6.283 / 72
        if missing(t): continue
        x, y = cx + math.cos(t) * R, cy + math.sin(t) * R
        d.ellipse(sc([(x - 6, y - 6), (x + 6, y + 6)]), fill=(70, 58, 34, 255))
    browns = [(118, 96, 52, 255), (96, 84, 46, 255), (132, 110, 62, 255), (84, 90, 52, 255), (140, 118, 74, 255)]
    for i in range(150):
        t = rng.uniform(0, 6.28)
        if missing(t): continue
        r = R + rng.uniform(-6, 6)
        x, y = cx + math.cos(t) * r, cy + math.sin(t) * r
        leafy(d, rng, x, y, t + 1.57 + rng.uniform(-0.5, 0.5), rng.uniform(8, 13), rng.choice(browns))
    # the sea lavender, dried: little clusters of faded mauve and paper white
    for i in range(16):
        t = rng.uniform(0, 6.28)
        if missing(t): continue
        r = R + rng.uniform(-4, 4)
        x, y = cx + math.cos(t) * r, cy + math.sin(t) * r
        col = rng.choice([(150, 120, 160, 255), (176, 156, 182, 255), (222, 214, 200, 255)])
        for k in range(5):
            u, v = x + rng.uniform(-2.5, 2.5), y + rng.uniform(-2.5, 2.5)
            d.ellipse(sc([(u - 1.3, v - 1.3), (u + 1.3, v + 1.3)]), fill=col, outline=OL)
    if broken:                                                                # the bits that came off it, strewn
        for k in range(9):
            t = gap + rng.uniform(-0.6, 0.6); r = R + rng.uniform(6, 22)
            leafy(d, rng, cx + math.cos(t) * r, cy + math.sin(t) * r, rng.uniform(0, 6.28), rng.uniform(7, 11), rng.choice(browns))
    # the ribbon: a bow at the bottom and two tails, the purple gone to the colour of a bruise, frayed
    rib = (92, 56, 86, 255) if seed % 3 != 1 else (40, 36, 44, 255)
    bx, by = cx + rng.uniform(-6, 6), cy + R + 2
    if not (broken and missing(1.57)):
        for sgn in (-1, 1):
            d.polygon(sc([(bx, by), (bx + sgn * 11, by - 6), (bx + sgn * 12, by + 4)]), fill=rib, outline=OL)
        for sgn in (-1, 1):
            tail = spline([(bx, by), (bx + sgn * 5, by + 10), (bx + sgn * 3 + rng.uniform(-3, 3), by + 20), (bx + sgn * 8, by + 26)])
            d.polygon(sc(ribbon(tail, 3.2, 2.2)), fill=rib, outline=OL)
            ex, ey = tail[-1]
            for k in range(3):
                d.line(sc([(ex - 1.5 + k * 1.5, ey), (ex - 1.5 + k * 1.5 + rng.uniform(-1, 1), ey + 2.5)]), fill=rib, width=max(1, int(0.5 * S)))
        d.ellipse(sc([(bx - 3, by - 3), (bx + 3, by + 3)]), fill=tuple(max(0, c - 20) for c in rib[:3]) + (255,), outline=OL)
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(1.6 * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * 90 // 255))
    sh = ImageChops.offset(sh, int(1 * S), int(2.5 * S))
    im.alpha_composite(sh); im.alpha_composite(lay)
    return im


def ash(seed):
    rng = random.Random(seed)
    im = new()
    cx, cy = 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6)
    sweep = rng.uniform(0, 6.28)
    def heap(dd):
        for k in range(10):                                                   # spilled and trodden one way
            t = rng.uniform(-0.2, 1.0)
            x, y = cx + math.cos(sweep) * t * 26 + rng.uniform(-8, 8), cy + math.sin(sweep) * t * 26 + rng.uniform(-8, 8)
            r = rng.uniform(9, 17) * (1.15 - 0.5 * max(0, t))
            dd.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=(150, 146, 140, 150))
        for k in range(6):
            x, y = cx + rng.uniform(-9, 9), cy + rng.uniform(-9, 9); r = rng.uniform(5, 9)
            dd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(196, 192, 184, 140))
    blurred(im, heap, 3)
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(rng.randint(9, 13)):                                       # charcoal: black lumps, cracked across like the bark it was
        t = rng.uniform(-0.3, 0.9)
        x, y = cx + math.cos(sweep) * t * 22 + rng.uniform(-11, 11), cy + math.sin(sweep) * t * 22 + rng.uniform(-11, 11)
        s = rng.uniform(2.2, 5.0)
        chip(d, rng, x, y, s, (46, 42, 40, 255))
        if s > 3.5:
            a = rng.uniform(0, 6.28)
            d.line(sc([(x - math.cos(a) * s * 0.6, y - math.sin(a) * s * 0.6), (x + math.cos(a) * s * 0.6, y + math.sin(a) * s * 0.6)]), fill=(18, 16, 16, 255), width=max(1, int(0.5 * S)))
    for k in range(rng.randint(1, 2)):                                        # an unburnt end of a stick, charred at one end
        a = rng.uniform(0, 6.28); L = rng.uniform(16, 22)
        x, y = cx + rng.uniform(-14, 14), cy + rng.uniform(-14, 14)
        p0, p1 = (x - math.cos(a) * L / 2, y - math.sin(a) * L / 2), (x + math.cos(a) * L / 2, y + math.sin(a) * L / 2)
        d.line(sc([p0, p1]), fill=OL, width=int(4.2 * S))
        d.line(sc([p0, p1]), fill=(124, 92, 60, 255), width=int(2.8 * S))
        m = (p0[0] * 0.4 + p1[0] * 0.6, p0[1] * 0.4 + p1[1] * 0.6)
        d.line(sc([m, p1]), fill=(40, 36, 34, 255), width=int(2.8 * S))
    for k in range(14):                                                       # white flakes of ash on top
        x, y = cx + rng.uniform(-16, 16), cy + rng.uniform(-16, 16)
        d.ellipse(sc([(x - 0.9, y - 0.7), (x + 0.9, y + 0.7)]), fill=(232, 230, 224, 220))
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(1.0 * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * 70 // 255))
    sh = ImageChops.offset(sh, int(1 * S), int(1.5 * S))
    im.alpha_composite(sh); im.alpha_composite(lay)
    return im


for n, sd in zip('ABC', (4521, 4522, 4523)):
    save(chips(sd), 'MarbleChips', 'MarbleChips' + n)
    save(wreath(sd + 10), 'HallWreaths', 'HallWreaths' + n)
    save(ash(sd + 20), 'BrazierAsh', 'BrazierAsh' + n)
print('ok')
