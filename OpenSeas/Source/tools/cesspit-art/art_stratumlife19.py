# The stratum's new life, XIX (13 Dec): four new creatures of the cesspit, all by day.
#   Fish_Pit_PolarCod        a polar cod of the ice grotto: small and slim, brown-backed and silver-sided, the chin
#                            barbel, the three dorsal fins, the forked tail, the big eye; side on
#   Fish_Pit_BoneFlower      bone-eating worms of the whale fall from above: a block of the whale's bone, and growing out
#                            of it a crowd of red feathery plumes on pale stalks, rooted in the bone
#   Fish_Pit_PetroleumFly    a petroleum fly of the tar pits from above: a small glossy black fly, smoky wings folded
#                            back, standing on the tar with a rainbow sheen of oil round its feet
#   Fish_Pit_GiantTubeworm   giant tubeworms of the sulphur springs: a clump of tall white tubes on a black chimney, each
#                            with its blood-red plume out of the top; side on
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife19.py "<mod>/Textures/OpenSeas"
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




def polarcod():
    rnd = random.Random(4521)
    im = new(); d = ImageDraw.Draw(im)
    BR, SIL, DK = (110, 96, 74, 255), (200, 206, 210, 255), (70, 60, 46, 255)
    d.polygon(sc([(40, 112), (14, 90), (24, 112), (14, 134), (40, 116)]), fill=DK)                   # the forked tail
    for x0, x1, h in ((70, 98, 16), (104, 132, 18), (140, 166, 14)):                                  # three dorsals
        d.polygon(sc(spline([(x0, 98), (x0 + 6, 98 - h), (x1, 96 - h * 0.4), (x1, 100)], 4)), fill=DK)
    for x0, x1 in ((90, 120), (124, 150)): d.polygon(sc(spline([(x0, 128), (x0 + 6, 140), (x1, 136), (x1, 128)], 4)), fill=DK)   # two anals
    body = spline([(40, 114), (70, 98), (120, 92), (170, 96), (198, 108), (204, 116), (192, 126), (150, 134), (90, 134), (50, 124), (40, 114)], 10)
    d.polygon(sc(body), fill=SIL)
    shade(im, mask_of(blob(120, 96, 80, 12)), BR[:3] + (230,), 5)
    mottle(im, body, rnd, 40, [(90, 78, 60, 160)], 1.2, 2.4, 0.4)
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(52, 116), (110, 112), (186, 110)], 6)), fill=(150, 156, 160, 255), width=max(1, int(0.8 * S)))   # the lateral line
    d.line(sc(spline([(170, 100), (176, 116), (170, 128)], 4)), fill=(150, 150, 150, 255), width=int(1.2 * S))       # the gill cover
    d.polygon(sc(spline([(150, 116), (164, 120), (150, 128)], 4)), fill=(170, 170, 170, 255))                        # pectoral
    d.line(sc([(196, 122), (200, 134)]), fill=DK, width=int(1.4 * S))                                                 # the chin barbel
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 186, 110, 6.0, iris=(16, 18, 22, 255))
    return out


def boneflower():
    rnd = random.Random(4522)
    im = new(); d = ImageDraw.Draw(im)
    BONE, BONED = (222, 212, 186, 255), (170, 156, 126, 255)
    bone = spline([(40, 90), (80, 70), (150, 72), (190, 96), (192, 140), (150, 160), (80, 156), (36, 134), (40, 90)], 8)
    d.polygon(sc(bone), fill=BONE)
    mottle(im, bone, rnd, 120, [(190, 176, 146, 200), (236, 230, 210, 200), (150, 130, 100, 180)], 1.0, 3.6, 0.4)
    d = ImageDraw.Draw(im)
    for k in range(40):                                                         # the bone's pores
        x, y = rnd.uniform(50, 180), rnd.uniform(80, 150)
        d.ellipse(sc([(x - 1, y - 0.8), (x + 1, y + 0.8)]), fill=BONED)
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for k in range(22):                                                         # the worms: a pale stalk, a red plume
        cx, cy = rnd.gauss(116, 34), rnd.gauss(114, 18)
        if not (44 < cx < 186 and 82 < cy < 150): continue
        a = rnd.uniform(0, 6.28); L = rnd.uniform(8, 14)
        tx, ty = cx + math.cos(a) * L, cy + math.sin(a) * L
        od.line(sc([(cx, cy), (tx, ty)]), fill=OL, width=max(1, int(3.0 * S))); od.line(sc([(cx, cy), (tx, ty)]), fill=(236, 200, 190, 255), width=max(1, int(1.8 * S)))
        for j in range(5):
            b = a + (j - 2) * 0.4; pl = rnd.uniform(8, 13)
            pts = spline([(tx, ty), (tx + math.cos(b) * pl * 0.6, ty + math.sin(b) * pl * 0.6), (tx + math.cos(b + 0.2) * pl, ty + math.sin(b + 0.2) * pl)], 4)
            od.line(sc(pts), fill=OL, width=max(1, int(3.0 * S))); od.line(sc(pts), fill=(200, 30, 40, 255), width=max(1, int(2.0 * S)))
            od.line(sc(pts), fill=(250, 90, 90, 200), width=max(1, int(0.5 * S)))
    return out


def petroleumfly():
    rnd = random.Random(4523)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    sheen = new(); sd = ImageDraw.Draw(sheen)                                   # the oil's sheen round its feet
    for k, col in enumerate([(120, 60, 160, 120), (40, 120, 170, 120), (60, 160, 90, 110), (190, 150, 40, 110), (170, 60, 90, 110)]):
        r = 92 - k * 10
        sd.ellipse(sc([(cx - r, 120 - r * 0.8), (cx + r, 120 + r * 0.8)]), outline=col, width=int(4 * S))
    sheen = sheen.filter(ImageFilter.GaussianBlur(2.5 * S))
    d = ImageDraw.Draw(im)
    BK, BKD = (34, 32, 30, 255), (14, 14, 14, 255)
    for s in (-1, 1):                                                           # six legs, bristly
        for k, (y0, ang) in enumerate(((92, -0.6), (108, 0.1), (122, 0.7))):
            x1, y1 = cx + s * 40, y0 + math.sin(ang) * 40
            x2, y2 = x1 + s * 22, y1 + 30
            d.line(sc([(cx + s * 10, y0), (x1, y1), (x2, y2)]), fill=BKD, width=int(3.2 * S), joint='curve')
            for j in range(4): d.line(sc([(x1 + (x2 - x1) * j / 4, y1 + (y2 - y1) * j / 4), (x1 + (x2 - x1) * j / 4 + s * 3, y1 + (y2 - y1) * j / 4 - 2)]), fill=BKD, width=max(1, int(0.6 * S)))
    for s in (-1, 1):                                                           # the smoky wings, folded back over the abdomen
        w = spline([(cx + s * 6, 96), (cx + s * 30, 120), (cx + s * 36, 170), (cx + s * 18, 196), (cx + s * 4, 150)], 8)
        lay = new(); ImageDraw.Draw(lay).polygon(sc(w), fill=(150, 150, 160, 120))
        for j in range(4): ImageDraw.Draw(lay).line(sc([(cx + s * 6, 100 + j * 6), (cx + s * (18 + j * 5), 186 - j * 10)]), fill=(70, 70, 80, 160), width=max(1, int(0.6 * S)))
        im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.polygon(sc(blob(cx, 138, 15, 34)), fill=BK)                               # the abdomen, under the wings
    d.polygon(sc(blob(cx, 100, 18, 16)), fill=BK)                               # the thorax
    d.polygon(sc(blob(cx, 76, 16, 11)), fill=BK)                                # the head
    shade(im, mask_of(blob(cx - 5, 96, 6, 8)), (200, 200, 220, 160), 2)        # the gloss
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        od.ellipse(sc([(cx + s * 11 - 6, 68), (cx + s * 11 + 6, 82)]), fill=(120, 30, 26, 255), outline=OL)   # the red compound eyes
        od.ellipse(sc([(cx + s * 11 - 3, 70), (cx + s * 11, 74)]), fill=(220, 120, 110, 200))
    sheen.alpha_composite(out)
    return sheen


def tubeworm():
    rnd = random.Random(4524)
    im = new(); d = ImageDraw.Draw(im)
    chim = spline([(40, 196), (60, 160), (100, 150), (150, 154), (186, 168), (200, 196)], 8)
    d.polygon(sc(chim + [(200, 200), (40, 200)]), fill=(46, 40, 36, 255))       # the black chimney's top
    mottle(im, chim + [(200, 200), (40, 200)], rnd, 40, [(90, 80, 40, 200), (20, 18, 16, 200)], 2, 5, 0.6)
    d = ImageDraw.Draw(im)
    tubes = []
    for k in range(9):
        x = 60 + k * 14 + rnd.uniform(-4, 4)
        top = rnd.uniform(40, 90); lean = rnd.uniform(-10, 10)
        tubes.append((x, top, lean))
    tubes.sort(key=lambda t: -t[1])
    for x, top, lean in tubes:
        base = (x, 162)
        tip = (x + lean, top)
        sp = spline([base, (x + lean * 0.4, (162 + top) / 2), tip], 8)
        d.line(sc(sp), fill=OL, width=int(9.5 * S), joint='curve')
        d.line(sc(sp), fill=(232, 226, 210, 255), width=int(7.5 * S), joint='curve')
        for j in range(1, len(sp) - 1, 3):                                       # growth rings on the tube
            px, py = sp[j]
            d.line(sc([(px - 3.4, py), (px + 3.4, py + 0.8)]), fill=(190, 182, 160, 255), width=max(1, int(0.6 * S)))
        tx, ty = tip
        plume = spline([(tx - 5, ty + 2), (tx - 8, ty - 10), (tx - 2, ty - 22), (tx + 4, ty - 20), (tx + 9, ty - 8), (tx + 5, ty + 2)], 6)
        d.polygon(sc(plume), fill=(196, 20, 36, 255), outline=OL)
        for j in range(6):
            d.line(sc([(tx - 6 + j * 2.4, ty), (tx - 7 + j * 2.8, ty - 16)]), fill=(240, 80, 90, 255), width=max(1, int(0.6 * S)))
    return outlined(im, 0.8)


e = polarcod(); save_all('Fish_Pit_PolarCod', e, rot90(e))
k = boneflower(); save_all('Fish_Pit_BoneFlower', rot90(rot90(rot90(k))), k)
k = petroleumfly(); save_all('Fish_Pit_PetroleumFly', rot90(rot90(rot90(k))), k)
e = tubeworm(); save_all('Fish_Pit_GiantTubeworm', e, rot90(e))
print('ok')
