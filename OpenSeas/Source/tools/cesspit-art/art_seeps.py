# Round 219 of the perfect cesspit: the cold seeps on the brine lake's shore. 128x128 each, 1x1.
#   HydrateMound.png  a low mound of methane ice where the seep comes up through the silt: white and yellowish crust,
#                     orange and white mats of bacteria on it, holes with bubbles going up out of them.
#   MusselClump.png   a clump of the seep mussels, long and blue-black, packed together on end in the silt, their
#                     shells sheened purple, a few gaping, threads of byssus holding them to each other.
#   python art_seeps.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (30, 28, 34, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def blob(cx, cy, rx, ry, n, jit, seed):
    rnd = random.Random(seed)
    return [(cx + math.cos(2 * math.pi * i / n) * rx * (1 + rnd.uniform(-jit, jit)),
             cy + math.sin(2 * math.pi * i / n) * ry * (1 + rnd.uniform(-jit, jit))) for i in range(n)]


# ---- the hydrate mound
im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
ImageDraw.Draw(sh).ellipse(sc([(14, 64), (116, 112)]), fill=(0, 0, 0, 70))
im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
d = ImageDraw.Draw(im)
d.polygon(sc(blob(64, 78, 48, 30, 20, 0.1, 3)), fill=(222, 218, 196, 255), outline=OL, width=int(2.4 * S))
d.polygon(sc(blob(62, 70, 36, 20, 16, 0.12, 5)), fill=(240, 238, 222, 255))
d.polygon(sc(blob(58, 64, 20, 11, 12, 0.15, 7)), fill=(252, 252, 244, 255))
# the mats: orange and white
for (x, y, rx, ry, col, sd) in ((30, 80, 10, 9, (226, 132, 62, 255), 11), (84, 92, 18, 6, (232, 150, 72, 255), 13),
                                (92, 70, 7, 4, (246, 196, 120, 255), 15), (52, 60, 9, 4, (255, 255, 255, 255), 17)):
    d.polygon(sc(blob(x, y, rx, ry, 10, 0.25, sd)), fill=col)
# the holes, and bubbles going up out of them
for (x, y) in ((74, 70), (46, 84), (50, 92)):
    d.ellipse(sc([(x - 3.4, y - 2.2), (x + 3.4, y + 2.2)]), fill=(60, 56, 52, 255), outline=OL, width=S)
bub = Image.new('RGBA', im.size, (0, 0, 0, 0))
bd = ImageDraw.Draw(bub)
rnd = random.Random(21)
for (x, y) in ((74, 70), (46, 84)):
    yy = y - 6
    for k in range(5):
        r = 1.4 + k * 0.5
        xx = x + rnd.uniform(-2.5, 2.5)
        bd.ellipse(sc([(xx - r, yy - r), (xx + r, yy + r)]), outline=(230, 244, 255, 230), width=int(1.1 * S))
        yy -= 7 + k * 2
im.alpha_composite(bub)
save(im, 'HydrateMound')

# ---- the mussel clump
im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
ImageDraw.Draw(sh).ellipse(sc([(16, 56), (114, 112)]), fill=(0, 0, 0, 70))
im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
d = ImageDraw.Draw(im)
# the byssus threads under them
rnd = random.Random(31)
for k in range(14):
    x = rnd.uniform(26, 102); y = rnd.uniform(70, 104)
    d.line(sc([(x, y), (x + rnd.uniform(-10, 10), y + rnd.uniform(2, 8))]), fill=(150, 130, 90, 255), width=int(1 * S))
# the mussels: long ovals on end, back ones first
pos = []
for row, (y, n, x0) in enumerate(((50, 5, 30), (64, 6, 22), (80, 6, 24), (94, 4, 38))):
    for i in range(n):
        pos.append((x0 + i * 14 + rnd.uniform(-3, 3), y + rnd.uniform(-3, 3), rnd.uniform(-35, 35)))
for (x, y, a) in pos:
    L, Wd = 14, 6.6
    pts = []
    for i in range(18):
        t = 2 * math.pi * i / 18
        ex, ey = math.cos(t) * Wd, math.sin(t) * L * (1 + 0.18 * math.cos(t))
        pts.append((x + ex * math.cos(math.radians(a)) - ey * math.sin(math.radians(a)),
                    y + ex * math.sin(math.radians(a)) + ey * math.cos(math.radians(a))))
    d.polygon(sc(pts), fill=(36, 40, 62, 255), outline=OL, width=int(1.6 * S))
    # the sheen
    sx, sy = x - 2 * math.cos(math.radians(a)), y - 2 * math.sin(math.radians(a))
    d.line(sc([(sx + 4 * math.sin(math.radians(a)), sy - 6 * math.cos(math.radians(a))), (sx, sy + 2)]),
           fill=(120, 100, 170, 255), width=int(1.4 * S))
# a couple gaping, the orange inside showing
for (x, y, a) in pos[3::7]:
    d.ellipse(sc([(x - 2, y - 5), (x + 2, y + 5)]), fill=(236, 150, 80, 255), outline=OL, width=S)
save(im, 'MusselClump')
print('ok')
