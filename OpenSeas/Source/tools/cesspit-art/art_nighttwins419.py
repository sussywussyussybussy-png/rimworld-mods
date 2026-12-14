# Round 419 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   StressCracksLit/StressCracksLit{A,B,C}.png  the unbottom's crazed slabs at night: the white fill of the cracks glows
#                                               faint blue-white, as if the stone were lit from inside, brightest where
#                                               they branch
#   SnailTrailLit/SnailTrailLit{A,B,C}.png      the garden's snail trails at night: the silver slime glows a faint green,
#                                               the snail at the end of it dark
#   SiftedGritLit/SiftedGritLit{A,B,C}.png      the unbottom's sifted grit at night: a warm light falls on the cone from
#                                               straight above, from the floor overhead, and the grains landing glint in it
#   python art_nighttwins419.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ("StressCracksLit", "SnailTrailLit", "SiftedGritLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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


rng = random.Random(419)

# the cracks at night: lit blue-white from inside the stone
CB = (160, 200, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('StressCracks/StressCracks' + n))
    lum = (r + g + b) / 3.0
    fill = ((lum > 120) & (al > 0.5)) * 1.0
    a = dim(a0, fill, 0.55)
    im = bloom(fill, CB, 2.6, 1.0, 85)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(fill, (210, 230, 255), 0.3, 1.2, 120))
    save(im, 'StressCracksLit/StressCracksLit' + n)

# the snail trails at night: the slime glows faint green
TG = (160, 255, 170)
for n in 'ABC':
    a0, r, g, b, al = parts(day('SnailTrail/SnailTrail' + n))
    lum = (r + g + b) / 3.0
    sat = np.max(a0[:, :, :3], axis=2) - np.min(a0[:, :, :3], axis=2)
    slime = ((lum > 140) & (sat < 50) & (al > 0.15)) * 1.0
    a = dim(a0, slime, 0.5)
    im = bloom(slime, TG, 2.4, 1.0, 80)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(slime, (200, 255, 210), 0.3, 1.0, 90))
    im.alpha_composite(sparks(slime, rng, 14, 1.0, 0.3, 0.6, (220, 255, 225)))
    save(im, 'SnailTrailLit/SnailTrailLit' + n)

# the grit at night: a warm light from straight above on the cone, the grains glinting in it
GW = (255, 220, 160)
for n in 'ABC':
    a0, r, g, b, al = parts(day('SiftedGrit/SiftedGrit' + n))
    solid = (al > 0.6) * 1.0
    ys, xs = np.nonzero(solid[::S, ::S])
    cx, cy = (xs.mean(), ys.mean()) if len(xs) else (64, 64)
    yy, xx = np.mgrid[0:N, 0:N] / S
    pool = np.clip(1 - np.hypot(xx - cx, yy - cy) / 26.0, 0, 1)
    a = dim(a0, np.clip(pool * 1.2, 0, 1), 0.45)
    for c, k in zip(range(3), (1.08, 1.0, 0.86)): a[:, :, c] = np.clip(a[:, :, c] * (1 + (k - 1) * pool), 0, 255)
    im = bloom(pool * solid, GW, 5.0, 0.7, 60)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(sparks(pool * solid > 0.35, rng, 22, 1.2, 0.3, 0.6, (255, 240, 200)))
    save(im, 'SiftedGritLit/SiftedGritLit' + n)
print('ok')
