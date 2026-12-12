# Round 179 of the perfect cesspit: the sulphur springs get the sulphur miners, who cap fumaroles with clay pipes so the
# sulphur runs out molten at the far end and sets, and carry it off in baskets on a pole. 128x128 each.
#   CondensingPipes.png  (2x1, drawn at 2.6: they fill the middle band) a stone-capped vent at one end, a run of fired
#                        clay pipes sloping down from it on stone props, blood-red molten sulphur dripping from the open
#                        end onto a heap of yellow cakes, yellow crust everywhere, a wisp of steam.
#   SulphurBaskets.png   (1x1, drawn at 1.4) a carrying pole laid across two wicker baskets heaped with yellow slabs.
#   python art_sulphur.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (30, 24, 18, 255)
CLAY, CLAY2, CLAY3 = (176, 104, 70, 255), (138, 76, 50, 255), (204, 140, 100, 255)
STONE, STONE2 = (120, 114, 106, 255), (90, 86, 80, 255)
YEL, YEL2, YEL3 = (240, 214, 60, 255), (200, 168, 30, 255), (255, 244, 150, 255)
RED, RED2 = (190, 40, 30, 255), (240, 110, 40, 255)
WICKER, WICKER2 = (176, 136, 84, 255), (132, 98, 58, 255)
WOOD, WOOD2 = (138, 100, 62, 255), (100, 72, 44, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def slab(d, x, y, w, h, rnd):
    pts = [(x - w / 2 + rnd.uniform(-1, 1), y - h / 2), (x + w / 2, y - h / 2 + rnd.uniform(-1, 1)), (x + w / 2 + rnd.uniform(-1, 1), y + h / 2), (x - w / 2, y + h / 2 + rnd.uniform(-1, 1))]
    d.polygon(sc(pts), fill=YEL, outline=OL, width=int(1.6 * S))
    d.line(sc([pts[0], pts[1]]), fill=YEL3, width=int(1.2 * S))
    d.line(sc([pts[2], pts[3]]), fill=YEL2, width=int(1.2 * S))


# ---------------------------------------------------------------- the condensing pipes
im, d = canvas()
rnd = random.Random(7)
d.ellipse(sc([(2, 74), (126, 104)]), fill=YEL2[:3] + (150,))                                   # the yellow crust under it all
d.ellipse(sc([(8, 78), (120, 100)]), fill=(214, 186, 50, 170))
# the capped vent at the left: a dome of stones
for k in range(7):
    a = math.pi * (0.1 + 0.8 * k / 6)
    x, y = 24 - 14 * math.cos(a), 78 - 16 * math.sin(a)
    d.ellipse(sc([(x - 8, y - 7), (x + 8, y + 7)]), fill=(STONE, STONE2)[k % 2], outline=OL, width=2 * S)
d.ellipse(sc([(14, 56), (34, 74)]), fill=STONE, outline=OL, width=2 * S)
# the props
for x in (52, 76, 98):
    y = 84
    d.rectangle(sc([(x - 4, 66 + (x - 52) * 0.2), (x + 4, y)]), fill=STONE2, outline=OL, width=2 * S)
# the pipes: short fired-clay sections, joined, sloping down to the right
x0, y0, x1, y1 = 30, 56, 108, 70
n = 6
for k in range(n):
    ax = x0 + (x1 - x0) * k / n; ay = y0 + (y1 - y0) * k / n
    bx = x0 + (x1 - x0) * (k + 1) / n; by = y0 + (y1 - y0) * (k + 1) / n
    d.polygon(sc([(ax, ay - 6), (bx, by - 6), (bx, by + 6), (ax, ay + 6)]), fill=CLAY, outline=OL, width=2 * S)
    d.line(sc([(ax + 1, ay - 3.5), (bx - 1, by - 3.5)]), fill=CLAY3, width=int(1.4 * S))
    d.line(sc([(ax + 1, ay + 4), (bx - 1, by + 4)]), fill=CLAY2, width=int(1.6 * S))
    d.ellipse(sc([(bx - 3, by - 7.5), (bx + 3, by + 7.5)]), fill=CLAY2, outline=OL, width=int(1.6 * S))   # the collar
    if rnd.random() < 0.6:                                                                      # yellow bloom on the joints
        d.ellipse(sc([(bx - 4, by - 9), (bx + 2, by - 5)]), fill=YEL)
d.ellipse(sc([(x1 - 2, y1 - 7), (x1 + 6, y1 + 7)]), fill=(60, 20, 14, 255), outline=OL, width=2 * S)    # the open end
# the molten run dripping down onto the cakes
d.line(sc([(x1 + 3, y1 + 4), (x1 + 5, y1 + 14), (x1 + 4, y1 + 20)]), fill=OL, width=int(4.4 * S), joint='curve')
d.line(sc([(x1 + 3, y1 + 4), (x1 + 5, y1 + 14), (x1 + 4, y1 + 20)]), fill=RED, width=int(2.8 * S), joint='curve')
d.line(sc([(x1 + 3, y1 + 6), (x1 + 4, y1 + 14)]), fill=RED2, width=int(1 * S))
for x, y, w, h in ((104, 96, 16, 7), (118, 94, 12, 6), (110, 90, 14, 6), (94, 98, 12, 6)):    # the set cakes
    slab(d, x, y, w, h, rnd)
d.ellipse(sc([(x1 - 2, y1 + 18), (x1 + 12, y1 + 24)]), fill=RED, outline=OL, width=int(1.4 * S))   # the fresh pool, still red
# steam off the vent
st = Image.new('RGBA', im.size, (0, 0, 0, 0))
sd = ImageDraw.Draw(st)
for x, y, r in ((24, 48, 7), (30, 36, 8), (24, 24, 7)):
    sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(250, 248, 220, 120))
im.alpha_composite(st.filter(ImageFilter.GaussianBlur(2.5 * S)))
save(im, 'CondensingPipes')

# ---------------------------------------------------------------- the baskets
im, d = canvas()
rnd = random.Random(2)
d.ellipse(sc([(8, 100), (120, 122)]), fill=(26, 20, 16, 90))
for cx in (36, 92):
    d.polygon(sc([(cx - 24, 70), (cx + 24, 70), (cx + 18, 114), (cx - 18, 114)]), fill=WICKER, outline=OL, width=3 * S)
    for y in range(76, 112, 6):
        w = 23 - (y - 70) * 0.13
        d.line(sc([(cx - w, y), (cx + w, y)]), fill=WICKER2, width=int(1.4 * S))
    for k in range(7):                                                                          # the heaped slabs
        slab(d, cx + rnd.uniform(-14, 14), rnd.uniform(56, 70), rnd.uniform(10, 15), rnd.uniform(6, 8), rnd)
    d.ellipse(sc([(cx - 25, 66), (cx + 25, 74)]), outline=OL, width=int(2.4 * S))
    d.arc(sc([(cx - 25, 66), (cx + 25, 74)]), 0, 180, fill=WICKER, width=int(2 * S))
    for sgn in (-1, 1):                                                                         # the ropes up to the pole
        d.line(sc([(cx + sgn * 22, 70), (cx + sgn * 4, 40)]), fill=OL, width=int(2 * S))
d.line(sc([(6, 42), (122, 34)]), fill=OL, width=int(7 * S))                                     # the carrying pole
d.line(sc([(6, 42), (122, 34)]), fill=WOOD, width=int(4.6 * S))
d.line(sc([(8, 40), (120, 32.5)]), fill=(170, 130, 84, 255), width=int(1.4 * S))
save(im, 'SulphurBaskets')
print('ok')
