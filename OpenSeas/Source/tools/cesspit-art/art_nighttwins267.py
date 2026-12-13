# Round 267 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   ProspectHoleLit/ProspectHoleLit{A,B,C}.png  the starfall's test holes, a lantern on the spoil or hung on the spade.
#   ChannelBuoyLit/ChannelBuoyLit{A,B,C}.png    the lighthouse's buoys, a lamp lit in a cage on top in place of the topmark.
#   HareMortarLit/HareMortarLit{A,B,C}.png      the moon hare's mortars, a candle stood in the dust beside the bowl.
#   python art_nighttwins267.py "<staged Textures>/OpenSeas/Cesspit/Features"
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








for sub in ('ProspectHoleLit', 'ChannelBuoyLit', 'HareMortarLit'):
    os.makedirs(os.path.join(D, sub), exist_ok=True)


def overglow(im, glows, blur=6):
    over = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(over)
    for (x, y, r, a) in glows:
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 196, 110, a))
    im.alpha_composite(over.filter(ImageFilter.GaussianBlur(blur * S)))
    return ImageDraw.Draw(im)


# the prospect holes: a lantern set on the spoil, or hung from the spade, to dig on into the night by
im, d = base('ProspectHole/ProspectHoleA', [(86, 52, 13, 200)])
d = overglow(im, [(70, 74, 22, 60)])
lantern(d, 86, 50, w=10, h=14, hook=0)
save(im, 'ProspectHoleLit/ProspectHoleLitA')
im, d = base('ProspectHole/ProspectHoleB', [(56, 56, 13, 200)])
d = overglow(im, [(52, 74, 20, 60)])
lantern(d, 56, 54, w=10, h=14, hook=0)
save(im, 'ProspectHoleLit/ProspectHoleLitB')
im, d = base('ProspectHole/ProspectHoleC', [(100, 44, 13, 200)])
d = overglow(im, [(76, 70, 22, 60)])
d.line(sc([(92, 32), (100, 34)]), fill=OL, width=int(1.4 * S))
lantern(d, 100, 42, w=10, h=14, hook=6)
save(im, 'ProspectHoleLit/ProspectHoleLitC')

# the buoys: a lamp lit in a cage on top, that the keepers kept trimmed
def buoy_lamp(d, x, y):
    d.rectangle(sc([(x - 6, y - 8), (x + 6, y + 6)]), fill=FLAME, outline=OL, width=int(1.8 * S))
    for xx in (x - 2, x + 2):
        d.line(sc([(xx, y - 8), (xx, y + 6)]), fill=OL, width=int(1.2 * S))
    d.ellipse(sc([(x - 2, y - 3), (x + 2, y + 2)]), fill=FLAME2)
    d.polygon(sc([(x - 8, y - 8), (x + 8, y - 8), (x, y - 14)]), fill=IRON, outline=OL, width=int(1.4 * S))
for k, top in (('A', 30), ('B', 32), ('C', 34)):
    im, d = base('ChannelBuoy/ChannelBuoy' + k, [(64, top, 12, 200)])
    d = overglow(im, [(64, 60, 24, 50)])
    buoy_lamp(d, 64, top)
    save(im, 'ChannelBuoyLit/ChannelBuoyLit' + k)

# the moon hare's mortars: a candle stood in the dust by the bowl, the pounded herb pale in it
im, d = base('HareMortar/HareMortarA', [(28, 78, 12, 200)])
d = overglow(im, [(50, 70, 20, 60)])
candle(d, 28, 86, h=10)
save(im, 'HareMortarLit/HareMortarLitA')
im, d = base('HareMortar/HareMortarB', [(92, 56, 12, 200)])
d = overglow(im, [(70, 68, 20, 60)])
candle(d, 92, 64, h=10)
save(im, 'HareMortarLit/HareMortarLitB')
im, d = base('HareMortar/HareMortarC', [(96, 62, 12, 200)])
d = overglow(im, [(70, 70, 20, 60)])
candle(d, 96, 70, h=10)
save(im, 'HareMortarLit/HareMortarLitC')
print('ok')
