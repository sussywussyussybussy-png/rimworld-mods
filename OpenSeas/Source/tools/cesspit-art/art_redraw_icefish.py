# Redraw (14 Dec): the icefish of the brinicle field, done again; the old one was a plain grey stick.
#   Fish_Pit_Icefish    a crocodile icefish: see-through, glass-white with a blush of ice blue, no scales; a long flat
#                       crocodile snout with a jutting lower jaw; a tall dark spiny first dorsal and a long clear second;
#                       great fan pectorals; the spine and the clear-blooded heart showing through; side on, and from above
#   python art_redraw_icefish.py "<mod>/Textures/OpenSeas"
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


# ---- the icefish
IW, IWD, IWL, IB, ID = (222, 232, 238, 225), (160, 182, 196, 255), (250, 253, 255, 255), (150, 200, 235, 255), (54, 62, 74, 255)
FIN = (188, 214, 234, 255)


def ice_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(14, 114), (50, 112), (100, 110), (150, 108), (180, 108)], 10)
    n = len(spine)
    ws = [8 + 28 * math.sin(math.pi * (0.04 + (i / (n - 1.0)) * 0.6)) ** 0.8 for i in range(n)]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(spline([(30, 112), (8, 90), (4, 96), (16, 114), (4, 132), (8, 138), (30, 116)], 8)), fill=FIN)      # the clear tail
    lo, hi = n // 4, int(n * 0.62)
    d.polygon(sc([(x, y - ws[i] * 0.3 - (ws[i] * 0.2 + 9) * math.sin(math.pi * (i - lo) / float(hi - lo)) ** 0.35) for i, (x, y) in enumerate(spine) if lo <= i <= hi] + [(x, y - ws[i] * 0.3) for i, (x, y) in list(enumerate(spine))[::-1] if lo <= i <= hi]), fill=FIN)   # the long clear second dorsal
    d.polygon(sc([(x, y + ws[i] * 0.3 + (ws[i] * 0.2 + 8) * math.sin(math.pi * (i - lo) / float(hi - lo)) ** 0.35) for i, (x, y) in enumerate(spine) if lo <= i <= hi] + [(x, y + ws[i] * 0.3) for i, (x, y) in list(enumerate(spine))[::-1] if lo <= i <= hi]), fill=FIN)   # the anal fin
    d.polygon(sc(spline([(134, 100), (138, 62), (148, 64), (158, 100)], 6)), fill=ID)                                     # the tall dark spiny first dorsal
    d.polygon(sc(body), fill=IW)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(x, y - ws[i] * 0.3) for i, (x, y) in enumerate(spine)]), fill=IWL, width=int(6 * S))
    gd.line(sc([(x, y + ws[i] * 0.35) for i, (x, y) in enumerate(spine)]), fill=IB, width=int(7 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(4 * S)), body))
    sk = new(); kd = ImageDraw.Draw(sk)                                                                            # the spine and ribs showing through
    kd.line(sc([(x, y) for x, y in spine[1:n - 1]]), fill=IWD[:3] + (170,), width=int(1.4 * S))
    for i in range(2, n - 2):
        x, y = spine[i]; w = ws[i] * 0.4
        kd.line(sc([(x, y), (x - 4, y - w)]), fill=IWD[:3] + (90,), width=int(0.8 * S))
        kd.line(sc([(x, y), (x - 4, y + w)]), fill=IWD[:3] + (90,), width=int(0.8 * S))
    kd.ellipse(sc([(146, 112), (160, 124)]), fill=(205, 225, 245, 200))                                                # the clear-blooded heart, pale as milk
    im.alpha_composite(clip_to(sk, body))
    d = ImageDraw.Draw(im)
    snout = spline([(172, 98), (194, 102), (212, 106), (216, 109), (212, 112), (174, 122)], 6)                          # the long flat crocodile snout
    d.polygon(sc(snout), fill=lerpc(IW, IWL, 0.4))
    d.polygon(sc([(180, 117), (218, 112), (214, 117), (180, 124)]), fill=IW)                                            # the jutting lower jaw
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc([(182, 117), (216, 112)]), fill=OL, width=int(1.0 * S))                                                  # the long gape
    for k in range(5): od.line(sc([(184 + k * 6, 116.5 - k * 0.7), (185 + k * 6, 118.5 - k * 0.7)]), fill=(250, 250, 250, 255), width=int(0.8 * S))
    od.arc(sc([(150, 94), (170, 130)]), 280, 80, fill=IWD, width=int(1.4 * S))                                          # the gill cover
    for k in range(4): od.line(sc([(140 + k * 4.5, 64 + k * 1.5), (142 + k * 4.5, 90)]), fill=(20, 24, 30, 255), width=int(0.9 * S))   # the dorsal spines
    pec = spline([(150, 116), (120, 104), (108, 120), (118, 142), (150, 122)], 8)                                       # the great fan pectoral
    pl = new(); pd = ImageDraw.Draw(pl)
    pd.polygon(sc(pec), fill=FIN, outline=OL)
    for k in range(6):
        t = k / 5.0
        pd.line(sc([(150, 118), (112 + 4 * t, 106 + 34 * t)]), fill=IWD[:3] + (200,), width=int(0.8 * S))
    out.alpha_composite(pl)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(166, 100), (178, 112)]), fill=(214, 228, 236, 255), outline=OL, width=int(1.0 * S))                  # the big pale eye
    od.ellipse(sc([(168.5, 102.5), (175.5, 109.5)]), fill=(24, 30, 40, 255))
    od.ellipse(sc([(169.5, 103.5), (172, 106)]), fill=(255, 255, 255, 255))
    return out


def ice_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = spline([(cx, 12), (cx, 50), (cx + 1, 110), (cx - 2, 170), (cx, 196)], 10)
    n = len(spine)
    ws = []
    for i in range(n):
        t = i / (n - 1.0)
        ws.append(7 + 120 * t if t < 0.2 else 26 * (1 - (t - 0.2) / 0.8) ** 0.9 + 5)
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(spline([(cx, 190), (cx - 22, 216), (cx - 16, 220), (cx, 206), (cx + 16, 220), (cx + 22, 216), (cx, 190)], 6)), fill=FIN)
    for s in (-1, 1):                                                                                             # the fan pectorals spread
        pec = spline([(cx + s * 12, 60), (cx + s * 46, 66), (cx + s * 54, 86), (cx + s * 14, 84)], 8)
        d.polygon(sc(pec), fill=FIN)
    d.polygon(sc(body), fill=IW)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc(spine[2:]), fill=IB, width=int(4 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    sk = new(); kd = ImageDraw.Draw(sk)
    kd.line(sc(spine[3:n - 1]), fill=IWD[:3] + (170,), width=int(1.2 * S))
    im.alpha_composite(clip_to(sk, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        for k in range(5):
            t = k / 4.0
            od.line(sc([(cx + s * 12, 72), (cx + s * (44 + 6 * t), 66 + 18 * t)]), fill=IWD, width=int(0.8 * S))
        od.ellipse(sc([(cx + s * 10 - 5, 38), (cx + s * 10 + 5, 50)]), fill=(214, 228, 236, 255), outline=OL)
        od.ellipse(sc([(cx + s * 10 - 2.5, 41), (cx + s * 10 + 2.5, 47)]), fill=(24, 30, 40, 255))
    od.line(sc([(cx, 98), (cx, 118)]), fill=ID, width=int(3 * S))                                                     # the dark first dorsal, seen edge on
    return out


save_all('Fish_Pit_Icefish', ice_side(), ice_top())
print('ok')
