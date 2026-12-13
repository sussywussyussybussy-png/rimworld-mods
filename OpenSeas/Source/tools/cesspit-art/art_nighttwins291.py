# Round 291 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   RhubarbPotsLit.png                     the forced rhubarb, a candle stood among the pots, for it is pulled by candlelight.
#   PackingCasesLit.png                    the warehouse cases, the night watchman's lantern set on top of the stack.
#   SkimmingRaftLit/SkimmingRaftLit{A,B,C}.png  the tar skimmers' rafts, a lantern set on the boards.
#   python art_nighttwins291.py "<staged Textures>/OpenSeas/Cesspit/Features"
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








os.makedirs(os.path.join(D, 'SkimmingRaftLit'), exist_ok=True)


def overglow(im, glows, blur=6):
    over = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(over)
    for (x, y, r, a) in glows:
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 196, 110, a))
    im.alpha_composite(over.filter(ImageFilter.GaussianBlur(blur * S)))
    return ImageDraw.Draw(im)


# the forced rhubarb: a candle among the pots, the growers pull it by candlelight so the stalks stay pale
im, d = base('RhubarbPots', [(30, 92, 9, 200)])
d = overglow(im, [(60, 80, 26, 40)])
d.ellipse(sc([(24, 102), (36, 106)]), fill=(150, 146, 140, 255), outline=OL, width=S)
candle(d, 30, 104, h=8)
save(im, 'RhubarbPotsLit')

# the packing cases: the night watchman's lantern set on top of the stack
im, d = base('PackingCases', [(38, 34, 11, 200)])
d = overglow(im, [(64, 64, 28, 40)])
lantern(d, 38, 38, w=10, h=14, hook=0)
save(im, 'PackingCasesLit')

# the skimmers' rafts: a lantern on the boards, for the soft pitch is easiest lifted in the cool of the night
for n, (x, y) in (('A', (80, 80)), ('B', (72, 44)), ('C', (50, 50))):
    im, d = base('SkimmingRaft/SkimmingRaft' + n, [(x, y - 4, 11, 200)])
    d = overglow(im, [(64, 64, 28, 40)])
    lantern(d, x, y, w=10, h=14, hook=0)
    save(im, 'SkimmingRaftLit/SkimmingRaftLit' + n)
print('ok')
