# Round 354 of the perfect cesspit: the beating heart's candle hearts (Graphic_Random, 128x128).
#   CandleHeart/CandleHeart{A,B,C}.png  a heart laid out on the warm flesh by the pilgrims in stubs of candle, red and white,
#   rose petals strewn inside it; one with a little tin heart at its middle; one burnt low, some stubs knocked over.
#   python art_candleheart.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

ROOT = sys.argv[1]
S = 4
OL = (40, 22, 26, 255)
WAX = [(246, 238, 220, 255), (200, 40, 46, 255), (236, 226, 200, 255)]
PETAL = [(196, 30, 52, 255), (220, 60, 80, 255), (170, 20, 40, 255)]


def sc(pts): return [(x * S, y * S) for x, y in pts]


def heart(t, cx, cy, k):
    # the classic heart curve, pointing down the picture (toward +y)
    x = 16 * math.sin(t) ** 3
    y = 13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t)
    return cx + x * k, cy - y * k


def stub(d, x, y, col, r=3.2, fallen=None):
    if fallen is not None:
        dx, dy = math.cos(fallen) * 5, math.sin(fallen) * 5
        d.line(sc([(x, y), (x + dx, y + dy)]), fill=OL, width=int((2 * r + 1.4) * S))
        d.line(sc([(x, y), (x + dx, y + dy)]), fill=col, width=int(2 * r * S))
        return
    d.ellipse(sc([(x - r + 1, y - r + 1.6), (x + r + 1, y + r + 1.6)]), fill=(0, 0, 0, 50))
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col, outline=OL, width=S)
    d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=OL)                        # the wick, black


def petal(d, x, y, a, col):
    c, s_ = math.cos(a), math.sin(a)
    pts = [(x + u * c - v * s_, y + u * s_ + v * c) for u, v in ((-3.4, 0), (0, -2.2), (3.4, 0), (0, 2.2))]
    d.polygon(sc(pts), fill=col, outline=(110, 10, 24, 255))


def make(name, k, n, seed, tin=False, low=False):
    rnd = random.Random(seed)
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    cx, cy = 64, 60
    for i in range(70):                                   # the petals inside
        x, y = cx + rnd.uniform(-15, 15) * k, cy + rnd.uniform(-10, 12) * k
        # inside the heart? test against the curve's bounding shape roughly
        if ((x - cx) / (15 * k)) ** 2 + ((y - cy + 2 * k) / (13 * k)) ** 2 > 0.7: continue
        petal(d, x, y, rnd.uniform(0, 6.3), rnd.choice(PETAL))
        if i > 26: break
    if tin:
        hx, hy = cx, cy + 1
        pts = [heart(t / 20 * 2 * math.pi, hx, hy, 0.42) for t in range(20)]
        d.polygon(sc(pts), fill=(200, 200, 206, 255), outline=OL)
        d.line(sc([(hx - 2, hy - 3), (hx + 1, hy - 4)]), fill=(250, 250, 255, 255), width=S)
    for i in range(n):
        t = i / n * 2 * math.pi
        x, y = heart(t, cx, cy, k)
        col = WAX[i % 2] if rnd.random() < 0.85 else WAX[2]
        if low and rnd.random() < 0.2:
            stub(d, x, y, col, fallen=rnd.uniform(0, 6.3))
        elif low and rnd.random() < 0.15:
            continue
        else:
            stub(d, x, y, col, 2.6 if low else 3.2)
    os.makedirs(os.path.join(ROOT, 'CandleHeart'), exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, 'CandleHeart', name + '.png'))


make('CandleHeartA', 2.9, 26, 1)
make('CandleHeartB', 2.4, 20, 2, tin=True)
make('CandleHeartC', 2.8, 24, 3, low=True)
print('ok')
