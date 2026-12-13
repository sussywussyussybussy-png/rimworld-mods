# Round 375 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   PolypBedLit/PolypBedLit{A,B,C}.png              the polyps and the baby jellies glowing pink in the dark.
#   WatchersChartLit/WatchersChartLit{A,B,C}.png    the grooves filled with glowing aurora silt, the chart shining green.
#   ShedSuckerRingsLit/ShedSuckerRingsLit{A,B,C}.png  a swarm of tiny glowing scavengers at the rings, blue-green.
#   python art_nighttwins375.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
N = 128 * S


def day(name):
    return Image.open(os.path.join(D, name + '.png')).convert('RGBA').resize((N, N), Image.LANCZOS)


def save(im, name):
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(D, name + '.png'))


def bloom(mask, col, blur, gain, cap):
    m = np.array(Image.fromarray((np.clip(mask, 0, 1) * 255).astype('uint8'), 'L').filter(ImageFilter.GaussianBlur(blur * S))).astype(float)
    g = np.zeros((N, N, 4)); g[:, :, 0], g[:, :, 1], g[:, :, 2] = col
    g[:, :, 3] = np.clip(m * gain, 0, cap)
    return Image.fromarray(g.astype('uint8'), 'RGBA')


for k in ('PolypBedLit', 'WatchersChartLit', 'ShedSuckerRingsLit'): os.makedirs(os.path.join(D, k), exist_ok=True)

# the polyps glowing: the pale cups and the orange stacks and stars light up pink; the shell itself stays dim
PK = (255, 150, 190)
for n in 'ABC':
    d0 = day('PolypBed/PolypBed' + n)
    a0 = np.array(d0).astype(float)
    r, g, b, al = a0[:, :, 0], a0[:, :, 1], a0[:, :, 2], a0[:, :, 3] / 255.0
    polyp = ((r > 235) & (g > 215) & (b > 215)) * al                      # the white cups
    stack = ((r > 200) & (g < 200) & (b < 190) & (r - b > 50)) * al        # the orange saucers and stars
    lit = np.clip(polyp + stack, 0, 1)
    im = bloom(lit, PK, 3.5, 2.6, 200)
    a = a0.copy()
    for c in range(3): a[:, :, c] = a[:, :, c] * (1 - 0.35 * (1 - lit)) * (al > 0) + 0
    for c, k in ((0, 20), (1, -20), (2, 30)): a[:, :, c] = np.clip(a[:, :, c] + lit * k, 0, 255)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(lit, (255, 220, 235), 0.8, 1.6, 150))
    save(im, 'PolypBedLit/PolypBedLit' + n)

# the chart filled with glow: every groove carries a line of the green silt, shining
GR = (120, 245, 170)
for n in 'ABC':
    d0 = day('WatchersChart/WatchersChart' + n)
    a0 = np.array(d0).astype(float)
    r, g, b, al = a0[:, :, 0], a0[:, :, 1], a0[:, :, 2], a0[:, :, 3] / 255.0
    groove = np.clip(((r < 90) & (g < 98) & (b < 110)) * al * 1.2, 0, 1)
    a = a0.copy()
    for c in range(3): a[:, :, c] = a[:, :, c] * (1 - groove) + GR[c] * groove
    im = bloom(groove, GR, 2.5, 3.0, 190)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(groove, (220, 255, 230), 0.5, 1.4, 120))
    save(im, 'WatchersChartLit/WatchersChartLit' + n)

# the scavengers: a swarm of tiny glowing specks at the rings, thickest on the inner teeth and the rag of skin
BG = (120, 225, 255)
for n, seed in (('A', 31), ('B', 32), ('C', 33)):
    rnd = random.Random(seed)
    d0 = day('ShedSuckerRings/ShedSuckerRings' + n)
    a0 = np.array(d0).astype(float)
    al = a0[:, :, 3] / 255.0
    horn = (a0[:, :, 0] > 180) * al
    ys, xs = np.nonzero(horn > 0.5)
    sp = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    sd = ImageDraw.Draw(sp)
    mask = np.zeros((N, N))
    idx = list(range(len(xs))); rnd.shuffle(idx)
    for i in idx[:150]:
        x, y = xs[i] + rnd.uniform(-10, 10) * S / 4, ys[i] + rnd.uniform(-10, 10) * S / 4
        rr = rnd.uniform(0.5, 0.9) * S
        sd.ellipse([x - rr, y - rr, x + rr, y + rr], fill=(210, 250, 255, 255))
        xi, yi = int(min(N - 1, max(0, x))), int(min(N - 1, max(0, y)))
        mask[yi, xi] = 1
    m = np.array(Image.fromarray((mask * 255).astype('uint8'), 'L').filter(ImageFilter.MaxFilter(9))).astype(float) / 255.0
    im = bloom(m, BG, 3.0, 2.2, 170)
    a = a0.copy()
    for c, k in ((0, -40), (1, 0), (2, 25)): a[:, :, c] = np.clip(a[:, :, c] + horn * k, 0, 255)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(sp)
    save(im, 'ShedSuckerRingsLit/ShedSuckerRingsLit' + n)
print('ok')
