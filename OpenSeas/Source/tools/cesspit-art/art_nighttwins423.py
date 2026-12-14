# Round 423 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   VentSnowLit/VentSnowLit{A,B,C}.png      the vent snow at night: the bacterial flakes glow a faint blue-green, the
#                                           drift of them lit like frost under a lamp
#   CoinRippleLit/CoinRippleLit{A,B,C}.png  the coin ripples at night: the wishes on the coins glow, a soft gold along
#                                           every crest, a glint here and there
#   VentShrimpLit/VentShrimpLit{A,B,C}.png  the vent shrimp at night: the bright patches on their backs shine, each a
#                                           little pale-gold point, the swarm a drift of them
#   python art_nighttwins423.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ("VentSnowLit", "CoinRippleLit", "VentShrimpLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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


rng = random.Random(423)

# the vent snow: faint blue-green
VB = (140, 255, 220)
for n in 'ABC':
    a0, r, g, b, al = parts(day('VentSnow/VentSnow' + n))
    flake = (al > 0.25) * 1.0
    a = dim(a0, flake, 0.6)
    im = bloom(flake, VB, 3.0, 0.9, 80)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(flake, (200, 255, 235), 0.4, 0.9, 90))
    save(im, 'VentSnowLit/VentSnowLit' + n)

# the coin ripples: soft gold along the crests
CG = (255, 210, 110)
for n in 'ABC':
    a0, r, g, b, al = parts(day('CoinRipple/CoinRipple' + n))
    brass = ((r > 180) & (g > 140) & (b < 140) & (al > 0.5)) * 1.0
    a = dim(a0, brass, 0.5)
    im = bloom(brass, CG, 2.6, 0.9, 80)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(sparks(brass, rng, 18, 0.8, 0.3, 0.6, (255, 245, 200)))
    save(im, 'CoinRippleLit/CoinRippleLit' + n)

# the vent shrimp: the back patches shine pale gold
SP = (255, 240, 170)
for n in 'ABC':
    a0, r, g, b, al = parts(day('VentShrimp/VentShrimp' + n))
    patch = ((r > 245) & (g > 240) & (b < 225) & (al > 0.6)) * 1.0
    body = (al > 0.5) * 1.0
    a = dim(a0, patch, 0.45)
    im = bloom(patch, SP, 1.8, 1.4, 110)
    im.alpha_composite(bloom(body, (255, 200, 160), 4.0, 0.4, 30))
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(patch, (255, 252, 220), 0.3, 1.2, 160))
    save(im, 'VentShrimpLit/VentShrimpLit' + n)
print('ok')
