# Round 475 of the perfect cesspit: night twins. 128x128.
#   CoalSpillLit/CoalSpillLit{A,B,C}.png     the coal spill at night: a few lumps in it are still alight, a slow red
#                                            glow in their cracks, as if the tender had only just gone by
#   DandelionsLit/DandelionsLit{A,B,C}.png   the dandelions at night: the clocks hold the light like little moons, pale
#                                            silver-blue, the leaves and the yellow heads gone dark round them
#   LimeBractsLit/LimeBractsLit{A,B,C}.png   the lime bracts at night: glow-worms have climbed onto the fallen bracts,
#                                            little green-gold lights among them, and the bracts dark
#   python art_nighttwins475.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ("CoalSpillLit", "DandelionsLit", "LimeBractsLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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




rng = random.Random(475)

# the coal spill: dimmed, some of the lumps still alight, red in their cracks
EM = (255, 120, 50)
for n in 'ABC':
    a0, r, g, b, al = parts(day('CoalSpill/CoalSpill' + n))
    lum = (r + g + b) / 3.0
    lump = ((al > 0.6) & (lum < 75)) * 1.0
    noise = np.array(Image.fromarray((np.random.RandomState(4750 + ord(n)).rand(N // S, N // S) * 255).astype('uint8'), 'L').resize((N, N), Image.BICUBIC).filter(ImageFilter.GaussianBlur(3 * S))).astype(float) / 255.0
    hot = lump * (noise > np.percentile(noise, 55))
    core = np.array(Image.fromarray((hot * 255).astype('uint8'), 'L').filter(ImageFilter.MinFilter(2 * S + 1))).astype(float) / 255.0
    fine = np.array(Image.fromarray((np.random.RandomState(4760 + ord(n)).rand(N // 2, N // 2) * 255).astype('uint8'), 'L').resize((N, N), Image.BICUBIC)).astype(float) / 255.0
    crack = core * (fine > 0.62)                                                  # the brightest veins inside the hot lumps
    a = dim(a0, hot * 0.0, 0.32)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - hot * 0.8) + (150, 34, 14)[k] * hot * 0.8 + EM[k] * core * 0.35, 0, 255)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - crack) + (255, 200, 110)[k] * crack, 0, 255)
    im = bloom(hot, EM, 3.0, 0.9, 120)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(crack, (255, 190, 90), 0.5, 1.0, 170))
    im.alpha_composite(sparks(hot, rng, 3, 1.0, 0.3, 0.6, (255, 220, 140)))
    save(im, 'CoalSpillLit/CoalSpillLit' + n)

# the dandelions: the clocks shine silver-blue, the rest dark
MC = (214, 224, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('Dandelions/Dandelions' + n))
    lum = (r + g + b) / 3.0
    sat = np.maximum(np.maximum(r, g), b) - np.minimum(np.minimum(r, g), b)
    clock = ((al > 0.25) & (lum > 200) & (sat < 30)) * 1.0
    head = ((al > 0.5) & (r > 200) & (g > 140) & (b < 90)) * 1.0                  # the yellow heads, closed for the night, faint
    a = dim(a0, clock + head * 0.5, 0.28)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - clock * 0.4) + MC[k] * clock * 0.4, 0, 255)
    im = bloom(clock, MC, 3.5, 1.0, 120)
    im.alpha_composite(bloom(head, (255, 220, 120), 2.0, 0.6, 70))
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(clock, (240, 244, 255), 0.7, 1.0, 140))
    save(im, 'DandelionsLit/DandelionsLit' + n)

# the lime bracts: dark, glow-worms climbed onto them
GW = (190, 255, 120)
for n in 'ABC':
    a0, r, g, b, al = parts(day('LimeBracts/LimeBracts' + n))
    body = ((al > 0.6)) * 1.0
    a = dim(a0, body * 0.0, 0.3)
    pts = np.zeros((N, N))
    ys, xs = np.nonzero(body[::S, ::S] > 0.5)
    pick = list(zip(xs, ys)); rng.shuffle(pick)
    worms = Image.new('RGBA', (N, N), (0, 0, 0, 0)); wd = ImageDraw.Draw(worms)
    for x, y in pick[:rng.randint(4, 6)]:
        ang = rng.uniform(0, 6.28)
        for j in range(5):                                                        # a little segmented worm, the tail lit
            px, py = x + math.cos(ang) * j * 1.7, y + math.sin(ang) * j * 1.7
            rr = 1.3 if j < 3 else 1.6
            col = (60, 54, 40, 255) if j < 3 else GW + (255,)
            wd.ellipse([(px - rr) * S, (py - rr) * S, (px + rr) * S, (py + rr) * S], fill=col)
            if j >= 3: pts[int(py * S) - S:int(py * S) + S, int(px * S) - S:int(px * S) + S] = 1.0
    im = bloom(pts, GW, 4.0, 1.2, 150)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(worms)
    im.alpha_composite(bloom(pts, (230, 255, 200), 0.8, 1.0, 180))
    save(im, 'LimeBractsLit/LimeBractsLit' + n)
print('ok')
