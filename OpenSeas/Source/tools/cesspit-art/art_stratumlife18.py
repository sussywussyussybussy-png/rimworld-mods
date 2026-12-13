# The stratum's new life, XVIII (13 Dec): four new creatures of the cesspit, all by night.
#   Fish_Pit_BobtailSquid  a bobtail squid of the drowned garden: a little round mantle with two round fins like ears,
#                          huge eyes, short arms, translucent pink freckled brown, a soft blue light underneath; side on
#   Fish_Pit_BasketStar    a basket star of the blazing reef from above: a small five-sided disc, and five arms that fork
#                          and fork again into hundreds of curling tendrils, opened into a net for the night
#   Fish_Pit_Hammerhead    a scalloped hammerhead of the lava gardens from above: the wide scalloped head with an eye at
#                          each end, the bronze-grey body, the tall dorsal, the long tail
#   Fish_Pit_WreckLobster  a European lobster of the ship graveyard from above: blue-black speckled cream, the great
#                          crusher and the cutter claw, long red-brown feelers, the fanned tail
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife18.py "<mod>/Textures/OpenSeas"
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




def bobtail():
    rnd = random.Random(4481)
    im = new(); d = ImageDraw.Draw(im)
    PK, PKD, BR = (226, 168, 168, 255), (180, 110, 116, 255), (120, 60, 50, 255)
    # the arms, out ahead, short and curling, two tentacles a little longer
    for k in range(6):
        y0 = 104 + k * 5
        pts = spline([(170, y0), (190, y0 + (k - 2.5) * 3), (204, y0 + (k - 2.5) * 6 + rnd.uniform(-3, 3)), (210, y0 + (k - 2.5) * 8 + 6)], 6)
        feeler(d, pts, PKD, 3.2 - k * 0.15)
    for s in (-1, 1): feeler(d, spline([(172, 116), (196, 116 + s * 10), (214, 112 + s * 18), (220, 116 + s * 22)], 6), PK, 1.6)
    body = spline([(170, 98), (150, 78), (112, 70), (76, 80), (60, 104), (70, 132), (104, 146), (146, 140), (170, 126)], 10)
    d.polygon(sc(body), fill=PK)
    fin = blob(92, 96, 28, 22)
    d.polygon(sc(fin), fill=(236, 186, 184, 230))                                                   # the round fin, like an ear
    mottle(im, body, rnd, 160, [(150, 70, 60, 220), (110, 50, 40, 220), (200, 120, 110, 200)], 1.0, 2.6, 0.2)
    shade(im, mask_of(blob(116, 142, 46, 14)), (120, 190, 255, 230), 6)                              # the light organ underneath
    head = blob(162, 112, 22, 22)
    d = ImageDraw.Draw(im)
    d.polygon(sc(head), fill=(232, 176, 174, 255))
    mottle(im, head, rnd, 40, [(140, 70, 60, 200)], 1.0, 2.0, 0.2)
    out = outlined(im)
    glow = glow_of(im.crop((0, 0, W * S, W * S)), (110, 180, 255), 8, 0.4)
    od = ImageDraw.Draw(out)
    eye(od, 162, 110, 12, iris=(10, 20, 30, 255))
    res = Image.new('RGBA', out.size, (0, 0, 0, 0))
    gm = mask_of(blob(116, 150, 50, 14)).filter(ImageFilter.GaussianBlur(8 * S))
    g = Image.new('RGBA', out.size, (110, 180, 255, 0)); g.putalpha(gm.point(lambda v: v * 150 // 255))
    res.alpha_composite(g); res.alpha_composite(out)
    return res


def branch(d, x, y, a, L, w, depth, rnd, col, tip):
    # a basket star's arm: forks and forks, each fork shorter and thinner, the last ones curled
    if depth == 0 or L < 3:
        pts = [(x, y)]
        cur = rnd.choice([-1, 1]) * 0.5
        for k in range(6):
            a += cur; x += math.cos(a) * L * 0.35; y += math.sin(a) * L * 0.35
            pts.append((x, y))
        d.line(sc(pts), fill=tip, width=max(1, int(w * S)), joint='curve')
        return
    x1, y1 = x + math.cos(a) * L, y + math.sin(a) * L
    d.line(sc(spline([(x, y), ((x + x1) / 2 + math.sin(a) * rnd.uniform(-1.5, 1.5), (y + y1) / 2 - math.cos(a) * rnd.uniform(-1.5, 1.5)), (x1, y1)], 4)), fill=col, width=max(1, int(w * S)), joint='curve')
    spread = 0.42 + rnd.uniform(-0.08, 0.08)
    for s in (-1, 1): branch(d, x1, y1, a + s * spread, L * 0.74, w * 0.74, depth - 1, rnd, col, tip)


def basketstar():
    rnd = random.Random(4482)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    TAN, TIP = (206, 140, 80, 255), (236, 188, 130, 255)
    for k in range(5):
        a = -math.pi / 2 + k * 2 * math.pi / 5
        branch(d, cx + math.cos(a) * 12, cy + math.sin(a) * 12, a, 22, 5.6, 5, rnd, TAN, TIP)
    disc = [(cx + math.cos(-math.pi / 2 + k * math.pi / 5) * (20 if k % 2 == 0 else 15), cy + math.sin(-math.pi / 2 + k * math.pi / 5) * (20 if k % 2 == 0 else 15)) for k in range(10)]
    d.polygon(sc(spline(disc + [disc[0]], 4)), fill=(176, 110, 64, 255))
    for k in range(5):                                                                              # the radial ribs on the disc
        a = -math.pi / 2 + k * 2 * math.pi / 5
        d.line(sc([(cx + math.cos(a) * 4, cy + math.sin(a) * 4), (cx + math.cos(a) * 17, cy + math.sin(a) * 17)]), fill=(226, 170, 110, 255), width=int(2.4 * S))
    shade(im, mask_of(blob(cx, cy, 120, 120)), (120, 60, 30, 120), 30)
    out = outlined(im, 1.0)
    return out


def hammerhead():
    rnd = random.Random(4483)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    GR, GRD, BEL = (120, 118, 104, 255), (86, 84, 74, 255), (170, 166, 150, 255)
    spine = [(cx, 40), (cx, 70), (cx + 1, 110), (cx - 2, 150), (cx + 3, 182), (cx + 8, 206)]
    top, bot = tubei(spine, [16, 30, 26, 16, 8, 4])
    d.polygon(sc([(cx + 8, 200), (cx + 26, 222), (cx + 10, 206)]), fill=GRD)                          # the upper tail lobe
    d.polygon(sc([(cx + 4, 202), (cx - 8, 214), (cx + 2, 208)]), fill=GRD)
    for s in (-1, 1):
        d.polygon(sc(spline([(cx + s * 10, 76), (cx + s * 44, 104), (cx + s * 40, 110), (cx + s * 12, 96)], 5)), fill=GRD)   # the pectorals
        d.polygon(sc([(cx + s * 6, 150), (cx + s * 18, 162), (cx + s * 6, 160)]), fill=GRD)           # the pelvics
    d.polygon(sc(poly(top, bot)), fill=GR)
    # the hammer: wide, scalloped across the front, swept back at the ends
    hm = spline([(cx - 50, 40), (cx - 40, 30), (cx - 24, 28), (cx - 12, 24), (cx, 26), (cx + 12, 24), (cx + 24, 28), (cx + 40, 30), (cx + 50, 40), (cx + 44, 46), (cx + 20, 44), (cx + 6, 52), (cx - 6, 52), (cx - 20, 44), (cx - 44, 46), (cx - 50, 40)], 6)
    d.polygon(sc(hm), fill=GR)
    shade(im, mask_of(blob(cx, 110, 6, 80)), (70, 68, 60, 200), 4)                                   # darker down the back
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(cx - 4, 96), (cx, 80), (cx + 4, 96), (cx + 2, 108), (cx - 2, 108)], 4)), fill=GRD)   # the tall dorsal, seen end on
    for k in (-1, 1):                                                                               # the scallops' notches
        for x in (12, 24):
            d.line(sc([(cx + k * x, 26), (cx + k * x, 30)]), fill=GRD, width=max(1, int(0.8 * S)))
    for s in (-1, 1): d.line(sc([(cx + s * 9, 30), (cx + s * 40, 34)]), fill=(150, 148, 132, 255), width=max(1, int(0.8 * S)))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 47, 40, 3.2, iris=(20, 20, 14, 255))
    return out


def lobster():
    rnd = random.Random(4484)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    BL, BLD, CR = (34, 46, 82, 255), (20, 26, 48, 255), (226, 214, 170, 255)
    # feelers, long, red-brown, swept back past the body
    for s in (-1, 1):
        feeler(d, spline([(cx + s * 6, 64), (cx + s * 14, 40), (cx + s * 40, 18), (cx + s * 78, 30), (cx + s * 96, 70)], 8), (150, 70, 50, 255), 1.4)
        feeler(d, spline([(cx + s * 4, 62), (cx + s * 8, 46), (cx + s * 14, 36)], 4), (180, 100, 70, 255), 1.0)
    # the walking legs
    for s in (-1, 1):
        for k in range(4):
            y0 = 92 + k * 9
            d.line(sc([(cx + s * 14, y0), (cx + s * 34, y0 - 4 + k * 3), (cx + s * 42, y0 + 10 + k * 4)]), fill=BLD, width=int(2.4 * S), joint='curve')
    # the claws: the right a great blunt crusher, the left a slimmer cutter
    for s, big in ((1, True), (-1, False)):
        d.line(sc([(cx + s * 12, 78), (cx + s * 30, 66), (cx + s * 36, 50)]), fill=BL, width=int(9 * S), joint='curve')
        if big:
            cl = spline([(cx + s * 30, 52), (cx + s * 22, 34), (cx + s * 24, 12), (cx + s * 38, 6), (cx + s * 52, 14), (cx + s * 54, 38), (cx + s * 44, 54), (cx + s * 30, 52)], 6)
        else:
            cl = spline([(cx + s * 32, 52), (cx + s * 28, 34), (cx + s * 30, 12), (cx + s * 38, 6), (cx + s * 46, 14), (cx + s * 46, 38), (cx + s * 40, 54), (cx + s * 32, 52)], 6)
        d.polygon(sc(cl), fill=BL)
        gx = cx + s * (38 if big else 37)
        d.line(sc([(gx, 6), (gx + s * rnd.uniform(-1, 1), 30)]), fill=(10, 12, 20, 255), width=int(1.6 * S))   # the gape between the fingers
        for k in range(14 if big else 8):                                                          # the knobs
            x, y = gx + rnd.uniform(-12, 12) * (1 if big else 0.6), rnd.uniform(14, 48)
            d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=CR)
    # the body: the shell, then the six tail segments, then the fan
    cara = spline([(cx, 58), (cx + 14, 66), (cx + 18, 92), (cx + 16, 124), (cx, 130), (cx - 16, 124), (cx - 18, 92), (cx - 14, 66), (cx, 58)], 6)
    d.polygon(sc(cara), fill=BL)
    spine = [(cx, 128), (cx, 142), (cx, 156), (cx, 170), (cx, 184), (cx, 196)]
    seg_body(d, spine, [30, 30, 28, 24, 20, 16], [BL, (42, 56, 96, 255)])
    for k, a in enumerate((-0.9, -0.45, 0, 0.45, 0.9)):
        d.polygon(sc([(cx, 194), (cx + math.sin(a) * 26 - 6, 194 + math.cos(a) * 26), (cx + math.sin(a) * 26 + 6, 194 + math.cos(a) * 26)]), fill=(46, 60, 100, 255), outline=OL)
    mottle(im, cara, rnd, 120, [CR[:3] + (220,), (90, 110, 160, 200)], 0.6, 1.4, 0.1)
    d = ImageDraw.Draw(im)
    d.line(sc([(cx, 62), (cx, 122)]), fill=BLD, width=int(1.0 * S))
    d.arc(sc([(cx - 16, 80), (cx + 16, 108)]), 200, 340, fill=BLD, width=int(1.0 * S))            # the groove across the shell
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 6, 62, 2.6, iris=(14, 12, 10, 255))
    return out


e = bobtail(); save_all('Fish_Pit_BobtailSquid', e, rot90(e))
k = basketstar(); save_all('Fish_Pit_BasketStar', rot90(rot90(rot90(k))), k)
k = hammerhead(); save_all('Fish_Pit_Hammerhead', rot90(rot90(rot90(k))), k)
k = lobster(); save_all('Fish_Pit_WreckLobster', rot90(rot90(rot90(k))), k)
print('ok')
