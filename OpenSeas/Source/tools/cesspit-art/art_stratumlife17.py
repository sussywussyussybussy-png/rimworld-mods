# The stratum's new life, XVII (13 Dec): four new creatures of the cesspit.
#   Fish_Pit_WeddellSeal   a Weddell seal of the brinicle field: plump, dark grey dappled silver, a small round head
#                          with a short face like a smile, long whiskers, its foreflippers small; side on
#   Fish_Pit_EagleRay      a spotted eagle ray of the pearl beds from above: broad pointed wings, inky blue dotted with
#                          white rings, the domed head and the duck-bill snout it digs clams with, the long whip tail
#   Fish_Pit_OrangeRoughy  an orange roughy of the twilight shelf: deep-bodied, brick red-orange, the great bony head all
#                          ridges and pits, big dark eyes, spiny fins; side on
#   Fish_Pit_SpongeCrab    a sponge crab of the sponge cathedral from above: a round hairy brown crab holding a lump
#                          of pale glass sponge over its back with its last pair of legs, like a hat
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife17.py "<mod>/Textures/OpenSeas"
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




def weddell():
    rnd = random.Random(4471)
    im = new(); d = ImageDraw.Draw(im)
    GR, GRD, SIL = (78, 84, 96, 255), (46, 50, 60, 255), (170, 178, 190, 255)
    d.polygon(sc([(30, 112), (8, 96), (12, 112), (8, 130), (30, 118)]), fill=GRD)                 # the hind flippers
    body = spline([(28, 114), (50, 96), (100, 84), (150, 86), (182, 98), (196, 114), (184, 130), (150, 140), (100, 142), (52, 132), (28, 114)], 10)
    d.polygon(sc(body), fill=GR)
    mottle(im, body, rnd, 60, [(170, 178, 190, 150), (40, 44, 54, 160)], 2.5, 6, 0.8)
    shade(im, mask_of(blob(110, 138, 70, 6)), SIL[:3] + (160,), 4)
    d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(146, 126), (152, 146), (140, 152), (136, 134)], 4)), fill=GRD)          # the foreflipper
    for k in range(4): d.line(sc([(140 + k * 2.4, 148), (139 + k * 2.4, 153)]), fill=(20, 20, 24, 255), width=max(1, int(0.6 * S)))
    head = blob(198, 106, 18, 16)
    d.polygon(sc(head), fill=GR)
    d.polygon(sc(blob(212, 112, 8, 7)), fill=(96, 102, 114, 255))                                    # the short muzzle
    d.arc(sc([(204, 112), (216, 120)]), 20, 160, fill=(30, 30, 36, 255), width=int(0.8 * S))      # the smile
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 202, 100, 4.2, iris=(16, 14, 14, 255))
    od.ellipse(sc([(216, 106), (220, 110)]), fill=(20, 20, 24, 255))
    for k in range(4):
        od.line(sc([(212, 113 + k), (226 + k * 1.4, 108 + k * 4)]), fill=(240, 240, 232, 230), width=max(1, int(0.4 * S)))
    return out


def eagleray():
    rnd = random.Random(4472)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    INK = (24, 36, 70, 255)
    d.line(sc(spline([(cx, 132), (cx + 4, 170), (cx - 2, 200), (cx + 6, 222)], 8)), fill=INK, width=int(2.4 * S))   # the whip tail
    wing = [(cx, 46), (cx + 18, 60), (cx + 62, 84), (cx + 104, 104), (cx + 70, 112), (cx + 30, 126), (cx, 138),
            (cx - 30, 126), (cx - 70, 112), (cx - 104, 104), (cx - 62, 84), (cx - 18, 60)]
    d.polygon(sc(spline(wing + [wing[0]], 6)), fill=INK)
    shade(im, mask_of(blob(cx, 90, 20, 40)), (60, 80, 120, 200), 6)
    rings = new(); rd = ImageDraw.Draw(rings)
    for _ in range(90):                                                                             # the white rings, kept on the wings
        x, y = cx + rnd.uniform(-100, 100), rnd.uniform(56, 136)
        if abs(x - cx) < 6: continue
        r = rnd.uniform(1.8, 3.4)
        rd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=(236, 240, 248, 255), width=max(1, int(0.8 * S)))
    wm = mask_of(spline(wing + [wing[0]], 6)).filter(ImageFilter.MinFilter(int(3 * S) * 2 + 1))
    rings.putalpha(ImageChops.multiply(rings.getchannel('A'), wm))
    im.alpha_composite(rings)
    d = ImageDraw.Draw(im)
    d.polygon(sc(blob(cx, 52, 14, 18)), fill=(30, 44, 80, 255))                                    # the domed head
    d.polygon(sc(spline([(cx - 8, 40), (cx - 6, 22), (cx, 16), (cx + 6, 22), (cx + 8, 40)], 5)), fill=(40, 54, 90, 255))   # the duck-bill snout
    for s in (-1, 1): d.polygon(sc([(cx + s * 4, 134), (cx + s * 12, 142), (cx + s * 4, 146)]), fill=INK)       # pelvic fins
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 12, 50, 2.6, iris=(30, 30, 40, 255))
    return out


def roughy():
    rnd = random.Random(4473)
    im = new(); d = ImageDraw.Draw(im)
    OR, ORD, ORL = (210, 84, 44, 255), (150, 50, 30, 255), (240, 150, 100, 255)
    d.polygon(sc([(40, 112), (14, 86), (22, 112), (14, 138), (40, 116)]), fill=ORD)                 # the tail
    body = spline([(40, 112), (70, 82), (120, 64), (160, 66), (190, 84), (204, 110), (196, 136), (160, 154), (110, 156), (70, 142), (40, 112)], 10)
    d.polygon(sc(body), fill=OR)
    shade(im, mask_of(blob(120, 80, 60, 10)), ORL[:3] + (150,), 6)
    d = ImageDraw.Draw(im)
    for k in range(9):                                                                              # the spiny dorsal
        x = 84 + k * 9
        d.polygon(sc([(x, 74 - k * 0.6), (x + 3, 50 + abs(k - 3) * 3), (x + 9, 72 - k * 0.6)]), fill=ORD)
    d.polygon(sc(spline([(100, 152), (92, 176), (120, 160)], 4)), fill=ORD)                         # the anal fin
    # the great bony head: ridges and mucous pits
    d.line(sc(spline([(162, 70), (170, 100), (166, 134), (156, 150)], 5)), fill=ORD, width=int(2 * S))   # the gill cover
    for k in range(14):
        x, y = rnd.uniform(168, 196), rnd.uniform(84, 136)
        d.ellipse(sc([(x - 2.2, y - 1.6), (x + 2.2, y + 1.6)]), fill=(140, 40, 26, 255))
    for k in range(3): d.arc(sc([(170 + k * 6, 76 + k * 4), (204 - k * 2, 132 - k * 4)]), 290, 70, fill=(236, 120, 80, 255), width=max(1, int(0.7 * S)))
    d.polygon(sc([(196, 120), (210, 116), (206, 128)]), fill=(120, 30, 26, 255))                    # the mouth
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 182, 96, 9, iris=(10, 12, 18, 255))
    return out


def spongecrab():
    rnd = random.Random(4474)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 120
    BR, BRD = (140, 92, 62, 255), (96, 60, 40, 255)
    for s in (-1, 1):
        for k in range(3):                                                                          # walking legs
            a = math.radians(-20 + k * 30)
            x0, y0 = cx + s * 34, cy - 4 + k * 14
            x1, y1 = x0 + s * 30 * math.cos(a), y0 + 30 * math.sin(a)
            x2, y2 = x1 + s * 14, y1 + 18
            d.line(sc([(x0, y0), (x1, y1), (x2, y2)]), fill=BR, width=int(5 * S), joint='curve')
        d.line(sc([(cx + s * 20, cy - 34), (cx + s * 44, cy - 56), (cx + s * 36, cy - 74)]), fill=BR, width=int(7 * S), joint='curve')   # the claws
        d.polygon(sc(blob(cx + s * 34, cy - 78, 11, 9)), fill=(200, 140, 120, 255))
    d.polygon(sc(blob(cx, cy, 42, 38)), fill=BR)
    mottle(im, blob(cx, cy, 42, 38), rnd, 80, [(170, 120, 84, 180), (80, 50, 34, 180)], 1, 2.4, 0.3)
    # the sponge held over its back by the last legs: a pale lumpy glassy mass with oscula
    d = ImageDraw.Draw(im)
    for s in (-1, 1): d.line(sc([(cx + s * 30, cy + 26), (cx + s * 40, cy + 44), (cx + s * 26, cy + 30)]), fill=BRD, width=int(4 * S), joint='curve')
    sp = spline([(cx - 46, cy + 10), (cx - 40, cy - 22), (cx - 10, cy - 34), (cx + 24, cy - 30), (cx + 48, cy - 6), (cx + 44, cy + 30), (cx + 10, cy + 46), (cx - 30, cy + 38), (cx - 46, cy + 10)], 8)
    d.polygon(sc(sp), fill=(226, 232, 216, 255))
    mottle(im, sp, rnd, 50, [(200, 210, 190, 200), (246, 250, 240, 200)], 2, 5, 0.8)
    d = ImageDraw.Draw(im)
    for _ in range(9):
        x, y = cx + rnd.uniform(-30, 30), cy + rnd.uniform(-20, 28)
        r = rnd.uniform(2.6, 4.4)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(150, 160, 140, 255))
        d.ellipse(sc([(x - r * 0.5, y - r * 0.5), (x + r * 0.5, y + r * 0.5)]), fill=(90, 96, 84, 255))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        od.line(sc([(cx + s * 8, cy - 36), (cx + s * 10, cy - 46)]), fill=BRD, width=int(1.6 * S))
        eye(od, cx + s * 10, cy - 48, 2.6, iris=(30, 20, 14, 255))
    return out


e = weddell(); save_all('Fish_Pit_WeddellSeal', e, rot90(e))
k = eagleray(); save_all('Fish_Pit_EagleRay', rot90(rot90(rot90(k))), k)
e = roughy(); save_all('Fish_Pit_OrangeRoughy', e, rot90(e))
k = spongecrab(); save_all('Fish_Pit_SpongeCrab', rot90(rot90(rot90(k))), k)
print('ok')
