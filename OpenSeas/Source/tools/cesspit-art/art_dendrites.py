# Round 330 of the perfect cesspit: dendrite flakes on the unbottom's slabs, three ways (Graphic_Random). 1x1.
#   Dendrites/DendritesA.png  a flake of pale weathered stone lying on the slab, black ferns of manganese grown across its face.
#   Dendrites/DendritesB.png  two smaller flakes, the ferns on each running off the broken edges.
#   Dendrites/DendritesC.png  a flake split along its bedding and lying open like a book, the same fern on both halves.
#   python art_dendrites.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'Dendrites')
S = 4
OL = (20, 20, 24, 255)
ST1, ST2, ST3 = (196, 186, 166, 255), (220, 212, 192, 255), (150, 140, 124, 255)
EDGE = (110, 104, 96, 255)
DEN, DEN2 = (34, 30, 34, 255), (70, 58, 52, 255)
SHADOW = (0, 0, 0, 80)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def flake_pts(cx, cy, rx, ry, rnd, n=9):
    pts = []
    for i in range(n):
        t = i / n * 2 * math.pi + rnd.uniform(-0.15, 0.15)
        r = rnd.uniform(0.78, 1.08)
        pts.append((cx + math.cos(t) * rx * r, cy + math.sin(t) * ry * r))
    return pts


def flake(d, pts, thick=4.0):
    """a flat flake with a visible broken edge below it"""
    below = [(x, y + thick) for (x, y) in pts]
    d.polygon(sc(below), fill=OL); d.line(sc(below + [below[0]]), fill=OL, width=int(3 * S))
    d.polygon(sc(pts), fill=OL); d.line(sc(pts + [pts[0]]), fill=OL, width=int(3 * S))
    d.polygon(sc(below), fill=EDGE)
    d.polygon(sc(pts), fill=ST1)


def clip_ok(pts, x, y):
    """inside the polygon (ray cast) so the ferns stay on the face"""
    inside = False
    n = len(pts)
    for i in range(n):
        x1, y1 = pts[i]; x2, y2 = pts[(i + 1) % n]
        if (y1 > y) != (y2 > y) and x < (x2 - x1) * (y - y1) / (y2 - y1 + 1e-9) + x1:
            inside = not inside
    return inside


def fern(d, rnd, pts, x, y, ang, l, depth=0, mirror=None):
    """a branching manganese dendrite: forks and side shoots, thinning as it goes"""
    if depth > 4 or l < 2.0:
        return
    nx, ny = x + math.cos(ang) * l, y + math.sin(ang) * l
    w = max(0.7, 2.2 - depth * 0.4)
    if clip_ok(pts, nx, ny):
        d.line(sc([(x, y), (nx, ny)]), fill=DEN, width=int(w * S))
        if mirror:
            d.line(sc([(mirror - x, y), (mirror - nx, ny)]), fill=DEN, width=int(w * S))
    else:
        return
    k = rnd.randint(2, 3)
    for i in range(k):
        a2 = ang + rnd.uniform(-0.9, 0.9)
        fern(d, rnd, pts, nx, ny, a2, l * rnd.uniform(0.55, 0.75), depth + 1, mirror)
    # a fuzz of tiny dots at the tips
    if depth >= 3:
        d.ellipse(sc([(nx - 0.9, ny - 0.9), (nx + 0.9, ny + 0.9)]), fill=DEN2)


def a():
    im, d = new(); rnd = random.Random(61)
    d.ellipse(sc([(14, 70), (118, 108)]), fill=SHADOW)
    pts = flake_pts(64, 76, 46, 26, rnd)
    flake(d, pts)
    d.polygon(sc(flake_pts(58, 72, 30, 14, random.Random(5))), fill=ST2)
    for (x, y, a) in ((30, 84, -0.5), (40, 92, -0.9), (70, 96, -1.4), (92, 88, -2.2)):
        fern(d, rnd, pts, x, y, a, 11)
    return im


def b():
    im, d = new(); rnd = random.Random(62)
    d.ellipse(sc([(10, 50), (82, 84)]), fill=SHADOW)
    d.ellipse(sc([(50, 82), (120, 114)]), fill=SHADOW)
    p1 = flake_pts(44, 60, 30, 17, rnd)
    flake(d, p1)
    for (x, y, a) in ((24, 68, -0.6), (46, 74, -1.3)):
        fern(d, rnd, p1, x, y, a, 9)
    p2 = flake_pts(86, 92, 28, 15, rnd)
    flake(d, p2)
    for (x, y, a) in ((70, 100, -0.8), (98, 104, -2.0)):
        fern(d, rnd, p2, x, y, a, 9)
    return im


def c():
    im, d = new(); rnd = random.Random(63)
    d.ellipse(sc([(8, 72), (120, 108)]), fill=SHADOW)
    left = flake_pts(38, 80, 26, 20, random.Random(9))
    right = [(128 - x, y) for (x, y) in left]
    flake(d, left, 3.0); flake(d, right, 3.0)
    d.polygon(sc(flake_pts(36, 78, 16, 10, random.Random(8))), fill=ST2)
    d.polygon(sc(flake_pts(92, 78, 16, 10, random.Random(8))), fill=ST3)
    # the same fern on both halves, mirrored about the split
    for (x, y, a) in ((48, 94, -1.9), (56, 88, -2.4)):
        fern(d, random.Random(int(x)), left, x, y, a, 10, mirror=128)
    return im


save(a(), 'DendritesA')
save(b(), 'DendritesB')
save(c(), 'DendritesC')
print('ok')
