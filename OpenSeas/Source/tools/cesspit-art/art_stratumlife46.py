# The stratum's new life, XLVI (PitStratumLifeXLVI.cs): four creatures by day.
#   Fish_Pit_SulphurEel    a little yellow eel with a blunt friendly face, black eyes, darker speckles, a soft fin all round
#   Fish_Pit_SilverDollar  a round flat mirror-silver fish with red-edged fins, the sides reflecting a blue-and-dark world
#   Fish_Pit_Nudibranch    a soft slug striped violet and gold, two horns, a frill of orange-tipped gills on its back
#   Fish_Pit_Abalone       an ear-shaped shell, rough grey-green with a row of holes, a rainbow lip, the foot showing
#   python art_stratumlife46.py <OpenSeas Textures>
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


def nosed(spine, ws, nose=0.14):
    # tubei's widths, with the head end rounded off instead of cut square
    n = len(spine); out = []
    for i in range(n):
        f = i / max(1, n - 1) * (len(ws) - 1); k = min(int(f), len(ws) - 2)
        w = ws[k] + (ws[k + 1] - ws[k]) * (f - k)
        t = i / max(1, n - 1)
        out.append(w * math.sqrt(max(0.0, 1.0 - (1.0 - min(1.0, t / nose)) ** 2)))
    return tube(spine, out)


def side_body(spine, ws):
    top, bot = nosed(spine, ws)
    return top, bot, poly(top, bot)


def top_fish(L, ws, col, cold, fins, rnd, eyes=None, eyecol=(40, 30, 20, 255)):
    """A fish from above, head at the top: a body along the middle with the widths ws, side fins as given."""
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    spine = [(cx, 112 - L / 2 + t * L / 30) for t in range(31)]
    top, bot = nosed(spine, ws, 0.1)
    body = poly(top, bot)
    fl = new(); fd = ImageDraw.Draw(fl)
    for f in fins: fd.polygon(sc(f), fill=cold)
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=col)
    g = new(); ImageDraw.Draw(g).line(sc([(cx, 112 - L / 2), (cx, 112 + L / 2)]), fill=cold, width=int(6 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    if eyes:
        for (x, y, r) in eyes: eye(od, x, y, r, iris=eyecol)
    return out


def glowdot(im, x, y, r, col, blur):
    g = new(); ImageDraw.Draw(g).ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


# ---- the sulphur eel
SE, SEL, SED = (232, 200, 60, 255), (252, 236, 140, 255), (170, 130, 30, 255)


def eel_side():
    im = new(); rnd = random.Random(4611)
    spine = spline([(204, 104), (180, 98), (150, 104), (118, 116), (86, 120), (54, 112), (24, 104), (6, 108)], 8)
    top, bot, body = side_body(spine, [26, 28, 26, 22, 18, 12, 6, 2])
    if sum(y for x, y in top) > sum(y for x, y in bot): top, bot = bot, top
    fl = new(); fd = ImageDraw.Draw(fl)
    ft = [(x, y - 5) for x, y in top[int(len(top) * 0.3):]]; fb = [(x, y + 4) for x, y in bot[int(len(bot) * 0.5):]]
    fd.polygon(sc(ft + [(4, 108)] + top[int(len(top) * 0.3):][::-1]), fill=SED)
    fd.polygon(sc(fb + [(4, 108)] + bot[int(len(bot) * 0.5):][::-1]), fill=SED)
    fd.polygon(sc(spline([(178, 110), (168, 122), (160, 118), (170, 108)], 6)), fill=SE)
    im.alpha_composite(outlined(fl, 0.8))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=SE)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc(top), fill=SED, width=int(8 * S)); gd.line(sc(bot), fill=SEL, width=int(8 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(3 * S)), body))
    sp = new(); spd = ImageDraw.Draw(sp)
    for k in range(50):
        x, y = rnd.uniform(20, 196), rnd.uniform(90, 128)
        r = rnd.uniform(0.6, 1.4)
        spd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(150, 104, 20, 200))
    im.alpha_composite(clip_to(sp, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc(spline([(216, 106), (210, 110), (202, 110)], 6)), fill=OL, width=int(1.2 * S))      # a little smile
    eye(od, 202, 98, 3.4, iris=(20, 16, 10, 255))
    return out


def eel_top(rnd):
    fins = [spline([(112 - 10, 52), (112 - 22, 62), (112 - 16, 68), (112 - 8, 60)], 6), spline([(112 + 10, 52), (112 + 22, 62), (112 + 16, 68), (112 + 8, 60)], 6)]
    return top_fish(200, [22, 24, 22, 20, 16, 12, 8, 4, 1], SE, SED, fins, rnd, eyes=[(112 - 7, 22, 2.6), (112 + 7, 22, 2.6)], eyecol=(20, 16, 10, 255))


# ---- the silver dollar
def dollar_side():
    im = new()
    cx, cy = 116, 110
    body = blob(cx, cy, 62, 58, 120)
    fl = new(); fd = ImageDraw.Draw(fl)
    fd.polygon(sc(spline([(96, 56), (70, 40), (54, 70), (74, 70)], 6)), fill=(200, 60, 60, 255))           # dorsal, red edged
    fd.polygon(sc(spline([(96, 164), (70, 182), (54, 152), (74, 150)], 6)), fill=(200, 60, 60, 255))
    fd.polygon(sc([(58, 110), (30, 86), (36, 110), (30, 134)]), fill=(196, 200, 206, 255))
    im.alpha_composite(outlined(fl, 0.9))
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=(196, 202, 210, 255))
    # the mirror: what it reflects, a dark sea above and the pale floor below, and a bright window
    g = new(); gd = ImageDraw.Draw(g)
    gd.rectangle(sc([(40, 40), (190, 100)]), fill=(70, 96, 130, 255))
    gd.rectangle(sc([(40, 100), (190, 180)]), fill=(226, 230, 236, 255))
    gd.ellipse(sc([(86, 70), (150, 104)]), fill=(250, 252, 255, 255))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(6 * S)), body))
    sh = new(); ImageDraw.Draw(sh).line(sc([(70, 74), (150, 150)]), fill=(255, 255, 255, 140), width=int(6 * S))
    im.alpha_composite(clip_to(sh.filter(ImageFilter.GaussianBlur(4 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.arc(sc([(150, 70), (196, 150)]), 110, 250, fill=(140, 146, 156, 255), width=int(1.2 * S))            # the gill cover
    od.line(sc([(176, 118), (172, 122)]), fill=OL, width=int(1.2 * S))
    eye(od, 162, 96, 7, iris=(30, 30, 40, 255))
    od.arc(sc([(155, 89), (169, 103)]), 200, 340, fill=(200, 60, 60, 255), width=int(1.2 * S))
    return out


def dollar_top(rnd):
    fins = [spline([(112 - 4, 70), (112 - 18, 86), (112 - 14, 94), (112 - 4, 84)], 6), spline([(112 + 4, 70), (112 + 18, 86), (112 + 14, 94), (112 + 4, 84)], 6), [(112, 150), (112 - 14, 170), (112 + 14, 170)]]
    return top_fish(110, [10, 16, 20, 18, 12, 4], (196, 202, 210, 255), (150, 156, 166, 255), fins, rnd, eyes=[(112 - 7, 74, 4), (112 + 7, 74, 4)], eyecol=(30, 30, 40, 255))


# ---- the nudibranch
NV, NG, NW = (130, 70, 190, 255), (240, 190, 50, 255), (250, 246, 236, 255)


def nudi_body(L, W_, cy, cx0):
    spine = [(cx0 + t * L / 30, cy) for t in range(31)]
    ws = [W_ * (0.5 + 0.5 * math.sin(min(1, t / 30 * 1.3) * math.pi * 0.95)) if t < 29 else 2 for t in range(31)]
    return spine, tubei(spine, [W_ * 0.6, W_, W_, W_ * 0.9, W_ * 0.6, 3])


def nudi_side():
    im = new()
    spine = spline([(204, 118), (170, 114), (120, 116), (70, 120), (24, 126)], 8)
    top, bot = nosed(spine, [30, 34, 32, 22, 6], 0.18)
    if sum(y for x, y in top) > sum(y for x, y in bot): top, bot = bot, top
    body = poly(top, bot)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=NV)
    st = new(); sd = ImageDraw.Draw(st)
    sd.line(sc([(x, y + 2) for x, y in top]), fill=NG, width=int(3 * S))                                 # gold stripes
    sd.line(sc([(x, y - 3) for x, y in bot]), fill=NG, width=int(3 * S))
    sd.line(sc(spine), fill=NW, width=int(2 * S))
    im.alpha_composite(clip_to(st, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for (x, s) in ((196, 1), (186, -1)):                                                                 # the horns
        od.line(sc([(x, 104), (x + 6 * s, 84)]), fill=OL, width=int(4 * S)); od.line(sc([(x, 104), (x + 6 * s, 84)]), fill=NV, width=int(2.4 * S))
        od.ellipse(sc([(x + 6 * s - 2.5, 81), (x + 6 * s + 2.5, 87)]), fill=NG, outline=OL)
    gl = new(); gd = ImageDraw.Draw(gl)                                                                   # the gill frill
    for k in range(9):
        a = math.radians(-90 + (k - 4) * 18)
        x0, y0 = 66, 110
        x1, y1 = x0 + math.cos(a) * 22, y0 + math.sin(a) * 22
        gd.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int(3.6 * S)); gd.line(sc([(x0, y0), (x1, y1)]), fill=NW, width=int(2 * S))
        gd.ellipse(sc([(x1 - 2.4, y1 - 2.4), (x1 + 2.4, y1 + 2.4)]), fill=(240, 130, 40, 255), outline=OL)
    out.alpha_composite(gl)
    return out


def nudi_top(rnd):
    im = new()
    spine = [(112, 30 + t * 5.5) for t in range(31)]
    top, bot = nosed(spine, [34, 44, 46, 40, 26, 6], 0.14)
    body = poly(top, bot)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=NV)
    st = new(); sd = ImageDraw.Draw(st)
    sd.line(sc([(x + (3 if x < 112 else -3), y) for x, y in top]), fill=NG, width=int(4 * S))
    sd.line(sc([(x + (3 if x < 112 else -3), y) for x, y in bot]), fill=NG, width=int(4 * S))
    sd.line(sc(spine), fill=NW, width=int(3 * S))
    im.alpha_composite(clip_to(st, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        od.line(sc([(112 + s * 8, 36), (112 + s * 16, 16)]), fill=OL, width=int(4 * S)); od.line(sc([(112 + s * 8, 36), (112 + s * 16, 16)]), fill=NV, width=int(2.4 * S))
        od.ellipse(sc([(112 + s * 16 - 3, 12), (112 + s * 16 + 3, 19)]), fill=NG, outline=OL)
    for k in range(10):
        a = k * math.pi / 5
        x1, y1 = 112 + math.cos(a) * 14, 160 + math.sin(a) * 14
        od.line(sc([(112, 160), (x1, y1)]), fill=OL, width=int(3.6 * S)); od.line(sc([(112, 160), (x1, y1)]), fill=NW, width=int(2 * S))
        od.ellipse(sc([(x1 - 2.6, y1 - 2.6), (x1 + 2.6, y1 + 2.6)]), fill=(240, 130, 40, 255), outline=OL)
    return out


# ---- the abalone
def abalone(rnd, side):
    im = new()
    cx, cy = 112, 112
    if side:   # from the side: the shell low, the foot and tentacle fringe under it
        foot = blob(cx, cy + 20, 74, 18, 80)
        d = ImageDraw.Draw(im)
        d.polygon(sc(foot), fill=(196, 170, 120, 255), outline=OL)
        for k in range(26):
            x = cx - 70 + k * 5.6
            d.line(sc([(x, cy + 30), (x + rnd.uniform(-2, 2), cy + 40)]), fill=(90, 80, 60, 255), width=int(1.4 * S))
        shell = spline([(cx - 84, cy + 16), (cx - 70, cy - 20), (cx - 10, cy - 46), (cx + 60, cy - 36), (cx + 88, cy + 4), (cx + 80, cy + 18)], 10)
        d.polygon(sc(shell), fill=(110, 124, 100, 255), outline=OL)
        lip = spline([(cx - 84, cy + 16), (cx, cy + 22), (cx + 80, cy + 18)], 10)
        d.line(sc(lip), fill=OL, width=int(4.4 * S))
        for k, c in enumerate([(120, 200, 190), (150, 130, 210), (220, 170, 200), (130, 210, 150)]):
            d.line(sc([(x, y - 1.4 + k * 0.8) for x, y in lip]), fill=c + (255,), width=int(1.0 * S))
        for k in range(6):                                                                                 # the row of holes
            x = cx + 70 - k * 18; y = cy - 30 + abs(k - 2) * 3
            d.ellipse(sc([(x - 3, y - 2), (x + 3, y + 2)]), fill=(40, 40, 36, 255), outline=OL)
    else:      # from above: the ear-shaped shell, rough, with its whorl at one end
        shell = blob(cx, cy, 70, 52, 120, wob=lambda a: 1 + 0.06 * math.sin(a * 3))
        d = ImageDraw.Draw(im)
        d.polygon(sc(shell), fill=(110, 124, 100, 255), outline=OL)
        g = new(); gd = ImageDraw.Draw(g)
        for k in range(10):
            r = 8 + k * 7
            gd.arc(sc([(cx + 40 - r, cy - 16 - r * 0.8), (cx + 40 + r, cy - 16 + r * 0.8)]), 90, 300, fill=(80, 94, 74, 255), width=int(2 * S))
        im.alpha_composite(clip_to(g, shell))
        mo = new(); md = ImageDraw.Draw(mo)
        for k in range(60):
            x, y = cx + rnd.uniform(-60, 60), cy + rnd.uniform(-44, 44)
            r = rnd.uniform(1, 3.4)
            md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(150, 104, 90, 160) if rnd.random() < 0.5 else (70, 90, 70, 160))
        im.alpha_composite(clip_to(mo, shell))
        d = ImageDraw.Draw(im)
        for k in range(7):
            a = math.radians(200 + k * 14)
            x, y = cx + math.cos(a) * 56, cy + math.sin(a) * 40
            d.ellipse(sc([(x - 3.2, y - 2.4), (x + 3.2, y + 2.4)]), fill=(36, 36, 32, 255), outline=OL)
        rim = [p for p in shell]
        for k, c in enumerate([(120, 200, 190), (150, 130, 210), (220, 170, 200)]):                         # the rainbow lip showing at the edge
            d.line(sc(rim[60:100]), fill=c + (255,), width=int((3 - k) * S))
    return outlined(im, 1.0)


r = random.Random(546)
save_all('Fish_Pit_SulphurEel', eel_side(), eel_top(r))
save_all('Fish_Pit_SilverDollar', dollar_side(), dollar_top(r))
save_all('Fish_Pit_Nudibranch', nudi_side(), nudi_top(r))
save_all('Fish_Pit_Abalone', abalone(r, True), abalone(r, False))
print('ok')
