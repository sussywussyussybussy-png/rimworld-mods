# Round 498 of the perfect cesspit: night twins. 128x128.
#   KneelersLit/KneelersLit{A,B,C}.png         the kneelers at night: the gold thread catches the moon through the
#                                              salt rose, the wool dark
#   CenserAshLit/CenserAshLit{A,B,C}.png       the censer ash at night: the resin grains glow red in the grey, a thread
#                                              of smoke from the censer
#   CushionStarsLit/CushionStarsLit{A,B,C}.png the cushion stars at night: the cream knobs glow a cold green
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

for k in ("KneelersLit", "CenserAshLit", "CushionStarsLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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




rng = random.Random(498)

# the kneelers: the gold thread catches the moon
GO = (255, 220, 150)
for n in 'ABC':
    a0, r, g, b, al = parts(day('Kneelers/Kneelers' + n))
    gold = ((al > 0.5) & (r > 190) & (g > 140) & (b < 120)) * 1.0
    cream = ((al > 0.5) & (r > 210) & (g > 200) & (b > 170)) * 1.0
    lit = np.clip(gold + cream * 0.7, 0, 1)
    a = dim(a0, lit, 0.3)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] + lit * (40, 30, 10)[k], 0, 255)
    im = bloom(lit, GO, 2.5, 2.2, 180)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    save(im, 'KneelersLit/KneelersLit' + n)

# the censer ash: the resin grains glow red, smoke from the censer
EM = (255, 120, 60)
for n in 'ABC':
    a0, r, g, b, al = parts(day('CenserAsh/CenserAsh' + n))
    grain = ((al > 0.5) & (r > 110) & (r > g + 40) & (b < 70)) * 1.0
    a = dim(a0, grain, 0.35)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - grain) + (255, 150, 70)[k] * grain, 0, 255)
    im = bloom(grain, EM, 2.5, 2.0, 170)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(sparks(grain, rng, 10, 1.0, 0.4, 0.8, (255, 220, 140)))
    metal = ((al > 0.5) & (r > 180) & (abs(r - b) < 16) & (g > 180)) * 1.0
    if metal.sum() > 50:                                                                          # the smoke, a thread up from the censer
        ys, xs = np.nonzero(metal)
        cx, cy = xs.mean(), ys.mean()
        sm = Image.new('RGBA', (N, N), (0, 0, 0, 0)); sd = ImageDraw.Draw(sm)
        pts = [(cx + math.sin(t * 0.35) * 5 * S, cy - t * 2.2 * S) for t in range(0, 22)]
        sd.line(pts, fill=(220, 210, 200, 90), width=int(2.2 * S))
        im.alpha_composite(sm.filter(ImageFilter.GaussianBlur(1.5 * S)))
    save(im, 'CenserAshLit/CenserAshLit' + n)

# the cushion stars: the cream knobs glow a cold green
CG = (150, 255, 200)
for n in 'ABC':
    a0, r, g, b, al = parts(day('CushionStars/CushionStars' + n))
    knob = ((al > 0.5) & (r > 235) & (g > 215) & (b > 180)) * 1.0
    a = dim(a0, knob, 0.3)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - knob) + (200, 255, 225)[k] * knob, 0, 255)
    im = bloom(knob, CG, 2.0, 2.2, 170)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    save(im, 'CushionStarsLit/CushionStarsLit' + n)
print('ok')
