# Round 395 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   MarqueeLettersLit/MarqueeLettersLit{A,B,C}.png   the fallen letters at night: the bulbs that are left still come on,
#                                                    warm, and the red of the letters glows a little round them.
#   GlassSeedheadsLit/GlassSeedheadsLit{A,B,C}.png   the seedheads at night: the light the flower drank comes back in its
#                                                    seeds, a gold pinpoint in every bead, the clock a ball of sparks.
#   MillMeadowLit/MillMeadowLit{A,B,C}.png           the corn weeds at night: glow-worms climb the stems and the wheat,
#                                                    green-gold sparks, and the flowers' colours go to grey.
#   python art_nighttwins395.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


for k in ('MarqueeLettersLit', 'GlassSeedheadsLit', 'MillMeadowLit'): os.makedirs(os.path.join(D, k), exist_ok=True)


def sparks(mask, rng, n, jitter, rmin, rmax, col):
    ys, xs = np.nonzero(mask[::S, ::S] > 0.5)
    pick = list(zip(xs, ys)); rng.shuffle(pick)
    sp = Image.new('RGBA', (N, N), (0, 0, 0, 0)); sd = ImageDraw.Draw(sp)
    for x, y in pick[:n]:
        dx, dy = rng.gauss(0, jitter), rng.gauss(0, jitter)
        rr = rng.uniform(rmin, rmax)
        sd.ellipse([(x + dx - rr) * S, (y + dy - rr) * S, (x + dx + rr) * S, (y + dy + rr) * S], fill=col + (rng.randint(170, 255),))
    return sp


# the marquee letters at night: the bulbs that survived come on, warm, and light the red round them
BW = (255, 214, 120)
for n in 'ABC':
    a0, r, g, b, al = parts(day('MarqueeLetters/MarqueeLetters' + n))
    bulb = ((r > 230) & (g > 215) & (b > 140) & (b < 200) & (al > 0.6)) * 1.0
    red = ((r > 150) & (g < 90) & (b < 90) & (al > 0.6)) * 1.0
    a = dim(a0, red * 0.35 + bulb, 0.45)
    im = bloom(bulb, BW, 3.2, 5.0, 190)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(red, (255, 90, 70), 1.6, 0.5, 70))
    im.alpha_composite(bloom(bulb, BW, 1.4, 6.0, 230))
    im.alpha_composite(bloom(bulb, (255, 250, 220), 0.4, 4.0, 255))
    save(im, 'MarqueeLettersLit/MarqueeLettersLit' + n)

# the glass seedheads at night: a gold pinpoint in every seed, the light the flower drank given back
GS = (255, 222, 140)
for n in 'ABC':
    a0, r, g, b, al = parts(day('GlassSeedheads/GlassSeedheads' + n))
    glass = ((g > 190) & (b > 180) & (al > 0.25)) * 1.0
    a = dim(a0, glass * 0.6, 0.5)
    im = bloom(glass, GS, 3.0, 0.7, 110)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    sp = sparks(glass, random.Random(3950 + ord(n)), 70, 0.4, 0.3, 0.6, (255, 246, 210))
    im.alpha_composite(bloom(np.array(sp)[:, :, 3] / 255.0, GS, 1.6, 2.6, 200))
    im.alpha_composite(sp.filter(ImageFilter.GaussianBlur(S * 0.2)))
    save(im, 'GlassSeedheadsLit/GlassSeedheadsLit' + n)

# the corn weeds at night: the colours go grey and glow-worms climb the stems, green-gold
GW = (170, 255, 110)
for n in 'ABC':
    a0, r, g, b, al = parts(day('MillMeadow/MillMeadow' + n))
    plant = ((al > 0.6)) * 1.0
    a0g = a0.copy(); lum = (a0[:, :, 0] + a0[:, :, 1] + a0[:, :, 2]) / 3
    for c in range(3): a0g[:, :, c] = a0[:, :, c] * 0.45 + lum * 0.55
    a = dim(a0g, np.zeros_like(al), 0.5)
    im = Image.fromarray(a.astype('uint8'), 'RGBA')
    green = ((g > r) & (g > b) & (al > 0.6)) * 1.0
    sp = sparks(green, random.Random(3951 + ord(n)), 55, 1.2, 0.55, 1.0, (230, 255, 190))
    im.alpha_composite(bloom(np.array(sp)[:, :, 3] / 255.0, GW, 2.2, 3.4, 200))
    im.alpha_composite(sp.filter(ImageFilter.GaussianBlur(S * 0.25)))
    save(im, 'MillMeadowLit/MillMeadowLit' + n)
print('ok')
