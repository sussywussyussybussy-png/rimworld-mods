# Round 188 of the perfect cesspit: the mirror floor gets the people who cut it and the people who come to look into it.
# Every piece stands in a pair, one on each side of the seam. 128x128 each.
#   MirrorSlabs.png  (1x1, drawn at 1.4) slabs cut out of the mirror floor at the oval's edge, stood on end and leaning
#                    together, silver-backed, each showing a slice of the dark water above; a chisel and mallet by them.
#   KneelingMat.png  (1x1, drawn at 1.3) a folded woollen mat laid on the mirror, worn in two places where someone
#                    knelt to look themselves in the eye, a shuttered lantern and a comb beside it.
#   python art_mirror.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (26, 26, 32, 255)
MIR, MIR2, MIR3 = (196, 206, 218, 255), (140, 152, 170, 255), (240, 246, 252, 255)
DARK = (46, 56, 74, 255)
BACK = (150, 150, 158, 255)
WOOD, WOOD2 = (140, 104, 66, 255), (104, 76, 48, 255)
STEEL = (170, 174, 182, 255)
WOOL, WOOL2, WOOL3 = (120, 60, 70, 255), (90, 40, 50, 255), (150, 84, 92, 255)
LANT, LANT2 = (64, 70, 76, 255), (230, 190, 100, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def slab(d, pts):
    d.polygon(sc(pts), fill=MIR, outline=OL, width=3 * S)
    (x0, y0), (x1, y1), (x2, y2), (x3, y3) = pts
    # the reflection: dark water above, a pale band
    d.polygon(sc([(x0 + (x1 - x0) * 0.1, y0 + (y1 - y0) * 0.1 + 4), (x1 - (x1 - x0) * 0.1, y1 + 4), ((x1 + x2) / 2 - 2, (y1 + y2) / 2), ((x0 + x3) / 2 + 2, (y0 + y3) / 2)]), fill=DARK)
    d.line(sc([((x0 + x3) / 2 + 3, (y0 + y3) / 2 + 6), ((x1 + x2) / 2 - 3, (y1 + y2) / 2 + 6)]), fill=MIR3, width=int(2 * S))
    d.line(sc([(x0 + 4, y0 + 8), (x0 + 8, y0 + 2)]), fill=MIR3, width=int(1.6 * S))
    d.polygon(sc(pts), outline=OL, width=3 * S)


# ---------------------------------------------------------------- the slabs
im, d = canvas()
d.ellipse(sc([(10, 104), (118, 124)]), fill=(20, 20, 26, 90))
d.polygon(sc([(64, 30), (98, 22), (100, 110), (70, 114)]), fill=BACK, outline=OL, width=3 * S)    # the back of one, silver-grey
slab(d, [(20, 34), (56, 26), (60, 112), (26, 116)])
slab(d, [(46, 18), (84, 14), (88, 112), (52, 116)])
# the chisel and mallet
d.line(sc([(84, 118), (116, 104)]), fill=OL, width=int(4 * S))
d.line(sc([(84, 118), (116, 104)]), fill=STEEL, width=int(2.4 * S))
d.line(sc([(100, 96), (122, 90)]), fill=OL, width=int(4.4 * S))
d.line(sc([(100, 96), (122, 90)]), fill=WOOD, width=int(2.6 * S))
d.rounded_rectangle(sc([(94, 84), (106, 102)]), radius=2 * S, fill=WOOD2, outline=OL, width=2 * S)
save(im, 'MirrorSlabs')

# ---------------------------------------------------------------- the kneeling mat
im, d = canvas()
mat = [(14, 60), (98, 52), (112, 98), (26, 108)]
d.polygon(sc([(x + 2, y + 6) for x, y in mat]), fill=(20, 20, 26, 80))
d.polygon(sc(mat), fill=WOOL, outline=OL, width=3 * S)
d.polygon(sc([(14, 60), (98, 52), (100, 58), (16, 66)]), fill=WOOL3)                            # the fold
d.line(sc([(16, 66), (100, 58)]), fill=WOOL2, width=int(1.6 * S))
for k in range(5):                                                                              # the weave stripes
    t = (k + 1) / 6
    d.line(sc([(14 + 12 * t, 60 + 48 * t), (98 + 14 * t, 52 + 46 * t)]), fill=WOOL2, width=S)
for cx, cy in ((44, 86), (74, 82)):                                                             # worn where the knees went
    d.ellipse(sc([(cx - 10, cy - 7), (cx + 10, cy + 7)]), fill=WOOL2)
d.polygon(sc(mat), outline=OL, width=3 * S)
# the lantern, shuttered
d.rectangle(sc([(98, 14), (116, 40)]), fill=LANT, outline=OL, width=2 * S)
d.rectangle(sc([(102, 20), (112, 34)]), fill=(90, 80, 60, 255))
d.line(sc([(102, 26), (112, 26)]), fill=LANT2, width=S)
d.polygon(sc([(96, 14), (118, 14), (112, 6), (102, 6)]), fill=(100, 104, 110, 255), outline=OL, width=2 * S)
# the comb
d.rounded_rectangle(sc([(20, 24), (54, 32)]), radius=2 * S, fill=(214, 190, 150, 255), outline=OL, width=2 * S)
for x in range(23, 53, 3):
    d.line(sc([(x, 32), (x, 40)]), fill=OL, width=int(1.6 * S))
save(im, 'KneelingMat')
print('ok')
