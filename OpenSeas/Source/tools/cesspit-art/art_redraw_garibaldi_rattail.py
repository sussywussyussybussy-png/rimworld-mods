# Redraws (14 Dec): two more of the dullest drawings in the cesspit, done again.
#   Fish_Pit_Garibaldi  the garibaldi of the kelp: a deep-bodied damselfish of the hottest orange, a lyre of a tail,
#                       a tall soft dorsal, thick lips, a scatter of the young one's electric blue spots kept on its
#                       back and fins, scales picked out in a darker orange; side on, and from above
#   Fish_Pit_Rattail    the rattail of the deep: a grenadier, a big armoured head with a huge silver eye and a chin
#                       barbel, a tall first dorsal spine, ridged scales, and a body that runs back and back into a
#                       long thin rat's tail with no fin at the end; side on, and from above
#   python art_redraw_garibaldi_rattail.py "<mod>/Textures/OpenSeas"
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



# ---- the garibaldi
GO, GOD, GOL, GB = (255, 120, 20, 255), (210, 80, 10, 255), (255, 176, 80, 255), (40, 120, 255, 255)


def gar_side():
    im = new(); d = ImageDraw.Draw(im)
    rnd = random.Random(5101)
    d.polygon(sc(spline([(62, 112), (26, 70), (16, 76), (34, 112), (16, 148), (26, 154), (62, 114)], 8)), fill=GOD)   # the lyre tail
    d.polygon(sc(spline([(84, 76), (100, 54), (140, 48), (170, 58), (178, 72)], 8) + [(120, 80)]), fill=GO)              # the tall soft dorsal
    d.polygon(sc(spline([(100, 150), (120, 178), (150, 172), (160, 150)], 8)), fill=GO)                                 # the anal fin
    body = spline([(60, 112), (84, 74), (130, 60), (176, 70), (204, 96), (208, 114), (198, 134), (164, 154), (110, 156), (70, 136), (60, 114)], 12)
    d.polygon(sc(body), fill=GO)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(spline([(70, 100), (130, 66), (200, 98), (130, 88)], 8)), fill=GOL)
    gd.polygon(sc(spline([(70, 130), (130, 154), (196, 132), (130, 140)], 8)), fill=GOD)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(8 * S)), body))
    sc_ = new(); sd = ImageDraw.Draw(sc_)                                                                             # the scales
    for x in range(70, 184, 10):
        for y in range(66, 156, 8):
            ox = (y // 8) % 2 * 5
            sd.arc(sc([(x + ox, y), (x + ox + 10, y + 10)]), 200, 340, fill=GOD[:3] + (160,), width=int(0.9 * S))
    im.alpha_composite(clip_to(sc_, body))
    sp = new(); spd = ImageDraw.Draw(sp)                                                                             # the young one's blue spots, a few kept
    for k in range(14):
        x, y = rnd.uniform(90, 170), rnd.uniform(50, 100)
        r = rnd.uniform(1.4, 2.6)
        spd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=GB)
    im.alpha_composite(clip_to(sp, body + spline([(84, 76), (100, 54), (140, 48), (170, 58), (178, 72)], 8)))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc(spline([(156, 116), (140, 104), (128, 114), (134, 130), (156, 126)], 6)), fill=GOD, outline=OL)                    # the pectoral
    od.arc(sc([(170, 80), (194, 140)]), 290, 70, fill=GOD, width=int(1.4 * S))                                           # the gill cover
    od.ellipse(sc([(200, 108), (214, 120)]), fill=(255, 150, 70, 255), outline=OL)                                     # the thick lips
    od.line(sc([(202, 114), (214, 114)]), fill=OL, width=int(1 * S))
    eye(od, 188, 96, 6.2, iris=(30, 20, 10, 255))
    od.ellipse(sc([(182, 89), (186, 93)]), fill=(255, 255, 255, 255))
    return out


def gar_top():
    im = new(); d = ImageDraw.Draw(im)
    rnd = random.Random(5102)
    cx = 112
    d.polygon(sc(spline([(cx, 168), (cx - 38, 210), (cx - 30, 216), (cx, 190), (cx + 30, 216), (cx + 38, 210), (cx, 168)], 6)), fill=GOD)
    for s in (-1, 1): d.polygon(sc([(cx + s * 22, 80), (cx + s * 46, 96), (cx + s * 22, 104)]), fill=GO)
    body = spline([(cx, 28), (cx + 22, 50), (cx + 26, 100), (cx + 16, 150), (cx, 176), (cx - 16, 150), (cx - 26, 100), (cx - 22, 50), (cx, 28)], 10)
    d.polygon(sc(body), fill=GO)
    g = new(); gd = ImageDraw.Draw(g)
    gd.rectangle(sc([(cx - 5, 40), (cx + 5, 176)]), fill=GOD)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(5 * S)), body))
    sp = new(); spd = ImageDraw.Draw(sp)
    for k in range(10):
        x, y = cx + rnd.uniform(-16, 16), rnd.uniform(60, 150)
        r = rnd.uniform(1.4, 2.4)
        spd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=GB)
    im.alpha_composite(clip_to(sp, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(cx - 6, 22), (cx + 6, 32)]), fill=(255, 150, 70, 255), outline=OL)
    for s in (-1, 1): eye(od, cx + s * 16, 46, 4.0, iris=(30, 20, 10, 255))
    return out


# ---- the rattail
RS, RSD, RSL, RE = (150, 146, 140, 255), (96, 92, 88, 255), (200, 196, 190, 255), (200, 210, 220, 255)


def rat_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(204, 112), (170, 108), (130, 114), (90, 120), (50, 124), (14, 120)], 10)
    n = len(spine)
    ws = [30 * (1 - i / (n - 1)) ** 1.4 + 1.5 for i in range(n)]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(spline([(170, 84), (176, 50), (182, 54), (168, 90)], 6)), fill=RSD)                                   # the tall first dorsal spine
    d.polygon(sc([(x, y - ws[i + 8] - 5) for i, (x, y) in enumerate(spine[8:n - 2])] + [(x, y - ws[i + 8] * 0.4) for i, (x, y) in list(enumerate(spine[8:n - 2]))[::-1]]), fill=RSD)   # the long low second dorsal
    d.polygon(sc([(x, y + ws[i + 6] + 4) for i, (x, y) in enumerate(spine[6:n - 2])] + [(x, y + ws[i + 6] * 0.3) for i, (x, y) in list(enumerate(spine[6:n - 2]))[::-1]]), fill=RSD)   # and the anal fin under
    d.polygon(sc(body), fill=RS)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(x, y - 8) for x, y in spine]), fill=RSL, width=int(5 * S))
    gd.line(sc([(x, y + 12) for x, y in spine]), fill=RSD, width=int(6 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(4 * S)), body))
    sc_ = new(); sd = ImageDraw.Draw(sc_)                                                                             # the ridged scales, each with a keel
    for i in range(6, n - 6, 2):
        x, y = spine[i]; w = ws[i]
        for k in (-0.5, 0, 0.5):
            sd.line(sc([(x - 3, y + k * w), (x + 3, y + k * w - 1.5)]), fill=(70, 66, 62, 255), width=int(1.2 * S))
    sd.line(sc([(x, y - 1) for x, y in spine[4:n - 3]]), fill=RSL, width=int(1.0 * S))
    im.alpha_composite(clip_to(sc_, body))
    d = ImageDraw.Draw(im)
    head = spline([(158, 84), (190, 86), (214, 104), (216, 118), (196, 136), (160, 140)], 8)                           # the big armoured head
    d.polygon(sc(head), fill=lerpc(RS, RSL, 0.25))
    d.line(sc([(166, 92), (204, 98), (216, 110)]), fill=RSD, width=int(1.4 * S))                                         # the ridge over the eye
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.arc(sc([(150, 90), (176, 140)]), 280, 80, fill=RSD, width=int(1.6 * S))                                          # the gill cover
    od.polygon(sc(spline([(156, 124), (140, 140), (150, 148), (164, 132)], 6)), fill=RSD, outline=OL)                    # the pectoral
    od.ellipse(sc([(180, 96), (204, 118)]), fill=RE, outline=OL, width=int(1.0 * S))                                     # the huge silver eye
    od.ellipse(sc([(186, 100), (200, 114)]), fill=(20, 24, 30, 255))
    od.ellipse(sc([(188, 102), (192, 106)]), fill=(255, 255, 255, 255))
    od.line(sc([(206, 128), (198, 132)]), fill=OL, width=int(1.2 * S))                                                  # the mouth, underslung
    b = spline([(200, 132), (198, 142), (204, 150)], 6)                                                              # the chin barbel
    od.line(sc(b), fill=OL, width=int(2.2 * S)); od.line(sc(b), fill=RSL, width=int(1.0 * S))
    return out


def rat_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = spline([(cx, 20), (cx, 60), (cx + 2, 110), (cx - 4, 160), (cx + 6, 214)], 10)
    n = len(spine)
    ws = [26 * (1 - i / (n - 1)) ** 1.3 + 1.5 for i in range(n)]
    ws[0] = 14; ws[1] = 20
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    for s in (-1, 1): d.polygon(sc([(cx + s * 18, 58), (cx + s * 40, 76), (cx + s * 16, 82)]), fill=RSD)
    d.polygon(sc(body), fill=RS)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc(spine), fill=RSD, width=int(5 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        od.ellipse(sc([(cx + s * 13 - 6, 30), (cx + s * 13 + 6, 44)]), fill=RE, outline=OL)
        od.ellipse(sc([(cx + s * 13 - 3, 33), (cx + s * 13 + 3, 41)]), fill=(20, 24, 30, 255))
    return out


save_all('Fish_Pit_Garibaldi', gar_side(), gar_top())
save_all('Fish_Pit_Rattail', rat_side(), rat_top())
print('ok')
