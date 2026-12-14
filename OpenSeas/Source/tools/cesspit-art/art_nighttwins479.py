# Round 479 of the perfect cesspit: night twins. 128x128.
#   CrystalShardsLit/CrystalShardsLit{A,B,C}.png   the crystal shards at night: the light they drank all day comes back
#                                                  out of them, pale violet, and the rainbows are gone
#   RakedLeavesLit/RakedLeavesLit{A,B,C}.png       the raked leaves at night: foxfire in the rotting heaps, a cold
#                                                  blue-green, the loose leaves dark
#   WrackLineLit/WrackLineLit{A,B,C}.png           the wrack line at night: sea-sparkle in the weed, blue specks that
#                                                  wink when anything stirs it
#   python art_nighttwins479.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
D = sys.argv[1]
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

for k in ("CrystalShardsLit", "RakedLeavesLit", "WrackLineLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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



rng = random.Random(479)

# the crystal shards: the light comes back out of them, pale violet; the rainbows and the floor dark
CV = (200, 176, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('CrystalShards/CrystalShards' + n))
    lum = (r + g + b) / 3.0
    sat = np.maximum(np.maximum(r, g), b) - np.minimum(np.minimum(r, g), b)
    glass = ((al > 0.6) & (lum > 150) & (sat < 60)) * 1.0
    bright = ((al > 0.6) & (lum > 225)) * 1.0                                    # the faces that caught the light
    a = dim(a0, glass * 0.0, 0.26)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - glass * 0.75) + (120, 100, 190)[k] * glass * 0.75 + CV[k] * bright * 0.6, 0, 255)
    im = bloom(glass, CV, 4.0, 1.0, 130)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(bright, (240, 230, 255), 0.6, 1.0, 150))
    im.alpha_composite(sparks(glass, rng, 4, 2.0, 0.3, 0.6, (236, 226, 255)))
    save(im, 'CrystalShardsLit/CrystalShardsLit' + n)

# the raked leaves: foxfire in the heaps, the loose leaves and the rake dark
FF = (120, 255, 210)
for n in 'ABC':
    a0, r, g, b, al = parts(day('RakedLeaves/RakedLeaves' + n))
    body = (al > 0.6) * 1.0
    heap = np.array(Image.fromarray((body * 255).astype('uint8'), 'L').filter(ImageFilter.GaussianBlur(5 * S))).astype(float) / 255.0
    heap = (heap > 0.55) * body                                                   # only where the leaves lie thick
    noise = np.array(Image.fromarray((np.random.RandomState(4790 + ord(n)).rand(N // (3 * S), N // (3 * S)) * 255).astype('uint8'), 'L').resize((N, N), Image.BICUBIC).filter(ImageFilter.GaussianBlur(2 * S))).astype(float) / 255.0
    lum = (r + g + b) / 3.0
    fine = np.array(Image.fromarray((np.random.RandomState(4795 + ord(n)).rand(N // S, N // S) * 255).astype('uint8'), 'L').resize((N, N), Image.NEAREST)).astype(float) / 255.0
    zone = heap * (noise > np.percentile(noise, 40))                              # patches of the heap where it has taken
    fox = zone * (lum > 95) * (fine > 0.35)                                       # on the paler leaves, leaf by leaf, flecked
    a = dim(a0, fox * 0.0, 0.28)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - fox * 0.65) + (90, 220, 185)[k] * fox * 0.65, 0, 255)
    im = bloom(zone, FF, 5.0, 0.75, 95)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(fox * (noise > np.percentile(noise, 80)), (200, 255, 236), 1.0, 0.8, 110))
    save(im, 'RakedLeavesLit/RakedLeavesLit' + n)

# the wrack line: sea-sparkle in the weed, blue specks
SS = (110, 190, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('WrackLine/WrackLine' + n))
    weed = ((al > 0.5) & (g > r * 0.8) & (b < 90)) * 1.0
    a = dim(a0, weed * 0.0, 0.28)
    pts = np.zeros((N, N))
    ys, xs = np.nonzero(weed[::S, ::S] > 0.5)
    pick = list(zip(xs, ys)); rng.shuffle(pick)
    dots = Image.new('RGBA', (N, N), (0, 0, 0, 0)); dd = ImageDraw.Draw(dots)
    for x, y in pick[:rng.randint(22, 30)]:
        rr = rng.uniform(0.5, 1.0)
        dd.ellipse([(x - rr) * S, (y - rr) * S, (x + rr) * S, (y + rr) * S], fill=(200, 236, 255, 255))
        pts[max(0, int(y * S) - S):int(y * S) + S, max(0, int(x * S) - S):int(x * S) + S] = 1.0
    im = bloom(pts, SS, 3.0, 1.3, 150)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(pts, SS, 1.0, 1.0, 170))
    im.alpha_composite(dots)
    save(im, 'WrackLineLit/WrackLineLit' + n)
print('ok')
