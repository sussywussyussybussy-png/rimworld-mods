# Redraw: the vat whale (Fish_Pit_VatWhale) and the signal ray (Fish_Pit_SignalRay). The vat whale, a glyptodont, was a
# plain dome with dots on it on cartwheel legs; the signal ray, a flying gurnard, a grey stick with red dots.
#   Fish_Pit_VatWhale    a glyptodont of the drowned brewery: a great dome of a shell made of rosette scutes, each a raised
#                        middle ringed with small ones, a scalloped rim, a little armoured cap on its blunt head, stout
#                        legs, and a ringed tail ending in a spiked club
#   Fish_Pit_SignalRay   a flying gurnard of the drowned railway station: a grey body spotted red like a signal at danger,
#                        the free first spine up like a semaphore arm, a bony box of a head with walking feelers under it,
#                        and the huge pectoral fans spread wide, ribbed and spotted electric blue with a blue edge
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_glyptodongurnard.py "<mod>/Textures/OpenSeas"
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






# ---------------------------------------------------------------- the vat whale: a glyptodont (the drowned brewery)
GS, GSD, GSL, GSR = (132, 100, 64, 255), (80, 58, 36, 255), (180, 146, 100, 255), (104, 76, 46, 255)
SKIN, SKIND = (96, 84, 72, 255), (60, 52, 44, 255)


def rosette(d, x, y, r, rnd):
    # one scute of the shell: a rounded hexagon with a ring of small ones round a raised middle
    pts = [(x + math.cos(a) * r, y + math.sin(a) * r * 0.86) for a in [k * math.pi / 3 + 0.5 for k in range(6)]]
    d.polygon(sc(pts), fill=GSR, outline=GSD)
    d.ellipse(sc([(x - r * 0.45, y - r * 0.4), (x + r * 0.45, y + r * 0.4)]), fill=GSL, outline=GSD)
    for k in range(6):
        a = k * math.pi / 3
        px, py = x + math.cos(a) * r * 0.72, y + math.sin(a) * r * 0.62
        d.ellipse(sc([(px - r * 0.16, py - r * 0.14), (px + r * 0.16, py + r * 0.14)]), fill=GS, outline=GSD)


def vat_side():
    rnd = random.Random(121)
    im = new(); d = ImageDraw.Draw(im)
    # the tail: armoured rings, then the spiked club
    for k in range(5):
        x = 170 + k * 8; w = 16 - k * 1.6
        d.ellipse(sc([(x - 6, 130 - w), (x + 6, 130 + w * 0.6)]), fill=GS, outline=OL, width=int(1 * S))
    d.ellipse(sc([(206, 112), (224, 134)]), fill=GS, outline=OL, width=int(1.1 * S))
    for a in (200, 240, 280, 320, 0, 40):
        x, y = 215 + math.cos(math.radians(a)) * 11, 123 + math.sin(math.radians(a)) * 11
        x2, y2 = 215 + math.cos(math.radians(a)) * 18, 123 + math.sin(math.radians(a)) * 18
        d.polygon(sc([(x - 2, y), (x2, y2), (x + 2, y)]), fill=(220, 206, 176, 255), outline=OL)
    # the stout legs
    for x in (62, 150):
        d.polygon(sc(smooth([(x - 14, 140), (x + 14, 140), (x + 13, 180), (x - 13, 180)], 4)), fill=SKIN, outline=OL)
        for k in range(3): d.ellipse(sc([(x - 12 + k * 8, 176), (x - 6 + k * 8, 184)]), fill=(200, 186, 160, 255), outline=OL)
    # the dome of the shell
    dome = smooth([(30, 142), (36, 100), (66, 62), (110, 48), (156, 60), (184, 96), (190, 142)], 10)
    d.polygon(sc(dome), fill=GS)
    shell = new(); sd = ImageDraw.Draw(shell)
    for j in range(8):
        for k in range(14):
            x = 32 + k * 12 + (j % 2) * 6; y = 56 + j * 11
            rosette(sd, x, y, 6.2, rnd)
    shell.putalpha(ImageChops.multiply(shell.split()[3], mask_of(dome)))
    im.alpha_composite(shell)
    shade(im, mask_of(blob(100, 60, 60, 12)), (255, 236, 200, 90), 8)
    shade(im, mask_of(blob(110, 136, 80, 8)), GSD[:3] + (200,), 6)
    d = ImageDraw.Draw(im)
    # the skirt of the shell, a scalloped rim
    for k in range(16):
        x = 34 + k * 10
        d.ellipse(sc([(x - 6, 136), (x + 6, 148)]), fill=GSL, outline=OL, width=int(0.9 * S))
    d.polygon(sc(dome), outline=OL, width=int(1.3 * S))
    # the head under its own little cap of armour, a blunt deep snout
    head = smooth([(32, 120), (20, 110), (8, 116), (6, 134), (16, 146), (34, 144)], 6)
    d.polygon(sc(head), fill=SKIN, outline=OL)
    d.polygon(sc(smooth([(30, 114), (18, 106), (8, 112), (14, 120), (30, 122)], 4)), fill=GS, outline=OL)
    for k in range(3): rosette(d, 14 + k * 6, 113, 2.6, rnd)
    eye(d, 20, 126, 2.8, iris=(30, 20, 10, 255))
    d.line(sc([(6, 138), (16, 140)]), fill=OL, width=int(1 * S))
    return outlined(im, 1.3)


def vat_top():
    rnd = random.Random(122)
    im = new(); d = ImageDraw.Draw(im)
    for k in range(5):
        y = 176 + k * 7; w = 16 - k * 2
        d.ellipse(sc([(112 - w, y - 5), (112 + w, y + 5)]), fill=GS, outline=OL)
    d.ellipse(sc([(102, 208), (122, 224)]), fill=GS, outline=OL)
    for s in (1, -1):
        for y in (60, 160):
            d.ellipse(sc([(112 + s * 64 - 10, y - 10), (112 + s * 64 + 10, y + 10)]), fill=SKIN, outline=OL)
    dome = smooth([(112, 28), (164, 44), (184, 104), (168, 168), (112, 184), (56, 168), (40, 104), (60, 44)], 10)
    d.polygon(sc(dome), fill=GS)
    shell = new(); sd = ImageDraw.Draw(shell)
    for j in range(15):
        for k in range(13):
            rosette(sd, 40 + k * 12 + (j % 2) * 6, 30 + j * 11, 6.2, rnd)
    shell.putalpha(ImageChops.multiply(shell.split()[3], mask_of(dome)))
    im.alpha_composite(shell)
    shade(im, mask_of(blob(100, 90, 40, 40)), (255, 236, 200, 80), 14)
    d = ImageDraw.Draw(im)
    d.polygon(sc(dome), outline=OL, width=int(1.3 * S))
    d.polygon(sc(smooth([(96, 30), (112, 6), (128, 30)], 4)), fill=SKIN, outline=OL)
    d.polygon(sc(smooth([(100, 26), (112, 12), (124, 26)], 4)), fill=GS, outline=OL)
    for s in (1, -1): eye(d, 112 + s * 9, 22, 2.4, iris=(30, 20, 10, 255))
    return outlined(im, 1.3)


# ---------------------------------------------------------------- the signal ray: a flying gurnard (the drowned station)
FG, FGD, FGB = (92, 96, 104, 255), (54, 58, 66, 255), (210, 200, 190, 255)
SIG, SIGB = (220, 40, 40, 255), (70, 170, 240)


def gurnard_wing(im, base, tip_pts, rnd):
    d = ImageDraw.Draw(im)
    fan = [base] + tip_pts
    d.polygon(sc(fan), fill=(70, 74, 86, 235))
    # rays out across the fan, and the electric-blue spots and edge
    for p in tip_pts[::2]:
        d.line(sc([base, p]), fill=(40, 44, 54, 220), width=int(0.8 * S))
    m = new(); md = ImageDraw.Draw(m)
    for _ in range(40):
        t = rnd.uniform(0.3, 0.95); p = rnd.choice(tip_pts)
        x, y = base[0] + (p[0] - base[0]) * t, base[1] + (p[1] - base[1]) * t
        r = rnd.uniform(0.9, 2)
        md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SIGB + (230,))
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(fan)))
    im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    d.line(sc(tip_pts), fill=SIGB + (255,), width=int(1.6 * S))
    d.polygon(sc(fan), outline=OL, width=int(1 * S))


def gurnard_side():
    rnd = random.Random(123)
    im = new(); d = ImageDraw.Draw(im)
    # the huge pectoral fan, spread like a signal arm
    gurnard_wing(im, (74, 112), [(96, 120), (130, 140), (160, 166), (176, 190), (150, 200), (116, 196), (92, 176), (76, 146)], rnd)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(176, 104), (208, 88), (202, 108), (208, 126), (176, 114)]), fill=FGD, outline=OL)
    d.polygon(sc(smooth([(60, 86), (64, 54), (72, 52), (78, 88)], 4)), fill=FGD, outline=OL)       # the free first spine, up like a semaphore arm
    spine = spline([(20, 104), (60, 102), (120, 104), (178, 108)], 10)
    top, bot = tubei(spine, [30, 34, 26, 10])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=FG)
    shade(im, mask_of(blob(110, 118, 70, 6)), FGB[:3] + (200,), 5)
    m = new(); md = ImageDraw.Draw(m)
    for _ in range(26):
        x, y = rnd.uniform(40, 170), rnd.uniform(90, 112)
        r = rnd.uniform(1.2, 2.6)
        md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=SIG)
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body)))
    im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    # the bony box of a head, the little walking feelers under it
    d.polygon(sc([(14, 104), (24, 88), (52, 86), (56, 116), (20, 118)]), fill=(110, 114, 124, 255), outline=OL)
    for k in range(3):
        d.line(sc([(40 + k * 6, 118), (36 + k * 7, 132)]), fill=OL, width=int(1.6 * S))
        d.line(sc([(40 + k * 6, 118), (36 + k * 7, 132)]), fill=(190, 150, 140, 255), width=int(0.8 * S))
    eye(d, 36, 96, 5.5, iris=(20, 20, 24, 255))
    return outlined(im, 1.3)


def gurnard_top():
    rnd = random.Random(124)
    im = new(); d = ImageDraw.Draw(im)
    for s in (1, -1):
        gurnard_wing(im, (112 + s * 10, 70), [(112 + s * 30, 66), (112 + s * 70, 80), (112 + s * 96, 110), (112 + s * 100, 140), (112 + s * 80, 164), (112 + s * 46, 160), (112 + s * 20, 130)], rnd)
    d = ImageDraw.Draw(im)
    d.polygon(sc([(112, 178), (94, 210), (112, 200), (130, 210)]), fill=FGD, outline=OL)
    spine = spline([(112, 20), (112, 70), (112, 130), (112, 180)], 10)
    top, bot = tubei(spine, [22, 26, 16, 6])
    body = top + bot[::-1]
    d.polygon(sc(body), fill=FG)
    m = new(); md = ImageDraw.Draw(m)
    for _ in range(20):
        x, y = rnd.uniform(96, 128), rnd.uniform(40, 170)
        md.ellipse(sc([(x - 1.8, y - 1.8), (x + 1.8, y + 1.8)]), fill=SIG)
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body)))
    im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.1 * S))
    d.polygon(sc([(98, 22), (112, 12), (126, 22), (124, 46), (100, 46)]), fill=(110, 114, 124, 255), outline=OL)
    for s in (1, -1): eye(d, 112 + s * 8, 28, 3.6, iris=(20, 20, 24, 255))
    return outlined(im, 1.3)


save_all('Fish_Pit_VatWhale', vat_side(), vat_top(), flip=True)
save_all('Fish_Pit_SignalRay', gurnard_side(), gurnard_top(), flip=True)
print('ok')
