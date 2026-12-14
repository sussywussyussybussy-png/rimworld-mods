# Round 513 of the perfect cesspit: night twins. 128x128.
#   DrownedRosesLit/DrownedRosesLit{A,B,C}.png   the drowned roses at night: the anemones glow rose-red from inside, the
#                                                tentacle tips brighter; the black stems dark
#   EggFestoonsLit/EggFestoonsLit{A,B,C}.png     the egg festoons at night: the young krakens in the eggs lit cyan, the
#                                                clear shells a faint blue round them
#   WildTussocksLit/WildTussocksLit{A,B,C}.png   the wild tussocks at night: the grass dark, sea-fireflies winking
#                                                yellow-green all over it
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
for k in ("DrownedRosesLit", "EggFestoonsLit", "WildTussocksLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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





rng = random.Random(513)

# the drowned roses: the anemones lit rose-red from inside, their rims brighter
RR = (255, 90, 120)
for n in 'ABC':
    a0, r, g, b, al = parts(day('DrownedRoses/DrownedRoses' + n))
    red = ((al > 0.4) & (r > g + 60) & (r > b + 30)) * 1.0
    pale = ((al > 0.4) & (r > 200) & (g > 120) & (b > 130) & (r > g + 30)) * 1.0
    a = dim(a0, np.clip(red + pale, 0, 1), 0.4)
    for k in range(3):
        a[:, :, k] = np.clip(a[:, :, k] * (1 - red) + (255, 120, 140)[k] * red, 0, 255)
        a[:, :, k] = a[:, :, k] * (1 - pale) + (255, 225, 230)[k] * pale
    im = bloom(red + pale, RR, 2.4, 2.4, 190)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    save(im, 'DrownedRosesLit/DrownedRosesLit' + n)

# the egg festoons: the krakenlings inside lit cyan, the shells faint blue
CY = (110, 230, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('EggFestoons/EggFestoons' + n))
    lum = (r + g + b) / 3.0
    young = ((al > 0.4) & (r > g + 25) & (r > b + 50)) * 1.0
    shell = ((al > 0.3) & (lum > 150)) * 1.0
    a = dim(a0, np.clip(young + shell * 0.5, 0, 1), 0.38)
    for k in range(3):
        a[:, :, k] = np.clip(a[:, :, k] * (1 - young) + (170, 250, 255)[k] * young + shell * (0, 18, 40)[k], 0, 255)
    sp = sparks(young, rng, 70, 0.2, 0.6, 1.1, (230, 255, 255))
    im = bloom(young + shell * 0.3, CY, 2.2, 2.6, 190)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(sp)
    save(im, 'EggFestoonsLit/EggFestoonsLit' + n)

# the wild tussocks: the grass dark, fireflies all over it, the flowers faintly lit
FF = (230, 255, 140)
for n in 'ABC':
    a0, r, g, b, al = parts(day('WildTussocks/WildTussocks' + n))
    grass = (al > 0.5) * 1.0
    flowers = ((al > 0.5) & (((r > 220) & (g > 220) & (b > 220)) | ((b > r + 50) & (b > 180)))) * 1.0
    a = dim(a0, flowers * 0.6, 0.32)
    sp = sparks(grass, rng, 46, 1.2, 0.9, 1.5, (245, 255, 170))
    spm = np.array(sp)[:, :, 3].astype(float) / 255.0
    im = bloom(spm * 1.5 + flowers * 0.3, FF, 2.6, 2.8, 200)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(sp)
    save(im, 'WildTussocksLit/WildTussocksLit' + n)
print('ok')
