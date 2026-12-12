# Art for the drowned lido's newer pieces (Source/PitLido.cs), in the style of CesspitArt.py. Run from the mod's root:
#   python3 Source/AudioGen/cloud/PitArt_Lido.py windbreak       (one piece, by its function's name; none: all)
import sys, os
sys.path.insert(0, os.path.dirname(__file__))
from CesspitArt import *

WOOD = (170, 120, 70, 255)
WOOD_DARK = (128, 86, 48, 255)
STRIPES = [(200, 60, 52), (236, 222, 190), (54, 92, 170), (236, 222, 190)]


def _windbreak_face(back):
    # a panel of a seaside windbreak seen from the front (or the back): canvas in upright stripes, red, cream, blue,
    # cream, a little slack between two pointed wooden poles driven into the sand, light from the upper left
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.ellipse([6, 100, 122, 118], fill=(20, 30, 34, 60))                                           # its shadow on the sand
    top = lambda x: 30 + 4 * math.sin((x - 12) / 104.0 * math.pi)                                    # the slack top edge
    bot = lambda x: 98 + 3 * math.sin((x - 12) / 104.0 * math.pi)
    n = 8
    for k in range(n):                                                                              # the stripes
        x0, x1 = 14 + k * 100 / float(n), 14 + (k + 1) * 100 / float(n)
        c = STRIPES[k % len(STRIPES)]
        if back: c = tuple(int(v * 0.82) for v in c)
        shade = 1.06 - 0.12 * k / float(n - 1)                                                       # lit from the left
        c = tuple(min(255, int(v * shade)) for v in c)
        d.polygon([(x0, top(x0)), (x1, top(x1)), (x1, bot(x1)), (x0, bot(x0))], fill=c + (255,))
    outline = [(14 + t, top(14 + t)) for t in range(0, 101, 4)] + [(114 - t, bot(114 - t)) for t in range(0, 101, 4)]
    d.polygon(outline, outline=OUTLINE)
    d.line(outline + [outline[0]], fill=OUTLINE, width=3)
    for x in (10, 118):                                                                             # the poles
        d.polygon([(x - 5, 26), (x, 14), (x + 5, 26), (x + 5, 108), (x - 5, 108)], fill=WOOD, outline=OUTLINE)
        d.line([(x - 2, 26), (x - 2, 104)], fill=(214, 170, 116, 255), width=2)
        d.rectangle([x - 5, 104, x + 5, 112], fill=WOOD_DARK, outline=OUTLINE, width=2)             # pushed into the sand
    for x in (10, 118):                                                                             # ties at top and bottom
        for y in (34, 94):
            d.line([(x + (5 if x < 64 else -5), y), (x + (9 if x < 64 else -9), y + 2)], fill=(60, 50, 40, 255), width=2)
    return im


def _windbreak_side():
    # the same panel edge on, running up and down the cell: a narrow strip of stripes between the two poles' tops
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rectangle([66, 12, 80, 122], fill=(20, 30, 34, 60))                                           # shadow
    n = 8
    for k in range(n):
        y0, y1 = 14 + k * 100 / float(n), 14 + (k + 1) * 100 / float(n)
        c = STRIPES[k % len(STRIPES)]
        c = tuple(min(255, int(v * (1.05 - 0.1 * k / float(n - 1)))) for v in c)
        w = 1.5 * math.sin((y0 - 14) / 100.0 * math.pi)                                             # a little belly in the wind
        d.polygon([(56 + w, y0), (70 + w, y0), (70 + w, y1), (56 + w, y1)], fill=c + (255,))
    pts = [(56 + 1.5 * math.sin(t / 100.0 * math.pi), 14 + t) for t in range(0, 101, 4)]
    d.line(pts, fill=OUTLINE, width=3)
    d.line([(x + 14, y) for (x, y) in pts], fill=OUTLINE, width=3)
    d.line([(58, 16), (58, 60)], fill=(255, 255, 255, 110), width=2)
    for y in (12, 116):                                                                             # the poles, from above
        d.ellipse([56, y - 8, 72, y + 8], fill=WOOD, outline=OUTLINE, width=3)
        d.ellipse([60, y - 5, 65, y], fill=(214, 170, 116, 255))
    return im


def windbreak():
    # round 1473: the lido's striped windbreak, one panel a cell, rotatable (Graphic_Multi)
    _windbreak_face(False).save(OUT + 'PitWindbreak_south.png')
    _windbreak_face(True).save(OUT + 'PitWindbreak_north.png')
    _windbreak_side().save(OUT + 'PitWindbreak_east.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['windbreak']
    for n in names: globals()[n]()
