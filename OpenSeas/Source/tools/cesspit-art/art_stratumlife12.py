# The stratum's new life, XII (13 Dec): four new creatures of the ninth layer.
#   Fish_Pit_StargazerSquid   a firefly squid of the observatory, a finger long: deep violet-blue, studded with rows of bright blue lights,
#                             three brighter at the tip of each of its two lit arms, big silver eyes
#   Fish_Pit_BroodSeahorse    a seahorse father, upright, ochre with pale saddles, the brood pouch round and full and a
#                             spill of tiny fry, each a thread with two dots for eyes, coming out of it
#   Fish_Pit_RulerFish        a cornetfish as straight as a ruler: long, thin, grey-green, its tube of a snout, the back
#                             marked off in even ticks like a ruler, blue dashes down its side, a whip of a tail filament
#   Fish_Pit_FlyingGurnard    a flying gurnard from above with its great wing fins spread: a blunt armoured head, a
#                             brown mottled body, the wings brown with bright blue spots and a blue rim, like a pigeon's
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife12.py "<mod>/Textures/OpenSeas"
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


# ---------------------------------------------------------------- the firefly squid
SQ, SQD, SQL, LIT = (92, 70, 150, 255), (50, 36, 96, 255), (150, 130, 210, 255), (120, 200, 255, 255)


def firefly():
    rnd = random.Random(4320)
    im = new(); d = ImageDraw.Draw(im)
    # the mantle to the right, the fins at its tip, the head and arms trailing left
    mantle = spline([(84, 112), (110, 98), (160, 96), (196, 106), (206, 112), (196, 118), (160, 128), (110, 126), (84, 112)], 10)
    d.polygon(sc([(186, 108), (210, 88), (212, 112), (210, 136), (186, 116)]), fill=SQL)                     # the fins
    arms = []
    for k, (ty, L) in enumerate([(-16, 62), (-8, 70), (0, 74), (8, 70), (16, 62)]):
        pts = spline([(80, 112 + ty * 0.2), (58, 112 + ty * 0.6), (40, 112 + ty), (80 - L, 112 + ty * 1.4 + rnd.uniform(-3, 3))], 6)
        arms.append(pts)
        top, bot = tubei(pts, [6, 4.6, 3.2, 1.6])
        d.polygon(sc(poly(top, bot)), fill=SQ if k % 2 else SQD)
    lit = []
    for k in (1, 3):                                                               # the two lit arms, longer
        pts = spline([(80, 112), (52, 112 + (k - 2) * 10), (20, 112 + (k - 2) * 22), (8, 112 + (k - 2) * 30)], 6)
        top, bot = tubei(pts, [5, 3.6, 2.4, 1.6])
        d.polygon(sc(poly(top, bot)), fill=SQ)
        lit += pts[-3:]
    head = blob(80, 112, 16, 14)
    d.polygon(sc(head), fill=SQ)
    d.polygon(sc(mantle), fill=SQ)
    shade(im, mask_of(blob(140, 104, 56, 8)), SQL[:3] + (180,), 4)
    d = ImageDraw.Draw(im)
    dots = []
    for row, (y0, n) in enumerate([(104, 13), (112, 15), (120, 13)]):            # the rows of lights
        for k in range(n):
            x = 96 + k * 7.2 + (row % 2) * 3.6
            y = y0 + math.sin(x * 0.05) * 1.2
            if mask_of(mantle).getpixel((int(x * S), int(y * S))): dots.append((x, y, 1.3))
    for pts in arms:
        for t in range(2, len(pts) - 1, 3): dots.append((pts[t][0], pts[t][1], 0.9))
    for x, y in lit: dots.append((x, y, 2.4))
    gl = new(); gd = ImageDraw.Draw(gl)
    for x, y, r in dots: gd.ellipse(sc([(x - r * 2.2, y - r * 2.2), (x + r * 2.2, y + r * 2.2)]), fill=(80, 170, 255, 150))
    out = outlined(im)
    out.alpha_composite(gl.filter(ImageFilter.GaussianBlur(2.2 * S)))
    od = ImageDraw.Draw(out)
    for x, y, r in dots: od.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(220, 245, 255, 255))
    eye(od, 82, 108, 6, iris=(180, 190, 200, 255))
    od.ellipse(sc([(80, 106), (85, 111)]), fill=(10, 10, 20, 255))
    return out


# ---------------------------------------------------------------- the seahorse father
OCH, OCHD, OCHL = (214, 150, 60, 255), (140, 86, 30, 255), (246, 214, 150, 255)


def seahorse():
    rnd = random.Random(4321)
    im = new(); d = ImageDraw.Draw(im)
    # the spine of it, head at the top facing right, the curled tail at the bottom
    spine = spline([(112, 44), (104, 64), (100, 90), (104, 118), (118, 140), (122, 164), (110, 182), (94, 186), (88, 174), (98, 168)], 8)
    ws = [20, 24, 30, 36, 30, 18, 12, 9, 7, 6]
    top, bot = tubei(spine, ws)
    body = poly(top, bot)
    d.polygon(sc([(96, 86), (78, 72), (74, 96), (80, 114), (98, 108)]), fill=(240, 200, 120, 190))     # the dorsal fin
    for k in range(6): d.line(sc([(96, 90 + k * 4), (78, 76 + k * 7)]), fill=(200, 140, 60, 255), width=max(1, int(0.7 * S)))
    d.polygon(sc(body), fill=OCH)
    pouch = blob(126, 126, 20, 22)                                                 # the brood pouch, round and full
    d.polygon(sc(pouch), fill=(234, 180, 96, 255))
    shade(im, mask_of(blob(132, 120, 10, 12)), OCHL[:3] + (200,), 4)
    d = ImageDraw.Draw(im)
    # the head: crown, a long tube of a snout
    d.polygon(sc(spline([(100, 46), (108, 30), (124, 30), (132, 40), (126, 50), (110, 54)], 6)), fill=OCH)
    d.polygon(sc([(124, 36), (160, 42), (162, 50), (124, 48)]), fill=OCH)
    for x, y in ((108, 28), (114, 24), (120, 26)): d.polygon(sc([(x - 3, y + 4), (x, y - 4), (x + 3, y + 4)]), fill=OCHD)   # the coronet
    for k in range(13):                                                            # the rings of its armour
        x0, y0 = spine[k * 5 + 2]
        d.line(sc([(x0 - ws[min(9, k * 5 // 8)] * 0.45, y0), (x0 + ws[min(9, k * 5 // 8)] * 0.45, y0 + 2)]), fill=OCHD, width=max(1, int(0.9 * S)))
    for _ in range(18):                                                            # pale saddles and freckles
        x, y = rnd.uniform(90, 130), rnd.uniform(50, 160)
        if mask_of(body).getpixel((int(x * S), int(y * S))): d.ellipse(sc([(x - 1.6, y - 1.2), (x + 1.6, y + 1.2)]), fill=OCHL)
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 120, 40, 4.4, iris=(60, 40, 20, 255))
    # the fry, spilling out of the pouch and away to the right: threads with two dots for eyes
    for k in range(14):
        x, y = 150 + k * 4.4 + rnd.uniform(-4, 4), 118 + rnd.uniform(-26, 26) - k * 1.6
        a = rnd.uniform(-0.6, 0.6)
        od.line(sc(spline([(x, y), (x - 4 * math.cos(a), y + 5), (x - 2, y + 9)], 4)), fill=(236, 200, 140, 255), width=max(1, int(1.1 * S)))
        od.ellipse(sc([(x - 1.3, y - 1.3), (x + 1.3, y + 1.3)]), fill=(30, 20, 10, 255))
    return out


# ---------------------------------------------------------------- the ruler fish
RG, RGD, RGL, TICK = (150, 170, 140, 255), (90, 108, 90, 255), (214, 224, 200, 255), (40, 50, 40, 255)


def ruler():
    rnd = random.Random(4322)
    im = new(); d = ImageDraw.Draw(im)
    y0 = 112
    spine = [(x, y0) for x in range(30, 186, 6)]
    ws = [4] + [9 + 6 * math.sin(math.pi * k / (len(spine) - 1)) for k in range(1, len(spine))]
    top, bot = tubei(spine, ws)
    body = poly(top, bot)
    d.polygon(sc([(36, y0), (16, y0 - 14), (10, y0), (16, y0 + 14)]), fill=RG)                 # the forked tail
    d.line(sc([(14, y0), (2, y0 + 1)]), fill=RGD, width=max(1, int(1.2 * S)))                  # and its whip
    d.polygon(sc([(62, y0 - 4), (52, y0 - 12), (48, y0 - 4)]), fill=RGL)                         # the dorsal and anal, far back
    d.polygon(sc([(62, y0 + 4), (52, y0 + 12), (48, y0 + 4)]), fill=RGL)
    d.polygon(sc(body), fill=RG)
    d.polygon(sc([(184, y0 - 4), (218, y0 - 3), (220, y0 + 3), (184, y0 + 5)]), fill=RG)        # the tube of a snout
    shade(im, mask_of(blob(110, y0 + 5, 80, 3)), RGL[:3] + (200,), 2)
    d = ImageDraw.Draw(im)
    for k in range(25):                                                            # the ruler's ticks along the back
        x = 52 + k * 5.6
        L = 4.2 if k % 5 == 0 else (2.8 if k % 5 == 2 else 1.8)
        tt = [p for p in top if abs(p[0] - x) < 4]
        yb = tt[0][1] if tt else y0 - 8
        d.line(sc([(x, yb + 0.4), (x, yb + L)]), fill=TICK, width=max(1, int(0.8 * S)))
    for k in range(8):                                                             # the blue dashes
        x = 64 + k * 14
        d.line(sc([(x, y0 + 1), (x + 6, y0 + 1)]), fill=(80, 150, 230, 255), width=max(1, int(1.4 * S)))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 178, y0 - 2, 3.4, iris=(60, 80, 60, 255))
    return out


# ---------------------------------------------------------------- the flying gurnard, from above
GB, GBD, GBL, GBLU = (130, 96, 64, 255), (80, 56, 36, 255), (190, 156, 110, 255), (70, 150, 240, 255)


def gurnard():
    rnd = random.Random(4323)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    # the wings: two great fans either side, ribbed, spotted blue, rimmed blue
    for s in (-1, 1):
        fan = [(cx + s * 12, 92)]
        for k in range(15):
            a = math.radians(-28 + k * 9.5)
            r = 74 + 8 * math.sin(math.pi * k / 14)
            fan.append((cx + s * (12 + math.cos(a) * r), 92 + math.sin(a) * r * 1.05 + 24))
        fan.append((cx + s * 12, 138))
        d.polygon(sc(fan), fill=GB)
        rim = new(); rd = ImageDraw.Draw(rim)
        rd.line(sc(fan[1:-1]), fill=GBLU, width=int(5 * S))
        rim.putalpha(ImageChops.multiply(rim.split()[3], mask_of(fan))); im.alpha_composite(rim)
        d = ImageDraw.Draw(im)
        for k in range(1, 15):                                                     # the rays
            d.line(sc([fan[0], fan[k]]), fill=GBD, width=max(1, int(0.8 * S)))
        m = mask_of(fan)
        for _ in range(46):
            x, y = cx + s * rnd.uniform(20, 84), rnd.uniform(70, 190)
            if not m.getpixel((int(x * S), int(y * S))): continue
            r = rnd.uniform(1.4, 2.6)
            d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(120, 200, 255, 255))
    body = spline([(cx, 40), (cx + 16, 50), (cx + 16, 92), (cx + 10, 150), (cx + 4, 196), (cx, 204), (cx - 4, 196), (cx - 10, 150), (cx - 16, 92), (cx - 16, 50), (cx, 40)], 8)
    d.polygon(sc(body), fill=GB)
    d.polygon(sc([(cx - 4, 198), (cx - 14, 216), (cx + 14, 216), (cx + 4, 198)]), fill=GBD)   # the tail
    shade(im, mask_of(blob(cx, 120, 8, 60)), GBL[:3] + (150,), 4)
    d = ImageDraw.Draw(im)
    head = spline([(cx, 30), (cx + 18, 40), (cx + 20, 66), (cx, 74), (cx - 20, 66), (cx - 18, 40), (cx, 30)], 8)   # the armoured head
    d.polygon(sc(head), fill=GBL)
    for k in range(5): d.line(sc([(cx - 14 + k * 7, 40), (cx - 12 + k * 6, 66)]), fill=GBD, width=max(1, int(0.7 * S)))
    for s in (-1, 1): d.line(sc([(cx + s * 10, 68), (cx + s * 4, 120)]), fill=GBD, width=int(1.6 * S))   # the long spine back
    for _ in range(30):
        x, y = cx + rnd.uniform(-12, 12), rnd.uniform(80, 190)
        if mask_of(body).getpixel((int(x * S), int(y * S))): d.ellipse(sc([(x - 1.8, y - 1.4), (x + 1.8, y + 1.4)]), fill=GBD)
    for s in (-1, 1):                                                              # the little walking feelers in front
        d.line(sc([(cx + s * 14, 70), (cx + s * 26, 60), (cx + s * 30, 48)]), fill=GBL, width=int(1.6 * S))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        eye(od, cx + s * 12, 44, 4.4, iris=(40, 140, 160, 255))
    return out


e = firefly(); save_all('Fish_Pit_StargazerSquid', e, rot90(e))
e = seahorse(); save_all('Fish_Pit_BroodSeahorse', e, rot90(e))
e = ruler(); save_all('Fish_Pit_RulerFish', e, rot90(e))
k = gurnard(); save_all('Fish_Pit_FlyingGurnard', rot90(rot90(rot90(k))), k)
print('ok')
