# Round 199 of the perfect cesspit: the salt cathedral's old workings get the miners who cut it. 128x128.
#   SaltCart.png (1x1, drawn at 1.4) a low miners' cart on four solid wheels, loaded with squared blocks of white and rose
#                rock salt, a shovel stuck in the top.
#   SaltLamp.png (1x1, drawn at 1.2) a lamp hollowed out of a lump of rose salt, a candle stub inside it lighting the salt
#                through from within, on a little salt plinth.
#   python art_salt.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (50, 34, 36, 255)
WOOD, WOOD2, WOOD3 = (136, 100, 64, 255), (100, 74, 48, 255), (170, 134, 92, 255)
SALT, SALT2, SALT3 = (244, 240, 236, 255), (214, 206, 204, 255), (255, 255, 252, 255)
ROSE, ROSE2, ROSE3 = (238, 170, 160, 255), (204, 128, 120, 255), (252, 210, 196, 255)
IRON = (90, 92, 100, 255)
FLAME, FLAME2 = (255, 214, 120, 255), (255, 246, 210, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def block(d, x, y, w, h, top, side, front):
    d.polygon(sc([(x, y), (x + w, y), (x + w + 6, y - 6), (x + 6, y - 6)]), fill=top, outline=OL, width=2 * S)
    d.polygon(sc([(x + w, y), (x + w + 6, y - 6), (x + w + 6, y + h - 6), (x + w, y + h)]), fill=side, outline=OL, width=2 * S)
    d.rectangle(sc([(x, y), (x + w, y + h)]), fill=front, outline=OL, width=2 * S)


# ---------------------------------------------------------------- the cart
im, d = canvas()
d.ellipse(sc([(8, 100), (120, 124)]), fill=(60, 40, 40, 90))
# the bed
d.polygon(sc([(10, 66), (104, 66), (116, 56), (24, 56)]), fill=WOOD3, outline=OL, width=2 * S)
d.polygon(sc([(104, 66), (116, 56), (116, 86), (104, 98)]), fill=WOOD2, outline=OL, width=2 * S)
# the load of blocks
block(d, 18, 44, 22, 16, SALT3, SALT2, SALT)
block(d, 42, 46, 24, 14, ROSE3, ROSE2, ROSE)
block(d, 68, 44, 22, 16, SALT3, SALT2, SALT)
block(d, 30, 30, 22, 14, ROSE3, ROSE2, ROSE)
block(d, 56, 30, 22, 14, SALT3, SALT2, SALT)
# a shovel stuck in the top
d.line(sc([(84, 4), (72, 34)]), fill=OL, width=int(5 * S)); d.line(sc([(84, 4), (72, 34)]), fill=WOOD3, width=int(2.6 * S))
d.polygon(sc([(64, 30), (78, 34), (74, 48), (62, 44)]), fill=IRON, outline=OL, width=2 * S)
d.rectangle(sc([(10, 66), (104, 98)]), fill=WOOD, outline=OL, width=3 * S)                          # the side of the cart
for x in (40, 72):
    d.line(sc([(x, 66), (x, 98)]), fill=WOOD2, width=int(1.6 * S))
for x in (24, 90):                                                                                   # the solid wheels
    d.ellipse(sc([(x - 13, 90), (x + 13, 116)]), fill=WOOD2, outline=OL, width=3 * S)
    d.ellipse(sc([(x - 4, 99), (x + 4, 107)]), fill=IRON, outline=OL, width=S)
save(im, 'SaltCart')

# ---------------------------------------------------------------- the lamp
im, d = canvas()
glow = Image.new('RGBA', im.size, (0, 0, 0, 0))
ImageDraw.Draw(glow).ellipse(sc([(14, 10), (114, 110)]), fill=(255, 190, 150, 90))
im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(14 * S)))
d = ImageDraw.Draw(im)
d.ellipse(sc([(20, 100), (108, 122)]), fill=(60, 40, 40, 90))
d.polygon(sc([(30, 96), (98, 96), (104, 116), (24, 116)]), fill=SALT2, outline=OL, width=3 * S)     # the plinth
d.polygon(sc([(30, 96), (98, 96), (94, 102), (34, 102)]), fill=SALT3)
# the lump of rose salt, hollowed, its walls lit through
lump = [(36, 96), (28, 70), (36, 40), (56, 22), (76, 26), (94, 46), (100, 74), (92, 96)]
d.polygon(sc(lump), fill=ROSE, outline=OL, width=3 * S)
d.polygon(sc([(46, 90), (42, 66), (52, 44), (70, 40), (84, 56), (86, 80), (80, 92)]), fill=ROSE3)     # lit from inside
d.polygon(sc([(56, 86), (54, 66), (64, 54), (74, 62), (76, 86)]), fill=(255, 232, 210, 255))
# the opening, and the candle in it
d.ellipse(sc([(50, 62), (78, 90)]), fill=(120, 60, 50, 255), outline=OL, width=2 * S)
d.rectangle(sc([(60, 74), (68, 88)]), fill=(250, 244, 226, 255), outline=OL, width=S)
d.polygon(sc([(64, 62), (69, 72), (64, 76), (59, 72)]), fill=FLAME, outline=OL, width=S)
d.polygon(sc([(64, 66), (66, 72), (64, 74), (62, 72)]), fill=FLAME2)
for (a, b) in (((40, 56), (46, 50)), ((88, 60), (92, 70))):                                         # facets
    d.line(sc([a, b]), fill=ROSE2, width=int(1.6 * S))
save(im, 'SaltLamp')
print('ok')
