# Round 249 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   PackedLensesLit.png  the prism cave's crate of lenses, a candle stood on its lid, the lenses shining.
#   BathysphereLit.png   the bell field's bathysphere, a light inside it showing warm through the fogged portholes.
#   EmptyPlinthLit.png   the drowned hall's empty plinth, a candle left burning at its front edge.
#   python art_nighttwins249.py "<staged Textures>/OpenSeas/Cesspit/Features"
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








# the crate of lenses: a candle on the lid's corner, the lenses catching it
im, d = base('PackedLenses', [(26, 46, 12, 200), (60, 56, 26, 80)])
candle(d, 24, 56, h=8)
for (x, y) in ((38, 46), (51, 46), (64, 46), (77, 52), (90, 52)):
    d.ellipse(sc([(x - 1.3, y - 3), (x + 1.3, y - 0.4)]), fill=(255, 246, 214, 255))
save(im, 'PackedLensesLit')

# the bathysphere: a light inside, warm through the fogged glass of all three portholes
im, d = base('Bathysphere', [])
over = Image.new('RGBA', im.size, (0, 0, 0, 0))
o = ImageDraw.Draw(over)
holes = ((36, 87, 5.5), (64.5, 77, 7.5), (92, 87, 5.5))
for (x, y, r) in holes:
    o.ellipse(sc([(x - r * 2.2, y - r * 2.2), (x + r * 2.2, y + r * 2.2)]), fill=(255, 196, 110, 90))
im.alpha_composite(over.filter(ImageFilter.GaussianBlur(4 * S)))
d = ImageDraw.Draw(im)
for (x, y, r) in holes:
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 206, 120, 255))
    d.ellipse(sc([(x - r * 0.55, y - r * 0.55), (x + r * 0.55, y + r * 0.55)]), fill=(255, 240, 196, 255))
    d.arc(sc([(x - r * 0.8, y - r * 0.8), (x + r * 0.8, y + r * 0.8)]), 200, 260, fill=(255, 255, 255, 200), width=int(1 * S))
save(im, 'BathysphereLit')

# the empty plinth: a candle left burning at its front, its wax run over the edge
im, d = base('EmptyPlinth', [(64, 82, 13, 200), (64, 64, 28, 70)])
over = Image.new('RGBA', im.size, (0, 0, 0, 0))
ImageDraw.Draw(over).ellipse(sc([(44, 66), (84, 104)]), fill=(255, 196, 110, 110))
im.alpha_composite(over.filter(ImageFilter.GaussianBlur(6 * S)))
d = ImageDraw.Draw(im)
d.polygon(sc([(61, 96), (67, 96), (68, 101), (66, 104), (64, 100)]), fill=(250, 244, 222, 255))
candle(d, 64, 96, h=9)
save(im, 'EmptyPlinthLit')
print('ok')
