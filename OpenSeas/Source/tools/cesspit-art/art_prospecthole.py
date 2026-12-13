# Round 264 of the perfect cesspit: the starfall prospectors' test holes, three ways (Graphic_Random). 1x1.
#   ProspectHole/ProspectHoleA.png  a square hole dug down through the silver dust into the black, its spoil heaped by it.
#   ProspectHole/ProspectHoleB.png  a hole with a sieve leaned on its spoil and a lump of star-iron found and set on top.
#   ProspectHole/ProspectHoleC.png  a hole half dug, the spade still standing in the spoil, a numbered peg at its corner.
#   python art_prospecthole.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'ProspectHole')
S = 4
OL = (16, 16, 22, 255)
DUST, DUST2, DUST3 = (196, 200, 210, 255), (150, 156, 170, 255), (232, 236, 244, 255)
BLACK, BLACK2 = (36, 36, 46, 255), (60, 60, 74, 255)
WOOD, WOOD2 = (150, 108, 64, 255), (110, 76, 44, 255)
IRON = (96, 96, 108, 255)
STAR, STAR2 = (80, 78, 86, 255), (240, 200, 90, 255)
SHADOW = (8, 8, 12, 80)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def hole(d, x, y, w, depth=1.0):
    # a square-cut hole seen a little from above: the far wall, the floor at the bottom, a lip of dust
    d.polygon(sc([(x - w, y - w * 0.55), (x + w, y - w * 0.55), (x + w * 0.95, y + w * 0.55), (x - w * 0.95, y + w * 0.55)]), fill=DUST2, outline=OL, width=int(1.8 * S))
    d.polygon(sc([(x - w + 2, y - w * 0.55 + 2), (x + w - 2, y - w * 0.55 + 2), (x + w * 0.8, y - w * 0.55 + 2 + w * 0.5 * depth), (x - w * 0.8, y - w * 0.55 + 2 + w * 0.5 * depth)]), fill=BLACK2)
    d.polygon(sc([(x - w * 0.8, y - w * 0.55 + 2 + w * 0.5 * depth), (x + w * 0.8, y - w * 0.55 + 2 + w * 0.5 * depth), (x + w * 0.9, y + w * 0.55 - 2), (x - w * 0.9, y + w * 0.55 - 2)]), fill=BLACK)
    # the silver layer showing in the cut of the far wall
    d.line(sc([(x - w + 2, y - w * 0.55 + 4), (x + w - 2, y - w * 0.55 + 4)]), fill=DUST3, width=int(1.4 * S))


def spoil(d, rnd, x, y, w):
    d.ellipse(sc([(x - w - 3, y - 2), (x + w + 3, y + w * 0.6 + 2)]), fill=SHADOW)
    d.pieslice(sc([(x - w, y - w * 0.7), (x + w, y + w * 0.7)]), 180, 360, fill=BLACK2, outline=OL, width=int(1.6 * S))
    d.line(sc([(x - w + 1, y), (x + w - 1, y)]), fill=OL, width=int(1.6 * S))
    for k in range(7):
        px, py = x + rnd.uniform(-w * 0.7, w * 0.7), y - rnd.uniform(1, w * 0.5)
        d.ellipse(sc([(px - 1.2, py - 1), (px + 1.2, py + 1)]), fill=DUST)


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(3)
    spoil(d, rnd, 88, 62, 22)
    hole(d, 54, 78, 26)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(5)
    spoil(d, rnd, 84, 64, 24)
    # the sieve leaned on the spoil
    d.ellipse(sc([(78, 40), (110, 62)]), fill=WOOD, outline=OL, width=int(1.8 * S))
    d.ellipse(sc([(82, 43), (106, 59)]), fill=(70, 70, 80, 255))
    for k in range(5):
        d.line(sc([(84 + k * 5, 44), (84 + k * 5, 58)]), fill=IRON, width=S)
        d.line(sc([(82, 46 + k * 3), (106, 46 + k * 3)]), fill=IRON, width=S)
    hole(d, 48, 82, 24)
    # the lump of star-iron, split, gold inside, set on the spoil
    d.polygon(sc([(64, 52), (74, 46), (80, 52), (76, 60), (66, 60)]), fill=STAR, outline=OL, width=int(1.6 * S))
    d.polygon(sc([(70, 52), (76, 51), (74, 57), (69, 57)]), fill=STAR2)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(9)
    spoil(d, rnd, 88, 70, 16)
    hole(d, 52, 80, 24, 0.5)
    # the spade stood in the spoil
    d.line(sc([(92, 30), (90, 62)]), fill=OL, width=int(4.4 * S))
    d.line(sc([(92, 30), (90, 62)]), fill=WOOD, width=int(2.4 * S))
    d.line(sc([(86, 30), (98, 30)]), fill=OL, width=int(4 * S))
    d.line(sc([(87, 30), (97, 30)]), fill=WOOD2, width=int(2 * S))
    d.polygon(sc([(84, 58), (96, 58), (95, 70), (85, 70)]), fill=IRON, outline=OL, width=int(1.6 * S))
    # a numbered peg at the corner
    d.line(sc([(24, 56), (24, 74)]), fill=OL, width=int(3.6 * S))
    d.line(sc([(24, 56), (24, 74)]), fill=WOOD, width=int(1.8 * S))
    d.rectangle(sc([(18, 50), (30, 58)]), fill=(240, 236, 222, 255), outline=OL, width=int(1.2 * S))
    d.line(sc([(21, 54), (27, 54)]), fill=OL, width=S)
    return im


save(a(), 'ProspectHoleA')
save(b(), 'ProspectHoleB')
save(c(), 'ProspectHoleC')
print('ok')
