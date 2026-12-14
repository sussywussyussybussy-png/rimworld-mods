# Redraw the bogey shark (sixth on the boring ranking: a round green lump with a few spots).
#   Fish_Pit_BogeyShark   the drowned nursery's bogeyman, a great frogfish that hides under the cradles by day and
#                         hunts divers at night: a warty bruise-purple body with fleshy tassels and pale blotches, a sickly
#                         pale belly, a huge upturned grin crammed with uneven teeth, small mean yellow eyes, pectoral fins
#                         like hands with long fingers that it walks on and reaches with, and on its rod, for a lure, a
#                         lost baby's sock, pale blue, dangling
#   python art_redraw_bogeyshark.py <OpenSeas Textures>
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





# ---- the bogey shark
SKIN, SKINL, SKIND = (74, 58, 84, 255), (118, 96, 120, 255), (42, 32, 50, 255)
BELLY = (176, 164, 150, 255)
SOCK, SOCKD = (170, 200, 232, 255), (120, 150, 190, 255)


def warts(im, body, rnd, n, rmin, rmax):
    w = new(); wd = ImageDraw.Draw(w)
    xs = [p[0] for p in body]; ys = [p[1] for p in body]
    for k in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys)); r = rnd.uniform(rmin, rmax)
        wd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SKIND[:3] + (200,))
        wd.ellipse(sc([(x - r * 0.75, y - r * 0.85), (x + r * 0.6, y + r * 0.5)]), fill=SKINL[:3] + (230,))
    im.alpha_composite(clip_to(w, body))


def tassels(d, edge, rnd, n, lmin, lmax, out_dir):
    for k in range(n):
        x, y = edge[rnd.randrange(len(edge))]
        a = math.atan2(y - out_dir[1], x - out_dir[0]) + rnd.uniform(-0.4, 0.4)
        L = rnd.uniform(lmin, lmax)
        pts = [(x, y), (x + math.cos(a) * L * 0.5 + rnd.uniform(-1, 1), y + math.sin(a) * L * 0.5), (x + math.cos(a) * L, y + math.sin(a) * L)]
        d.line(sc(pts), fill=OL, width=int(2.4 * S), joint='curve')
        d.line(sc(pts), fill=SKINL, width=int(1.2 * S), joint='curve')


def hand(d, base, a, L, fingers=5, spread=0.7):
    # a frogfish's pectoral: an arm out to a wrist, and fingers fanned from it
    wx, wy = base[0] + math.cos(a) * L, base[1] + math.sin(a) * L
    d.line(sc([base, (wx, wy)]), fill=OL, width=int(7 * S)); d.line(sc([base, (wx, wy)]), fill=SKIN, width=int(5 * S))
    for k in range(fingers):
        fa = a + (k - (fingers - 1) / 2.0) * spread / (fingers - 1) * 2
        fx, fy = wx + math.cos(fa) * L * 0.55, wy + math.sin(fa) * L * 0.55
        d.line(sc([(wx, wy), (fx, fy)]), fill=OL, width=int(3 * S)); d.line(sc([(wx, wy), (fx, fy)]), fill=SKINL, width=int(1.6 * S))
        d.ellipse(sc([(fx - 1.2, fy - 1.2), (fx + 1.2, fy + 1.2)]), fill=SKINL, outline=OL)


def sock(im, x, y, ang):
    s = new(); sd = ImageDraw.Draw(s)
    pts = [(0, 0), (4, -1), (5, 8), (9, 12), (9, 15), (2, 15), (0, 11)]
    ca, sa = math.cos(ang), math.sin(ang)
    P = [(x + px * ca - py * sa, y + px * sa + py * ca) for px, py in pts]
    sd.polygon(sc(P), fill=SOCK, outline=OL)
    sd.line(sc([P[0], P[1]]), fill=SOCKD, width=int(2 * S))                                                # the cuff
    sd.line(sc([((P[3][0] + P[4][0]) / 2, (P[3][1] + P[4][1]) / 2), ((P[5][0] + P[6][0]) / 2, (P[5][1] + P[6][1]) / 2)]), fill=SOCKD, width=int(0.8 * S))
    g = glow_of(s, (200, 220, 255), 3, 0.5)
    im.alpha_composite(g); im.alpha_composite(s)


def teeth(d, pts, up, rnd):
    for i in range(0, len(pts) - 1, 2):
        x, y = pts[i]; L = rnd.uniform(2.2, 4.4)
        tip = (x + rnd.uniform(-0.8, 0.8), y + (-L if up else L))
        d.polygon(sc([(x - 1.1, y), tip, (x + 1.1, y)]), fill=(232, 222, 196, 255), outline=(120, 104, 90, 255))


def bogey_side():
    im = new()
    rnd = random.Random(5421)
    cx, cy = 108, 116
    body = blob(cx, cy, 58, 50, 120, lambda a: 1 + 0.06 * math.sin(a * 7) + 0.04 * math.sin(a * 13 + 1))
    d = ImageDraw.Draw(im)
    tl = new(); tld = ImageDraw.Draw(tl)                                                                    # the tail fan
    tld.polygon(sc([(56, 118), (24, 92), (16, 112), (20, 136), (28, 148), (56, 126)]), fill=SKIN)
    for k in range(5): tld.line(sc([(54, 120), (20 + k * 2, 94 + k * 13)]), fill=SKIND, width=int(0.8 * S))
    hand(tld, (112, 150), math.radians(110), 22)                                                             # the hand it walks on
    im.alpha_composite(outlined(tl, 0.8))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=SKIN)
    tone = new(); td = ImageDraw.Draw(tone)
    td.ellipse(sc([(cx - 40, cy + 6), (cx + 50, cy + 56)]), fill=BELLY[:3] + (220,))                        # the sickly belly
    td.ellipse(sc([(cx - 50, cy - 52), (cx + 10, cy - 6)]), fill=SKIND[:3] + (180,))
    im.alpha_composite(clip_to(tone.filter(ImageFilter.GaussianBlur(9 * S)), body))
    warts(im, body, rnd, 70, 1.4, 3.4)
    mottle(im, body, rnd, 18, [(150, 140, 130, 140)], 3, 7, 1.0)
    # the grin: a huge mouth turned up at the front, the lower jaw jutting
    mouth = spline([(132, 112), (152, 122), (170, 118), (178, 104), (172, 96), (162, 104), (146, 108), (132, 112)], 8)
    d = ImageDraw.Draw(im)
    d.polygon(sc(mouth), fill=(34, 14, 22, 255))
    inner = new(); ind = ImageDraw.Draw(inner)
    ind.ellipse(sc([(146, 104), (170, 120)]), fill=(120, 40, 50, 200))
    im.alpha_composite(clip_to(inner.filter(ImageFilter.GaussianBlur(3 * S)), mouth))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    tassels(od, body[::3], rnd, 16, 3, 7, (cx, cy))
    upper = spline([(134, 111), (146, 107), (162, 103), (172, 96)], 6); lower = spline([(134, 112), (152, 121), (170, 118), (178, 104)], 6)
    teeth(od, upper, False, rnd); teeth(od, lower, True, rnd)
    od.line(sc(lower), fill=OL, width=int(1.2 * S))
    hand(od, (126, 138), math.radians(65), 24)                                                               # the near hand, reaching
    eye(od, 150, 84, 3.4, iris=(170, 150, 30, 255))
    od.line(sc([(144, 78), (156, 80)]), fill=OL, width=int(1.8 * S))                                         # a mean brow
    eye(od, 136, 80, 2.4, iris=(170, 150, 30, 255))
    od.line(sc([(131, 75), (140, 76)]), fill=OL, width=int(1.4 * S))
    rod = spline([(156, 72), (170, 56), (188, 50), (196, 58)], 8)                                            # the rod, and the sock
    od.line(sc(rod), fill=OL, width=int(2.2 * S)); od.line(sc(rod), fill=SKINL, width=int(1 * S))
    od.line(sc([(196, 58), (197, 66)]), fill=(200, 200, 200, 255), width=int(0.6 * S))
    sock(out, 194, 66, -0.25)
    return out


def bogey_top():
    im = new()
    rnd = random.Random(5422)
    cx, cy = 112, 112
    body = blob(cx, cy, 52, 60, 120, lambda a: 1 + 0.06 * math.sin(a * 7) + 0.04 * math.sin(a * 11 + 2))
    tl = new(); tld = ImageDraw.Draw(tl)
    tld.polygon(sc([(cx - 10, 166), (cx - 24, 206), (cx, 196), (cx + 24, 206), (cx + 10, 166)]), fill=SKIN)
    for s in (-1, 1): hand(tld, (cx + s * 40, 100), math.radians(90 - s * 70), 26, spread=0.8)              # the hands, out to the sides
    im.alpha_composite(outlined(tl, 0.8))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=SKIN)
    tone = new(); td = ImageDraw.Draw(tone)
    td.ellipse(sc([(cx - 30, cy - 50), (cx + 30, cy + 40)]), fill=SKIND[:3] + (170,))
    im.alpha_composite(clip_to(tone.filter(ImageFilter.GaussianBlur(10 * S)), body))
    warts(im, body, rnd, 80, 1.4, 3.4)
    mottle(im, body, rnd, 16, [(150, 140, 130, 140)], 3, 7, 1.0)
    d = ImageDraw.Draw(im)
    mouth = spline([(cx - 34, 66), (cx - 20, 58), (cx, 54), (cx + 20, 58), (cx + 34, 66), (cx + 20, 62), (cx, 60), (cx - 20, 62), (cx - 34, 66)], 8)
    d.polygon(sc(mouth), fill=(34, 14, 22, 255))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    tassels(od, body[::3], rnd, 18, 3, 7, (cx, cy))
    teeth(od, spline([(cx - 30, 63), (cx, 57), (cx + 30, 63)], 8), True, rnd)
    for s in (-1, 1):
        eye(od, cx + s * 16, 76, 3.0, iris=(170, 150, 30, 255))
        od.line(sc([(cx + s * 11, 70), (cx + s * 21, 72)]), fill=OL, width=int(1.6 * S))
    od.line(sc([(cx, 70), (cx, 40)]), fill=OL, width=int(2.2 * S)); od.line(sc([(cx, 70), (cx, 40)]), fill=SKINL, width=int(1 * S))
    sock(out, cx - 4, 26, 0.1)
    return out


save_all('Fish_Pit_BogeyShark', bogey_side(), bogey_top())
