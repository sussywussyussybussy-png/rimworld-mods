# Round 339 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   HopperSaltLit/HopperSaltLit{A,B,C}.png      the hopper salt, oil and a wick floated in the hollows of the crystals, lit.
#   MoonwortLit/MoonwortLit{A,B,C}.png          the moonwort, its spore spikes giving back a pale gold light (the brown one dark).
#   ThunderboltsLit/ThunderboltsLit{A,B,C}.png  the thunderbolts, a collector's oil lamp left on the scree.
#   python art_nighttwins339.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


for k in ('HopperSaltLit', 'MoonwortLit', 'ThunderboltsLit'): os.makedirs(os.path.join(D, k), exist_ok=True)

# the hopper lamps: a drop of oil and a wick in the hollow of a crystal, floated out lit
for n, spots in (('A', ((44, 62), (88, 52), (72, 92))), ('B', ((64, 66),)), ('C', ((44, 58), (91, 72), (52, 94)))):
    im, d = base('HopperSalt/HopperSalt' + n, [(x, y - 5, 8, 190) for (x, y) in spots])
    d = overglow(im, [(64, 68, 30, 30)])
    for (x, y) in spots:
        d.ellipse(sc([(x - 2.6, y - 1.2), (x + 2.6, y + 1.4)]), fill=(250, 210, 120, 255))
        wick_flame(d, x, y, 10 if n != 'B' else 13)
    save(im, 'HopperSaltLit/HopperSaltLit' + n)

# the moonwort: the gold spore beads glow; found by their colour in the day art
GOLD = [(214, 170, 72), (244, 214, 128)]
for n in 'ABC':
    day = Image.open(os.path.join(D, 'Moonwort/Moonwort' + n + '.png')).convert('RGBA')
    a = np.array(day).astype(int)
    m = np.zeros(a.shape[:2], bool)
    for g in GOLD:
        m |= (np.abs(a[:, :, :3] - np.array(g)).sum(axis=2) < 60) & (a[:, :, 3] > 200)
    glow = np.zeros_like(a)
    glow[:, :, :3] = (255, 236, 160)
    glow[m, 3] = 255
    gl = Image.fromarray(glow.astype('uint8'), 'RGBA').filter(ImageFilter.GaussianBlur(7))
    ga = np.array(gl).astype(float)
    ga[:, :, :3] = (255, 236, 160)
    ga[:, :, 3] = np.clip(ga[:, :, 3] * 4.0, 0, 210)
    yy, xx = np.mgrid[0:ga.shape[0], 0:ga.shape[1]]
    edge = np.minimum(np.minimum(xx, ga.shape[1] - 1 - xx), np.minimum(yy, ga.shape[0] - 1 - yy))
    ga[:, :, 3] *= np.clip(edge / 10.0, 0, 1)
    gl = Image.fromarray(ga.astype('uint8'), 'RGBA')
    out = Image.new('RGBA', day.size, (0, 0, 0, 0))
    out.alpha_composite(gl)
    lit = a.copy()
    lit[m, 0] = np.minimum(255, lit[m, 0] + 41); lit[m, 1] = np.minimum(255, lit[m, 1] + 40); lit[m, 2] = np.minimum(255, lit[m, 2] + 40)
    out.alpha_composite(Image.fromarray(lit.astype('uint8'), 'RGBA'))
    hl = np.zeros_like(a); hl[m] = (255, 250, 220, 120)
    out.alpha_composite(Image.fromarray(hl.astype('uint8'), 'RGBA').filter(ImageFilter.GaussianBlur(1)))
    out.save(os.path.join(D, 'MoonwortLit/MoonwortLit' + n + '.png'))

# the collector's lamp left burning on the scree
for n, (x, y) in (('A', (96, 94)), ('B', (100, 90)), ('C', (72, 104))):
    im, d = base('Thunderbolts/Thunderbolts' + n, [(x, y - 14, 10, 210)])
    d = overglow(im, [(64, 76, 30, 34)])
    oil_lamp(d, x, y)
    save(im, 'ThunderboltsLit/ThunderboltsLit' + n)
print('ok')
