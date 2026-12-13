# Round 307 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   GlasswortLit/GlasswortLit{A,B,C}.png    the glasswort beds, a picker's lantern stood in the mud by them.
#   SeaBeansLit/SeaBeansLit{A,B,C}.png      the sea beans, a beachcomber's lantern set down by them.
#   TarRushesLit/TarRushesLit{A,B,C}.png    the tar-pit rushes, a rushlight burning in its iron nip among them.
#   python art_nighttwins307.py "<staged Textures>/OpenSeas/Cesspit/Features"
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








def overglow(im, glows, blur=6):
    over = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(over)
    for (x, y, r, a) in glows:
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 196, 110, a))
    im.alpha_composite(over.filter(ImageFilter.GaussianBlur(blur * S)))
    return ImageDraw.Draw(im)



PITH = (230, 218, 172, 255)


def rushlight(d, bx, by, dirn):
    # an iron nip on a three-legged foot, holding a peeled rush dipped in tar, its end burning
    for fx in (-5, 0, 5): d.line(sc([(bx + fx, by), (bx, by - 4)]), fill=OL, width=int(1.6 * S))
    d.line(sc([(bx, by - 4), (bx, by - 27)]), fill=OL, width=int(2.4 * S))
    d.line(sc([(bx, by - 4), (bx, by - 27)]), fill=IRON, width=int(1.2 * S))
    x0, y0, x1, y1 = bx - dirn * 7, by - 24, bx + dirn * 8, by - 33
    d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int(3.2 * S))
    d.line(sc([(x0, y0), (x1, y1)]), fill=PITH, width=int(1.6 * S))
    d.rectangle(sc([(bx - 1.8, by - 30), (bx + 1.8, by - 25)]), fill=IRON, outline=OL, width=S)
    d.polygon(sc([(x1, y1 - 8), (x1 + 2.8, y1 - 2), (x1, y1 + 1), (x1 - 2.8, y1 - 2)]), fill=FLAME, outline=OL, width=S)
    d.polygon(sc([(x1, y1 - 5), (x1 + 1.2, y1 - 2), (x1, y1), (x1 - 1.2, y1 - 2)]), fill=FLAME2)


for k in ('GlasswortLit', 'SeaBeansLit', 'TarRushesLit'): os.makedirs(os.path.join(D, k), exist_ok=True)

# the glasswort: the pickers go out on the marsh after dark when the tide of heat is off it, and stand a lantern in the mud
for n, (x, y) in (('A', (100, 100)), ('B', (32, 100)), ('C', (40, 40))):
    im, d = base('Glasswort/Glasswort' + n, [(x, y - 4, 9, 200)])
    d = overglow(im, [(64, 64, 28, 40)])
    lantern(d, x, y, w=10, h=14, hook=0)
    save(im, 'GlasswortLit/GlasswortLit' + n)

# the sea beans: the beachcombers walk the slab edges by lantern, for the beans come up out of the cracks at night
for n, (x, y) in (('A', (64, 34)), ('B', (98, 96)), ('C', (34, 38))):
    im, d = base('SeaBeans/SeaBeans' + n, [(x, y - 4, 9, 200)])
    d = overglow(im, [(64, 64, 28, 40)])
    lantern(d, x, y, w=10, h=14, hook=0)
    save(im, 'SeaBeansLit/SeaBeansLit' + n)

# the tar-pit rushes: a rush peeled and dipped in the tar burns an hour in its nip, and the tar-gatherers light their way so
for n, bx, by, dirn in (('A', 104, 86, -1), ('B', 26, 86, 1), ('C', 30, 92, 1)):
    fx, fy = bx + dirn * 8, by - 36
    im, d = base('TarRushes/TarRushes' + n, [(fx, fy, 9, 200)])
    d = overglow(im, [(64, 64, 28, 40)])
    rushlight(d, bx, by, dirn)
    save(im, 'TarRushesLit/TarRushesLit' + n)
print('ok')
