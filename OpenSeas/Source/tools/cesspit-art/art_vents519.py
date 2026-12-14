# Round 519 of the perfect cesspit: the vent plains (PitPlacesG.cs, the end of VentsLayout).
#   VentMussels A/B/C   a clump of vent mussels near the rift: long dark shells with a blue-grey sheen, gaping cream at
#                       the lip, packed together among white threads of the rift's bacteria
#   RustMats A/B/C      far out on the plains, where only a little warm water seeps: a soft patch of iron bacteria,
#                       rust-orange and fluffy, darker lumps in it and a yellow fringe
#   SurveyProbes A/B/C  somebody's survey of the vents, long ago: a steel probe stuck in the silt, banded red and white,
#                       a little instrument box beside it and a black cable coiling away
#   128x128 each, drawn at 4x and brought down.
#   python art_vents519.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




def rot(pts, cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + (x - cx) * ca - (y - cy) * sa, cy + (x - cx) * sa + (y - cy) * ca) for x, y in pts]


def mussel(d, x, y, L, a, k):
    w = L * 0.42
    pts = []
    for i in range(24):
        t = i / 23.0
        u = -L / 2 + L * t
        hw = w / 2 * math.sin(math.pi * min(1.0, t * 1.15)) ** 0.7
        pts.append((x + u, y - hw))
    for i in range(24):
        t = 1 - i / 23.0
        u = -L / 2 + L * t
        hw = w / 2 * math.sin(math.pi * min(1.0, t * 1.15)) ** 0.7
        pts.append((x + u, y + hw * 0.85))
    shell = [(31, 28, 34, 255), (44, 40, 52, 255), (36, 34, 30, 255)][k % 3]
    d.polygon(sc(rot(pts, x, y, a)), fill=shell, outline=OL)
    # the sheen and the growth lines
    for j in range(3):
        f = 0.35 + j * 0.2
        arc = [(x - L / 2 + L * f * 0.9, y - w * 0.32), (x - L / 2 + L * f, y), (x - L / 2 + L * f * 0.9, y + w * 0.28)]
        d.line(sc(rot(arc, x, y, a)), fill=(78, 84, 104, 255), width=int(0.5 * S))
    sheen = [(x - L * 0.25, y - w * 0.22), (x + L * 0.2, y - w * 0.3)]
    d.line(sc(rot(sheen, x, y, a)), fill=(150, 165, 190, 230), width=int(0.9 * S))
    lip = [(x - L * 0.3, y + w * 0.3), (x + L * 0.28, y + w * 0.34)]
    d.line(sc(rot(lip, x, y, a)), fill=(232, 214, 160, 255), width=int(1.1 * S))


def mussels(seed):
    random.seed(seed)
    im = new()
    cx, cy = 64 + random.uniform(-4, 4), 64 + random.uniform(-4, 4)
    th = new(); td = ImageDraw.Draw(th)
    for k in range(26):                                                                                   # bacterial threads
        a = random.uniform(0, 2 * math.pi); rr = random.uniform(20, 44)
        x0, y0 = cx + math.cos(a) * rr * 0.6, cy + math.sin(a) * rr * 0.45
        ps = [(x0, y0)]
        for j in range(4):
            x0 += math.cos(a) * 4 + random.uniform(-2, 2); y0 += math.sin(a) * 3 + random.uniform(-2, 2); ps.append((x0, y0))
        td.line(sc(spline(ps, 6)), fill=(236, 236, 226, 210), width=int(0.7 * S))
    im.alpha_composite(th.filter(ImageFilter.GaussianBlur(0.3 * S)))
    lay = new(); d = ImageDraw.Draw(lay)
    sh = []
    for k in range(26):
        a = random.uniform(0, 2 * math.pi); rr = random.uniform(0, 34) ** 0.92
        sh.append((cy + math.sin(a) * rr * 0.75, cx + math.cos(a) * rr, a))
    sh.sort()
    for y, x, a in sh:
        mussel(d, x, y, random.uniform(19, 25), random.uniform(-0.7, 0.7) + (math.pi if random.random() < 0.5 else 0), random.randint(0, 2))
    drop_shadow(im, lay, a=95, dx=1.0, dy=1.5, blur=1.1)
    return im


RUST, RUSTD, RUSTL, FRINGE = (184, 92, 38), (122, 56, 26), (222, 136, 62), (226, 190, 80)


def rustmat(seed):
    random.seed(seed)
    im = new()
    cx, cy = 64 + random.uniform(-6, 6), 64 + random.uniform(-6, 6)
    outline = []
    for i in range(60):
        a = 2 * math.pi * i / 60
        rr = 34 + 6 * math.sin(a * 2 + seed) + 4 * math.sin(a * 5 + seed * 0.3) + random.uniform(-2, 2)
        outline.append((cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.72))
    blurred_on(im, lambda d: d.polygon(sc(outline), fill=FRINGE + (200,)), 2.2, FRINGE)
    inner = [(cx + (x - cx) * 0.88, cy + (y - cy) * 0.88) for x, y in outline]
    blurred_on(im, lambda d: d.polygon(sc(inner), fill=RUST + (240,)), 1.6, RUST)
    def blobs(d, col, n, r0, r1, sp):
        for k in range(n):
            a = random.uniform(0, 2 * math.pi); rr = random.uniform(0, sp)
            x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.72
            r = random.uniform(r0, r1)
            d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=col)
    blurred_on(im, lambda d: blobs(d, RUSTD + (220,), 14, 3, 7, 26), 1.4, RUSTD)
    blurred_on(im, lambda d: blobs(d, RUSTL + (200,), 20, 1.5, 4, 28), 0.8, RUSTL)
    fl = new(); fd = ImageDraw.Draw(fl)                                                                   # the fluff
    for k in range(160):
        a = random.uniform(0, 2 * math.pi); rr = random.uniform(0, 28)
        x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.72
        r = random.uniform(0.5, 1.2)
        fd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=random.choice((RUSTL + (230,), FRINGE + (200,), RUSTD + (230,))))
    im.alpha_composite(fl)
    for k in range(3):                                                                                   # a seep or two
        a = random.uniform(0, 2 * math.pi); rr = random.uniform(4, 18)
        x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.72
        d = ImageDraw.Draw(im)
        d.ellipse(sc([(x - 2.2, y - 1.6), (x + 2.2, y + 1.6)]), fill=(60, 30, 16, 255), outline=(240, 200, 110, 255), width=int(0.5 * S))
    return im


def probe(seed):
    random.seed(seed)
    im = new()
    px, py = 58 + random.uniform(-6, 6), 70 + random.uniform(-4, 4)
    # the cable, coiling away over the silt
    cab = [(px + 2, py + 2)]
    a = random.uniform(-0.5, 0.5) + (0 if random.random() < 0.5 else math.pi)
    x, y = cab[0]
    for k in range(9):
        a += random.uniform(-0.8, 0.8)
        x += math.cos(a) * 7; y += math.sin(a) * 4.5
        x = max(10, min(118, x)); y = max(14, min(116, y))
        cab.append((x, y))
    cs = spline(cab, 8)
    lay = new(); d = ImageDraw.Draw(lay)
    d.line(sc(cs), fill=OL, width=int(3.2 * S), joint='curve')
    d.line(sc(cs), fill=(52, 52, 58, 255), width=int(2.0 * S), joint='curve')
    d.line(sc([(xx - 0.4, yy - 0.5) for xx, yy in cs]), fill=(110, 112, 124, 200), width=int(0.6 * S))
    # the instrument box
    bx, by = px + random.choice((-16, 14)), py + random.uniform(-6, 6)
    box = [(bx - 7, by - 5), (bx + 7, by - 5), (bx + 7, by + 5), (bx - 7, by + 5)]
    d.polygon(sc(box), fill=(214, 168, 52, 255), outline=OL)
    d.polygon(sc([(bx - 7, by - 5), (bx + 7, by - 5), (bx + 5, by - 8), (bx - 9, by - 8)]), fill=(240, 200, 90, 255), outline=OL)
    d.rectangle(sc([(bx - 4, by - 2), (bx + 1, by + 2)]), fill=(40, 52, 48, 255), outline=OL)
    d.ellipse(sc([(bx + 2.5, by - 1.5), (bx + 5, by + 1)]), fill=(200, 60, 50, 255), outline=OL)
    d.line(sc([(bx, by), (px, py)]), fill=(52, 52, 58, 255), width=int(1.2 * S))
    # the probe: a stake, banded, leaning
    lean = random.uniform(-0.25, 0.25)
    top = (px + math.sin(lean) * 34, py - math.cos(lean) * 34)
    nx, ny = math.cos(lean), math.sin(lean)
    def seg(t0, t1, col, w=2.2):
        a0 = (px + (top[0] - px) * t0, py + (top[1] - py) * t0); a1 = (px + (top[0] - px) * t1, py + (top[1] - py) * t1)
        d.polygon(sc([(a0[0] - nx * w, a0[1] - ny * w), (a1[0] - nx * w, a1[1] - ny * w), (a1[0] + nx * w, a1[1] + ny * w), (a0[0] + nx * w, a0[1] + ny * w)]), fill=col)
    seg(0, 1, OL, 3.0)
    seg(0, 1, (150, 154, 160, 255))
    for k in range(4):
        seg(0.45 + k * 0.14, 0.52 + k * 0.14, (200, 50, 44, 255) if k % 2 == 0 else (240, 236, 226, 255))
    seg(0.0, 1.0, (0, 0, 0, 0), 0.0)
    d.line(sc([(px - nx * 1.2, py - ny * 1.2), (top[0] - nx * 1.2, top[1] - ny * 1.2)]), fill=(210, 214, 220, 200), width=int(0.6 * S))
    d.ellipse(sc([(top[0] - 3, top[1] - 2.4), (top[0] + 3, top[1] + 2.4)]), fill=(200, 50, 44, 255), outline=OL, width=int(0.6 * S))
    d.ellipse(sc([(px - 5, py - 2), (px + 5, py + 2.6)]), fill=(70, 64, 56, 200))                 # where it goes in
    drop_shadow(im, lay, a=90, dx=1.6, dy=1.8, blur=1.2)
    return im


for n, sd in zip('ABC', (5191, 5192, 5193)):
    for fo in ('VentMussels', 'RustMats', 'SurveyProbes'): os.makedirs(os.path.join(ROOT, fo), exist_ok=True)
    save(mussels(sd), 'VentMussels', 'VentMussels' + n)
    save(rustmat(sd + 10), 'RustMats', 'RustMats' + n)
    save(probe(sd + 20), 'SurveyProbes', 'SurveyProbes' + n)
print('ok')
