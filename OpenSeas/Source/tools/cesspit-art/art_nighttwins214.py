# Round 214 of the perfect cesspit: night twins for two pieces that stand in many built layers, drawn over their day
# art (run art_batch2.py and the nightstand's art first). 128x128.
#   NightstandLit.png  the lamp on the bedside table lit, its shade glowing, light on the table top.
#   LedgerDeskLit.png  a brass oil lamp lit on the clerk's desk, its chimney bright, light on the open ledger.
#   python art_nighttwins214.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


# the nightstand: its lamp lit, the shade glowing, light down on the top
im, d = base('Nightstand', [(64, 36, 22, 190)])
d.polygon(sc([(48.5, 23.4), (80, 23.4), (87, 42.6), (42.4, 42.6)]), fill=SHADE)
d.polygon(sc([(56, 26), (72, 26), (76, 40), (52, 40)]), fill=SHADE2)
d.line(sc([(38, 58), (90, 58)]), fill=(196, 140, 92, 255), width=int(1.6 * S))
save(im, 'NightstandLit')

# the clerk's desk: a brass oil lamp lit on its back rail, the ledger catching the light
im, d = base('LedgerDesk', [(28, 32, 20, 190), (60, 60, 22, 90)])
oil_lamp(d, 26, 37)
save(im, 'LedgerDeskLit')
print('ok')
