# Round 182 of the perfect cesspit: the brine lake gets the people who use it, the salt rakers on its beach and the
# picklers on its jetty. 128x128 each.
#   SaltRakings.png   (1x1, drawn at 1.4) a heap of grey-white salt raked up off the crust at the lake's edge, with a
#                     wooden rake stuck in it and the rake marks round its foot.
#   PickleCrocks.png  (1x1, drawn at 1.3) three stoneware crocks with wooden lids weighted with stones, lashed together,
#                     brine-white tide marks on them, a rope from the handles to let them down into the brine.
#   python art_brinelake.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (28, 26, 30, 255)
SALT, SALT2, SALT3 = (226, 226, 222, 255), (186, 188, 190, 255), (250, 250, 248, 255)
WOOD, WOOD2, WOOD3 = (140, 104, 66, 255), (104, 76, 48, 255), (170, 132, 90, 255)
CROCK, CROCK2, CROCK3 = (164, 128, 92, 255), (124, 94, 66, 255), (196, 160, 120, 255)
GLAZE = (96, 70, 50, 255)
STONE, STONE2 = (130, 128, 124, 255), (96, 94, 90, 255)
ROPE = (196, 170, 120, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


# ---------------------------------------------------------------- the salt rakings
im, d = canvas()
rnd = random.Random(5)
for k in range(7):                                                                              # the rake marks round its foot
    y = 98 + k * 3.5
    d.arc(sc([(6 + k, y - 10), (122 - k, y + 10)]), 10, 170, fill=SALT2, width=int(1.4 * S))
heap = [(14, 104), (24, 86), (38, 66), (54, 48), (66, 42), (80, 50), (96, 70), (108, 88), (116, 104), (90, 112), (40, 112)]
d.polygon(sc(heap), fill=SALT, outline=OL, width=3 * S)
d.polygon(sc([(66, 42), (80, 50), (96, 70), (108, 88), (116, 104), (90, 112), (72, 110), (78, 80)]), fill=SALT2)
d.polygon(sc([(38, 66), (54, 48), (66, 42), (60, 60), (44, 76)]), fill=SALT3)
for k in range(30):                                                                             # grains and crystals
    x, y = rnd.uniform(26, 104), rnd.uniform(56, 108)
    d.rectangle(sc([(x, y), (x + 1.6, y + 1.6)]), fill=(SALT3, SALT2, (160, 162, 166, 255))[k % 3])
d.polygon(sc(heap), outline=OL, width=3 * S)
# the rake stuck in it
d.line(sc([(58, 60), (108, 8)]), fill=OL, width=int(6 * S))
d.line(sc([(58, 60), (108, 8)]), fill=WOOD3, width=int(3.6 * S))
d.line(sc([(40, 56), (70, 70)]), fill=OL, width=int(6 * S))                                      # the head, half buried
d.line(sc([(40, 56), (70, 70)]), fill=WOOD, width=int(3.6 * S))
for k in range(4):
    x, y = 44 + k * 8, 58 + k * 3.7
    d.line(sc([(x, y), (x - 2, y + 7)]), fill=OL, width=int(3 * S))
    d.line(sc([(x, y), (x - 2, y + 6)]), fill=WOOD2, width=int(1.6 * S))
save(im, 'SaltRakings')

# ---------------------------------------------------------------- the pickle crocks
im, d = canvas()
d.ellipse(sc([(8, 100), (120, 124)]), fill=(20, 20, 24, 110))


def crock(cx, by, w, h):
    top = by - h
    body = [(cx - w * 0.38, top + 4), (cx - w * 0.5, top + h * 0.3), (cx - w * 0.5, by - h * 0.18), (cx - w * 0.4, by), (cx + w * 0.4, by), (cx + w * 0.5, by - h * 0.18), (cx + w * 0.5, top + h * 0.3), (cx + w * 0.38, top + 4)]
    d.polygon(sc(body), fill=CROCK, outline=OL, width=3 * S)
    d.polygon(sc([(cx + w * 0.18, top + 4), (cx + w * 0.38, top + 4), (cx + w * 0.5, top + h * 0.3), (cx + w * 0.5, by - h * 0.18), (cx + w * 0.4, by), (cx + w * 0.2, by)]), fill=CROCK2)
    d.line(sc([(cx - w * 0.36, top + h * 0.3), (cx - w * 0.36, by - h * 0.25)]), fill=CROCK3, width=int(2 * S))
    d.polygon(sc([(cx - w * 0.38, top + 4), (cx + w * 0.38, top + 4), (cx + w * 0.48, top + h * 0.26), (cx - w * 0.48, top + h * 0.26)]), fill=GLAZE)   # the glazed shoulder
    yb = by - h * 0.42                                                                         # the white tide mark of the brine
    d.line(sc([(cx - w * 0.5, yb), (cx - w * 0.2, yb + 1.5), (cx + w * 0.2, yb - 1), (cx + w * 0.5, yb + 1)]), fill=SALT3, width=int(2.4 * S), joint='curve')
    d.polygon(sc(body), outline=OL, width=3 * S)
    d.ellipse(sc([(cx - w * 0.42, top - 2), (cx + w * 0.42, top + 8)]), fill=WOOD, outline=OL, width=int(2.4 * S))   # the wooden lid
    d.ellipse(sc([(cx - w * 0.16, top - 8), (cx + w * 0.16, top + 3)]), fill=STONE, outline=OL, width=2 * S)          # the weight stone
    d.ellipse(sc([(cx - w * 0.08, top - 6), (cx + w * 0.02, top - 2)]), fill=(170, 168, 164, 255))


crock(84, 92, 40, 52)
crock(40, 96, 44, 58)
crock(70, 118, 36, 46)
# the rope from the handles, coiled off to the side
d.line(sc([(20, 70), (10, 84), (14, 100), (26, 108)]), fill=OL, width=int(4.4 * S), joint='curve')
d.line(sc([(20, 70), (10, 84), (14, 100), (26, 108)]), fill=ROPE, width=int(2.6 * S), joint='curve')
d.line(sc([(20, 70), (40, 62), (64, 58), (84, 54), (98, 60)]), fill=OL, width=int(4.4 * S), joint='curve')
d.line(sc([(20, 70), (40, 62), (64, 58), (84, 54), (98, 60)]), fill=ROPE, width=int(2.6 * S), joint='curve')
save(im, 'PickleCrocks')
print('ok')
