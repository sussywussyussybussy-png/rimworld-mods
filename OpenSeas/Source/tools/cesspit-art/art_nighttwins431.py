# Round 431 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SeaFansLit/SeaFansLit{A,B,C}.png                the sea fans at night: the polyps put out to feed, and their tips
#                                                   glow a soft sea-green, so each fan is a lace of green sparks
#   GossamerLit/GossamerLit{A,B,C}.png              the gossamer at night: dew on the silk catches what light there is
#                                                   and the whole tangle shines silver-blue, the glints brightest
#   SmallAmmonitesLit/SmallAmmonitesLit{A,B,C}.png  the small ammonites at night: the nacre left on them shows its
#                                                   fire, flashing red and green and blue across each coil
#   python art_nighttwins431.py "<staged Textures>/OpenSeas/Cesspit/Features"
#   python art_nighttwins427.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ("SeaFansLit", "GossamerLit", "SmallAmmonitesLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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


rng = random.Random(427)

rng = random.Random(431)

# the sea fans: polyp tips glow sea-green
SG = (120, 255, 200)
for n in 'ABC':
    a0, r, g, b, al = parts(day('SeaFans/SeaFans' + n))
    lace = (al > 0.5) * 1.0
    tips = ((r > 230) & (g > 220) & (b > 220) & (al > 0.5)) * 1.0
    a = dim(a0, tips, 0.55)
    for k in range(3): a[..., k] = a[..., k] * (1 - lace * 0.18) + SG[k] * lace * 0.18
    im = bloom(lace, SG, 3.0, 0.9, 90)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(tips, SG, 1.2, 2.2, 170))
    im.alpha_composite(sparks(lace, rng, 80, 0.6, 0.3, 0.8, (190, 255, 230)))
    save(im, 'SeaFansLit/SeaFansLit' + n)

# the gossamer: dew on the silk shining silver-blue
GB = (200, 220, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('Gossamer/Gossamer' + n))
    silk = ((r > 170) & (g > 170) & (b > 170) & (al > 0.06)) * np.clip(al * 3.0, 0, 1)
    glint = ((r > 250) & (g > 250) & (b > 250) & (al > 0.8)) * 1.0
    a = dim(a0, silk, 0.6)
    for k in range(3): a[..., k] = a[..., k] * (1 - silk * 0.5) + GB[k] * silk * 0.5
    im = bloom(silk, GB, 2.0, 2.0, 140)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(silk, (235, 242, 255), 0.4, 1.0, 110))
    im.alpha_composite(bloom(glint, (255, 255, 255), 1.0, 2.5, 220))
    im.alpha_composite(sparks(silk, rng, 24, 0.5, 0.3, 0.6, (250, 252, 255)))
    save(im, 'GossamerLit/GossamerLit' + n)

# the small ammonites: the nacre's fire, red and green and blue across each coil
for n in 'ABC':
    a0, r, g, b, al = parts(day('SmallAmmonites/SmallAmmonites' + n))
    shell = ((al > 0.85) & ((r > 120) | (g > 120))) * 1.0
    a = dim(a0, shell, 0.45)
    yy, xx = np.mgrid[0:N, 0:N].astype(float)
    hue = (np.sin(xx * 0.11 + np.sin(yy * 0.07) * 2.0) * 0.5 + 0.5)
    fire = np.zeros((N, N, 3))
    fire[..., 0] = 255 * np.clip(1.6 - abs(hue - 0.1) * 4, 0, 1)
    fire[..., 1] = 255 * np.clip(1.6 - abs(hue - 0.5) * 4, 0, 1)
    fire[..., 2] = 255 * np.clip(1.6 - abs(hue - 0.9) * 4, 0, 1)
    for k in range(3): a[..., k] = a[..., k] * (1 - shell * 0.36) + fire[..., k] * shell * 0.36
    im = bloom(shell, (150, 255, 170), 2.0, 0.9, 80)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(sparks(shell, rng, 14, 0.5, 0.3, 0.6, (240, 255, 240)))
    save(im, 'SmallAmmonitesLit/SmallAmmonitesLit' + n)
print('ok')
