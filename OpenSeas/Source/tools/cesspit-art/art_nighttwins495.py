# Round 495 of the perfect cesspit: night twins. 128x128.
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

for k in ("GiantClamsLit", "BlackCoralWhipsLit", "MeteoriteFragmentsLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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




rng = random.Random(495)

# the giant clams: the mantles give back a blue light of their own
CB = (90, 170, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('GiantClams/GiantClams' + n))
    mant = ((al > 0.5) & (b > r + 30)) * 1.0
    win = ((al > 0.5) & (b > 200) & (g > 200) & (r > 160)) * 1.0
    a = dim(a0, mant, 0.3)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] + mant * (30, 70, 90)[k] + win * 60, 0, 255)
    im = bloom(mant, CB, 3.5, 1.8, 170)
    im.alpha_composite(bloom(win, (200, 255, 255), 1.5, 2.0, 200))
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    save(im, 'GiantClamsLit/GiantClamsLit' + n)

# the black coral whips: the polyps glow yellow-green along the stems
YG = (200, 255, 120)
for n in 'ABC':
    a0, r, g, b, al = parts(day('BlackCoralWhips/BlackCoralWhips' + n))
    stem = ((al > 0.5) & (g > 150) & (r > 140) & (b < 190)) * 1.0
    a = dim(a0, stem, 0.25)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] + stem * (20, 40, 0)[k], 0, 255)
    im = bloom(stem, YG, 3.0, 1.6, 160)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(sparks(stem, rng, 22, 1.0, 0.4, 0.8, (240, 255, 200)))
    save(im, 'BlackCoralWhipsLit/BlackCoralWhipsLit' + n)

# the meteorite fragments: the cut faces catch the star projector's light
ST = (200, 220, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('MeteoriteFragments/MeteoriteFragments' + n))
    lum = (r + g + b) / 3.0
    face = ((al > 0.5) & (lum > 140)) * 1.0
    a = dim(a0, face, 0.3)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - face * 0.5) + (225, 235, 255)[k] * face * 0.5, 0, 255)
    im = bloom(face, ST, 2.5, 1.4, 140)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    sp = Image.new('RGBA', (N, N), (0, 0, 0, 0)); sd = ImageDraw.Draw(sp)
    ys, xs = np.nonzero(face[::S, ::S] > 0.5)
    pick = list(zip(xs, ys)); rng.shuffle(pick)
    for x, y in pick[:3]:                                                                      # a star on each face
        for L, w in ((7, 1.0), (4, 0.6)):
            sd.line([((x - L) * S, y * S), ((x + L) * S, y * S)], fill=(240, 245, 255, 230), width=int(w * S))
            sd.line([(x * S, (y - L) * S), (x * S, (y + L) * S)], fill=(240, 245, 255, 230), width=int(w * S))
    im.alpha_composite(sp)
    save(im, 'MeteoriteFragmentsLit/MeteoriteFragmentsLit' + n)
print('ok')
