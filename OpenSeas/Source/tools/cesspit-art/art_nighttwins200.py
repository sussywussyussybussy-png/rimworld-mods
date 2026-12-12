# Round 200 of the perfect cesspit: night twins for three pieces of the deep natural layers, drawn over their day art
# (run the day scripts first: art_starfall.py, art_leviathan.py, art_heart.py). 128x128.
#   WishCairnLit.png        candles stood lit round the foot and on the top stone of the wish cairn.
#   HuntersBlindLit.png     a shuttered lantern lit behind the blind, its light leaking through the hide at the seams.
#   ListeningTrumpetLit.png a candle burning on the physician's stool, the brass bell catching it.
#   python art_nighttwins200.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


# the cairn: candles round its foot and one on the top stone among the coins
im, d = base('WishCairn', [(64, 60, 40, 150), (40, 112, 18, 120), (90, 112, 18, 120)])
candle(d, 64, 42, 8)
for (x, y) in ((22, 114), (44, 120), (88, 120), (106, 114)):
    candle(d, x, y)
save(im, 'WishCairnLit')

# the blind: a shuttered lantern behind it, light leaking through the seams of the hide
im, d = base('HuntersBlind', [(64, 22, 44, 220), (30, 40, 20, 140), (100, 40, 20, 140)])
for (x, top) in ((25, 40), (46, 30), (68, 30), (90, 34), (109, 46)):
    d.line(sc([(x + 4, top + 6), (x + 2, 100)]), fill=(255, 214, 140, 230), width=int(1.8 * S))
d.line(sc([(40, 8), (40, 14)]), fill=OL, width=int(1.4 * S))                                    # the lantern hung on the spear
d.rectangle(sc([(33, 14), (47, 30)]), fill=IRON, outline=OL, width=2 * S)
d.rectangle(sc([(36, 17), (44, 27)]), fill=FLAME)
d.line(sc([(40, 17), (40, 27)]), fill=IRON, width=int(1.4 * S))
save(im, 'HuntersBlindLit')

# the trumpet: a candle on the stool, the bell catching its light
im, d = base('ListeningTrumpet', [(22, 80, 30, 180), (112, 40, 20, 90)])
candle(d, 22, 88, 8)
d.arc(sc([(104, 16), (124, 58)]), 150, 230, fill=(255, 236, 170, 255), width=int(2 * S))
save(im, 'ListeningTrumpetLit')
print('ok')
