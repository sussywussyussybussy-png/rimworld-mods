# Round 485 of the perfect cesspit: night twins. 128x128.
#   ResinSeepsLit/ResinSeepsLit{A,B,C}.png     the resin seeps at night: the pool glows from inside, deep warm amber
#                                              like a coal under ash, the bubbles brightest, the gnats black
#   FernPrintsLit/FernPrintsLit{A,B,C}.png     the fern prints at night: foxfire in the fronds, a cold green, the
#                                              stone dark, the beetles dark
#   SplitGeodesLit/SplitGeodesLit{A,B,C}.png   the split geodes at night: the crystal hollows glow violet, the shells
#                                              dark grey
#   python art_nighttwins485.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ("ResinSeepsLit", "FernPrintsLit", "SplitGeodesLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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




rng = random.Random(485)

# the resin seeps: the pool glows from inside, amber; the bubbles brightest
RS = (255, 170, 60)
for n in 'ABC':
    a0, r, g, b, al = parts(day('ResinSeeps/ResinSeeps' + n))
    resin = ((al > 0.7) & (r > 150) & (g > 80) & (b < 120)) * 1.0
    hot = ((al > 0.7) & (r > 235) & (g > 180)) * 1.0
    a = dim(a0, resin * 0.0, 0.3)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - resin * 0.7) + (255, 175, 70)[k] * resin * 0.7, 0, 255)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - hot) + (255, 240, 190)[k] * hot, 0, 255)
    im = bloom(resin, RS, 5.0, 2.0, 210)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(hot, (255, 220, 150), 1.4, 1.3, 170))
    save(im, 'ResinSeepsLit/ResinSeepsLit' + n)

# the fern prints: foxfire in the fronds, cold green
FF = (150, 255, 140)
for n in 'ABC':
    a0, r, g, b, al = parts(day('FernPrints/FernPrints' + n))
    lum = (r + g + b) / 3.0
    frond = ((al > 0.5) & (lum < 120) & (r > b + 20) & (r > 70)) * 1.0
    a = dim(a0, frond * 0.0, 0.3)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - frond * 0.85) + (190, 255, 170)[k] * frond * 0.85, 0, 255)
    im = bloom(frond, FF, 2.5, 1.2, 140)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    save(im, 'FernPrintsLit/FernPrintsLit' + n)

# the split geodes: the crystal hollows glow violet
GV = (200, 140, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('SplitGeodes/SplitGeodes' + n))
    lum = (r + g + b) / 3.0
    crys = ((al > 0.6) & (((b > g + 15) & (r > g)) | (lum > 200))) * 1.0
    a = dim(a0, crys * 0.0, 0.28)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - crys * 0.6) + (215, 170, 255)[k] * crys * 0.6, 0, 255)
    im = bloom(crys, GV, 5.0, 2.2, 210)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(sparks(crys, rng, 8, 0.5, 0.3, 0.6, (240, 220, 255)))
    save(im, 'SplitGeodesLit/SplitGeodesLit' + n)
print('ok')
