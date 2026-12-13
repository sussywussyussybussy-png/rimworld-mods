# Round 282 of the perfect cesspit: goose barnacles grown on the bottoms of the floating ships, seen from beneath,
# three ways (Graphic_Random). 1x1.
#   GooseBarnacles/GooseBarnaclesA.png  a thick clump hanging off a patch of tarred planking, white shells on dark stalks.
#   GooseBarnacles/GooseBarnaclesB.png  a clump on a green copper sheathing plate, its nail heads, acorn barnacles round.
#   GooseBarnacles/GooseBarnaclesC.png  two clumps on a plank seam, a long tress of weed trailing between them.
#   python art_goosebarnacles.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'GooseBarnacles')
S = 4
OL = (22, 22, 28, 255)
PLANK, PLANK2, TAR = (122, 92, 64, 255), (96, 70, 48, 255), (44, 38, 36, 255)
COPPER, COPPER2, NAIL = (92, 160, 130, 255), (66, 124, 100, 255), (60, 88, 76, 255)
STALK, STALK2 = (70, 50, 48, 255), (110, 78, 70, 255)
SHELL, SHELL2, SHELL3 = (236, 236, 228, 255), (180, 186, 194, 255), (90, 110, 140, 255)
ACORN, ACORN2 = (214, 206, 190, 255), (150, 140, 124, 255)
WEED, WEED2 = (96, 130, 64, 255), (66, 96, 44, 255)
SHADOW = (10, 10, 16, 70)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def goose(d, x, y, a, l):
    # one goose barnacle: a dark stalk out from the root, the white shell plates at its end
    ex, ey = x + math.cos(a) * l, y + math.sin(a) * l
    d.line(sc([(x, y), (ex, ey)]), fill=OL, width=int(4.6 * S))
    d.line(sc([(x, y), (ex, ey)]), fill=STALK, width=int(3 * S))
    d.line(sc([(x, y), ((x + ex) / 2, (y + ey) / 2)]), fill=STALK2, width=int(1 * S))
    ca, sa = math.cos(a), math.sin(a)
    px, py = -sa, ca
    # the shell: a pointed almond of white plates, the dark slit down its middle
    pts = [(ex + ca * t * 15 + px * 6.5 * math.sin(math.pi * t) ** 0.7, ey + sa * t * 15 + py * 6.5 * math.sin(math.pi * t) ** 0.7) for t in [k / 10 for k in range(11)]]
    pts += [(ex + ca * t * 15 - px * 6.5 * math.sin(math.pi * t) ** 0.7, ey + sa * t * 15 - py * 6.5 * math.sin(math.pi * t) ** 0.7) for t in [k / 10 for k in range(10, -1, -1)]]
    d.polygon(sc(pts), fill=SHELL, outline=OL, width=int(1.4 * S))
    d.line(sc([(ex + ca * 2 + px * 1.6, ey + sa * 2 + py * 1.6), (ex + ca * 13, ey + sa * 13)]), fill=SHELL3, width=int(1.2 * S))
    d.line(sc([(ex + ca * 4 - px * 3, ey + sa * 4 - py * 3), (ex + ca * 10 - px * 2.6, ey + sa * 10 - py * 2.6)]), fill=SHELL2, width=int(1 * S))
    d.line(sc([(ex + px * 3.6 + ca * 7, ey + py * 3.6 + sa * 7), (ex + px * 5, ey + py * 5 + 0)]), fill=SHELL2, width=int(1 * S))


def clump(d, rnd, x, y, n, lmin, lmax):
    d.ellipse(sc([(x - lmax - 8, y - lmax * 0.4), (x + lmax + 14, y + lmax + 14)]), fill=(10, 10, 16, 40))
    arms = sorted([rnd.uniform(0, 2 * math.pi) for _ in range(n)], key=lambda a: math.sin(a))
    for a in arms:
        goose(d, x + rnd.uniform(-3, 3), y + rnd.uniform(-3, 3), a, rnd.uniform(lmin, lmax))
    d.ellipse(sc([(x - 5, y - 5), (x + 5, y + 5)]), fill=STALK, outline=OL, width=int(1.2 * S))


def planks(d, box, n):
    x0, y0, x1, y1 = box
    d.rounded_rectangle(sc([(x0, y0), (x1, y1)]), 5 * S, fill=PLANK, outline=OL, width=int(1.8 * S))
    h = (y1 - y0) / n
    for k in range(1, n):
        d.line(sc([(x0 + 2, y0 + k * h), (x1 - 2, y0 + k * h)]), fill=TAR, width=int(1.8 * S))
    for k in range(n):
        d.line(sc([(x0 + 6, y0 + k * h + h * 0.5), (x1 - 10, y0 + k * h + h * 0.4)]), fill=PLANK2, width=int(0.8 * S))


def acorn(d, x, y, r):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=ACORN, outline=OL, width=int(1 * S))
    d.ellipse(sc([(x - r * 0.4, y - r * 0.4), (x + r * 0.4, y + r * 0.4)]), fill=ACORN2)


def a():
    im, d = new()
    planks(d, (16, 22, 112, 70), 3)
    clump(d, random.Random(3), 62, 60, 11, 8, 16)
    return im


def b():
    im, d = new()
    d.rectangle(sc([(20, 20), (100, 66)]), fill=COPPER, outline=OL, width=int(1.8 * S))
    d.line(sc([(22, 44), (98, 44)]), fill=COPPER2, width=int(1.4 * S))
    for x in range(26, 100, 10):
        for y in (24, 62):
            d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=NAIL)
    rnd = random.Random(6)
    for k in range(9):
        acorn(d, rnd.uniform(28, 96), rnd.uniform(28, 60), rnd.uniform(2.6, 4.2))
    clump(d, random.Random(7), 60, 60, 9, 7, 14)
    return im


def c():
    im, d = new()
    planks(d, (14, 30, 114, 58), 2)
    # a tress of weed trailing down between them
    for k, (col, w) in enumerate(((WEED2, 7), (WEED, 4))):
        pts = [(60 + math.sin(t * 0.18) * 6, 44 + t * 1.3) for t in range(0, 58, 3)]
        d.line(sc(pts), fill=OL, width=int((w + 2.6) * S)) if k == 0 else None
        d.line(sc(pts), fill=col, width=int(w * S))
    clump(d, random.Random(11), 36, 54, 7, 6, 12)
    clump(d, random.Random(12), 90, 52, 8, 6, 12)
    return im


save(a(), 'GooseBarnaclesA')
save(b(), 'GooseBarnaclesB')
save(c(), 'GooseBarnaclesC')
print('ok')
