# Round 461 of the perfect cesspit: the ship graveyard's floor (PitPlacesE.cs, the end of GraveyardLayout).
#   WeedTangles A/B/C   on the weed beds: what the weed catches as it grows, torn kelp and wrack balled up round a
#                       length of old rope, a float, a gull's feather from somewhere it never was
#   Portholes A/B/C     a little way out from the wrecks: brass portholes fallen out of the rotted hulls, green and
#                       brown, the glass still in some, cracked in others, a bolt or two lying by
#   Ballast A/B/C       out on the open silt: round grey ballast stones spilled from a hold as it broke up, worn
#                       smooth, half sunk in the silt, a few with weed on their tops
#   128x128 each, drawn at 4x and brought down.
#   python art_graveyardfloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def drop(lay, im, a=80):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(1.2 * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(1 * S), int(1.5 * S))
    im.alpha_composite(sh); im.alpha_composite(lay)


def blob(cx, cy, rx, ry, n=24, rng=None, wob=0.0):
    pts = []
    for i in range(n):
        a = i * 6.283 / n
        k = 1.0 + (rng.uniform(-wob, wob) if rng else 0.0)
        pts.append((cx + math.cos(a) * rx * k, cy + math.sin(a) * ry * k))
    return pts


def tangle(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    cx, cy = 64 + rng.uniform(-6, 6), 64 + rng.uniform(-6, 6)
    # the rope it is balled round
    rope = spline([(cx - 40, cy + rng.uniform(-10, 10)), (cx - 14, cy - 8), (cx + 6, cy + 10), (cx + 26, cy - 4), (cx + 44, cy + rng.uniform(-14, 14))], 8)
    d.line(sc(rope), fill=OL, width=int(4.4 * S), joint='curve')
    d.line(sc(rope), fill=(170, 146, 100, 255), width=int(2.8 * S), joint='curve')
    for i in range(0, len(rope) - 1, 2):
        (x0, y0), (x1, y1) = rope[i], rope[i + 1]
        d.line(sc([(x0, y0 - 1.2), (x1, y1 + 1.2)]), fill=(120, 100, 64, 255), width=max(1, int(0.6 * S)))
    # the weed: ribbons of brown and olive wrack, balled up and trailing
    cols = [(96, 92, 46, 255), (120, 104, 52, 255), (74, 84, 44, 255), (140, 118, 62, 255)]
    for k in range(rng.randint(16, 22)):
        a = rng.uniform(0, 6.28); r = rng.uniform(0, 14)
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r
        L = rng.uniform(14, 30); b = rng.uniform(0, 6.28)
        pts = [(x + math.cos(b + math.sin(t * 2.4) * 0.6) * L * t, y + math.sin(b + math.sin(t * 2.4) * 0.6) * L * t) for t in [i / 8 for i in range(9)]]
        th = ribbon(pts, rng.uniform(2.4, 4), 0.8)
        d.polygon(sc(th), fill=rng.choice(cols), outline=OL)
    for k in range(rng.randint(4, 7)):                                        # bladders
        x, y = cx + rng.uniform(-16, 16), cy + rng.uniform(-12, 12)
        d.ellipse(sc([(x - 2.2, y - 1.6), (x + 2.2, y + 1.6)]), fill=(150, 130, 60, 255), outline=OL)
    kind = seed % 3
    if kind == 0:                                                             # a float, cork, painted red once
        x, y = cx + rng.uniform(-10, 10), cy + rng.uniform(-8, 8)
        d.ellipse(sc([(x - 6, y - 4), (x + 6, y + 4)]), fill=(170, 80, 60, 255), outline=OL)
        d.ellipse(sc([(x - 2, y - 1.4), (x + 2, y + 1.4)]), fill=(196, 170, 120, 255), outline=OL)
    elif kind == 1:                                                           # a gull's feather
        x, y = cx + rng.uniform(-10, 10), cy + rng.uniform(-8, 8)
        d.polygon(sc([(x - 12, y + 3), (x + 8, y - 5), (x + 12, y - 4), (x - 8, y + 5)]), fill=(236, 234, 228, 255), outline=OL)
        d.line(sc([(x - 14, y + 5), (x + 11, y - 4)]), fill=(170, 166, 150, 255), width=max(1, int(0.6 * S)))
    drop(lay, im, 70)
    return im


BR, BRD, BRL, VERD = (150, 112, 56, 255), (100, 70, 34, 255), (204, 168, 96, 255), (92, 150, 126, 255)


def porthole(d, rng, x, y, r, glass):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=BR, outline=OL)
    for k in range(8):                                                        # the bolts round the rim
        a = k * 6.283 / 8
        bx, by = x + math.cos(a) * r * 0.82, y + math.sin(a) * r * 0.82
        d.ellipse(sc([(bx - 1, by - 1), (bx + 1, by + 1)]), fill=BRD)
    ri = r * 0.62
    if glass == 0:
        d.ellipse(sc([(x - ri, y - ri), (x + ri, y + ri)]), fill=(90, 120, 120, 230), outline=BRD)
        d.arc(sc([(x - ri * 0.7, y - ri * 0.7), (x + ri * 0.7, y + ri * 0.7)]), 200, 260, fill=(230, 245, 240, 255), width=max(1, int(1 * S)))
    elif glass == 1:
        d.ellipse(sc([(x - ri, y - ri), (x + ri, y + ri)]), fill=(90, 120, 120, 230), outline=BRD)
        a = rng.uniform(0, 6.28)
        for k in range(4):
            t = a + k * 1.6
            d.line(sc([(x, y), (x + math.cos(t) * ri, y + math.sin(t) * ri)]), fill=(220, 236, 230, 255), width=max(1, int(0.5 * S)))
    else:
        d.ellipse(sc([(x - ri, y - ri), (x + ri, y + ri)]), fill=(0, 0, 0, 0), outline=BRD)
    # verdigris and rust where it lay
    for k in range(6):
        a = rng.uniform(0, 6.28); rr = r * rng.uniform(0.7, 0.95)
        px, py = x + math.cos(a) * rr, y + math.sin(a) * rr
        s = rng.uniform(1.2, 2.6)
        d.ellipse(sc([(px - s, py - s), (px + s, py + s)]), fill=VERD if k % 2 else (130, 80, 40, 255))
    d.arc(sc([(x - r * 0.9, y - r * 0.9), (x + r * 0.9, y + r * 0.9)]), 190, 250, fill=BRL, width=max(1, int(1.2 * S)))


def portholes(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    n = 1 + seed % 2
    for k in range(n):
        x, y = 64 + (k - (n - 1) / 2) * 32 + rng.uniform(-4, 4), 64 + rng.uniform(-10, 10)
        porthole(d, rng, x, y, rng.uniform(13, 18), rng.randint(0, 2))
    for k in range(rng.randint(3, 5)):                                        # bolts fallen by
        x, y = 64 + rng.uniform(-36, 36), 64 + rng.uniform(-28, 28)
        a = rng.uniform(0, 6.28)
        d.line(sc([(x, y), (x + math.cos(a) * 6, y + math.sin(a) * 6)]), fill=OL, width=int(2.6 * S))
        d.line(sc([(x, y), (x + math.cos(a) * 6, y + math.sin(a) * 6)]), fill=(120, 80, 50, 255), width=int(1.4 * S))
        d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=(110, 74, 46, 255), outline=OL)
    drop(lay, im, 80)
    return im


def ballast(seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    greys = [(140, 138, 130), (120, 118, 112), (160, 156, 146), (104, 104, 100)]
    pts = []
    for k in range(rng.randint(9, 14)):
        a = rng.uniform(0, 6.28); r = rng.uniform(0, 30)
        pts.append((64 + math.cos(a) * r * 1.1, 64 + math.sin(a) * r * 0.8, rng.uniform(4.5, 8.5)))
    pts.sort(key=lambda t: t[1])
    for x, y, s in pts:
        c = rng.choice(greys)
        d.polygon(sc(blob(x, y, s, s * rng.uniform(0.7, 0.9), 24, rng, 0.06)), fill=c + (255,), outline=OL)
        d.ellipse(sc([(x - s * 0.6, y - s * 0.6), (x - s * 0.05, y - s * 0.2)]), fill=tuple(min(255, v + 30) for v in c) + (200,))
        d.chord(sc([(x - s, y - s * 0.2), (x + s, y + s * 0.9)]), 0, 180, fill=(150, 140, 116, 150))                       # sunk in the silt
        if rng.random() < 0.3:                                                # weed on the top of it
            for j in range(4):
                u = x + rng.uniform(-s * 0.5, s * 0.5)
                d.line(sc([(u, y - s * 0.4), (u + rng.uniform(-3, 3), y - s * 0.4 - rng.uniform(4, 8))]), fill=(80, 104, 52, 255), width=max(1, int(0.9 * S)))
    drop(lay, im, 70)
    return im


for i, L in enumerate('ABC'):
    save(tangle(4610 + i), 'WeedTangles', 'WeedTangles' + L)
    save(portholes(46100 + i), 'Portholes', 'Portholes' + L)
    save(ballast(461000 + i), 'Ballast', 'Ballast' + L)
