# Round 292 of the perfect cesspit: the dens of the scavengers that come to feed on what the tar catches, three ways
# (Graphic_Random). 1x1.
#   ScavengerDen/ScavengerDenA.png  a dark hole dug under a low mound, its spoil fanned out, gnawed bones strewn round.
#   ScavengerDen/ScavengerDenB.png  a den mouth with a tarred haunch dragged to it, pawprints in the spoil going in.
#   ScavengerDen/ScavengerDenC.png  a den with a broken tusk dragged out of the tar laid at its door, a scrap of hide.
#   python art_scavengerden.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'ScavengerDen')
S = 4
OL = (22, 18, 16, 255)
MOUND, MOUND2, MOUND3 = (150, 128, 100, 255), (118, 98, 74, 255), (176, 156, 126, 255)
HOLE, HOLE2 = (30, 24, 22, 255), (56, 46, 40, 255)
SPOIL = (134, 114, 88, 255)
BONE, BONE2 = (232, 222, 196, 255), (190, 178, 150, 255)
TAR = (28, 26, 30, 255)
IVORY, IVORY2 = (238, 226, 190, 255), (200, 184, 140, 255)
HIDE, HIDE2 = (140, 98, 64, 255), (104, 70, 44, 255)
PRINT = (70, 56, 44, 160)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def blob(rnd, x, y, rx, ry, n=26, j=0.08):
    return [(x + math.cos(k / n * 2 * math.pi) * rx * (1 + rnd.uniform(-j, j)), y + math.sin(k / n * 2 * math.pi) * ry * (1 + rnd.uniform(-j, j))) for k in range(n)]


def den(d, rnd, x, y):
    # the mound, the spoil fanned out below the mouth, the mouth itself
    d.polygon(sc(blob(rnd, x, y - 6, 40, 26)), fill=MOUND, outline=OL, width=int(1.8 * S))
    d.polygon(sc(blob(rnd, x - 8, y - 14, 22, 12)), fill=MOUND3)
    d.polygon(sc(blob(rnd, x, y + 18, 30, 14)), fill=SPOIL, outline=OL, width=int(1.4 * S))
    for k in range(10):
        px, py = x + rnd.uniform(-24, 24), y + rnd.uniform(12, 28)
        r = rnd.uniform(1.2, 2.4)
        d.ellipse(sc([(px - r, py - r), (px + r, py + r)]), fill=MOUND2)
    d.ellipse(sc([(x - 15, y - 8), (x + 15, y + 10)]), fill=HOLE2, outline=OL, width=int(1.8 * S))
    d.ellipse(sc([(x - 11, y - 4), (x + 11, y + 10)]), fill=HOLE)


def bone(d, x, y, a, l=12):
    ca, sa = math.cos(a), math.sin(a)
    x0, y0, x1, y1 = x - ca * l / 2, y - sa * l / 2, x + ca * l / 2, y + sa * l / 2
    d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int(4.6 * S))
    d.line(sc([(x0, y0), (x1, y1)]), fill=BONE, width=int(2.8 * S))
    for (bx, by) in ((x0, y0), (x1, y1)):
        for s in (-1, 1):
            d.ellipse(sc([(bx - sa * s * 1.8 - 2.2, by + ca * s * 1.8 - 2.2), (bx - sa * s * 1.8 + 2.2, by + ca * s * 1.8 + 2.2)]), fill=BONE, outline=OL, width=int(1 * S))


def paw(d, x, y):
    d.ellipse(sc([(x - 2.4, y - 1.6), (x + 2.4, y + 2.4)]), fill=PRINT)
    for (dx, dy) in ((-2.6, -3), (-0.9, -4.2), (0.9, -4.2), (2.6, -3)):
        d.ellipse(sc([(x + dx - 0.9, y + dy - 0.9), (x + dx + 0.9, y + dy + 0.9)]), fill=PRINT)


def a():
    im, d = new()
    rnd = random.Random(1)
    den(d, rnd, 62, 54)
    for (x, y, an) in ((24, 96, 0.4), (98, 100, -0.6), (40, 112, 1.3), (106, 80, 2.0), (78, 110, 0.1)):
        bone(d, x, y, an)
    d.ellipse(sc([(14, 70), (28, 82)]), fill=BONE2, outline=OL, width=int(1.2 * S))   # a gnawed knuckle
    return im


def b():
    im, d = new()
    rnd = random.Random(2)
    den(d, rnd, 64, 50)
    # a haunch, black with tar, dragged to the mouth
    bone(d, 92, 100, 0.35, 18)
    d.ellipse(sc([(44, 84), (86, 110)]), fill=TAR, outline=OL, width=int(1.6 * S))
    d.arc(sc([(52, 88), (74, 100)]), 200, 320, fill=(110, 114, 130, 255), width=int(1.2 * S))
    for (x, y) in ((30, 106), (36, 96), (26, 86), (100, 74), (106, 64)):
        paw(d, x, y)
    return im


def c():
    im, d = new()
    rnd = random.Random(3)
    den(d, rnd, 60, 48)
    # a broken tusk dragged out of the tar, black at its root
    pts = [(14, 98), (40, 88), (66, 86), (88, 92), (104, 102)]
    d.line(sc(pts), fill=OL, width=int(11 * S), joint='curve')
    d.line(sc(pts), fill=IVORY, width=int(8 * S), joint='curve')
    d.line(sc([(x, y - 2) for x, y in pts[1:4]]), fill=(250, 244, 220, 255), width=int(2 * S), joint='curve')
    d.line(sc(pts[:2]), fill=TAR, width=int(8 * S))
    d.polygon(sc([(100, 96), (110, 100), (106, 108)]), fill=IVORY2, outline=OL, width=int(1.2 * S))
    # a scrap of hide
    d.polygon(sc([(84, 108), (104, 112), (98, 122), (82, 118)]), fill=HIDE, outline=OL, width=int(1.4 * S))
    d.line(sc([(86, 112), (98, 116)]), fill=HIDE2, width=int(1 * S))
    return im


save(a(), 'ScavengerDenA')
save(b(), 'ScavengerDenB')
save(c(), 'ScavengerDenC')
print('ok')
