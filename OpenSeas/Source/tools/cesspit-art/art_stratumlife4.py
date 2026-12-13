# The stratum's new life, IV (PitStratumLifeIV.cs): four more creatures for four places of the ninth layer.
#   Fish_Pit_ShantyMidshipman  the drowned boatyard, by day: a plainfin midshipman, a toadfish, broad flat head and
#                              a wide mouth, bronze-olive above and gold below, with rows of little lights down its
#                              belly like the brass buttons of a midshipman's coat; it hums
#   Fish_Pit_RoseShrimp        the salt cathedral, by day: a cloud of brine shrimp, rose-pink, each a long body with
#                              leafy legs beating down it, two stalked black eyes and a forked tail
#   Fish_Pit_WheelOctopus      the drowned pottery, at night: an octopus the colour of wet red clay, streaked white
#                              with slip down its arms, holding a little pot it has thrown
#   Fish_Pit_ShagreenDogfish   the drowned smithy, at night: a small spotted catshark, sandy grey with dark spots,
#                              its skin rough as a file all over, a cat's slit eye
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife4.py "<mod>/Textures/OpenSeas"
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






def body_poly(top, bot):
    return top + bot[::-1]


# ---------------------------------------------------------------- the shanty midshipman
MB, MB2, MG = (104, 96, 58, 255), (84, 76, 46, 255), (214, 178, 92, 255)


def mid_side():
    rnd = random.Random(4061)
    im = new(); d = ImageDraw.Draw(im)
    # head to the left
    spine = [(30, 108), (50, 106), (80, 106), (120, 110), (160, 114), (186, 116)]
    top, bot = tubei(spine, [34, 42, 36, 24, 14, 8])
    # the long dorsal and anal fins, almost the whole back
    d.polygon(sc(smooth([(72, 90), (110, 88), (150, 98), (184, 110), (184, 113), (150, 104), (110, 96), (72, 94)], 5)), fill=(120, 108, 66, 255), outline=OL)
    d.polygon(sc(smooth([(86, 126), (120, 132), (160, 128), (184, 120), (184, 118), (160, 122), (120, 124), (86, 122)], 5)), fill=(150, 130, 76, 255), outline=OL)
    for k in range(14):
        x = 76 + k * 8
        d.line(sc([(x, 94 + k * 0.6), (x + 3, 89 + k * 1.4)]), fill=OL, width=int(0.6 * S))
    # the tail
    d.polygon(sc(smooth([(180, 114), (204, 100), (210, 116), (204, 130), (180, 118)], 5)), fill=(120, 108, 66, 255), outline=OL)
    poly = body_poly(top, bot)
    d.polygon(sc(poly), fill=MB, outline=OL)
    # gold belly
    shade(im, mask_of([(p[0], p[1] + 2) for p in bot] + [(spine[-1][0], spine[-1][1]), (40, 112)]), MG, 3)
    mottle(im, poly, rnd, 40, [(70, 64, 40, 200), (130, 120, 74, 180)], 1.6, 4)
    d = ImageDraw.Draw(im)
    # the pectoral, a big fan behind the head
    d.polygon(sc(smooth([(62, 112), (76, 104), (86, 112), (84, 124), (66, 122)], 5)), fill=(160, 140, 84, 255), outline=OL)
    for k in range(5):
        d.line(sc([(64, 114), (80 + k * 1.2, 106 + k * 4)]), fill=OL, width=int(0.6 * S))
    # the wide mouth and the eye up on top of the head
    d.line(sc(spline([(31, 106), (38, 112), (52, 114)], 6)), fill=OL, width=int(1.2 * S))
    eye(d, 36, 96, 3.4, (30, 26, 16, 255))
    # the rows of lights, brass buttons down its belly and flank
    for row, (y0, n) in enumerate(((120, 18), (112, 14))):
        for k in range(n):
            x = 34 + k * (8.6 if row == 0 else 9.4)
            if x > 176: break
            yy = y0 + (x - 34) * 0.05 * (1 if row == 0 else 0.6) - (4 if x < 50 else 0)
            for j in range(4 if row == 0 else 3):
                xx = x + j * 2.1
                d.ellipse(sc([(xx - 0.8, yy - 0.8), (xx + 0.8, yy + 0.8)]), fill=(255, 226, 130, 255), outline=(120, 90, 30, 255))
    out = outlined(im)
    return out


def mid_top():
    rnd = random.Random(4062)
    im = new(); d = ImageDraw.Draw(im)
    spine = [(112, 24), (112, 46), (112, 80), (112, 130), (112, 180), (112, 200)]
    top, bot = tubei(spine, [42, 52, 40, 26, 14, 8])
    # pectorals, broad fans
    for s in (-1, 1):
        d.polygon(sc(smooth([(112 + s * 18, 62), (112 + s * 42, 70), (112 + s * 44, 86), (112 + s * 20, 84)], 5)), fill=(150, 132, 80, 255), outline=OL)
        for k in range(5): d.line(sc([(112 + s * 20, 72), (112 + s * (36 + k), 68 + k * 4.4)]), fill=OL, width=int(0.6 * S))
    d.polygon(sc(smooth([(112, 196), (98, 216), (112, 212), (126, 216), (112, 196)], 4)), fill=(120, 108, 66, 255), outline=OL)
    poly = body_poly(top, bot)
    d.polygon(sc(poly), fill=MB, outline=OL)
    mottle(im, poly, rnd, 60, [(70, 64, 40, 200), (130, 120, 74, 180)], 1.6, 4.5)
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 84), (112, 194)]), fill=(80, 72, 44, 255), width=int(1.4 * S))      # the dorsal fin, seen edge on
    eye(d, 102, 40, 3.4, (30, 26, 16, 255)); eye(d, 122, 40, 3.4, (30, 26, 16, 255))
    d.line(sc(spline([(94, 28), (112, 31), (130, 28)], 6)), fill=OL, width=int(1.1 * S))
    return outlined(im)


# ---------------------------------------------------------------- the brine shrimp
def one_shrimp(d, x, y, a, L, rnd):
    ca, sa = math.cos(a), math.sin(a)
    P = lambda u, v: (x + ca * u - sa * v, y + sa * u + ca * v)
    body = [P(-L * 0.5, 0), P(-L * 0.2, 0), P(L * 0.1, 0), P(L * 0.45, 0)]
    # leafy legs, a fringe each side down the front half
    for k in range(9):
        u = -L * 0.05 + k * L * 0.05
        for s in (-1, 1):
            d.line(sc([P(u, s * 1.2), P(u - L * 0.04, s * (3.4 + rnd.uniform(-0.4, 0.4)))]), fill=(255, 170, 170, 220), width=int(0.9 * S))
    top, bot = tubei(spine=body, ws=[1.6, 2.6, 3.2, 2.6])
    d.polygon(sc(top + bot[::-1]), fill=(232, 112, 120, 255), outline=(120, 40, 48, 255))
    # the gut down the middle, darker
    d.line(sc([P(-L * 0.45, 0), P(L * 0.35, 0)]), fill=(170, 60, 66, 255), width=int(0.7 * S))
    # forked tail
    for s in (-1, 1):
        d.line(sc([P(-L * 0.5, 0), P(-L * 0.62, s * 1.8)]), fill=(200, 90, 96, 255), width=int(0.8 * S))
    # stalked eyes and the feelers
    for s in (-1, 1):
        d.line(sc([P(L * 0.45, 0), P(L * 0.53, s * 2.2)]), fill=(160, 70, 76, 255), width=int(0.7 * S))
        d.ellipse(sc([(P(L * 0.53, s * 2.2)[0] - 1.1, P(L * 0.53, s * 2.2)[1] - 1.1), (P(L * 0.53, s * 2.2)[0] + 1.1, P(L * 0.53, s * 2.2)[1] + 1.1)]), fill=(20, 14, 14, 255))
        d.line(sc([P(L * 0.45, 0), P(L * 0.6, s * 0.8)]), fill=(240, 150, 150, 220), width=int(0.5 * S))


def brine(seed, tilt):
    rnd = random.Random(seed)
    im = new()
    d = ImageDraw.Draw(im)
    pts = []
    for _ in range(13):
        for _t in range(40):
            x, y = rnd.uniform(46, 178), rnd.uniform(56, 168)
            if ((x - 112) / 66) ** 2 + ((y - 112) / 54) ** 2 > 1: continue
            if all((x - a) ** 2 + (y - b) ** 2 > 26 ** 2 for a, b in pts): pts.append((x, y)); break
    pts.sort(key=lambda p: p[1])
    for x, y in pts:
        one_shrimp(d, x, y, tilt + rnd.uniform(-0.5, 0.5), rnd.uniform(26, 36), rnd)
    out = outlined(im, 1.2)
    # a faint rosy haze where the cloud of them is thickest, under the outline and too faint to count as body
    haze = Image.new('RGBA', im.size, (255, 140, 150, 0)); ImageDraw.Draw(haze).ellipse(sc([(40, 60), (184, 164)]), fill=(255, 140, 150, 34))
    haze = haze.filter(ImageFilter.GaussianBlur(14 * S))
    haze.alpha_composite(out)
    return haze


# ---------------------------------------------------------------- the wheel octopus
CLAY, CLAY2, SLIP = (176, 92, 62, 255), (140, 68, 46, 255), (236, 222, 200, 255)


def arm(d, pts, w0, w1, rnd, slip=True):
    P = spline(pts, 8)
    top, bot = tubei(P, [w0, (w0 + w1) / 2, w1])
    d.polygon(sc(top + bot[::-1]), fill=CLAY, outline=OL)
    # suckers down the under side
    for i in range(2, len(P) - 2, 3):
        x, y = bot[i]
        r = max(0.6, (w0 + (w1 - w0) * i / len(P)) * 0.18)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(236, 190, 160, 255), outline=CLAY2)
    if slip:
        k0 = rnd.randint(1, max(2, len(P) // 3)); k1 = min(len(P) - 2, k0 + rnd.randint(4, 10))
        d.line(sc(P[k0:k1]), fill=SLIP, width=int(max(1, w1 * 0.6) * S), joint='curve')


def pot(d, cx, cy, h):
    w = h * 0.8
    pts = [(cx - w * 0.3, cy - h * 0.5), (cx - w * 0.36, cy - h * 0.42), (cx - w * 0.5, cy - h * 0.05), (cx - w * 0.44, cy + h * 0.35), (cx - w * 0.26, cy + h * 0.5),
           (cx + w * 0.26, cy + h * 0.5), (cx + w * 0.44, cy + h * 0.35), (cx + w * 0.5, cy - h * 0.05), (cx + w * 0.36, cy - h * 0.42), (cx + w * 0.3, cy - h * 0.5)]
    d.polygon(sc(smooth(pts, 4)), fill=(196, 116, 80, 255), outline=OL)
    for k in range(4):
        y = cy - h * 0.25 + k * h * 0.17
        d.line(sc([(cx - w * 0.44, y), (cx + w * 0.44, y)]), fill=(170, 96, 64, 255), width=int(0.6 * S))       # throwing rings
    d.ellipse(sc([(cx - w * 0.3, cy - h * 0.56), (cx + w * 0.3, cy - h * 0.44)]), fill=(90, 46, 30, 255), outline=OL)
    d.line(sc([(cx - w * 0.3, cy - h * 0.2), (cx - w * 0.3, cy + h * 0.3)]), fill=(226, 160, 120, 200), width=int(1 * S))


def octo_side():
    rnd = random.Random(4071)
    im = new(); d = ImageDraw.Draw(im)
    # head to the left: the mantle up behind, the arms down in front cradling the pot
    for k, (tip, mid) in enumerate((((200, 176), (176, 150)), ((180, 196), (160, 166)), ((120, 200), (126, 172)), ((40, 196), (60, 170)))):
        arm(d, [(110 - k * 4, 138), mid, tip, (tip[0] + (8 if k < 2 else -8), tip[1] - 8)], 12, 3, rnd)
    # the mantle
    mant = smooth([(86, 120), (96, 70), (130, 44), (166, 52), (176, 84), (150, 118), (120, 136), (86, 128)], 6)
    d.polygon(sc(mant), fill=CLAY, outline=OL)
    mottle(im, mant, rnd, 40, [(150, 70, 48, 200), (200, 120, 86, 180)], 2, 5)
    shade(im, mask_of(blob(126, 70, 22, 14)), (220, 150, 110, 150), 4)
    d = ImageDraw.Draw(im)
    # slip dried in streaks down the mantle
    for k in range(4):
        x = 110 + k * 12
        d.line(sc(spline([(x, 60 + k * 2), (x - 3, 84), (x - 1, 104 + k * 3)], 5)), fill=SLIP[:3] + (200,), width=int(1.3 * S))
    eye(d, 98, 108, 4, (40, 24, 14, 255))
    d.line(sc([(93, 108), (103, 108)]), fill=(20, 14, 10, 255), width=int(1 * S))
    # near arms, wrapped round the pot
    pot(d, 70, 150, 34)
    arm(d, [(100, 134), (88, 150), (64, 164), (48, 152)], 12, 3, rnd)
    arm(d, [(104, 140), (100, 160), (84, 182), (66, 186)], 11, 3, rnd)
    arm(d, [(96, 128), (76, 128), (56, 134), (50, 146)], 10, 2.5, rnd)
    return outlined(im)


def octo_top():
    rnd = random.Random(4072)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 128
    for k in range(8):
        a = math.radians(-90 + (k - 3.5) * 40 + rnd.uniform(-6, 6))
        L = rnd.uniform(70, 88)
        pts = []
        for j in range(5):
            t = j / 4; aa = a + math.sin(t * 3 + k) * 0.35 * t
            pts.append((cx + math.cos(aa) * (14 + L * t), cy + 12 + math.sin(aa) * (14 + L * t) * -1 if False else cy + 12 - math.sin(-aa) * 0 + math.sin(aa) * (14 + L * t)))
        # curl the tip
        x, y = pts[-1]
        pts.append((x + math.cos(a + 1.6) * 6, y + math.sin(a + 1.6) * 6))
        arm(d, pts, 13, 2.6, rnd)
    pot(d, cx, cy - 36, 30)
    mant = blob(cx, cy + 30, 30, 40)
    d.polygon(sc(mant), fill=CLAY, outline=OL)
    mottle(im, mant, rnd, 50, [(150, 70, 48, 200), (200, 120, 86, 180)], 2, 5)
    shade(im, mask_of(blob(cx - 6, cy + 20, 14, 16)), (220, 150, 110, 140), 4)
    d = ImageDraw.Draw(im)
    for k in range(3):
        d.line(sc(spline([(cx - 12 + k * 12, cy + 8), (cx - 14 + k * 13, cy + 34), (cx - 10 + k * 11, cy + 56)], 5)), fill=SLIP[:3] + (190,), width=int(1.3 * S))
    eye(d, cx - 22, cy + 2, 3.6, (40, 24, 14, 255)); eye(d, cx + 22, cy + 2, 3.6, (40, 24, 14, 255))
    return outlined(im)


# ---------------------------------------------------------------- the shagreen dogfish
SG, SG2, SGB = (150, 140, 118, 255), (110, 102, 86, 255), (214, 204, 182, 255)


def file_texture(im, poly, rnd, n):
    m = new(); md = ImageDraw.Draw(m)
    xs = [p[0] for p in poly]; ys = [p[1] for p in poly]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        md.line(sc([(x, y), (x + 0.8, y + 0.4)]), fill=(rnd.choice([70, 190]),) * 3 + (110,), width=S)
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(poly)))
    im.alpha_composite(m)


def spots(d, poly, rnd, n, box):
    x0, y0, x1, y1 = box
    m = mask_of(poly)
    for _ in range(n * 4):
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1)
        if m.getpixel((int(x * S), int(y * S))) == 0: continue
        r = rnd.uniform(1.2, 2.8)
        d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=(64, 56, 46, 230))
        n -= 1
        if n <= 0: break


def dog_side():
    rnd = random.Random(4081)
    im = new(); d = ImageDraw.Draw(im)
    spine = smooth([(20, 110), (50, 108), (100, 110), (150, 114), (180, 116), (206, 112)], 5)
    top, bot = tubei(spine, [16, 26, 22, 12, 6])
    # fins: two dorsals set far back, pelvic, anal, the long upper lobe of the tail
    d.polygon(sc([(116, 102), (126, 88), (134, 104)]), fill=SG2, outline=OL)
    d.polygon(sc([(146, 108), (154, 96), (160, 110)]), fill=SG2, outline=OL)
    d.polygon(sc([(52, 116), (66, 132), (74, 118)]), fill=SG2, outline=OL)
    d.polygon(sc([(104, 118), (114, 130), (120, 119)]), fill=SG2, outline=OL)
    d.polygon(sc([(138, 119), (150, 128), (156, 120)]), fill=SG2, outline=OL)
    d.polygon(sc(smooth([(176, 112), (212, 104), (218, 108), (206, 120), (192, 124), (176, 120)], 4)), fill=SG2, outline=OL)
    poly = top + bot[::-1]
    d.polygon(sc(poly), fill=SG, outline=OL)
    shade(im, mask_of([(p[0], p[1] + 1) for p in bot] + [(40, 114)]), SGB, 2.4)
    d = ImageDraw.Draw(im)
    spots(d, poly, rnd, 34, (24, 96, 200, 124))
    file_texture(im, poly, rnd, 900)
    d = ImageDraw.Draw(im)
    # the cat's eye, a slit
    d.ellipse(sc([(28, 102), (38, 108)]), fill=(200, 190, 110, 255), outline=OL)
    d.line(sc([(33, 102.5), (33, 107.5)]), fill=OL, width=int(1.1 * S))
    for k in range(5):
        d.line(sc([(44 + k * 2.6, 106), (45 + k * 2.6, 113)]), fill=SG2, width=int(0.6 * S))       # gill slits
    d.line(sc(spline([(20, 113), (26, 115), (32, 114)], 4)), fill=OL, width=int(0.9 * S))
    return outlined(im)


def dog_top():
    rnd = random.Random(4082)
    im = new(); d = ImageDraw.Draw(im)
    spine = smooth([(112, 14), (112, 40), (112, 90), (113, 140), (114, 180), (110, 212)], 5)
    top, bot = tubei(spine, [16, 30, 24, 12, 5])
    for s in (-1, 1):
        d.polygon(sc(smooth([(112 + s * 12, 56), (112 + s * 34, 82), (112 + s * 30, 88), (112 + s * 10, 78)], 4)), fill=SG2, outline=OL)
        d.polygon(sc([(112 + s * 8, 118), (112 + s * 20, 132), (112 + s * 8, 132)]), fill=SG2, outline=OL)
    d.polygon(sc(smooth([(110, 196), (100, 218), (112, 214), (118, 200)], 4)), fill=SG2, outline=OL)
    poly = top + bot[::-1]
    d.polygon(sc(poly), fill=SG, outline=OL)
    spots(d, poly, rnd, 50, (90, 10, 136, 210))
    file_texture(im, poly, rnd, 1200)
    d = ImageDraw.Draw(im)
    for x in (100, 124):
        d.ellipse(sc([(x - 3, 30), (x + 3, 36)]), fill=(200, 190, 110, 255), outline=OL)
        d.line(sc([(x, 30.5), (x, 35.5)]), fill=OL, width=int(1 * S))
    d.line(sc([(112, 104), (112, 112)]), fill=OL, width=int(2 * S)); d.line(sc([(112, 146), (112, 152)]), fill=OL, width=int(2 * S))
    return outlined(im)


save_all('Fish_Pit_ShantyMidshipman', mid_side(), mid_top(), flip=True)
save_all('Fish_Pit_RoseShrimp', brine(4091, 0.25), brine(4092, -1.57), flip=False)
save_all('Fish_Pit_WheelOctopus', octo_side(), octo_top(), flip=True)
save_all('Fish_Pit_ShagreenDogfish', dog_side(), dog_top(), flip=True)
print('done')
