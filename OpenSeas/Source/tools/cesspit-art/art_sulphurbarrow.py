# Round 253 of the perfect cesspit: the sulphur miners' barrows along their tracks, three ways (Graphic_Random). 1x1.
#   SulphurBarrow/SulphurBarrowA.png  a wooden barrow heaped with yellow lumps, a shovel laid across it.
#   SulphurBarrow/SulphurBarrowB.png  a barrow tipped forward over its wheel and left, its load spilled out of the front.
#   SulphurBarrow/SulphurBarrowC.png  a barrow half loaded, a pick leaned against it and a water gourd.
#   python art_sulphurbarrow.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'SulphurBarrow')
S = 4
OL = (40, 28, 18, 255)
WOOD, WOOD2, WOOD3 = (150, 104, 62, 255), (112, 74, 42, 255), (186, 140, 90, 255)
IRON = (84, 84, 92, 255)
SUL, SUL2, SUL3 = (240, 214, 60, 255), (196, 160, 30, 255), (255, 244, 150, 255)
SHADOW = (40, 30, 10, 80)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def lump(d, x, y, r):
    pts = [(x - r, y), (x - r * 0.6, y - r * 0.8), (x + r * 0.3, y - r), (x + r, y - r * 0.2), (x + r * 0.7, y + r * 0.7), (x - r * 0.4, y + r * 0.8)]
    d.polygon(sc(pts), fill=SUL, outline=OL, width=int(1.2 * S))
    d.polygon(sc([(x - r * 0.5, y - r * 0.5), (x + r * 0.2, y - r * 0.7), (x, y - r * 0.1)]), fill=SUL3)
    d.line(sc([(x + r * 0.3, y + r * 0.1), (x + r * 0.7, y + r * 0.5)]), fill=SUL2, width=int(1 * S))


def heap(d, rnd, x0, x1, ytop, n):
    for k in range(n):
        lump(d, rnd.uniform(x0, x1), ytop + rnd.uniform(-3, 4), rnd.uniform(3.6, 5.6))


def barrow(d, rnd, load, shadow=True):
    # seen from the side and a little above: the wheel at the front (right), the tray, the legs and the handles off left
    if shadow: d.ellipse(sc([(22, 96), (106, 108)]), fill=SHADOW)
    # handles
    d.line(sc([(12, 64), (50, 78)]), fill=OL, width=int(5.4 * S))
    d.line(sc([(12, 64), (50, 78)]), fill=WOOD2, width=int(3 * S))
    d.line(sc([(18, 72), (52, 84)]), fill=OL, width=int(5.4 * S))
    d.line(sc([(18, 72), (52, 84)]), fill=WOOD, width=int(3 * S))
    # legs
    for lx in (44, 52):
        d.line(sc([(lx, 82), (lx - 4, 100)]), fill=OL, width=int(4.4 * S))
        d.line(sc([(lx, 82), (lx - 4, 100)]), fill=WOOD2, width=int(2.2 * S))
    # wheel
    d.ellipse(sc([(84, 82), (106, 104)]), fill=WOOD2, outline=OL, width=int(2 * S))
    d.ellipse(sc([(88, 86), (102, 100)]), outline=IRON, width=int(1.4 * S))
    d.line(sc([(95, 84), (95, 102)]), fill=OL, width=int(1.4 * S))
    d.line(sc([(86, 93), (104, 93)]), fill=OL, width=int(1.4 * S))
    d.ellipse(sc([(92.5, 90.5), (97.5, 95.5)]), fill=IRON, outline=OL, width=S)
    # load behind the tray's far side
    if load:
        heap(d, rnd, 44, 88, 62, load)
    # tray
    tray = [(36, 64), (98, 60), (92, 88), (46, 90)]
    d.polygon(sc(tray), fill=WOOD, outline=OL, width=int(2 * S))
    for t in (0.33, 0.66):
        d.line(sc([(36 + 10 * t, 64 + 26 * t), (98 - 6 * t, 60 + 28 * t)]), fill=WOOD2, width=int(1.2 * S))
    d.line(sc([(38, 66), (96, 62)]), fill=WOOD3, width=int(1.4 * S))
    d.line(sc([(40, 64), (40, 88)]), fill=IRON, width=int(1.6 * S))
    d.line(sc([(92, 61), (88, 87)]), fill=IRON, width=int(1.6 * S))
    if load:
        heap(d, rnd, 44, 86, 58, max(2, load // 2))


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    barrow(d, random.Random(2), 8)
    # the shovel laid across the load
    d.line(sc([(30, 44), (90, 60)]), fill=OL, width=int(4.4 * S))
    d.line(sc([(30, 44), (90, 60)]), fill=WOOD3, width=int(2.2 * S))
    d.polygon(sc([(88, 54), (102, 56), (100, 68), (88, 64)]), fill=IRON, outline=OL, width=int(1.6 * S))
    d.line(sc([(26, 42), (32, 46)]), fill=OL, width=int(5 * S))
    return im


def b():
    # the barrow tipped forward over its wheel to dump, handles up, and left so: the load spilled out of the front
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(14, 94), (120, 110)]), fill=SHADOW)
    bar = Image.new('RGBA', im.size, (0, 0, 0, 0))
    barrow(ImageDraw.Draw(bar), random.Random(3), 0, False)
    bar = bar.crop((0, 0, 128 * S, 128 * S)).rotate(-28, resample=Image.BICUBIC, center=(95 * S, 93 * S))
    bar = bar.transform(bar.size, Image.AFFINE, (1, 0, 8 * S, 0, 1, 2 * S))
    im.alpha_composite(bar)
    d = ImageDraw.Draw(im)
    rnd = random.Random(7)
    for k in range(12):
        lump(d, rnd.uniform(78, 118), rnd.uniform(96, 108), rnd.uniform(3, 5))
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    barrow(d, random.Random(9), 4)
    # a pick leaned against the tray
    d.line(sc([(102, 100), (84, 44)]), fill=OL, width=int(4.6 * S))
    d.line(sc([(102, 100), (84, 44)]), fill=WOOD3, width=int(2.4 * S))
    d.polygon(sc([(70, 50), (80, 42), (88, 40), (98, 42), (108, 50), (98, 46), (88, 46), (80, 47)]), fill=IRON, outline=OL, width=int(1.6 * S))
    # the water gourd stood by the legs
    d.ellipse(sc([(56, 88), (72, 106)]), fill=(196, 150, 70, 255), outline=OL, width=int(1.6 * S))
    d.ellipse(sc([(59, 80), (67, 90)]), fill=(196, 150, 70, 255), outline=OL, width=int(1.4 * S))
    d.rectangle(sc([(61, 76), (65, 81)]), fill=WOOD2, outline=OL, width=S)
    d.arc(sc([(58, 91), (66, 101)]), 150, 230, fill=(236, 200, 120, 255), width=int(1.4 * S))
    return im


save(a(), 'SulphurBarrowA')
save(b(), 'SulphurBarrowB')
save(c(), 'SulphurBarrowC')
print('ok')
