# Round 241 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SieveCradleLit.png     the amber trench's sieve cradle, a lantern stood on its frame, the amber on the mesh glowing.
#   PlasterJacketsLit.png  the fossil bed's plaster jackets, a candle stuck on the middle one.
#   HaulingSledgeLit.png   the fallen stars' sledge, a lantern hung on its pole, the star-iron glinting gold.
#   python art_nighttwins241.py "<staged Textures>/OpenSeas/Cesspit/Features"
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






# the sieve cradle: a lantern on the frame's corner, the amber lumps on the mesh lit through
im, d = base('SieveCradle', [(27, 42, 12, 200), (60, 64, 34, 80)])
for (x, y) in ((32, 64), (40, 63), (48, 64), (88, 63), (98, 64)):
    d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(255, 226, 120, 255))
lantern(d, 20, 42, w=11, h=14, hook=0)
save(im, 'SieveCradleLit')

# the plaster jackets: a candle stuck on the middle one, its wax run down the plaster
im, d = base('PlasterJackets', [(66, 54, 14, 200), (66, 80, 32, 80)])
d.polygon(sc([(64, 66), (68, 66), (69, 72), (67, 75), (65, 71)]), fill=(250, 244, 222, 255))
candle(d, 66, 67, h=8)
save(im, 'PlasterJacketsLit')

# the hauling sledge: a lantern hung on the pole, the star-iron's split faces shining gold
im, d = base('HaulingSledge', [(28, 70, 12, 200), (72, 64, 34, 80)])
lantern(d, 22, 72, w=11, h=14, hook=6)
for (x, y) in ((54, 80), (86, 80), (100, 60), (114, 78), (62, 60)):
    d.ellipse(sc([(x - 1.3, y - 1.3), (x + 1.3, y + 1.3)]), fill=(255, 232, 140, 255))
save(im, 'HaulingSledgeLit')
print('ok')
