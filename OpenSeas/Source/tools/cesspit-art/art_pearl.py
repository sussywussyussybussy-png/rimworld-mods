# Round 187 of the perfect cesspit: the pearl beds get the pearl farmers' gear. 128x128 each.
#   ShuckingBench.png  (2x1, drawn at 2.6: it fills the middle band) a low plank bench beside a worked bed, an opening knife
#                      stuck in it, a heap of opened clam shells at one end, a wooden bowl of little seed pearls at the
#                      other, a rag.
#   SeedTrays.png      (1x1, drawn at 1.4) a rack of three slatted wooden trays on short legs, netting over them, little
#                      young clams in rows on each, a few open.
#   python art_pearl.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (30, 26, 24, 255)
WOOD, WOOD2, WOOD3 = (146, 112, 74, 255), (108, 80, 52, 255), (176, 140, 98, 255)
SHELL, SHELL2, SHELL3 = (206, 198, 186, 255), (160, 150, 140, 255), (236, 230, 222, 255)
NACRE, NACRE2 = (220, 232, 240, 255), (190, 206, 222, 255)
PEARL = (248, 244, 236, 255)
STEEL, STEEL2 = (190, 194, 202, 255), (130, 134, 142, 255)
NET = (220, 214, 190, 255)
RAG = (180, 80, 70, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def half_shell(d, x, y, r, ang, rnd):
    pts = []
    for k in range(13):
        a = ang + math.radians(-80 + k * 160 / 12)
        rr = r * (1 + rnd.uniform(-0.06, 0.06))
        pts.append((x + rr * math.cos(a), y + rr * 0.7 * math.sin(a)))
    pts.append((x, y))
    d.polygon(sc(pts), fill=SHELL, outline=OL, width=int(1.8 * S))
    inner = [(x + (px - x) * 0.7, y + (py - y) * 0.7) for px, py in pts[1:-2]] + [(x, y)]
    d.polygon(sc(inner), fill=NACRE)
    d.line(sc([(x, y), ((pts[6][0] + x) / 2, (pts[6][1] + y) / 2)]), fill=NACRE2, width=S)


# ---------------------------------------------------------------- the shucking bench
im, d = canvas()
rnd = random.Random(3)
d.ellipse(sc([(4, 84), (124, 100)]), fill=(20, 18, 16, 100))
for x in (16, 108):                                                                             # the legs
    d.rectangle(sc([(x - 4, 66), (x + 4, 90)]), fill=WOOD2, outline=OL, width=2 * S)
d.polygon(sc([(4, 56), (124, 52), (124, 66), (4, 70)]), fill=WOOD, outline=OL, width=3 * S)    # the plank top, seen a little from above
d.line(sc([(6, 62), (122, 58)]), fill=WOOD2, width=int(1.4 * S))
d.line(sc([(6, 58), (122, 54)]), fill=WOOD3, width=int(1.2 * S))
# the opened shells heaped at the left end
for k in range(7):
    half_shell(d, 14 + rnd.uniform(0, 22), 48 + rnd.uniform(-6, 6), rnd.uniform(7, 10), rnd.uniform(0, 6.28), rnd)
# the knife stuck in the plank
d.polygon(sc([(56, 58), (60, 58), (66, 34), (63, 33)]), fill=STEEL, outline=OL, width=int(1.6 * S))
d.rectangle(sc([(62, 24), (70, 34)]), fill=WOOD2, outline=OL, width=int(1.6 * S))
# the rag
d.polygon(sc([(74, 56), (90, 52), (94, 58), (80, 62)]), fill=RAG, outline=OL, width=int(1.6 * S))
# the bowl of seed pearls at the right end
d.chord(sc([(96, 36), (122, 60)]), 0, 180, fill=WOOD3, outline=OL, width=2 * S)
d.ellipse(sc([(96, 42), (122, 52)]), fill=WOOD2, outline=OL, width=2 * S)
for k in range(9):
    x, y = rnd.uniform(100, 118), rnd.uniform(43, 50)
    d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=PEARL, outline=(150, 150, 150, 255), width=S)
save(im, 'ShuckingBench')

# ---------------------------------------------------------------- the seed trays
im, d = canvas()
rnd = random.Random(9)
d.ellipse(sc([(10, 102), (118, 124)]), fill=(20, 18, 16, 100))
for x in (18, 108):                                                                             # the frame's posts
    d.rectangle(sc([(x - 4, 22), (x + 4, 112)]), fill=WOOD2, outline=OL, width=2 * S)
for k, y in enumerate((30, 58, 86)):                                                             # three trays
    d.polygon(sc([(12, y + 14), (116, y + 14), (110, y), (18, y)]), fill=WOOD, outline=OL, width=2 * S)
    for x in range(22, 110, 8):                                                                 # the slats
        d.line(sc([(x, y + 1), (x - 2, y + 13)]), fill=WOOD2, width=S)
    for j in range(7):                                                                          # the young clams in a row
        cx = 26 + j * 12 + rnd.uniform(-1, 1)
        cy = y + 7
        if rnd.random() < 0.2:
            half_shell(d, cx, cy, 5, -1.57, rnd)
        else:
            d.ellipse(sc([(cx - 5, cy - 3.5), (cx + 5, cy + 3.5)]), fill=SHELL, outline=OL, width=int(1.4 * S))
            d.line(sc([(cx - 4.5, cy), (cx + 4.5, cy)]), fill=SHELL2, width=S)
    for x in range(16, 114, 6):                                                                 # the netting over it
        d.line(sc([(x, y - 2), (x + 6, y + 14)]), fill=NET + (0,) if False else NET, width=1 * S // 2 or 1)
    d.line(sc([(14, y - 1), (114, y - 1)]), fill=NET, width=S)
save(im, 'SeedTrays')
print('ok')
