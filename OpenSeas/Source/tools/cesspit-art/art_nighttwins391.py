# Round 391 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   OarweedLit/OarweedLit{A,B,C}.png             the fronds dusted with sea fireflies, blue sparks along every edge.
#   RinkLeavingsLit/RinkLeavingsLit{A,B,C}.png   the leavings under the mirrorball's spots of light, drifting over them.
#   LaneStraysLit/LaneStraysLit{A,B,C}.png       cosmic bowling: the balls and pins glowing as under blacklight.
#   python art_nighttwins391.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


for k in ('OarweedLit', 'RinkLeavingsLit', 'LaneStraysLit'): os.makedirs(os.path.join(D, k), exist_ok=True)

# the oarweed at night: the sea fireflies (little ostracods) swarm in the fronds and spark blue where the weed moves,
# so every frond is edged with blue and a haze of sparks hangs over the bed
FF = (90, 170, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('Oarweed/Oarweed' + n))
    weed = ((r > 90) & (r - b > 30) & (al > 0.6)) * 1.0
    a = dim(a0, weed * 0.3, 0.4)
    im = bloom(weed, FF, 3.0, 0.6, 90)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    e = np.array(Image.fromarray((weed * 255).astype('uint8'), 'L').filter(ImageFilter.FIND_EDGES)).astype(float) / 255.0
    im.alpha_composite(bloom(e, (170, 220, 255), 0.5, 2.2, 200))
    rng = random.Random(3910 + ord(n))
    ys, xs = np.nonzero(weed[::S, ::S] > 0.5)
    pick = list(zip(xs, ys)); rng.shuffle(pick)
    sp = Image.new('RGBA', (N, N), (0, 0, 0, 0)); sd = ImageDraw.Draw(sp)
    for x, y in pick[:60]:
        dx, dy = rng.gauss(0, 2.6), rng.gauss(0, 2.6)
        rr = rng.uniform(0.35, 0.75)
        sd.ellipse([(x + dx - rr) * S, (y + dy - rr) * S, (x + dx + rr) * S, (y + dy + rr) * S], fill=(210, 235, 255, rng.randint(150, 255)))
    im.alpha_composite(bloom(np.array(sp)[:, :, 3] / 255.0, FF, 2.0, 3.0, 190))
    im.alpha_composite(sp.filter(ImageFilter.GaussianBlur(S * 0.25)))
    save(im, 'OarweedLit/OarweedLit' + n)

# the rink's leavings at night: somewhere up in the dark the mirrorball still turns, and its spots of light slide over the
# maple and over what lies on it, white and a little coloured, each a soft square
for n in 'ABC':
    a0, r, g, b, al = parts(day('RinkLeavings/RinkLeavings' + n))
    a = dim(a0, np.zeros_like(al), 0.42)
    im = Image.fromarray(a.astype('uint8'), 'RGBA')
    rng = random.Random(3911 + ord(n))
    spots = Image.new('RGBA', (N, N), (0, 0, 0, 0)); sd = ImageDraw.Draw(spots)
    for k in range(16):
        x, y = rng.uniform(10, 118), rng.uniform(10, 118)
        s = rng.uniform(2.2, 3.6); t = rng.uniform(-0.4, 0.4)
        col = rng.choice([(255, 255, 255), (255, 230, 250), (220, 240, 255), (255, 250, 220)])
        pts = [(x + math.cos(t + q * math.pi / 2 + math.pi / 4) * s, y + math.sin(t + q * math.pi / 2 + math.pi / 4) * s) for q in range(4)]
        sd.polygon([(px * S, py * S) for px, py in pts], fill=col + (rng.randint(120, 200),))
    m = np.array(spots)[:, :, 3] / 255.0
    im.alpha_composite(bloom(m, (240, 230, 255), 2.4, 1.4, 120))
    im.alpha_composite(spots.filter(ImageFilter.GaussianBlur(S * 0.6)))
    # where a spot falls on a leaving, the leaving shows its true colour
    lit = np.array(spots.filter(ImageFilter.GaussianBlur(S * 0.6)))[:, :, 3] / 255.0
    show = a0.copy(); show[:, :, 3] = a0[:, :, 3] * np.clip(lit * 1.4, 0, 1)
    im.alpha_composite(Image.fromarray(show.astype('uint8'), 'RGBA'))
    save(im, 'RinkLeavingsLit/RinkLeavingsLit' + n)

# the lane strays at night: cosmic bowling, the alley's blacklights come on in the dark, and everything white or bright on
# the lanes glows: the pins violet-white, the balls in hot pinks and greens, the scuffs on the boards in faint lines
for n in 'ABC':
    a0, r, g, b, al = parts(day('LaneStrays/LaneStrays' + n))
    lum = (r + g + b) / 3.0
    white = ((lum > 175) & (al > 0.6)) * 1.0
    ball = ((b > r + 30) | (r > g + 60)) & (al > 0.6) & (lum < 175)
    a = dim(a0, white * 0.8, 0.35)
    for c, k in ((0, 30), (1, -10), (2, 70)): a[:, :, c] = np.clip(a[:, :, c] + white * k, 0, 255)
    ballm = ball * 1.0
    neon = (255, 60, 200) if n == 'C' else (60, 255, 140)
    for c in range(3): a[:, :, c] = np.where(ball, a0[:, :, c] * 0.3 + neon[c] * 0.7, a[:, :, c])
    im = bloom(white, (190, 140, 255), 2.6, 1.3, 150)
    im.alpha_composite(bloom(ballm, neon, 3.0, 1.0, 140))
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    save(im, 'LaneStraysLit/LaneStraysLit' + n)
print('ok')
