# Round 237 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SaltRakingsLit.png  a lantern stood on the shoulder of the brine lake's salt heap.
#   TrailingNetLit.png  the upside-down sea's trailing net at night, comb jellies caught in the mesh shining blue-green.
#   LeechJarLit.png     a stub of candle stood on the muslin over the leech jar's mouth.
#   python art_nighttwins237.py "<staged Textures>/OpenSeas/Cesspit/Features"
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





# the salt heap: a lantern on its shoulder, the raked salt glittering
im, d = base('SaltRakings', [(40, 66, 16, 190), (64, 84, 26, 70)])
lantern(d, 38, 72, w=11, h=14, hook=0)
for (x, y) in ((56, 80), (70, 92), (48, 96), (84, 84), (62, 104)):
    d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=(255, 250, 230, 255))
save(im, 'SaltRakingsLit')

# the trailing net: comb jellies caught in the mesh, shining
day = Image.open(os.path.join(D, 'TrailingNet.png')).convert('RGBA').resize((128 * S, 128 * S), Image.LANCZOS)
im = Image.new('RGBA', day.size, (0, 0, 0, 0))
glow = Image.new('RGBA', day.size, (0, 0, 0, 0))
g = ImageDraw.Draw(glow)
jellies = ((50, 52, 7), (74, 60, 6), (60, 78, 6), (82, 44, 5))
for (x, y, r) in jellies:
    g.ellipse(sc([(x - r * 2.2, y - r * 2.2), (x + r * 2.2, y + r * 2.2)]), fill=(110, 230, 240, 150))
im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(5 * S)))
im.alpha_composite(day)
d = ImageDraw.Draw(im)
for (x, y, r) in jellies:
    d.ellipse(sc([(x - r, y - r * 1.3), (x + r, y + r * 1.3)]), fill=(170, 246, 250, 220), outline=(40, 90, 110, 255), width=int(1.2 * S))
    for k in (-0.5, 0, 0.5):
        d.line(sc([(x + k * r, y - r * 1.2), (x + k * r, y + r * 1.2)]), fill=(240, 120, 220, 255), width=int(0.9 * S))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.9), (x - r * 0.1, y - r * 0.4)]), fill=(250, 255, 255, 255))
save(im, 'TrailingNetLit')

# the leech jar: a candle stub on the muslin
im, d = base('LeechJar', [(64, 18, 12, 200), (64, 70, 30, 70)])
candle(d, 64, 28, h=6)
save(im, 'LeechJarLit')
print('ok')
