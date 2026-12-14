# Round 356 of the perfect cesspit: the bone choir's sounding plates (Graphic_Random, 128x128).
#   SoundingPlate/SoundingPlate{A,B,C}.png  a brass plate bolted flat on a peg in the bone sand by the listeners, a pinch
#   of the sand strewn on it, which the hum has shaken into a figure of fine lines; one square, one round, one square
#   with the horsehair bow they tried it with left lying by it and the sand spilled off one corner.
#   python art_soundingplates.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

ROOT = sys.argv[1]
S = 4
N = 128 * S
OL = (52, 38, 20, 255)
BRASS = (184, 140, 62)
BRASS_HI = (226, 192, 112)
SAND = (238, 230, 208)


def edge_fade(im):
    px = im.load()
    w, h = im.size
    for y in range(h):
        for x in range(w):
            e = min(x, y, w - 1 - x, h - 1 - y)
            if e < 6:
                r, g, b, a = px[x, y]
                px[x, y] = (r, g, b, min(a, int(a * e / 6)))


def square_f(u, v, n, m, plus):
    # the nodal lines of a square plate held at its middle: where this is near zero the sand gathers
    a = math.cos(n * math.pi * u) * math.cos(m * math.pi * v)
    b = math.cos(m * math.pi * u) * math.cos(n * math.pi * v)
    return a + b if plus else a - b


def round_f(r, t, k, l):
    return math.cos(k * math.pi * r) * math.cos(l * t)


def plate(name, shape, seed, n=2, m=5, plus=False, bow=False, spill=False):
    rnd = random.Random(seed)
    im = Image.new('RGBA', (N, N), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    cx, cy, R = N / 2, N / 2 - 2 * S, 34 * S
    # the shadow on the sand, and the peg's foot showing under one edge
    if shape == 'sq':
        d.rectangle([cx - R + 3 * S, cy - R + 5 * S, cx + R + 3 * S, cy + R + 5 * S], fill=(0, 0, 0, 60))
        d.rectangle([cx - R, cy - R, cx + R, cy + R], fill=BRASS + (255,), outline=OL, width=int(1.4 * S))
    else:
        d.ellipse([cx - R + 3 * S, cy - R + 5 * S, cx + R + 3 * S, cy + R + 5 * S], fill=(0, 0, 0, 60))
        d.ellipse([cx - R, cy - R, cx + R, cy + R], fill=BRASS + (255,), outline=OL, width=int(1.4 * S))
    px = im.load()
    # the brass: a little sheen across it, and the sand in its figure
    for y in range(int(cy - R) + 2 * S, int(cy + R) - 2 * S):
        for x in range(int(cx - R) + 2 * S, int(cx + R) - 2 * S):
            u, v = (x - cx) / R, (y - cy) / R
            if shape == 'rd' and u * u + v * v > 0.9: continue
            sheen = max(0.0, 1 - abs((u + v) * 0.9 - 0.3) * 2.2)
            col = tuple(int(BRASS[i] + (BRASS_HI[i] - BRASS[i]) * sheen * 0.7) for i in range(3))
            if shape == 'sq':
                f = square_f(u, v, n, m, plus)
            else:
                r = math.sqrt(u * u + v * v)
                f = round_f(r, math.atan2(v, u), n, m)
            g = abs(f) + rnd.uniform(-0.06, 0.06)
            if g < 0.13:
                tone = rnd.randint(-14, 6)
                col = tuple(max(0, min(255, SAND[i] + tone)) for i in range(3))
            elif g < 0.2 and rnd.random() < 0.35:
                col = tuple(int((col[i] + SAND[i]) / 2) for i in range(3))
            elif rnd.random() < 0.004:
                col = SAND                                                   # a stray grain on the bare brass
            px[x, y] = col + (255,)
    # the bolt in the middle, through to the peg
    d.ellipse([cx - 3.2 * S, cy - 3.2 * S, cx + 3.2 * S, cy + 3.2 * S], fill=(120, 110, 100, 255), outline=OL, width=S)
    d.line([cx - 1.8 * S, cy, cx + 1.8 * S, cy], fill=OL, width=S)
    if spill:
        # the sand run off one corner onto the bone sand below it, in a fan
        for i in range(700):
            a = rnd.gauss(0.75, 0.16)
            rr = R * 1.42 + abs(rnd.gauss(0, R * 0.16))
            x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr
            q = 0.5 * S
            d.ellipse([x - q, y - q, x + q, y + q], fill=(246, 238, 216, 150))
    if bow:
        # the horsehair bow lying on the sand beside the plate, stick and hair, the frog at one end
        x0, y0, x1, y1 = cx - R - 2 * S, cy + R + 10 * S, cx + R + 8 * S, cy + R - 6 * S
        if y0 > N - 10 * S: y0 = N - 10 * S
        d.line([x0, y0 + 2 * S, x1, y1 + 2 * S], fill=(0, 0, 0, 60), width=int(3 * S))
        d.line([x0, y0, x1, y1], fill=(88, 40, 22, 255), width=int(2.4 * S))
        d.line([x0 + 4 * S, y0 + 3.4 * S, x1 - 2 * S, y1 + 2.6 * S], fill=(244, 240, 226, 255), width=int(1.2 * S))
        d.rectangle([x0 - S, y0 - 1.5 * S, x0 + 5 * S, y0 + 4.5 * S], fill=(30, 24, 22, 255), outline=OL, width=S)
        d.ellipse([x0 + 1 * S, y0 + 0.5 * S, x0 + 3 * S, y0 + 2.5 * S], fill=(230, 230, 236, 255))
    im = im.resize((128, 128), Image.LANCZOS)
    edge_fade(im)
    os.makedirs(os.path.join(ROOT, 'SoundingPlate'), exist_ok=True)
    im.save(os.path.join(ROOT, 'SoundingPlate', name + '.png'))


plate('SoundingPlateA', 'sq', 1, n=2, m=5, plus=False)
plate('SoundingPlateB', 'rd', 2, n=3, m=4)
plate('SoundingPlateC', 'sq', 3, n=1, m=4, plus=True, bow=True, spill=True)
print('ok')
