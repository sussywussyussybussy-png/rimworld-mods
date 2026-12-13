# Redraw: the knot raven (Fish_Pit_KnotCuttle) and the ball beetle (Fish_Pit_BallSnail). Both were small dark shapes
# lost in the middle of their canvases: the ropewalk's raven a little black bird with a speck of cord, the bowling
# alley's dung beetle a black dot beside a brown one.
#   Fish_Pit_KnotCuttle   a big raven, black with a blue and violet gloss on the wings, a wedge of a tail, a heavy
#                         beak, the shaggy hackles at its throat, and in its beak a length of tarred cord with a knot
#                         in it, the free end hanging
#   Fish_Pit_BallSnail    a dung beetle, glossy black with a bronze-green shine, the toothed rake of its head and the
#                         spiny legs, its hind legs up on a ball of packed silt as big as itself, grit and broken shell
#                         rolled into it
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_ravenbeetle.py "<mod>/Textures/OpenSeas"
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






BLK = (26, 26, 34, 255)
BLK2 = (40, 40, 52, 255)
GLOSS = (80, 96, 170, 255)
VIOL = (120, 80, 160, 255)
CORD = (120, 92, 54, 255)
CORD2 = (160, 128, 80, 255)


def cord(d, pts, w=1.6):
    P = spline(pts, 8)
    d.line(sc(P), fill=OL, width=int((w + 1.2) * S), joint='curve')
    d.line(sc(P), fill=CORD, width=int(w * S), joint='curve')
    for i in range(2, len(P) - 1, 3):
        x0, y0 = P[i - 1]; x1, y1 = P[i + 1]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        x, y = P[i]
        d.line(sc([(x - nx * w * 0.45 - (x1 - x0) * 0.3, y - ny * w * 0.45 - (y1 - y0) * 0.3), (x + nx * w * 0.45, y + ny * w * 0.45)]), fill=CORD2, width=max(1, int(0.6 * S)))


def knot(d, x, y, r):
    d.ellipse(sc([(x - r - 0.9, y - r - 0.9), (x + r + 0.9, y + r + 0.9)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=CORD)
    d.arc(sc([(x - r * 0.8, y - r * 0.8), (x + r * 0.5, y + r * 0.6)]), 200, 20, fill=CORD2, width=int(0.8 * S))
    d.arc(sc([(x - r * 0.4, y - r * 0.5), (x + r * 0.8, y + r * 0.8)]), 20, 200, fill=(80, 60, 34, 255), width=int(0.8 * S))


def raven_side():
    im = new(); d = ImageDraw.Draw(im)
    # head to the left. legs first, under the body
    for lx in (98, 110):
        d.line(sc([(lx, 128), (lx - 2, 146), (lx - 3, 152)]), fill=OL, width=int(3.2 * S))
        d.line(sc([(lx, 128), (lx - 2, 146), (lx - 3, 152)]), fill=(46, 44, 48, 255), width=int(2 * S))
        for tx, ty in ((-10, 154), (3, 155), (-6, 156)):
            d.line(sc([(lx - 3, 152), (lx - 3 + tx * 0.8, ty)]), fill=OL, width=int(2.4 * S))
            d.line(sc([(lx - 3, 152), (lx - 3 + tx * 0.8, ty)]), fill=(56, 52, 56, 255), width=int(1.3 * S))
    # the wedge tail, out behind and a little down
    tail = [(140, 112), (196, 126), (200, 134), (194, 140), (140, 126)]
    d.polygon(sc(tail), fill=BLK, outline=OL)
    for k in range(5):
        t = k / 4
        d.line(sc([(144, 117 + t * 6), (196 - abs(t - 0.5) * 6, 127 + t * 11)]), fill=BLK2, width=int(0.8 * S))
    # the body, a fat teardrop
    body = blob(110, 110, 40, 22)
    d.polygon(sc(body), fill=BLK, outline=OL)
    # the breast, a little lighter
    shade(im, mask_of(blob(84, 116, 18, 16)), (54, 54, 66, 255), 4)
    d = ImageDraw.Draw(im)
    # the folded wing: coverts in rows, then the long primaries running back over the tail
    wing = [(84, 98), (110, 90), (140, 96), (176, 112), (186, 122), (160, 122), (130, 120), (100, 114)]
    d.polygon(sc(smooth(wing, 6)), fill=(30, 30, 42, 255), outline=OL)
    for k in range(6):
        y = 104 + k * 2.6
        x0 = 120 + k * 4
        d.line(sc(spline([(x0, y), (x0 + 28, y + 6 + k * 0.6), (x0 + 52 - k * 3, y + 12 + k * 0.4)], 6)), fill=OL, width=int(0.9 * S))
    for k in range(4):
        cx = 96 + k * 9
        d.arc(sc([(cx - 6, 96 + k * 1.5), (cx + 6, 108 + k * 1.5)]), 20, 160, fill=BLK2, width=int(0.9 * S))
    # the gloss: blue over the wing, violet at its edge
    shade(im, mask_of([(96, 96), (136, 96), (170, 112), (130, 106)]), GLOSS[:3] + (150,), 3)
    shade(im, mask_of([(124, 110), (176, 116), (180, 122), (128, 116)]), VIOL[:3] + (120,), 2.5)
    d = ImageDraw.Draw(im)
    # the head: a strong skull, the shaggy throat
    d.polygon(sc(blob(66, 90, 17, 15)), fill=BLK, outline=OL)
    d.polygon(sc([(64, 100), (82, 104), (90, 118), (84, 122), (76, 116), (70, 124), (66, 112), (58, 118), (58, 104)]), fill=BLK, outline=None)
    for k in range(7):
        x = 60 + k * 3.6
        d.line(sc([(x, 102), (x + 1.5 + (k % 2), 115 + (k % 3) * 2.5)]), fill=OL, width=int(0.8 * S))
    d.polygon(sc(blob(66, 90, 17, 15)), outline=OL)
    shade(im, mask_of(blob(60, 82, 10, 6)), GLOSS[:3] + (120,), 2.2)
    d = ImageDraw.Draw(im)
    # the beak: long, deep and arched, the nasal bristles over its root
    beak = [(54, 82), (30, 86), (20, 92), (28, 94), (40, 96), (54, 98)]
    d.polygon(sc(smooth(beak, 6)), fill=(36, 36, 42, 255), outline=OL)
    d.line(sc([(52, 91), (26, 92)]), fill=OL, width=int(0.9 * S))
    d.line(sc(spline([(52, 84), (38, 85), (26, 89)], 6)), fill=(80, 80, 92, 255), width=int(0.9 * S))
    for k in range(5):
        d.line(sc([(56, 82 + k * 1.5), (46 - k, 84 + k * 1.4)]), fill=(52, 52, 60, 255), width=int(0.7 * S))
    eye(d, 62, 86, 2.8, (30, 24, 20, 255))
    # the cord in its beak, a knot in it, the free end hanging down past its feet
    cord(d, [(44, 92), (34, 96), (26, 108), (24, 122), (30, 136), (26, 150), (20, 160)])
    cord(d, [(34, 92), (46, 98), (58, 108), (66, 118)], 1.4)
    knot(d, 25, 121, 3.6)
    knot(d, 22, 158, 2.6)
    return outlined(im)


def raven_top():
    im = new(); d = ImageDraw.Draw(im)
    # head up (north). the tail fan
    d.polygon(sc([(104, 150), (120, 150), (128, 204), (112, 210), (96, 204)]), fill=BLK, outline=OL)
    for k in range(5):
        d.line(sc([(112, 154), (98 + k * 7, 205 - abs(k - 2) * 2)]), fill=BLK2, width=int(0.8 * S))
    # the body
    d.polygon(sc(blob(112, 120, 24, 40)), fill=BLK, outline=OL)
    # the folded wings either side, primaries crossing over the tail
    for side in (-1, 1):
        w = [(112 + side * 4, 88), (112 + side * 24, 100), (112 + side * 26, 130), (112 + side * 16, 170), (112 + side * 4, 192), (112 + side * 6, 150), (112 + side * 2, 110)]
        d.polygon(sc(smooth(w, 6)), fill=(30, 30, 42, 255), outline=OL)
        for k in range(5):
            d.line(sc(spline([(112 + side * (8 + k * 3), 122 + k * 3), (112 + side * (14 + k * 1.5), 150), (112 + side * (4 + k * 1.2), 186 - k * 3)], 6)), fill=OL, width=int(0.8 * S))
        shade(im, mask_of([(112 + side * 6, 100), (112 + side * 22, 106), (112 + side * 20, 140), (112 + side * 8, 132)]), GLOSS[:3] + (95,), 3)
        shade(im, mask_of([(112 + side * 10, 150), (112 + side * 18, 150), (112 + side * 6, 186)]), VIOL[:3] + (80,), 2.4)
        d = ImageDraw.Draw(im)
    # the head and the heavy beak
    d.polygon(sc(blob(112, 72, 15, 17)), fill=BLK, outline=OL)
    d.polygon(sc([(106, 60), (112, 30), (118, 60)]), fill=(36, 36, 42, 255), outline=OL)
    d.line(sc([(112, 34), (112, 60)]), fill=(80, 80, 92, 255), width=int(0.8 * S))
    shade(im, mask_of(blob(112, 70, 8, 8)), GLOSS[:3] + (110,), 2)
    d = ImageDraw.Draw(im)
    eye(d, 101, 70, 2.4, (30, 24, 20, 255)); eye(d, 123, 70, 2.4, (30, 24, 20, 255))
    # the cord across the beak, hanging both sides, a knot on one end
    cord(d, [(112, 46), (96, 52), (84, 64), (80, 82), (86, 100)])
    cord(d, [(112, 48), (128, 54), (138, 70)], 1.4)
    knot(d, 82, 84, 3.4); knot(d, 86, 100, 2.4)
    return outlined(im)


def beetle_legs(d, roots, tips, knees):
    for r, k, t in zip(roots, knees, tips):
        d.line(sc([r, k, t]), fill=OL, width=int(3.4 * S), joint='curve')
        d.line(sc([r, k, t]), fill=(40, 38, 34, 255), width=int(2 * S), joint='curve')
        # spines along the shin
        for s in range(1, 4):
            x = k[0] + (t[0] - k[0]) * s / 4; y = k[1] + (t[1] - k[1]) * s / 4
            a = math.atan2(t[1] - k[1], t[0] - k[0]) + 1.3
            d.line(sc([(x, y), (x + math.cos(a) * 3, y + math.sin(a) * 3)]), fill=OL, width=int(0.9 * S))


def ball(im, cx, cy, r, rnd):
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=(108, 84, 60, 255), outline=OL)
    m = mask_of(blob(cx, cy, r, r))
    mottle(im, blob(cx, cy, r - 1, r - 1), rnd, 70, [(92, 70, 50, 255), (128, 102, 74, 255), (84, 66, 52, 255), (140, 118, 90, 255)], 1.2, 3.4)
    shade(im, mask_of(blob(cx + r * 0.35, cy + r * 0.35, r * 0.75, r * 0.75)), (40, 28, 20, 170), r * 0.18)
    shade(im, mask_of(blob(cx - r * 0.4, cy - r * 0.4, r * 0.4, r * 0.35)), (196, 170, 130, 120), r * 0.12)
    d = ImageDraw.Draw(im)
    # grit and broken shell rolled into it
    for _ in range(16):
        a = rnd.uniform(0, 6.28); rr = r * math.sqrt(rnd.random()) * 0.9
        x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr
        if rnd.random() < 0.4:
            s = rnd.uniform(1.6, 3.2)
            d.polygon(sc([(x - s, y), (x, y - s * 0.7), (x + s, y + s * 0.2), (x - s * 0.2, y + s * 0.6)]), fill=(226, 214, 196, 255), outline=(90, 76, 60, 255))
        else:
            s = rnd.uniform(0.6, 1.2)
            d.ellipse(sc([(x - s, y - s), (x + s, y + s)]), fill=(60, 50, 44, 255))


def beetle_side():
    rnd = random.Random(4051)
    im = new()
    # head to the left, down at the floor; the ball behind, up under its raised hind legs
    ball(im, 150, 112, 40, rnd)
    d = ImageDraw.Draw(im)
    # far legs first
    beetle_legs(d, [(78, 122), (96, 124)], [(54, 146), (86, 148)], [(64, 134), (92, 138)])
    # the body: the wing cases, round and high, and the shield of the thorax in front
    els = blob(98, 108, 28, 20)
    d.polygon(sc(els), fill=BLK, outline=OL)
    d.line(sc(spline([(72, 104), (96, 92), (124, 102)], 8)), fill=OL, width=int(1 * S))
    for k in range(4):
        d.line(sc(spline([(76 + k * 2, 108 + k * 3), (98, 97 + k * 4), (122 - k, 106 + k * 3)], 6)), fill=BLK2, width=int(0.7 * S))
    thor = blob(66, 112, 14, 13)
    d.polygon(sc(thor), fill=BLK, outline=OL)
    shade(im, mask_of(blob(94, 98, 18, 8)), (110, 150, 96, 150), 3)          # the bronze-green shine
    shade(im, mask_of(blob(64, 104, 8, 4)), (150, 140, 90, 140), 2)
    d = ImageDraw.Draw(im)
    d.arc(sc([(80, 92), (112, 108)]), 200, 300, fill=(220, 230, 200, 220), width=int(1 * S))
    # the head: a flat toothed rake for a face, bent to the floor
    head = [(54, 106), (40, 112), (32, 124), (36, 126), (40, 122), (42, 128), (46, 124), (48, 130), (52, 124), (58, 122)]
    d.polygon(sc(head), fill=(36, 34, 30, 255), outline=OL)
    eye(d, 52, 112, 1.6, (20, 16, 12, 255))
    d.line(sc([(46, 110), (38, 100), (34, 98)]), fill=OL, width=int(1.2 * S))       # antenna, its club
    d.ellipse(sc([(31, 95), (36, 100)]), fill=(80, 70, 50, 255), outline=OL)
    # near legs: the front ones digging, the middle braced, the hind pair up on the ball
    beetle_legs(d, [(62, 120), (92, 124)], [(40, 150), (100, 152)], [(52, 136), (104, 138)])
    beetle_legs(d, [(116, 116), (120, 110)], [(126, 84), (136, 94)], [(132, 120), (134, 112)])
    return outlined(im)


def beetle_top():
    rnd = random.Random(4052)
    im = new()
    ball(im, 112, 176, 38, rnd)
    d = ImageDraw.Draw(im)
    # legs: front pair forward and out, middle out, hind pair back onto the ball
    beetle_legs(d, [(100, 82), (124, 82)], [(70, 52), (154, 52)], [(80, 72), (144, 72)])
    beetle_legs(d, [(96, 104), (128, 104)], [(58, 110), (166, 110)], [(74, 96), (150, 96)])
    beetle_legs(d, [(102, 130), (122, 130)], [(92, 164), (132, 164)], [(80, 146), (144, 146)])
    # wing cases with the seam down the middle, the thorax shield, the rake of the head
    d.polygon(sc(blob(112, 114, 24, 30)), fill=BLK, outline=OL)
    d.line(sc([(112, 88), (112, 144)]), fill=OL, width=int(1 * S))
    for side in (-1, 1):
        for k in range(3):
            d.line(sc(spline([(112 + side * (5 + k * 5), 90), (112 + side * (7 + k * 5.5), 114), (112 + side * (4 + k * 4), 138)], 6)), fill=BLK2, width=int(0.7 * S))
    d.polygon(sc(blob(112, 80, 20, 12)), fill=BLK, outline=OL)
    rake = [(96, 72), (100, 58), (104, 62), (108, 54), (112, 58), (116, 54), (120, 62), (124, 58), (128, 72)]
    d.polygon(sc(rake), fill=(36, 34, 30, 255), outline=OL)
    shade(im, mask_of(blob(104, 108, 8, 18)), (110, 150, 96, 150), 3)
    shade(im, mask_of(blob(106, 78, 8, 4)), (150, 140, 90, 140), 2)
    d = ImageDraw.Draw(im)
    for side in (-1, 1):
        d.line(sc([(112 + side * 8, 64), (112 + side * 16, 50)]), fill=OL, width=int(1.2 * S))
        d.ellipse(sc([(112 + side * 16 - 2.6, 47.4), (112 + side * 16 + 2.6, 52.6)]), fill=(80, 70, 50, 255), outline=OL)
    return outlined(im)


save_all('Fish_Pit_KnotCuttle', raven_side(), raven_top(), flip=True)
save_all('Fish_Pit_BallSnail', beetle_side(), beetle_top(), flip=True)
print('done')
