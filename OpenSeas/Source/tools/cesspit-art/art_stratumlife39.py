# The stratum's new life, XXXIX (14 Dec): four new creatures of the cesspit, all by night.
#   Fish_Pit_MillstoneRay  a millstone ray of the drowned watermill: a round grey ray, its back cut in furrows from the
#                          middle out like a millstone's dressing, a hole in the middle, a short tail; two ways
#   Fish_Pit_CreamSkimmer  a cream skimmer of the drowned dairy: a flat pale fish the colour of top-of-the-milk with a
#                          long lower jaw like a skimming ladle, holes and all; side on, and from above
#   Fish_Pit_SplicingEel   a splicing eel of the drowned ropewalk: a long brown eel laid up in three strands like a
#                          hawser, its snout frayed into hemp; side on, and from above
#   Fish_Pit_SmokerFish    a smoker fish of the drowned apiary: a little round tin fish with pleated bellows sides and a
#                          spout of a snout trailing cool white smoke; side on, and from above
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



# ---- the millstone ray
MG, MGD, MGL = (150, 148, 142, 255), (96, 94, 90, 255), (196, 194, 186, 255)


def millray(ang):
    im = new(); d = ImageDraw.Draw(im)
    def R(pts): return [(112 + (x - 112) * math.cos(ang) - (y - 112) * math.sin(ang), 112 + (x - 112) * math.sin(ang) + (y - 112) * math.cos(ang)) for x, y in pts]
    tail = R([(112, 170), (112, 214)])
    d.line(sc(tail), fill=OL, width=int(5 * S)); d.line(sc(tail), fill=MGD, width=int(3 * S))
    disc = R(blob(112, 104, 72, 68))
    d.polygon(sc(disc), fill=MG)
    g = new(); gd = ImageDraw.Draw(g)
    rnd = random.Random(5501)
    for x, y in [(rnd.uniform(40, 184), rnd.uniform(36, 172)) for _ in range(120)]:                                 # the grit of it
        qx, qy = R([(x, y)])[0]
        gd.ellipse(sc([(qx - 0.8, qy - 0.8), (qx + 0.8, qy + 0.8)]), fill=rnd.choice([MGD, MGL]))
    for k in range(10):                                                                                              # the furrows, the dressing
        a0 = k * math.pi / 5
        for j in range(4):
            a = a0 + j * 0.13
            p0 = (112 + math.cos(a) * 14, 104 + math.sin(a) * 13)
            p1 = (112 + math.cos(a + 0.35) * 70, 104 + math.sin(a + 0.35) * 66)
            gd.line(sc(R([p0, p1])), fill=MGD if j == 0 else MGD[:3] + (120,), width=int((1.8 if j == 0 else 1.0) * S))
    im.alpha_composite(clip_to(g, disc))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    hx, hy = R([(112, 104)])[0]
    od.ellipse(sc([(hx - 8, hy - 8), (hx + 8, hy + 8)]), fill=(30, 28, 26, 255), outline=OL)                        # the hole in the middle
    for s in (-1, 1): ex, ey = R([(112 + s * 16, 52)])[0]; eye(od, ex, ey, 3.2, iris=(30, 30, 30, 255))
    return out


# ---- the cream skimmer
CR, CRD, CRL = (240, 232, 206, 255), (200, 188, 156, 255), (255, 252, 240, 255)


def skim_side():
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(50, 110), (22, 88), (28, 110), (22, 132), (50, 112)], 6)), fill=CRD)
    body = spline([(48, 110), (80, 92), (140, 88), (176, 98), (182, 114), (150, 124), (90, 126), (50, 112)], 10)
    d.polygon(sc(body), fill=CR)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(spline([(60, 104), (120, 92), (176, 102), (120, 100)], 6)), fill=CRL)
    gd.polygon(sc(spline([(60, 118), (120, 128), (176, 112), (120, 120)], 6)), fill=CRD)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(4 * S)), body))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    ladle = [(150, 122), (196, 132), (214, 124), (220, 132), (212, 144), (190, 142), (148, 128)]                      # the long lower jaw, a skimming ladle
    od.polygon(sc(ladle), fill=CRD, outline=OL)
    od.ellipse(sc([(194, 126), (218, 144)]), fill=CR, outline=OL, width=int(0.9 * S))
    for x, y in ((200, 132), (206, 136), (212, 132), (204, 140), (210, 140)):
        od.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=OL)
    od.polygon(sc(spline([(110, 92), (120, 72), (140, 74), (146, 90)], 6)), fill=CRD, outline=OL)
    eye(od, 168, 104, 3.6, iris=(40, 40, 60, 255))
    return out


def skim_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 172), (cx - 22, 204), (cx, 196), (cx + 22, 204), (cx, 172)], 6)), fill=CRD)
    body = spline([(cx, 44), (cx + 18, 70), (cx + 22, 120), (cx + 10, 170), (cx, 178), (cx - 10, 170), (cx - 22, 120), (cx - 18, 70), (cx, 44)], 10)
    d.polygon(sc(body), fill=CR)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc([(cx - 4, 50), (cx - 4, 22), (cx + 4, 22), (cx + 4, 50)]), fill=CRD, outline=OL)
    od.ellipse(sc([(cx - 12, 4), (cx + 12, 26)]), fill=CR, outline=OL, width=int(0.9 * S))
    for x, y in ((cx - 5, 12), (cx + 5, 12), (cx, 18)): od.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=OL)
    for s in (-1, 1): eye(od, cx + s * 12, 62, 3.2, iris=(40, 40, 60, 255))
    return out


# ---- the splicing eel
HB_, HBD, HBL, HMP = (150, 110, 64, 255), (100, 70, 38, 255), (196, 160, 104, 255), (214, 190, 140, 255)


def splice(spine, view):
    im = new(); d = ImageDraw.Draw(im)
    n = len(spine)
    ws = [9 - 5 * (i / (n - 1)) for i in range(n)]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(body), fill=HB_)
    g = new(); gd = ImageDraw.Draw(g)
    for i in range(0, n - 1):                                                                                        # the three strands, laid up
        x, y = spine[i]; x2, y2 = spine[i + 1]
        a = math.atan2(y2 - y, x2 - x); nx, ny = -math.sin(a), math.cos(a)
        if i % 3 == 0:
            w = ws[i]
            gd.line(sc([(x - nx * w - math.cos(a) * 3, y - ny * w - math.sin(a) * 3), (x + nx * w + math.cos(a) * 3, y + ny * w + math.sin(a) * 3)]), fill=HBD, width=int(1.4 * S))
            gd.line(sc([(x - nx * w * 0.6, y - ny * w * 0.6 - 1), (x + nx * w * 0.2 + math.cos(a) * 2, y + ny * w * 0.2 + math.sin(a) * 2 - 1)]), fill=HBL, width=int(1.2 * S))
    im.alpha_composite(clip_to(g, body))
    out = outlined(im, 0.9)
    od = ImageDraw.Draw(out)
    hx, hy = spine[0]; px, py = spine[2]
    a = math.atan2(hy - py, hx - px)
    rnd = random.Random(5601)
    for k in range(9):                                                                                               # the snout, frayed out into hemp
        t = a + rnd.uniform(-0.6, 0.6); L = rnd.uniform(5, 10)
        od.line(sc([(hx, hy), (hx + math.cos(t) * L, hy + math.sin(t) * L)]), fill=HMP, width=int(0.8 * S))
    if view == 'side': eye(od, hx - 8, hy - 3, 2.8, iris=(30, 30, 30, 255))
    else:
        for s in (-1, 1): eye(od, hx + s * 5, hy + 8, 2.4, iris=(30, 30, 30, 255))
    return out


def splice_side():
    return splice(spline([(200, 110), (170, 102), (140, 112), (110, 120), (80, 110), (50, 116), (24, 112)], 10), 'side')


def splice_top():
    return splice(spline([(112, 22), (100, 56), (122, 92), (102, 128), (120, 164), (108, 204)], 10), 'top')


# ---- the smoker fish
SM, SMD, SML, SMK = (150, 150, 146, 255), (100, 100, 96, 255), (200, 200, 196, 255), (236, 236, 240)


def smoke_trail(im, pts):
    s_ = new(); sd = ImageDraw.Draw(s_)
    for k, (x, y) in enumerate(pts):
        r = 3 + k * 1.2
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SMK + (max(0, 150 - k * 12),))
    im.alpha_composite(s_.filter(ImageFilter.GaussianBlur(2.5 * S)))


def smoker_side():
    im = new()
    smoke_trail(im, [(188 + k * 2, 82 - k * 6 + math.sin(k) * 3) for k in range(12)])
    lay = new(); d = ImageDraw.Draw(lay)
    d.polygon(sc(spline([(54, 112), (28, 94), (32, 112), (28, 130), (54, 114)], 6)), fill=SMD)
    body = blob(110, 112, 56, 48)
    d.polygon(sc(body), fill=SM)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(-4, 5):                                                                                           # the bellows, pleated
        x = 110 + k * 10
        gd.line(sc([(x, 70), (x + 4, 112), (x, 154)]), fill=SMD, width=int(1.6 * S))
        gd.line(sc([(x + 2, 72), (x + 6, 112), (x + 2, 152)]), fill=SML, width=int(0.8 * S))
    gd.polygon(sc(blob(96, 92, 24, 14)), fill=SML[:3] + (120,))
    lay.alpha_composite(clip_to(g, body))
    d = ImageDraw.Draw(lay)
    d.polygon(sc([(160, 100), (196, 84), (200, 92), (164, 116)]), fill=SM)                                            # the spout
    out = outlined(lay, 1.0)
    od = ImageDraw.Draw(out)
    eye(od, 148, 98, 4.6, iris=(30, 30, 30, 255))
    im.alpha_composite(out)
    return im


def smoker_top():
    im = new()
    smoke_trail(im, [(112 + math.sin(k) * 3, 26 - k * 2) for k in range(8)])
    lay = new(); d = ImageDraw.Draw(lay)
    cx = 112
    d.polygon(sc(spline([(cx, 160), (cx - 20, 190), (cx, 182), (cx + 20, 190), (cx, 160)], 6)), fill=SMD)
    d.polygon(sc([(cx - 5, 70), (cx - 3, 28), (cx + 3, 28), (cx + 5, 70)]), fill=SM)
    body = blob(cx, 114, 46, 50)
    d.polygon(sc(body), fill=SM)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(-4, 5): gd.line(sc([(cx - 46, 114 + k * 10), (cx + 46, 114 + k * 10)]), fill=SMD, width=int(1.4 * S))
    lay.alpha_composite(clip_to(g, body))
    out = outlined(lay, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 26, 84, 4.0, iris=(30, 30, 30, 255))
    im.alpha_composite(out)
    return im


# redrawn in art_redraw593.py: save_all('Fish_Pit_MillstoneRay', millray(math.pi / 2), millray(0.0))
save_all('Fish_Pit_CreamSkimmer', skim_side(), skim_top())
save_all('Fish_Pit_SplicingEel', splice_side(), splice_top())
save_all('Fish_Pit_SmokerFish', smoker_side(), smoker_top())
print('ok')
