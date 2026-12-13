# Round 229 of the perfect cesspit: tufa towers on the brine lake's shore, three ways (Graphic_Random). 128x128, 1x1.
#   TufaTower/TufaTowerA.png  a tall knobbled spire, grey and pale, pocked with holes, a salt rime at its foot.
#   TufaTower/TufaTowerB.png  a squat lumpy tower split into two heads.
#   TufaTower/TufaTowerC.png  a slender leaning pinnacle with a knob on top like a candle drip.
#   python art_tufa.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'TufaTower')
S = 4
OL = (36, 34, 34, 255)
T1, T2, T3, T4 = (186, 178, 164, 255), (150, 142, 128, 255), (112, 106, 96, 255), (214, 208, 196, 255)
HOLEC = (70, 64, 58, 255)
RIME = (244, 242, 236, 255)
SHADOW = (40, 40, 40, 70)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def lumpy_column(d, rnd, x0, y0, x1, y1, w0, w1, seed):
    # a column from foot (x0,y0) to head (x1,y1) with a ragged outline, knobs scattered over it, and holes
    n = 16
    L, R = [], []
    for i in range(n + 1):
        t = i / n
        x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
        w = w0 + (w1 - w0) * t
        L.append((x - w * rnd.uniform(0.8, 1.15), y))
        R.append((x + w * rnd.uniform(0.8, 1.15), y))
    top = [(x1 + math.cos(a) * w1 * 0.95, y1 - math.sin(a) * w1 * 0.8) for a in [k * math.pi / 6 for k in range(1, 6)]]
    outline = L + top[::-1] + R[::-1]
    d.polygon(sc(outline), fill=T2, outline=OL, width=int(2 * S))
    # the lit side
    lit = [(x + (xr - x) * 0.05, y) for (x, y), (xr, _) in zip(L, R)]
    mid = [(x + (xr - x) * 0.45, y) for (x, y), (xr, _) in zip(L, R)]
    d.polygon(sc([(x + 2, y) for x, y in lit] + mid[::-1]), fill=T1)
    # knobs
    for _ in range(26):
        t = rnd.uniform(0.0, 0.95)
        x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
        w = w0 + (w1 - w0) * t
        x += rnd.uniform(-0.75, 0.75) * w
        k = rnd.uniform(2, 3.6)
        shade = T4 if x < x0 + (x1 - x0) * t else T3
        d.ellipse(sc([(x - k, y - k * 0.8), (x + k, y + k * 0.8)]), fill=shade)
    for _ in range(10):
        t = rnd.uniform(0.05, 0.9)
        x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
        w = w0 + (w1 - w0) * t
        x += rnd.uniform(-0.6, 0.6) * w
        k = rnd.uniform(1.4, 2.6)
        d.ellipse(sc([(x - k, y - k * 0.8), (x + k, y + k * 0.8)]), fill=HOLEC)


def base(d, cx, cy, rx):
    d.ellipse(sc([(cx - rx, cy - rx * 0.35), (cx + rx, cy + rx * 0.35)]), fill=SHADOW)
    rnd = random.Random(int(cx))
    for _ in range(14):
        a = rnd.uniform(0, math.pi * 2); r = rnd.uniform(0.5, 1) * rx
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.35
        d.ellipse(sc([(x - 2, y - 1.2), (x + 2, y + 1.2)]), fill=RIME)


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    base(d, 64, 110, 30)
    lumpy_column(d, random.Random(1), 64, 104, 60, 22, 20, 9, 1)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    base(d, 64, 110, 36)
    lumpy_column(d, random.Random(2), 54, 104, 46, 46, 18, 12, 2)
    lumpy_column(d, random.Random(3), 76, 106, 82, 56, 17, 11, 3)
    lumpy_column(d, random.Random(4), 64, 108, 64, 80, 22, 18, 4)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    base(d, 58, 110, 24)
    lumpy_column(d, random.Random(5), 58, 104, 74, 30, 13, 6, 5)
    d.ellipse(sc([(68, 14), (84, 30)]), fill=T2, outline=OL, width=int(1.8 * S))
    d.ellipse(sc([(70, 16), (80, 25)]), fill=T4)
    return im


save(a(), 'TufaTowerA')
save(b(), 'TufaTowerB')
save(c(), 'TufaTowerC')
print('ok')
