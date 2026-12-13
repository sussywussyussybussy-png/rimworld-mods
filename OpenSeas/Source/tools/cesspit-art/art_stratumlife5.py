# The stratum's new life, V (PitStratumLifeV.cs): four more creatures for four places of the ninth layer.
#   Fish_Pit_SpiceDragonet    the drowned kitchen, by day: a mandarin dragonet, a stocky little fish patterned in
#                             swirls of orange edged dark blue on electric blue, a tall spined first dorsal, big eyes
#   Fish_Pit_VigilPinecone    the drowned hall, at night: a pinecone fish, deep and stiff, armoured in heavy yellow
#                             plates each edged in black, stout separate spines on its back, a little light at each
#                             corner of its jaw
#   Fish_Pit_SemaphoreCuttle  the drowned station, by day: a cuttlefish with two arms held up stiff like the arms of a
#                             signal, bands of black and white rolling down its mantle (the passing cloud)
#   Fish_Pit_LengthsMackerel  the drowned lido, at night: a shoal of mackerel in a line, silver below, green-blue
#                             above barred in wavy black like the lane ropes, the little finlets to the tail
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife5.py "<mod>/Textures/OpenSeas"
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






def body_poly(top, bot):
    return top + bot[::-1]


# ---------------------------------------------------------------- the spice dragonet
DB, DB2, DO, DOE = (40, 112, 206, 255), (26, 76, 160, 255), (236, 124, 44, 255), (24, 34, 96, 255)


def swirls(im, poly, rnd, n, rmin, rmax):
    # orange worm-tracks edged dark blue, clipped to the body
    lay = new(); ld = ImageDraw.Draw(lay)
    xs = [p[0] for p in poly]; ys = [p[1] for p in poly]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        pts = [(x, y)]
        a = rnd.uniform(0, 6.28)
        for k in range(rnd.randint(3, 6)):
            a += rnd.uniform(-1.1, 1.1)
            r = rnd.uniform(rmin, rmax)
            x += math.cos(a) * r; y += math.sin(a) * r
            pts.append((x, y))
        sp = spline(pts, 6)
        ld.line(sc(sp), fill=DOE, width=int(4.2 * S), joint='curve')
        ld.line(sc(sp), fill=DO, width=int(2.6 * S), joint='curve')
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask_of(poly)))
    im.alpha_composite(lay)


def drag_side():
    rnd = random.Random(5011)
    im = new(); d = ImageDraw.Draw(im)
    # head to the left: a stocky body, a big rounded head, tapering to the tail
    spine = [(20, 112), (30, 109), (46, 108), (66, 109), (90, 110), (124, 112), (156, 114), (180, 116)]
    top, bot = tubei(spine, [12, 34, 46, 52, 48, 32, 18, 10])
    # the tall spined first dorsal and the long second dorsal, orange with blue lines
    d.polygon(sc(smooth([(88, 90), (92, 50), (104, 44), (112, 60), (114, 88)], 5)), fill=DO, outline=OL)
    for k in range(4): d.line(sc([(92 + k * 5, 90), (94 + k * 4.4, 50 + k * 4)]), fill=DOE, width=int(1.0 * S))
    d.polygon(sc(smooth([(118, 96), (130, 80), (160, 86), (180, 104), (176, 110), (150, 102), (120, 102)], 5)), fill=(220, 110, 40, 255), outline=OL)
    d.polygon(sc(smooth([(110, 130), (130, 144), (160, 140), (180, 126), (176, 120), (150, 126), (114, 128)], 5)), fill=(220, 110, 40, 255), outline=OL)
    for k in range(7):
        d.line(sc([(124 + k * 8, 100), (130 + k * 7.5, 86 + k * 2.4)]), fill=DOE, width=int(0.8 * S))
        d.line(sc([(118 + k * 8.5, 128), (126 + k * 8, 140 - k * 1.6)]), fill=DOE, width=int(0.8 * S))
    # the tail, rounded
    d.polygon(sc(smooth([(176, 114), (200, 98), (212, 114), (200, 132), (176, 120)], 5)), fill=(230, 120, 44, 255), outline=OL)
    for k in range(4): d.line(sc([(180, 116), (204, 102 + k * 9)]), fill=DOE, width=int(0.8 * S))
    poly = body_poly(top, bot)
    d.polygon(sc(poly), fill=DB, outline=OL)
    shade(im, mask_of([(p[0], p[1] - 3) for p in top] + [(180, 116), (20, 112)]), DB2, 4)
    swirls(im, poly, rnd, 28, 4, 9)
    d = ImageDraw.Draw(im)
    # the pectoral, a fan, blue edged orange
    d.polygon(sc(smooth([(70, 118), (84, 108), (96, 116), (94, 132), (74, 128)], 5)), fill=(60, 140, 220, 230), outline=OL)
    d.line(sc(smooth([(84, 108), (96, 116), (94, 132)], 5)), fill=DO, width=int(1.2 * S))
    # the eye, big and up high, and a little pursed mouth
    eye(d, 40, 100, 6.0, (20, 30, 60, 255))
    d.ellipse(sc([(14, 111), (22, 117)]), fill=(240, 150, 70, 255), outline=OL)
    return outlined(im)


def drag_top():
    rnd = random.Random(5012)
    im = new(); d = ImageDraw.Draw(im)
    spine = [(112, 16), (112, 26), (112, 46), (112, 84), (112, 124), (112, 164), (112, 186)]
    top, bot = tubei(spine, [14, 40, 54, 50, 34, 18, 10])
    for s in (-1, 1):
        fan = spline([(112 + s * 22, 66), (112 + s * 44, 62), (112 + s * 60, 78), (112 + s * 58, 98), (112 + s * 40, 106), (112 + s * 22, 98)], 6)
        d.polygon(sc(fan), fill=(60, 140, 220, 230), outline=OL)
        d.line(sc(fan[6:-6]), fill=DO, width=int(1.6 * S))
        for k in range(5): d.line(sc([(112 + s * 24, 82), (112 + s * (44 + k * 3), 64 + k * 9)]), fill=(30, 80, 160, 255), width=int(0.7 * S))
    d.polygon(sc(smooth([(112, 180), (94, 206), (112, 214), (130, 206), (112, 180)], 4)), fill=(230, 120, 44, 255), outline=OL)
    poly = body_poly(top, bot)
    d.polygon(sc(poly), fill=DB, outline=OL)
    swirls(im, poly, rnd, 30, 4, 9)
    d = ImageDraw.Draw(im)
    # the first dorsal, folded down along the back, seen from above as an orange stripe
    d.line(sc([(112, 74), (112, 104)]), fill=DO, width=int(3.0 * S))
    d.line(sc([(112, 74), (112, 104)]), fill=DOE, width=int(1.0 * S))
    eye(d, 98, 32, 5.4, (20, 30, 60, 255)); eye(d, 126, 32, 5.4, (20, 30, 60, 255))
    return outlined(im)


# ---------------------------------------------------------------- the vigil pinecone
PY, PY2, PK = (238, 196, 60, 255), (200, 150, 36, 255), (34, 26, 14, 255)


def plates(d, poly, x0, y0, x1, y1, cell, rnd):
    # a lattice of heavy plates, each yellow with a black edge and a raised boss
    lay = new(); ld = ImageDraw.Draw(lay)
    row = 0
    y = y0
    while y < y1:
        x = x0 + (cell * 0.5 if row % 2 else 0)
        while x < x1:
            r = cell * 0.56
            hexa = [(x + r * math.cos(math.pi / 3 * k + math.pi / 6), y + r * 0.9 * math.sin(math.pi / 3 * k + math.pi / 6)) for k in range(6)]
            ld.polygon(sc(hexa), fill=lerp_c(PY, PY2, rnd.random() * 0.6), outline=PK)
            ld.line(sc(hexa + [hexa[0]]), fill=PK, width=int(1.3 * S))
            ld.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=(255, 236, 150, 255))
            x += cell
        y += cell * 0.78
        row += 1
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask_of(poly)))
    return lay


def lerp_c(a, b, t): return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(4))


def pine_side():
    rnd = random.Random(5021)
    im = new(); d = ImageDraw.Draw(im)
    # head to the left: deep and stiff, a blunt head
    body = blob(110, 112, 66, 50, 90, lambda a: 1.0 - 0.12 * math.cos(a) ** 8)
    # the stout separate spines of the back, alternately to each side
    for k in range(6):
        x = 82 + k * 12
        h = 26 - abs(k - 2) * 3
        d.polygon(sc([(x - 3, 70 - k * 0.4), (x + 4 + (k % 2) * 3, 70 - h), (x + 5, 70 + 2)]), fill=(214, 172, 50, 255), outline=OL)
    # tail and the small soft fins
    d.polygon(sc(smooth([(170, 112), (196, 94), (204, 112), (196, 130), (170, 116)], 5)), fill=(220, 180, 70, 255), outline=OL)
    d.polygon(sc([(112, 156), (100, 184), (118, 160)]), fill=(214, 172, 50, 255), outline=OL)      # the pelvic spine
    d.polygon(sc(body), fill=PY, outline=OL)
    im.alpha_composite(plates(d, body, 46, 64, 178, 164, 15, rnd))
    d = ImageDraw.Draw(im)
    # the head: bare bone plates, rough, and a big eye
    d.polygon(sc(smooth([(46, 108), (52, 80), (76, 70), (80, 112), (76, 148), (52, 140)], 5)), fill=(230, 190, 70, 255), outline=OL)
    for k in range(5): d.line(sc([(54 + k * 4, 84 + k * 2), (58 + k * 4, 134 - k * 2)]), fill=(190, 140, 40, 255), width=int(0.8 * S))
    eye(d, 66, 98, 7.0, (30, 20, 10, 255))
    # the mouth and the little lights at the corner of the jaw
    d.line(sc(spline([(44, 118), (56, 126), (64, 128)], 6)), fill=OL, width=int(1.4 * S))
    out = outlined(im)
    glow = new(); gd = ImageDraw.Draw(glow)
    gd.ellipse(sc([(52, 116), (76, 140)]), fill=(140, 240, 200, 230))
    glow = glow.filter(ImageFilter.GaussianBlur(5 * S))
    glow.alpha_composite(out)
    gd = ImageDraw.Draw(glow)
    gd.ellipse(sc([(59, 123), (69, 133)]), fill=(210, 255, 230, 255), outline=(60, 120, 100, 255))
    return glow


def pine_top():
    rnd = random.Random(5022)
    im = new(); d = ImageDraw.Draw(im)
    body = blob(112, 112, 38, 70, 90, lambda a: 1.0 - 0.1 * math.sin(a) ** 6)
    d.polygon(sc(smooth([(112, 176), (96, 204), (112, 200), (128, 204), (112, 176)], 4)), fill=(220, 180, 70, 255), outline=OL)
    for s in (-1, 1):
        d.polygon(sc(smooth([(112 + s * 34, 90), (112 + s * 50, 100), (112 + s * 36, 110)], 4)), fill=(220, 180, 70, 230), outline=OL)
    d.polygon(sc(body), fill=PY, outline=OL)
    im.alpha_composite(plates(d, body, 70, 52, 156, 184, 15, rnd))
    d = ImageDraw.Draw(im)
    # the spines down the back, seen from above as a row of dark points
    for k in range(6):
        y = 86 + k * 12
        d.polygon(sc([(112 - 3, y), (112 + 3, y), (112 + (2 if k % 2 else -2), y + 8)]), fill=(150, 110, 30, 255), outline=OL)
    d.polygon(sc(smooth([(84, 70), (94, 44), (112, 38), (130, 44), (140, 70)], 5)), fill=(230, 190, 70, 255), outline=OL)
    eye(d, 92, 62, 6.0, (30, 20, 10, 255)); eye(d, 132, 62, 6.0, (30, 20, 10, 255))
    out = outlined(im)
    glow = new(); gd = ImageDraw.Draw(glow)
    for x in (98, 126): gd.ellipse(sc([(x - 10, 34), (x + 10, 54)]), fill=(140, 240, 200, 230))
    glow = glow.filter(ImageFilter.GaussianBlur(5 * S))
    glow.alpha_composite(out)
    gd = ImageDraw.Draw(glow)
    for x in (98, 126): gd.ellipse(sc([(x - 4, 40), (x + 4, 48)]), fill=(210, 255, 230, 255), outline=(60, 120, 100, 255))
    return glow


# ---------------------------------------------------------------- the semaphore cuttle
CM, CW, CK = (178, 150, 120, 255), (238, 232, 220, 255), (34, 30, 28, 255)


def bands(im, poly, x0, x1, n, vertical):
    lay = new(); ld = ImageDraw.Draw(lay)
    step = (x1 - x0) / n
    for k in range(n):
        a = x0 + k * step
        if vertical:
            pts = [(a + math.sin(t / 8.0) * 3, t) for t in range(0, 224, 4)]
            pts2 = [(a + step * 0.5 + math.sin(t / 8.0) * 3, t) for t in range(224, -1, -4)]
        else:
            pts = [(t, a + math.sin(t / 8.0) * 3) for t in range(0, 224, 4)]
            pts2 = [(t, a + step * 0.5 + math.sin(t / 8.0) * 3) for t in range(224, -1, -4)]
        ld.polygon(sc(pts + pts2), fill=CK if k % 2 == 0 else (90, 76, 64, 255))
    lay = lay.filter(ImageFilter.GaussianBlur(0.8 * S))
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask_of(poly)).point(lambda v: int(v * 0.85)))
    im.alpha_composite(lay)


def arm(d, pts, w0, w1, col):
    sp = spline(pts, 8)
    t, b = tubei(sp, [w0, (w0 + w1) / 2, w1])
    d.polygon(sc(t + b[::-1]), fill=col, outline=OL)


def cut_side():
    im = new(); d = ImageDraw.Draw(im)
    # head to the left; the mantle to the right with its fin skirt
    mantle = blob(140, 116, 52, 26, 90)
    skirt = blob(140, 116, 58, 32, 90)
    d.polygon(sc(skirt), fill=(210, 190, 160, 200), outline=OL)
    # the arms forward, and two held up stiff like a signal's: one up, one out at an angle
    for k, (dy, L) in enumerate(((-4, 40), (2, 44), (8, 38))):
        arm(d, [(80, 116 + dy), (60, 118 + dy * 1.4), (40, 122 + dy * 2)][:3], 7, 2.4, (196, 168, 136, 255))
    arm(d, [(82, 104), (70, 80), (62, 46), (60, 30)], 7, 3, (206, 178, 146, 255))
    arm(d, [(80, 108), (60, 92), (40, 78), (28, 72)], 7, 3, (206, 178, 146, 255))
    # the signal paddles at the arm tips, a red and a white disc of the club
    d.ellipse(sc([(52, 18), (68, 34)]), fill=(214, 70, 60, 255), outline=OL)
    d.ellipse(sc([(18, 64), (34, 80)]), fill=CW, outline=OL)
    d.polygon(sc(mantle), fill=CM, outline=OL)
    bands(im, mantle, 90, 196, 9, True)
    d = ImageDraw.Draw(im)
    # the head and its W-pupilled eye
    head = blob(84, 112, 18, 18, 60)
    d.polygon(sc(head), fill=(190, 162, 130, 255), outline=OL)
    d.ellipse(sc([(76, 100), (94, 116)]), fill=(232, 214, 150, 255), outline=OL)
    d.line(sc([(79, 106), (82, 111), (85, 107), (88, 111), (91, 106)]), fill=OL, width=int(1.3 * S))
    return outlined(im)


def cut_top():
    im = new(); d = ImageDraw.Draw(im)
    mantle = blob(112, 134, 30, 58, 90)
    skirt = blob(112, 134, 38, 62, 90)
    d.polygon(sc(skirt), fill=(210, 190, 160, 200), outline=OL)
    for x in (100, 108, 116, 124):
        arm(d, [(x, 78), (x + (x - 112) * 0.3, 54), (x + (x - 112) * 0.5, 34)], 6, 2.2, (196, 168, 136, 255))
    # the two signal arms, held out to the sides
    arm(d, [(98, 80), (76, 66), (50, 50), (36, 42)], 7, 3, (206, 178, 146, 255))
    arm(d, [(126, 80), (150, 72), (176, 70), (192, 72)], 7, 3, (206, 178, 146, 255))
    d.ellipse(sc([(26, 32), (42, 48)]), fill=(214, 70, 60, 255), outline=OL)
    d.ellipse(sc([(188, 64), (204, 80)]), fill=CW, outline=OL)
    d.polygon(sc(mantle), fill=CM, outline=OL)
    bands(im, mantle, 76, 200, 9, False)
    d = ImageDraw.Draw(im)
    head = blob(112, 82, 20, 14, 60)
    d.polygon(sc(head), fill=(190, 162, 130, 255), outline=OL)
    for s in (-1, 1):
        d.ellipse(sc([(112 + s * 16 - 6, 76), (112 + s * 16 + 6, 88)]), fill=(232, 214, 150, 255), outline=OL)
    return outlined(im)


# ---------------------------------------------------------------- the lengths mackerel
MKB, MKS = (52, 120, 120, 255), (214, 222, 226, 255)


def mackerel(d, im, x, y, L, rnd):
    # one mackerel, head to the left
    spine = [(x - L * 0.5, y), (x - L * 0.3, y - 1), (x, y - 1), (x + L * 0.3, y), (x + L * 0.46, y)]
    top, bot = tubei(spine, [L * 0.12, L * 0.2, L * 0.2, L * 0.1, L * 0.04])
    tx = x + L * 0.46
    d.polygon(sc([(tx - 2, y), (tx + L * 0.12, y - L * 0.12), (tx + L * 0.08, y), (tx + L * 0.12, y + L * 0.12)]), fill=(70, 110, 120, 255), outline=OL)
    # the two dorsals and the finlets
    d.polygon(sc([(x - L * 0.12, y - L * 0.09), (x - L * 0.06, y - L * 0.19), (x + L * 0.02, y - L * 0.09)]), fill=(60, 100, 110, 255), outline=OL)
    for k in range(5):
        fx = x + L * (0.2 + k * 0.05)
        d.polygon(sc([(fx, y - L * 0.06 + k * 0.4), (fx + 2, y - L * 0.1 + k * 0.5), (fx + 3, y - L * 0.05 + k * 0.4)]), fill=(200, 190, 90, 255))
        d.polygon(sc([(fx, y + L * 0.06 - k * 0.4), (fx + 2, y + L * 0.1 - k * 0.5), (fx + 3, y + L * 0.05 - k * 0.4)]), fill=(200, 190, 90, 255))
    poly = body_poly(top, bot)
    d.polygon(sc(poly), fill=MKS, outline=OL)
    # the green-blue back, barred in wavy black
    back = top + [(p[0], y + 0.5) for p in top[::-1]]
    lay = new(); ld = ImageDraw.Draw(lay)
    ld.polygon(sc(back), fill=MKB)
    for k in range(9):
        bx = x - L * 0.3 + k * L * 0.085
        pts = [(bx + math.sin(j * 1.3 + k) * 1.4, y - L * 0.12 + j * 1.6) for j in range(int(L * 0.075))]
        if len(pts) > 1: ld.line(sc(pts), fill=(16, 30, 34, 255), width=int(1.3 * S), joint='curve')
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask_of(poly)))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.line(sc([(x - L * 0.3, y + 1), (x + L * 0.42, y + 0.5)]), fill=(150, 170, 176, 255), width=int(0.7 * S))     # the lateral line
    eye(d, x - L * 0.38, y - 1, L * 0.04, (20, 20, 24, 255))
    d.line(sc([(x - L * 0.5, y + 1.4), (x - L * 0.42, y + 1.2)]), fill=OL, width=int(0.8 * S))


def mack_side():
    rnd = random.Random(5041)
    im = new(); d = ImageDraw.Draw(im)
    for x, y, L in ((84, 70, 92), (140, 96, 96), (74, 122, 88), (130, 150, 94), (90, 176, 84)):
        mackerel(d, im, x, y, L, rnd)
        d = ImageDraw.Draw(im)
    return outlined(im, 1.4)


def mack_top():
    rnd = random.Random(5042)
    im = new(); d = ImageDraw.Draw(im)
    # seen from above, in two lanes, heads up
    for x, y, L in ((84, 70, 84), (84, 162, 84), (140, 96, 88), (140, 186, 82)):
        spine = [(x, y - L * 0.5), (x, y - L * 0.25), (x, y + L * 0.1), (x, y + L * 0.4)]
        top, bot = tubei(spine, [L * 0.08, L * 0.15, L * 0.11, L * 0.03])
        d.polygon(sc([(x, y + L * 0.38), (x - L * 0.12, y + L * 0.52), (x, y + L * 0.47), (x + L * 0.12, y + L * 0.52)]), fill=(70, 110, 120, 255), outline=OL)
        poly = body_poly(top, bot)
        d.polygon(sc(poly), fill=MKB, outline=OL)
        lay = new(); ld = ImageDraw.Draw(lay)
        for k in range(8):
            by = y - L * 0.25 + k * L * 0.08
            ld.line(sc([(x - L * 0.09, by + math.sin(k) * 1.2), (x, by + 1.5), (x + L * 0.09, by + math.cos(k) * 1.2)]), fill=(16, 30, 34, 255), width=int(1.2 * S))
        lay.putalpha(ImageChops.multiply(lay.split()[3], mask_of(poly)))
        im.alpha_composite(lay)
        d = ImageDraw.Draw(im)
        for s in (-1, 1):
            ex = x + s * L * 0.05
            d.ellipse(sc([(ex - 1.6, y - L * 0.4 - 1.6), (ex + 1.6, y - L * 0.4 + 1.6)]), fill=(230, 230, 220, 255), outline=OL)
    return outlined(im, 1.4)


save_all('Fish_Pit_SpiceDragonet', drag_side(), drag_top(), flip=True)
save_all('Fish_Pit_VigilPinecone', pine_side(), pine_top(), flip=True)
save_all('Fish_Pit_SemaphoreCuttle', cut_side(), cut_top(), flip=True)
save_all('Fish_Pit_LengthsMackerel', mack_side(), mack_top(), flip=True)
print('done')
