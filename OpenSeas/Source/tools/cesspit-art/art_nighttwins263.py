# Round 263 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   TinHeartsLit/TinHeartsLit{A,B,C}.png      the beating heart's pinned tin hearts, a candle lit among them.
#   TowelStackLit.png                         the bathhouse's towel shelves, an oil lamp set on the top shelf.
#   PitchedSnagLit/PitchedSnagLit{A,B,C}.png  the tar flats' pitched snags, a skimmer's lantern hung in the branches.
#   python art_nighttwins263.py "<staged Textures>/OpenSeas/Cesspit/Features"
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








for sub in ('TinHeartsLit', 'PitchedSnagLit'):
    os.makedirs(os.path.join(D, sub), exist_ok=True)


def overglow(im, glows, blur=6):
    over = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(over)
    for (x, y, r, a) in glows:
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 196, 110, a))
    im.alpha_composite(over.filter(ImageFilter.GaussianBlur(blur * S)))
    return ImageDraw.Draw(im)


# the tin hearts: a candle lit among them, every heart catching it
im, d = base('TinHearts/TinHeartsA', [(64, 72, 14, 200)])
d = overglow(im, [(64, 72, 16, 70)])
candle(d, 64, 76, h=8)
save(im, 'TinHeartsLit/TinHeartsLitA')
im, d = base('TinHearts/TinHeartsB', [(26, 74, 12, 200)])
d = overglow(im, [(40, 72, 18, 60)])
candle(d, 26, 80, h=8)
save(im, 'TinHeartsLit/TinHeartsLitB')
im, d = base('TinHearts/TinHeartsC', [(64, 72, 14, 200)])
d = overglow(im, [(64, 76, 18, 60)])
d.polygon(sc([(64, 61), (66.8, 66.4), (64, 69), (61.2, 66.4)]), fill=FLAME, outline=OL, width=S)
d.polygon(sc([(64, 63.6), (65.2, 66.4), (64, 68), (62.8, 66.4)]), fill=FLAME2)
save(im, 'TinHeartsLit/TinHeartsLitC')

# the bath's towel shelves: an oil lamp set on the top shelf, the towels warm in it
im, d = base('TowelStack', [(94, 30, 14, 160)])
d = overglow(im, [(94, 34, 22, 90)])
oil_lamp(d, 94, 42)
save(im, 'TowelStackLit')

# the pitched snags: a skimmer's lantern hung in the branches to find the way across the flat at night
im, d = base('PitchedSnag/PitchedSnagA', [(72, 62, 13, 200)])
lantern(d, 72, 62, w=10, h=14, hook=10)
save(im, 'PitchedSnagLit/PitchedSnagLitA')
im, d = base('PitchedSnag/PitchedSnagB', [(78, 76, 13, 200)])
lantern(d, 78, 76, w=10, h=14, hook=10)
save(im, 'PitchedSnagLit/PitchedSnagLitB')
im, d = base('PitchedSnag/PitchedSnagC', [(58, 80, 13, 200)])
lantern(d, 58, 80, w=10, h=14, hook=10)
save(im, 'PitchedSnagLit/PitchedSnagLitC')
print('ok')
