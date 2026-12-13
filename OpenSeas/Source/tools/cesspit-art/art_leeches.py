# Round 231 of the perfect cesspit: leeches on the beating heart's veins. 128x128, 1x1.
#   LeechCluster/LeechClusterA.png, B.png  a knot of fat glossy leeches on a smear of red, some stretched out,
#                                           some drawn up round, two ways (Graphic_Random).
#   LeechJar.png   an apothecary's jar of them, muslin tied over its mouth, a paper label, leeches up the inside of the
#                  glass, and the wooden tongs laid by it.
#   python art_leeches.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (26, 18, 18, 255)
SMEAR = (150, 40, 44, 150)
L1, L2, L3, LS = (74, 62, 40, 255), (52, 44, 30, 255), (118, 104, 64, 255), (196, 186, 140, 255)
STRIPE = (150, 96, 50, 255)
GLASS, GLASS2 = (190, 220, 210, 120), (240, 250, 246, 200)
WATER = (150, 120, 110, 150)
MUSLIN, MUSLIN2 = (232, 224, 204, 255), (196, 186, 162, 255)
STRING = (150, 110, 70, 255)
LABEL, INK = (244, 236, 210, 255), (80, 60, 60, 255)
WOOD, WOOD2 = (170, 126, 80, 255), (120, 86, 52, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, path):
    full = os.path.join(D, path + '.png')
    os.makedirs(os.path.dirname(full), exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(full)


def leech(d, x, y, ang, length, fat):
    # a leech as a tapered sausage: a chain of circles from the small sucker end to the fat tail, a stripe down it
    pts = []
    for i in range(9):
        t = i / 8
        bend = math.sin(t * math.pi) * length * 0.12
        px = x + math.cos(ang) * (t - 0.5) * length - math.sin(ang) * bend
        py = y + math.sin(ang) * (t - 0.5) * length + math.cos(ang) * bend
        r = fat * (0.45 + 0.55 * math.sin(min(1, t * 1.15) * math.pi * 0.9 + 0.2))
        pts.append((px, py, r))
    for (px, py, r) in pts:
        d.ellipse(sc([(px - r - 1, py - r - 1), (px + r + 1, py + r + 1)]), fill=OL)
    for (px, py, r) in pts:
        d.ellipse(sc([(px - r, py - r), (px + r, py + r)]), fill=L1)
    for (px, py, r) in pts[1:-1]:
        d.ellipse(sc([(px - r * 0.35, py - r * 0.35), (px + r * 0.35, py + r * 0.35)]), fill=STRIPE)
    for (px, py, r) in pts[2:7]:
        d.ellipse(sc([(px - r * 0.7, py - r * 0.75), (px - r * 0.25, py - r * 0.35)]), fill=LS)


def coiled(d, x, y, r):
    d.ellipse(sc([(x - r - 1, y - r * 0.8 - 1), (x + r + 1, y + r * 0.8 + 1)]), fill=OL)
    d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=L1)
    d.arc(sc([(x - r * 0.6, y - r * 0.5), (x + r * 0.6, y + r * 0.5)]), 0, 300, fill=L2, width=int(1.8 * S))
    d.ellipse(sc([(x - r * 0.6, y - r * 0.6), (x - r * 0.1, y - r * 0.2)]), fill=LS)


def cluster(seed):
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sm = Image.new('RGBA', im.size, (0, 0, 0, 0))
    rnd = random.Random(seed)
    sd = ImageDraw.Draw(sm)
    for _ in range(5):
        x, y = 64 + rnd.uniform(-22, 22), 70 + rnd.uniform(-14, 14)
        sd.ellipse(sc([(x - 18, y - 11), (x + 18, y + 11)]), fill=SMEAR)
    im.alpha_composite(sm.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    for k in range(rnd.randint(2, 3)):
        coiled(d, 64 + rnd.uniform(-34, 34), 68 + rnd.uniform(-24, 24), rnd.uniform(8, 10))
    for k in range(rnd.randint(4, 6)):
        leech(d, 64 + rnd.uniform(-30, 30), 66 + rnd.uniform(-22, 22), rnd.uniform(0, math.pi * 2), rnd.uniform(30, 42), rnd.uniform(5, 6.5))
    return im


def jar():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # the tongs, laid by it
    d.line(sc([(84, 110), (118, 84)]), fill=OL, width=int(4.4 * S))
    d.line(sc([(84, 110), (118, 84)]), fill=WOOD, width=int(2.4 * S))
    d.line(sc([(88, 112), (120, 90)]), fill=OL, width=int(4.4 * S))
    d.line(sc([(88, 112), (120, 90)]), fill=WOOD2, width=int(2.4 * S))
    # the jar: water in it, the leeches up the glass
    body = [(34, 40), (90, 40), (96, 52), (96, 102), (88, 110), (36, 110), (28, 102), (28, 52)]
    d.polygon(sc(body), fill=GLASS, outline=OL, width=int(2.2 * S))
    d.polygon(sc([(30, 60), (94, 60), (94, 102), (88, 108), (36, 108), (30, 102)]), fill=WATER)
    for (x, y, a, L) in ((44, 76, 1.2, 24), (62, 70, 1.7, 26), (80, 82, 2.0, 22), (52, 96, 0.2, 22), (74, 98, 2.9, 20)):
        leech(d, x, y, a, L, 3.6)
    d.line(sc([(36, 48), (36, 98)]), fill=GLASS2, width=int(2.4 * S))
    # the neck and the muslin tied over it
    d.rectangle(sc([(38, 28), (86, 42)]), fill=GLASS, outline=OL, width=int(2 * S))
    d.polygon(sc([(32, 22), (92, 22), (96, 34), (86, 38), (38, 38), (28, 34)]), fill=MUSLIN, outline=OL, width=int(1.8 * S))
    for x in (44, 58, 72):
        d.line(sc([(x, 26), (x + 4, 36)]), fill=MUSLIN2, width=int(1.2 * S))
    d.line(sc([(30, 36), (94, 36)]), fill=STRING, width=int(2.2 * S))
    # the label
    d.rectangle(sc([(42, 74), (82, 90)]), fill=LABEL, outline=OL, width=int(1.4 * S))
    for y in (79, 84):
        d.line(sc([(46, y), (78 - (y - 79) * 2, y)]), fill=INK, width=int(1.2 * S))
    return im


save(cluster(1), 'LeechCluster/LeechClusterA')
save(cluster(7), 'LeechCluster/LeechClusterB')
save(jar(), 'LeechJar')
print('ok')
