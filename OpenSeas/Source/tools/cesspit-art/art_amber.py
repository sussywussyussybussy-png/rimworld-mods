# Round 174 of the perfect cesspit: the amber trench's caves get the workings of the amber pickers. 128x128 each.
#   AmberBasket.png  (1x1, drawn at 1.4) a wicker basket heaped with raw amber, honey and dark cherry lumps, one with a
#                    gnat in it; a short pick leaning on it.
#   SieveCradle.png  (2x1, drawn at 2.6: the cradle fills the middle band of the square) a rocking cradle on curved feet,
#                    the kind used to wash amber out of sand: a long wooden box with a wire-mesh bottom, a handle at one
#                    end, a few lumps caught on the mesh, wet sand under it.
#   python art_amber.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (36, 28, 24, 255)
WICKER, WICKER2 = (176, 136, 84, 255), (132, 98, 58, 255)
WOOD, WOOD2 = (138, 100, 62, 255), (100, 72, 44, 255)
AMBERS = ((232, 160, 50, 255), (214, 120, 30, 255), (170, 70, 30, 255), (246, 196, 90, 255))


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def lump(d, x, y, r, col, rnd):
    pts = [(x + r * (1 + rnd.uniform(-0.25, 0.2)) * math.cos(a), y + r * 0.8 * (1 + rnd.uniform(-0.25, 0.2)) * math.sin(a)) for a in [i * math.pi / 4 for i in range(8)]]
    d.polygon(sc(pts), fill=col, outline=OL, width=int(1.5 * S))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.5), (x - r * 0.1, y - r * 0.2)]), fill=(255, 236, 180, 220))   # the shine


# ---------------------------------------------------------------- the basket
im, d = canvas()
rnd = random.Random(2)
d.ellipse(sc([(14, 96), (114, 122)]), fill=(26, 20, 16, 90))
d.polygon(sc([(20, 56), (108, 56), (98, 112), (30, 112)]), fill=WICKER, outline=OL, width=3 * S)     # the basket's body
for y in range(62, 110, 7):                                                                        # the weave
    w = 44 - (y - 56) * 0.18
    d.line(sc([(64 - w, y), (64 + w, y)]), fill=WICKER2, width=int(1.6 * S))
for x in range(28, 104, 9):
    d.line(sc([(x, 58), (x + (64 - x) * 0.12, 110)]), fill=WICKER2, width=S)
# heaped amber, a few lumps over the rim
for k in range(14):
    x, y = rnd.uniform(30, 98), rnd.uniform(42, 60)
    lump(d, x, y, rnd.uniform(6, 10), AMBERS[k % 4], rnd)
d.ellipse(sc([(18, 50), (110, 64)]), outline=OL, width=int(2.4 * S))                                 # the rim
d.arc(sc([(18, 50), (110, 64)]), 0, 180, fill=WICKER, width=int(2 * S))
lump(d, 60, 48, 11, AMBERS[3], rnd)                                                                  # the best piece on top
d.line(sc([(57, 47), (62, 50)]), fill=(60, 40, 30, 255), width=S)                                    # a gnat in it
d.line(sc([(59, 46), (58, 51)]), fill=(60, 40, 30, 255), width=S)
# the pick leaning on it
d.line(sc([(104, 40), (116, 110)]), fill=OL, width=int(5 * S))
d.line(sc([(104, 40), (116, 110)]), fill=WOOD, width=int(3 * S))
d.polygon(sc([(94, 40), (106, 34), (118, 38), (106, 44)]), fill=(96, 98, 104, 255), outline=OL, width=2 * S)
save(im, 'AmberBasket')

# ---------------------------------------------------------------- the sieve cradle
im, d = canvas()
TOP, BOT = 40, 90
rnd = random.Random(6)
d.ellipse(sc([(10, BOT - 8), (118, BOT + 8)]), fill=(70, 60, 40, 120))                              # wet sand under it
d.ellipse(sc([(16, BOT - 4), (112, BOT + 6)]), fill=(26, 20, 16, 70))
for x in (30, 96):                                                                                  # the curved rockers
    d.arc(sc([(x - 18, BOT - 20), (x + 18, BOT + 4)]), 20, 160, fill=OL, width=int(5 * S))
    d.arc(sc([(x - 18, BOT - 20), (x + 18, BOT + 4)]), 20, 160, fill=WOOD2, width=int(3 * S))
d.polygon(sc([(10, TOP + 10), (114, TOP + 4), (118, BOT - 16), (14, BOT - 10)]), fill=WOOD, outline=OL, width=3 * S)   # the box
d.polygon(sc([(18, TOP + 16), (108, TOP + 10), (110, BOT - 22), (20, BOT - 16)]), fill=(70, 66, 60, 255), outline=OL, width=2 * S)   # inside: the mesh
for k in range(18):                                                                                 # the wire mesh
    x = 20 + k * 5
    d.line(sc([(x, TOP + 16 - k * 0.3), (x + 1, BOT - 16 - k * 0.3)]), fill=(150, 150, 156, 255), width=S)
for y in range(TOP + 20, BOT - 18, 5):
    d.line(sc([(20, y), (108, y - 5)]), fill=(150, 150, 156, 255), width=S)
for k in range(6):                                                                                  # lumps caught on it
    lump(d, rnd.uniform(28, 100), rnd.uniform(TOP + 22, BOT - 26), rnd.uniform(3, 5), AMBERS[k % 4], rnd)
d.line(sc([(114, TOP + 16), (126, TOP + 4)]), fill=OL, width=int(5 * S))                            # the handle
d.line(sc([(114, TOP + 16), (126, TOP + 4)]), fill=WOOD2, width=int(3 * S))
for x in (40, 72):                                                                                  # water drops off it
    d.ellipse(sc([(x, BOT - 6), (x + 3, BOT - 2)]), fill=(150, 190, 210, 220))
save(im, 'SieveCradle')
print('ok')
