# Round 326 of the perfect cesspit: tear salt crusted in the creases of the open eye's lids, three ways (Graphic_Random). 1x1.
#   TearSalt/TearSaltA.png  a crust of salt along a crease of the skin, small square crystals stacked in it.
#   TearSalt/TearSaltB.png  the tide-mark of a tear that dried where it stood: a ring of salt round a stain, a tail behind it.
#   TearSalt/TearSaltC.png  a heap of crystals round a tear still standing wet in the middle of them.
#   python art_tearsalt.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'TearSalt')
S = 4
OL = (52, 34, 34, 255)
X1, X2, X3 = (226, 222, 214, 255), (250, 248, 242, 255), (190, 184, 178, 255)
CREASE = (120, 72, 66, 150)
STAIN = (170, 128, 112, 110)
WET, WET2, WET3 = (178, 208, 220, 230), (226, 242, 248, 255), (120, 160, 178, 230)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def crystal(d, x, y, r, rnd):
    """a small salt cube seen from above and a little in front: a lit top face and a shaded front"""
    a = rnd.uniform(-0.5, 0.5)
    ca, sa = math.cos(a), math.sin(a)
    top = [(x + (-r) * ca - (-r * 0.6) * sa, y + (-r) * sa * 0.6 + (-r * 0.6) * ca - r * 0.5),
           (x + r * ca - (-r * 0.6) * sa, y + r * sa * 0.6 + (-r * 0.6) * ca - r * 0.5),
           (x + r * ca - (r * 0.6) * sa, y + r * sa * 0.6 + (r * 0.6) * ca - r * 0.5),
           (x + (-r) * ca - (r * 0.6) * sa, y + (-r) * sa * 0.6 + (r * 0.6) * ca - r * 0.5)]
    front = [top[3], top[2], (top[2][0], top[2][1] + r * 0.9), (top[3][0], top[3][1] + r * 0.9)]
    d.polygon(sc(front), fill=X3, outline=OL, width=int(1.1 * S))
    d.polygon(sc(top), fill=X1, outline=OL, width=int(1.1 * S))
    d.line(sc([top[0], top[1]]), fill=X2, width=int(0.9 * S))


def crust(d, rnd, pts, n, rmin=3.2, rmax=6.0, spread=4.0):
    cr = []
    for i in range(n):
        t = rnd.random()
        k = min(len(pts) - 2, int(t * (len(pts) - 1)))
        f = t * (len(pts) - 1) - k
        x = pts[k][0] + (pts[k + 1][0] - pts[k][0]) * f + rnd.uniform(-spread, spread)
        y = pts[k][1] + (pts[k + 1][1] - pts[k][1]) * f + rnd.uniform(-spread * 0.6, spread * 0.6)
        cr.append((y, x, rnd.uniform(rmin, rmax)))
    cr.sort()
    for (y, x, r) in cr:
        crystal(d, x, y, r, rnd)


def a():
    im, d = new(); rnd = random.Random(21)
    line = [(16, 78), (40, 70), (64, 66), (88, 68), (112, 76)]
    d.line(sc(line), fill=CREASE, width=int(9 * S), joint='curve')
    d.line(sc(line), fill=(96, 56, 52, 200), width=int(2 * S), joint='curve')
    # a white film of salt along the crease, then the crystals stacked in it
    d.line(sc(line[1:-1]), fill=(236, 232, 224, 160), width=int(14 * S), joint='curve')
    crust(d, rnd, line[1:-1], 20)
    crust(d, rnd, line, 8, 2.0, 3.2, 5)
    return im


def b():
    im, d = new(); rnd = random.Random(22)
    # the tail where the tear ran, then the round of it where it stopped and dried
    tail = [(64, 22), (62, 40), (64, 58), (63, 70)]
    d.line(sc(tail), fill=STAIN, width=int(10 * S), joint='curve')
    d.line(sc(tail), fill=(236, 232, 224, 120), width=int(3 * S), joint='curve')
    d.ellipse(sc([(36, 62), (92, 102)]), fill=STAIN)
    ring = [(64 + math.cos(t / 30 * 2 * math.pi) * 27, 82 + math.sin(t / 30 * 2 * math.pi) * 19) for t in range(31)]
    d.line(sc(ring), fill=(236, 232, 224, 170), width=int(5 * S), joint='curve')
    crust(d, rnd, ring, 24, 2.6, 4.4, 1.8)
    return im


def c():
    im, d = new(); rnd = random.Random(23)
    d.ellipse(sc([(24, 64), (104, 104)]), fill=(236, 232, 224, 130))
    ring = [(64 + math.cos(t / 24 * 2 * math.pi) * 30, 84 + math.sin(t / 24 * 2 * math.pi) * 17) for t in range(25)]
    back = [q for q in ring if q[1] <= 84]
    crust(d, rnd, back, 12, 3.4, 6.0, 3)
    # the tear, still wet: a lens of water with the light in it
    d.ellipse(sc([(44, 72), (86, 96)]), fill=OL)
    d.ellipse(sc([(46, 74), (84, 94)]), fill=WET)
    d.ellipse(sc([(48, 82), (84, 94)]), fill=WET3)
    d.ellipse(sc([(52, 76), (66, 82)]), fill=WET2)
    front = [q for q in ring if q[1] > 84]
    crust(d, rnd, front, 11, 3.4, 6.0, 3)
    return im


save(a(), 'TearSaltA')
save(b(), 'TearSaltB')
save(c(), 'TearSaltC')
print('ok')
