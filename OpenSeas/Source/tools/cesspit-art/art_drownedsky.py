# Round 196 of the perfect cesspit: the drowned sky gets the pot at the rainbow's foot and a balloon that came down.
# 128x128.
#   RainbowPot.png    (1x1, drawn at 1.3) a squat black iron pot on three little legs, heaped with old gold and silver
#                     coins, a few spilled in the white floor.
#   BalloonBasket.png (1x1, drawn at 1.5) a wicker basket tipped on its side, its ropes running off to a slack heap of
#                     striped balloon cloth, sandbags hung round the rim and a brass compass fallen out.
#   python art_drownedsky.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (26, 28, 40, 255)
POT, POT2, POT3 = (50, 52, 60, 255), (34, 36, 44, 255), (90, 94, 106, 255)
GOLD, GOLD2 = (236, 196, 72, 255), (190, 146, 40, 255)
SILV = (210, 214, 226, 255)
WICKER, WICKER2 = (196, 156, 96, 255), (150, 112, 64, 255)
CLOTH1, CLOTH2 = (214, 80, 70, 255), (240, 232, 214, 255)
SAND = (176, 156, 116, 255)
ROPE = (180, 160, 120, 255)
BRASS = (204, 164, 74, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def coin(d, x, y, col, r=4.2):
    d.ellipse(sc([(x - r, y - r * 0.6), (x + r, y + r * 0.6)]), fill=col, outline=OL, width=int(1.4 * S))


# ---------------------------------------------------------------- the pot
im, d = canvas()
rnd = random.Random(8)
d.ellipse(sc([(12, 100), (116, 124)]), fill=(40, 60, 90, 80))
for x in (32, 64, 96):                                                                      # the legs
    d.polygon(sc([(x - 5, 100), (x + 5, 100), (x + 3, 116), (x - 3, 116)]), fill=POT2, outline=OL, width=2 * S)
d.chord(sc([(18, 30), (110, 116)]), 0, 180, fill=POT, outline=OL, width=3 * S)               # the belly
d.chord(sc([(26, 40), (100, 108)]), 20, 80, fill=POT3)
d.rectangle(sc([(18, 66), (110, 74)]), fill=POT)
d.ellipse(sc([(14, 52), (114, 76)]), fill=POT2, outline=OL, width=3 * S)                    # the rim
# the heap of coins rising out of it, over the back of the rim, the front lip drawn over its foot
d.chord(sc([(20, 24), (108, 92)]), 180, 360, fill=GOLD2, outline=OL, width=2 * S)
for k in range(60):
    x, y = rnd.uniform(26, 102), rnd.uniform(28, 60)
    if ((x - 64) / 42) ** 2 + ((y - 58) / 32) ** 2 > 0.9: continue
    coin(d, x, y, GOLD if rnd.random() < 0.75 else SILV, 5)
d.arc(sc([(14, 52), (114, 76)]), 0, 180, fill=OL, width=int(4 * S))
d.arc(sc([(17, 54), (111, 74)]), 10, 170, fill=POT3, width=int(1.6 * S))
for (x, y, c) in ((10, 108, GOLD), (116, 112, SILV), (104, 120, GOLD)):
    coin(d, x, y, c)
d.ellipse(sc([(4, 44), (14, 72)]), outline=OL, width=int(3.6 * S))                          # a handle ear
d.ellipse(sc([(114, 44), (124, 72)]), outline=OL, width=int(3.6 * S))
save(im, 'RainbowPot')

# ---------------------------------------------------------------- the basket
im, d = canvas()
d.ellipse(sc([(6, 98), (122, 124)]), fill=(40, 60, 90, 80))
# the balloon cloth in a slack heap, striped
rnd = random.Random(21)
heap = []
for k in range(18):
    a = k / 18 * 6.283
    rr = rnd.uniform(0.82, 1.08)
    heap.append((92 + 32 * rr * math.cos(a), 62 + 36 * rr * math.sin(a) * (0.8 if math.sin(a) > 0 else 1.0)))
mask = Image.new('L', im.size, 0)
ImageDraw.Draw(mask).polygon(sc(heap), fill=255)
lay = Image.new('RGBA', im.size, CLOTH2)
ld = ImageDraw.Draw(lay)
for k in range(-3, 4):                                                                     # stripes, gathered at the crown
    ld.line(sc([(96, 18), (92 + k * 6, 50), (92 + k * 13, 110)]), fill=CLOTH1, width=int(5 * S), joint='curve')
im.paste(lay, (0, 0), mask)
d.polygon(sc(heap), outline=OL, width=3 * S)
for (a, b, c) in (((70, 56), (86, 64), (100, 58)), ((80, 84), (98, 78), (114, 86))):    # folds
    d.line(sc([a, b, c]), fill=OL, width=int(1.4 * S), joint='curve')
# the ropes from the basket to the cloth
for (a, b) in (((40, 52), (72, 44)), ((46, 64), (66, 70)), ((44, 78), (74, 90))):
    d.line(sc([a, b]), fill=OL, width=int(2.6 * S)); d.line(sc([a, b]), fill=ROPE, width=int(1.2 * S))
# the basket on its side: we see its floor as a box with its open mouth to the right
d.polygon(sc([(8, 48), (44, 42), (50, 98), (12, 106)]), fill=WICKER, outline=OL, width=3 * S)
for k in range(1, 6):
    t = k / 6
    d.line(sc([(8 + 4 * t, 48 + 58 * t), (44 + 6 * t, 42 + 56 * t)]), fill=WICKER2, width=int(1.4 * S))
for k in range(1, 4):
    t = k / 4
    d.line(sc([(8 + 36 * t, 48 - 6 * t), (12 + 38 * t, 106 - 8 * t)]), fill=WICKER2, width=int(1.4 * S))
# sandbags hung on it
for (x, y) in ((18, 112), (36, 110)):
    d.line(sc([(x, y - 10), (x, y - 4)]), fill=OL, width=S)
    d.ellipse(sc([(x - 6, y - 5), (x + 6, y + 6)]), fill=SAND, outline=OL, width=2 * S)
# the brass compass fallen out
d.ellipse(sc([(54, 104), (70, 116)]), fill=BRASS, outline=OL, width=2 * S)
d.ellipse(sc([(57, 106), (67, 114)]), fill=(236, 232, 214, 255))
d.line(sc([(60, 112), (64, 108)]), fill=(190, 50, 40, 255), width=int(1.4 * S))
save(im, 'BalloonBasket')
print('ok')
