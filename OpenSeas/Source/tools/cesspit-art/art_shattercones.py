# Round 377 of the perfect cesspit, the fallen stars: shatter cones. 128x128.
#   ShatterCones/ShatterCones{A,B,C}.png   where a star came down the rock under it broke in cones: the dust has blown
#   off a slab of the floor beside a crater, and in it the fractures show, nested cones striped from the point outwards
#   like horses' tails, all pointing back up the way the star came. A: one big cone and two small ones in a slab.
#   B: a cluster of cones packed side by side. C: a cone split along its length, the two halves a little apart.
#   python art_shattercones.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OUT = os.path.join(D, 'ShatterCones')
os.makedirs(OUT, exist_ok=True)
ROCK, ROCK2, ROCK3 = (62, 64, 72, 255), (88, 90, 100, 255), (120, 122, 134, 255)
GROOVE, RIDGE = (30, 31, 38, 255), (150, 152, 166, 255)
OL = (22, 22, 28, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(OUT, name + '.png'))


def slab(d, cx, cy, rx, ry, rnd, n=11):
    pts = []
    for k in range(n):
        a = k / n * 2 * math.pi + rnd.uniform(-0.15, 0.15)
        r = rnd.uniform(0.82, 1.08)
        pts.append((cx + math.cos(a) * rx * r, cy + math.sin(a) * ry * r))
    d.polygon(sc([(x + 1.2, y + 1.6) for x, y in pts]), fill=(14, 14, 20, 110))
    d.polygon(sc(pts), fill=ROCK, outline=OL)
    for k in range(n):       # a thin bright broken edge on the lit side
        a = k / n * 2 * math.pi
        if math.sin(a) < -0.2:
            p, q = pts[k], pts[(k + 1) % n]
            d.line(sc([p, q]), fill=ROCK3, width=S)
    return pts


def cone(d, ax, ay, ang, length, spread, rnd, lines=9, face=None):
    # the point at (ax, ay); the cone opens along ang
    ux, uy = math.cos(ang), math.sin(ang)
    vx, vy = -uy, ux
    half = math.tan(spread)
    bx, by = ax + ux * length, ay + uy * length
    body = [(ax, ay), (bx + vx * length * half, by + vy * length * half),
            (bx + ux * length * 0.08, by + uy * length * 0.08), (bx - vx * length * half, by - vy * length * half)]
    d.polygon(sc(body), fill=face or ROCK2, outline=OL)
    # horsetail striations: lines from near the point fanning out, each a groove beside a ridge
    for k in range(lines):
        t = (k + 0.5) / lines * 2 - 1
        s0 = rnd.uniform(0.05, 0.3)
        p0 = (ax + ux * length * s0 + vx * length * half * t * s0, ay + uy * length * s0 + vy * length * half * t * s0)
        e = rnd.uniform(0.8, 1.0)
        p1 = (ax + ux * length * e + vx * length * half * t * e * 0.97, ay + uy * length * e + vy * length * half * t * e * 0.97)
        mid = ((p0[0] + p1[0]) / 2 + vx * rnd.uniform(-0.4, 0.4), (p0[1] + p1[1]) / 2 + vy * rnd.uniform(-0.4, 0.4))
        d.line(sc([p0, mid, p1]), fill=GROOVE, width=S)
        d.line(sc([(p0[0] + 0.5 * vx, p0[1] + 0.5 * vy + 0.4), (mid[0] + 0.5 * vx, mid[1] + 0.5 * vy + 0.4), (p1[0] + 0.5 * vx, p1[1] + 0.5 * vy + 0.4)]), fill=RIDGE, width=max(1, S // 2))
    # the nested cone behind: an arc across the open end
    for f in (0.55, 0.85):
        w = length * half * f
        cxp, cyp = ax + ux * length * f, ay + uy * length * f
        d.line(sc([(cxp + vx * w, cyp + vy * w), (cxp + ux * 1.6, cyp + uy * 1.6), (cxp - vx * w, cyp - vy * w)]), fill=GROOVE, width=S, joint='curve')
    d.ellipse(sc([(ax - 0.9, ay - 0.9), (ax + 0.9, ay + 0.9)]), fill=ROCK3)


def grit(d, rnd, n, cx, cy, r):
    for _ in range(n):
        a = rnd.uniform(0, 2 * math.pi); q = r * math.sqrt(rnd.random())
        x, y = cx + math.cos(a) * q, cy + math.sin(a) * q
        s = rnd.uniform(0.3, 0.8)
        d.ellipse(sc([(x - s, y - s), (x + s, y + s)]), fill=rnd.choice([ROCK3, GROOVE, (170, 172, 186, 255)]))


def make(name, seed, fn):
    rnd = random.Random(seed)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    fn(d, rnd)
    save(im, name)


def A(d, rnd):
    slab(d, 64, 66, 50, 42, rnd)
    cone(d, 30, 44, math.radians(22), 62, math.radians(19), rnd, 13)
    cone(d, 40, 86, math.radians(-8), 30, math.radians(20), rnd, 7)
    cone(d, 76, 26, math.radians(50), 24, math.radians(22), rnd, 6)
    grit(d, rnd, 26, 64, 66, 46)


def B(d, rnd):
    slab(d, 64, 64, 48, 46, rnd, 13)
    for k in range(6):
        y = 30 + k * 12 + rnd.uniform(-2, 2)
        cone(d, 30 + rnd.uniform(-2, 2), y, math.radians(rnd.uniform(-12, 12)), rnd.uniform(32, 50), math.radians(rnd.uniform(14, 18)), rnd, 7,
             face=ROCK2 if k % 2 else (80, 82, 92, 255))
    grit(d, rnd, 18, 64, 64, 44)


def C(d, rnd):
    slab(d, 62, 66, 46, 40, rnd)
    ang = math.radians(30)
    ux, uy = math.cos(ang), math.sin(ang)
    vx, vy = -uy, ux
    for side in (-1, 1):
        ax, ay = 30 + vx * side * 4, 46 + vy * side * 4
        cone(d, ax, ay, ang + side * math.radians(4), 54, math.radians(10), rnd, 6)
    d.line(sc([(30 + ux * 4, 46 + uy * 4), (30 + ux * 56, 46 + uy * 56)]), fill=(14, 14, 18, 255), width=3 * S)
    cone(d, 84, 34, math.radians(110), 20, math.radians(20), rnd, 5)
    grit(d, rnd, 22, 62, 66, 42)


make('ShatterConesA', 3771, A)
make('ShatterConesB', 3772, B)
make('ShatterConesC', 3773, C)
