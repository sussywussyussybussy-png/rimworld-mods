# Round 232 of the perfect cesspit: tektites in the starfall's dust, three ways (Graphic_Random). 128x128, 1x1.
#   Tektites/TektitesA.png  a spray of black-green glass drops thrown out in a line, each with a little splash of silver.
#   Tektites/TektitesB.png  three big ones together: two teardrops and a dumbbell.
#   Tektites/TektitesC.png  a scatter of small beads and one cracked open, green-gold glass inside.
#   python art_tektites.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'Tektites')
S = 4
OL = (10, 12, 14, 255)
G1, G2, G3 = (34, 52, 44, 255), (60, 92, 74, 255), (150, 210, 170, 255)
GOLD = (190, 200, 110, 255)
SPLASH = (196, 204, 218, 160)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def splash(d, x, y, r):
    d.ellipse(sc([(x - r * 1.8, y - r * 0.7 + r * 0.5), (x + r * 1.8, y + r * 0.7 + r * 0.5)]), fill=SPLASH)


def drop(d, x, y, r, ang=0.0, tail=0.0):
    # a glossy glass drop, with an optional tail drawn out the way it flew
    if tail > 0:
        tx, ty = x - math.cos(ang) * tail, y - math.sin(ang) * tail
        nx, ny = -math.sin(ang) * r * 0.9, math.cos(ang) * r * 0.9
        d.polygon(sc([(x + nx, y + ny), (tx, ty), (x - nx, y - ny)]), fill=G1, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=G1, outline=OL, width=int(1.6 * S))
    d.ellipse(sc([(x - r * 0.6, y - r * 0.6), (x + r * 0.2, y + r * 0.1)]), fill=G2)
    d.ellipse(sc([(x - r * 0.5, y - r * 0.55), (x - r * 0.15, y - r * 0.2)]), fill=G3)


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(3)
    ang = math.radians(-20)
    for k in range(9):
        t = k / 8
        x, y = 20 + t * 88 + rnd.uniform(-4, 4), 84 - t * 34 + rnd.uniform(-8, 8)
        r = 7.5 - t * 4 + rnd.uniform(-0.8, 0.8)
        splash(d, x, y, r)
    rnd = random.Random(3)
    for k in range(9):
        t = k / 8
        x, y = 20 + t * 88 + rnd.uniform(-4, 4), 84 - t * 34 + rnd.uniform(-8, 8)
        r = 7.5 - t * 4 + rnd.uniform(-0.8, 0.8)
        drop(d, x, y, r, ang + math.pi, r * 1.4)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    for (x, y, r) in ((40, 70, 12), (84, 56, 12), (72, 96, 12)):
        splash(d, x, y, r)
    # a teardrop
    drop(d, 36, 74, 11, math.radians(-120), 20)
    # a dumbbell
    d.polygon(sc([(70, 50), (96, 56), (96, 64), (70, 58)]), fill=G1, outline=OL, width=int(1.4 * S))
    drop(d, 72, 54, 9)
    drop(d, 96, 60, 10)
    # another teardrop, lying the other way
    drop(d, 74, 96, 10, math.radians(10), 18)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(11)
    beads = [(rnd.uniform(18, 110), rnd.uniform(40, 110), rnd.uniform(3, 5.5)) for _ in range(14)]
    for (x, y, r) in beads:
        splash(d, x, y, r)
    for (x, y, r) in beads:
        drop(d, x, y, r)
    # the one cracked open
    x, y = 64, 70
    splash(d, x, y, 14)
    d.pieslice(sc([(x - 14, y - 14), (x + 14, y + 14)]), 100, 330, fill=G1, outline=OL, width=int(1.8 * S))
    d.pieslice(sc([(x - 10, y - 10), (x + 10, y + 10)]), 100, 330, fill=GOLD)
    d.pieslice(sc([(x - 6, y - 6), (x + 6, y + 6)]), 140, 300, fill=G3)
    d.polygon(sc([(x + 4, y - 10), (x + 20, y - 4), (x + 16, y + 10), (x + 4, y + 6)]), fill=G1, outline=OL, width=int(1.6 * S))
    return im


save(a(), 'TektitesA')
save(b(), 'TektitesB')
save(c(), 'TektitesC')
print('ok')
