# Redraw (14 Dec): the cladoselache of the fossil bed, done again; the old one was a plain grey shark.
#   Fish_Pit_Cladoselache  one of the first sharks: slim and torpedo-built, slate grey over a pale belly with a dark
#                          stripe between; its mouth right at the front of the snout, not under it; a great crescent
#                          tail with a keel before it; two dorsals, each with a stout spine at its leading edge; broad
#                          triangular pectorals; a big round eye; seven gill slits; side on, and from above
#   python art_redraw_cladoselache.py "<mod>/Textures/OpenSeas"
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






def poly(top, bot): return top + bot[::-1]


def rot90(im): return im.rotate(90, resample=Image.BICUBIC, expand=False)



def clip_to(layer, body):
    layer.putalpha(ImageChops.multiply(layer.split()[3], mask_of(body)))
    return layer


def lerpc(a, b, t): return tuple(int(a[k] + (b[k] - a[k]) * t) for k in range(3)) + (255,)


CG, CGD, CGL, CB = (104, 112, 122, 255), (62, 68, 78, 255), (150, 158, 166, 255), (214, 210, 198, 255)


def clad_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(30, 112), (70, 110), (120, 108), (170, 108), (204, 110)], 10)
    n = len(spine)
    ws = [10 + 26 * math.sin(math.pi * (0.06 + 0.9 * i / (n - 1.0))) ** 0.9 for i in range(n)]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(spline([(46, 105), (30, 88), (16, 70), (8, 54), (14, 58), (24, 84), (28, 112), (24, 140), (14, 166), (8, 170), (16, 154), (30, 134), (46, 119)], 8)), fill=CGD)   # the great crescent tail
    d.polygon(sc(spline([(136, 92), (150, 62), (160, 64), (168, 94)], 6)), fill=CGD)                                         # the first dorsal
    d.polygon(sc(spline([(70, 98), (80, 78), (88, 80), (94, 100)], 6)), fill=CGD)                                            # the second
    d.polygon(sc(body), fill=CG)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(x, y + ws[i] * 0.32) for i, (x, y) in enumerate(spine)]), fill=CB, width=int(9 * S))
    gd.line(sc([(x, y - ws[i] * 0.3) for i, (x, y) in enumerate(spine)]), fill=CGD, width=int(7 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    st = new(); stdd = ImageDraw.Draw(st)
    stdd.line(sc([(x, y + ws[i] * 0.1) for i, (x, y) in enumerate(spine) if 4 < i < n - 6]), fill=(48, 52, 60, 200), width=int(1.6 * S))   # the dark flank stripe
    im.alpha_composite(clip_to(st, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc([(40, 104), (52, 110), (40, 118), (46, 110)]), fill=CGD, outline=OL)                                     # the keel before the tail
    for x0, y0, x1, y1 in ((134, 92, 150, 60), (68, 98, 80, 76)):                                                            # the stout spines at the fins' edges
        od.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int(2.6 * S)); od.line(sc([(x0, y0), (x1, y1)]), fill=CGL, width=int(1.2 * S))
    od.polygon(sc(spline([(164, 120), (150, 140), (132, 154), (124, 150), (146, 124)], 6)), fill=CGD, outline=OL)                    # the broad pectoral
    od.polygon(sc(spline([(96, 126), (86, 138), (80, 138), (90, 122)], 6)), fill=CGD, outline=OL)                         # the pelvic
    for k in range(7): od.arc(sc([(168 - k * 3.6, 100), (176 - k * 3.6, 122)]), 300, 60, fill=CGD, width=int(1.0 * S))   # the seven gill slits
    od.line(sc([(204, 112), (218, 112)]), fill=OL, width=int(1.4 * S))                                                    # the mouth, right at the front
    od.line(sc([(210, 112), (212, 114.5)]), fill=(240, 240, 236, 255), width=int(0.8 * S))
    od.ellipse(sc([(190, 98), (202, 110)]), fill=(214, 220, 222, 255), outline=OL)                                         # the big eye
    od.ellipse(sc([(193, 101), (199, 107)]), fill=(20, 22, 26, 255))
    od.ellipse(sc([(194, 102), (196, 104)]), fill=(255, 255, 255, 255))
    return out


def clad_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = spline([(cx, 16), (cx, 60), (cx, 120), (cx, 170), (cx, 196)], 10)
    n = len(spine)
    ws = [8 + 24 * math.sin(math.pi * (0.06 + 0.9 * i / (n - 1.0))) ** 0.9 for i in range(n)]
    ws = ws[::-1][::-1]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    for s_ in (-1, 1):
        d.polygon(sc(spline([(cx + s_ * 10, 62), (cx + s_ * 46, 92), (cx + s_ * 42, 100), (cx + s_ * 10, 86)], 6)), fill=CGD)     # the broad pectorals
        d.polygon(sc(spline([(cx + s_ * 6, 140), (cx + s_ * 18, 156), (cx + s_ * 14, 160), (cx + s_ * 4, 150)], 6)), fill=CGD)    # the pelvics
    d.polygon(sc(spline([(cx, 190), (cx - 16, 212), (cx - 12, 218), (cx, 204), (cx + 12, 218), (cx + 16, 212), (cx, 190)], 6)), fill=CGD)
    d.polygon(sc(body), fill=CG)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc(spine), fill=CGD, width=int(6 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc([(cx, 66), (cx, 82)]), fill=CGD, width=int(2.4 * S)); od.line(sc([(cx, 128), (cx, 138)]), fill=CGD, width=int(2 * S))   # the dorsals, edge on
    for s_ in (-1, 1):
        od.ellipse(sc([(cx + s_ * 9 - 4, 28), (cx + s_ * 9 + 4, 38)]), fill=(214, 220, 222, 255), outline=OL)
        od.ellipse(sc([(cx + s_ * 9 - 2, 31), (cx + s_ * 9 + 2, 35)]), fill=(20, 22, 26, 255))
    return out


save_all('Fish_Pit_Cladoselache', clad_side(), clad_top())
print('ok')
