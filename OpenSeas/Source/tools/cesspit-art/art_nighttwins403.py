# Round 403 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SunkHousesLit/SunkHousesLit{A,B,C}.png     the larvaceans' sunk houses at night: the mucus of them glows blue-white
#                                              where it is touched, as the living houses do in the water above, and the
#                                              folded filter wings inside brightest
#   FrostFlowersLit/FrostFlowersLit{A,B,C}.png the frost flowers under the curtains at night: every frond lit pale green
#                                              and the tips burning green and rose
#   ShedZoidsLit/ShedZooidsLit{A,B,C}.png      the shed zooids at night: the violet left in each little animal of the
#                                              broken chain glows, brighter at the living end, fading along the thread
#   python art_nighttwins403.py "<staged Textures>/OpenSeas/Cesspit/Features"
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





def parts(d0):
    a0 = np.array(d0).astype(float)
    return a0, a0[:, :, 0], a0[:, :, 1], a0[:, :, 2], a0[:, :, 3] / 255.0


def dim(a0, lit, keep):
    a = a0.copy()
    for c in range(3): a[:, :, c] = a[:, :, c] * (keep + (1 - keep) * lit)
    return a


for k in ("SunkHousesLit", "FrostFlowersLit", "ShedZooidsLit"): os.makedirs(os.path.join(D, k), exist_ok=True)


def sparks(mask, rng, n, jitter, rmin, rmax, col):
    ys, xs = np.nonzero(mask[::S, ::S] > 0.5)
    pick = list(zip(xs, ys)); rng.shuffle(pick)
    sp = Image.new('RGBA', (N, N), (0, 0, 0, 0)); sd = ImageDraw.Draw(sp)
    for x, y in pick[:n]:
        dx, dy = rng.gauss(0, jitter), rng.gauss(0, jitter)
        rr = rng.uniform(rmin, rmax)
        sd.ellipse([(x + dx - rr) * S, (y + dy - rr) * S, (x + dx + rr) * S, (y + dy + rr) * S], fill=col + (rng.randint(170, 255),))
    return sp



# the sunk houses at night: the mucus glows blue-white, the filter wings brightest
HB = (150, 215, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('SunkHouses/SunkHouses' + n))
    gel = ((b > r + 8) & (al > 0.15)) * 1.0
    wing = ((b > r + 8) & (g > 200) & (al > 0.45)) * 1.0
    snow = ((r > 215) & (g > 215) & (b > 205) & (al > 0.5)) * 1.0
    a = dim(a0, gel * 0.8 + snow, 0.45)
    im = bloom(gel, HB, 3.4, 1.4, 150)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(wing, HB, 1.2, 2.5, 200))
    im.alpha_composite(bloom(snow, (235, 250, 255), 0.5, 3.0, 230))
    save(im, 'SunkHousesLit/SunkHousesLit' + n)

# the frost flowers at night: the fronds lit pale green, the tips burning green and rose
FG, FR = (150, 255, 190), (255, 150, 205)
for n in 'ABC':
    a0, r, g, b, al = parts(day('FrostFlowers/FrostFlowers' + n))
    ice = ((r > 170) & (g > 190) & (b > 200) & (al > 0.3)) * 1.0
    tipg = ((g > r + 60) & (al > 0.25)) * 1.0
    tipr = ((r > g + 40) & (al > 0.25)) * 1.0
    a = dim(a0, np.clip(ice + tipg + tipr, 0, 1), 0.5)
    im = bloom(ice, FG, 3.0, 1.2, 130)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(tipg, FG, 1.0, 2.5, 190))
    im.alpha_composite(bloom(tipr, FR, 1.0, 2.5, 190))
    im.alpha_composite(bloom(np.clip(tipg + tipr, 0, 1), (255, 255, 255), 0.3, 2.0, 170))
    save(im, 'FrostFlowersLit/FrostFlowersLit' + n)

# the shed zooids at night: the violet in each glows, brightest at one end of the chain
ZV = (205, 150, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('ShedZooids/ShedZooids' + n))
    vio = ((b > g + 25) & (r > g + 5) & (al > 0.25)) * 1.0
    pale = ((r > 190) & (g > 190) & (b > 200) & (al > 0.4)) * 1.0
    yy, xx = np.mgrid[0:N, 0:N]
    fade = np.clip(1.15 - (xx + yy) / (2.0 * N), 0.35, 1.0)
    a = dim(a0, np.clip(vio * fade + pale * 0.6, 0, 1), 0.45)
    im = bloom(vio * fade, ZV, 3.0, 0.9, 120)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(vio * fade, (245, 225, 255), 0.35, 1.2, 110))
    save(im, 'ShedZooidsLit/ShedZooidsLit' + n)
print('ok')
