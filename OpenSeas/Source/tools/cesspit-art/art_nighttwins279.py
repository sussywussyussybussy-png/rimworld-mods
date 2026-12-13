# Round 279 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SleepingRollLit/SleepingRollLit{A,B,C}.png          the heart pilgrims' sleeping rolls, a candle stub burning by each.
#   CrockFloatLit/CrockFloatLit{A,B,C}.png              the picklers' floats on the brine, a little lamp on a stick on each.
#   DroppedKeepsakesLit/DroppedKeepsakesLit{A,B,C}.png  the things dropped down the wells, a candle left among them.
#   python art_nighttwins279.py "<staged Textures>/OpenSeas/Cesspit/Features"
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








for sub in ('SleepingRollLit', 'CrockFloatLit', 'DroppedKeepsakesLit'):
    os.makedirs(os.path.join(D, sub), exist_ok=True)


def overglow(im, glows, blur=6):
    over = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(over)
    for (x, y, r, a) in glows:
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 196, 110, a))
    im.alpha_composite(over.filter(ImageFilter.GaussianBlur(blur * S)))
    return ImageDraw.Draw(im)


def saucer(d, x, y):
    d.ellipse(sc([(x - 6, y - 2.6), (x + 6, y + 2.6)]), fill=(150, 146, 140, 255), outline=OL, width=S)


# the pilgrims' sleeping rolls: a candle stub on a saucer by the pillow, burning on while its sleeper is away
for n, (x, y), g in (('A', (102, 40), (64, 60)), ('B', (100, 66), (60, 60)), ('C', (96, 106), (66, 76))):
    im, d = base('SleepingRoll/SleepingRoll' + n, [(x, y - 10, 11, 200)])
    d = overglow(im, [(g[0], g[1], 26, 45)])
    saucer(d, x, y)
    candle(d, x, y, h=7)
    save(im, 'SleepingRollLit/SleepingRollLit' + n)

# the picklers' floats: a little lamp on a stick stuck in each, so the floats can be found on the brine after dark
for n, px in (('A', 64), ('B', 64), ('C', 56)):
    top = 44 if n != 'C' else 46
    im, d = base('CrockFloat/CrockFloat' + n, [(px, 26, 12, 200)])
    d = overglow(im, [(64, 62, 28, 40)])
    d.line(sc([(px, top), (px, 32)]), fill=OL, width=int(2.6 * S))
    d.line(sc([(px, top), (px, 32)]), fill=(150, 110, 70, 255), width=int(1.2 * S))
    lantern(d, px, 26, w=9, h=12, hook=0)
    save(im, 'CrockFloatLit/CrockFloatLit' + n)

# the keepsakes: a candle stood among them by someone who came down to look for what they had dropped
for n, (x, y), g in (('A', (86, 56), (60, 70)), ('B', (36, 104), (56, 72)), ('C', (92, 46), (64, 64))):
    im, d = base('DroppedKeepsakes/DroppedKeepsakes' + n, [(x, y - 10, 11, 200)])
    d = overglow(im, [(g[0], g[1], 26, 45)])
    saucer(d, x, y)
    candle(d, x, y, h=8)
    save(im, 'DroppedKeepsakesLit/DroppedKeepsakesLit' + n)
print('ok')
