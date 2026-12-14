# Round 446 of the perfect cesspit: the drowned ropewalk's open ground (PitPlacesD.cs, the end of RopewalkLayout).
#   RopeOffcuts A/B/C  on the open ground and the shed floor: the cut ends of new rope thrown down where they were
#                      trimmed, short lengths of three-strand hemp, one end frayed out into yarns, one whipped with twine,
#                      some tarred brown and some still pale
#   TowDrifts A/B/C    round the hackling house: drifts of tow, the short tangled fibre combed out of the hemp on the
#                      hackles, pale gold and fluffy, caught against whatever stopped it, with a few broken stems in it
#   (the tar house gets the boatyard's tar spills, TarSpills, as they are)
#   128x128 each, drawn at 4x and brought down.
#   python art_ropewalkground.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def rope(im, pts, w, base, dark, rng, fray=True, whip=False):
    # a short length of three-strand rope along pts: the body, then the twist of the strands drawn across it
    sp = spline(pts, 8)
    lay = new(); d = ImageDraw.Draw(lay)
    d.line(sc(sp), fill=OL, width=int((w + 1.2) * S), joint='curve')
    d.line(sc(sp), fill=base, width=int(w * S), joint='curve')
    for i in range(1, len(sp) - 1, 2):
        x0, y0 = sp[i - 1]; x1, y1 = sp[i + 1]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        cx, cy = sp[i]
        d.line(sc([(cx - nx * w / 2 - math.cos(a) * w * 0.35, cy - ny * w / 2 - math.sin(a) * w * 0.35), (cx + nx * w / 2 + math.cos(a) * w * 0.35, cy + ny * w / 2 + math.sin(a) * w * 0.35)]), fill=dark, width=max(1, int(0.6 * S)))
    shadow(im, sum(p[0] for p in pts) / len(pts), sum(p[1] for p in pts) / len(pts), 12, 4, 50)
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    ex, ey = sp[-1]; px, py = sp[-3]
    a = math.atan2(ey - py, ex - px)
    if fray:                                                                  # the frayed end, yarns splayed out
        for k in range(9):
            b = a + rng.uniform(-0.7, 0.7); L = rng.uniform(4, 9)
            d.line(sc(spline([(ex, ey), (ex + math.cos(b) * L * 0.5 + rng.uniform(-1, 1), ey + math.sin(b) * L * 0.5 + rng.uniform(-1, 1)), (ex + math.cos(b) * L, ey + math.sin(b) * L)], 4)), fill=base, width=max(1, int(0.6 * S)))
    sx, sy = sp[0]; qx, qy = sp[2]
    a0 = math.atan2(sy - qy, sx - qx); nx, ny = -math.sin(a0), math.cos(a0)
    if whip:                                                                  # a whipping of tarred twine on the other end
        for k in range(4):
            cx, cy = sx - math.cos(a0) * (1 + k * 1.1), sy - math.sin(a0) * (1 + k * 1.1)
            d.line(sc([(cx - nx * w * 0.55, cy - ny * w * 0.55), (cx + nx * w * 0.55, cy + ny * w * 0.55)]), fill=(60, 40, 24, 255), width=max(1, int(0.9 * S)))
    else:
        d.ellipse(sc([(sx - w * 0.5, sy - w * 0.5), (sx + w * 0.5, sy + w * 0.5)]), fill=dark, outline=OL)


def offcuts(seed):
    rng = random.Random(seed)
    im = new()
    for k in range(rng.randint(3, 4)):
        cx, cy = 64 + rng.uniform(-24, 24), 64 + rng.uniform(-22, 22)
        a = rng.uniform(0, 6.28); L = rng.uniform(18, 34)
        bend = rng.uniform(-7, 7)
        pts = [(cx - math.cos(a) * L / 2, cy - math.sin(a) * L / 2), (cx - math.sin(a) * bend, cy + math.cos(a) * bend), (cx + math.cos(a) * L / 2, cy + math.sin(a) * L / 2)]
        tarred = rng.random() < 0.45
        base = (120, 84, 50, 255) if tarred else (214, 192, 140, 255)
        dark = (70, 46, 28, 255) if tarred else (150, 124, 82, 255)
        rope(im, pts, rng.uniform(5.5, 7.0), base, dark, rng, fray=rng.random() < 0.8, whip=rng.random() < 0.4)
    return im


def tow(seed):
    rng = random.Random(seed)
    im = new()
    # the drift: a soft heap of tangled fibre, banked up on one side
    for k in range(3):
        cx, cy = 64 + rng.uniform(-12, 12), 64 + rng.uniform(-10, 10)
        rx, ry = rng.uniform(22, 32), rng.uniform(12, 18)
        shadow(im, cx, cy, rx, ry, 50)
        blurred(im, lambda d, cx=cx, cy=cy, rx=rx, ry=ry: d.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=(206, 180, 120, 200)), 3)
    lay = new(); d = ImageDraw.Draw(lay)
    for k in range(260):                                                      # the tangle of fibres
        cx, cy = 64 + rng.gauss(0, 15), 64 + rng.gauss(0, 9)
        a = rng.uniform(0, 6.28); L = rng.uniform(5, 14)
        mid = (cx + math.cos(a) * L / 2 + rng.uniform(-3, 3), cy + math.sin(a) * L / 2 + rng.uniform(-3, 3))
        col = rng.choice([(236, 214, 160, 200), (214, 186, 126, 200), (246, 232, 190, 180), (180, 150, 96, 180)])
        d.line(sc(spline([(cx, cy), mid, (cx + math.cos(a) * L, cy + math.sin(a) * L)], 4)), fill=col, width=max(1, int(0.45 * S)))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    for k in range(5):                                                        # broken bits of stem
        cx, cy = 64 + rng.gauss(0, 16), 64 + rng.gauss(0, 10)
        a = rng.uniform(0, 6.28); L = rng.uniform(4, 8)
        d.line(sc([(cx, cy), (cx + math.cos(a) * L, cy + math.sin(a) * L)]), fill=(120, 104, 60, 255), width=max(1, int(1.0 * S)))
    return im


for n, sd in zip('ABC', (4461, 4462, 4463)):
    save(offcuts(sd), 'RopeOffcuts', 'RopeOffcuts' + n)
    save(tow(sd + 10), 'TowDrifts', 'TowDrifts' + n)
print('ok')
