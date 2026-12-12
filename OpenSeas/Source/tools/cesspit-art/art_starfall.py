# Round 191 of the perfect cesspit: the fallen stars get the people who came for them. 128x128.
#   HaulingSledge.png (1x1, drawn at 1.4) a low wooden sledge with iron-shod runners, loaded with broken lumps of
#                     star-iron, black with silver pitting and a faint gold light in the cracks, its rope trailing.
#   WishCairn.png     (1x1, drawn at 1.3) a cairn of small flat stones stacked on a crater's lip, scraps of cloth with
#                     wishes on them weighted under the stones, coins left on the top one.
#   python art_starfall.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (24, 24, 30, 255)
WOOD, WOOD2, WOOD3 = (132, 98, 64, 255), (98, 72, 46, 255), (164, 128, 88, 255)
IRON, IRON2, IRON3 = (54, 56, 66, 255), (90, 94, 108, 255), (170, 178, 196, 255)
GLOW = (255, 214, 130, 255)
SLATE, SLATE2, SLATE3 = (112, 116, 128, 255), (84, 88, 100, 255), (150, 154, 166, 255)
CLOTHS = ((196, 70, 64, 255), (226, 196, 90, 255), (90, 140, 200, 255), (236, 232, 220, 255))
COIN, COIN2 = (214, 216, 224, 255), (226, 186, 80, 255)
ROPE = (196, 170, 118, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def lump(d, rnd, cx, cy, r):
    pts = []
    for k in range(7):
        a = k / 7 * 6.283 + rnd.uniform(-0.3, 0.3)
        rr = r * rnd.uniform(0.75, 1.1)
        pts.append((cx + rr * __import__('math').cos(a), cy + rr * 0.8 * __import__('math').sin(a)))
    d.polygon(sc(pts), fill=IRON, outline=OL, width=2 * S)
    d.polygon(sc([pts[4], pts[5], (cx, cy - r * 0.1)]), fill=IRON2)
    for k in range(2):
        x, y = cx + rnd.uniform(-r * 0.6, r * 0.6), cy + rnd.uniform(-r * 0.1, r * 0.5)
        d.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=IRON3)
    x0, y0 = cx - r * 0.55, cy + rnd.uniform(-r * 0.5, -r * 0.1)
    crack = [(x0, y0), (x0 + r * 0.3, y0 + r * 0.25), (x0 + r * 0.55, y0 + r * 0.05), (x0 + r * 0.9, y0 + r * 0.4)]
    d.line(sc(crack), fill=OL, width=int(2.6 * S))
    d.line(sc(crack), fill=GLOW, width=int(1.3 * S))


# ---------------------------------------------------------------- the sledge
im, d = canvas()
rnd = random.Random(11)
d.ellipse(sc([(6, 100), (122, 124)]), fill=(10, 10, 16, 100))
d.line(sc([(4, 70), (20, 92), (12, 108)]), fill=OL, width=int(3.4 * S), joint='curve')     # the rope trailing
d.line(sc([(4, 70), (20, 92), (12, 108)]), fill=ROPE, width=int(1.8 * S), joint='curve')
for y in (104, 112):                                                                       # the runners, curled up at the front
    d.line(sc([(26, y - 6), (24, y - 12), (30, y - 2), (112, y - 6)]), fill=OL, width=int(6 * S), joint='curve')
    d.line(sc([(26, y - 6), (24, y - 12), (30, y - 2), (112, y - 6)]), fill=IRON2, width=int(3.4 * S), joint='curve')
d.polygon(sc([(22, 86), (116, 78), (118, 98), (26, 106)]), fill=WOOD, outline=OL, width=3 * S)   # the bed
for t in (0.25, 0.5, 0.75):
    x = 22 + 94 * t
    d.line(sc([(x, 86 - 8 * t), (x + 2, 106 - 8 * t)]), fill=WOOD2, width=int(1.6 * S))
d.line(sc([(20, 86), (20, 94)]), fill=OL, width=int(4 * S))
for (cx, cy, r) in ((44, 80, 15), (80, 76, 17), (106, 80, 10), (62, 62, 12), (94, 58, 9)):
    lump(d, rnd, cx, cy, r)
save(im, 'HaulingSledge')

# ---------------------------------------------------------------- the cairn
im, d = canvas()
rnd = random.Random(4)
d.ellipse(sc([(14, 104), (114, 124)]), fill=(10, 10, 16, 100))
stones = [(64, 108, 44, 10), (62, 94, 38, 9), (66, 81, 31, 8), (63, 69, 25, 7), (65, 58, 19, 6), (64, 48, 14, 5)]
cloth_at = (1, 3)
for k, (cx, cy, w, h) in enumerate(stones):
    dx = rnd.uniform(-2, 2)
    d.ellipse(sc([(cx + dx - w, cy - h), (cx + dx + w, cy + h)]), fill=SLATE, outline=OL, width=int(2.6 * S))
    d.chord(sc([(cx + dx - w + 3, cy - h + 2), (cx + dx + w - 3, cy + h - 2)]), 190, 300, fill=SLATE3)
    d.chord(sc([(cx + dx - w, cy - h), (cx + dx + w, cy + h)]), 20, 160, fill=SLATE2)
    d.ellipse(sc([(cx + dx - w, cy - h), (cx + dx + w, cy + h)]), outline=OL, width=int(2.6 * S))
for k, (cx, cy, w, h) in enumerate(stones):
    if k in cloth_at:                                                                       # a scrap tucked under, hanging out
        col = CLOTHS[k % len(CLOTHS)]
        side = -1 if k == 1 else 1
        x = cx + side * (w * 0.85)
        d.polygon(sc([(x - 6 * side, cy + 2), (x + 8 * side, cy + 2), (x + 12 * side, cy + 18), (x + 2 * side, cy + 16)]), fill=col, outline=OL, width=2 * S)
        d.line(sc([(x + 2 * side, cy + 8), (x + 7 * side, cy + 8)]), fill=OL, width=S)
        d.line(sc([(x + 3 * side, cy + 12), (x + 8 * side, cy + 11)]), fill=OL, width=S)
# a third scrap, and the coins on top
d.polygon(sc([(40, 88), (28, 84), (22, 98), (34, 100)]), fill=CLOTHS[2], outline=OL, width=2 * S)
for (x, y, col) in ((58, 44, COIN), (66, 42, COIN2), (71, 46, COIN)):
    d.ellipse(sc([(x - 4, y - 2.4), (x + 4, y + 2.4)]), fill=col, outline=OL, width=int(1.4 * S))
save(im, 'WishCairn')
print('ok')
