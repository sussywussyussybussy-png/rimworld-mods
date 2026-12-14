# Round 396 of the perfect cesspit: the open water between the glowing curtains (Graphic_Random, 128x128).
#   ShedZooids/ShedZooids{A,B,C}.png   lengths of the living chain fallen on the black silt: little clear bells, leaf-like
#                                      bracts and trailing tentacles on one thread, lying in loops, the violet light fading
#                                      from the ends in; a bead or two of eggs along it
#   SnowMounds/SnowMounds{A,B,C}.png   marine snow drifted into soft pale heaps: a heap against a stone; a long low drift
#                                      with a sea pig's double row of footprints across it; scattered small heaps in a hollow
#   python art_curtainfloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
#   python art_glassgardenwaste.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




VIO, VIOD, VIOHI = (170, 130, 255), (90, 60, 170), (236, 220, 255)


def zooid_chain(im, pts, rnd, fade_from=0.3):
    n = len(pts)
    glow = new(); gd = ImageDraw.Draw(glow)
    body = new(); bd = ImageDraw.Draw(body)
    bd.line(sc(pts), fill=(200, 180, 255, 150), width=int(0.8 * S))
    for i in range(0, n, 3):
        x, y = pts[i]
        t = i / max(1, n - 1)
        life = max(0.0, 1.0 - abs(t - 0.5) * 2 + fade_from)      # brightest in the middle, fading from the ends in
        life = min(1.0, life)
        a = int(60 + 170 * life)
        kind = (i // 3) % 3
        if kind == 0:      # a swimming bell
            bd.ellipse(sc([(x - 3, y - 2.4), (x + 3, y + 2.4)]), fill=(220, 210, 255, int(a * 0.6)), outline=VIOD + (a,), width=max(1, int(0.6 * S)))
            bd.ellipse(sc([(x - 1.2, y - 1), (x + 1.2, y + 1)]), fill=VIOHI + (a,))
        elif kind == 1:    # a leaf-like bract
            bd.polygon(sc([(x - 3.6, y), (x, y - 2.2), (x + 3.6, y), (x, y + 2.2)]), fill=(190, 170, 250, int(a * 0.55)), outline=VIOD + (a,))
        else:              # a feeding tentacle trailing off
            ex, ey = x + rnd.uniform(-7, 7), y + rnd.uniform(3, 8)
            bd.line(sc([(x, y), ((x + ex) / 2 + 2, (y + ey) / 2), (ex, ey)]), fill=(200, 160, 255, int(a * 0.7)), width=max(1, int(0.5 * S)))
        gd.ellipse(sc([(x - 4, y - 4), (x + 4, y + 4)]), fill=VIO + (int(120 * life),))
        if rnd.random() < 0.12:
            bd.ellipse(sc([(x + 2, y + 1), (x + 4.6, y + 3.6)]), fill=(250, 170, 200, 230), outline=(140, 60, 100, 230))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(2.6 * S)))
    im.alpha_composite(body)


def loop_path(rnd, cx, cy, turns, r0, r1, n=90):
    pts = []
    for k in range(n):
        t = k / (n - 1)
        a = t * turns * 2 * math.pi + rnd.uniform(-0.05, 0.05)
        r = r0 + (r1 - r0) * t
        pts.append((cx + math.cos(a) * r + t * 20 - 10, cy + math.sin(a) * r * 0.6))
    return pts


def zooids(seed, kind):
    rnd = random.Random(seed)
    im = new()
    if kind == 'loops':
        zooid_chain(im, loop_path(rnd, 64, 64, 1.5, 16, 46, 110), rnd)
    elif kind == 'straight':
        pts = spline([(6, 84), (34, 52), (66, 72), (96, 44), (122, 60)], 22)
        zooid_chain(im, pts, rnd, 0.1)
    else:
        zooid_chain(im, spline([(8, 44), (44, 26), (78, 44), (72, 74)], 18), rnd, 0.0)
        zooid_chain(im, spline([(46, 98), (84, 84), (120, 102)], 18), rnd, -0.2)
    return im


SNOW, SNOWD, SNOWHI = (206, 204, 196), (150, 148, 142), (240, 238, 232)


def heap(im, rnd, cx, cy, rx, ry, a=235):
    blurred(im, lambda d: d.ellipse(sc([(cx - rx + 2, cy - ry * 0.4 + 3), (cx + rx + 2, cy + ry + 3)]), fill=(10, 10, 16, 120)), 2.4)
    lay = new(); ld = ImageDraw.Draw(lay)
    for _ in range(9):
        bx, by = cx + rnd.uniform(-0.55, 0.55) * rx, cy + rnd.uniform(-0.45, 0.45) * ry
        brx, bry = rx * rnd.uniform(0.35, 0.6), ry * rnd.uniform(0.45, 0.75)
        ld.ellipse(sc([(bx - brx, by - bry), (bx + brx, by + bry)]), fill=SNOW + (a,))
    lay = lay.filter(ImageFilter.GaussianBlur(2.4 * S))
    im.alpha_composite(lay)
    hi = new(); hd = ImageDraw.Draw(hi)
    for _ in range(4):
        bx, by = cx + rnd.uniform(-0.5, 0.3) * rx, cy - ry * rnd.uniform(0.2, 0.5)
        hd.ellipse(sc([(bx - rx * 0.25, by - ry * 0.2), (bx + rx * 0.25, by + ry * 0.2)]), fill=SNOWHI + (120,))
    im.alpha_composite(hi.filter(ImageFilter.GaussianBlur(2.6 * S)))
    d = ImageDraw.Draw(im)
    for _ in range(int(rx * ry / 6)):
        x, y = cx + rnd.uniform(-rx, rx) * 0.9, cy + rnd.uniform(-ry, ry) * 0.9
        if ((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2 > 0.8: continue
        r = rnd.uniform(0.3, 0.8)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(SNOWHI if rnd.random() < 0.5 else SNOWD) + (200,))
    # flakes still settling round it
    for _ in range(18):
        x, y = cx + rnd.uniform(-rx * 1.6, rx * 1.6), cy + rnd.uniform(-ry * 2.2, ry * 1.4)
        r = rnd.uniform(0.3, 0.7)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SNOWHI + (rnd.randint(110, 200),))


def snow(seed, kind):
    rnd = random.Random(seed)
    im = new()
    if kind == 'stone':
        shadow(im, 78, 70, 20, 12, 120)
        d = ImageDraw.Draw(im)
        d.polygon(sc([(60, 66), (70, 50), (90, 48), (100, 62), (94, 76), (68, 78)]), fill=(54, 54, 62, 255), outline=OL)
        d.polygon(sc([(66, 60), (72, 52), (88, 52)]), fill=(80, 80, 90, 255))
        heap(im, rnd, 50, 76, 30, 14)
        heap(im, rnd, 92, 82, 14, 7)
    elif kind == 'drift':
        heap(im, rnd, 64, 66, 52, 16)
        d = ImageDraw.Draw(im)
        # a sea pig walked over it: a double row of dimples
        for k in range(9):
            x = 20 + k * 11; y = 56 + k * 2.6
            for o in (-4, 4):
                d.ellipse(sc([(x - 2, y + o - 1.5), (x + 2, y + o + 1.5)]), fill=(110, 108, 104, 240))
    else:
        for (x, y, rx, ry) in ((36, 52, 16, 9), (80, 46, 12, 7), (62, 80, 22, 11), (100, 78, 10, 6)):
            heap(im, rnd, x, y, rx, ry)
    return im


F = 'ShedZooids'
for k in (F,): os.makedirs(os.path.join(ROOT, k), exist_ok=True)
save(zooids(1, 'loops'), F, F + 'A'); save(zooids(2, 'straight'), F, F + 'B'); save(zooids(3, 'two'), F, F + 'C')
F = 'SnowMounds'
save(snow(4, 'stone'), F, F + 'A'); save(snow(5, 'drift'), F, F + 'B'); save(snow(6, 'heaps'), F, F + 'C')
print('ok')
