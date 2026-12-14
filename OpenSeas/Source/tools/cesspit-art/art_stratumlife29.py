# The stratum's new life, XXIX (14 Dec): four new creatures of the cesspit, all by day.
#   Fish_Pit_Opah          an opah of the drowned observatory: a round flat moon of a fish, steel-blue across the back
#                          going rose underneath, spotted all over in white, with crimson fins and lips and a big eye
#                          ringed gold; side on, and from above (thin)
#   Fish_Pit_CarrierShell  a carrier shell of the sea's post office: a snail whose low shell is cemented all over with
#                          other things, shells, pebbles, a stamp-sized square of something, so that it looks like a
#                          parcel; its foot and eye stalks showing under the edge; side on, and from above
#   Fish_Pit_Lionfish      a lionfish of the drowned department store: banded red and cream, with long feathery spines
#                          fanned over its back and great feathered breast fins like a boa on a mannequin; side on, and
#                          from above
#   Fish_Pit_Pipefish      a pipefish of the drowned ballroom: a long thin fish in rings of bone, banded gold and brown,
#                          a little tube snout and a tiny fan of a tail; side on, and from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife29.py "<mod>/Textures/OpenSeas"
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



def spots(im, body, rnd, n, col, rmin, rmax):
    g = new(); gd = ImageDraw.Draw(g)
    m = mask_of(body)
    for k in range(n):
        x, y = rnd.uniform(0, W), rnd.uniform(0, W)
        if m.getpixel((int(x * S), int(y * S))) == 0: continue
        r = rnd.uniform(rmin, rmax)
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g)


# ---- the opah
OB, OR, OC = (96, 116, 150, 255), (220, 130, 130, 255), (200, 40, 50, 255)


def opah_side():
    rnd = random.Random(5301)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(46, 112), (16, 80), (24, 112), (16, 146), (46, 116)], 8)), fill=OC)                     # forked crimson tail
    d.polygon(sc(spline([(150, 66), (130, 30), (120, 36), (110, 70)], 8)), fill=OC)                              # the tall sickle dorsal
    d.polygon(sc(spline([(70, 86), (110, 70), (100, 78)], 6)), fill=OC)
    d.polygon(sc(spline([(70, 140), (110, 156), (120, 150)], 6)), fill=OC)
    body = spline([(44, 112), (70, 84), (110, 66), (160, 66), (196, 86), (212, 108), (204, 132), (176, 152), (120, 162), (70, 144), (44, 114)], 14)
    d.polygon(sc(body), fill=OR)
    shade(im, mask_of(blob(130, 70, 90, 34)), OB, 14)
    spots(im, body, rnd, 90, (250, 250, 250, 230), 1.4, 2.8)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(150, 116), (126, 104), (100, 104), (126, 116)], 8)), fill=OC)                         # the long pectoral, laid back
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    od.polygon(sc(spline([(208, 112), (214, 116), (206, 122)], 4)), fill=OC, outline=OL)                         # crimson lips
    eye(od, 186, 100, 8, iris=(20, 20, 26, 255))
    od.ellipse(sc([(178, 92), (194, 108)]), outline=(220, 180, 70, 255), width=int(1.2 * S))
    return out


def opah_top():
    rnd = random.Random(5302)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 168), (cx - 24, 214), (cx, 200), (cx + 24, 214), (cx, 168)], 8)), fill=OC)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 12, 80), (cx + s * 40, 110), (cx + s * 14, 104)], 6)), fill=OC)
    body = spline([(cx, 22), (cx + 13, 44), (cx + 15, 100), (cx + 10, 150), (cx, 172), (cx - 10, 150), (cx - 15, 100), (cx - 13, 44), (cx, 22)], 12)
    d.polygon(sc(body), fill=OB)
    spots(im, body, rnd, 50, (250, 250, 250, 230), 1.2, 2.4)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    od.line(sc([(cx, 60), (cx, 150)]), fill=OC, width=int(2.4 * S))
    for s in (-1, 1): eye(od, cx + s * 12, 44, 5, iris=(20, 20, 26, 255))
    od.polygon(sc([(cx - 5, 22), (cx, 16), (cx + 5, 22)]), fill=OC, outline=OL)
    return out


# ---- the carrier shell
CS, CSD, FOOT = (170, 150, 120, 255), (120, 104, 82, 255), (196, 176, 150, 255)


def stuck(od, rnd, cx, cy, rx, ry, n, z=1.7):
    for k in range(n):
        a = rnd.uniform(0, 6.28); d = rnd.uniform(0.3, 1.0)
        x, y = cx + math.cos(a) * rx * d, cy + math.sin(a) * ry * d
        kind = rnd.random()
        if kind < 0.35:                                                                         # a little cone shell
            b = rnd.uniform(0, 6.28)
            od.polygon(sc([(x + math.cos(b) * 9 * z, y + math.sin(b) * 9 * z), (x + math.cos(b + 2.4) * 4 * z, y + math.sin(b + 2.4) * 4 * z), (x + math.cos(b - 2.4) * 4 * z, y + math.sin(b - 2.4) * 4 * z)]), fill=rnd.choice(((226, 208, 180, 255), (200, 160, 120, 255))), outline=OL)
        elif kind < 0.65:                                                                       # a pebble
            r = rnd.uniform(3, 6) * z
            od.polygon(sc(blob(x, y, r, r * 0.8, 20)), fill=rnd.choice(((120, 120, 126, 255), (150, 140, 130, 255), (90, 96, 100, 255))), outline=OL)
        elif kind < 0.85:                                                                       # a scallop
            r = rnd.uniform(4, 7) * z
            od.pieslice(sc([(x - r, y - r), (x + r, y + r)]), 200, 340, fill=(230, 180, 160, 255), outline=OL)
        else:                                                                                   # a stamp-sized square of something
            od.polygon(sc([(x - 4 * z, y - 4 * z), (x + 4 * z, y - 4 * z), (x + 4 * z, y + 4 * z), (x - 4 * z, y + 4 * z)]), fill=rnd.choice(((200, 60, 60, 255), (60, 100, 170, 255))), outline=(240, 236, 220, 255))


def carrier_side():
    rnd = random.Random(5303)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(50, 138), (110, 134), (180, 136), (196, 142), (170, 148), (80, 148), (50, 142)], 10)), fill=FOOT)   # the foot
    shell = spline([(60, 136), (80, 104), (112, 88), (150, 92), (178, 112), (186, 136)], 12) + [(60, 136)]
    d.polygon(sc(shell), fill=CS)
    shade(im, mask_of(blob(120, 100, 50, 10)), (200, 184, 156, 255), 8)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for k in range(4): od.arc(sc([(76 + k * 10, 96 + k * 6), (180 - k * 10, 160 - k * 4)]), 200, 340, fill=CSD, width=int(0.9 * S))
    stuck(od, rnd, 122, 108, 52, 14, 22, 1.4)
    for s in (0, 1):                                                                            # eye stalks
        x0 = 186 + s * 6
        od.line(sc([(x0, 140), (x0 + 8, 126)]), fill=FOOT, width=int(2 * S))
        od.ellipse(sc([(x0 + 6, 123), (x0 + 11, 128)]), fill=(20, 20, 20, 255))
    return out


def carrier_top():
    rnd = random.Random(5304)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    d.polygon(sc(blob(cx, cy + 6, 54, 62)), fill=FOOT)
    d.polygon(sc(blob(cx, cy, 58, 56)), fill=CS)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for r in (46, 34, 22, 10): od.arc(sc([(cx - r, cy - r), (cx + r, cy + r)]), 0, 330, fill=CSD, width=int(0.9 * S))
    stuck(od, rnd, cx, cy, 50, 48, 46)
    for s in (-1, 1):
        od.line(sc([(cx + s * 8, cy - 58), (cx + s * 14, cy - 72)]), fill=FOOT, width=int(2 * S))
        od.ellipse(sc([(cx + s * 14 - 3, cy - 75), (cx + s * 14 + 3, cy - 69)]), fill=(20, 20, 20, 255))
    return out


# ---- the lionfish
LR, LC = (180, 60, 50, 255), (236, 220, 196, 255)


def feather(od, x0, y0, x1, y1, col, w=0.9):
    od.line(sc([(x0, y0), (x1, y1)]), fill=col, width=max(1, int(w * S)))
    n = 6
    a = math.atan2(y1 - y0, x1 - x0)
    for k in range(1, n + 1):
        t = k / (n + 1); x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
        for s in (-1, 1): od.line(sc([(x, y), (x + math.cos(a + s * 2.4) * 3, y + math.sin(a + s * 2.4) * 3)]), fill=col, width=max(1, int(0.5 * S)))


def lion_side():
    rnd = random.Random(5305)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(50, 112), (24, 96), (22, 128), (50, 118)], 8)), fill=(220, 200, 180, 200))
    body = spline([(48, 114), (80, 100), (130, 92), (176, 96), (204, 108), (208, 120), (190, 132), (140, 136), (90, 132), (48, 118)], 14)
    d.polygon(sc(body), fill=LC)
    m = new(); md = ImageDraw.Draw(m)
    for x in range(56, 206, 13): md.polygon(sc([(x, 80), (x + 7, 80), (x + 3, 150), (x - 4, 150)]), fill=LR)
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body))); im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    for k in range(9):                                                                          # the great feathered breast fin
        a = 1.7 + k * 0.17
        d.polygon(sc([(160, 118), (160 + math.cos(a) * 62, 118 + math.sin(a) * 62 + 6), (160 + math.cos(a + 0.12) * 60, 118 + math.sin(a + 0.12) * 60 + 6)]), fill=(200, 110, 90, 210))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for k in range(12):                                                                         # the venom spines fanned over the back
        x0 = 70 + k * 10
        feather(od, x0, 98 - (k < 6) * 2, x0 - 10 + k * 1.2, 30 + abs(k - 5) * 4, (190, 70, 60, 255))
    for k in range(9):
        a = 1.7 + k * 0.17
        od.line(sc([(160, 118), (160 + math.cos(a) * 64, 118 + math.sin(a) * 64 + 6)]), fill=(150, 46, 40, 255), width=max(1, int(0.8 * S)))
    eye(od, 190, 106, 5, iris=(120, 30, 30, 255))
    od.line(sc([(196, 100), (204, 92)]), fill=LR, width=int(1.2 * S))                        # a tentacle over the eye
    return out


def lion_top():
    rnd = random.Random(5306)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1):
        for k in range(9):
            a = math.pi / 2 - s * (0.4 + k * 0.17)
            d.polygon(sc([(cx + s * 10, 72), (cx + s * 10 + math.cos(a) * 70 * s * s, 72 + math.sin(a) * 70), (cx + s * 10 + math.cos(a + 0.1) * 68, 72 + math.sin(a + 0.1) * 68)]), fill=(200, 110, 90, 200))
    d.polygon(sc(spline([(cx, 168), (cx - 18, 210), (cx + 18, 210), (cx, 168)], 6)), fill=(220, 200, 180, 200))
    body = spline([(cx, 24), (cx + 15, 44), (cx + 16, 100), (cx + 9, 150), (cx, 172), (cx - 9, 150), (cx - 16, 100), (cx - 15, 44), (cx, 24)], 12)
    d.polygon(sc(body), fill=LC)
    m = new(); md = ImageDraw.Draw(m)
    for y in range(40, 170, 12): md.polygon(sc([(0, y), (W, y), (W, y + 6), (0, y + 6)]), fill=LR)
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body))); im.alpha_composite(m)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for k in range(10): feather(od, cx, 56 + k * 9, cx + (k % 2 * 2 - 1) * 6, 52 + k * 9, (190, 70, 60, 255))
    for s in (-1, 1): eye(od, cx + s * 12, 42, 4.5, iris=(120, 30, 30, 255))
    return out


# ---- the pipefish
PG, PB = (210, 170, 80, 255), (110, 76, 40, 255)


def pipe_side():
    rnd = random.Random(5307)
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(10, 120), (60, 116), (120, 112), (170, 110), (196, 110)], 14)
    top, bot = tubei(spine, [2, 5, 7, 8, 7])
    body = poly(top, bot)
    d.polygon(sc(body), fill=PG)
    m = new(); md = ImageDraw.Draw(m)
    for x in range(14, 196, 6): md.polygon(sc([(x, 90), (x + 3, 90), (x + 3, 140), (x, 140)]), fill=PB)
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body))); im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(196, 106), (220, 108), (220, 112), (196, 114)]), fill=PG)                     # the tube snout
    d.polygon(sc(spline([(14, 120), (2, 112), (2, 128), (14, 121)], 6)), fill=(200, 120, 60, 255))  # the tiny fan of a tail
    d.polygon(sc(spline([(110, 106), (120, 98), (136, 98), (140, 106)], 6)), fill=(230, 210, 150, 200))   # the little dorsal
    out = outlined(im, 0.9)
    od = ImageDraw.Draw(out)
    eye(od, 190, 108, 3.4, iris=(60, 40, 20, 255))
    return out


def pipe_top():
    rnd = random.Random(5308)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = spline([(cx, 12), (cx + 2, 60), (cx - 2, 120), (cx + 1, 180), (cx, 210)], 14)
    top, bot = tubei(spine, [3, 8, 9, 7, 3])
    body = poly(top, bot)
    d.polygon(sc(body), fill=PG)
    m = new(); md = ImageDraw.Draw(m)
    for y in range(14, 210, 6): md.polygon(sc([(0, y), (W, y), (W, y + 3), (0, y + 3)]), fill=PB)
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body))); im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(cx, 208), (cx - 7, 220), (cx + 7, 220), (cx, 208)], 4)), fill=(200, 120, 60, 255))
    out = outlined(im, 0.9)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 4, 26, 2.6, iris=(60, 40, 20, 255))
    return out


save_all('Fish_Pit_Opah', opah_side(), opah_top())
save_all('Fish_Pit_CarrierShell', carrier_side(), carrier_top())
save_all('Fish_Pit_Lionfish', lion_side(), lion_top())
save_all('Fish_Pit_Pipefish', pipe_side(), pipe_top())
