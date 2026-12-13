# Round 223 of the perfect cesspit: the aurora shelf's floes. 128x128 each.
#   SealHole.png        1x1: a breathing hole in a floe, a rim of broken ice round it, a speckled grey seal's head up
#                       out of the black water with its whiskers, ripples round it.
#   WatchersSledge.png  2x1: the light-watchers' sledge, runners curled up at the front, furs lashed on the slatted bed,
#                       two corked jars of the glow tied on behind, the hauling rope trailing.
#   python art_aurorafloes.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (24, 30, 36, 255)
ICE, ICE2, ICE3 = (214, 236, 244, 255), (170, 206, 222, 255), (246, 252, 255, 255)
HOLE, HOLE2 = (16, 26, 34, 255), (40, 62, 76, 255)
SEAL, SEAL2, SEAL3 = (124, 124, 128, 255), (90, 90, 96, 255), (164, 164, 168, 255)
WOOD, WOOD2, WOOD3 = (156, 112, 70, 255), (118, 82, 50, 255), (188, 150, 104, 255)
FUR, FUR2, FUR3 = (196, 180, 150, 255), (150, 128, 100, 255), (96, 80, 64, 255)
ROPE, ROPE2 = (206, 186, 136, 255), (150, 130, 92, 255)
JAR, JAR2, CORK = (110, 230, 170, 255), (210, 255, 230, 255), (150, 104, 66, 255)
GLASS = (190, 220, 210, 160)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def blob(cx, cy, rx, ry, n, jit, seed):
    rnd = random.Random(seed)
    return [(cx + math.cos(2 * math.pi * i / n) * rx * (1 + rnd.uniform(-jit, jit)),
             cy + math.sin(2 * math.pi * i / n) * ry * (1 + rnd.uniform(-jit, jit))) for i in range(n)]


def seal_hole():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # broken ice heaped round the hole
    rnd = random.Random(5)
    for k in range(14):
        a = 2 * math.pi * k / 14 + rnd.uniform(-0.15, 0.15)
        x, y = 64 + math.cos(a) * 34, 72 + math.sin(a) * 26
        d.polygon(sc(blob(x, y, rnd.uniform(7, 11), rnd.uniform(5, 8), 6, 0.3, k)), fill=rnd.choice((ICE, ICE, ICE2)), outline=OL, width=int(1.6 * S))
    # the water
    d.polygon(sc(blob(64, 72, 28, 21, 16, 0.07, 2)), fill=HOLE, outline=OL, width=int(2 * S))
    for (r, y) in ((24, 74), (18, 76)):
        d.arc(sc([(64 - r, y - r * 0.6), (64 + r, y + r * 0.6)]), 20, 160, fill=HOLE2, width=int(1.4 * S))
    # the seal's head, up out of it and looking at you
    d.ellipse(sc([(46, 44), (82, 82)]), fill=SEAL, outline=OL, width=int(2.2 * S))
    d.ellipse(sc([(54, 62), (74, 80)]), fill=SEAL3, outline=OL, width=int(1.6 * S))   # muzzle
    rnd = random.Random(9)
    for _ in range(14):
        x, y = rnd.uniform(50, 78), rnd.uniform(46, 62)
        d.ellipse(sc([(x - 1.4, y - 1), (x + 1.4, y + 1)]), fill=SEAL2)
    for x in (56, 72):
        d.ellipse(sc([(x - 4.5, 54), (x + 4.5, 63)]), fill=OL)
        d.ellipse(sc([(x - 2.6, 55.5), (x - 0.4, 58)]), fill=(230, 236, 240, 255))
    d.ellipse(sc([(61, 64), (67, 68)]), fill=OL)                                       # nose
    for sgn in (-1, 1):
        for k in range(3):
            d.line(sc([(64 + sgn * 6, 70 + k * 2), (64 + sgn * 20, 66 + k * 4)]), fill=(232, 232, 236, 255), width=int(0.9 * S))
    # the water round its neck
    d.arc(sc([(40, 70), (88, 90)]), 10, 170, fill=(150, 190, 206, 255), width=int(1.6 * S))
    return im


def sledge():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # the hauling rope trailing off the front (left)
    d.line(sc([(26, 60), (16, 57), (8, 62), (8, 71), (16, 76), (24, 74)]), fill=OL, width=int(3.4 * S))
    d.line(sc([(26, 60), (16, 57), (8, 62), (8, 71), (16, 76), (24, 74)]), fill=ROPE, width=int(1.8 * S))
    # runners, curled up at the front
    for y in (46, 80):
        d.line(sc([(30, y), (120, y)]), fill=OL, width=int(5 * S))
        d.line(sc([(30, y), (120, y)]), fill=WOOD2, width=int(3 * S))
        d.arc(sc([(18, y - 12), (38, y + 2)]), 90, 230, fill=OL, width=int(5 * S))
        d.arc(sc([(18, y - 12), (38, y + 2)]), 90, 230, fill=WOOD2, width=int(3 * S))
    # the slatted bed
    for x in range(34, 122, 10):
        d.rectangle(sc([(x, 44), (x + 7, 82)]), fill=WOOD, outline=OL, width=int(1.4 * S))
        d.line(sc([(x + 2, 46), (x + 2, 80)]), fill=WOOD3, width=int(1 * S))
    d.line(sc([(26, 60), (34, 60)]), fill=OL, width=int(3 * S))
    # the furs, heaped and lashed
    d.polygon(sc(blob(64, 63, 26, 16, 14, 0.12, 4)), fill=FUR, outline=OL, width=int(2 * S))
    d.polygon(sc(blob(60, 61, 16, 9, 12, 0.15, 6)), fill=FUR3)
    d.polygon(sc(blob(70, 66, 18, 9, 12, 0.18, 8)), fill=FUR2, outline=OL, width=int(1.4 * S))
    for x in (52, 76):
        d.line(sc([(x, 44), (x + 2, 82)]), fill=OL, width=int(3 * S))
        d.line(sc([(x, 44), (x + 2, 82)]), fill=ROPE, width=int(1.6 * S))
    # two jars of the glow tied on behind
    glow = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(glow).ellipse(sc([(90, 46), (120, 82)]), fill=(110, 240, 170, 110))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    for (x, y, h) in ((100, 60, 18), (112, 66, 14)):
        d.rounded_rectangle(sc([(x - 6, y - h / 2), (x + 6, y + h / 2)]), 3 * S, fill=GLASS, outline=OL, width=int(1.6 * S))
        d.rounded_rectangle(sc([(x - 4, y - h / 2 + 5), (x + 4, y + h / 2 - 2)]), 2 * S, fill=JAR)
        d.ellipse(sc([(x - 2, y - 1), (x + 1, y + 3)]), fill=JAR2)
        d.rectangle(sc([(x - 3.5, y - h / 2 - 4), (x + 3.5, y - h / 2 + 1)]), fill=CORK, outline=OL, width=int(1.2 * S))
    return im


save(seal_hole(), 'SealHole')
save(sledge(), 'WatchersSledge')
print('ok')
