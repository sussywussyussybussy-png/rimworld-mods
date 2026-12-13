# Layer seven's new life (PitLayerSevenLife.cs): four creatures, one for each of the seventh layer's seasons.
#   Fish_Pit_Moony          a silver moony: a diamond of mirror-silver, high sickle fins tipped yellow, two dark bands
#                           at the head, one through the eye
#   Fish_Pit_CleanerWrasse  a cleaner wrasse of the prism caves: a slim cigar of a fish, its back split into every
#                           colour from red at the snout to violet at the tail, over the cleaner's black stripe
#   Fish_Pit_TullyMonster   a Tully monster: a soft segmented body, a long thin trunk ending in a little toothed claw,
#                           and a bar straight across its back with an eye at each end
#   Fish_Pit_Stargazer      a stargazer: a stout box-headed fish speckled white like stars, its eyes on the top of its
#                           head and its fringed mouth turned straight up
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_layersevenlife.py "<mod>/Textures/OpenSeas"
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_layersixlife.py "<mod>/Textures/OpenSeas"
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







# ---------------------------------------------------------------- the silver moony (the mirror floor, at night)
MS, MSD, MSL, MY = (196, 204, 214, 255), (120, 130, 146, 255), (246, 250, 255, 255), (238, 206, 80, 255)


def mirror_streaks(im, body, rnd, n, vertical=True):
    # long bright reflections across the silver, the mirror floor shining up into it
    m = new(); md = ImageDraw.Draw(m)
    xs = [p[0] for p in body]; ys = [p[1] for p in body]
    for _ in range(n):
        if vertical:
            x = rnd.uniform(min(xs), max(xs)); w = rnd.uniform(1.5, 5)
            md.polygon(sc([(x - w, min(ys)), (x + w, min(ys)), (x + w - 6, max(ys)), (x - w - 6, max(ys))]), fill=(255, 255, 255, rnd.randint(60, 140)))
        else:
            y = rnd.uniform(min(ys), max(ys)); w = rnd.uniform(1.5, 4)
            md.polygon(sc([(min(xs), y - w), (max(xs), y - w + 4), (max(xs), y + w + 4), (min(xs), y + w)]), fill=(255, 255, 255, rnd.randint(60, 130)))
    m = m.filter(ImageFilter.GaussianBlur(1.6 * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body)))
    im.alpha_composite(m)


def moony_side():
    rnd = random.Random(71)
    im = new(); d = ImageDraw.Draw(im)
    # the high sickle fins, up and down from the diamond, tipped yellow; the little tail
    d.polygon(sc(smooth([(98, 66), (112, 30), (124, 10), (132, 18), (140, 60), (150, 84)], 5)), fill=MSD)
    d.polygon(sc(smooth([(98, 150), (112, 186), (124, 208), (132, 200), (140, 158), (150, 134)], 5)), fill=MSD)
    for pts in (blob(126, 16, 8, 7), blob(126, 202, 8, 7)):
        d.polygon(sc(pts), fill=MY)
    d.polygon(sc([(166, 104), (196, 84), (204, 110), (196, 134), (166, 114)]), fill=(214, 220, 228, 200))
    # the diamond body
    body = smooth([(30, 104), (64, 72), (104, 54), (142, 70), (170, 102), (170, 116), (142, 148), (104, 162), (64, 144), (30, 112), (30, 104)], 8)
    d.polygon(sc(body), fill=MS)
    shade(im, mask_of(blob(104, 72, 70, 20)), MSD[:3] + (200,), 9)
    shade(im, mask_of(blob(100, 140, 60, 14)), MSL[:3] + (230,), 8)
    mirror_streaks(im, body, rnd, 9)
    d = ImageDraw.Draw(im)
    # the two dark bands at the head: one through the eye, one along the gill cover
    band = new(); bd = ImageDraw.Draw(band)
    bd.polygon(sc([(42, 76), (54, 76), (56, 140), (44, 140)]), fill=(30, 30, 40, 220))
    bd.polygon(sc([(66, 66), (76, 64), (78, 150), (68, 150)]), fill=(30, 30, 40, 170))
    band = band.filter(ImageFilter.GaussianBlur(1.2 * S))
    band.putalpha(ImageChops.multiply(band.split()[3], mask_of(body)))
    im.alpha_composite(band)
    d = ImageDraw.Draw(im)
    for k in range(7):
        for j in range(8):
            x = 84 + k * 11 + (j % 2) * 5; y = 74 + j * 10
            if mask_of(body).getpixel((int(x * S), int(y * S))) > 0:
                d.arc(sc([(x - 5, y - 4), (x + 5, y + 4)]), 200, 340, fill=(90, 100, 120, 90), width=int(0.6 * S))
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    d.polygon(sc([(84, 112), (108, 104), (106, 118)]), fill=(220, 226, 236, 230), outline=OL)
    d.line(sc([(30, 108), (38, 110)]), fill=OL, width=int(1.1 * S))
    eye(d, 48, 98, 6.5, iris=(20, 22, 30, 255))
    return outlined(im, 1.3)


def moony_top():
    rnd = random.Random(72)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(112, 168), (96, 200), (112, 192), (128, 200)]), fill=(214, 220, 228, 220))
    # from above it is a blade, thin as a coin on edge
    spine = spline([(112, 26), (112, 70), (112, 120), (112, 170)], 10)
    top, bot = tubei(spine, [10, 20, 18, 8])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=MS)
    shade(im, mask_of(blob(112, 100, 3, 70)), MSL[:3] + (240,), 3)
    mirror_streaks(im, body, rnd, 6, vertical=False)
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 60), (112, 160)]), fill=MY, width=int(2.2 * S))
    for s in (1, -1):
        d.polygon(sc([(112 + s * 9, 84), (112 + s * 26, 100), (112 + s * 10, 100)]), fill=(214, 220, 228, 220), outline=OL)
    band = new(); bd = ImageDraw.Draw(band)
    bd.rectangle(sc([(96, 40), (128, 48)]), fill=(30, 30, 40, 220)); bd.rectangle(sc([(96, 56), (128, 62)]), fill=(30, 30, 40, 170))
    band = band.filter(ImageFilter.GaussianBlur(1 * S)); band.putalpha(ImageChops.multiply(band.split()[3], mask_of(body))); im.alpha_composite(band)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    eye(d, 106, 42, 3.6, iris=(20, 22, 30, 255)); eye(d, 118, 42, 3.6, iris=(20, 22, 30, 255))
    return outlined(im, 1.2)


# ---------------------------------------------------------------- the rainbow cleaner wrasse (the prism caves, by day)
RAIN = [(240, 70, 80), (250, 150, 60), (250, 220, 80), (100, 220, 120), (70, 170, 250), (150, 100, 240)]


def rainbow_over(im, body, x0, x1, y0, y1, alpha=235, horizontal=True):
    m = new(); md = ImageDraw.Draw(m)
    n = len(RAIN)
    for i, c in enumerate(RAIN):
        if horizontal:
            a, b = x0 + (x1 - x0) * i / n, x0 + (x1 - x0) * (i + 1) / n
            md.rectangle(sc([(a, y0), (b + 2, y1)]), fill=c + (alpha,))
        else:
            a, b = y0 + (y1 - y0) * i / n, y0 + (y1 - y0) * (i + 1) / n
            md.rectangle(sc([(x0, a), (x1, b + 2)]), fill=c + (alpha,))
    m = m.filter(ImageFilter.GaussianBlur(4 * S))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body)))
    im.alpha_composite(m)


def wrasse_side():
    rnd = random.Random(73)
    im = new(); d = ImageDraw.Draw(im)
    FIN = (120, 150, 230, 210)
    # the long low back fin and the anal fin, the fan tail
    d.polygon(sc(smooth([(60, 92), (90, 78), (140, 78), (176, 90)], 6) + [(176, 98), (60, 98)]), fill=FIN)
    d.polygon(sc(smooth([(110, 128), (140, 140), (172, 130)], 6) + [(172, 120), (110, 120)]), fill=FIN)
    d.polygon(sc([(178, 104), (210, 86), (214, 112), (210, 136), (178, 118)]), fill=(150, 100, 240, 220))
    # the slim cigar body with a pointed snout
    spine = spline([(14, 110), (40, 108), (90, 106), (150, 108), (184, 110)], 10)
    top, bot = tubei(spine, [6, 30, 40, 30, 16])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=(250, 246, 236, 255))
    # the prism: the upper half split into every colour, head red to tail violet
    upper = top + [(p[0], 108) for p in top[::-1]]
    rainbow_over(im, upper, 20, 186, 60, 112)
    shade(im, mask_of(blob(100, 124, 70, 8)), (255, 255, 255, 220), 5)
    d = ImageDraw.Draw(im)
    # the cleaner's black stripe, snout to tail, widening; blue-edged as on the real thing
    stripe = new(); sd = ImageDraw.Draw(stripe)
    sd.polygon(sc([(14, 109), (60, 104), (120, 101), (186, 98), (214, 102), (214, 116), (186, 118), (120, 114), (60, 113), (14, 111)]), fill=(20, 20, 30, 255))
    stripe = stripe.filter(ImageFilter.GaussianBlur(0.6 * S))
    edge = glow_of(stripe, (90, 200, 255), 1.6, 1.6)
    edge.putalpha(ImageChops.multiply(edge.split()[3], mask_of(body)))
    im.alpha_composite(edge)
    stripe.putalpha(ImageChops.multiply(stripe.split()[3], mask_of(body + [(214, 98), (214, 120)])))
    im.alpha_composite(stripe)
    d = ImageDraw.Draw(im)
    # the scales and the light catching on them, little prism sparks
    for k in range(14):
        for j in range(3):
            x = 46 + k * 10 + (j % 2) * 5; y = 92 + j * 8
            d.arc(sc([(x - 4, y - 3), (x + 4, y + 3)]), 200, 340, fill=(60, 40, 80, 70), width=int(0.6 * S))
    for _ in range(14):
        x, y = rnd.uniform(40, 170), rnd.uniform(90, 104)
        c = rnd.choice(RAIN)
        d.ellipse(sc([(x - 1.1, y - 1.1), (x + 1.1, y + 1.1)]), fill=(255, 255, 255, 230))
        d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=c + (255,))
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    d.polygon(sc([(60, 112), (82, 104), (80, 120)]), fill=(255, 255, 255, 180), outline=OL)
    d.arc(sc([(36, 96), (58, 126)]), 290, 70, fill=OL, width=int(1 * S))
    d.line(sc([(14, 110), (20, 112)]), fill=OL, width=int(1.1 * S))
    eye(d, 30, 104, 4.2, iris=(200, 40, 50, 255))
    return outlined(im, 1.3)


def wrasse_top():
    rnd = random.Random(74)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(112, 176), (94, 208), (112, 200), (130, 208)]), fill=(150, 100, 240, 220))
    spine = spline([(112, 18), (112, 60), (112, 120), (112, 180)], 10)
    top, bot = tubei(spine, [4, 22, 20, 8])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=(250, 246, 236, 255))
    rainbow_over(im, body, 90, 134, 24, 180, horizontal=False)
    d = ImageDraw.Draw(im)
    d.line(sc([(112, 20), (112, 186)]), fill=(20, 20, 30, 255), width=int(3 * S))
    for s in (1, -1):
        d.polygon(sc([(112 + s * 9, 66), (112 + s * 26, 80), (112 + s * 10, 82)]), fill=(255, 255, 255, 190), outline=OL)
    for _ in range(10):
        x, y = rnd.uniform(104, 120), rnd.uniform(50, 160)
        d.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=(255, 255, 255, 230))
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    eye(d, 106, 34, 3, iris=(200, 40, 50, 255)); eye(d, 118, 34, 3, iris=(200, 40, 50, 255))
    return outlined(im, 1.2)


# ---------------------------------------------------------------- the Tully monster (the fossil bed, at night)
TU, TUD, TUL, TUB = (150, 138, 160, 255), (88, 76, 100, 255), (204, 192, 206, 255), (196, 150, 90, 255)


def tully_side():
    rnd = random.Random(75)
    im = new(); d = ImageDraw.Draw(im)
    # the tail fins: a diamond rudder, a fin above and below
    d.polygon(sc([(176, 104), (204, 86), (216, 104), (204, 122), (176, 112)]), fill=TUD)
    d.polygon(sc([(150, 98), (166, 80), (176, 100)]), fill=TUD)
    d.polygon(sc([(150, 114), (166, 132), (176, 112)]), fill=TUD)
    # the soft segmented body
    spine = spline([(70, 108), (100, 104), (140, 106), (178, 108)], 10)
    top, bot = tubei(spine, [24, 32, 26, 10])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=TU)
    shade(im, mask_of(blob(120, 94, 60, 8)), TUD[:3] + (200,), 6)
    shade(im, mask_of(blob(116, 118, 50, 6)), TUL[:3] + (200,), 5)
    mottle(im, body, rnd, 26, [(110, 96, 120, 110), (220, 200, 220, 90)], 1.5, 3.5)
    d = ImageDraw.Draw(im)
    for k in range(10):
        x = 78 + k * 9.5
        d.line(sc([(x, 92), (x + 2, 122)]), fill=(60, 48, 70, 140), width=int(0.8 * S))
        d.line(sc([(x + 3, 96), (x + 4, 104)]), fill=TUB[:3] + (160,), width=int(1.4 * S))
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    # the eye bar across its back, seen end on: a stalk with an eye at its end
    d.line(sc([(96, 94), (92, 66)]), fill=OL, width=int(4.2 * S))
    d.line(sc([(96, 94), (92, 66)]), fill=TU, width=int(2.4 * S))
    eye(d, 92, 62, 5, iris=(30, 20, 40, 255))
    # the long thin trunk forward, and the little toothed claw at its end
    trunk = spline([(72, 108), (54, 112), (36, 118), (22, 128), (14, 136)], 10)
    feeler(d, trunk, TU, 3.4)
    d.polygon(sc([(14, 136), (4, 130), (6, 138)]), fill=TUD, outline=OL)
    d.polygon(sc([(14, 136), (6, 146), (12, 146)]), fill=TUD, outline=OL)
    for k in range(4):
        d.line(sc([(6 + k * 1.6, 135 + k * 1.2), (9 + k * 1.6, 136 + k * 1.2)]), fill=(240, 236, 220, 255), width=int(0.8 * S))
    return outlined(im, 1.3)


def tully_top():
    rnd = random.Random(76)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(112, 174), (92, 200), (112, 214), (132, 200)]), fill=TUD)
    spine = spline([(112, 76), (112, 110), (112, 150), (112, 178)], 10)
    top, bot = tubei(spine, [22, 30, 22, 8])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=TU)
    shade(im, mask_of(blob(112, 130, 4, 50)), TUD[:3] + (200,), 4)
    d = ImageDraw.Draw(im)
    for k in range(9):
        y = 84 + k * 10
        d.line(sc([(98, y), (126, y + 1)]), fill=(60, 48, 70, 140), width=int(0.8 * S))
        d.ellipse(sc([(109, y + 2), (115, y + 6)]), fill=TUB[:3] + (170,))
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    # the eye bar straight across, as wide as a hand, an eye at each end: the thing nobody could explain
    d.line(sc([(70, 92), (154, 92)]), fill=OL, width=int(5 * S))
    d.line(sc([(70, 92), (154, 92)]), fill=TU, width=int(3 * S))
    eye(d, 68, 92, 5.5, iris=(30, 20, 40, 255)); eye(d, 156, 92, 5.5, iris=(30, 20, 40, 255))
    trunk = spline([(112, 78), (110, 56), (114, 36), (112, 20)], 10)
    feeler(d, trunk, TU, 3.4)
    d.polygon(sc([(112, 20), (104, 10), (110, 12)]), fill=TUD, outline=OL)
    d.polygon(sc([(112, 20), (120, 10), (114, 12)]), fill=TUD, outline=OL)
    return outlined(im, 1.2)


# ---------------------------------------------------------------- the stargazer (the fallen stars, by day)
SG, SGD, SGL = (112, 104, 112, 255), (48, 44, 56, 255), (196, 186, 170, 255)


def star_spots(im, body, rnd, n):
    m = new(); md = ImageDraw.Draw(m)
    xs = [p[0] for p in body]; ys = [p[1] for p in body]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        r = rnd.uniform(0.8, 2.2)
        md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(250, 246, 230, 235))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body)))
    im.alpha_composite(glow_of(m, (200, 220, 255), 1.4, 0.8))
    im.alpha_composite(m)


def stargazer_side():
    rnd = random.Random(77)
    im = new(); d = ImageDraw.Draw(im)
    # the fins: a short spiny one, a long soft one, the anal fin, the broad tail; the great fan of the pectoral
    d.polygon(sc([(110, 82), (118, 66), (128, 82)]), fill=SGD)
    d.polygon(sc(smooth([(132, 84), (150, 74), (180, 86)], 6) + [(180, 94), (132, 92)]), fill=SGD)
    d.polygon(sc(smooth([(124, 132), (150, 140), (178, 128)], 6) + [(178, 120), (124, 124)]), fill=SGD)
    d.polygon(sc([(182, 100), (212, 84), (216, 110), (212, 134), (182, 116)]), fill=SGD)
    # the stout body, the great box of a head with the eyes on its top, looking up
    body = smooth([(26, 86), (40, 72), (76, 70), (110, 80), (150, 90), (186, 100), (186, 114), (150, 124), (100, 136), (60, 138), (30, 128), (22, 104), (26, 86)], 8)
    d.polygon(sc(body), fill=SG)
    shade(im, mask_of(blob(90, 80, 70, 14)), SGD[:3] + (220,), 8)
    shade(im, mask_of(blob(90, 132, 60, 8)), SGL[:3] + (220,), 6)
    star_spots(im, body, rnd, 70)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    # the upturned mouth at the front of the head, fringed lips, a vertical slot
    d.polygon(sc([(26, 82), (40, 76), (36, 110), (24, 108)]), fill=(70, 30, 40, 255), outline=OL)
    for k in range(7):
        y = 80 + k * 4.4
        d.line(sc([(26 - 0.2 * k, y), (20 - 0.2 * k, y + 1.5)]), fill=SGL, width=int(0.9 * S))
    # the pectoral fan, and the venom spine behind the gill cover
    d.polygon(sc([(74, 112), (104, 98), (110, 124), (92, 140)]), fill=(140, 130, 140, 230), outline=OL)
    for k in range(5):
        d.line(sc([(76, 113), (100 + k * 2, 100 + k * 8)]), fill=(70, 64, 76, 200), width=int(0.7 * S))
    d.line(sc([(68, 96), (82, 88)]), fill=OL, width=int(2.6 * S)); d.line(sc([(68, 96), (82, 88)]), fill=(220, 210, 190, 255), width=int(1.2 * S))
    d.arc(sc([(48, 74), (76, 130)]), 300, 70, fill=OL, width=int(1.1 * S))
    # the eyes on the very top, staring up
    eye(d, 50, 72, 5.4, iris=(30, 30, 60, 255))
    return outlined(im, 1.3)


def stargazer_top():
    rnd = random.Random(78)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc([(112, 176), (90, 206), (112, 198), (134, 206)]), fill=SGD)
    for s in (1, -1):
        d.polygon(sc([(112 + s * 30, 88), (112 + s * 62, 104), (112 + s * 54, 134), (112 + s * 22, 118)]), fill=(140, 130, 140, 230))
    # the broad flat head, wider than the body, the eyes close together on top and the mouth's lip across the front
    body = smooth([(112, 24), (146, 30), (152, 70), (136, 120), (124, 170), (112, 184), (100, 170), (88, 120), (72, 70), (78, 30), (112, 24)], 8)
    d.polygon(sc(body), fill=SG)
    shade(im, mask_of(blob(112, 100, 16, 70)), SGD[:3] + (220,), 6)
    star_spots(im, body, rnd, 60)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    d.line(sc(smooth([(84, 32), (112, 26), (140, 32)], 6)), fill=SGL, width=int(2 * S))
    eye(d, 102, 48, 5, iris=(30, 30, 60, 255)); eye(d, 122, 48, 5, iris=(30, 30, 60, 255))
    for s in (1, -1):
        d.line(sc([(112 + s * 30, 74), (112 + s * 42, 70)]), fill=OL, width=int(2.4 * S))
    return outlined(im, 1.2)


save_all('Fish_Pit_Moony', moony_side(), moony_top(), flip=True)
save_all('Fish_Pit_CleanerWrasse', wrasse_side(), wrasse_top(), flip=True)
save_all('Fish_Pit_TullyMonster', tully_side(), tully_top(), flip=True)
save_all('Fish_Pit_Stargazer', stargazer_side(), stargazer_top(), flip=True)
print('ok')
