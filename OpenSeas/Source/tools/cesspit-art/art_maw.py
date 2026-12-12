# Round 195 of the perfect cesspit: the black maw gets what it has swallowed and who came for its teeth. 128x128.
#   SwallowedSkiff.png (1x1, drawn at 1.5) the front half of a small clinker boat, bitten off clean, lying bow-up in the
#                      warm water with its oars still in the rowlocks and a broken thwart.
#   ToothTackle.png    (1x1, drawn at 1.4) a tripod of poles over the stub of a pulled tooth, a block and tackle hanging
#                      from it with the chain still round a chunk of the tooth, a pair of great tongs on the floor.
#   python art_maw.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (24, 20, 22, 255)
WOOD, WOOD2, WOOD3 = (142, 104, 64, 255), (104, 74, 46, 255), (176, 138, 92, 255)
PAINT = (64, 110, 140, 255)
IRON, IRON2 = (86, 88, 98, 255), (140, 144, 156, 255)
TOOTH, TOOTH2 = (236, 226, 200, 255), (196, 180, 146, 255)
ROPE = (204, 178, 120, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def stick(d, a, b, w, col):
    d.line(sc([a, b]), fill=OL, width=int((w + 2.6) * S))
    d.line(sc([a, b]), fill=col, width=int(w * S))


# ---------------------------------------------------------------- the skiff
im, d = canvas()
d.ellipse(sc([(10, 98), (118, 124)]), fill=(10, 8, 10, 100))
# the oars, out to either side
stick(d, (30, 74), (4, 106), 3, WOOD3)
d.polygon(sc([(2, 98), (10, 106), (4, 118), (-2, 110)]), fill=WOOD3, outline=OL, width=2 * S)
stick(d, (98, 70), (124, 96), 3, WOOD3)
d.polygon(sc([(118, 88), (128, 94), (126, 106), (118, 100)]), fill=WOOD3, outline=OL, width=2 * S)
# the hull: a bow up at the top, the bitten-off stern ragged at the bottom
hull = [(64, 12), (88, 40), (100, 70), (96, 100), (88, 96), (80, 104), (70, 96), (60, 106), (50, 96), (40, 102), (30, 96), (26, 70), (38, 40)]
d.polygon(sc(hull), fill=PAINT, outline=OL, width=3 * S)
inner = [(64, 22), (82, 44), (90, 70), (86, 92), (42, 92), (36, 70), (44, 44)]
d.polygon(sc(inner), fill=WOOD, outline=OL, width=2 * S)
for f in (0.35, 0.7):                                                                       # the planks, following the sides
    d.line(sc([(64, 22 + 10 * f), (44 + 14 * f, 44 + 4 * f), (36 + 14 * f, 70), (42 + 10 * f, 92)]), fill=WOOD2, width=S, joint='curve')
    d.line(sc([(64, 22 + 10 * f), (84 - 14 * f, 44 + 4 * f), (90 - 14 * f, 70), (86 - 10 * f, 92)]), fill=WOOD2, width=S, joint='curve')
stick(d, (38, 62), (90, 62), 4, WOOD3)                                                       # a thwart
d.polygon(sc([(40, 82), (58, 82), (52, 88), (40, 88)]), fill=WOOD3, outline=OL, width=2 * S)   # the broken one
for x in (34, 94):
    d.ellipse(sc([(x - 3, 70), (x + 3, 76)]), fill=IRON, outline=OL, width=S)
# the splintered edge
for x in range(30, 96, 7):
    d.line(sc([(x, 96 + (x % 3) * 2), (x + 3, 104 - (x % 2) * 4)]), fill=WOOD3, width=int(1.6 * S))
save(im, 'SwallowedSkiff')

# ---------------------------------------------------------------- the tackle
im, d = canvas()
d.ellipse(sc([(8, 100), (120, 124)]), fill=(10, 8, 10, 100))
apex = (64, 14)
for foot in ((18, 112), (110, 110), (70, 120)):
    stick(d, foot, apex, 4.2, WOOD)
d.ellipse(sc([(58, 8), (70, 20)]), fill=ROPE, outline=OL, width=2 * S)                       # the lashing at the top
# the block and the chain down to the tooth chunk
d.rectangle(sc([(58, 26), (70, 42)]), fill=IRON, outline=OL, width=2 * S)
d.ellipse(sc([(60, 28), (68, 36)]), fill=IRON2, outline=OL, width=S)
for k in range(6):
    y = 46 + k * 6
    if k % 2 == 0:
        d.ellipse(sc([(61, y - 3), (67, y + 3)]), outline=OL, width=int(2.6 * S))
        d.ellipse(sc([(61, y - 3), (67, y + 3)]), outline=IRON2, width=S)
    else:
        stick(d, (64, y - 2), (64, y + 2), 1.4, IRON2)
d.line(sc([(70, 34), (90, 80), (96, 104)]), fill=OL, width=int(3.4 * S))                    # the hauling rope, slack
d.line(sc([(70, 34), (90, 80), (96, 104)]), fill=ROPE, width=int(1.8 * S))
# the pulled fang hanging from the chain: roots up in the chain's loop, the point curving down
d.polygon(sc([(52, 78), (58, 86), (64, 80), (70, 86), (76, 78), (78, 92), (72, 106), (60, 112), (66, 104), (58, 92)]), fill=TOOTH, outline=OL, width=3 * S)
d.polygon(sc([(70, 88), (78, 92), (72, 106), (64, 110), (68, 100)]), fill=TOOTH2)
d.line(sc([(55, 84), (75, 84)]), fill=IRON, width=int(2.6 * S))
# its stub in the floor
d.ellipse(sc([(76, 104), (108, 116)]), fill=TOOTH2, outline=OL, width=2 * S)
d.ellipse(sc([(84, 106), (100, 112)]), fill=(90, 40, 40, 255))
# the tongs
stick(d, (14, 92), (44, 116), 2.6, IRON)
stick(d, (14, 104), (44, 112), 2.6, IRON)
save(im, 'ToothTackle')
print('ok')
