# Round 403 of the perfect cesspit: night twins drawn over their day art. 128x128.
# Round 407 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   FallingBubblesLit/FallingBubblesLit{A,B,C}.png  the falling bubbles at night: each carries a little of the sea's
#                                                   light down with it, plankton caught in the skin, so the trails are
#                                                   strings of blue-green beads going away into the dark
#   PulseRipplesLit/PulseRipplesLit{A,B,C}.png      the beating heart's pulse ripples at night: the raised rings glow
#                                                   dull red with each beat, brightest at the crest
#   BilgeSlickLit/BilgeSlickLit{A,B,C}.png          the bilge slicks at night: the ships' stern lanterns are lit above,
#                                                   and the sheen catches them and throws their gold down through the
#                                                   surface in broken streaks
#   python art_nighttwins407.py "<staged Textures>/OpenSeas/Cesspit/Features"
#   python art_nighttwins403.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


for k in ("FallingBubblesLit", "PulseRipplesLit", "BilgeSlickLit"): os.makedirs(os.path.join(D, k), exist_ok=True)


def sparks(mask, rng, n, jitter, rmin, rmax, col):
    ys, xs = np.nonzero(mask[::S, ::S] > 0.5)
    pick = list(zip(xs, ys)); rng.shuffle(pick)
    sp = Image.new('RGBA', (N, N), (0, 0, 0, 0)); sd = ImageDraw.Draw(sp)
    for x, y in pick[:n]:
        dx, dy = rng.gauss(0, jitter), rng.gauss(0, jitter)
        rr = rng.uniform(rmin, rmax)
        sd.ellipse([(x + dx - rr) * S, (y + dy - rr) * S, (x + dx + rr) * S, (y + dy + rr) * S], fill=col + (rng.randint(170, 255),))
    return sp



# the falling bubbles at night: blue-green beads
BG = (140, 240, 220)
for n in 'ABC':
    a0, r, g, b, al = parts(day('FallingBubbles/FallingBubbles' + n))
    rim = ((r > 200) & (g > 220) & (al > 0.5)) * 1.0
    body = ((al > 0.12) & (al < 0.5)) * 1.0
    a = dim(a0, np.clip(rim + body * 0.6, 0, 1), 0.5)
    im = bloom(np.clip(rim + body, 0, 1), BG, 2.4, 1.1, 120)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(body, BG, 0.6, 1.4, 120))
    im.alpha_composite(bloom(rim, (225, 255, 248), 0.4, 1.6, 170))
    save(im, 'FallingBubblesLit/FallingBubblesLit' + n)

# the pulse ripples at night: the crests glow dull red
PR = (255, 95, 90)
for n in 'ABC':
    a0, r, g, b, al = parts(day('PulseRipples/PulseRipples' + n))
    lum = (r + g + b) / 3.0
    crest = ((lum > np.percentile(lum[al > 0.3], 70) if (al > 0.3).any() else lum > 999) & (al > 0.3)) * 1.0
    a = dim(a0, crest, 0.55)
    im = bloom(crest, PR, 3.0, 1.0, 120)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(crest, (255, 160, 140), 0.5, 1.4, 150))
    save(im, 'PulseRipplesLit/PulseRipplesLit' + n)

# the bilge slicks at night: lantern gold thrown down through the sheen in broken streaks
LG = (255, 200, 120)
rng = random.Random(407)
for n in 'ABC':
    a0, r, g, b, al = parts(day('BilgeSlick/BilgeSlick' + n))
    sheen = (al > 0.18) * 1.0
    yy, xx = np.mgrid[0:N, 0:N] / float(S)
    ang = rng.uniform(0, 3.14)
    wave = np.sin((xx * math.cos(ang) + yy * math.sin(ang)) * 0.42 + np.sin(yy * 0.17 + xx * 0.11) * 1.6)
    broken = np.sin(xx * 0.9 + yy * 0.37) * np.sin(yy * 0.8 - xx * 0.29)
    streak = ((wave > 0.93) & (broken > -0.2)) * sheen
    a = dim(a0, np.clip(sheen * 0.5 + streak, 0, 1), 0.5)
    im = bloom(sheen, LG, 3.2, 0.7, 70)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(streak, LG, 0.5, 1.2, 150))
    im.alpha_composite(sparks(streak, rng, 8, 0.8, 0.5, 1.0, (255, 240, 200)))
    save(im, 'BilgeSlickLit/BilgeSlickLit' + n)
print('ok')
