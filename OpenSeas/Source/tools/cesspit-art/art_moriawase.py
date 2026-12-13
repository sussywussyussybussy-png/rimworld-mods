# The leviathan moriawase (PitLeviathanDishes.cs, Platter). 128x128, in the cooking art's manner: thick dark outlines,
# flat colour with a highlight.
#   Cooking/SignatureMoriawase.png   a long board of black lacquer with a gold rim, three portions on it divided by cut
#                                    green leaves: a fan of slices still glowing faintly blue, a fan of amber-pink slices,
#                                    a heap of white ribbons, each a different leviathan; a dab of grated root, a pinch
#                                    of sea salt, and a little card on a stick naming the three
#   python art_moriawase.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

T = sys.argv[1]
S = 4
OL = (26, 22, 24, 255)
LACQ, LACQL, GOLD = (30, 24, 26, 255), (74, 58, 60, 255), (214, 170, 70, 255)
LEAF, LEAFD = (70, 150, 70, 255), (40, 100, 48, 255)
BLUE, BLUEL = (150, 200, 236, 255), (210, 240, 255, 255)
AMB, AMBL = (236, 150, 120, 255), (252, 200, 170, 255)
WHITE, WHITED = (246, 244, 238, 255), (214, 210, 200, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))


def shadow(im, box):
    sh = new(); ImageDraw.Draw(sh).ellipse(sc(box), fill=(0, 0, 0, 110))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))


def slices(d, cx, cy, col, coll, n, a0, a1, L, W):
    # a fan of slices laid overlapping, from a0 to a1, each a rounded leaf of flesh with a lit edge
    for k in range(n):
        a = a0 + (a1 - a0) * k / max(1, n - 1)
        ca, sa = math.cos(a), math.sin(a)
        P = lambda u, v: (cx + ca * u - sa * v, cy + sa * u * 0.7 + ca * v * 0.7)
        pts = [P(0, -W * 0.3), P(L * 0.5, -W * 0.5), P(L, -W * 0.2), P(L, W * 0.2), P(L * 0.5, W * 0.5), P(0, W * 0.3)]
        d.polygon(sc(pts), fill=col, outline=OL)
        d.line(sc([P(L * 0.15, -W * 0.3), P(L * 0.55, -W * 0.38), P(L * 0.9, -W * 0.16)]), fill=coll, width=int(1.0 * S))


def platter():
    rnd = random.Random(4120)
    im = new(); shadow(im, [(8, 86), (122, 116)])
    d = ImageDraw.Draw(im)
    # the board: long, black lacquer, a thin gold rim, set a little aslant
    board = [(6, 52), (110, 30), (122, 82), (18, 104)]
    d.polygon(sc(board), fill=LACQ, outline=OL, width=int(2 * S))
    d.line(sc(board + [board[0]]), fill=GOLD, width=int(1.2 * S))
    d.line(sc([(12, 56), (108, 35)]), fill=LACQL, width=int(1.0 * S))
    # the leaves between the portions
    for (x0, y0, x1, y1) in ((40, 44, 50, 96), (76, 37, 86, 89)):
        d.polygon(sc([(x0, y0), (x0 + 6, y0 + 2), (x1 + 2, y1), (x1 - 4, y1 - 1)]), fill=LEAF, outline=OL)
        for k in range(4):
            t = (k + 1) / 5.0
            mx, my = x0 + 3 + (x1 - x0 - 2) * t, y0 + 1 + (y1 - y0) * t
            d.line(sc([(mx, my), (mx - 3, my - 3)]), fill=LEAFD, width=int(0.8 * S))
    # left: slices still glowing faintly blue (a halo under them)
    glow = new(); ImageDraw.Draw(glow).ellipse(sc([(12, 56), (44, 92)]), fill=(140, 200, 255, 120))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(4 * S)))
    d = ImageDraw.Draw(im)
    slices(d, 14, 84, BLUE, BLUEL, 5, -1.25, -0.25, 26, 11)
    # middle: amber-pink slices in a fan
    slices(d, 50, 80, AMB, AMBL, 5, -1.45, -0.35, 26, 12)
    # right: a heap of white ribbons
    d.ellipse(sc([(86, 50), (116, 80)]), fill=WHITED, outline=OL)
    for k in range(70):
        a = rnd.uniform(0, 2 * math.pi); r = 13 * math.sqrt(rnd.uniform(0, 1))
        x, y = 101 + math.cos(a) * r, 65 + math.sin(a) * r * 0.8
        b = rnd.uniform(0, math.pi); L = rnd.uniform(6, 10)
        pts = [(x - math.cos(b) * L / 2, y - math.sin(b) * L / 2 * 0.7), (x + rnd.uniform(-2, 2), y + rnd.uniform(-2, 2)), (x + math.cos(b) * L / 2, y + math.sin(b) * L / 2 * 0.7)]
        d.line(sc(pts), fill=WHITED, width=int(2.2 * S), joint='curve')
        d.line(sc(pts), fill=WHITE, width=int(1.2 * S), joint='curve')
    # a dab of grated root, a pinch of sea salt
    d.ellipse(sc([(30, 90), (40, 98)]), fill=(196, 220, 120, 255), outline=OL)
    for _ in range(14):
        x, y = 68 + rnd.uniform(-5, 5), 90 + rnd.uniform(-2.5, 2.5)
        d.rectangle(sc([(x, y), (x + 1.2, y + 1.2)]), fill=(250, 250, 246, 255))
    # the little card on its stick, naming the three
    d.line(sc([(100, 82), (106, 36)]), fill=(180, 150, 100, 255), width=int(1.2 * S))
    d.polygon(sc([(98, 22), (118, 20), (118, 38), (98, 40)]), fill=(240, 232, 210, 255), outline=OL)
    for k in range(3):
        d.line(sc([(101, 25 + k * 5), (115, 24.5 + k * 5)]), fill=(60, 50, 50, 255), width=int(1.0 * S))
    out = im.resize((128, 128), Image.LANCZOS)
    out.save(os.path.join(T, 'Cooking', 'SignatureMoriawase.png'))


platter()
print('done')
