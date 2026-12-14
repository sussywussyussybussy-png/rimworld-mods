# Round 509 of the perfect cesspit: night twins. 128x128.
#   FallenScoreboardsLit/FallenScoreboardsLit{A,B,C}.png  the fallen scoreboard at night: the cracked screen flickers
#                                                         up green with its last game on it
#   SpongeSaplingsLit/SpongeSaplingsLit{A,B,C}.png        the sponge saplings at night: the glass lattice carries the
#                                                         floor's glow up to the frill, palest blue lace
#   PaleUrchinsLit/PaleUrchinsLit{A,B,C}.png              the pale urchins at night: a point of lilac light at every
#                                                         spine's tip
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
for k in ("FallenScoreboardsLit", "SpongeSaplingsLit", "PaleUrchinsLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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



rng = random.Random(509)

# the fallen scoreboard: the dark glass lit green, the ghosted game bright in it, the crack white-hot
GN = (110, 255, 200)
for n in 'ABC':
    a0, r, g, b, al = parts(day('FallenScoreboards/FallenScoreboards' + n))
    glass = ((al > 0.5) & (r < 70) & (g > r + 10) & (b > r + 10)) * 1.0
    ghost = ((al > 0.4) & (g > 75) & (g > r + 30) & (b > r + 20)) * 1.0
    scr = np.array(Image.fromarray((glass * 255).astype('uint8'), 'L').filter(ImageFilter.MaxFilter(9))).astype(float) / 255.0
    crack = ((al > 0.4) & ((r + g + b) / 3.0 > 150)) * scr
    yy = np.mgrid[0:N, 0:N][0]
    flick = 0.75 + 0.25 * np.sin(yy / (3.0 * S) + rng.uniform(0, 6))                  # the scan bands of a dying screen
    a = dim(a0, np.clip(glass + ghost + crack, 0, 1), 0.45)
    for k in range(3):
        a[:, :, k] = np.clip(a[:, :, k] + glass * flick * (16, 64, 48)[k], 0, 255)
        a[:, :, k] = a[:, :, k] * (1 - ghost) + (170, 255, 215)[k] * ghost
        a[:, :, k] = a[:, :, k] * (1 - crack) + (230, 255, 245)[k] * crack
    im = bloom(glass * 0.5 + ghost + crack, GN, 2.4, 1.6, 150)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    save(im, 'FallenScoreboardsLit/FallenScoreboardsLit' + n)

# the sponge saplings: the pale lattice glows palest blue, brightest at the frills
BL = (150, 200, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('SpongeSaplings/SpongeSaplings' + n))
    lum = (r + g + b) / 3.0
    lace = ((al > 0.3) & (lum > 185)) * 1.0
    glassy = ((al > 0.3) & (lum > 140)) * 1.0
    a = dim(a0, np.clip(lace + glassy * 0.4, 0, 1), 0.4)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - lace) + (215, 238, 255)[k] * lace + glassy * (0, 12, 34)[k], 0, 255)
    im = bloom(lace, BL, 2.2, 2.4, 170)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    save(im, 'SpongeSaplingsLit/SpongeSaplingsLit' + n)

# the pale urchins: dimmed lilac bodies, a point of light at the spine tips (the outermost spine pixels of each urchin)
LI = (200, 150, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('PaleUrchins/PaleUrchins' + n))
    body = (al > 0.5) * 1.0
    lilac = ((al > 0.5) & (b > g + 15) & (r > g + 10)) * 1.0
    inner = np.array(Image.fromarray((body * 255).astype('uint8'), 'L').filter(ImageFilter.MinFilter(9))).astype(float) / 255.0
    tips = np.clip(body - inner, 0, 1) * lilac
    a = dim(a0, lilac * 0.5, 0.42)
    sp = sparks(tips, rng, 160, 0.3, 0.8, 1.5, (245, 228, 255))
    im = bloom(tips + lilac * 0.25, LI, 2.0, 3.0, 200)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(sp)
    save(im, 'PaleUrchinsLit/PaleUrchinsLit' + n)
print('ok')
