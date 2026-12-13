# Round 235 of the perfect cesspit: sand dollars on the pearl beds' open sand, three ways (Graphic_Random). 1x1.
#   SandDollars/SandDollarsA.png  a drift of sand dollars, the petal mark on each, one on edge half buried.
#   SandDollars/SandDollarsB.png  a few, and an orange starfish creeping over them.
#   SandDollars/SandDollarsC.png  a few, and a moon snail ploughing a furrow toward them.
#   python art_sanddollars.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'SandDollars')
S = 4
OL = (60, 48, 40, 255)
SD, SD2, SD3 = (226, 212, 186, 255), (196, 180, 152, 255), (246, 238, 220, 255)
PETAL = (170, 150, 120, 255)
STAR, STAR2, STAR3 = (234, 120, 52, 255), (196, 84, 36, 255), (250, 180, 110, 255)
SNAIL, SNAIL2, SNAIL3 = (220, 204, 180, 255), (170, 150, 124, 255), (110, 92, 76, 255)
FOOT = (236, 200, 186, 255)
FURROW = (190, 176, 146, 200)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def dollar(d, x, y, r, rot):
    d.ellipse(sc([(x - r, y - r * 0.85), (x + r, y + r * 0.85)]), fill=SD, outline=OL, width=int(1.6 * S))
    d.ellipse(sc([(x - r * 0.8, y - r * 0.7), (x - r * 0.1, y - r * 0.1)]), fill=SD3)
    for k in range(5):
        a = rot + k * 2 * math.pi / 5
        px, py = x + math.cos(a) * r * 0.42, y + math.sin(a) * r * 0.36
        d.ellipse(sc([(px - r * 0.13, py - r * 0.11), (px + r * 0.13, py + r * 0.11)]), fill=PETAL)
    d.ellipse(sc([(x - r * 0.1, y - r * 0.08), (x + r * 0.1, y + r * 0.08)]), fill=PETAL)


def edge(d, x, y, r):
    d.rectangle(sc([(x - r, y - 2.4), (x + r, y + 2.4)]), fill=SD2, outline=OL, width=int(1.4 * S))
    d.line(sc([(x - r - 2, y + 3), (x + r + 2, y + 3)]), fill=FURROW, width=int(2 * S))


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(1)
    edge(d, 86, 46, 9)
    for (x, y) in ((36, 62), (58, 54), (50, 82), (76, 74), (98, 90), (28, 94), (72, 100)):
        dollar(d, x + rnd.uniform(-2, 2), y + rnd.uniform(-2, 2), rnd.uniform(9, 12), rnd.uniform(0, 6.3))
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    for (x, y, r) in ((34, 80, 11), (84, 92, 10), (62, 52, 9)):
        dollar(d, x, y, r, x * 0.1)
    # the starfish
    cx, cy, R = 66, 76, 26
    pts = []
    for k in range(10):
        a = -math.pi / 2 + k * math.pi / 5 + 0.2
        rr = R if k % 2 == 0 else R * 0.38
        if k == 4: rr *= 0.9
        pts.append((cx + math.cos(a) * rr, cy + math.sin(a) * rr * 0.9))
    d.polygon(sc(pts), fill=STAR, outline=OL, width=int(2 * S))
    for k in range(5):
        a = -math.pi / 2 + k * 2 * math.pi / 5 + 0.2
        for t in (0.3, 0.5, 0.7):
            px, py = cx + math.cos(a) * R * t, cy + math.sin(a) * R * t * 0.9
            d.ellipse(sc([(px - 1.6, py - 1.6), (px + 1.6, py + 1.6)]), fill=STAR3)
        d.line(sc([(cx, cy), (cx + math.cos(a) * R * 0.8, cy + math.sin(a) * R * 0.72)]), fill=STAR2, width=int(1 * S))
    d.ellipse(sc([(cx - 3, cy - 3), (cx + 3, cy + 3)]), fill=STAR2)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # the furrow it ploughed
    d.line(sc([(10, 104), (30, 96), (48, 88)]), fill=FURROW, width=int(9 * S))
    for (x, y, r) in ((84, 58, 11), (100, 82, 9), (70, 40, 9)):
        dollar(d, x, y, r, x * 0.13)
    # the moon snail: a great pale foot spread out round a round shell
    d.ellipse(sc([(30, 70), (78, 102)]), fill=FOOT, outline=OL, width=int(1.8 * S))
    d.ellipse(sc([(38, 66), (70, 96)]), fill=SNAIL, outline=OL, width=int(2 * S))
    spiral = [(57 + math.cos(t) * (1.5 + t * 1.25), 81 + math.sin(t) * (1.5 + t * 1.25) * 0.95) for t in [k * 0.25 for k in range(46)]]
    d.line(sc(spiral), fill=SNAIL3, width=int(1.6 * S))
    d.ellipse(sc([(42, 69), (50, 75)]), fill=(250, 244, 232, 255))
    return im


save(a(), 'SandDollarsA')
save(b(), 'SandDollarsB')
save(c(), 'SandDollarsC')
print('ok')
