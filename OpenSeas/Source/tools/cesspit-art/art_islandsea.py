# Round 390 of the perfect cesspit: the lighthouse island's turf and the sea round it (Graphic_Random, 128x128).
#   IslandThrift/IslandThrift{A,B,C}.png   on the island's turf: a cushion of sea thrift in pink flower; a gull's nest of
#                                          wrack and feathers with three speckled eggs; a lichened boulder, orange and
#                                          grey-green, with a gull's feather caught against it
#   Oarweed/Oarweed{A,B,C}.png             out on the sea floor off the shore: a holdfast of oarweed gripping a stone, its
#                                          long brown fronds split into fingers and lying over in the current; a second with
#                                          a purple urchin in its roots; a third with a red starfish across it
#   python art_islandsea.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


# ---------------------------------------------------------------- the island's turf
def thrift(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64, 66
    shadow(im, cx, cy, 34, 24)
    d = ImageDraw.Draw(im)
    # the cushion: a dome of fine dark-green grassy leaves
    d.ellipse(sc([(cx - 34, cy - 24), (cx + 34, cy + 24)]), fill=(64, 96, 52, 255), outline=OL)
    for k in range(260):
        a = rnd.uniform(0, 6.28); r = 32 * math.sqrt(rnd.random())
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.7
        l = rnd.uniform(2, 4); b = rnd.uniform(-2.6, -0.5)
        col = lerp((50, 80, 40, 255), (130, 160, 90, 255), (cy - y + 24) / 48.0)
        d.line(sc([(x, y), (x + math.cos(b) * l * 0.5, y + math.sin(b) * l)]), fill=col, width=max(1, int(0.7 * S)))
    # the flower heads on their stalks, pink pompoms
    for k in range(26):
        a = rnd.uniform(0, 6.28); r = 28 * math.sqrt(rnd.random())
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.7 - 6
        d.line(sc([(x, y + 6), (x + rnd.uniform(-1, 1), y)]), fill=(80, 100, 60, 255), width=max(1, int(0.7 * S)))
        rr = rnd.uniform(3.2, 4.6)
        d.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), fill=(226, 120, 170, 255), outline=(150, 60, 100, 255), width=max(1, int(0.6 * S)))
        for j in range(5):
            aa = rnd.uniform(0, 6.28)
            d.ellipse(sc([(x + math.cos(aa) * rr * 0.5 - 0.9, y + math.sin(aa) * rr * 0.5 - 0.9), (x + math.cos(aa) * rr * 0.5 + 0.9, y + math.sin(aa) * rr * 0.5 + 0.9)]), fill=(250, 190, 220, 255))
    return im


def nest(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64, 66
    shadow(im, cx, cy, 36, 26)
    d = ImageDraw.Draw(im)
    # a rough ring of wrack, dried grass and a feather or two
    d.ellipse(sc([(cx - 36, cy - 26), (cx + 36, cy + 26)]), fill=(96, 80, 52, 255), outline=OL)
    for k in range(140):
        a = rnd.uniform(0, 6.28); r = rnd.uniform(18, 34)
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.72
        b = a + math.pi / 2 + rnd.uniform(-0.5, 0.5); l = rnd.uniform(5, 11)
        col = rnd.choice([(150, 126, 80, 255), (120, 100, 60, 255), (70, 60, 36, 255), (176, 156, 106, 255), (60, 80, 50, 255)])
        d.line(sc([(x, y), (x + math.cos(b) * l, y + math.sin(b) * l * 0.72)]), fill=col, width=max(1, int(1.0 * S)))
    d.ellipse(sc([(cx - 20, cy - 14), (cx + 20, cy + 14)]), fill=(70, 56, 34, 255))
    blurred(im, lambda dd: dd.ellipse(sc([(cx - 20, cy - 14), (cx + 20, cy + 14)]), fill=(30, 22, 12, 120)), 2)
    d = ImageDraw.Draw(im)
    # three speckled olive eggs
    for (x, y, a) in ((cx - 7, cy - 3, 0.3), (cx + 7, cy - 4, -0.4), (cx, cy + 6, 1.2)):
        egg = []
        for i in range(40):
            t = 2 * math.pi * i / 40
            r = 7.5 * (1 + 0.15 * math.cos(t))
            ex, ey = math.cos(t) * r, math.sin(t) * r * 0.72
            egg.append((x + ex * math.cos(a) - ey * math.sin(a), y + ex * math.sin(a) + ey * math.cos(a)))
        d.polygon(sc(egg), fill=(178, 170, 120, 255), outline=OL)
        for k in range(9):
            sx, sy = x + rnd.uniform(-5, 5), y + rnd.uniform(-3.5, 3.5)
            rr = rnd.uniform(0.6, 1.4)
            d.ellipse(sc([(sx - rr, sy - rr), (sx + rr, sy + rr)]), fill=(70, 56, 36, 255))
        d.ellipse(sc([(x - 4, y - 4), (x - 1, y - 2)]), fill=(230, 226, 196, 230))
    # a white feather across the rim
    feather(d, cx + 20, cy - 22, 2.4, 22, rnd)
    return im


def feather(d, x, y, a, l, rnd):
    ca, sa = math.cos(a), math.sin(a)
    for k in range(18):
        t = k / 17.0
        px, py = x + ca * l * t, y + sa * l * t
        w = 5 * math.sin(t * math.pi) + 1
        for s in (1, -1):
            d.line(sc([(px, py), (px + (-sa * s * w + ca * 2), py + (ca * s * w + sa * 2))]), fill=(244, 244, 238, 255), width=max(1, int(0.9 * S)))
    d.line(sc([(x - ca * 3, y - sa * 3), (x + ca * l, y + sa * l)]), fill=(170, 170, 160, 255), width=max(1, int(0.8 * S)))
    d.line(sc([(x + ca * l * 0.8 - sa * 1, y + sa * l * 0.8 + ca * 1), (x + ca * l, y + sa * l)]), fill=(80, 80, 86, 255), width=max(1, int(1.4 * S)))


def boulder(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64, 64
    shadow(im, cx, cy + 4, 38, 26, 130)
    pts = []
    for i in range(14):
        a = 2 * math.pi * i / 14
        r = rnd.uniform(0.86, 1.06)
        pts.append((cx + math.cos(a) * 36 * r, cy + math.sin(a) * 26 * r))
    d = ImageDraw.Draw(im)
    d.polygon(sc(pts), fill=(124, 124, 120, 255), outline=OL)
    lay = new(); ld = ImageDraw.Draw(lay)
    ld.ellipse(sc([(cx - 30, cy - 26), (cx + 14, cy + 2)]), fill=(176, 176, 168, 200))
    ld.ellipse(sc([(cx - 6, cy + 2), (cx + 36, cy + 26)]), fill=(70, 70, 70, 200))
    lay = lay.filter(ImageFilter.GaussianBlur(5 * S))
    m = Image.new('L', (W, W), 0); ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    lay.putalpha(ImageChops.multiply(lay.split()[3], m)); im.alpha_composite(lay)
    # the lichens: crusts of orange and grey-green, in rosettes
    lay = new(); ld = ImageDraw.Draw(lay)
    for k in range(26):
        x, y = cx + rnd.uniform(-30, 30), cy + rnd.uniform(-20, 18)
        col = rnd.choice([(230, 140, 40, 255), (240, 170, 50, 255), (160, 176, 120, 255), (190, 200, 150, 255)])
        for j in range(8):
            rr = rnd.uniform(0.9, 2.2)
            ox, oy = rnd.uniform(-3, 3), rnd.uniform(-2.4, 2.4)
            ld.ellipse(sc([(x + ox - rr, y + oy - rr), (x + ox + rr, y + oy + rr)]), fill=col)
    lay.putalpha(ImageChops.multiply(lay.split()[3], m)); im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.polygon(sc(pts), outline=OL, width=int(1.0 * S))
    d.line(sc([(cx - 10, cy - 18), (cx - 4, cy - 6), (cx - 8, cy + 4)]), fill=(60, 60, 58, 255), width=int(1.0 * S))
    feather(d, cx + 22, cy + 16, -0.5, 20, rnd)
    return im


# ---------------------------------------------------------------- oarweed on the sea floor
OW, OW2, OWL = (120, 92, 40, 255), (78, 58, 26, 255), (176, 146, 76, 255)


def oarweed(seed, extra):
    rnd = random.Random(seed)
    im = new()
    # the stone it grips, and its holdfast of rooty branching claws
    sx, sy = 40, 78
    shadow(im, sx, sy, 16, 10, 120)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(sx - 16, sy - 10), (sx + 16, sy + 10)]), fill=(110, 110, 112, 255), outline=OL)
    d.ellipse(sc([(sx - 12, sy - 9), (sx + 4, sy - 1)]), fill=(150, 150, 150, 255))
    for k in range(9):
        a = math.pi * (0.1 + k * 0.1) + math.pi
        pts = spline([(sx, sy - 2), (sx + math.cos(a) * 8, sy + math.sin(a) * 6 - 2), (sx + math.cos(a) * 15, sy + math.sin(a) * 10 + 4)], 6)
        d.line(sc(pts), fill=OL, width=int(3 * S), joint='curve')
        d.line(sc(pts), fill=OW2, width=int(1.8 * S), joint='curve')
    # the stipe, then the blade lying over in the current, split into long fingers
    stipe = spline([(sx, sy - 4), (sx + 6, sy - 16), (sx + 14, sy - 24)], 8)
    d.line(sc(stipe), fill=OL, width=int(4.4 * S), joint='curve')
    d.line(sc(stipe), fill=OW, width=int(3 * S), joint='curve')
    bx, by = sx + 14, sy - 24
    n = 6
    sway = rnd.uniform(-0.15, 0.15)
    for k in range(n):
        a = -0.95 + k * 0.2 + sway
        l = rnd.uniform(58, 74)
        pts = spline([(bx, by), (bx + math.cos(a) * l * 0.3, by + math.sin(a) * l * 0.3 + 2), (bx + math.cos(a + 0.2) * l * 0.65, by + math.sin(a + 0.2) * l * 0.65 + 6), (bx + math.cos(a + 0.35) * l, by + math.sin(a + 0.35) * l + 10)], 8)
        poly = ribbon(pts, 11, 5)
        d.polygon(sc(poly), fill=lerp(OW, OWL, k / float(n)), outline=OL)
        d.line(sc(pts[2:-2]), fill=lerp(OWL, (220, 196, 120, 255), 0.4), width=max(1, int(0.8 * S)))
    if extra == 'urchin':
        ux, uy = sx - 14, sy + 6
        shadow(im, ux, uy, 9, 7, 100)
        d = ImageDraw.Draw(im)
        for k in range(28):
            a = 2 * math.pi * k / 28
            d.line(sc([(ux, uy), (ux + math.cos(a) * 12, uy + math.sin(a) * 10)]), fill=(90, 40, 110, 255), width=max(1, int(1.0 * S)))
        d.ellipse(sc([(ux - 7, uy - 6), (ux + 7, uy + 6)]), fill=(120, 60, 140, 255), outline=OL)
        d.ellipse(sc([(ux - 4, uy - 4), (ux, uy - 1)]), fill=(180, 120, 196, 255))
    if extra == 'star':
        tx, ty = sx + 6, sy + 10
        pts = []
        for i in range(10):
            a = -math.pi / 2 + math.pi * i / 5 + 0.3
            r = 13 if i % 2 == 0 else 5
            pts.append((tx + math.cos(a) * r, ty + math.sin(a) * r))
        shadow(im, tx, ty, 11, 9, 100)
        d = ImageDraw.Draw(im)
        d.polygon(sc(spline(pts + [pts[0]], 4)), fill=(214, 70, 50, 255), outline=OL)
        for i in range(0, 10, 2):
            a = -math.pi / 2 + math.pi * i / 5 + 0.3
            for j in range(3):
                r = 3 + j * 3
                d.ellipse(sc([(tx + math.cos(a) * r - 0.8, ty + math.sin(a) * r - 0.8), (tx + math.cos(a) * r + 0.8, ty + math.sin(a) * r + 0.8)]), fill=(250, 200, 150, 255))
    return im


F = 'IslandThrift'
save(thrift(1), F, F + 'A'); save(nest(2), F, F + 'B'); save(boulder(3), F, F + 'C')
F = 'Oarweed'
save(oarweed(4, None), F, F + 'A'); save(oarweed(5, 'urchin'), F, F + 'B'); save(oarweed(6, 'star'), F, F + 'C')
