# The stratum's new life, XXXIV (14 Dec): four new creatures of the cesspit, all by day.
#   Fish_Pit_Bannerfish     a bannerfish of the drowned town hall: a deep disc of a fish banded black and white, its first
#                           dorsal spine drawn out into a long white banner streaming back, yellow at the tail; side on,
#                           and from above
#   Fish_Pit_PotterAngel    a potter's angelfish of the drowned pottery: a little rounded angelfish fired orange, crazed
#                           all over with fine blue lines like a glaze, blue-edged fins; side on, and from above
#   Fish_Pit_Blacksmith     a blacksmith of the drowned smithy: a sooty slate-black damselfish with black spots like
#                           scale on its back half, a deep forked tail, and an ember-orange eye; side on, and from above
#   Fish_Pit_Barrelfish     a barrelfish of the drowned brewery: a stout dark brown perch with paler bands down it like
#                           a cask's staves, a big mouth, sat as if it fitted a barrel; side on, and from above
#   python art_stratumlife34.py "<mod>/Textures/OpenSeas"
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



# ---- the bannerfish
BW, BK, BY = (244, 242, 234, 255), (26, 26, 30, 255), (240, 206, 60, 255)


def banner_side():
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(52, 112), (24, 92), (30, 112), (24, 134), (52, 118)], 8)), fill=BY)                         # the tail
    d.polygon(sc(spline([(120, 70), (150, 66), (176, 80), (140, 84)], 8)), fill=BY)                                    # soft dorsal, yellow
    d.polygon(sc(spline([(96, 150), (126, 170), (160, 158), (140, 144)], 8)), fill=BK)                                # anal fin
    body = spline([(50, 114), (76, 80), (118, 58), (160, 64), (196, 92), (210, 116), (198, 140), (160, 162), (110, 166), (72, 148), (50, 116)], 14)
    d.polygon(sc(body), fill=BW)
    g = new(); gd = ImageDraw.Draw(g)
    for x0, w in ((92, 26), (150, 22)):                                                                                # two black bands
        gd.polygon(sc([(x0, 40), (x0 + w, 40), (x0 + w - 20, 190), (x0 - 20, 190)]), fill=BK)
    gd.polygon(sc([(196, 80), (230, 80), (230, 120), (204, 120)]), fill=BK)                                            # the dark mask
    im.alpha_composite(clip_to(g, body))
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(150, 118), (130, 110), (128, 130)], 6)), fill=BY)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    # the banner: the long white dorsal filament, streaming back and down
    pts = spline([(126, 62), (110, 28), (80, 14), (44, 22), (18, 40)], 14)
    od.line(sc(pts), fill=OL, width=int(6.4 * S))
    od.line(sc(pts), fill=BW, width=int(4.2 * S))
    eye(od, 196, 102, 4.0, iris=(30, 20, 20, 255))
    od.line(sc([(212, 118), (218, 118)]), fill=OL, width=int(1.4 * S))
    return out


def banner_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 168), (cx - 20, 208), (cx + 20, 208), (cx, 168)], 6)), fill=BY)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 12, 80), (cx + s * 34, 104), (cx + s * 12, 104)], 6)), fill=BY)
    body = spline([(cx, 24), (cx + 14, 40), (cx + 18, 90), (cx + 14, 140), (cx + 6, 172), (cx - 6, 172), (cx - 14, 140), (cx - 18, 90), (cx - 14, 40), (cx, 24)], 12)
    d.polygon(sc(body), fill=BW)
    g = new(); gd = ImageDraw.Draw(g)
    for y0 in (70, 128): gd.rectangle(sc([(cx - 30, y0), (cx + 30, y0 + 20)]), fill=BK)
    gd.rectangle(sc([(cx - 30, 20), (cx + 30, 40)]), fill=BK)
    im.alpha_composite(clip_to(g, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    pts = spline([(cx, 66), (cx + 6, 110), (cx - 4, 160), (cx + 8, 210)], 12)                                      # the banner, over the back
    od.line(sc(pts), fill=OL, width=int(5.4 * S))
    od.line(sc(pts), fill=BW, width=int(3.4 * S))
    for s in (-1, 1): eye(od, cx + s * 12, 46, 3.2, iris=(30, 20, 20, 255))
    return out


# ---- the potter's angelfish
PO, POD, PB = (232, 108, 44, 255), (176, 64, 30, 255), (70, 120, 210, 255)


def crazing(im, body, rnd, n, horizontal=False):
    g = new(); gd = ImageDraw.Draw(g)
    xs = [p[0] for p in body]; ys = [p[1] for p in body]
    x0, x1, y0, y1 = min(xs), max(xs), min(ys), max(ys)
    for k in range(n):
        if not horizontal:
            x = x0 + (x1 - x0) * (k + 0.5) / n
            pts = [(x + rnd.uniform(-2, 2), y) for y in range(int(y0), int(y1) + 8, 8)]
        else:
            y = y0 + (y1 - y0) * (k + 0.5) / n
            pts = [(x, y + rnd.uniform(-2, 2)) for x in range(int(x0), int(x1) + 8, 8)]
        gd.line(sc(pts), fill=PB, width=int(1.4 * S))
    im.alpha_composite(clip_to(g, body))


def potter_side():
    rnd = random.Random(5811)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(58, 112), (30, 90), (26, 112), (30, 136), (58, 118)], 8)), fill=PB)                         # the tail, glazed blue
    d.polygon(sc(spline([(72, 84), (110, 52), (170, 60), (186, 82)], 8)), fill=PO)                                     # dorsal
    d.polygon(sc(spline([(76, 140), (112, 172), (166, 162), (180, 142)], 8)), fill=PO)                                 # anal
    body = spline([(56, 114), (80, 80), (130, 66), (180, 78), (206, 104), (208, 124), (188, 148), (130, 162), (82, 150), (56, 116)], 14)
    d.polygon(sc(body), fill=PO)
    shade(im, mask_of(blob(130, 146, 60, 10)), POD, 8)
    crazing(im, body, rnd, 14)
    d = ImageDraw.Draw(im)
    for pts in ([(72, 84), (110, 52), (170, 60), (186, 82)], [(76, 140), (112, 172), (166, 162), (180, 142)]):       # blue fin edges
        d.line(sc(spline(pts, 8)), fill=PB, width=int(3 * S))
    d.polygon(sc(spline([(156, 116), (134, 106), (132, 128)], 6)), fill=(250, 170, 90, 255))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    eye(od, 190, 104, 4.2, iris=(30, 40, 90, 255))
    od.ellipse(sc([(182, 96), (198, 112)]), outline=PB, width=int(1.4 * S))
    return out


def potter_top():
    rnd = random.Random(5812)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 166), (cx - 22, 206), (cx + 22, 206), (cx, 166)], 6)), fill=PB)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 14, 84), (cx + s * 36, 108), (cx + s * 14, 108)], 6)), fill=(250, 170, 90, 255))
    body = spline([(cx, 26), (cx + 16, 40), (cx + 22, 90), (cx + 16, 140), (cx + 6, 170), (cx - 6, 170), (cx - 16, 140), (cx - 22, 90), (cx - 16, 40), (cx, 26)], 12)
    d.polygon(sc(body), fill=PO)
    crazing(im, body, rnd, 12, horizontal=True)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 40), (cx, 166)]), fill=PB, width=int(4 * S))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 13, 44, 3.4, iris=(30, 40, 90, 255))
    return out


# ---- the blacksmith
KS, KSD, KSL, EMB = (58, 62, 72, 255), (24, 26, 32, 255), (100, 108, 122, 255), (255, 140, 40, 255)


def smith_side():
    rnd = random.Random(5813)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(50, 112), (14, 76), (28, 112), (14, 148), (50, 118)], 8)), fill=KSD)                         # the deep fork
    d.polygon(sc(spline([(74, 88), (96, 52), (150, 50), (184, 86)], 8)), fill=KSD)
    d.polygon(sc(spline([(84, 138), (108, 170), (150, 164), (166, 140)], 8)), fill=KSD)
    body = spline([(46, 114), (74, 86), (124, 74), (174, 82), (204, 104), (210, 118), (200, 134), (166, 146), (116, 150), (70, 140), (46, 116)], 14)
    d.polygon(sc(body), fill=KS)
    shade(im, mask_of(blob(150, 88, 50, 10)), KSL, 8)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(34):                                                                                                # the black spots, like scale off the iron
        x = rnd.uniform(48, 126); y = rnd.uniform(80, 146); r = rnd.uniform(2, 4.2)
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=KSD)
    im.alpha_composite(clip_to(g, body))
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(150, 118), (128, 108), (126, 130)], 6)), fill=KSD)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(182, 94), (200, 112)]), fill=EMB, outline=OL, width=int(1.0 * S))                               # the ember eye
    od.ellipse(sc([(188, 100), (194, 106)]), fill=(40, 20, 10, 255))
    od.line(sc([(206, 122), (214, 120)]), fill=OL, width=int(1.4 * S))
    return out


def smith_top():
    rnd = random.Random(5814)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc([(cx, 166), (cx - 30, 214), (cx - 10, 198), (cx, 190), (cx + 10, 198), (cx + 30, 214)]), fill=KSD)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 14, 80), (cx + s * 38, 104), (cx + s * 14, 104)], 6)), fill=KSD)
    body = spline([(cx, 24), (cx + 16, 40), (cx + 20, 90), (cx + 14, 140), (cx + 6, 170), (cx - 6, 170), (cx - 14, 140), (cx - 20, 90), (cx - 16, 40), (cx, 24)], 12)
    d.polygon(sc(body), fill=KS)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(26):
        x = cx + rnd.uniform(-18, 18); y = rnd.uniform(96, 168); r = rnd.uniform(2, 3.6)
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=KSD)
    im.alpha_composite(clip_to(g, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        x = cx + s * 12
        od.ellipse(sc([(x - 4, 40), (x + 4, 48)]), fill=EMB, outline=OL)
    return out


# ---- the barrelfish
RB, RBD, RBL, HOOP = (110, 78, 52, 255), (72, 50, 34, 255), (150, 112, 78, 255), (60, 64, 70, 255)


def barrel_side():
    rnd = random.Random(5815)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(46, 112), (18, 92), (22, 112), (18, 134), (46, 118)], 8)), fill=RBD)                         # tail
    d.polygon(sc([(66, 82), (76, 46), (88, 72), (100, 40), (112, 66), (124, 38), (136, 64), (150, 44), (160, 68), (180, 80)]), fill=RBD)                          # spiny dorsal
    d.polygon(sc(spline([(84, 150), (110, 166), (150, 160), (160, 148)], 8)), fill=RBD)
    body = spline([(42, 114), (62, 80), (110, 64), (164, 68), (200, 88), (214, 114), (204, 140), (166, 158), (110, 162), (62, 148), (42, 116)], 14)
    d.polygon(sc(body), fill=RB)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(7):                                                                                                 # the paler staves
        x = 62 + k * 20
        gd.polygon(sc(spline([(x, 60), (x - 4, 110), (x, 170)], 8) + spline([(x + 9, 170), (x + 5, 110), (x + 9, 60)], 8)), fill=RBL[:3] + (120,))
    for x in (84, 160):                                                                                                # two hoops
        gd.line(sc(spline([(x, 58), (x - 6, 112), (x, 172)], 8)), fill=HOOP, width=int(3 * S))
    im.alpha_composite(clip_to(g, body))
    shade(im, mask_of(blob(130, 150, 60, 10)), RBD, 8)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(146, 118), (124, 108), (122, 132)], 6)), fill=RBD)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    eye(od, 188, 100, 5.2, iris=(40, 30, 20, 255))
    od.line(sc(spline([(214, 118), (200, 126), (186, 124)], 6)), fill=OL, width=int(1.8 * S))                         # the big mouth
    return out


def barrel_top():
    rnd = random.Random(5816)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 168), (cx - 22, 208), (cx + 22, 208), (cx, 168)], 6)), fill=RBD)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 18, 80), (cx + s * 42, 104), (cx + s * 18, 104)], 6)), fill=RBD)
    body = spline([(cx, 22), (cx + 22, 36), (cx + 28, 90), (cx + 20, 140), (cx + 8, 172), (cx - 8, 172), (cx - 20, 140), (cx - 28, 90), (cx - 22, 36), (cx, 22)], 12)
    d.polygon(sc(body), fill=RB)
    g = new(); gd = ImageDraw.Draw(g)
    for y in (64, 136): gd.rectangle(sc([(cx - 40, y), (cx + 40, y + 5)]), fill=HOOP)
    for s in (-1, 1): gd.line(sc([(cx + s * 9, 30), (cx + s * 9, 170)]), fill=RBL[:3] + (120,), width=int(4 * S))
    im.alpha_composite(clip_to(g, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 16, 42, 4.4, iris=(40, 30, 20, 255))
    return out


save_all('Fish_Pit_Bannerfish', banner_side(), banner_top())
save_all('Fish_Pit_PotterAngel', potter_side(), potter_top())
# (redrawn in art_redraw594.py) save_all('Fish_Pit_Blacksmith', smith_side(), smith_top())
save_all('Fish_Pit_Barrelfish', barrel_side(), barrel_top())
print('ok')
