# Round 275 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SulphurCakesLit/SulphurCakesLit{A,B,C}.png      the sulphur drying boards, a miner's lamp on the end of the board.
#   ShoreGleaningsLit/ShoreGleaningsLit{A,B,C}.png  the lighthouse keepers' gleanings, a storm lantern set on the heap.
#   MiredCartLit/MiredCartLit{A,B,C}.png            the carts mired in the tar, a lantern hung on them to mark the place.
#   python art_nighttwins275.py "<staged Textures>/OpenSeas/Cesspit/Features"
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








for sub in ('SulphurCakesLit', 'ShoreGleaningsLit', 'MiredCartLit'):
    os.makedirs(os.path.join(D, sub), exist_ok=True)


def overglow(im, glows, blur=6):
    over = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(over)
    for (x, y, r, a) in glows:
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 196, 110, a))
    im.alpha_composite(over.filter(ImageFilter.GaussianBlur(blur * S)))
    return ImageDraw.Draw(im)


# the sulphur drying boards: a miner's lamp set down on the end of the board, the cakes pale green-gold in it
im, d = base('SulphurCakes/SulphurCakesA', [(98, 50, 10, 200)])
d = overglow(im, [(70, 66, 24, 50)])
oil_lamp(d, 98, 56)
save(im, 'SulphurCakesLit/SulphurCakesLitA')
im, d = base('SulphurCakes/SulphurCakesB', [(100, 86, 10, 200)])
d = overglow(im, [(80, 70, 24, 50)])
oil_lamp(d, 100, 94)
save(im, 'SulphurCakesLit/SulphurCakesLitB')
im, d = base('SulphurCakes/SulphurCakesC', [(96, 48, 12, 200)])
d = overglow(im, [(70, 62, 24, 50)])
oil_lamp(d, 96, 56)
save(im, 'SulphurCakesLit/SulphurCakesLitC')

# the keepers' gleanings: a storm lantern set on the heap, carried down to the shore to see what the night brought up
im, d = base('ShoreGleanings/ShoreGleaningsA', [(84, 40, 13, 200)])
d = overglow(im, [(62, 70, 26, 50)])
lantern(d, 84, 44, w=10, h=14, hook=0)
save(im, 'ShoreGleaningsLit/ShoreGleaningsLitA')
im, d = base('ShoreGleanings/ShoreGleaningsB', [(50, 40, 13, 200)])
d = overglow(im, [(54, 70, 26, 50)])
lantern(d, 50, 42, w=10, h=14, hook=0)
save(im, 'ShoreGleaningsLit/ShoreGleaningsLitB')
im, d = base('ShoreGleanings/ShoreGleaningsC', [(30, 46, 13, 200)])
d = overglow(im, [(56, 70, 26, 50)])
lantern(d, 30, 48, w=10, h=14, hook=0)
save(im, 'ShoreGleaningsLit/ShoreGleaningsLitC')

# the mired carts: a lantern hung on the cart to mark the soft place, its light lying on the tar
im, d = base('MiredCart/MiredCartA', [(36, 34, 13, 200)])
d = overglow(im, [(64, 80, 30, 45)])
lantern(d, 36, 34, w=10, h=14, hook=8)
save(im, 'MiredCartLit/MiredCartLitA')
im, d = base('MiredCart/MiredCartB', [(86, 52, 13, 200)])
d = overglow(im, [(64, 82, 30, 45)])
lantern(d, 86, 54, w=10, h=14, hook=0)
save(im, 'MiredCartLit/MiredCartLitB')
im, d = base('MiredCart/MiredCartC', [(102, 60, 10, 200)])
d = overglow(im, [(70, 82, 30, 45)])
d.line(sc([(102, 50), (109, 52)]), fill=OL, width=int(1.4 * S))
lantern(d, 102, 60, w=10, h=14, hook=8)
save(im, 'MiredCartLit/MiredCartLitC')
print('ok')
