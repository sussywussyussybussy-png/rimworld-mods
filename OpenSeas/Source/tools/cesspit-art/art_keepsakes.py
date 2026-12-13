# Round 240 of the perfect cesspit: keepsakes dropped down the wells, four ways (Graphic_Random). 1x1, standable.
#   DroppedKeepsakes/DroppedKeepsakesA.png  a ring of old iron keys, and a gold wedding band.
#   DroppedKeepsakes/DroppedKeepsakesB.png  a child's shoe, its laces trailing, and a wooden spinning top.
#   DroppedKeepsakes/DroppedKeepsakesC.png  a pair of round spectacles, and a pocket watch on its chain.
#   DroppedKeepsakes/DroppedKeepsakesD.png  a tin cup on its side, and a tortoiseshell comb.
#   python art_keepsakes.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'DroppedKeepsakes')
S = 4
OL = (52, 40, 32, 255)
IRON, IRON2, IRON3 = (120, 92, 70, 255), (86, 64, 50, 255), (170, 132, 100, 255)
GOLD, GOLD2, GOLD3 = (232, 184, 64, 255), (178, 128, 36, 255), (255, 236, 150, 255)
COIN, COIN2 = (206, 168, 90, 255), (160, 124, 62, 255)
LEATHER, LEATHER2, LEATHER3 = (150, 72, 52, 255), (108, 48, 36, 255), (196, 112, 84, 255)
WOOD, WOOD2, WOOD3 = (196, 138, 76, 255), (150, 98, 50, 255), (230, 180, 116, 255)
RED, BLUE = (196, 60, 52, 255), (64, 104, 170, 255)
TIN, TIN2, TIN3 = (176, 182, 186, 255), (126, 132, 138, 255), (226, 230, 232, 255)
GLASS = (200, 226, 236, 150)
SHELL, SHELL2 = (150, 84, 40, 255), (70, 36, 22, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def coin(d, x, y, r=4.5):
    d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=COIN, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.4), (x + r * 0.5, y + r * 0.4)]), outline=COIN2, width=int(0.9 * S))


def ring(d, x, y, r, w, fill, hi, ry=0.8):
    d.ellipse(sc([(x - r - w / 2 - 1, y - (r + w / 2) * ry - 1), (x + r + w / 2 + 1, y + (r + w / 2) * ry + 1)]), outline=OL, width=int((w + 2) * S))
    d.ellipse(sc([(x - r - w / 2, y - (r + w / 2) * ry), (x + r + w / 2, y + (r + w / 2) * ry)]), outline=fill, width=int(w * S))
    d.arc(sc([(x - r, y - r * ry), (x + r, y + r * ry)]), 190, 260, fill=hi, width=int(1.2 * S))


def key(d, x, y, ang, l):
    ca, sa = math.cos(math.radians(ang)), math.sin(math.radians(ang))
    P = lambda u, v: (x + ca * u - sa * v, y + sa * u + ca * v)
    # bow, shank, bit
    d.ellipse(sc([(P(0, 0)[0] - 6, P(0, 0)[1] - 6), (P(0, 0)[0] + 6, P(0, 0)[1] + 6)]), fill=IRON, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(P(0, 0)[0] - 2.4, P(0, 0)[1] - 2.4), (P(0, 0)[0] + 2.4, P(0, 0)[1] + 2.4)]), fill=(0, 0, 0, 0), outline=OL, width=int(1.2 * S))
    d.polygon(sc([P(5, -1.8), P(l, -1.8), P(l, 1.8), P(5, 1.8)]), fill=IRON, outline=OL)
    d.polygon(sc([P(l - 7, 1.8), P(l, 1.8), P(l, 8), P(l - 3, 8), P(l - 3, 5), P(l - 7, 5)]), fill=IRON2, outline=OL)
    d.line(sc([P(6, -0.6), P(l - 1, -0.6)]), fill=IRON3, width=int(0.9 * S))


def a():
    im, d = new()
    for (x, y) in ((22, 96), (104, 30), (96, 100)):
        coin(d, x, y)
    ring(d, 52, 54, 12, 3, IRON2, IRON3)
    key(d, 46, 66, 70, 36)
    key(d, 62, 62, 30, 34)
    key(d, 40, 58, 120, 30)
    ring(d, 88, 80, 5.5, 2.4, GOLD, GOLD3, ry=0.55)
    return im


def b():
    im, d = new()
    for (x, y) in ((106, 26), (18, 30), (110, 104)):
        coin(d, x, y)
    # the shoe, toe to the right
    sole = [(18, 84), (24, 72), (38, 70), (54, 66), (72, 66), (84, 72), (86, 82), (74, 88), (40, 90), (22, 92)]
    d.polygon(sc(sole), fill=LEATHER2, outline=OL, width=int(1.6 * S))
    upper = [(22, 80), (26, 58), (40, 54), (46, 66), (60, 62), (78, 66), (82, 76), (60, 80), (36, 82)]
    d.polygon(sc(upper), fill=LEATHER, outline=OL, width=int(1.6 * S))
    d.ellipse(sc([(28, 56), (42, 64)]), fill=LEATHER2, outline=OL, width=int(1.2 * S))
    d.line(sc([(30, 64), (44, 70), (60, 66)]), fill=LEATHER3, width=int(1.2 * S))
    for k in range(3):
        d.line(sc([(46 + k * 5, 64 - k), (50 + k * 5, 70 - k)]), fill=OL, width=int(1 * S))
    d.line(sc([(56, 64), (64, 58), (70, 60), (76, 54)]), fill=(232, 220, 196, 255), width=int(1.4 * S))
    d.line(sc([(54, 66), (58, 76), (66, 82), (70, 90), (66, 98)]), fill=(232, 220, 196, 255), width=int(1.4 * S))
    # the top on its side: a pear of turned wood, striped, narrowing to its iron peg; the stem out the other side
    cy = 42
    def w(x):
        return 13 * math.sin(math.pi / 2 * min(1, (x - 72) / 9)) if x < 81 else max(1.2, 13 - (x - 81) * 0.48)
    xs = [72 + k * 0.5 for k in range(0, 73)]
    body = [(x, cy - w(x)) for x in xs] + [(x, cy + w(x)) for x in reversed(xs)]
    d.line(sc([(60, cy), (73, cy)]), fill=OL, width=int(4.4 * S))
    d.line(sc([(61, cy), (73, cy)]), fill=WOOD2, width=int(2.4 * S))
    d.polygon(sc(body), fill=WOOD, outline=OL, width=int(1.6 * S))
    for (x, col, t) in ((84, RED, 2.6), (90, BLUE, 2.2)):
        d.line(sc([(x, cy - w(x) + 1.2), (x, cy + w(x) - 1.2)]), fill=col, width=int(t * S))
    d.line(sc([(76, cy - 8), (96, cy - 5)]), fill=WOOD3, width=int(1.4 * S))
    d.line(sc([(107, cy), (115, cy)]), fill=OL, width=int(2.4 * S))
    return im


def c():
    im, d = new()
    for (x, y) in ((20, 24), (110, 60), (30, 108)):
        coin(d, x, y)
    # spectacles: two round lenses, the bridge, the arms folded
    for x in (36, 60):
        d.ellipse(sc([(x - 10, 34), (x + 10, 52)]), fill=GLASS, outline=OL, width=int(3.4 * S))
        d.ellipse(sc([(x - 10, 34), (x + 10, 52)]), outline=(150, 150, 150, 255), width=int(1.6 * S))
        d.arc(sc([(x - 6, 37), (x + 4, 47)]), 200, 260, fill=(255, 255, 255, 220), width=int(1.2 * S))
    d.arc(sc([(44, 38), (52, 46)]), 200, 340, fill=OL, width=int(2 * S))
    d.line(sc([(26, 42), (22, 56), (40, 58)]), fill=OL, width=int(2 * S))
    d.line(sc([(70, 42), (74, 56), (56, 58)]), fill=OL, width=int(2 * S))
    # the watch, its chain looping off
    d.line(sc([(72, 74), (62, 66), (54, 70), (46, 80), (52, 92), (44, 98)]), fill=GOLD2, width=int(2 * S))
    for (x, y) in ((62, 66), (54, 70), (46, 80), (52, 92)):
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=GOLD, outline=OL, width=int(0.6 * S))
    d.ellipse(sc([(70, 70), (100, 98)]), fill=GOLD, outline=OL, width=int(1.8 * S))
    d.ellipse(sc([(74, 74), (96, 94)]), fill=(246, 240, 222, 255), outline=GOLD2, width=int(1 * S))
    d.ellipse(sc([(80, 64), (86, 70)]), fill=GOLD, outline=OL, width=int(1 * S))
    d.line(sc([(85, 84), (85, 77)]), fill=OL, width=int(1.2 * S))
    d.line(sc([(85, 84), (91, 87)]), fill=OL, width=int(1.2 * S))
    for k in range(12):
        a_ = k * math.pi / 6
        d.point(sc([(85 + math.cos(a_) * 8.5, 84 + math.sin(a_) * 8)]), fill=OL)
    return im


def dd():
    im, d = new()
    for (x, y) in ((104, 28), (16, 70), (100, 108)):
        coin(d, x, y)
    # the cup on its side, mouth to the left, a coin or two spilled from it
    d.polygon(sc([(30, 40), (70, 34), (74, 62), (32, 70)]), fill=TIN, outline=OL, width=int(1.6 * S))
    d.ellipse(sc([(22, 38), (38, 72)]), fill=TIN2, outline=OL, width=int(1.6 * S))
    d.ellipse(sc([(26, 44), (36, 66)]), fill=(70, 70, 74, 255))
    d.line(sc([(36, 44), (70, 39)]), fill=TIN3, width=int(1.6 * S))
    d.ellipse(sc([(68, 34), (78, 62)]), fill=TIN, outline=OL, width=int(1.4 * S))
    d.arc(sc([(44, 24), (62, 44)]), 180, 360, fill=OL, width=int(3 * S))
    d.arc(sc([(44, 24), (62, 44)]), 180, 360, fill=TIN2, width=int(1.6 * S))
    coin(d, 22, 80, 4)
    # the comb
    d.polygon(sc([(42, 86), (98, 78), (100, 86), (44, 94)]), fill=SHELL, outline=OL, width=int(1.4 * S))
    for k in range(13):
        x = 46 + k * 4.2
        d.line(sc([(x, 93 - k * 0.6), (x + 0.8, 104 - k * 0.6)]), fill=SHELL, width=int(1.8 * S))
    d.line(sc([(44, 100), (100, 92)]), fill=(0, 0, 0, 0), width=1)
    for (x, y) in ((54, 86), (70, 83), (86, 82)):
        d.ellipse(sc([(x - 3, y - 1.6), (x + 3, y + 1.6)]), fill=SHELL2)
    return im


save(a(), 'DroppedKeepsakesA')
save(b(), 'DroppedKeepsakesB')
save(c(), 'DroppedKeepsakesC')
save(dd(), 'DroppedKeepsakesD')
print('ok')
