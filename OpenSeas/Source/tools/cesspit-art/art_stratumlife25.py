# The stratum's new life, XXV (13 Dec): four new creatures of the cesspit, all by day.
#   Fish_Pit_Midshipman      a midshipman of the field of bells: a broad-headed brown toadfish, big eyes on top, rows of
#                            gold lights down its belly and side like a uniform's buttons; side on, and from above
#   Fish_Pit_SeaMouse        a sea mouse of the lost property office: a fat oval worm under grey felt, its sides fringed
#                            with bristles shining green, gold and blue; side on, and from above
#   Fish_Pit_FlashlightFish  a flashlight fish of the drowned theatre: a small deep-bodied navy fish with a big bright lamp
#                            under each eye; side on, and from above
#   Fish_Pit_Wentletrap      a wentletrap of the drowned clockworks: a tall white spiral shell ribbed as if turned on a
#                            lathe, the foot and feelers out of its round mouth; side on, and from above down the spire
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_stratumlife25.py "<mod>/Textures/OpenSeas"
#   python art_stratumlife23.py "<mod>/Textures/OpenSeas"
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



MS, MSD, MSL, BTN = (132, 110, 70, 255), (92, 74, 46, 255), (176, 156, 112, 255), (250, 210, 90, 255)


def midship_side():
    rnd = random.Random(4901)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(30, 118), (8, 100), (4, 120), (8, 140), (30, 126)], 8)), fill=MSD)                     # tail
    d.polygon(sc(spline([(40, 108), (80, 96), (130, 88), (150, 92), (130, 98), (80, 104)], 8)), fill=MSD)       # long low dorsal
    d.polygon(sc(spline([(40, 132), (80, 140), (130, 142), (120, 136), (80, 132)], 8)), fill=MSD)               # anal fin
    body = spline([(28, 122), (50, 108), (100, 98), (150, 92), (190, 98), (206, 112), (200, 130), (170, 142), (110, 142), (60, 136), (28, 126)], 10)
    d.polygon(sc(body), fill=MS)
    mottle(im, body, rnd, 120, [(110, 90, 56, 200), (150, 128, 84, 200)], 3, 7, 1.6)
    d = ImageDraw.Draw(im)
    for k in range(4):                                                                  # the darker saddles
        x = 70 + k * 30
        d.polygon(sc([(x, 98), (x + 14, 96), (x + 10, 112), (x - 2, 112)]), fill=(96, 78, 48, 200))
    d.polygon(sc(spline([(60, 134), (110, 140), (170, 138), (196, 126), (170, 130), (110, 132)], 8)), fill=(206, 190, 150, 255))   # pale belly
    d.polygon(sc(spline([(146, 118), (128, 138), (140, 146), (158, 128)], 8)), fill=MSL)                       # pectoral
    shade(im, mask_of(blob(130, 102, 60, 8)), (210, 190, 140, 255), 6)
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    for row, (y0, dy) in enumerate(((136, 0.0), (124, -0.04))):                        # the buttons, two rows
        for k in range(9):
            x = 62 + k * 15
            y = y0 + (x - 62) * dy
            od.ellipse(sc([(x - 2.2, y - 2.2), (x + 2.2, y + 2.2)]), fill=(110, 80, 30, 255))
            od.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=BTN)
    od.line(sc(spline([(206, 114), (194, 120), (180, 120)], 6)), fill=OL, width=int(2 * S))       # the wide mouth
    eye(od, 184, 98, 5, iris=(40, 30, 20, 255))
    for k in range(3): feeler(od, [(196, 104 + k * 3), (204, 102 + k * 4), (210, 104 + k * 5)], MSD, 0.8)   # the little barbels
    return out


def midship_top():
    rnd = random.Random(4902)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 196), (cx - 18, 220), (cx + 18, 220), (cx, 196)], 8)), fill=MSD)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 30, 70), (cx + s * 66, 84), (cx + s * 64, 104), (cx + s * 28, 96)], 8)), fill=MSL)
    body = spline([(cx, 22), (cx + 38, 34), (cx + 40, 70), (cx + 24, 130), (cx + 10, 190), (cx, 200), (cx - 10, 190), (cx - 24, 130), (cx - 40, 70), (cx - 38, 34), (cx, 22)], 10)
    d.polygon(sc(body), fill=MS)
    mottle(im, body, rnd, 120, [(110, 90, 56, 200), (150, 128, 84, 200)], 3, 7, 1.6)
    d = ImageDraw.Draw(im)
    for k in range(4):
        y = 70 + k * 30
        d.polygon(sc([(cx - 20 + k * 3, y), (cx + 20 - k * 3, y), (cx + 16 - k * 3, y + 12), (cx - 16 + k * 3, y + 12)]), fill=(96, 78, 48, 200))
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        eye(od, cx + s * 16, 44, 5, iris=(40, 30, 20, 255))
        for k in range(6):
            x, y = cx + s * (30 - k * 3.2), 70 + k * 20
            od.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=BTN)
    return out


FELT, FELTD = (150, 146, 140, 255), (116, 112, 108, 255)
IRID = [(90, 210, 130, 255), (230, 200, 70, 255), (90, 150, 240, 255), (200, 120, 220, 255)]


def mouse_top():
    rnd = random.Random(4903)
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 114
    for k in range(80):                                                                 # the shining bristles round the edge
        a = k * 6.283 / 80
        x0, y0 = cx + math.cos(a) * 46, cy + math.sin(a) * 74
        L = rnd.uniform(10, 18)
        x1, y1 = cx + math.cos(a) * (46 + L), cy + math.sin(a) * (74 + L)
        d.line(sc([(x0, y0), (x1, y1)]), fill=IRID[int((math.sin(a * 3) + 1) * 1.99)], width=max(1, int(1.4 * S)))
    body = blob(cx, cy, 50, 78)
    d.polygon(sc(body), fill=FELT)
    mottle(im, body, rnd, 900, [(170, 166, 160, 200), (124, 120, 116, 200), (186, 182, 176, 160)], 0.8, 2.0, 0.4)
    shade(im, mask_of(blob(cx - 14, cy - 20, 24, 40)), (220, 216, 210, 255), 12)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(cx - 4, 36), (cx + 4, 44)]), fill=(80, 60, 60, 255))
    return out


def mouse_side():
    rnd = random.Random(4904)
    im = new(); d = ImageDraw.Draw(im)
    for k in range(60):                                                                 # the bristles along the side
        x = 34 + k * 2.6
        y0 = 128 + math.sin(k * 0.3) * 1.5
        d.line(sc([(x, y0), (x - 4, y0 + rnd.uniform(8, 14))]), fill=IRID[k % 4], width=max(1, int(1.4 * S)))
    body = spline([(30, 126), (50, 94), (110, 82), (170, 92), (196, 120), (180, 132), (110, 136), (50, 134), (30, 126)], 10)
    d.polygon(sc(body), fill=FELT)
    mottle(im, body, rnd, 700, [(170, 166, 160, 200), (124, 120, 116, 200), (186, 182, 176, 160)], 0.8, 2.0, 0.4)
    shade(im, mask_of(blob(110, 96, 60, 10)), (220, 216, 210, 255), 10)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(188, 112), (194, 118)]), fill=(80, 60, 60, 255))
    return out


FN, FND, LAMP = (40, 48, 80, 255), (24, 28, 52, 255), (200, 250, 255, 255)


def lamp(out, x, y, rx, ry):
    g = new(); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(x - rx * 3, y - ry * 3), (x + rx * 3, y + ry * 3)]), fill=(140, 230, 255, 150))
    g = g.filter(ImageFilter.GaussianBlur(4 * S))
    out.alpha_composite(g)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(x - rx, y - ry), (x + rx, y + ry)]), fill=LAMP, outline=OL)
    od.ellipse(sc([(x - rx * 0.5, y - ry * 0.6), (x + rx * 0.1, y - ry * 0.1)]), fill=(255, 255, 255, 255))


def flash_side():
    rnd = random.Random(4905)
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(40, 116), (14, 90), (8, 98), (20, 116), (8, 136), (14, 142), (40, 122)], 8)), fill=FND)
    d.polygon(sc(spline([(70, 86), (100, 62), (130, 70), (120, 86)], 8)), fill=FND)                              # dorsal
    d.polygon(sc(spline([(84, 146), (100, 166), (124, 160), (120, 146)], 8)), fill=FND)
    body = spline([(36, 118), (60, 92), (110, 80), (160, 86), (190, 104), (196, 122), (180, 140), (130, 152), (70, 146), (36, 122)], 10)
    d.polygon(sc(body), fill=FN)
    mottle(im, body, rnd, 80, [(56, 66, 110, 180), (30, 36, 62, 180)], 3, 7, 1.6)
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(50, 116), (110, 108), (170, 104)], 8)), fill=(110, 130, 180, 255), width=max(1, int(1 * S)))
    d.polygon(sc(spline([(120, 118), (104, 136), (114, 142), (132, 126)], 8)), fill=(70, 84, 130, 255))
    shade(im, mask_of(blob(120, 90, 50, 8)), (120, 140, 200, 200), 5)
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    eye(od, 172, 100, 7, iris=(20, 24, 40, 255))
    lamp(out, 170, 116, 9, 5)
    od = ImageDraw.Draw(out)
    od.line(sc(spline([(196, 118), (188, 124), (180, 124)], 6)), fill=OL, width=int(1.6 * S))
    return out


def flash_top():
    rnd = random.Random(4906)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    d.polygon(sc(spline([(cx, 180), (cx - 22, 214), (cx - 16, 218), (cx, 196), (cx + 16, 218), (cx + 22, 214), (cx, 180)], 8)), fill=FND)
    for s in (-1, 1): d.polygon(sc(spline([(cx + s * 22, 96), (cx + s * 48, 110), (cx + s * 44, 120), (cx + s * 20, 112)], 8)), fill=(70, 84, 130, 255))
    body = spline([(cx, 30), (cx + 24, 50), (cx + 26, 100), (cx + 16, 160), (cx, 190), (cx - 16, 160), (cx - 26, 100), (cx - 24, 50), (cx, 30)], 10)
    d.polygon(sc(body), fill=FN)
    mottle(im, body, rnd, 80, [(56, 66, 110, 180), (30, 36, 62, 180)], 3, 7, 1.6)
    out = outlined(im, 1.2)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): eye(od, cx + s * 18, 54, 5, iris=(20, 24, 40, 255))
    for s in (-1, 1): lamp(out, cx + s * 22, 70, 5, 8)
    return out


WS, WSD, WSL = (236, 232, 220, 255), (170, 164, 150, 255), (252, 250, 244, 255)


def wentle_side():
    im = new(); d = ImageDraw.Draw(im)
    d.polygon(sc(spline([(64, 188), (110, 182), (156, 188), (134, 198), (86, 198)], 8)), fill=(230, 200, 180, 255))
    for s in (-1, 1): feeler(d, [(110 + s * 8, 182), (110 + s * 28, 172), (110 + s * 38, 174)], (230, 200, 180, 255), 1.6)
    # the shell: one tall cone, then the whorls laid on it in bands, ribbed across, with the sutures between
    top_y, bot_y = 16.0, 182.0
    def half(y):
        t = (y - top_y) / (bot_y - top_y)
        return 4 + 46 * (t ** 0.9)
    n = 8
    ys = [top_y + (bot_y - top_y) * (k / float(n)) ** 1.15 for k in range(n + 1)]
    def bulge(y):
        for k in range(n):
            if ys[k] <= y <= ys[k + 1]:
                f = (y - ys[k]) / max(0.01, ys[k + 1] - ys[k])
                return half(y) * (0.88 + 0.16 * math.sin(math.pi * f))
        return half(y)
    left = [(112 - bulge(y), y) for y in [top_y + i * 1.0 for i in range(int(bot_y - top_y) + 1)]]
    right = [(112 + bulge(y), y) for y in [bot_y - i * 1.0 for i in range(int(bot_y - top_y) + 1)]]
    cone = left + [(112 - half(bot_y) * 0.8, bot_y + 8), (112 + half(bot_y) * 0.8, bot_y + 8)] + right
    d.polygon(sc(cone), fill=WS)
    cm = mask_of(cone)
    lay = new(); ld = ImageDraw.Draw(lay)
    for k in range(n):
        y0, y1 = ys[k], ys[k + 1]
        w = half((y0 + y1) / 2)
        m = max(4, int(w / 3.2))
        for j in range(-m, m + 1):
            x = 112 + j * w / (m + 0.5)
            ld.line(sc([(x - 1.0, y0 + 1), (x + 1.6, y1 - 1)]), fill=WSL, width=max(1, int(2.0 * S)))
            ld.line(sc([(x + 1.6, y0 + 1), (x + 3.6, y1 - 1)]), fill=WSD, width=max(1, int(0.8 * S)))
        # the suture: a dark line where the whorl below meets this one, curved like the shell's turning
        sw = half(y1)
        ld.line(sc(spline([(112 - sw, y1 - 2), (112, y1 + 2.5), (112 + sw, y1 - 2)], 10)), fill=(120, 114, 102, 255), width=max(1, int(1.6 * S)))
    lay.putalpha(ImageChops.multiply(lay.split()[3], cm))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(98, 166), (126, 190)]), fill=(214, 194, 170, 255))                  # the round mouth
    d.ellipse(sc([(103, 170), (121, 186)]), fill=(150, 120, 100, 255))
    shade(im, mask_of([(112 - half(y) * 0.6, y) for y in range(20, 180, 6)] + [(112 - half(y) * 0.25, y) for y in range(176, 18, -6)]), (255, 255, 255, 255), 4)
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    for s in (-1, 1): od.ellipse(sc([(110 + s * 32 - 1.4, 176), (110 + s * 32 + 1.4, 179)]), fill=(30, 20, 20, 255))
    return out


def wentle_top():
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    d.polygon(sc(blob(cx, cy + 50, 30, 16)), fill=(230, 200, 180, 255))
    d.ellipse(sc([(cx - 70, cy - 70), (cx + 70, cy + 70)]), fill=WS)
    # the spiral seen down the spire, with ribs across it
    pts = []
    for k in range(240):
        t = k / 240.0 * 6.283 * 3.2
        r = 68 * math.exp(-t / 7.5)
        pts.append((cx + math.cos(t) * r, cy + math.sin(t) * r))
    d.line(sc(pts), fill=WSD, width=max(1, int(1.8 * S)))
    for k in range(0, 240, 5):
        t = k / 240.0 * 6.283 * 3.2
        r0, r1 = 68 * math.exp(-t / 7.5), 68 * math.exp(-(t + 6.283) / 7.5)
        d.line(sc([(cx + math.cos(t) * r0, cy + math.sin(t) * r0), (cx + math.cos(t) * r1, cy + math.sin(t) * r1)]), fill=WSL, width=max(1, int(1.6 * S)))
    out = outlined(im, 1.1)
    od = ImageDraw.Draw(out)
    od.ellipse(sc([(cx - 3, cy - 3), (cx + 3, cy + 3)]), fill=WSD)
    return out


save_all('Fish_Pit_Midshipman', midship_side(), midship_top())
save_all('Fish_Pit_SeaMouse', mouse_side(), mouse_top())
# save_all('Fish_Pit_FlashlightFish', flash_side(), flash_top())   # redrawn in art_redraw595.py
save_all('Fish_Pit_Wentletrap', wentle_side(), wentle_top())
print('ok')
