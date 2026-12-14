# Round 355 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   CandleHeartLit/CandleHeartLit{A,B,C}.png  the pilgrims' candle hearts with every stub alight.
#   BadAirBoardLit/BadAirBoardLit{A,B,C}.png  a bad air board with a red lantern hung on it, to warn in the dark.
#   LawnBowlsLit/LawnBowlsLit{A,B,C}.png      the unfinished game, a lantern set down at the end of the rink.
#   python art_nighttwins355.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
import numpy as np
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
    # (round 347) the glow faded out over the last few pixels, so no edge of the square shows
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(D, name + '.png'))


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


import numpy as np


def wick_flame(d, x, y, h=11):
    d.line(sc([(x, y), (x, y - 2.4)]), fill=OL, width=int(1.4 * S))
    d.polygon(sc([(x, y - h - 2), (x + 3.4, y - 5), (x, y - 1), (x - 3.4, y - 5)]), fill=FLAME, outline=OL, width=S)
    d.polygon(sc([(x, y - h + 2), (x + 1.4, y - 4.6), (x, y - 2.2), (x - 1.4, y - 4.6)]), fill=FLAME2)





import math
for k in ('CandleHeartLit', 'BadAirBoardLit', 'LawnBowlsLit'): os.makedirs(os.path.join(D, k), exist_ok=True)


def heart_pt(t, cx, cy, k):
    x = 16 * math.sin(t) ** 3
    y = 13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t)
    return cx + x * k, cy - y * k


def tiny_flame(d, x, y):
    d.polygon(sc([(x, y - 6), (x + 1.8, y - 1.6), (x, y + 0.4), (x - 1.8, y - 1.6)]), fill=FLAME, outline=OL, width=S)
    d.polygon(sc([(x, y - 3.6), (x + 0.8, y - 1.4), (x, y - 0.4), (x - 0.8, y - 1.4)]), fill=FLAME2)


# every stub alight: flames on the stubs' places round the heart (the same curve the day art used)
for n, k, cnt, low in (('A', 2.9, 26, False), ('B', 2.4, 20, False), ('C', 2.8, 24, True)):
    pts = [heart_pt(i / cnt * 2 * math.pi, 64, 60, k) for i in range(cnt)]
    im, d = base('CandleHeart/CandleHeart' + n, [(64, 60, 30, 120)])
    d = overglow(im, [(x, y, 5, 70) for (x, y) in pts], 3)
    for j, (x, y) in enumerate(pts):
        if low and j % 4 == 1: continue
        tiny_flame(d, x, y - 1)
    save(im, 'CandleHeartLit/CandleHeartLit' + n)

# a red lantern hung on the board
RED = (230, 60, 40, 255)
for n, (x, y) in (('A', (90, 64)), ('B', (60, 74)), ('C', (40, 96))):
    im, d = base('BadAirBoard/BadAirBoard' + n, [(x, y, 12, 200)])
    d = overglow(im, [(x, y, 22, 40)])
    lantern(d, x, y, 10, 13, 5 if n != 'C' else 0)
    d.rectangle(sc([(x - 2.4, y - 3.5), (x + 2.4, y + 3.5)]), fill=RED)
    save(im, 'BadAirBoardLit/BadAirBoardLit' + n)

# a lantern set down at the end of the rink
for n, (x, y) in (('A', (100, 96)), ('B', (100, 64)), ('C', (24, 96))):
    im, d = base('LawnBowls/LawnBowls' + n, [(x, y, 13, 210)])
    d = overglow(im, [(x, y, 24, 40)])
    lantern(d, x, y, 11, 14, 0)
    save(im, 'LawnBowlsLit/LawnBowlsLit' + n)
print('ok')
