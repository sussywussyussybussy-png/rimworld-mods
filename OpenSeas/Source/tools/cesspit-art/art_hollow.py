# Round 194 of the perfect cesspit: the hollow moon gets the walkers who came to sample its dust. 128x128.
#   PlantedPennant.png (1x1, drawn at 1.4) a thin iron pole stood in the dust with a pennant on a crossbar, faded almost
#                      white, a ring of trodden prints round its foot.
#   SampleCase.png     (1x1, drawn at 1.3) an open wooden case of small corked jars of grey dust, each with a paper
#                      label, a little brass scoop laid across the lid.
#   python art_hollow.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (26, 26, 32, 255)
IRON, IRON2 = (110, 114, 126, 255), (160, 164, 176, 255)
PENNANT, PENNANT2 = (214, 206, 196, 255), (176, 150, 146, 255)
WOOD, WOOD2, WOOD3 = (132, 98, 64, 255), (100, 74, 48, 255), (168, 132, 90, 255)
GLASS, GLASS2 = (200, 214, 220, 220), (236, 244, 248, 255)
DUST, DUST2 = (150, 150, 156, 255), (118, 118, 126, 255)
CORK = (176, 136, 90, 255)
PAPER = (236, 228, 204, 255)
BRASS = (204, 164, 74, 255)
PRINT = (60, 60, 70, 110)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


# ---------------------------------------------------------------- the pennant
im, d = canvas()
for k in range(8):                                                                         # the trodden prints round its foot
    a = k / 8 * 6.283 + 0.3
    x, y = 60 + 34 * math.cos(a), 108 + 12 * math.sin(a)
    d.ellipse(sc([(x - 4, y - 2), (x + 4, y + 2)]), fill=PRINT)
d.ellipse(sc([(48, 104), (72, 114)]), fill=(20, 20, 26, 90))
d.ellipse(sc([(52, 104), (68, 112)]), fill=DUST2, outline=OL, width=2 * S)                 # the little heap it stands in
d.line(sc([(60, 108), (60, 12)]), fill=OL, width=int(5 * S))
d.line(sc([(60, 108), (60, 12)]), fill=IRON, width=int(2.4 * S))
d.line(sc([(60, 18), (104, 18)]), fill=OL, width=int(4.4 * S))                               # the crossbar holds it out
d.line(sc([(60, 18), (104, 18)]), fill=IRON2, width=int(2 * S))
d.polygon(sc([(62, 20), (104, 20), (100, 40), (106, 60), (62, 54)]), fill=PENNANT, outline=OL, width=3 * S)
d.polygon(sc([(62, 34), (101, 34), (100, 40), (102, 46), (62, 44)]), fill=PENNANT2)         # a faded stripe
d.ellipse(sc([(57, 8), (63, 14)]), fill=IRON2, outline=OL, width=S)
save(im, 'PlantedPennant')

# ---------------------------------------------------------------- the case
im, d = canvas()
d.ellipse(sc([(8, 100), (120, 124)]), fill=(20, 20, 26, 100))
d.polygon(sc([(18, 22), (100, 18), (104, 52), (22, 56)]), fill=WOOD2, outline=OL, width=3 * S)      # the lid, open behind
d.polygon(sc([(24, 28), (96, 24), (98, 48), (27, 51)]), fill=(180, 60, 56, 255))                  # its baize
d.line(sc([(34, 40), (84, 30)]), fill=OL, width=int(5 * S))                                       # the scoop laid on it
d.line(sc([(34, 40), (84, 30)]), fill=BRASS, width=int(2.4 * S))
d.ellipse(sc([(76, 24), (92, 36)]), fill=BRASS, outline=OL, width=2 * S)
d.polygon(sc([(14, 58), (108, 54), (112, 108), (16, 114)]), fill=WOOD, outline=OL, width=3 * S)   # the box
d.polygon(sc([(20, 62), (102, 58), (104, 78), (22, 82)]), fill=WOOD2)
for row in range(2):
    for k in range(5):
        x = 26 + k * 16 + row * 2
        y = 66 + row * 18 - k * 0.8
        d.rectangle(sc([(x, y - 14), (x + 11, y + 10)]), fill=GLASS, outline=OL, width=2 * S)
        d.rectangle(sc([(x + 1, y - 2 + (k % 3) * 2), (x + 10, y + 9)]), fill=DUST if (k + row) % 2 else DUST2)
        d.rectangle(sc([(x + 2, y - 18), (x + 9, y - 13)]), fill=CORK, outline=OL, width=S)
        d.rectangle(sc([(x + 2, y + 1), (x + 9, y + 6)]), fill=PAPER, outline=OL, width=1)
        d.line(sc([(x + 2.5, y - 12), (x + 2.5, y - 4)]), fill=GLASS2, width=S)
d.line(sc([(16, 104), (110, 100)]), fill=WOOD3, width=int(3 * S))
save(im, 'SampleCase')
print('ok')
