# Redraw (13 Dec): two more of the plainest creatures of the cesspit drawn again, properly.
#   Fish_Pit_TrunkCallWhale  the trunk-call whale of the drowned exchange: a slate-blue whale's body with a pale grooved
#                            throat and paddle flippers, a long camel's neck ridged in a spiral like a telephone cord, and a
#                            small tapir head whose trunk ends in a flared brass bell like an old mouthpiece; side on, and
#                            from above
#   Fish_Pit_DeepAngler      the deep angler: a dog-sized black anglerfish with a violet sheen and a cold rim of light on
#                            it, its great jaw open on long glassy needle teeth, a glowing lure on a rod arched over its
#                            brow and a row of pale lights down its side; side on, and from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_trunkangler.py "<mod>/Textures/OpenSeas"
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


TW, TWD, TWL, TB, BRASS, BRD = (74, 96, 122, 255), (50, 66, 88, 255), (112, 136, 160, 255), (206, 212, 204, 255), (214, 170, 72, 255), (150, 110, 40, 255)


def cord_neck(d, spine, w0, w1):
    sp = spline(spine, 8)
    top, bot = tubei(sp, [w0, (w0 + w1) / 2, w1])
    d.polygon(sc(top + bot[::-1]), fill=TW)
    # the spiral ridges: slanting bands across the neck, light with a dark edge under, like a telephone cord
    for i in range(2, len(top) - 3, 3):
        d.line(sc([top[i], bot[i + 2]]), fill=TWD, width=max(1, int(3.0 * S)))
        d.line(sc([top[i - 1], bot[i + 1]]), fill=TWL, width=max(1, int(1.8 * S)))
    return top, bot


def trunk_side():
    rnd = random.Random(4801)
    im = new(); d = ImageDraw.Draw(im)
    # far flippers
    d.polygon(sc(spline([(118, 150), (132, 186), (124, 196), (110, 170)], 8)), fill=TWD)
    d.polygon(sc(spline([(52, 150), (60, 182), (50, 190), (42, 160)], 8)), fill=TWD)
    # the flukes
    d.polygon(sc(spline([(30, 126), (8, 100), (2, 108), (16, 128), (2, 150), (10, 156), (30, 134)], 8)), fill=TWD)
    body = spline([(26, 130), (50, 104), (96, 94), (140, 98), (162, 116), (158, 146), (120, 164), (70, 164), (36, 148), (26, 130)], 10)
    d.polygon(sc(body), fill=TW)
    mottle(im, body, rnd, 60, [(90, 112, 138, 140), (60, 80, 104, 140)], 2, 5, 1.6)
    d = ImageDraw.Draw(im)
    belly = spline([(60, 156), (100, 164), (140, 156), (158, 140), (130, 150), (90, 154)], 10)
    d.polygon(sc(belly), fill=TB)
    for k in range(6):                                                                  # the throat grooves
        y = 146 + k * 2.6
        d.line(sc(spline([(96, y + 6), (124, y + 2), (152, y - 6)], 8)), fill=(160, 170, 166, 255), width=max(1, int(0.8 * S)))
    # the neck, up and forward, ridged like a telephone cord
    neck = [(138, 108), (150, 84), (160, 62), (170, 46), (180, 38)]
    cord_neck(d, neck, 30, 16)
    # the head, small, like a tapir's
    head = spline([(170, 40), (180, 28), (198, 26), (208, 34), (204, 46), (188, 50), (172, 48)], 8)
    d.polygon(sc(head), fill=TW)
    d.ellipse(sc([(178, 22), (188, 32)]), fill=TWD)                                     # the little round ear
    # the trunk, curled down, ending in the brass bell
    tr = [(204, 38), (214, 46), (218, 60), (212, 72), (204, 78)]
    top, bot = tubei(tr, [9, 7, 6])
    d.polygon(sc(top + bot[::-1]), fill=TW)
    for i in range(1, len(top), 3): d.line(sc([top[i], bot[i]]), fill=TWD, width=max(1, int(0.8 * S)))
    d.polygon(sc([(206, 74), (190, 82), (194, 92), (210, 86)]), fill=BRASS)          # the bell, flared
    d.ellipse(sc([(186, 80), (200, 96)]), fill=BRASS)
    d.ellipse(sc([(189, 83), (197, 93)]), fill=(70, 50, 20, 255))
    # the front flipper over the belly
    d.polygon(sc(spline([(130, 136), (150, 170), (146, 186), (132, 180), (122, 148)], 8)), fill=TWL)
    d.polygon(sc(spline([(58, 142), (68, 172), (60, 182), (48, 158)], 8)), fill=TWL)
    for k in range(5):                                                                  # barnacles
        x, y = rnd.uniform(60, 140), rnd.uniform(100, 120)
        d.ellipse(sc([(x - 2.2, y - 1.6), (x + 2.2, y + 1.6)]), fill=(220, 220, 210, 255))
    shade(im, mask_of(blob(90, 102, 60, 10)), (170, 196, 220, 255), 8)
    out = outlined(im, 1.4)
    od = ImageDraw.Draw(out)
    od.arc(sc([(186, 81), (199, 95)]), 0, 360, fill=BRD, width=max(1, int(1 * S)))
    od.line(sc([(192, 83), (198, 80)]), fill=(255, 236, 170, 255), width=max(1, int(1 * S)))
    eye(od, 196, 32, 3.2, iris=(30, 24, 20, 255))
    return out


def trunk_top():
    rnd = random.Random(4802)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 196), (cx - 30, 216), (cx - 26, 222), (cx, 210), (cx + 26, 222), (cx + 30, 216), (cx, 196)], 8)), fill=TWD)
    for s in (-1, 1):
        d.polygon(sc(spline([(cx + s * 30, 118), (cx + s * 70, 132), (cx + s * 78, 146), (cx + s * 36, 140)], 8)), fill=TWL)
        d.polygon(sc(spline([(cx + s * 26, 168), (cx + s * 52, 180), (cx + s * 50, 190), (cx + s * 24, 182)], 8)), fill=TWL)
    body = blob(cx, 150, 40, 54)
    d.polygon(sc(body), fill=TW)
    mottle(im, body, rnd, 60, [(90, 112, 138, 140), (60, 80, 104, 140)], 2, 5, 1.6)
    d = ImageDraw.Draw(im)
    neck = [(cx, 104), (cx + 2, 84), (cx, 64), (cx - 2, 46)]
    cord_neck(d, neck, 28, 16)
    head = blob(cx - 2, 36, 12, 14)
    d.polygon(sc(head), fill=TW)
    tr = [(cx - 2, 24), (cx + 4, 14), (cx + 16, 10), (cx + 24, 16)]
    top, bot = tubei(tr, [9, 7, 6])
    d.polygon(sc(top + bot[::-1]), fill=TW)
    d.ellipse(sc([(cx + 20, 10), (cx + 34, 24)]), fill=BRASS)
    d.ellipse(sc([(cx + 23, 13), (cx + 31, 21)]), fill=(70, 50, 20, 255))
    shade(im, mask_of(blob(cx - 14, 140, 18, 40)), (170, 196, 220, 110), 10)
    out = outlined(im, 1.4)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx - 2 + s * 8, 34, 2.6, iris=(30, 24, 20, 255))
    return out


AN, AND, ANV, TOOTH, GUM, LURE = (30, 26, 38, 255), (16, 14, 22, 255), (70, 50, 96, 255), (226, 236, 244, 255), (110, 24, 40, 255), (140, 255, 220, 255)


def teeth(d, x0, y0, x1, y1, n, L, up, rnd):
    for k in range(n):
        t = (k + 0.5) / n
        x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
        l = L * rnd.uniform(0.6, 1.1)
        tip = (x + rnd.uniform(-3, 3), y + (l if up else -l))
        d.polygon(sc([(x - 1.6, y), tip, (x + 1.6, y)]), fill=TOOTH, outline=(150, 170, 190, 255))


def lure_glow(out, x, y, r):
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(x - r * 2.4, y - r * 2.4), (x + r * 2.4, y + r * 2.4)]), fill=LURE[:3] + (130,))
    g = g.filter(ImageFilter.GaussianBlur(3.5 * S))
    out.alpha_composite(g)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=LURE, outline=OL)
    od.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x, y - r * 0.1)]), fill=(240, 255, 250, 255))


def angler_side():
    rnd = random.Random(4803)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(40, 120), (12, 96), (6, 104), (18, 122), (6, 142), (14, 148), (40, 128)], 8)), fill=AND)   # tail
    d.polygon(sc(spline([(80, 74), (96, 60), (112, 64), (106, 80)], 8)), fill=AND)                                   # dorsal
    # the open mouth: the gape first, dark red, then the jaws round it
    d.polygon(sc([(150, 102), (212, 72), (218, 82), (214, 150), (204, 160), (150, 138)]), fill=GUM)
    body = spline([(36, 122), (52, 90), (96, 70), (144, 72), (178, 82), (156, 104), (152, 122), (162, 146), (130, 170), (80, 170), (46, 150), (36, 122)], 10)
    d.polygon(sc(body), fill=AN)
    mottle(im, body, rnd, 160, [(60, 44, 80, 180), (20, 16, 26, 200)], 3, 8, 2)
    d = ImageDraw.Draw(im)
    upper = spline([(144, 80), (180, 76), (212, 70), (218, 76), (186, 90), (156, 104)], 8)
    lower = spline([(152, 140), (184, 150), (218, 150), (222, 160), (200, 172), (150, 160)], 8)
    d.polygon(sc(upper), fill=AN)
    d.polygon(sc(lower), fill=AN)
    teeth(d, 160, 96, 214, 76, 9, 16, True, rnd)
    teeth(d, 156, 152, 218, 154, 10, 22, False, rnd)
    # the pectoral fin
    d.polygon(sc(spline([(106, 130), (90, 150), (96, 162), (118, 146)], 8)), fill=ANV)
    # the cold rim light along the back, and the violet sheen
    shade(im, mask_of(spline([(50, 92), (96, 70), (144, 72), (176, 80), (140, 84), (96, 84), (56, 104)], 8)), (130, 150, 230, 130), 2)
    shade(im, mask_of(blob(100, 112, 40, 24)), (110, 80, 150, 110), 12)
    out = outlined(im, 1.3)
    od = ImageDraw.Draw(out)
    for k in range(7):                                                                   # the lights down its side
        x = 60 + k * 14
        y = 132 + math.sin(k * 0.7) * 3
        od.ellipse(sc([(x - 1.8, y - 1.8), (x + 1.8, y + 1.8)]), fill=(150, 230, 255, 255))
    eye(od, 150, 88, 3, iris=(20, 20, 30, 255))
    # the rod, arched over the brow, and the lure
    od.line(sc(spline([(130, 70), (140, 40), (166, 26), (190, 26), (198, 38)], 10)), fill=OL, width=int(3.2 * S))
    od.line(sc(spline([(130, 70), (140, 40), (166, 26), (190, 26), (198, 38)], 10)), fill=ANV, width=int(1.8 * S))
    lure_glow(out, 198, 44, 6)
    return out


def angler_top():
    rnd = random.Random(4804)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 190), (cx - 24, 218), (cx - 18, 222), (cx, 206), (cx + 18, 222), (cx + 24, 218), (cx, 190)], 8)), fill=AND)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 40, 120), (cx + s * 72, 132), (cx + s * 70, 146), (cx + s * 40, 138)], 8)), fill=ANV)
    body = spline([(cx, 196), (cx - 30, 170), (cx - 50, 120), (cx - 58, 82), (cx - 44, 60), (cx, 54), (cx + 44, 60), (cx + 58, 82), (cx + 50, 120), (cx + 30, 170), (cx, 196)], 10)
    d.polygon(sc(body), fill=AN)
    mottle(im, body, rnd, 160, [(60, 44, 80, 180), (20, 16, 26, 200)], 3, 8, 2)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(cx - 50, 70), (cx, 46), (cx + 50, 70), (cx + 40, 62), (cx, 54), (cx - 40, 62)], 8)), fill=GUM)
    teeth(d, cx - 46, 64, cx + 46, 64, 12, 14, False, rnd)
    shade(im, mask_of(blob(cx - 20, 110, 16, 50)), (130, 150, 230, 80), 8)
    out = outlined(im, 1.3)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        eye(od, cx + s * 22, 78, 2.8, iris=(20, 20, 30, 255))
        for k in range(5):
            y = 100 + k * 16
            od.ellipse(sc([(cx + s * 34 - 1.6, y - 1.6), (cx + s * 34 + 1.6, y + 1.6)]), fill=(150, 230, 255, 255))
    od.line(sc(spline([(cx, 70), (cx + 4, 44), (cx, 30), (cx - 4, 24)], 10)), fill=OL, width=int(3.2 * S))
    od.line(sc(spline([(cx, 70), (cx + 4, 44), (cx, 30), (cx - 4, 24)], 10)), fill=ANV, width=int(1.8 * S))
    lure_glow(out, cx - 4, 22, 6)
    return out


save_all('Fish_Pit_TrunkCallWhale', trunk_side(), trunk_top())
save_all('Fish_Pit_DeepAngler', angler_side(), angler_top())
print('ok')
