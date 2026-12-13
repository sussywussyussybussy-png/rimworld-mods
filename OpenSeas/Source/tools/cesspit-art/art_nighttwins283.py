# Round 283 of the perfect cesspit: night twins drawn over their day art. 128x128, Graphic_Single like their day pieces.
#   TallyStoneLit.png    the aurora watchers' tally stone, an oil lamp at its foot to read and score the notches by.
#   BathingStepsLit.png  the bathers' steps down into the sulphur spring, a lantern stood on the top step.
#   HydrateMoundLit.png  the brine lake's burning ice, a piece of the mound set alight and burning on.
#   python art_nighttwins283.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def flame(d, x, y, h, w):
    d.polygon(sc([(x, y - h), (x + w, y - h * 0.35), (x + w * 0.6, y), (x - w * 0.6, y), (x - w, y - h * 0.35)]), fill=FLAME, outline=OL, width=S)
    d.polygon(sc([(x, y - h * 0.6), (x + w * 0.45, y - h * 0.2), (x, y), (x - w * 0.45, y - h * 0.2)]), fill=FLAME2)


# the tally stone: an oil lamp set at its foot, to read the notches by and score the night's
im, d = base('TallyStone', [(98, 96, 11, 200)])
d = overglow(im, [(70, 80, 26, 45)])
oil_lamp(d, 98, 112)
save(im, 'TallyStoneLit')

# the bathing steps: a storm lantern stood on the top step for the night bathers
im, d = base('BathingSteps', [(64, 30, 12, 200)])
d = overglow(im, [(64, 70, 28, 40)])
lantern(d, 64, 33, w=10, h=14, hook=0)
save(im, 'BathingStepsLit')

# the burning ice: someone put a flame to the mound, and a piece of it burns on, a low ragged fire on the white
im, d = base('HydrateMound', [(66, 58, 14, 200)])
d = overglow(im, [(64, 68, 28, 50)])
flame(d, 58, 70, 16, 6)
flame(d, 70, 68, 22, 7)
flame(d, 80, 72, 12, 5)
save(im, 'HydrateMoundLit')
print('ok')
