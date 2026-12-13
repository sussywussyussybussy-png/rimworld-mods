# The stratum's new life, XXIII (13 Dec): four new creatures of the cesspit, all by day.
#   Fish_Pit_WhaleLouse      a whale louse of the leviathan's road: a flat pale crab-like amphipod as big as a hand,
#                            its legs ending in hooks for holding on, that rides the leviathan and drops off on the road;
#                            from above, and side on
#   Fish_Pit_FlyingFish      a flying fish of the drowned sky: a slim blue-backed silver fish with great clear wing-fins
#                            spread wide and the lower lobe of its tail long; side on, gliding, and from above, wings out
#   Fish_Pit_HeartUrchin     a heart urchin of the beating heart: a sea potato, heart-shaped, furred with short
#                            rose-brown spines, a petalled groove down its back; from above, and side on
#   Fish_Pit_Stonefish       a stonefish of the drowned hall: a lump of grey-green stone with warts and weed on it, an
#                            upturned frowning mouth and small eyes high up, venom spines along its back; side on, from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife23.py "<mod>/Textures/OpenSeas"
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




WL, WLD, WLL = (226, 210, 192, 255), (176, 156, 138, 255), (244, 234, 220, 255)


def louse_top():
    rnd = random.Random(4601)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    # the hooked legs out to the sides, three pairs big, two small
    for s in (-1, 1):
        for k, y in enumerate((70, 96, 122, 150, 172)):
            big = k in (1, 2, 3)
            L = 46 if big else 30
            x1, y1 = cx + s * (28 + L * 0.6), y + (k - 2) * 6
            x2, y2 = cx + s * (28 + L), y1 + (k - 2) * 8 + 10
            feeler(d, [(cx + s * 22, y), (x1, y1), (x2, y2)], WLD, 3.0 if big else 2.2)
            d.arc(sc([(x2 - 6, y2 - 6), (x2 + 6, y2 + 6)]), 200 if s > 0 else -20, 340 if s > 0 else 120, fill=OL, width=int(2.2 * S))      # the hook
    # the body: flat, wide segments, the small head at the front
    spine = [(cx, 196), (cx, 176), (cx, 154), (cx, 130), (cx, 106), (cx, 82), (cx, 62)]
    seg_body(d, spine, [18, 40, 54, 60, 60, 54, 40], [WL, WLL])
    d.polygon(sc(blob(cx, 50, 18, 14)), fill=WL)
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        od.ellipse(sc([(cx + s * 8 - 2.4, 42), (cx + s * 8 + 2.4, 47)]), fill=(30, 20, 20, 255))
        feeler(od, [(cx + s * 6, 38), (cx + s * 14, 24), (cx + s * 18, 14)], WLL, 1.2)
    return out


def louse_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = [(30, 124), (60, 118), (92, 114), (124, 114), (156, 116), (180, 120)]
    for k, x in enumerate((60, 86, 112, 138, 160)):
        feeler(d, [(x, 128), (x + 6, 146), (x + 2, 160)], WLD, 2.6)
        d.arc(sc([(x - 4, 156), (x + 8, 168)]), 90, 270, fill=OL, width=int(2 * S))
    seg_body(d, spine, [10, 22, 26, 26, 24, 20], [WL, WLL])
    d.polygon(sc(blob(188, 120, 12, 10)), fill=WL)
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(190, 112), (196, 118)]), fill=(30, 20, 20, 255))
    feeler(od, [(196, 116), (210, 104), (216, 92)], WLL, 1.2)
    return out


FF, FFD, FFS, WING = (60, 96, 160, 255), (36, 60, 112, 255), (214, 222, 232, 255), (196, 220, 244, 255)


def flying_side():
    im = new(); d = ImageDraw.Draw(im)
    # the near wing-fin spread up and back, clear, with rays
    wing = [(130, 104), (96, 40), (72, 30), (60, 40), (86, 96)]
    d.polygon(sc(wing), fill=WING)
    for k in range(6): d.line(sc([(124 - k * 6, 104), (92 - k * 5, 38 + k * 2)]), fill=(120, 150, 190, 200), width=max(1, int(0.8 * S)))
    # the tail, the lower lobe long
    d.polygon(sc([(36, 112), (10, 92), (24, 112), (2, 140), (38, 118)]), fill=FFD)
    body = spline([(36, 114), (80, 100), (140, 98), (186, 104), (200, 112), (186, 120), (140, 126), (80, 124), (36, 116)], 10)
    d.polygon(sc(body), fill=FFS)
    d.polygon(sc(spline([(40, 113), (80, 100), (140, 98), (186, 104), (196, 110), (140, 108), (80, 110), (40, 114)], 10)), fill=FF)
    d.polygon(sc([(96, 118), (76, 140), (104, 124)]), fill=(150, 170, 200, 200))                      # the pelvic fin, a second small wing
    shade(im, mask_of(blob(120, 114, 60, 4)), (255, 255, 255, 255), 3)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    eye(od, 184, 108, 4.0, iris=(20, 20, 30, 255))
    return out


def flying_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1):
        wing = [(cx + s * 8, 80), (cx + s * 80, 92), (cx + s * 100, 120), (cx + s * 82, 130), (cx + s * 8, 116)]
        d.polygon(sc(wing), fill=WING)
        for k in range(7): d.line(sc([(cx + s * 8, 86 + k * 4), (cx + s * (96 - k * 5), 100 + k * 4)]), fill=(120, 150, 190, 200), width=max(1, int(0.8 * S)))
        d.polygon(sc([(cx + s * 6, 150), (cx + s * 30, 166), (cx + s * 6, 160)]), fill=(150, 170, 200, 200))
    d.polygon(sc([(cx, 196), (cx - 16, 222), (cx, 208), (cx + 10, 218)]), fill=FFD)
    body = spline([(cx, 36), (cx + 9, 50), (cx + 10, 110), (cx + 6, 170), (cx, 200), (cx - 6, 170), (cx - 10, 110), (cx - 9, 50), (cx, 36)], 10)
    d.polygon(sc(body), fill=FF)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 7, 50, 3.0, iris=(20, 20, 30, 255))
    return out


HU, HUD, HUL = (168, 104, 96, 255), (120, 70, 66, 255), (204, 150, 140, 255)


def heart_shape(cx, cy, R, sy=1.0):
    pts = []
    for i in range(60):
        t = i * 6.283 / 60
        x = 16 * math.sin(t) ** 3
        y = -(13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t))
        pts.append((cx + x * R / 16, cy + y * R / 16 * sy))
    return pts


def urchin_top():
    rnd = random.Random(4603)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, R = 112, 114, 86
    body = heart_shape(cx, cy, R)
    d.polygon(sc(body), fill=HU)
    mottle(im, body, rnd, 900, [(190, 124, 114, 220), (140, 84, 78, 220), (214, 160, 150, 200)], 0.5, 1.1, 0.1)
    d = ImageDraw.Draw(im)
    # the petals in the back, four, and the groove down the front
    for a in (-2.4, -0.75, 0.75, 2.4):
        pts = [(cx + math.sin(a) * r, cy - 10 - math.cos(a) * r * 0.9) for r in range(6, 50, 4)]
        for (x, y) in pts:
            d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=HUL)
            d.ellipse(sc([(x + 3 - 1.2, y - 1.2), (x + 3 + 1.2, y + 1.2)]), fill=HUL)
    d.line(sc([(cx, cy - 60), (cx, cy - 20)]), fill=HUD, width=int(3 * S))
    shade(im, mask_of(blob(cx - 26, cy - 34, 34, 26)), (240, 200, 190, 255), 14)
    return outlined(im, 1.3)


def urchin_side():
    rnd = random.Random(4604)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 120
    body = blob(cx, cy, 90, 40)
    d.polygon(sc(body), fill=HU)
    mottle(im, body, rnd, 500, [(190, 124, 114, 220), (140, 84, 78, 220)], 0.5, 1.1, 0.1)
    d = ImageDraw.Draw(im)
    for k in range(40):                                                                  # the spines, short, combed back
        a = math.pi + k * math.pi / 40
        x, y = cx + math.cos(a) * 90, cy + math.sin(a) * 40
        d.line(sc([(x, y), (x - 4, y - 3)]), fill=HUD, width=max(1, int(0.8 * S)))
    shade(im, mask_of(blob(cx - 20, cy - 18, 50, 14)), (240, 200, 190, 255), 10)
    return outlined(im, 1.3)


SF, SFD, SFL, WEED = (112, 116, 96, 255), (76, 80, 66, 255), (150, 150, 124, 255), (90, 120, 70, 255)


def stone_side():
    rnd = random.Random(4605)
    im = new(); d = ImageDraw.Draw(im)
    body = spline([(30, 132), (40, 104), (80, 80), (140, 76), (186, 90), (204, 120), (190, 142), (120, 150), (60, 148), (30, 132)], 10)
    d.polygon(sc([(34, 126), (8, 110), (14, 132), (6, 152), (36, 138)]), fill=SFD)                       # the tail
    d.polygon(sc([(120, 140), (140, 168), (100, 152)]), fill=SFD)                                        # the broad pectoral
    d.polygon(sc(body), fill=SF)
    mottle(im, body, rnd, 500, [(140, 140, 112, 230), (80, 84, 70, 230), (160, 110, 90, 200), (190, 180, 150, 200)], 1.0, 3.0, 0.2)
    d = ImageDraw.Draw(im)
    for k in range(9):                                                                   # the warts
        x, y = rnd.uniform(60, 180), rnd.uniform(88, 136)
        d.ellipse(sc([(x - 3, y - 3), (x + 3, y + 3)]), fill=SFL, outline=SFD)
    for k in range(13):                                                                  # the venom spines along the back
        x = 70 + k * 8
        y = 84 - 4 * math.sin(math.pi * k / 12)
        d.polygon(sc([(x - 2, y + 4), (x + 1, y - 7), (x + 3, y + 4)]), fill=SFD)
    for k in range(6):                                                                   # weed growing on it
        x = rnd.uniform(70, 170)
        d.line(sc(spline([(x, 86), (x + rnd.uniform(-6, 6), 72), (x + rnd.uniform(-8, 8), 60)], 6)), fill=WEED, width=int(1.6 * S))
    # the upturned frowning mouth at the front
    d.line(sc(spline([(206, 110), (196, 104), (188, 106)], 6)), fill=(30, 26, 22, 255), width=int(2 * S))
    out = outlined(im, 1.3)
    od = ImageDraw.Draw(out)
    eye(od, 180, 92, 3.0, iris=(150, 40, 30, 255))
    return out


def stone_top():
    rnd = random.Random(4606)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc([(cx, 190), (cx - 22, 220), (cx, 210), (cx + 22, 220)]), fill=SFD)
    for s in (-1, 1): d.polygon(sc([(cx + s * 30, 110), (cx + s * 70, 130), (cx + s * 64, 150), (cx + s * 30, 140)]), fill=SFD)
    body = spline([(cx, 30), (cx + 40, 50), (cx + 44, 110), (cx + 24, 170), (cx, 196), (cx - 24, 170), (cx - 44, 110), (cx - 40, 50), (cx, 30)], 10)
    d.polygon(sc(body), fill=SF)
    mottle(im, body, rnd, 500, [(140, 140, 112, 230), (80, 84, 70, 230), (160, 110, 90, 200), (190, 180, 150, 200)], 1.0, 3.0, 0.2)
    d = ImageDraw.Draw(im)
    for k in range(10):
        y = 60 + k * 11
        d.polygon(sc([(cx - 2, y), (cx, y - 8), (cx + 2, y)]), fill=SFD)
    for k in range(10):
        x, y = rnd.uniform(cx - 30, cx + 30), rnd.uniform(50, 170)
        d.ellipse(sc([(x - 3, y - 3), (x + 3, y + 3)]), fill=SFL, outline=SFD)
    d.line(sc([(cx - 22, 38), (cx, 32), (cx + 22, 38)]), fill=(30, 26, 22, 255), width=int(2 * S))
    out = outlined(im, 1.3)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 16, 52, 2.6, iris=(150, 40, 30, 255))
    return out


save_all('Fish_Pit_WhaleLouse', louse_side(), louse_top())
save_all('Fish_Pit_FlyingFish', flying_side(), flying_top())
save_all('Fish_Pit_HeartUrchin', urchin_side(), urchin_top())
save_all('Fish_Pit_Stonefish', stone_side(), stone_top())
print('ok')
