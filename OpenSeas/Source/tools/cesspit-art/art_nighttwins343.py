# Round 343 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   BittenOarsLit/BittenOarsLit{A,B,C}.png            the bitten oars, a boat lantern set down among them.
#   SaltStalagmitesLit/SaltStalagmitesLit{A,B,C}.png  the salt stalagmites, miners' candle stubs at their feet.
#   AmberPineStumpLit/AmberPineStumpLit{A,B,C}.png    the amber pine stump, a candle on it, its amber beads catching the light.
#   python art_nighttwins343.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


import numpy as np


def wick_flame(d, x, y, h=11):
    d.line(sc([(x, y), (x, y - 2.4)]), fill=OL, width=int(1.4 * S))
    d.polygon(sc([(x, y - h - 2), (x + 3.4, y - 5), (x, y - 1), (x - 3.4, y - 5)]), fill=FLAME, outline=OL, width=S)
    d.polygon(sc([(x, y - h + 2), (x + 1.4, y - 4.6), (x, y - 2.2), (x - 1.4, y - 4.6)]), fill=FLAME2)



def shine_beads(im, name):
    # the amber beads catch the light: brighten the orange in the day art and give each a pale glint
    a = np.array(im.resize((128, 128), Image.LANCZOS)).astype(int)
    m = (a[:, :, 0] > 200) & (a[:, :, 1] > 100) & (a[:, :, 1] < 190) & (a[:, :, 2] < 90) & (a[:, :, 3] > 200)
    big = np.array(Image.fromarray((m * 255).astype('uint8')).resize((128 * S, 128 * S), Image.NEAREST)) > 0
    over = np.zeros((128 * S, 128 * S, 4), 'uint8'); over[big] = (255, 226, 120, 255)
    gl = Image.fromarray(over, 'RGBA').filter(ImageFilter.GaussianBlur(3 * S))
    ga = np.array(gl).astype(float); ga[:, :, :3] = (255, 210, 110); ga[:, :, 3] = np.clip(ga[:, :, 3] * 2.2, 0, 190)
    under = Image.fromarray(ga.astype('uint8'), 'RGBA')
    out = Image.new('RGBA', im.size, (0, 0, 0, 0)); out.alpha_composite(under); out.alpha_composite(im)
    hl = np.zeros((128 * S, 128 * S, 4), 'uint8'); hl[big] = (255, 236, 150, 200)
    out.alpha_composite(Image.fromarray(hl, 'RGBA'))
    return out


for k in ('BittenOarsLit', 'SaltStalagmitesLit', 'AmberPineStumpLit'): os.makedirs(os.path.join(D, k), exist_ok=True)

# a boat lantern set down among the oars
for n, (x, y) in (('A', (102, 100)), ('B', (100, 58)), ('C', (30, 92))):
    im, d = base('BittenOars/BittenOars' + n, [(x, y, 12, 210)])
    d = overglow(im, [(64, 66, 32, 30)])
    lantern(d, x, y, 13, 18, 0)
    d.arc(sc([(x - 5.5, y - 16), (x + 5.5, y - 5)]), 180, 360, fill=OL, width=int(1.6 * S))
    save(im, 'BittenOarsLit/BittenOarsLit' + n)

# miners' candle stubs stood at the feet of the cones
for n, spots in (('A', ((52, 90), (80, 92), (100, 92))), ('B', ((64, 90), (100, 92))), ('C', ((40, 84), (90, 90)))):
    im, d = base('SaltStalagmites/SaltStalagmites' + n, [(x, y - 8, 9, 200) for (x, y) in spots])
    d = overglow(im, [(64, 70, 30, 30)])
    for (x, y) in spots: candle(d, x, y, 7)
    save(im, 'SaltStalagmitesLit/SaltStalagmitesLit' + n)

# a candle stood on the stump, the amber beads catching its light
for n, spots in (('A', ((96, 106),)), ('B', ((57, 80), (71, 78))), ('C', ((40, 91),))):
    im, d = base('AmberPineStump/AmberPineStump' + n, [(x, y - 8, 11, 210) for (x, y) in spots])
    d = overglow(im, [(64, 70, 30, 30)])
    im = shine_beads(im, n); d = ImageDraw.Draw(im)
    for (x, y) in spots: candle(d, x, y, 9)
    save(im, 'AmberPineStumpLit/AmberPineStumpLit' + n)
print('ok')
