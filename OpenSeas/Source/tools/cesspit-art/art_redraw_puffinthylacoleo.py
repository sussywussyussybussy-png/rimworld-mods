# Redraw (13 Dec): two more of the plainest creatures of the cesspit drawn again, properly.
#   Fish_Pit_WishJelly       the wish puffin: a round little puffin, black back and white face and front, the great
#                            striped beak red and gold and slate, orange feet, and a row of gold coins held crosswise in
#                            the beak the way its kind hold fish; side on, and from above with its wings half open
#   Fish_Pit_FigureheadWhale the figurehead thylacoleo: a marsupial lion, heavy-headed and short-legged, navy dark as a
#                            painted hull, flecked with gilt, with gilt scrollwork carved along its shoulder and its head
#                            held high and proud as a ship's figurehead; side on, and from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_puffinthylacoleo.py "<mod>/Textures/OpenSeas"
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


GOLD, GOLDD, GOLDL = (222, 178, 60, 255), (150, 110, 30, 255), (255, 236, 150, 255)


def coin(d, x, y, r, edge=False):
    if edge:
        d.ellipse(sc([(x - r * 0.35, y - r), (x + r * 0.35, y + r)]), fill=GOLD, outline=GOLDD)
        d.line(sc([(x, y - r * 0.8), (x, y + r * 0.8)]), fill=GOLDL, width=max(1, int(0.5 * S)))
    else:
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=GOLD, outline=GOLDD)
        d.ellipse(sc([(x - r * 0.6, y - r * 0.6), (x + r * 0.6, y + r * 0.6)]), outline=GOLDD, width=max(1, int(0.5 * S)))
        d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x - r * 0.1, y - r * 0.2)]), fill=GOLDL)


# ---------------------------------------------------------------- the wish puffin
BLK, BLKL, WHT, ORG = (34, 34, 40, 255), (70, 72, 84, 255), (246, 244, 238, 255), (240, 120, 40, 255)


def puffin():
    rnd = random.Random(4370)
    im = new(); d = ImageDraw.Draw(im)
    # orange feet, planted
    for x in (98, 122):
        d.line(sc([(x, 160), (x + 2, 178)]), fill=ORG, width=int(4 * S))
        d.polygon(sc([(x - 6, 180), (x + 2, 176), (x + 12, 182), (x + 2, 184)]), fill=ORG)
    body = spline([(80, 96), (100, 78), (130, 80), (150, 100), (152, 132), (140, 160), (110, 168), (84, 158), (70, 132), (64, 112), (50, 104), (80, 96)], 10)
    d.polygon(sc(body), fill=BLK)
    belly = spline([(118, 100), (146, 104), (150, 134), (138, 158), (110, 164), (100, 140), (106, 112), (118, 100)], 8)
    d.polygon(sc(belly), fill=WHT)
    shade(im, mask_of(blob(90, 100, 20, 10)), BLKL[:3] + (200,), 4)
    d = ImageDraw.Draw(im)
    for k in range(4): d.line(sc([(76 + k * 6, 112 + k * 4), (96 + k * 6, 136 + k * 3)]), fill=BLKL, width=max(1, int(0.8 * S)))   # the wing feathers
    # the head: black cap, white face
    head = blob(150, 74, 24, 22)
    d.polygon(sc(head), fill=BLK)
    face = blob(156, 78, 16, 15)
    d.polygon(sc(face), fill=(236, 232, 226, 255))
    # the beak: tall and flat, slate at the base, gold band, red tip, grooved
    beak = [(166, 64), (196, 74), (202, 84), (196, 94), (166, 94)]
    d.polygon(sc(beak), fill=(220, 70, 40, 255))
    d.polygon(sc([(166, 64), (176, 67), (176, 94), (166, 94)]), fill=(90, 96, 110, 255))
    d.polygon(sc([(176, 67), (182, 69), (182, 94), (176, 94)]), fill=(240, 200, 60, 255))
    for x in (186, 191): d.line(sc([(x, 72), (x, 92)]), fill=(250, 200, 150, 255), width=max(1, int(0.8 * S)))
    d.line(sc([(166, 84), (200, 84)]), fill=(120, 40, 20, 255), width=max(1, int(0.8 * S)))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 158, 72, 3.2, iris=(30, 20, 20, 255))
    od.polygon(sc([(152, 70), (156, 67), (157, 71)]), fill=(200, 80, 60, 255))                        # the red eye-ring
    od.line(sc([(161, 74), (170, 79)]), fill=(140, 140, 150, 255), width=max(1, int(0.9 * S)))        # the face line
    # the coins, held crosswise in the beak and hanging either side, the way its kind hold fish
    for k in range(5):
        x = 176 + k * 5
        coin(od, x, 84 + (k % 2) * 2, 4.2, edge=(k % 2 == 1))
    for x, y in ((174, 98), (192, 99)): coin(od, x, y, 4.4)
    return out


def puffin_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1):                                       # the wings, half open
        wing = spline([(cx + s * 16, 90), (cx + s * 56, 104), (cx + s * 70, 130), (cx + s * 40, 132), (cx + s * 18, 140)], 8)
        d.polygon(sc(wing + [(cx + s * 12, 120)]), fill=BLK)
        for k in range(4): d.line(sc([(cx + s * (30 + k * 9), 110 + k * 4), (cx + s * (26 + k * 10), 132)]), fill=BLKL, width=max(1, int(0.8 * S)))
    body = blob(cx, 120, 26, 46)
    d.polygon(sc(body), fill=BLK)
    d.polygon(sc([(cx - 10, 160), (cx, 176), (cx + 10, 160)]), fill=BLK)
    for s in (-1, 1): d.polygon(sc([(cx + s * 8, 164), (cx + s * 16, 178), (cx + s * 4, 174)]), fill=ORG)      # feet behind
    head = blob(cx, 70, 20, 20)
    d.polygon(sc(head), fill=BLK)
    for s in (-1, 1): d.polygon(sc(blob(cx + s * 12, 70, 7, 11)), fill=(236, 232, 226, 255))
    d.polygon(sc([(cx - 7, 56), (cx, 30), (cx + 7, 56)]), fill=(220, 70, 40, 255))
    d.polygon(sc([(cx - 7, 56), (cx + 7, 56), (cx + 5, 50), (cx - 5, 50)]), fill=(90, 96, 110, 255))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 11, 64, 2.6, iris=(30, 20, 20, 255))
    for k in range(5): coin(od, cx - 14 + k * 7, 44, 3.6, edge=True)
    return out


# ---------------------------------------------------------------- the figurehead thylacoleo
NV, NVD, NVL = (34, 44, 78, 255), (18, 24, 46, 255), (70, 86, 130, 255)


def scroll(d, x, y, r, a, rnd):
    pts = [(x + math.cos(a + t * 0.5) * r * (1 - t / 14), y + math.sin(a + t * 0.5) * r * (1 - t / 14)) for t in range(13)]
    d.line(sc(pts), fill=GOLD, width=max(1, int(1.6 * S)))
    d.line(sc(pts[:6]), fill=GOLDL, width=max(1, int(0.6 * S)))


def flecks(im, mask, rnd, n, box):
    m = new(); md = ImageDraw.Draw(m)
    for _ in range(n):
        x, y = rnd.uniform(box[0], box[2]), rnd.uniform(box[1], box[3])
        r = rnd.uniform(0.6, 1.4)
        md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=GOLD)
    m.putalpha(ImageChops.multiply(m.split()[3], mask)); im.alpha_composite(m)


def thylacoleo():
    rnd = random.Random(4371)
    im = new(); d = ImageDraw.Draw(im)
    def leg(dd, x, y0, col, far):
        dd.polygon(sc([(x - 9, y0), (x + 9, y0), (x + 7, y0 + 30), (x + 11, y0 + 38), (x - 9, y0 + 38), (x - 7, y0 + 30)]), fill=col)
        for k in range(3): dd.line(sc([(x - 6 + k * 6, y0 + 38), (x - 5 + k * 6, y0 + 41)]), fill=GOLDD if not far else NVD, width=int(1.6 * S))
    for x in (150, 70): leg(d, x + 6, 128, NVD, True)                                   # the far legs
    tail = spline([(46, 112), (30, 124), (16, 142), (10, 162)], 8)
    top, bot = tubei(tail, [20, 14, 9, 5])
    d.polygon(sc(poly(top, bot)), fill=NV)
    body = spline([(44, 108), (70, 84), (118, 82), (150, 74), (168, 90), (168, 128), (140, 144), (90, 146), (54, 138), (40, 122), (44, 108)], 10)
    d.polygon(sc(body), fill=NV)
    shade(im, mask_of(blob(110, 88, 56, 10)), NVL[:3] + (200,), 5)
    flecks(im, mask_of(body), rnd, 70, (40, 74, 170, 146))
    d = ImageDraw.Draw(im)
    for x in (156, 76): leg(d, x, 132, NV, False)                                      # the near legs
    # the gilt scrollwork carved along the shoulder, like a figurehead's
    scroll(d, 140, 104, 12, 0.4, rnd); scroll(d, 120, 112, 9, 2.6, rnd); scroll(d, 156, 120, 7, 4.2, rnd)
    d.line(sc(spline([(104, 96), (130, 92), (152, 98), (164, 112)], 6)), fill=GOLD, width=int(2 * S))
    # the head: heavy, short-muzzled, held high and proud
    head = spline([(150, 76), (160, 52), (182, 42), (204, 50), (212, 64), (204, 78), (184, 84), (162, 86), (150, 76)], 8)
    d.polygon(sc(head), fill=NV)
    d.polygon(sc(blob(162, 42, 7, 8)), fill=NV)                                           # the ear
    flecks(im, mask_of(head), rnd, 18, (150, 40, 214, 88))
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(160, 58), (176, 48), (196, 50)], 5)), fill=GOLD, width=int(1.6 * S))     # a gilt brow
    d.line(sc([(196, 74), (210, 70)]), fill=NVD, width=int(1.4 * S))                     # the mouth
    d.polygon(sc([(200, 74), (203, 82), (206, 74)]), fill=(240, 236, 220, 255))           # the great cutting tooth
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 186, 58, 4, iris=(220, 170, 40, 255))
    od.ellipse(sc([(185, 56), (188, 61)]), fill=(10, 10, 10, 255))
    od.ellipse(sc([(208, 58), (214, 63)]), fill=NVD)                                     # the nose
    return out


def thylacoleo_top():
    rnd = random.Random(4372)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    tail = spline([(cx, 170), (cx + 4, 192), (cx + 16, 208), (cx + 30, 214)], 8)
    top, bot = tubei(tail, [20, 14, 9, 5])
    d.polygon(sc(poly(top, bot)), fill=NV)
    for y, s in ((80, 1), (80, -1), (156, 1), (156, -1)):
        d.polygon(sc(blob(cx + s * 34, y, 10, 14)), fill=NV)
        for k in range(3): d.line(sc([(cx + s * 40, y - 6 + k * 6), (cx + s * 44, y - 6 + k * 6)]), fill=GOLDD, width=int(1.4 * S))
    body = blob(cx, 120, 34, 58)
    d.polygon(sc(body), fill=NV)
    flecks(im, mask_of(body), rnd, 60, (cx - 34, 62, cx + 34, 178))
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        scroll(d, cx + s * 20, 86, 9, 1.2 if s > 0 else 2.0, rnd)
        d.line(sc(spline([(cx + s * 4, 70), (cx + s * 22, 96), (cx + s * 26, 130)], 6)), fill=GOLD, width=int(1.8 * S))
    d.line(sc([(cx, 70), (cx, 170)]), fill=NVD, width=int(2 * S))
    head = blob(cx, 52, 26, 24)
    d.polygon(sc(head), fill=NV)
    for s in (-1, 1): d.polygon(sc(blob(cx + s * 22, 40, 7, 8)), fill=NV)
    d.polygon(sc(blob(cx, 30, 12, 8)), fill=NV)
    d.line(sc(spline([(cx - 16, 50), (cx, 42), (cx + 16, 50)], 5)), fill=GOLD, width=int(1.6 * S))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 11, 42, 3, iris=(220, 170, 40, 255))
    od.ellipse(sc([(cx - 4, 22), (cx + 4, 27)]), fill=NVD)
    return out


save_all('Fish_Pit_WishJelly', puffin(), puffin_top())
save_all('Fish_Pit_FigureheadWhale', thylacoleo(), thylacoleo_top())
print('ok')
