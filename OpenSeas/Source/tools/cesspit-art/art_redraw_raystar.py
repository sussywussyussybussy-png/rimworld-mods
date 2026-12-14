# Redraw (14 Dec): two more of the plainest creatures of the cesspit drawn again, properly.
#   Fish_Pit_TorpedoRay  the torpedo ray of the sulphur springs: a round soft disc the colour of sulphur mud, mottled,
#                        the two kidney-shaped electric organs showing as honeycomb under the skin either side of the
#                        head, small eyes with the spiracles behind them, a thick short tail with two little dorsal fins
#                        and a fan of a tail fin; from above, crackling blue (its east view is the top view turned,
#                        as a ray is seen from above whichever way it swims; ray_side is kept but not used)
#   Fish_Pit_Stargazer   the stargazer of the fallen stars: a stout fish with a great square head and a mouth that opens
#                        straight up, fringed lips, its eyes on the top of its head looking at the sky, a venom spine
#                        over each shoulder, big fanned breast fins, dark violet-grey speckled white like a night sky;
#                        side on, and from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_raystar.py "<mod>/Textures/OpenSeas"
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



TR, TRD, TRL, TRB = (196, 170, 70, 255), (140, 118, 46, 255), (222, 204, 120, 255), (90, 170, 255)


def zap(od, rnd, pts):
    for x0, y0 in pts:
        path = [(x0, y0)]
        for k in range(4): path.append((path[-1][0] + rnd.uniform(-5, 5), path[-1][1] + rnd.uniform(-5, 5)))
        od.line(sc(path), fill=TRB + (255,), width=int(1.1 * S))


def honeycomb(im, cx, cy, rx, ry, col):
    g = new(); gd = ImageDraw.Draw(g)
    for i in range(-6, 7):
        for j in range(-6, 7):
            x = cx + i * 4.6 + (j % 2) * 2.3; y = cy + j * 4.0
            if ((x - cx) / rx) ** 2 + ((y - cy) / ry) ** 2 > 1: continue
            gd.polygon(sc([(x + 2.2 * math.cos(a), y + 2.2 * math.sin(a)) for a in [k * 1.047 + 0.52 for k in range(6)]]), outline=col, width=max(1, int(0.6 * S)))
    im.alpha_composite(g)


def ray_top():
    rnd = random.Random(5291)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 86
    d.polygon(sc([(cx - 9, 140), (cx - 5, 192), (cx + 5, 192), (cx + 9, 140)]), fill=TRD)                     # the tail
    d.polygon(sc(spline([(cx - 4, 188), (cx - 20, 210), (cx, 204), (cx + 20, 210), (cx + 4, 188)], 8)), fill=TRD)   # its fan of a tail fin
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 30, 140), (cx + s * 40, 158), (cx + s * 14, 160), (cx + s * 12, 144)], 8)), fill=TRD)       # pelvic lobes
    disc = blob(cx, cy, 66, 62)
    d.polygon(sc(disc), fill=TR)
    mottle(im, disc, rnd, 70, [(170, 140, 56, 170), (216, 192, 100, 170), (150, 126, 50, 140)], 3, 9, 2.0)
    shade(im, mask_of(blob(cx, cy + 30, 60, 26)), TRD, 10)
    for s in (-1, 1): honeycomb(im, cx + s * 30, cy - 4, 16, 24, (120, 100, 40, 180))
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for y0, y1 in ((158, 168), (174, 184)):                                    # the two little dorsal fins on the tail
        od.polygon(sc([(cx - 3, y1), (cx, y0), (cx + 3, y1)]), fill=TRD, outline=OL)
    for s in (-1, 1):
        eye(od, cx + s * 9, cy - 34, 3.2, iris=(30, 30, 24, 255))
        od.ellipse(sc([(cx + s * 9 - 2.2, cy - 26), (cx + s * 9 + 2.2, cy - 21)]), fill=(60, 50, 24, 255), outline=OL)   # spiracles
    zap(od, rnd, [(cx + 62 * math.cos(a), cy + 58 * math.sin(a)) for a in (0.3, 1.2, 2.6, 3.6, 4.4, 5.6)])
    return out


def ray_side():
    rnd = random.Random(5292)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(70, 116), (40, 114), (22, 102), (10, 112), (22, 126), (40, 122), (70, 122)], 10)), fill=TRD)   # tail and its paddle
    for x in (54, 40):
        d.polygon(sc([(x - 5, 115), (x, 104), (x + 5, 115)]), fill=TRD)
    body = spline([(62, 120), (90, 108), (130, 100), (170, 102), (200, 110), (214, 118), (200, 124), (150, 128), (100, 128), (62, 122)], 14)
    d.polygon(sc(body), fill=TR)
    mottle(im, body, rnd, 30, [(170, 140, 56, 170), (216, 192, 100, 170)], 2, 6, 1.6)
    shade(im, mask_of(blob(140, 126, 70, 4)), TRL, 4)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(90, 124), (78, 134), (100, 132), (112, 126)], 6)), fill=TRD)                         # pelvic lobe hanging
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(178, 96), (188, 104)]), fill=TR, outline=OL)                                               # the eye bump
    eye(od, 183, 100, 2.6, iris=(30, 30, 24, 255))
    od.ellipse(sc([(166, 99), (172, 103)]), fill=(60, 50, 24, 255), outline=OL)
    zap(od, rnd, [(120, 98), (160, 98), (200, 106), (140, 130)])
    return out


SG, SGD, SGL = (92, 80, 110, 255), (60, 52, 76, 255), (150, 140, 160, 255)


def stars(im, body, rnd, n):
    g = new(); gd = ImageDraw.Draw(g)
    m = mask_of(body)
    for k in range(n):
        x, y = rnd.uniform(0, W), rnd.uniform(0, W)
        if m.getpixel((int(x * S), int(y * S))) == 0: continue
        r = rnd.choice((0.7, 0.9, 1.2, 1.6))
        gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(240, 240, 255, 230))
        if r > 1.4:
            gd.line(sc([(x - 3, y), (x + 3, y)]), fill=(240, 240, 255, 160), width=max(1, int(0.4 * S)))
            gd.line(sc([(x, y - 3), (x, y + 3)]), fill=(240, 240, 255, 160), width=max(1, int(0.4 * S)))
    im.alpha_composite(g)


def gazer_side():
    rnd = random.Random(5293)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(46, 120), (18, 104), (14, 122), (18, 140), (46, 126)], 8)), fill=SGD)                   # tail fin
    d.polygon(sc(spline([(70, 112), (100, 98), (130, 96), (132, 108)], 8)), fill=SGD)                              # soft dorsal
    d.polygon(sc(spline([(70, 132), (100, 146), (130, 146), (132, 132)], 8)), fill=SGD)
    body = spline([(44, 122), (70, 112), (110, 104), (150, 92), (176, 80), (200, 78), (212, 86), (214, 108), (204, 132), (176, 144), (130, 142), (80, 134), (44, 124)], 14)
    d.polygon(sc(body), fill=SG)
    shade(im, mask_of(blob(150, 134, 60, 12)), SGL, 8)
    stars(im, body, rnd, 160)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(168, 110), (150, 122), (128, 150), (150, 150), (172, 128)], 8)), fill=(110, 98, 130, 235))    # the great breast fin
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    od.polygon(sc([(170, 96), (160, 84), (176, 92)]), fill=(230, 226, 236, 255), outline=OL)                    # the venom spine over the shoulder
    od.line(sc(spline([(200, 78), (204, 70), (212, 72), (214, 84)], 6)), fill=OL, width=int(1.4 * S))           # the mouth opening straight up
    for k in range(7):                                                                                         # its fringe
        x = 202 + k * 1.8
        od.line(sc([(x, 74 - (k % 2)), (x + 0.6, 68 - (k % 2))]), fill=(210, 200, 220, 255), width=max(1, int(0.6 * S)))
    eye(od, 190, 78, 5, iris=(40, 30, 60, 255))
    od.line(sc(spline([(176, 84), (172, 104), (180, 126)], 6)), fill=SGD, width=int(1.2 * S))                  # the gill cover
    return out


def gazer_top():
    rnd = random.Random(5294)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 176), (cx - 20, 214), (cx, 204), (cx + 20, 214), (cx, 176)], 8)), fill=SGD)
    for s in (-1, 1):
        d.polygon(sc(spline([(cx + s * 30, 70), (cx + s * 70, 84), (cx + s * 74, 112), (cx + s * 28, 104)], 8)), fill=(110, 98, 130, 235))   # fanned breast fins
    body = spline([(cx, 16), (cx + 36, 22), (cx + 40, 60), (cx + 30, 110), (cx + 16, 160), (cx, 180), (cx - 16, 160), (cx - 30, 110), (cx - 40, 60), (cx - 36, 22), (cx, 16)], 12)
    d.polygon(sc(body), fill=SG)
    stars(im, body, rnd, 160)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    od.line(sc(spline([(cx - 30, 20), (cx, 16), (cx + 30, 20)], 6)), fill=OL, width=int(1.6 * S))               # the mouth across the front
    for k in range(13):
        x = cx - 26 + k * 4.3
        od.line(sc([(x, 18), (x, 13)]), fill=(210, 200, 220, 255), width=max(1, int(0.7 * S)))
    for s in (-1, 1):
        eye(od, cx + s * 10, 36, 5, iris=(40, 30, 60, 255))
        od.polygon(sc([(cx + s * 34, 62), (cx + s * 44, 52), (cx + s * 38, 66)]), fill=(230, 226, 236, 255), outline=OL)   # shoulder spines
    return out


_rt = ray_top()
save_all('Fish_Pit_TorpedoRay', _rt.rotate(-90, resample=Image.BICUBIC), _rt)   # a ray is seen from above whichever way it swims
save_all('Fish_Pit_Stargazer', gazer_side(), gazer_top())
print('ok')
