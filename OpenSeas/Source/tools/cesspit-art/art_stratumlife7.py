# The stratum's new life, VII (13 Dec): four new creatures of the ninth layer.
#   Fish_Pit_DoctorFish         a shoal of three doctor fish (garra): little grey fish, sucker mouths, a dark spot at the tail
#   Fish_Pit_CellarOlm          a cellar olm: a long blind white salamander, pink feathery gills, little limbs
#   Fish_Pit_CourtingSeahorse   a pair of seahorses, tails twined, snout to snout, one pale gold, one rose
#   Fish_Pit_NeonGoby           a neon goby: little, black, an electric blue stripe nose to tail that glows faintly
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife7.py "<mod>/Textures/OpenSeas"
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






def soft_glow(out, pts_r, col, blur, a=38):
    g = new(); gd = ImageDraw.Draw(g)
    for x, y, r in pts_r: gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col + (255,))
    g = g.filter(ImageFilter.GaussianBlur(blur * S))
    g.putalpha(g.split()[3].point(lambda v: min(a, v)))
    out.alpha_composite(g)


def poly(top, bot): return top + bot[::-1]


# ---------------------------------------------------------------- the doctor fish
GREY, GREYD, GREYL, FINP = (132, 138, 140, 255), (84, 90, 94, 255), (196, 198, 192, 255), (200, 150, 150, 235)


def garra_side(d, im, ox, oy, k, rnd):
    P = lambda pts: [(ox + x * k, oy + y * k) for x, y in pts]
    d.polygon(sc(P(spline([(52, -2), (66, -12), (70, -8), (62, 0), (70, 8), (66, 12), (52, 2)], 8))), fill=FINP)      # the tail
    d.polygon(sc(P(spline([(10, -8), (20, -16), (30, -8)], 6))), fill=FINP)
    d.polygon(sc(P(spline([(34, 6), (42, 13), (48, 5)], 6))), fill=FINP)
    top = spline(P([(-4, 2), (0, -6), (16, -10), (40, -7), (54, -2)]), 10)
    bot = spline(P([(-4, 2), (2, 6), (18, 8), (40, 6), (54, 2)]), 10)
    body = poly(top, bot)
    d.polygon(sc(body), fill=GREY)
    shade(im, mask_of(spline(P([(-4, -2), (16, -10), (54, -2), (16, -2)]), 8)), GREYD[:3] + (170,), 1.2)
    shade(im, mask_of(spline(P([(0, 4), (18, 7), (50, 3), (18, 3)]), 8)), GREYL[:3] + (160,), 1.0)
    d = ImageDraw.Draw(im)
    d.ellipse(sc(P([(46, -3), (52, 3)])), fill=(34, 34, 38, 255))                     # the dark spot at the tail
    d.polygon(sc(P([(14, 2), (22, 10), (20, 3)])), fill=FINP)                         # the pectoral
    eye(d, ox + 5 * k, oy - 2 * k, 2.1 * k, iris=(30, 30, 30, 255))
    d.ellipse(sc(P([(-3, 3), (3, 7)])), fill=(220, 190, 180, 255))                    # the sucker disc under the chin
    d.line(sc(P([(-3, 3.5), (1, 4)])), fill=OL, width=max(1, int(0.6 * S)))
    return d


def doctor_side():
    rnd = random.Random(4301)
    im = new(); d = ImageDraw.Draw(im)
    for ox, oy, k in [(80, 70, 1.25), (40, 124, 1.25), (110, 150, 1.1)]:
        d = garra_side(d, im, ox, oy, k, rnd)
    return outlined(im)


def doctor_top():
    im = new(); d = ImageDraw.Draw(im)
    for ox, oy, k in [(70, 40, 1.2), (130, 70, 1.2), (96, 110, 1.05)]:
        P = lambda pts: [(ox + x * k, oy + y * k) for x, y in pts]
        d.polygon(sc(P(spline([(0, 54), (-10, 70), (-4, 70), (0, 64), (4, 70), (10, 70), (0, 54)], 8))), fill=FINP)
        for s in (-1, 1): d.polygon(sc(P([(s * 5, 16), (s * 14, 26), (s * 5, 24)])), fill=FINP)
        out_ = spline(P([(0, -2), (6, 4), (8, 20), (5, 40), (0, 56), (-5, 40), (-8, 20), (-6, 4), (0, -2)]), 8)
        d.polygon(sc(out_), fill=GREY)
        d.line(sc(spline(P([(0, 6), (0, 30), (0, 52)]), 6)), fill=GREYD, width=int(2.4 * S * k))
        for s in (-1, 1): eye(d, ox + s * 4.5 * k, oy + 6 * k, 1.8 * k, iris=(30, 30, 30, 255))
    return outlined(im)


# ---------------------------------------------------------------- the cellar olm
OLM, OLMD, OLML, GILL = (236, 222, 214, 255), (206, 184, 178, 255), (252, 244, 238, 255), (232, 96, 112, 255)


def olm_spine_side():
    return spline([(30, 104), (44, 100), (70, 98), (100, 102), (130, 108), (158, 104), (184, 96), (202, 92)], 14)


def olm_side():
    im = new(); d = ImageDraw.Draw(im)
    sp = olm_spine_side()
    top, bot = tubei(sp, [11, 15, 16, 16, 15, 11, 7, 2])
    # the far legs, darker
    for x, back in ((62, False), (128, True)):
        y = 106 if not back else 112
        d.line(sc([(x, y), (x + 6, y + 12), (x + 10, y + 14)]), fill=OLMD, width=int(2.4 * S))
    # the tail fin, thin, above and below the back half
    fin = poly(tube(sp[len(sp) // 2:], [14] * (len(sp) - len(sp) // 2))[0], tube(sp[len(sp) // 2:], [2] * (len(sp) - len(sp) // 2))[0])
    d.polygon(sc(spline([(132, 104), (160, 96), (190, 90), (204, 92), (186, 100), (158, 112), (132, 112)], 10)), fill=OLML)
    d.polygon(sc(poly(top, bot)), fill=OLM)
    shade(im, mask_of(poly(top, [(x, y - 3) for x, y in top])), OLMD[:3] + (200,), 1.0)
    d = ImageDraw.Draw(im)
    # the near legs, tiny, three fingers in front and two behind
    for x, toes in ((56, 3), (120, 2)):
        y = 108 if x < 100 else 114
        d.line(sc([(x, y), (x - 4, y + 12)]), fill=OLMD, width=int(2.8 * S))
        for t in range(toes):
            d.line(sc([(x - 4, y + 12), (x - 7 + t * 3, y + 16)]), fill=OLMD, width=int(1.2 * S))
    # the gills: three pink feathery tufts behind the head
    for k, (gx, gy) in enumerate([(46, 94), (48, 98), (49, 103)]):
        for j in range(5):
            a = -2.3 + k * 0.35 + j * 0.12
            ex, ey = gx + math.cos(a) * 9, gy + math.sin(a) * 9
            d.line(sc([(gx, gy), (ex, ey)]), fill=GILL, width=int(1.3 * S))
        d.ellipse(sc([(gx - 2, gy - 2), (gx + 2, gy + 2)]), fill=GILL)
    d.ellipse(sc([(36, 100), (38.4, 102)]), fill=(180, 150, 150, 255))                       # the eye, sunk under the skin
    d.line(sc([(24, 105), (32, 106)]), fill=(170, 120, 120, 255), width=max(1, int(0.7 * S)))
    return outlined(im)


def olm_top():
    im = new(); d = ImageDraw.Draw(im)
    sp = spline([(112, 26), (110, 50), (114, 80), (108, 110), (116, 140), (110, 170), (114, 200)], 14)
    top, bot = tubei(sp, [10, 15, 16, 16, 15, 11, 2])
    for y, toes in ((62, 3), (132, 2)):
        for s in (-1, 1):
            d.line(sc([(112 + s * 5, y), (112 + s * 16, y + 4)]), fill=OLMD, width=int(2.6 * S))
            for t in range(toes): d.line(sc([(112 + s * 16, y + 4), (112 + s * 20, y + 1 + t * 3)]), fill=OLMD, width=int(1.1 * S))
    d.polygon(sc(poly(top, bot)), fill=OLM)
    d.line(sc(sp[2:-2]), fill=OLMD, width=int(1.2 * S))
    for s in (-1, 1):
        for k in range(3):
            gx, gy = 112 + s * 6, 38 + k * 3
            for j in range(4):
                a = (0 if s > 0 else math.pi) + s * (-0.6 + k * 0.3 + j * 0.1)
                d.line(sc([(gx, gy), (gx + math.cos(a) * 9, gy + math.sin(a) * 9)]), fill=GILL, width=int(1.2 * S))
    return outlined(im)


# ---------------------------------------------------------------- the courting seahorses
GOLD, GOLDD, ROSE, ROSED = (236, 196, 96, 255), (176, 128, 46, 255), (232, 128, 140, 255), (168, 70, 90, 255)


def seahorse(d, im, ox, oy, mirror, col, dark):
    # drawn facing left (snout to the left) at origin; mirror flips it to face right
    def P(pts): return [(ox + (-x if mirror else x), oy + y) for x, y in pts]
    # the dorsal fin, a little fan on the back
    d.polygon(sc(P(spline([(14, 8), (26, 2), (28, 18)], 6))), fill=col[:3] + (200,))
    spine = spline([(0, -36), (6, -24), (12, -8), (12, 10), (6, 24), (-4, 32), (-10, 44), (-6, 54), (2, 56)], 14)
    top, bot = tubei(spine, [12, 18, 20, 18, 12, 8, 5, 3, 2])
    body = poly(top, bot)
    d.polygon(sc(P(body)), fill=col)
    # the head and its long snout
    d.polygon(sc(P(spline([(-4, -44), (6, -47), (11, -38), (4, -28), (-6, -30)], 8))), fill=col)
    d.polygon(sc(P([(-4, -36), (-20, -29), (-23, -30), (-24, -25), (-20, -25), (-4, -29)])), fill=col)       # the tube of a snout, angled down, flared at the tip
    d.polygon(sc(P([(2, -48), (4, -54), (8, -46)])), fill=dark)                                # the coronet
    # the rings of the body
    for i in range(3, len(spine) - 2, 2):
        a, b = top[i], bot[i]
        d.line(sc(P([a, b])), fill=dark, width=max(1, int(0.8 * S)))
    eye(d, ox + (-1 if mirror else 1) * 2, oy - 36, 2.3, iris=(40, 30, 20, 255))
    return d


def horses_side():
    im = new(); d = ImageDraw.Draw(im)
    seahorse(d, im, 86, 96, False, ROSE, ROSED)       # faces left
    seahorse(d, im, 140, 96, True, GOLD, GOLDD)       # faces right... so they look away; swap below
    return im


def horses():
    im = new(); d = ImageDraw.Draw(im)
    # snout to snout: the left one faces right (mirrored), the right one faces left
    seahorse(d, im, 82, 100, True, GOLD, GOLDD)
    seahorse(d, im, 142, 100, False, ROSE, ROSED)
    # the tails twined below between them
    d.line(sc(spline([(80, 152), (100, 166), (124, 160), (130, 150)], 10)), fill=GOLDD, width=int(3.2 * S), joint='curve')
    d.line(sc(spline([(144, 152), (124, 168), (100, 160), (94, 150)], 10)), fill=ROSED, width=int(3.2 * S), joint='curve')
    d.line(sc(spline([(80, 152), (100, 166), (124, 160), (130, 150)], 10)), fill=GOLD, width=int(1.8 * S), joint='curve')
    d.line(sc(spline([(144, 152), (124, 168), (100, 160), (94, 150)], 10)), fill=ROSE, width=int(1.8 * S), joint='curve')
    return outlined(im)


# ---------------------------------------------------------------- the neon goby
BLK, BLKL, NEON, BELLY = (22, 24, 30, 255), (46, 50, 60, 255), (70, 200, 255, 255), (220, 226, 230, 255)


def goby_side():
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(170, 104), (196, 92), (200, 104), (196, 116), (170, 108)], 8)), fill=BLKL)             # the tail
    d.polygon(sc(spline([(80, 92), (92, 78), (104, 92)], 6)), fill=BLKL)                                     # two dorsals
    d.polygon(sc(spline([(116, 94), (134, 82), (156, 92), (158, 98)], 8)), fill=BLKL)
    d.polygon(sc(spline([(118, 114), (138, 124), (156, 112)], 6)), fill=BLKL)
    top = spline([(34, 104), (40, 94), (60, 90), (100, 92), (140, 96), (172, 102)], 10)
    bot = spline([(34, 104), (42, 112), (64, 116), (100, 116), (140, 112), (172, 106)], 10)
    d.polygon(sc(poly(top, bot)), fill=BLK)
    d.polygon(sc(spline([(46, 110), (70, 115), (110, 114), (150, 109), (110, 110), (70, 110)], 8)), fill=BELLY)
    stripe = spline([(36, 100), (56, 96), (100, 99), (140, 101), (172, 103)], 12)
    d.line(sc(stripe), fill=NEON, width=int(3.4 * S), joint='curve')
    d.line(sc(stripe), fill=(200, 240, 255, 255), width=int(1.0 * S), joint='curve')
    d.polygon(sc([(64, 108), (76, 120), (78, 110)]), fill=BLKL)
    eye(d, 46, 97, 3.4, iris=(20, 20, 26, 255))
    d.line(sc([(34, 105), (40, 106)]), fill=(90, 96, 110, 255), width=max(1, int(0.7 * S)))
    out = outlined(im)
    soft_glow(out, [(x, y, 4) for x, y in stripe[::3]], (70, 200, 255), 3.0, a=34)
    return out


def goby_top():
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(112, 170), (100, 196), (112, 192), (124, 196), (112, 170)], 8)), fill=BLKL)
    for s in (-1, 1): d.polygon(sc([(112 + s * 8, 66), (112 + s * 24, 80), (112 + s * 9, 82)]), fill=BLKL)
    out_ = spline([(112, 36), (121, 46), (123, 80), (120, 130), (112, 174), (104, 130), (101, 80), (103, 46), (112, 36)], 10)
    d.polygon(sc(out_), fill=BLK)
    for s in (-1, 1):
        st = spline([(112 + s * 7, 44), (112 + s * 9, 80), (112 + s * 6, 130), (112 + s * 2, 168)], 10)
        d.line(sc(st), fill=NEON, width=int(2.6 * S), joint='curve')
        eye(d, 112 + s * 6.5, 48, 3.0, iris=(20, 20, 26, 255))
    out = outlined(im)
    soft_glow(out, [(112 + s * 8, y, 4) for s in (-1, 1) for y in range(50, 170, 14)], (70, 200, 255), 3.0, a=30)
    return out


save_all('Fish_Pit_DoctorFish', doctor_side(), doctor_top(), flip=True)
save_all('Fish_Pit_CellarOlm', olm_side(), olm_top(), flip=True)
save_all('Fish_Pit_CourtingSeahorse', horses(), horses(), flip=False)
save_all('Fish_Pit_NeonGoby', goby_side(), goby_top(), flip=True)
print('ok')
