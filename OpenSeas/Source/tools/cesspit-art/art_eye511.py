# Round 511 of the perfect cesspit: the open eye's pupil, corners and far skin (PitPlacesH.cs, the end of EyeLayout).
#   PupilRuff A/B/C     a stretch of the pupil's rim: a dark beaded frill of the iris turned over the black edge
#   IrisFurrows A/B/C   two or three curved folds in the iris round the pupil, dark in the groove, pale on the lip
#   CrowsFeet A/B/C     a fan of creases out from the eye's corner across the lid skin, deep ones and fine between
#   FallenLashes A/B/C  one lash come out and lying curled, black and glossy, its root white
#   128x128 each, drawn at 4x and brought down.
#   python art_eye511.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




def arcpts(cx, cy, r, a0, a1, n=40):
    return [(cx + math.cos(a0 + (a1 - a0) * i / (n - 1)) * r, cy + math.sin(a0 + (a1 - a0) * i / (n - 1)) * r) for i in range(n)]


def ruff(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    # the pupil is off the bottom of the tile: the rim runs across it in a gentle arc
    R = random.uniform(80, 95); cx, cy = 64 + random.uniform(-8, 8), 64 + R + random.uniform(4, 10)
    span = 0.62
    a0, a1 = -math.pi / 2 - span, -math.pi / 2 + span
    inner = arcpts(cx, cy, R - 6, a0, a1, 50); outer = arcpts(cx, cy, R + 7, a1, a0, 50)
    blurred(lay, lambda dd: dd.polygon(sc(arcpts(cx, cy, R - 4, a0, a1, 50) + arcpts(cx, cy, R - 16, a1, a0, 50)), fill=(10, 8, 10, 200)), 2.2)   # the black beyond
    d.polygon(sc(inner + outer), fill=(70, 44, 30, 255), outline=OL)
    n = 15
    for k in range(n):                                                                                          # the beads, two rows
        a = a0 + (a1 - a0) * (k + 0.5) / n + random.uniform(-0.01, 0.01)
        for row, rr, s in ((0, R + 3.2, 3.6), (1, R - 2.4, 3.0)):
            aa = a + (0.5 / n * (a1 - a0) if row else 0)
            if aa > a1: continue
            x, y = cx + math.cos(aa) * rr, cy + math.sin(aa) * rr
            sz = s * random.uniform(0.85, 1.15)
            d.ellipse(sc([(x - sz, y - sz * 0.85), (x + sz, y + sz * 0.85)]), fill=lerp((96, 60, 38), (130, 84, 50), random.random()) + (255,), outline=OL, width=int(0.7 * S))
            d.ellipse(sc([(x - sz * 0.45, y - sz * 0.6), (x + sz * 0.05, y - sz * 0.15)]), fill=(196, 150, 104, 200))
    d.line(sc(arcpts(cx, cy, R - 6, a0, a1, 50)), fill=(16, 12, 14, 255), width=int(1.6 * S))                    # the black edge
    drop_shadow(im, lay, a=80, dx=1.2, dy=1.5, blur=1.2)
    return im


def furrows(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    cx, cy = 64 + random.uniform(-6, 6), 64 + 56 + 8
    for k in range(random.randint(2, 3)):
        rr = 56 + k * 13 + random.uniform(-2, 2)
        span = random.uniform(0.55, 0.72)
        ac = -math.pi / 2 + random.uniform(-0.12, 0.12)
        pts = arcpts(cx, cy, rr, ac - span, ac + span, 40)
        pts = [(x + random.uniform(-0.2, 0.2), y + math.sin(i * 0.6) * 0.5) for i, (x, y) in enumerate(pts)]
        rib = ribbon(pts, 1.2, 1.2)
        g = new(); gd = ImageDraw.Draw(g)
        top = [(x, y - 1.6) for x, y in pts]
        gd.line(sc(top), fill=(224, 182, 120, 235), width=int(3.4 * S))                                         # the pale lip
        mid = []
        for i, (x, y) in enumerate(pts):                                                                         # the groove, deep in the middle
            mid.append((x, y))
        for i in range(len(mid) - 1):
            t = math.sin(math.pi * i / (len(mid) - 1))
            gd.line(sc([mid[i], mid[i + 1]]), fill=lerp((110, 70, 40), (34, 20, 16), t) + (255,), width=int((1.4 + 4.0 * t) * S))
        gd.line(sc([(x, y + 1.8) for x, y in pts]), fill=(150, 100, 60, 160), width=int(1.2 * S))
        lay.alpha_composite(g)
    drop_shadow(im, lay, a=50, dx=0.8, dy=1.0, blur=1.0)
    return im


def crows(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    side = random.choice((-1, 1))
    ox, oy = 64 - side * 50, 64 + random.uniform(-6, 6)                                                       # the eye's corner, off one side
    n = random.randint(4, 5)
    for k in range(n * 2 - 1):
        deep = k % 2 == 0
        a = (0 if side > 0 else math.pi) + (k - (n - 1)) * 0.2 + random.uniform(-0.05, 0.05)
        L = random.uniform(70, 96) if deep else random.uniform(40, 60)
        s0 = random.uniform(18, 26)
        pts = []
        for i in range(8):
            t = i / 7.0
            r = s0 + (L - s0) * t
            bend = math.sin(t * 2.5) * 0.08 * side
            pts.append((ox + math.cos(a + bend) * r, oy + math.sin(a + bend) * r * 0.9))
        sp = spline(pts, 5)
        w = 3.6 if deep else 1.8
        for i in range(len(sp) - 1):
            t = i / float(len(sp) - 1)
            ww = w * (1 - t) ** 0.7 + 0.3
            d.line(sc([(sp[i][0], sp[i][1] - 1.2), (sp[i + 1][0], sp[i + 1][1] - 1.2)]), fill=(250, 238, 222, 200), width=int((ww + 0.8) * S))
            d.line(sc([sp[i], sp[i + 1]]), fill=lerp((96, 70, 60), (150, 120, 104), t) + (255,), width=int(ww * S))
    drop_shadow(im, lay, a=40, dx=0.6, dy=0.8, blur=0.9)
    return im


def lash(seed):
    random.seed(seed)
    im = new(); lay = new(); d = ImageDraw.Draw(lay)
    a = random.uniform(0, 6.28)
    curl = random.uniform(0.9, 1.4) * random.choice((-1, 1))
    L = random.uniform(96, 110)
    x, y = 64 - math.cos(a) * L * 0.42, 64 - math.sin(a) * L * 0.42
    pts = [(x, y)]
    for i in range(14):
        t = i / 13.0
        a += curl / 13.0 * (0.4 + t * 1.2)
        x += math.cos(a) * L / 14; y += math.sin(a) * L / 14
        pts.append((x, y))
    sp = spline(pts, 4)
    rib = ribbon(sp, 7.5, 0.6)
    d.polygon(sc(rib), fill=(22, 18, 20, 255), outline=OL)
    hl = [(px - math.cos(a) * 0, py - 1.2) for px, py in sp[2:int(len(sp) * 0.7)]]
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc(hl), fill=(150, 150, 170, 120), width=int(1.0 * S))                                            # the gloss
    lay.alpha_composite(g)
    rx, ry = sp[0]                                                                                               # the root, white
    a0 = math.atan2(sp[1][1] - sp[0][1], sp[1][0] - sp[0][0])
    bx, by = rx - math.cos(a0) * 3, ry - math.sin(a0) * 3
    d.ellipse(sc([(bx - 4.6, by - 4.6), (bx + 4.6, by + 4.6)]), fill=(236, 228, 214, 255), outline=OL, width=int(0.8 * S))
    d.ellipse(sc([(bx - 2.2, by - 2.6), (bx + 0.4, by - 0.4)]), fill=(255, 255, 250, 255))
    drop_shadow(im, lay, a=90, dx=1.4, dy=1.8, blur=1.3)
    return im


for n, sd in zip('ABC', (5111, 5112, 5113)):
    save(ruff(sd), 'PupilRuff', 'PupilRuff' + n)
    save(furrows(sd + 10), 'IrisFurrows', 'IrisFurrows' + n)
    save(crows(sd + 20), 'CrowsFeet', 'CrowsFeet' + n)
    save(lash(sd + 30), 'FallenLashes', 'FallenLashes' + n)
print('ok')
