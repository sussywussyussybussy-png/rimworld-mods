# The Barrenmaker (PitBarrenmaker.cs), the kelp cathedral's leviathan: a purple sea urchin as big as a chapel, a
# violet-black dome crowded with lance-long spines, five pale ambulacral bands, and five white teeth underneath. Its
# lantern as a trophy, and its two dishes: uni gunkan maki, and its roe steamed in a cup cut from its shell.
#   python art_barrenmaker.py <OpenSeas Textures>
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



# ---- the Vesper
MAN, MANL, MAND = (74, 20, 30, 255), (132, 44, 56, 255), (34, 10, 16, 255)
WEB, WEBL = (42, 12, 20, 255), (96, 30, 42, 255)
SPN, TIPB, LITE = (236, 226, 220, 255), (14, 10, 12, 255), (110, 170, 255)


GL, GLL, GLD = (222, 234, 242, 225), (248, 252, 255, 240), (168, 190, 206, 230)
BONE = (128, 156, 184, 220)
FINC = (228, 238, 246, 195)
DARKFIN = (84, 92, 104, 235)


BODY, BODYL, BODYD = (214, 178, 166, 255), (238, 214, 202, 255), (158, 118, 110, 255)
FLEECE, FLEECED = (246, 244, 236, 255), (200, 196, 182, 255)
RED, REDL, REDD = (196, 36, 40, 255), (236, 90, 80, 255), (120, 16, 24, 255)
YEL = (236, 210, 70, 255)


SKY, SKYL, SKYD = (40, 46, 88, 255), (76, 86, 140, 255), (18, 20, 44, 255)
BELLY = (176, 170, 190, 255)
HUM = (140, 220, 255, 255)


def speckle(im, body, rnd, n, rmin, rmax):
    sp = new(); d = ImageDraw.Draw(sp)
    xs = [x for x, y in body]; ys = [y for x, y in body]
    for k in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        r = rnd.uniform(rmin, rmax) * (2.2 if rnd.random() < 0.06 else 1)
        a = 255 if r > 1.2 else 220
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(250, 248, 236, a))
    g = sp.filter(ImageFilter.GaussianBlur(1.5 * S))
    im.alpha_composite(clip_to(g, body)); im.alpha_composite(clip_to(sp, body))


def constellation(im, body, pts):
    c = new(); d = ImageDraw.Draw(c)
    d.line(sc(pts), fill=(220, 230, 255, 150), width=int(0.6 * S))
    for x, y in pts: d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(255, 250, 220, 255))
    im.alpha_composite(clip_to(c, body))


VIO = (74, 40, 98)
VIO_D = (40, 20, 56)
VIO_L = (150, 104, 190)
SPN = (120, 80, 160)
SPN_T = (214, 190, 240)


def spine_line(d, x0, y0, ang, ln, w0, rnd, col=None):
    # a tapering spine: a long thin triangle with a pale tip
    a = math.radians(ang)
    ux, uy = math.cos(a), math.sin(a)
    px, py = -uy, ux
    x1, y1 = x0 + ux * ln, y0 + uy * ln
    c = col or lerpc(SPN, VIO_D, rnd.uniform(0, 0.5))
    d.polygon(sc([(x0 + px * w0, y0 + py * w0), (x1, y1), (x0 - px * w0, y0 - py * w0)]), fill=c[:3] + (255,))
    xm, ym = x0 + ux * ln * 0.7, y0 + uy * ln * 0.7
    d.line(sc([(xm, ym), (x1, y1)]), fill=SPN_T + (255,), width=max(1, int(0.6 * S)))


def urchin_side():
    # head (the lantern) to the right? an urchin has no head: draw it rolling to the right, its mouth underneath
    rnd = random.Random(7201)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, rx, ry = 112, 136, 70, 64
    # spines behind the dome, long, all round the upper half and out the sides
    for k in range(60):
        ang = rnd.uniform(-200, 20)
        a = math.radians(ang)
        x0, y0 = cx + math.cos(a) * rx * 0.7, cy + math.sin(a) * ry * 0.7
        spine_line(d, x0, y0, ang + rnd.uniform(-10, 10), rnd.uniform(40, 70), rnd.uniform(2.0, 3.0), rnd)
    # tube feet under it, on the floor
    for k in range(26):
        x = cx + rnd.uniform(-rx * 0.9, rx * 0.9)
        d.line(sc([(x, cy + 8), (x + rnd.uniform(-6, 6), cy + 26 + rnd.uniform(0, 6))]), fill=(200, 140, 190, 255), width=int(1.4 * S))
        xx = x + rnd.uniform(-6, 6)
    body = Image.new('RGBA', im.size, (0, 0, 0, 0)); bd = ImageDraw.Draw(body)
    dome = [(cx + math.cos(math.radians(t)) * rx, cy + math.sin(math.radians(t)) * ry * (1 if t < 0 or t > 180 else 0.35)) for t in range(0, 361, 4)]
    bd.polygon(sc(dome), fill=VIO + (255,))
    # five ambulacral bands, pale rows of pores running over the dome
    for k in range(5):
        t = -170 + k * 40
        pts = []
        for j in range(12):
            f = j / 11.0
            tt = math.radians(t * (1 - f * 0.15))
            x = cx + math.cos(math.radians(t)) * rx * f * 0.98
            y = cy - ry * (1 - f) * 0.95 + math.sin(math.radians(t)) * ry * f * 0.1
            pts.append((x, y))
        bd.line(sc(pts), fill=VIO_L + (255,), width=int(4 * S))
        for (x, y) in pts[1:]:
            bd.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=(230, 200, 240, 255))
    # tubercles, the knobs the spines sit on
    for k in range(70):
        t = rnd.uniform(185, 355)
        f = rnd.uniform(0.2, 0.95)
        x, y = cx + math.cos(math.radians(t)) * rx * f, cy + math.sin(math.radians(t)) * ry * f
        r = rnd.uniform(1.2, 2.4)
        bd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=VIO_D + (255,))
        bd.ellipse(sc([(x - r * 0.4, y - r * 0.6), (x + r * 0.2, y - r * 0.1)]), fill=VIO_L + (255,))
    shade(body, body.split()[3].point(lambda v: v), (20, 8, 30, 120), 6)
    hl = Image.new('L', im.size, 0); ImageDraw.Draw(hl).ellipse(sc([(cx - 40, cy - 48), (cx + 10, cy - 20)]), fill=255)
    shade(body, hl, (200, 170, 230, 90), 8)
    # the lantern underneath, five white teeth showing
    for k in range(5):
        x = cx - 14 + k * 7
        bd.polygon(sc([(x, cy + 12), (x + 5, cy + 12), (x + 2.5, cy + 24)]), fill=(250, 246, 236, 255))
    im.alpha_composite(outlined(body, 1.0))
    d = ImageDraw.Draw(im)
    # spines in front, shorter, angled out and forward
    for k in range(34):
        ang = rnd.uniform(-180, 0)
        a = math.radians(ang)
        f = rnd.uniform(0.3, 0.85)
        x0, y0 = cx + math.cos(a) * rx * f, cy + math.sin(a) * ry * f
        spine_line(d, x0, y0, ang + rnd.uniform(-20, 20), rnd.uniform(24, 46), rnd.uniform(1.6, 2.4), rnd)
    for k in range(8):
        ang = rnd.choice([rnd.uniform(-10, 25), rnd.uniform(155, 190)])
        a = math.radians(ang)
        x0, y0 = cx + math.cos(a) * rx * 0.9, cy + math.sin(a) * ry * 0.3
        spine_line(d, x0, y0, ang, rnd.uniform(30, 50), 2.0, rnd)
    return im


def urchin_top():
    rnd = random.Random(7202)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy, R = 112, 112, 58
    for k in range(110):
        ang = rnd.uniform(0, 360); a = math.radians(ang)
        x0, y0 = cx + math.cos(a) * R * 0.75, cy + math.sin(a) * R * 0.75
        spine_line(d, x0, y0, ang + rnd.uniform(-8, 8), rnd.uniform(40, 62), rnd.uniform(2.0, 3.0), rnd)
    body = Image.new('RGBA', im.size, (0, 0, 0, 0)); bd = ImageDraw.Draw(body)
    pent = [(cx + math.cos(math.radians(t)) * R * (1 + 0.05 * math.cos(math.radians(5 * t))), cy + math.sin(math.radians(t)) * R * (1 + 0.05 * math.cos(math.radians(5 * t)))) for t in range(0, 360, 3)]
    bd.polygon(sc(pent), fill=VIO + (255,))
    for k in range(5):                                                   # the five ambulacra, pale rows of pores, a star
        t = math.radians(-90 + k * 72)
        for j in range(3, 20):
            f = j / 20.0
            x, y = cx + math.cos(t) * R * f, cy + math.sin(t) * R * f
            w = 2.0 + 4 * f
            bd.ellipse(sc([(x - w, y - w), (x + w, y + w)]), fill=VIO_L + (255,))
        for j in range(3, 19):
            f = j / 20.0
            for s in (-1, 1):
                x = cx + math.cos(t) * R * f - math.sin(t) * s * (1.2 + 2.8 * f)
                y = cy + math.sin(t) * R * f + math.cos(t) * s * (1.2 + 2.8 * f)
                bd.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(236, 210, 244, 255))
    for k in range(120):                                                 # tubercles between
        a = rnd.uniform(0, 2 * math.pi); f = math.sqrt(rnd.uniform(0.05, 0.92))
        x, y = cx + math.cos(a) * R * f, cy + math.sin(a) * R * f
        r = rnd.uniform(1.1, 2.2)
        bd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=VIO_D + (255,))
        bd.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x + r * 0.1, y - r * 0.1)]), fill=VIO_L + (255,))
    # the periproct in the middle, a dark pentagon ringed in pale plates
    for k in range(5):
        t = math.radians(-90 + 36 + k * 72)
        x, y = cx + math.cos(t) * 8, cy + math.sin(t) * 8
        bd.ellipse(sc([(x - 3.5, y - 3.5), (x + 3.5, y + 3.5)]), fill=(200, 170, 220, 255))
    bd.polygon(sc([(cx + math.cos(math.radians(-90 + k * 72)) * 5, cy + math.sin(math.radians(-90 + k * 72)) * 5) for k in range(5)]), fill=(30, 14, 40, 255))
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).ellipse(sc([(cx - R, cy - R), (cx + R, cy + R)]), fill=255)
    rim = ImageChops.subtract(m, m.filter(ImageFilter.GaussianBlur(10 * S)).point(lambda v: 255 if v > 200 else 0))
    shade(body, rim, (20, 8, 30, 140), 6)
    hl = Image.new('L', im.size, 0); ImageDraw.Draw(hl).ellipse(sc([(cx - 40, cy - 44), (cx - 6, cy - 14)]), fill=255)
    shade(body, hl, (210, 180, 240, 80), 8)
    im.alpha_composite(outlined(body, 1.0))
    d = ImageDraw.Draw(im)
    for k in range(50):                                                  # spines over the body, pointing out
        ang = rnd.uniform(0, 360); a = math.radians(ang); f = rnd.uniform(0.35, 0.9)
        x0, y0 = cx + math.cos(a) * R * f, cy + math.sin(a) * R * f
        spine_line(d, x0, y0, ang + rnd.uniform(-15, 15), rnd.uniform(26, 44), rnd.uniform(1.5, 2.2), rnd)
    return im


def lantern_trophy():
    R = 128; rnd = random.Random(7203)
    im = Image.new('RGBA', (R * S, R * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(14, 96), (114, 122)]), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(14, 88), (114, 118)]), fill=VIO + (255,), outline=OL, width=int(1.2 * S))          # the disc of its shell
    d.ellipse(sc([(20, 92), (108, 112)]), fill=VIO_L + (255,))
    for k in range(26):
        x, y = rnd.uniform(22, 106), rnd.uniform(93, 111); r = rnd.uniform(0.8, 1.6)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=VIO_D + (255,))
    lt = Image.new('RGBA', im.size, (0, 0, 0, 0)); ld = ImageDraw.Draw(lt)
    cx = 64
    # the lantern: a five-sided cage of pale ossicles narrowing downward, the five teeth meeting at the bottom point
    top_y, bot_y = 18, 96
    for k in range(5):
        x = 28 + k * 18
        xb = cx + (x - cx) * 0.22
        ld.polygon(sc([(x - 7, top_y + 6), (x + 7, top_y + 6), (xb + 3, bot_y - 10), (xb - 3, bot_y - 10)]), fill=(226, 214, 196, 255))
        ld.line(sc([(x, top_y + 8), (xb, bot_y - 12)]), fill=(190, 176, 156, 255), width=int(1.0 * S))
    for y, half in ((40, 34), (62, 22)):                                  # hoops of the compass bones, holding the cage together
        ld.arc(sc([(cx - half, y - 6), (cx + half, y + 6)]), 0, 180, fill=(180, 164, 140, 255), width=int(2.2 * S))
    ld.polygon(sc([(22, top_y + 4), (106, top_y + 4), (100, top_y + 14), (28, top_y + 14)]), fill=(206, 196, 178, 255))   # the rotulae on top
    for k in range(5):
        x = 30 + k * 17
        ld.ellipse(sc([(x - 4, top_y), (x + 4, top_y + 8)]), fill=(236, 228, 212, 255))
    for k in range(5):                                                   # the teeth, white, curving in to a point
        x = cx - 16 + k * 8
        ld.polygon(sc([(x - 3.6, 66), (x + 3.6, 66), (cx + (x - cx) * 0.15, 98)]), fill=(252, 250, 244, 255))
        ld.line(sc([(x, 68), (cx + (x - cx) * 0.15, 96)]), fill=(214, 206, 190, 255), width=int(0.8 * S))
    im.alpha_composite(outlined(lt, 0.7))
    return im.resize((R, R), Image.LANCZOS)


def dnew(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def dsave(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cooking', name + '.png'))


def uni():
    rnd = random.Random(7204)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(10, 40), (124, 116)]), fill=(20, 16, 14, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(6, 34), (120, 108)]), fill=(96, 60, 124, 255), outline=OL, width=int(1.3 * S))          # a violet plate
    d.ellipse(sc([(12, 40), (114, 102)]), fill=(122, 84, 150, 255))
    for k in range(5):                                                   # five gunkan, rice in a band of nori, roe on top
        x = 22 + k * 18; y = 62 + (k % 2) * 6
        d.rounded_rectangle(sc([(x - 8, y - 4), (x + 8, y + 16)]), radius=3 * S, fill=(30, 38, 30, 255), outline=OL)
        d.line(sc([(x - 7, y + 4), (x + 7, y + 4)]), fill=(56, 70, 50, 255), width=int(0.8 * S))
        d.ellipse(sc([(x - 8, y - 8), (x + 8, y + 1)]), fill=(250, 250, 244, 255), outline=OL)
        for j in range(3):                                               # the golden tongues of roe
            xx = x - 5 + j * 5
            d.ellipse(sc([(xx - 3, y - 12), (xx + 3, y - 3)]), fill=(250, 176, 50, 255), outline=(150, 90, 20, 255))
            d.ellipse(sc([(xx - 1.4, y - 11), (xx + 0.4, y - 8)]), fill=(255, 226, 150, 255))
    d.ellipse(sc([(96, 84), (106, 92)]), fill=(150, 200, 90, 255), outline=OL)                              # wasabi
    for k in range(4): d.polygon(sc([(20 + k * 5, 88), (26 + k * 5, 86), (24 + k * 5, 94)]), fill=(250, 190, 170, 255), outline=OL)   # pickled ginger
    dsave(im, 'SignatureBarrenmaker')


def steamed():
    rnd = random.Random(7205)
    im = dnew()
    sh = dnew(); ImageDraw.Draw(sh).ellipse(sc([(16, 70), (120, 120)]), fill=(20, 16, 14, 100)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))
    d = ImageDraw.Draw(im)
    cup = Image.new('RGBA', im.size, (0, 0, 0, 0)); cd = ImageDraw.Draw(cup)
    cd.pieslice(sc([(18, 20), (110, 112)]), 0, 180, fill=VIO + (255,))   # the cup cut from its shell, violet outside
    for k in range(34):                                                  # spine stubs on it
        a = math.radians(rnd.uniform(10, 170)); f = rnd.uniform(0.55, 1.0)
        x, y = 64 + math.cos(a) * 46 * f, 66 + math.sin(a) * 46 * f
        cd.ellipse(sc([(x - 1.8, y - 1.8), (x + 1.8, y + 1.8)]), fill=VIO_D + (255,))
        cd.ellipse(sc([(x - 0.8, y - 1.2), (x + 0.2, y - 0.4)]), fill=VIO_L + (255,))
    cd.ellipse(sc([(18, 56), (110, 78)]), fill=(232, 214, 232, 255))     # the rim, pale inside
    cd.ellipse(sc([(24, 59), (104, 75)]), fill=(250, 200, 90, 255))       # the custard of roe, set
    cd.ellipse(sc([(36, 61), (70, 68)]), fill=(255, 226, 150, 255))
    for k in range(3):                                                   # ribbons of bell kelp on top
        x = 44 + k * 14
        cd.line(sc(spline([(x, 64), (x + 4, 62), (x + 8, 66), (x + 12, 64)], 6)), fill=(110, 140, 60, 255), width=int(1.6 * S))
    for k in range(4):
        x = 52 + k * 7
        cd.ellipse(sc([(x - 1.5, 66), (x + 1.5, 69)]), fill=(250, 170, 40, 255))
    im.alpha_composite(outlined(cup, 0.8))
    d = ImageDraw.Draw(im)
    d.line(sc([(96, 72), (120, 40)]), fill=(200, 200, 206, 255), width=int(2 * S))   # a spoon
    d.ellipse(sc([(114, 30), (126, 42)]), fill=(210, 210, 216, 255), outline=OL)
    for k in range(3):                                                   # steam
        x = 50 + k * 14
        d.line(sc(spline([(x, 54), (x - 4, 44), (x + 3, 34), (x - 2, 22)], 6)), fill=(255, 255, 255, 90), width=int(1.4 * S))
    dsave(im, 'SignatureBarrenmakerSteamed')


save_all('Fish_Pit_Barrenmaker', urchin_side(), urchin_top())
lantern_trophy().save(os.path.join(T, 'Cesspit', 'PitBarrenmakerLantern.png'))
uni()
steamed()
print('ok')
