# Redraw (13 Dec): two more of the plainest creatures of the cesspit drawn again, properly.
#   Fish_Pit_RopeEel    the rope gordian worm: a long wiry worm, dark chestnut and glossy, tied in the knot its kind are
#                       named for, the two ends trailing out of it, one forked; the laid twist along it that makes it
#                       look like the wishing floor's bucket ropes; from above, both ways
#   Fish_Pit_HelmetEel  the helmet giant water bug: broad, flat and brass-brown, mottled, the shield over its shoulders,
#                       the wing covers crossed at the back, the beak, the big eyes, the hooked forelegs folded like a
#                       mantis's, the flat hind legs fringed with swimming hairs, the breathing tubes at its tail; from above
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_ropehelmet.py "<mod>/Textures/OpenSeas"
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


def strand(d, pts, w, col, hi, twist):
    # one piece of the worm: outline, body, a shine down one side, and the laid twist across it
    d.line(sc(pts), fill=OL, width=int((w + 2.2) * S), joint='curve')
    d.line(sc(pts), fill=col, width=int(w * S), joint='curve')
    for i in range(1, len(pts) - 1):
        x0, y0 = pts[i - 1]; x1, y1 = pts[i + 1]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        cx, cy = pts[i]
        if i % 2 == 0:
            d.line(sc([(cx - nx * w * 0.42 - math.cos(a) * w * 0.3, cy - ny * w * 0.42 - math.sin(a) * w * 0.3), (cx + nx * w * 0.42 + math.cos(a) * w * 0.3, cy + ny * w * 0.42 + math.sin(a) * w * 0.3)]), fill=twist, width=max(1, int(0.8 * S)))
        d.line(sc([(cx - nx * w * 0.22, cy - ny * w * 0.22), (pts[i + 1][0] - nx * w * 0.22, pts[i + 1][1] - ny * w * 0.22)]), fill=hi, width=max(1, int(1.0 * S)))


def ropeworm():
    rnd = random.Random(4501)
    im = new(); d = ImageDraw.Draw(im)
    COL, HI, TW = (96, 58, 36, 255), (176, 124, 84, 255), (58, 32, 20, 255)
    cx, cy, R = 112, 104, 22
    # a trefoil knot, opened at one place and its two ends led out
    knot = []
    t0 = 0.35
    for i in range(240):
        t = t0 + i / 240.0 * (2 * math.pi - 0.5)
        x = math.sin(t) + 2 * math.sin(2 * t); y = math.cos(t) - 2 * math.cos(2 * t)
        knot.append((cx + x * R, cy + y * R))
    sx, sy = knot[0]; ex, ey = knot[-1]
    head = spline([(sx + 50, sy + 70), (sx + 34, sy + 40), (sx + 10, sy + 14), (sx, sy)], 12)
    tail = spline([(ex, ey), (ex - 14, ey + 20), (ex - 46, ey + 40), (ex - 70, ey + 76)], 12)
    path = head[:-1] + knot + tail[1:]
    w = 7.2
    n = len(path)
    step = 14
    for i in range(0, n - 1, step):
        a = max(0, i - 1)
        strand(d, path[a:min(n, i + step + 1)], w, COL, HI, TW)
    # the head end, rounded and pale-tipped; the tail end forked
    hx, hy = path[0]
    d.ellipse(sc([(hx - w * 0.6, hy - w * 0.6), (hx + w * 0.6, hy + w * 0.6)]), fill=(150, 110, 80, 255), outline=OL)
    tx, ty = path[-1]; px, py = path[-4]
    a = math.atan2(ty - py, tx - px)
    for s in (-1, 1):
        b = a + s * 0.45
        feeler(d, [(tx, ty), (tx + math.cos(b) * 9, ty + math.sin(b) * 9)], COL, 3.6)
    return outlined(im, 0.6)


def waterbug():
    rnd = random.Random(4502)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    BR, BRD, BRL = (150, 112, 60, 255), (96, 68, 36, 255), (196, 160, 96, 255)
    # the hind legs: flat oars fringed with hair, out to the sides and back
    for s in (-1, 1):
        leg = [(cx + s * 26, 134), (cx + s * 58, 150), (cx + s * 84, 184)]
        d.line(sc(leg), fill=OL, width=int(9 * S), joint='curve')
        d.line(sc(leg), fill=BRD, width=int(6.4 * S), joint='curve')
        for k in range(14):
            t = 0.2 + k / 14.0 * 0.8
            x = leg[1][0] + (leg[2][0] - leg[1][0]) * t if t > 0.5 else leg[0][0] + (leg[1][0] - leg[0][0]) * t * 2
            y = leg[1][1] + (leg[2][1] - leg[1][1]) * t if t > 0.5 else leg[0][1] + (leg[1][1] - leg[0][1]) * t * 2
            d.line(sc([(x, y), (x + s * 2, y + 7)]), fill=(214, 190, 140, 220), width=max(1, int(0.6 * S)))
        mid = [(cx + s * 24, 104), (cx + s * 52, 108), (cx + s * 66, 132)]                     # the middle legs
        d.line(sc(mid), fill=OL, width=int(6 * S), joint='curve'); d.line(sc(mid), fill=BRD, width=int(3.8 * S), joint='curve')
        # the raptorial forelegs: thick, folded back on themselves, a hook at the end
        fem = [(cx + s * 16, 66), (cx + s * 40, 50), (cx + s * 50, 26)]
        tib = [(cx + s * 50, 26), (cx + s * 36, 16), (cx + s * 22, 22)]
        for seg, wd in ((fem, 9), (tib, 6)):
            d.line(sc(seg), fill=OL, width=int((wd + 2.6) * S), joint='curve'); d.line(sc(seg), fill=BR, width=int(wd * S), joint='curve')
        d.line(sc([(cx + s * 22, 22), (cx + s * 16, 28), (cx + s * 18, 34)]), fill=OL, width=int(2.4 * S), joint='curve')
    # the breathing tubes at the tail
    for s in (-1, 1): d.line(sc([(cx + s * 2, 196), (cx + s * 4, 214)]), fill=BRD, width=int(1.8 * S))
    body = spline([(cx, 56), (cx + 26, 70), (cx + 36, 110), (cx + 34, 160), (cx + 18, 194), (cx, 200), (cx - 18, 194), (cx - 34, 160), (cx - 36, 110), (cx - 26, 70), (cx, 56)], 8)
    d.polygon(sc(body), fill=BR)
    mottle(im, body, rnd, 70, [(110, 80, 44, 200), (190, 150, 90, 200)], 3, 8, 1.6)
    d = ImageDraw.Draw(im)
    # the pronotum shield, the scutellum triangle, the wing covers crossing at the back
    d.polygon(sc(spline([(cx - 30, 92), (cx - 24, 70), (cx, 62), (cx + 24, 70), (cx + 30, 92), (cx, 98), (cx - 30, 92)], 6)), fill=(160, 122, 68, 255), outline=OL)
    d.line(sc([(cx - 26, 82), (cx + 26, 82)]), fill=BRD, width=max(1, int(0.8 * S)))
    d.polygon(sc([(cx - 18, 96), (cx + 18, 96), (cx, 128)]), fill=(130, 96, 52, 255), outline=OL)
    d.line(sc(spline([(cx - 34, 116), (cx - 12, 150), (cx + 14, 194)], 6)), fill=OL, width=int(1.2 * S))
    d.line(sc(spline([(cx + 34, 116), (cx + 12, 150), (cx - 14, 194)], 6)), fill=OL, width=int(1.2 * S))
    for s in (-1, 1):
        for k in range(4): d.line(sc([(cx + s * (22 + k * 2), 130 + k * 12), (cx + s * (10 + k * 3), 156 + k * 10)]), fill=(120, 86, 46, 200), width=max(1, int(0.6 * S)))   # the veins
    # the head: a triangle, the beak, the eyes
    d.polygon(sc([(cx - 16, 66), (cx + 16, 66), (cx + 8, 44), (cx, 38), (cx - 8, 44)]), fill=BR, outline=OL)
    d.line(sc([(cx, 40), (cx, 28)]), fill=BRD, width=int(2.6 * S))
    out = outlined(im)
    od = ImageDraw.Draw(out)
    for s in (-1, 1):
        od.ellipse(sc([(cx + s * 13 - 5, 50), (cx + s * 13 + 5, 62)]), fill=(70, 50, 30, 255), outline=OL, width=max(1, int(0.9 * S)))
        od.ellipse(sc([(cx + s * 13 - 2.6, 52), (cx + s * 13 + 0.4, 55)]), fill=(230, 210, 170, 220))
    return out


k = ropeworm(); save_all('Fish_Pit_RopeEel', rot90(rot90(rot90(k))), k)
k = waterbug(); save_all('Fish_Pit_HelmetEel', rot90(rot90(rot90(k))), k)
print('ok')
