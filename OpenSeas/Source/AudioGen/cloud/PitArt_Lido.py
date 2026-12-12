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
    # round 1485: the lido's striped windbreak, one panel a cell, rotatable (Graphic_Multi)
    _windbreak_face(False).save(OUT + 'PitWindbreak_south.png')
    _windbreak_face(True).save(OUT + 'PitWindbreak_north.png')
    _windbreak_side().save(OUT + 'PitWindbreak_east.png')


COSTUME = [(196, 50, 48), (240, 230, 206)]       # red and cream, the old way


def _costume_mask(body, d):
    # the body's outline (as PitWornArt fits it), with the shoulders bare either side of two straps, a scoop at the
    # neck, and the hem at the knee: it is worn over whatever else the diver has on
    import PitWornArt as W
    import numpy as np
    m = W.body_mask(body, d).copy()
    x0, y0, x1, y1 = W.bbox(m)
    w, h = x1 - x0, y1 - y0
    ys, xs = np.mgrid[0:W.N, 0:W.N]
    u = (xs - x0) / float(max(1, w)); v = (ys - y0) / float(max(1, h))
    if d == 'east':
        m &= ~((v < 0.2) & ((u < 0.3) | (u > 0.72)))                  # one strap over the shoulder
    else:
        m &= ~((v < 0.13) & ((u < 0.27) | (u > 0.73)))                 # bare shoulders, two straps
        m &= ~((v < 0.13) & (u > 0.37) & (u < 0.63))                   # between them the neck, scooped
        m &= ~(((u - 0.5) / 0.14) ** 2 + ((v - 0.13) / 0.05) ** 2 < 1)
    m &= v < 0.88                                                       # the hem, at the knee
    return W.soften(m, 2)


def _costume_worn(body, d):
    import PitWornArt as W
    c = W.Canvas(_costume_mask(body, d), COSTUME[1])
    if d != 'east': c.cut_legs(0.8, 0.05)
    c.noise(5, 23)
    k = 0
    v = -0.02
    while v < 1.0:                                                      # stripes across, a band of red, a band of cream
        if k % 2 == 0: c.d.rectangle(c.R(-0.1, v, 1.1, v + 0.075), fill=COSTUME[0])
        v += 0.075; k += 1
    W.line(c, [(-0.1, 0.84), (1.1, 0.84)], (60, 40, 40), 2)            # a turned hem
    if d == 'south':
        c.d.rectangle(c.R(0.3, 0.47, 0.7, 0.53), fill=(40, 52, 92))      # a navy belt, a white buckle
        W.disc(c, 0.5, 0.5, 0.035, (240, 236, 224), (40, 40, 44))
        for v in (0.24, 0.31, 0.38):                                    # three buttons down the front
            W.disc(c, 0.5, v, 0.02, (240, 236, 224), (40, 40, 44), 1)
    elif d == 'north':
        c.d.rectangle(c.R(0.3, 0.47, 0.7, 0.53), fill=(40, 52, 92))
    else:
        c.d.rectangle(c.R(0.3, 0.47, 1.1, 0.53), fill=(40, 52, 92))
    c.finish(W.OUT + 'PitBathingCostume_%s_%s.png' % (body, d), 3)


def costume():
    # round 1486: the striped bathing costume from the lido's changing huts, as worn (five bodies, three facings,
    # in its own colours, not tinted), and its icon: the costume laid out flat, a one-piece to the knee
    import PitWornArt as W
    for b in W.BODIES:
        for d in W.DIRS: _costume_worn(b, d)
    S = 128
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    shape = [(42, 14), (52, 14), (56, 26), (72, 26), (76, 14), (86, 14), (90, 40), (92, 70), (96, 112), (68, 112), (64, 92),
             (60, 112), (32, 112), (36, 70), (38, 40)]
    lay = Image.new('RGBA', (S, S), (0, 0, 0, 0)); ld = ImageDraw.Draw(lay)
    ld.polygon(shape, fill=COSTUME[1] + (255,))
    for k in range(0, 14, 2): ld.rectangle([0, 14 + k * 7, S, 14 + k * 7 + 7], fill=COSTUME[0] + (255,))
    mask = Image.new('L', (S, S), 0); ImageDraw.Draw(mask).polygon(shape, fill=255)
    im.paste(lay, (0, 0), mask)
    d = ImageDraw.Draw(im)
    d.rectangle([37, 64, 91, 71], fill=(40, 52, 92, 255))                                           # belt
    d.rectangle([60, 63, 68, 72], fill=(240, 236, 224, 255), outline=OUTLINE, width=2)            # buckle
    for y in (34, 44, 54): d.ellipse([61, y - 3, 67, y + 3], fill=(240, 236, 224, 255), outline=OUTLINE, width=1)
    d.line(shape + [shape[0]], fill=OUTLINE, width=3)
    d.line([(40, 42), (38, 70)], fill=(255, 255, 255, 140), width=3)                                # light, upper left
    im.save(OUT + 'PitBathingCostume.png')


def _hut(rnd, col):
    # a striped changing hut on the lido terrace, seen a little from the side: a tall narrow wooden box in upright
    # stripes, a pitched roof with a dark eave, a door standing a crack open on the dark inside, a towel over the door
    S = 200
    im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    cream = (238, 230, 210)
    x0, x1, top, by = 58 + rnd.randint(-4, 4), 132 + rnd.randint(-4, 4), 62, 182
    side = 24                                                                                       # the side wall, in shade
    d.ellipse([x0 - 10, by - 8, x1 + side + 14, by + 12], fill=(20, 30, 34, 70))
    d.polygon([(x1, top), (x1 + side, top - 10), (x1 + side, by - 10), (x1, by)], fill=tuple(int(v * 0.7) for v in cream) + (255,), outline=OUTLINE)
    for k in range(3):
        sx = x1 + 4 + k * 8
        d.polygon([(sx, top - 1 - k * 3), (sx + 4, top - 3 - k * 3), (sx + 4, by - 3 - k * 3), (sx, by - 1 - k * 3)], fill=tuple(int(v * 0.68) for v in col) + (255,))
    n = 6
    for k in range(n):                                                                              # the front, striped
        a, b = x0 + (x1 - x0) * k / float(n), x0 + (x1 - x0) * (k + 1) / float(n)
        c = col if k % 2 == 0 else cream
        c = tuple(min(255, int(v * (1.06 - 0.1 * k / float(n - 1)))) for v in c)
        d.rectangle([a, top, b, by], fill=c + (255,))
    d.rectangle([x0, top, x1, by], outline=OUTLINE, width=4)
    roof = [(x0 - 10, top + 2), ((x0 + x1) / 2.0, top - 36), (x1 + 10, top + 2)]                   # the pitched roof
    d.polygon(roof, fill=(214, 206, 190, 255), outline=OUTLINE)
    d.polygon([((x0 + x1) / 2.0, top - 36), (x1 + side + 8, top - 46), (x1 + side + 10, top - 8), (x1 + 10, top + 2)], fill=(150, 144, 132, 255), outline=OUTLINE)
    d.line([(x0 - 10, top + 2), ((x0 + x1) / 2.0, top - 36)], fill=(250, 248, 240, 255), width=3)  # lit edge, upper left
    d.ellipse([(x0 + x1) / 2.0 - 7, top - 20, (x0 + x1) / 2.0 + 7, top - 6], fill=(30, 34, 40, 255))  # a round vent
    dx0, dx1 = x0 + 14, x1 - 14                                                                     # the door
    d.rectangle([dx0, top + 22, dx1, by], outline=OUTLINE, width=3)
    d.polygon([(dx1 - 10, top + 22), (dx1, top + 22), (dx1, by), (dx1 - 10, by)], fill=(26, 30, 34, 255))   # ajar
    d.ellipse([dx0 + 6, top + 72, dx0 + 14, top + 80], fill=(214, 180, 90, 255), outline=OUTLINE, width=2)  # knob
    towel = rnd.choice([(250, 250, 246), (240, 200, 90), (230, 140, 170)])
    tx = dx0 + 8 + rnd.randint(0, 10)
    d.polygon([(tx, top + 20), (tx + 26, top + 20), (tx + 24, top + 54), (tx + 2, top + 52)], fill=towel + (255,), outline=OUTLINE)
    d.line([(tx + 4, top + 44), (tx + 22, top + 45)], fill=tuple(int(v * 0.8) for v in towel) + (255,), width=3)
    d.rectangle([x0 - 4, by - 2, x1 + 4, by + 6], fill=(214, 206, 190, 255), outline=OUTLINE, width=3)   # the step
    return im


def changinghut():
    # round 1486: the lido's striped changing hut, a feature (Graphic_Random, three of them)
    folder = OUT + 'Features/ChangingHut/'
    os.makedirs(folder, exist_ok=True)
    for v in range(3):
        _hut(random.Random(1474 + v * 131), [(196, 54, 50), (52, 96, 170), (60, 150, 110)][v]).resize((128, 128), Image.LANCZOS).save(folder + 'ChangingHut' + chr(ord('A') + v) + '.png')


if __name__ == '__main__':
    names = sys.argv[1:] or ['windbreak', 'costume', 'changinghut']
    for n in names: globals()[n]()
