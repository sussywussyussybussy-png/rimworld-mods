# Round 471 of the perfect cesspit: night twins. 128x128.
#   HubcapsLit/HubcapsLit{A,B,C}.png         the hubcaps at night: the chrome catches the glow of the petrol pump globes
#                                            on the forecourt, warm white glints round the rims
#   PondMusselsLit/PondMusselsLit{A,B,C}.png the swan mussels at night: the gaping ones' nacre holds what light there is,
#                                            a faint blue-pink shine in the dry pond
#   BeeFlowersLit/BeeFlowersLit{A,B,C}.png   the bee flowers at night: they show what the bees see, violet glowing
#                                            nectar guides down the petals, the leaves gone dark
#   python art_nighttwins471.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ("HubcapsLit", "PondMusselsLit", "BeeFlowersLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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




rng = random.Random(471)

# the hubcaps: dimmed, the chrome catching the pump globes' glow
HG = (255, 214, 150)
for n in 'ABC':
    a0, r, g, b, al = parts(day('Hubcaps/Hubcaps' + n))
    lum = (r + g + b) / 3.0
    sat = np.maximum(np.maximum(r, g), b) - np.minimum(np.minimum(r, g), b)
    chrome = ((al > 0.6) & (lum > 150) & (sat < 40)) * 1.0
    hi = ((al > 0.6) & (lum > 215)) * 1.0
    rim = np.array(Image.fromarray((chrome * 255).astype('uint8'), 'L').filter(ImageFilter.FIND_EDGES)).astype(float) / 255.0
    glint = np.clip(rim * hi + hi * 0.0, 0, 1)
    ys, xs = np.nonzero(hi > 0.5)
    arc = np.zeros_like(hi)
    if len(ys):                                                               # the side of each cap facing the pumps catches it
        cy0, cx0 = ys.mean(), xs.mean()
        arc = hi * ((xs.mean() - np.arange(hi.shape[1])[None, :]) + (np.arange(hi.shape[0])[:, None] - cy0) < -18)
    a = dim(a0, chrome * 0.55, 0.3)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - arc * 0.5) + HG[k] * arc * 0.5, 0, 255)
    im = bloom(arc, HG, 2.0, 1.0, 120)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(arc, (255, 246, 220), 0.6, 1.0, 170))
    im.alpha_composite(sparks(arc, rng, 4, 0.4, 0.4, 0.9, (255, 250, 230)))
    save(im, 'HubcapsLit/HubcapsLit' + n)

# the mussels: dimmed, the nacre inside the open ones shining faint blue-pink
NC = (206, 200, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('PondMussels/PondMussels' + n))
    nac = ((al > 0.6) & (r > 180) & (g > 180) & (b > 190)) * 1.0
    a = dim(a0, nac, 0.4)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - nac * 0.65) + NC[k] * nac * 0.5, 0, 255)
    im = bloom(nac, NC, 4.0, 1.0, 120)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(nac, (230, 220, 255), 0.8, 0.8, 110))
    save(im, 'PondMusselsLit/PondMusselsLit' + n)

# the bee flowers: the leaves dark, the flowers glowing violet with their nectar guides
UV = (196, 150, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('BeeFlowers/BeeFlowers' + n))
    lum = (r + g + b) / 3.0
    flower = ((al > 0.5) & (((b > g + 30) & (b > 120)) | (lum > 185))) * 1.0
    centre = ((al > 0.5) & (lum < 60) & (flower == 0)) * 1.0
    a = dim(a0, flower, 0.3)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - flower * 0.45) + UV[k] * flower * 0.45, 0, 255)
    im = bloom(flower, UV, 3.5, 1.1, 140)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(flower, (236, 220, 255), 0.8, 1.0, 150))
    im.alpha_composite(sparks(flower, rng, 5, 0.3, 0.3, 0.7, (250, 240, 255)))
    save(im, 'BeeFlowersLit/BeeFlowersLit' + n)
print('ok')
