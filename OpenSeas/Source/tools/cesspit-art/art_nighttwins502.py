# Round 502 of the perfect cesspit: night twins. 128x128.
#   SinkRipplesLit/SinkRipplesLit{A,B,C}.png   the sink ripples at night: the rings hold a faint violet light
#   ScarTissueLit/ScarTissueLit{A,B,C}.png     the scar tissue at night: the new vessels in the scars glow a dull red
#   JettyCreelsLit/JettyCreelsLit{A,B,C}.png   the jetty creels at night: a little lamp burns on the stack and lights
#                                              the wicker nearest it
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
for k in ("SinkRipplesLit", "ScarTissueLit", "JettyCreelsLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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




rng = random.Random(502)

# the sink ripples: the ridges of the rings hold a faint violet light
VI = (170, 120, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('SinkRipples/SinkRipples' + n))
    lum = (r + g + b) / 3.0
    ridge = ((al > 0.5) & (lum > 84)) * 1.0
    ridge = np.array(Image.fromarray((ridge * 255).astype('uint8'), 'L').filter(ImageFilter.GaussianBlur(0.6 * S))).astype(float) / 255.0
    a = dim(a0, ridge, 0.3)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - ridge * 0.7) + (205, 170, 255)[k] * ridge * 0.7, 0, 255)
    im = bloom(ridge, VI, 3.0, 1.4, 120)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    save(im, 'SinkRipplesLit/SinkRipplesLit' + n)

# the scar tissue: the new vessels glow red, the pale tissue dim round them
RD = (255, 70, 60)
for n in 'ABC':
    a0, r, g, b, al = parts(day('ScarTissue/ScarTissue' + n))
    vessel = ((al > 0.4) & (r > 70) & (r < 170) & (r > g + 22)) * 1.0
    pale = ((al > 0.5) & (r >= 170)) * 1.0
    a = dim(a0, np.clip(vessel + pale * 0.75, 0, 1), 0.3)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 - vessel * 0.6) + (230, 80, 70)[k] * vessel * 0.6 + pale * (30, 0, 6)[k], 0, 255)
    im = bloom(vessel, RD, 2.0, 1.3, 120)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    save(im, 'ScarTissueLit/ScarTissueLit' + n)

# the jetty creels: a little lamp on the top of the stack, the wicker lit near it
LY = (255, 210, 120)
for n in 'ABC':
    a0, r, g, b, al = parts(day('JettyCreels/JettyCreels' + n))
    ys, xs = np.nonzero(al > 0.5)
    top = ys.min(); row = xs[ys < top + 6 * S]
    lx, ly = float(row.mean()), float(top) + 4 * S
    yy, xx = np.mgrid[0:N, 0:N]
    near = np.clip(1 - np.hypot(xx - lx, yy - ly) / (34.0 * S), 0, 1) ** 1.5 * (al > 0.3)
    a = dim(a0, near, 0.28)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] + near * (50, 34, 6)[k], 0, 255)
    halo = np.clip(1 - np.hypot(xx - lx, yy - ly) / (5.0 * S), 0, 1)
    im = bloom(halo, LY, 6.0, 3.0, 200)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    lp = Image.new('RGBA', (N, N), (0, 0, 0, 0)); ld = ImageDraw.Draw(lp)
    ld.rectangle([lx - 2.4 * S, ly - 1.0 * S, lx + 2.4 * S, ly + 3.6 * S], fill=(40, 32, 24, 255))              # the lamp's foot
    ld.ellipse([lx - 2.8 * S, ly - 5.2 * S, lx + 2.8 * S, ly + 0.6 * S], fill=(255, 236, 170, 255), outline=(40, 32, 24, 255), width=int(0.8 * S))   # its glass
    ld.ellipse([lx - 1.0 * S, ly - 3.4 * S, lx + 1.0 * S, ly - 1.0 * S], fill=(255, 255, 235, 255))              # the flame
    ld.line([lx - 2.0 * S, ly - 5.6 * S, lx + 2.0 * S, ly - 5.6 * S], fill=(40, 32, 24, 255), width=int(1.0 * S))   # the cap
    im.alpha_composite(lp)
    save(im, 'JettyCreelsLit/JettyCreelsLit' + n)
print('ok')
