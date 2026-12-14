# Round 454 of the perfect cesspit: the brine lake's flats and silt (PitPlacesH.cs, the round 413 scatter, now wider).
#   SaltedBirds A/B/C       on the white crust near the lake: birds that came down on the brine and were pickled where
#                           they lay, calcified white as plaster, wings half open, a grebe, a swallow, a bat
#   RedCrust A/B/C          on the silt by the shore: the red and orange crust the salt-loving things in the brine's edge
#                           leave, blotched, cracked, with a white rim where it dried
#   FlamingoFeathers A/B/C  on the silt everywhere the flamingos walk: their moulted feathers, pink, coral and white,
#                           curled, a black flight feather among them, and the webbed prints they walked in on
#   128x128 each, drawn at 4x and brought down.
#   python art_brineflats.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


PL, PLD, PLL = (232, 228, 216, 255), (186, 180, 166, 255), (250, 248, 240, 255)


def bird(d, rng, cx, cy, a, s, kind):
    # a pickled bird from above, lying as it fell: body, head turned, wings half open, all one plaster white
    ca, sa = math.cos(a), math.sin(a)
    def P(u, v): return (cx + (ca * u - sa * v) * s, cy + (sa * u + ca * v) * s)
    if kind == 2:                                                             # a bat: the wings stretched on their fingers
        for sg in (-1, 1):
            w = [P(-2, 0), P(-3, sg * 6), P(-1, sg * 13), P(1, sg * 17), P(3, sg * 14), P(2.5, sg * 11), P(5, sg * 9), P(3, sg * 5), P(2, 0)]
            d.polygon(sc(w), fill=PL, outline=OL)
            for f in ((P(0, sg * 2), P(1, sg * 16)), (P(0, sg * 2), P(4, sg * 10))):
                d.line(sc(list(f)), fill=PLD, width=max(1, int(0.6 * S)))
        d.polygon(sc([P(-4, -2), P(3, -2.5), P(5, 0), P(3, 2.5), P(-4, 2)]), fill=PL, outline=OL)
        d.polygon(sc([P(5, -1.5), P(7, -2.5), P(6.5, 0), P(7, 2.5), P(5, 1.5)]), fill=PL, outline=OL)
        return
    span = 9 if kind == 0 else 12
    for sg in (-1, 1):                                                        # the wings, half open, the primaries fanned
        tip = rng.uniform(0.6, 1.0)
        w = [P(1, sg * 2), P(-1, sg * span * 0.5), P(-6, sg * span * tip), P(-9, sg * span * tip * 0.8), P(-6, sg * 3)]
        d.polygon(sc(w), fill=PL, outline=OL)
        for k in range(4):
            t = 0.4 + k * 0.17
            d.line(sc([P(-2 - k, sg * span * 0.3), P(-5 - k * 1.2, sg * span * tip * t + sg * 2)]), fill=PLD, width=max(1, int(0.6 * S)))
    tail = [P(-6, -1.5), P(-11 if kind == 1 else -9, -3 if kind == 1 else -1.5), P(-10, 0), P(-11 if kind == 1 else -9, 3 if kind == 1 else 1.5), P(-6, 1.5)]
    d.polygon(sc(tail), fill=PL, outline=OL)
    d.polygon(sc([P(-7, -3), P(0, -3.5), P(3, 0), P(0, 3.5), P(-7, 3)]), fill=PL, outline=OL)
    hb = rng.uniform(-0.6, 0.6)
    hx, hy = 4.5, hb * 2
    d.ellipse(sc([P(hx - 2.2, hy - 2.2)[0:1] + P(hx - 2.2, hy - 2.2)[1:], ]) if False else sc([(P(hx, hy)[0] - 2.4 * s, P(hx, hy)[1] - 2.4 * s), (P(hx, hy)[0] + 2.4 * s, P(hx, hy)[1] + 2.4 * s)]), fill=PL, outline=OL)
    bl = 4 if kind == 0 else 2
    d.polygon(sc([P(hx + 1.8, hy - 0.8), P(hx + 1.8 + bl, hy + hb), P(hx + 1.8, hy + 0.8)]), fill=PLD, outline=OL)
    d.line(sc([P(-5, 0), P(2, 0)]), fill=PLL, width=max(1, int(0.9 * S)))
    ex, ey = P(hx + 0.5, hy - 0.9)
    d.ellipse(sc([(ex - 0.5, ey - 0.5), (ex + 0.5, ey + 0.5)]), fill=PLD)


def birds(seed):
    rng = random.Random(seed)
    im = new()
    def crust(dd):
        for k in range(5):
            x, y = 64 + rng.uniform(-18, 18), 64 + rng.uniform(-16, 16); r = rng.uniform(10, 18)
            dd.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=(240, 238, 230, 90))
    blurred(im, crust, 4)
    lay = new(); d = ImageDraw.Draw(lay)
    kinds = [0, 1, 2]; rng.shuffle(kinds)
    n = 1 + (seed % 3 != 0)
    spots = [(58, 58), (78, 76), (50, 82)]
    for k in range(n):
        x, y = spots[k]
        bird(d, rng, x + rng.uniform(-6, 6), y + rng.uniform(-6, 6), rng.uniform(0, 6.28), rng.uniform(2.0, 2.6), kinds[k])
    drop_shadow(im, lay, 70)
    return im


def crustpatch(seed):
    rng = random.Random(seed)
    im = new()
    cx, cy = 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6)
    lay = new(); d = ImageDraw.Draw(lay)
    blobs = []
    for k in range(rng.randint(8, 12)):
        x, y = cx + rng.uniform(-22, 22), cy + rng.uniform(-17, 17); r = rng.uniform(9, 17)
        pts = [(x + math.cos(t) * r * rng.uniform(0.75, 1.15), y + math.sin(t) * r * rng.uniform(0.6, 0.95)) for t in [i * 6.283 / 12 for i in range(12)]]
        blobs.append(pts)
    for pts in blobs:                                                         # the white rim where it dried
        d.polygon(sc(spline(pts + [pts[0]], 3)), fill=(236, 230, 218, 210))
    inner = new(); di = ImageDraw.Draw(inner)
    reds = [(178, 58, 40, 235), (204, 96, 50, 235), (150, 40, 44, 235), (214, 130, 70, 235)]
    for pts in blobs:
        x = sum(p[0] for p in pts) / len(pts); y = sum(p[1] for p in pts) / len(pts)
        sh = [(x + (px - x) * 0.82, y + (py - y) * 0.82) for px, py in pts]
        di.polygon(sc(spline(sh + [sh[0]], 3)), fill=rng.choice(reds))
    inner = inner.filter(ImageFilter.GaussianBlur(1.0 * S))
    lay.alpha_composite(inner)
    mask = lay.split()[3]
    cr = new(); d = ImageDraw.Draw(cr)
    for k in range(16):                                                       # the cracks, only in the crust
        x, y = cx + rng.uniform(-24, 24), cy + rng.uniform(-18, 18)
        pts = [(x, y)]
        for i in range(3):
            a = rng.uniform(0, 6.28); x += math.cos(a) * 4; y += math.sin(a) * 4; pts.append((x, y))
        d.line(sc(pts), fill=(96, 30, 24, 200), width=max(1, int(0.6 * S)))
    cr.putalpha(ImageChops.multiply(cr.split()[3], mask))
    lay.alpha_composite(cr)
    im.alpha_composite(lay)
    return im


def feather(d, rng, cx, cy, a, L, col, curl):
    # a contour feather: a quill, the vane either side, soft at the base, a curl to it
    pts = [(cx, cy)]
    x, y, b = cx, cy, a
    for i in range(8):
        b += curl; x += math.cos(b) * L / 8; y += math.sin(b) * L / 8; pts.append((x, y))
    left, right = [], []
    for i, (px, py) in enumerate(pts):
        t = i / (len(pts) - 1)
        w = L * 0.22 * math.sin(math.pi * min(1, t * 1.15)) + 0.4
        nb = a + curl * i + 1.57
        left.append((px + math.cos(nb) * w, py + math.sin(nb) * w)); right.append((px - math.cos(nb) * w, py - math.sin(nb) * w))
    d.polygon(sc(left + right[::-1]), fill=col, outline=OL)
    dark = tuple(max(0, c - 40) for c in col[:3]) + (255,)
    for i in range(1, len(pts) - 1, 2):
        d.line(sc([pts[i], left[i + 1]]), fill=dark, width=max(1, int(0.5 * S)))
        d.line(sc([pts[i], right[i + 1]]), fill=dark, width=max(1, int(0.5 * S)))
    d.line(sc(pts), fill=(250, 240, 236, 255), width=max(1, int(0.7 * S)))
    for k in range(4):                                                        # the down at the base
        u = rng.uniform(-2, 2)
        d.line(sc([(cx, cy), (cx - math.cos(a) * 3 + u, cy - math.sin(a) * 3 + rng.uniform(-2, 2))]), fill=col, width=max(1, int(0.6 * S)))


def feathers(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    # the prints first, a line of webbed feet across the mud
    a = rng.uniform(0, 6.28)
    for k in range(-3, 4):
        x, y = 64 + math.cos(a) * k * 9 + math.sin(a) * (3 if k % 2 else -3), 64 + math.sin(a) * k * 9 - math.cos(a) * (3 if k % 2 else -3)
        for t in (-0.5, 0, 0.5):
            d.line(sc([(x, y), (x + math.cos(a + t) * 4.5, y + math.sin(a + t) * 4.5)]), fill=(70, 60, 54, 160), width=max(1, int(1.0 * S)))
        d.arc(sc([(x - 1, y - 1), (x + 9, y + 9)]) if False else sc([(x + math.cos(a) * 2 - 3, y + math.sin(a) * 2 - 3), (x + math.cos(a) * 2 + 3, y + math.sin(a) * 2 + 3)]), 0, 360, fill=(70, 60, 54, 90), width=max(1, int(0.6 * S)))
    pinks = [(240, 150, 160, 255), (246, 120, 110, 255), (250, 200, 196, 255), (244, 236, 232, 255)]
    for k in range(rng.randint(3, 5)):
        feather(d, rng, 64 + rng.uniform(-22, 22), 64 + rng.uniform(-22, 22), rng.uniform(0, 6.28), rng.uniform(16, 24), rng.choice(pinks), rng.uniform(-0.12, 0.12))
    if seed % 3 == 1:                                                         # one black flight feather
        feather(d, rng, 64 + rng.uniform(-14, 14), 64 + rng.uniform(-14, 14), rng.uniform(0, 6.28), 30, (40, 36, 38, 255), rng.uniform(-0.05, 0.05))
    drop_shadow(im, lay, 60)
    return im


for n, sd in zip('ABC', (4541, 4542, 4543)):
    save(birds(sd), 'SaltedBirds', 'SaltedBirds' + n)
    save(crustpatch(sd + 10), 'RedCrust', 'RedCrust' + n)
    save(feathers(sd + 20), 'FlamingoFeathers', 'FlamingoFeathers' + n)
print('ok')
