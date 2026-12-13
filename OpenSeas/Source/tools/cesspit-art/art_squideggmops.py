# Round 325 of the perfect cesspit: squid egg mops on the twilight shelves, three ways (Graphic_Random). 1x1.
#   SquidEggMops/SquidEggMopsA.png  a mop of finger-long egg capsules, translucent and pale, anchored at one point and fanned out.
#   SquidEggMops/SquidEggMopsB.png  two mops grown together, the capsules gone cloudy with the young showing dark in them.
#   SquidEggMops/SquidEggMopsC.png  a mop spent: capsules torn open and limp, a few with their young still in, the rest empty.
#   python art_squideggmops.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'SquidEggMops')
S = 4
OL = (28, 34, 44, 255)
C1, C2, C3 = (196, 212, 220, 200), (228, 238, 242, 220), (160, 178, 190, 200)
CL1, CL2 = (214, 206, 190, 230), (236, 230, 216, 240)
SPENT = (176, 180, 176, 170)
EMB, EYE = (120, 72, 80, 255), (30, 24, 28, 255)
ANC = (90, 84, 70, 255)
SH = (0, 0, 0, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def capsule_pts(x0, y0, ang, l, w, bend, limp=0.0):
    """a capsule as a polygon: a rounded finger from the anchor outward, swelling then tapering"""
    left, right = [], []
    n = 12
    for i in range(n + 1):
        t = i / n
        a = ang + bend * t + limp * t * t
        cx = x0 + sum(math.cos(ang + bend * (k / n) + limp * (k / n) ** 2) * l / n for k in range(i))
        cy = y0 + sum(math.sin(ang + bend * (k / n) + limp * (k / n) ** 2) * l / n for k in range(i))
        hw = w * 0.5 * (0.35 + 0.65 * math.sin(min(1.0, t * 1.15) * math.pi * 0.5)) * (1.0 - max(0, t - 0.85) * 3)
        nx, ny = -math.sin(a), math.cos(a)
        left.append((cx + nx * hw, cy + ny * hw)); right.append((cx - nx * hw, cy - ny * hw))
    tipx, tipy = left[-1][0] / 2 + right[-1][0] / 2, left[-1][1] / 2 + right[-1][1] / 2
    return left + [(tipx, tipy)] + right[::-1], (tipx, tipy)


def squash(pts, ay, k=0.55):
    return [(x, ay + (y - ay) * k) for (x, y) in pts]


def mop(d, rnd, ax, ay, n, l=(34, 46), w=9.0, fill=(C1, C2), embryos=0.0, spent=0.0, rad=7.0):
    """a tangle of capsules from several anchor points close together; each capsule drawn whole (outline then fill)
    in a shuffled order so they lie over one another every which way, wavy, some reared up toward us"""
    d.ellipse(sc([(ax - l[1] * 1.05, ay - l[1] * 0.4), (ax + l[1] * 1.05, ay + l[1] * 0.55)]), fill=SH)
    order = []
    for k in range(n):
        ang = rnd.uniform(-math.pi, math.pi)
        ox, oy = ax + rnd.uniform(-rad, rad), ay + rnd.uniform(-rad * 0.5, rad * 0.5)
        ll = rnd.uniform(*l)
        sp = rnd.random() < spent
        rear = rnd.uniform(0.45, 0.9)
        poly, tip = capsule_pts(ox, oy, ang, ll * (0.8 if sp else 1.0), w * (0.7 if sp else 1.0), rnd.uniform(-0.7, 0.7),
                                rnd.choice((-0.7, 0.7)) if sp else 0.0)
        poly = [(x, oy + (y - oy) * rear) for (x, y) in poly]
        tip = (tip[0], oy + (tip[1] - oy) * rear)
        order.append((rnd.random() + (0.5 if math.sin(ang) > 0 else 0), poly, tip, sp, rnd.random() < embryos, ox, oy))
    order.sort(key=lambda q: q[0])
    for (_, poly, tip, sp, emb, ox, oy) in order:
        d.polygon(sc(poly), fill=OL)
        d.line(sc(poly + [poly[0]]), fill=OL, width=int(2.4 * S))
        d.polygon(sc(poly), fill=SPENT if sp else fill[0])
        if sp:
            continue
        m = len(poly) // 2
        d.line(sc(poly[2:m - 2]), fill=fill[1], width=int(1.6 * S))
        if emb:
            ex, ey = ox + (tip[0] - ox) * 0.62, oy + (tip[1] - oy) * 0.62
            d.ellipse(sc([(ex - 2.0, ey - 1.6), (ex + 2.0, ey + 1.6)]), fill=EMB)
            d.ellipse(sc([(ex - 0.8, ey - 0.8), (ex + 0.4, ey + 0.4)]), fill=EYE)


def a():
    im, d = new(); rnd = random.Random(51)
    mop(d, rnd, 64, 70, 26)
    return im


def b():
    im, d = new(); rnd = random.Random(52)
    mop(d, rnd, 44, 56, 16, l=(24, 32), fill=(CL1, CL2), embryos=0.75, rad=5)
    mop(d, rnd, 82, 80, 18, l=(26, 34), fill=(CL1, CL2), embryos=0.75, rad=5)
    return im


def c():
    im, d = new(); rnd = random.Random(53)
    mop(d, rnd, 64, 70, 22, l=(30, 42), spent=0.55, embryos=0.5, fill=(CL1, CL2))
    return im


save(a(), 'SquidEggMopsA')
save(b(), 'SquidEggMopsB')
save(c(), 'SquidEggMopsC')
print('ok')
