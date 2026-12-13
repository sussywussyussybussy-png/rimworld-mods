# Round 411 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   BreathPoresLit/BreathPoresLit{A,B,C}.png    the black maw's breath pores at night: the warm water coming up glows a
#                                               dull rose-red in the dark mouth of each, the shimmer over it lit
#   CraterletsLit/CraterletsLit{A,B,C}.png      the hollow moon's fresh craterlets at night: the glass beads thrown out
#                                               in the splash catch the earthshine, the rays lit pale blue-white
#   SquidBeaksLit/SquidBeaksLit{A,B,C}.png      the kraken's spat beaks at night: the slick of old ink under the heap
#                                               shines blue, as the ink of the deep squid does, flecked brighter
#   python art_nighttwins411.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


for k in ("BreathPoresLit", "CraterletsLit", "SquidBeaksLit"): os.makedirs(os.path.join(D, k), exist_ok=True)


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
PR = (255, 110, 100)
for n in 'ABC':
    a0, r, g, b, al = parts(day('BreathPores/BreathPores' + n))
    lum = (r + g + b) / 3.0
    mouth = ((lum < 30) & (al > 0.6)) * 1.0
    tissue = ((r > g + 30) & (al > 0.6)) * 1.0
    shimmer = ((r > 200) & (g > 160) & (al > 0.2) & (al < 0.95)) * 1.0
    a = dim(a0, np.clip(tissue * 0.7 + shimmer, 0, 1), 0.55)
    im = bloom(np.clip(mouth + tissue * 0.4, 0, 1), PR, 3.4, 1.0, 120)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(mouth, (255, 150, 120), 0.8, 1.6, 200))
    im.alpha_composite(bloom(shimmer, (255, 210, 200), 0.4, 1.4, 150))
    save(im, 'BreathPoresLit/BreathPoresLit' + n)

# the craterlets at night: the splash of rays catches the earthshine
EB = (170, 210, 255)
rng = random.Random(411)
for n in 'ABC':
    a0, r, g, b, al = parts(day('Craterlets/Craterlets' + n))
    lum = (r + g + b) / 3.0
    rays = ((lum > 190) & (al > 0.1)) * 1.0
    floor = ((lum < 120) & (al > 0.8)) * 1.0
    a = dim(a0, np.clip(rays, 0, 1), 0.5)
    im = bloom(rays, EB, 2.6, 0.9, 90)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(rays, (210, 230, 255), 0.5, 1.3, 140))
    im.alpha_composite(sparks(rays * (1 - floor), rng, 14, 1.0, 0.4, 0.9, (235, 245, 255)))
    save(im, 'CraterletsLit/CraterletsLit' + n)

# the spat beaks at night: the old ink shines blue under the heap, flecked brighter
IB = (110, 160, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('SquidBeaks/SquidBeaks' + n))
    lum = (r + g + b) / 3.0
    beak = (al >= 0.6) * 1.0
    ink = np.clip(al * 1.8, 0, 1) * (lum < 60) * (1 - beak)
    a = dim(a0, beak * 0.3, 0.55)
    im = bloom(ink, IB, 3.4, 1.0, 95)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(ink ** 2, (150, 190, 255), 1.2, 1.2, 70))
    im.alpha_composite(sparks((ink > 0.45) * (1 - beak), rng, 22, 1.4, 0.4, 0.9, (190, 215, 255)))
    save(im, 'SquidBeaksLit/SquidBeaksLit' + n)
print('ok')
