# Redraw (14 Dec): two more of the plainest creatures of the cesspit drawn again, properly.
#   Fish_Pit_Coffinfish  the coffinfish of the brine lake: a round boxy sea toad, pink going to orange, rough with tiny
#                        spinules and freckled in yellow-green rings, a little upturned mouth, a folded lure on the
#                        snout, standing on its pectoral fins bent at the elbow like arms; side on, and from above
#   Fish_Pit_Placodus    the placodus of the amber sea: a stout barrel of a reptile, olive-brown banded amber, a row of
#                        bone knobs down the spine, four broad paddles, its front teeth jutting straight out and its jaw
#                        paved with flat cobble teeth; side on, and from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_coffinplacodus.py "<mod>/Textures/OpenSeas"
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



CP, CPD, CPL, FRK = (236, 140, 118, 255), (204, 96, 74, 255), (250, 190, 160, 255), (190, 200, 90, 255)


def freckles(out, pts, rnd, n):
    od = ImageDraw.Draw(out)
    m = mask_of(pts)
    xs = [p[0] for p in pts]; ys = [p[1] for p in pts]
    k = 0
    while k < n:
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        if m.getpixel((int(x * S), int(y * S))) < 128: continue
        k += 1
        r = rnd.uniform(2.0, 4.2)
        od.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=FRK)
        od.ellipse(sc([(x - r * 0.5, y - r * 0.5), (x + r * 0.5, y + r * 0.5)]), fill=(236, 150, 100, 255))
    for k in range(260):                                                              # the spinules
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        if m.getpixel((int(x * S), int(y * S))) < 128: continue
        od.ellipse(sc([(x - 0.5, y - 0.5), (x + 0.5, y + 0.5)]), fill=(255, 220, 200, 200))


def arm(d, x0, y0, ex, ey, hx, hy, col):
    top, bot = tubei(spline([(x0, y0), (ex, ey), (hx, hy)], 6), [12, 8, 6])
    d.polygon(sc(poly(top, bot)), fill=col)
    for k in range(5):                                                                # the fin-hand spread on the floor
        a = math.pi * (0.15 + k * 0.17)
        d.line(sc([(hx, hy), (hx + math.cos(a) * 9 - 4, hy + math.sin(a) * 3 + 2)]), fill=col, width=int(2.2 * S))


def coffin_side():
    rnd = random.Random(5301)
    im = new(); d = ImageDraw.Draw(im)
    arm(d, 130, 140, 114, 166, 126, 186, CPD)                                         # the far arm
    d.polygon(sc(spline([(52, 112), (20, 92), (16, 116), (22, 140), (52, 124)], 8)), fill=CPD)                  # the tail
    body = spline([(50, 118), (64, 80), (100, 56), (150, 52), (186, 70), (200, 100), (196, 136), (170, 158), (120, 164), (78, 152), (52, 130)], 12)
    d.polygon(sc(body), fill=CP)
    shade(im, mask_of(blob(120, 64, 70, 16)), CPL, 10)
    shade(im, mask_of(blob(120, 160, 80, 16)), (180, 70, 60, 255), 10)
    d = ImageDraw.Draw(im)
    arm(d, 140, 144, 160, 170, 150, 192, CP)                                          # the near arm
    out = outlined(im, 1.2)
    freckles(out, body, rnd, 26)
    od = ImageDraw.Draw(out)
    od.line(sc(spline([(196, 104), (204, 98), (208, 92)], 6)), fill=OL, width=int(1.6 * S))                     # the upturned mouth
    od.line(sc(spline([(186, 70), (196, 58), (204, 60)], 6)), fill=CPD, width=int(1.8 * S))                     # the folded lure
    od.ellipse(sc([(201, 56), (209, 64)]), fill=(240, 220, 120, 255), outline=OL)
    eye(od, 172, 76, 5.5, iris=(40, 60, 30, 255))
    return out


def coffin_top():
    rnd = random.Random(5302)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 168), (cx - 18, 204), (cx, 198), (cx + 18, 204), (cx, 168)], 8)), fill=CPD)
    for s in (-1, 1):
        arm(d, cx + s * 40, 110, cx + s * 66, 120, cx + s * 70, 146, CPD)
    body = spline([(cx, 30), (cx + 44, 48), (cx + 56, 100), (cx + 44, 150), (cx, 176), (cx - 44, 150), (cx - 56, 100), (cx - 44, 48), (cx, 30)], 12)
    d.polygon(sc(body), fill=CP)
    shade(im, mask_of(blob(cx - 12, 80, 30, 34)), CPL, 10)
    out = outlined(im, 1.2)
    freckles(out, body, rnd, 26)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 22, 56, 5, iris=(40, 60, 30, 255))
    od.line(sc([(cx, 34), (cx, 20)]), fill=CPD, width=int(1.8 * S))
    od.ellipse(sc([(cx - 4, 14), (cx + 4, 22)]), fill=(240, 220, 120, 255), outline=OL)
    return out


PL, PLD, AMB, KNOB = (110, 104, 62, 255), (76, 70, 42, 255), (196, 140, 56, 255), (200, 186, 150, 255)


def paddle(d, x0, y0, x1, y1, w, col):
    top, bot = tubei(spline([(x0, y0), ((x0 + x1) / 2, (y0 + y1) / 2 + 2), (x1, y1)], 6), [w * 0.6, w, w * 0.5])
    d.polygon(sc(poly(top, bot)), fill=col)


def bands(im, pts, xs, wdt, col, horizontal=False):
    m = new(); md = ImageDraw.Draw(m)
    for x in xs:
        if horizontal: md.polygon(sc([(0, x), (W, x - 4), (W, x - 4 + wdt), (0, x + wdt)]), fill=col)
        else: md.polygon(sc([(x, 0), (x + wdt, 0), (x + wdt + 4, W), (x + 4, W)]), fill=col)
    m = m.filter(ImageFilter.GaussianBlur(1.4 * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(pts)))
    im.alpha_composite(m)


def placodus_side():
    rnd = random.Random(5303)
    im = new(); d = ImageDraw.Draw(im)
    paddle(d, 74, 126, 46, 148, 16, PLD); paddle(d, 154, 128, 126, 152, 16, PLD)                               # far paddles
    spine = spline([(4, 118), (30, 116), (60, 110), (100, 102), (140, 100), (170, 104), (190, 110), (212, 114)], 12)
    top, bot = tubei(spine, [3, 12, 30, 44, 46, 38, 28, 20])
    body = poly(top, bot)
    d.polygon(sc(body), fill=PL)
    bands(im, body, [44, 70, 96, 122, 148], 9, AMB)
    mottle(im, body, rnd, 50, [(90, 84, 50, 160), (130, 122, 76, 160)], 3, 7, 1.6)
    shade(im, mask_of(blob(120, 90, 80, 8)), (150, 140, 90, 255), 5)
    shade(im, mask_of(blob(120, 124, 90, 8)), (200, 186, 140, 255), 6)
    d = ImageDraw.Draw(im)
    paddle(d, 82, 122, 52, 148, 18, PL); paddle(d, 162, 124, 134, 152, 18, PL)                                  # near paddles
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    for k in range(13):                                                               # the knobs of bone down the spine
        t = k / 12.0
        x = 46 + t * 138
        y = 86 - math.sin(t * 3.14) * 8 + (2 if t > 0.8 else 0)
        od.ellipse(sc([(x - 3.2, y - 2.6), (x + 3.2, y + 3.6)]), fill=KNOB, outline=OL)
    od.polygon(sc([(208, 112), (222, 110), (222, 113), (208, 116)]), fill=(240, 232, 210, 255), outline=OL)       # the jutting front teeth
    od.line(sc(spline([(208, 116), (196, 120), (180, 120)], 6)), fill=OL, width=int(1.4 * S))
    for k in range(4): od.rectangle(sc([(184 + k * 5, 117), (188 + k * 5, 120)]), fill=(230, 220, 196, 255), outline=OL)   # cobble teeth
    eye(od, 192, 104, 4.2, iris=(150, 100, 30, 255))
    return out


def placodus_top():
    rnd = random.Random(5304)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1):
        paddle(d, cx + s * 18, 70, cx + s * 50, 96, 18, PL)
        paddle(d, cx + s * 16, 140, cx + s * 44, 168, 18, PL)
    spine = spline([(cx, 20), (cx, 50), (cx + 2, 100), (cx - 2, 150), (cx + 8, 186), (cx + 14, 216)], 12)
    top, bot = tubei(spine, [22, 36, 48, 40, 14, 3])
    body = poly(top, bot)
    d.polygon(sc(body), fill=PL)
    bands(im, body, [60, 88, 116, 144, 172], 10, AMB, horizontal=True)
    mottle(im, body, rnd, 50, [(90, 84, 50, 160), (130, 122, 76, 160)], 3, 7, 1.6)
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    for k in range(12):
        y = 46 + k * 11
        od.ellipse(sc([(cx - 3, y - 3), (cx + 3, y + 3)]), fill=KNOB, outline=OL)
    od.polygon(sc([(cx - 3, 22), (cx - 2, 8), (cx + 2, 8), (cx + 3, 22)]), fill=(240, 232, 210, 255), outline=OL)
    for s in (-1, 1): eye(od, cx + s * 9, 32, 3.4, iris=(150, 100, 30, 255))
    return out


save_all('Fish_Pit_Coffinfish', coffin_side(), coffin_top())
save_all('Fish_Pit_Placodus', placodus_side(), placodus_top())
print('ok')
