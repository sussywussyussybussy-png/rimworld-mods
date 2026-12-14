# The stratum's new life, XL (14 Dec): four new creatures of the cesspit, all by day, a fifth for four places.
#   Fish_Pit_TopiaryPuffer     a topiary puffer of the drowned garden: a pufferfish blown up round whose spines have
#                              grown over with weed and been clipped by the water into a neat green ball; two ways
#   Fish_Pit_ContrailSwift     a contrail swift of the drowned sky: a slim slate-blue fish with long sickle fins swept
#                              back like a swift's wings and a forked tail, drawing two white trails; two ways
#   Fish_Pit_UdderJelly        an udder jelly of the drowned dairy: a pale pink bell with four teats hanging from it,
#                              a drop of milk at each; side on, and from above
#   Fish_Pit_CatchlightMinnow  a catchlight minnow of the open eye: a slim silver minnow with one hard white glint on
#                              its flank like the light in an eye; side on, and from above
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


# ---- the topiary puffer
TG, TGD, TGL, TGF = (74, 128, 58, 255), (40, 82, 34, 255), (128, 176, 86, 255), (214, 196, 150, 255)


def hedge(cx, cy, r):
    return blob(cx, cy, r, r, 160, lambda a: 1.0 + 0.025 * math.sin(a * 22) + 0.012 * math.sin(a * 41))


def leaves(im, body, rnd, n):
    g = new(); gd = ImageDraw.Draw(g)
    xs = [p[0] for p in body]; ys = [p[1] for p in body]
    for i in range(n):
        x = rnd.uniform(min(xs), max(xs)); y = rnd.uniform(min(ys), max(ys))
        r = rnd.uniform(2.0, 4.2)
        c = rnd.choice((TGD, TGL, TG, TGD))
        gd.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=c)
    im.alpha_composite(clip_to(g, body))


def topiary_side():
    rnd = random.Random(40)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(50, 112), (24, 94), (30, 112), (24, 132), (50, 114)], 6)), fill=TGD)              # the tail
    body = hedge(112, 112, 60)
    d.polygon(sc(body), fill=TG)
    leaves(im, body, rnd, 260)
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(70, 58), (140, 112)]), fill=(200, 240, 150, 90))
    gd.ellipse(sc([(80, 130), (170, 180)]), fill=(20, 50, 20, 110))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(8 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc(spline([(160, 104), (176, 100), (178, 124), (160, 124)], 6)), fill=TGF, outline=OL)       # the bare face
    od.line(sc([(176, 112), (172, 114)]), fill=OL, width=int(1.2 * S))                                       # the beak
    od.polygon(sc(spline([(120, 120), (140, 112), (142, 132), (124, 134)], 6)), fill=TGL, outline=OL)       # the fin
    eye(od, 162, 98, 5.0, iris=(30, 40, 20, 255))
    return out


def topiary_top():
    rnd = random.Random(41)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 164), (cx - 20, 196), (cx, 188), (cx + 20, 196), (cx, 164)], 6)), fill=TGD)
    body = hedge(cx, 110, 58)
    d.polygon(sc(body), fill=TG)
    leaves(im, body, rnd, 260)
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(cx - 40, 62), (cx + 10, 110)]), fill=(200, 240, 150, 90))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(8 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(cx - 10, 50), (cx + 10, 62)]), fill=TGF, outline=OL)
    for s in (-1, 1):
        od.polygon(sc(spline([(cx + s * 54, 112), (cx + s * 70, 104), (cx + s * 70, 124), (cx + s * 54, 120)], 6)), fill=TGL, outline=OL)
        eye(od, cx + s * 22, 64, 4.4, iris=(30, 40, 20, 255))
    return out


# ---- the contrail swift
SW, SWD, SWL, SWB = (84, 104, 140, 255), (44, 56, 84, 255), (150, 170, 204, 255), (236, 238, 244, 255)


def trail(im, pts, w):
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(len(pts) - 1):
        a = int(220 * (1 - k / float(len(pts))))
        gd.line(sc([pts[k], pts[k + 1]]), fill=(255, 255, 255, a), width=int(w * S * (1 - 0.5 * k / float(len(pts)))))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(1.4 * S)))


def swift_side():
    im = new()
    trail(im, [(70 - k * 6, 98 + math.sin(k * 0.6) * 1.5) for k in range(10)], 4.0)
    trail(im, [(70 - k * 6, 122 + math.sin(k * 0.6 + 1) * 1.5) for k in range(10)], 3.0)
    lay = new(); d = ImageDraw.Draw(lay)
    d.polygon(sc([(74, 112), (34, 86), (56, 110), (36, 138)]), fill=SWD)                                         # the forked tail
    body = spline([(70, 112), (110, 98), (160, 98), (190, 108), (196, 114), (184, 122), (140, 126), (96, 122), (70, 114)], 10)
    d.polygon(sc(body), fill=SW)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(spline([(70, 118), (130, 128), (196, 116), (130, 120)], 6)), fill=SWB)
    gd.polygon(sc(spline([(80, 104), (140, 96), (190, 106), (140, 102)], 6)), fill=SWD)
    lay.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(2.5 * S)), body))
    d = ImageDraw.Draw(lay)
    d.polygon(sc(spline([(150, 112), (120, 100), (70, 84), (40, 76), (90, 98), (140, 118)], 8)), fill=SWD)    # the sickle fin
    d.polygon(sc(spline([(148, 112), (120, 104), (80, 92), (100, 104), (140, 116)], 6)), fill=SWL)
    out = outlined(lay, 1.0)
    od = ImageDraw.Draw(out)
    eye(od, 180, 108, 3.6, iris=(20, 20, 30, 255))
    im.alpha_composite(out)
    return im


def swift_top():
    im = new()
    cx = 112
    for s in (-1, 1):
        trail(im, [(cx + s * (86 - k * 0.6), 150 + k * 6) for k in range(10)], 3.4)
    lay = new(); d = ImageDraw.Draw(lay)
    d.polygon(sc([(cx, 150), (cx - 20, 200), (cx, 170), (cx + 20, 200)]), fill=SWD)
    for s in (-1, 1):
        d.polygon(sc(spline([(cx + s * 6, 90), (cx + s * 40, 100), (cx + s * 80, 130), (cx + s * 94, 152), (cx + s * 60, 128), (cx + s * 8, 116)], 8)), fill=SWD)
        d.polygon(sc(spline([(cx + s * 8, 98), (cx + s * 40, 106), (cx + s * 72, 132), (cx + s * 40, 114), (cx + s * 8, 110)], 6)), fill=SWL)
    body = spline([(cx, 40), (cx + 12, 64), (cx + 14, 110), (cx + 8, 156), (cx, 160), (cx - 8, 156), (cx - 14, 110), (cx - 12, 64), (cx, 40)], 10)
    d.polygon(sc(body), fill=SW)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc([(cx - 3, 50), (cx + 3, 50), (cx + 2, 150), (cx - 2, 150)]), fill=SWD)
    lay.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(2 * S)), body))
    out = outlined(lay, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 9, 56, 3.0, iris=(20, 20, 30, 255))
    im.alpha_composite(out)
    return im


# ---- the udder jelly
UP, UPD, UPL, MILK = (238, 186, 190, 255), (196, 120, 132, 255), (252, 224, 224, 255), (250, 250, 242, 255)


def udder_side():
    im = new()
    lay = new(); d = ImageDraw.Draw(lay)
    bell = spline([(56, 120), (62, 80), (90, 52), (134, 52), (162, 80), (168, 120), (146, 128), (112, 132), (78, 128), (56, 120)], 10)
    for k, x in enumerate((76, 100, 124, 148)):
        L = 46 + (k % 2) * 8
        d.polygon(sc(spline([(x - 8, 120), (x - 6, 120 + L * 0.6), (x - 3, 120 + L), (x + 3, 120 + L), (x + 6, 120 + L * 0.6), (x + 8, 120)], 6)), fill=UPD)
    d.polygon(sc(bell), fill=UP)
    g = Image.new('RGBA', im.size, UP[:3] + (0,)); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(70, 56), (130, 96)]), fill=UPL)
    gd.polygon(sc(spline([(56, 120), (112, 110), (168, 120), (112, 136)], 6)), fill=UPD)
    for x in (86, 112, 138):
        gd.line(sc([(x, 60), (x + (x - 112) * 0.3, 124)]), fill=UPD[:3] + (120,), width=int(1.4 * S))
    lay.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), bell))
    out = outlined(lay, 1.0)
    od = ImageDraw.Draw(out)
    for k, x in enumerate((76, 100, 124, 148)):
        L = 46 + (k % 2) * 8
        y = 120 + L + 10
        od.polygon(sc([(x, y - 7), (x - 4, y + 1), (x, y + 5), (x + 4, y + 1)]), fill=MILK, outline=OL)     # a drop of milk
    im.alpha_composite(out)
    return im


def udder_top():
    im = new()
    cx, cy = 112, 112
    lay = new(); d = ImageDraw.Draw(lay)
    bell = blob(cx, cy, 64, 64, 120, lambda a: 1.0 + 0.02 * math.sin(a * 16))
    d.polygon(sc(bell), fill=UP)
    g = Image.new('RGBA', im.size, UP[:3] + (0,)); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(cx - 50, cy - 50), (cx + 10, cy + 6)]), fill=UPL)
    for k in range(8):
        a = k * math.pi / 4
        gd.line(sc([(cx, cy), (cx + 60 * math.cos(a), cy + 60 * math.sin(a))]), fill=UPD[:3] + (110,), width=int(1.4 * S))
    lay.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), bell))
    out = outlined(lay, 1.0)
    od = ImageDraw.Draw(out)
    for k in range(4):                                                                                              # the teats, seen from above
        a = math.pi / 4 + k * math.pi / 2
        x, y = cx + 26 * math.cos(a), cy + 26 * math.sin(a)
        od.ellipse(sc([(x - 9, y - 9), (x + 9, y + 9)]), fill=UPD, outline=OL, width=int(0.9 * S))
        od.ellipse(sc([(x - 3, y - 3), (x + 3, y + 3)]), fill=MILK)
    im.alpha_composite(out)
    return im


# ---- the catchlight minnow
CM, CMD, CML = (176, 186, 196, 255), (88, 98, 112, 255), (226, 232, 238, 255)


def glint(im, x, y, r):
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(x - r * 2.2, y - r * 2.2), (x + r * 2.2, y + r * 2.2)]), fill=(255, 255, 255, 120))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(r * 0.9 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(x - r * 2.6, y), (x - r * 0.3, y - r * 0.3), (x, y - r * 2.6), (x + r * 0.3, y - r * 0.3), (x + r * 2.6, y), (x + r * 0.3, y + r * 0.3), (x, y + r * 2.6), (x - r * 0.3, y + r * 0.3)]), fill=(255, 255, 255, 255))


def minnow_side():
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(50, 112), (22, 92), (34, 112), (22, 132)]), fill=CMD)
    body = spline([(46, 112), (80, 100), (140, 96), (186, 104), (196, 112), (186, 120), (140, 126), (80, 124), (46, 114)], 10)
    d.polygon(sc(body), fill=CM)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(spline([(50, 106), (120, 96), (190, 104), (120, 104)], 6)), fill=CMD)
    gd.polygon(sc(spline([(50, 116), (120, 126), (190, 118), (120, 116)], 6)), fill=CML)
    gd.line(sc([(56, 112), (186, 110)]), fill=(150, 200, 220, 200), width=int(1.6 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(2 * S)), body))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(110, 98), (120, 84), (132, 98)]), fill=CMD)
    out = outlined(im, 1.0)
    eye(ImageDraw.Draw(out), 178, 108, 5.4, iris=(14, 14, 18, 255))
    glint(out, 118, 110, 4.2)
    return out


def minnow_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc([(cx, 170), (cx - 18, 202), (cx, 192), (cx + 18, 202)]), fill=CMD)
    body = spline([(cx, 36), (cx + 12, 60), (cx + 13, 110), (cx + 6, 166), (cx, 174), (cx - 6, 166), (cx - 13, 110), (cx - 12, 60), (cx, 36)], 10)
    d.polygon(sc(body), fill=CM)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc([(cx - 4, 44), (cx + 4, 44), (cx + 2, 166), (cx - 2, 166)]), fill=CMD)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(2 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 10, 54, 4.6, iris=(14, 14, 18, 255))
    glint(out, cx + 4, 104, 3.6)
    return out


save_all('Fish_Pit_TopiaryPuffer', topiary_side(), topiary_top())
save_all('Fish_Pit_ContrailSwift', swift_side(), swift_top())
save_all('Fish_Pit_UdderJelly', udder_side(), udder_top())
save_all('Fish_Pit_CatchlightMinnow', minnow_side(), minnow_top())
print('ok')
