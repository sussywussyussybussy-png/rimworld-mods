# Round 447 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   StingerSkeinsLit/StingerSkeinsLit{A,B,C}.png    the stinger skeins at night: every stinging thread of the tangle
#                                                   lights violet-blue when anything brushes it, and the current does
#   WeddingBasketsLit/WeddingBasketsLit{A,B,C}.png  the wedding baskets at night: the glass lattice carries the faint
#                                                   cold green of the bloom's light, and the pair inside glow pink
#   NacreChipsLit/NacreChipsLit{A,B,C}.png          the nacre chips at night: sea-fireflies, little ostracods, have
#                                                   spilt their blue light on the sand and it pools in the mother-of-pearl
#   python art_nighttwins447.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ("StingerSkeinsLit", "WeddingBasketsLit", "NacreChipsLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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

rng = random.Random(447)

# the stinger skeins: the threads dimmed, then lit violet-blue along their whole length
VB = (170, 120, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('StingerSkeins/StingerSkeins' + n))
    thread = (al > 0.45) * 1.0
    a = dim(a0, np.zeros_like(thread), 0.45)
    for k in range(3): a[..., k] = a[..., k] * (1 - thread * 0.55) + VB[k] * thread * 0.55
    im = bloom(thread, VB, 2.5, 1.0, 110)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(sparks(thread, rng, 18, 0.4, 0.3, 0.6, (230, 220, 255)))
    save(im, 'StingerSkeinsLit/StingerSkeinsLit' + n)

# the wedding baskets: the lattice faint cold green, the pair inside pink
LG, PP = (150, 255, 200), (255, 150, 170)
for n in 'ABC':
    a0, r, g, b, al = parts(day('WeddingBaskets/WeddingBaskets' + n))
    shrimp = ((al > 0.5) & (r > 200) & (g < 200) & (b < 190)) * 1.0
    glass = ((al > 0.5) & ((r + g + b) > 560)) * 1.0
    a = dim(a0, shrimp, 0.45)
    for k in range(3):
        a[..., k] = a[..., k] * (1 - glass * 0.35) + LG[k] * glass * 0.35
        a[..., k] = a[..., k] * (1 - shrimp * 0.3) + PP[k] * shrimp * 0.3
    im = bloom(glass, LG, 2.0, 0.7, 70)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(shrimp, PP, 1.6, 1.3, 140))
    save(im, 'WeddingBasketsLit/WeddingBasketsLit' + n)

# the nacre chips: dimmed, blue light pooled in the mother-of-pearl, specks of it spilt about on the sand
SF = (90, 170, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('NacreChips/NacreChips' + n))
    nac = ((al > 0.5) & ((r + g + b) > 520)) * 1.0
    a = dim(a0, np.zeros_like(nac), 0.5)
    for k in range(3): a[..., k] = a[..., k] * (1 - nac * 0.5) + SF[k] * nac * 0.5
    im = bloom(nac, SF, 3.0, 1.1, 120)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    spill = np.zeros_like(nac)
    for _ in range(26):
        y, x = rng.randrange(20 * S, 108 * S), rng.randrange(20 * S, 108 * S)
        spill[y - S // 2:y + S // 2, x - S // 2:x + S // 2] = 1.0
    im.alpha_composite(bloom(spill, SF, 1.2, 1.6, 170))
    im.alpha_composite(bloom(spill, (210, 240, 255), 0.3, 2.0, 230))
    save(im, 'NacreChipsLit/NacreChipsLit' + n)
print('ok')
