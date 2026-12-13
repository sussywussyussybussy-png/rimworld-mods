# The Steeple Crab (PitSteepleCrab.cs), the sunken city's leviathan:
#   Fish_Pit_SteepleCrab     a hermit crab as big as a house carrying the drowned town's church steeple on its back: a
#                            stone tower lying base-forward with a stopped clock and the bell in its belfry, a slate
#                            spire and a weathercock; out of the base its head, eyestalks, a great banded claw and a
#                            small one, and jointed walking legs banded red and cream
#   Cesspit/PitSteepleBell.png   its trophy: the bell in a frame of black oak, bronze gone green, barnacled, cracked
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_steeplecrab.py "<mod>/Textures/OpenSeas"
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_layersixlife.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
W = 224
OL = (10, 12, 14, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))


def outlined(im, w=1.8):
    # a thick dark outline round everything drawn, under it
    a = im.split()[3].point(lambda v: 255 if v > 40 else 0)
    k = int(w * S) * 2 + 1
    grown = a.filter(ImageFilter.MaxFilter(k if k % 2 else k + 1))
    out = Image.new('RGBA', im.size, OL)
    out.putalpha(grown)
    out.alpha_composite(im)
    return out


def fit(im, pad=6):
    bb = im.getbbox()
    x0, y0, x1, y1 = bb
    side = max(x1 - x0, y1 - y0) + pad * 2 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop(bb), ((side - (x1 - x0)) // 2, (side - (y1 - y0)) // 2))
    return out.resize((W * S, W * S), Image.LANCZOS)


def save_all(name, east, north, flip=False):
    # east must face right (head to the right); flip=True for a side view drawn head to the left
    e, n = fit(east), fit(north)
    if flip: e = e.transpose(Image.FLIP_LEFT_RIGHT)
    e.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_east.png'))
    n.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_north.png'))
    n.transpose(Image.FLIP_TOP_BOTTOM).resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_south.png'))
    e.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'Fish', name + '.png'))


def shade(im, mask, col, blur):
    # a soft tone laid over the drawing, kept inside it
    g = Image.new('RGBA', im.size, col[:3] + (0,))
    m = mask.filter(ImageFilter.GaussianBlur(blur * S))
    m = ImageChops.multiply(m, im.split()[3])
    g.putalpha(m.point(lambda v: int(v * col[3] / 255)))
    im.alpha_composite(g)


def eye(d, x, y, r, iris=(40, 30, 20, 255)):
    d.ellipse(sc([(x - r - 0.8, y - r - 0.8), (x + r + 0.8, y + r + 0.8)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(236, 226, 170, 255))
    d.ellipse(sc([(x - r * 0.62, y - r * 0.62), (x + r * 0.62, y + r * 0.62)]), fill=iris)
    d.ellipse(sc([(x - r * 0.55, y - r * 0.75), (x - r * 0.1, y - r * 0.3)]), fill=(255, 255, 255, 230))

def seg_body(d, spine, widths, fills, outline_w=0.9, bands=None):
    """A shrimp's abdomen as a tube along a spine of points (tail first), its width given at each point, with a line
    across at every joint and the plates shaded alternately."""
    top, bot = [], []
    for i in range(len(spine)):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(len(spine) - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0)
        nx, ny = -math.sin(a), math.cos(a)
        w = widths[i] / 2.0
        top.append((spine[i][0] - nx * w, spine[i][1] - ny * w)); bot.append((spine[i][0] + nx * w, spine[i][1] + ny * w))
    for i in range(len(spine) - 1):
        d.polygon(sc([top[i], top[i + 1], bot[i + 1], bot[i]]), fill=fills[i % len(fills)])
    d.line(sc(top), fill=OL, width=int(outline_w * S), joint='curve')
    d.line(sc(bot), fill=OL, width=int(outline_w * S), joint='curve')
    d.line(sc([top[0], bot[0]]), fill=OL, width=int(outline_w * S))
    for i in range(1, len(spine) - 1):
        d.line(sc([top[i], bot[i]]), fill=(0, 0, 0, 90), width=int(0.8 * S))
    return top, bot


def feeler(d, pts, col, w=1.2):
    d.line(sc(pts), fill=OL, width=int((w + 1.0) * S), joint='curve')
    d.line(sc(pts), fill=col, width=int(w * S), joint='curve')


def curve(p0, p1, p2, n=24):
    out = []
    for i in range(n + 1):
        t = i / n
        out.append(((1 - t) ** 2 * p0[0] + 2 * (1 - t) * t * p1[0] + t * t * p2[0], (1 - t) ** 2 * p0[1] + 2 * (1 - t) * t * p1[1] + t * t * p2[1]))
    return out


def blob(cx, cy, rx, ry, n=90, wob=None):
    pts = []
    for i in range(n):
        a = 2 * math.pi * i / n
        k = 1.0 if wob is None else wob(a)
        pts.append((cx + rx * math.cos(a) * k, cy + ry * math.sin(a) * k))
    return pts


def mask_of(pts):
    m = Image.new('L', (W * S, W * S), 0)
    ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    return m


def smooth(ps, n=6):
    out = []
    for i in range(len(ps) - 1):
        out += curve(ps[i], ((ps[i][0] + ps[i + 1][0]) / 2, (ps[i][1] + ps[i + 1][1]) / 2), ps[i + 1], n)
    return out


def tube(spine, widths):
    # the outline of a body along a spine of points, its width given at each
    top, bot = [], []
    for i in range(len(spine)):
        x0, y0 = spine[max(0, i - 1)]; x1, y1 = spine[min(len(spine) - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        top.append((spine[i][0] - nx * widths[i] / 2, spine[i][1] - ny * widths[i] / 2))
        bot.append((spine[i][0] + nx * widths[i] / 2, spine[i][1] + ny * widths[i] / 2))
    return top, bot


def mottle(im, body_pts, rnd, n, cols, rmin, rmax, blur=1.2):
    m = new(); md = ImageDraw.Draw(m)
    xs = [p[0] for p in body_pts]; ys = [p[1] for p in body_pts]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        r = rnd.uniform(rmin, rmax)
        md.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=rnd.choice(cols))
    m = m.filter(ImageFilter.GaussianBlur(blur * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body_pts)))
    im.alpha_composite(m)


def tubei(spine, ws):
    # tube() with the widths given at a few points and spread along the spine
    n = len(spine)
    out = []
    for i in range(n):
        f = i / max(1, n - 1) * (len(ws) - 1); k = min(int(f), len(ws) - 2)
        out.append(ws[k] + (ws[k + 1] - ws[k]) * (f - k))
    return tube(spine, out)


def glow_of(im, col, blur, gain=1.0):
    a = im.split()[3].filter(ImageFilter.GaussianBlur(blur * S)).point(lambda v: min(255, int(v * gain)))
    g = Image.new('RGBA', im.size, col[:3] + (0,))
    g.putalpha(a)
    return g


def spline(ps, n=10):
    # a Catmull-Rom curve through the points
    out = []
    P = [ps[0]] + list(ps) + [ps[-1]]
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]
        for k in range(n):
            t = k / n
            t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in (0, 1)))
    out.append(ps[-1])
    return out






# ---------------------------------------------------------------- the Steeple Crab
STN, STN2, STNL = (196, 176, 140, 255), (140, 122, 94, 255), (226, 212, 180, 255)
SLT, SLT2 = (70, 80, 100, 255), (110, 122, 146, 255)
CR, CR2, CRL = (196, 70, 52, 255), (120, 36, 28, 255), (240, 214, 180, 255)
BRZ, BRZ2 = (120, 160, 120, 255), (186, 140, 70, 255)


def rot(pts, cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + (x - cx) * ca - (y - cy) * sa, cy + (x - cx) * sa + (y - cy) * ca) for x, y in pts]


def leg(d, pts, w=4.2):
    # a jointed walking leg, banded
    for i in range(len(pts) - 1):
        col = CR if i % 2 == 0 else CRL
        d.line(sc([pts[i], pts[i + 1]]), fill=OL, width=int((w + 1.6) * S))
        d.line(sc([pts[i], pts[i + 1]]), fill=col, width=int(w * S))
        w *= 0.8
    for p in pts[1:-1]:
        d.ellipse(sc([(p[0] - 2, p[1] - 2), (p[0] + 2, p[1] + 2)]), fill=CR2)


def claw(d, x, y, a, size):
    # the great chela: a heavy palm and two fingers, red banded cream, toothed
    palm = rot(blob(x, y, size, size * 0.62), x, y, a)
    d.polygon(sc(palm), fill=CR, outline=OL)
    tip = (x + math.cos(a) * size * 2.0, y + math.sin(a) * size * 2.0)
    nx, ny = -math.sin(a), math.cos(a)
    f1 = [(x + math.cos(a) * size * 0.8 - nx * size * 0.5, y + math.sin(a) * size * 0.8 - ny * size * 0.5), (tip[0] - nx * size * 0.25, tip[1] - ny * size * 0.25), (x + math.cos(a) * size * 0.9, y + math.sin(a) * size * 0.9)]
    f2 = [(x + math.cos(a) * size * 0.8 + nx * size * 0.5, y + math.sin(a) * size * 0.8 + ny * size * 0.5), (tip[0] + nx * size * 0.45, tip[1] + ny * size * 0.45), (x + math.cos(a) * size * 0.95, y + math.sin(a) * size * 0.95)]
    d.polygon(sc(f1), fill=CR, outline=OL); d.polygon(sc(f2), fill=CRL, outline=OL)
    for k in range(5):
        t = 0.95 + k * 0.2
        px, py = x + math.cos(a) * size * t, y + math.sin(a) * size * t
        d.ellipse(sc([(px - 0.9, py - 0.9), (px + 0.9, py + 0.9)]), fill=(250, 240, 220, 255))
    for k in range(3):
        px, py = x + math.cos(a + 2.2) * size * 0.4 * (k - 1), y + math.sin(a + 2.2) * size * 0.4 * (k - 1)
        d.ellipse(sc([(px - 1.2, py - 1.2), (px + 1.2, py + 1.2)]), fill=CRL)


def steeple(im, x0, y0, L, W, a, rnd):
    """The church steeple lying along angle a, its open base at (x0, y0): a stone tower with a clock and a belfry with the
    bell in it, then the slate spire and the weathercock."""
    d = ImageDraw.Draw(im)
    tower_len = L * 0.62
    def P(u, v):  # u along the tower from the base, v across it
        return (x0 + math.cos(a) * u - math.sin(a) * v, y0 + math.sin(a) * u + math.cos(a) * v)
    tower = [P(0, -W / 2), P(tower_len, -W / 2), P(tower_len, W / 2), P(0, W / 2)]
    d.polygon(sc(tower), fill=STN)
    shade(im, mask_of(tower), STN2[:3] + (180,), 4)
    d = ImageDraw.Draw(im)
    # courses of the dressed stone
    for k in range(1, 12):
        u = tower_len * k / 12
        d.line(sc([P(u, -W / 2), P(u, W / 2)]), fill=(120, 104, 80, 150), width=max(1, int(0.6 * S)))
        for j in range(3):
            v = -W / 2 + W * (j + 0.5 + (k % 2) * 0.5) / 3
            if -W / 2 < v < W / 2: d.line(sc([P(u - tower_len / 12, v), P(u, v)]), fill=(120, 104, 80, 120), width=max(1, int(0.5 * S)))
    # the clock face, stopped
    cu = tower_len * 0.38
    c = P(cu, 0); r = W * 0.26
    d.ellipse(sc([(c[0] - r, c[1] - r), (c[0] + r, c[1] + r)]), fill=(236, 230, 210, 255), outline=OL)
    for h in range(12):
        aa = h * math.pi / 6
        d.line(sc([(c[0] + math.cos(aa) * r * 0.75, c[1] + math.sin(aa) * r * 0.75), (c[0] + math.cos(aa) * r * 0.9, c[1] + math.sin(aa) * r * 0.9)]), fill=OL, width=max(1, int(0.6 * S)))
    d.line(sc([c, (c[0] + math.cos(a + math.pi) * r * 0.7, c[1] + math.sin(a + math.pi) * r * 0.7)]), fill=OL, width=int(0.9 * S))
    d.line(sc([c, (c[0] + math.cos(a - 0.6) * r * 0.5, c[1] + math.sin(a - 0.6) * r * 0.5)]), fill=OL, width=int(1.2 * S))
    # the belfry: an arched opening with the bell hanging in it
    bu0, bu1 = tower_len * 0.62, tower_len * 0.92
    bel = [P(bu0, -W * 0.3), P(bu1, -W * 0.3), P(bu1, W * 0.3), P(bu0, W * 0.3)]
    d.polygon(sc(bel), fill=(30, 26, 30, 255), outline=OL)
    bc = P((bu0 + bu1) / 2, 0)
    bell = rot([(bc[0] - 6, bc[1] + 4), (bc[0] - 4, bc[1] - 4), (bc[0], bc[1] - 6), (bc[0] + 4, bc[1] - 4), (bc[0] + 6, bc[1] + 4), (bc[0] + 7.5, bc[1] + 6), (bc[0] - 7.5, bc[1] + 6)], bc[0], bc[1], a + math.pi / 2)
    d.polygon(sc(bell), fill=BRZ2, outline=OL)
    d.polygon(sc(tower), outline=OL, width=int(1.1 * S))
    # the spire of slates and the weathercock
    tip = P(L, 0)
    spire = [P(tower_len - 2, -W / 2 - 3), tip, P(tower_len - 2, W / 2 + 3)]
    d.polygon(sc(spire), fill=SLT)
    lay = new(); ld = ImageDraw.Draw(lay)
    for k in range(1, 9):
        u = tower_len + (L - tower_len) * k / 9
        half = (W / 2 + 3) * (1 - k / 9)
        ld.line(sc([P(u, -half), P(u, half)]), fill=SLT2, width=max(1, int(0.7 * S)))
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask_of(spire)))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spire), outline=OL, width=int(1.1 * S))
    d.line(sc([tip, P(L + 8, 0)]), fill=OL, width=int(1.4 * S))
    ck = P(L + 8, 0)
    d.polygon(sc(rot([(ck[0] - 4, ck[1]), (ck[0] + 3, ck[1] - 2), (ck[0] + 5, ck[1] - 5), (ck[0] + 4, ck[1] + 1), (ck[0] - 2, ck[1] + 2)], ck[0], ck[1], a + math.pi / 2)), fill=(170, 140, 60, 255), outline=OL)
    # barnacles and weed on the stone
    for _ in range(26):
        u, v = rnd.uniform(0, tower_len), rnd.uniform(-W / 2, W / 2)
        x, y = P(u, v); rr = rnd.uniform(0.8, 2)
        d.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), fill=rnd.choice([(230, 226, 210, 255), (90, 120, 70, 255)]), outline=(60, 56, 50, 255))
    return tower


def crab_side():
    rnd = random.Random(91)
    im = new(); d = ImageDraw.Draw(im)
    # the far legs
    for k, (x, y) in enumerate(((66, 128), (84, 132), (100, 134))):
        dx = (-1, 1, 1)[k]
        leg(d, [(x, y), (x + dx * 18, y + 10), (x + dx * 26, y + 36)], 4.0)
    # the steeple on its back, base forward, spire up and back
    steeple(im, 60, 112, 150, 44, -0.42, rnd)
    d = ImageDraw.Draw(im)
    # the crab's front out of the base of the tower: the head, eyestalks, the great claw and the little one
    head = blob(46, 116, 16, 13)
    d.polygon(sc(head), fill=CR, outline=OL)
    for (ex, ey) in ((40, 92), (50, 90)):
        d.line(sc([(44, 106), (ex, ey)]), fill=OL, width=int(3.4 * S)); d.line(sc([(44, 106), (ex, ey)]), fill=CRL, width=int(2 * S))
        d.ellipse(sc([(ex - 3.4, ey - 3.4), (ex + 3.4, ey + 3.4)]), fill=(20, 18, 24, 255), outline=OL)
    for k in range(2):
        feeler(d, [(38, 108), (20, 86 - k * 10), (6, 74 - k * 14)], CR2, 1.0)
    leg(d, [(52, 128), (38, 144), (24, 150)], 7)
    claw(d, 22, 150, 3.0, 14)
    leg(d, [(56, 126), (50, 150)], 4.4)
    claw(d, 50, 156, 1.7, 7)
    # the near legs
    for k, (x, y) in enumerate(((72, 132), (90, 136), (108, 136))):
        dx = (-1, 1, 1)[k]
        leg(d, [(x, y), (x + dx * 14 - 4, y + 16), (x + dx * 20 - 6, y + 46)], 4.8)
    return outlined(im, 1.3)


def crab_top():
    rnd = random.Random(92)
    im = new(); d = ImageDraw.Draw(im)
    for s in (1, -1):
        for k, y in enumerate((78, 92, 106)):
            leg(d, [(112 + s * 20, y), (112 + s * 46, y + 6 + k * 4), (112 + s * 66, y + 22 + k * 8)], 5)
    steeple(im, 112, 60, 150, 50, math.pi / 2, rnd)
    d = ImageDraw.Draw(im)
    head = blob(112, 54, 18, 12)
    d.polygon(sc(head), fill=CR, outline=OL)
    for s in (1, -1):
        d.line(sc([(112 + s * 5, 48), (112 + s * 9, 36)]), fill=OL, width=int(3.4 * S)); d.line(sc([(112 + s * 5, 48), (112 + s * 9, 36)]), fill=CRL, width=int(2 * S))
        d.ellipse(sc([(112 + s * 9 - 3.4, 32.6), (112 + s * 9 + 3.4, 39.4)]), fill=(20, 18, 24, 255), outline=OL)
        feeler(d, [(112 + s * 4, 46), (112 + s * 16, 22), (112 + s * 26, 8)], CR2, 1.0)
    leg(d, [(98, 58), (78, 44), (72, 30)], 7)
    claw(d, 72, 28, -1.7, 14)
    leg(d, [(126, 58), (140, 44)], 4.4)
    claw(d, 141, 42, -1.4, 7)
    return outlined(im, 1.2)


def bell_trophy():
    rnd = random.Random(93)
    im = new(); d = ImageDraw.Draw(im)
    OAK, OAKL = (52, 38, 28, 255), (86, 64, 44, 255)
    # the frame of black oak
    for x in (52, 172):
        d.polygon(sc([(x - 6, 40), (x + 6, 40), (x + 8, 200), (x - 8, 200)]), fill=OAK, outline=OL)
    d.polygon(sc([(36, 30), (188, 30), (188, 44), (36, 44)]), fill=OAKL, outline=OL)
    d.polygon(sc([(30, 196), (194, 196), (194, 208), (30, 208)]), fill=OAK, outline=OL)
    for x in (52, 172):
        d.line(sc([(x, 190), (x + (20 if x < 100 else -20), 168)]), fill=OAK, width=int(5 * S))
    # the bell, bronze gone green, the lip barnacled, a crack down one side
    bell = spline([(80, 172), (84, 150), (86, 110), (92, 76), (112, 62), (132, 76), (138, 110), (140, 150), (144, 172)], 8)
    bell = bell + [(152, 178), (72, 178)]
    d.polygon(sc(bell), fill=BRZ)
    shade(im, mask_of(blob(98, 120, 10, 50)), (200, 230, 200, 170), 5)
    shade(im, mask_of(blob(130, 130, 8, 50)), (40, 70, 50, 190), 5)
    shade(im, mask_of(blob(112, 170, 40, 6)), BRZ2[:3] + (200,), 3)
    d = ImageDraw.Draw(im)
    d.polygon(sc(bell), outline=OL, width=int(1.2 * S))
    d.line(sc([(84, 140), (140, 140)]), fill=(60, 90, 66, 255), width=int(1 * S))
    d.line(sc([(86, 148), (139, 148)]), fill=(60, 90, 66, 255), width=int(1 * S))
    for k in range(9):                     # the saint's name cast round the shoulder
        x = 94 + k * 4
        d.rectangle(sc([(x, 86 + abs(k - 4) * 0.6), (x + 2, 89 + abs(k - 4) * 0.6)]), fill=(70, 100, 76, 255))
    d.line(sc([(126, 96), (122, 116), (128, 132), (124, 150), (126, 160)]), fill=OL, width=int(1.1 * S))
    for _ in range(12):
        x = rnd.uniform(76, 148); y = rnd.uniform(168, 177); rr = rnd.uniform(1.4, 2.6)
        d.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), fill=(226, 220, 204, 255), outline=(80, 76, 66, 255))
    # the yoke and the clapper showing under the lip
    d.rectangle(sc([(104, 44), (120, 62)]), fill=OAK, outline=OL)
    d.ellipse(sc([(106, 172), (118, 184)]), fill=(70, 66, 60, 255), outline=OL)
    out = outlined(im, 1.4)
    bb = out.getbbox(); x0, y0, x1, y1 = bb
    side = max(x1 - x0, y1 - y0) + 8 * S
    sq = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    sq.alpha_composite(out.crop(bb), ((side - (x1 - x0)) // 2, (side - (y1 - y0)) // 2))
    sq.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'PitSteepleBell.png'))


save_all('Fish_Pit_SteepleCrab', crab_side(), crab_top(), flip=True)
bell_trophy()
print('ok')
