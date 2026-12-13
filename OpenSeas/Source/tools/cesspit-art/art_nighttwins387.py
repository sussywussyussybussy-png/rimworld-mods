# Round 387 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   GardenEelsLit/GardenEelsLit{A,B,C}.png   the eels swaying in plankton that flashes blue-green as they bend.
#   AnchorIceLit/AnchorIceLit{A,B,C}.png     the rosettes lit from inside by glowing bacteria in the brine channels.
#   XenophyophoresLit/...{A,B,C}.png         the brittle stars out of the holes, flashing green down their arms.
#   python art_nighttwins387.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ('GardenEelsLit', 'AnchorIceLit', 'XenophyophoresLit'): os.makedirs(os.path.join(D, k), exist_ok=True)

# the garden eels at night: they stay up later than they should, and every sway of them through the water sets the
# plankton round them flashing blue-green, so the field is lit in a haze of sparks that follow the eels as they bend
SP = (90, 255, 210)
for n in 'ABC':
    a0, r, g, b, al = parts(day('GardenEels/GardenEels' + n))
    lum = (r + g + b) / 3.0
    eel = ((lum > 150) & (al > 0.6)) * 1.0
    a = dim(a0, eel * 0.6, 0.42)
    im = bloom(eel, SP, 3.0, 0.9, 110)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    rng = random.Random(3870 + ord(n))
    ys, xs = np.nonzero(eel[::S, ::S] > 0.5)
    pick = list(zip(xs, ys)); rng.shuffle(pick)
    sp = Image.new('RGBA', (N, N), (0, 0, 0, 0)); sd = ImageDraw.Draw(sp)
    for x, y in pick[:70]:
        dx, dy = rng.gauss(0, 3.2), rng.gauss(0, 3.2)
        rr = rng.uniform(0.35, 0.8)
        sd.ellipse([(x + dx - rr) * S, (y + dy - rr) * S, (x + dx + rr) * S, (y + dy + rr) * S], fill=(200, 255, 240, rng.randint(150, 255)))
    m = np.array(sp)[:, :, 3] / 255.0
    im.alpha_composite(bloom(m, SP, 2.0, 3.0, 190))
    im.alpha_composite(sp.filter(ImageFilter.GaussianBlur(S * 0.25)))
    save(im, 'GardenEelsLit/GardenEelsLit' + n)

# anchor ice at night: the brine still trapped in the channels between the platelets is full of glowing bacteria,
# so every rosette is lit from inside, pale green-blue along its veins, and the floor round it is dark
IC = (120, 255, 230)
for n in 'ABC':
    a0, r, g, b, al = parts(day('AnchorIce/AnchorIce' + n))
    ice = ((b > 180) & (b - r > 25) & (al > 0.5)) * 1.0
    a = dim(a0, ice * 0.5, 0.42)
    for c, k in ((0, -20), (1, 20), (2, 10)): a[:, :, c] = np.clip(a[:, :, c] + ice * k, 0, 255)
    im = bloom(ice, IC, 3.2, 1.1, 140)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    # the veins: the edges inside each rosette, where platelet meets platelet
    e = np.array(Image.fromarray((ice * 255).astype('uint8'), 'L').filter(ImageFilter.FIND_EDGES)).astype(float) / 255.0
    inner = np.array(Image.fromarray((ice * 255).astype('uint8'), 'L').filter(ImageFilter.MinFilter(5))).astype(float) / 255.0
    lum = (r + g + b) / 3.0
    vein = np.clip(((np.abs(np.gradient(lum)[0]) + np.abs(np.gradient(lum)[1])) > 9) * inner + e * 0.4, 0, 1)
    im.alpha_composite(bloom(vein, (200, 255, 245), 0.6, 1.6, 200))
    rng = random.Random(3872 + ord(n))
    ys, xs = np.nonzero(ice[::S, ::S] > 0.5)
    pick = list(zip(xs, ys)); rng.shuffle(pick)
    sp = Image.new('RGBA', (N, N), (0, 0, 0, 0)); sd = ImageDraw.Draw(sp)
    for x, y in pick[:16]:
        y2 = y - rng.uniform(3, 12); rr = rng.uniform(0.4, 0.7)
        sd.ellipse([(x - rr) * S, (y2 - rr) * S, (x + rr) * S, (y2 + rr) * S], fill=(210, 255, 245, rng.randint(140, 230)))
    im.alpha_composite(bloom(np.array(sp)[:, :, 3] / 255.0, IC, 1.6, 2.5, 170))
    im.alpha_composite(sp)
    save(im, 'AnchorIceLit/AnchorIceLit' + n)

# the xenophyophores at night: the brittle stars that live in their holes come out, an arm or two from every hole,
# and where anything touches them they flash green down the arm
GR = (120, 255, 120)
for n in 'ABC':
    a0, r, g, b, al = parts(day('Xenophyophores/Xenophyophores' + n))
    lum = (r + g + b) / 3.0
    mud = ((r > 120) & (r - b > 15) & (al > 0.6)) * 1.0
    hole = ((lum < 95) & (al > 0.8)) * np.array(Image.fromarray((mud * 255).astype('uint8'), 'L').filter(ImageFilter.MaxFilter(5))).astype(float) / 255.0
    a = dim(a0, np.zeros_like(mud), 0.5)
    im = Image.fromarray(a.astype('uint8'), 'RGBA')
    rng = random.Random(3873 + ord(n))
    lab = np.array(Image.fromarray((hole * 255).astype('uint8'), 'L').resize((128, 128)))
    ys, xs = np.nonzero(lab > 120)
    idx = list(range(len(xs))); rng.shuffle(idx)
    seen = []
    arms = Image.new('RGBA', (N, N), (0, 0, 0, 0)); ad = ImageDraw.Draw(arms)
    lit = Image.new('RGBA', (N, N), (0, 0, 0, 0)); ld = ImageDraw.Draw(lit)
    for i in idx:
        x, y = int(xs[i]) + 0.5, int(ys[i]) + 0.5
        if len(seen) >= 22 or any((x - p) ** 2 + (y - q) ** 2 < 36 for p, q in seen): continue
        seen.append((x, y))
        for k in range(rng.choice((1, 1, 2))):
            h = rng.uniform(0, 6.283); L = rng.uniform(4, 8); pts = [(x, y)]
            for j in range(8):
                h += rng.uniform(-0.45, 0.45)
                pts.append((pts[-1][0] + math.cos(h) * L / 8, pts[-1][1] + math.sin(h) * L / 8))
            ad.line([(px * S, py * S) for px, py in pts], fill=(190, 120, 96, 255), width=int(1.1 * S), joint='curve')
            for j, (px, py) in enumerate(pts[1::2]):
                ad.ellipse([(px - 0.35) * S, (py - 0.35) * S, (px + 0.35) * S, (py + 0.35) * S], fill=(230, 200, 180, 255))
            if rng.random() < 0.55:
                cut = rng.randint(3, 8)
                ld.line([(px * S, py * S) for px, py in pts[cut - 3:cut + 1]], fill=(190, 255, 170, 255), width=int(1.4 * S), joint='curve')
    im.alpha_composite(arms)
    m = np.array(lit)[:, :, 3] / 255.0
    im.alpha_composite(bloom(m, GR, 2.0, 2.4, 200))
    im.alpha_composite(lit.filter(ImageFilter.GaussianBlur(S * 0.3)))
    save(im, 'XenophyophoresLit/XenophyophoresLit' + n)
print('ok')
