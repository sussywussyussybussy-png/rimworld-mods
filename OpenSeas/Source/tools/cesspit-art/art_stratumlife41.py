# Stratum life XLI (PitStratumLifeXLI.cs): a fifth creature by day for the reef, the kelp, the ice and the glass forest.
#   Fish_Pit_NurseGoby           a little goby striped electric blue and black, two dorsals, a round tail, eyes up top
#   Fish_Pit_DresserCrab         a long-legged spider crab dressed head to foot in sewn-on strips of gold-brown kelp
#   Fish_Pit_ClearbloodFish      an icefish: white and half clear, a long crocodile snout, the vessels and a pale heart
#                                showing through, big pale fins
#   Fish_Pit_GlasswingButterfly  a butterflyfish whose fins are clear, edged in black, with a false eye on each, the body
#                                small and banded
#   python art_stratumlife41.py <OpenSeas Textures>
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


# ---- the nurse goby
NB, NBL, NK = (40, 150, 255, 255), (150, 210, 255, 255), (20, 22, 30, 255)


def goby_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(196, 112), (160, 110), (110, 112), (64, 114), (36, 113)], 10)
    n = len(spine)
    ws = [0] * n
    for i in range(n):
        t = i / (n - 1)
        ws[i] = 10 + 24 * min(1.0, t / 0.12) ** 0.6 * (1 - t) ** 0.5
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(spline([(40, 112), (16, 96), (10, 112), (16, 128), (40, 114)], 8)), fill=NK)                 # the round tail
    d.polygon(sc(spline([(150, 98), (144, 80), (128, 82), (124, 100)], 6)), fill=NK)                           # first dorsal
    d.polygon(sc(spline([(112, 100), (104, 86), (68, 92), (62, 104)], 6)), fill=NK)                            # second dorsal
    d.polygon(sc(spline([(108, 124), (98, 136), (66, 132), (62, 122)], 6)), fill=NK)                           # anal
    d.polygon(sc(body), fill=NK)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(x, y - 2) for x, y in spine[:n - 2]]), fill=NB, width=int(6 * S))                              # the electric blue stripe
    gd.line(sc([(x, y - 3) for x, y in spine[:n - 2]]), fill=NBL, width=int(1.5 * S))
    gd.line(sc([(x, y + 9) for x, y in spine[2:n - 3]]), fill=(236, 240, 246, 255), width=int(4 * S))            # pale belly
    im.alpha_composite(clip_to(g, body))
    for fin in ([(150, 98), (144, 80), (128, 82), (124, 100)], [(112, 100), (104, 86), (68, 92), (62, 104)]):
        f = new(); fd = ImageDraw.Draw(f)
        fd.line(sc(spline(fin, 6)[1:-1]), fill=NB, width=int(1.2 * S))
        im.alpha_composite(f)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc(spline([(170, 120), (154, 112), (148, 124), (160, 132)], 6)), fill=(60, 80, 110, 255), outline=OL)
    od.line(sc([(198, 114), (188, 118)]), fill=OL, width=int(1.2 * S))
    eye(od, 184, 102, 5.2, iris=(30, 60, 120, 255))
    return out


def goby_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 180), (cx - 16, 206), (cx, 214), (cx + 16, 206), (cx, 180)], 6)), fill=NK)
    for s in (-1, 1): d.polygon(sc([(cx + s * 12, 70), (cx + s * 30, 84), (cx + s * 12, 92)]), fill=NK)
    body = spline([(cx, 30), (cx + 14, 46), (cx + 14, 120), (cx + 8, 170), (cx, 186), (cx - 8, 170), (cx - 14, 120), (cx - 14, 46), (cx, 30)], 10)
    d.polygon(sc(body), fill=NK)
    g = new(); gd = ImageDraw.Draw(g)
    for s in (-1, 1): gd.line(sc([(cx + s * 7, 40), (cx + s * 6, 176)]), fill=NB, width=int(4 * S))
    im.alpha_composite(clip_to(g, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 7, 46, 4.0, iris=(30, 60, 120, 255))
    return out


# ---- the dresser crab
CS, CSD, KG, KGD = (170, 120, 90, 255), (120, 80, 60, 255), (200, 160, 60, 255), (140, 100, 40, 255)


def crab_top():
    rnd = random.Random(4102)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    for s in (-1, 1):                                                                                          # the long legs
        for k in range(4):
            a = math.radians(-60 + k * 38)
            x0, y0 = cx + s * 22, cy - 10 + k * 12
            x1, y1 = x0 + s * math.cos(a) * 46, y0 + math.sin(a) * 40
            x2, y2 = x1 + s * math.cos(a + 0.6) * 40, y1 + math.sin(a + 0.6) * 36 + 10
            for w, c in ((5.0, OL), (3.0, CS)): d.line(sc([(x0, y0), (x1, y1), (x2, y2)]), fill=c, width=int(w * S), joint='curve')
            d.ellipse(sc([(x1 - 2.4, y1 - 2.4), (x1 + 2.4, y1 + 2.4)]), fill=CSD)
        x0, y0 = cx + s * 14, cy - 38                                                                         # the claws
        x1, y1 = cx + s * 36, cy - 70
        for w, c in ((6.0, OL), (4.0, CS)): d.line(sc([(x0, y0), (x1, y1)]), fill=c, width=int(w * S))
        d.polygon(sc([(x1 - 4, y1), (x1 + s * 6, y1 - 12), (x1 + 4, y1 + 2)]), fill=CSD, outline=OL)
    shell = spline([(cx, cy - 52), (cx + 26, cy - 30), (cx + 32, cy + 8), (cx + 20, cy + 36), (cx, cy + 42), (cx - 20, cy + 36), (cx - 32, cy + 8), (cx - 26, cy - 30), (cx, cy - 52)], 10)
    d.polygon(sc(shell), fill=CS)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    kp = new(); kd = ImageDraw.Draw(kp)                                                                        # the kelp sewn on
    for k in range(34):
        if k < 26: x, y = cx + rnd.uniform(-30, 30), cy + rnd.uniform(-48, 38)
        else: x, y = cx + rnd.choice((-1, 1)) * rnd.uniform(40, 70), cy + rnd.uniform(-30, 40)
        a = rnd.uniform(0, 2 * math.pi)
        L = rnd.uniform(18, 36)
        pts = [(x + math.cos(a) * L * t + math.sin(t * 6 + k) * 2, y + math.sin(a) * L * t * 0.7 + math.cos(t * 5) * 2) for t in [i / 8 for i in range(9)]]
        kd.polygon(sc(ribbon_pts(pts, 8.0, 3.0)), fill=rnd.choice((KG, KGD, (176, 134, 50, 255))), outline=OL)
        kd.line(sc(pts), fill=(230, 200, 110, 255), width=int(0.6 * S))
    out.alpha_composite(kp)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        od.ellipse(sc([(cx + s * 7 - 2.6, cy - 56), (cx + s * 7 + 2.6, cy - 50)]), fill=OL)
        od.ellipse(sc([(cx + s * 7 - 1.2, cy - 55), (cx + s * 7 + 0.4, cy - 53)]), fill=(255, 255, 255, 255))
    return out


def ribbon_pts(pts, w0, w1):
    top, bot = [], []
    n = len(pts)
    for i in range(n):
        x0, y0 = pts[max(0, i - 1)]; x1, y1 = pts[min(n - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        t = i / max(1, n - 1); w = (w0 + (w1 - w0) * t) / 2
        top.append((pts[i][0] - nx * w, pts[i][1] - ny * w)); bot.append((pts[i][0] + nx * w, pts[i][1] + ny * w))
    return top + bot[::-1]


# ---- the clearblood fish
CW, CWD, CWL, VES = (226, 234, 238, 255), (176, 192, 204, 255), (248, 252, 252, 255), (150, 190, 220, 255)


def ice_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(150, 112), (120, 110), (86, 113), (52, 116), (30, 114)], 10)
    n = len(spine)
    ws = [0] * n
    for i in range(n):
        t = i / (n - 1)
        ws[i] = 8 + 34 * min(1.0, t / 0.1) ** 0.5 * (1 - t) ** 0.6
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(spline([(34, 114), (12, 92), (6, 100), (16, 114), (6, 130), (12, 136), (34, 116)], 8)), fill=CWD)   # tail
    d.polygon(sc(spline([(132, 96), (126, 66), (104, 64), (92, 96)], 6)), fill=(200, 214, 224, 200))           # the big pale first dorsal
    d.polygon(sc(spline([(84, 98), (74, 80), (40, 90), (36, 104)], 6)), fill=(200, 214, 224, 200))
    d.polygon(sc(spline([(84, 128), (74, 146), (40, 136), (36, 124)], 6)), fill=(200, 214, 224, 200))
    head = [(148, 100), (214, 108), (216, 114), (206, 118), (150, 126)]                                         # the long crocodile snout
    d.polygon(sc(head), fill=CW)
    d.polygon(sc(body), fill=CW)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(x, y + 8) for x, y in spine]), fill=CWD, width=int(8 * S))
    gd.line(sc([(x, y - 9) for x, y in spine]), fill=CWL, width=int(5 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    v = new(); vd = ImageDraw.Draw(v)                                                                           # the vessels and the heart
    vd.line(sc([(x, y + 1) for x, y in spine[1:n - 2]]), fill=VES, width=int(1.4 * S))
    for i in range(2, n - 3, 3):
        x, y = spine[i]; w = ws[i]
        vd.line(sc([(x, y + 1), (x - 6, y - w * 0.38)]), fill=VES[:3] + (200,), width=int(0.8 * S))
        vd.line(sc([(x, y + 1), (x - 5, y + w * 0.36)]), fill=VES[:3] + (200,), width=int(0.8 * S))
    vd.ellipse(sc([(136, 112), (148, 122)]), fill=(230, 214, 236, 255), outline=VES, width=int(0.8 * S))
    im.alpha_composite(clip_to(v, body + head))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc(spline([(140, 122), (118, 130), (114, 146), (130, 140), (142, 128)], 6)), fill=(206, 220, 230, 230), outline=OL)   # the big pectoral
    od.line(sc([(214, 113), (176, 117)]), fill=OL, width=int(1.0 * S))
    for x in range(180, 212, 5): od.line(sc([(x, 113), (x + 1, 115)]), fill=(250, 250, 250, 255), width=int(0.5 * S))
    eye(od, 166, 106, 5.0, iris=(50, 70, 90, 255))
    return out


def ice_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 184), (cx - 20, 210), (cx, 216), (cx + 20, 210), (cx, 184)], 6)), fill=CWD)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 12, 86), (cx + s * 44, 96), (cx + s * 40, 110), (cx + s * 12, 104)], 6)), fill=(206, 220, 230, 230))
    d.polygon(sc([(cx - 4, 70), (cx - 3, 8), (cx + 3, 8), (cx + 4, 70)]), fill=CW)
    body = spline([(cx, 60), (cx + 14, 76), (cx + 16, 120), (cx + 9, 170), (cx, 188), (cx - 9, 170), (cx - 16, 120), (cx - 14, 76), (cx, 60)], 10)
    d.polygon(sc(body), fill=CW)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(cx, 70), (cx, 182)]), fill=VES, width=int(1.4 * S))
    for y in range(84, 176, 10):
        for s in (-1, 1): gd.line(sc([(cx, y), (cx + s * 10, y + 6)]), fill=VES[:3] + (200,), width=int(0.8 * S))
    im.alpha_composite(clip_to(g, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 9, 64, 3.6, iris=(50, 70, 90, 255))
    return out


# ---- the glasswing butterfly
GY, GBK = (250, 210, 70, 255), (24, 22, 26, 255)


def gw_side():
    im = new()
    cx, cy = 120, 112
    fins = new(); fd = ImageDraw.Draw(fins)
    dors = spline([(150, 76), (120, 30), (70, 40), (50, 86), (90, 90)], 10)
    anal = spline([(140, 148), (110, 192), (64, 182), (50, 138), (90, 134)], 10)
    tail = spline([(66, 112), (30, 84), (24, 112), (30, 140), (66, 114)], 8)
    for f in (dors, anal, tail):
        fd.polygon(sc(f), fill=(220, 236, 244, 110))
        fd.line(sc(f + [f[0]]), fill=GBK, width=int(2.4 * S))
    for x, y in ((92, 56), (88, 166)):                                                                          # the false eyes
        fd.ellipse(sc([(x - 9, y - 9), (x + 9, y + 9)]), fill=GBK)
        fd.ellipse(sc([(x - 6, y - 6), (x + 6, y + 6)]), fill=(250, 250, 240, 255))
        fd.ellipse(sc([(x - 3.6, y - 3.6), (x + 3.6, y + 3.6)]), fill=GBK)
    for k in range(5):
        fd.line(sc([(140 - k * 16, 80), (128 - k * 18, 38 + k * 3)]), fill=(180, 200, 210, 160), width=int(0.6 * S))
        fd.line(sc([(136 - k * 16, 144), (122 - k * 18, 186 - k * 3)]), fill=(180, 200, 210, 160), width=int(0.6 * S))
    d = ImageDraw.Draw(im)
    body = spline([(196, 112), (170, 80), (120, 72), (76, 96), (64, 112), (76, 128), (120, 152), (170, 144), (196, 112)], 10)
    d.polygon(sc(body), fill=(236, 240, 238, 255))
    g = new(); gd = ImageDraw.Draw(g)
    for x in (100, 132, 162):
        gd.polygon(sc([(x - 5, 60), (x + 5, 60), (x + 9, 160), (x - 1, 160)]), fill=GBK)
    gd.polygon(sc([(186, 100), (200, 104), (200, 120), (186, 124)]), fill=GY)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(0.6 * S)), body))
    out = fins
    out.alpha_composite(outlined(im, 1.0))
    od = ImageDraw.Draw(out)
    od.polygon(sc([(196, 108), (212, 110), (212, 114), (196, 116)]), fill=GY, outline=OL)                    # the pointed snout
    eye(od, 176, 102, 4.6, iris=(30, 20, 10, 255))
    od.polygon(sc(spline([(150, 122), (132, 128), (134, 140), (150, 130)], 6)), fill=(220, 236, 244, 160), outline=OL)
    return out


def gw_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    under = new(); ud = ImageDraw.Draw(under)
    tl = spline([(cx, 150), (cx - 22, 186), (cx, 194), (cx + 22, 186), (cx, 150)], 6)
    ud.polygon(sc(tl), fill=(220, 236, 244, 110)); ud.line(sc(tl + [tl[0]]), fill=GBK, width=int(2.0 * S))
    for s in (-1, 1):
        pf = [(cx + s * 8, 90), (cx + s * 28, 104), (cx + s * 8, 110)]
        ud.polygon(sc(pf), fill=(220, 236, 244, 150)); ud.line(sc(pf + [pf[0]]), fill=GBK, width=int(1.4 * S))
    body = spline([(cx, 36), (cx + 10, 60), (cx + 10, 120), (cx + 6, 150), (cx, 158), (cx - 6, 150), (cx - 10, 120), (cx - 10, 60), (cx, 36)], 10)
    d.polygon(sc(body), fill=(236, 240, 238, 255))
    g = new(); gd = ImageDraw.Draw(g)
    for y in (70, 100, 128): gd.rectangle(sc([(cx - 12, y - 4), (cx + 12, y + 4)]), fill=GBK)
    gd.rectangle(sc([(cx - 12, 36), (cx + 12, 48)]), fill=GY)
    im.alpha_composite(clip_to(g, body))
    out = under
    out.alpha_composite(outlined(im, 1.0))
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 7, 54, 3.2, iris=(30, 20, 10, 255))
    return out


save_all('Fish_Pit_NurseGoby', goby_side(), goby_top())
c = crab_top()
save_all('Fish_Pit_DresserCrab', c.rotate(-90, resample=Image.BICUBIC), c)
save_all('Fish_Pit_ClearbloodFish', ice_side(), ice_top())
save_all('Fish_Pit_GlasswingButterfly', gw_side(), gw_top())
print('ok')
