# Redraw: the phantom jelly (Fish_Pit_PhantomJelly) and the ink squid (Fish_Pit_InkSquid). The phantom jelly, the pressing
# dark's rare drifter, was a small red cap with a few red lines behind it; the ink squid of the drowned library a small
# dark dart.
#   Fish_Pit_PhantomJelly   a bell as big as a cart, dark wine red and velvety, paler and lit faintly at the rim, and
#                           four great arms like curtains, broad and folded, trailing behind it in long slow waves
#   Fish_Pit_InkSquid       a squid as black as ink, a long mantle with a fin either side of the tip, two great pale eyes
#                           glowing a little, eight arms and two long tentacles held together in front like a pen, and
#                           behind it a curl of ink written on the water in marks nobody can read
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_phantomink.py "<mod>/Textures/OpenSeas"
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






# ---------------------------------------------------------------- the phantom jelly
WINE, WINED, WINEL = (84, 12, 26, 255), (40, 4, 12, 255), (160, 52, 70, 255)
RIMGLOW = (255, 140, 150)


def curtain(d, root, length, sway, width, rnd, col, fold):
    # a broad arm: a ribbon along a wavy spine, widening and then narrowing, its folds drawn as darker lines
    pts = []
    for k in range(16):
        t = k / 15.0
        pts.append((root[0] + length * t, root[1] + math.sin(t * 5.0 + sway) * 14 * t + (sway - 1.7) * 5 * t))
    w = [width * (0.7 + 0.9 * math.sin(math.pi * t) - 0.6 * t * t) for t in [k / 15.0 for k in range(16)]]
    top, bot = tube(pts, w)
    d.polygon(sc(top + bot[::-1]), fill=col, outline=OL)
    for f in range(fold):
        s = (f + 1) / (fold + 1)
        line = [(top[k][0] * (1 - s) + bot[k][0] * s, top[k][1] * (1 - s) + bot[k][1] * s) for k in range(2, 16)]
        d.line(sc(line), fill=WINED[:3] + (170,), width=int(1.0 * S), joint='curve')
    d.line(sc(top[1:]), fill=WINEL[:3] + (120,), width=int(1.0 * S), joint='curve')


def jelly_side():
    rnd = random.Random(5101)
    im = new(); d = ImageDraw.Draw(im)
    # the arms, back ones darker, trailing right
    curtain(d, (70, 100), 140, 0.4, 16, rnd, WINED[:3] + (230,), 2)
    curtain(d, (72, 124), 132, 2.2, 15, rnd, WINED[:3] + (230,), 2)
    curtain(d, (66, 110), 150, 1.3, 20, rnd, (86, 14, 28, 240), 3)
    curtain(d, (68, 118), 144, 3.1, 18, rnd, (86, 14, 28, 240), 3)
    # the bell, a dome facing left
    bell = smooth([(80, 58), (52, 66), (30, 88), (22, 112), (30, 136), (52, 158), (80, 166), (86, 140), (88, 112), (86, 84)], 8)
    d.polygon(sc(bell), fill=WINE)
    shade(im, mask_of(blob(50, 96, 18, 26)), WINEL[:3] + (110,), 9)
    shade(im, mask_of(blob(80, 112, 8, 56)), RIMGLOW + (150,), 5)
    m = new(); md = ImageDraw.Draw(m)                                                     # the velvet: a fine stipple
    for _ in range(500):
        x, y = rnd.uniform(20, 90), rnd.uniform(56, 168); r = rnd.uniform(0.3, 0.8)
        md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(rnd.choice([(130, 30, 48), (30, 2, 8)])) + (70,))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(bell)))
    im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    for k in range(5):                                                                    # faint radial grooves
        y = 70 + k * 21
        d.line(sc(curve((84, 112 + (y - 112) * 0.95), (40, y), (28, 112 + (y - 112) * 0.3), 12)), fill=WINED[:3] + (110,), width=int(0.9 * S))
    d.polygon(sc(bell), outline=OL, width=int(1.3 * S))
    d.line(sc([(84, 60), (88, 112), (84, 164)]), fill=RIMGLOW + (200,), width=int(1.4 * S), joint='curve')
    return outlined(im, 1.0)


def jelly_top():
    rnd = random.Random(5102)
    im = new(); d = ImageDraw.Draw(im)
    # the four arms trail down behind the bell, which faces up
    for k, (dx, sway, w) in enumerate([(-20, 0.3, 16), (-7, 1.9, 20), (7, 3.0, 20), (20, 4.4, 16)]):
        lay = new(); ld = ImageDraw.Draw(lay)
        curtain(ld, (0, 0), 140, sway, w, rnd, WINED[:3] + (235,) if k in (0, 3) else (86, 14, 28, 240), 2)
        lay = lay.rotate(-90, center=(0, 0), translate=(112 * S + dx * S, 110 * S), resample=Image.BICUBIC)
        im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    bell = blob(112, 86, 52, 50)
    d.polygon(sc(bell), fill=WINE)
    shade(im, mask_of(blob(100, 74, 24, 20)), WINEL[:3] + (150,), 9)
    m = new(); md = ImageDraw.Draw(m)
    for _ in range(600):
        x, y = rnd.uniform(60, 164), rnd.uniform(36, 136); r = rnd.uniform(0.3, 0.8)
        md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(rnd.choice([(130, 30, 48), (30, 2, 8)])) + (70,))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(bell)))
    im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    for k in range(8):
        a = 2 * math.pi * k / 8
        d.line(sc([(112 + math.cos(a) * 12, 86 + math.sin(a) * 12), (112 + math.cos(a) * 48, 86 + math.sin(a) * 46)]), fill=WINED[:3] + (110,), width=int(0.9 * S))
    d.polygon(sc(bell), outline=OL, width=int(1.3 * S))
    d.ellipse(sc([(64, 40), (160, 132)]), outline=RIMGLOW + (150,), width=int(1.2 * S))
    return outlined(im, 1.0)


# ---------------------------------------------------------------- the ink squid
INK, INKD, INKL = (26, 26, 36, 255), (8, 8, 14, 255), (84, 88, 118, 255)
PALE = (200, 226, 240)


def squid_side():
    rnd = random.Random(5103)
    im = new(); d = ImageDraw.Draw(im)
    # arms and the two tentacles held together in front, like a pen (to the left)
    for k in range(5):
        y0 = 104 + k * 4
        pts = spline([(70, y0), (50, y0 + (k - 2) * 1.5), (30, 112 + (k - 2) * 2.2), (18, 114 + (k - 2) * 2)], 6)
        feeler(d, pts, INKD if k % 2 else INK, 3.4 - abs(k - 2) * 0.4)
    feeler(d, spline([(70, 112), (40, 113), (10, 112), (4, 114)], 6), INK, 1.6)
    d.ellipse(sc([(0, 110), (8, 118)]), fill=INK, outline=OL)
    # the mantle, long, the fins at its tip
    d.polygon(sc(smooth([(176, 104), (196, 82), (212, 92), (206, 112), (212, 132), (196, 142), (176, 120)], 5)), fill=INKD, outline=OL)
    mantle = smooth([(70, 100), (100, 92), (150, 94), (196, 104), (214, 112), (196, 120), (150, 130), (100, 132), (70, 124)], 8)
    d.polygon(sc(mantle), fill=INK)
    shade(im, mask_of(blob(130, 100, 60, 6)), INKL[:3] + (160,), 5)
    mottle(im, mantle, rnd, 40, [(60, 70, 110, 150), (10, 10, 20, 200)], 0.8, 2.0, 0.5)
    d = ImageDraw.Draw(im)
    d.polygon(sc(mantle), outline=OL, width=int(1.2 * S))
    # the head and its great pale eye
    d.polygon(sc(blob(74, 112, 12, 13)), fill=INK, outline=OL)
    glow = new(); gd = ImageDraw.Draw(glow)
    gd.ellipse(sc([(64, 101), (86, 123)]), fill=PALE + (120,))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    eye(d, 75, 111, 6.4, iris=(30, 40, 60, 255))
    d.ellipse(sc([(69, 105), (81, 117)]), outline=PALE + (255,), width=int(1.0 * S))
    return outlined(im, 1.1)


def squid_top():
    rnd = random.Random(5104)
    im = new(); d = ImageDraw.Draw(im)
    for k in range(5):
        x0 = 104 + k * 4
        pts = spline([(x0, 72), (x0 + (k - 2) * 1.5, 50), (112 + (k - 2) * 2.2, 30), (112 + (k - 2) * 2, 18)], 6)
        feeler(d, pts, INKD if k % 2 else INK, 3.2 - abs(k - 2) * 0.4)
    for s in (1, -1):
        d.polygon(sc(smooth([(112, 176), (112 + s * 22, 190), (112 + s * 14, 206), (112, 210)], 4)), fill=INKD, outline=OL)
    spine = spline([(112, 70), (112, 120), (112, 170), (112, 208)], 10)
    top, bot = tubei(spine, [30, 34, 26, 6])
    mantle = top + bot[::-1]
    d.polygon(sc(mantle), fill=INK)
    shade(im, mask_of(blob(112, 140, 6, 60)), INKL[:3] + (150,), 5)
    mottle(im, mantle, rnd, 40, [(60, 70, 110, 150), (10, 10, 20, 200)], 0.8, 2.0, 0.5)
    d = ImageDraw.Draw(im)
    d.polygon(sc(mantle), outline=OL, width=int(1.2 * S))
    d.polygon(sc(blob(112, 76, 16, 10)), fill=INK, outline=OL)
    for s in (1, -1):
        glow = new(); gd = ImageDraw.Draw(glow)
        gd.ellipse(sc([(112 + s * 16 - 8, 68), (112 + s * 16 + 8, 84)]), fill=PALE + (120,))
        im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(2.5 * S)))
        d = ImageDraw.Draw(im)
        eye(d, 112 + s * 15, 76, 4.6, iris=(30, 40, 60, 255))
    return outlined(im, 1.1)


# redrawn in art_redraw592.py: save_all('Fish_Pit_PhantomJelly', jelly_side(), jelly_top(), flip=True)
save_all('Fish_Pit_InkSquid', squid_side(), squid_top(), flip=True)
print('ok')
