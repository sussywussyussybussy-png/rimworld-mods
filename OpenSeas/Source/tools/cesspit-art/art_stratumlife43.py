# Stratum life XLIII (PitStratumLifeXLIII.cs): a fifth creature by day for the jellyfish bloom, the amber trench, the
# aurora shelf and the brine vents.
#   Fish_Pit_VenusGirdle       a long clear ribbon of a comb jelly, faintly lilac, with rainbow comb rows running down
#                              both its edges and a little gut at its middle
#   Fish_Pit_SeaLily           a crinoid: a jointed cream stalk with whorls of cirri, a cup, and ten amber-orange
#                              feathered arms spread like a fan
#   Fish_Pit_BeardedSeal       a big grey-brown seal with a small square head and a great white curling moustache,
#                              square fore flippers
#   Fish_Pit_VentMussel        a clump of three long brown mussels, yellow-edged, one gaping orange, on pale byssus threads
#   python art_stratumlife43.py <OpenSeas Textures>
import sys, os, math, random, colorsys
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





def hue(h, a=255, s=0.75, v=1.0):
    r, g, b = colorsys.hsv_to_rgb(h % 1.0, s, v)
    return (int(r * 255), int(g * 255), int(b * 255), a)


# ---- Venus's girdle
GJ, GJD = (232, 224, 255, 150), (190, 170, 240, 150)


def girdle(horizontal=True):
    im = new()
    xs = [16 + i * 4 for i in range(49)]
    mid = [112 + 10 * math.sin((x - 16) / 192 * 2 * math.pi * 1.1) for x in xs]
    ws = [6 + 18 * math.sin(math.pi * (x - 16) / 192) ** 0.4 for x in xs]
    top = [(x, m - w) for x, m, w in zip(xs, mid, ws)]
    bot = [(x, m + w) for x, m, w in zip(xs, mid, ws)]
    body = poly(top, bot)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=GJ)
    g = new(); gd = ImageDraw.Draw(g)
    for i in range(len(xs) - 1):                                                                             # a paler core
        gd.line(sc([(xs[i], mid[i]), (xs[i + 1], mid[i + 1])]), fill=(240, 236, 255, 120), width=int(8 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    out = outlined(im, 0.7)
    od = ImageDraw.Draw(out)
    # the rainbow comb rows, both edges, the colours running along
    gl = new(); gld = ImageDraw.Draw(gl)
    for edge in (top, bot):
        for i in range(1, len(edge) - 1):
            x, y = edge[i]
            c = hue(i / 14.0, 255)
            ny = y + (3 if edge is top else -3)
            od.line(sc([(x - 1.6, ny), (x + 1.6, ny)]), fill=c, width=int(2.0 * S))
            gld.ellipse(sc([(x - 3, ny - 3), (x + 3, ny + 3)]), fill=c[:3] + (150,))
    out.alpha_composite(gl.filter(ImageFilter.GaussianBlur(2 * S)))
    od = ImageDraw.Draw(out)
    # the little gut at the middle, and the mouth
    cx, cy = 112, mid[24]
    od.ellipse(sc([(cx - 6, cy - 9), (cx + 6, cy + 9)]), fill=(230, 170, 200, 200), outline=(150, 110, 160, 255), width=int(0.6 * S))
    od.ellipse(sc([(cx - 2, cy - 3), (cx + 2, cy + 3)]), fill=(200, 110, 150, 230))
    if not horizontal: out = out.rotate(90, resample=Image.BICUBIC)
    return out


# ---- the sea lily
ST, STD, ARM, ARMD, PIN = (232, 216, 180, 255), (180, 160, 120, 255), (232, 140, 50, 255), (170, 84, 24, 255), (250, 196, 110, 255)


def lily():
    # drawn growing to the right: the root at the left, the cup and the fan of arms at the right
    im = new(); d = ImageDraw.Draw(im)
    stalk = spline([(20, 150), (50, 140), (84, 126), (114, 118), (136, 114)], 12)
    # the cirri, in whorls along the stalk
    for k in range(3, len(stalk) - 6, 7):
        x, y = stalk[k]
        for s in (-1, 1):
            pts = [(x, y), (x + 4, y + s * 8), (x + 10, y + s * 12), (x + 14, y + s * 10)]
            d.line(sc(spline(pts, 4)), fill=STD, width=int(1.4 * S))
    # the joints, little discs
    for k in range(0, len(stalk) - 1):
        x, y = stalk[k]
        d.ellipse(sc([(x - 4, y - 4.5), (x + 4, y + 4.5)]), fill=ST if k % 2 else STD)
    out = outlined(im, 0.8)
    # the ten arms, fanned
    ar = new(); ad = ImageDraw.Draw(ar)
    cx, cy = 140, 114
    for j in range(10):
        a = math.radians(-70 + j * 140 / 9.0)
        L = 70 + 10 * math.cos(j * 1.3)
        bend = 0.25 * (1 if j % 2 else -1)
        pts = []
        for t in range(0, 11):
            u = t / 10.0
            aa = a + bend * u * u
            pts.append((cx + math.cos(aa) * L * u, cy + math.sin(aa) * L * u))
        # pinnules: short ticks on both sides
        for t in range(1, len(pts) - 1):
            x0, y0 = pts[t]; x1, y1 = pts[t + 1]
            dx, dy = x1 - x0, y1 - y0; n = math.hypot(dx, dy) or 1
            px, py = -dy / n, dx / n
            for s in (-1, 1):
                ad.line(sc([(x0, y0), (x0 + px * s * 6 + dx * 0.4, y0 + py * s * 6 + dy * 0.4)]), fill=PIN, width=int(1.0 * S))
        ad.line(sc(pts), fill=ARM, width=int(3.0 * S))
    arm = outlined(ar, 0.6)
    out.alpha_composite(arm)
    od = ImageDraw.Draw(out)
    for j in range(10):
        a = math.radians(-70 + j * 140 / 9.0)
        od.line(sc([(cx + math.cos(a) * 4, cy + math.sin(a) * 4), (cx + math.cos(a) * 22, cy + math.sin(a) * 22)]), fill=ARMD, width=int(1.2 * S))
    od.ellipse(sc([(cx - 9, cy - 10), (cx + 9, cy + 10)]), fill=ARMD, outline=OL, width=int(0.8 * S))   # the cup
    od.ellipse(sc([(cx - 4, cy - 5), (cx + 2, cy + 1)]), fill=(240, 170, 90, 255))
    return out


# ---- the bearded seal
BS, BSD, BSL = (128, 112, 98, 255), (86, 74, 66, 255), (176, 160, 142, 255)
WH = (246, 244, 236, 255)


def whiskers(od, x, y, s, n, L, rnd):
    for k in range(n):
        a = math.radians(rnd.uniform(-35, 50)) * s
        l = L * rnd.uniform(0.7, 1.0)
        p0 = (x, y + k * 1.2 - n * 0.6)
        p1 = (p0[0] + s * math.cos(a) * l * 0.6, p0[1] + math.sin(abs(a)) * l * 0.3 + 2)
        p2 = (p0[0] + s * math.cos(a) * l, p0[1] + math.sin(abs(a)) * l * 0.5 + 9)
        od.line(sc(curve(p0, p1, p2, 10)), fill=WH, width=int(0.9 * S))


def seal_side():
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(196, 108), (172, 104), (136, 104), (96, 108), (60, 114), (34, 118)], 10)
    n = len(spine)
    ws = [14 + 34 * math.sin(math.pi * min(1.0, i / (n - 1) * 1.1)) ** 0.7 for i in range(n)]
    bot, top = tube(spine, ws)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(spline([(40, 114), (14, 98), (8, 108), (14, 118), (8, 130), (16, 136), (40, 124)], 6)), fill=BSD)  # hind flippers
    im.alpha_composite(outlined(fl, 1.0))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=BS)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(top + [(x, y - 6) for x, y in spine[::-1]]), fill=BSD)
    gd.polygon(sc(bot + [(x, y + 12) for x, y in spine[::-1]]), fill=BSL)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(4 * S)), body))
    mottle(im, body, random.Random(4301), 18, [(96, 82, 72, 110)], 2.0, 4.0, blur=1.4)
    head = blob(198, 112, 22, 19)
    hd = ImageDraw.Draw(im)
    hd.polygon(sc(head), fill=BS)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc(spline([(160, 118), (146, 146), (132, 154), (126, 148), (140, 116)], 6)), fill=BSD, outline=OL)  # the square fore flipper
    for k in range(4): od.line(sc([(128 + k * 3, 151 - k * 0.8), (131 + k * 3, 146 - k)]), fill=OL, width=int(0.6 * S))
    od.ellipse(sc([(212, 112), (224, 126)]), fill=BSL, outline=OL, width=int(0.6 * S))                   # the muzzle
    od.ellipse(sc([(219, 114), (223, 118)]), fill=OL)
    od.ellipse(sc([(198, 100), (206, 108)]), fill=OL)                                                    # the eye
    od.ellipse(sc([(200, 101), (202, 103)]), fill=(220, 220, 220, 255))
    rnd = random.Random(4302)
    whiskers(od, 216, 120, 1, 18, 30, rnd)
    whiskers(od, 213, 122, -1, 10, 22, rnd)
    return out


def seal_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 168), (cx - 24, 204), (cx - 6, 196), (cx, 186), (cx + 6, 196), (cx + 24, 204), (cx, 168)], 6)), fill=BSD)
    for s in (-1, 1):
        d.polygon(sc(spline([(cx + s * 30, 84), (cx + s * 56, 104), (cx + s * 56, 116), (cx + s * 34, 104)], 6)), fill=BSD)
    im = outlined(im, 1.0)
    d = ImageDraw.Draw(im)
    body = spline([(cx, 44), (cx + 30, 64), (cx + 40, 110), (cx + 30, 156), (cx, 176), (cx - 30, 156), (cx - 40, 110), (cx - 30, 64), (cx, 44)], 10)
    b2 = new(); bd = ImageDraw.Draw(b2)
    bd.polygon(sc(body), fill=BS)
    bd.ellipse(sc([(cx - 20, 22), (cx + 20, 64)]), fill=BS)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(cx, 40), (cx, 170)]), fill=BSD, width=int(22 * S))
    b2.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(6 * S)), body + [(cx, 22)]))
    mottle(b2, body, random.Random(4303), 16, [(96, 82, 72, 110)], 2.0, 4.0, blur=1.4)
    im.alpha_composite(outlined(b2, 1.0))
    od = ImageDraw.Draw(im)
    od.ellipse(sc([(cx - 9, 14), (cx + 9, 30)]), fill=BSL, outline=OL, width=int(0.6 * S))
    for s in (-1, 1):
        od.ellipse(sc([(cx + s * 11 - 3, 34), (cx + s * 11 + 3, 40)]), fill=OL)
        rnd = random.Random(4304 + s)
        for k in range(14):
            a = math.radians(rnd.uniform(-60, 20))
            L = rnd.uniform(22, 34)
            p0 = (cx + s * 7, 22 + k * 0.8)
            p2 = (p0[0] + s * math.cos(a) * L, p0[1] + math.sin(a) * L * 0.6 + 4)
            p1 = ((p0[0] + p2[0]) / 2 + s * 2, (p0[1] + p2[1]) / 2 - 3)
            od.line(sc(curve(p0, p1, p2, 10)), fill=WH, width=int(0.9 * S))
    return im


# ---- the vent mussel
MU, MUD, MUL, MUE, FL = (92, 70, 48, 255), (52, 38, 28, 255), (176, 150, 96, 255), (214, 190, 120, 255), (236, 140, 70, 255)


def mussel(im, cx, cy, ang, L, wd, gape, rnd):
    # one mussel: a long teardrop, the hinge (umbo) at the narrow end, growth lines, and if gaping the orange flesh
    pts = []
    for k in range(60):
        t = k / 59.0 * 2 * math.pi
        x = math.cos(t) * L / 2
        y = math.sin(t) * wd / 2 * (0.55 + 0.45 * (x / L + 0.5))
        pts.append((x, y))
    ca, sa = math.cos(ang), math.sin(ang)
    def tr(q): return (cx + q[0] * ca - q[1] * sa, cy + q[0] * sa + q[1] * ca)
    shell = [tr(q) for q in pts]
    m = new(); md = ImageDraw.Draw(m)
    md.polygon(sc(shell), fill=MU)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc([tr((x * 0.9, y * 0.9 - wd * 0.12)) for x, y in pts]), fill=MUL)
    m.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(4 * S)), shell))
    gl = new(); gld = ImageDraw.Draw(gl)
    for f in (0.35, 0.55, 0.72, 0.88):                                                                       # growth lines
        q = [tr((-L / 2 + (x + L / 2) * f, y * f)) for x, y in pts]
        gld.line(sc(q), fill=MUD[:3] + (150,), width=int(0.7 * S))
    k0 = 30
    edge = [tr(pts[(k + k0) % 60]) for k in range(60)]
    edge = [q for q, (x, y) in zip(edge, [pts[(k + k0) % 60] for k in range(60)]) if x > L * 0.3]
    m.alpha_composite(clip_to(gl, shell))
    md = ImageDraw.Draw(m)
    if gape:
        md.line(sc([tr((-L * 0.2, 0)), tr((L * 0.47, 0))]), fill=FL, width=int(3.2 * S))
        md.line(sc([tr((-L * 0.2, 0)), tr((L * 0.47, 0))]), fill=(250, 190, 120, 255), width=int(1.2 * S))
    out = outlined(m, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc(edge), fill=MUE, width=int(1.2 * S))
    hx, hy = tr((-L / 2 + 3, 0))
    od.ellipse(sc([(hx - 2, hy - 2), (hx + 2, hy + 2)]), fill=MUE)
    im.alpha_composite(out)
    return tr((-L / 2, 0))


def mussels():
    im = new()
    rnd = random.Random(4305)
    ax, ay = 112, 170
    by = new(); bd = ImageDraw.Draw(by)                                                                    # the byssus threads, to the stone
    for k in range(9):
        ex = ax + rnd.uniform(-34, 34)
        bd.line(sc(curve((ax + rnd.uniform(-4, 4), ay - 2), ((ax + ex) / 2, ay + 10), (ex, ay + 24 + rnd.uniform(-4, 4)), 8)), fill=(210, 190, 130, 230), width=int(0.9 * S))
    im.alpha_composite(outlined(by, 0.4))
    for deg, L, wd, gape in ((-130, 96, 42, False), (-50, 100, 44, True), (-90, 108, 46, False)):
        r = math.radians(deg)
        mussel(im, ax + math.cos(r) * L / 2, ay + math.sin(r) * L / 2, r, L, wd, gape, rnd)
    return im


save_all('Fish_Pit_VenusGirdle', girdle(True), girdle(False))
lt = lily()
save_all('Fish_Pit_SeaLily', lt, lt.rotate(90, resample=Image.BICUBIC))
save_all('Fish_Pit_BeardedSeal', seal_side(), seal_top())
mu = mussels()
save_all('Fish_Pit_VentMussel', mu, mu.rotate(90, resample=Image.BICUBIC))
print('ok')
