# Round 459 of the perfect cesspit: night twins. 128x128.
#   SaltVotivesLit/SaltVotivesLit{A,B,C}.png   the votives at night: the pilgrims' candle ends are lit, each in its
#                                              pool of wax, warm on the little salt figures and the prayers
#   LensShardsLit/LensShardsLit{A,B,C}.png     the lens shards at night: the floor's stars are brighter, and every
#                                              curved shard of lens catches one, glinting pale blue
#   WindowLightLit/WindowLightLit{A,B,C}.png   the window light at night: the light under the cathedral floor burns
#                                              stronger after dark, deep rose, and the leading stands out black in it
#   The votives are drawn again from art_saltfloor.py's own code and seeds, so the candles are where they were by day.
#   python art_nighttwins459.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ("SaltVotivesLit", "LensShardsLit", "WindowLightLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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


rng = random.Random(427)
rng = random.Random(459)
HERE = os.path.dirname(os.path.abspath(__file__))

# the votives: drawn again with the day's code, the candles noted, then dimmed and the flames lit
src = open(os.path.join(HERE, 'art_saltfloor.py')).read()
src = src[:src.index("\nfor i, L in enumerate('ABC'):")]
src = src.replace("ROOT = sys.argv[1]", "ROOT = None")
ns = {'__name__': 'saltfloor'}
exec(compile(src, 'art_saltfloor.py', 'exec'), ns)
wicks = []
day_candle = ns['candle']
def lit_candle(d, x, y, r, h):
    day_candle(d, x, y, r, h)
    wicks.append((x, y))
ns['candle'] = lit_candle
FL = (255, 200, 110)
for i, n in enumerate('ABC'):
    del wicks[:]
    im0 = ns['votives'](4580 + i)
    a0, r, g, b, al = parts(im0)
    a = dim(a0, np.zeros_like(al), 0.45)
    im = Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA')
    flames = np.zeros((N, N))
    cd = ImageDraw.Draw(im)
    for x, y in wicks:
        cd.polygon([(x * S, (y - 6.5) * S), ((x + 1.2) * S, (y - 3) * S), (x * S, (y - 1.6) * S), ((x - 1.2) * S, (y - 3) * S)], fill=(255, 236, 170, 255))
        yy, xx = np.ogrid[0:N, 0:N]
        flames = np.maximum(flames, np.clip(1.0 - np.hypot(xx - x * S, yy - (y - 4) * S) / (3.0 * S), 0, 1))
    glow = bloom(flames, FL, 6.0, 9.0, 190)
    glow.alpha_composite(im)
    glow.alpha_composite(bloom(flames, (255, 245, 210), 1.2, 3.0, 230))
    save(glow, 'SaltVotivesLit/SaltVotivesLit' + n)

# the lens shards: dimmed, every glint on the glass lit pale blue
BL = (170, 210, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('LensShards/LensShards' + n))
    glint = ((al > 0.6) & (r > 225) & (g > 235) & (b > 235)) * 1.0
    glass = ((al > 0.5) & (b > r + 15)) * 1.0
    a = dim(a0, glass * 0.5, 0.4)
    im = bloom(glass, BL, 3.0, 0.5, 70)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(glint, BL, 2.4, 5.0, 230))
    im.alpha_composite(sparks(glint, rng, 10, 0.4, 0.5, 1.1, (235, 245, 255)))
    save(im, 'LensShardsLit/LensShardsLit' + n)

# the window light: stronger and deeper rose, the leading black across it
RO = (255, 120, 150)
for n in 'ABC':
    a0, r, g, b, al = parts(day('WindowLight/WindowLight' + n))
    lead = ((r < 140) & (al > 0.3)) * 1.0
    out = a0.copy()
    for k in range(3): out[:, :, k] = a0[:, :, k] * 0.55 + RO[k] * 0.45
    out[:, :, 3] = np.clip(a0[:, :, 3] * 1.9, 0, 235)
    im = bloom(al, RO, 6.0, 1.2, 120)
    im.alpha_composite(Image.fromarray(np.clip(out, 0, 255).astype('uint8'), 'RGBA'))
    sh = np.zeros((N, N, 4)); sh[:, :, 0], sh[:, :, 1], sh[:, :, 2] = (40, 10, 24)
    sh[:, :, 3] = np.clip(lead * a0[:, :, 3] * 2.2, 0, 150)
    im.alpha_composite(Image.fromarray(sh.astype('uint8'), 'RGBA'))
    save(im, 'WindowLightLit/WindowLightLit' + n)
print('ok')
