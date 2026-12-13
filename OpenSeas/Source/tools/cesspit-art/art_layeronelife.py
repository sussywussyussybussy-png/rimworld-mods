# Layer one's new life (PitLayerOneLife.cs): four creatures, one for each of the first layer's seasons.
#   Fish_Pit_LettuceSlug    a sea slug frilled like a lettuce, bright green with pale edges and white flecks
#   Fish_Pit_HairyFrogfish  a shaggy round lump of weed with a lure on its nose and an upturned mouth
#   Fish_Pit_SunflowerStar  a sea star of twenty-four arms, orange to purple (top-down in every view)
#   Fish_Pit_Lumpsucker     a round bumpy blue-green fish with a sucker disc on its belly
#   FishAnimal/<def>_{east,north,south}.png 224x224 (east side view facing right, north top view head up, south flipped)
#   Cesspit/Fish/<def>.png 128x128 (the side view)
#   python art_layeronelife.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageChops

T = sys.argv[1]
S = 4
W = 224
OL = (10, 12, 14, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))


def outlined(im, w=1.8):
    # a thick dark outline round everything drawn, under it
    a = im.split()[3].point(lambda v: 255 if v > 40 else 0)
    k = int(w * S) * 2 + 1
    grown = a.filter(ImageFilter.MaxFilter(k if k % 2 else k + 1))
    out = Image.new('RGBA', im.size, OL)
    out.putalpha(grown)
    out.alpha_composite(im)
    return out


def fit(im, pad=6):
    bb = im.getbbox()
    x0, y0, x1, y1 = bb
    side = max(x1 - x0, y1 - y0) + pad * 2 * S
    out = Image.new('RGBA', (side, side), (0, 0, 0, 0))
    out.alpha_composite(im.crop(bb), ((side - (x1 - x0)) // 2, (side - (y1 - y0)) // 2))
    return out.resize((W * S, W * S), Image.LANCZOS)


def save_all(name, east, north):
    e, n = fit(east), fit(north)
    e.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_east.png'))
    n.resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_north.png'))
    n.transpose(Image.FLIP_TOP_BOTTOM).resize((224, 224), Image.LANCZOS).save(os.path.join(T, 'FishAnimal', name + '_south.png'))
    e.resize((128, 128), Image.LANCZOS).save(os.path.join(T, 'Cesspit', 'Fish', name + '.png'))


def shade(im, mask, col, blur):
    # a soft tone laid over the drawing, kept inside it
    g = Image.new('RGBA', im.size, col[:3] + (0,))
    m = mask.filter(ImageFilter.GaussianBlur(blur * S))
    m = ImageChops.multiply(m, im.split()[3])
    g.putalpha(m.point(lambda v: int(v * col[3] / 255)))
    im.alpha_composite(g)


def eye(d, x, y, r, iris=(40, 30, 20, 255)):
    d.ellipse(sc([(x - r - 0.8, y - r - 0.8), (x + r + 0.8, y + r + 0.8)]), fill=OL)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(236, 226, 170, 255))
    d.ellipse(sc([(x - r * 0.62, y - r * 0.62), (x + r * 0.62, y + r * 0.62)]), fill=iris)
    d.ellipse(sc([(x - r * 0.55, y - r * 0.75), (x - r * 0.1, y - r * 0.3)]), fill=(255, 255, 255, 230))


# ---------------------------------------------------------------- the lettuce slug
G1, G2, G3, GE = (62, 150, 60, 255), (110, 196, 84, 255), (36, 104, 44, 255), (214, 236, 150, 255)


def frill_curve(x0, x1, ybase, amp, waves, h, phase=0.0):
    pts = []
    for i in range(80):
        t = i / 79.0
        x = x0 + (x1 - x0) * t
        env = math.sin(math.pi * t) ** 0.6
        y = ybase - h * env * (0.72 + 0.28 * abs(math.sin(t * waves * math.pi + phase))) - amp * env * 0.3 * math.sin(t * waves * 3 * math.pi + phase)
        pts.append((x, y))
    return pts


def slug_side():
    im = new(); d = ImageDraw.Draw(im)
    # the foot
    d.polygon(sc([(46, 132), (60, 124), (170, 124), (190, 130), (172, 138), (60, 138)]), fill=G3)
    # frills: three ruffles, back to front, each a wavy band with a pale edge
    for k, (yb, h, amp, ph, col) in enumerate(((126, 44, 5, 0.0, G3), (128, 36, 4, 1.4, G1), (131, 26, 3, 2.6, G2))):
        top = frill_curve(56 + k * 3, 182 - k * 4, yb, amp, 4.5 + k, h, ph)
        poly = top + [(182 - k * 4, yb + 4), (56 + k * 3, yb + 4)]
        d.polygon(sc(poly), fill=col)
        d.line(sc(top), fill=GE, width=int(2.4 * S), joint='curve')
        d.line(sc(top), fill=OL, width=int(0.9 * S), joint='curve')
        # veins running up into the frill
        for j in range(10):
            t = (j + 0.5) / 10
            x, y = top[int(t * 79)]
            d.line(sc([(x, yb), (x + 1.5, y + 4)]), fill=(30, 90, 36, 150), width=int(0.8 * S))
    # the head and rolled rhinophores
    d.ellipse(sc([(160, 108), (196, 136)]), fill=G2)
    for x, lean in ((178, 6), (186, 9)):
        d.line(sc([(x, 112), (x + lean * 0.5, 98), (x + lean, 90)]), fill=OL, width=int(5.6 * S), joint='curve')
        d.line(sc([(x, 112), (x + lean * 0.5, 98), (x + lean, 90)]), fill=G1, width=int(3.6 * S), joint='curve')
        d.line(sc([(x + 0.8, 110), (x + lean * 0.5 + 0.6, 98)]), fill=GE, width=int(1.0 * S))
    d.ellipse(sc([(188, 116), (192, 120)]), fill=(14, 30, 16, 255))
    # white flecks
    rng = random.Random(11)
    for k in range(40):
        x = rng.uniform(64, 188); y = rng.uniform(96, 134)
        if im.getpixel((int(x * S), int(y * S)))[3] < 200: continue
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(240, 250, 220, 220))
    return outlined(im, 1.5)


def slug_top():
    im = new(); d = ImageDraw.Draw(im)
    cx = 112
    # the frilled mantle: a long oval whose rim waves in and out, in two layers
    for k, (rx, ry, waves, amp, col) in enumerate(((44, 88, 18, 5.5, G3), (38, 80, 15, 4.5, G1), (24, 70, 0, 0, G2))):
        pts = []
        for i in range(240):
            a = 2 * math.pi * i / 240
            r = 1 + (amp / rx) * math.sin(a * waves)
            pts.append((cx + rx * r * math.sin(a), 118 - ry * math.cos(a) * (0.92 + 0.08 * math.sin(a))))
        d.polygon(sc(pts), fill=col)
        if k < 2: d.line(sc(pts + [pts[0]]), fill=GE, width=int(2.0 * S), joint='curve')
    # the ruffle folds radiating from the midline
    for j in range(16):
        y = 52 + j * 8.6
        half = 36 * math.sin(math.pi * (j + 0.5) / 16) ** 0.5
        for sgn in (-1, 1):
            d.line(sc([(cx + sgn * 8, y), (cx + sgn * half * 0.7, y + 3), (cx + sgn * half, y + 1)]), fill=(30, 90, 36, 170), width=int(0.9 * S), joint='curve')
    # head and rhinophores
    d.ellipse(sc([(cx - 14, 26), (cx + 14, 52)]), fill=G2)
    for sgn in (-1, 1):
        d.line(sc([(cx + sgn * 5, 34), (cx + sgn * 10, 18), (cx + sgn * 14, 10)]), fill=OL, width=int(5.4 * S), joint='curve')
        d.line(sc([(cx + sgn * 5, 34), (cx + sgn * 10, 18), (cx + sgn * 14, 10)]), fill=G1, width=int(3.4 * S), joint='curve')
        d.ellipse(sc([(cx + sgn * 6 - 1.6, 36), (cx + sgn * 6 + 1.6, 39.5)]), fill=(14, 30, 16, 255))
    rng = random.Random(12)
    for k in range(60):
        x = rng.uniform(cx - 40, cx + 40); y = rng.uniform(40, 200)
        if im.getpixel((int(x * S), int(y * S)))[3] < 200: continue
        d.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=(240, 250, 220, 220))
    return outlined(im, 1.5)


# ---------------------------------------------------------------- the hairy frogfish
F1, F2, F3 = (196, 160, 84, 255), (150, 112, 56, 255), (232, 204, 130, 255)


def fronds(d, cx, cy, rx, ry, n, length, rng, col=F2, col2=F1):
    for i in range(n):
        a = 2 * math.pi * i / n + rng.uniform(-0.05, 0.05)
        x0 = cx + rx * math.cos(a) * 0.92; y0 = cy + ry * math.sin(a) * 0.92
        L = length * rng.uniform(0.6, 1.2)
        pts = []
        for j in range(6):
            t = j / 5.0
            w = math.sin(t * 3.0 + i) * 1.6 * t
            pts.append((x0 + math.cos(a) * L * t - math.sin(a) * w, y0 + math.sin(a) * L * t + math.cos(a) * w))
        d.line(sc(pts), fill=col if i % 2 else col2, width=int(rng.uniform(1.4, 2.4) * S), joint='curve')


def frog_side():
    im = new(); d = ImageDraw.Draw(im)
    rng = random.Random(21)
    cx, cy = 108, 112
    # fronds behind the body
    fronds(d, cx, cy, 50, 44, 90, 16, rng, F2, (126, 94, 46, 255))
    # the body: a fat round lump, the belly flatter
    d.ellipse(sc([(cx - 52, cy - 46), (cx + 52, cy + 44)]), fill=F1)
    # tail, a short paddle
    d.polygon(sc([(cx - 48, cy - 4), (cx - 74, cy - 20), (cx - 80, cy + 2), (cx - 72, cy + 22), (cx - 48, cy + 10)]), fill=F2)
    # mottling: darker blotches and pale spots, ringed like a frogfish's
    for k in range(26):
        x = cx + rng.uniform(-46, 44); y = cy + rng.uniform(-40, 38)
        if (x - cx) ** 2 / 50.0 ** 2 + (y - cy) ** 2 / 44.0 ** 2 > 0.85: continue
        r = rng.uniform(3, 7)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=F2)
        d.ellipse(sc([(x - r * 0.45, y - r * 0.45), (x + r * 0.45, y + r * 0.45)]), fill=F3)
    # the upturned mouth, a wide frown at the front
    d.arc(sc([(cx + 18, cy - 30), (cx + 54, cy + 4)]), 300, 30, fill=OL, width=int(2.6 * S))
    d.arc(sc([(cx + 20, cy - 28), (cx + 52, cy + 2)]), 300, 30, fill=(110, 40, 40, 255), width=int(1.2 * S))
    # the walking fins: an elbowed pectoral like a hand on the floor, and a pelvic fin
    d.line(sc([(cx + 6, cy + 24), (cx + 18, cy + 44), (cx + 30, cy + 54)]), fill=F2, width=int(7 * S), joint='curve')
    d.polygon(sc([(cx + 24, cy + 50), (cx + 40, cy + 54), (cx + 26, cy + 58)]), fill=F2)
    d.line(sc([(cx - 14, cy + 30), (cx - 10, cy + 52)]), fill=F2, width=int(6 * S), joint='curve')
    # the lure: a thin rod off the nose with a frilled tuft at the end
    d.line(sc([(cx + 36, cy - 34), (cx + 50, cy - 52), (cx + 64, cy - 58)]), fill=(90, 66, 34, 255), width=int(1.6 * S), joint='curve')
    for k in range(9):
        a = -1.2 + k * 0.3
        d.line(sc([(cx + 64, cy - 58), (cx + 64 + 7 * math.cos(a), cy - 58 + 7 * math.sin(a))]), fill=(240, 220, 170, 255), width=int(1.6 * S))
    d.ellipse(sc([(cx + 61, cy - 61), (cx + 67, cy - 55)]), fill=(255, 236, 190, 255))
    # fronds in front, sparser, and the eye small and high
    fronds(d, cx, cy, 44, 38, 40, 11, rng, F2, F3)
    eye(d, cx + 30, cy - 26, 4.2)
    return outlined(im, 1.5)


def frog_top():
    im = new(); d = ImageDraw.Draw(im)
    rng = random.Random(22)
    cx, cy = 112, 118
    fronds(d, cx, cy, 46, 52, 90, 16, rng, F2, (126, 94, 46, 255))
    # the arm-like pectoral fins, spread like elbows
    for sgn in (-1, 1):
        d.line(sc([(cx + sgn * 30, cy - 6), (cx + sgn * 56, cy + 2), (cx + sgn * 62, cy - 18)]), fill=F2, width=int(8 * S), joint='curve')
        for k in range(4):
            d.line(sc([(cx + sgn * 62, cy - 18), (cx + sgn * (64 + k * 2), cy - 26 + k * 2)]), fill=F2, width=int(2.0 * S))
    d.polygon(sc([(cx - 12, cy + 46), (cx, cy + 76), (cx + 12, cy + 46)]), fill=F2)
    d.ellipse(sc([(cx - 46, cy - 52), (cx + 46, cy + 52)]), fill=F1)
    for k in range(26):
        x = cx + rng.uniform(-40, 40); y = cy + rng.uniform(-46, 46)
        if (x - cx) ** 2 / 44.0 ** 2 + (y - cy) ** 2 / 50.0 ** 2 > 0.85: continue
        r = rng.uniform(3, 7)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=F2)
        d.ellipse(sc([(x - r * 0.45, y - r * 0.45), (x + r * 0.45, y + r * 0.45)]), fill=F3)
    # the wide mouth line at the front, the lure out ahead
    d.arc(sc([(cx - 30, cy - 62), (cx + 30, cy - 30)]), 200, 340, fill=OL, width=int(2.4 * S))
    d.line(sc([(cx, cy - 48), (cx + 4, cy - 70), (cx + 2, cy - 84)]), fill=(90, 66, 34, 255), width=int(1.6 * S), joint='curve')
    for k in range(9):
        a = -math.pi / 2 - 1.2 + k * 0.3
        d.line(sc([(cx + 2, cy - 84), (cx + 2 + 7 * math.cos(a), cy - 84 + 7 * math.sin(a))]), fill=(240, 220, 170, 255), width=int(1.6 * S))
    fronds(d, cx, cy, 40, 46, 40, 11, rng, F2, F3)
    for sgn in (-1, 1): eye(d, cx + sgn * 18, cy - 30, 4.0)
    return outlined(im, 1.5)


# ---------------------------------------------------------------- the sunflower star (top-down)
def star_top():
    im = new(); d = ImageDraw.Draw(im)
    cx, cy = 112, 112
    n = 24
    rng = random.Random(31)
    arms = []
    for i in range(n):
        a = 2 * math.pi * i / n + rng.uniform(-0.04, 0.04)
        L = rng.uniform(52, 64)
        bend = rng.uniform(-0.25, 0.25)
        arms.append((a, L, bend))
    # colours from orange to purple, a few arms in each, as sunflower stars come
    def col(t, i):
        o, p = np.array((236, 120, 52)), np.array((150, 70, 150))
        mix = 0.5 + 0.5 * math.sin(i * 0.7)
        c = o * (1 - mix) + p * mix
        c = c * (0.85 + 0.15 * (1 - t))
        return tuple(int(v) for v in c) + (255,)
    for i, (a, L, bend) in enumerate(arms):
        pts = []
        for j in range(12):
            t = j / 11.0
            aa = a + bend * t * t
            pts.append((cx + math.cos(aa) * (30 + L * t), cy + math.sin(aa) * (30 + L * t)))
        for j in range(11):
            t = j / 10.0
            w = 13.0 * (1 - t) + 4.0
            d.line(sc([pts[j], pts[j + 1]]), fill=col(t, i), width=int(w * S))
            d.ellipse(sc([(pts[j + 1][0] - w / 2, pts[j + 1][1] - w / 2), (pts[j + 1][0] + w / 2, pts[j + 1][1] + w / 2)]), fill=col(t, i))
        # a pale line of spines down each arm
        d.line(sc(pts[1:-1]), fill=(255, 210, 160, 200), width=int(1.0 * S), joint='curve')
    # the disc: soft, a little paler, with a speckle of spines
    d.ellipse(sc([(cx - 42, cy - 42), (cx + 42, cy + 42)]), fill=(214, 110, 90, 255))
    d.ellipse(sc([(cx - 35, cy - 35), (cx + 35, cy + 35)]), fill=(196, 96, 120, 255))
    for k in range(120):
        r = math.sqrt(rng.random()) * 37; a = rng.uniform(0, 2 * math.pi)
        x, y = cx + r * math.cos(a), cy + r * math.sin(a)
        d.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=(255, 214, 170, 230))
    d.ellipse(sc([(cx - 4, cy - 4), (cx + 4, cy + 4)]), fill=(250, 200, 120, 255))     # the madreporite
    return outlined(im, 1.3)


# ---------------------------------------------------------------- the lumpsucker
L1, L2, L3 = (96, 160, 150, 255), (60, 116, 112, 255), (170, 214, 200, 255)


def tubercle(d, x, y, r):
    d.ellipse(sc([(x - r - 0.8, y - r - 0.8), (x + r + 0.8, y + r + 0.8)]), fill=L2)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=L3)
    d.ellipse(sc([(x - r * 0.45, y - r * 0.7), (x + r * 0.05, y - r * 0.25)]), fill=(230, 250, 240, 220))


def bumps(d, cx, cy, rx, ry, rows, rng, ridges=()):
    # scattered tubercles, none too close, small and few towards the belly
    placed = []
    for k in range(700):
        x = cx + rng.uniform(-rx, rx); y = cy + rng.uniform(-ry, ry)
        e = (x - cx) ** 2 / rx ** 2 + (y - cy) ** 2 / ry ** 2
        if e > 0.78: continue
        r = rng.uniform(1.6, 3.2) * (1.0 - 0.4 * max(0.0, (y - cy) / ry))
        if any((x - a) ** 2 + (y - b) ** 2 < (r + c + 2.6) ** 2 for a, b, c in placed): continue
        placed.append((x, y, r))
        if len(placed) > rows * 5: break
    for x, y, r in placed: tubercle(d, x, y, r)
    # the ridges of big cone-like tubercles a lumpsucker has
    for pts in ridges:
        for i, (x, y) in enumerate(pts): tubercle(d, x, y, 4.2 if i % 2 == 0 else 3.4)


def lump_side():
    im = new(); d = ImageDraw.Draw(im)
    rng = random.Random(41)
    cx, cy = 110, 112
    # tail and fins first
    d.polygon(sc([(cx - 50, cy - 4), (cx - 78, cy - 22), (cx - 82, cy + 4), (cx - 76, cy + 24), (cx - 50, cy + 12)]), fill=L2)
    d.polygon(sc([(cx - 26, cy - 50), (cx - 6, cy - 62), (cx + 8, cy - 52)]), fill=L2)
    # the round body, the belly a pale sucker disc on the bottom
    d.ellipse(sc([(cx - 56, cy - 54), (cx + 56, cy + 50)]), fill=L1)
    shade_m = Image.new('L', im.size, 0)
    ImageDraw.Draw(shade_m).ellipse(sc([(cx - 50, cy + 4), (cx + 50, cy + 52)]), fill=255)
    shade(im, shade_m, (40, 80, 80, 140), 6)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - 22, cy + 38), (cx + 22, cy + 56)]), fill=(206, 230, 214, 255))
    d.ellipse(sc([(cx - 16, cy + 42), (cx + 16, cy + 53)]), fill=(178, 208, 196, 255))
    ridge = [(cx + 46 * math.cos(a), cy - 4 - 42 * math.sin(a)) for a in np.linspace(0.55, 2.6, 8)]
    mid = [(cx - 30 + i * 10, cy - 8 + 2 * math.sin(i)) for i in range(7)]
    bumps(d, cx, cy - 4, 52, 44, 9, rng, (ridge, mid))
    # pectoral fin, a fan
    for k in range(6):
        a = 0.3 + k * 0.22
        d.line(sc([(cx + 4, cy + 10), (cx + 4 - 26 * math.cos(a), cy + 10 + 22 * math.sin(a) - 8)]), fill=L2, width=int(2.0 * S))
    # face: a big eye and a small pursed mouth
    eye(d, cx + 30, cy - 14, 7.5, (30, 60, 70, 255))
    d.ellipse(sc([(cx + 50, cy + 2), (cx + 58, cy + 8)]), fill=OL)
    d.ellipse(sc([(cx + 51.5, cy + 3.5), (cx + 56.5, cy + 6.5)]), fill=(120, 60, 70, 255))
    return outlined(im, 1.6)


def lump_top():
    im = new(); d = ImageDraw.Draw(im)
    rng = random.Random(42)
    cx, cy = 112, 116
    d.polygon(sc([(cx - 14, cy + 44), (cx - 22, cy + 82), (cx, cy + 72), (cx + 22, cy + 82), (cx + 14, cy + 44)]), fill=L2)
    for sgn in (-1, 1):
        d.pieslice(sc([(cx + sgn * 30 - 26, cy - 22), (cx + sgn * 30 + 26, cy + 30)]), 90 - sgn * 90 - 60, 90 - sgn * 90 + 60, fill=(120, 180, 170, 230))
    d.ellipse(sc([(cx - 44, cy - 56), (cx + 44, cy + 54)]), fill=L1)
    ridges = [[(cx + sgn * 30 * math.sin(a), cy - 50 * math.cos(a)) for a in np.linspace(0.5, 2.6, 8)] for sgn in (-1, 1)]
    ridges.append([(cx, cy - 36 + i * 11) for i in range(8)])
    bumps(d, cx, cy, 42, 52, 10, rng, ridges)
    for sgn in (-1, 1): eye(d, cx + sgn * 26, cy - 30, 6.5, (30, 60, 70, 255))
    d.ellipse(sc([(cx - 5, cy - 58), (cx + 5, cy - 50)]), fill=OL)
    d.ellipse(sc([(cx - 3.5, cy - 56.5), (cx + 3.5, cy - 51.5)]), fill=(120, 60, 70, 255))
    return outlined(im, 1.6)


save_all('Fish_Pit_LettuceSlug', slug_side(), slug_top())
save_all('Fish_Pit_HairyFrogfish', frog_side(), frog_top())
st = star_top()
save_all('Fish_Pit_SunflowerStar', st.rotate(-90, resample=Image.BICUBIC), st)
save_all('Fish_Pit_Lumpsucker', lump_side(), lump_top())
