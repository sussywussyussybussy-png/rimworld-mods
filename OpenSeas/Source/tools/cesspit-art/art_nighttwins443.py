# Round 443 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SalpChainsLit/SalpChainsLit{A,B,C}.png      the salp chains at night: each barrel of the chain lights up blue-green
#                                               in its turn, a soft cold light along the clear walls round the orange gut
#   FairyRingsLit/FairyRingsLit{A,B,C}.png      the fairy rings at night: the mushrooms of the ring glow with foxfire,
#                                               a pale green ring of little lamps in the dark turf
#   ClinkerHeapsLit/ClinkerHeapsLit{A,B,C}.png  the clinker heaps at night: the newest slag raked out of the forge is not
#                                               cold yet, and dull red shows in its cracks and pits
#   python art_nighttwins443.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ("SalpChainsLit", "FairyRingsLit", "ClinkerHeapsLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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

rng = random.Random(443)

# the salp chains: the clear barrels dimmed, then lit blue-green along their walls, the gut a dull orange coal
SB = (110, 255, 220)
for n in 'ABC':
    a0, r, g, b, al = parts(day('SalpChains/SalpChains' + n))
    body = ((al > 0.5) & (np.abs(r - b) < 40) & ((r + g + b) > 280)) * 1.0
    gut = ((al > 0.5) & (r > 190) & (b < 120)) * 1.0
    a = dim(a0, gut, 0.4)
    for k in range(3): a[..., k] = a[..., k] * (1 - body * 0.4) + SB[k] * body * 0.4
    im = bloom(body, SB, 3.0, 0.9, 110)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(gut, (255, 150, 60), 0.8, 1.0, 120))
    im.alpha_composite(sparks(body, rng, 14, 0.4, 0.3, 0.6, (220, 255, 245)))
    save(im, 'SalpChainsLit/SalpChainsLit' + n)

# the fairy rings: the turf dimmed hard, each mushroom a foxfire lamp
FF = (160, 255, 150)
for n in 'ABC':
    a0, r, g, b, al = parts(day('FairyRings/FairyRings' + n))
    cap = ((al > 0.5) & (r > 170) & (g > 140) & (b < 170) & (r > b + 40)) * 1.0
    a = dim(a0, np.zeros_like(cap), 0.5)
    for k in range(3): a[..., k] = a[..., k] * (1 - cap * 0.6) + FF[k] * cap * 0.6
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    im.alpha_composite(bloom(cap, FF, 3.5, 1.3, 130))
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(cap, (230, 255, 220), 0.6, 1.6, 200))
    save(im, 'FairyRingsLit/FairyRingsLit' + n)

# the clinker heaps: dimmed, and dull red where the rusty slag is still hot
CR = (255, 80, 25)
for n in 'ABC':
    a0, r, g, b, al = parts(day('ClinkerHeaps/ClinkerHeaps' + n))
    hot = ((al > 0.6) & (r > g + 9) & (r > b + 15) & ((r + g + b) > 110) & ((r + g + b) < 330)) * 1.0
    a = dim(a0, hot, 0.5)
    for k in range(3): a[..., k] = a[..., k] * (1 - hot * 0.65) + CR[k] * hot * 0.65
    im = bloom(hot, CR, 2.5, 1.1, 120)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    core = np.array(Image.fromarray((hot * 255).astype('uint8')).filter(ImageFilter.MinFilter(3))) / 255.0
    im.alpha_composite(bloom(core, (255, 190, 100), 0.5, 1.4, 160))
    save(im, 'ClinkerHeapsLit/ClinkerHeapsLit' + n)
print('ok')
