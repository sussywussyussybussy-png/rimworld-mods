# The Listener (PitListener.cs), the hollow moon's leviathan: a blind wyrm that hunts by sound.
#   Fish_Pit_Listener      a wyrm as long as a barge, moon-pale and soft as a caecilian, ringed like an earthworm and pitted
#                          down its length like the craters; a blunt eyeless head with a round mouth ringed with small
#                          teeth under the front of it, and two great fans of ears held up off the head, thin, translucent
#                          and veined pink
#   Cesspit/PitListenerEar.png   its trophy: one ear stretched on a frame of driftwood like a sail, the light through it
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_listener.py "<mod>/Textures/OpenSeas"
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






PALE, PALED, PALEL = (214, 208, 198, 255), (158, 150, 142, 255), (238, 234, 226, 255)
EARC, EARV = (236, 178, 186, 210), (176, 84, 104, 255)
MOUTH = (96, 40, 52, 255)


def pits(im, body, rnd, n, ymin, ymax, xmin, xmax):
    lay = new(); d = ImageDraw.Draw(lay)
    for _ in range(n):
        x, y, r = rnd.uniform(xmin, xmax), rnd.uniform(ymin, ymax), rnd.uniform(2.0, 4.2)
        d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=(132, 124, 118, 255))
        d.ellipse(sc([(x - r * 0.6, y - r * 0.4), (x + r * 0.7, y + r * 0.55)]), fill=(176, 168, 160, 255))
        d.arc(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), 200, 340, fill=PALEL, width=int(0.8 * S))
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask_of(body)))
    im.alpha_composite(lay)


def rings(im, top, bot, body, every=3):
    lay = new(); d = ImageDraw.Draw(lay)
    for i in range(2, min(len(top), len(bot)) - 1, every):
        d.line(sc([top[i], bot[len(bot) - 1 - i] if False else bot[i]]), fill=(150, 142, 134, 200), width=int(0.9 * S))
    lay.putalpha(ImageChops.multiply(lay.split()[3], mask_of(body)))
    im.alpha_composite(lay)


def ear(im, base, tip_pts, rnd):
    # a fan of an ear: thin, translucent, pink, the edge scalloped between the ribs, veined from the root out
    edge = spline(tip_pts, 10)
    n = len(edge)
    scal = []
    for k, (x, y) in enumerate(edge):
        dx, dy = x - base[0], y - base[1]; L = math.hypot(dx, dy) or 1
        dip = 2.2 * abs(math.sin(k / 10 * math.pi))                         # a scallop between each pair of ribs
        scal.append((x - dx / L * dip, y - dy / L * dip))
    fan = [base] + scal
    lay = new(); d = ImageDraw.Draw(lay)
    d.polygon(sc(fan), fill=EARC)
    inner = [(base[0] + (x - base[0]) * 0.55, base[1] + (y - base[1]) * 0.55) for x, y in scal]
    d.polygon(sc([base] + inner), fill=(244, 200, 208, 220))                # paler, thinner towards the middle
    for k in range(0, n, 5):
        p = edge[k]
        mid = ((base[0] * 0.55 + p[0] * 0.45) + rnd.uniform(-2, 2), (base[1] * 0.55 + p[1] * 0.45) + rnd.uniform(-2, 2))
        d.line(sc(spline([base, mid, p], 8)), fill=EARV, width=int((1.3 if k % 10 == 0 else 0.7) * S))
        if k % 10 == 0:
            q = ((mid[0] + p[0]) / 2, (mid[1] + p[1]) / 2)
            for sgn in (1, -1):
                a = math.atan2(p[1] - mid[1], p[0] - mid[0]) + sgn * 0.5
                d.line(sc([q, (q[0] + math.cos(a) * 7, q[1] + math.sin(a) * 7)]), fill=EARV, width=int(0.6 * S))
    d.line(sc(scal), fill=(196, 110, 128, 255), width=int(1.6 * S))          # the darker rim
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.line(sc(fan + [base]), fill=OL, width=int(1.0 * S))


def listener_side():
    rnd = random.Random(901)
    im = new()
    spine = spline([(34, 118), (70, 110), (110, 124), (150, 132), (184, 122), (214, 112)], 10)
    top, bot = tubei(spine, [40, 42, 38, 30, 18, 8])
    body = top + bot[::-1]
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=PALE)
    shade(im, mask_of(body), PALED[:3] + (150,), 6) if False else None
    belly = [(x, y + 9) for x, y in spine]
    rings(im, top, bot, body, 3)
    pits(im, body, rnd, 46, 96, 140, 40, 200)
    shade(im, mask_of(blob(110, 106, 80, 6)), PALEL[:3] + (160,), 5)
    shade(im, mask_of(blob(120, 144, 90, 6)), (120, 112, 104, 170), 5)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    # the blunt head, and the round mouth under the front of it
    head = blob(30, 120, 24, 21)
    d.polygon(sc(head), fill=PALE, outline=OL)
    shade(im, mask_of(head), PALEL[:3] + (140,), 4)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(8, 120), (24, 140)]), fill=MOUTH, outline=OL, width=int(1.2 * S))
    for k in range(9):
        a = k * math.pi * 2 / 9
        x, y = 16 + math.cos(a) * 5.5, 130 + math.sin(a) * 7
        d.polygon(sc([(x, y), (16 + math.cos(a) * 3, 130 + math.sin(a) * 4.2), (x + math.cos(a + 1.6) * 1.5, y + math.sin(a + 1.6) * 1.5)]), fill=PALEL)
    # the ears: two great fans held up off the head, the far one darker behind
    ear(im, (40, 106), [(46, 96), (70, 84), (88, 56), (82, 24), (60, 10), (40, 18), (30, 46), (32, 80)], rnd)
    im2 = new(); ear(im2, (32, 106), [(26, 96), (12, 74), (8, 44), (20, 20), (40, 14), (54, 34), (52, 68), (42, 96)], rnd)
    im2 = ImageChops.multiply(im2, Image.new('RGBA', im2.size, (200, 190, 196, 255)))
    out = new(); out.alpha_composite(im2); out.alpha_composite(im)
    return outlined(out, 1.3)


def listener_top():
    rnd = random.Random(902)
    im = new()
    spine = spline([(112, 30), (104, 70), (118, 112), (108, 154), (116, 186), (112, 212)], 10)
    top, bot = tubei(spine, [38, 40, 36, 28, 16, 7])
    body = top + bot[::-1]
    for s in (1, -1):
        ear(im, (112 + s * 8, 32), [(112 + s * 14, 46), (112 + s * 40, 54), (112 + s * 66, 46), (112 + s * 80, 26), (112 + s * 72, 6), (112 + s * 46, 0), (112 + s * 22, 8), (112 + s * 12, 22)], rnd)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=PALE)
    rings(im, top, bot, body, 3)
    pits(im, body, rnd, 44, 40, 200, 88, 136)
    shade(im, mask_of(blob(104, 110, 6, 80)), PALEL[:3] + (150,), 5)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), outline=OL, width=int(1.2 * S))
    head = blob(112, 26, 18, 16)
    d.polygon(sc(head), fill=PALE, outline=OL)
    shade(im, mask_of(head), PALEL[:3] + (140,), 4)
    return outlined(im, 1.3)


def ear_trophy():
    rnd = random.Random(903)
    im = new(); d = ImageDraw.Draw(im)
    WOOD, WOODD = (120, 104, 84, 255), (80, 68, 54, 255)
    # a frame of driftwood, the ear stretched on it like a sail, the light coming through
    d.polygon(sc([(46, 186), (178, 186), (186, 202), (38, 202)]), fill=WOODD, outline=OL)
    for x0, x1 in ((70, 64), (154, 160)):
        d.line(sc([(x0, 188), (x1, 40)]), fill=OL, width=int(5 * S)); d.line(sc([(x0, 188), (x1, 40)]), fill=WOOD, width=int(3 * S))
    ear(im, (112, 178), [(80, 166), (62, 130), (58, 88), (72, 50), (100, 28), (132, 30), (156, 54), (166, 92), (160, 132), (144, 166)], rnd)
    glow = Image.new('RGBA', im.size, (255, 220, 226, 0)); gd = ImageDraw.Draw(glow)
    gd.ellipse(sc([(90, 60), (140, 120)]), fill=(255, 236, 240, 110))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(10 * S)))
    d = ImageDraw.Draw(im)
    for y in (60, 140):                                # the lashings
        for x in (64, 160):
            d.line(sc([(x - 6, y), (x + 6, y + 4)]), fill=OL, width=int(2.4 * S)); d.line(sc([(x - 6, y), (x + 6, y + 4)]), fill=(196, 180, 140, 255), width=int(1.2 * S))
    out = outlined(im, 1.4)
    bb = out.getbbox(); x0, y0, x1, y1 = bb
    side = max(x1 - x0, y1 - y0) + 8 * S
    sq = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    sq.alpha_composite(out.crop(bb), ((side - (x1 - x0)) // 2, (side - (y1 - y0)) // 2))
    sq.resize((128, 128), Image.LANCZOS).save(os.path.join(sys.argv[1], 'Cesspit', 'PitListenerEar.png'))


save_all('Fish_Pit_Listener', listener_side(), listener_top(), flip=True)
ear_trophy()
print('ok')
