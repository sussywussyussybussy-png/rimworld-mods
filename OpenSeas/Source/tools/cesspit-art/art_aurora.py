# Round 175 of the perfect cesspit: the aurora shelf's ring of bare rocks becomes the watchers' tally stones, and the ice
# patches get the jars they caught the glow in. 128x128 each.
#   TallyStone.png  (1x1, drawn at 1.4) a tall grey standing stone, slate, scored down one face with rows of notches,
#                   one for every night of lights, the notches rubbed with green.
#   LightJars.png   (1x1, drawn at 1.3) three stoppered jars of different sizes on the ice, each holding a little of the
#                   floor's green glow, a soft halo round them.
#   python art_aurora.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (28, 30, 34, 255)
SLATE, SLATE2, SLATE3 = (112, 118, 126, 255), (86, 92, 100, 255), (138, 144, 150, 255)
GREEN, GREEN2 = (110, 240, 160, 255), (60, 170, 110, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


# ---------------------------------------------------------------- the tally stone
im, d = canvas()
rnd = random.Random(4)
d.ellipse(sc([(26, 104), (104, 124)]), fill=(20, 22, 26, 100))                                   # its shadow
body = [(42, 116), (38, 70), (42, 30), (54, 10), (70, 8), (84, 22), (90, 60), (88, 116)]
d.polygon(sc(body), fill=SLATE, outline=OL, width=3 * S)
d.polygon(sc([(70, 8), (84, 22), (90, 60), (88, 116), (76, 116), (78, 60), (72, 20)]), fill=SLATE2)   # the shaded side
d.polygon(sc([(42, 30), (54, 10), (62, 12), (52, 34)]), fill=SLATE3)                              # light on the top
d.polygon(sc(body), outline=OL, width=3 * S)
d.line(sc([(76, 116), (78, 60), (72, 20), (70, 8)]), fill=OL, width=int(1.5 * S))
# the notches: rows of four strokes and a slash through, rubbed green
y = 34
for row in range(6):
    x0 = 46 + rnd.uniform(-1, 1)
    n = 5 if row < 5 else 3
    for k in range(n):
        if k < 4:
            d.line(sc([(x0 + k * 5, y), (x0 + k * 5 - 1, y + 9)]), fill=OL, width=int(2.4 * S))
            d.line(sc([(x0 + k * 5, y + 1), (x0 + k * 5 - 1, y + 8)]), fill=GREEN2, width=int(1.2 * S))
        else:
            d.line(sc([(x0 - 2, y + 7), (x0 + 18, y + 1)]), fill=OL, width=int(2.4 * S))
            d.line(sc([(x0 - 1, y + 6), (x0 + 17, y + 2)]), fill=GREEN, width=int(1.2 * S))
    y += 13
for k in range(5):                                                                              # lichen at the foot
    x = rnd.uniform(44, 84)
    d.ellipse(sc([(x - 4, 106 + rnd.uniform(-3, 3)), (x + 4, 112 + rnd.uniform(-3, 3))]), fill=(150, 170, 110, 255))
save(im, 'TallyStone')

# ---------------------------------------------------------------- the light jars
im, d = canvas()
glow = Image.new('RGBA', im.size, (0, 0, 0, 0))
gd = ImageDraw.Draw(glow)
gd.ellipse(sc([(14, 30), (114, 118)]), fill=(110, 240, 160, 110))
glow = glow.filter(ImageFilter.GaussianBlur(14 * S))
im.alpha_composite(glow)
d = ImageDraw.Draw(im)
d.ellipse(sc([(20, 96), (110, 120)]), fill=(200, 230, 240, 120))                                 # the ice under them
d.ellipse(sc([(24, 100), (106, 118)]), fill=(20, 40, 40, 70))
for (cx, by, w, h) in ((44, 110, 26, 46), (80, 112, 22, 36), (62, 116, 16, 26)):
    x0, x1, top = cx - w / 2, cx + w / 2, by - h
    d.rounded_rectangle(sc([(x0, top + 6), (x1, by)]), radius=6 * S, fill=(150, 200, 190, 150), outline=OL, width=int(2.6 * S))
    d.rounded_rectangle(sc([(x0 + 3, top + h * 0.35), (x1 - 3, by - 3)]), radius=4 * S, fill=GREEN)   # the glow inside
    d.rounded_rectangle(sc([(x0 + 5, top + h * 0.55), (x1 - 5, by - 5)]), radius=3 * S, fill=(200, 255, 220, 255))
    d.rectangle(sc([(cx - w * 0.3, top), (cx + w * 0.3, top + 7)]), fill=(150, 108, 66, 255), outline=OL, width=2 * S)   # the cork
    d.line(sc([(x0 + 4, top + 10), (x0 + 4, top + h * 0.5)]), fill=(240, 255, 250, 200), width=int(1.6 * S))     # shine
    d.rounded_rectangle(sc([(x0, top + 6), (x1, by)]), radius=6 * S, outline=OL, width=int(2.6 * S))
save(im, 'LightJars')
print('ok')
