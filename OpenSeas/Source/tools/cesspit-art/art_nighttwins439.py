# Round 439 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SpiculeMatsLit/SpiculeMatsLit{A,B,C}.png    the spicule drifts at night: glass needles carry light the way a fibre
#                                               does, and what faint glow there is in the cathedral runs along them and
#                                               comes out cold blue at their broken ends
#   AshDriftsLit/AshDriftsLit{A,B,C}.png        the ash drifts at night: the cinders in them are not all out, and each
#                                               shows a dull red coal, and a faint red runs in the cracks of the ripples
#   LawnDaisiesLit/LawnDaisiesLit{A,B,C}.png    the lawn daisies at night: the daisies shut, and the glow-worms climb the
#                                               grass stems among them and light up, little green-gold lamps in the clover
#   python art_nighttwins439.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ("SpiculeMatsLit", "AshDriftsLit", "LawnDaisiesLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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

rng = random.Random(439)

# the spicule drifts: the needles dimmed, and a cold blue light along them, brightest at the ends
BL = (120, 200, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('SpiculeMats/SpiculeMats' + n))
    glass = ((al > 0.45) & ((r + g + b) > 420)) * 1.0
    a = dim(a0, glass, 0.45)
    for k in range(3): a[..., k] = a[..., k] * (1 - glass * 0.35) + BL[k] * glass * 0.35
    im = bloom(glass, BL, 2.5, 0.9, 80)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(sparks(glass, rng, 26, 0.5, 0.3, 0.7, (220, 245, 255)))
    save(im, 'SpiculeMatsLit/SpiculeMatsLit' + n)

# the ash drifts: the cinders glow dull red, and a faint red runs in the cracks
ER = (255, 90, 30)
for n in 'ABC':
    a0, r, g, b, al = parts(day('AshDrifts/AshDrifts' + n))
    cinder = ((al > 0.6) & ((r + g + b) < 200)) * 1.0
    inner = np.array(Image.fromarray(((al > 0.9) * 255).astype('uint8')).filter(ImageFilter.MinFilter(4 * S + 1))) / 255.0
    crack = ((al > 0.6) & ((r + g + b) >= 200) & ((r + g + b) < 300)) * inner
    a = dim(a0, np.maximum(cinder, crack), 0.55)
    for k in range(3):
        a[..., k] = a[..., k] * (1 - cinder * 0.7) + ER[k] * cinder * 0.7
        a[..., k] = a[..., k] * (1 - crack * 0.22) + (180, 50, 20)[k] * crack * 0.22
    im = bloom(cinder, ER, 3.0, 1.2, 130)
    im.alpha_composite(bloom(crack, ER, 1.0, 0.5, 45))
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    core = np.array(Image.fromarray((cinder * 255).astype('uint8')).filter(ImageFilter.MinFilter(3))) / 255.0
    im.alpha_composite(bloom(core, (255, 200, 110), 0.6, 1.4, 170))
    save(im, 'AshDriftsLit/AshDriftsLit' + n)

# the lawn daisies: the flowers shut (dimmed hard), and glow-worms lit among the clover
GW = (190, 255, 110)
for n in 'ABC':
    a0, r, g, b, al = parts(day('LawnDaisies/LawnDaisies' + n))
    flower = ((al > 0.5) & (((r > 200) & (g > 200) & (b > 200)) | ((r > 200) & (g > 170) & (b < 90)))) * 1.0
    green = ((al > 0.5) & (g > r + 20)) * 1.0
    a = dim(a0, np.zeros_like(flower), 0.55)
    for k in range(3): a[..., k] = a[..., k] * (1 - flower * 0.45)
    worms = np.zeros_like(green)
    ys, xs = np.nonzero(green > 0.5)
    for _ in range(9 if len(xs) else 0):
        i = rng.randrange(len(xs)); y, x = ys[i], xs[i]
        rr = int(0.9 * S)
        worms[max(0, y - rr):y + rr + 1, max(0, x - rr):x + rr + 1] = 1.0
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(worms, GW, 3.5, 1.4, 150))
    im.alpha_composite(bloom(worms, (240, 255, 200), 0.5, 2.0, 255))
    save(im, 'LawnDaisiesLit/LawnDaisiesLit' + n)
print('ok')
