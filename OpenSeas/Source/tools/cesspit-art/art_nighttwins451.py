# Round 451 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SealHolesLit/SealHolesLit{A,B,C}.png              the seal holes at night: the pale light of the sky over the ice
#                                                     comes down through each breathing hole and lies in it, ice-blue
#   MedicineBottlesLit/MedicineBottlesLit{A,B,C}.png  the medicine bottles at night: the night ward's clocks were painted
#                                                     with radium, and the paint was mixed in these; the glass glows green
#   ButtercupsLit/ButtercupsLit{A,B,C}.png            the buttercups at night: glow-worms in the pasture, the females
#                                                     up on the clover with their tails lit yellow-green
#   python art_nighttwins451.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ("SealHolesLit", "MedicineBottlesLit", "ButtercupsLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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



rng = random.Random(451)

# the seal holes: dimmed, the dark water of each hole lit from above, ice-blue, brightest in the middle
IB = (170, 225, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('SealHoles/SealHoles' + n))
    hole = ((al > 0.6) & ((r + g + b) < 300)) * 1.0
    a = dim(a0, np.zeros_like(hole), 0.5)
    for k in range(3): a[..., k] = a[..., k] * (1 - hole * 0.6) + IB[k] * hole * 0.6
    im = bloom(hole, IB, 3.0, 1.0, 120)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    core = np.array(Image.fromarray((hole * 255).astype('uint8'), 'L').filter(ImageFilter.MinFilter(4 * S + 1))).astype(float) / 255.0
    im.alpha_composite(bloom(core, (235, 250, 255), 2.0, 1.2, 160))
    save(im, 'SealHolesLit/SealHolesLit' + n)

# the medicine bottles: dimmed, the glass of every bottle and shard glowing radium green
RG = (150, 255, 120)
for n in 'ABC':
    a0, r, g, b, al = parts(day('MedicineBottles/MedicineBottles' + n))
    glass = (al > 0.85) * 1.0
    a = dim(a0, np.zeros_like(glass), 0.4)
    for k in range(3): a[..., k] = a[..., k] * (1 - glass * 0.5) + RG[k] * glass * 0.5
    im = bloom(glass, RG, 2.6, 0.9, 110)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    save(im, 'MedicineBottlesLit/MedicineBottlesLit' + n)

# the buttercups: dimmed to night, the flowers shut grey, and glow-worms on the clover
GW = (220, 255, 110)
for n in 'ABC':
    a0, r, g, b, al = parts(day('Buttercups/Buttercups' + n))
    leaf = ((al > 0.6) & (g > r + 20)) * 1.0
    a = dim(a0, np.zeros_like(leaf), 0.35)
    im = Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA')
    pts = np.zeros_like(leaf)
    ys, xs = np.nonzero(leaf[::S, ::S] > 0.5)
    pick = list(zip(xs, ys)); rng.shuffle(pick)
    for x, y in pick[:rng.randint(9, 13)]:
        pts[y * S - S // 2:y * S + S // 2 + 1, x * S - S // 2:x * S + S // 2 + 1] = 1.0
    im.alpha_composite(bloom(pts, GW, 3.2, 2.4, 200))
    im.alpha_composite(bloom(pts, (250, 255, 220), 0.4, 2.0, 240))
    save(im, 'ButtercupsLit/ButtercupsLit' + n)
print('ok')
