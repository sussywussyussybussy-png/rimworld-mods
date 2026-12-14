# Round 435 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SeaGlassLit/SeaGlassLit{A,B,C}.png      the sea glass at night: each frosted piece catches the faint light of the
#                                           mirror hall and holds it, glowing softly in its own colour from inside
#   PeleTearsLit/PeleTearsLit{A,B,C}.png    Pele's tears at night: the red fleck inside some of the drops is still
#                                           warm, and each tear shows a dull ember-red core through the black glass
#   SnotFlowersLit/SnotFlowersLit{A,B,C}.png  the snot flowers at night: the bone worms' plumes glow a faint coral-pink
#                                           with the bacteria living in them, a red haze over the bone
#   python art_nighttwins435.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ("SeaGlassLit", "PeleTearsLit", "SnotFlowersLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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

rng = random.Random(435)

# the sea glass: each piece glows softly in its own colour
for n in 'ABC':
    a0, r, g, b, al = parts(day('SeaGlass/SeaGlass' + n))
    glass = ((al > 0.6) & ((r + g + b) > 260)) * 1.0
    a = dim(a0, glass, 0.55)
    col = np.clip(a0[..., :3] * 1.5 + 40, 0, 255)
    for k in range(3): a[..., k] = a[..., k] * (1 - glass * 0.6) + col[..., k] * glass * 0.6
    blur = Image.fromarray(np.dstack([col, glass[..., None] * 255]).astype('uint8'), 'RGBA').filter(ImageFilter.GaussianBlur(3 * S))
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0)); im.alpha_composite(blur); im.alpha_composite(blur)
    im.alpha_composite(Image.fromarray(np.dstack([col, glass[..., None] * 255]).astype('uint8'), 'RGBA').filter(ImageFilter.GaussianBlur(1.2 * S)))
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(sparks(glass, rng, 10, 0.5, 0.3, 0.6, (240, 255, 250)))
    save(im, 'SeaGlassLit/SeaGlassLit' + n)

# Pele's tears: an ember-red core through the black glass
ER = (255, 110, 40)
for n in 'ABC':
    a0, r, g, b, al = parts(day('PeleTears/PeleTears' + n))
    drop = ((al > 0.8) & ((r + g + b) < 160)) * 1.0
    core = np.array(Image.fromarray((drop * 255).astype('uint8')).filter(ImageFilter.MinFilter(2 * S + 1)).filter(ImageFilter.GaussianBlur(1.5 * S))) / 255.0
    a = dim(a0, drop, 0.6)
    for k in range(3): a[..., k] = a[..., k] * (1 - core * 0.55) + ER[k] * core * 0.55
    im = bloom(drop, ER, 2.5, 0.8, 90)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(core, (255, 200, 120), 0.8, 1.4, 150))
    save(im, 'PeleTearsLit/PeleTearsLit' + n)

# the snot flowers: the plumes glow faint coral-pink
CP = (255, 120, 140)
for n in 'ABC':
    a0, r, g, b, al = parts(day('SnotFlowers/SnotFlowers' + n))
    plume = ((r > 150) & (g < 140) & (b < 150) & (al > 0.4)) * 1.0
    a = dim(a0, plume, 0.5)
    plume = plume * (np.array(Image.fromarray((al * 255).astype('uint8')).filter(ImageFilter.MinFilter(3))) / 255.0 > 0.5)
    for k in range(3): a[..., k] = a[..., k] * (1 - plume * 0.15) + CP[k] * plume * 0.15
    im = bloom(plume, CP, 3.0, 1.3, 120)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(plume, (255, 90, 110), 0.6, 0.9, 110))
    im.alpha_composite(sparks(plume, rng, 30, 0.6, 0.3, 0.6, (255, 220, 230)))
    save(im, 'SnotFlowersLit/SnotFlowersLit' + n)
print('ok')
