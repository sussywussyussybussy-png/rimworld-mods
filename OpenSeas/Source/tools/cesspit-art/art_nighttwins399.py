# Round 399 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   FilmReelsLit/FilmReelsLit{A,B,C}.png     the spilled film at night: every frame of it lit from behind, silver, the way
#                                            the screen is, as if the film were still being shown on the floor.
#   FallenPanesLit/FallenPanesLit{A,B,C}.png the fallen glass panes at night: they hold the garden's light, cold blue-green,
#                                            brightest along the cracks and the streaks.
#   SunkBuoysLit/SunkBuoysLit{A,B,C}.png     the sunk buoys at night: the weed up their chains is grown over with little
#                                            animals that light green when the current touches them; the nun buoy's lamp
#                                            in its cage comes on, yellow, as it did when it marked the wreck.
#   python art_nighttwins399.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


for k in ("FilmReelsLit", "FallenPanesLit", "SunkBuoysLit"): os.makedirs(os.path.join(D, k), exist_ok=True)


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


# the spilled film at night: every frame lit from behind, silver
FS = (215, 228, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('FilmReels/FilmReels' + n))
    film = ((r > 70) & (r < 190) & (g > 35) & (g < 120) & (b < 80) & (r > g + 20) & (al > 0.6)) * 1.0
    a = a0.copy()
    for c, v in enumerate(FS): a[:, :, c] = a0[:, :, c] * 0.4 * (1 - film) + (a0[:, :, c] * 0.35 + v * 0.65) * film
    im = bloom(film, FS, 3.0, 1.4, 150)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(film, (255, 255, 255), 0.8, 1.2, 120))
    save(im, 'FilmReelsLit/FilmReelsLit' + n)

# the fallen panes at night: they hold the light, cold blue-green, brightest in the streaks and along the cracks
PG = (170, 235, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('FallenPanes/FallenPanes' + n))
    glass = ((g > r + 10) & (b > r) & (al > 0.2)) * 1.0
    streak = ((r > 200) & (g > 200) & (b > 200) & (al > 0.4)) * 1.0
    a = dim(a0, glass * 0.7 + streak, 0.45)
    im = bloom(glass, PG, 3.4, 0.8, 120)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(streak, PG, 1.4, 4.0, 220))
    im.alpha_composite(bloom(streak, (240, 255, 255), 0.4, 4.0, 255))
    save(im, 'FallenPanesLit/FallenPanesLit' + n)

# the sunk buoys at night: the weed on the chains lit green, and the nun buoy's lamp come on
BG, LAMP = (140, 255, 170), (255, 220, 120)
for n in 'ABC':
    a0, r, g, b, al = parts(day('SunkBuoys/SunkBuoys' + n))
    weed = ((g > r + 12) & (g > b + 12) & (al > 0.5)) * 1.0
    a = dim(a0, weed * 0.8, 0.45)
    im = bloom(weed, BG, 2.6, 2.0, 170)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    sp = sparks(weed, random.Random(3990 + ord(n)), 40, 0.8, 0.4, 0.8, (220, 255, 230))
    im.alpha_composite(bloom(np.array(sp)[:, :, 3] / 255.0, BG, 1.4, 3.0, 220))
    im.alpha_composite(sp.filter(ImageFilter.GaussianBlur(S * 0.2)))
    if n == 'C':
        lamp = np.zeros((N, N)); yy, xx = np.mgrid[0:N, 0:N]
        lamp[((xx - 28 * S) ** 2 + (yy - 64 * S) ** 2) < (5 * S) ** 2] = 1.0
        im.alpha_composite(bloom(lamp, LAMP, 5.0, 3.0, 200))
        im.alpha_composite(bloom(lamp, (255, 250, 220), 1.2, 4.0, 255))
    save(im, 'SunkBuoysLit/SunkBuoysLit' + n)
print('ok')
