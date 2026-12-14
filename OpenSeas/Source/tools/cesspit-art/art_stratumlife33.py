# The stratum's new life, XXXIII (14 Dec): four new creatures of the cesspit, all by day.
#   Fish_Pit_SodaShrimp     a soda shrimp of the drowned ice-cream parlour: a little curled shrimp striped red and white
#                           like a soda straw, long feelers, and a stream of fizz going up off it; side on, and from above
#   Fish_Pit_Blobfish       a blobfish of the drowned waxworks: a soft pink blob of a fish with its face run down like a
#                           wax figure's, the nose hanging, the mouth turned down, little fins; side on, and from above
#   Fish_Pit_MagpieWrasse   a magpie wrasse of the drowned pawnshop: a wrasse pied black and white, a blue-green sheen on
#                           its back and fins, a coin held in its lips; side on, and from above
#   Fish_Pit_NurseShark     a nurse shark of the drowned cottage hospital: a tawny shark with rounded fins, two barbels
#                           at its nostrils, little eyes, a long tail; side on, and from above
#   python art_stratumlife33.py "<mod>/Textures/OpenSeas"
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


# ---- the soda shrimp
SR, SW, SRD = (222, 64, 70, 255), (250, 240, 236, 255), (150, 36, 44, 255)


def fizz(d, rnd, x0, y0, up, n):
    for k in range(n):
        t = k / n
        x = x0 + rnd.uniform(-6, 6) * (1 + t * 2)
        y = y0 - t * up
        b = rnd.uniform(1.2, 3.2) * (0.6 + t)
        d.ellipse(sc([(x - b, y - b), (x + b, y + b)]), fill=(236, 246, 255, 170), outline=(150, 180, 210, 255), width=max(1, int(0.5 * S)))


def shrimp_side():
    rnd = random.Random(5801)
    im = new(); d = ImageDraw.Draw(im)
    # the body, curled: segments along an arc, alternately red and white
    segs = []
    for k in range(8):
        a = math.radians(200 - k * 22)
        cx, cy = 112 + math.cos(a) * 52, 118 + math.sin(a) * 40
        r = 18 - k * 1.4
        segs.append((cx, cy, r))
    for k in range(7, -1, -1):
        cx, cy, r = segs[k]
        d.ellipse(sc([(cx - r, cy - r * 0.85), (cx + r, cy + r * 0.85)]), fill=SR if k % 2 == 0 else SW, outline=OL)
    tx, ty, _ = segs[-1]
    d.polygon(sc([(tx, ty), (tx + 18, ty + 6), (tx + 10, ty + 18), (tx - 2, ty + 10)]), fill=SR, outline=OL)      # the tail fan
    hx, hy, hr = segs[0]
    d.polygon(sc([(hx - 4, hy - hr * 0.7), (hx - 34, hy - 4), (hx - 4, hy + hr * 0.6)]), fill=SR, outline=OL)     # the rostrum, the head
    for k in range(5):                                                                        # little legs under
        x, y, r = segs[k + 1]
        d.line(sc([(x, y + r * 0.6), (x - 3, y + r + 8)]), fill=SRD, width=max(1, int(1.2 * S)))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (0, 1): od.line(sc(spline([(hx - 26, hy - 4), (hx - 70, hy - 40 - s * 16), (hx - 90, hy - 10 - s * 30)], 10)), fill=SRD, width=max(1, int(1.0 * S)))   # the long feelers
    eye(od, hx - 10, hy - 8, 3.4, iris=(30, 20, 20, 255))
    fizz(od, rnd, 120, 60, 54, 22)
    return out


def shrimp_top():
    rnd = random.Random(5802)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for k in range(8, -1, -1):
        y = 50 + k * 16; r = 22 - k * 1.5
        d.ellipse(sc([(cx - r, y - 9), (cx + r, y + 9)]), fill=SR if k % 2 == 0 else SW, outline=OL)
    d.polygon(sc([(cx, 182), (cx - 20, 210), (cx + 20, 210)]), fill=SR, outline=OL)
    d.polygon(sc([(cx - 8, 46), (cx, 18), (cx + 8, 46)]), fill=SR, outline=OL)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        od.line(sc(spline([(cx + s * 6, 30), (cx + s * 40, 10), (cx + s * 70, 30)], 10)), fill=SRD, width=max(1, int(1.0 * S)))
        eye(od, cx + s * 14, 44, 3.4, iris=(30, 20, 20, 255))
    fizz(od, rnd, cx + 30, 120, 40, 12)
    return out


# ---- the blobfish
BF, BFD, BFL = (232, 168, 170, 255), (184, 112, 120, 255), (250, 210, 210, 255)


def blob_side():
    rnd = random.Random(5803)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(56, 118), (24, 100), (18, 126), (26, 146), (56, 128)], 8)), fill=BFD)                     # the little tail
    body = spline([(54, 120), (80, 92), (130, 76), (178, 82), (206, 108), (210, 140), (196, 168), (160, 178), (110, 168), (72, 146), (54, 122)], 14)
    d.polygon(sc(body), fill=BF)
    shade(im, mask_of(blob(150, 96, 44, 14)), BFL, 8)
    shade(im, mask_of(blob(130, 166, 60, 10)), BFD, 8)
    mottle(im, body, rnd, 30, [(214, 140, 150, 120)], 2, 4)
    d = ImageDraw.Draw(im)
    nose = spline([(196, 118), (214, 122), (222, 140), (214, 164), (202, 160), (196, 140)], 8)                       # the nose, run down
    d.polygon(sc(nose), fill=BF)
    for k in range(3):                                                                         # wax drips off the jaw
        x = 150 + k * 16
        d.polygon(sc(spline([(x - 4, 172), (x, 186 + k * 3), (x + 4, 172)], 5)), fill=BF)
    d.polygon(sc(spline([(120, 140), (104, 158), (130, 152)], 5)), fill=BFD)                                          # the pectoral fin
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc(spline([(200, 164), (186, 170), (172, 166)], 6)), fill=OL, width=int(1.6 * S))                        # the mouth, turned down
    eye(od, 184, 112, 3.0, iris=(30, 20, 20, 255))
    od.line(sc([(178, 106), (190, 110)]), fill=BFD, width=int(1.2 * S))                                                # a drooping lid
    return out


def blob_top():
    rnd = random.Random(5804)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 170), (cx - 18, 210), (cx + 18, 210), (cx, 170)], 6)), fill=BFD)
    body = spline([(cx, 26), (cx + 40, 40), (cx + 52, 90), (cx + 36, 140), (cx + 10, 176), (cx - 10, 176), (cx - 36, 140), (cx - 52, 90), (cx - 40, 40), (cx, 26)], 14)
    d.polygon(sc(body), fill=BF)
    shade(im, mask_of(blob(cx, 80, 30, 30)), BFL, 10)
    mottle(im, body, rnd, 30, [(214, 140, 150, 120)], 2, 4)
    d = ImageDraw.Draw(im)
    d.polygon(sc(blob(cx, 30, 14, 12)), fill=BF)                                                                      # the nose hanging over
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 44, 100), (cx + s * 66, 118), (cx + s * 40, 120)], 5)), fill=BFD)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 18, 50, 3.0, iris=(30, 20, 20, 255))
    return out


# ---- the magpie wrasse
MB, MW, MS, GOLD = (24, 26, 34, 255), (240, 240, 236, 255), (60, 170, 160, 255), (236, 196, 80, 255)


def magpie_side():
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(44, 110), (14, 84), (22, 110), (14, 140), (44, 116)], 8)), fill=MB)                          # the tail
    d.polygon(sc(spline([(66, 82), (100, 56), (160, 60), (184, 80)], 8)), fill=MS)                                     # the long dorsal, sheened
    d.polygon(sc(spline([(80, 140), (110, 162), (160, 156), (176, 142)], 8)), fill=MB)
    body = spline([(40, 112), (70, 84), (120, 74), (170, 80), (204, 100), (214, 116), (204, 132), (170, 146), (120, 150), (70, 140), (40, 114)], 14)
    d.polygon(sc(body), fill=MB)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(spline([(90, 120), (130, 108), (176, 116), (170, 148), (120, 156), (86, 140)], 8)), fill=MW)         # the white belly and flank
    gd.polygon(sc(spline([(70, 92), (130, 80), (180, 88), (150, 98), (90, 102)], 8)), fill=MS[:3] + (150,))           # the sheen along the back
    im.alpha_composite(clip_to(g, body))
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(140, 114), (118, 104), (116, 126)], 6)), fill=MS)                                             # the pectoral
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    eye(od, 190, 102, 4.4, iris=(30, 20, 20, 255))
    od.ellipse(sc([(208, 112), (226, 130)]), fill=GOLD, outline=OL, width=int(1.0 * S))                                # the coin in its lips
    od.ellipse(sc([(212, 116), (222, 126)]), outline=(180, 140, 40, 255), width=max(1, int(0.8 * S)))
    return out


def magpie_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 174), (cx - 22, 214), (cx + 22, 214), (cx, 174)], 6)), fill=MB)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 16, 80), (cx + s * 44, 106), (cx + s * 16, 106)], 6)), fill=MS)
    body = spline([(cx, 22), (cx + 16, 36), (cx + 24, 80), (cx + 18, 140), (cx + 6, 178), (cx - 6, 178), (cx - 18, 140), (cx - 24, 80), (cx - 16, 36), (cx, 22)], 12)
    d.polygon(sc(body), fill=MB)
    g = new(); gd = ImageDraw.Draw(g)
    for s in (-1, 1): gd.polygon(sc(spline([(cx + s * 24, 60), (cx + s * 12, 100), (cx + s * 24, 140)], 6)), fill=MW)
    gd.line(sc([(cx, 40), (cx, 170)]), fill=MS, width=int(5 * S))
    im.alpha_composite(clip_to(g, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 12, 40, 3.6, iris=(30, 20, 20, 255))
    od.ellipse(sc([(cx - 8, 6), (cx + 8, 22)]), fill=GOLD, outline=OL, width=int(1.0 * S))
    return out


# ---- the nurse shark
NS, NSD, NSB = (176, 136, 88, 255), (130, 96, 58, 255), (224, 200, 160, 255)


def nurse_side():
    rnd = random.Random(5807)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(40, 116), (6, 96), (12, 112), (40, 124)], 6)), fill=NS)                                      # the long upper tail
    d.polygon(sc(spline([(80, 90), (92, 70), (112, 74), (112, 90)], 6)), fill=NS)                                       # two rounded dorsals
    d.polygon(sc(spline([(54, 104), (62, 90), (76, 92), (74, 104)], 6)), fill=NS)
    d.polygon(sc(spline([(150, 130), (130, 160), (116, 158), (122, 132)], 6)), fill=NSD)                                # the broad pectoral
    body = spline([(36, 118), (60, 102), (120, 90), (176, 96), (208, 110), (216, 122), (204, 132), (170, 138), (110, 140), (60, 132), (36, 120)], 14)
    d.polygon(sc(body), fill=NS)
    shade(im, mask_of(blob(130, 136, 70, 8)), NSB, 8)
    mottle(im, body, rnd, 26, [(150, 112, 70, 110)], 2, 4)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    eye(od, 190, 110, 2.4, iris=(40, 30, 20, 255))
    for k in range(2): od.line(sc([(210 - k * 4, 126), (214 - k * 6, 138)]), fill=NSD, width=int(1.3 * S))           # the barbels
    for k in range(4): od.line(sc([(166 - k * 5, 112), (164 - k * 5, 126)]), fill=NSD, width=max(1, int(0.9 * S)))    # the gill slits
    return out


def nurse_top():
    rnd = random.Random(5808)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 166), (cx - 6, 200), (cx + 4, 220), (cx + 6, 190)], 6)), fill=NS)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 14, 64), (cx + s * 50, 96), (cx + s * 40, 106), (cx + s * 12, 92)], 6)), fill=NSD)
    body = spline([(cx, 14), (cx + 18, 24), (cx + 22, 70), (cx + 16, 130), (cx + 6, 170), (cx - 6, 170), (cx - 16, 130), (cx - 22, 70), (cx - 18, 24), (cx, 14)], 12)
    d.polygon(sc(body), fill=NS)
    mottle(im, body, rnd, 26, [(150, 112, 70, 110)], 2, 4)
    d = ImageDraw.Draw(im)
    d.polygon(sc(blob(cx, 104, 6, 12)), fill=NSD)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        eye(od, cx + s * 14, 32, 2.4, iris=(40, 30, 20, 255))
        od.line(sc([(cx + s * 6, 16), (cx + s * 10, 6)]), fill=NSD, width=int(1.3 * S))
    return out


save_all('Fish_Pit_SodaShrimp', shrimp_side(), shrimp_top(), flip=True)
save_all('Fish_Pit_Blobfish', blob_side(), blob_top())
save_all('Fish_Pit_MagpieWrasse', magpie_side(), magpie_top())
save_all('Fish_Pit_NurseShark', nurse_side(), nurse_top())
print('ok')
