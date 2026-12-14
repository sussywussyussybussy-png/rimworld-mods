# Round 379 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SpiralTrailsLit/SpiralTrailsLit{A,B,C}.png   the acorn worms' trails glowing green, the worm brightest (they glow).
#   ShatterConesLit/ShatterConesLit{A,B,C}.png   star-dust in the cones' grooves shining pale violet, the specks twinkling.
#   LavaRopesLit/LavaRopesLit{A,B,C}.png         the ropes' folds showing red-hot in the dark, the black skin cooler.
#   python art_nighttwins375.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


for k in ('SpiralTrailsLit', 'ShatterConesLit', 'LavaRopesLit'): os.makedirs(os.path.join(D, k), exist_ok=True)


def parts(d0):
    a0 = np.array(d0).astype(float)
    return a0, a0[:, :, 0], a0[:, :, 1], a0[:, :, 2], a0[:, :, 3] / 255.0


def dim(a0, lit, keep):
    a = a0.copy()
    for c in range(3): a[:, :, c] = a[:, :, c] * (keep + (1 - keep) * lit)
    return a


# the trails glowing: acorn worms really do glow; the slime of the trail holds the light a while after the worm has gone
GR = (150, 255, 190)
for n in 'ABC':
    a0, r, g, b, al = parts(day('SpiralTrails/SpiralTrails' + n))
    trail = ((r > 150) & (g > 150) & (b > 130) & (np.abs(r - b) < 50)) * al
    worm = ((r > 180) & (r - b > 70)) * al
    lit = np.clip(trail * 0.75 + worm, 0, 1)
    im = bloom(lit, GR, 3.0, 2.2, 190)
    a = dim(a0, lit, 0.55)
    for c, k in ((0, -40), (1, 30), (2, 0)): a[:, :, c] = np.clip(a[:, :, c] + trail * k, 0, 255)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(worm, (230, 255, 235), 1.2, 2.4, 200))
    im.alpha_composite(bloom(trail, (210, 255, 225), 0.5, 1.0, 110))
    save(im, 'SpiralTrailsLit/SpiralTrailsLit' + n)

# the cones at night: fine star-dust has settled in the grooves the impact cut, and it gives back starlight, pale violet
VI = (200, 170, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('ShatterCones/ShatterCones' + n))
    lum = (r + g + b) / 3.0
    groove = ((lum < 50) & (al > 0.8)) * 1.0
    speck = ((lum > 200) & (al > 0.5)) * 1.0
    im = bloom(groove, VI, 2.5, 1.6, 150)
    a = dim(a0, groove, 0.6)
    for c, k in ((0, 150), (1, 125), (2, 200)): a[:, :, c] = np.clip(a[:, :, c] + groove * k, 0, 255)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    # the specks twinkle: little four-point stars
    st = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    sd = ImageDraw.Draw(st)
    ys, xs = np.nonzero(speck[::S, ::S])
    rng = random.Random(379 + ord(n))
    for y, x in zip(ys, xs):
        if rng.random() > 0.5: continue
        x, y = x * S + S // 2, y * S + S // 2
        L = rng.uniform(2.5, 5.0) * S
        sd.line([(x - L, y), (x + L, y)], fill=(240, 230, 255, 220), width=S // 2 + 1)
        sd.line([(x, y - L), (x, y + L)], fill=(240, 230, 255, 220), width=S // 2 + 1)
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(S * 0.3)))
    im.alpha_composite(bloom(groove, (240, 225, 255), 0.6, 1.2, 120))
    save(im, 'ShatterConesLit/ShatterConesLit' + n)

# the ropes at night: in the dark the folds show they are still red-hot underneath, the black skin a thin crust over them
OR = (255, 120, 50)
for n in 'ABC':
    a0, r, g, b, al = parts(day('LavaRopes/LavaRopes' + n))
    hot = np.clip((r - b - 15) / 45.0, 0, 1) * ((r - g) > 15) * al
    wide = np.array(Image.fromarray((hot * 255).astype('uint8'), 'L').filter(ImageFilter.MaxFilter(S + 1))).astype(float) / 255.0
    im = bloom(wide, OR, 3.0, 2.0, 200)
    a = dim(a0, wide, 0.5)
    for c, k in ((0, 215), (1, 70), (2, 0)): a[:, :, c] = np.clip(a[:, :, c] * (1 - wide) + wide * (k + 40), 0, 255)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(hot, (255, 190, 110), 0.6, 1.4, 130))
    save(im, 'LavaRopesLit/LavaRopesLit' + n)
