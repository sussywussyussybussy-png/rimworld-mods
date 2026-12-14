# Redraw (13 Dec): two more of the plainest creatures of the cesspit drawn again, properly.
#   Fish_Pit_BedpanCrab      the bedpan spoonbill: a roseate spoonbill, pink with a carmine flash at the shoulder, long
#                            pink legs, the bald greenish head, and the long flat bill ending in a round spoon of white
#                            enamel rimmed blue like a hospital bedpan; side on, and from above
#   Fish_Pit_InnerTubeJelly  the inner-tube moose: a great dark moose, humped at the shoulder, long pale legs, the long
#                            overhanging muzzle and the bell under the throat, broad palmate antlers, and its thick
#                            hollow-haired coat; side on, and from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_spoonbillmoose.py "<mod>/Textures/OpenSeas"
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




PK, PKD, PKL, CAR = (240, 160, 178, 255), (196, 104, 128, 255), (252, 206, 216, 255), (206, 40, 80, 255)
ENA, ENAB = (246, 246, 240, 255), (60, 100, 170, 255)


def spoonbill():
    rnd = random.Random(4411)
    im = new(); d = ImageDraw.Draw(im)
    for x0, x1, far in ((92, 98, True), (104, 112, False)):                     # the legs, long and pink
        col = PKD if far else (226, 120, 140, 255)
        d.line(sc([(x0, 132), (x0 + 2, 166), (x1, 200)]), fill=col, width=int(3.4 * S))
        for t in (-1, 0, 1): d.line(sc([(x1, 200), (x1 + t * 7 + 6, 204)]), fill=col, width=int(1.8 * S))
    body = spline([(40, 104), (58, 88), (96, 80), (130, 84), (146, 100), (138, 124), (110, 136), (70, 132), (46, 120), (40, 104)], 10)
    d.polygon(sc(body), fill=PK)
    shade(im, mask_of(blob(90, 86, 46, 8)), PKL[:3] + (220,), 4)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(96, 92), (120, 88), (134, 100), (112, 108), (96, 104), (96, 92)], 6)), fill=CAR)       # the carmine shoulder
    for k in range(5):                                                            # the folded wing feathers
        d.line(sc(spline([(60 + k * 10, 96 + k), (54 + k * 9, 116), (40 + k * 6, 124)], 5)), fill=PKD, width=max(1, int(1.0 * S)))
    d.polygon(sc([(44, 106), (24, 100), (30, 112), (24, 122), (46, 116)]), fill=(232, 170, 110, 255))             # the tawny tail
    neck = spline([(136, 96), (150, 80), (148, 60), (154, 44), (166, 38)], 8)
    top, bot = tubei(neck, [18, 12, 10, 10, 11])
    d.polygon(sc(poly(top, bot)), fill=PK)
    d.polygon(sc(blob(168, 40, 10, 8)), fill=(190, 204, 160, 255))               # the bald greenish head
    # the bill: long and flat, ending in the enamel bedpan spoon
    d.polygon(sc([(174, 36), (202, 44), (202, 48), (174, 44)]), fill=(150, 150, 140, 255))
    d.ellipse(sc([(196, 34), (220, 58)]), fill=ENA, outline=ENAB, width=int(1.6 * S))
    d.arc(sc([(200, 38), (216, 54)]), 200, 340, fill=(200, 200, 196, 255), width=int(1.0 * S))
    d.ellipse(sc([(201, 38), (205, 42)]), fill=(255, 255, 255, 255))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 168, 38, 2.4, iris=(200, 40, 40, 255))
    return out


def spoonbill_top():
    rnd = random.Random(4412)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc([(cx - 12, 172), (cx, 204), (cx + 12, 172)]), fill=(232, 170, 110, 255))
    body = blob(cx, 132, 34, 50)
    d.polygon(sc(body), fill=PK)
    for s in (-1, 1):                                                              # the folded wings, carmine at the shoulder
        wing = spline([(cx + s * 8, 96), (cx + s * 34, 112), (cx + s * 30, 170), (cx + s * 10, 186)], 8)
        d.line(sc(wing), fill=PKD, width=int(2 * S))
        d.polygon(sc(blob(cx + s * 22, 106, 10, 12)), fill=CAR)
    shade(im, mask_of(blob(cx, 130, 12, 40)), PKL[:3] + (200,), 5)
    d = ImageDraw.Draw(im)
    neck = spline([(cx, 90), (cx - 6, 70), (cx + 4, 52), (cx, 40)], 8)
    top, bot = tubei(neck, [18, 12, 10, 11])
    d.polygon(sc(poly(top, bot)), fill=PK)
    d.polygon(sc(blob(cx, 38, 8, 9)), fill=(190, 204, 160, 255))
    d.polygon(sc([(cx - 3, 32), (cx - 3, 12), (cx + 3, 12), (cx + 3, 32)]), fill=(150, 150, 140, 255))
    d.ellipse(sc([(cx - 12, -6), (cx + 12, 18)]), fill=ENA, outline=ENAB, width=int(1.6 * S))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 6, 38, 1.8, iris=(200, 40, 40, 255))
    return out


MO, MOD, MOL, LEG = (70, 52, 40, 255), (40, 30, 24, 255), (110, 84, 62, 255), (150, 132, 112, 255)
ANT, ANTD = (214, 196, 160, 255), (150, 128, 96, 255)


def antler(d, x, y, s, rnd):
    # a broad palm with tines along its outer edge
    palm = [(x, y), (x + 10 * s, y - 6), (x + 30 * s, y - 14), (x + 42 * s, y - 26), (x + 40 * s, y - 34)]
    tips = []
    for k in range(6):
        t = k / 5
        bx, by = x + (12 + 30 * t) * s, y - 14 - 22 * t
        tips += [(bx - 2 * s, by), (bx + 1 * s, by - 9 - rnd.uniform(0, 4)), (bx + 4 * s, by)]
    pts = [(x, y + 4)] + tips + [(x + 44 * s, y - 32), (x + 36 * s, y - 20), (x + 16 * s, y - 4), (x + 6 * s, y + 6)]
    d.polygon(sc(pts), fill=ANT, outline=ANTD)


def moose():
    rnd = random.Random(4413)
    im = new(); d = ImageDraw.Draw(im)
    def leg(dd, x, y0, col):
        dd.polygon(sc([(x - 7, y0), (x + 7, y0), (x + 4, y0 + 46), (x + 5, y0 + 56), (x - 5, y0 + 56), (x - 4, y0 + 46)]), fill=col)
        dd.polygon(sc([(x - 5, y0 + 56), (x + 6, y0 + 56), (x + 4, y0 + 62), (x - 5, y0 + 62)]), fill=MOD)
    leg(d, 150, 120, (120, 104, 88, 255)); leg(d, 62, 120, (120, 104, 88, 255))
    body = spline([(36, 96), (52, 74), (96, 70), (128, 56), (152, 50), (170, 66), (172, 100), (156, 126), (110, 130), (60, 128), (38, 114), (36, 96)], 10)
    d.polygon(sc(body), fill=MO)
    shade(im, mask_of(blob(130, 60, 30, 12)), MOL[:3] + (200,), 6)                 # the hump
    mottle(im, body, rnd, 70, [(54, 40, 30, 140), (96, 74, 56, 120)], 2, 5)
    d = ImageDraw.Draw(im)
    leg(d, 158, 122, LEG); leg(d, 70, 122, LEG)
    # the head: long, the heavy overhanging muzzle, the bell under the throat
    head = spline([(160, 64), (178, 62), (202, 76), (214, 96), (208, 108), (196, 106), (178, 94), (164, 86), (160, 64)], 8)
    d.polygon(sc(head), fill=MO)
    d.polygon(sc(spline([(176, 96), (178, 112), (172, 124), (168, 110), (170, 96)], 5)), fill=MO)     # the bell
    d.polygon(sc(blob(176, 60, 5, 8)), fill=MO)
    antler(d, 172, 58, -1, rnd); antler(d, 178, 58, 1, rnd)
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 186, 76, 2.4, iris=(40, 24, 12, 255))
    od.ellipse(sc([(208, 96), (212, 100)]), fill=MOD)
    return out


def moose_top():
    rnd = random.Random(4414)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for y, s in ((86, 1), (86, -1), (172, 1), (172, -1)):
        d.polygon(sc(blob(cx + s * 34, y, 8, 10)), fill=LEG)
    d.polygon(sc(blob(cx, 194, 4, 6)), fill=MOD)
    body = blob(cx, 130, 36, 66)
    d.polygon(sc(body), fill=MO)
    shade(im, mask_of(blob(cx, 92, 20, 18)), MOL[:3] + (200,), 6)
    mottle(im, body, rnd, 70, [(54, 40, 30, 140), (96, 74, 56, 120)], 2, 5)
    d = ImageDraw.Draw(im)
    head = spline([(cx - 12, 68), (cx - 14, 46), (cx - 9, 22), (cx, 16), (cx + 9, 22), (cx + 14, 46), (cx + 12, 68)], 8)
    d.polygon(sc(head), fill=MO)
    for s in (-1, 1):                                                                 # the antlers, spread wide
        pts = [(cx + s * 8, 52)]
        for k in range(6):
            a = math.radians(-60 + k * 22)
            pts += [(cx + s * (30 + 30 * math.cos(a)), 50 + 30 * math.sin(a) - 4), (cx + s * (34 + 38 * math.cos(a)), 50 + 38 * math.sin(a) - 4), (cx + s * (32 + 30 * math.cos(a + 0.2)), 50 + 30 * math.sin(a + 0.2) - 4)]
        pts += [(cx + s * 30, 80), (cx + s * 10, 60)]
        d.polygon(sc(pts), fill=ANT, outline=ANTD)
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 11, 40, 2.2, iris=(40, 24, 12, 255))
    return out


save_all('Fish_Pit_BedpanCrab', spoonbill(), spoonbill_top())
save_all('Fish_Pit_InnerTubeJelly', moose(), moose_top())
print('ok')
