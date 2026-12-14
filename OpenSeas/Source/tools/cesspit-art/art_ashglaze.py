# Bar 336 (13 Dec): two items.
#   Cesspit/PitAshItem.png    a cloth bag of the lava field's ash, its neck tied, grey ash spilt out of it, a few cinders
#   Cesspit/AshGlazeItem.png  a stoneware jar of celadon ash glaze: a squat brown jar with a lid off, the glaze inside
#                             thick and grey-green, run down one side and set pale jade where it was fired on a test
#   128x128 each.   python art_ashglaze.py "<mod>/Textures/OpenSeas"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter
T = sys.argv[1]; S = 4; W = 128
def sc(pts): return [(x * S, y * S) for x, y in pts]
OL = (40, 34, 30, 255)


def new(): return Image.new('RGBA', (W * S, W * S), (0, 0, 0, 0))


def shadow(im, box, a=100):
    sh = new(); ImageDraw.Draw(sh).ellipse(sc(box), fill=(0, 0, 0, a)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))


def ash():
    rnd = random.Random(3361)
    im = new(); shadow(im, [(26, 84), (104, 106)])
    d = ImageDraw.Draw(im)
    # spilt ash
    lay = new(); ld = ImageDraw.Draw(lay)
    for _ in range(70):
        x, y = rnd.gauss(86, 11), rnd.gauss(96, 4)
        r = rnd.uniform(2, 5); ld.ellipse(sc([(x - r, y - r * 0.6), (x + r, y + r * 0.6)]), fill=(150, 148, 146, 200))
    im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(1.2 * S)))
    d = ImageDraw.Draw(im)
    bag = [(34, 96), (30, 74), (38, 54), (52, 44), (66, 44), (78, 54), (84, 74), (80, 96), (58, 102)]
    d.polygon(sc(bag), fill=(196, 176, 140, 255), outline=OL)
    d.polygon(sc([(48, 44), (54, 30), (62, 30), (68, 44)]), fill=(186, 166, 130, 255), outline=OL)       # the gathered neck
    d.line(sc([(48, 42), (68, 42)]), fill=(110, 80, 50, 255), width=int(2 * S))                             # the tie
    for k in range(5): d.line(sc([(40 + k * 8, 60), (38 + k * 9, 94)]), fill=(170, 150, 116, 255), width=max(1, int(0.7 * S)))
    for _ in range(9):
        x, y = rnd.gauss(86, 9), rnd.gauss(96, 3.5)
        r = rnd.uniform(0.6, 1.1)
        d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=(56, 52, 50, 230))
    return im.resize((W, W), Image.LANCZOS)


def glaze():
    im = new(); shadow(im, [(24, 92), (104, 110)])
    d = ImageDraw.Draw(im)
    body = [(34, 54), (30, 80), (38, 100), (64, 106), (90, 100), (98, 80), (94, 54)]
    d.polygon(sc(body), fill=(132, 90, 58, 255), outline=OL)
    d.ellipse(sc([(34, 46), (94, 62)]), fill=(110, 74, 46, 255), outline=OL)
    d.ellipse(sc([(38, 48), (90, 60)]), fill=(150, 176, 150, 255))                                         # the glaze inside
    d.ellipse(sc([(46, 50), (70, 56)]), fill=(196, 216, 192, 220))
    d.polygon(sc([(40, 58), (46, 58), (48, 76), (44, 84), (40, 76)]), fill=(150, 186, 156, 255), outline=(90, 120, 96, 255))   # the run down the side, fired pale jade
    d.ellipse(sc([(42, 78), (48, 86)]), fill=(150, 186, 156, 255), outline=(90, 120, 96, 255))
    for k in range(3): d.arc(sc([(34, 60 + k * 12), (94, 76 + k * 12)]), 10, 170, fill=(110, 74, 46, 255), width=max(1, int(0.8 * S)))
    # the lid, set aside
    d.ellipse(sc([(92, 92), (118, 104)]), fill=(120, 82, 52, 255), outline=OL)
    d.ellipse(sc([(102, 94), (108, 98)]), fill=(96, 64, 40, 255), outline=OL)
    return im.resize((W, W), Image.LANCZOS)


ash().save(os.path.join(T, 'Cesspit', 'PitAshItem.png'))
glaze().save(os.path.join(T, 'Cesspit', 'AshGlazeItem.png'))
print('ok')
