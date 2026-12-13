# Round 272 of the perfect cesspit: the whale fall's oil seeps, three ways (Graphic_Random). 1x1.
#   BoneOilSeep/BoneOilSeepA.png  a dark sheen of oil welled up in the silt, rainbow at its edge, a ring of white mat round it.
#   BoneOilSeep/BoneOilSeepB.png  a seep with a cluster of pale clams half buried at its edge and red worm plumes.
#   BoneOilSeep/BoneOilSeepC.png  a seep round a small bone sticking up out of the silt, a bead of oil rising off it.
#   python art_boneoilseep.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = os.path.join(sys.argv[1], 'BoneOilSeep')
S = 4
OL = (22, 20, 20, 255)
MAT, MAT2, MAT3 = (236, 232, 220, 255), (206, 198, 180, 255), (250, 248, 240, 255)
OIL, OIL2 = (104, 86, 54, 255), (138, 116, 72, 255)
RAIN = [(120, 90, 160, 200), (80, 140, 170, 200), (120, 170, 90, 200), (210, 170, 80, 200)]
CLAM, CLAM2 = (226, 214, 196, 255), (180, 166, 146, 255)
WORM, WORM2 = (200, 60, 60, 255), (240, 120, 110, 255)
BONE, BONE2 = (232, 224, 202, 255), (190, 180, 156, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def blob(cx, cy, rx, ry, rnd, n=14, jit=0.18):
    pts = []
    for k in range(n):
        a = k / n * math.tau
        f = 1 + rnd.uniform(-jit, jit)
        pts.append((cx + math.cos(a) * rx * f, cy + math.sin(a) * ry * f))
    return pts


def seep(im, rnd, cx, cy, rx, ry):
    d = ImageDraw.Draw(im)
    # the white mat, lumpy, round the sheen
    d.polygon(sc(blob(cx, cy, rx + 12, ry + 9, rnd, 18, 0.14)), fill=MAT2, outline=OL, width=int(1.8 * S))
    d.polygon(sc(blob(cx, cy - 1, rx + 9, ry + 6, rnd, 18, 0.12)), fill=MAT)
    for k in range(10):
        a = rnd.uniform(0, math.tau)
        x, y = cx + math.cos(a) * (rx + 6), cy + math.sin(a) * (ry + 4)
        d.ellipse(sc([(x - 2, y - 1.4), (x + 2, y + 1.4)]), fill=MAT3)
    # the sheen: rainbow edge, then dark oil
    sheen = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(sheen)
    for i, col in enumerate(RAIN):
        g.polygon(sc(blob(cx + i * 0.6, cy, rx + 3 - i * 0.6, ry + 2 - i * 0.4, random.Random(i), 14, 0.08)), fill=col)
    im.alpha_composite(sheen.filter(ImageFilter.GaussianBlur(1.2 * S)))
    d = ImageDraw.Draw(im)
    d.polygon(sc(blob(cx, cy, rx, ry, rnd, 14, 0.1)), fill=OIL, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(cx - rx * 0.5, cy - ry * 0.55), (cx + rx * 0.1, cy - ry * 0.2)]), fill=OIL2)
    # swirls of colour on the sheen
    sw = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(sw)
    for i, col in enumerate(RAIN):
        r0 = 0.3 + i * 0.14
        box = sc([(cx - rx * r0 - 3, cy - ry * r0 - 1), (cx + rx * r0 + 2, cy + ry * r0 + 2)])
        g.arc(box, 200 + i * 25, 340 + i * 30, fill=(col[0], col[1], col[2], 230), width=int(1.8 * S))
    im.alpha_composite(sw.filter(ImageFilter.GaussianBlur(0.6 * S)))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(cx - rx * 0.4, cy - ry * 0.5), (cx - rx * 0.2, cy - ry * 0.35)]), fill=(230, 226, 240, 255))
    return d


def clam(d, x, y, r=5):
    d.ellipse(sc([(x - r, y - r * 0.6), (x + r, y + r * 0.6)]), fill=CLAM, outline=OL, width=int(1.2 * S))
    d.line(sc([(x - r + 1, y), (x + r - 1, y)]), fill=CLAM2, width=S)


def plume(d, x, y, h=12):
    d.line(sc([(x, y), (x, y - h)]), fill=OL, width=int(3.4 * S))
    d.line(sc([(x, y), (x, y - h)]), fill=(236, 226, 210, 255), width=int(1.8 * S))
    for k in range(-2, 3):
        d.line(sc([(x, y - h), (x + k * 2.2, y - h - 5 + abs(k))]), fill=WORM, width=int(1.6 * S))
    d.ellipse(sc([(x - 1.6, y - h - 1.6), (x + 1.6, y - h + 1.6)]), fill=WORM2)


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    rnd = random.Random(4)
    d = seep(im, rnd, 64, 70, 26, 16)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    rnd = random.Random(8)
    d = seep(im, rnd, 58, 72, 22, 14)
    for x, y in ((86, 80), (94, 72), (92, 88), (80, 90)):
        clam(d, x, y)
    for x, y, h in ((30, 64, 12), (36, 58, 15), (26, 74, 10), (84, 60, 11)):
        plume(d, x, y, h)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    rnd = random.Random(12)
    d = seep(im, rnd, 64, 74, 24, 15)
    # a small bone standing up out of the middle of it
    d.polygon(sc([(58, 76), (70, 76), (68, 46), (60, 46)]), fill=BONE, outline=OL, width=int(1.8 * S))
    d.ellipse(sc([(54, 38), (66, 50)]), fill=BONE, outline=OL, width=int(1.6 * S))
    d.ellipse(sc([(62, 38), (74, 50)]), fill=BONE, outline=OL, width=int(1.6 * S))
    d.line(sc([(66, 52), (66, 72)]), fill=BONE2, width=int(1.6 * S))
    # a bead of oil rising off it
    for k, (x, y, r) in enumerate(((76, 34, 3), (80, 24, 2.4), (78, 15, 1.8))):
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=OIL2, outline=OL, width=S)
        d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x - r * 0.1, y - r * 0.2)]), fill=(170, 160, 180, 255))
    return im


save(a(), 'BoneOilSeepA')
save(b(), 'BoneOilSeepB')
save(c(), 'BoneOilSeepC')
print('ok')
