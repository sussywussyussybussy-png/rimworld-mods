# Redraw (13 Dec): two more of the plainest creatures of the cesspit drawn again, properly.
#   Fish_Pit_MeteorSnail  the meteor chiton: eight overlapping plates of black pitted iron grown from the fallen stars,
#                         rust in the pits and bright where they rub, set in a leathery girdle furred with silver
#                         dust; from above, and side on, clamped low to the stone like a dropped gauntlet
#   Fish_Pit_PulseCrab    the pulse flea: a glossy red-brown flea as big as a thumb, flattened from side to side, its
#                         plates backed with combs of black spines, the great folded hind legs it leaps with when the
#                         heart's floor beats; side on, and from above, narrow as a seed
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_chitonflea.py "<mod>/Textures/OpenSeas"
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

IRON, IRD, RUST, BRIGHT, GIRD = (52, 52, 56, 255), (30, 30, 34, 255), (150, 80, 40, 255), (170, 172, 180, 255), (96, 86, 74, 255)


def chiton_top():
    rnd = random.Random(4541)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    # the girdle: a leathery oval rim, furred with the silver dust
    gird = blob(cx, cy, 92, 50)
    d.polygon(sc(gird), fill=GIRD)
    mottle(im, gird, rnd, 380, [(190, 190, 196, 230), (140, 130, 116, 220), (70, 62, 54, 220)], 0.6, 1.4, 0.1)
    d = ImageDraw.Draw(im)
    # the eight plates, from the tail forwards so each laps over the one behind it
    for k in range(7, -1, -1):
        x0 = cx - 76 + k * 19
        w = 22 if 0 < k < 7 else 20
        hh = 36 if 0 < k < 7 else 30
        if k == 0:                                                                                 # the head plate, a half moon
            pl = spline([(x0 + 18, cy - hh), (x0 + 2, cy - hh * 0.7), (x0 - 4, cy), (x0 + 2, cy + hh * 0.7), (x0 + 18, cy + hh), (x0 + 22, cy)], 6)
        elif k == 7:                                                                               # the tail plate
            pl = spline([(x0, cy - hh), (x0 + 18, cy - hh * 0.7), (x0 + 24, cy), (x0 + 18, cy + hh * 0.7), (x0, cy + hh), (x0 + 4, cy)], 6)
        else:
            pl = spline([(x0, cy - hh), (x0 + w * 0.6, cy - hh - 2), (x0 + w, cy - hh + 4), (x0 + w + 3, cy), (x0 + w, cy + hh - 4), (x0 + w * 0.6, cy + hh + 2), (x0, cy + hh), (x0 + 4, cy)], 6)
        d.polygon(sc(pl), fill=IRON, outline=OL)
        d.line(sc([(x0 + w * 0.5, cy - hh + 6), (x0 + w * 0.5 + 2, cy + hh - 6)]), fill=IRD, width=int(1.2 * S))      # the keel ridge's shoulder
        d.line(sc([(x0 + 6, cy - 6), (x0 + w - 2, cy - 4)]), fill=BRIGHT, width=int(2.4 * S))                          # rubbed bright along the keel
        for i in range(9):                                                                         # the pits, rusty in the bottom
            x, y = x0 + rnd.uniform(3, w - 2), cy + rnd.uniform(-hh + 6, hh - 6)
            r = rnd.uniform(0.9, 2.0)
            d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=RUST)
            d.arc(sc([(x - r, y - r), (x + r, y + r)]), 200, 340, fill=IRD, width=max(1, int(0.6 * S)))
    shade(im, mask_of(blob(cx, cy - 20, 80, 16)), (200, 200, 210, 90), 10)                         # the light along the back
    out = outlined(im, 1.4)
    return out


def chiton_side():
    rnd = random.Random(4542)
    im = new(); d = ImageDraw.Draw(im)
    cx, base = 112, 132
    d.polygon(sc([(cx - 94, base), (cx - 88, base - 6), (cx + 88, base - 6), (cx + 96, base), (cx + 88, base + 4), (cx - 88, base + 4)]), fill=GIRD)   # the girdle, flat on the stone
    mottle(im, [(cx - 94, base - 6), (cx + 96, base - 6), (cx + 96, base + 4), (cx - 94, base + 4)], rnd, 120, [(190, 190, 196, 230), (70, 62, 54, 220)], 0.6, 1.2, 0.1)
    d = ImageDraw.Draw(im)
    for k in range(7, -1, -1):                                                                     # the plates, each a low arch lapping the next
        x0 = cx + 76 - k * 21
        top = base - 6 - 30 * math.sin(math.pi * (0.12 + 0.76 * (7 - k) / 7.0)) ** 0.7
        pl = spline([(x0 - 14, base - 6), (x0 - 10, top + 6), (x0 + 2, top), (x0 + 12, top + 2), (x0 + 14, base - 6)], 6)
        d.polygon(sc(pl), fill=IRON, outline=OL)
        d.line(sc([(x0 - 6, top + 5), (x0 + 8, top + 3)]), fill=BRIGHT, width=int(2.0 * S))
        for i in range(4):
            x, y = x0 + rnd.uniform(-9, 9), rnd.uniform(top + 8, base - 10)
            r = rnd.uniform(0.9, 1.7)
            d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=RUST)
    out = outlined(im, 1.4)
    return out


FL, FLD, FLL = (150, 60, 34, 255), (96, 34, 20, 255), (214, 130, 90, 255)


def flea_side():
    rnd = random.Random(4543)
    im = new(); d = ImageDraw.Draw(im)
    # legs behind the body: the far ones darker
    for (hx, hy, kx, ky, fx, fy, w) in ((128, 140, 112, 176, 96, 192, 3.2), (100, 140, 90, 172, 76, 186, 2.6), (74, 132, 64, 166, 50, 184, 2.4)):
        d.line(sc([(hx - 6, hy), (kx - 6, ky), (fx - 6, fy)]), fill=FLD, width=int(w * S), joint='curve')
    # the body: tall, narrow from the side's view, segmented
    body = spline([(56, 116), (64, 80), (96, 58), (140, 56), (176, 72), (190, 102), (182, 134), (150, 150), (104, 152), (70, 140), (56, 116)], 10)
    d.polygon(sc(body), fill=FL)
    for k in range(7):                                                                             # the plates, each backed with a comb of black spines
        x = 90 + k * 14
        top = 58 + abs(k - 3) * 3.5
        d.line(sc(spline([(x, top), (x + 4, 100), (x - 2, 150 - abs(k - 3) * 2)], 6)), fill=FLD, width=int(1.4 * S))
        for i in range(6):
            yy = top + 4 + i * 4
            d.line(sc([(x, yy), (x + 4, yy + 1.5)]), fill=(30, 14, 10, 255), width=max(1, int(0.8 * S)))
    head = spline([(64, 84), (44, 92), (36, 112), (44, 130), (60, 134), (70, 110)], 6)
    d.polygon(sc(head), fill=FL)
    for i in range(7):                                                                             # the comb below the head
        d.line(sc([(46 + i * 3, 130), (48 + i * 3, 140)]), fill=(30, 14, 10, 255), width=max(1, int(0.9 * S)))
    shade(im, mask_of(blob(120, 76, 50, 14)), (255, 200, 170, 160), 6)                             # the gloss along the back
    d = ImageDraw.Draw(im)
    # the near legs: the hind pair great and folded, ready
    d.line(sc([(150, 132), (176, 160), (150, 178), (186, 204)]), fill=FL, width=int(7 * S), joint='curve')
    d.line(sc([(186, 204), (200, 206)]), fill=FLD, width=int(2.6 * S))
    d.line(sc([(118, 140), (124, 168), (108, 186), (118, 198)]), fill=FL, width=int(4.4 * S), joint='curve')
    d.line(sc([(86, 138), (84, 164), (70, 180), (76, 194)]), fill=FL, width=int(3.6 * S), joint='curve')
    for (a, b) in (((176, 160), (150, 178)), ((124, 168), (108, 186))):                           # bristles on the shins
        for i in range(4):
            t = (i + 1) / 5.0
            x, y = a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t
            d.line(sc([(x, y), (x + 4, y + 2)]), fill=(30, 14, 10, 255), width=max(1, int(0.7 * S)))
    feeler(d, [(48, 98), (40, 90), (36, 84)], FLD, 1.4)
    d.line(sc([(38, 120), (28, 132)]), fill=FLD, width=int(1.6 * S))                              # the mouthparts, pointing down
    out = outlined(im, 1.4)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(49, 101), (55, 107)]), fill=(20, 8, 6, 255))                                   # the small dark eye
    od.ellipse(sc([(50.5, 102), (52, 103.5)]), fill=(230, 160, 130, 255))
    return out


def flea_top():
    rnd = random.Random(4544)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1):                                                                              # the legs, splayed out from under it
        d.line(sc([(cx + s * 8, 140), (cx + s * 34, 156), (cx + s * 30, 196)]), fill=FL, width=int(6 * S), joint='curve')
        d.line(sc([(cx + s * 8, 116), (cx + s * 28, 126), (cx + s * 34, 150)]), fill=FL, width=int(3.6 * S), joint='curve')
        d.line(sc([(cx + s * 7, 92), (cx + s * 26, 94), (cx + s * 34, 112)]), fill=FL, width=int(3.2 * S), joint='curve')
    body = spline([(cx, 46), (cx + 16, 64), (cx + 20, 110), (cx + 18, 160), (cx, 186), (cx - 18, 160), (cx - 20, 110), (cx - 16, 64), (cx, 46)], 10)
    d.polygon(sc(body), fill=FL)
    for k in range(8):
        y = 70 + k * 14
        d.arc(sc([(cx - 19, y - 6), (cx + 19, y + 6)]), 20, 160, fill=FLD, width=int(1.4 * S))
    d.polygon(sc(blob(cx, 40, 10, 12)), fill=FL)
    shade(im, mask_of(blob(cx - 4, 112, 5, 60)), (255, 200, 170, 170), 4)
    out = outlined(im, 1.4)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): od.ellipse(sc([(cx + s * 8 - 1.6, 36), (cx + s * 8 + 1.6, 40)]), fill=(20, 8, 6, 255))
    return out


save_all('Fish_Pit_MeteorSnail', chiton_side(), rot90(rot90(rot90(chiton_top()))))
save_all('Fish_Pit_PulseCrab', flea_side(), flea_top(), flip=True)
print('ok')
