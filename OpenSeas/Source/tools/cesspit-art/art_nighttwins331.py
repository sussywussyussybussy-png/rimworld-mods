# Round 331 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   FrostFloretsLit/FrostFloretsLit{A,B,C}.png  the frost flowers, an ice fisher's lantern set down in the bed.
#   ConchShellsLit/ConchShellsLit{A,B,C}.png    the conch shells, one of them made a lamp: oil in the mouth and a wick lit.
#   DendritesLit/DendritesLit{A,B,C}.png        the dendrite flakes, a collector's lantern by them.
#   python art_nighttwins331.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


for k in ('FrostFloretsLit', 'ConchShellsLit', 'DendritesLit'): os.makedirs(os.path.join(D, k), exist_ok=True)

for day, spots in (('FrostFlorets', (('A', (64, 70)), ('B', (66, 68)), ('C', (100, 70)))),
                   ('Dendrites', (('A', (102, 44)), ('B', (100, 44)), ('C', (64, 50))))):
    for n, (x, y) in spots:
        im, d = base(day + '/' + day + n, [(x, y - 4, 9, 200)])
        d = overglow(im, [(64, 70, 28, 40)])
        lantern(d, x, y, w=10, h=14, hook=0)
        save(im, day + 'Lit/' + day + 'Lit' + n)


def wick_flame(d, x, y, h=13):
    # a flame standing on a wick in the oil, no candle under it
    d.line(sc([(x, y), (x, y - 3)]), fill=OL, width=int(1.6 * S))
    d.polygon(sc([(x, y - h - 2), (x + 4.2, y - 5.5), (x, y - 1.2), (x - 4.2, y - 5.5)]), fill=FLAME, outline=OL, width=S)
    d.polygon(sc([(x, y - h + 2), (x + 1.8, y - 5), (x, y - 2.6), (x - 1.8, y - 5)]), fill=FLAME2)


# the conch lamps: oil poured into the mouth of one shell and a wick laid in it, lit
for n, (x, y) in (('A', (28, 88)), ('B', (54, 102)), ('C', (60, 74))):
    im, d = base('ConchShells/ConchShells' + n, [(x, y - 6, 10, 210)])
    d = overglow(im, [(64, 70, 26, 34)])
    d.ellipse(sc([(x - 6, y - 2), (x + 6, y + 2)]), fill=(120, 86, 40, 255), outline=OL, width=S)
    wick_flame(d, x, y)
    save(im, 'ConchShellsLit/ConchShellsLit' + n)
print('ok')
