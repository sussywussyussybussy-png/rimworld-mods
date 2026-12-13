# Round 224 of the perfect cesspit: the tar flats' asphalt mounds, three ways (Graphic_Random). 128x128 each, 1x1.
#   AsphaltMound/AsphaltMoundA.png  a dome of set pitch, cracked across, a glossy blister swelling on top.
#   AsphaltMound/AsphaltMoundB.png  a low dome with the little skeleton of a bird half sunk in it, wings spread.
#   AsphaltMound/AsphaltMoundC.png  a dome burst open at the top, soft pitch shining in the crater, runs down the sides.
#   python art_asphaltmound.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = os.path.join(sys.argv[1], 'AsphaltMound')
S = 4
OL = (16, 14, 16, 255)
TAR, TAR2, TAR3 = (52, 48, 52, 255), (34, 32, 36, 255), (84, 80, 88, 255)
SHINE, SHINE2 = (150, 150, 164, 255), (210, 212, 224, 255)
DUST = (120, 108, 88, 255)
BONE, BONE2 = (226, 216, 190, 255), (176, 164, 136, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def blob(cx, cy, rx, ry, n, jit, seed):
    rnd = random.Random(seed)
    return [(cx + math.cos(2 * math.pi * i / n) * rx * (1 + rnd.uniform(-jit, jit)),
             cy + math.sin(2 * math.pi * i / n) * ry * (1 + rnd.uniform(-jit, jit))) for i in range(n)]


def dome(d, cx, cy, rx, ry, seed):
    d.polygon(sc(blob(cx, cy + ry * 0.35, rx * 1.12, ry * 0.75, 18, 0.06, seed)), fill=TAR2, outline=OL, width=int(2.2 * S))   # the foot
    d.polygon(sc(blob(cx, cy, rx, ry, 18, 0.05, seed + 1)), fill=TAR, outline=OL, width=int(2.2 * S))
    d.polygon(sc(blob(cx - rx * 0.25, cy - ry * 0.3, rx * 0.5, ry * 0.4, 12, 0.08, seed + 2)), fill=TAR3)
    d.arc(sc([(cx - rx * 0.7, cy - ry * 0.75), (cx + rx * 0.1, cy + ry * 0.1)]), 190, 250, fill=SHINE, width=int(2 * S))
    # dust caught on the lower slope
    rnd = random.Random(seed)
    for _ in range(10):
        a = rnd.uniform(0.2, 2.9)
        x, y = cx + math.cos(a) * rx * rnd.uniform(0.6, 0.95), cy + math.sin(a) * ry * rnd.uniform(0.6, 0.95)
        d.ellipse(sc([(x - 1.4, y - 1), (x + 1.4, y + 1)]), fill=DUST)


def crack(d, pts):
    d.line(sc(pts), fill=OL, width=int(2 * S))
    d.line(sc([(x + 0.8, y + 0.8) for x, y in pts]), fill=TAR3, width=int(0.8 * S))


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    dome(d, 64, 68, 40, 30, 3)
    crack(d, [(30, 70), (44, 64), (52, 72), (66, 66), (80, 74), (96, 68)])
    crack(d, [(52, 72), (50, 84), (56, 92)])
    crack(d, [(80, 74), (86, 86)])
    # the blister
    d.ellipse(sc([(52, 40), (78, 60)]), fill=TAR2, outline=OL, width=int(2 * S))
    d.ellipse(sc([(56, 43), (66, 50)]), fill=SHINE)
    d.ellipse(sc([(58, 44), (62, 47)]), fill=SHINE2)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    dome(d, 64, 70, 44, 26, 7)
    # a little bird, sunk to the breastbone: skull and beak, wings spread, the bones of the feathers fanned
    for sgn in (-1, 1):
        d.line(sc([(64, 70), (64 + sgn * 16, 62), (64 + sgn * 30, 66)]), fill=OL, width=int(3.4 * S))
        d.line(sc([(64, 70), (64 + sgn * 16, 62), (64 + sgn * 30, 66)]), fill=BONE, width=int(1.8 * S))
        for k in range(5):
            x0, y0 = 64 + sgn * (18 + k * 3), 63 + k * 0.8
            d.line(sc([(x0, y0), (x0 + sgn * (5 + k), y0 + 9 + k)]), fill=OL, width=int(2.4 * S))
            d.line(sc([(x0, y0), (x0 + sgn * (5 + k), y0 + 9 + k)]), fill=BONE2, width=int(1 * S))
    d.ellipse(sc([(57, 62), (71, 80)]), fill=BONE, outline=OL, width=int(1.6 * S))   # breastbone
    d.line(sc([(64, 64), (64, 78)]), fill=BONE2, width=int(1.2 * S))
    d.ellipse(sc([(59, 48), (69, 60)]), fill=BONE, outline=OL, width=int(1.6 * S))   # skull
    d.ellipse(sc([(62, 52.5), (64, 54.5)]), fill=BONE2)
    d.polygon(sc([(66, 50), (78, 46), (68, 55)]), fill=BONE2, outline=OL, width=int(1.2 * S))   # beak
    # the tar closing over the tail end
    d.polygon(sc(blob(64, 80, 12, 4, 10, 0.25, 11)), fill=TAR)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    dome(d, 64, 70, 40, 30, 13)
    # the burst crater and the soft pitch in it
    d.polygon(sc(blob(62, 62, 22, 11, 9, 0.35, 15)), fill=TAR3, outline=OL, width=int(2 * S))
    d.polygon(sc(blob(62, 63, 16, 7, 9, 0.3, 17)), fill=(14, 12, 14, 255))
    d.arc(sc([(52, 56), (72, 66)]), 200, 290, fill=SHINE2, width=int(1.6 * S))
    # pitch spilled over the lip and run a little way down, glossy
    for (x, L, w) in ((50, 9, 7), (62, 12, 8), (76, 8, 6)):
        d.polygon(sc([(x - w / 2, 68), (x + w / 2, 68), (x + w * 0.3, 68 + L), (x, 70 + L), (x - w * 0.35, 68 + L)]), fill=(20, 18, 20, 255), outline=OL, width=int(1.4 * S))
        d.line(sc([(x - w * 0.15, 70), (x - w * 0.15, 66 + L)]), fill=SHINE, width=int(0.8 * S))
    return im


save(a(), 'AsphaltMoundA')
save(b(), 'AsphaltMoundB')
save(c(), 'AsphaltMoundC')
print('ok')
