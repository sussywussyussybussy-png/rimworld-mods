# Redraw the bristlemouth (fifth on the boring ranking: a plain dark tube with a row of dots).
#   Fish_Pit_Bristlemouth   the glowing curtain's bristlemouth: a finger-long fish, the most numerous backboned animal
#                           there is. Bronze-black back over a silvered belly you can half see through; a gape that runs
#                           far back past the little eye, lined top and bottom with a comb of fine bristle teeth; two rows
#                           of silver-rimmed photophores down the belly, lit violet-blue; a small dorsal, a long anal fin
#                           under the tail half, a forked tail; a silver gill cover
#   python art_redraw_bristlemouth.py <OpenSeas Textures>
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





# ---- the bristlemouth
BACK, BACKL, BELLY, BELLYD = (40, 32, 28, 255), (92, 74, 56, 255), (168, 174, 188, 255), (104, 108, 124, 255)
FIN = (118, 90, 66, 215)
GLOW = (150, 130, 255)


def photophore(od, x, y, r):
    od.ellipse(sc([(x - r - 0.5, y - r - 0.5), (x + r + 0.5, y + r + 0.5)]), fill=OL)
    od.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(210, 214, 226, 255))
    od.ellipse(sc([(x - r * 0.6, y - r * 0.6), (x + r * 0.6, y + r * 0.6)]), fill=(132, 108, 250, 255))
    od.ellipse(sc([(x - r * 0.25, y - r * 0.45), (x + r * 0.1, y - r * 0.1)]), fill=(240, 236, 255, 255))


def bristle_side():
    im = new()
    spine = spline([(22, 116), (50, 112), (90, 108), (130, 106), (168, 104), (200, 106), (212, 108)], 10)
    ws = [5, 10, 20, 24, 22, 16, 7]
    top, bot = tubei(spine, ws)
    body = poly(top, bot)
    n = len(spine)
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(spline([(4, 98), (14, 108), (24, 116), (14, 124), (4, 136), (12, 117), (4, 98)], 6)), fill=FIN)      # the forked tail
    fd.polygon(sc(spline([(4, 98), (24, 112), (26, 120), (4, 136)], 4) + [(20, 116)]), fill=FIN)
    a0, a1 = int(n * 0.12), int(n * 0.5)                                                                    # the long anal fin
    fd.polygon(sc([bot[i] for i in range(a0, a1)] + [(bot[i][0] - 2, bot[i][1] + 6 + 1.5 * math.sin(i * 0.7)) for i in range(a1 - 1, a0 - 1, -1)]), fill=FIN)
    d0, d1 = int(n * 0.38), int(n * 0.52)                                                                   # the small dorsal
    fd.polygon(sc([top[i] for i in range(d0, d1)] + [(top[d1][0] - 8, top[d1][1] - 10)]), fill=FIN)
    for i in range(a0, a1, 2):
        fd.line(sc([bot[i], (bot[i][0] - 1, bot[i][1] + 5)]), fill=(30, 24, 22, 160), width=int(0.5 * S))
    im.alpha_composite(outlined(fl, 0.7))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=BACK)
    tone = new(); td = ImageDraw.Draw(tone)                                                                 # the silver belly
    td.line(sc([(p[0], p[1] - 1) for p in bot]), fill=BELLY, width=int(7 * S))
    td.line(sc([(p[0], p[1] - 6) for p in bot[int(n * 0.1):]]), fill=BELLYD[:3] + (200,), width=int(6 * S))
    td.line(sc([(p[0], p[1] - 10) for p in bot[int(n * 0.2):int(n * 0.85)]]), fill=(70, 62, 66, 150), width=int(5 * S))
    td.line(sc([(p[0], p[1] + 2.5) for p in top[int(n * 0.1):int(n * 0.85)]]), fill=BACKL[:3] + (170,), width=int(2.5 * S))     # bronze sheen
    im.alpha_composite(clip_to(tone.filter(ImageFilter.GaussianBlur(3.0 * S)), body))
    gl = new(); gd = ImageDraw.Draw(gl)                                                                     # the silver gill cover
    gd.line(sc(spline([(170, 96), (164, 106), (168, 116)], 8)), fill=(200, 204, 214, 230), width=int(1.2 * S))
    gd.ellipse(sc([(166, 100), (186, 116)]), fill=(150, 156, 172, 90))
    im.alpha_composite(clip_to(gl.filter(ImageFilter.GaussianBlur(0.6 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    # the gape: from the snout far back past the eye, a dark slit, the bristle comb above and below it
    gape = [(213, 108), (196, 110), (178, 112), (164, 113)]
    od.line(sc(gape), fill=OL, width=int(1.6 * S))
    for k in range(22):
        t = k / 21.0
        x = 212 - t * 46; y = 108.4 + t * 4.4
        od.line(sc([(x, y - 0.6), (x - 0.4, y - 2.6)]), fill=(236, 232, 220, 255), width=max(1, int(0.45 * S)))
        od.line(sc([(x - 1, y + 0.8), (x - 1.3, y + 2.6)]), fill=(236, 232, 220, 230), width=max(1, int(0.45 * S)))
    eye(od, 196, 102, 2.0, iris=(16, 16, 24, 255))
    od.line(sc([(166, 112), (168, 116)]), fill=OL, width=int(1.0 * S))                                    # the jaw's hinge
    # two rows of photophores down the belly
    pts1, pts2 = [], []
    for k in range(13):
        i = int(n * (0.16 + k * 0.058)); x, y = bot[i]
        pts1.append((x, y - 2.4))
        if k % 1 == 0 and 2 <= k <= 11: pts2.append((x + 1.6, y - 6.4))
    gw = new(); gwd = ImageDraw.Draw(gw)
    for x, y in pts1 + pts2: gwd.ellipse(sc([(x - 2.4, y - 2.4), (x + 2.4, y + 2.4)]), fill=GLOW + (255,))
    out.alpha_composite(glow_of(gw, GLOW, 2.2, 0.9))
    od = ImageDraw.Draw(out)
    for x, y in pts1: photophore(od, x, y, 1.25)
    for x, y in pts2: photophore(od, x, y, 0.95)
    for x, y in [(190, 112), (180, 113.5)]: photophore(od, x, y + 3, 0.9)                                 # and two under the jaw
    return out


def bristle_top():
    im = new()
    cx = 112
    spine = spline([(cx, 22), (cx, 50), (cx + 1, 90), (cx - 1, 130), (cx + 1, 170), (cx, 196)], 10)
    top, bot = tubei(spine, [10, 17, 20, 16, 9, 4])
    body = poly(top, bot)
    n = len(spine)
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(spline([(cx - 12, 216), (cx - 3, 204), (cx, 192), (cx + 3, 204), (cx + 12, 216), (cx, 207), (cx - 12, 216)], 6)), fill=FIN)   # the tail
    for s in (-1, 1):                                                                                       # the pectorals
        fd.polygon(sc([(cx + s * 8, 58), (cx + s * 22, 70), (cx + s * 20, 76), (cx + s * 8, 66)]), fill=FIN)
    im.alpha_composite(outlined(fl, 0.7))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=BACK)
    tone = new(); td = ImageDraw.Draw(tone)
    for s in (-1, 1):                                                                                       # the belly's silver showing at the sides
        side = top if s < 0 else bot
        td.line(sc([(p[0] - s * 1.4, p[1]) for p in side[int(n * 0.1):int(n * 0.85)]]), fill=BELLY[:3] + (200,), width=int(3 * S))
    td.line(sc(spine[int(n * 0.08):int(n * 0.9)]), fill=BACKL[:3] + (200,), width=int(3 * S))               # bronze down the back
    td.line(sc(spine[int(n * 0.08):int(n * 0.9)]), fill=(24, 18, 16, 220), width=int(1 * S))
    im.alpha_composite(clip_to(tone.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.arc(sc([(cx - 7, 14), (cx + 7, 34)]), 200, 340, fill=OL, width=int(1.4 * S))                       # the gape's front
    for k in range(9):
        a = math.radians(205 + k * 16.5)
        x, y = cx + math.cos(a) * 7, 24 + math.sin(a) * 10
        od.line(sc([(x, y), (x, y + 1.8)]), fill=(236, 232, 220, 255), width=max(1, int(0.45 * S)))
    for s in (-1, 1): eye(od, cx + s * 5.4, 34, 1.6, iris=(16, 16, 24, 255))
    gw = new(); gwd = ImageDraw.Draw(gw); lights = []
    for s in (-1, 1):                                                                                       # the photophores peeking past the sides
        side = top if s < 0 else bot
        for k in range(12):
            i = int(n * (0.14 + k * 0.058)); x, y = side[i]
            lights.append((x + s * 0.4, y))
    for x, y in lights: gwd.ellipse(sc([(x - 2.2, y - 2.2), (x + 2.2, y + 2.2)]), fill=GLOW + (255,))
    out.alpha_composite(glow_of(gw, GLOW, 2.0, 0.8))
    od = ImageDraw.Draw(out)
    for x, y in lights: photophore(od, x, y, 1.05)
    return out


save_all('Fish_Pit_Bristlemouth', bristle_side(), bristle_top())
