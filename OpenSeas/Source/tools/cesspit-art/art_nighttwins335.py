# Round 335 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   TravertineLit/TravertineLit{A,B,C}.png      the travertine terraces, the bathers' candles stood on their lips.
#   WarningStakeLit/WarningStakeLit{A,B,C}.png  the warning stakes at dusk, their pitch rags lit (the leaning one's on its cairn).
#   KnitboneLit/KnitboneLit{A,B,C}.png          the knitbone, a gatherer's lantern set down by the clump.
#   python art_nighttwins335.py "<staged Textures>/OpenSeas/Cesspit/Features"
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



def wick_flame(d, x, y, h=13):
    d.line(sc([(x, y), (x, y - 3)]), fill=OL, width=int(1.6 * S))
    d.polygon(sc([(x, y - h - 2), (x + 4.2, y - 5.5), (x, y - 1.2), (x - 4.2, y - 5.5)]), fill=FLAME, outline=OL, width=S)
    d.polygon(sc([(x, y - h + 2), (x + 1.8, y - 5), (x, y - 2.6), (x - 1.8, y - 5)]), fill=FLAME2)


def tealight(d, x, y):
    # a stub of candle stood on the lip of a terrace
    d.rectangle(sc([(x - 2.6, y - 5), (x + 2.6, y)]), fill=WAX, outline=OL, width=S)
    d.polygon(sc([(x, y - 12), (x + 2.6, y - 7), (x, y - 4.6), (x - 2.6, y - 7)]), fill=FLAME, outline=OL, width=S)
    d.polygon(sc([(x, y - 9.6), (x + 1.1, y - 7), (x, y - 5.4), (x - 1.1, y - 7)]), fill=FLAME2)


def rag_fire(d, x, y, w=16, h=12):
    # the pitch rag burning: a ragged crown of flame standing up off it
    tongues = 5
    pts = [(x - w / 2, y)]
    for k in range(tongues):
        t0 = (k + 0.5) / tongues
        hh = h * (0.7 + 0.3 * ((k * 37) % 5) / 4) * (1.0 - abs(t0 - 0.5) * 0.8)
        pts.append((x - w / 2 + w * t0, y - hh))
        pts.append((x - w / 2 + w * (k + 1) / tongues, y - hh * 0.4))
    pts[-1] = (x + w / 2, y)
    d.polygon(sc(pts), fill=FLAME, outline=OL, width=S)
    inner = [(px * 0.6 + x * 0.4, y - (y - py) * 0.55) for (px, py) in pts]
    d.polygon(sc(inner), fill=FLAME2)
    d.line(sc([(x - w / 2 + 2, y), (x + w / 2 - 2, y)]), fill=(255, 150, 60, 255), width=int(1.6 * S))


for k in ('TravertineLit', 'WarningStakeLit', 'KnitboneLit'): os.makedirs(os.path.join(D, k), exist_ok=True)

# the bathers' candles on the terrace lips
for n, spots in (('A', ((32, 72), (98, 54), (64, 98))), ('B', ((32, 64), (98, 48), (60, 100))), ('C', ((30, 62), (98, 54), (54, 100)))):
    im, d = base('Travertine/Travertine' + n, [(x, y - 6, 7, 170) for (x, y) in spots])
    d = overglow(im, [(64, 70, 30, 34)])
    for (x, y) in spots: tealight(d, x, y)
    save(im, 'TravertineLit/TravertineLit' + n)

# the warning stakes at dusk: the pitch rags lit, so the safe ways show as two lines of fire
for n, (x, y, w, gy) in (('A', (72, 42, 24, 30)), ('B', (59, 40, 18, 30))):
    im, d = base('WarningStake/WarningStake' + n, [(x, gy, 9, 210)])
    d = overglow(im, [(x, 60, 26, 30)])
    rag_fire(d, x, y, w, 24)
    save(im, 'WarningStakeLit/WarningStakeLit' + n)
# the leaning one: its rag has dropped, and burns on the cairn
im, d = base('WarningStake/WarningStakeC', [(60, 88, 10, 220)])
d = overglow(im, [(64, 80, 26, 30)])
rag_fire(d, 60, 98, 18, 18)
save(im, 'WarningStakeLit/WarningStakeLitC')

# the knitbone, a gatherer's lantern set down by it: the leaves are cut at night with the dew on them
for n, (x, y) in (('A', (94, 90)), ('B', (96, 88)), ('C', (36, 82))):
    im, d = base('Knitbone/Knitbone' + n, [(x, y - 4, 9, 200)])
    d = overglow(im, [(64, 76, 28, 36)])
    lantern(d, x, y, w=10, h=14, hook=0)
    save(im, 'KnitboneLit/KnitboneLit' + n)
print('ok')
