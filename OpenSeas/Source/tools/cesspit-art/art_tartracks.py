# Round 369 of the perfect cesspit, the tar pits: tarry tracks. 128x128.
#   TarTracks/TarTracks{A,B,C}.png   footprints in black pitch walked out across the dust from a pit's lip: thick and
#   glossy where the feet came out of the tar, thinning and breaking up as the pitch wore off them, and gone. A: a big
#   beast's splayed three-toed prints. B: a skimmer's boots, and a dog's paws wandering beside them. C: a bird's.
#   python art_tartracks.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OUT = os.path.join(D, 'TarTracks')
os.makedirs(OUT, exist_ok=True)
TAR = (22, 18, 16)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(OUT, name + '.png'))


K = 1.7


def rot(pts, cx, cy, a):
    c, s = math.cos(a), math.sin(a)
    return [(cx + K * (x * c - y * s), cy + K * (x * s + y * c)) for (x, y) in pts]


def blob(d, pts, alpha):
    d.polygon(sc(pts), fill=TAR + (alpha,))


def beast(d, x, y, a, f, rnd):
    # a splayed three-toed print: a pad and three toes
    al = int(255 * f)
    pad = [(math.cos(t) * 3.2, math.sin(t) * 2.6 + 1.5) for t in [i * math.pi / 6 for i in range(12)]]
    blob(d, rot(pad, x, y, a), al)
    for k, ang in enumerate((-0.55, 0, 0.55)):
        toe = [(math.cos(t) * 1.2 + math.sin(ang) * 5.5, math.sin(t) * 2 - math.cos(ang) * 5.5) for t in [i * math.pi / 5 for i in range(10)]]
        if rnd.random() < f + 0.3: blob(d, rot(toe, x, y, a), al)


def boot(d, x, y, a, f, rnd):
    al = int(255 * f)
    sole = [(-1.8, 4), (1.8, 4), (2.2, 0), (2.2, -3), (1.4, -5), (-1.4, -5), (-2.2, -3), (-2.2, 0)]
    blob(d, rot(sole, x, y, a), al)


def paw(d, x, y, a, f, rnd):
    al = int(255 * f)
    blob(d, rot([(math.cos(t) * 1.4, math.sin(t) * 1.2 + 0.6) for t in [i * math.pi / 5 for i in range(10)]], x, y, a), al)
    for ang in (-0.7, -0.25, 0.25, 0.7):
        tx, ty = math.sin(ang) * 2.4, -math.cos(ang) * 2.4
        blob(d, rot([(tx + math.cos(t) * 0.6, ty + math.sin(t) * 0.6) for t in [i * math.pi / 4 for i in range(8)]], x, y, a), al)


def bird(d, x, y, a, f, rnd):
    al = int(255 * f)
    for ang in (-0.6, 0, 0.6):
        p = rot([(0, 0), (math.sin(ang) * 4, -math.cos(ang) * 4)], x, y, a)
        d.line(sc(p), fill=TAR + (al,), width=int(1.6 * S))
    p = rot([(0, 0), (0, 2)], x, y, a)
    d.line(sc(p), fill=TAR + (al,), width=int(1.6 * S))


def trail(d, maker, x0, y0, x1, y1, step, gap, rnd, start=1.0):
    L = math.hypot(x1 - x0, y1 - y0)
    a = math.atan2(y1 - y0, x1 - x0) + math.pi / 2
    n = int(L / step)
    for i in range(n):
        u = i / max(1, n - 1)
        f = start * (1 - u) ** 1.2
        if f < 0.12 or rnd.random() > f + 0.25: continue
        side = -1 if i % 2 else 1
        cx = x0 + (x1 - x0) * u + math.cos(a) * gap * side
        cy = y0 + (y1 - y0) * u + math.sin(a) * gap * side
        maker(d, cx, cy, a - math.pi / 2 + math.pi / 2 + rnd.uniform(-0.15, 0.15), f, rnd)


def make(name, seed, trails):
    rnd = random.Random(seed)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # a smear of pitch where they came out
    x0, y0 = trails[0][1], trails[0][2]
    d.ellipse(sc([(x0 - 13, y0 - 7), (x0 + 13, y0 + 7)]), fill=TAR + (210,))
    for (m, a0, b0, a1, b1, st, g) in trails: trail(d, m, a0, b0, a1, b1, st, g, rnd)
    im = im.filter(ImageFilter.GaussianBlur(0.4 * S))
    d = ImageDraw.Draw(im)
    # gloss on the thickest
    d.ellipse(sc([(x0 - 5, y0 - 3), (x0 - 1, y0 - 1.6)]), fill=(150, 140, 130, 150))
    save(im, name)


make('TarTracksA', 81, [(beast, 18, 106, 108, 18, 14, 7)])
make('TarTracksB', 82, [(boot, 20, 102, 104, 24, 11, 4), (paw, 32, 110, 114, 52, 8, 2.6)])
make('TarTracksC', 83, [(bird, 20, 98, 112, 40, 8, 2.6), (bird, 30, 110, 92, 14, 8, 2.6)])
print('ok')
