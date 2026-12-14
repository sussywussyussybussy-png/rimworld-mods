# Round 517 of the perfect cesspit: night twins. 128x128.
#   ThistlesLit/ThistlesLit{A,B,C}.png         the pasture's thistles at night: the plants dark, a glow-worm lit cold green
#                                              at the tips of the bracts round every purple head
#   SeaCabbagesLit/SeaCabbagesLit{A,B,C}.png   the sea cabbages at night: the frilled leaves dark, glowing aqua sea slugs on
#                                              them, each with a short trail of light behind it
#   VertebraeLit/VertebraeLit{A,B,C}.png       a vertebra at night: the bone dim, the hole the cord went through full of a
#                                              pale violet light that spills a little over the rim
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
for k in ("ThistlesLit", "SeaCabbagesLit", "VertebraeLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
for k in ("PearlOfferingsLit", "OysterSpatLit", "DodgemScuffsLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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





rng = random.Random(517)

# the thistles: glow-worms at the tips round each purple head
GW = (170, 255, 140)
for n in 'ABC':
    a0, r, g, b, al = parts(day('Thistles/Thistles' + n))
    heads = ((al > 0.4) & (r > g + 50) & (b > g + 50)) * 1.0
    a = dim(a0, heads * 0.3, 0.3)
    sp = sparks(heads, rng, 22, 1.6, 0.7, 1.2, (220, 255, 190))
    spm = np.array(sp)[:, :, 3].astype(float) / 255.0
    im = bloom(spm * 1.6 + heads * 0.15, GW, 2.4, 2.8, 200)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(sp)
    save(im, 'ThistlesLit/ThistlesLit' + n)

# the sea cabbages: glowing slugs grazing, each with a trail behind it
AQ = (110, 255, 210)
for n in 'ABC':
    a0, r, g, b, al = parts(day('SeaCabbages/SeaCabbages' + n))
    leaf = (al > 0.5) * 1.0
    a = dim(a0, leaf * 0.12, 0.3)
    ys, xs = np.nonzero(leaf[::S, ::S] > 0.5)
    pick = list(zip(xs, ys)); rng.shuffle(pick)
    sp = Image.new('RGBA', (N, N), (0, 0, 0, 0)); sd = ImageDraw.Draw(sp)
    for x, y in pick[:9]:
        ang = rng.uniform(0, 2 * math.pi)
        for k in range(7):
            px, py = x - math.cos(ang) * k * 1.6, y - math.sin(ang) * k * 1.6
            ang += rng.uniform(-0.3, 0.3)
            rr = 1.5 if k == 0 else 0.7
            al_ = 255 if k == 0 else int(200 * (1 - k / 7.0))
            sd.ellipse([(px - rr) * S, (py - rr) * S, (px + rr) * S, (py + rr) * S], fill=(200, 255, 240, al_))
    spm = np.array(sp)[:, :, 3].astype(float) / 255.0
    im = bloom(spm * 1.4 + leaf * 0.08, AQ, 2.2, 2.6, 190)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(sp)
    save(im, 'SeaCabbagesLit/SeaCabbagesLit' + n)

# the vertebrae: the marrow lit violet in the hole
VI = (200, 170, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('Vertebrae/Vertebrae' + n))
    lum = (r + g + b) / 3.0
    bright = Image.fromarray(((al > 0.5) & (lum > 150)).astype('uint8') * 255)
    closed = np.array(bright.filter(ImageFilter.MaxFilter(9 * S + 1 if (9 * S) % 2 == 0 else 9 * S)).filter(ImageFilter.MinFilter(9 * S + 1 if (9 * S) % 2 == 0 else 9 * S))).astype(float) / 255.0
    hole = ((al > 0.5) & (lum < 90)) * closed
    a = dim(a0, hole, 0.42)
    for k in range(3):
        a[:, :, k] = np.clip(a[:, :, k] * (1 - hole) + (226, 206, 255)[k] * hole, 0, 255)
    im = bloom(hole * 1.6 + ((al > 0.5) & (lum > 150)) * 0.06, VI, 2.4, 2.8, 200)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    save(im, 'VertebraeLit/VertebraeLit' + n)
print('ok')
