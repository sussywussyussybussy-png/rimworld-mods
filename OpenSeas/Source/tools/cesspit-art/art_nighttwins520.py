# Round 520 of the perfect cesspit: night twins. 128x128.
#   HymnSheetsLit/HymnSheetsLit{A,B,C}.png       the choir's hymn sheets at night: the paper dim, every note on the staves
#                                                lit a pale gold, as if the hymn were still being sung off them
#   FallenChainLit/FallenChainLit{A,B,C}.png     a bell's fallen chain at night: the iron dark, the hydroids grown along the
#                                                links lit in green points, a line of them down the chain
#   DiverHelmetsLit/DiverHelmetsLit{A,B,C}.png   a diver's helmet at night: the brass dim, the faceplate lit from inside a
#                                                soft blue, where a lanternfish has made its home
#   python art_nighttwins520.py "<staged Textures>/OpenSeas/Cesspit/Features"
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
def sparks(mask, rng, n, jitter, rmin, rmax, col):
    ys, xs = np.nonzero(mask[::S, ::S] > 0.5)
    pick = list(zip(xs, ys)); rng.shuffle(pick)
    sp = Image.new('RGBA', (N, N), (0, 0, 0, 0)); sd = ImageDraw.Draw(sp)
    for x, y in pick[:n]:
        dx, dy = rng.gauss(0, jitter), rng.gauss(0, jitter)
        rr = rng.uniform(rmin, rmax)
        sd.ellipse([(x + dx - rr) * S, (y + dy - rr) * S, (x + dx + rr) * S, (y + dy + rr) * S], fill=col + (rng.randint(170, 255),))
    return sp

for k in ("HymnSheetsLit", "FallenChainLit", "DiverHelmetsLit"): os.makedirs(os.path.join(D, k), exist_ok=True)

rng = random.Random(520)

# the hymn sheets: the notes lit gold on dimmed paper
GD = (255, 222, 130)
for n in 'ABC':
    a0, r, g, b, al = parts(day('HymnSheets/HymnSheets' + n))
    lum = (r + g + b) / 3.0
    paper = ((al > 0.5) & (lum > 150)) * 1.0
    closed = np.array(Image.fromarray((paper * 255).astype('uint8')).filter(ImageFilter.MaxFilter(3 * S + 1)).filter(ImageFilter.MinFilter(3 * S + 1))).astype(float) / 255.0
    notes = ((al > 0.5) & (lum < 90)) * closed
    a = dim(a0, notes, 0.32)
    for k in range(3):
        a[:, :, k] = np.clip(a[:, :, k] * (1 - notes) + (255, 236, 170)[k] * notes, 0, 255)
    im = bloom(notes * 1.5 + paper * 0.05, GD, 1.6, 2.6, 190)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    save(im, 'HymnSheetsLit/HymnSheetsLit' + n)

# the fallen chain: hydroids lit green along the links
HG = (140, 255, 190)
for n in 'ABC':
    a0, r, g, b, al = parts(day('FallenChain/FallenChain' + n))
    links = (al > 0.5) * 1.0
    a = dim(a0, links * 0.1, 0.3)
    sp = sparks(links, rng, 30, 0.8, 0.6, 1.1, (210, 255, 225))
    spm = np.array(sp)[:, :, 3].astype(float) / 255.0
    im = bloom(spm * 1.6 + links * 0.1, HG, 2.0, 2.6, 190)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(sp)
    save(im, 'FallenChainLit/FallenChainLit' + n)

# the diver's helmet: the faceplate lit from inside
BL = (150, 220, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('DiverHelmets/DiverHelmets' + n))
    lum = (r + g + b) / 3.0
    dark = ((al > 0.5) & (lum < 110) & (b >= r - 4)) * 1.0
    small = dark[::S, ::S] > 0.5
    seen, best = np.zeros_like(small), []
    for y0 in range(128):
        for x0 in range(128):
            if not small[y0, x0] or seen[y0, x0]: continue
            comp, st = [], [(y0, x0)]; seen[y0, x0] = True
            while st:
                y, x = st.pop(); comp.append((y, x))
                for yy, xx in ((y + 1, x), (y - 1, x), (y, x + 1), (y, x - 1)):
                    if 0 <= yy < 128 and 0 <= xx < 128 and small[yy, xx] and not seen[yy, xx]:
                        seen[yy, xx] = True; st.append((yy, xx))
            if len(comp) > len(best): best = comp
    ys_ = [p[0] for p in best]; xs_ = [p[1] for p in best]
    gm = Image.new('L', (N, N), 0)
    ImageDraw.Draw(gm).ellipse([(min(xs_) + 0.5) * S, (min(ys_) + 0.5) * S, (max(xs_) + 0.5) * S, (max(ys_) + 0.5) * S], fill=255)
    glass = np.array(gm.filter(ImageFilter.GaussianBlur(0.6 * S))).astype(float) / 255.0 * ((al > 0.5) * 1.0)
    a = dim(a0, glass, 0.34)
    for k in range(3):
        a[:, :, k] = np.clip(a[:, :, k] * (1 - glass * 0.85) + (190, 236, 255)[k] * glass * 0.85, 0, 255)
    im = bloom(glass * 1.5, BL, 2.6, 2.8, 210)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    sp = sparks(glass, rng, 3, 0.5, 0.8, 1.2, (255, 255, 255))
    im.alpha_composite(sp)
    save(im, 'DiverHelmetsLit/DiverHelmetsLit' + n)
print('ok')
