# Round 467 of the perfect cesspit: night twins. 128x128.
#   CatchLightsLit/CatchLightsLit{A,B,C}.png   the catch lights at night: the window reflected in the eye has a lamp lit
#                                              behind it now, warm yellow, though there is still no window
#   SpanglesLit/SpanglesLit{A,B,C}.png         the spangles at night: every disc in the ring's sawdust catching the
#                                              naphtha flares round the cages, gold sparks in the dark
#   FrozenFishLit/FrozenFishLit{A,B,C}.png     the fish in the ice at night: they were lantern-bellied, and the lights
#                                              along their bellies are still on inside the ice, a cold blue
#   python art_nighttwins467.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ("CatchLightsLit", "SpanglesLit", "FrozenFishLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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


rng = random.Random(467)

# the catch lights: dimmed, the reflected window lit warm from behind
LW = (255, 206, 130)
for n in 'ABC':
    a0, r, g, b, al = parts(day('CatchLights/CatchLights' + n))
    win = ((al > 0.5) & (r > 225) & (g > 225) & (b > 215)) * 1.0
    a = dim(a0, win, 0.45)
    for k in range(3): a[:, :, k] = a[:, :, k] * (1 - win * 0.55) + LW[k] * win * 0.55
    im = bloom(win, LW, 5.0, 1.3, 170)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(win, (255, 240, 200), 1.2, 0.9, 140))
    save(im, 'CatchLightsLit/CatchLightsLit' + n)

# the spangles: dimmed, each disc catching the flares, gold sparks
FL = (255, 196, 110)
for n in 'ABC':
    a0, r, g, b, al = parts(day('Spangles/Spangles' + n))
    disc = ((al > 0.6) & (np.maximum(np.maximum(r, g), b) > 150)) * 1.0
    hi = ((al > 0.6) & (r > 220) & (g > 200)) * 1.0
    a = dim(a0, disc, 0.35)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - disc * 0.3) + FL[k] * disc * 0.3, 0, 255)
    im = bloom(disc, FL, 3.0, 1.2, 150)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(hi, (255, 246, 210), 0.8, 1.2, 200))
    im.alpha_composite(sparks(hi, rng, 10, 0.4, 0.4, 0.9, (255, 250, 220)))
    save(im, 'SpanglesLit/SpanglesLit' + n)

# the frozen fish: the ice dimmed, the fish's belly lights still on inside it
LB = (120, 220, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('FrozenFish/FrozenFish' + n))
    lum = (r + g + b) / 3.0
    fish = ((al > 0.6) & (lum < 195) & ~((b > r + 40) & (lum > 170))) * 1.0
    fb = np.array(Image.fromarray((fish * 255).astype('uint8'), 'L').filter(ImageFilter.MinFilter(5))).astype(float) / 255.0
    ys, xs = np.nonzero(fb > 0.5)
    belly = np.zeros_like(fb)
    if len(ys):
        for x in range(xs.min(), xs.max() + 1, 1):
            col = ys[xs == x]
            if len(col) == 0: continue
            y = col.max()
            belly[max(0, y - 6):y + 1, x] = 1.0
    a = dim(a0, np.clip(fish * 0.5 + belly, 0, 1), 0.4)
    for k in range(3): a[:, :, k] = a[:, :, k] * (1 - belly * 0.6) + LB[k] * belly * 0.6
    im = bloom(fish, LB, 6.0, 0.9, 110)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(belly, (200, 245, 255), 1.0, 1.2, 180))
    im.alpha_composite(sparks(belly, rng, 9, 0.2, 0.5, 0.9, (230, 250, 255)))
    save(im, 'FrozenFishLit/FrozenFishLit' + n)
print('ok')
