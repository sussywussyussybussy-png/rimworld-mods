# Round 211 of the perfect cesspit: the vent cooks' egg basket, and its night twin. 128x128 each, 1x1.
#   EggBasket.png     a crack in the crust with the heat coming up red in it and steam over it, a pole leaned out over
#                     it with a rope from its tip down to a wicker basket in the crack, and a cloth beside with the
#                     pit eggs that are still to go in.
#   EggBasketLit.png  the same at night, a lantern stood on the cloth's corner.
#   python art_eggbasket.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (30, 26, 26, 255)
CRUST, CRUST2 = (96, 84, 78, 255), (70, 60, 56, 255)
HOT, HOT2, HOLE = (236, 118, 48, 255), (255, 196, 96, 255), (46, 30, 28, 255)
POLE, POLE2 = (150, 110, 70, 255), (108, 78, 48, 255)
ROPE = (200, 178, 130, 255)
WICKER, WICKER2 = (196, 160, 96, 255), (150, 118, 66, 255)
CLOTH, CLOTH2 = (168, 64, 52, 255), (128, 46, 40, 255)
EGG, EGG2 = (236, 232, 214, 230), (196, 204, 190, 230)
IRON = (70, 72, 80, 255)
FLAME, FLAME2 = (255, 200, 90, 255), (255, 246, 210, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def blob(cx, cy, rx, ry, n, jit, seed):
    rnd = random.Random(seed)
    return [(cx + math.cos(2 * math.pi * i / n) * rx * (1 + rnd.uniform(-jit, jit)),
             cy + math.sin(2 * math.pi * i / n) * ry * (1 + rnd.uniform(-jit, jit))) for i in range(n)]


def lantern(d, x, y, w=11, h=15):
    d.rectangle(sc([(x - w / 2, y - h / 2), (x + w / 2, y + h / 2)]), fill=IRON, outline=OL, width=2 * S)
    d.rectangle(sc([(x - w / 2 + 2.6, y - h / 2 + 3), (x + w / 2 - 2.6, y + h / 2 - 3)]), fill=FLAME)
    d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 3)]), fill=FLAME2)
    d.line(sc([(x - w / 2 - 1, y - h / 2), (x + w / 2 + 1, y - h / 2)]), fill=OL, width=int(2.4 * S))
    d.arc(sc([(x - 4, y - h / 2 - 6), (x + 4, y - h / 2 + 2)]), 180, 360, fill=OL, width=int(1.4 * S))


def piece(lit):
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    glow = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(glow)
    g.ellipse(sc([(36, 58), (88, 100)]), fill=(255, 120, 50, 120 if lit else 60))
    if lit: g.ellipse(sc([(76, 66), (116, 106)]), fill=(255, 196, 110, 170))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(7 * S)))
    d = ImageDraw.Draw(im)
    # the crust round the crack
    d.polygon(sc(blob(60, 80, 34, 24, 16, 0.12, 4)), fill=CRUST, outline=OL, width=int(2 * S))
    d.polygon(sc(blob(60, 82, 26, 17, 14, 0.12, 6)), fill=CRUST2)
    # the crack, red with heat
    d.polygon(sc(blob(60, 82, 18, 10, 14, 0.18, 8)), fill=HOT, outline=OL, width=int(2 * S))
    d.polygon(sc(blob(60, 83, 13, 6.5, 12, 0.2, 10)), fill=HOLE)
    d.line(sc([(50, 88), (70, 88)]), fill=HOT2, width=int(1.4 * S))
    # the basket down in the crack, its rim and handle showing
    d.ellipse(sc([(52, 76), (68, 86)]), fill=WICKER, outline=OL, width=int(1.6 * S))
    for x in (55, 59, 63, 66):
        d.line(sc([(x, 77.5), (x - 1, 85)]), fill=WICKER2, width=S)
    d.arc(sc([(53, 68), (67, 84)]), 190, 350, fill=OL, width=int(1.6 * S))
    # the pole leaned out over it from the left, the rope down from its tip to the handle
    d.line(sc([(10, 112), (62, 50)]), fill=OL, width=int(5 * S))
    d.line(sc([(10, 112), (62, 50)]), fill=POLE, width=int(3 * S))
    d.line(sc([(14, 107), (30, 88)]), fill=POLE2, width=int(1.2 * S))
    d.line(sc([(62, 50), (60, 70)]), fill=OL, width=int(2.4 * S))
    d.line(sc([(62, 50), (60, 70)]), fill=ROPE, width=int(1.2 * S))
    d.line(sc([(30, 88), (16, 96), (22, 100)]), fill=ROPE, width=int(1.4 * S))
    d.ellipse(sc([(4, 104), (18, 116)]), fill=CRUST2, outline=OL, width=int(1.4 * S))
    # the cloth with the eggs still to go in
    d.polygon(sc([(84, 92), (116, 86), (122, 110), (90, 118)]), fill=CLOTH, outline=OL, width=int(1.8 * S))
    d.line(sc([(88, 104), (118, 98)]), fill=CLOTH2, width=int(1.2 * S))
    for (x, y) in ((96, 100), (104, 97), (110, 104), (100, 108)):
        d.ellipse(sc([(x - 4, y - 5), (x + 4, y + 5)]), fill=EGG, outline=OL, width=int(1.2 * S))
        d.ellipse(sc([(x - 1.6, y - 1), (x + 1.4, y + 2.4)]), fill=EGG2)
    # steam
    st = Image.new('RGBA', im.size, (0, 0, 0, 0))
    sd = ImageDraw.Draw(st)
    for (x, y, r) in ((58, 62, 9), (68, 48, 10), (60, 34, 9), (72, 22, 7)):
        sd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(236, 236, 240, 130))
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    if lit:
        lantern(d, 106, 84)
    return im


save(piece(False), 'EggBasket')
save(piece(True), 'EggBasketLit')
print('ok')
