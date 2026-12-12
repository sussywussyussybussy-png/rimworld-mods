# Round 186 of the perfect cesspit: the kraken's garden gets the kraken's collecting and the people who come for its
# ink. 128x128 each.
#   KrakenHoard.png  (1x1, drawn at 1.3) shiny things laid out in an arc at a hole's edge, the way an octopus lays out
#                    its garden: shells, silver coins, a spoon, a brass button, a sextant's mirror, a bottle stopper.
#   InkPots.png      (1x1, drawn at 1.3) a row of little stoppered clay pots in a rope sling, black ink run down the
#                    side of one, a long-handled squeeze-ladle with black on its bowl.
#   python art_kraken.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (26, 22, 26, 255)
SILVER, SILVER2 = (210, 212, 220, 255), (150, 152, 162, 255)
BRASS, BRASS2 = (210, 166, 70, 255), (160, 118, 44, 255)
SHELL, SHELL2, SHELL3 = (240, 214, 196, 255), (206, 164, 146, 255), (250, 236, 226, 255)
NACRE = (200, 220, 230, 255)
CLAY, CLAY2, CLAY3 = (170, 104, 70, 255), (132, 76, 50, 255), (200, 140, 100, 255)
INK = (20, 18, 30, 255)
ROPE = (196, 170, 120, 255)
WOOD = (140, 104, 66, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


# ---------------------------------------------------------------- the hoard
im, d = canvas()
rnd = random.Random(8)
# laid in an arc, as round the lip of a hole (the hole's edge drawn dark at the bottom right)
d.ellipse(sc([(12, 40), (116, 120)]), fill=(30, 26, 34, 60))
items = []
for k in range(9):
    a = math.radians(170 + k * 25)
    items.append((64 + 40 * math.cos(a), 78 + 28 * math.sin(a)))
def coin(x, y, r=8):
    d.ellipse(sc([(x - r, y - r * 0.6), (x + r, y + r * 0.6)]), fill=SILVER, outline=OL, width=int(1.6 * S))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.35), (x + r * 0.15, y)]), fill=(240, 242, 248, 255))
def scallop(x, y, r=15):
    d.pieslice(sc([(x - r, y - r), (x + r, y + r)]), 200, 340, fill=SHELL, outline=OL, width=2 * S)
    for k in range(5):
        a = math.radians(210 + k * 30)
        d.line(sc([(x, y), (x + r * 0.9 * math.cos(a), y + r * 0.9 * math.sin(a))]), fill=SHELL2, width=S)
    d.rectangle(sc([(x - 3, y - 1), (x + 3, y + 3)]), fill=SHELL2, outline=OL, width=S)
def spoon(x, y):
    d.line(sc([(x - 14, y + 6), (x + 4, y - 2)]), fill=OL, width=int(4 * S))
    d.line(sc([(x - 14, y + 6), (x + 4, y - 2)]), fill=SILVER, width=int(2.2 * S))
    d.ellipse(sc([(x + 2, y - 9), (x + 16, y + 1)]), fill=SILVER, outline=OL, width=int(1.8 * S))
    d.ellipse(sc([(x + 5, y - 7), (x + 10, y - 3)]), fill=(240, 242, 248, 255))
def button(x, y):
    d.ellipse(sc([(x - 6, y - 6), (x + 6, y + 6)]), fill=BRASS, outline=OL, width=int(1.8 * S))
    for dx, dy in ((-2, -2), (2, -2), (-2, 2), (2, 2)):
        d.ellipse(sc([(x + dx - 1, y + dy - 1), (x + dx + 1, y + dy + 1)]), fill=BRASS2)
def mirror(x, y):
    d.polygon(sc([(x - 9, y - 6), (x + 9, y - 8), (x + 10, y + 6), (x - 8, y + 8)]), fill=NACRE, outline=OL, width=2 * S)
    d.line(sc([(x - 5, y - 2), (x + 3, y - 4)]), fill=(250, 255, 255, 255), width=int(1.6 * S))
def stopper(x, y):
    d.ellipse(sc([(x - 7, y - 5), (x + 7, y + 5)]), fill=(120, 170, 140, 255), outline=OL, width=int(1.8 * S))
    d.ellipse(sc([(x - 3, y - 3), (x + 1, y)]), fill=(200, 236, 214, 255))
def snail(x, y):
    d.ellipse(sc([(x - 9, y - 7), (x + 9, y + 7)]), fill=SHELL3, outline=OL, width=2 * S)
    d.arc(sc([(x - 6, y - 5), (x + 4, y + 4)]), 0, 300, fill=SHELL2, width=int(1.6 * S))
    d.arc(sc([(x - 3, y - 2), (x + 1, y + 2)]), 0, 300, fill=SHELL2, width=S)
makers = [scallop, coin, spoon, coin, button, mirror, scallop, stopper, snail]
for (x, y), f in zip(items, makers):
    f(x, y)
coin(56, 84, 5); coin(72, 76, 5)                                                                # a couple more, inside the arc
save(im, 'KrakenHoard')

# ---------------------------------------------------------------- the ink pots
im, d = canvas()
d.ellipse(sc([(8, 98), (120, 122)]), fill=(20, 18, 22, 100))
d.ellipse(sc([(70, 102), (100, 114)]), fill=INK)                                                # a spill
for k, (cx, h) in enumerate(((28, 40), (54, 46), (80, 42), (104, 36))):
    by = 108
    top = by - h
    body = [(cx - 8, top + 6), (cx - 13, top + h * 0.4), (cx - 11, by), (cx + 11, by), (cx + 13, top + h * 0.4), (cx + 8, top + 6)]
    d.polygon(sc(body), fill=CLAY, outline=OL, width=3 * S)
    d.polygon(sc([(cx + 3, top + 6), (cx + 8, top + 6), (cx + 13, top + h * 0.4), (cx + 11, by), (cx + 4, by)]), fill=CLAY2)
    d.line(sc([(cx - 9, top + h * 0.4), (cx - 8, by - 6)]), fill=CLAY3, width=int(1.8 * S))
    d.polygon(sc(body), outline=OL, width=3 * S)
    d.rectangle(sc([(cx - 6, top), (cx + 6, top + 7)]), fill=(150, 116, 76, 255), outline=OL, width=2 * S)   # the stopper
    if k == 2:                                                                                  # ink run down the side
        d.line(sc([(cx - 2, top + 6), (cx - 3, top + 22), (cx - 1, top + 30)]), fill=INK, width=int(3.4 * S), joint='curve')
        d.ellipse(sc([(cx - 4, top + 28), (cx + 1, top + 33)]), fill=INK)
# the rope sling round them
d.line(sc([(14, 86), (118, 86)]), fill=OL, width=int(4 * S))
d.line(sc([(14, 86), (118, 86)]), fill=ROPE, width=int(2.4 * S))
# the ladle
d.line(sc([(30, 118), (118, 98)]), fill=OL, width=int(5 * S))
d.line(sc([(30, 118), (118, 98)]), fill=WOOD, width=int(3 * S))
d.ellipse(sc([(8, 110), (32, 126)]), fill=(120, 120, 128, 255), outline=OL, width=2 * S)
d.ellipse(sc([(12, 113), (28, 123)]), fill=INK)
save(im, 'InkPots')
print('ok')
