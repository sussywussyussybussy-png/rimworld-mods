# Round 385 of the perfect cesspit, the unbottom: xenophyophores on the sunk slabs. 128x128.
#   Xenophyophores/Xenophyophores{A,B,C}.png   giant single cells of the deepest floors, each as big as a fist and alive,
#   that build themselves a body of mud and their own leavings in lumps of lace: pale ochre-grey, riddled with holes,
#   so fragile that a touch breaks them. A: three balls of it together, big and small. B: a fan of it standing on edge
#   like a leaf, a small ball beside it. C: a great lump broken open, a brittle star's arms coming out of it, crumbs round.
#   python art_xenophyophores.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageChops

D = sys.argv[1]
S = 4
N = 128 * S
OUT = os.path.join(D, 'Xenophyophores')
os.makedirs(OUT, exist_ok=True)
OL = (46, 40, 34, 255)
MUD, MUD2, MUD3, HOLE = (196, 180, 150), (160, 142, 114), (222, 210, 184), (70, 60, 50)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(OUT, name + '.png'))


def shadow(im, cx, cy, rx, ry, a=100):
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(sh).ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=(10, 12, 16, a))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2.5 * S)))


def lumpy(cx, cy, r, rnd, squash=0.85, lumps=5, n=90):
    # a lobed lump: a few bulges of different sizes round a core, as a radius at each angle
    bul = [(rnd.uniform(0, 6.28), rnd.uniform(0.15, 0.3), rnd.uniform(0.5, 0.9)) for _ in range(lumps)]
    pts = []
    for i in range(n):
        a = 2 * math.pi * i / n
        k = 0.82
        for (ba, amp, w) in bul:
            dd = math.atan2(math.sin(a - ba), math.cos(a - ba))
            k += amp * math.exp(-(dd / w) ** 2)
        k += 0.025 * math.sin(11 * a)
        pts.append((cx + r * k * math.cos(a), cy + r * squash * k * math.sin(a)))
    return pts


def lace(im, pts, rnd, cx, cy, r, hole=1.3, step=3.4):
    # the body: mud lace, lit from the upper left, riddled with holes, a pale ridge between them
    m = Image.new('L', im.size, 0)
    ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    body = Image.new('RGBA', im.size, MUD + (255,))
    g = Image.new('RGBA', im.size, (0, 0, 0, 0))
    gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(cx - r * 0.2, cy - r * 0.1), (cx + r * 1.2, cy + r * 1.1)]), fill=MUD2 + (220,))
    gd.ellipse(sc([(cx - r * 0.9, cy - r * 0.9), (cx + r * 0.1, cy + r * 0.0)]), fill=MUD3 + (200,))
    g = g.filter(ImageFilter.GaussianBlur(r * 0.35 * S))
    body.alpha_composite(g)
    hd = ImageDraw.Draw(body)
    y = cy - r * 1.1
    row = 0
    while y < cy + r * 1.1:
        x = cx - r * 1.1 + (row % 2) * step * 0.5
        while x < cx + r * 1.1:
            hx, hy = x + rnd.uniform(-0.7, 0.7), y + rnd.uniform(-0.7, 0.7)
            hr = hole * rnd.uniform(0.6, 1.2)
            dist = math.hypot(hx - cx, hy - cy) / r
            hr *= max(0.3, 1 - 0.4 * dist)
            hd.ellipse(sc([(hx - hr, hy - hr * 0.8), (hx + hr, hy + hr * 0.8)]), fill=HOLE + (230,))
            hd.arc(sc([(hx - hr - 0.6, hy - hr - 0.6), (hx + hr + 0.6, hy + hr + 0.4)]), 200, 330, fill=MUD3 + (200,), width=int(0.6 * S))
            x += step
        y += step * 0.85
        row += 1
    body.putalpha(m)
    im.alpha_composite(body)
    ImageDraw.Draw(im).polygon(sc(pts), outline=OL, width=int(0.9 * S))


def ball(im, cx, cy, r, rnd):
    shadow(im, cx + 2, cy + r * 0.55, r * 1.1, r * 0.5)
    lace(im, lumpy(cx, cy, r, rnd), rnd, cx, cy, r)


def crumbs(im, cx, cy, R, rnd, n=8):
    d = ImageDraw.Draw(im)
    for _ in range(n):
        a = rnd.uniform(0, 6.28); dist = rnd.uniform(R * 0.6, R)
        x, y = cx + dist * math.cos(a), cy + dist * 0.8 * math.sin(a)
        r = rnd.uniform(0.9, 2.0)
        d.polygon(sc([(x + r * math.cos(b), y + r * 0.8 * math.sin(b)) for b in [k * 2.1 + rnd.uniform(0, 0.6) for k in range(3)]]), fill=MUD2 + (255,), outline=OL)


def piece_a(rnd):
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    ball(im, 50, 56, 22, rnd)
    ball(im, 84, 76, 15, rnd)
    ball(im, 44, 92, 9, rnd)
    crumbs(im, 64, 70, 44, rnd, 6)
    return im


def piece_b(rnd):
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    # a fan standing on edge, like a curled leaf of lace on a short stalk, its rim crimped
    shadow(im, 66, 96, 30, 7, 110)
    pts = []
    for k in range(61):
        t = k / 60
        a = math.pi * (0.08 + 0.84 * t)
        rr = 38 + 4.5 * math.sin(t * math.pi * 9)
        pts.append((64 - rr * math.cos(a), 92 - rr * 1.05 * math.sin(a)))
    pts += [(68, 96), (60, 96)]
    lace(im, pts, rnd, 64, 62, 34, hole=1.0, step=2.8)
    d = ImageDraw.Draw(im)
    for k in range(7):
        a = math.pi * (0.14 + 0.72 * k / 6)
        d.line(sc([(64, 94), (64 - 34 * math.cos(a), 92 - 36 * math.sin(a))]), fill=MUD3 + (170,), width=int(1.0 * S))
    d.line(sc([(64 - 37 * math.cos(math.pi * 0.1), 92 - 39 * math.sin(math.pi * 0.1))] + [(64 - (38 + 4.5 * math.sin(t / 60 * math.pi * 9)) * math.cos(math.pi * (0.08 + 0.84 * t / 60)), 92 - (38 + 4.5 * math.sin(t / 60 * math.pi * 9)) * 1.05 * math.sin(math.pi * (0.08 + 0.84 * t / 60)) + 1.5) for t in range(61)]), fill=MUD3 + (230,), width=int(1.0 * S))
    ball(im, 104, 100, 9, rnd)
    crumbs(im, 70, 92, 40, rnd, 5)
    return im


def piece_c(rnd):
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    shadow(im, 64, 82, 34, 14)
    pts = lumpy(60, 64, 30, rnd, 0.82, 6)
    lace(im, pts, rnd, 60, 64, 30)
    d = ImageDraw.Draw(im)
    # the break: a ragged hollow, dark at the back, the broken lace showing at its lip
    gap = []
    for k in range(24):
        a = 2 * math.pi * k / 24
        rr = 11 + rnd.uniform(-2.5, 2.5)
        gap.append((80 + rr * math.cos(a), 66 + rr * 0.8 * math.sin(a)))
    d.polygon(sc(gap), fill=(52, 44, 36, 255), outline=OL)
    d.polygon(sc([(80 + (x - 80) * 0.6, 68 + (y - 66) * 0.6) for (x, y) in gap]), fill=(30, 26, 22, 255))
    for (x, y) in gap[14:22]:
        d.ellipse(sc([(x - 1.1, y - 1.1), (x + 1.1, y + 1.1)]), fill=MUD3 + (255,))
    # a brittle star living in it: the disc in the hollow, three arms snaking out, banded
    BR, BR2 = (196, 104, 70, 255), (236, 170, 130, 255)
    for (ex, ey, m1, m2) in ((118, 52, (96, 50), (108, 62)), (116, 92, (98, 82), (110, 76)), (92, 110, (84, 88), (100, 100))):
        path = []
        for k in range(25):
            t = k / 24
            x = (1 - t) ** 3 * 82 + 3 * (1 - t) ** 2 * t * m1[0] + 3 * (1 - t) * t * t * m2[0] + t ** 3 * ex
            y = (1 - t) ** 3 * 68 + 3 * (1 - t) ** 2 * t * m1[1] + 3 * (1 - t) * t * t * m2[1] + t ** 3 * ey
            path.append((x, y))
        for k in range(len(path) - 1):
            w = 2.6 * (1 - k / len(path)) + 0.8
            d.line(sc([path[k], path[k + 1]]), fill=OL, width=int((w + 1.2) * S))
        for k in range(len(path) - 1):
            w = 2.6 * (1 - k / len(path)) + 0.8
            d.line(sc([path[k], path[k + 1]]), fill=BR if (k // 2) % 2 == 0 else BR2, width=int(w * S))
    d.ellipse(sc([(76, 62), (88, 73)]), fill=BR, outline=OL)
    d.ellipse(sc([(79, 64), (84, 68)]), fill=BR2)
    crumbs(im, 64, 76, 46, rnd, 10)
    return im


for name, f, seed in (('XenophyophoresA', piece_a, 1), ('XenophyophoresB', piece_b, 2), ('XenophyophoresC', piece_c, 3)):
    save(f(random.Random(seed)), name)
