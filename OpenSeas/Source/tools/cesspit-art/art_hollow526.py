# Round 526 of the perfect cesspit: the moonlit hollow's sunlit crater floors and grey plain (PitPlacesH.cs, HollowLayout).
#   ImpactGlass A/B/C   a splash of brighter dust with bottle-green and black glass on it: beads, dumbbells, tailed
#                       teardrops, threads, and a little pool of it set glossy
#   RoverTracks A/B/C   two parallel ruts in the grey dust, a cart's width apart, chevron tread in the bottom of them,
#                       the dust pushed up bright along their edges; one has a bolt shaken loose
#   128x128 each, drawn at 4x and brought down.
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




GL = [(40, 96, 60, 255), (28, 70, 44, 255), (60, 120, 70, 255), (20, 30, 26, 255), (70, 110, 50, 255)]


def bead(d, x, y, r, col):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col, outline=OL, width=max(1, int(0.4 * S)))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x - r * 0.05, y - r * 0.15)]), fill=(210, 240, 210, 230))


def impact(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    # the splash of brighter dust it lies in, with a few rays
    blurred_on(im, lambda d: d.ellipse(sc([(cx - 40, cy - 32), (cx + 40, cy + 32)]), fill=(240, 234, 214, 110)), 5, (240, 234, 214))
    for k in range(7):
        a = rnd.uniform(0, 2 * math.pi); L = rnd.uniform(36, 56)
        blurred_on(im, lambda d, a=a, L=L: d.line(sc([(cx, cy), (cx + math.cos(a) * L, cy + math.sin(a) * L * 0.85)]), fill=(244, 240, 222, 120), width=int(4 * S)), 2, (244, 240, 222))
    d = ImageDraw.Draw(im)
    # a little pool, set glossy
    if seed % 3 != 2:
        px, py = cx + rnd.uniform(-10, 10), cy + rnd.uniform(-6, 6)
        pool = spline([(px - 14, py), (px - 8, py - 8), (px + 6, py - 9), (px + 15, py - 2), (px + 10, py + 7), (px - 4, py + 8), (px - 14, py)], 6)
        lay = new(); ld = ImageDraw.Draw(lay)
        ld.polygon(sc(pool), fill=(26, 60, 38, 255), outline=OL)
        ld.polygon(sc([(px - 9, py - 3), (px - 4, py - 6), (px + 4, py - 6), (px - 2, py - 3)]), fill=(120, 190, 140, 200))
        ld.line(sc([(px + 6, py + 3), (px + 10, py + 1)]), fill=(150, 210, 160, 200), width=int(0.9 * S))
        drop_shadow(im, lay, 60)
    d = ImageDraw.Draw(im)
    # beads, dumbbells, teardrops with tails, threads
    for k in range(28):
        a = rnd.uniform(0, 2 * math.pi); r = 6 + abs(rnd.gauss(0, 18))
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.8
        if not (8 < x < 120 and 8 < y < 120): continue
        col = rnd.choice(GL)
        kind = rnd.random()
        if kind < 0.5:
            bead(d, x, y, rnd.uniform(1.4, 2.6), col)
        elif kind < 0.7:                                                                                     # a dumbbell
            b = rnd.uniform(0, math.pi); L = rnd.uniform(2.5, 4)
            d.line(sc([(x - math.cos(b) * L, y - math.sin(b) * L), (x + math.cos(b) * L, y + math.sin(b) * L)]), fill=OL, width=int(2.2 * S))
            d.line(sc([(x - math.cos(b) * L, y - math.sin(b) * L), (x + math.cos(b) * L, y + math.sin(b) * L)]), fill=col, width=int(1.4 * S))
            bead(d, x - math.cos(b) * L, y - math.sin(b) * L, 1.6, col); bead(d, x + math.cos(b) * L, y + math.sin(b) * L, 1.6, col)
        elif kind < 0.9:                                                                                     # a teardrop with its tail, pointing out
            tx, ty = x + math.cos(a) * 6, y + math.sin(a) * 5
            d.line(sc([(x, y), (tx, ty)]), fill=col, width=int(0.8 * S))
            bead(d, x, y, rnd.uniform(1.8, 2.4), col)
        else:                                                                                                # a thread
            pts = [(x, y)]
            for j in range(4): pts.append((pts[-1][0] + rnd.uniform(-3, 3), pts[-1][1] + rnd.uniform(-3, 3)))
            d.line(sc(pts), fill=(30, 50, 36, 255), width=int(0.8 * S))
    return im


def ruts(seed):
    rnd = random.Random(seed)
    im = new()
    ang = rnd.uniform(-0.5, 0.5)
    bend = rnd.uniform(-10, 10)
    def track(off):
        pts = []
        for k in range(13):
            t = k / 12.0
            x = 4 + 120 * t
            y = 64 + off + math.tan(ang) * (x - 64) + bend * math.sin(t * math.pi)
            pts.append((x, y))
        return pts
    for off in (-13, 13):
        pts = track(off)
        blurred_on(im, lambda d, pts=pts: d.line(sc([(x, y - 3.2) for x, y in pts]), fill=(246, 240, 222, 170), width=int(2.2 * S)), 0.8, (246, 240, 222))   # the pushed-up edge
        blurred_on(im, lambda d, pts=pts: d.line(sc([(x, y + 3.2) for x, y in pts]), fill=(246, 240, 222, 130), width=int(2.0 * S)), 0.8, (246, 240, 222))
        blurred_on(im, lambda d, pts=pts: d.line(sc(pts), fill=(120, 112, 98, 190), width=int(5.4 * S)), 0.6, (120, 112, 98))                             # the rut
        d = ImageDraw.Draw(im)
        for k in range(1, len(pts) - 1):                                                                    # the chevrons
            x0, y0 = pts[k - 1]; x1, y1 = pts[k + 1]
            for j in range(3):
                t = j / 3.0
                x, y = pts[k][0] + (x1 - x0) * t * 0.33, pts[k][1] + (y1 - y0) * t * 0.33
                a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a); fx, fy = math.cos(a), math.sin(a)
                d.line(sc([(x + nx * 2.2 - fx * 1.6, y + ny * 2.2 - fy * 1.6), (x, y), (x - nx * 2.2 - fx * 1.6, y - ny * 2.2 - fy * 1.6)]), fill=(84, 78, 68, 220), width=int(0.7 * S))
    d = ImageDraw.Draw(im)
    if seed % 3 == 2:                                                                                       # a bolt, shaken loose
        bx, by = 64 + rnd.uniform(-20, 20), 64 + rnd.uniform(-4, 4)
        shadow(im, bx, by, 5, 3, 90)
        d = ImageDraw.Draw(im)
        d.line(sc([(bx - 5, by + 1), (bx + 3, by - 1)]), fill=OL, width=int(2.6 * S))
        d.line(sc([(bx - 5, by + 1), (bx + 3, by - 1)]), fill=(176, 180, 186, 255), width=int(1.6 * S))
        d.polygon(sc([(bx + 3, by - 3.5), (bx + 6, by - 3), (bx + 6.5, by + 1), (bx + 3.5, by + 1.5)]), fill=(150, 154, 160, 255), outline=OL)
    return im


for i, L in enumerate('ABC'):
    save(impact(5260 + i), 'ImpactGlass', 'ImpactGlass' + L)
    save(ruts(5263 + i), 'RoverTracks', 'RoverTracks' + L)
print('ok')
