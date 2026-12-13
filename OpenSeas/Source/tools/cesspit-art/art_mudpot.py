# Round 288 of the perfect cesspit: mud pots out on the sulphur flats, three ways (Graphic_Random). 1x1.
#   MudPot/MudPotA.png  a round pit of grey mud in a ring of yellow crust, rings spreading from a bubble about to burst.
#   MudPot/MudPotB.png  a pot with little spatter cones built up at its edge, gobs of mud flung out round it.
#   MudPot/MudPotC.png  two pots run together, one bubbling, one gone thick and cracked, steam off the hot one.
#   python art_mudpot.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = os.path.join(sys.argv[1], 'MudPot')
S = 4
OL = (30, 28, 26, 255)
CRUST, CRUST2 = (236, 214, 120, 255), (204, 176, 80, 255)
MUD, MUD2, MUD3 = (128, 130, 134, 255), (96, 98, 104, 255), (170, 172, 176, 255)
DRY, DRY2 = (168, 160, 146, 255), (130, 122, 110, 255)
STEAM = (240, 240, 236, 90)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def blob(rnd, x, y, rx, ry, n=28, j=0.1):
    pts = []
    for k in range(n):
        t = k / n * 2 * math.pi
        r = 1 + rnd.uniform(-j, j)
        pts.append((x + math.cos(t) * rx * r, y + math.sin(t) * ry * r))
    return pts


def pot(d, rnd, x, y, rx, ry, live=True):
    d.polygon(sc(blob(rnd, x, y, rx + 8, ry + 7, j=0.08)), fill=CRUST, outline=OL, width=int(1.6 * S))
    d.polygon(sc(blob(rnd, x, y, rx + 4, ry + 3.5, j=0.05)), fill=CRUST2)
    d.polygon(sc(blob(rnd, x, y, rx, ry, j=0.04)), fill=MUD if live else DRY, outline=OL, width=int(1.6 * S))
    if live:
        bx, by = x + rx * 0.15, y - ry * 0.1
        for k, r in enumerate((0.85, 0.6, 0.36)):
            d.ellipse(sc([(bx - rx * r, by - ry * r), (bx + rx * r, by + ry * r)]), outline=MUD2 if k % 2 == 0 else MUD3, width=int(1.4 * S))
        d.ellipse(sc([(bx - 6, by - 5), (bx + 6, by + 5)]), fill=MUD3, outline=OL, width=int(1.2 * S))
        d.arc(sc([(bx - 4, by - 4), (bx + 2, by + 1)]), 180, 300, fill=(214, 216, 220, 255), width=int(1.2 * S))
        for k in range(4):
            sx, sy = x + rnd.uniform(-rx * 0.7, rx * 0.7), y + rnd.uniform(-ry * 0.6, ry * 0.6)
            r = rnd.uniform(1.4, 2.6)
            d.ellipse(sc([(sx - r, sy - r), (sx + r, sy + r)]), outline=MUD3, width=int(0.9 * S))
    else:
        for k in range(6):
            a = rnd.uniform(0, 2 * math.pi)
            d.line(sc([(x, y), (x + math.cos(a) * rx * 0.9, y + math.sin(a) * ry * 0.9)]), fill=DRY2, width=int(1.2 * S))


def gob(d, x, y, r):
    d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=MUD2, outline=OL, width=int(1 * S))


def steam(im, puffs):
    over = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(over)
    for (x, y, r) in puffs:
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=STEAM)
    im.alpha_composite(over.filter(ImageFilter.GaussianBlur(3 * S)))


def a():
    im, d = new()
    pot(d, random.Random(1), 64, 68, 34, 26)
    steam(im, [(70, 44, 9), (60, 32, 7)])
    return im


def b():
    im, d = new()
    rnd = random.Random(3)
    pot(d, rnd, 60, 66, 28, 22)
    for (x, y, h) in ((94, 52, 10), (88, 88, 8)):
        d.polygon(sc([(x - 8, y + 4), (x - 3, y - h), (x + 3, y - h), (x + 8, y + 4)]), fill=MUD2, outline=OL, width=int(1.4 * S))
        d.ellipse(sc([(x - 3, y - h - 1.6), (x + 3, y - h + 1.6)]), fill=OL)
    for k in range(9):
        a = rnd.uniform(0, 2 * math.pi)
        gob(d, 60 + math.cos(a) * rnd.uniform(40, 50), 66 + math.sin(a) * rnd.uniform(32, 40), rnd.uniform(1.8, 3))
    return im


def c():
    im, d = new()
    rnd = random.Random(7)
    pot(d, rnd, 44, 74, 22, 18, live=False)
    pot(d, rnd, 82, 58, 24, 20)
    steam(im, [(86, 36, 8), (78, 26, 6)])
    return im


save(a(), 'MudPotA')
save(b(), 'MudPotB')
save(c(), 'MudPotC')
print('ok')
