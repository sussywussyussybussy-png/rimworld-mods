# Round 206 of the perfect cesspit: night twins for the sponge cathedral's offerings and the ship graveyard's winch,
# drawn over their day art (run art_sponges.py and art_graveyard.py first). 128x128.
#   VotiveOfferingLit.png votive candles stood lit on the offering stone among the coins.
#   SalvageWinchLit.png   a lantern hung on the winch's A-frame, the lifted bell catching it.
#   python art_nighttwins206.py "<staged Textures>/OpenSeas/Cesspit/Features"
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



# the offering: votive candles stood lit on the stone among the coins
im, d = base('VotiveOffering', [(64, 80, 40, 170)])
for (x, y, h) in ((28, 84, 8), (48, 78, 10), (100, 82, 8), (110, 94, 6), (70, 100, 7)):
    candle(d, x, y, h)
save(im, 'VotiveOfferingLit')

# the winch: a lantern hung on the left leg, the bell catching it
im, d = base('SalvageWinch', [(36, 82, 28, 190), (76, 64, 22, 100)])
lantern(d, 36, 84, 11, 15, 6)
d.arc(sc([(56, 54), (98, 92)]), 200, 250, fill=(255, 236, 170, 255), width=int(2 * S))
save(im, 'SalvageWinchLit')
print('ok')
