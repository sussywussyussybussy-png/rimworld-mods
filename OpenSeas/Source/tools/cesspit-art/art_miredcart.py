# Round 273 of the perfect cesspit: carts gone through the crust into the tar, three ways (Graphic_Random). 1x1.
#   MiredCart/MiredCartA.png  a handcart sunk to its axle, one wheel showing, the shafts up in the air, tar round it.
#   MiredCart/MiredCartB.png  a cart tipped on its side, half under, a wheel up and turning nothing, its load of staves spilt.
#   MiredCart/MiredCartC.png  just the back of a cart above the tar, the tailboard, and a pitch ladle and a bucket stuck by it.
#   python art_miredcart.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'MiredCart')
S = 4
OL = (16, 14, 14, 255)
WOOD, WOOD2, WOOD3 = (150, 108, 64, 255), (108, 74, 42, 255), (186, 144, 92, 255)
TAR, TAR2, TAR3 = (28, 26, 30, 255), (54, 52, 60, 255), (120, 124, 140, 255)
IRON = (80, 80, 88, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def tar_pool(d, cx, cy, rx, ry):
    # the tar it has gone into, glossy, pulled up round it
    d.ellipse(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), fill=TAR, outline=OL, width=int(2 * S))
    d.arc(sc([(cx - rx * 0.8, cy - ry * 0.8), (cx + rx * 0.6, cy + ry * 0.5)]), 200, 280, fill=TAR3, width=int(2 * S))
    for (x, y, r) in ((cx + rx * 0.55, cy + ry * 0.3, 3), (cx - rx * 0.6, cy + ry * 0.45, 2.2)):
        d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=TAR2, outline=OL, width=S)
        d.ellipse(sc([(x - r * 0.4, y - r * 0.5), (x, y - r * 0.2)]), fill=TAR3)


def wheel(d, cx, cy, r, spokes=8, rot=0, upto=None):
    d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), outline=OL, width=int(5.4 * S))
    d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), outline=WOOD, width=int(3.2 * S))
    for k in range(spokes):
        a = math.radians(rot + k * 360 / spokes)
        d.line(sc([(cx, cy), (cx + math.cos(a) * r, cy + math.sin(a) * r)]), fill=OL, width=int(3.2 * S))
        d.line(sc([(cx, cy), (cx + math.cos(a) * r, cy + math.sin(a) * r)]), fill=WOOD3, width=int(1.6 * S))
    d.ellipse(sc([(cx - 4, cy - 4), (cx + 4, cy + 4)]), fill=IRON, outline=OL, width=int(1.4 * S))


def tar_over(d, cx, cy, rx, ry):
    # tar lapping up over the bottom of whatever is sunk in it
    d.pieslice(sc([(cx - rx, cy - ry), (cx + rx, cy + ry)]), 0, 180, fill=TAR, outline=OL, width=int(2 * S))
    d.line(sc([(cx - rx + 2, cy), (cx + rx - 2, cy)]), fill=TAR2, width=int(2 * S))


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    tar_pool(d, 64, 82, 54, 26)
    # the shafts up in the air
    for x in (40, 54):
        d.line(sc([(x + 20, 78), (x - 8, 22)]), fill=OL, width=int(6 * S))
        d.line(sc([(x + 20, 78), (x - 8, 22)]), fill=WOOD, width=int(3.6 * S))
    # the bed of the cart, tilted, its front end down in the tar
    d.polygon(sc([(48, 60), (102, 52), (104, 74), (50, 84)]), fill=WOOD, outline=OL, width=int(2 * S))
    for y in (64, 72):
        d.line(sc([(52, y + 4), (100, y - 6)]), fill=WOOD2, width=int(1.4 * S))
    wheel(d, 82, 76, 15, rot=12)
    tar_over(d, 70, 84, 46, 12)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    tar_pool(d, 64, 84, 56, 26)
    # the cart on its side: the bed standing up as a wall of boards, half under
    d.polygon(sc([(26, 54), (86, 50), (88, 90), (28, 94)]), fill=WOOD2, outline=OL, width=int(2 * S))
    for x in (40, 56, 72):
        d.line(sc([(x, 52), (x + 1, 92)]), fill=WOOD, width=int(1.6 * S))
    # the wheel up in the air, turning nothing
    wheel(d, 58, 42, 17, rot=30)
    # its load of staves spilt out across the tar
    for (x0, y0, x1, y1) in ((88, 72, 114, 66), (90, 80, 116, 82), (86, 88, 108, 96)):
        d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int(6 * S))
        d.line(sc([(x0, y0), (x1, y1)]), fill=WOOD3, width=int(3.6 * S))
    tar_over(d, 56, 90, 44, 10)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    tar_pool(d, 64, 84, 54, 26)
    # the back of the cart above the tar, the tailboard and its chains
    d.polygon(sc([(36, 50), (92, 48), (92, 84), (36, 86)]), fill=WOOD, outline=OL, width=int(2 * S))
    d.rectangle(sc([(36, 50), (92, 56)]), fill=WOOD3, outline=OL, width=int(1.6 * S))
    for x in (48, 64, 80):
        d.line(sc([(x, 56), (x, 84)]), fill=WOOD2, width=int(1.4 * S))
    for x in (40, 88):
        d.line(sc([(x, 52), (x + (4 if x < 60 else -4), 66)]), fill=IRON, width=int(1.6 * S))
    tar_over(d, 64, 86, 40, 10)
    # a pitch ladle stuck up in the tar, and a bucket half under
    d.line(sc([(104, 90), (112, 46)]), fill=OL, width=int(4.6 * S))
    d.line(sc([(104, 90), (112, 46)]), fill=WOOD, width=int(2.6 * S))
    d.polygon(sc([(14, 80), (32, 80), (30, 94), (16, 94)]), fill=WOOD2, outline=OL, width=int(1.8 * S))
    d.line(sc([(14, 84), (32, 84)]), fill=IRON, width=int(1.6 * S))
    d.arc(sc([(14, 70), (32, 90)]), 200, 340, fill=IRON, width=int(1.6 * S))
    tar_over(d, 23, 94, 12, 4)
    return im


save(a(), 'MiredCartA')
save(b(), 'MiredCartB')
save(c(), 'MiredCartC')
print('ok')
