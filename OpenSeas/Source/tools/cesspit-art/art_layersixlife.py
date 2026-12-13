# Layer six's new life (PitLayerSixLife.cs): four creatures, one for each of the sixth layer's seasons.
#   Fish_Pit_BlackDrum      a deep-bodied drum fish, high-backed, bronze going black, a spiny fin and a soft one along
#                           its back, a square tail, and a beard of little barbels under its chin
#   Fish_Pit_Wreckfish      a heavy grouper-like fish of the wrecks, grey-brown mottled, a great underslung jaw, a
#                           rough bony ridge over the eye, a spiny dorsal and a broad rounded tail
#   Fish_Pit_Cockeye        a cock-eyed squid: a strawberry-red mantle studded with little lights, eight arms, one
#                           huge bulging yellow eye and one small dark one
#   Fish_Pit_PeaCrab        a pea crab: a tiny round soft crab, pale pink and half see-through like a pea in its pod,
#                           with short legs folded under and a seed pearl held in one claw
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_layersixlife.py "<mod>/Textures/OpenSeas"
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




# ---------------------------------------------------------------- the black drum
BD, BD2, BDL, BDB = (150, 140, 120, 255), (52, 46, 42, 255), (214, 200, 168, 255), (214, 190, 140, 255)
BAR = (36, 32, 30, 210)


def drum_side():
    rnd = random.Random(61)
    im = new(); d = ImageDraw.Draw(im)
    # the fins behind the body: a spiny one and a soft one along the back, the anal fin, the square tail
    d.polygon(sc([(84, 70), (92, 42), (100, 64), (106, 40), (114, 62), (120, 44), (128, 66)]), fill=BD2)
    d.polygon(sc([(128, 66), (140, 50), (170, 56), (184, 78)]), fill=BD2)
    d.polygon(sc([(150, 132), (160, 150), (176, 146), (178, 126)]), fill=BD2)
    d.polygon(sc([(184, 92), (212, 70), (216, 104), (212, 140), (184, 116)]), fill=BD2)
    for x in (92, 106, 120):
        d.line(sc([(x, 66), (x, 46)]), fill=OL, width=int(0.8 * S))
    # the deep high-backed body
    spine = spline([(26, 104), (60, 98), (110, 96), (160, 100), (192, 104)], 10)
    top, bot = tubei(spine, [30, 66, 72, 50, 24])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=BD)
    shade(im, mask_of(blob(110, 72, 90, 16)), BD2[:3] + (220,), 8)
    shade(im, mask_of(blob(100, 126, 70, 10)), BDL[:3] + (200,), 7)
    mottle(im, body, rnd, 40, [(110, 100, 86, 110), (190, 170, 130, 90)], 2, 5)
    # its four broad black bars, the drum's own
    bars = new(); bd = ImageDraw.Draw(bars)
    for k, x in enumerate((58, 92, 126, 160)):
        bd.polygon(sc([(x - 8, 50), (x + 8, 50), (x + 6, 150), (x - 10, 150)]), fill=BAR)
    bars = bars.filter(ImageFilter.GaussianBlur(1.5 * S))
    bars.putalpha(ImageChops.multiply(bars.split()[3], mask_of(body)))
    im.alpha_composite(bars)
    d = ImageDraw.Draw(im)
    # the scales: rows of little arcs
    for row in range(5):
        for k in range(12):
            x = 52 + k * 11 + (row % 2) * 5
            y = 84 + row * 9
            d.arc(sc([(x - 5, y - 4), (x + 5, y + 4)]), 200, 340, fill=(40, 36, 32, 110), width=int(0.7 * S))
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    # the gill cover, the pectoral fin, the pelvic fin
    d.arc(sc([(36, 78), (66, 128)]), 290, 70, fill=OL, width=int(1.1 * S))
    d.polygon(sc([(70, 106), (98, 96), (100, 112)]), fill=BD2, outline=OL)
    d.polygon(sc([(64, 128), (76, 148), (84, 128)]), fill=BD2, outline=OL)
    # the mouth, low, and the beard of barbels under the chin
    d.line(sc([(26, 112), (40, 114)]), fill=OL, width=int(1.2 * S))
    for k in range(9):
        x = 28 + k * 3.2
        feeler(d, [(x, 118 + k * 0.5), (x - 1 + rnd.uniform(-1, 1), 124 + k * 0.4), (x - 2, 129 + rnd.uniform(0, 2))], BDB, 0.9)
    eye(d, 40, 94, 5.5, iris=(30, 24, 18, 255))
    return outlined(im, 1.3)


def drum_top():
    rnd = random.Random(62)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(112, 186), (88, 214), (112, 204), (136, 214)]), fill=BD2)
    spine = spline([(112, 28), (112, 70), (112, 120), (112, 170), (112, 192)], 10)
    top, bot = tubei(spine, [18, 40, 42, 24, 12])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=BD)
    shade(im, mask_of(blob(112, 110, 6, 80)), BD2[:3] + (230,), 4)
    mottle(im, body, rnd, 30, [(110, 100, 86, 110), (190, 170, 130, 90)], 2, 4)
    bars = new(); bd = ImageDraw.Draw(bars)
    for y in (64, 98, 132, 164):
        bd.rectangle(sc([(80, y - 8), (144, y + 8)]), fill=BAR)
    bars = bars.filter(ImageFilter.GaussianBlur(1.5 * S))
    bars.putalpha(ImageChops.multiply(bars.split()[3], mask_of(body)))
    im.alpha_composite(bars)
    d = ImageDraw.Draw(im)
    for k in range(6):
        y = 62 + k * 12
        d.line(sc([(112, y - 6), (112, y + 2)]), fill=OL, width=int(0.9 * S))
    for s in (1, -1):
        d.polygon(sc([(112 + s * 18, 72), (112 + s * 38, 92), (112 + s * 20, 90)]), fill=BD2, outline=OL)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    eye(d, 103, 40, 3.8, iris=(30, 24, 18, 255)); eye(d, 121, 40, 3.8, iris=(30, 24, 18, 255))
    for k in range(6):
        x = 104 + k * 3.2
        feeler(d, [(x, 28), (x + rnd.uniform(-1, 1), 22), (x + rnd.uniform(-2, 2), 17)], BDB, 0.8)
    return outlined(im, 1.3)


# ---------------------------------------------------------------- the wreckfish
WF, WF2, WFL, WFM = (112, 104, 92, 255), (64, 58, 52, 255), (176, 166, 146, 255), (148, 120, 84, 255)


def wreck_side():
    rnd = random.Random(63)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(72, 80), (78, 52), (88, 76), (94, 50), (104, 74), (110, 50), (120, 74), (126, 52), (134, 78)]), fill=WF2)
    d.polygon(sc([(134, 78), (150, 62), (174, 70), (182, 90)]), fill=WF2)
    d.polygon(sc([(146, 128), (156, 148), (176, 140), (178, 120)]), fill=WF2)
    d.polygon(sc(spline([(182, 96), (206, 76), (220, 106), (206, 136), (182, 116)], 8)), fill=WF2)
    spine = spline([(22, 108), (60, 102), (110, 100), (160, 104), (190, 106)], 10)
    top, bot = tubei(spine, [34, 56, 58, 40, 20])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=WF)
    shade(im, mask_of(blob(110, 82, 90, 12)), WF2[:3] + (200,), 7)
    shade(im, mask_of(blob(100, 126, 70, 8)), WFL[:3] + (190,), 6)
    mottle(im, body, rnd, 70, [(70, 62, 54, 150), (150, 120, 80, 120), (190, 176, 150, 90)], 2, 6)
    d = ImageDraw.Draw(im)
    # a line of rust and barnacles along the back: it lives in the wrecks
    for k in range(7):
        x, y = 70 + k * 14 + rnd.uniform(-3, 3), 80 + rnd.uniform(-2, 2)
        d.ellipse(sc([(x - 2, y - 1.6), (x + 2, y + 1.6)]), fill=(214, 206, 190, 255), outline=OL)
        d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=OL)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    d.arc(sc([(40, 84), (74, 130)]), 290, 70, fill=OL, width=int(1.1 * S))
    d.polygon(sc([(74, 108), (100, 98), (102, 116)]), fill=WF2, outline=OL)
    # the great underslung jaw, a little open, and the bony ridge over the eye
    d.polygon(sc([(22, 108), (8, 116), (12, 122), (44, 124)]), fill=WF, outline=OL)
    d.line(sc([(10, 118), (40, 118)]), fill=OL, width=int(1.0 * S))
    d.polygon(sc([(30, 90), (44, 86), (52, 92), (40, 92)]), fill=WF2, outline=OL)
    eye(d, 40, 98, 5.0, iris=(70, 50, 20, 255))
    return outlined(im, 1.3)


def wreck_top():
    rnd = random.Random(64)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(112, 186), (88, 206), (112, 216), (136, 206), (112, 186)], 8)), fill=WF2)
    spine = spline([(112, 22), (112, 70), (112, 120), (112, 170), (112, 192)], 10)
    top, bot = tubei(spine, [28, 40, 38, 22, 12])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=WF)
    shade(im, mask_of(blob(112, 110, 6, 80)), WF2[:3] + (220,), 4)
    mottle(im, body, rnd, 50, [(70, 62, 54, 150), (150, 120, 80, 120)], 2, 5)
    d = ImageDraw.Draw(im)
    for k in range(7):
        y = 58 + k * 12
        d.line(sc([(112, y - 6), (112, y + 2)]), fill=OL, width=int(0.9 * S))
    for s in (1, -1):
        d.polygon(sc([(112 + s * 18, 70), (112 + s * 36, 88), (112 + s * 18, 86)]), fill=WF2, outline=OL)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    for s in (1, -1):
        d.polygon(sc([(112 + s * 4, 36), (112 + s * 14, 32), (112 + s * 14, 42)]), fill=WF2, outline=OL)
    eye(d, 100, 40, 3.6, iris=(70, 50, 20, 255)); eye(d, 124, 40, 3.6, iris=(70, 50, 20, 255))
    return outlined(im, 1.3)


# ---------------------------------------------------------------- the cock-eyed squid
CE, CE2, CEL = (206, 54, 66, 255), (140, 24, 40, 255), (240, 120, 120, 255)
BIGEYE = (246, 214, 70, 255)


def lights(im, pts, rnd, n, r=1.6):
    m = new(); md = ImageDraw.Draw(m)
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    mk = mask_of(pts)
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 230, 240, 255), outline=(120, 10, 30, 255))
    m.putalpha(ImageChops.multiply(m.split()[3], mk))
    im.alpha_composite(m)


def cockeye_side():
    rnd = random.Random(65)
    im = new(); d = ImageDraw.Draw(im)
    # the arms, trailing to the left, then the mantle to the right with its fins
    for k in range(6):
        y0 = 98 + k * 4
        pts = spline([(76, y0), (52, y0 + (k - 2.5) * 4 + 4), (30, y0 + (k - 2.5) * 7 + 8), (12, y0 + (k - 2.5) * 9 + 14)], 8)
        top, bot = tubei(pts, [7, 5, 3, 1.4])
        d.polygon(sc(top + bot[::-1]), fill=CE2 if k % 2 else CE, outline=OL)
    spine = spline([(78, 106), (120, 104), (170, 100), (200, 96)], 10)
    top, bot = tubei(spine, [38, 42, 30, 10])
    mantle = top + bot[::-1]
    d.polygon(sc([(176, 96), (200, 70), (210, 96), (198, 120)]), fill=CE2, outline=OL)
    d.polygon(sc(mantle), fill=CE)
    shade(im, mask_of(blob(140, 90, 60, 8)), CE2[:3] + (200,), 6)
    shade(im, mask_of(blob(130, 116, 50, 6)), CEL[:3] + (180,), 5)
    lights(im, mantle, rnd, 46)
    d = ImageDraw.Draw(im)
    d.polygon(sc(mantle), outline=OL, width=int(1.1 * S))
    # the head: one huge bulging yellow eye looking up, and below it on the far side a small dark one
    d.ellipse(sc([(66, 86), (96, 124)]), fill=CE, outline=OL)
    lights(im, blob(81, 105, 15, 19), rnd, 10, 1.3)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(64, 72), (94, 102)]), fill=OL)
    d.ellipse(sc([(66, 74), (92, 100)]), fill=BIGEYE)
    d.ellipse(sc([(72, 80), (86, 94)]), fill=(30, 20, 10, 255))
    d.ellipse(sc([(70, 77), (77, 84)]), fill=(255, 255, 255, 240))
    eye(d, 76, 116, 2.6, iris=(20, 14, 20, 255))
    return outlined(im, 1.3)


def cockeye_top():
    rnd = random.Random(66)
    im = new(); d = ImageDraw.Draw(im)
    for k in range(8):
        a = math.pi / 2 + (k - 3.5) * 0.16
        pts = spline([(112, 80), (112 + math.cos(a) * -12 * (k - 3.5) / 3.5, 60), (112 + (k - 3.5) * 6, 30), (112 + (k - 3.5) * 9, 8)], 8)
        top, bot = tubei(pts, [8, 5, 3, 1.4])
        d.polygon(sc(top + bot[::-1]), fill=CE2 if k % 2 else CE, outline=OL)
    d.polygon(sc([(112, 170), (88, 196), (112, 210), (136, 196)]), fill=CE2, outline=OL)
    spine = spline([(112, 84), (112, 120), (112, 170), (112, 200)], 10)
    top, bot = tubei(spine, [42, 40, 26, 8])
    mantle = top + bot[::-1]
    d.polygon(sc(mantle), fill=CE)
    shade(im, mask_of(blob(112, 140, 6, 60)), CE2[:3] + (200,), 5)
    lights(im, mantle, rnd, 46)
    d = ImageDraw.Draw(im)
    d.polygon(sc(mantle), outline=OL, width=int(1.1 * S))
    d.ellipse(sc([(94, 72), (130, 100)]), fill=CE, outline=OL)
    # the big eye on its left side, the small one on its right
    d.ellipse(sc([(82, 70), (106, 96)]), fill=OL)
    d.ellipse(sc([(84, 72), (104, 94)]), fill=BIGEYE)
    d.ellipse(sc([(89, 77), (99, 89)]), fill=(30, 20, 10, 255))
    d.ellipse(sc([(87, 75), (92, 80)]), fill=(255, 255, 255, 240))
    eye(d, 126, 84, 2.6, iris=(20, 14, 20, 255))
    return outlined(im, 1.3)


# ---------------------------------------------------------------- the pea crab
PC, PC2, PCL = (236, 186, 176, 230), (200, 140, 136, 255), (252, 226, 220, 255)
PEARL, PEARL2 = (244, 240, 232, 255), (200, 196, 212, 255)


def pea(top_view):
    rnd = random.Random(67 + top_view)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    # the legs, short and folded, four a side, under the shell
    for s in (1, -1):
        for k in range(4):
            a = (0.5 + k * 0.42) * (1 if s > 0 else -1)
            x0, y0 = cx + s * 40, cy - 10 + k * 14
            x1, y1 = x0 + s * 26, y0 + 8 + k * 3
            x2, y2 = x1 + s * 4, y1 + 18
            feeler(d, [(x0, y0), (x1, y1), (x2, y2)], PC2, 5)
    # the round soft shell, half see-through: the insides show as a darker heart
    shell = blob(cx, cy, 56, 50 if top_view else 44)
    d.polygon(sc(shell), fill=PC)
    shade(im, mask_of(blob(cx + 6, cy + 8, 30, 22)), (176, 96, 110, 150), 8)
    shade(im, mask_of(blob(cx - 18, cy - 20, 22, 14)), PCL[:3] + (230,), 6)
    d = ImageDraw.Draw(im)
    d.polygon(sc(shell), outline=OL, width=int(1.1 * S))
    d.arc(sc([(cx - 30, cy - 30), (cx + 30, cy + 10)]), 200, 340, fill=(170, 110, 110, 160), width=int(0.8 * S))
    # the claws in front, held together, with a seed pearl between them
    for sd in (1, -1):
        bx, by = cx + sd * 16, cy - 54
        d.polygon(sc([(cx + sd * 26, cy - 34), (bx + sd * 10, by + 2), (bx + sd * 2, by + 8)]), fill=PC2, outline=OL)       # the arm
        d.ellipse(sc([(bx - 10, by - 10), (bx + 10, by + 8)]), fill=PC2, outline=OL)                                        # the palm
        # the two fingers, curving in round the pearl
        d.polygon(sc(spline([(bx - sd * 2, by - 8), (bx - sd * 6, by - 22), (bx - sd * 14, by - 28), (bx - sd * 10, by - 18), (bx - sd * 6, by - 8)], 6)), fill=PC2, outline=OL)
        d.polygon(sc(spline([(bx + sd * 6, by - 6), (bx + sd * 4, by - 20), (bx - sd * 2, by - 30), (bx + sd * 0, by - 18), (bx + sd * 0, by - 6)], 6)), fill=PCL, outline=OL)
    px, py = cx, cy - 80
    d.ellipse(sc([(px - 9, py - 9), (px + 9, py + 9)]), fill=PEARL, outline=OL)
    shade(im, mask_of(blob(px + 3, py + 3, 6, 6)), PEARL2[:3] + (200,), 2)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(px - 5, py - 6), (px - 1, py - 2)]), fill=(255, 255, 255, 255))
    # the little eyes on short stalks
    for s in (1, -1):
        d.line(sc([(cx + s * 8, cy - 44), (cx + s * 10, cy - 54)]), fill=OL, width=int(2 * S))
        d.ellipse(sc([(cx + s * 10 - 3, cy - 58), (cx + s * 10 + 3, cy - 52)]), fill=(20, 16, 20, 255))
    return outlined(im, 1.2)


save_all('Fish_Pit_BlackDrum', drum_side(), drum_top(), flip=True)
save_all('Fish_Pit_Wreckfish', wreck_side(), wreck_top(), flip=True)
save_all('Fish_Pit_Cockeye', cockeye_side(), cockeye_top(), flip=True)
save_all('Fish_Pit_PeaCrab', pea(0), pea(1))
print('ok')
