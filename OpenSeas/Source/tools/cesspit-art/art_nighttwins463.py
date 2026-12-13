# Round 463 of the perfect cesspit: night twins. 128x128.
#   BrinicleWebsLit/BrinicleWebsLit{A,B,C}.png   the brinicle webs at night: the frozen brine fingers lit from inside
#                                                pale blue by the little things that live in the brine channels, the
#                                                caught starfish dark in the middle of it
#   PortholesLit/PortholesLit{A,B,C}.png         the fallen portholes at night: something living in the old glass
#                                                lights it sea-green, and the brass rims catch it
#   StreamGlassLit/StreamGlassLit{A,B,C}.png           the sea glass at night: every frosted pebble along the cold stream
#                                                lit from within in its own colour, as if the glass held the day
#   python art_nighttwins463.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ("BrinicleWebsLit", "PortholesLit", "StreamGlassLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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
rng = random.Random(463)

# the brinicle webs: dimmed, the ice of the web lit pale blue from inside
BW = (150, 215, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('BrinicleWebs/BrinicleWebs' + n))
    ice = ((al > 0.5) & (b >= r - 6) & (b > 170)) * 1.0
    a = dim(a0, ice * 0.85, 0.35)
    for k in range(3): a[:, :, k] = a[:, :, k] * (1 - ice * 0.35) + BW[k] * ice * 0.35
    im = bloom(ice, BW, 4.0, 1.2, 150)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(ice, (220, 245, 255), 1.0, 0.8, 120))
    im.alpha_composite(sparks(ice, rng, 14, 0.5, 0.4, 0.9, (235, 250, 255)))
    save(im, 'BrinicleWebsLit/BrinicleWebsLit' + n)

# the portholes: dimmed, the glass lit sea-green, the brass rims catching it
SG = (120, 245, 190)
for n in 'ABC':
    a0, r, g, b, al = parts(day('Portholes/Portholes' + n))
    glass = ((al > 0.5) & (g > r + 18) & (b > r + 10)) * 1.0
    brass = ((al > 0.5) & (r > 130) & (g > 90) & (b < 100)) * 1.0
    rim = np.array(Image.fromarray((glass * 255).astype('uint8'), 'L').filter(ImageFilter.GaussianBlur(3 * S))).astype(float) / 255.0
    a = dim(a0, np.clip(glass + brass * rim * 1.5, 0, 1), 0.35)
    for k in range(3): a[:, :, k] = a[:, :, k] * (1 - glass * 0.6) + SG[k] * glass * 0.6
    im = bloom(glass, SG, 5.0, 1.4, 170)
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(glass, (220, 255, 235), 1.2, 1.0, 140))
    save(im, 'PortholesLit/PortholesLit' + n)

# the sea glass: dimmed, every pebble lit in its own colour
for n in 'ABC':
    a0, r, g, b, al = parts(day('StreamGlass/StreamGlass' + n))
    pebble = ((al > 0.6) & ((np.maximum(np.maximum(r, g), b) - np.minimum(np.minimum(r, g), b)) > 30)) * 1.0
    a = dim(a0, pebble, 0.35)
    for k in range(3): a[:, :, k] = np.clip(a[:, :, k] * (1 + pebble * 0.25), 0, 255)
    col = np.zeros((N, N, 4))
    for k in range(3): col[:, :, k] = a0[:, :, k] * pebble
    col[:, :, 3] = pebble * 255
    halo = Image.fromarray(col.astype('uint8'), 'RGBA').filter(ImageFilter.GaussianBlur(4 * S))
    h = np.array(halo).astype(float)
    hs = np.maximum(h[:, :, 3:4], 1)
    for k in range(3): h[:, :, k] = np.clip(h[:, :, k] / hs[:, :, 0] * 255 * 1.2, 0, 255)
    h[:, :, 3] = np.clip(h[:, :, 3] * 2.2, 0, 170)
    im = Image.fromarray(h.astype('uint8'), 'RGBA')
    im.alpha_composite(Image.fromarray(np.clip(a, 0, 255).astype('uint8'), 'RGBA'))
    im.alpha_composite(sparks(pebble, rng, 8, 0.3, 0.4, 0.8, (250, 255, 250)))
    save(im, 'StreamGlassLit/StreamGlassLit' + n)
print('ok')
