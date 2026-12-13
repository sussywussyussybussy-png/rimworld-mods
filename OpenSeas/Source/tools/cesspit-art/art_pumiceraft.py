# Round 316 of the perfect cesspit: a pumice raft on the underside, the froth of stone from some far eruption floating
# on the surface overhead, seen from beneath, three ways (Graphic_Random). 1x1.
#   PumiceRaft/PumiceRaftA.png  a close cluster of pale stones, the light coming through between them.
#   PumiceRaft/PumiceRaftB.png  a few big stones months out, bearded with weed and goose barnacles underneath.
#   PumiceRaft/PumiceRaftC.png  a straggling strand of small ones with weed between.
#   python art_pumiceraft.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = os.path.join(sys.argv[1], 'PumiceRaft')
S = 4
OL = (40, 40, 44, 255)
P1, P2, P3 = (176, 174, 166, 255), (210, 208, 198, 255), (130, 128, 124, 255)
HOLE = (92, 90, 90, 255)
WEED, WEED2 = (96, 120, 60, 255), (136, 158, 76, 255)
SHELL, STALK = (236, 232, 220, 255), (70, 50, 46, 255)
LIGHT = (255, 255, 236)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def ripple(im, cx, cy, rx, ry):
    # the bright rings of the surface round the raft
    over = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(over)
    for k, a in ((1.0, 70), (1.18, 40)):
        g.ellipse(sc([(cx - rx * k, cy - ry * k), (cx + rx * k, cy + ry * k)]), outline=LIGHT + (a,), width=int(1.6 * S))
    im.alpha_composite(over.filter(ImageFilter.GaussianBlur(0.8 * S)))


def stone(d, rnd, x, y, r):
    pts = []
    n = 16
    for k in range(n):
        a = 2 * math.pi * k / n
        f = 1 + rnd.uniform(-0.14, 0.14)
        pts.append((x + math.cos(a) * r * f, y + math.sin(a) * r * 0.8 * f))
    d.polygon(sc(pts), fill=P1, outline=OL, width=int(1.3 * S))
    d.ellipse(sc([(x - r * 0.6, y - r * 0.55), (x + r * 0.25, y + r * 0.05)]), fill=P2)
    for k in range(int(r * 1.3)):
        a = rnd.uniform(0, 2 * math.pi); rr = math.sqrt(rnd.random()) * r * 0.75
        hx, hy = x + math.cos(a) * rr, y + math.sin(a) * rr * 0.8
        hs = rnd.uniform(0.5, 1.2)
        d.ellipse(sc([(hx - hs, hy - hs * 0.8), (hx + hs, hy + hs * 0.8)]), fill=HOLE if rnd.random() < 0.7 else P3)


def weed(d, rnd, x, y, n, l=(6, 12)):
    for k in range(n):
        a = rnd.uniform(0, 2 * math.pi); ll = rnd.uniform(*l)
        pts = [(x, y)]
        cx, cy = x, y
        for s in range(3):
            a += rnd.uniform(-0.5, 0.5)
            cx += math.cos(a) * ll / 3; cy += math.sin(a) * ll / 3
            pts.append((cx, cy))
        d.line(sc(pts), fill=OL, width=int(2.6 * S), joint='curve')
        d.line(sc(pts), fill=rnd.choice((WEED, WEED2)), width=int(1.3 * S), joint='curve')


def barnacle(d, x, y, ang):
    ex, ey = x + math.cos(ang) * 7, y + math.sin(ang) * 7
    d.line(sc([(x, y), (ex, ey)]), fill=OL, width=int(3 * S))
    d.line(sc([(x, y), (ex, ey)]), fill=STALK, width=int(1.8 * S))
    d.ellipse(sc([(ex - 2.6, ey - 2.2), (ex + 2.6, ey + 2.2)]), fill=SHELL, outline=OL, width=S)


def a():
    im, d = new(); rnd = random.Random(21)
    ripple(im, 64, 64, 46, 34)
    d = ImageDraw.Draw(im)
    for (x, y, r) in sorted(((46, 48, 10), (70, 44, 12), (90, 58, 9), (40, 72, 11), (64, 66, 13), (86, 82, 10), (56, 88, 9), (30, 54, 6)), key=lambda q: q[1]):
        stone(d, rnd, x, y, r)
    return im


def b():
    im, d = new(); rnd = random.Random(22)
    ripple(im, 64, 66, 48, 34)
    d = ImageDraw.Draw(im)
    # seen from beneath, what hangs under the stones is between us and them
    stone(d, rnd, 44, 62, 17)
    stone(d, rnd, 86, 58, 15)
    stone(d, rnd, 66, 84, 9)
    for (x, y) in ((44, 62), (86, 58)):
        weed(d, rnd, x, y, 5, (8, 15))
    for (x, y, a) in ((38, 60, 2.6), (48, 66, 1.7), (52, 56, 0.6), (82, 54, 3.6), (90, 64, 1.1), (66, 84, 2.0)):
        barnacle(d, x, y, a)
    return im


def c():
    im, d = new(); rnd = random.Random(23)
    ripple(im, 64, 64, 50, 26)
    d = ImageDraw.Draw(im)
    pts = [(22 + k * 12 + rnd.uniform(-3, 3), 70 - math.sin(k * 0.8) * 10 + rnd.uniform(-3, 3)) for k in range(8)]
    for (x, y) in pts: stone(d, rnd, x, y, rnd.uniform(5, 8))
    for (x, y) in pts[::2]: weed(d, rnd, x, y, 3)
    return im


save(a(), 'PumiceRaftA')
save(b(), 'PumiceRaftB')
save(c(), 'PumiceRaftC')
print('ok')
