# Round 367 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   BeadHaloLit/BeadHaloLit{A,B,C}.png          a bead-picker's oil lamp set down by the cone, the beads glinting in it.
#   SaltPolygonLit/SaltPolygonLit{A,B,C}.png    a salt lamp: a block cut from the crust, hollowed, a candle in it, glowing.
#   BacterialMatLit/BacterialMatLit{A,B,C}.png  the mat's luminous bacteria glowing a cold blue-green in the dark.
#   python art_nighttwins367.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def oil_lamp(d, x, y):
    d.ellipse(sc([(x - 7, y - 6), (x + 7, y)]), fill=BRASS, outline=OL, width=int(1.6 * S))
    d.rectangle(sc([(x - 2.4, y - 9), (x + 2.4, y - 5)]), fill=BRASS2, outline=OL, width=S)
    d.rectangle(sc([(x - 3.6, y - 22), (x + 3.6, y - 9)]), fill=(255, 244, 214, 255), outline=OL, width=int(1.4 * S))
    d.polygon(sc([(x, y - 19), (x + 2, y - 14), (x, y - 11), (x - 2, y - 14)]), fill=FLAME)
    d.ellipse(sc([(x - 0.9, y - 15.4), (x + 0.9, y - 12.6)]), fill=FLAME2)


for k in ('BeadHaloLit', 'SaltPolygonLit', 'BacterialMatLit'): os.makedirs(os.path.join(D, k), exist_ok=True)

# the bead-picker's lamp, the beads near it glinting gold
for n, (x, y) in (('A', (98, 100)), ('B', (100, 92)), ('C', (96, 46))):
    d0 = day('BeadHalo/BeadHalo' + n)
    im = Image.new('RGBA', d0.size, (0, 0, 0, 0))
    im.alpha_composite(glowlayer(d0.size, [(x, y - 12, 24, 170)], (255, 190, 110), 10))
    im.alpha_composite(d0)
    a = np.array(im).astype(float)
    yy, xx = np.mgrid[0:128 * S, 0:128 * S]
    lit = np.clip(1 - np.hypot(xx - x * S, yy - (y - 10) * S) / (46 * S), 0, 1) * (a[:, :, 3] / 255.0)
    for c, add in ((0, 60), (1, 40), (2, 8)): a[:, :, c] = np.clip(a[:, :, c] + lit * add, 0, 255)
    im = Image.fromarray(a.astype('uint8'), 'RGBA')
    oil_lamp(ImageDraw.Draw(im), x, y)
    save(im, 'BeadHaloLit/BeadHaloLit' + n)

# the salt lamp: a cut block of the crust, hollowed, a candle burning through it pink-gold
K = 1.7
for n, (x, y) in (('A', (64, 64)), ('B', (64, 66)), ('C', (66, 62))):
    d0 = day('SaltPolygon/SaltPolygon' + n)
    im = Image.new('RGBA', d0.size, (0, 0, 0, 0))
    im.alpha_composite(glowlayer(d0.size, [(x, y - 4, 34, 210)], (255, 176, 120), 12))
    im.alpha_composite(d0)
    im.alpha_composite(glowlayer(d0.size, [(x, y - 6, 16, 150)], (255, 200, 150), 5))
    d = ImageDraw.Draw(im)
    P = lambda pts: sc([(x + u * K, y + v * K) for (u, v) in pts])
    d.polygon(P([(-9, 4), (9, 4), (10, -2), (6, -8), (-6, -8), (-10, -2)]), fill=(255, 214, 180, 255), outline=(150, 96, 70, 255))
    d.polygon(P([(-6, -8), (6, -8), (10, -2), (-10, -2)]), fill=(255, 236, 210, 255), outline=(150, 96, 70, 255))
    d.ellipse(P([(-3.4, -6.4), (3.4, -3.6)]), fill=(120, 70, 50, 255))
    d.polygon(P([(0, -12), (1.6, -7), (0, -5), (-1.6, -7)]), fill=FLAME)
    d.ellipse(P([(-0.7, -8.2), (0.7, -6.2)]), fill=FLAME2)
    for (fu, fv) in ((-5, 0), (4, 1), (0, 2)):
        d.ellipse(P([(fu - 1.2, fv - 1.2), (fu + 1.2, fv + 1.2)]), fill=(255, 190, 140, 200))
    save(im, 'SaltPolygonLit/SaltPolygonLit' + n)

# the mat glowing: its pale threads give a cold blue-green light, strongest where they are thickest
CY = (120, 240, 220)
for n in 'ABC':
    d0 = day('BacterialMat/BacterialMat' + n)
    a0 = np.array(d0).astype(float)
    pale = ((a0[:, :, 0] > 150) & (a0[:, :, 3] > 120)).astype(float) * (a0[:, :, 3] / 255.0)
    m = Image.fromarray((pale * 255).astype('uint8'), 'L').filter(ImageFilter.GaussianBlur(8 * S))
    g = np.zeros(a0.shape)
    g[:, :, 0], g[:, :, 1], g[:, :, 2] = CY
    g[:, :, 3] = np.clip(np.array(m).astype(float) * 2.2, 0, 230)
    im = Image.new('RGBA', d0.size, (0, 0, 0, 0))
    im.alpha_composite(Image.fromarray(g.astype('uint8'), 'RGBA'))
    a = a0.copy()
    for c, k in ((0, -60), (1, 10), (2, 10)): a[:, :, c] = np.clip(a[:, :, c] + pale * k, 0, 255)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    save(im, 'BacterialMatLit/BacterialMatLit' + n)
print('ok')
