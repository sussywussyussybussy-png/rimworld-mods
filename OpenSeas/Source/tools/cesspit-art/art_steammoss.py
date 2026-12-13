# Round 308 of the perfect cesspit: steam moss on the sulphur flats, the cushions of moss that grow where the ground is
# warm and the steam comes through it, three ways (Graphic_Random). 1x1.
#   SteamMoss/SteamMossA.png  one big cushion and a small one, fruiting, a breath of steam off them.
#   SteamMoss/SteamMossB.png  three small cushions round a steaming crack.
#   SteamMoss/SteamMossC.png  a low spread mat gone yellow at the edges where the sulphur gets to it.
#   python art_steammoss.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = os.path.join(sys.argv[1], 'SteamMoss')
S = 4
OL = (18, 30, 16, 255)
M1, M2, M3 = (72, 140, 52, 255), (124, 186, 72, 255), (46, 100, 40, 255)
Y1, Y2 = (168, 170, 60, 255), (206, 200, 90, 255)
STALK, CAP = (120, 70, 40, 255), (150, 92, 52, 255)
CRACK = (40, 34, 26, 255)
SHADOW = (0, 0, 0, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def blobpts(rnd, x, y, rx, ry, n=22, j=0.12):
    pts = []
    for k in range(n):
        a = 2 * math.pi * k / n
        f = 1 + rnd.uniform(-j, j)
        pts.append((x + math.cos(a) * rx * f, y + math.sin(a) * ry * f))
    return pts


def cushion(d, rnd, x, y, rx, ry, base=M1, top=M2, dark=M3, fruit=0, ol=True):
    if ol: d.ellipse(sc([(x - rx * 0.9, y - ry * 0.1), (x + rx * 1.2, y + ry * 1.25)]), fill=SHADOW)
    pts = blobpts(rnd, x, y, rx, ry, n=30, j=0.07)
    d.polygon(sc(pts), fill=base, outline=OL if ol else None, width=int(1.6 * S))
    d.polygon(sc(blobpts(rnd, x - rx * 0.15, y - ry * 0.2, rx * 0.68, ry * 0.6, j=0.1)), fill=top)
    # the knobbly surface: little tufts
    for k in range(int(rx * ry / 7)):
        a = rnd.uniform(0, 2 * math.pi); r = math.sqrt(rnd.random()) * 0.8
        tx, ty = x + math.cos(a) * rx * r, y + math.sin(a) * ry * r
        d.ellipse(sc([(tx - 1.2, ty - 1.0), (tx + 1.2, ty + 1.0)]), fill=dark if ty > y else top)
    # spore stalks: thin brown stems with a capsule
    for k in range(fruit):
        a = rnd.uniform(-2.6, -0.5); r = rnd.uniform(0.1, 0.6)
        sx, sy = x + math.cos(a) * rx * r, y + math.sin(a) * ry * r
        h = rnd.uniform(7, 11); lean = rnd.uniform(-2.5, 2.5)
        d.line(sc([(sx, sy), (sx + lean, sy - h)]), fill=OL, width=int(1.8 * S))
        d.line(sc([(sx, sy), (sx + lean, sy - h)]), fill=STALK, width=int(0.8 * S))
        d.ellipse(sc([(sx + lean - 1.6, sy - h - 2.6), (sx + lean + 1.6, sy - h + 0.6)]), fill=CAP, outline=OL, width=S)


def steam(im, puffs):
    over = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(over)
    for (x, y, r, a) in puffs:
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(246, 248, 246, min(255, int(a * 1.7))))
    im.alpha_composite(over.filter(ImageFilter.GaussianBlur(2.4 * S)))


def a():
    im, d = new(); rnd = random.Random(71)
    cushion(d, rnd, 58, 70, 30, 22, fruit=7)
    cushion(d, rnd, 94, 88, 13, 10, fruit=2)
    steam(im, [(70, 40, 9, 70), (76, 30, 7, 50), (82, 22, 5, 30)])
    return im


def b():
    im, d = new(); rnd = random.Random(72)
    d.line(sc([(30, 66), (52, 62), (70, 70), (98, 64)]), fill=CRACK, width=int(3 * S), joint='curve')
    for (x, y, rx, ry, f) in ((40, 50, 15, 11, 3), (86, 48, 14, 10, 2), (62, 88, 17, 12, 4)):
        cushion(d, rnd, x, y, rx, ry, fruit=f)
    steam(im, [(56, 60, 8, 80), (60, 48, 7, 55), (64, 38, 6, 35), (82, 66, 6, 50)])
    return im


def c():
    im, d = new(); rnd = random.Random(73)
    cushion(d, rnd, 64, 70, 44, 26, base=Y1, top=Y2, dark=(140, 140, 50, 255))
    cushion(d, rnd, 60, 66, 34, 19, fruit=0, ol=False)
    cushion(d, rnd, 70, 62, 16, 10, fruit=4)
    steam(im, [(50, 46, 7, 50), (54, 36, 5, 30)])
    return im


save(a(), 'SteamMossA')
save(b(), 'SteamMossB')
save(c(), 'SteamMossC')
print('ok')
