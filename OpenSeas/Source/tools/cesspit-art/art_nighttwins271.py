# Round 271 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SmokeRackLit/SmokeRackLit{A,B,C}.png            the lava cooks' smoking racks, a lantern hung on the rack, the crack glowing.
#   FallenWindlassLit/FallenWindlassLit{A,B,C}.png  the fallen windlasses, a lantern let down on a rope from the well above.
#   DiveStoneLit/DiveStoneLit{A,B,C}.png            the divers' stones, a diving lamp left burning on top.
#   python art_nighttwins271.py "<staged Textures>/OpenSeas/Cesspit/Features"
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








for sub in ('SmokeRackLit', 'FallenWindlassLit', 'DiveStoneLit'):
    os.makedirs(os.path.join(D, sub), exist_ok=True)


def overglow(im, glows, blur=6):
    over = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(over)
    for (x, y, r, a) in glows:
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 196, 110, a))
    im.alpha_composite(over.filter(ImageFilter.GaussianBlur(blur * S)))
    return ImageDraw.Draw(im)


ROPE = (208, 184, 128, 255)

# the smoking racks: a cook's lantern hung on the rack to see the fish by, the crack glowing brighter in the dark
im, d = base('SmokeRack/SmokeRackA', [(30, 52, 10, 200), (64, 92, 18, 80)])
lantern(d, 30, 50, w=10, h=14, hook=10)
save(im, 'SmokeRackLit/SmokeRackLitA')
im, d = base('SmokeRack/SmokeRackB', [(100, 52, 12, 200), (60, 84, 18, 80)])
lantern(d, 100, 54, w=10, h=14, hook=0)
save(im, 'SmokeRackLit/SmokeRackLitB')
im, d = base('SmokeRack/SmokeRackC', [(40, 60, 12, 200), (58, 94, 16, 80)])
d.line(sc([(46, 40), (40, 50)]), fill=OL, width=int(1.4 * S))
lantern(d, 40, 58, w=10, h=14, hook=0)
save(im, 'SmokeRackLit/SmokeRackLitC')

# the fallen windlasses: a lantern let down on a rope from the well above at night, come to rest beside the drum
def let_down(d, x, y):
    d.line(sc([(x, y - 9), (x - 2, y - 30), (x + 1, y - 50)]), fill=OL, width=int(3.4 * S), joint='curve')
    d.line(sc([(x, y - 9), (x - 2, y - 30), (x + 1, y - 50)]), fill=ROPE, width=int(1.8 * S), joint='curve')
    lantern(d, x, y, w=12, h=16, hook=0)
im, d = base('FallenWindlass/FallenWindlassA', [(100, 96, 13, 200)])
d = overglow(im, [(60, 84, 24, 50)])
let_down(d, 100, 98)
save(im, 'FallenWindlassLit/FallenWindlassLitA')
im, d = base("FallenWindlass/FallenWindlassB", [(30, 54, 13, 200)])
d = overglow(im, [(50, 74, 24, 50)])
let_down(d, 30, 58)
save(im, 'FallenWindlassLit/FallenWindlassLitB')
im, d = base('FallenWindlass/FallenWindlassC', [(96, 56, 13, 200)])
d = overglow(im, [(60, 74, 24, 50)])
let_down(d, 96, 60)
save(im, 'FallenWindlassLit/FallenWindlassLitC')

# the divers' stones: a diving lamp left burning on the stone, to find the place again when they come back down
im, d = base('DiveStone/DiveStoneA', [(36, 52, 12, 200)])
d = overglow(im, [(60, 80, 22, 50)])
oil_lamp(d, 36, 62)
save(im, 'DiveStoneLit/DiveStoneLitA')
im, d = base('DiveStone/DiveStoneB', [(44, 44, 12, 200)])
d = overglow(im, [(60, 76, 22, 50)])
oil_lamp(d, 44, 60)
save(im, 'DiveStoneLit/DiveStoneLitB')
im, d = base('DiveStone/DiveStoneC', [(28, 44, 12, 200)])
d = overglow(im, [(44, 72, 22, 50)])
oil_lamp(d, 28, 56)
save(im, 'DiveStoneLit/DiveStoneLitC')
print('ok')
