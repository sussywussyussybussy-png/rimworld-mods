# Round 274 of the perfect cesspit: the sulphur miners' drying boards, three ways (Graphic_Random). 1x1.
#   SulphurCakes/SulphurCakesA.png  a board laid on two stones with six round poured cakes of sulphur set out on it.
#   SulphurCakes/SulphurCakesB.png  a board of square cakes, one broken, and the wooden mould laid down beside it.
#   SulphurCakes/SulphurCakesC.png  a board with cakes stacked two high to finish, one fallen off and cracked on the crust.
#   python art_sulphurcakes.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'SulphurCakes')
S = 4
OL = (26, 22, 14, 255)
WOOD, WOOD2, WOOD3 = (150, 112, 70, 255), (112, 80, 46, 255), (184, 146, 98, 255)
SUL, SUL2, SUL3 = (226, 222, 96, 255), (176, 172, 54, 255), (248, 246, 176, 255)
STONE, STONE2 = (130, 126, 118, 255), (98, 94, 88, 255)
SHADOW = (16, 12, 4, 80)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def board(d, x0, y0, x1, y1):
    d.rectangle(sc([(x0 - 2, y1 - 2), (x1 + 4, y1 + 6)]), fill=SHADOW)
    for x in (x0 + 8, x1 - 8):
        d.ellipse(sc([(x - 7, y1 - 4), (x + 7, y1 + 6)]), fill=STONE, outline=OL, width=int(1.4 * S))
        d.ellipse(sc([(x - 4, y1 - 2), (x + 1, y1 + 1)]), fill=(156, 152, 144, 255))
    d.rectangle(sc([(x0, y0), (x1, y1)]), fill=WOOD, outline=OL, width=int(2 * S))
    d.rectangle(sc([(x0, y1 - 4), (x1, y1)]), fill=WOOD2, outline=OL, width=int(1.4 * S))
    d.line(sc([(x0 + 3, y0 + 4), (x1 - 3, y0 + 4)]), fill=WOOD3, width=S)
    d.line(sc([(x0 + 3, (y0 + y1) / 2), (x1 - 3, (y0 + y1) / 2)]), fill=WOOD2, width=S)


def round_cake(d, x, y, r=7, h=4):
    d.ellipse(sc([(x - r, y - r * 0.55 + h), (x + r, y + r * 0.55 + h)]), fill=SUL2, outline=OL, width=int(1.4 * S))
    d.rectangle(sc([(x - r, y), (x + r, y + h)]), fill=SUL2)
    d.line(sc([(x - r, y), (x - r, y + h)]), fill=OL, width=int(1.4 * S))
    d.line(sc([(x + r, y), (x + r, y + h)]), fill=OL, width=int(1.4 * S))
    d.ellipse(sc([(x - r, y - r * 0.55), (x + r, y + r * 0.55)]), fill=SUL, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.35), (x, y - r * 0.05)]), fill=SUL3)


def square_cake(d, x, y, w=10, h=4, broken=False):
    if broken:
        d.polygon(sc([(x - w / 2, y - 3), (x + 1, y - 4), (x - 1, y + 3), (x - w / 2, y + 3)]), fill=SUL, outline=OL, width=int(1.2 * S))
        d.polygon(sc([(x + 3, y - 4), (x + w / 2 + 1, y - 3), (x + w / 2 + 1, y + 3), (x + 1, y + 4)]), fill=SUL, outline=OL, width=int(1.2 * S))
        return
    d.rectangle(sc([(x - w / 2, y - 3 + h), (x + w / 2, y + 3 + h)]), fill=SUL2, outline=OL, width=int(1.2 * S))
    d.rectangle(sc([(x - w / 2, y - 3), (x + w / 2, y + 3)]), fill=SUL, outline=OL, width=int(1.4 * S))
    d.line(sc([(x - w / 2 + 2, y - 1.4), (x, y - 1.4)]), fill=SUL3, width=S)


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    board(d, 14, 52, 114, 82)
    for row, y in enumerate((58, 70)):
        for x in (30, 52, 74, 96):
            if row == 1 and x == 96:
                continue
            round_cake(d, x + row * 4, y, 7, 3)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    board(d, 14, 44, 114, 74)
    for row, y in enumerate((50, 62)):
        for k, x in enumerate((28, 46, 64, 82, 100)):
            square_cake(d, x, y, 12, 3, broken=(row == 1 and k == 2))
    # the mould laid by it: a wooden frame of four cells
    d.rectangle(sc([(30, 88), (98, 108)]), fill=WOOD2, outline=OL, width=int(2 * S))
    for x in (34, 50, 66, 82):
        d.rectangle(sc([(x, 92), (x + 12, 104)]), fill=(70, 50, 30, 255), outline=OL, width=S)
        d.rectangle(sc([(x + 2, 100), (x + 10, 103)]), fill=SUL2)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    board(d, 14, 50, 108, 80)
    for x in (30, 52, 74):
        round_cake(d, x, 64, 8, 3)
        round_cake(d, x, 56, 8, 3)
    round_cake(d, 94, 62, 8, 3)
    # one fallen off and cracked on the crust
    x, y = 104, 100
    d.ellipse(sc([(x - 10, y - 4), (x + 10, y + 6)]), fill=SHADOW)
    d.pieslice(sc([(x - 9, y - 5), (x + 9, y + 5)]), 100, 250, fill=SUL, outline=OL, width=int(1.4 * S))
    d.pieslice(sc([(x - 7, y - 5), (x + 11, y + 5)]), 280, 70, fill=SUL, outline=OL, width=int(1.4 * S))
    for k in range(3):
        d.ellipse(sc([(x - 16 + k * 5, y + 6 - k), (x - 13 + k * 5, y + 8 - k)]), fill=SUL2)
    return im


save(a(), 'SulphurCakesA')
save(b(), 'SulphurCakesB')
save(c(), 'SulphurCakesC')
print('ok')
