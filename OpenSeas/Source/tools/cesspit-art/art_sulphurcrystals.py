# Round 380 of the perfect cesspit, the sulphur springs: sulphur druses. 128x128.
#   SulphurDruses/SulphurDruses{A,B,C}.png   where a vent's breath has been seeping up through a crack in the flats for
#   years, the sulphur has grown out of the crack as crystals: a pale crusted patch split by a dark crack, and along it
#   clusters of bright lemon-yellow crystals, each a long double point with a lit face and a shadowed face, the biggest
#   as long as a finger. A: one long crack, crystals all along it. B: a forked crack, a dense cluster at the fork.
#   C: a small round druse, crystals pointing out of a hollow.
#   python art_sulphurcrystals.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
N = 128 * S
OUT = os.path.join(D, 'SulphurDruses')
os.makedirs(OUT, exist_ok=True)
CRUST, CRUST2 = (222, 218, 190, 255), (190, 182, 140, 255)
CRACK = (54, 44, 26, 255)
LIT, MID, DARK = (255, 244, 120, 255), (236, 206, 40, 255), (170, 130, 20, 255)
OL = (60, 44, 10, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(OUT, name + '.png'))


def crust(im, pts, rnd, r0=13):
    # a pale crusted patch round the crack, ragged at the edge
    m = Image.new('L', (N, N), 0)
    md = ImageDraw.Draw(m)
    for x, y in pts:
        r = r0 * rnd.uniform(0.8, 1.2)
        md.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=255)
    m = m.filter(ImageFilter.GaussianBlur(3 * S)).point(lambda v: 255 if v > 110 else 0)
    layer = Image.new('RGBA', (N, N), CRUST)
    layer.putalpha(m.filter(ImageFilter.GaussianBlur(1.2 * S)))
    im.alpha_composite(layer)
    d = ImageDraw.Draw(im)
    for k in range(260):
        x, y = rnd.uniform(0, 128), rnd.uniform(0, 128)
        if m.getpixel((int(x * S), int(y * S))) < 200: continue
        r = rnd.uniform(0.6, 1.8)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=CRUST2 if k % 3 else (232, 226, 170, 255))


def crack(d, pts):
    d.line(sc(pts), fill=CRACK, width=int(2.6 * S), joint='curve')
    d.line(sc(pts), fill=(30, 24, 14, 255), width=int(1.0 * S), joint='curve')


def crystal(d, x, y, ang, L, w):
    # a double point (a bipyramid seen side-on), lit on one face and shadowed on the other
    ux, uy = math.cos(ang), math.sin(ang)
    vx, vy = -uy, ux
    tip = (x + ux * L, y + uy * L)
    base = (x - ux * L * 0.25, y - uy * L * 0.25)
    sh = (x + ux * L * 0.45, y + uy * L * 0.45)
    a = (sh[0] + vx * w, sh[1] + vy * w)
    b = (sh[0] - vx * w, sh[1] - vy * w)
    d.polygon(sc([base, a, tip, b]), fill=OL)
    pad = 0.75
    a2 = (sh[0] + vx * (w - pad), sh[1] + vy * (w - pad))
    b2 = (sh[0] - vx * (w - pad), sh[1] - vy * (w - pad))
    tip2 = (x + ux * (L - pad * 1.4), y + uy * (L - pad * 1.4))
    base2 = (x - ux * (L * 0.25 - pad), y - uy * (L * 0.25 - pad))
    lit_side = vy < 0   # the face towards the top of the picture takes the light
    d.polygon(sc([base2, a2, sh, tip2]), fill=LIT if lit_side else DARK)
    d.polygon(sc([base2, b2, sh, tip2]), fill=DARK if lit_side else LIT)
    d.line(sc([base2, tip2]), fill=MID, width=int(0.8 * S))
    # a glint near the tip
    gx, gy = x + ux * L * 0.7, y + uy * L * 0.7
    d.ellipse(sc([(gx - 0.7, gy - 0.7), (gx + 0.7, gy + 0.7)]), fill=(255, 255, 230, 255))


def cluster(d, x, y, n, rnd, spread, Lmin, Lmax, out_from=None):
    items = []
    for k in range(n):
        if out_from is None:
            ang = rnd.uniform(-math.pi, 0) if rnd.random() < 0.8 else rnd.uniform(0, math.pi)
        else:
            ang = math.atan2(y - out_from[1], x - out_from[0]) + rnd.uniform(-1.0, 1.0)
        px, py = x + rnd.uniform(-spread, spread), y + rnd.uniform(-spread * 0.6, spread * 0.6)
        L = rnd.uniform(Lmin, Lmax)
        items.append((py, px, ang, L, L * rnd.uniform(0.22, 0.3)))
    for py, px, ang, L, w in sorted(items):      # back to front
        crystal(d, px, py, ang, L, w)


def path(p0, p1, n, rnd, wob):
    pts = []
    for i in range(n):
        t = i / (n - 1)
        pts.append((p0[0] + (p1[0] - p0[0]) * t + rnd.uniform(-wob, wob), p0[1] + (p1[1] - p0[1]) * t + rnd.uniform(-wob, wob)))
    return pts


def A():
    rnd = random.Random(3801)
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    line = path((20, 84), (108, 44), 9, rnd, 3)
    crust(im, line, rnd, 17)
    d = ImageDraw.Draw(im)
    crack(d, line)
    for i in range(1, len(line) - 1):
        x, y = line[i]
        cluster(d, x, y, rnd.randint(3, 5), rnd, 5, 10, 21 if i in (3, 5) else 16)
    return im


def B():
    rnd = random.Random(3802)
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    fork = (62, 70)
    arms = [path((16, 96), fork, 5, rnd, 2.5), path(fork, (110, 40), 6, rnd, 2.5), path(fork, (72, 18), 5, rnd, 2.5)]
    crust(im, [q for a in arms for q in a], rnd, 13)
    d = ImageDraw.Draw(im)
    for a in arms: crack(d, a)
    for a in arms:
        for i in range(1, len(a) - 1):
            x, y = a[i]
            cluster(d, x, y, rnd.randint(2, 4), rnd, 4, 9, 15)
    cluster(d, fork[0], fork[1], 11, rnd, 8, 13, 24)
    return im


def C():
    rnd = random.Random(3803)
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    c = (64, 66)
    crust(im, [c, (c[0] - 8, c[1] + 4), (c[0] + 8, c[1] - 4), (c[0] + 4, c[1] + 8)], rnd, 26)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(c[0] - 15, c[1] - 11), (c[0] + 15, c[1] + 11)]), fill=CRACK)
    d.ellipse(sc([(c[0] - 12, c[1] - 8), (c[0] + 12, c[1] + 8)]), fill=(84, 66, 30, 255))
    # crystals pointing up and out of the hollow, all round its rim, the back ones first
    items = []
    for k in range(16):
        a = 2 * math.pi * k / 16 + rnd.uniform(-0.15, 0.15)
        x, y = c[0] + 12 * math.cos(a), c[1] + 8 * math.sin(a)
        items.append((y, x, a + rnd.uniform(-0.35, 0.35), rnd.uniform(14, 26)))
    for y, x, a, L in sorted(items):
        crystal(d, x, y, a, L, L * rnd.uniform(0.22, 0.28))
    cluster(d, c[0], c[1] + 1, 5, rnd, 4, 10, 16)
    return im


save(A(), 'SulphurDrusesA')
save(B(), 'SulphurDrusesB')
save(C(), 'SulphurDrusesC')
