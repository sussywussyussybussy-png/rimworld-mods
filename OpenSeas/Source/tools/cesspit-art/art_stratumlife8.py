# The stratum's new life, VIII (13 Dec): four new creatures of the ninth layer.
#   Fish_Pit_CanalCrayfish    a signal crayfish: blue-grey, the big claws red underneath with a white spot at the hinge
#   Fish_Pit_Milkfish         a milkfish: long, silver, small-mouthed, a deep forked tail, a pale yellow sheen on the fins
#   Fish_Pit_OperatorOctopus  a small brown octopus with a telephone cord (a jack on the end) held in two of its arms
#   Fish_Pit_DivingBeetle     a great diving beetle: oval, black-green with a yellow rim, oar-like hairy hind legs, a
#                             silver bubble under the tip of its wing-cases
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife8.py "<mod>/Textures/OpenSeas"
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


# ---------------------------------------------------------------- the crayfish
CR, CRD, CRL, CLR = (92, 110, 130, 255), (56, 68, 84, 255), (140, 158, 176, 255), (190, 60, 50, 255)


def chela(d, base, a, L, under):
    # an arm out from the body and a big oval claw at the end of it, two fingers, the fixed one longer
    ca, sa = math.cos(a), math.sin(a)
    P = lambda u, v: (base[0] + u * ca - v * sa, base[1] + u * sa + v * ca)
    arm = tubei(spline([P(0, 0), P(L * 0.2, 2), P(L * 0.4, 0)], 6), [7, 6, 6])
    d.polygon(sc(poly(*arm)), fill=CR)
    hand = spline([P(L * 0.34, -7), P(L * 0.58, -11), P(L * 0.8, -8), P(L * 1.04, -1.5), P(L * 0.8, 1), P(L * 0.6, 9), P(L * 0.34, 7)], 8)
    d.polygon(sc(hand), fill=CR)
    finger = spline([P(L * 0.72, 2), P(L * 0.86, 6), P(L * 1.0, 5), P(L * 0.8, 10), P(L * 0.58, 9)], 6)
    d.polygon(sc(finger), fill=CLR if under else CR)
    if under: d.polygon(sc(spline([P(L * 0.4, 3), P(L * 0.62, 6.5), P(L * 0.4, 6)], 4)), fill=CLR)
    hx, hy = P(L * 0.72, 1.5)
    d.ellipse(sc([(hx - 1.8, hy - 1.8), (hx + 1.8, hy + 1.8)]), fill=(236, 236, 230, 255))
    for k in range(5):                                                         # the bumps along the claw
        x, y = P(L * (0.42 + k * 0.1), -5.5)
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=CRL)


def cray(top_view):
    im = new(); d = ImageDraw.Draw(im)
    rnd = random.Random(4221)
    cx, cy = 120, 112
    W = 1.3 if top_view else 1.0
    # the legs
    for s in ((-1, 1) if top_view else (1,)):
        for k in range(4):
            x0 = cx - 18 + k * 7
            d.line(sc([(x0, cy + s * 8 * W), (x0 - 2, cy + s * 20 * W), (x0 + 3, cy + s * 27 * W)]), fill=CRD, width=int(1.8 * S))
    # the tail: six segments tapering back to the fan, curving a little down in the side view
    dz = 0 if top_view else 1
    sp = [(cx + 4 + k * 10, cy + dz * k * k * 0.35) for k in range(7)]
    fx, fy = cx + 64, cy + dz * 13
    d.polygon(sc([(fx - 4, fy - 4 * W), (fx + 14, fy - 13 * W), (fx + 18, fy), (fx + 14, fy + 13 * W), (fx - 4, fy + 4 * W)]), fill=CRL)
    for k in (-8, 0, 8): d.line(sc([(fx, fy), (fx + 14, fy + k * W)]), fill=CRD, width=max(1, int(0.7 * S)))
    seg_body(d, sp[::-1], [w * W for w in np.linspace(13, 22, len(sp))], [CR, CRD])
    # the carapace
    car = blob(cx - 18, cy, 26, 12 * W)
    d.polygon(sc(car), fill=CR)
    shade(im, mask_of(poly(car[:len(car) // 2], [(x, y + 4) for x, y in car[:len(car) // 2]])), CRL[:3] + (140,), 1.5)
    d = ImageDraw.Draw(im)
    d.arc(sc([(cx - 30, cy - 10 * W), (cx - 8, cy + 10 * W)]), 300, 60, fill=CRD, width=int(1.0 * S))          # the groove
    d.polygon(sc([(cx - 42, cy - 3), (cx - 54, cy), (cx - 42, cy + 3)]), fill=CRD)                             # the rostrum
    for s in ((-1, 1) if top_view else (-1,)):
        feeler(d, [(cx - 44, cy + s * 3), (cx - 80, cy + s * 26), (cx - 104, cy + s * 18)], CRD, 1.1)
        eye(d, cx - 42, cy + s * 6, 2.2, iris=(20, 20, 20, 255))
    # the claws, held out forward
    for s in ((-1, 1) if top_view else (1,)):
        chela(d, (cx - 34, cy + s * 9 * W), math.pi - s * (0.75 if top_view else 0.25), 64, under=not top_view)
    out = outlined(im)
    return out.rotate(-90, resample=Image.BICUBIC) if top_view else out


# ---------------------------------------------------------------- the milkfish
MS, MSD, MSL, MFIN = (196, 206, 214, 255), (110, 128, 146, 255), (240, 244, 246, 255), (220, 210, 150, 230)


def milk_side():
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(168, 104), (204, 70), (210, 74), (190, 106), (210, 138), (204, 142), (168, 108)], 8)), fill=MFIN)    # the deep fork
    d.polygon(sc(spline([(96, 86), (108, 66), (122, 86)], 6)), fill=MFIN)
    d.polygon(sc(spline([(132, 118), (140, 128), (148, 118)], 6)), fill=MFIN)
    top = spline([(24, 104), (32, 94), (60, 86), (110, 84), (150, 94), (172, 104)], 12)
    bot = spline([(24, 104), (34, 114), (64, 122), (110, 122), (150, 114), (172, 106)], 12)
    body = poly(top, bot)
    d.polygon(sc(body), fill=MS)
    shade(im, mask_of(poly(top, [(x, y + 9) for x, y in top])), MSD[:3] + (200,), 2.0)
    shade(im, mask_of(poly([(x, y - 8) for x, y in bot], bot)), MSL[:3] + (220,), 2.0)
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(46, 100), (100, 100), (166, 104)], 10)), fill=(150, 166, 180, 255), width=int(0.6 * S))
    d.polygon(sc(spline([(60, 108), (74, 122), (80, 110)], 6)), fill=MFIN)
    d.arc(sc([(40, 92), (56, 112)]), 280, 80, fill=MSD, width=int(0.8 * S))                               # the gill cover
    eye(d, 36, 99, 3.6, iris=(30, 30, 40, 255))
    d.line(sc([(24, 104), (29, 105)]), fill=OL, width=max(1, int(0.8 * S)))                                # the little mouth
    return outlined(im)


def milk_top():
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(112, 176), (94, 208), (104, 210), (112, 192), (120, 210), (130, 208), (112, 176)], 8)), fill=MFIN)
    for s in (-1, 1): d.polygon(sc([(112 + s * 12, 70), (112 + s * 30, 86), (112 + s * 13, 88)]), fill=MFIN)
    out_ = spline([(112, 22), (123, 34), (127, 80), (122, 140), (112, 182), (102, 140), (97, 80), (101, 34), (112, 22)], 12)
    d.polygon(sc(out_), fill=MS)
    d.line(sc(spline([(112, 36), (112, 110), (112, 176)], 8)), fill=MSD, width=int(5 * S))
    for s in (-1, 1): eye(d, 112 + s * 8, 34, 3.0, iris=(30, 30, 40, 255))
    return outlined(im)


# ---------------------------------------------------------------- the operator octopus
OB, OBD, OBL = (150, 92, 60, 255), (100, 58, 36, 255), (196, 140, 100, 255)


def octo(cord_side):
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 84
    rnd = random.Random(4225)
    for k in range(8):                                                        # the arms, curling out and down
        a = math.radians(200 + k * 20 + rnd.uniform(-6, 6))
        pts = [(cx, cy + 10)]
        for j in range(1, 6):
            r = j * 13
            pts.append((cx + math.cos(a) * r * 1.2 + math.sin(j * 0.9 + k) * 4, cy + 18 + abs(math.sin(a)) * r * 0.3 + j * 9))
        top, bot = tubei(spline(pts, 6), [12, 9, 6, 3, 1.5])
        d.polygon(sc(poly(top, bot)), fill=OB if k % 2 else OBD)
        for j in range(2, 5):
            x, y = pts[j]
            d.ellipse(sc([(x - 1.6, y + 1), (x + 1.6, y + 3.6)]), fill=OBL)
    mantle = spline([(cx - 26, cy + 18), (cx - 30, cy - 10), (cx - 14, cy - 40), (cx + 8, cy - 46), (cx + 26, cy - 28), (cx + 28, cy + 4), (cx + 22, cy + 20)], 10)
    d.polygon(sc(mantle), fill=OB)
    mottle(im, mantle, rnd, 50, [(196, 140, 100, 150), (100, 58, 36, 150)], 1.0, 3.0, 0.8)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        eye(d, cx + s * 12, cy + 6, 5.0, iris=(30, 20, 10, 255))
        d.rectangle(sc([(cx + s * 12 - 3.2, cy + 5), (cx + s * 12 + 3.2, cy + 7)]), fill=(20, 14, 10, 255))      # the bar of the pupil
    # the telephone cord: a black coiled flex from out of the picture to a brass jack held in two arms
    jx, jy = (cx + 58, cy + 40) if cord_side else (cx + 46, cy + 58)
    coil = [(jx + 6 + k * 2.2, jy - 14 - k * 4 + 3 * math.sin(k * 1.8)) for k in range(16)]
    d.line(sc(coil), fill=(24, 24, 26, 255), width=int(2.2 * S), joint='curve')
    d.polygon(sc([(jx - 3, jy - 10), (jx + 3, jy - 10), (jx + 3, jy + 2), (jx - 3, jy + 2)]), fill=(30, 30, 30, 255))
    d.polygon(sc([(jx - 1.4, jy + 2), (jx + 1.4, jy + 2), (jx + 1, jy + 12), (jx - 1, jy + 12)]), fill=(214, 176, 80, 255))  # the brass plug
    d.line(sc([(cx + 22, cy + 30), (jx - 2, jy - 6)]), fill=OB, width=int(4 * S))                        # an arm holding it
    out = outlined(im)
    return out


# ---------------------------------------------------------------- the diving beetle
BB, BBL, RIM = (30, 44, 34, 255), (70, 96, 74, 255), (214, 184, 70, 255)


def beetle_top():
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 116
    for s in (-1, 1):                                                         # the oar legs, hairy, and the front legs
        hind = [(cx + s * 22, cy + 20), (cx + s * 48, cy + 34), (cx + s * 70, cy + 52)]
        d.line(sc(hind), fill=(40, 40, 30, 255), width=int(3.6 * S), joint='curve')
        for k in range(8):
            t = 0.35 + k * 0.08
            x = hind[1][0] + (hind[2][0] - hind[1][0]) * (t - 0.35) / 0.6
            y = hind[1][1] + (hind[2][1] - hind[1][1]) * (t - 0.35) / 0.6
            d.line(sc([(x, y), (x + s * 2, y + 5)]), fill=(120, 110, 70, 255), width=max(1, int(0.7 * S)))
        d.line(sc([(cx + s * 20, cy - 6), (cx + s * 38, cy - 2), (cx + s * 48, cy + 10)]), fill=(40, 40, 30, 255), width=int(2.4 * S))
        d.line(sc([(cx + s * 16, cy - 24), (cx + s * 32, cy - 34), (cx + s * 40, cy - 30)]), fill=(40, 40, 30, 255), width=int(2.0 * S))
        feeler(d, [(cx + s * 6, cy - 44), (cx + s * 14, cy - 58), (cx + s * 18, cy - 64)], (40, 40, 30, 255), 1.0)
    body = spline([(cx, cy - 34), (cx + 24, cy - 24), (cx + 30, cy + 6), (cx + 24, cy + 40), (cx, cy + 52), (cx - 24, cy + 40), (cx - 30, cy + 6), (cx - 24, cy - 24), (cx, cy - 34)], 12)
    d.polygon(sc(body), fill=RIM)
    inner = [(cx + (x - cx) * 0.86, cy + 2 + (y - cy) * 0.88) for x, y in body]
    d.polygon(sc(inner), fill=BB)
    d.line(sc([(cx, cy - 24), (cx, cy + 50)]), fill=(14, 20, 16, 255), width=int(1.2 * S))                  # the seam of the wing-cases
    d.line(sc([(cx - 24, cy - 18), (cx + 24, cy - 18)]), fill=(14, 20, 16, 255), width=int(1.0 * S))
    d.ellipse(sc([(cx - 14, cy - 10), (cx - 4, cy + 20)]), fill=BBL[:3] + (160,))
    head = blob(cx, cy - 40, 13, 9)
    d.polygon(sc(head), fill=BB)
    d.arc(sc([(cx - 13, cy - 49), (cx + 13, cy - 31)]), 200, 340, fill=RIM, width=int(1.4 * S))
    for s in (-1, 1): d.ellipse(sc([(cx + s * 9 - 2.6, cy - 45), (cx + s * 9 + 2.6, cy - 40)]), fill=(70, 60, 40, 255))
    out = outlined(im)
    d = ImageDraw.Draw(out)
    d.ellipse(sc([(cx - 7, cy + 48), (cx + 7, cy + 58)]), fill=(220, 232, 240, 200), outline=(140, 160, 180, 255))   # the bubble at the tail
    d.ellipse(sc([(cx - 4, cy + 50), (cx - 1, cy + 52)]), fill=(255, 255, 255, 230))
    return out


def beetle_side():
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    d.line(sc([(cx + 10, cy + 10), (cx + 34, cy + 22), (cx + 64, cy + 20)]), fill=(40, 40, 30, 255), width=int(3.4 * S), joint='curve')
    for k in range(8):
        x = cx + 36 + k * 3.4
        d.line(sc([(x, cy + 21), (x + 1, cy + 27)]), fill=(120, 110, 70, 255), width=max(1, int(0.7 * S)))
    d.line(sc([(cx - 10, cy + 10), (cx - 14, cy + 22), (cx - 4, cy + 26)]), fill=(40, 40, 30, 255), width=int(2.2 * S))
    d.line(sc([(cx - 26, cy + 8), (cx - 34, cy + 18), (cx - 28, cy + 24)]), fill=(40, 40, 30, 255), width=int(2.0 * S))
    shell = spline([(cx - 30, cy + 8), (cx - 26, cy - 8), (cx, cy - 16), (cx + 30, cy - 12), (cx + 50, cy + 2), (cx + 44, cy + 12), (cx, cy + 14), (cx - 30, cy + 8)], 12)
    d.polygon(sc(shell), fill=BB)
    d.line(sc(spline([(cx - 28, cy + 8), (cx, cy + 12), (cx + 46, cy + 8)], 8)), fill=RIM, width=int(2.0 * S))
    d.ellipse(sc([(cx - 6, cy - 12), (cx + 22, cy - 6)]), fill=BBL[:3] + (160,))
    head = blob(cx - 38, cy + 2, 10, 8)
    d.polygon(sc(head), fill=BB)
    d.ellipse(sc([(cx - 44, cy - 2), (cx - 38, cy + 3)]), fill=(70, 60, 40, 255))
    feeler(d, [(cx - 46, cy - 2), (cx - 58, cy - 12), (cx - 64, cy - 14)], (40, 40, 30, 255), 1.0)
    out = outlined(im)
    d = ImageDraw.Draw(out)
    d.ellipse(sc([(cx + 46, cy + 2), (cx + 58, cy + 12)]), fill=(220, 232, 240, 200), outline=(140, 160, 180, 255))
    d.ellipse(sc([(cx + 48, cy + 4), (cx + 51, cy + 6)]), fill=(255, 255, 255, 230))
    return out


save_all('Fish_Pit_CanalCrayfish', cray(False), cray(True), flip=True)
save_all('Fish_Pit_Milkfish', milk_side(), milk_top(), flip=True)
save_all('Fish_Pit_OperatorOctopus', octo(True), octo(False), flip=False)
save_all('Fish_Pit_DivingBeetle', beetle_side(), beetle_top(), flip=True)
print('ok')
