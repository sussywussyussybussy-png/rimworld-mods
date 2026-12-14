# Round 348 of the perfect cesspit: the drowned park's lawns (Graphic_Random, 128x128).
#   LawnBowls/LawnBowls{A,B,C}.png   bowls on the bowling green: the head round the white jack; a mat with a wood on it and the
#                                    brass measure; woods lying where they stopped.
#   PicnicRug/PicnicRug{A,B,C}.png   a picnic left on the lawn: a tartan rug, the hamper, cups, a plate, a bottle, a straw hat.
#   python art_parklawn.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

ROOT = sys.argv[1]
S = 4
OL = (30, 26, 24, 255)
WOOD, WOODH, WOODD = (70, 46, 34, 255), (120, 86, 62, 255), (40, 26, 20, 255)
IVORY = (238, 230, 206, 255)
SH = (0, 0, 0, 48)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def save(im, folder, name):
    os.makedirs(os.path.join(ROOT, folder), exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, folder, name + '.png'))


def wood(d, x, y, r=9, chalk=False):
    d.ellipse(sc([(x - r + 1.5, y - r * 0.9 + 2.2), (x + r + 1.5, y + r * 0.9 + 2.2)]), fill=SH)
    d.ellipse(sc([(x - r, y - r * 0.9), (x + r, y + r * 0.9)]), fill=WOOD, outline=OL, width=int(1.8 * S))
    d.ellipse(sc([(x - r * 0.35, y - r * 0.3), (x + r * 0.35, y + r * 0.3)]), fill=IVORY, outline=OL, width=S)     # the disc
    d.arc(sc([(x - r + 2, y - r * 0.9 + 2), (x + r - 2, y + r * 0.9 - 2)]), 200, 280, fill=WOODH, width=int(1.6 * S))
    if chalk: d.line(sc([(x - r * 0.7, y + r * 0.5), (x + r * 0.2, y + r * 0.75)]), fill=(250, 250, 250, 255), width=int(1.8 * S))


def jack(d, x, y, r=4):
    d.ellipse(sc([(x - r + 1, y - r + 1.6), (x + r + 1, y + r + 1.6)]), fill=SH)
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(250, 250, 244, 255), outline=OL, width=int(1.4 * S))


def lawnbowls():
    im, d = new()
    jack(d, 64, 62)
    for (x, y, c) in ((52, 56, True), (78, 70, False), (60, 82, False), (86, 46, False), (40, 76, False)):
        wood(d, x, y, 9, c)
    save(im, 'LawnBowls', 'LawnBowlsA')
    im, d = new()
    d.rectangle(sc([(34 + 1.5, 48 + 2), (84 + 1.5, 76 + 2)]), fill=SH)
    d.rectangle(sc([(34, 48), (84, 76)]), fill=(54, 56, 58, 255), outline=OL, width=int(1.8 * S))      # the rubber mat
    d.line(sc([(40, 52), (78, 52)]), fill=(90, 92, 96, 255), width=S)
    wood(d, 58, 62, 10)
    # the brass measure, its tape run out
    d.ellipse(sc([(84, 84), (100, 98)]), fill=(206, 166, 76, 255), outline=OL, width=int(1.6 * S))
    d.line(sc([(92, 91), (70, 104), (46, 98)]), fill=OL, width=int(3 * S), joint='curve')
    d.line(sc([(92, 91), (70, 104), (46, 98)]), fill=(236, 218, 140, 255), width=int(1.6 * S), joint='curve')
    save(im, 'LawnBowls', 'LawnBowlsB')
    im, d = new()
    wood(d, 38, 50, 9)
    wood(d, 84, 66, 9)
    wood(d, 58, 88, 9, True)
    jack(d, 70, 40, 4)
    save(im, 'LawnBowls', 'LawnBowlsC')


def tartan(d, box, base, stripe, fine):
    x0, y0, x1, y1 = box
    d.rectangle(sc([(x0, y0), (x1, y1)]), fill=base)
    for x in range(int(x0) + 4, int(x1), 12):
        d.rectangle(sc([(x, y0), (min(x + 4, x1), y1)]), fill=stripe)
        if x + 8 < x1: d.line(sc([(x + 8, y0), (x + 8, y1)]), fill=fine, width=S)
    for y in range(int(y0) + 4, int(y1), 12):
        d.rectangle(sc([(x0, y), (x1, min(y + 4, y1))]), fill=stripe)
        if y + 8 < y1: d.line(sc([(x0, y + 8), (x1, y + 8)]), fill=fine, width=S)
    d.rectangle(sc([(x0, y0), (x1, y1)]), outline=OL, width=int(2 * S))
    for x in range(int(x0) + 2, int(x1), 4):               # the fringe
        d.line(sc([(x, y1), (x, y1 + 3)]), fill=base, width=S)


def hamper(d, x, y, open_=False):
    d.rectangle(sc([(x - 13 + 2, y - 9 + 2.5), (x + 13 + 2, y + 9 + 2.5)]), fill=SH)
    d.rectangle(sc([(x - 13, y - 9), (x + 13, y + 9)]), fill=(186, 146, 86, 255), outline=OL, width=int(1.8 * S))
    for k in range(-10, 12, 4): d.line(sc([(x + k, y - 9), (x + k, y + 9)]), fill=(140, 104, 56, 255), width=S)
    if open_:
        d.rectangle(sc([(x - 11, y - 7), (x + 11, y + 7)]), fill=(214, 70, 60, 255), outline=OL, width=S)   # the gingham cloth inside
        for k in range(-9, 10, 4): d.line(sc([(x + k, y - 7), (x + k, y + 7)]), fill=(250, 240, 236, 255), width=S)
    else:
        d.line(sc([(x - 13, y), (x + 13, y)]), fill=OL, width=int(1.4 * S))
        d.arc(sc([(x - 6, y - 14), (x + 6, y - 4)]), 180, 360, fill=OL, width=int(2 * S))


def cup(d, x, y):
    d.ellipse(sc([(x - 4.5, y - 4), (x + 4.5, y + 4)]), fill=(244, 244, 240, 255), outline=OL, width=int(1.3 * S))
    d.ellipse(sc([(x - 2.6, y - 2.2), (x + 2.6, y + 2.2)]), fill=(150, 100, 60, 255))
    d.arc(sc([(x + 3, y - 2), (x + 8, y + 2)]), 270, 90, fill=OL, width=int(1.3 * S))


def plate(d, x, y):
    d.ellipse(sc([(x - 8, y - 7), (x + 8, y + 7)]), fill=(246, 246, 242, 255), outline=OL, width=int(1.4 * S))
    d.polygon(sc([(x - 4, y + 3), (x + 5, y - 2), (x + 2, y + 4)]), fill=(232, 206, 150, 255), outline=OL)     # a sandwich


def bottle(d, x, y, a):
    c, s = math.cos(a), math.sin(a)
    def P(u, v): return (x + u * c - v * s, y + u * s + v * c)
    body = [P(-10, -3.6), P(4, -3.6), P(8, -1.6), P(14, -1.6), P(14, 1.6), P(8, 1.6), P(4, 3.6), P(-10, 3.6)]
    d.polygon(sc(body), fill=(70, 120, 70, 255), outline=OL)
    d.line(sc(body + [body[0]]), fill=OL, width=int(1.4 * S))


def hat(d, x, y):
    d.ellipse(sc([(x - 13, y - 10), (x + 13, y + 10)]), fill=(230, 206, 140, 255), outline=OL, width=int(1.6 * S))
    d.ellipse(sc([(x - 7, y - 5.5), (x + 7, y + 5.5)]), fill=(214, 186, 120, 255), outline=OL, width=int(1.4 * S))
    d.arc(sc([(x - 7.4, y - 6), (x + 7.4, y + 6)]), 20, 160, fill=(40, 60, 120, 255), width=int(2.4 * S))


def picnicrug():
    im, d = new()
    d.rectangle(sc([(18 + 3, 26 + 3), (110 + 3, 100 + 3)]), fill=SH)
    tartan(d, (18, 26, 110, 100), (178, 40, 36, 255), (40, 86, 52, 255), (250, 214, 90, 255))
    hamper(d, 42, 48)
    plate(d, 78, 74); cup(d, 92, 54); cup(d, 64, 46)
    bottle(d, 46, 82, -0.5)
    save(im, 'PicnicRug', 'PicnicRugA')
    im, d = new()
    d.rectangle(sc([(22 + 3, 20 + 3), (106 + 3, 104 + 3)]), fill=SH)
    tartan(d, (22, 20, 106, 104), (44, 70, 130, 255), (30, 40, 70, 255), (220, 220, 230, 255))
    hamper(d, 76, 42, open_=True)
    plate(d, 48, 62); plate(d, 80, 84); cup(d, 40, 88)
    hat(d, 46, 36)
    save(im, 'PicnicRug', 'PicnicRugB')
    im, d = new()
    # the rug half folded back, the hamper tipped, a cup rolled off onto the grass
    d.rectangle(sc([(24 + 3, 36 + 3), (104 + 3, 96 + 3)]), fill=SH)
    tartan(d, (24, 36, 104, 96), (34, 104, 70, 255), (18, 60, 40, 255), (214, 60, 50, 255))
    d.polygon(sc([(24, 36), (104, 36), (96, 52), (30, 50)]), fill=(24, 74, 50, 255), outline=OL)                # the fold
    d.line(sc([(24, 36), (104, 36), (96, 52), (30, 50), (24, 36)]), fill=OL, width=int(2 * S))
    hamper(d, 76, 76)
    bottle(d, 46, 74, 0.6)
    cup(d, 112, 104)
    save(im, 'PicnicRug', 'PicnicRugC')


lawnbowls()
picnicrug()
print('ok')
