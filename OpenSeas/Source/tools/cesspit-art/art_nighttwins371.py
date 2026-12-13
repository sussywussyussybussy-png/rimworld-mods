# Round 371 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   TarTracksLit/TarTracksLit{A,B,C}.png      a skimmer's lantern set down where the tracks go, the wet pitch shining in it.
#   RainRingsLit/RainRingsLit{A,B,C}.png      the rain at night: every drop strikes a ring of sea-light, glowing blue-white.
#   SulphurPoolLit/SulphurPoolLit{A,B,C}.png  the molten sulphur burning, as it does at night: low blue flames over the pool.
#   python art_nighttwins371.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (30, 24, 24, 255)
FLAME, FLAME2 = (255, 200, 90, 255), (255, 246, 210, 255)
BRASS, BRASS2 = (214, 170, 80, 255), (160, 120, 50, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def day(name):
    return Image.open(os.path.join(D, name + '.png')).convert('RGBA').resize((128 * S, 128 * S), Image.LANCZOS)


def glowlayer(size, glows, col, blur):
    g = Image.new('RGBA', size, (0, 0, 0, 0))
    d = ImageDraw.Draw(g)
    for (x, y, r, a) in glows: d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col + (a,))
    return g.filter(ImageFilter.GaussianBlur(blur * S))


def save(im, name):
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(D, name + '.png'))


def lantern(d, x, y):
    K = 1.5
    P = lambda pts: sc([(x + u * K, y + v * K) for (u, v) in pts])
    d.rectangle(P([(-4.5, -1), (4.5, 1.5)]), fill=BRASS2, outline=OL, width=S)
    d.rectangle(P([(-3.6, -11), (3.6, -1)]), fill=(255, 238, 200, 255), outline=OL, width=int(1.4 * S))
    d.line(P([(-3.6, -6), (3.6, -6)]), fill=OL[:3] + (120,), width=S)
    d.polygon(P([(-4.6, -11), (4.6, -11), (2, -14), (-2, -14)]), fill=BRASS, outline=OL)
    d.arc(P([(-2.6, -18), (2.6, -12)]), 180, 360, fill=OL, width=int(1.2 * S))
    d.polygon(P([(0, -9.5), (1.6, -5.5), (0, -3), (-1.6, -5.5)]), fill=FLAME)
    d.ellipse(P([(-0.7, -6.2), (0.7, -4.2)]), fill=FLAME2)


for k in ('TarTracksLit', 'RainRingsLit', 'SulphurPoolLit'): os.makedirs(os.path.join(D, k), exist_ok=True)
N = 128 * S
yy, xx = np.mgrid[0:N, 0:N]

# a skimmer's lantern set down beside the tracks; the pitch near it shines with a warm wet gloss
for n, (x, y) in (('A', (50, 112)), ('B', (54, 114)), ('C', (62, 110))):
    d0 = day('TarTracks/TarTracks' + n)
    im = Image.new('RGBA', d0.size, (0, 0, 0, 0))
    im.alpha_composite(glowlayer(d0.size, [(x, y - 8, 30, 190)], (255, 190, 110), 12))
    a = np.array(d0).astype(float)
    lit = np.clip(1 - np.hypot(xx - x * S, yy - (y - 6) * S) / (60 * S), 0, 1)
    dark = (a[:, :, 3] / 255.0) * (a[:, :, 0] < 80)
    for c, add in ((0, 120), (1, 80), (2, 30)): a[:, :, c] = np.clip(a[:, :, c] + lit * dark * add * (0.5 + 0.5 * np.sin(xx * 0.09 + yy * 0.05)), 0, 255)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    lantern(ImageDraw.Draw(im), x, y)
    save(im, 'TarTracksLit/TarTracksLit' + n)

# the rings glowing: the bright crests turn to sea-light, blue-white, with a soft bloom round them
CY = np.array([140, 225, 255.0])
for n in 'ABC':
    d0 = day('RainRings/RainRings' + n)
    a0 = np.array(d0).astype(float)
    bright = (a0[:, :, 0] > 150) * (a0[:, :, 3] / 255.0)
    m = np.array(Image.fromarray((bright * 255).astype('uint8'), 'L').filter(ImageFilter.GaussianBlur(3 * S))).astype(float)
    g = np.zeros(a0.shape)
    g[:, :, :3] = CY
    g[:, :, 3] = np.clip(m * 2.4, 0, 200)
    im = Image.fromarray(g.astype('uint8'), 'RGBA')
    a = a0.copy()
    for c in range(3): a[:, :, c] = a[:, :, c] * (1 - bright) + (CY[c] * 0.6 + 255 * 0.4) * bright
    a[:, :, 3] = np.clip(a[:, :, 3] * (0.6 + 0.6 * bright), 0, 255)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    save(im, 'RainRingsLit/RainRingsLit' + n)

# the sulphur burning: low blue flames standing over the black pools, the crust round them gone blue in their light
for n, seed in (('A', 11), ('B', 12), ('C', 13)):
    rnd = random.Random(seed)
    d0 = day('SulphurPool/SulphurPool' + n)
    a0 = np.array(d0).astype(float)
    pool = ((a0[:, :, 0] < 70) & (a0[:, :, 1] < 70) & (a0[:, :, 3] > 200))
    pm = np.array(Image.fromarray((pool * 255).astype('uint8'), 'L').filter(ImageFilter.GaussianBlur(9 * S))).astype(float) / 255.0
    a = a0.copy()
    crust = (a0[:, :, 3] / 255.0) * (1 - pool) * np.clip(pm * 3, 0, 1)
    for c, k in ((0, -70), (1, -30), (2, 90)): a[:, :, c] = np.clip(a[:, :, c] + crust * k, 0, 255)
    im = Image.new('RGBA', d0.size, (0, 0, 0, 0))
    g = np.zeros(a0.shape); g[:, :, 0], g[:, :, 1], g[:, :, 2] = 80, 130, 255
    g[:, :, 3] = np.clip(pm * 420, 0, 210)
    im.alpha_composite(Image.fromarray(g.astype('uint8'), 'RGBA'))
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    fl = Image.new('RGBA', d0.size, (0, 0, 0, 0))
    fd = ImageDraw.Draw(fl)
    ys, xs = np.nonzero(pool)
    pts = list(zip(xs, ys))
    rnd.shuffle(pts)
    sheet = np.zeros(a0.shape); sheet[:, :, 0], sheet[:, :, 1], sheet[:, :, 2] = 60, 110, 240
    sheet[:, :, 3] = pool * 90
    im.alpha_composite(Image.fromarray(sheet.astype('uint8'), 'RGBA').filter(ImageFilter.GaussianBlur(1.5 * S)))
    bases = []
    for (px, py) in pts:
        if len(bases) >= 9: break
        if all(math.hypot(px - bx, py - by) > 5.5 * S for (bx, by) in bases): bases.append((px, py))
    for (px, py) in bases:
        x, y = px / S, py / S
        h, w = rnd.uniform(9, 20), rnd.uniform(3.2, 5.5)
        lean = rnd.uniform(-3, 3)
        tong = [(x - w, y + 1)]
        for k in range(1, 7):
            f = k / 7.0
            tong.append((x - w * (1 - f) + lean * f * f + math.sin(f * 5 + px) * 0.8, y - h * f))
        tong.append((x + lean, y - h))
        for k in range(6, 0, -1):
            f = k / 7.0
            tong.append((x + w * (1 - f) + lean * f * f + math.sin(f * 4 + py) * 0.8, y - h * f))
        tong.append((x + w, y + 1))
        fd.polygon(sc(tong), fill=(80, 130, 255, 165))
        fd.polygon(sc([(px2 - x) * 0.5 + x for px2, _ in []] or [(x - w * 0.45, y + 0.5), (x + lean * 0.5, y - h * 0.6), (x + w * 0.45, y + 0.5)]), fill=(200, 230, 255, 220))
    im.alpha_composite(fl.filter(ImageFilter.GaussianBlur(4 * S)))
    im.alpha_composite(fl.filter(ImageFilter.GaussianBlur(0.8 * S)))
    save(im, 'SulphurPoolLit/SulphurPoolLit' + n)
print('ok')
