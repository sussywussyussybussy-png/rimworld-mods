# Round 483 of the perfect cesspit: night twins. 128x128.
#   TasteBudsLit/TasteBudsLit{A,B,C}.png             the taste buds at night: the pore in each papilla's cap glows rose,
#                                                    a soft bloom over the cluster, the floor's blush dark
#   PickedSkeletonsLit/PickedSkeletonsLit{A,B,C}.png the picked skeletons at night: the clean bones phosphoresce a cold
#                                                    green-white, every rib drawn in light, the scales sparkling
#   NettleBedsLit/NettleBedsLit{A,B,C}.png           the nettle beds at night: glow-worms up the stems, little lamps of
#                                                    yellow-green under the leaves, the docks dark
#   python art_nighttwins483.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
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

for k in ("TasteBudsLit", "PickedSkeletonsLit", "NettleBedsLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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




rng = random.Random(483)

# the taste buds: each cap's pore glows rose, a soft bloom over the cluster
TB = (255, 140, 170)
for n in 'ABC':
    a0, r, g, b, al = parts(day('TasteBuds/TasteBuds' + n))
    caps = ((al > 0.7) & (r > g + 30) & (r > 150)) * 1.0                          # the pale pink caps
    pores = ((al > 0.7) & (r > g + 30) & (r > 110) & (r < 180)) * 1.0             # the darker pore dots
    a = dim(a0, caps * 0.0, 0.3)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - caps * 0.6) + (255, 150, 180)[k] * caps * 0.6, 0, 255)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - pores) + (255, 225, 235)[k] * pores, 0, 255)
    im = bloom(caps, TB, 4.0, 1.3, 150)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(pores, (255, 200, 215), 1.2, 1.4, 190))
    save(im, 'TasteBudsLit/TasteBudsLit' + n)

# the picked skeletons: the bones phosphoresce, cold green-white; the scales sparkle
PS = (170, 255, 200)
for n in 'ABC':
    a0, r, g, b, al = parts(day('PickedSkeletons/PickedSkeletons' + n))
    lum = (r + g + b) / 3.0
    bone = ((al > 0.3) & (lum > 110) & (np.abs(r - b) < 70) & (r >= b - 10)) * 1.0
    scales = ((al > 0.2) & (al < 0.95) & (b > r)) * 1.0
    a = dim(a0, bone * 0.0, 0.25)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - bone * 0.8) + (200, 255, 220)[k] * bone * 0.8, 0, 255)
    im = bloom(bone, PS, 3.0, 1.1, 130)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(sparks(scales, rng, 10, 0.5, 0.3, 0.6, (210, 255, 230)))
    save(im, 'PickedSkeletonsLit/PickedSkeletonsLit' + n)

# the nettle beds: glow-worms up the stems, little yellow-green lamps; the docks dark
GW = (200, 255, 90)
for n in 'ABC':
    a0, r, g, b, al = parts(day('NettleBeds/NettleBeds' + n))
    leaf = ((al > 0.6) & (g > r) & (g > b)) * 1.0
    a = dim(a0, leaf * 0.0, 0.26)
    ys, xs = np.nonzero(leaf[::S, ::S] > 0.5)
    pick = list(zip(xs, ys)); rng.shuffle(pick)
    pts = np.zeros((N, N))
    dots = Image.new('RGBA', (N, N), (0, 0, 0, 0)); dd = ImageDraw.Draw(dots)
    for x, y in pick[:rng.randint(16, 24)]:
        rr = rng.uniform(0.6, 1.1)
        dd.ellipse([(x - rr) * S, (y - rr) * S, (x + rr) * S, (y + rr) * S], fill=(240, 255, 190, 255))
        pts[max(0, int(y * S) - S):int(y * S) + S, max(0, int(x * S) - S):int(x * S) + S] = 1.0
    im = bloom(pts, GW, 3.5, 1.3, 150)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(pts, GW, 1.0, 1.0, 170))
    im.alpha_composite(dots)
    save(im, 'NettleBedsLit/NettleBedsLit' + n)
print('ok')
