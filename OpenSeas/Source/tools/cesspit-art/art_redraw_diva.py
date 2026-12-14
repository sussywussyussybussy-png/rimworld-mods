# Redraw of a dull pit creature:
#   Fish_Pit_Diva   "an indri, the biggest of the lemurs, black and white like a dress for the opera, with great green
#                   eyes; she climbs onto the drowned theatre's stage, holds out her long arms and sings": she was a
#                   small black lump with one white arm. Now an indri standing up to sing: a tall black body, the
#                   white of an evening glove down each long arm held out and up, white at the rump and down the
#                   long folded legs, a round black face with tufted round ears, great green eyes, the mouth open
#                   on a note, a stub of white tail. Top view: the arms flung wide, the white patch on her lower back.
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_diva.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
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




PK, PKD, PKL, CAR = (240, 160, 178, 255), (196, 104, 128, 255), (252, 206, 216, 255), (206, 40, 80, 255)
ENA, ENAB = (246, 246, 240, 255), (60, 100, 170, 255)



BLK, BLKL = (30, 28, 34, 255), (70, 68, 80, 255)
WHT, WHTD = (238, 234, 224, 255), (186, 180, 172, 255)
IRIS = (96, 196, 84, 255)


def limb(d, pts, w0, w1, col):
    # a tapering limb along a polyline
    n = len(pts)
    left, right = [], []
    for i, (x, y) in enumerate(pts):
        x2, y2 = pts[min(n - 1, i + 1)]; x1, y1 = pts[max(0, i - 1)]
        dx, dy = x2 - x1, y2 - y1; L = math.hypot(dx, dy) or 1
        w = w0 + (w1 - w0) * i / (n - 1)
        left.append((x - dy / L * w, y + dx / L * w)); right.append((x + dy / L * w, y - dx / L * w))
    d.polygon(sc(left + right[::-1]), fill=col)


def indri():
    im = new(); d = ImageDraw.Draw(im)
    # the far arm, flung up and back
    limb(d, [(112, 92), (100, 66), (92, 38), (90, 20)], 7, 4.5, BLK)
    limb(d, [(99, 62), (92, 38), (90, 22)], 6, 4.5, WHTD)
    for k in range(4): limb(d, [(90, 20), (86 + k * 2.5, 10 - k * 0.5)], 1.5, 1.0, BLK)
    # the far leg
    limb(d, [(104, 150), (124, 172), (104, 190), (122, 196)], 8, 5, BLK)
    # the body, upright, a little forward
    body = spline([(96, 150), (92, 118), (100, 88), (116, 74), (132, 78), (138, 100), (132, 132), (122, 158), (104, 166), (96, 150)], 10)
    d.polygon(sc(body), fill=BLK)
    shade(im, mask_of(blob(126, 104, 10, 24)), BLKL[:3] + (200,), 6)
    d.polygon(sc(blob(100, 150, 10, 10)), fill=WHT)                                      # the white at her rump
    d.polygon(sc(blob(92, 158, 4, 3.5)), fill=WHT)                                        # the stub of her tail
    # the near leg, long, folded: a white thigh, a black shin and foot
    limb(d, [(110, 146), (134, 172)], 11, 8, WHT)
    limb(d, [(134, 172), (112, 190)], 7, 5, BLK)
    limb(d, [(112, 190), (140, 196)], 5, 4, BLK)
    # the near arm, held out in front, the white of an evening glove from elbow to wrist
    limb(d, [(124, 100), (146, 94), (172, 80), (194, 66)], 8, 5, BLK)
    limb(d, [(150, 92), (172, 80), (192, 68)], 7, 5, WHT)
    for k in range(4): limb(d, [(194, 66), (202, 60 + k * 2.4)], 1.6, 1.1, BLK)      # long black fingers
    # the head: round, a short muzzle, round tufted ears on top
    for ex, ey in ((122, 42), (134, 38)):
        d.polygon(sc(blob(ex, ey, 6, 6)), fill=BLK)
        d.polygon(sc(blob(ex, ey - 1, 3.2, 3.2)), fill=(56, 52, 62, 255))
    d.polygon(sc(blob(130, 58, 17, 16)), fill=BLK)
    d.polygon(sc(blob(146, 64, 9, 7)), fill=BLK)                                          # the muzzle
    shade(im, mask_of(blob(126, 54, 10, 8)), BLKL[:3] + (180,), 4)
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 138, 54, 3.8, iris=IRIS)
    od.ellipse(sc([(150, 66), (155, 71)]), fill=(150, 60, 70, 255), outline=OL)          # her mouth, open on a note
    od.ellipse(sc([(153, 60), (155, 62)]), fill=OL)                                       # the nose
    return out


def indri_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for s in (-1, 1):
        limb(d, [(cx + s * 12, 140), (cx + s * 36, 122)], 10, 8, BLK)                   # the thighs, folded forward
        limb(d, [(cx + s * 14, 142), (cx + s * 33, 126)], 4, 3, WHT)                    # white on the inside of the thigh
        limb(d, [(cx + s * 36, 122), (cx + s * 34, 148)], 7, 5, BLK)                    # the shins, back
        limb(d, [(cx + s * 34, 148), (cx + s * 30, 132)], 4, 3, BLK)                    # the long foot, forward again
        for k in range(3): limb(d, [(cx + s * 30, 132), (cx + s * (28 + k * 2), 124)], 1.5, 1.0, BLK)
        limb(d, [(cx + s * 16, 92), (cx + s * 46, 80), (cx + s * 78, 64), (cx + s * 100, 56)], 8, 5, BLK)   # the arms, flung wide
        limb(d, [(cx + s * 50, 79), (cx + s * 78, 64), (cx + s * 98, 57)], 7, 5, WHT)
        for k in range(4): limb(d, [(cx + s * 100, 56), (cx + s * (108 + k), 50 + k * 3)], 1.6, 1.1, BLK)
    body = blob(cx, 112, 24, 42)
    d.polygon(sc(body), fill=BLK)
    d.polygon(sc([(cx - 14, 128), (cx + 14, 128), (cx, 150)]), fill=WHT)                 # the white triangle on her lower back
    shade(im, mask_of(blob(cx, 100, 14, 22)), BLKL[:3] + (160,), 6)
    d.polygon(sc(blob(cx, 156, 3.5, 4.5)), fill=WHT)
    for s in (-1, 1):
        d.polygon(sc(blob(cx + s * 15, 54, 6, 6)), fill=BLK)
        d.polygon(sc(blob(cx + s * 15, 54, 3.2, 3.2)), fill=(56, 52, 62, 255))
    d.polygon(sc(blob(cx, 64, 17, 16)), fill=BLK)
    d.polygon(sc(blob(cx, 47, 8, 7)), fill=BLK)
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 8, 56, 3.2, iris=IRIS)
    return out


save_all('Fish_Pit_Diva', indri(), indri_top())
print('ok')
