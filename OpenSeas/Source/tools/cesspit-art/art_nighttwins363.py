# Round 363 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SeaPigHerdLit/SeaPigHerdLit{A,B,C}.png          the sea pigs lit from within, pink-gold, at night.
#   BrittleStarBedLit/BrittleStarBedLit{A,B,C}.png  the brittle stars flashing blue-green along their arms.
#   FrozenBubblesLit/FrozenBubblesLit{A,B,C}.png    one pocket of methane let out through a hole in the ice and lit.
#   python art_nighttwins363.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageChops

D = sys.argv[1]
S = 4
OL = (30, 24, 24, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def day(name):
    return Image.open(os.path.join(D, name + '.png')).convert('RGBA').resize((128 * S, 128 * S), Image.LANCZOS)


def save(im, name):
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(D, name + '.png'))


def maskglow(src, col, blur, gain, keep=None):
    a = np.array(src).astype(float)
    m = a[:, :, 3] / 255.0
    if keep is not None: m *= keep(a)
    g = Image.fromarray((np.clip(m, 0, 1) * 255).astype('uint8'), 'L').filter(ImageFilter.GaussianBlur(blur * S))
    ga = np.clip(np.array(g).astype(float) * gain, 0, 255)
    out = np.zeros(a.shape)
    out[:, :, 0], out[:, :, 1], out[:, :, 2], out[:, :, 3] = col[0], col[1], col[2], ga
    return Image.fromarray(out.astype('uint8'), 'RGBA')


for k in ('SeaPigHerdLit', 'BrittleStarBedLit', 'FrozenBubblesLit'): os.makedirs(os.path.join(D, k), exist_ok=True)

# the sea pigs lit from within: a pink-gold glow off each, and the bodies themselves brighter, the gut showing
PINK = (255, 170, 190)
pinkish = lambda a: ((a[:, :, 0] > 170) & (a[:, :, 0] > a[:, :, 2] + 20)).astype(float)
for n in 'ABC':
    d = day('SeaPigHerd/SeaPigHerd' + n)
    im = Image.new('RGBA', d.size, (0, 0, 0, 0))
    im.alpha_composite(maskglow(d, PINK, 6, 1.3, pinkish))
    im.alpha_composite(d)
    a = np.array(im).astype(float)
    body = pinkish(np.array(d).astype(float)) * (np.array(d)[:, :, 3] / 255.0)
    for c, add in ((0, 20), (1, 26), (2, 18)): a[:, :, c] = np.clip(a[:, :, c] + body * add, 0, 255)
    im = Image.fromarray(a.astype('uint8'), 'RGBA')
    save(im, 'SeaPigHerdLit/SeaPigHerdLit' + n)

# brittle stars flashing: bright blue-green beads run along the arms, a cold haze over the bed
CY = (110, 230, 255)
for n, seed in (('A', 31), ('B', 32), ('C', 33)):
    d = day('BrittleStarBed/BrittleStarBed' + n)
    a = np.array(d)
    rnd = random.Random(seed)
    ys, xs = np.nonzero((a[:, :, 3] > 200) & (a[:, :, 2] < 200))         # the arms, not the pale rubble
    im = Image.new('RGBA', d.size, (0, 0, 0, 0))
    im.alpha_composite(maskglow(d, CY, 10, 1.1))
    im.alpha_composite(d)
    beads = Image.new('RGBA', d.size, (0, 0, 0, 0))
    bd = ImageDraw.Draw(beads)
    pts = [(xs[i] / S, ys[i] / S) for i in [rnd.randrange(len(xs)) for _ in range(len(xs) // 260 + 8)]]
    for (x, y) in pts: bd.ellipse(sc([(x - 2.2, y - 2.2), (x + 2.2, y + 2.2)]), fill=CY + (200,))
    im.alpha_composite(beads.filter(ImageFilter.GaussianBlur(1.6 * S)))
    dd = ImageDraw.Draw(im)
    for (x, y) in pts: dd.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(225, 255, 255, 255))
    save(im, 'BrittleStarBedLit/BrittleStarBedLit' + n)

# a pocket of methane let out and lit: a hole cut in the ice, a flame blue at the root and gold at the tip
FL = (255, 190, 90)
for n, (x, y) in (('A', (62, 46)), ('B', (50, 50)), ('C', (50, 40))):
    d = day('FrozenBubbles/FrozenBubbles' + n)
    im = Image.new('RGBA', d.size, (0, 0, 0, 0))
    im.alpha_composite(d)
    gl = Image.new('RGBA', d.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(gl)
    g.ellipse(sc([(x - 30, y - 34), (x + 30, y + 22)]), fill=FL + (120,))
    im.alpha_composite(gl.filter(ImageFilter.GaussianBlur(10 * S)))
    dr = ImageDraw.Draw(im)
    dr.ellipse(sc([(x - 5, y - 2.4), (x + 5, y + 2.4)]), fill=(14, 22, 30, 255), outline=(200, 230, 245, 255), width=int(1.2 * S))
    fl = Image.new('RGBA', d.size, (0, 0, 0, 0))
    f = ImageDraw.Draw(fl)
    f.polygon(sc([(x - 3.6, y), (x - 2, y - 9), (x, y - 17), (x + 2.2, y - 9), (x + 3.6, y)]), fill=(255, 176, 70, 235))
    f.polygon(sc([(x - 2.4, y), (x - 1.2, y - 7), (x + 0.4, y - 11), (x + 1.6, y - 6), (x + 2.4, y)]), fill=(255, 238, 170, 255))
    f.polygon(sc([(x - 3, y + 0.4), (x - 1.6, y - 3.2), (x + 1.6, y - 3.2), (x + 3, y + 0.4)]), fill=(110, 170, 255, 255))
    im.alpha_composite(fl.filter(ImageFilter.GaussianBlur(0.5 * S)))
    save(im, 'FrozenBubblesLit/FrozenBubblesLit' + n)
print('ok')
