# Round 383 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SulphurDrusesLit/SulphurDrusesLit{A,B,C}.png   sulphur burning: blue flames licking up off the crystals, and where
#                                                 it melts, drips of sulphur gone blood red.
#   SandCollarsLit/SandCollarsLit{A,B,C}.png       sea fireflies (ostracods) at the eggs in the collars, blue specks of
#                                                 light, and their dotted trails going up in the water.
#   QuicksilverLit/QuicksilverLit{A,B,C}.png       every bead of quicksilver holding a cold point of light from the hole.
#   python art_nighttwins383.py "<staged Textures>/OpenSeas/Cesspit/Features"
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

for k in ('SulphurDrusesLit', 'SandCollarsLit', 'QuicksilverLit'): os.makedirs(os.path.join(D, k), exist_ok=True)


def flame(sd, x, y, h, w, rng):
    # a tongue of blue flame rising from (x, y), leaning with the draught
    lean = rng.uniform(-0.25, 0.25)
    pts = []
    for i in range(24):
        t = i / 23.0
        a = t * math.pi
        r = w * math.sin(a) ** 0.8 * (1 - t * 0.55)
        pts.append((x + r + lean * h * t, y - h * t))
    for i in range(23, -1, -1):
        t = i / 23.0
        a = t * math.pi
        r = w * math.sin(a) ** 0.8 * (1 - t * 0.55)
        pts.append((x - r + lean * h * t, y - h * t))
    sd.polygon([(px * S, py * S) for px, py in pts], fill=(70, 120, 255, 170))
    sd.polygon([(x * S + (px - x) * S * 0.5, y * S + (py - y) * S * 0.55) for px, py in pts], fill=(190, 220, 255, 220))


# sulphur at night: it burns, blue, and runs red where it melts (as it does at the real sulphur vents)
BL = (90, 150, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('SulphurDruses/SulphurDruses' + n))
    xtal = ((r > 140) & (g > 110) & (b < 110) & (r - b > 80)) * al
    im = bloom(xtal, BL, 3.5, 2.0, 170)
    a = dim(a0, xtal, 0.5)
    for c, k in ((0, 10), (1, 25), (2, 70)): a[:, :, c] = np.clip(a[:, :, c] + xtal * k, 0, 255)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    rng = random.Random(383 + ord(n))
    ys, xs = np.nonzero(xtal[::S, ::S] > 0.5)
    pick = list(zip(xs, ys)); rng.shuffle(pick)
    # red drips: molten sulphur under the lowest crystals
    dr = Image.new('RGBA', (N, N), (0, 0, 0, 0)); dd = ImageDraw.Draw(dr)
    low = sorted(pick, key=lambda p: -p[1])[:max(3, len(pick) // 40)]
    for x, y in low[::2][:5]:
        L = rng.uniform(3, 7)
        dd.line([(x * S, y * S), (x * S, (y + L) * S)], fill=(150, 20, 24, 255), width=int(1.6 * S))
        dd.ellipse([(x - 1.6) * S, (y + L - 1.4) * S, (x + 1.6) * S, (y + L + 1.6) * S], fill=(180, 30, 30, 255))
        dd.ellipse([(x - 0.5) * S, (y + L - 0.8) * S, (x + 0.3) * S, (y + L) * S], fill=(255, 140, 120, 230))
    im.alpha_composite(dr)
    fl = Image.new('RGBA', (N, N), (0, 0, 0, 0)); fd = ImageDraw.Draw(fl)
    for x, y in pick[:max(6, len(pick) // 25)][:14]:
        flame(fd, x, y, rng.uniform(6, 13), rng.uniform(1.6, 3.0), rng)
    im.alpha_composite(bloom(np.array(fl)[:, :, 3] / 255.0, (120, 170, 255), 2.0, 1.6, 160))
    im.alpha_composite(fl.filter(ImageFilter.GaussianBlur(S * 0.5)))
    save(im, 'SulphurDrusesLit/SulphurDrusesLit' + n)

# the collars at night: sea fireflies come to the eggs, blue specks of light, and go up in dotted trails
CY = (120, 200, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('SandCollars/SandCollars' + n))
    sand = ((r > 170) & (g > 150) & (al > 0.7)) * 1.0
    a = dim(a0, np.zeros_like(sand), 0.55)
    im = Image.fromarray(a.astype('uint8'), 'RGBA')
    rng = random.Random(3830 + ord(n))
    ys, xs = np.nonzero(sand[::S, ::S])
    pick = list(zip(xs, ys)); rng.shuffle(pick)
    dots = np.zeros((N, N))
    sp = Image.new('RGBA', (N, N), (0, 0, 0, 0)); sd = ImageDraw.Draw(sp)
    def dot(x, y, rr, alpha=255):
        sd.ellipse([(x - rr) * S, (y - rr) * S, (x + rr) * S, (y + rr) * S], fill=(200, 240, 255, alpha))
    for x, y in pick[:45]:
        dot(x + rng.uniform(-0.5, 0.5), y + rng.uniform(-0.5, 0.5), rng.uniform(0.4, 0.8))
    # the dotted trails, each one a firefly's display going up, the dots closer together near the top
    for k in range(3):
        if not pick: break
        x, y = pick[rng.randrange(len(pick))]
        step = 4.2
        for j in range(9):
            if y < 4: break
            dot(x, y, 0.75 - j * 0.04, 255 - j * 18)
            y -= step; x += rng.uniform(-0.6, 0.6); step *= 0.88
    m = np.array(sp)[:, :, 3] / 255.0
    im.alpha_composite(bloom(m, CY, 2.4, 4.0, 210))
    im.alpha_composite(sp.filter(ImageFilter.GaussianBlur(S * 0.25)))
    save(im, 'SandCollarsLit/SandCollarsLit' + n)

# the quicksilver at night: what light comes down the hole lies in every bead as a cold star
QW = (210, 225, 255)
for n in 'ABC':
    a0, r, g, b, al = parts(day('Quicksilver/Quicksilver' + n))
    lum = (r + g + b) / 3.0
    metal = ((np.abs(r - b) < 30) & (al > 0.6) & (lum > 60)) * 1.0
    glint = ((lum > 248) & (al > 0.6)) * 1.0
    im = bloom(metal, QW, 2.0, 0.9, 90)
    a = dim(a0, metal, 0.5)
    for c, k in ((0, -10), (1, 0), (2, 25)): a[:, :, c] = np.clip(a[:, :, c] + metal * k, 0, 255)
    im.alpha_composite(Image.fromarray(a.astype('uint8'), 'RGBA'))
    st = Image.new('RGBA', (N, N), (0, 0, 0, 0)); sd = ImageDraw.Draw(st)
    lab = np.array(Image.fromarray((glint * 255).astype('uint8'), 'L').resize((128, 128)))
    ys, xs = np.nonzero(lab > 100)
    seen = []
    for y, x in zip(ys, xs):
        if any((x - a_) ** 2 + (y - b_) ** 2 < 49 for a_, b_ in seen): continue
        seen.append((x, y))
        L = 3.5 * S
        cx_, cy_ = x * S + S // 2, y * S + S // 2
        sd.line([(cx_ - L, cy_), (cx_ + L, cy_)], fill=(235, 242, 255, 230), width=S // 2 + 1)
        sd.line([(cx_, cy_ - L), (cx_, cy_ + L)], fill=(235, 242, 255, 230), width=S // 2 + 1)
    im.alpha_composite(bloom(np.array(st)[:, :, 3] / 255.0 + glint, (230, 240, 255), 1.4, 2.0, 200))
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(S * 0.3)))
    save(im, 'QuicksilverLit/QuicksilverLit' + n)
print('ok')
