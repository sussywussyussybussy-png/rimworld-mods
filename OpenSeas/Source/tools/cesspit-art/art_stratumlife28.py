# The stratum's new life, XXVIII (14 Dec): four new creatures of the cesspit, all by night.
#   Fish_Pit_Butterfish    a butterfish of the drowned kitchen: a round flat fish the colour of butter going to silver,
#                          freckled with tiny dark spots, long soft fins above and below and a deep fork in its tail, no
#                          fins at its belly; side on, and from above (thin as a pat of butter on edge)
#   Fish_Pit_Cardinalfish  a cardinalfish of the salt cathedral: a little rose-red fish with great dark eyes, two
#                          dorsal fins standing apart, a forked tail, a white bar at the tail's root, its throat
#                          bulging with the eggs it keeps in its mouth; side on, and from above
#   Fish_Pit_Goldfish      a goldfish of the wishing floor: a round fancy goldfish, red-gold with a white saddle, its
#                          double tail trailing in veils behind it like a dress; side on, and from above
#   Fish_Pit_Axolotl       an axolotl of the upturned aquarium: a pale pink salamander that never grew up, three
#                          feathery red gills either side of its wide head, a smile, four small hands, a tail finned
#                          above and below; side on, and from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife28.py "<mod>/Textures/OpenSeas"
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



# ---- the butterfish
BF, BFD, BFL = (224, 206, 140, 255), (170, 160, 120, 255), (240, 236, 214, 255)


def butter_side():
    rnd = random.Random(5281)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(52, 112), (18, 72), (28, 110), (18, 152), (52, 114)], 8)), fill=BFD)                   # the deep fork
    d.polygon(sc(spline([(70, 84), (110, 52), (150, 50), (176, 70), (150, 66), (110, 72)], 8)), fill=BFD)         # long soft dorsal
    d.polygon(sc(spline([(70, 140), (110, 172), (150, 172), (174, 152), (150, 158), (110, 152)], 8)), fill=BFD)   # and anal
    body = spline([(50, 112), (80, 74), (130, 60), (176, 74), (200, 100), (204, 114), (198, 128), (176, 150), (130, 164), (80, 150), (50, 112)], 14)
    d.polygon(sc(body), fill=BF)
    shade(im, mask_of(blob(130, 84, 70, 22)), (190, 196, 196, 255), 9)                                         # silver along the back
    shade(im, mask_of(blob(130, 146, 70, 16)), BFL, 8)
    for k in range(70):                                                                                         # the freckles
        x, y = rnd.uniform(70, 190), rnd.uniform(72, 152)
        if mask_of(body).getpixel((int(x * S), int(y * S))) > 0 and rnd.random() < 0.7:
            d = ImageDraw.Draw(im); d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(90, 80, 60, 200))
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    od.line(sc(spline([(170, 84), (164, 112), (172, 140)], 6)), fill=BFD, width=int(1.1 * S))                    # the gill cover
    od.polygon(sc(spline([(166, 112), (150, 118), (132, 130), (146, 128), (166, 120)], 6)), fill=(196, 184, 140, 200))   # a pectoral fin, swept back
    eye(od, 186, 104, 6, iris=(30, 34, 40, 255))
    od.line(sc([(200, 120), (204, 118)]), fill=OL, width=int(1.2 * S))
    return out


def butter_top():
    rnd = random.Random(5282)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 168), (cx - 22, 214), (cx, 196), (cx + 22, 214), (cx, 168)], 8)), fill=BFD)        # the fork, from above
    body = spline([(cx, 20), (cx + 10, 40), (cx + 13, 100), (cx + 9, 150), (cx, 172), (cx - 9, 150), (cx - 13, 100), (cx - 10, 40), (cx, 20)], 12)
    d.polygon(sc(body), fill=BF)
    shade(im, mask_of(blob(cx, 96, 4, 70)), (190, 196, 196, 255), 4)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 11, 66), (cx + s * 28, 80), (cx + s * 12, 78)], 6)), fill=BFL)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    od.line(sc([(cx, 60), (cx, 166)]), fill=BFD, width=int(1.6 * S))                                              # the fin along the back
    for s in (-1, 1): eye(od, cx + s * 9, 38, 4, iris=(30, 34, 40, 255))
    return out


# ---- the cardinalfish
CF, CFD, CFL = (210, 70, 74, 255), (150, 40, 50, 255), (240, 150, 140, 255)


def cardinal_side():
    rnd = random.Random(5283)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(56, 112), (22, 80), (34, 112), (22, 146), (56, 114)], 8)), fill=CFD)                   # forked tail
    d.polygon(sc(spline([(130, 84), (140, 50), (160, 56), (164, 84)], 8)), fill=CFD)                              # first dorsal
    d.polygon(sc(spline([(84, 88), (96, 60), (118, 62), (116, 86)], 8)), fill=CFD)                                # second dorsal, apart
    d.polygon(sc(spline([(84, 134), (96, 160), (116, 156), (112, 132)], 8)), fill=CFD)
    body = spline([(54, 112), (80, 90), (130, 80), (176, 86), (200, 104), (204, 116), (196, 130), (176, 146), (130, 146), (80, 136), (54, 114)], 14)
    d.polygon(sc(body), fill=CF)
    d.polygon(sc(spline([(160, 132), (176, 148), (190, 140), (196, 128)], 6)), fill=CFL)                          # the throat full of eggs
    mottle(im, body, rnd, 30, [(230, 110, 100, 150), (170, 50, 60, 150)], 3, 6, 1.6)
    shade(im, mask_of(blob(130, 128, 70, 12)), CFL, 8)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(58, 104), (66, 100), (66, 126), (58, 122)]), fill=(250, 240, 236, 255))                       # the white bar at the tail's root
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for k in range(5):                                                                                          # eggs showing at the lips
        x = 196 - k * 2.4; y = 124 + k * 1.6
        od.ellipse(sc([(x - 1.8, y - 1.8), (x + 1.8, y + 1.8)]), fill=(250, 226, 170, 255), outline=OL)
    od.polygon(sc(spline([(162, 110), (146, 116), (130, 128), (144, 126), (162, 118)], 6)), fill=(236, 120, 116, 200))
    eye(od, 182, 104, 10, iris=(18, 14, 16, 255))
    return out


def cardinal_top():
    rnd = random.Random(5284)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 164), (cx - 24, 210), (cx, 194), (cx + 24, 210), (cx, 164)], 8)), fill=CFD)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 16, 70), (cx + s * 38, 88), (cx + s * 16, 88)], 6)), fill=CFL)
    body = spline([(cx, 22), (cx + 18, 40), (cx + 22, 90), (cx + 14, 140), (cx, 168), (cx - 14, 140), (cx - 22, 90), (cx - 18, 40), (cx, 22)], 12)
    d.polygon(sc(body), fill=CF)
    mottle(im, body, rnd, 30, [(230, 110, 100, 150), (170, 50, 60, 150)], 3, 6, 1.6)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(cx - 12, 150), (cx + 12, 150), (cx + 9, 158), (cx - 9, 158)]), fill=(250, 240, 236, 255))
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for y0, y1 in ((60, 84), (100, 124)): od.line(sc([(cx, y0), (cx, y1)]), fill=CFD, width=int(2 * S))
    for s in (-1, 1): eye(od, cx + s * 15, 40, 8, iris=(18, 14, 16, 255))
    return out


# ---- the goldfish
GF, GFD, GFW = (238, 120, 36, 255), (196, 70, 20, 255), (250, 238, 220, 255)


def veil(d, pts, col):
    d.polygon(sc(spline(pts, 10)), fill=col)


def gold_side():
    rnd = random.Random(5285)
    im = new(); d = ImageDraw.Draw(im)
    veil(d, [(92, 110), (56, 70), (20, 64), (6, 96), (30, 120), (10, 150), (34, 176), (70, 160), (92, 118)], (240, 140, 60, 200))   # the double tail in veils
    veil(d, [(92, 112), (60, 96), (30, 100), (40, 126), (26, 160), (60, 150), (92, 120)], (220, 100, 40, 220))
    d.polygon(sc(spline([(110, 76), (130, 40), (160, 46), (170, 74)], 8)), fill=GFD)                               # tall dorsal
    body = spline([(88, 114), (110, 80), (150, 68), (186, 80), (204, 104), (204, 120), (190, 142), (150, 156), (110, 148), (88, 116)], 14)
    d.polygon(sc(body), fill=GF)
    shade(im, mask_of(blob(150, 82, 30, 12)), GFW, 6)                                                            # the white saddle
    shade(im, mask_of(blob(150, 146, 50, 10)), (250, 190, 120, 255), 8)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for k in range(4):                                                                                          # scale rows
        x0 = 120 + k * 16
        od.arc(sc([(x0, 92), (x0 + 20, 140)]), 100, 260, fill=GFD, width=int(0.8 * S))
    for x, y, rx in ((124, 146, 10), (154, 152, 9)):
        od.polygon(sc(spline([(x, y), (x - 6, y + 22), (x + rx, y + 18)], 6)), fill=(240, 140, 60, 230), outline=OL)
    od.polygon(sc(spline([(178, 118), (162, 126), (148, 140), (164, 136), (178, 124)], 6)), fill=(240, 150, 70, 200))
    eye(od, 190, 102, 6, iris=(26, 20, 16, 255))
    od.ellipse(sc([(202, 110), (208, 116)]), fill=(150, 50, 30, 255), outline=OL)
    return out


def gold_top():
    rnd = random.Random(5286)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    veil(d, [(cx, 140), (cx - 30, 160), (cx - 60, 200), (cx - 30, 216), (cx - 4, 182), (cx, 150)], (240, 140, 60, 210))   # the twin tails spread
    veil(d, [(cx, 140), (cx + 30, 160), (cx + 60, 200), (cx + 30, 216), (cx + 4, 182), (cx, 150)], (240, 140, 60, 210))
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 22, 70), (cx + s * 46, 86), (cx + s * 24, 92)], 6)), fill=(240, 140, 60, 230))
    body = blob(cx, 92, 30, 56)
    d.polygon(sc(body), fill=GF)
    shade(im, mask_of(blob(cx, 100, 14, 22)), GFW, 6)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc([(cx, 70), (cx, 134)]), fill=GFD, width=int(2 * S))
    for s in (-1, 1): eye(od, cx + s * 20, 52, 6, iris=(26, 20, 16, 255))
    return out


# ---- the axolotl
AX, AXD, AXG = (244, 196, 200, 255), (214, 150, 160, 255), (220, 70, 100, 255)


def gills(od, roots, col):
    for (x0, y0, x1, y1) in roots:
        od.line(sc([(x0, y0), (x1, y1)]), fill=col, width=int(2.2 * S))
        n = 7
        for k in range(1, n + 1):
            t = k / (n + 1)
            x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
            a = math.atan2(y1 - y0, x1 - x0)
            for s in (-1, 1):
                od.line(sc([(x, y), (x + math.cos(a + s * 1.1) * 6, y + math.sin(a + s * 1.1) * 6)]), fill=col, width=int(1.1 * S))


def leg(d, x, y, col):
    # a little bent leg: down and back to the elbow, forward to a hand of four fingers
    d.line(sc([(x, y), (x - 4, y + 16), (x + 4, y + 26)]), fill=col, width=int(6 * S), joint='curve')
    for k in range(4):
        a = -0.5 + k * 0.38
        d.line(sc([(x + 4, y + 26), (x + 4 + math.cos(a) * 7, y + 26 + math.sin(a) * 4 + 2)]), fill=col, width=int(2 * S))


def axo_side():
    rnd = random.Random(5287)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(110, 112), (70, 96), (30, 100), (8, 114), (30, 128), (70, 132), (110, 126)], 10)), fill=AXD)   # the finned tail
    for x in (96, 166): leg(d, x + 4, 124, AXD)                                                                  # far legs
    body = spline([(40, 114), (80, 106), (130, 102), (160, 100), (180, 92), (206, 96), (214, 112), (206, 128), (180, 132), (130, 132), (80, 124), (40, 116)], 14)
    d.polygon(sc(body), fill=AX)
    shade(im, mask_of(blob(130, 106, 70, 6)), AXD, 6)
    mottle(im, body, rnd, 22, [(250, 214, 218, 90), (226, 160, 172, 90)], 2, 4, 1.8)
    d = ImageDraw.Draw(im)
    for x in (104, 174): leg(d, x, 126, AX)                                                                      # near legs
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    gills(od, [(178, 94, 162, 66), (176, 98, 152, 80), (176, 104, 150, 96)], AXG)
    od.line(sc(spline([(214, 114), (204, 120), (192, 118)], 6)), fill=OL, width=int(1.2 * S))                    # the smile
    od.ellipse(sc([(196, 100), (203, 107)]), fill=(20, 18, 20, 255))
    od.ellipse(sc([(197, 101), (199, 103)]), fill=(255, 255, 255, 220))
    return out


def axo_top():
    rnd = random.Random(5288)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx - 6, 150), (cx - 10, 190), (cx - 2, 218), (cx + 6, 190), (cx + 6, 150)], 8)), fill=AXD)
    for s in (-1, 1):
        for y in (78, 142):
            d.polygon(sc(spline([(cx + s * 12, y), (cx + s * 34, y + 6), (cx + s * 40, y + 16), (cx + s * 30, y + 14), (cx + s * 12, y + 10)], 6)), fill=AX)
    body = spline([(cx, 18), (cx + 26, 30), (cx + 24, 56), (cx + 14, 70), (cx + 16, 120), (cx + 10, 160), (cx, 170), (cx - 10, 160), (cx - 16, 120), (cx - 14, 70), (cx - 24, 56), (cx - 26, 30), (cx, 18)], 12)
    d.polygon(sc(body), fill=AX)
    mottle(im, body, rnd, 22, [(250, 214, 218, 90), (226, 160, 172, 90)], 2, 4, 1.8)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        gills(od, [(cx + s * 24, 40, cx + s * 52, 24), (cx + s * 25, 48, cx + s * 56, 48), (cx + s * 22, 56, cx + s * 50, 70)], AXG)
        od.ellipse(sc([(cx + s * 13 - 3, 32), (cx + s * 13 + 3, 38)]), fill=(20, 18, 20, 255))
    return out


save_all('Fish_Pit_Butterfish', butter_side(), butter_top())
save_all('Fish_Pit_Cardinalfish', cardinal_side(), cardinal_top())
save_all('Fish_Pit_Goldfish', gold_side(), gold_top())
save_all('Fish_Pit_Axolotl', axo_side(), axo_top())
