# Redraw (13 Dec): two more of the plainest creatures of the cesspit drawn again, properly.
#   Fish_Pit_ShireWhale  the shire rhino: a vast bay-brown rhinoceros of the old world, hump-shouldered and shaggy, with a
#                        forked horn on its nose and its great feet feathered white to the knee like a shire horse's,
#                        the shoe showing under the feathering; side on, and from above
#   Fish_Pit_ChurnCrab   the churn bustard: a heavy great bustard in its display, turned inside out into a ball of white
#                        feathers like whipped butter, the buff barred back feathers rolled over at the edge, the grey
#                        head and its white whiskers poking out of the front; side on, and from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_rhinobustard.py "<mod>/Textures/OpenSeas"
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




BAY, BAYD, BAYL = (124, 66, 34, 255), (76, 38, 20, 255), (176, 106, 60, 255)
FEATH, FEATHD = (242, 238, 228, 255), (196, 190, 178, 255)
HORN, HORND = (214, 196, 160, 255), (150, 130, 96, 255)


def hairs(im, mask, rnd, n, box, cols, L=5):
    lay = new(); d = ImageDraw.Draw(lay)
    x0, y0, x1, y1 = box
    for _ in range(n):
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1)
        a = math.pi / 2 + rnd.gauss(0, 0.35)
        d.line(sc([(x, y), (x + math.cos(a) * L * 0.4, y + math.sin(a) * L)]), fill=rnd.choice(cols), width=max(1, int(0.8 * S)))
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask))
    im.alpha_composite(lay)


def feathering(d, x, y, w, h, rnd):
    # the white feathering over the hoof: a spreading skirt of long hair
    pts = [(x - w * 0.45, y)]
    for k in range(9):
        t = k / 8
        pts.append((x - w * 0.6 - 3 + t * (w * 1.2 + 6) + rnd.uniform(-1, 1), y + h + rnd.uniform(-1.5, 2.5)))
    pts.append((x + w * 0.45, y))
    d.polygon(sc(pts), fill=FEATH)
    for k in range(7):
        xx = x - w * 0.5 + k * w / 6
        d.line(sc([(xx, y + 3), (xx + rnd.uniform(-2, 2), y + h - 1)]), fill=FEATHD, width=max(1, int(0.7 * S)))


def rhino():
    rnd = random.Random(4391)
    im = new(); d = ImageDraw.Draw(im)
    def leg(dd, x, y0, col, far):
        dd.polygon(sc([(x - 11, y0), (x + 11, y0), (x + 10, y0 + 30), (x - 10, y0 + 30)]), fill=col)
        dd.rectangle(sc([(x - 10, y0 + 40), (x + 10, y0 + 43)]), fill=(70, 70, 74, 255))             # the shoe
        feathering(dd, x, y0 + 22, 20, 21, rnd)
        if far: dd.polygon(sc([(x - 13, y0 + 22), (x + 13, y0 + 22), (x + 13, y0 + 43), (x - 13, y0 + 43)]), fill=(0, 0, 0, 60))
    for x in (150, 66): leg(d, x + 8, 128, BAYD, True)                                  # the far legs
    body = spline([(30, 104), (44, 78), (80, 68), (118, 60), (140, 50), (156, 58), (170, 82), (172, 118), (150, 146), (100, 150), (54, 146), (32, 128), (30, 104)], 10)
    d.polygon(sc(body), fill=BAY)
    m = mask_of(body)
    shade(im, mask_of(blob(110, 70, 60, 12)), BAYL[:3] + (190,), 6)
    shade(im, mask_of(blob(100, 150, 80, 14)), BAYD[:3] + (200,), 6)
    hairs(im, m, rnd, 260, (30, 50, 172, 150), [BAYD, BAYL, (100, 52, 28, 255)])
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(32, 100), (22, 112), (18, 128)], 6)), fill=BAYD, width=int(3 * S))           # the tail
    d.polygon(sc(blob(17, 132, 4, 7)), fill=BAYD)
    for x in (154, 68): leg(d, x, 132, BAY, False)                                     # the near legs
    # the head, low and long, and the forked horn on the nose
    head = spline([(156, 70), (176, 74), (204, 92), (216, 108), (212, 122), (196, 124), (174, 118), (160, 104), (156, 70)], 8)
    d.polygon(sc(head), fill=BAY)
    hairs(im, mask_of(head), rnd, 50, (156, 70, 216, 124), [BAYD, BAYL])
    d = ImageDraw.Draw(im)
    d.polygon(sc(blob(166, 66, 6, 9)), fill=BAY)                                       # the ear
    d.polygon(sc(blob(166, 68, 3, 5)), fill=BAYD)
    base = (206, 100)
    d.polygon(sc([(200, 104), (204, 92), (216, 70), (218, 76), (212, 96), (212, 104)]), fill=HORN, outline=HORND)   # the long fork
    d.polygon(sc([(206, 98), (214, 88), (226, 80), (226, 86), (216, 98)]), fill=HORN, outline=HORND)                # the short fork
    d.line(sc([(204, 98), (214, 80)]), fill=HORND, width=max(1, int(0.6 * S)))
    d.line(sc([(210, 118), (214, 116)]), fill=BAYD, width=int(1.2 * S))                # the lip
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 180, 92, 2.6, iris=(40, 24, 12, 255))
    od.ellipse(sc([(208, 110), (212, 114)]), fill=BAYD)                                # the nostril
    return out


def rhino_top():
    rnd = random.Random(4392)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    for y, s in ((78, 1), (78, -1), (164, 1), (164, -1)):                              # the feet, feathered white
        d.polygon(sc(blob(cx + s * 44, y, 14, 14, wob=lambda a: 1 + 0.12 * math.sin(a * 9))), fill=FEATH)
        d.polygon(sc(blob(cx + s * 40, y, 10, 10)), fill=BAY)
    d.line(sc(spline([(cx, 190), (cx - 4, 206), (cx - 2, 216)], 6)), fill=BAYD, width=int(3 * S))
    body = blob(cx, 124, 46, 70)
    d.polygon(sc(body), fill=BAY)
    shade(im, mask_of(blob(cx, 100, 14, 50)), BAYL[:3] + (200,), 6)                    # the ridge of the back, and the hump
    shade(im, mask_of(blob(cx, 82, 26, 18)), BAYL[:3] + (160,), 6)
    hairs(im, mask_of(body), rnd, 280, (cx - 46, 54, cx + 46, 194), [BAYD, BAYL, (100, 52, 28, 255)])
    d = ImageDraw.Draw(im)
    head = spline([(cx - 20, 64), (cx - 16, 40), (cx - 10, 18), (cx, 12), (cx + 10, 18), (cx + 16, 40), (cx + 20, 64)], 8)
    d.polygon(sc(head), fill=BAY)
    for s in (-1, 1): d.polygon(sc(blob(cx + s * 20, 56, 5, 8)), fill=BAY)
    d.polygon(sc([(cx - 4, 22), (cx, 2), (cx + 4, 22)]), fill=HORN, outline=HORND)
    d.polygon(sc([(cx - 3, 30), (cx + 7, 16), (cx + 4, 30)]), fill=HORN, outline=HORND)
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 13, 40, 2.4, iris=(40, 24, 12, 255))
    return out


BUFF, BUFFD, GREY, GREYD = (206, 160, 96, 255), (120, 80, 40, 255), (162, 166, 170, 255), (104, 108, 114, 255)
WH, WHD = (252, 250, 244, 255), (214, 210, 200, 255)


def puffball(d, cx, cy, r, rnd, n=26):
    # the white ball of turned feathers: rounded lobes, one under another, the shading on the lower edge of each
    for k in range(n):
        a = rnd.uniform(0, 2 * math.pi); q = rnd.uniform(0, 0.75) * r
        x, y = cx + math.cos(a) * q, cy + math.sin(a) * q * 0.9
        rr = rnd.uniform(0.22, 0.38) * r
        d.ellipse(sc([(x - rr, y - rr * 0.8), (x + rr, y + rr * 0.8)]), fill=WHD)
        d.ellipse(sc([(x - rr, y - rr * 0.95), (x + rr * 0.92, y + rr * 0.6)]), fill=WH)


def featherring(d, cx, cy, rx, ry, rnd, n):
    # the buff back feathers rolled over at the rim, each a rounded tip with dark bars across it, laid round overlapping
    for ring in (1.0, 0.86):
        for k in range(n):
            a = 2 * math.pi * (k + (0.5 if ring < 1 else 0)) / n + rnd.uniform(-0.05, 0.05)
            ca, sa = math.cos(a), math.sin(a)
            x, y = cx + ca * rx * ring * 0.86, cy + sa * ry * ring * 0.86
            L, w = rx * 0.2, rx * 0.11
            def P(u, v): return (x + ca * u - sa * v, y + sa * u * ry / rx + ca * v)
            pts = [P(-L, -w)] + [P(L * 0.55 + math.cos(t) * w * 0.9, math.sin(t) * w) for t in [(-math.pi / 2) + i * math.pi / 8 for i in range(9)]] + [P(-L, w)]
            d.polygon(sc(pts), fill=BUFF, outline=BUFFD)
            for b in (-0.4, 0.05, 0.5):
                d.line(sc([P(L * b, -w * 0.8), P(L * b + 2.2, 0), P(L * b, w * 0.8)]), fill=BUFFD, width=max(1, int(1.1 * S)))


def bustard():
    rnd = random.Random(4393)
    im = new(); d = ImageDraw.Draw(im)
    for x in (100, 120):                                                                # the legs, stout and grey
        d.line(sc([(x, 140), (x + 1, 172)]), fill=GREYD, width=int(8 * S))
        for t in (-1, 0, 1): d.line(sc([(x + 1, 172), (x + 1 + t * 7 + 4, 176)]), fill=GREYD, width=int(3 * S))
    # the buff barred back feathers, rolled over at the rim of the ball
    featherring(d, 110, 104, 64, 48, rnd, 22)
    # the tail cocked up over the back, white, with a dark bar
    d.polygon(sc(blob(58, 70, 18, 24)), fill=WH)
    d.line(sc(spline([(44, 66), (58, 56), (72, 62)], 5)), fill=BUFFD, width=int(2 * S))
    puffball(d, 108, 104, 54, rnd, 40)
    # the head and neck poking out at the front, grey, with the white whiskers
    neck = spline([(150, 104), (164, 92), (176, 80), (186, 74)], 6)
    top, bot = tubei(neck, [22, 16, 12, 11])
    d.polygon(sc(poly(top, bot)), fill=GREY)
    d.line(sc(neck[:12]), fill=(186, 110, 60, 255), width=int(4 * S))                  # the rusty breast band
    d.polygon(sc(blob(188, 72, 10, 8)), fill=GREY)
    d.polygon(sc([(196, 70), (208, 72), (196, 76)]), fill=(150, 130, 100, 255))         # the bill
    for k in range(6):                                                                  # the whiskers
        a = math.pi * 0.62 + k * 0.1
        d.line(sc([(186, 78), (186 + math.cos(a) * 18, 78 + math.sin(a) * 18)]), fill=WH, width=max(1, int(0.9 * S)))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    eye(od, 190, 70, 2, iris=(150, 90, 30, 255))
    return out


def bustard_top():
    rnd = random.Random(4394)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 120
    featherring(d, cx, cy, 70, 70, rnd, 26)
    puffball(d, cx, cy + 4, 56, rnd, 50)
    # the head out at the front, grey, the whiskers either side
    d.polygon(sc(blob(cx, 46, 9, 12)), fill=GREY)
    d.polygon(sc([(cx - 3, 36), (cx, 26), (cx + 3, 36)]), fill=(150, 130, 100, 255))
    for s in (-1, 1):
        for k in range(5):
            a = (math.pi / 2 + s * (0.9 + k * 0.12))
            d.line(sc([(cx + s * 5, 50), (cx + s * 5 + math.cos(a) * 16 * s * s, 50 + abs(math.sin(a)) * 6 + k * 2)]), fill=WH, width=max(1, int(0.9 * S)))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 6, 44, 1.8, iris=(150, 90, 30, 255))
    return out


def rot90(im): return im.transpose(Image.ROTATE_90)


save_all('Fish_Pit_ShireWhale', rhino(), rhino_top())
save_all('Fish_Pit_ChurnCrab', bustard(), bustard_top())
print('ok')
