# Round 455 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   BrazierAshLit/BrazierAshLit{A,B,C}.png      the brazier ash at night: the braziers are alight, and what falls out of
#                                               them still burns, the charcoal glowing ember-red in the grey ash
#   HallWreathsLit/HallWreathsLit{A,B,C}.png    the hall's wreaths at night: whoever lays them sets candle stubs in them
#                                               after dark, three or four to a wreath, lit
#   MarineSnowLit/MarineSnowLit{A,B,C}.png      the marine snow at night: the flakes are full of the small things that
#                                               glow, and in the dark the drift sparkles blue-green where it is stirred
#   python art_nighttwins455.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ("BrazierAshLit", "HallWreathsLit", "MarineSnowLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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
rng = random.Random(455)

# the brazier ash: dimmed, the charcoal glowing ember-red, the ash round it warm
EM = (255, 120, 40)
for n in 'ABC':
    a0, r, g, b, al = parts(day('BrazierAsh/BrazierAsh' + n))
    coal = ((al > 0.8) & ((r + g + b) < 200)) * 1.0
    ash = ((al > 0.2) & ((r + g + b) > 300)) * 1.0
    a = dim(a0, np.zeros_like(coal), 0.4)
    core = np.array(Image.fromarray((coal * 255).astype('uint8'), 'L').filter(ImageFilter.MinFilter(3))).astype(float) / 255.0
    for k in range(3): a[..., k] = a[..., k] * (1 - core * 0.7) + EM[k] * core * 0.7
    im = bloom(ash, (255, 150, 80), 6.0, 0.25, 60)
    im.alpha_composite(bloom(coal, EM, 2.4, 1.0, 140))
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(sparks(core, rng, 14, 0.6, 0.4, 0.9, (255, 220, 140)))
    save(im, 'BrazierAshLit/BrazierAshLit' + n)

# the wreaths: dimmed, and candle stubs set in them, lit
FL = (255, 200, 110)
for n in 'ABC':
    a0, r, g, b, al = parts(day('HallWreaths/HallWreaths' + n))
    body = (al > 0.7) * 1.0
    a = dim(a0, np.zeros_like(body), 0.4)
    im = Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA')
    ys, xs = np.nonzero(body[::S, ::S] > 0.5)
    cy, cx = ys.mean(), xs.mean()
    ring = [(x, y) for x, y in zip(xs, ys) if 18 < math.hypot(x - cx, y - cy) < 30]
    rng.shuffle(ring)
    picked = []
    for x, y in ring:
        if all(math.hypot(x - px, y - py) > 14 for px, py in picked): picked.append((x, y))
        if len(picked) >= rng.randint(3, 4): break
    flames = np.zeros((N, N))
    cd = ImageDraw.Draw(im)
    for x, y in picked:
        cd.rectangle([(x - 1.6) * S, (y - 2.5) * S, (x + 1.6) * S, (y + 2.5) * S], fill=(226, 214, 186, 255), outline=(40, 34, 30, 255), width=max(1, int(0.5 * S)))
        cd.ellipse([(x - 0.8) * S, (y - 4.6) * S, (x + 0.8) * S, (y - 2.2) * S], fill=(255, 236, 170, 255))
        flames[int((y - 3.4) * S) - S:int((y - 3.4) * S) + S, int(x * S) - S:int(x * S) + S] = 1.0
    glow = bloom(flames, FL, 8.0, 7.0, 170)
    glow.alpha_composite(im)
    glow.alpha_composite(bloom(flames, (255, 245, 210), 1.2, 3.0, 230))
    save(glow, 'HallWreathsLit/HallWreathsLit' + n)

# the marine snow: dimmed, and sparkling blue-green where it lies
BG = (120, 230, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('MarineSnow/MarineSnow' + n))
    flake = ((al > 0.5) & ((r + g + b) > 420)) * 1.0
    drift = (al > 0.15) * 1.0
    a = dim(a0, np.zeros_like(flake), 0.35)
    im = bloom(drift, BG, 6.0, 0.35, 50)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    sp = sparks(flake, rng, 22, 0.8, 0.4, 1.0, (200, 250, 255))
    glow = np.array(sp).astype(float)[:, :, 3] / 255.0
    im.alpha_composite(bloom(glow, BG, 2.2, 2.2, 200))
    im.alpha_composite(sp)
    save(im, 'MarineSnowLit/MarineSnowLit' + n)
print('ok')
