# Round 374 of the perfect cesspit, the kraken's garden: shed sucker rings. 128x128.
#   ShedSuckerRings/ShedSuckerRings{A,B,C}.png   the horny rings that line the kraken's suckers, shed as the arms
#   rub along the floor and lying where they fell: pale horn, toothed all round the inside, the silt showing through
#   the middle; big ones as wide as a plate, small ones like bracelets, some cracked through, one still with a rag of
#   pink skin on it, half sunk in the silt. A: three big. B: a scatter of small. C: one huge and two small.
#   python art_suckerrings.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OUT = os.path.join(D, 'ShedSuckerRings')
os.makedirs(OUT, exist_ok=True)
HORN, HORN2, HORN3 = (228, 214, 172, 255), (196, 178, 132, 255), (246, 238, 206, 255)
OL = (52, 40, 32, 255)
SKIN = (214, 118, 124, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(OUT, name + '.png'))


def ell(cx, cy, rx, ry, a0=0.0, a1=2 * math.pi, n=60):
    return [(cx + math.cos(a0 + (a1 - a0) * k / n) * rx, cy + math.sin(a0 + (a1 - a0) * k / n) * ry) for k in range(n + 1)]


def ring(im, cx, cy, r, rnd, broken=False, skin=False, sunk=0.0):
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0))
    d = ImageDraw.Draw(lay)
    ry = r * 0.78
    w = r * 0.28
    gap0 = rnd.uniform(0, 2 * math.pi) if broken else 0.0
    gap = 0.55 if broken else 0.0
    # shadow
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(sh).ellipse(sc([(cx - r + 1.5, cy - ry + 2.5), (cx + r + 1.5, cy + ry + 2.5)]), fill=(10, 10, 16, 110))
    ImageDraw.Draw(sh).ellipse(sc([(cx - r + w + 1.5, cy - ry + w * 0.78 + 2.5), (cx + r - w + 1.5, cy + ry - w * 0.78 + 2.5)]), fill=(0, 0, 0, 0))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(1.5 * S)))
    # the band: outer ellipse arc and inner arc joined, a gap cut if cracked
    a0, a1 = gap0 + gap / 2, gap0 + 2 * math.pi - gap / 2
    outer = ell(cx, cy, r, ry, a0, a1)
    inner = ell(cx, cy, r - w, ry - w * 0.78, a1, a0)
    d.polygon(sc(outer + inner), fill=HORN, outline=OL)
    # the rim's top lit, the far inside wall in shade
    if not broken:
        d.line(sc(ell(cx, cy, r - w * 0.35, ry - w * 0.27, math.pi * 1.1, math.pi * 1.9, 30)), fill=HORN3, width=int(1.2 * S))
        d.line(sc(ell(cx, cy, r - w * 0.85, ry - w * 0.66, math.pi * 1.05, math.pi * 1.95, 30)), fill=HORN2, width=int(1.4 * S))
    # the teeth round the inner edge, pointing in
    nt = int(10 + r * 0.9)
    for k in range(nt):
        a = k / nt * 2 * math.pi
        if broken and abs(((a - gap0 + math.pi) % (2 * math.pi)) - math.pi) < gap / 2 + 0.15: continue
        ri, ryi = r - w, ry - w * 0.78
        bx, by = cx + math.cos(a) * ri, cy + math.sin(a) * ryi
        da = math.pi / nt * 0.8
        tip = (cx + math.cos(a) * (ri - w * 0.75), cy + math.sin(a) * (ryi - w * 0.6))
        p1 = (cx + math.cos(a - da) * ri, cy + math.sin(a - da) * ryi)
        p2 = (cx + math.cos(a + da) * ri, cy + math.sin(a + da) * ryi)
        d.polygon(sc([p1, tip, p2]), fill=HORN3, outline=OL)
    if skin:
        a = rnd.uniform(0.2, 1.2)
        sx, sy = cx + math.cos(a) * r, cy + math.sin(a) * ry
        d.polygon(sc([(sx - 3, sy - 2), (sx + 4, sy - 3), (sx + 7, sy + 1), (sx + 3, sy + 4), (sx - 2, sy + 3)]), fill=SKIN, outline=(120, 50, 60, 255))
    if sunk > 0:
        a = np.array(lay).astype(float)
        yy = np.mgrid[0:a.shape[0], 0:a.shape[1]][0] / S
        f = np.clip(1 - (yy - (cy + ry * (1 - 2 * sunk))) / (ry * 0.5), 0.15, 1)
        a[:, :, 3] *= f
        lay = Image.fromarray(a.astype('uint8'), 'RGBA')
    im.alpha_composite(lay)


def make(name, seed, rings):
    rnd = random.Random(seed)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    for (cx, cy, r, br, sk, su) in rings:
        ring(im, cx, cy, r, rnd, br, sk, su)
    save(im, name)


make('ShedSuckerRingsA', 141, [(38, 44, 22, False, True, 0.0), (86, 52, 19, True, False, 0.0), (62, 92, 20, False, False, 0.3)])
make('ShedSuckerRingsB', 142, [(34, 36, 11, False, False, 0.0), (66, 30, 9, True, False, 0.0), (94, 48, 12, False, True, 0.0), (44, 76, 12, False, False, 0.35), (80, 88, 10, True, False, 0.0), (102, 96, 8, False, False, 0.0)])
make('ShedSuckerRingsC', 143, [(58, 60, 34, True, True, 0.2), (102, 30, 11, False, False, 0.0), (24, 102, 10, False, False, 0.0)])
print('ok')
