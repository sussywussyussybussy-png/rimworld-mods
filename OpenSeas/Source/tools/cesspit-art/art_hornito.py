# Round 233 of the perfect cesspit: hornitos on the lava gardens' black glass, three ways (Graphic_Random). 1x1.
#   Hornito/HornitoA.png  a squat spatter cone built of welded black clots, its mouth glowing.
#   Hornito/HornitoB.png  a tall thin one leaning, a red-hot dribble down one side.
#   Hornito/HornitoC.png  a twin, two mouths on one heap, one gone cold.
#   python art_hornito.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = os.path.join(sys.argv[1], 'Hornito')
S = 4
OL = (14, 10, 12, 255)
R1, R2, R3 = (60, 54, 58, 255), (40, 36, 40, 255), (90, 82, 86, 255)
HOT, HOT2, HOT3 = (240, 110, 40, 255), (255, 190, 80, 255), (255, 240, 190, 255)
COLD = (24, 20, 22, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def glow(im, box, a=150):
    g = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(g).ellipse(sc(box), fill=(255, 120, 40, a))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(6 * S)))


def cone(d, rnd, cx, foot, top, w0, w1, lean=0.0):
    # the cone: a ragged solid silhouette, then welded clots over it, lit on the left
    L, R = [], []
    for k in range(9):
        t = k / 8
        y = foot - (foot - top) * t
        w = w0 + (w1 - w0) * t
        x = cx + lean * t
        L.append((x - w * rnd.uniform(0.9, 1.1), y))
        R.append((x + w * rnd.uniform(0.9, 1.1), y))
    d.polygon(sc(L + R[::-1]), fill=R2, outline=OL, width=int(2.2 * S))
    for i in range(34):
        t = rnd.random() ** 0.9
        y = foot - (foot - top) * t
        w = w0 + (w1 - w0) * t
        x = cx + lean * t + rnd.uniform(-0.75, 0.75) * w
        r = rnd.uniform(3, 5.5) * (1.1 - t * 0.4)
        d.ellipse(sc([(x - r, y - r * 0.75), (x + r, y + r * 0.75)]), fill=R1 if x < cx + lean * t else R2, outline=OL, width=int(1 * S))
        if x < cx + lean * t - w * 0.2:
            d.ellipse(sc([(x - r * 0.6, y - r * 0.6), (x - r * 0.1, y - r * 0.2)]), fill=R3)


def mouth(d, x, y, rx, ry, hot=True):
    d.ellipse(sc([(x - rx, y - ry), (x + rx, y + ry)]), fill=R2, outline=OL, width=int(1.8 * S))
    if hot:
        d.ellipse(sc([(x - rx * 0.72, y - ry * 0.65), (x + rx * 0.72, y + ry * 0.65)]), fill=HOT)
        d.ellipse(sc([(x - rx * 0.45, y - ry * 0.4), (x + rx * 0.45, y + ry * 0.4)]), fill=HOT2)
        d.ellipse(sc([(x - rx * 0.2, y - ry * 0.2), (x + rx * 0.2, y + ry * 0.2)]), fill=HOT3)
    else:
        d.ellipse(sc([(x - rx * 0.7, y - ry * 0.6), (x + rx * 0.7, y + ry * 0.6)]), fill=COLD)


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    glow(im, [(36, 20), (92, 70)])
    d = ImageDraw.Draw(im)
    cone(d, random.Random(1), 64, 104, 48, 30, 12)
    mouth(d, 64, 46, 13, 7)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    glow(im, [(50, 10), (100, 54)])
    d = ImageDraw.Draw(im)
    cone(d, random.Random(2), 58, 106, 32, 22, 8, lean=16)
    # the hot dribble down the right side
    pts = [(80, 34), (84, 48), (82, 62), (86, 76), (84, 90)]
    d.line(sc(pts), fill=OL, width=int(5.4 * S))
    d.line(sc(pts), fill=HOT, width=int(3.4 * S))
    d.line(sc(pts), fill=HOT2, width=int(1.4 * S))
    mouth(d, 74, 30, 9, 5)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    glow(im, [(22, 30), (70, 74)], 130)
    d = ImageDraw.Draw(im)
    cone(d, random.Random(3), 64, 106, 60, 40, 28)
    cone(d, random.Random(4), 46, 84, 52, 14, 8)
    cone(d, random.Random(5), 84, 88, 60, 14, 8)
    mouth(d, 46, 50, 10, 5.5)
    mouth(d, 84, 58, 9, 5, hot=False)
    return im


save(a(), 'HornitoA')
save(b(), 'HornitoB')
save(c(), 'HornitoC')
print('ok')
