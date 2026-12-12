# Round 198 of the perfect cesspit: the upside-down sea gets what hangs down through it from the boats above. 128x128.
#   HungAnchor.png  (1x1, drawn at 1.5) a ship's iron anchor hanging down through the bright surface on its chain, the
#                   chain running away up into the hull, rings of ripple round where it goes through.
#   TrailingNet.png (1x1, drawn at 1.4) a fishing net sagging down through the surface, its line of cork floats along
#                   the top, weed and a crab caught in the mesh.
#   python art_underside.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (26, 28, 34, 255)
IRON, IRON2, IRON3 = (70, 74, 84, 255), (110, 116, 128, 255), (160, 166, 178, 255)
RUST = (150, 86, 52, 255)
RIPPLE = (250, 250, 240, 150)
NET, NET2 = (200, 186, 150, 255), (150, 136, 104, 255)
CORK = (192, 140, 80, 255)
WEED = (90, 130, 70, 255)
CRAB = (200, 90, 60, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def stick(d, a, b, w, col):
    d.line(sc([a, b]), fill=OL, width=int((w + 2.8) * S))
    d.line(sc([a, b]), fill=col, width=int(w * S))


# ---------------------------------------------------------------- the anchor
im, d = canvas()
for r in (18, 26):                                                                          # ripples where the chain goes through
    d.ellipse(sc([(64 - r * 1.4, 18 - r * 0.45), (64 + r * 1.4, 18 + r * 0.45)]), outline=RIPPLE, width=int(2 * S))
# the chain, from the top down to the ring
for k in range(5):
    y = 4 + k * 7
    if k % 2 == 0:
        d.ellipse(sc([(60, y - 4), (68, y + 4)]), outline=OL, width=int(3.4 * S))
        d.ellipse(sc([(60, y - 4), (68, y + 4)]), outline=IRON3, width=int(1.6 * S))
    else:
        stick(d, (64, y - 3), (64, y + 3), 1.8, IRON2)
d.ellipse(sc([(56, 36), (72, 50)]), outline=OL, width=int(5.4 * S))                          # the ring
d.ellipse(sc([(56, 36), (72, 50)]), outline=IRON2, width=int(2.6 * S))
stick(d, (44, 56), (84, 56), 4, IRON)                                                        # the stock
stick(d, (64, 48), (64, 108), 6, IRON)                                                       # the shank
d.line(sc([(62, 52), (62, 104)]), fill=IRON3, width=int(1.4 * S))
# the arms curving up to the flukes
arm = [(64, 108), (50, 106), (36, 98), (28, 86)]
d.line(sc(arm), fill=OL, width=int(9 * S), joint='curve'); d.line(sc(arm), fill=IRON, width=int(6 * S), joint='curve')
arm2 = [(64, 108), (78, 106), (92, 98), (100, 86)]
d.line(sc(arm2), fill=OL, width=int(9 * S), joint='curve'); d.line(sc(arm2), fill=IRON, width=int(6 * S), joint='curve')
for (x, y, sg) in ((28, 86, -1), (100, 86, 1)):
    d.polygon(sc([(x - 6 * sg, y + 6), (x + 2 * sg, y - 14), (x + 9 * sg, y + 2)]), fill=IRON2, outline=OL, width=2 * S)
for (x, y) in ((64, 80), (44, 102), (86, 100)):
    d.ellipse(sc([(x - 3, y - 2), (x + 3, y + 2)]), fill=RUST)
save(im, 'HungAnchor')

# ---------------------------------------------------------------- the net
im, d = canvas()
for r in (16, 24):
    d.ellipse(sc([(64 - r * 2.4, 22 - r * 0.35), (64 + r * 2.4, 22 + r * 0.35)]), outline=RIPPLE, width=int(2 * S))
# the bag of mesh sagging down from the float line
top = [(10, 22), (118, 22)]
bag = [(10, 22), (20, 60), (40, 96), (64, 112), (88, 96), (108, 60), (118, 22)]
d.polygon(sc(bag), fill=(200, 186, 150, 110))
for k in range(1, 9):                                                                       # the mesh: lines from the floats down
    t = k / 9
    x0 = 10 + 108 * t
    x1 = 64 + (x0 - 64) * 0.3
    d.line(sc([(x0, 22), ((x0 + x1) / 2 + (x0 - 64) * 0.25, 70), (x1, 108 - abs(x0 - 64) * 0.2)]), fill=NET2, width=int(2.2 * S), joint="curve")
for k in range(1, 5):                                                                       # and across
    t = k / 5
    y = 22 + 88 * t
    w = 54 * math.sqrt(max(0.0, 1 - t ** 1.6))
    d.arc(sc([(64 - w, y - 12 * t), (64 + w, y + 12 * t)]), 0, 180, fill=NET2, width=int(2.2 * S))
d.line(sc(bag), fill=NET2, width=int(2.6 * S), joint='curve')
# weed and a crab caught in it
d.line(sc([(50, 80), (44, 92), (52, 100), (46, 108)]), fill=OL, width=int(4 * S), joint='curve')
d.line(sc([(50, 80), (44, 92), (52, 100), (46, 108)]), fill=WEED, width=int(2.4 * S), joint='curve')
d.ellipse(sc([(70, 84), (86, 96)]), fill=CRAB, outline=OL, width=2 * S)
for sg in (-1, 1):
    d.line(sc([(78 + sg * 7, 88), (78 + sg * 12, 82)]), fill=OL, width=int(2 * S))
# the float line and its corks
stick(d, top[0], top[1], 1.6, NET2)
for k in range(7):
    x = 14 + k * 16.5
    d.ellipse(sc([(x - 5, 17), (x + 5, 27)]), fill=CORK, outline=OL, width=2 * S)
save(im, 'TrailingNet')
print('ok')
