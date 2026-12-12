# Round 190 of the perfect cesspit: the fossil bed gets the dig someone left at the great skeleton. 128x128.
#   PlasterJackets.png (1x1, drawn at 1.4) bones dug round and wrapped in plaster and sacking to be lifted, a row of
#                      white humps on a pallet, one cracked open with a rib showing, a label tag tied on.
#   ChiselRack.png     (1x1, drawn at 1.3) a wooden rack of the diggers' picks, chisels and brushes stood against the
#                      stone, a mallet on the ground before it.
#   python art_fossil.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (30, 26, 24, 255)
WOOD, WOOD2, WOOD3 = (140, 104, 66, 255), (104, 76, 48, 255), (172, 136, 94, 255)
PLASTER, PLASTER2, PLASTER3 = (236, 230, 214, 255), (200, 192, 172, 255), (250, 248, 240, 255)
SACK = (176, 150, 104, 255)
BONE, BONE2 = (214, 190, 140, 255), (170, 142, 96, 255)
IRON, IRON2 = (92, 94, 100, 255), (140, 142, 150, 255)
TAG = (200, 70, 54, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


# ---------------------------------------------------------------- the jackets
im, d = canvas()
rnd = random.Random(3)
d.ellipse(sc([(6, 98), (122, 124)]), fill=(20, 18, 22, 100))
d.polygon(sc([(8, 92), (112, 84), (122, 104), (16, 114)]), fill=WOOD2, outline=OL, width=3 * S)        # the pallet
for t in (0.3, 0.65):
    d.line(sc([(8 + 104 * t, 92 - 8 * t), (16 + 106 * t, 114 - 10 * t)]), fill=WOOD, width=int(2 * S))
humps = ((10, 70, 52, 100), (42, 62, 90, 97), (80, 72, 120, 96))
for k, (x0, y0, x1, y1) in enumerate(humps):
    d.chord(sc([(x0, y0), (x1, y1 + (y1 - y0))]), 180, 360, fill=PLASTER, outline=OL, width=3 * S)
    d.line(sc([(x0 + 2, y1), (x1 - 2, y1)]), fill=OL, width=int(3 * S))
    d.chord(sc([(x0 + 4, y0 + 4), (x1 - 8, y1 + (y1 - y0) - 12)]), 200, 280, fill=PLASTER3)
    for j in range(3):                                                                           # the sacking strips
        x = x0 + (x1 - x0) * (0.25 + j * 0.25)
        d.line(sc([(x - 3, y0 + (y1 - y0) * 0.1 + abs(j - 1) * 4), (x + 2, y1 - 1)]), fill=SACK, width=int(2.2 * S))
# the middle one cracked open, a rib inside
d.polygon(sc([(54, 68), (64, 63), (78, 67), (76, 78), (58, 80)]), fill=(120, 104, 80, 255), outline=OL, width=2 * S)
d.line(sc([(56, 76), (68, 68), (76, 70)]), fill=OL, width=int(5 * S), joint='curve')
d.line(sc([(56, 76), (68, 68), (76, 70)]), fill=BONE, width=int(3 * S), joint='curve')
d.line(sc([(60, 75), (68, 70)]), fill=BONE2, width=S)
# a tag tied on the right one
d.line(sc([(98, 74), (108, 80)]), fill=OL, width=S)
d.polygon(sc([(104, 78), (114, 76), (116, 86), (106, 88)]), fill=TAG, outline=OL, width=2 * S)
d.line(sc([(108, 81), (113, 80)]), fill=PLASTER3, width=S)
save(im, 'PlasterJackets')

# ---------------------------------------------------------------- the rack
im, d = canvas()
d.ellipse(sc([(8, 102), (120, 124)]), fill=(20, 18, 22, 100))
for x in (22, 104):                                                                              # the uprights
    d.line(sc([(x, 112), (x + 4, 24)]), fill=OL, width=int(7 * S))
    d.line(sc([(x, 112), (x + 4, 24)]), fill=WOOD, width=int(4.4 * S))
for y in (40, 88):                                                                               # the rails
    d.line(sc([(18, y), (112, y - 4)]), fill=OL, width=int(6 * S))
    d.line(sc([(18, y), (112, y - 4)]), fill=WOOD3, width=int(3.6 * S))
# a pick
d.line(sc([(38, 104), (40, 30)]), fill=OL, width=int(5 * S)); d.line(sc([(38, 104), (40, 30)]), fill=WOOD2, width=int(3 * S))
d.polygon(sc([(24, 34), (40, 24), (58, 30), (56, 34), (40, 31), (26, 38)]), fill=IRON, outline=OL, width=2 * S)
# a long spade
d.line(sc([(56, 104), (58, 22)]), fill=OL, width=int(5 * S)); d.line(sc([(56, 104), (58, 22)]), fill=WOOD2, width=int(3 * S))
d.polygon(sc([(50, 92), (64, 92), (62, 112), (52, 112)]), fill=IRON2, outline=OL, width=2 * S)
# chisels hung on the upper rail
for k, x in enumerate((70, 78, 86, 94)):
    y = 38 - (x - 18) / 94 * 4
    d.line(sc([(x, y), (x + 1, y + 20 + k % 2 * 4)]), fill=OL, width=int(4 * S))
    d.line(sc([(x, y), (x + 1, y + 20 + k % 2 * 4)]), fill=IRON2, width=int(2 * S))
    d.rectangle(sc([(x - 2, y - 6), (x + 2, y)]), fill=WOOD2, outline=OL, width=S)
# brushes on the lower rail
for x in (72, 86):
    y = 86 - (x - 18) / 94 * 4
    d.line(sc([(x, y), (x, y + 10)]), fill=OL, width=int(3 * S))
    d.rectangle(sc([(x - 4, y + 10), (x + 4, y + 16)]), fill=(70, 56, 40, 255), outline=OL, width=S)
# the mallet lying before it
d.line(sc([(30, 118), (66, 110)]), fill=OL, width=int(4.4 * S)); d.line(sc([(30, 118), (66, 110)]), fill=WOOD3, width=int(2.4 * S))
d.polygon(sc([(64, 102), (78, 100), (80, 116), (66, 118)]), fill=WOOD, outline=OL, width=2 * S)
save(im, 'ChiselRack')
print('ok')
