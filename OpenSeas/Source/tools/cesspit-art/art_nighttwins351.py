# Round 351 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   PicnicRugLit/PicnicRugLit{A,B,C}.png      a picnic kept on after dark, a lantern stood on the rug.
#   SaltCairnLit/SaltCairnLit{A,B,C}.png      a salt cairn with a storm lantern hung on its cane (stood at its foot
#                                             where the cane is down), to bring the road in at night.
#   SpeakerPostLit/SpeakerPostLit{A,B}.png    a drive-in speaker post with the little lamp on its top lit.
#   python art_nighttwins351.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




for k in ('PicnicRugLit', 'SaltCairnLit', 'SpeakerPostLit'): os.makedirs(os.path.join(D, k), exist_ok=True)

# a lantern stood on the rug: the picnic kept on after dark
for n, (x, y) in (('A', (98, 90)), ('B', (96, 64)), ('C', (54, 90))):
    im, d = base('PicnicRug/PicnicRug' + n, [(x, y, 14, 210)])
    d = overglow(im, [(x, y, 24, 40)])
    lantern(d, x, y - 2, 10, 13, 0)
    save(im, 'PicnicRugLit/PicnicRugLit' + n)

# a storm lantern hung on the cairn's cane, or stood at its foot where the cane is down
for n, (x, y, hook) in (('A', (63, 34, 6)), ('B', (62, 28, 6)), ('C', (94, 94, 0))):
    im, d = base('SaltCairn/SaltCairn' + n, [(x, y, 12, 220)])
    d = overglow(im, [(x, y, 22, 40)])
    lantern(d, x, y, 11, 14, hook)
    save(im, 'SaltCairnLit/SaltCairnLit' + n)

# the speaker post's little lamp lit on its top
for n in 'AB':
    im, d = base('SpeakerPost/SpeakerPost' + n, [(64, 11, 10, 230)])
    d = overglow(im, [(64, 11, 18, 50)])
    d.ellipse(sc([(58.5, 5), (69.5, 15)]), fill=FLAME2, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(61, 7.5), (65, 11.5)]), fill=(255, 255, 240, 255))
    save(im, 'SpeakerPostLit/SpeakerPostLit' + n)
print('ok')
