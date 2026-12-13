# Redraw: two more of the plainest creatures of the pit.
#   Fish_Pit_MoonHare        the hollow moon's moon hare: was a grey lump with two sticks. Now a proper sea hare: a soft
#                            high-backed slug the grey of moondust, mottled darker and speckled pale, its two flaps folded
#                            up over its back with ruffled edges, two tall rolled feelers like a hare's ears, two soft
#                            lips in front and a broad foot
#   Fish_Pit_HorseshoeSnail  the smithy's horseshoe gecko: was a little stick. Now a rust-red gecko curled into a horseshoe,
#                            the open end up, darker bands and orange flecks on it, toes splayed with round pads, and great
#                            golden eyes slit with black
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_harehorseshoe.py "<mod>/Textures/OpenSeas"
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


# ---------------------------------------------------------------- the moon hare
MH, MHD, MHL = (176, 176, 170, 255), (118, 118, 116, 255), (222, 222, 214, 255)


def ruffle(pts, amp, k):
    out = []
    for i, (x, y) in enumerate(pts):
        out.append((x, y + amp * math.sin(i * k)))
    return out


def hare_side():
    rnd = random.Random(4270)
    im = new(); d = ImageDraw.Draw(im)
    # the foot, broad and flat under it
    d.polygon(sc(spline([(14, 140), (40, 150), (120, 154), (184, 146), (196, 138), (150, 136), (60, 136), (14, 140)], 8)), fill=MHD)
    top = spline([(14, 140), (26, 112), (60, 84), (104, 76), (146, 88), (172, 106), (190, 116), (200, 128)], 12)
    bot = spline([(14, 140), (60, 144), (120, 146), (170, 140), (200, 128)], 12)
    body = poly(top, bot)
    d.polygon(sc(body), fill=MH)
    mottle(im, body, rnd, 46, [MHD[:3] + (130,), (150, 148, 140, 120)], 2, 6, 1.4)
    d = ImageDraw.Draw(im)
    m = mask_of(body)
    for _ in range(90):
        x, y = rnd.uniform(16, 198), rnd.uniform(76, 146)
        if m.getpixel((int(x * S), int(y * S))): r = rnd.uniform(0.5, 1.2); d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(240, 240, 232, 220))
    # the near flap folded up over the back, its ruffled edge
    flap = spline([(36, 128), (44, 98), (80, 78), (124, 76), (150, 92), (156, 112), (120, 120), (70, 124), (36, 128)], 10)
    d.polygon(sc(flap), fill=(160, 160, 154, 255))
    edge = ruffle(spline([(44, 98), (80, 78), (124, 76), (150, 92)], 12), 1.8, 1.3)
    d.line(sc(edge), fill=MHL, width=int(2.2 * S), joint='curve')
    d.line(sc(spline([(60, 120), (100, 92), (140, 98)], 8)), fill=MHD[:3] + (160,), width=max(1, int(0.9 * S)), joint='curve')
    shade(im, mask_of(poly([(x, y - 10) for x, y in bot], bot)), MHD[:3] + (150,), 3.0)
    d = ImageDraw.Draw(im)
    # the head: two tall rolled ears, two soft lips, a small dark eye between
    for ex, lean in ((176, -4), (186, 4)):
        ear = spline([(ex, 106), (ex + lean * 0.5, 84), (ex + lean, 62)], 8)
        t, b = tubei(ear, [9, 7, 5])
        d.polygon(sc(poly(t, b)), fill=MH)
        d.line(sc(spline([(ex + 1, 102), (ex + lean * 0.5 + 1, 82), (ex + lean + 0.5, 64)], 6)), fill=MHD, width=max(1, int(1.0 * S)), joint='curve')   # the roll
    for ly in (126, 134):
        d.polygon(sc(blob(204, ly, 9, 4)), fill=MH)
    eye(d, 192, 112, 1.8, iris=(20, 20, 24, 255))
    return outlined(im)


def hare_top():
    rnd = random.Random(4271)
    im = new(); d = ImageDraw.Draw(im)
    foot = blob(112, 122, 50, 92)
    d.polygon(sc(foot), fill=MHD)
    body = blob(112, 124, 44, 84)
    d.polygon(sc(body), fill=MH)
    mottle(im, body, rnd, 50, [MHD[:3] + (130,), (150, 148, 140, 120)], 2, 6, 1.4)
    d = ImageDraw.Draw(im)
    for s in (-1, 1):                                                           # the two flaps folded up, edges meeting
        flap = spline([(112 + s * 40, 120), (112 + s * 34, 70), (112 + s * 4, 60), (112 + s * 3, 120), (112 + s * 4, 180), (112 + s * 30, 176), (112 + s * 40, 120)], 10)
        d.polygon(sc(flap), fill=(160, 160, 154, 255))
        edge = [(112 + s * (4 + 1.8 * math.sin(i * 1.2)), 62 + i * 3.8) for i in range(31)]
        d.line(sc(edge), fill=MHL, width=int(2.2 * S), joint='curve')
    m = mask_of(body)
    for _ in range(90):
        x, y = rnd.uniform(70, 154), rnd.uniform(42, 206)
        if m.getpixel((int(x * S), int(y * S))): r = rnd.uniform(0.5, 1.2); d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(240, 240, 232, 220))
    for s in (-1, 1):
        t, b = tubei(spline([(112 + s * 10, 46), (112 + s * 14, 28), (112 + s * 18, 10)], 8), [9, 7, 5])
        d.polygon(sc(poly(t, b)), fill=MH)
        d.polygon(sc(blob(112 + s * 16, 44, 7, 5)), fill=MH)                    # the lips
        eye(d, 112 + s * 9, 54, 1.8, iris=(20, 20, 24, 255))
    return outlined(im)


# ---------------------------------------------------------------- the horseshoe gecko
GK, GKD, GKL, FLK = (168, 74, 40, 255), (104, 40, 22, 255), (206, 120, 72, 255), (240, 150, 60, 255)


def gecko():
    rnd = random.Random(4272)
    im = new(); d = ImageDraw.Draw(im)
    # the spine: from the head at the top of one arm of the U, down round the bend, up the other arm to the tail tip
    cx, cy, R = 112, 104, 52
    spine = []
    for k in range(80):
        t = k / 79.0
        if t < 0.18:                                                            # head and neck, going down the left arm
            spine.append((cx - R, 40 + t / 0.18 * 64))
        elif t < 0.62:                                                          # round the bend
            u = (t - 0.18) / 0.44; a = math.pi - u * math.pi
            spine.append((cx + R * math.cos(a), cy + R * math.sin(a) * 1.05))
        else:                                                                   # up the right arm, tapering, the tip curled out
            u = (t - 0.62) / 0.38
            spine.append((cx + R + 10 * u * u, cy - u * 76))
    ws = [12 + 6 * math.sin(math.pi * min(1, k / 18.0)) if k < 18 else max(2.0, 22 - (k - 18) * 0.34) for k in range(80)]
    ws[0] = 10
    # the legs first, under the body: toes splayed with round pads, pointing outward
    for k, side in ((14, -1), (52, 1)):
        x, y = spine[k]
        for s in (-1, 1):
            if (k == 22 and s == 1) or (k == 44 and s == -1): pass
            # the outward direction is away from the centre of the U
            dx, dy = x - cx, y - (cy - 10)
            L = math.hypot(dx, dy) or 1; dx, dy = dx / L, dy / L
            px, py = -dy * s * 8, dx * s * 8
            kx, ky = x + dx * 16 + px, y + dy * 16 + py
            d.line(sc([(x + px * 0.6, y + py * 0.6), (kx, ky)]), fill=GK, width=int(5 * S))
            for f in range(5):
                a = math.atan2(dy, dx) + (f - 2) * 0.42
                tx, ty = kx + math.cos(a) * 5.5, ky + math.sin(a) * 5.5
                d.line(sc([(kx, ky), (tx, ty)]), fill=GK, width=int(1.6 * S))
                d.ellipse(sc([(tx - 1.4, ty - 1.4), (tx + 1.4, ty + 1.4)]), fill=GKL)
    t_, b_ = tube(spine, ws)
    body = poly(t_, b_)
    d.polygon(sc(body), fill=GK)
    m = new(); md = ImageDraw.Draw(m)
    for k in range(16, 78, 6):                                                  # the darker bands across it
        x0, y0 = t_[k]; x1, y1 = b_[k]
        md.line(sc([(x0, y0), (x1, y1)]), fill=GKD, width=int(3.2 * S))
    m = m.filter(ImageFilter.GaussianBlur(0.6 * S)); m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body))); im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    mk = mask_of(body)
    for _ in range(70):
        x, y = rnd.uniform(40, 180), rnd.uniform(30, 170)
        if mk.getpixel((int(x * S), int(y * S))): r = rnd.uniform(0.6, 1.3); d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=FLK)
    # the head: broad and flat at the top of the left arm, the great golden eyes
    hx, hy = spine[0]
    head = blob(hx, hy - 2, 15, 16)
    d.polygon(sc(head), fill=GK)
    for s in (-1, 1):
        ex, ey = hx + s * 11, hy + 1
        d.ellipse(sc([(ex - 5.6, ey - 5.6), (ex + 5.6, ey + 5.6)]), fill=OL)
        d.ellipse(sc([(ex - 4.6, ey - 4.6), (ex + 4.6, ey + 4.6)]), fill=(236, 190, 50, 255))
        d.line(sc([(ex, ey - 3.6), (ex, ey + 3.6)]), fill=(20, 14, 10, 255), width=int(1.2 * S))
        d.ellipse(sc([(ex - 2.6, ey - 3.2), (ex - 1.0, ey - 1.6)]), fill=(255, 250, 220, 230))
    return outlined(im)


e = hare_side(); save_all('Fish_Pit_MoonHare', e, hare_top())
g = gecko(); save_all('Fish_Pit_HorseshoeSnail', rot90(rot90(rot90(g))), g)
print('ok')
