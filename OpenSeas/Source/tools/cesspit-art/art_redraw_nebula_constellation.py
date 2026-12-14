# Redraws (14 Dec): two more of the dullest drawings in the cesspit, done again, both of the fallen stars.
#   Fish_Pit_NebulaEel      the nebula eel: a flat ribbon worm the deep violet of the night sky, a nebula of magenta
#                           and teal drifting inside it, its lights picked out as stars and joined here and there in
#                           faint figures, a pale head with its sticky proboscis looped out; side on, and from above
#   Fish_Pit_Constellation  the constellation: a great black basket star, five arms forking and forking again into
#                           curling tips, each fork and tip lit white, some lights joined in faint figures; from the
#                           side (a low dome with the arms spread round it) and from above
#   python art_redraw_nebula_constellation.py "<mod>/Textures/OpenSeas"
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



def clip_to(layer, body):
    layer.putalpha(ImageChops.multiply(layer.split()[3], mask_of(body)))
    return layer


def lerpc(a, b, t): return tuple(int(a[k] + (b[k] - a[k]) * t) for k in range(3)) + (255,)


# ---- the nebula eel
NV, NVD, NVL = (58, 30, 108, 255), (30, 14, 62, 255), (150, 110, 210, 255)


def stars(im, pts, rnd, lines):
    g = new(); gd = ImageDraw.Draw(g)
    for (x, y) in pts: gd.ellipse(sc([(x - 3, y - 3), (x + 3, y + 3)]), fill=(170, 200, 255, 255))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(2.2 * S)))
    d = ImageDraw.Draw(im)
    for a, b in lines:
        if (pts[a][0] - pts[b][0]) ** 2 + (pts[a][1] - pts[b][1]) ** 2 > 32 ** 2: continue
        d.line(sc([pts[a], pts[b]]), fill=(200, 215, 255, 120), width=int(0.5 * S))
    for (x, y) in pts:
        r = rnd.uniform(0.9, 1.7)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 255, 255, 255))
        if r > 1.4:
            d.line(sc([(x - r * 2.6, y), (x + r * 2.6, y)]), fill=(255, 255, 255, 200), width=int(0.4 * S))
            d.line(sc([(x, y - r * 2.6), (x, y + r * 2.6)]), fill=(255, 255, 255, 200), width=int(0.4 * S))


def nebula(spine, ws, seed, proboscis):
    rnd = random.Random(seed)
    im = new()
    top, bot = tubei(spine, ws)
    body = poly(top, bot)
    d = ImageDraw.Draw(im)
    d.polygon(sc(body), fill=NV)
    neb = new(); nd = ImageDraw.Draw(neb)
    for k in range(26):
        i = rnd.randrange(len(spine))
        x, y = spine[i]
        r = rnd.uniform(5, 12)
        nd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice(((200, 70, 180, 150), (60, 180, 200, 130), (150, 110, 230, 140), (30, 14, 62, 170))))
    im.alpha_composite(clip_to(neb.filter(ImageFilter.GaussianBlur(3.5 * S)), body))
    edge = new(); ed = ImageDraw.Draw(edge)
    ed.line(sc(top), fill=NVL[:3] + (200,), width=int(1.2 * S))
    im.alpha_composite(clip_to(edge.filter(ImageFilter.GaussianBlur(0.8 * S)), body))
    hx, hy = spine[-1]
    d = ImageDraw.Draw(im)
    out = outlined(im, 1.0)
    od = ImageDraw.Draw(out)
    od.line(sc(proboscis), fill=OL, width=int(2.0 * S))
    od.line(sc(proboscis), fill=(236, 200, 220, 255), width=int(1.0 * S))
    for s in (-1, 1):
        a = math.atan2(spine[-1][1] - spine[-3][1], spine[-1][0] - spine[-3][0])
        ex, ey = hx - math.cos(a) * 5 - math.sin(a) * s * 3, hy - math.sin(a) * 5 + math.cos(a) * s * 3
        od.ellipse(sc([(ex - 1.1, ey - 1.1), (ex + 1.1, ey + 1.1)]), fill=(250, 240, 200, 255))
    pts = []
    for k in range(24):
        i = rnd.randrange(4, len(spine) - 6)
        x, y = spine[i]
        a = math.atan2(spine[i + 1][1] - spine[i - 1][1], spine[i + 1][0] - spine[i - 1][0])
        off = rnd.uniform(-0.3, 0.3) * ws[min(len(ws) - 1, int(i / len(spine) * len(ws)))]
        pts.append((x - math.sin(a) * off, y + math.cos(a) * off))
    pts.sort()
    lines = [(0, 1), (1, 2), (2, 3), (9, 10), (10, 11), (10, 12), (17, 18), (18, 19), (19, 20), (20, 17)]
    stars(out, pts, rnd, lines)
    return out


def nebula_side():
    spine = [(18 + t * 1.8, 112 + math.sin(t * 0.075) * 24 * (0.4 + 0.6 * t / 100.0)) for t in range(101)]
    hx, hy = spine[-1]
    prob = spline([(hx + 2, hy), (hx + 14, hy - 8), (hx + 22, hy - 2), (hx + 18, hy + 8), (hx + 10, hy + 4), (hx + 16, hy - 2)], 8)
    return nebula(spine, [3, 6, 10, 13, 14, 14, 13, 12], 607, prob)


def nebula_top():
    spine = [(112 + math.sin(t * 0.075) * 22 * (0.4 + 0.6 * t / 100.0), 206 - t * 1.8) for t in range(101)]
    hx, hy = spine[-1]
    prob = spline([(hx, hy - 2), (hx - 8, hy - 14), (hx - 2, hy - 22), (hx + 8, hy - 18), (hx + 4, hy - 10)], 8)
    return nebula(spine, [3, 6, 10, 13, 14, 14, 13, 12], 608, prob)


# ---- the constellation
BK, BKL = (30, 32, 54, 255), (104, 120, 176, 255)


def arm(d, hl, x, y, ang, L, w, depth, rnd, lights):
    ex, ey = x + math.cos(ang) * L, y + math.sin(ang) * L
    mx, my = (x + ex) / 2 + math.cos(ang + math.pi / 2) * L * 0.12, (y + ey) / 2 + math.sin(ang + math.pi / 2) * L * 0.12
    seg = spline([(x, y), (mx, my), (ex, ey)], 6)
    d.line(sc(seg), fill=BK, width=int(w * S), joint='curve')
    d.ellipse(sc([(ex - w / 2, ey - w / 2), (ex + w / 2, ey + w / 2)]), fill=BK)
    hl.line(sc(seg), fill=BKL, width=max(1, int(w * 0.3 * S)))
    if depth == 0:
        c = [(ex, ey)]
        a = ang
        for k in range(6):
            a += 0.55 * rnd.choice((1, 1, -1))
            c.append((c[-1][0] + math.cos(a) * 2.2, c[-1][1] + math.sin(a) * 2.2))
        d.line(sc(c), fill=BK, width=max(1, int(w * 0.8 * S)))
        lights.append(c[-1])
        return
    if depth == 2 and rnd.random() < 0.5: lights.append((ex, ey))
    spread = rnd.uniform(0.38, 0.55)
    for s in (-1, 1):
        arm(d, hl, ex, ey, ang + s * spread + rnd.uniform(-0.08, 0.08), L * rnd.uniform(0.66, 0.76), w * 0.72, depth - 1, rnd, lights)


def constellation(seed, squash):
    rnd = random.Random(seed)
    lay = new(); d = ImageDraw.Draw(lay)
    hlay = new(); hl = ImageDraw.Draw(hlay)
    cx, cy = 112, 112
    lights = []
    for k in range(5):
        a = -math.pi / 2 + k * 2 * math.pi / 5 + rnd.uniform(-0.1, 0.1)
        arm(d, hl, cx + math.cos(a) * 12, cy + math.sin(a) * 12, a, 32, 11, 3, rnd, lights)
    disc = blob(cx, cy, 20, 20, 60, lambda a: 1.0 + 0.12 * math.cos(a * 5 + math.pi / 2))
    d.polygon(sc(disc), fill=BK)
    lay.alpha_composite(hlay)
    for k in range(5):
        a = -math.pi / 2 + k * 2 * math.pi / 5
        ImageDraw.Draw(lay).line(sc([(cx, cy), (cx + math.cos(a) * 15, cy + math.sin(a) * 15)]), fill=BKL, width=int(1.6 * S))
    if squash < 1.0:
        h = int(W * S * squash)
        sq = lay.resize((W * S, h), Image.LANCZOS)
        lay = new(); lay.alpha_composite(sq, (0, (W * S - h) // 2))
        lights = [(x, 112 + (y - 112) * squash) for x, y in lights]
        dome = new(); dd = ImageDraw.Draw(dome)
        dd.ellipse(sc([(cx - 20, cy - 16), (cx + 20, cy + 8)]), fill=BK)
        dd.arc(sc([(cx - 16, cy - 13), (cx + 16, cy + 5)]), 200, 330, fill=BKL, width=int(1.4 * S))
        lay.alpha_composite(dome)
    out = outlined(lay, 0.8)
    lines = []
    idx = list(range(len(lights)))
    rnd.shuffle(idx)
    for g in range(4):
        grp = sorted(idx[g * 5:(g + 1) * 5], key=lambda i: lights[i][0])
        near = [grp[0]]
        for i in grp[1:]:
            if (lights[i][0] - lights[near[-1]][0]) ** 2 + (lights[i][1] - lights[near[-1]][1]) ** 2 < 40 ** 2: near.append(i)
        lines += [(near[k], near[k + 1]) for k in range(len(near) - 1)]
    stars(out, lights, rnd, lines)
    return out


save_all('Fish_Pit_NebulaEel', nebula_side(), nebula_top())
save_all('Fish_Pit_Constellation', constellation(5681, 0.5), constellation(5681, 1.0))
print('ok')
