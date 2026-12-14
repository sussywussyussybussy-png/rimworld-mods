# Round 505 of the perfect cesspit: night twins. 128x128.
#   LanternScalesLit/LanternScalesLit{A,B,C}.png   the lanternfish scales at night: the little lamps in them burn blue
#   EndingTracksLit/EndingTracksLit{A,B,C}.png     the ending tracks at night: a faint cold light in every footprint,
#                                                  brightest at the last, where they stop
#   WatchersHidesLit/WatchersHidesLit{A,B,C}.png   the watchers' hides at night: the green of the lights on the fur,
#                                                  brightest in the hollows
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
for k in ("LanternScalesLit", "EndingTracksLit", "WatchersHidesLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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




rng = random.Random(505)

# the lanternfish scales: the lamps burn blue, the silver dim round them
BL = (90, 170, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('LanternScales/LanternScales' + n))
    lamp = ((al > 0.4) & (b > 200) & (r < 200) & (b > r + 40)) * 1.0
    silver = ((al > 0.5) & (r > 150) & (g > 150) & (b > 160)) * 1.0
    a = dim(a0, np.clip(lamp + silver * 0.5, 0, 1), 0.4)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - lamp) + (200, 236, 255)[k] * lamp + silver * (0, 10, 30)[k], 0, 255)
    im = bloom(lamp, BL, 2.5, 6.0, 235)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    save(im, 'LanternScalesLit/LanternScalesLit' + n)

# the ending tracks: a cold light in each print, brightest where they stop (the print nearest the middle)
CW = (200, 220, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('EndingTracks/EndingTracks' + n))
    lum = (r + g + b) / 3.0
    prints = ((al > 0.5) & (lum < 70)) * 1.0
    ys, xs = np.nonzero(prints)
    yy, xx = np.mgrid[0:N, 0:N]
    if len(xs):
        dd = np.hypot(xs - N / 2.0, ys - N / 2.0)
        k0 = dd.argmin(); ex, ey = xs[k0], ys[k0]
        far = max(1.0, np.hypot(xs - ex, ys - ey).max())
        w = np.clip(1 - np.hypot(xx - ex, yy - ey) / far, 0, 1) * 0.75 + 0.25
    else:
        w = np.ones((N, N)) * 0.5
    inner = np.array(Image.fromarray((prints * 255).astype('uint8'), 'L').filter(ImageFilter.MinFilter(5))).astype(float) / 255.0
    lit = inner * w
    a = a0.copy()
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - lit * 0.8) + CW[k] * lit * 0.7, 0, 255)
    im = bloom(lit, CW, 1.6, 1.6, 120)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    save(im, 'EndingTracksLit/EndingTracksLit' + n)

# the watchers' hides: the green of the lights on the fur, brightest in the hollows
GR = (120, 255, 170)
for n in 'ABC':
    a0, r, g, b, al = parts(day('WatchersHides/WatchersHides' + n))
    fur = (al > 0.5) * 1.0
    hollow = ((al > 0.5) & (r > 130) & (g > 110)) * 1.0
    a = dim(a0, hollow * 0.6, 0.45)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] + fur * (2, 16, 8)[k] + hollow * (10, 60, 34)[k], 0, 255)
    im = bloom(hollow, GR, 3.0, 1.0, 90)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    save(im, 'WatchersHidesLit/WatchersHidesLit' + n)
print('ok')
