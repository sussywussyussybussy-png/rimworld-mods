# Round 295 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   LavaTreeLit/LavaTreeLit{A,B,C}.png          the lava-tree moulds, the old heartwood still smouldering in the hollow.
#   PeggedHideLit/PeggedHideLit{A,B,C}.png      the pegged hides, the tanner's lantern stood by the frame.
#   GooseBarnaclesLit/GooseBarnaclesLit{A,B,C}.png  the goose barnacles, a gatherer's lantern set on the hull by them.
#   python art_nighttwins295.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (30, 24, 24, 255)
WAX = (246, 238, 214, 255)
FLAME, FLAME2 = (255, 200, 90, 255), (255, 246, 210, 255)
IRON = (70, 72, 80, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def base(name, glows):
    day = Image.open(os.path.join(D, name + '.png')).convert('RGBA').resize((128 * S, 128 * S), Image.LANCZOS)
    im = Image.new('RGBA', day.size, (0, 0, 0, 0))
    glow = Image.new('RGBA', day.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(glow)
    for (x, y, r, a) in glows:
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 196, 110, a))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(9 * S)))
    im.alpha_composite(day)
    return im, ImageDraw.Draw(im)


def candle(d, x, y, h=9):
    d.rectangle(sc([(x - 2.4, y - h), (x + 2.4, y)]), fill=WAX, outline=OL, width=S)
    d.polygon(sc([(x, y - h - 7), (x + 2.8, y - h - 1.6), (x, y - h + 0.6), (x - 2.8, y - h - 1.6)]), fill=FLAME, outline=OL, width=S)
    d.polygon(sc([(x, y - h - 4.4), (x + 1.2, y - h - 1.6), (x, y - h), (x - 1.2, y - h - 1.6)]), fill=FLAME2)


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def lantern(d, x, y, w=12, h=16, hook=6):
    if hook: d.line(sc([(x, y - h / 2 - hook), (x, y - h / 2)]), fill=OL, width=int(1.4 * S))
    d.rectangle(sc([(x - w / 2, y - h / 2), (x + w / 2, y + h / 2)]), fill=IRON, outline=OL, width=2 * S)
    d.rectangle(sc([(x - w / 2 + 2.6, y - h / 2 + 3), (x + w / 2 - 2.6, y + h / 2 - 3)]), fill=FLAME)
    d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 3)]), fill=FLAME2)
    d.line(sc([(x - w / 2 - 1, y - h / 2), (x + w / 2 + 1, y - h / 2)]), fill=OL, width=int(2.4 * S))





BRASS, BRASS2 = (214, 170, 80, 255), (160, 120, 50, 255)
SHADE, SHADE2 = (255, 238, 176, 255), (255, 250, 220, 255)


def oil_lamp(d, x, y):
    # a brass oil lamp standing at (x, y): the font, the collar, the glass chimney with the flame in it
    d.ellipse(sc([(x - 7, y - 6), (x + 7, y)]), fill=BRASS, outline=OL, width=int(1.6 * S))
    d.rectangle(sc([(x - 2.4, y - 9), (x + 2.4, y - 5)]), fill=BRASS2, outline=OL, width=S)
    d.rectangle(sc([(x - 3.6, y - 22), (x + 3.6, y - 9)]), fill=(255, 244, 214, 255), outline=OL, width=int(1.4 * S))
    d.polygon(sc([(x, y - 19), (x + 2, y - 14), (x, y - 11), (x - 2, y - 14)]), fill=FLAME)
    d.ellipse(sc([(x - 0.9, y - 15.4), (x + 0.9, y - 12.6)]), fill=FLAME2)








EMBER, EMBER2, EMBER3 = (200, 60, 24, 255), (255, 130, 40, 255), (255, 214, 120, 255)


def overglow(im, glows, blur=6):
    over = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(over)
    for (x, y, r, a) in glows:
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 196, 110, a))
    im.alpha_composite(over.filter(ImageFilter.GaussianBlur(blur * S)))
    return ImageDraw.Draw(im)


def embers(d, x, y, rx, ry):
    # the burning heart down in the hollow: a red bed, orange coals, a yellow-white core
    d.ellipse(sc([(x - rx, y - ry), (x + rx, y + ry)]), fill=EMBER)
    d.ellipse(sc([(x - rx * 0.7, y - ry * 0.6), (x + rx * 0.6, y + ry * 0.7)]), fill=EMBER2)
    d.ellipse(sc([(x - rx * 0.3, y - ry * 0.25), (x + rx * 0.25, y + ry * 0.35)]), fill=EMBER3)


for n in 'ABC':
    os.makedirs(os.path.join(D, 'LavaTreeLit'), exist_ok=True)
    os.makedirs(os.path.join(D, 'PeggedHideLit'), exist_ok=True)
    os.makedirs(os.path.join(D, 'GooseBarnaclesLit'), exist_ok=True)

# the lava-tree moulds: the heartwood still smouldering down in the hollow, light coming up out of the hole
for n, (x, y, rx, ry, top) in (('A', (62, 49, 13, 5, True)), ('B', (64, 31, 9, 4, True)), ('C', (92, 84, 4.5, 8, False))):
    im, d = base('LavaTree/LavaTree' + n, [(x, y - (6 if top else 0) + (8 if n == 'B' else 0), 12 if n != 'B' else 9, 200)])
    embers(d, x, y, rx, ry)
    d = overglow(im, [(x, y - (4 if top else 0), 10, 90)], blur=4)
    save(im, 'LavaTreeLit/LavaTreeLit' + n)

# the pegged hides: the tanner's lantern stood on the ground by the frame, for the scraping goes on after dark
for n, (x, y) in (('A', (100, 100)), ('B', (28, 100)), ('C', (26, 40))):
    im, d = base('PeggedHide/PeggedHide' + n, [(x, y - 4, 11, 200)])
    d = overglow(im, [(64, 64, 28, 40)])
    lantern(d, x, y, w=10, h=14, hook=0)
    save(im, 'PeggedHideLit/PeggedHideLit' + n)

# the goose barnacles: a gatherer's lantern set on the timber or the plate beside the clump
for n, (x, y) in (('A', (100, 50)), ('B', (90, 38)), ('C', (40, 104))):
    im, d = base('GooseBarnacles/GooseBarnacles' + n, [(x, y - 4, 11, 200)])
    d = overglow(im, [(64, 64, 28, 40)])
    lantern(d, x, y, w=10, h=14, hook=0)
    save(im, 'GooseBarnaclesLit/GooseBarnaclesLit' + n)
print('ok')
