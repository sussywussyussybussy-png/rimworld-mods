# The stratum's new life, XXXVII (14 Dec): four new creatures of the cesspit, all by night.
#   Fish_Pit_UpfallJelly   an upfall jelly of the upside-down sea: a little white bell with a long tail of pale light
#                          streaming behind it like a shooting star's; side on, and from above
#   Fish_Pit_Razorfish     a razorfish of the drowned barber's: a long flat fish hinged at the middle, the front half a
#                          bright steel blade, the back half a black handle, a pin at the hinge, half open; side on, and
#                          from above
#   Fish_Pit_DarningEel    a darning eel of the drowned tailor's: a thin grey eel with a needle's eye through its tail
#                          tip and a cream thread through it trailing in loops; side on, and from above
#   Fish_Pit_NocturneCarp  a nocturne carp of the drowned bandstand: a big slow carp of dark old gold, scaled like brass,
#                          long barbels curled like a bandmaster's moustache; side on, and from above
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



# ---- the upfall jelly
JW, JWD, JL = (240, 244, 250, 255), (190, 200, 220, 255), (200, 220, 255)


def jelly_side():
    im = new()
    tail = new(); td = ImageDraw.Draw(tail)                                                                          # the tail of light, behind
    for k in range(14):
        t = k / 13
        x = 150 - t * 130; w = 16 * (1 - t) + 2
        td.ellipse(sc([(x - 10, 112 - w), (x + 10, 112 + w)]), fill=JL + (int(200 * (1 - t) ** 1.3),))
    im.alpha_composite(tail.filter(ImageFilter.GaussianBlur(5 * S)))
    lay = new(); d = ImageDraw.Draw(lay)
    bell = spline([(146, 84), (176, 80), (198, 98), (202, 112), (198, 126), (176, 144), (146, 140), (152, 112), (146, 84)], 10)
    d.polygon(sc(bell), fill=JW)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(5): gd.line(sc([(156, 88 + k * 12), (196, 112)]), fill=JWD, width=int(1.2 * S))                     # the canals
    gd.ellipse(sc([(172, 96), (192, 112)]), fill=(255, 255, 255, 255))
    lay.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1 * S)), bell))
    out = outlined(lay, 0.8)
    od = ImageDraw.Draw(out)
    for k in range(6):                                                                                               # the trailing threads
        y0 = 90 + k * 9
        od.line(sc(spline([(148, y0), (124, y0 + 4 - k), (100, y0 + (k - 3) * 3), (78, y0 + (k - 3) * 5)], 8)), fill=JW[:3] + (200,), width=int(0.9 * S))
    glow = glow_of(out, JL, 9, 1.3)
    im.alpha_composite(glow); im.alpha_composite(out)
    return im


def jelly_top():
    im = new()
    tail = new(); td = ImageDraw.Draw(tail)
    for k in range(12):
        t = k / 11
        y = 120 + t * 96; w = 24 * (1 - t) + 3
        td.ellipse(sc([(112 - w, y - 10), (112 + w, y + 10)]), fill=JL + (int(180 * (1 - t) ** 1.3),))
    im.alpha_composite(tail.filter(ImageFilter.GaussianBlur(6 * S)))
    lay = new(); d = ImageDraw.Draw(lay)
    bell = blob(112, 92, 38, 38)
    d.polygon(sc(bell), fill=JW)
    g = new(); gd = ImageDraw.Draw(g)
    for k in range(8):
        a = k * math.pi / 4
        gd.line(sc([(112, 92), (112 + math.cos(a) * 36, 92 + math.sin(a) * 36)]), fill=JWD, width=int(1.4 * S))
    gd.ellipse(sc([(100, 80), (124, 104)]), fill=(255, 255, 255, 255))
    lay.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1 * S)), bell))
    out = outlined(lay, 0.8)
    glow = glow_of(out, JL, 10, 1.3)
    im.alpha_composite(glow); im.alpha_composite(out)
    return im


# ---- the razorfish
STL, STD, STH, HB, HBL = (206, 214, 224, 255), (140, 150, 164, 255), (250, 252, 255, 255), (30, 28, 30, 255), (80, 76, 80, 255)


def razor_side():
    im = new(); d = ImageDraw.Draw(im)
    # the black handle, the back half, angled down from the hinge
    hx, hy = 118, 110
    a = math.radians(22)
    def H(u, v): return (hx - math.cos(a) * u - math.sin(a) * v, hy + math.sin(a) * u - math.cos(a) * v)
    handle = [H(0, -9), H(90, -7), H(98, 0), H(90, 7), H(0, 9)]
    d.polygon(sc(handle), fill=HB)
    d.line(sc([H(4, -4), H(88, -3)]), fill=HBL, width=int(1.6 * S))
    d.polygon(sc([H(92, -6), H(110, -16), H(106, 0), H(110, 16), H(92, 6)]), fill=HB)                               # its tail fin
    # the blade, the front half, straight out: a long flat steel edge, the spine thicker on top
    blade = [(hx - 4, hy - 12), (196, hy - 12), (212, hy - 4), (206, hy + 8), (hx - 4, hy + 12)]
    d.polygon(sc(blade), fill=STL)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc([(hx, hy + 4), (206, hy + 4), (206, hy + 8), (hx, hy + 12)]), fill=STH)                            # the honed edge
    gd.rectangle(sc([(hx, hy - 12), (200, hy - 8)]), fill=STD)                                                       # the back of the blade
    for k in range(4): gd.line(sc([(130 + k * 14, hy - 6), (150 + k * 14, hy + 2)]), fill=STH[:3] + (120,), width=int(1.2 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(0.6 * S)), blade))
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(hx - 5, hy - 5), (hx + 5, hy + 5)]), fill=(200, 170, 90, 255), outline=OL, width=int(0.8 * S))      # the pin at the hinge
    eye(od, 194, hy - 4, 3.2, iris=(20, 20, 30, 255))
    for k in range(3): od.line(sc([(166 + k * 6, hy - 12), (164 + k * 6, hy - 20)]), fill=STD, width=int(1.2 * S))   # a little dorsal comb
    return out


def razor_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    blade = [(cx - 6, 30), (cx + 6, 30), (cx + 7, 112), (cx - 7, 112)]
    d.polygon(sc(blade), fill=STL)
    d.polygon(sc([(cx - 2, 30), (cx + 2, 30), (cx + 2, 112), (cx - 2, 112)]), fill=STD)
    d.polygon(sc([(cx - 9, 112), (cx + 9, 112), (cx + 8, 196), (cx - 8, 196)]), fill=HB)
    d.polygon(sc([(cx, 192), (cx - 18, 214), (cx, 206), (cx + 18, 214)]), fill=HB)
    d.polygon(sc([(cx - 6, 30), (cx, 18), (cx + 6, 30)]), fill=STL)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(cx - 6, 106), (cx + 6, 118)]), fill=(200, 170, 90, 255), outline=OL, width=int(0.8 * S))
    for s in (-1, 1): eye(od, cx + s * 6, 38, 2.6, iris=(20, 20, 30, 255))
    return out


# ---- the darning eel
EG, EGD, EGL, THR = (150, 152, 156, 255), (100, 102, 108, 255), (196, 198, 204, 255), (236, 220, 180, 255)


def eel(spine, view):
    im = new(); d = ImageDraw.Draw(im)
    n = len(spine)
    ws = [9 - 6.5 * (i / (n - 1)) ** 1.2 for i in range(n)]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    d.polygon(sc(body), fill=EG)
    g = new(); gd = ImageDraw.Draw(g)
    gd.line(sc([(x, y - 3) for x, y in spine]), fill=EGL, width=int(2 * S))
    gd.line(sc([(x, y + 4) for x, y in spine]), fill=EGD, width=int(2 * S))
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(1.2 * S)), body))
    out = outlined(im, 0.9)
    od = ImageDraw.Draw(out)
    tx, ty = spine[-1]; px, py = spine[-4]                                                                          # the needle's eye at the tail tip
    ang = math.atan2(ty - py, tx - px)
    ex, ey = tx - math.cos(ang) * 4, ty - math.sin(ang) * 4
    od.ellipse(sc([(ex - 2.4, ey - 1.2), (ex + 2.4, ey + 1.2)]), fill=(0, 0, 0, 0))
    eye_img = new(); ed = ImageDraw.Draw(eye_img)
    ed.ellipse(sc([(ex - 2.6, ey - 1.4), (ex + 2.6, ey + 1.4)]), fill=(255, 255, 255, 255))
    out = ImageChops.subtract(out, Image.merge('RGBA', (Image.new('L', out.size, 0),) * 3 + (eye_img.split()[3],)))
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(ex - 2.6, ey - 1.4), (ex + 2.6, ey + 1.4)]), outline=OL, width=int(0.6 * S))
    thread = spline([(ex, ey), (ex - 10, ey + 14), (ex - 30, ey + 6), (ex - 22, ey - 12), (ex - 46, ey - 18), (ex - 60, ey + 4)], 10)
    od.line(sc(thread), fill=THR, width=int(1.1 * S), joint='curve')
    hx, hy = spine[0]
    if view == 'side':
        eye(od, hx + 6, hy - 2, 2.8, iris=(30, 30, 30, 255))
        od.line(sc([(hx - 2, hy + 3), (hx + 10, hy + 2)]), fill=OL, width=int(0.9 * S))
    else:
        for s in (-1, 1): eye(od, hx + s * 4, hy + 6, 2.2, iris=(30, 30, 30, 255))
    return out


def darn_side():
    sp = spline([(204, 108), (180, 100), (156, 112), (128, 124), (100, 112), (74, 100), (52, 112), (36, 126)], 10)
    return eel(sp, 'side')


def darn_top():
    sp = spline([(112, 18), (122, 46), (102, 80), (124, 116), (102, 150), (116, 178), (108, 196)], 10)
    return eel(sp, 'top')


# ---- the nocturne carp
CG, CGD, CGL, FIN = (164, 122, 48, 255), (106, 74, 26, 255), (222, 186, 100, 255), (130, 90, 40, 255)


def scales(im, body, x0, x1, y0, y1, step=9):
    g = new(); gd = ImageDraw.Draw(g)
    for x in range(x0, x1, step):
        for y in range(y0, y1, step - 2):
            ox = (y // (step - 2)) % 2 * step / 2
            gd.arc(sc([(x + ox, y), (x + ox + step, y + step)]), 200, 340, fill=CGD, width=int(1.0 * S))
            gd.arc(sc([(x + ox + 1, y + 1), (x + ox + step - 1, y + step - 1)]), 220, 300, fill=CGL, width=int(0.7 * S))
    im.alpha_composite(clip_to(g, body))


def carp_side():
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(48, 112), (18, 78), (32, 112), (18, 148), (48, 116)], 8)), fill=FIN)                      # the tail
    d.polygon(sc(spline([(84, 84), (100, 64), (140, 60), (168, 74), (176, 84)], 8) + [(150, 84)]), fill=FIN)                      # the dorsal
    body = spline([(44, 112), (70, 84), (120, 72), (170, 80), (200, 100), (204, 116), (190, 134), (150, 148), (100, 146), (60, 132), (44, 114)], 12)
    d.polygon(sc(body), fill=CG)
    g = new(); gd = ImageDraw.Draw(g)
    gd.polygon(sc(spline([(60, 90), (120, 76), (190, 96), (120, 92)], 8)), fill=CGL)
    gd.polygon(sc(spline([(60, 132), (120, 148), (190, 126), (120, 138)], 8)), fill=CGD)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(5 * S)), body))
    scales(im, body, 60, 176, 74, 146)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(176, 86), (200, 100), (204, 116), (190, 134), (176, 132)], 8)), fill=lerpc(CG, CGL, 0.3))   # the head, smooth
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.polygon(sc(spline([(140, 130), (150, 152), (128, 160), (124, 138)], 6)), fill=FIN, outline=OL)                 # the pectoral
    od.arc(sc([(166, 88), (186, 134)]), 290, 70, fill=CGD, width=int(1.2 * S))                                         # the gill line
    eye(od, 188, 102, 3.6, iris=(30, 20, 10, 255))
    od.line(sc([(198, 120), (206, 122)]), fill=OL, width=int(1.2 * S))
    for k, (dx, dy) in enumerate(((0, 0), (-3, 4))):                                                                  # the barbels, curled
        b = spline([(202 + dx, 120 + dy), (214, 126 + dy), (220, 140 + dy), (212, 150 + dy), (206, 144 + dy)], 8)
        od.line(sc(b), fill=OL, width=int(2.4 * S), joint='curve'); od.line(sc(b), fill=CGL, width=int(1.2 * S), joint='curve')
    return out


def carp_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 178), (cx - 34, 214), (cx, 200), (cx + 34, 214), (cx, 178)], 6)), fill=FIN)
    for s in (-1, 1): d.polygon(sc([(cx + s * 22, 74), (cx + s * 50, 96), (cx + s * 22, 98)]), fill=FIN)
    body = spline([(cx, 20), (cx + 26, 46), (cx + 30, 100), (cx + 16, 160), (cx, 184), (cx - 16, 160), (cx - 30, 100), (cx - 26, 46), (cx, 20)], 10)
    d.polygon(sc(body), fill=CG)
    g = new(); gd = ImageDraw.Draw(g)
    gd.rectangle(sc([(cx - 6, 30), (cx + 6, 180)]), fill=CGD)
    im.alpha_composite(clip_to(g.filter(ImageFilter.GaussianBlur(6 * S)), body))
    scales(im, body, cx - 30, cx + 30, 56, 176)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        eye(od, cx + s * 16, 40, 3.2, iris=(30, 20, 10, 255))
        b = spline([(cx + s * 6, 22), (cx + s * 22, 14), (cx + s * 36, 20), (cx + s * 34, 32)], 8)
        od.line(sc(b), fill=OL, width=int(2.4 * S), joint='curve'); od.line(sc(b), fill=CGL, width=int(1.2 * S), joint='curve')
    return out


save_all('Fish_Pit_UpfallJelly', jelly_side(), jelly_top())
save_all('Fish_Pit_Razorfish', razor_side(), razor_top())
save_all('Fish_Pit_DarningEel', darn_side(), darn_top())
save_all('Fish_Pit_NocturneCarp', carp_side(), carp_top())
print('ok')
