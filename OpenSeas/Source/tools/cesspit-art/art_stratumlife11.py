# The stratum's new life, XI (13 Dec): four new creatures of the ninth layer.
#   Fish_Pit_Archerfish       a deep-bodied archerfish, silver, wedges of black down from its back, a flat brow with the
#                             eye set high, the mouth tipped up and a jet of water arcing out of it in beads
#   Fish_Pit_HarlequinShrimp  a harlequin shrimp: porcelain white, spotted blue with pink rims, its two great flat claws
#                             held up in front like painted fans, leafy feelers, little striped legs
#   Fish_Pit_BalloonPuffer    a puffer blown up round as a balloon: tawny with brown spots above and white below, spines
#                             standing out all over, two little fins whirring, big surprised eyes, a beak of a mouth
#   Fish_Pit_CandyCrab        a candy crab from above: a small spiny crab pink and white and dotted all over like a
#                             sugared almond, a frill of soft-coral polyps stuck on its back
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife11.py "<mod>/Textures/OpenSeas"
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


# ---------------------------------------------------------------- the archerfish
SIL, SILD, SILL, BAR = (196, 204, 200, 255), (130, 140, 140, 255), (236, 242, 238, 255), (28, 30, 32, 255)


def archer():
    rnd = random.Random(4310)
    im = new(); d = ImageDraw.Draw(im)
    # the body: deep, a straight flat back from the snout, a round belly, the tail stalk short
    body = spline([(186, 92), (160, 78), (120, 70), (80, 76), (52, 94), (40, 110), (52, 126), (84, 146), (130, 150), (166, 136), (190, 108), (186, 92)], 10)
    # the fins: dorsal and anal set far back, the tail a fan
    d.polygon(sc(spline([(94, 74), (78, 58), (60, 66), (52, 86)], 6) + [(70, 84)]), fill=(150, 156, 120, 255))
    d.polygon(sc(spline([(96, 146), (78, 164), (58, 154), (52, 128)], 6) + [(70, 134)]), fill=(150, 156, 120, 255))
    d.polygon(sc([(48, 102), (14, 80), (8, 112), (14, 140), (48, 120)]), fill=(150, 156, 120, 255))
    for k in range(6): d.line(sc([(46, 110), (12, 84 + k * 11)]), fill=(100, 104, 80, 255), width=max(1, int(0.8 * S)))
    d.polygon(sc(body), fill=SIL)
    shade(im, mask_of(poly([(x, y) for x, y in body if y > 118], [])) if False else mask_of(blob(110, 140, 70, 14)), (230, 236, 232, 200), 4)
    shade(im, mask_of(blob(110, 80, 70, 10)), (150, 160, 150, 160), 4)
    # the black wedges down from the back
    m = new(); md = ImageDraw.Draw(m)
    for k, (x, w, depth) in enumerate([(160, 9, 26), (128, 11, 34), (98, 11, 40), (70, 10, 34), (50, 8, 22)]):
        md.polygon(sc([(x - w, 60), (x + w, 60), (x + w * 0.3, 60 + depth + 18), (x - w * 0.3, 60 + depth + 18)]), fill=BAR)
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body))); im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    for k in range(40):                                                         # scale glints
        x, y = rnd.uniform(60, 180), rnd.uniform(96, 140)
        if mask_of(body).getpixel((int(x * S), int(y * S))): d.ellipse(sc([(x - 0.7, y - 0.7), (x + 0.7, y + 0.7)]), fill=SILL)
    d.line(sc(spline([(168, 110), (176, 118), (170, 130)], 4)), fill=SILD, width=int(1.0 * S))     # the gill cover
    d.polygon(sc([(140, 120), (128, 132), (148, 128)]), fill=(214, 214, 190, 255))                 # the pectoral
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 176, 88, 6.4, iris=(210, 180, 60, 255))
    od.ellipse(sc([(174.2, 86.2), (177.8, 89.8)]), fill=(10, 10, 10, 255))
    od.line(sc([(190, 94), (200, 86)]), fill=OL, width=int(1.6 * S))                              # the upturned mouth
    # the jet: an arc of water out of the mouth, breaking into beads
    jet = new(); jd = ImageDraw.Draw(jet)
    arc = [(200 + t * 1.1, 86 - t * 5.2 + t * t * 0.16) for t in range(0, 16)]
    for k in range(len(arc) - 1):
        jd.line(sc([arc[k], arc[k + 1]]), fill=(200, 230, 255, 200 - k * 8), width=max(1, int((3.4 - k * 0.15) * S)))
    for k in range(9):
        x, y = arc[-1][0] + rnd.uniform(-4, 6), arc[-1][1] + rnd.uniform(-6, 10); r = rnd.uniform(0.8, 1.8)
        jd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(220, 240, 255, 220))
    out.alpha_composite(jet)
    return out


# ---------------------------------------------------------------- the harlequin shrimp
WHT, BLU, PNK = (244, 240, 232, 255), (60, 90, 190, 255), (236, 110, 160, 255)


def spots(d, rnd, mask, n, rmin, rmax, box):
    for _ in range(n):
        x, y = rnd.uniform(box[0], box[2]), rnd.uniform(box[1], box[3])
        if not mask.getpixel((int(x * S), int(y * S))): continue
        r = rnd.uniform(rmin, rmax)
        d.ellipse(sc([(x - r - 0.8, y - r - 0.8), (x + r + 0.8, y + r + 0.8)]), fill=PNK)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=BLU)


def harlequin():
    rnd = random.Random(4311)
    im = new(); d = ImageDraw.Draw(im)
    # the body, side on, arched, head to the right, tail fan at the left
    spine = spline([(30, 128), (56, 118), (92, 110), (126, 112), (150, 120)], 8)
    top, bot = tubei(spine, [12, 22, 30, 28, 22])
    body = poly(top, bot)
    d.polygon(sc([(30, 128), (8, 112), (6, 132), (12, 146)]), fill=WHT)              # the tail fan
    # little striped legs under it
    for k in range(5):
        x = 70 + k * 14
        d.line(sc([(x, 124), (x - 4, 146)]), fill=WHT, width=int(2.2 * S))
        d.line(sc([(x - 2, 136), (x - 3, 140)]), fill=BLU, width=int(2.2 * S))
    d.polygon(sc(body), fill=WHT)
    for k in range(4):                                                               # the segments of the tail
        x0, y0 = spine[k * 6 + 2]
        d.line(sc([(x0, y0 - 12), (x0 + 3, y0 + 10)]), fill=(200, 196, 190, 255), width=max(1, int(0.8 * S)))
    spots(d, rnd, mask_of(body), 22, 2.0, 3.6, (30, 90, 156, 146))
    # the leafy feelers
    for s, (dx, dy) in enumerate([(-8, -44), (4, -40)]):
        pts = spline([(150, 108), (160 + dx * 0.3, 100 + dy * 0.4), (150 + dx, 104 + dy)], 6)
        d.line(sc(pts), fill=WHT, width=int(1.4 * S))
        x, y = pts[-1]
        leaf = blob(x, y, 7, 3.6)
        d.polygon(sc(leaf), fill=(250, 236, 220, 255))
        d.ellipse(sc([(x - 2, y - 1.4), (x + 2, y + 1.4)]), fill=PNK)
    # the great flat fan claws, held up before it
    for k, (cx, cy, rx, ry, tilt) in enumerate([(178, 82, 22, 11, -0.5), (186, 130, 20, 10, 0.3)]):
        arm = [(150, 116), (164, cy + 10)]
        d.line(sc(arm), fill=WHT, width=int(4 * S))
        fan = [(cx + (x - cx) * math.cos(tilt) - (y - cy) * math.sin(tilt), cy + (x - cx) * math.sin(tilt) + (y - cy) * math.cos(tilt)) for x, y in blob(cx, cy, rx, ry, wob=lambda a: 1.0 + 0.025 * math.cos(9 * a))]
        d.polygon(sc(fan), fill=WHT)
        spots(d, rnd, mask_of(fan), 14, 1.6, 2.8, (cx - rx, cy - rx, cx + rx, cy + rx))
        d.line(sc(fan + [fan[0]]), fill=(214, 200, 190, 255), width=max(1, int(0.8 * S)))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for ex, ey in ((154, 104), (160, 108)):                                          # the eyes on stalks
        od.line(sc([(148, 112), (ex, ey)]), fill=WHT, width=int(2 * S))
        eye(od, ex, ey, 2.4, iris=(20, 20, 40, 255))
    return out


# ---------------------------------------------------------------- the balloon puffer
TAW, TAWD, BLY = (206, 170, 96, 255), (120, 90, 50, 255), (246, 242, 228, 255)


def puffer():
    rnd = random.Random(4312)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, R = 108, 112, 70
    # the spines first, standing out all round
    for k in range(64):
        a = 2 * math.pi * k / 64 + rnd.uniform(-0.03, 0.03)
        r0, r1 = R - 4, R + rnd.uniform(9, 14)
        d.line(sc([(cx + math.cos(a) * r0, cy + math.sin(a) * r0), (cx + math.cos(a) * r1, cy + math.sin(a) * r1)]), fill=TAWD if math.sin(a) < 0.2 else (200, 196, 180, 255), width=int(1.6 * S))
    # the little tail and the whirring fins
    d.polygon(sc([(cx - R + 4, cy - 6), (cx - R - 20, cy - 18), (cx - R - 18, cy + 18), (cx - R + 4, cy + 6)]), fill=TAW)
    ball = blob(cx, cy, R, R)
    d.polygon(sc(ball), fill=TAW)
    shade(im, mask_of(blob(cx, cy + 40, R, 34)), BLY[:3] + (255,), 6)           # the white belly
    shade(im, mask_of(blob(cx - 18, cy - 30, 30, 20)), (250, 230, 170, 150), 8)   # light on top
    m = new(); md = ImageDraw.Draw(m)
    for _ in range(36):                                                          # the brown spots on the back
        a = rnd.uniform(math.pi * 1.05, math.pi * 1.95); r = rnd.uniform(10, R - 6)
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.9
        rr = rnd.uniform(2.4, 4.6)
        md.ellipse(sc([(x - rr, y - rr), (x + rr, y + rr)]), fill=TAWD[:3] + (200,))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(ball))); im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):                                                            # the fins, a blur of whirring
        fx, fy = cx + 30, cy + s * 4
        for k in range(5):
            d.polygon(sc([(fx, fy), (fx + 10 + k, fy + s * (14 - k * 2)), (fx + 4 + k, fy + s * (16 - k * 2))]), fill=(240, 220, 160, 60 + k * 30))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, cx + 44, cy - 20, 9, iris=(60, 140, 90, 255))
    od.ellipse(sc([(cx + 42, cy - 22), (cx + 47, cy - 17)]), fill=(10, 10, 10, 255))
    od.ellipse(sc([(cx + 64, cy + 6), (cx + 74, cy + 14)]), fill=(240, 232, 210, 255), outline=OL, width=int(1.2 * S))   # the beak
    od.line(sc([(cx + 64, cy + 10), (cx + 74, cy + 10)]), fill=OL, width=int(1.0 * S))
    return out


# ---------------------------------------------------------------- the candy crab
CPK, CPKD, CWH = (240, 150, 176, 255), (170, 80, 110, 255), (252, 244, 244, 255)


def candy():
    rnd = random.Random(4313)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 120
    for s in (-1, 1):
        for k in range(4):
            base = (cx + s * 26, cy - 4 + k * 10)
            knee = (base[0] + s * 26, base[1] - 8 + k * 7)
            foot = (knee[0] + s * 16, knee[1] + 14 + k * 3)
            for (p, q, w) in ((base, knee, 6), (knee, foot, 4.4)):
                d.line(sc([p, q]), fill=CPKD, width=int(w * S)); d.line(sc([p, q]), fill=CPK, width=int((w - 2) * S))
            for t in (0.4, 0.7):                                                # white bands on the legs
                x, y = knee[0] + (foot[0] - knee[0]) * t, knee[1] + (foot[1] - knee[1]) * t
                d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=CWH)
    for s in (-1, 1):
        arm = [(cx + s * 16, cy - 26), (cx + s * 30, cy - 46), (cx + s * 24, cy - 62)]
        for p, q in zip(arm, arm[1:]):
            d.line(sc([p, q]), fill=CPKD, width=int(8 * S)); d.line(sc([p, q]), fill=CPK, width=int(5.4 * S))
        hand = blob(cx + s * 22, cy - 70, 8, 10)
        d.polygon(sc(hand), fill=CPK, outline=CPKD)
        d.polygon(sc([(cx + s * 17, cy - 78), (cx + s * 16, cy - 90), (cx + s * 22, cy - 80)]), fill=CWH, outline=CPKD)
        d.polygon(sc([(cx + s * 25, cy - 78), (cx + s * 29, cy - 90), (cx + s * 29, cy - 78)]), fill=CWH, outline=CPKD)
    shell = spline([(cx, cy - 38), (cx + 26, cy - 30), (cx + 36, cy - 4), (cx + 30, cy + 22), (cx, cy + 34), (cx - 30, cy + 22), (cx - 36, cy - 4), (cx - 26, cy - 30), (cx, cy - 38)], 10)
    d.polygon(sc(shell), fill=CPK)
    shade(im, mask_of(blob(cx - 6, cy - 12, 20, 16)), (255, 200, 214, 170), 5)
    d = ImageDraw.Draw(im)
    m = mask_of(shell)
    for _ in range(60):                                                          # the sugar dots
        x, y = cx + rnd.uniform(-34, 34), cy + rnd.uniform(-36, 32)
        if not m.getpixel((int(x * S), int(y * S))): continue
        r = rnd.uniform(1.2, 2.6)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=CWH)
    # the soft-coral polyps it has stuck on its back: little pink-and-white flowers
    for _ in range(9):
        x, y = cx + rnd.uniform(-18, 18), cy + rnd.uniform(-10, 22)
        for k in range(8):
            a = 2 * math.pi * k / 8
            d.line(sc([(x, y), (x + math.cos(a) * 4, y + math.sin(a) * 4)]), fill=(255, 220, 230, 255), width=max(1, int(0.9 * S)))
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=CPKD)
    for s in (-1, 1):
        d.line(sc([(cx + s * 6, cy - 36), (cx + s * 8, cy - 44)]), fill=CPKD, width=int(2 * S))
        eye(d, cx + s * 8, cy - 45, 2.4, iris=(30, 10, 20, 255))
    return outlined(im)


e = archer(); save_all('Fish_Pit_Archerfish', e, rot90(e))
e = harlequin(); save_all('Fish_Pit_HarlequinShrimp', e, rot90(e))
e = puffer(); save_all('Fish_Pit_BalloonPuffer', e, rot90(e))
k = candy(); save_all('Fish_Pit_CandyCrab', rot90(rot90(rot90(k))), k)
print('ok')
