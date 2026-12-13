# Round 323 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SilverweedLit/SilverweedLit{A,B,C}.png    the mirror floor's silverweed, a root-digger's lantern set down by it.
#   CottongrassLit/CottongrassLit{A,B,C}.png  the aurora shelf's cottongrass, a watcher's stone lamp burning wicks of its down.
#   GlassHairLit/GlassHairLit{A,B,C}.png      the lava field's glass hair, a gatherer's lantern by the drift.
#   python art_nighttwins323.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


SOAP, SOAP2 = (128, 130, 122, 255), (162, 164, 154, 255)


def stone_lamp(d, x, y, k=1.45):
    # a watcher's lamp at (x, y): a half-moon dish of soapstone, the straight edge to the front, a row of little flames
    # along it where the wicks of twisted cottongrass down lie in the oil
    def P(px, py): return (x + px * k, y + py * k)
    d.pieslice(sc([P(-11, -9), P(11, 9)]), 180, 360, fill=SOAP, outline=OL, width=int(1.6 * S))
    d.rectangle(sc([P(-11, -1), P(11, 2.4)]), fill=SOAP2, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([P(-8, -6), P(8, -0.5)]), fill=(70, 56, 30, 255))
    tongues = [(-6.6, 5.0), (-2.2, 6.6), (2.2, 6.0), (6.6, 4.6)]
    for (fx, fh) in tongues:
        d.ellipse(sc([P(fx - 2.9, -1.4 - fh - 0.9), P(fx + 2.9, 0.4)]), fill=OL)
    for (fx, fh) in tongues:
        d.ellipse(sc([P(fx - 2.1, -1.4 - fh), P(fx + 2.1, -0.4)]), fill=FLAME)
    for (fx, fh) in tongues:
        d.ellipse(sc([P(fx - 0.9, -1.4 - fh * 0.55), P(fx + 0.9, -1.0)]), fill=FLAME2)


for k in ('SilverweedLit', 'CottongrassLit', 'GlassHairLit'): os.makedirs(os.path.join(D, k), exist_ok=True)

for day, spots in (('Silverweed', (('A', (30, 42)), ('B', (64, 92)), ('C', (98, 40)))),
                   ('GlassHair', (('A', (98, 40)), ('B', (30, 40)), ('C', (30, 40))))):
    for n, (x, y) in spots:
        im, d = base(day + '/' + day + n, [(x, y - 4, 9, 200)])
        d = overglow(im, [(64, 64, 28, 40)])
        lantern(d, x, y, w=10, h=14, hook=0)
        save(im, day + 'Lit/' + day + 'Lit' + n)

for n, (x, y) in (('A', (98, 98)), ('B', (32, 96)), ('C', (98, 80))):
    im, d = base('Cottongrass/Cottongrass' + n, [(x, y - 5, 11, 210)])
    d = overglow(im, [(64, 64, 28, 40)])
    stone_lamp(d, x, y)
    save(im, 'CottongrassLit/CottongrassLit' + n)
print('ok')
