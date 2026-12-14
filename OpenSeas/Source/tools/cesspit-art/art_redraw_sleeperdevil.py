# Redraw: two more of the plainest creatures of the pit.
#   Fish_Pit_SleeperShark   the whale fall's sleeper shark: was a flat brown shape. Now a great old Greenland shark: a heavy
#                           blunt-snouted body, grey-brown mottled with pale flecks and old scars, the dorsals small and
#                           set far back, a long upper tail lobe, a small mouth slung under the snout, and from each little
#                           eye a pale copepod trailing its two streamers
#   Fish_Pit_CurtainShark   the waxworks' curtain shark (a devil since a redesign): was a small black blob. Now a
#                           thickset Tasmanian devil, a big head and jaws open on its teeth, the white band across its
#                           chest, a short thick tail, and its ears flushed red, glowing faintly in the dark
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_sleeperdevil.py "<mod>/Textures/OpenSeas"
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






def soft_glow(out, pts_r, col, blur, a=38):
    g = new(); gd = ImageDraw.Draw(g)
    for x, y, r in pts_r: gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col + (255,))
    g = g.filter(ImageFilter.GaussianBlur(blur * S))
    g.putalpha(g.split()[3].point(lambda v: min(a, v)))
    out.alpha_composite(g)


def poly(top, bot): return top + bot[::-1]


# ---------------------------------------------------------------- the sleeper shark
SK, SKD, SKL, SCAR = (110, 100, 88, 255), (72, 64, 56, 255), (160, 150, 134, 255), (184, 170, 150, 255)


def copepod(d, x, y, dx):
    d.ellipse(sc([(x - 1.6, y - 1.2), (x + 1.6, y + 1.2)]), fill=(236, 226, 200, 255))
    for k in (-1, 1):
        d.line(sc(spline([(x, y), (x + dx * 4, y + 4 + k), (x + dx * 7, y + 9 + k * 2)], 6)), fill=(232, 222, 196, 255), width=max(1, int(0.9 * S)))


def sleeper_side():
    rnd = random.Random(4201)
    im = new(); d = ImageDraw.Draw(im)
    # the tail: a long upper lobe
    d.polygon(sc(spline([(176, 102), (206, 72), (214, 74), (196, 104), (206, 120), (200, 122), (176, 110)], 8)), fill=SKD)
    d.polygon(sc(spline([(118, 82), (128, 70), (138, 82)], 6)), fill=SKD)           # the small dorsals, far back
    d.polygon(sc(spline([(150, 90), (158, 82), (164, 92)], 6)), fill=SKD)
    d.polygon(sc(spline([(146, 120), (154, 128), (160, 118)], 6)), fill=SKD)
    top = spline([(14, 104), (18, 92), (40, 82), (80, 78), (120, 82), (160, 94), (182, 102)], 12)
    bot = spline([(14, 104), (22, 116), (48, 126), (90, 128), (130, 122), (162, 112), (182, 106)], 12)
    body = poly(top, bot)
    d.polygon(sc(body), fill=SK)
    shade(im, mask_of(poly(top, [(x, y + 12) for x, y in top])), SKD[:3] + (180,), 3.0)
    shade(im, mask_of(poly([(x, y - 10) for x, y in bot], bot)), SKL[:3] + (150,), 3.0)
    m = mask_of(body)
    d = ImageDraw.Draw(im)
    for _ in range(140):                                                            # pale flecks
        x, y = rnd.uniform(20, 178), rnd.uniform(80, 126)
        if not m.getpixel((int(x * S), int(y * S))): continue
        r = rnd.uniform(0.5, 1.3)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SKL[:3] + (rnd.randint(110, 200),))
    for _ in range(4):                                                              # old scars, raked
        x, y = rnd.uniform(60, 150), rnd.uniform(88, 116)
        for k in range(3):
            d.line(sc([(x + k * 3, y), (x + k * 3 + 8, y + 5)]), fill=SCAR, width=max(1, int(0.8 * S)))
    # the pectoral, the gill slits, the mouth under the snout
    d.polygon(sc(spline([(56, 118), (70, 140), (80, 138), (74, 120)], 6)), fill=SKD)
    for k in range(5): d.line(sc([(46 + k * 3, 96), (47 + k * 3, 112)]), fill=SKD, width=max(1, int(0.9 * S)))
    d.line(sc(spline([(18, 112), (26, 116), (32, 114)], 6)), fill=OL, width=int(1.0 * S))
    eye(d, 28, 96, 2.2, iris=(30, 40, 44, 255))
    out = outlined(im)
    copepod(ImageDraw.Draw(out), 28.5, 99.5, 1)
    return out


def sleeper_top():
    rnd = random.Random(4202)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(112, 178), (104, 210), (112, 204), (120, 214), (112, 178)], 8)), fill=SKD)
    for s in (-1, 1): d.polygon(sc(spline([(112 + s * 18, 70), (112 + s * 42, 96), (112 + s * 38, 102), (112 + s * 14, 86)], 6)), fill=SKD)
    out_ = spline([(112, 16), (128, 26), (134, 60), (130, 110), (120, 160), (112, 186), (104, 160), (94, 110), (90, 60), (96, 26), (112, 16)], 12)
    d.polygon(sc(out_), fill=SK)
    m = mask_of(out_)
    for _ in range(120):
        x, y = rnd.uniform(90, 134), rnd.uniform(20, 184)
        if not m.getpixel((int(x * S), int(y * S))): continue
        r = rnd.uniform(0.5, 1.3)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SKL[:3] + (rnd.randint(110, 200),))
    d.polygon(sc(spline([(112, 112), (106, 124), (118, 124)], 4)), fill=SKD)
    d.polygon(sc(spline([(112, 146), (108, 154), (116, 154)], 4)), fill=SKD)
    for s in (-1, 1): eye(d, 112 + s * 12, 32, 2.0, iris=(30, 40, 44, 255))
    out = outlined(im)
    for s in (-1, 1): copepod(ImageDraw.Draw(out), 112 + s * 13, 34, s)
    return out


# ---------------------------------------------------------------- the devil
FUR, FURD, FURL, BAND, EAR = (30, 28, 30, 255), (16, 14, 16, 255), (58, 54, 58, 255), (236, 232, 224, 255), (214, 70, 74, 255)


def leg(d, x, y, l, back=False):
    col = FURD if back else FUR
    d.polygon(sc(spline([(x - 6, y), (x + 6, y), (x + 5, y + l * 0.7), (x + 8, y + l), (x - 6, y + l), (x - 5, y + l * 0.7)], 4)), fill=col)
    for k in range(3): d.line(sc([(x - 4 + k * 4, y + l), (x - 5 + k * 4, y + l + 2)]), fill=(200, 196, 186, 255), width=max(1, int(0.8 * S)))


def devil_side():
    rnd = random.Random(4203)
    im = new(); d = ImageDraw.Draw(im)
    leg(d, 70, 116, 26, True); leg(d, 148, 112, 28, True)
    d.polygon(sc(spline([(168, 98), (192, 100), (200, 108), (190, 112), (168, 112)], 6)), fill=FUR)       # the tail, short and thick
    body = spline([(60, 96), (80, 80), (120, 76), (156, 82), (174, 100), (166, 124), (130, 132), (90, 132), (62, 122)], 10)
    d.polygon(sc(body), fill=FUR)
    mottle(im, body, rnd, 40, [(58, 54, 58, 140), (16, 14, 16, 140)], 1.0, 3.0, 0.8)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(70, 96), (80, 92), (86, 120), (78, 130), (68, 124)], 6)), fill=BAND)              # the white chest band
    # the big head, jaws open
    head = spline([(76, 84), (56, 72), (34, 72), (20, 82), (16, 92), (30, 96), (52, 100), (72, 104)], 10)
    d.polygon(sc(head), fill=FUR)
    d.polygon(sc(spline([(18, 94), (36, 98), (56, 102), (54, 112), (34, 114), (20, 104)], 6)), fill=FUR)     # the lower jaw, dropped
    d.polygon(sc([(20, 92), (54, 100), (52, 106), (22, 100)]), fill=(150, 40, 50, 255))                    # the mouth
    for k in range(6):
        x = 24 + k * 5
        d.polygon(sc([(x, 93 + k * 1.1), (x + 2.2, 93 + k * 1.1), (x + 1.1, 97.5 + k * 1.1)]), fill=(240, 236, 220, 255))
        d.polygon(sc([(x + 1, 101 + k * 0.6), (x + 3, 101 + k * 0.6), (x + 2, 97.5 + k * 0.6)]), fill=(240, 236, 220, 255))
    d.ellipse(sc([(14, 82), (20, 88)]), fill=(70, 60, 66, 255))                                            # the nose
    for k in range(3): d.line(sc([(22, 86), (10, 80 + k * 4)]), fill=(120, 116, 112, 255), width=max(1, int(0.5 * S)))   # whiskers
    for x0 in (54, 62):                                                                                      # the ears
        d.polygon(sc(spline([(x0, 74), (x0 + 2, 60), (x0 + 10, 70)], 6)), fill=EAR)
        d.polygon(sc(spline([(x0 + 2, 72), (x0 + 3, 64), (x0 + 8, 70)], 6)), fill=(250, 140, 140, 255))
    eye(d, 40, 80, 2.6, iris=(20, 14, 14, 255))
    leg(d, 82, 118, 26); leg(d, 154, 114, 28)
    out = outlined(im)
    soft_glow(out, [(60, 66, 9), (68, 66, 9)], (255, 60, 60), 4.0, a=36)
    return out


def devil_top():
    rnd = random.Random(4204)
    im = new(); d = ImageDraw.Draw(im)
    for s in (-1, 1):
        for y in (82, 146):
            d.polygon(sc(spline([(112 + s * 20, y - 6), (112 + s * 34, y), (112 + s * 32, y + 10), (112 + s * 20, y + 8)], 4)), fill=FURD)
    d.polygon(sc(spline([(102, 162), (112, 188), (122, 162)], 6)), fill=FUR)
    body = spline([(112, 60), (134, 72), (140, 110), (134, 150), (112, 172), (90, 150), (84, 110), (90, 72), (112, 60)], 10)
    d.polygon(sc(body), fill=FUR)
    mottle(im, body, rnd, 40, [(58, 54, 58, 140), (16, 14, 16, 140)], 1.0, 3.0, 0.8)
    d = ImageDraw.Draw(im)
    for s in (-1, 1): d.polygon(sc(spline([(112 + s * 14, 74), (112 + s * 26, 80), (112 + s * 20, 88)], 4)), fill=BAND)    # the band showing at the shoulders
    head = spline([(112, 20), (128, 30), (134, 54), (122, 70), (102, 70), (90, 54), (96, 30), (112, 20)], 10)
    d.polygon(sc(head), fill=FUR)
    for s in (-1, 1):
        d.polygon(sc(spline([(112 + s * 14, 54), (112 + s * 30, 52), (112 + s * 22, 64)], 6)), fill=EAR)
        eye(d, 112 + s * 9, 38, 2.4, iris=(20, 14, 14, 255))
    d.ellipse(sc([(108, 18), (116, 24)]), fill=(70, 60, 66, 255))
    out = outlined(im)
    soft_glow(out, [(86, 56, 8), (138, 56, 8)], (255, 60, 60), 4.0, a=36)
    return out


save_all('Fish_Pit_SleeperShark', sleeper_side(), sleeper_top(), flip=True)
save_all('Fish_Pit_CurtainShark', devil_side(), devil_top(), flip=True)
print('ok')
