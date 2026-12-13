# Round 416, the drowned garden: clippings under the clipped weed where the topiary has been kept, and snail trails
# silvering the weedbeds, a garden snail at the end of some of them.
#   python art_gardenclip.py "<staged Textures>/OpenSeas/Cesspit/Features"
#                         under them, like a lamprey's, lying where they fell, pale and ridged, some whole, some split,
#                         one still sharp enough to cut
#   BreathPores A/B/C     out in the open lanes between the rows: pores in the black floor that breathe, a ring of
#                         dull pink, puckered tissue round each dark mouth, the warm water shimmering up out of it
#                         with a string of bubbles
#   128x128 each, drawn at 4x and brought down.
#   python art_mawcaps.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


SILT = (120, 112, 92)
WEED = (70, 90, 60)


def sprig(d, x, y, a, L, rnd):
    # a clipped sprig: a short brown stem, cut square at one end, leaves in pairs along it
    ex, ey = x + math.cos(a) * L, y + math.sin(a) * L
    d.line(sc([(x, y), (ex, ey)]), fill=(40, 30, 20, 255), width=int(1.8 * S))
    d.line(sc([(x, y), (ex, ey)]), fill=(118, 86, 54, 255), width=int(1.0 * S))
    d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=(214, 196, 150, 255))
    for k in range(1, 5):
        t = k / 4.6
        px, py = x + (ex - x) * t, y + (ey - y) * t
        for s in (-1, 1):
            la = a + s * rnd.uniform(0.7, 1.1)
            lx, ly = px + math.cos(la) * 4.0, py + math.sin(la) * 4.0
            pts = [(px, py), (px + math.cos(la - 0.5) * 2.4, py + math.sin(la - 0.5) * 2.4), (lx, ly), (px + math.cos(la + 0.5) * 2.4, py + math.sin(la + 0.5) * 2.4)]
            col = lerp((44, 92, 46), (96, 140, 64), rnd.random())
            d.polygon(sc(pts), fill=col + (255,), outline=(24, 40, 22, 255))


def clippings(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    blurred(im, lambda d: d.ellipse(sc([(cx - 34, cy - 24), (cx + 34, cy + 26)]), fill=(30, 40, 24, 60)), 5)
    d = ImageDraw.Draw(im)
    # a scatter of loose leaves first, then the sprigs on top, heaped toward the middle
    for _ in range(40):
        a = rnd.uniform(0, 2 * math.pi); r = abs(rnd.gauss(0, 20))
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.75
        if not (12 < x < 116 and 12 < y < 116): continue
        la = rnd.uniform(0, 2 * math.pi)
        pts = [(x, y), (x + math.cos(la - 0.5) * 2.8, y + math.sin(la - 0.5) * 2.8), (x + math.cos(la) * 4.6, y + math.sin(la) * 4.6), (x + math.cos(la + 0.5) * 2.8, y + math.sin(la + 0.5) * 2.8)]
        col = lerp((60, 100, 50), (150, 150, 70), rnd.random())
        d.polygon(sc(pts), fill=col + (255,), outline=(24, 40, 22, 255))
    for _ in range(rnd.randint(9, 13)):
        a = rnd.uniform(0, 2 * math.pi); r = abs(rnd.gauss(0, 13))
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.75
        sprig(d, x, y, rnd.uniform(0, 2 * math.pi), rnd.uniform(14, 21), rnd)
    return im


def shell(d, x, y, r, a, rnd):
    # a garden snail: grey body out ahead, two eyestalks, a brown banded spiral shell
    hx, hy = x + math.cos(a) * r * 1.5, y + math.sin(a) * r * 1.5
    tx, ty = x - math.cos(a) * r * 0.9, y - math.sin(a) * r * 0.9
    d.line(sc([(tx, ty), (hx, hy)]), fill=(40, 38, 34, 255), width=int(r * 1.0 * S))
    d.line(sc([(tx, ty), (hx, hy)]), fill=(150, 142, 128, 255), width=int(r * 0.7 * S))
    for s in (-1, 1):
        ex, ey = hx + math.cos(a + s * 0.45) * r * 0.9, hy + math.sin(a + s * 0.45) * r * 0.9
        d.line(sc([(hx, hy), (ex, ey)]), fill=(110, 104, 94, 255), width=max(1, int(0.5 * S)))
        d.ellipse(sc([(ex - 0.5, ey - 0.5), (ex + 0.5, ey + 0.5)]), fill=(30, 28, 26, 255))
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(150, 104, 56, 255), outline=(40, 28, 18, 255), width=int(0.8 * S))
    pts = []
    for k in range(60):
        t = k / 59.0
        th = a + t * 3 * math.pi
        rr = r * (1 - t * 0.9)
        pts.append((x + math.cos(th) * rr * 0.85, y + math.sin(th) * rr * 0.85))
    d.line(sc(pts), fill=(70, 46, 24, 255), width=max(1, int(0.8 * S)), joint='curve')
    d.arc(sc([(x - r * 0.75, y - r * 0.75), (x + r * 0.75, y + r * 0.75)]), 200, 280, fill=(220, 180, 120, 255), width=max(1, int(0.8 * S)))


def snail_trail(seed, with_snail):
    rnd = random.Random(seed)
    im = new()
    pts = [(rnd.uniform(18, 30), rnd.uniform(24, 104))]
    a = rnd.uniform(-0.6, 0.6)
    for i in range(9):
        a += rnd.uniform(-0.9, 0.9)
        a = max(-1.4, min(1.4, a))
        x, y = pts[-1]
        nx, ny = x + math.cos(a) * 9.5, y + math.sin(a) * 9.5
        if not 20 < ny < 108: a = -a * 0.6; ny = y + math.sin(a) * 9.5
        pts.append((min(nx, 104), ny))
    line = spline(pts, 10)
    # the trail: a dull wet stripe, a silver sheen down it that catches the light in places
    blurred(im, lambda d: d.line(sc(line), fill=(60, 66, 60, 90), width=int(4.2 * S), joint='curve'), 0.8)
    d = ImageDraw.Draw(im)
    d.line(sc(line), fill=(196, 206, 214, 150), width=int(2.4 * S), joint='curve')
    for i in range(0, len(line) - 8, 7):
        seg = line[i:i + 4]
        d.line(sc(seg), fill=(245, 250, 255, 230), width=int(0.9 * S), joint='curve')
    if with_snail:
        x0, y0 = line[-2]; x1, y1 = line[-1]
        shell(d, x1, y1, 6.6, math.atan2(y1 - y0, x1 - x0), rnd)
    return im


for i, s in enumerate('ABC'):
    save(clippings(4160 + i), 'Clippings', 'Clippings' + s)
    save(snail_trail(4170 + i, i != 1), 'SnailTrail', 'SnailTrail' + s)
print('ok')
