# Round 492 of the perfect cesspit: night twins. 128x128.
#   PearlOfferingsLit/PearlOfferingsLit{A,B,C}.png   the pearl offerings at night: every pearl holds a little moon of
#                                                    its own, cold white with a blush of rose, the rings drawn in light
#   OysterSpatLit/OysterSpatLit{A,B,C}.png           the oyster spat at night: the young shells glow a sea green, faint,
#                                                    the old shell they cling to dark
#   DodgemScuffsLit/DodgemScuffsLit{A,B,C}.png       the dodgem scuffs at night: the spark-scorches still spit blue, the
#                                                    tyre arcs dark
import sys, os, math, random
#   python art_nighttwins488.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ("MeltPoolsLit", "ZodiacPaversLit", "ConfettiDriftsLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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




rng = random.Random(492)

# the melt pools: the aurora bands burn on their own, the ice rim catches it
AG = (120, 255, 170)
for n in 'ABC':
    a0, r, g, b, al = parts(day('MeltPools/MeltPools' + n))
    mx = np.maximum(np.maximum(r, g), b); mn = np.minimum(np.minimum(r, g), b)
    band = ((al > 0.5) & ((mx - mn) > 40) & (mx > 80)) * 1.0
    rim = ((al > 0.3) & ((r + g + b) / 3.0 > 180)) * 1.0
    a = dim(a0, band, 0.35)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] + band * 70 + rim * (180, 240, 220)[k] * 0.25, 0, 255)
    im = bloom(band, AG, 4.0, 1.8, 170)
    im.alpha_composite(bloom(band * (r > g), (255, 130, 200), 3.0, 1.5, 120))
    im.alpha_composite(bloom(rim, (170, 255, 220), 1.5, 0.8, 90))
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    save(im, 'MeltPoolsLit/MeltPoolsLit' + n)

# the zodiac pavers: the brass rings and signs come up in luminous star paint
SB = (170, 200, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('ZodiacPavers/ZodiacPavers' + n))
    paint = ((al > 0.5) & (g - r > 12)) * 1.0
    a = dim(a0, paint * 0.0, 0.3)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - paint * 0.9) + (215, 230, 255)[k] * paint * 0.9, 0, 255)
    big = np.array(Image.fromarray((paint * 255).astype('uint8'), 'L').filter(ImageFilter.MaxFilter(2 * S + 1))).astype(float) / 255.0
    im = bloom(big, SB, 4.0, 3.0, 220)
    im.alpha_composite(bloom(big, (220, 235, 255), 1.5, 1.5, 160))
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    over = bloom(big, SB, 2.5, 1.4, 120); oa = np.array(over); oa[:, :, 3] = (oa[:, :, 3] * (al > 0.5)).astype('uint8')
    im.alpha_composite(Image.fromarray(oa, 'RGBA'))
    save(im, 'ZodiacPaversLit/ZodiacPaversLit' + n)

# the confetti drifts: every fleck gives back a candy glow, the streamers pale
CP = (255, 170, 220)
for n in 'ABC':
    a0, r, g, b, al = parts(day('ConfettiDrifts/ConfettiDrifts' + n))
    mx = np.maximum(np.maximum(r, g), b); mn = np.minimum(np.minimum(r, g), b)
    fleck = ((al > 0.5) & ((mx - mn) > 60)) * 1.0
    paper = ((al > 0.5) & ((mx - mn) <= 60) & ((r + g + b) / 3.0 > 170)) * 1.0
    a = dim(a0, np.maximum(fleck, paper * 0.7), 0.3)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 + fleck * 0.4) + fleck * 40, 0, 255)
    col = np.zeros((N, N, 4)); col[:, :, :3] = a0[:, :, :3]
    m = np.array(Image.fromarray((fleck * 255).astype('uint8'), 'L').filter(ImageFilter.GaussianBlur(2.5 * S))).astype(float)
    col[:, :, 3] = np.clip(m * 1.8, 0, 150)
    im = Image.fromarray(col.astype('uint8'), 'RGBA').filter(ImageFilter.GaussianBlur(1.5 * S))
    im.alpha_composite(bloom(fleck, CP, 5.0, 0.6, 60))
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    save(im, 'ConfettiDriftsLit/ConfettiDriftsLit' + n)
print('ok')
