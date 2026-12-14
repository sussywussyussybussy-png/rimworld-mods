# Round 364 of the perfect cesspit, the hollow moon: glass bead halos. 128x128.
#   BeadHalo/BeadHalo{A,B,C}.png   an old fire-fountain vent out on the dark seas, a little cone with a black throat,
#   and round it the glass it sprayed when it was alive, orange beads and black, lying on the grey in a halo that thins
#   outwards. A: one round vent. B: a fissure, a short crack with the beads in a long oval. C: two small vents, halos met.
#   python art_beadhalo.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OUT = os.path.join(D, 'BeadHalo')
os.makedirs(OUT, exist_ok=True)
OL = (34, 30, 30, 255)
ORANGE = [(226, 124, 44), (238, 150, 60), (204, 98, 36), (246, 176, 82)]
BLACK = [(34, 32, 36), (48, 44, 50), (24, 24, 28)]


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(OUT, name + '.png'))


def draw(name, vents, seed):
    # vents: (x, y, rx, ry, angle) - the cone; the halo is that ellipse scaled up
    rnd = random.Random(seed)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    # the dust tinted where the beads lie thickest
    tint = Image.new('RGBA', im.size, (0, 0, 0, 0))
    td = ImageDraw.Draw(tint)
    for (x, y, rx, ry, a) in vents:
        for k in range(6, 0, -1):
            f = k / 6.0
            td.ellipse(sc([(x - rx * 3.5 * f, y - ry * 3.5 * f), (x + rx * 3.5 * f, y + ry * 3.5 * f)]), fill=(196, 112, 50, int(26 * (1.2 - f))))
    im.alpha_composite(tint.filter(ImageFilter.GaussianBlur(5 * S)))
    d = ImageDraw.Draw(im)
    # the beads: thick near the cone, thinning out
    for (x, y, rx, ry, a) in vents:
        n = int(260 * (rx * ry) / 64.0) + 120
        for i in range(n):
            t = rnd.uniform(0, 2 * math.pi)
            u = min(1.0, abs(rnd.gauss(0, 0.45))) * 0.85 + 0.27
            bx, by = x + math.cos(t) * rx * 3.5 * u, y + math.sin(t) * ry * 3.5 * u
            if not (5 < bx < 123 and 5 < by < 123): continue
            r = rnd.choice((0.55, 0.7, 0.85, 1.05)) * (1.2 - 0.4 * u)
            col = rnd.choice(ORANGE) if rnd.random() < 0.62 else rnd.choice(BLACK)
            d.ellipse(sc([(bx - r, by - r), (bx + r, by + r)]), fill=col + (255,))
            if r > 0.7: d.ellipse(sc([(bx - r * 0.55, by - r * 0.6), (bx - r * 0.1, by - r * 0.15)]), fill=(255, 246, 224, 230))
    # the cones: low, grey with an orange crust, the throat black
    for (x, y, rx, ry, a) in vents:
        d.ellipse(sc([(x - rx - 1, y - ry + 1.6), (x + rx + 1, y + ry + 3)]), fill=(20, 18, 20, 90))
        d.ellipse(sc([(x - rx, y - ry), (x + rx, y + ry)]), fill=(132, 118, 108, 255), outline=OL, width=int(1.5 * S))
        d.ellipse(sc([(x - rx * 0.8, y - ry * 0.85), (x + rx * 0.8, y + ry * 0.5)]), fill=(168, 112, 70, 255))
        d.ellipse(sc([(x - rx * 0.5, y - ry * 0.5), (x + rx * 0.5, y + ry * 0.45)]), fill=(22, 20, 24, 255), outline=(90, 60, 44, 255), width=S)
        for i in range(10):
            t = i / 10.0 * 2 * math.pi
            bx, by = x + math.cos(t) * rx * 0.72, y + math.sin(t) * ry * 0.66
            d.ellipse(sc([(bx - 0.8, by - 0.8), (bx + 0.8, by + 0.8)]), fill=(232, 140, 56, 255))
    save(im, name)


draw('BeadHaloA', [(64, 62, 11, 9, 0)], 41)
draw('BeadHaloB', [(64, 64, 16, 6, 0)], 42)
draw('BeadHaloC', [(44, 50, 8.5, 7, 0), (84, 78, 7, 6, 0)], 43)
print('ok')
