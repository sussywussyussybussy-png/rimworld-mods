# The stratum's new life, XXVII (14 Dec): four new creatures of the cesspit, all by day.
#   Fish_Pit_Lanternshark  a lanternshark of the drowned lighthouse: a little dark-brown shark with big green eyes, a
#                          spine before each dorsal fin and a black belly lit with rows of blue lights; side on, and from
#                          above
#   Fish_Pit_Needlefish    a needlefish of the drowned lido: a long thin silver fish, green-blue on the back, its jaws
#                          drawn out in a beak of needle teeth, its tail's lower lobe the longer; side on, and from above
#   Fish_Pit_WatchmanGoby  a watchman goby of the drowned cinema: a stout yellow goby flecked with blue, big eyes set
#                          high, two sails of dorsal fin, sitting up on its fins to watch; side on, and from above
#   Fish_Pit_Cowfish       a cowfish of the drowned toyshop: a yellow box of a fish plated in hexagons and dotted blue,
#                          two horns forward over its eyes and two back from its tail end, a pouting mouth, little fins
#                          going like a wind-up toy's; side on, and from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife27.py "<mod>/Textures/OpenSeas"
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



LS, LSD, LSB = (92, 70, 54, 255), (60, 46, 36, 255), (24, 20, 22, 255)


def photos(out, pts, col):
    g = new(); gd = ImageDraw.Draw(g)
    for x, y in pts: gd.ellipse(sc([(x - 1.3, y - 1.3), (x + 1.3, y + 1.3)]), fill=col + (255,))
    out.alpha_composite(glow_of(g, col + (255,), 2.2, 1.6))
    out.alpha_composite(g)


def lshark_side():
    rnd = random.Random(5201)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(40, 112), (10, 80), (16, 108), (24, 124), (40, 118)], 8)), fill=LSD)                  # the tail, upper lobe long
    for x0, h in ((90, 22), (140, 20)):
        d.polygon(sc(spline([(x0 - 10, 102), (x0 - 2, 102 - h), (x0 + 6, 102 - h + 4), (x0 + 12, 102)], 8)), fill=LSD)
    body = spline([(36, 116), (60, 104), (110, 96), (160, 96), (196, 104), (212, 114), (200, 124), (160, 130), (110, 130), (60, 126), (36, 118)], 12)
    d.polygon(sc(body), fill=LS)
    belly = spline([(60, 124), (110, 120), (170, 120), (204, 118), (196, 126), (160, 131), (110, 131), (60, 127)], 10)
    d.polygon(sc(belly), fill=LSB)
    d.polygon(sc(spline([(160, 122), (142, 140), (152, 144), (170, 126)], 8)), fill=LSD)
    d.polygon(sc(spline([(110, 126), (98, 138), (108, 140), (118, 128)], 8)), fill=LSD)
    mottle(im, body, rnd, 40, [(110, 86, 66, 180), (70, 54, 42, 180)], 3, 7, 1.6)
    shade(im, mask_of(blob(130, 100, 70, 6)), (140, 116, 92, 255), 5)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for x0, h in ((90, 22), (140, 20)): od.line(sc([(x0 - 8, 101), (x0 - 2, 102 - h - 3)]), fill=(230, 220, 200, 255), width=max(1, int(1.1 * S)))   # the spines
    for k in range(5): od.line(sc([(172 + k * 3.2, 106), (171 + k * 3.2, 116)]), fill=LSD, width=max(1, int(0.9 * S)))  # the gill slits
    eye(od, 194, 108, 5, iris=(70, 200, 150, 255))
    od.line(sc(spline([(208, 118), (198, 122), (188, 121)], 6)), fill=OL, width=int(1.2 * S))
    photos(out, [(x, 124 + rnd.uniform(-1.5, 1.5)) for x in range(64, 200, 5)] + [(x, 128) for x in range(70, 180, 7)], (90, 170, 255))
    return out


def lshark_top():
    rnd = random.Random(5202)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 180), (cx - 8, 214), (cx + 4, 222), (cx + 14, 200), (cx, 180)], 8)), fill=LSD)
    for s in (-1, 1):
        d.polygon(sc(spline([(cx + s * 14, 70), (cx + s * 48, 96), (cx + s * 44, 104), (cx + s * 12, 92)], 8)), fill=LSD)
        d.polygon(sc(spline([(cx + s * 10, 124), (cx + s * 28, 140), (cx + s * 24, 146), (cx + s * 8, 136)], 8)), fill=LSD)
    body = spline([(cx, 14), (cx + 16, 30), (cx + 20, 80), (cx + 14, 140), (cx + 6, 186), (cx - 6, 186), (cx - 14, 140), (cx - 20, 80), (cx - 16, 30), (cx, 14)], 12)
    d.polygon(sc(body), fill=LS)
    mottle(im, body, rnd, 40, [(110, 86, 66, 180), (70, 54, 42, 180)], 3, 7, 1.6)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for y in (84, 126): od.line(sc([(cx, y), (cx, y + 10)]), fill=(230, 220, 200, 255), width=max(1, int(1.2 * S)))
    for s in (-1, 1): eye(od, cx + s * 12, 34, 4, iris=(70, 200, 150, 255))
    photos(out, [(cx + s * 19, y) for s in (-1, 1) for y in range(50, 130, 8)], (90, 170, 255))
    return out


NF, NFB, NFS = (190, 204, 210, 255), (60, 120, 130, 255), (236, 242, 244, 255)


def needle_side():
    rnd = random.Random(5203)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(30, 112), (12, 96), (16, 110), (6, 136), (30, 116)], 8)), fill=NFB)                     # lower lobe the longer
    d.polygon(sc(spline([(46, 106), (54, 94), (64, 96), (62, 108)], 6)), fill=NFB)
    d.polygon(sc(spline([(46, 120), (54, 130), (66, 128), (62, 118)], 6)), fill=NFB)
    body = spline([(28, 114), (50, 106), (100, 102), (150, 104), (176, 108), (180, 114), (176, 120), (150, 123), (100, 124), (50, 120), (28, 115)], 12)
    d.polygon(sc(body), fill=NF)
    d.polygon(sc(spline([(30, 112), (60, 104), (110, 101), (160, 104), (178, 110), (150, 108), (110, 108), (60, 110)], 10)), fill=NFB)   # the back
    d.polygon(sc([(176, 110), (222, 111), (176, 113)]), fill=NFB)                                              # upper jaw
    d.polygon(sc([(176, 114), (218, 113), (176, 118)]), fill=(150, 170, 176, 255))                             # lower jaw
    shade(im, mask_of(blob(100, 118, 70, 4)), NFS, 3)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for x in range(182, 216, 4):
        od.line(sc([(x, 112), (x + 1, 110.5)]), fill=(250, 250, 250, 255), width=max(1, int(0.6 * S)))
        od.line(sc([(x + 2, 113.6), (x + 3, 115)]), fill=(250, 250, 250, 255), width=max(1, int(0.6 * S)))
    od.line(sc(spline([(40, 114), (100, 112), (170, 113)], 8)), fill=(120, 150, 160, 255), width=max(1, int(0.8 * S)))
    eye(od, 172, 110, 3.6, iris=(40, 60, 70, 255))
    return out


def needle_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 190), (cx - 12, 216), (cx, 210), (cx + 12, 216), (cx, 190)], 8)), fill=NFB)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 6, 70), (cx + s * 20, 84), (cx + s * 16, 88), (cx + s * 5, 80)], 6)), fill=NFB)
    body = spline([(cx, 54), (cx + 9, 70), (cx + 9, 130), (cx + 5, 190), (cx - 5, 190), (cx - 9, 130), (cx - 9, 70), (cx, 54)], 12)
    d.polygon(sc(body), fill=NFB)
    d.polygon(sc([(cx - 3, 56), (cx, 6), (cx + 3, 56)]), fill=NFB)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 7, 62, 3, iris=(40, 60, 70, 255))
    od.line(sc([(cx, 74), (cx, 184)]), fill=(120, 170, 180, 255), width=max(1, int(0.9 * S)))
    return out


GY, GYD, GBL = (240, 200, 60, 255), (200, 156, 40, 255), (80, 150, 240, 255)


def goby_side():
    rnd = random.Random(5205)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(46, 120), (14, 98), (10, 120), (14, 146), (46, 128)], 8)), fill=GYD)
    d.polygon(sc(spline([(110, 92), (120, 54), (140, 52), (150, 90)], 8)), fill=GYD)                          # the first sail
    d.polygon(sc(spline([(70, 100), (80, 70), (106, 68), (108, 96)], 8)), fill=GYD)
    d.polygon(sc(spline([(70, 140), (84, 156), (108, 152), (104, 138)], 8)), fill=GYD)
    body = spline([(42, 124), (60, 104), (110, 90), (160, 90), (190, 100), (204, 118), (196, 138), (160, 148), (100, 146), (60, 138), (42, 126)], 12)
    d.polygon(sc(body), fill=GY)
    d.polygon(sc(spline([(150, 140), (140, 166), (160, 170), (168, 146)], 8)), fill=GYD)                      # the pelvic fin it sits up on
    shade(im, mask_of(blob(120, 96, 70, 8)), (255, 236, 140, 255), 5)
    shade(im, mask_of(blob(120, 146, 80, 8)), (190, 140, 30, 255), 5)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for k in range(40):
        x, y = rnd.uniform(56, 196), rnd.uniform(94, 142)
        if (((x - 124) / 78) ** 2 + ((y - 118) / 28) ** 2) > 0.85: continue
        od.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=GBL)
    for k in range(6):
        x = 114 + k * 6
        od.ellipse(sc([(x - 1.2, 74 + k), (x + 1.2, 76.4 + k)]), fill=GBL)
    eye(od, 184, 102, 7, iris=(40, 30, 20, 255))
    od.line(sc(spline([(204, 120), (194, 124), (182, 122)], 6)), fill=OL, width=int(1.4 * S))
    return out


def goby_top():
    rnd = random.Random(5206)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 176), (cx - 22, 212), (cx, 206), (cx + 22, 212), (cx, 176)], 8)), fill=GYD)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 22, 80), (cx + s * 52, 92), (cx + s * 48, 110), (cx + s * 20, 104)], 8)), fill=GYD)
    body = spline([(cx, 26), (cx + 28, 44), (cx + 30, 90), (cx + 18, 150), (cx, 182), (cx - 18, 150), (cx - 30, 90), (cx - 28, 44), (cx, 26)], 12)
    d.polygon(sc(body), fill=GY)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for k in range(40):
        x, y = rnd.uniform(cx - 26, cx + 26), rnd.uniform(40, 170)
        if (((x - cx) / 26) ** 2 + ((y - 100) / 70) ** 2) > 0.85: continue
        od.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=GBL)
    od.line(sc([(cx, 76), (cx, 150)]), fill=GYD, width=int(2 * S))
    for s in (-1, 1): eye(od, cx + s * 14, 42, 6.5, iris=(40, 30, 20, 255))
    return out


CF, CFD = (246, 206, 70, 255), (214, 166, 40, 255)


def hexes(out, mask_pts, x0, y0, x1, y1, r, rnd):
    lay = new()
    od = ImageDraw.Draw(lay)
    m = mask_of(mask_pts)
    h = r * math.sqrt(3)
    row = 0
    y = y0
    while y < y1:
        x = x0 + (r * 1.5 if row % 2 else 0)
        while x < x1:
            if m.getpixel((int(x * S), int(y * S))) > 128:
                pts = [(x + r * math.cos(k * math.pi / 3), y + r * math.sin(k * math.pi / 3)) for k in range(6)]
                od.polygon(sc(pts), outline=CFD)
                if rnd.random() < 0.5: od.ellipse(sc([(x - 1.3, y - 1.3), (x + 1.3, y + 1.3)]), fill=(70, 130, 220, 255))
            x += r * 3
        y += h / 2
        row += 1
    lay.putalpha(ImageChops.multiply(lay.split()[3], m.filter(ImageFilter.MinFilter(5))))
    out.alpha_composite(lay)


def cow_side():
    rnd = random.Random(5207)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(46, 114), (10, 88), (6, 116), (10, 144), (46, 122)], 8)), fill=CFD)                  # the big tail
    body = [(46, 98), (70, 80), (170, 76), (196, 92), (204, 118), (196, 144), (170, 152), (70, 150), (46, 134)]
    body = spline(body + body[:1], 10)
    d.polygon(sc(body), fill=CF)
    d.polygon(sc(spline([(150, 120), (136, 134), (146, 140), (160, 126)], 8)), fill=CFD)
    shade(im, mask_of(blob(124, 86, 70, 8)), (255, 240, 160, 255), 5)
    shade(im, mask_of(blob(124, 148, 80, 8)), (200, 150, 30, 255), 6)
    out = outlined(im, 1.1)
    hexes(out, body, 56, 84, 198, 150, 6.5, rnd)
    od = ImageDraw.Draw(out)
    for (bx, by, tx, ty) in ((176, 82, 206, 62), (66, 146, 34, 160)):                                         # the horns, fore and aft
        L = math.hypot(tx - bx, ty - by); px, py = -(ty - by) / L * 5, (tx - bx) / L * 5
        od.polygon(sc([(bx - px, by - py), (tx, ty), (bx + px, by + py)]), fill=CFD, outline=OL)
    od.polygon(sc(blob(208, 122, 6, 5)), fill=(240, 150, 120, 255), outline=OL)                                # the pout
    eye(od, 182, 98, 6.5, iris=(40, 30, 20, 255))
    return out


def cow_top():
    rnd = random.Random(5208)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 170), (cx - 26, 214), (cx, 206), (cx + 26, 214), (cx, 170)], 8)), fill=CFD)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 34, 90), (cx + s * 54, 96), (cx + s * 52, 110), (cx + s * 32, 104)], 8)), fill=CFD)
    body = [(cx - 26, 40), (cx + 26, 40), (cx + 36, 60), (cx + 36, 150), (cx + 20, 172), (cx - 20, 172), (cx - 36, 150), (cx - 36, 60)]
    body = spline(body + body[:1], 10)
    d.polygon(sc(body), fill=CF)
    out = outlined(im, 1.1)
    hexes(out, body, cx - 34, 44, cx + 34, 170, 6.5, rnd)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        od.polygon(sc([(cx + s * 14, 44), (cx + s * 26, 8), (cx + s * 26, 46)]), fill=CFD, outline=OL)
        od.polygon(sc([(cx + s * 20, 166), (cx + s * 24, 202), (cx + s * 8, 170)]), fill=CFD, outline=OL)
        eye(od, cx + s * 26, 54, 6, iris=(40, 30, 20, 255))
    od.polygon(sc(blob(cx, 38, 6, 4)), fill=(240, 150, 120, 255), outline=OL)
    return out


save_all('Fish_Pit_Lanternshark', lshark_side(), lshark_top())
save_all('Fish_Pit_Needlefish', needle_side(), needle_top())
save_all('Fish_Pit_WatchmanGoby', goby_side(), goby_top())
save_all('Fish_Pit_Cowfish', cow_side(), cow_top())
