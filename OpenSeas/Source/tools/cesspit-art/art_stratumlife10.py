# The stratum's new life, X (13 Dec): four new creatures of the ninth layer.
#   Fish_Pit_CushionStar     a pin-cushion sea star: a plump soft pentagon, orange-red, with a pale raised net over its
#                            back and five short rounded corners; a fringe of tube feet just showing under the rim
#   Fish_Pit_SeaPen          a sea pen standing aslant: a fleshy stalk below and a feather of polyp-leaves above,
#                            cream and coral, its leaves lit blue-green one after another from the tip down
#   Fish_Pit_Ropefish        a ropefish (reedfish): long and thin as old rope, olive above and pale below, a row of
#                            little flag finlets down its back, two fan pectorals and a picking snout
#   Fish_Pit_DecoratorCrab   a decorator crab seen from above, its shell dressed in pawned things: a gold ring, a
#                            bit of chain, a watch-case with its crown, a pair of spectacles and a medal on a ribbon
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife9.py "<mod>/Textures/OpenSeas"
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


# ---------------------------------------------------------------- the cushion star
CS, CSD, CSL, NET = (214, 86, 52, 255), (150, 48, 30, 255), (244, 150, 104, 255), (250, 214, 176, 255)


def cushion():
    rnd = random.Random(4260)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    # a pentagon with soft, barely-there arms
    def wob(a):
        return 1.0 + 0.09 * math.cos(5 * (a + math.pi / 2))
    body = blob(cx, cy, 78, 78, 150, wob)
    # the tube feet just showing under the rim
    for k in range(70):
        a = 2 * math.pi * k / 70
        r = 78 * wob(a) + 2
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r
        d.ellipse(sc([(x - 2.2, y - 2.2), (x + 2.2, y + 2.2)]), fill=(240, 190, 150, 255))
    d.polygon(sc(body), fill=CS)
    # puffed up in the middle: dark round the rim, light on top
    rim = blob(cx, cy, 78, 78, 150, wob)
    shade(im, mask_of(rim), CSD[:3] + (0,), 1)
    ring = new(); ImageDraw.Draw(ring).polygon(sc(rim), fill=CSD[:3] + (200,))
    hole = mask_of(blob(cx - 4, cy - 6, 62, 62, 150, wob)).filter(ImageFilter.GaussianBlur(8 * S))
    ring.putalpha(ImageChops.subtract(ring.split()[3], hole))
    im.alpha_composite(ring.filter(ImageFilter.GaussianBlur(2 * S)))
    shade(im, mask_of(blob(cx - 14, cy - 18, 34, 28)), CSL[:3] + (150,), 9.0)
    d = ImageDraw.Draw(im)
    # the pale net: a jittered lattice, its knots raised
    pts = []
    for i in range(-6, 7):
        for j in range(-6, 7):
            x = cx + i * 13 + (j % 2) * 6.5 + rnd.uniform(-2, 2); y = cy + j * 11.5 + rnd.uniform(-2, 2)
            pts.append((x, y))
    m = mask_of(blob(cx, cy, 72, 72, 150, wob))
    net = new(); nd = ImageDraw.Draw(net)
    for (x, y) in pts:
        for (u, v) in pts:
            if 0 < (u - x) ** 2 + (v - y) ** 2 < 15.5 ** 2 and (u, v) > (x, y):
                nd.line(sc([(x, y), (u, v)]), fill=NET[:3] + (170,), width=int(1.3 * S))
    for (x, y) in pts:
        r = rnd.uniform(1.6, 2.6)
        nd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=NET)
    net.putalpha(ImageChops.multiply(net.split()[3], m))
    im.alpha_composite(net)
    # the five grooves running out to the corners
    d = ImageDraw.Draw(im)
    for k in range(5):
        a = -math.pi / 2 + k * 2 * math.pi / 5
        d.line(sc([(cx + math.cos(a) * 14, cy + math.sin(a) * 14), (cx + math.cos(a) * 80, cy + math.sin(a) * 80)]), fill=CSD[:3] + (110,), width=int(2.4 * S))
    d.ellipse(sc([(cx - 4, cy - 4), (cx + 4, cy + 4)]), fill=(250, 230, 120, 255), outline=CSD, width=S)   # the madreporite
    return outlined(im)


# ---------------------------------------------------------------- the sea pen
PEN, PEND, PENL, LIT = (238, 160, 120, 255), (190, 104, 76, 255), (252, 214, 186, 255), (120, 255, 220)


def seapen():
    rnd = random.Random(4261)
    im = new(); d = ImageDraw.Draw(im)
    # aslant from the bottom left (the bulb in the floor) to the top right (the tip)
    stalk = spline([(26, 196), (52, 168), (86, 132), (124, 92), (162, 56), (196, 26)], 10)
    top, bot = tubei(stalk, [18, 12, 9, 7, 5, 3])
    d.polygon(sc(poly(top, bot)), fill=PEND)
    d.ellipse(sc([(14, 184), (40, 208)]), fill=PEND)                                  # the bulb
    # the leaves: two rows of curved polyp-leaves along the upper three-quarters
    n = len(stalk)
    lit = new(); ld = ImageDraw.Draw(lit)
    leaves = []
    for k in range(int(n * 0.28), n - 3, 2):
        x, y = stalk[k]
        x1, y1 = stalk[min(n - 1, k + 1)]
        a = math.atan2(y1 - y, x1 - x)
        t = (k - n * 0.28) / (n * 0.72)
        L = 26 * math.sin(math.pi * min(1.0, 0.15 + t * 0.95)) + 6
        for s in (-1, 1):
            b = a + s * 1.15
            tip = (x + math.cos(b) * L + math.cos(a) * L * 0.5, y + math.sin(b) * L + math.sin(a) * L * 0.5)
            mid = (x + math.cos(b) * L * 0.6, y + math.sin(b) * L * 0.6)
            leaf = spline([(x, y), mid, tip], 6)
            lt, lb = tubei(leaf, [6, 7, 2])
            leaves.append((t, poly(lt, lb), leaf))
    for t, pg, leaf in leaves:
        d.polygon(sc(pg), fill=PEN, outline=PEND)
        for j in range(1, len(leaf) - 1, 2):                                          # the polyps along each leaf
            x, y = leaf[j]
            d.ellipse(sc([(x - 1.1, y - 1.1), (x + 1.1, y + 1.1)]), fill=PENL)
        if t > 0.35:                                                                 # lit from the tip down, fading
            al = int(230 * (t - 0.35) / 0.65)
            ld.polygon(sc(pg), fill=LIT + (al,))
    d.line(sc(stalk[int(n * 0.28):]), fill=PENL[:3] + (180,), width=int(1.4 * S))
    out = outlined(im)
    out.alpha_composite(glow_of(lit, LIT, 5, 1.0))
    out.alpha_composite(lit.filter(ImageFilter.GaussianBlur(0.6 * S)))
    for t, pg, leaf in leaves:
        if t > 0.6:
            x, y = leaf[-2]
            ImageDraw.Draw(out).ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=(230, 255, 250, 255))
    return out


# ---------------------------------------------------------------- the ropefish
RF, RFD, RFB, FIN = (110, 112, 58, 255), (70, 72, 36, 255), (214, 206, 150, 255), (150, 150, 84, 255)


def ropefish():
    rnd = random.Random(4262)
    im = new(); d = ImageDraw.Draw(im)
    spine = spline([(8, 132), (36, 118), (70, 128), (104, 112), (140, 120), (172, 108), (200, 106), (214, 108)], 10)
    top, bot = tubei(spine, [4, 11, 16, 17, 17, 16, 14, 6])
    # the flag finlets down the back: each a little spine with a fan behind it
    for k in range(12, len(spine) - 14, 5):
        x, y = top[k]; x0, y0 = spine[k]
        nx, ny = x - x0, y - y0; L = math.hypot(nx, ny) or 1; nx, ny = nx / L, ny / L
        bx, by = spine[k - 3][0] - x0, spine[k - 3][1] - y0; L = math.hypot(bx, by) or 1; bx, by = bx / L, by / L
        tip = (x + nx * 7, y + ny * 7)
        d.polygon(sc([(x, y), tip, (tip[0] + bx * 4, tip[1] + by * 4), (x + bx * 5, y + by * 5)]), fill=FIN)
        d.line(sc([(x, y), tip]), fill=RFD, width=int(1.0 * S))
    # the tail fin, a small round fan
    d.polygon(sc(blob(10, 132, 9, 7)), fill=FIN)
    for k in range(5):
        d.line(sc([(16, 131), (3, 126 + k * 3)]), fill=RFD, width=max(1, int(0.7 * S)))
    body = poly(top, bot)
    d.polygon(sc(body), fill=RF)
    # pale below
    shade(im, mask_of(poly([((a[0] + b[0]) / 2, (a[1] + b[1]) / 2 + 1) for a, b in zip(top, bot)], bot)), RFB[:3] + (220,), 1.2)
    d = ImageDraw.Draw(im)
    # an old rope's twist: faint diagonal bands along the back
    rope = new(); rd = ImageDraw.Draw(rope)
    for k in range(4, len(spine) - 4, 3):
        a, b = top[k], bot[min(len(bot) - 1, k + 2)]
        rd.line(sc([a, ((a[0] + b[0]) / 2, (a[1] + b[1]) / 2)]), fill=RFD[:3] + (120,), width=int(1.6 * S))
    rope.putalpha(ImageChops.multiply(rope.split()[3], mask_of(body)))
    im.alpha_composite(rope.filter(ImageFilter.GaussianBlur(0.5 * S)))
    mottle(im, body, rnd, 50, [RFD[:3] + (110,)], 0.8, 2.0, 0.6)
    d = ImageDraw.Draw(im)
    # the pectoral fins, fans just behind the head
    for s in (-1, 1):
        x, y = 186, 108 + s * 5
        d.polygon(sc(blob(x - 6, y + s * 6, 6, 4.5)), fill=FIN[:3] + (230,))
        for k in range(4): d.line(sc([(x, y), (x - 11 + k * 2, y + s * (4 + k * 2))]), fill=RFD[:3] + (200,), width=max(1, int(0.6 * S)))
    eye(d, 204, 103, 2.6, iris=(180, 150, 60, 255))
    d.line(sc([(208, 109), (216, 108)]), fill=RFD, width=int(1.0 * S))               # the mouth
    return outlined(im)


# ---------------------------------------------------------------- the decorator crab
CR, CRD, CRL = (150, 86, 60, 255), (96, 52, 36, 255), (196, 130, 96, 255)
GOLD, GOLDD, GOLDL, SILV = (226, 180, 60, 255), (150, 110, 30, 255), (255, 236, 150, 255), (200, 206, 212, 255)


def crab():
    rnd = random.Random(4263)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 120
    # the walking legs, four a side, jointed
    for s in (-1, 1):
        for k in range(4):
            a = math.radians(200 + k * 24) if s < 0 else math.radians(-20 - k * 24)
            a = math.pi - a if s < 0 else -a
            base = (cx + s * 34, cy - 6 + k * 12)
            knee = (base[0] + s * 30, base[1] - 10 + k * 8)
            foot = (knee[0] + s * 20, knee[1] + 16 + k * 3)
            for (p, q, w) in ((base, knee, 7), (knee, foot, 5)):
                d.line(sc([p, q]), fill=CRD, width=int(w * S))
                d.line(sc([p, q]), fill=CR, width=int((w - 2.4) * S))
            # a hair or two of weed caught on the legs
            d.line(sc([knee, (knee[0] + s * 3, knee[1] - 5)]), fill=(90, 130, 70, 255), width=max(1, int(0.8 * S)))
    # the claws, forward
    for s in (-1, 1):
        arm = [(cx + s * 22, cy - 34), (cx + s * 40, cy - 56), (cx + s * 34, cy - 76)]
        for p, q in zip(arm, arm[1:]):
            d.line(sc([p, q]), fill=CRD, width=int(9 * S)); d.line(sc([p, q]), fill=CR, width=int(6 * S))
        hand = blob(cx + s * 32, cy - 84, 10, 13)
        d.polygon(sc(hand), fill=CR, outline=CRD)
        d.polygon(sc([(cx + s * 26, cy - 94), (cx + s * 24, cy - 108), (cx + s * 30, cy - 98)]), fill=CRL, outline=CRD)
        d.polygon(sc([(cx + s * 36, cy - 94), (cx + s * 40, cy - 110), (cx + s * 42, cy - 96)]), fill=CRL, outline=CRD)
    # the shell: a pear, wider behind, knobbly
    shell = spline([(cx, cy - 46), (cx + 30, cy - 38), (cx + 44, cy - 6), (cx + 38, cy + 30), (cx, cy + 46), (cx - 38, cy + 30), (cx - 44, cy - 6), (cx - 30, cy - 38), (cx, cy - 46)], 10)
    d.polygon(sc(shell), fill=CR)
    shade(im, mask_of(blob(cx - 8, cy - 14, 24, 22)), CRL[:3] + (140,), 6)
    mottle(im, shell, rnd, 30, [CRD[:3] + (150,), (110, 120, 70, 120)], 2, 5, 1.0)        # dark knobs and a little weed
    d = ImageDraw.Draw(im)
    for _ in range(24):
        x, y = cx + rnd.uniform(-36, 36), cy + rnd.uniform(-36, 38)
        if mask_of(shell).getpixel((int(x * S), int(y * S))):
            d.ellipse(sc([(x - 1.3, y - 1.3), (x + 1.3, y + 1.3)]), fill=CRL)
    # the pawned things it wears
    # a watch-case on its back, like a hat
    d.ellipse(sc([(cx - 18, cy - 6), (cx + 18, cy + 30)]), fill=GOLDD)
    d.ellipse(sc([(cx - 15, cy - 3), (cx + 15, cy + 27)]), fill=GOLD)
    d.ellipse(sc([(cx - 10, cy + 2), (cx + 10, cy + 22)]), fill=GOLDL[:3] + (120,))
    for k in range(12):
        a = 2 * math.pi * k / 12
        d.line(sc([(cx + math.cos(a) * 8, cy + 12 + math.sin(a) * 8), (cx + math.cos(a) * 10, cy + 12 + math.sin(a) * 10)]), fill=GOLDD, width=max(1, int(0.8 * S)))
    d.line(sc([(cx, cy + 12), (cx + 4, cy + 6)]), fill=(40, 30, 20, 255), width=int(1.0 * S))
    d.line(sc([(cx, cy + 12), (cx - 5, cy + 14)]), fill=(40, 30, 20, 255), width=int(1.0 * S))
    d.rectangle(sc([(cx - 3, cy - 10), (cx + 3, cy - 5)]), fill=GOLD, outline=GOLDD)       # the crown
    # a bit of chain draped over the shoulder
    for k in range(7):
        x, y = cx - 34 + k * 5, cy - 30 + (k - 3) ** 2 * 0.9
        if k % 2: d.ellipse(sc([(x - 2.6, y - 1.6), (x + 2.6, y + 1.6)]), outline=SILV, width=int(1.2 * S))
        else: d.ellipse(sc([(x - 1.6, y - 2.6), (x + 1.6, y + 2.6)]), outline=SILV, width=int(1.2 * S))
    # a gold ring on the right flank, with a red stone
    d.ellipse(sc([(cx + 18, cy - 28), (cx + 34, cy - 12)]), outline=GOLD, width=int(3 * S))
    d.ellipse(sc([(cx + 22, cy - 32), (cx + 30, cy - 24)]), fill=(200, 30, 40, 255), outline=GOLDD, width=S)
    # spectacles behind
    for s in (-1, 1):
        d.ellipse(sc([(cx + s * 12 - 7, cy + 31), (cx + s * 12 + 7, cy + 43)]), fill=(200, 230, 240, 110), outline=(60, 60, 64, 255), width=int(1.2 * S))
    d.line(sc([(cx - 5, cy + 36), (cx + 5, cy + 36)]), fill=(60, 60, 64, 255), width=int(1.2 * S))
    # a medal on a ribbon, on the left flank
    d.polygon(sc([(cx - 34, cy - 4), (cx - 26, cy - 4), (cx - 28, cy + 8), (cx - 32, cy + 8)]), fill=(60, 90, 180, 255))
    d.line(sc([(cx - 30, cy - 4), (cx - 30, cy + 8)]), fill=(220, 60, 60, 255), width=int(1.4 * S))
    d.ellipse(sc([(cx - 36, cy + 6), (cx - 24, cy + 18)]), fill=GOLD, outline=GOLDD, width=S)
    d.polygon(sc([(cx - 30, cy + 8), (cx - 28, cy + 12), (cx - 30, cy + 16), (cx - 32, cy + 12)]), fill=GOLDL)
    # the eyes on stalks, in front
    for s in (-1, 1):
        d.line(sc([(cx + s * 6, cy - 44), (cx + s * 9, cy - 52)]), fill=CRD, width=int(2.4 * S))
        eye(d, cx + s * 9, cy - 53, 2.6, iris=(20, 16, 12, 255))
    out = outlined(im)
    # a glint or two on the gold
    g = new(); gd = ImageDraw.Draw(g)
    for (x, y) in ((cx - 6, cy + 4), (cx + 26, cy - 26), (cx - 31, cy + 9)):
        gd.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=(255, 250, 220, 255))
    out.alpha_composite(glow_of(g, (255, 240, 180), 2.5, 0.8))
    out.alpha_composite(g)
    return out


# the creatures come at you facing east: the star and the crab look the same any way round; the ropefish and the pen
# swing round for the north view
c = cushion(); save_all('Fish_Pit_CushionStar', c, c)
p = seapen(); save_all('Fish_Pit_SeaPen', p, rot90(p))
r = ropefish(); save_all('Fish_Pit_Ropefish', r, rot90(r))
k = crab(); save_all('Fish_Pit_DecoratorCrab', rot90(rot90(rot90(k))), k)
print('ok')
