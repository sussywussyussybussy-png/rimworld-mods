# Redraw: two more of the plainest creatures of the pit.
#   Fish_Pit_MoonCuttle       the drowned garden's moon cuttlefish: was a lilac capsule. Now a proper cuttlefish: a
#                             broad mantle with a frilled fin skirt all round it, pearl-violet with dark zebra bands
#                             rippling across it, W-pupilled eyes, eight arms bunched forward and two long feeding
#                             tentacles, and a faint silver sheen along the back like moonlight through water
#   Fish_Pit_WaterwheelWhale  the watermill's arsinoitherium: was a brown blob with two flat boards. Now the beast itself:
#                             a long heavy rhino-like body on thick pillar legs, two huge hollow horns side by side
#                             sweeping up and forward from the nose, a little pair behind them, dark oak-brown mottled
#                             with wet grain lines, and water running off its flank
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_cuttlewheel.py "<mod>/Textures/OpenSeas"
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


# ---------------------------------------------------------------- the moon cuttlefish
CU, CUD, CUL, BAND = (186, 170, 226, 255), (128, 108, 176, 255), (232, 224, 250, 255), (58, 44, 86, 255)
FIN = (206, 194, 240, 200)


def bands_on(im, body, xs, w, slant, y0=80, y1=140, vertical=True, seed=1):
    # zebra bands, broken into wavy dashes of uneven weight
    rnd = random.Random(seed)
    m = new(); md = ImageDraw.Draw(m)
    for i, x in enumerate(xs):
        t = y0
        while t < y1:
            L = rnd.uniform(6, 14)
            seg = [(x + slant * ((t + L * k / 4.0 - y0) / (y1 - y0) - 0.5) + math.sin((t + L * k / 4.0) * 0.25 + i) * 2.4, t + L * k / 4.0) for k in range(5)]
            if not vertical: seg = [(b, a) for a, b in seg]
            md.line(sc(seg), fill=BAND[:3] + (rnd.randint(150, 210),), width=max(1, int(w * rnd.uniform(0.6, 1.2) * S)), joint='curve')
            t += L + rnd.uniform(1.5, 4)
    m = m.filter(ImageFilter.GaussianBlur(0.7 * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body)))
    im.alpha_composite(m)


def weye(d, x, y, r):
    d.ellipse(sc([(x - r - 0.9, y - r - 0.9), (x + r + 0.9, y + r + 0.9)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(236, 220, 150, 255))
    # the W pupil
    pts = [(x - r * 0.75, y - r * 0.2), (x - r * 0.38, y + r * 0.45), (x, y - r * 0.05), (x + r * 0.38, y + r * 0.45), (x + r * 0.75, y - r * 0.2)]
    d.line(sc(pts), fill=(20, 16, 28, 255), width=max(1, int(r * 0.42 * S)), joint='curve')


def cuttle_side():
    im = new(); d = ImageDraw.Draw(im)
    # the fin skirt, hugging the mantle all round, frilled
    skirt = blob(86, 112, 70, 29, n=140, wob=lambda a: 1.0 + 0.03 * math.sin(a * 30))
    d.polygon(sc(skirt), fill=FIN)
    for k in range(48):
        a = 2 * math.pi * k / 48
        d.line(sc([(86 + 60 * math.cos(a), 112 + 20 * math.sin(a)), (86 + 69 * math.cos(a), 112 + 28 * math.sin(a))]), fill=CUD[:3] + (120,), width=max(1, int(0.6 * S)))
    body = blob(86, 112, 63, 21, n=100)
    top = [p for p in body if p[1] <= 112]; bot = [p for p in body if p[1] > 112]
    d.polygon(sc(body), fill=CU)
    shade(im, mask_of(blob(86, 126, 60, 9)), CUD[:3] + (170,), 3.0)
    bands_on(im, body, [36 + i * 14 for i in range(8)], 2.6, 14, 86, 138, True, 11)
    shade(im, mask_of(blob(86, 98, 56, 6)), CUL[:3] + (170,), 2.5)
    d = ImageDraw.Draw(im)
    # the head and the arms
    head = spline([(140, 100), (156, 94), (170, 100), (174, 114), (166, 126), (150, 128), (140, 122)], 8)
    d.polygon(sc(head), fill=CU)
    shade(im, mask_of(head), CUD[:3] + (90,), 3.0)
    d = ImageDraw.Draw(im)
    for k in range(5):
        y0 = 104 + k * 4.5
        pts = spline([(168, y0), (182, y0 - 2 + k * 1.2), (196, y0 - 4 + k * 2.6), (204, y0 - 2 + k * 3.4)], 6)
        d.line(sc(pts), fill=OL, width=int(3.6 * S), joint='curve')
        d.line(sc(pts), fill=CU if k % 2 else CUL, width=int(2.2 * S), joint='curve')
    for s in (-1, 1):                                                       # the two long feeding tentacles
        pts = spline([(170, 112), (190, 112 + s * 6), (210, 110 + s * 12), (216, 110 + s * 18)], 8)
        d.line(sc(pts), fill=OL, width=int(2.0 * S), joint='curve')
        d.line(sc(pts), fill=CUL, width=int(1.0 * S), joint='curve')
        ex, ey = pts[-1]
        d.ellipse(sc([(ex - 2.4, ey - 1.6), (ex + 2.4, ey + 1.6)]), fill=CU, outline=OL, width=max(1, int(0.6 * S)))
    weye(d, 158, 108, 5.0)
    out = outlined(im)
    soft_glow(out, [(60 + k * 14, 96, 8) for k in range(6)], (220, 230, 255), 6.0, a=34)
    return out


def cuttle_top():
    im = new(); d = ImageDraw.Draw(im)
    # mantle seen from above: an oval with the fin skirt round it
    skirt = blob(112, 120, 44, 66, n=120, wob=lambda a: 1.0 + 0.035 * math.sin(a * 22))
    d.polygon(sc(skirt), fill=FIN)
    for k in range(40):
        a = 2 * math.pi * k / 40
        d.line(sc([(112 + 34 * math.cos(a), 122 + 56 * math.sin(a)), (112 + 43 * math.cos(a), 120 + 65 * math.sin(a))]), fill=CUD[:3] + (110,), width=max(1, int(0.6 * S)))
    body = blob(112, 122, 34, 56, n=90)
    d.polygon(sc(body), fill=CU)
    bands_on(im, body, [76 + i * 13 for i in range(9)], 2.6, 10, 74, 152, False, 12)
    shade(im, mask_of(blob(112, 122, 10, 48)), CUL[:3] + (150,), 4.0)
    d = ImageDraw.Draw(im)
    head = blob(112, 56, 22, 14)
    d.polygon(sc(head), fill=CU)
    for k in range(8):
        a = math.radians(-90 + (k - 3.5) * 9)
        pts = spline([(112 + (k - 3.5) * 3.5, 40), (112 + (k - 3.5) * 4.4, 28), (112 + (k - 3.5) * 5.0, 16)], 6)
        d.line(sc(pts), fill=OL, width=int(3.6 * S), joint='curve')
        d.line(sc(pts), fill=CUL if k % 2 else CU, width=int(2.2 * S), joint='curve')
    for s in (-1, 1):
        pts = spline([(112 + s * 4, 38), (112 + s * 10, 20), (112 + s * 16, 6), (112 + s * 20, 0)], 8)
        d.line(sc(pts), fill=OL, width=int(2.0 * S), joint='curve')
        d.line(sc(pts), fill=CUL, width=int(1.0 * S), joint='curve')
        weye(d, 112 + s * 19, 58, 4.8)
    out = outlined(im)
    soft_glow(out, [(112, 90 + k * 12, 9) for k in range(5)], (220, 230, 255), 6.0, a=34)
    return out


# ---------------------------------------------------------------- the arsinoitherium
OAK, OAKD, OAKL, HORN, HORND = (92, 66, 44, 255), (52, 36, 24, 255), (138, 104, 72, 255), (190, 170, 136, 255), (120, 100, 76, 255)


def grain(im, body, rnd, n, box):
    m = new(); md = ImageDraw.Draw(m)
    x0, y0, x1, y1 = box
    for _ in range(n):
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1)
        L = rnd.uniform(10, 26); a = rnd.uniform(-0.25, 0.25)
        pts = [(x + t * L * math.cos(a), y + t * L * math.sin(a) + math.sin(t * 6 + x) * 1.2) for t in [k / 6.0 for k in range(7)]]
        md.line(sc(pts), fill=(OAKD[:3] + (150,)) if rnd.random() < 0.6 else (OAKL[:3] + (120,)), width=max(1, int(0.8 * S)), joint='curve')
    m = m.filter(ImageFilter.GaussianBlur(0.4 * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body)))
    im.alpha_composite(m)


def horn(d, base, tip, w):
    bx, by = base; tx, ty = tip
    a = math.atan2(ty - by, tx - bx); nx, ny = -math.sin(a), math.cos(a)
    mid = ((bx + tx) / 2 - nx * w * 0.2, (by + ty) / 2 - ny * w * 0.2)
    left = spline([(bx - nx * w / 2, by - ny * w / 2), (mid[0] - nx * w * 0.32, mid[1] - ny * w * 0.32), (tx, ty)], 8)
    right = spline([(tx, ty), (mid[0] + nx * w * 0.32, mid[1] + ny * w * 0.32), (bx + nx * w / 2, by + ny * w / 2)], 8)
    d.polygon(sc(left + right), fill=HORN)
    d.line(sc(right), fill=HORND, width=max(1, int(1.6 * S)), joint='curve')
    for k in range(1, 5):                                                   # growth rings
        t = k / 5.5
        p = (bx + (tx - bx) * t, by + (ty - by) * t); ww = w * (1 - t) * 0.5
        d.line(sc([(p[0] - nx * ww, p[1] - ny * ww), (p[0] + nx * ww, p[1] + ny * ww)]), fill=HORND[:3] + (150,), width=max(1, int(0.7 * S)))


def leg(d, x, y, h, w, col):
    pts = spline([(x - w / 2, y), (x - w / 2 - 1, y + h * 0.5), (x - w / 2 + 1, y + h), (x + w / 2 + 1, y + h), (x + w / 2 + 1, y + h * 0.5), (x + w / 2, y)], 6)
    d.polygon(sc(pts), fill=col)
    for k in range(3):
        d.ellipse(sc([(x - w / 2 + 1 + k * (w - 2) / 3.0, y + h - 2), (x - w / 2 + 1 + (k + 1) * (w - 2) / 3.0, y + h + 1.5)]), fill=(70, 60, 50, 255))


def arsino_side():
    rnd = random.Random(4301)
    im = new(); d = ImageDraw.Draw(im)
    leg(d, 52, 122, 34, 15, OAKD); leg(d, 132, 122, 34, 15, OAKD)                 # far legs
    top = spline([(20, 112), (28, 88), (60, 74), (110, 74), (146, 82), (166, 92), (182, 98)], 12)
    bot = spline([(20, 112), (30, 130), (70, 140), (120, 140), (156, 128), (176, 116), (186, 108)], 12)
    body = poly(top, bot)
    d.polygon(sc(body), fill=OAK)
    leg(d, 62, 124, 36, 17, OAK); leg(d, 142, 120, 38, 17, OAK)                   # near legs
    head = spline([(156, 86), (178, 82), (198, 90), (210, 104), (208, 116), (192, 122), (172, 120), (156, 110)], 8)
    d.polygon(sc(head), fill=OAK)
    d.polygon(sc(spline([(166, 90), (170, 80), (176, 88)], 4)), fill=OAK)       # the little ear
    full = poly(top, bot)
    shade(im, mask_of(poly(top, [(x, y + 14) for x, y in top])), OAKD[:3] + (150,), 3.0)
    shade(im, mask_of(poly([(x, y - 12) for x, y in bot], bot)), OAKD[:3] + (190,), 3.0)
    mottle(im, full, rnd, 40, [OAKL[:3] + (90,), OAKD[:3] + (110,)], 3, 8, blur=2.0)
    grain(im, full, rnd, 46, (24, 78, 180, 136))
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(70, 136), (100, 138), (130, 134)], 6)), fill=OAKD, width=int(1.0 * S))   # belly fold
    d.line(sc(spline([(170, 96), (166, 106), (172, 116)], 6)), fill=OAKD, width=int(1.0 * S))   # the cheek
    # the horns: two great ones side by side, the far one just behind, and a small pair over the eyes
    HORN_ = HORN
    globals()['HORN'] = (150, 132, 104, 255)
    horn(d, (184, 90), (200, 30), 15)                                             # the far horn, in shadow
    globals()['HORN'] = HORN_
    horn(d, (196, 96), (222, 40), 18)
    horn(d, (176, 88), (182, 74), 7)
    d.line(sc(spline([(196, 112), (204, 114), (206, 110)], 4)), fill=OL, width=int(1.0 * S))   # the mouth
    d.ellipse(sc([(203, 102), (206, 105)]), fill=OAKD)                                         # nostril
    eye(d, 180, 98, 1.8, iris=(30, 20, 14, 255))
    d.line(sc([(22, 104), (12, 112), (10, 120)]), fill=OAKD, width=int(2.2 * S), joint='curve')   # the tail
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for x in (84, 104, 122):                                                    # water dripping off the belly
        y0 = 141 + rnd.uniform(-1, 1)
        od.line(sc([(x, y0), (x, y0 + 5)]), fill=(170, 210, 225, 150), width=max(1, int(0.9 * S)))
        od.ellipse(sc([(x - 1.1, y0 + 6), (x + 1.1, y0 + 8.4)]), fill=(200, 232, 242, 190))
    for k in range(5):                                                          # and a wet sheen on the back
        od.line(sc(spline([(60 + k * 20, 80 - k * 0.6), (68 + k * 20, 79 - k * 0.6), (74 + k * 20, 81)], 4)), fill=(200, 220, 225, 70), width=max(1, int(1.2 * S)))
    return out


def arsino_top():
    rnd = random.Random(4302)
    im = new(); d = ImageDraw.Draw(im)
    for sx, sy in ((-1, 70), (1, 70), (-1, 150), (1, 150)):                        # the legs, splayed out
        d.polygon(sc(blob(112 + sx * 38, sy, 10, 12)), fill=OAKD)
    body = spline([(112, 44), (138, 56), (148, 100), (146, 150), (134, 186), (112, 196), (90, 186), (78, 150), (76, 100), (86, 56), (112, 44)], 12)
    d.polygon(sc(body), fill=OAK)
    head = spline([(112, 14), (126, 22), (130, 44), (122, 60), (102, 60), (94, 44), (98, 22), (112, 14)], 8)
    d.polygon(sc(head), fill=OAK)
    shade(im, mask_of(blob(112, 120, 14, 70)), OAKL[:3] + (90,), 6.0)
    mottle(im, body, rnd, 50, [OAKL[:3] + (90,), OAKD[:3] + (110,)], 3, 9, blur=2.0)
    m = new(); md = ImageDraw.Draw(m)
    for _ in range(40):
        x, y = rnd.uniform(80, 144), rnd.uniform(50, 190); L = rnd.uniform(10, 24)
        pts = [(x + math.sin(t * 6 + y) * 1.2, y + t * L) for t in [k / 6.0 for k in range(7)]]
        md.line(sc(pts), fill=OAKD[:3] + (150,), width=max(1, int(0.8 * S)), joint='curve')
    m = m.filter(ImageFilter.GaussianBlur(0.4 * S)); m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body))); im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 196), (112, 212)]), fill=OAKD, width=int(2.4 * S))
    for s in (-1, 1):
        horn(d, (112 + s * 6, 30), (112 + s * 12, 0), 12)
        horn(d, (112 + s * 12, 44), (112 + s * 16, 34), 6)
        eye(d, 112 + s * 14, 50, 1.8, iris=(30, 20, 14, 255))
    return outlined(im)


save_all('Fish_Pit_MoonCuttle', cuttle_side(), cuttle_top())
# (redrawn in art_redraw594.py) save_all('Fish_Pit_WaterwheelWhale', arsino_side(), arsino_top())
print('ok')
