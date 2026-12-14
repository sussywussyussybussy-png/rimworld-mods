# Redraw (13 Dec): two more of the plainest creatures of the cesspit drawn again, properly.
#   Fish_Pit_BrokerShark  the broker skua: a great skua, heavy and dark brown streaked gold about the neck, the black
#                         hooked bill, the cold dark eye, and the white flash at the base of the primaries that it
#                         shows when it opens its wings; side on, sitting on the water, and from above, wings spread
#   Fish_Pit_StampCrab    the stamp peccary: a collared peccary, stocky, grizzled grey-black and bristling, a pale
#                         collar over the shoulders like an official's, small ears, thin legs, and the flat round
#                         snout stained red at the rim like a rubber stamp; side on, and from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_skuapeccary.py "<mod>/Textures/OpenSeas"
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


def streaks(im, pts, rnd, n, col, L=6, w=0.7, ang=0.0):
    lay = new(); d = ImageDraw.Draw(lay)
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        a = ang + rnd.uniform(-0.3, 0.3); l = rnd.uniform(L * 0.5, L)
        d.line(sc([(x, y), (x + math.cos(a) * l, y + math.sin(a) * l)]), fill=col, width=max(1, int(w * S)))
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask_of(pts)))
    im.alpha_composite(lay)


def skua_side():
    rnd = random.Random(4511)
    im = new(); d = ImageDraw.Draw(im)
    BR, BRD, GOLD = (92, 70, 50, 255), (58, 44, 32, 255), (170, 130, 70, 255)
    d.polygon(sc([(40, 112), (14, 104), (12, 112), (16, 118), (40, 118)]), fill=BRD)                   # the tail, its central feathers
    body = spline([(36, 114), (60, 96), (110, 88), (150, 94), (170, 110), (158, 130), (110, 138), (60, 132), (36, 114)], 10)
    d.polygon(sc(body), fill=BR)
    streaks(im, body, rnd, 60, (120, 94, 64, 200), 7, 0.8, 0.1)
    d = ImageDraw.Draw(im)
    wing = spline([(150, 98), (120, 90), (70, 92), (30, 100), (20, 106), (60, 112), (120, 112), (150, 106)], 8)
    d.polygon(sc(wing), fill=BRD)
    for k in range(5): d.line(sc([(40 + k * 8, 102), (60 + k * 10, 108)]), fill=(40, 30, 22, 255), width=max(1, int(0.7 * S)))
    d.polygon(sc(spline([(70, 96), (84, 94), (90, 100), (76, 104)], 4)), fill=(236, 232, 220, 255))   # the white flash
    neck = spline([(150, 96), (166, 80), (184, 74), (198, 80), (196, 96), (172, 112)], 8)
    d.polygon(sc(neck), fill=BR)
    streaks(im, neck, rnd, 70, (206, 168, 96, 255), 6, 1.0, 1.2)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(196, 82), (214, 84), (220, 90), (214, 92), (196, 92)]), fill=(26, 24, 22, 255))     # the hooked bill
    d.polygon(sc([(214, 86), (222, 88), (220, 94), (216, 90)]), fill=(26, 24, 22, 255))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 190, 82, 3.4, iris=(14, 10, 8, 255))
    od.ellipse(sc([(188.6, 80.4), (190.0, 81.6)]), fill=(230, 220, 200, 220))
    return out


def skua_top():
    rnd = random.Random(4512)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    BR, BRD = (92, 70, 50, 255), (54, 40, 30, 255)
    for s in (-1, 1):
        wing = spline([(cx + s * 12, 96), (cx + s * 50, 84), (cx + s * 96, 92), (cx + s * 106, 104), (cx + s * 80, 110), (cx + s * 40, 118), (cx + s * 12, 120)], 8)
        d.polygon(sc(wing), fill=BRD)
        for k in range(7):                                                      # the primaries, fingered
            x0 = cx + s * (64 + k * 5)
            d.line(sc([(x0, 104), (x0 + s * 6, 116 + k * 0.4)]), fill=(36, 28, 20, 255), width=max(1, int(1.2 * S)))
        d.polygon(sc(spline([(cx + s * 70, 96), (cx + s * 82, 94), (cx + s * 86, 102), (cx + s * 72, 104)], 4)), fill=(236, 232, 220, 255))   # the white flash
        streaks(im, wing, rnd, 40, (110, 84, 58, 200), 8, 0.8, 0.0)
        d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 10, 136), (cx + 10, 136), (cx + 6, 168), (cx, 172), (cx - 6, 168)]), fill=BRD)   # the tail
    body = spline([(cx, 64), (cx + 14, 84), (cx + 16, 120), (cx + 10, 144), (cx, 150), (cx - 10, 144), (cx - 16, 120), (cx - 14, 84), (cx, 64)], 8)
    d.polygon(sc(body), fill=BR)
    streaks(im, body, rnd, 30, (176, 136, 76, 200), 6, 0.7, 1.57)
    d = ImageDraw.Draw(im)
    d.polygon(sc(blob(cx, 66, 11, 12)), fill=BR)
    d.polygon(sc([(cx - 4, 56), (cx + 4, 56), (cx + 2, 42), (cx, 38), (cx - 2, 42)]), fill=(26, 24, 22, 255))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 7, 62, 2.2, iris=(14, 10, 8, 255))
    return out


def peccary_side():
    rnd = random.Random(4513)
    im = new(); d = ImageDraw.Draw(im)
    GR, GRD = (86, 82, 78, 255), (50, 48, 46, 255)
    for x, back in ((70, True), (150, True), (80, False), (160, False)):                     # the thin legs, hooves
        col = GRD if back else (70, 66, 62, 255)
        d.line(sc([(x, 130), (x + 2, 156), (x + 1, 176)]), fill=col, width=int(6 * S))
        d.polygon(sc([(x - 4, 174), (x + 6, 174), (x + 5, 182), (x - 3, 182)]), fill=(30, 28, 26, 255))
    body = spline([(44, 120), (56, 92), (100, 78), (150, 80), (178, 96), (182, 124), (150, 142), (90, 144), (50, 136), (44, 120)], 10)
    d.polygon(sc(body), fill=GR)
    mottle(im, body, rnd, 90, [(130, 126, 118, 200), (40, 38, 36, 200)], 1.2, 3.0, 0.4)
    d = ImageDraw.Draw(im)
    for k in range(24):                                                             # the bristling crest along the back
        x = 60 + k * 5
        y = 84 - math.sin((x - 60) / 120.0 * 3.14) * 8
        d.line(sc([(x, y + 4), (x - 2 + rnd.uniform(-1, 1), y - 6 - rnd.uniform(0, 3))]), fill=GRD, width=max(1, int(1.1 * S)))
    collar = spline([(146, 82), (152, 82), (160, 112), (162, 140), (154, 142), (150, 112)], 6)
    d.polygon(sc(collar), fill=(214, 208, 190, 255))                                          # the pale collar
    head = spline([(170, 90), (196, 96), (214, 110), (216, 124), (200, 130), (176, 128), (166, 112)], 8)
    d.polygon(sc(head), fill=GR)
    mottle(im, head, rnd, 30, [(40, 38, 36, 200)], 1.0, 2.4, 0.3)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(210, 108), (222, 130)]), fill=(196, 150, 140, 255), outline=(170, 40, 40, 255), width=int(1.8 * S))   # the snout's disc, stamp-red at the rim
    d.ellipse(sc([(214, 114), (217, 118)]), fill=(40, 30, 30, 255)); d.ellipse(sc([(214, 121), (217, 125)]), fill=(40, 30, 30, 255))
    d.polygon(sc([(176, 92), (172, 78), (184, 88)]), fill=GRD)                                # the small ear
    d.line(sc([(40, 112), (32, 108)]), fill=GRD, width=int(2 * S))                           # the stub of a tail
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 192, 104, 2.6, iris=(20, 14, 10, 255))
    return out


def peccary_top():
    rnd = random.Random(4514)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    GR, GRD = (86, 82, 78, 255), (50, 48, 46, 255)
    for s in (-1, 1):
        for y in (88, 156):
            d.line(sc([(cx + s * 22, y), (cx + s * 34, y + 6)]), fill=GRD, width=int(6 * S))
            d.ellipse(sc([(cx + s * 34 - 4, y + 2), (cx + s * 34 + 4, y + 10)]), fill=(30, 28, 26, 255))
    body = spline([(cx, 60), (cx + 26, 78), (cx + 30, 120), (cx + 26, 164), (cx, 178), (cx - 26, 164), (cx - 30, 120), (cx - 26, 78), (cx, 60)], 8)
    d.polygon(sc(body), fill=GR)
    mottle(im, body, rnd, 110, [(130, 126, 118, 200), (40, 38, 36, 200)], 1.2, 3.0, 0.4)
    d = ImageDraw.Draw(im)
    for k in range(26):                                                             # the crest down the spine
        y = 70 + k * 4
        d.line(sc([(cx - 3, y), (cx + 3, y + 1)]), fill=GRD, width=max(1, int(1.6 * S)))
    for s in (-1, 1):                                                               # the collar, round over the shoulders
        d.line(sc(spline([(cx + s * 4, 86), (cx + s * 18, 88), (cx + s * 28, 96)], 4)), fill=(214, 208, 190, 255), width=int(4.5 * S))
    head = spline([(cx, 22), (cx + 10, 30), (cx + 16, 56), (cx + 12, 70), (cx - 12, 70), (cx - 16, 56), (cx - 10, 30), (cx, 22)], 8)
    d.polygon(sc(head), fill=GR)
    for s in (-1, 1): d.polygon(sc([(cx + s * 12, 60), (cx + s * 22, 66), (cx + s * 14, 70)]), fill=GRD)     # ears
    d.ellipse(sc([(cx - 8, 14), (cx + 8, 26)]), fill=(196, 150, 140, 255), outline=(170, 40, 40, 255), width=int(1.8 * S))
    for s in (-1, 1): d.ellipse(sc([(cx + s * 3 - 1.4, 18), (cx + s * 3 + 1.4, 21)]), fill=(40, 30, 30, 255))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 11, 42, 2.0, iris=(20, 14, 10, 255))
    return out


# save_all('Fish_Pit_BrokerShark', skua_side(), skua_top())   # redrawn in art_redraw595.py
save_all('Fish_Pit_StampCrab', peccary_side(), peccary_top())
print('ok')
