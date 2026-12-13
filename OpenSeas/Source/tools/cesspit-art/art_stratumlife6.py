# The stratum's new life, VI (PitStratumLifeVI.cs): four more creatures of the ninth layer.
#   Fish_Pit_BellSpider       a diving bell spider in its silver bubble of air, strung in a web: brown, its belly furred
#                             silver with the air it carries, legs out on the web
#   Fish_Pit_OrchardArcher    an archerfish: silver-white, deep and flat, a row of black blotches along the back, the
#                             fins set far back and yellow, a pointed snout spitting a jet of drops
#   Fish_Pit_WardLeech        a medicinal leech: olive, ridged across, two rust-red stripes down the back, dotted black,
#                             a sucker at each end, arched like an inchworm's back
#   Fish_Pit_HoneyguideGoby   a goby, round-headed and big-eyed, amber, patterned in gold hexagons edged dark like comb,
#                             two dorsal fins, its belly fins joined into a sucker
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife6.py "<mod>/Textures/OpenSeas"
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






def body_poly(top, bot): return top + bot[::-1]


def lerp_c(a, b, t): return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(len(a)))


# ---------------------------------------------------------------- the bell spider
def spider(d, im, cx, cy, sc_=1.0, top_view=False, rnd=None):
    s = sc_
    legs = []
    for side in (-1, 1):
        for k in range(4):
            a = (-50 + k * 32) * math.pi / 180
            if top_view:
                ang = (math.pi if side < 0 else 0) + side * a
                knee = (cx + math.cos(ang) * 16 * s, cy + math.sin(ang) * 16 * s - 6 * s)
                foot = (cx + math.cos(ang) * 30 * s, cy + math.sin(ang) * 30 * s + 2 * s)
            else:
                base_x = cx + side * 3 * s + (k - 1.5) * 4 * s * side
                knee = (base_x + side * (10 + k * 3) * s, cy - 14 * s)
                foot = (base_x + side * (18 + k * 5) * s, cy + 10 * s + k * 2 * s)
            legs.append(((cx, cy), knee, foot))
    for p0, p1, p2 in legs:
        pts = curve(p0, p1, p2, 10)
        d.line(sc(pts), fill=OL, width=int(3.0 * s * S), joint='curve')
        d.line(sc(pts), fill=(120, 90, 62, 255), width=int(1.7 * s * S), joint='curve')
        for x, y in pts[3::3]:
            d.line(sc([(x, y), (x + 1.2 * s, y - 1.0 * s)]), fill=(70, 52, 38, 255), width=max(1, int(0.4 * S)))
    # the abdomen, furred silver with air, behind; the head and thorax in front
    if top_view:
        ab = blob(cx, cy + 10 * s, 8 * s, 11 * s)
        th = blob(cx, cy - 4 * s, 6.5 * s, 6 * s)
    else:
        ab = blob(cx + 9 * s, cy - 2 * s, 11 * s, 8 * s)
        th = blob(cx - 6 * s, cy - 1 * s, 7 * s, 5.5 * s)
    d.polygon(sc(ab), fill=(150, 158, 170, 255))
    d.polygon(sc(th), fill=(102, 74, 52, 255))
    lay = new(); ld = ImageDraw.Draw(lay)
    for _ in range(140):
        x, y = rnd.choice(ab)
        mx = sum(p[0] for p in ab) / len(ab); my = sum(p[1] for p in ab) / len(ab)
        t = rnd.random()
        px, py = mx + (x - mx) * t, my + (y - my) * t
        ld.line(sc([(px, py), (px + rnd.uniform(-1, 1), py + rnd.uniform(-1, 1))]), fill=(230, 238, 246, 200), width=max(1, int(0.5 * S)))
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask_of(ab)))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    hx, hy = (cx, cy - 8 * s) if top_view else (cx - 11 * s, cy - 2 * s)
    for k in range(-1, 2):
        d.ellipse(sc([(hx + k * 1.6 * s - 0.7 * s, hy - 1.2 * s), (hx + k * 1.6 * s + 0.7 * s, hy + 0.2 * s)]), fill=(16, 12, 10, 255))
    d.ellipse(sc([(hx - 0.8 * s, hy + 0.8 * s), (hx + 0.8 * s, hy + 2.4 * s)]), fill=(16, 12, 10, 255))
    # fangs
    if not top_view:
        d.line(sc([(hx - 2 * s, hy + 2 * s), (hx - 3.5 * s, hy + 4.5 * s)]), fill=(40, 26, 20, 255), width=int(1.0 * S))


def web(d, cx, cy, R, rnd, n=9):
    ends = []
    for k in range(n):
        a = 2 * math.pi * k / n + rnd.uniform(-0.2, 0.2)
        e = (cx + math.cos(a) * R * rnd.uniform(1.35, 1.7), cy + math.sin(a) * R * rnd.uniform(1.35, 1.7))
        ends.append(e)
        d.line(sc([(cx + math.cos(a) * R * 0.95, cy + math.sin(a) * R * 0.95), e]), fill=(220, 226, 232, 200), width=max(1, int(0.6 * S)))
    for ring in (1.15, 1.32):
        pts = [(cx + (e[0] - cx) / 1.5 * ring, cy + (e[1] - cy) / 1.5 * ring) for e in ends]
        d.line(sc(pts + [pts[0]]), fill=(210, 216, 222, 150), width=max(1, int(0.5 * S)))


def webbed(fig, cx, cy, rx, ry, rnd):
    # the web the bubble is strung in: fine silk lines drawn under the finished figure, a dark edge to each so it shows
    out = new(); d = ImageDraw.Draw(out)
    n = 9; ends = []
    for k in range(n):
        a = 2 * math.pi * k / n + rnd.uniform(-0.2, 0.2)
        f = rnd.uniform(1.3, 1.55)
        ends.append((a, f))
    for ring in (1.12, 1.27):
        pts = [(cx + math.cos(a) * rx * ring * f / 1.42, cy + math.sin(a) * ry * ring * f / 1.42) for a, f in ends]
        d.line(sc(pts + [pts[0]]), fill=(40, 44, 50, 200), width=int(1.4 * S))
        d.line(sc(pts + [pts[0]]), fill=(214, 222, 230, 220), width=max(1, int(0.6 * S)))
    for a, f in ends:
        p0 = (cx + math.cos(a) * rx * 0.95, cy + math.sin(a) * ry * 0.95)
        p1 = (cx + math.cos(a) * rx * f, cy + math.sin(a) * ry * f)
        d.line(sc([p0, p1]), fill=(40, 44, 50, 200), width=int(1.4 * S))
        d.line(sc([p0, p1]), fill=(226, 232, 238, 235), width=max(1, int(0.6 * S)))
    out.alpha_composite(fig)
    return out


def bubble(im, cx, cy, rx, ry):
    lay = new(); ld = ImageDraw.Draw(lay)
    ld.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=(170, 196, 214, 120))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), outline=(235, 244, 250, 255), width=int(1.4 * S))
    d.arc(sc([(cx - rx * 0.8, cy - ry * 0.8), (cx + rx * 0.8, cy + ry * 0.8)]), 200, 260, fill=(255, 255, 255, 255), width=int(2.2 * S))
    d.ellipse(sc([(cx + rx * 0.3, cy - ry * 0.6), (cx + rx * 0.45, cy - ry * 0.45)]), fill=(255, 255, 255, 240))


def spider_side():
    rnd = random.Random(4171)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    bubble(im, cx, cy, 46, 38)
    d = ImageDraw.Draw(im)
    spider(d, im, cx, cy + 10, 1.4, False, rnd)
    # a bead of air carried down on its hairs, rising to the bubble
    d = ImageDraw.Draw(im)
    for x, y, r in ((cx + 30, cy + 40, 3.0), (cx + 36, cy + 48, 2.0)):
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(200, 222, 236, 200), outline=(240, 248, 252, 255), width=max(1, int(0.6 * S)))
    return webbed(outlined(im), cx, cy, 44, 38, rnd)


def spider_top():
    rnd = random.Random(4172)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    bubble(im, cx, cy, 42, 42)
    d = ImageDraw.Draw(im)
    spider(d, im, cx, cy, 1.3, True, rnd)
    return webbed(outlined(im), cx, cy, 42, 42, rnd)


# ---------------------------------------------------------------- the orchard archerfish
def archer_side():
    rnd = random.Random(4173)
    im = new(); d = ImageDraw.Draw(im)
    top = spline([(30, 104), (50, 86), (80, 74), (118, 72), (150, 82), (172, 96)], 10)
    bot = spline([(30, 108), (52, 124), (84, 136), (120, 136), (152, 122), (172, 106)], 10)
    # fins: dorsal and anal set far back, yellow-edged; the tail
    d.polygon(sc(spline([(124, 74), (140, 58), (158, 66), (164, 86), (150, 82)], 8)), fill=(214, 190, 96, 255))
    d.polygon(sc(spline([(118, 134), (138, 150), (160, 140), (166, 116), (150, 124)], 8)), fill=(214, 190, 96, 255))
    d.polygon(sc(spline([(170, 98), (194, 80), (202, 86), (196, 104), (202, 122), (194, 128), (170, 106)], 8)), fill=(200, 184, 110, 255))
    for k in range(6):
        t = k / 5.0
        d.line(sc([(174, 102), (198, 84 + t * 40)]), fill=(150, 130, 70, 200), width=int(0.6 * S))
    body = body_poly(top, bot)
    d.polygon(sc(body), fill=(214, 220, 222, 255))
    # silver below, a greenish back
    shade(im, mask_of(spline([(40, 92), (80, 76), (130, 76), (168, 94), (130, 90), (80, 92)], 8)), (120, 150, 110, 150), 4)
    shade(im, mask_of(spline([(50, 120), (90, 132), (140, 128), (100, 140)], 8)), (255, 255, 255, 120), 3)
    d = ImageDraw.Draw(im)
    # the black blotches along the upper flank
    for x, y, rx, ry in ((70, 88, 6, 8), (94, 84, 7, 10), (118, 84, 7, 10), (140, 88, 6, 8), (160, 96, 4, 5)):
        d.ellipse(sc([(x - rx, y - ry), (x + rx, y + ry)]), fill=(26, 26, 28, 235))
    # scales
    for _ in range(260):
        x, y = rnd.uniform(56, 168), rnd.uniform(78, 132)
        if not mask_of(body).getpixel((int(x * S), int(y * S))): continue
        d.arc(sc([(x - 1.6, y - 1.3), (x + 1.6, y + 1.3)]), 100, 260, fill=(150, 160, 166, 160), width=max(1, int(0.4 * S)))
    # gill cover, pectoral, the mouth up-turned at the snout
    d.line(sc(spline([(60, 84), (66, 104), (62, 124)], 8)), fill=(120, 130, 136, 255), width=int(1.0 * S))
    d.polygon(sc([(68, 108), (84, 102), (86, 114)]), fill=(220, 206, 140, 230))
    d.line(sc([(30, 104), (38, 103)]), fill=OL, width=int(1.0 * S))
    eye(d, 46, 94, 6.0, iris=(28, 26, 20, 255))
    # the jet: a spray of drops out of the snout, up and ahead
    for i in range(7):
        t = i / 6.0
        x, y = 26 - t * 14, 100 - t * 26
        r = 2.4 - t * 1.2
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(170, 210, 236, 230))
        d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x, y - r * 0.1)]), fill=(255, 255, 255, 255))
    return outlined(im)


def archer_top():
    rnd = random.Random(4174)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(112, 160), (96, 186), (104, 192), (112, 182), (120, 192), (128, 186), (112, 160)], 8)), fill=(200, 184, 110, 255))
    out = spline([(112, 36), (122, 52), (126, 84), (124, 120), (118, 150), (112, 164), (106, 150), (100, 120), (98, 84), (102, 52), (112, 36)], 10)
    d.polygon(sc(out), fill=(150, 168, 140, 255))
    for y, r in ((76, 6), (98, 7), (120, 6), (140, 4)):
        d.ellipse(sc([(112 - r, y - r * 0.9), (112 + r, y + r * 0.9)]), fill=(26, 26, 28, 230))
    for s in (-1, 1):
        d.polygon(sc([(112 + s * 12, 70), (112 + s * 26, 78), (112 + s * 14, 84)]), fill=(220, 206, 140, 230))
        eye(d, 112 + s * 9, 54, 4.2, iris=(28, 26, 20, 255))
    d.polygon(sc(spline([(108, 112), (112, 104), (116, 112), (114, 150), (110, 150)], 6)), fill=(214, 190, 96, 255))
    return outlined(im)


# ---------------------------------------------------------------- the ward leech
OLIVE = (98, 104, 52, 255)


def leech_side():
    rnd = random.Random(4175)
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(40, 150), (60, 110), (90, 78), (124, 74), (152, 98), (176, 140), (184, 152)], 12)
    ws = [12, 16, 22, 26, 26, 22, 16, 14]
    top, bot = tubei(spine, ws)
    d.polygon(sc(body_poly(top, bot)), fill=OLIVE)
    # the rings across
    for i in range(2, len(spine) - 2, 2):
        d.line(sc([top[i], bot[i]]), fill=(66, 70, 34, 200), width=int(0.7 * S))
    # two rust stripes down the back, dotted black
    for f in (0.22, 0.38):
        st = [(top[i][0] + (bot[i][0] - top[i][0]) * f, top[i][1] + (bot[i][1] - top[i][1]) * f) for i in range(len(spine))]
        d.line(sc(st[2:-2]), fill=(196, 96, 44, 255), width=int(2.2 * S), joint='curve')
        for x, y in st[4:-4:5]:
            d.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=(20, 18, 10, 255))
    # the belly paler
    shade(im, mask_of(body_poly([(bot[i][0], bot[i][1]) for i in range(len(spine))], [((top[i][0] + bot[i][0] * 3) / 4, (top[i][1] + bot[i][1] * 3) / 4) for i in range(len(spine))])), (170, 168, 96, 140), 2)
    d = ImageDraw.Draw(im)
    # suckers, front small, back broad, gripping the floor
    for (x, y), r in ((spine[0], 6.0), (spine[-1], 9.0)):
        d.ellipse(sc([(x - r, y - r * 0.45), (x + r, y + r * 0.45)]), fill=(74, 80, 38, 255), outline=(40, 42, 20, 255), width=int(0.8 * S))
        d.ellipse(sc([(x - r * 0.6, y - r * 0.2), (x + r * 0.6, y + r * 0.2)]), fill=(150, 70, 60, 255))
    # sheen
    d.line(sc([(x - 1.2, y - 1.6) for x, y in top[4:-4]]), fill=(170, 176, 110, 160), width=int(1.2 * S), joint='curve')
    return outlined(im)


def leech_top():
    rnd = random.Random(4176)
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(112, 34), (104, 70), (118, 110), (106, 150), (112, 186)], 12)
    ws = [8, 16, 22, 24, 22, 20]
    top, bot = tubei(spine, ws)
    d.polygon(sc(body_poly(top, bot)), fill=OLIVE)
    for i in range(1, len(spine) - 1, 2):
        d.line(sc([top[i], bot[i]]), fill=(66, 70, 34, 200), width=int(0.7 * S))
    for f in (0.3, 0.7):
        st = [(top[i][0] + (bot[i][0] - top[i][0]) * f, top[i][1] + (bot[i][1] - top[i][1]) * f) for i in range(len(spine))]
        d.line(sc(st[2:-2]), fill=(196, 96, 44, 255), width=int(2.4 * S), joint='curve')
        for x, y in st[4:-4:5]:
            d.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=(20, 18, 10, 255))
    mid = [((top[i][0] + bot[i][0]) / 2, (top[i][1] + bot[i][1]) / 2) for i in range(len(spine))]
    for x, y in mid[5:-5:4]:
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(20, 18, 10, 255))
    x, y = spine[-1]
    d.ellipse(sc([(x - 9, y - 7), (x + 9, y + 7)]), fill=(74, 80, 38, 255), outline=(40, 42, 20, 255), width=int(0.8 * S))
    x, y = spine[0]
    for k in range(5):
        d.ellipse(sc([(x - 3 + k * 1.5 - 0.4, y + 4 - 0.4), (x - 3 + k * 1.5 + 0.4, y + 4 + 0.4)]), fill=(20, 18, 10, 255))   # its eyes, a row of dots
    return outlined(im)


# ---------------------------------------------------------------- the honeyguide goby
AMBER = (206, 150, 60, 255)


def hexes(im, body_pts, size, rnd, x0, x1, y0, y1):
    lay = new(); ld = ImageDraw.Draw(lay)
    h = size * math.sqrt(3)
    row = 0
    y = y0
    while y < y1:
        x = x0 + (size * 1.5 if row % 2 else 0)
        while x < x1:
            pts = [(x + size * math.cos(math.pi / 3 * k), y + size * math.sin(math.pi / 3 * k)) for k in range(6)]
            col = lerp_c((236, 184, 70), (250, 214, 120), rnd.random())
            ld.polygon(sc(pts), fill=col + (255,), outline=(110, 66, 24, 255))
            ld.line(sc(pts + [pts[0]]), fill=(110, 66, 24, 255), width=max(1, int(0.7 * S)))
            x += size * 3
        y += h / 2
        row += 1
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask_of(body_pts)))
    im.alpha_composite(lay)


def goby_side():
    rnd = random.Random(4177)
    im = new(); d = ImageDraw.Draw(im)
    top = spline([(34, 112), (42, 92), (62, 84), (100, 88), (140, 94), (170, 104)], 10)
    bot = spline([(34, 114), (44, 128), (66, 134), (104, 132), (142, 122), (170, 110)], 10)
    # two dorsals, the tail, the joined belly fins
    d.polygon(sc(spline([(76, 88), (86, 70), (100, 72), (104, 90)], 8)), fill=(190, 130, 60, 255))
    d.polygon(sc(spline([(112, 90), (124, 74), (150, 80), (158, 98)], 8)), fill=(190, 130, 60, 255))
    d.polygon(sc(spline([(166, 104), (194, 88), (200, 106), (194, 124), (166, 110)], 8)), fill=(186, 124, 56, 255))
    for k in range(5):
        t = k / 4.0
        d.line(sc([(170, 107), (196, 92 + t * 28)]), fill=(120, 76, 30, 200), width=int(0.6 * S))
    body = body_poly(top, bot)
    d.polygon(sc(body), fill=AMBER)
    hexes(im, body, 4.6, rnd, 60, 170, 84, 134)
    shade(im, mask_of(spline([(40, 124), (70, 134), (110, 132), (150, 120), (110, 126), (70, 128)], 8)), (250, 232, 190, 140), 3)
    shade(im, mask_of(spline([(40, 92), (70, 86), (110, 90), (150, 98), (110, 94), (70, 92)], 8)), (110, 66, 24, 110), 3)
    d = ImageDraw.Draw(im)
    # the round head plain amber, a dark bar through the eye, the cheek
    d.line(sc(spline([(58, 88), (62, 110), (58, 130)], 8)), fill=(150, 96, 40, 255), width=int(1.0 * S))
    d.polygon(sc(spline([(60, 120), (74, 136), (90, 134), (76, 126)], 8)), fill=(206, 160, 90, 255))
    d.polygon(sc([(66, 108), (84, 102), (84, 116)]), fill=(200, 150, 80, 230))
    d.line(sc([(34, 113), (44, 115)]), fill=OL, width=int(1.0 * S))
    d.line(sc([(44, 84), (48, 108)]), fill=(70, 40, 20, 220), width=int(3.0 * S))
    eye(d, 46, 94, 6.4, iris=(40, 30, 16, 255))
    return outlined(im)


def goby_top():
    rnd = random.Random(4178)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(112, 156), (98, 184), (106, 190), (112, 182), (118, 190), (126, 184), (112, 156)], 8)), fill=(186, 124, 56, 255))
    out = spline([(112, 40), (126, 48), (132, 70), (128, 104), (120, 140), (112, 162), (104, 140), (96, 104), (92, 70), (98, 48), (112, 40)], 10)
    d.polygon(sc(out), fill=AMBER)
    hexes(im, out, 4.2, rnd, 90, 136, 74, 162)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):
        d.polygon(sc([(112 + s * 16, 78), (112 + s * 32, 84), (112 + s * 30, 98), (112 + s * 16, 92)]), fill=(200, 150, 80, 230))
        eye(d, 112 + s * 9, 52, 5.4, iris=(40, 30, 16, 255))
    d.polygon(sc(spline([(108, 86), (112, 80), (116, 86), (114, 104), (110, 104)], 6)), fill=(190, 130, 60, 255))
    d.polygon(sc(spline([(108, 112), (112, 106), (116, 112), (114, 140), (110, 140)], 6)), fill=(190, 130, 60, 255))
    return outlined(im)


save_all('Fish_Pit_BellSpider', spider_side(), spider_top(), flip=True)
save_all('Fish_Pit_OrchardArcher', archer_side(), archer_top(), flip=True)
save_all('Fish_Pit_WardLeech', leech_side(), leech_top(), flip=True)
save_all('Fish_Pit_HoneyguideGoby', goby_side(), goby_top(), flip=True)
print('ok')
