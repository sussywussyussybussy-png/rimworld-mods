# The stratum's new life, XXXVIII (14 Dec): four new creatures of the cesspit, all by night.
#   Fish_Pit_PinsetterCrab     a pinsetter crab of the drowned bowling alley: a squat crab white as a pin, two red stripes
#                              round its middle, a pin held up in one claw; side on, and from above
#   Fish_Pit_ForecastFlounder  a forecast flounder of the drowned weather station: a big flat grey flounder, both eyes on
#                              top, the shipping forecast's sea areas drawn on its back in fine dark lines; two ways
#   Fish_Pit_OilCanPuffer      an oil-can puffer of the drowned motor garage: a round tin-grey puffer, riveted seam, a long
#                              thin spout of a snout, a thumb-lever fin on top; side on, and from above
#   Fish_Pit_CaulkingEel       a caulking eel of the drowned boatyard: a thin black tarry eel, glossy, a wisp of pale
#                              oakum caught on its snout, drips of tar; side on, and from above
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



# ---- the pinsetter crab
PW, PWD, PR = (244, 242, 236, 255), (196, 192, 184, 255), (214, 40, 40, 255)


def pin(d, x, y, s, a=0.0):
    def R(u, v): return (x + u * math.cos(a) - v * math.sin(a), y + u * math.sin(a) + v * math.cos(a))
    shape = [R(0, -14 * s), R(3 * s, -12 * s), R(2.4 * s, -7 * s), R(1.6 * s, -5 * s), R(5 * s, 4 * s), R(3.6 * s, 12 * s), R(-3.6 * s, 12 * s), R(-5 * s, 4 * s), R(-1.6 * s, -5 * s), R(-2.4 * s, -7 * s), R(-3 * s, -12 * s)]
    d.polygon(sc(shape), fill=PW, outline=OL)
    for v in (-6.2, -4.4): d.line(sc([R(-1.8 * s, v * s), R(1.8 * s, v * s)]), fill=PR, width=int(1.2 * S))


def crab_side():
    im = new(); d = ImageDraw.Draw(im)
    for k in range(4):                                                                                               # the legs
        x = 70 + k * 22
        d.line(sc([(x, 120), (x - 12, 140), (x - 8, 170)]), fill=OL, width=int(4.4 * S), joint='curve')
        d.line(sc([(x, 120), (x - 12, 140), (x - 8, 170)]), fill=PWD, width=int(2.8 * S), joint='curve')
    shell = spline([(50, 124), (64, 92), (112, 78), (160, 92), (176, 124), (112, 132)], 10)
    d.polygon(sc(shell), fill=PW)
    g = new(); gd = ImageDraw.Draw(g)
    gd.rectangle(sc([(90, 70), (100, 140)]), fill=PR); gd.rectangle(sc([(110, 70), (120, 140)]), fill=PR)               # the red stripes round its middle
    gd.polygon(sc(spline([(60, 120), (112, 126), (170, 120), (112, 132)], 6)), fill=PWD)
    im.alpha_composite(clip_to(g, shell))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    claw = [(170, 112), (190, 96), (198, 76)]                                                                       # the claw up, holding a pin
    od.line(sc(claw), fill=OL, width=int(6 * S), joint='curve'); od.line(sc(claw), fill=PW, width=int(4 * S), joint='curve')
    od.polygon(sc(spline([(194, 80), (206, 64), (214, 72), (204, 86)], 6)), fill=PW, outline=OL)
    pin(od, 208, 50, 1.2, 0.3)
    for k in (0, 1):
        od.line(sc([(150 + k * 10, 92), (152 + k * 10, 74)]), fill=OL, width=int(1.6 * S))
        eye(od, 152 + k * 10, 72, 3.2, iris=(20, 20, 20, 255))
    return out


def crab_top():
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 120
    for s in (-1, 1):
        for k in range(4):
            y = cy - 12 + k * 14
            leg = [(cx + s * 34, y), (cx + s * 58, y - 6), (cx + s * 74, y + 10)]
            d.line(sc(leg), fill=OL, width=int(4.4 * S), joint='curve'); d.line(sc(leg), fill=PWD, width=int(2.8 * S), joint='curve')
    shell = blob(cx, cy, 44, 36)
    d.polygon(sc(shell), fill=PW)
    g = new(); gd = ImageDraw.Draw(g)
    gd.rectangle(sc([(cx - 50, cy - 8), (cx + 50, cy - 2)]), fill=PR); gd.rectangle(sc([(cx - 50, cy + 6), (cx + 50, cy + 12)]), fill=PR)
    im.alpha_composite(clip_to(g, shell))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        arm = [(cx + s * 26, cy - 28), (cx + s * 40, cy - 52), (cx + s * 30, cy - 70)]
        od.line(sc(arm), fill=OL, width=int(6 * S), joint='curve'); od.line(sc(arm), fill=PW, width=int(4 * S), joint='curve')
        od.polygon(sc(blob(cx + s * 30, cy - 76, 9, 7)), fill=PW, outline=OL)
        eye(od, cx + s * 9, cy - 36, 3.2, iris=(20, 20, 20, 255))
    pin(od, cx - 30, cy - 92, 1.1, -0.2)
    return out


# ---- the forecast flounder
FG, FGD, FGL, INK = (150, 146, 136, 255), (110, 106, 98, 255), (186, 182, 170, 255), (40, 44, 56, 255)


def flounder(ang):
    im = new(); d = ImageDraw.Draw(im)
    def R(pts): return [(112 + (x - 112) * math.cos(ang) - (y - 112) * math.sin(ang), 112 + (x - 112) * math.sin(ang) + (y - 112) * math.cos(ang)) for x, y in pts]
    d.polygon(sc(R(spline([(112, 186), (86, 214), (112, 204), (138, 214), (112, 186)], 6))), fill=FGD)              # the tail
    body = R(spline([(112, 22), (150, 40), (178, 90), (172, 140), (140, 180), (112, 190), (84, 180), (52, 140), (46, 90), (74, 40), (112, 22)], 10))
    d.polygon(sc(body), fill=FG)
    fringe = R(spline([(112, 14), (160, 34), (190, 90), (182, 146), (144, 190), (112, 198), (80, 190), (42, 146), (34, 90), (64, 34), (112, 14)], 10))
    g0 = new(); ImageDraw.Draw(g0).polygon(sc(fringe), fill=FGD)
    im = Image.alpha_composite(g0, im); d = ImageDraw.Draw(im)
    g = new(); gd = ImageDraw.Draw(g)
    rnd = random.Random(5301)
    gd.polygon(sc(R(blob(100, 80, 40, 30))), fill=FGL)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(8 * S)), body))
    m = new(); md = ImageDraw.Draw(m)                                                                                # the sea areas, in fine ink lines
    for pts in ([(56, 80), (100, 70), (120, 96), (176, 84)], [(52, 120), (96, 118), (110, 150), (168, 130)], [(100, 30), (100, 70)], [(120, 96), (118, 186)],
                [(96, 118), (82, 176)], [(140, 50), (150, 86)], [(150, 86), (138, 128)]):
        md.line(sc(R(spline(pts, 6))), fill=INK[:3] + (180,), width=int(0.9 * S))
    for x, y in [(80, 58), (130, 66), (78, 100), (140, 108), (70, 146), (104, 168), (146, 152), (108, 130)]:        # the names, tiny capitals
        for j in range(5): md.line(sc(R([(x - 7 + j * 3, y - 1.2), (x - 5.4 + j * 3, y + 1.2)])), fill=INK[:3] + (150,), width=int(1.2 * S))
    im.alpha_composite(clip_to(m, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for (x, y) in ((98, 46), (118, 40)): ex, ey = R([(x, y)])[0]; eye(od, ex, ey, 4.2, iris=(30, 30, 30, 255))
    mx, my = R([(132, 32)])[0]
    od.line(sc([(mx - 5, my - 2), (mx + 4, my + 3)]), fill=OL, width=int(1.4 * S))
    return out


# ---- the oil-can puffer
TN, TND, TNL = (156, 160, 166, 255), (106, 110, 116, 255), (210, 214, 220, 255)


def puffer_side():
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(58, 112), (30, 92), (34, 112), (30, 132), (58, 114)], 6)), fill=TND)
    d.polygon(sc([(140, 104), (214, 86), (216, 92), (140, 118)]), fill=TN)                                              # the long thin spout
    body = blob(110, 116, 56, 52)
    d.polygon(sc(body), fill=TN)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(blob(94, 96, 28, 20)), fill=TNL)
    gd.polygon(sc(blob(120, 150, 50, 22)), fill=TND)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(6 * S)), body))
    r_ = new(); rd = ImageDraw.Draw(r_)
    rd.line(sc([(56, 120), (164, 112)]), fill=TND, width=int(1.6 * S))                                               # the seam, riveted
    for k in range(10):
        x = 60 + k * 11; y = 120 - k * 0.8
        rd.ellipse(sc([(x - 1.4, y - 1.4 - 4), (x + 1.4, y + 1.4 - 4)]), fill=TNL, outline=TND)
    for k in range(26):                                                                                               # the tin spines, flat now
        t = k / 26 * 6.283
        x, y = 110 + math.cos(t) * 50, 116 + math.sin(t) * 46
        rd.line(sc([(x, y), (x + math.cos(t) * 4, y + math.sin(t) * 4)]), fill=TND, width=int(1 * S))
    im.alpha_composite(clip_to(r_, body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc([(104, 66), (98, 44), (120, 40), (118, 64)]), fill=TN, outline=OL)                                    # the thumb-lever fin
    od.ellipse(sc([(212, 84), (220, 94)]), fill=(200, 170, 80, 255), outline=OL)                                       # a drop of oil at the tip
    eye(od, 146, 98, 5.4, iris=(30, 30, 30, 255))
    return out


def puffer_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 166), (cx - 22, 196), (cx, 188), (cx + 22, 196), (cx, 166)], 6)), fill=TND)
    d.polygon(sc([(cx - 5, 70), (cx - 3, 8), (cx + 3, 8), (cx + 5, 70)]), fill=TN)
    body = blob(cx, 118, 52, 54)
    d.polygon(sc(body), fill=TN)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(blob(cx - 14, 100, 22, 24)), fill=TNL)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(6 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc([(cx, 70), (cx, 168)]), fill=TND, width=int(1.6 * S))
    od.polygon(sc([(cx - 6, 110), (cx - 6, 140), (cx + 6, 140), (cx + 6, 110)]), fill=TN, outline=OL)
    od.ellipse(sc([(cx - 4, 2), (cx + 4, 10)]), fill=(200, 170, 80, 255), outline=OL)
    for s in (-1, 1): eye(od, cx + s * 30, 86, 4.4, iris=(30, 30, 30, 255))
    return out


# ---- the caulking eel
TR, TRL, OAK = (30, 26, 24, 255), (110, 100, 92, 255), (222, 206, 166, 255)


def caulk(spine, view):
    im = new(); d = ImageDraw.Draw(im)
    n = len(spine)
    ws = [8 - 5.5 * (i / (n - 1)) ** 1.3 for i in range(n)]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(body), fill=TR)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(x, y - 3) for x, y in spine]), fill=TRL, width=int(1.6 * S))                                          # the gloss of the tar
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(0.8 * S)), body))
    out = outlined(im, 0.9)
    od = ImageDraw.Draw(out)
    rnd = random.Random(5401)
    for k in range(4):                                                                                               # drips of tar
        i = rnd.randint(8, n - 8); x, y = spine[i]
        if view == 'side': od.polygon(sc([(x - 2, y + ws[i] - 1), (x + 2, y + ws[i] - 1), (x, y + ws[i] + 6)]), fill=TR)
    hx, hy = spine[0]; px, py = spine[2]
    a = math.atan2(hy - py, hx - px)
    for k in range(7):                                                                                               # a wisp of oakum on its snout
        t = a + rnd.uniform(-0.9, 0.9)
        L = rnd.uniform(6, 12)
        sx, sy = hx + math.cos(a) * 2, hy + math.sin(a) * 2
        od.line(sc(spline([(sx, sy), (sx + math.cos(t) * L * 0.5 + rnd.uniform(-2, 2), sy + math.sin(t) * L * 0.5 + rnd.uniform(-2, 2)), (sx + math.cos(t) * L, sy + math.sin(t) * L)], 4)), fill=OAK, width=int(0.9 * S))
    if view == 'side': eye(od, hx - 6, hy - 2, 2.6, iris=(200, 160, 60, 255))
    else:
        for s in (-1, 1): eye(od, hx + s * 4, hy + 7, 2.2, iris=(200, 160, 60, 255))
    return out


def caulk_side():
    return caulk(spline([(204, 104), (176, 112), (148, 104), (118, 116), (88, 108), (60, 118), (36, 112), (18, 120)], 10), 'side')


def caulk_top():
    return caulk(spline([(112, 16), (100, 46), (122, 82), (102, 118), (122, 152), (106, 186), (114, 212)], 10), 'top')


save_all('Fish_Pit_PinsetterCrab', crab_side(), crab_top())
# (redrawn in art_redraw590.py) save_all('Fish_Pit_ForecastFlounder', flounder(math.pi / 2), flounder(0.0))
save_all('Fish_Pit_OilCanPuffer', puffer_side(), puffer_top())
save_all('Fish_Pit_CaulkingEel', caulk_side(), caulk_top())
print('ok')
