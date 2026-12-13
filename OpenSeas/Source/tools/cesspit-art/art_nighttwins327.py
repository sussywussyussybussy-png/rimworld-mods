# Round 327 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SquidEggMopsLit/SquidEggMopsLit{A,B,C}.png  the squid egg mops at night, the young in the capsules lit up blue-green.
#   TearSaltLit/TearSaltLit{A,B,C}.png          the tear salt, a mourner's candle stood in the crease beside it.
#   PillowLavaLit/PillowLavaLit{A,B,C}.png      the pillow lava, a stone-cutter's lantern set down on the heap.
#   python art_nighttwins327.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


import random

for k in ('SquidEggMopsLit', 'TearSaltLit', 'PillowLavaLit'): os.makedirs(os.path.join(D, k), exist_ok=True)

# the mops: no lamp; the young in the capsules give their own cold light, the capsules glowing from inside
for n in 'ABC':
    day = Image.open(os.path.join(D, 'SquidEggMops/SquidEggMops' + n + '.png')).convert('RGBA').resize((128 * S, 128 * S), Image.LANCZOS)
    a = day.split()[3]
    glow = Image.new('RGBA', day.size, (90, 210, 230, 0))
    glow.putalpha(a.point(lambda v: 150 if v > 200 else 0).filter(ImageFilter.GaussianBlur(7 * S)))
    im = Image.new('RGBA', day.size, (0, 0, 0, 0))
    im.alpha_composite(glow)
    tint = Image.new('RGBA', day.size, (150, 236, 246, 0))
    tint.putalpha(a.point(lambda v: 110 if v > 200 else 0))
    lit = day.copy(); lit.alpha_composite(tint)
    lit.putalpha(a)
    im.alpha_composite(lit)
    d = ImageDraw.Draw(im)
    rnd = random.Random(ord(n))
    px = day.load()
    dots = 0
    for t in range(4000):
        if dots >= 22: break
        x, y = rnd.randrange(8 * S, 120 * S), rnd.randrange(8 * S, 120 * S)
        if px[x, y][3] < 230: continue
        r = rnd.uniform(0.9, 1.6) * S
        d.ellipse([(x - r * 2, y - r * 2), (x + r * 2, y + r * 2)], fill=(120, 240, 255, 90))
        d.ellipse([(x - r, y - r), (x + r, y + r)], fill=(220, 255, 255, 255))
        dots += 1
    # fade the glow out toward the border so nothing reaches the edge of the cell
    fade = Image.new('L', im.size, 0)
    ImageDraw.Draw(fade).rectangle([(10 * S, 10 * S), (118 * S, 118 * S)], fill=255)
    fade = fade.filter(ImageFilter.GaussianBlur(4 * S))
    from PIL import ImageChops
    im.putalpha(ImageChops.multiply(im.split()[3], fade))
    save(im, 'SquidEggMopsLit/SquidEggMopsLit' + n)

# the tear salt: a mourner's candle stood in the crease, on a scrap of slate
for n, (x, y) in (('A', (64, 48)), ('B', (98, 54)), ('C', (30, 52))):
    im, d = base('TearSalt/TearSalt' + n, [(x, y - 8, 9, 200)])
    d = overglow(im, [(64, 70, 26, 34)])
    d.ellipse(sc([(x - 5, y - 1.6), (x + 5, y + 1.6)]), fill=(120, 116, 112, 255), outline=OL, width=S)
    candle(d, x, y, h=9)
    save(im, 'TearSaltLit/TearSaltLit' + n)

# the pillow lava: a stone-cutter's lantern set down by the heap
for n, (x, y) in (('A', (28, 46)), ('B', (98, 44)), ('C', (64, 44))):
    im, d = base('PillowLava/PillowLava' + n, [(x, y - 4, 9, 200)])
    d = overglow(im, [(64, 76, 28, 36)])
    lantern(d, x, y, w=10, h=14, hook=0)
    save(im, 'PillowLavaLit/PillowLavaLit' + n)
print('ok')
