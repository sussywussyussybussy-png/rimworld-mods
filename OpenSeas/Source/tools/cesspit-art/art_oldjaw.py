# The Old Jaw (PitOldJaw.cs), the fossil bed's leviathan: a placoderm as long as a boat.
#   Fish_Pit_OldJaw        the front third a helmet of bone plates, dark bronze and grey, riveted at the seams, a small pale
#                          eye in a ring of bone, two blades of bone for jaws hanging a little open; behind, a long
#                          shark-grey body and a tail with its upper lobe sweeping up
#   Cesspit/PitOldJawHelm.png   its trophy: the helmet come away whole, the jaws shut, on a low plinth of black oak
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_oldjaw.py "<mod>/Textures/OpenSeas"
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






# ---------------------------------------------------------------- the Old Jaw (the fossil bed)
HB, HBD, HG, HGD, BODY, BODYD, BODYL = (124, 92, 58, 255), (78, 56, 36, 255), (112, 112, 116, 255), (70, 70, 76, 255), (104, 110, 116, 255), (62, 66, 72, 255), (168, 172, 170, 255)
BLADE = (226, 214, 184, 255)


def plate(im, poly, col, dark, rnd, rivets=True):
    d = ImageDraw.Draw(im)
    d.polygon(sc(poly), fill=col)
    xs = [p[0] for p in poly]; ys = [p[1] for p in poly]
    shade(im, mask_of(blob((min(xs) + max(xs)) / 2, min(ys) + (max(ys) - min(ys)) * 0.2, (max(xs) - min(xs)) * 0.4, 4)), (255, 240, 210, 90), 3)
    shade(im, mask_of(blob((min(xs) + max(xs)) / 2, max(ys) - 3, (max(xs) - min(xs)) * 0.45, 4)), dark[:3] + (200,), 3)
    # the pitted texture of old bone
    m = new(); md = ImageDraw.Draw(m)
    for _ in range(int((max(xs) - min(xs)) * (max(ys) - min(ys)) / 14)):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys)); r = rnd.uniform(0.5, 1.2)
        md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=dark[:3] + (120,))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(poly)))
    im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    d.polygon(sc(poly), outline=OL, width=int(1.3 * S))
    if rivets:
        n = len(poly)
        for k in range(0, n, max(1, n // 7)):
            x, y = poly[k]
            cx, cy = sum(xs) / len(xs), sum(ys) / len(ys)
            x, y = x + (cx - x) * 0.12, y + (cy - y) * 0.12
            d.ellipse(sc([(x - 1.3, y - 1.3), (x + 1.3, y + 1.3)]), fill=(180, 150, 110, 255), outline=OL)


def helmet(im, rnd, ox=0, oy=0, open_=12):
    T_ = lambda pts: [(x + ox, y + oy) for x, y in pts]
    d = ImageDraw.Draw(im)
    # the dark of the mouth, and the lower jaw blade hanging a little open
    d.polygon(sc(T_([(16, 104), (54, 108), (60, 122), (20, 116 + open_)])), fill=(40, 20, 22, 255))
    lower = T_(smooth([(12, 112 + open_), (24, 108 + open_), (62, 112), (74, 124), (60, 134), (30, 130 + open_ * 0.4), (14, 122 + open_)], 4))
    plate(im, lower, HB, HBD, rnd, rivets=False)
    d = ImageDraw.Draw(im)
    # the lower blade's point turning up at the front, the upper blade's point turning down
    d.polygon(sc(T_([(14, 114 + open_), (4, 96 + open_ * 0.5), (12, 100 + open_ * 0.6), (26, 110 + open_)])), fill=BLADE, outline=OL)
    d.polygon(sc(T_([(16, 96), (6, 118), (14, 116), (28, 104)])), fill=BLADE, outline=OL)
    d.line(sc(T_([(22, 110 + open_), (60, 113)])), fill=BLADE, width=int(2.6 * S))
    d.line(sc(T_([(24, 104), (52, 106)])), fill=BLADE, width=int(2.2 * S))
    # the helmet's plates: snout, cheek, the great nuchal plate over the back of the head
    plate(im, T_(smooth([(14, 98), (16, 80), (30, 66), (50, 62), (52, 86), (40, 104), (16, 106)], 4)), HB, HBD, rnd)
    plate(im, T_(smooth([(46, 62), (74, 54), (96, 60), (100, 84), (84, 104), (52, 104), (44, 86)], 4)), HG, HGD, rnd)
    plate(im, T_(smooth([(40, 100), (60, 98), (88, 102), (96, 118), (78, 128), (56, 122), (44, 112)], 4)), HB, HBD, rnd)
    plate(im, T_(smooth([(72, 52), (104, 46), (126, 58), (124, 84), (100, 88), (94, 64)], 4)), HB, HBD, rnd)
    d = ImageDraw.Draw(im)
    # the eye in its ring of bone, small and pale
    ex, ey = 40 + ox, 78 + oy
    d.ellipse(sc([(ex - 8, ey - 8), (ex + 8, ey + 8)]), fill=HGD, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(ex - 5, ey - 5), (ex + 5, ey + 5)]), fill=(214, 200, 150, 255), outline=OL)
    d.ellipse(sc([(ex - 2.6, ey - 2.6), (ex + 2.6, ey + 2.6)]), fill=(20, 16, 12, 255))
    d.ellipse(sc([(ex - 2.8, ey - 3.8), (ex - 1, ey - 2)]), fill=(255, 255, 255, 200))


def oldjaw_side():
    rnd = random.Random(101)
    im = new(); d = ImageDraw.Draw(im)
    # the long heterocercal tail, the upper lobe sweeping up; the fins
    d.polygon(sc(smooth([(192, 100), (210, 70), (222, 54), (218, 86), (212, 108), (218, 128), (204, 122), (192, 112)], 5)), fill=BODYD, outline=OL)
    d.polygon(sc(smooth([(140, 74), (152, 48), (164, 44), (170, 78)], 4)), fill=BODYD, outline=OL)
    d.polygon(sc(smooth([(160, 120), (178, 136), (184, 130), (176, 116)], 4)), fill=BODYD, outline=OL)
    d.polygon(sc(smooth([(108, 118), (132, 140), (142, 136), (132, 116)], 4)), fill=BODYD, outline=OL)
    # the body behind the helmet, shark-grey, paler below
    spine = spline([(96, 92), (136, 92), (180, 98), (206, 104)], 10)
    top, bot = tubei(spine, [64, 52, 28, 10])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=BODY)
    shade(im, mask_of(blob(150, 76, 60, 8)), BODYD[:3] + (220,), 7)
    shade(im, mask_of(blob(146, 116, 50, 6)), BODYL[:3] + (200,), 6)
    mottle(im, body, rnd, 40, [(80, 86, 92, 110), (150, 154, 156, 80)], 1.6, 3.6)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    helmet(im, rnd)
    return outlined(im, 1.4)


def oldjaw_top():
    rnd = random.Random(102)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(smooth([(112, 180), (90, 214), (112, 204), (136, 218)], 5)), fill=BODYD, outline=OL)
    for s in (1, -1):
        d.polygon(sc([(112 + s * 20, 110), (112 + s * 60, 126), (112 + s * 52, 140), (112 + s * 18, 130)]), fill=BODYD, outline=OL)
    spine = spline([(112, 90), (112, 130), (112, 190)], 10)
    top, bot = tubei(spine, [50, 32, 8])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=BODY)
    shade(im, mask_of(blob(112, 140, 8, 50)), BODYD[:3] + (220,), 6)
    mottle(im, body, rnd, 30, [(80, 86, 92, 110)], 1.6, 3.2)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    # the helmet from above: a broad shield of plates, the snout plate, two cheek plates, the nuchal plate behind
    plate(im, smooth([(112, 14), (130, 22), (136, 44), (112, 50), (88, 44), (94, 22)], 4), HB, HBD, rnd)
    for s in (1, -1):
        plate(im, smooth([(112 + s * 4, 46), (112 + s * 36, 44), (112 + s * 44, 70), (112 + s * 36, 96), (112 + s * 8, 92)], 4), HG, HGD, rnd)
    plate(im, smooth([(96, 86), (128, 86), (134, 110), (112, 120), (90, 110)], 4), HB, HBD, rnd)
    d = ImageDraw.Draw(im)
    for s in (1, -1):
        ex, ey = 112 + s * 28, 40
        d.ellipse(sc([(ex - 6, ey - 6), (ex + 6, ey + 6)]), fill=HGD, outline=OL)
        d.ellipse(sc([(ex - 3.4, ey - 3.4), (ex + 3.4, ey + 3.4)]), fill=(214, 200, 150, 255), outline=OL)
        d.ellipse(sc([(ex - 1.6, ey - 1.6), (ex + 1.6, ey + 1.6)]), fill=(20, 16, 12, 255))
    d.line(sc([(100, 14), (112, 8), (124, 14)]), fill=BLADE, width=int(2.4 * S))
    return outlined(im, 1.4)


def helm_trophy():
    rnd = random.Random(103)
    im = new(); d = ImageDraw.Draw(im)
    OAK = (52, 38, 28, 255)
    # a low plinth of black oak, and the helmet on it, the jaws shut
    d.polygon(sc([(40, 176), (184, 176), (192, 196), (32, 196)]), fill=OAK, outline=OL)
    d.line(sc([(40, 180), (184, 180)]), fill=(86, 64, 44, 255), width=int(1.4 * S))
    helmet(im, rnd, ox=48, oy=46, open_=0)
    d = ImageDraw.Draw(im)
    # the back of the helmet, where it came away: the bare edge, ragged
    d.polygon(sc([(170, 98), (176, 120), (172, 150), (160, 172), (146, 168), (150, 130)]), fill=(104, 88, 66, 255), outline=OL)
    out = outlined(im, 1.4)
    bb = out.getbbox(); x0, y0, x1, y1 = bb
    side = max(x1 - x0, y1 - y0) + 8 * S
    sq = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    sq.alpha_composite(out.crop(bb), ((side - (x1 - x0)) // 2, (side - (y1 - y0)) // 2))
    sq.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'PitOldJawHelm.png'))


save_all('Fish_Pit_OldJaw', oldjaw_side(), oldjaw_top(), flip=True)
helm_trophy()
print('ok')
