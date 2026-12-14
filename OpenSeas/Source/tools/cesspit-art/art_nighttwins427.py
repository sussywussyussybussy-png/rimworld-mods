# Round 427 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SulphurFrostLit/SulphurFrostLit{A,B,C}.png    the sulphur frost at night: the seep's gas catches and the fronds burn
#                                                 with the small blue flame of brimstone along their edges
#   IronSpherulesLit/IronSpherulesLit{A,B,C}.png  the iron spherules at night: the bright beads glow ember-red, still
#                                                 holding the fireball's heat, the rusted ones dull round them
#   HumRingsLit/HumRingsLit{A,B,C}.png            the hum rings at night: the crests of the rings shimmer a pale lilac
#                                                 with the choir's hum, brightest round the chip of bone
#   python art_nighttwins427.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ("SulphurFrostLit", "IronSpherulesLit", "HumRingsLit"): os.makedirs(os.path.join(D, k), exist_ok=True)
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

# the sulphur frost: blue brimstone flame along the fronds
BF = (110, 160, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('SulphurFrost/SulphurFrost' + n))
    frond = ((r > 230) & (g > 180) & (al > 0.55)) * 1.0
    a = dim(a0, frond, 0.55)
    for k in range(3): a[..., k] = a[..., k] * (1 - frond * 0.65) + BF[k] * frond * 0.65      # the flame along the fronds
    im = bloom(frond, BF, 2.4, 1.4, 110)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(frond, (190, 215, 255), 0.5, 0.8, 80))
    im.alpha_composite(sparks(frond, rng, 12, 0.8, 0.3, 0.6, (220, 235, 255)))
    save(im, 'SulphurFrostLit/SulphurFrostLit' + n)

# the iron spherules: the bright beads glow ember-red
ER = (255, 110, 50)
for n in 'ABC':
    a0, r, g, b, al = parts(day('IronSpherules/IronSpherules' + n))
    bead = ((al > 0.8) & (r > 110)) * 1.0
    hot = ((r > 150) & (g > 150) & (b > 150) & (al > 0.8)) * 1.0
    a = dim(a0, bead, 0.5)
    im = bloom(bead, ER, 1.6, 0.8, 70)
    im.alpha_composite(bloom(hot, (255, 140, 60), 2.6, 1.4, 110))
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(hot, (255, 220, 160), 0.4, 1.4, 170))
    save(im, 'IronSpherulesLit/IronSpherulesLit' + n)

# the hum rings: pale lilac shimmer along the crests
HL = (210, 180, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('HumRings/HumRings' + n))
    crest = ((r > 150) & (g > 140) & (al > 0.25)) * 1.0
    a = dim(a0, crest, 0.55)
    im = bloom(crest, HL, 2.2, 1.4, 100)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    im.alpha_composite(bloom(crest, (240, 230, 255), 0.4, 0.8, 70))
    im.alpha_composite(sparks(crest, rng, 10, 0.8, 0.3, 0.5, (245, 240, 255)))
    save(im, 'HumRingsLit/HumRingsLit' + n)
print('ok')
