# Round 415 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   AirSeepLit/AirSeepLit{A,B,C}.png          the bell field's air seeps at night: the bubbles carry up a green sparkle
#                                             stirred out of the silt, and the hole's lip glows faintly
#   CapillariesLit/CapillariesLit{A,B,C}.png  the eye's capillaries at night: the vessels lit red from within, like a
#                                             lamp held behind a hand, the white round them dim
#   ShrimpBloomLit/ShrimpBloomLit{A,B,C}.png  the brine shrimp bloom at night: sea-sparkle blue-white wherever they row,
#                                             the swirl drawn out in light, the shrimp dark pink in it
#   python art_nighttwins415.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


for k in ("AirSeepLit", "CapillariesLit", "ShrimpBloomLit"): os.makedirs(os.path.join(D, k), exist_ok=True)


def sparks(mask, rng, n, jitter, rmin, rmax, col):
    ys, xs = np.nonzero(mask[::S, ::S] > 0.5)
    pick = list(zip(xs, ys)); rng.shuffle(pick)
    sp = Image.new('RGBA', (N, N), (0, 0, 0, 0)); sd = ImageDraw.Draw(sp)
    for x, y in pick[:n]:
        dx, dy = rng.gauss(0, jitter), rng.gauss(0, jitter)
        rr = rng.uniform(rmin, rmax)
        sd.ellipse([(x + dx - rr) * S, (y + dy - rr) * S, (x + dx + rr) * S, (y + dy + rr) * S], fill=col + (rng.randint(170, 255),))
    return sp



# the breath pores at night: the warm mouths glow rose-red, the shimmer lit over them
PR = (255, 110, 100)


rng = random.Random(415)

# the air seeps at night: green sparkle carried up in the bubbles
SG = (140, 255, 190)
for n in 'ABC':
    a0, r, g, b, al = parts(day('AirSeep/AirSeep' + n))
    lum = (r + g + b) / 3.0
    bub = ((lum > 150) & (al > 0.2)) * 1.0
    hole = ((lum < 40) & (al > 0.6)) * 1.0
    a = dim(a0, bub, 0.5)
    im = bloom(bub, SG, 3.0, 0.9, 90)
    im.alpha_composite(bloom(hole, (90, 200, 140), 4.0, 0.8, 50))
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(bub, (200, 255, 220), 0.5, 1.4, 150))
    im.alpha_composite(sparks(bub, rng, 16, 1.6, 0.3, 0.7, (210, 255, 225)))
    save(im, 'AirSeepLit/AirSeepLit' + n)

# the capillaries at night: the vessels lit red from within
CR = (255, 90, 90)
for n in 'ABC':
    a0, r, g, b, al = parts(day('Capillaries/Capillaries' + n))
    ves = ((r > g + 40) & (al > 0.3)) * 1.0
    a = dim(a0, ves, 0.45)
    im = bloom(ves, CR, 3.2, 0.8, 80)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(ves, (255, 120, 110), 0.25, 0.9, 70))
    save(im, 'CapillariesLit/CapillariesLit' + n)

# the shrimp bloom at night: sea-sparkle where they row
SB = (120, 220, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('ShrimpBloom/ShrimpBloom' + n))
    shrimp = ((r > g + 50) & (al > 0.5)) * 1.0
    haze = np.clip(al * 2.0, 0, 1) * (1 - shrimp)
    a = dim(a0, shrimp * 0.4, 0.5)
    im = bloom(np.clip(shrimp + haze * 0.5, 0, 1), SB, 3.2, 0.9, 100)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(sparks(shrimp, rng, 60, 2.2, 0.3, 0.7, (220, 245, 255)))
    save(im, 'ShrimpBloomLit/ShrimpBloomLit' + n)
print('ok')
