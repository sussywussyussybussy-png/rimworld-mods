# Redraw: the obsidian ray (Fish_Pit_ObsidianRay, the lava gardens at night). It was a flat black kite with a few
# orange scratches on it, and a line from the side. Now it is black volcanic glass: a manta-shaped disc broken into
# glassy facets with a sheen on each and the shell-like ripples of fractured glass, cracks glowing orange-hot
# through it from the middle out to the wingtips, small ember eyes, and a long tail ending in a blade of obsidian, a
# smoky see-through shard. Seen from above in both views (turned for the side, like the other rays).
#   FishAnimal/Fish_Pit_ObsidianRay_{east,north,south}.png 224x224   Cesspit/Fish/Fish_Pit_ObsidianRay.png 128x128
#   python art_redraw_obsidianray.py "<mod>/Textures/OpenSeas"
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


def save_all(name, east, north):
    e, n = fit(east), fit(north)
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


GL, EMB = (24, 20, 30), (255, 100, 20)


def ray(facing_right):
    rnd = random.Random(77)
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    # the disc: a manta's, swept wings with pointed tips, the front edge bowed, two short horn lobes at the head
    R = [(0, 50), (26, 52), (58, 60), (84, 76), (100, 98), (104, 108), (86, 106), (62, 110), (40, 120), (24, 134), (12, 144), (0, 146)]
    outline = [(cx + x, y) for x, y in R] + [(cx - x, y) for x, y in R[::-1]]
    outline = smooth(outline, 6)
    # the tail and its blade first, under the disc
    tail = smooth([(cx, 140), (cx + 2, 170), (cx - 2, 186)], 8)
    feeler(d, tail, GL + (255,), 3.2)
    blade = [(cx - 2, 184), (cx - 9, 198), (cx - 4, 220), (cx + 1, 216), (cx + 6, 200)]
    d.polygon(sc(blade), fill=(70, 62, 86, 215), outline=OL)
    d.line(sc([(cx - 7, 199), (cx - 3, 216)]), fill=(220, 210, 240, 200), width=int(0.8 * S))
    d.line(sc([(cx + 4, 201), (cx + 1, 212)]), fill=(160, 150, 190, 160), width=int(0.6 * S))
    for s in (1, -1):
        d.polygon(sc(smooth([(cx + s * 10, 52), (cx + s * 20, 36), (cx + s * 24, 42), (cx + s * 18, 56)], 6)), fill=GL + (255,), outline=OL)
    d.polygon(sc(outline), fill=GL + (255,))
    # the facets: the disc broken into glassy planes, each a slightly different black, lit from the upper left
    m = np.array(mask_of(outline)).astype(bool)
    seeds = [(rnd.uniform(cx - 96, cx + 96), rnd.uniform(52, 146)) for _ in range(46)]
    seeds = [p for p in seeds if m[int(p[1] * S), int(p[0] * S)]]
    yy, xx = np.mgrid[0:W * S, 0:W * S] / S
    best = np.full(xx.shape, 1e9); idx = np.zeros(xx.shape, int); second = np.full(xx.shape, 1e9)
    for i, (sx, sy) in enumerate(seeds):
        dd = (xx - sx) ** 2 + (yy - sy) ** 2
        closer = dd < best
        second = np.where(closer, best, np.minimum(second, dd))
        idx = np.where(closer, i, idx); best = np.where(closer, dd, best)
    edge = (np.sqrt(second) - np.sqrt(best)) < 0.9
    a = np.array(im).astype(float)
    tones = [rnd.uniform(-10, 26) for _ in seeds]
    tilt = [(rnd.uniform(-1, 1), rnd.uniform(-1, 1)) for _ in seeds]
    for i in range(len(seeds)):
        sel = m & (idx == i)
        t = tones[i] + (-(xx - seeds[i][0]) * tilt[i][0] - (yy - seeds[i][1]) * tilt[i][1]) * 0.6
        for c, k in ((0, 1.0), (1, 1.0), (2, 1.3)):
            a[:, :, c] = np.where(sel, np.clip(GL[c] + t * k, 8, 120), a[:, :, c])
    # the facet edges catch the light
    for c, v in ((0, 96), (1, 92), (2, 116)):
        a[:, :, c] = np.where(m & edge, a[:, :, c] * 0.4 + v * 0.6, a[:, :, c])
    im = Image.fromarray(a.astype('uint8'), 'RGBA')
    # the shell-like ripples of broken glass: thin pale arcs in a few of the facets
    rp = new(); rd = ImageDraw.Draw(rp)
    for i in rnd.sample(range(len(seeds)), min(10, len(seeds))):
        sx, sy = seeds[i]; ang = rnd.uniform(0, 360)
        for r in range(3, 14, 3):
            rd.arc(sc([(sx - r, sy - r * 0.7), (sx + r, sy + r * 0.7)]), ang, ang + 110, fill=(170, 160, 200, 90), width=int(0.6 * S))
    rp.putalpha(ImageChops.multiply(rp.split()[3], mask_of(outline)))
    im.alpha_composite(rp)
    # a long sheen across the left wing, as glass shows the light
    shade(im, mask_of(smooth([(cx - 80, 92), (cx - 40, 70), (cx - 10, 66), (cx - 50, 84), (cx - 80, 92)], 6)), (230, 226, 250, 110), 2)
    d = ImageDraw.Draw(im)
    d.polygon(sc(outline), outline=OL, width=int(1.1 * S))
    # the cracks: from the middle of the back out to the wingtips and the trailing edge, branching
    ck = new(); kd = ImageDraw.Draw(ck)
    def crack(x, y, h, n, w):
        pts = [(x, y)]
        for j in range(n):
            h += rnd.uniform(-0.5, 0.5)
            x += math.cos(h) * 5; y += math.sin(h) * 5
            if not m[int(min(W - 1, max(0, y)) * S), int(min(W - 1, max(0, x)) * S)]: break
            pts.append((x, y))
            if j > 3 and rnd.random() < 0.09 and w > 1.0: crack(x, y, h + rnd.choice((-0.9, 0.9)), n - j - 2, w * 0.7)
        if len(pts) > 1: kd.line(sc(pts), fill=EMB + (255,), width=max(2, int(w * S)), joint='curve')
    for h in (0.15, 3.0, 1.2, 1.95, -0.6, -2.5):
        crack(cx + rnd.uniform(-4, 4), 98 + rnd.uniform(-4, 4), h, 20, 1.5)
    glow = glow_of(ck, EMB, 2.6, 1.7)
    core = ck.filter(ImageFilter.GaussianBlur(0.4 * S))
    hot = Image.new('RGBA', ck.size, (255, 230, 150, 0))
    hot.putalpha(ck.split()[3].filter(ImageFilter.MinFilter(3)).point(lambda v: int(v * 0.45)))
    im.alpha_composite(glow); im.alpha_composite(core); im.alpha_composite(hot)
    d = ImageDraw.Draw(im)
    # small ember eyes at the front, and the spiracles behind them
    for s in (1, -1):
        d.ellipse(sc([(cx + s * 14 - 2.6, 58 - 2.2), (cx + s * 14 + 2.6, 58 + 2.2)]), fill=(255, 170, 60, 255), outline=OL)
        d.ellipse(sc([(cx + s * 14 - 0.8, 58 - 1.6), (cx + s * 14 + 0.8, 58 + 1.6)]), fill=(40, 10, 0, 255))
    out = outlined(im, 1.3)
    eg = new(); ImageDraw.Draw(eg).ellipse(sc([(cx - 18, 54), (cx - 10, 62)]), fill=EMB + (255,)); ImageDraw.Draw(eg).ellipse(sc([(cx + 10, 54), (cx + 18, 62)]), fill=EMB + (255,))
    out.alpha_composite(glow_of(eg, EMB, 2.5, 0.8))
    if facing_right:
        out = out.rotate(-90, resample=Image.BICUBIC)
    return out


save_all('Fish_Pit_ObsidianRay', ray(True), ray(False))
print('ok')
