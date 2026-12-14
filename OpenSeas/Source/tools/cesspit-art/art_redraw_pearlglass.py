# Redraw: two more of the plainest creatures of the pit.
#   Fish_Pit_Pearlfish  the pearl beds' pearlfish: was a white thread with beads on. Now a proper carapid: deep at the
#                       silver head and tapering to a needle tail, glass-clear and pinkish so the spine and the silvery
#                       gut sac show through, a long low fin fringe above and below, a row of pearly spots along its
#                       flank, and a big eye
#   Fish_Pit_GlassEel   the glass garden's glass eels: was three grey lines. Now a little shoal of elvers, five of them,
#                       clear as glass so that only the black eyes, the thread of the spine, the pink spot of the heart
#                       and a faint sheen along the back show, each with its tail fin fringe
#   FishAnimal/<def>_{east,north,south}.png 224x224   Cesspit/Fish/<def>.png 128x128
#   python art_redraw_pearlglass.py "<mod>/Textures/OpenSeas"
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


def soft_glow(out, pts_r, col, blur, a=38):
    g = new(); gd = ImageDraw.Draw(g)
    for x, y, r in pts_r: gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col + (255,))
    g = g.filter(ImageFilter.GaussianBlur(blur * S))
    g.putalpha(g.split()[3].point(lambda v: min(a, v)))
    out.alpha_composite(g)


# ---------------------------------------------------------------- the pearlfish
def pearlfish():
    rnd = random.Random(4290)
    im = new(); d = ImageDraw.Draw(im)
    n = 110
    spine = [(6 + k * 1.9, 112 - math.sin(k * 0.05) * 4 + (k / n) ** 3 * 2) for k in range(n + 1)]
    # deep at the head (right), a needle at the tail (left)
    ws = [1.2 + 36 * (k / float(n)) ** 1.6 * (1 - max(0, (k - 96) / 14.0) ** 2 * 0.55) for k in range(n + 1)]
    top, bot = tube(spine, ws)
    body = poly(top, bot)
    # the fin fringes along back and belly, low and tapering, from the middle to the tip of the tail: drawn on a layer of
    # their own and laid under the outline
    fins = new(); fd_ = ImageDraw.Draw(fins)
    def fh(k, lo, hi): return 6.5 * math.sin(math.pi * (k - lo) / float(hi - lo)) ** 0.7 + 0.5
    fu = [(top[k][0], top[k][1] - fh(k, 2, 82)) for k in range(2, 82)]
    fd = [(bot[k][0], bot[k][1] + fh(k, 2, 90) * 1.15) for k in range(2, 90)]
    fd_.polygon(sc(fu + top[2:82][::-1]), fill=(236, 214, 220, 120))
    fd_.polygon(sc(fd + bot[2:90][::-1]), fill=(236, 214, 220, 120))
    for k in range(4, 80, 3):
        fd_.line(sc([top[k], fu[k - 2]]), fill=(210, 176, 184, 150), width=max(1, int(0.5 * S)))
    for k in range(4, 88, 3):
        fd_.line(sc([bot[k], fd[k - 2]]), fill=(210, 176, 184, 150), width=max(1, int(0.5 * S)))
    d.polygon(sc(body), fill=(236, 200, 204, 150))
    # muscle chevrons faintly
    m = new(); md = ImageDraw.Draw(m)
    for k in range(10, n - 14, 3):
        x, y = spine[k]; w = ws[k] / 2
        md.line(sc([(x + 2, y - w * 0.9), (x - 1, y), (x + 2, y + w * 0.9)]), fill=(200, 150, 160, 120), width=max(1, int(0.6 * S)), joint='curve')
    m.putalpha(ImageChops.multiply(m.split()[3], mask_of(body))); im.alpha_composite(m)
    d = ImageDraw.Draw(im)
    d.line(sc(spine[4:n - 10]), fill=(250, 240, 236, 220), width=int(1.4 * S))                       # the spine
    for k in range(6, n - 12, 2):
        x, y = spine[k]; d.line(sc([(x, y - 1.6), (x, y + 1.6)]), fill=(250, 240, 236, 160), width=max(1, int(0.5 * S)))
    # the gut sac, silvery, behind the head and low (its vent is right under the throat)
    gut = blob(spine[86][0], spine[86][1] + 6, 14, 7)
    d.polygon(sc(gut), fill=(214, 214, 226, 230))
    shade(im, mask_of(blob(spine[86][0] + 2, spine[86][1] + 3, 10, 3)), (255, 255, 255, 170), 1.5)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(spine[100][0] - 2, spine[100][1] + 14), (spine[100][0] + 1, spine[100][1] + 16)]), fill=(200, 90, 100, 230))   # the vent at the throat
    # the head, silver and opaque
    hx, hy = spine[-1]
    head = poly(top[96:], bot[96:])
    d.polygon(sc(head + [(hx + 4, hy + 2), (hx + 3, hy - 3)]), fill=(206, 208, 220, 255))
    shade(im, mask_of(head), (140, 140, 160, 140), 2.0)
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(hx - 12, hy - 14), (hx - 16, hy), (hx - 12, hy + 14)], 6)), fill=(150, 150, 170, 255), width=int(1.0 * S))   # the gill cover
    d.line(sc([(hx + 3, hy + 3), (hx - 6, hy + 5)]), fill=(120, 110, 120, 255), width=int(1.0 * S))                                # the mouth
    # a row of pearly spots along the flank
    pearls = []
    for k in range(30, 92, 6):
        x, y = spine[k]; r = 0.9 + k / 70.0
        pearls.append((x, y + ws[k] * 0.18, r))
        d.ellipse(sc([(x - r, y + ws[k] * 0.18 - r), (x + r, y + ws[k] * 0.18 + r)]), fill=(250, 246, 240, 240))
        d.ellipse(sc([(x - r * 0.5, y + ws[k] * 0.18 - r * 0.6), (x - r * 0.05, y + ws[k] * 0.18 - r * 0.15)]), fill=(255, 255, 255, 255))
    out = outlined(im, 1.1)
    fins.alpha_composite(out); out = fins
    od = ImageDraw.Draw(out)
    eye(od, hx - 6, hy - 5, 4.6, iris=(30, 30, 50, 255))
    soft_glow(out, pearls, (255, 240, 250), 2.4, a=60)
    return out


# ---------------------------------------------------------------- the glass eels
def elver(im, rnd, x0, y0, L, a):
    d = ImageDraw.Draw(im)
    ca, sa = math.cos(a), math.sin(a)
    n = 40
    ph = rnd.uniform(0, 6)
    pts = []
    for k in range(n + 1):
        u = -L / 2 + L * k / n
        v = math.sin(k * 0.35 + ph) * 3.0 * (1 - k / float(n)) ** 1.2
        pts.append((x0 + u * ca - v * sa, y0 + u * sa + v * ca))
    ws = [1.0 + 7.5 * math.sin(math.pi * min(1.0, (k / float(n)) * 1.05)) ** 0.6 for k in range(n + 1)]
    top, bot = tube(pts, ws)
    body = poly(top, bot)
    # the tail fin fringe round the back third
    fr_t, fr_b = tube(pts[:16], [w + 3.6 for w in ws[:16]])
    d.polygon(sc(poly(fr_t, fr_b)), fill=(210, 230, 240, 50))
    d.polygon(sc(body), fill=(214, 232, 240, 80))
    d.line(sc(body + [body[0]]), fill=(236, 246, 252, 170), width=max(1, int(0.7 * S)))
    d.line(sc(pts[2:n - 4]), fill=(240, 246, 250, 170), width=max(1, int(0.8 * S)))                 # the spine
    for k in range(3, n - 5, 2):
        x, y = pts[k]
        d.line(sc([(x - sa * 1.2, y + ca * 1.2), (x + sa * 1.2, y - ca * 1.2)]), fill=(240, 246, 250, 110), width=max(1, int(0.4 * S)))
    # the heart, pink, just behind the head; the gut a fine dark thread under the spine
    hx, hy = pts[n - 7]
    d.ellipse(sc([(hx - 1.6 + sa * 1.5, hy - 1.6 - ca * -1.5), (hx + 1.6 + sa * 1.5, hy + 1.6 - ca * -1.5)]), fill=(240, 110, 130, 230))
    d.line(sc([(x - sa * 1.4, y + ca * 1.4) for x, y in pts[10:n - 7]]), fill=(120, 110, 100, 110), width=max(1, int(0.5 * S)))
    # a pectoral fin
    px, py = pts[n - 9]
    d.polygon(sc([(px - sa * 2, py + ca * 2), (px - sa * 6 - ca * 4, py + ca * 6 - sa * 4), (px - sa * 2 - ca * 4, py + ca * 2 - sa * 4)]), fill=(220, 236, 246, 120))
    # the eye, black and big for the size of it
    ex, ey = pts[n - 3]
    d.ellipse(sc([(ex - 2.2, ey - 2.2), (ex + 2.2, ey + 2.2)]), fill=(14, 14, 22, 255))
    d.ellipse(sc([(ex - 1.2, ey - 1.4), (ex - 0.2, ey - 0.4)]), fill=(255, 255, 255, 255))
    return pts


def glasseels():
    rnd = random.Random(4291)
    im = new()
    spots = [(118, 72, 96, -0.10), (70, 104, 104, 0.05), (140, 118, 92, -0.04), (88, 150, 100, 0.08), (160, 158, 86, -0.12)]
    for x, y, L, a in spots:
        elver(im, rnd, x, y, L, a)
    # outline only lightly, so they stay glassy
    a = im.split()[3].point(lambda v: 255 if v > 20 else 0).filter(ImageFilter.MaxFilter(5))
    ol = Image.new('RGBA', im.size, (40, 60, 80, 0)); ol.putalpha(a.point(lambda v: min(150, v)))
    ol.alpha_composite(im)
    soft_glow(ol, [(x, y, 20) for x, y, L, a in spots], (200, 230, 255), 6.0, a=14)
    return ol


p = pearlfish(); save_all('Fish_Pit_Pearlfish', p, rot90(p))
g = glasseels(); save_all('Fish_Pit_GlassEel', g, rot90(g))
print('ok')
