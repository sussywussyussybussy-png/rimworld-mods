# Round 183 of the perfect cesspit: the sponge cathedral gets the divers who treat it as a church. 128x128 each.
#   VotiveOffering.png  (1x1, drawn at 1.3) a little heap of things left on a flat stone in a chapel: silver coins, a
#                       ring, a small carved fish, a shell, ribbons tied to a stick stuck upright, all gone pale with silt.
#   PilgrimCairn.png    (1x1, drawn at 1.4) a cairn of stacked stones by the west door, one added by every diver who came
#                       in, the top stone small and white.
#   python art_sponges.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (28, 26, 28, 255)
STONE, STONE2, STONE3 = (140, 136, 128, 255), (108, 104, 98, 255), (170, 166, 158, 255)
SILVER, SILVER2 = (214, 214, 220, 255), (160, 160, 170, 255)
GOLD = (226, 188, 80, 255)
WOOD, WOOD2 = (150, 112, 72, 255), (110, 80, 50, 255)
RIBBONS = ((200, 70, 70, 255), (70, 120, 200, 255), (230, 200, 90, 255))
SHELL, SHELL2 = (240, 214, 196, 255), (210, 170, 150, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def coin(d, x, y, r=5.5):
    d.ellipse(sc([(x - r, y - r * 0.55), (x + r, y + r * 0.55)]), fill=SILVER, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.3), (x + r * 0.2, y + r * 0.05)]), fill=(240, 240, 246, 255))


# ---------------------------------------------------------------- the offering
im, d = canvas()
rnd = random.Random(6)
d.ellipse(sc([(10, 98), (118, 122)]), fill=(20, 18, 18, 90))
slab = [(12, 90), (26, 74), (66, 70), (110, 76), (118, 94), (96, 108), (34, 108)]                # the flat stone
d.polygon(sc(slab), fill=STONE, outline=OL, width=3 * S)
d.polygon(sc([(12, 90), (118, 94), (96, 108), (34, 108)]), fill=STONE2)
d.polygon(sc(slab), outline=OL, width=3 * S)
# the ribbon stick, stuck upright at the back
d.line(sc([(84, 76), (88, 14)]), fill=OL, width=int(5 * S))
d.line(sc([(84, 76), (88, 14)]), fill=WOOD, width=int(3 * S))
for k, col in enumerate(RIBBONS):
    y = 20 + k * 9
    tail = [(88, y), (96 + k * 2, y + 4), (104 + k * 3, y + 2), (110 + k * 2, y + 10)]
    d.line(sc(tail), fill=OL, width=int(4.6 * S), joint='curve')
    d.line(sc(tail), fill=col, width=int(2.8 * S), joint='curve')
# the carved fish
fish = [(26, 78), (38, 70), (54, 72), (62, 78), (70, 72), (70, 86), (62, 80), (54, 86), (38, 88)]
d.polygon(sc(fish), fill=WOOD, outline=OL, width=2 * S)
d.ellipse(sc([(32, 76), (36, 80)]), fill=OL)
d.line(sc([(44, 74), (46, 86)]), fill=WOOD2, width=S)
# the shell
d.pieslice(sc([(70, 74), (96, 100)]), 180, 360, fill=SHELL, outline=OL, width=2 * S)
for k in range(5):
    a = math.radians(190 + k * 40)
    d.line(sc([(83, 87), (83 + 12 * math.cos(a), 87 + 12 * math.sin(a))]), fill=SHELL2, width=S)
# coins, and a gold ring among them
for x, y in ((30, 96), (42, 94), (52, 98), (64, 96), (40, 100), (74, 100), (58, 92)):
    coin(d, x + rnd.uniform(-1, 1), y + rnd.uniform(-1, 1))
d.ellipse(sc([(86, 92), (100, 100)]), outline=OL, width=int(3.6 * S))
d.ellipse(sc([(86, 92), (100, 100)]), outline=GOLD, width=int(2 * S))
save(im, 'VotiveOffering')

# ---------------------------------------------------------------- the cairn
im, d = canvas()
rnd = random.Random(11)
d.ellipse(sc([(14, 104), (114, 124)]), fill=(20, 18, 18, 100))
layers = [(64, 108, 44, 12), (62, 92, 38, 11), (66, 76, 32, 10), (62, 61, 26, 9), (65, 47, 20, 8), (63, 35, 15, 7), (64, 24, 10, 6)]
for i, (cx, cy, w, h) in enumerate(layers):
    n = max(1, int(w / 13))
    for k in range(n):
        x0 = cx - w + k * (2 * w / n) + rnd.uniform(-1, 1)
        x1 = x0 + 2 * w / n + rnd.uniform(0, 3)
        col = (STONE, STONE3, STONE2)[(i + k) % 3]
        d.rounded_rectangle(sc([(x0, cy - h), (x1, cy + h)]), radius=int(h * 0.8 * S), fill=col, outline=OL, width=int(2.4 * S))
        d.line(sc([(x0 + 4, cy - h + 3), (x1 - 6, cy - h + 3)]), fill=(196, 192, 184, 255), width=int(1.4 * S))
d.ellipse(sc([(58, 8), (70, 18)]), fill=(240, 238, 230, 255), outline=OL, width=2 * S)             # the white top stone
save(im, 'PilgrimCairn')
print('ok')
