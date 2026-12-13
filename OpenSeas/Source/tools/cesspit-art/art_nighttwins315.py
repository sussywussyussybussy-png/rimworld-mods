# Round 315 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   TarBlistersLit/TarBlistersLit{A,B,C}.png  the tar blisters, one of them burning: the gas lit off a skimmer's ladle.
#   BaleenLit/BaleenLit{A,B,C}.png            the baleen, a whalebone picker's lantern set down by it.
#   MannaLichenLit/MannaLichenLit{A,B,C}.png  the manna lichen, a gleaner's lantern set down by the windrow.
#   python art_nighttwins315.py "<staged Textures>/OpenSeas/Cesspit/Features"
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



GASBLUE = (110, 150, 255, 255)


def gasflame(d, x, y, h):
    # the gas burning where it comes out of the pitch: blue at the root, yellow above, a tall soft tongue
    pts = [(x + 1, y - h), (x + 5.4, y - h * 0.45), (x + 4.4, y - 2), (x, y), (x - 4.4, y - 2), (x - 5.4, y - h * 0.5), (x - 1.6, y - h * 0.8)]
    d.polygon(sc(pts), fill=FLAME, outline=OL, width=S)
    d.polygon(sc([(x, y - h * 0.7), (x + 2, y - h * 0.4), (x + 1.6, y - 2.4), (x - 1.6, y - 2.4), (x - 2, y - h * 0.4)]), fill=FLAME2)
    d.ellipse(sc([(x - 3, y - 4.4), (x + 3, y + 0.4)]), fill=GASBLUE)


for k in ('TarBlistersLit', 'BaleenLit', 'MannaLichenLit'): os.makedirs(os.path.join(D, k), exist_ok=True)

# the tar blisters: a skimmer lancing a dome holds a light to the gas to burn it off, and sometimes it keeps burning
for n, (x, y, h) in (('A', (92, 82, 24)), ('B', (64, 66, 28)), ('C', (61, 68, 24))):
    im, d = base('TarBlisters/TarBlisters' + n, [(x, y - h * 0.5, 9, 210)])
    d = overglow(im, [(64, 64, 28, 44)])
    gasflame(d, x, y, h)
    save(im, 'TarBlistersLit/TarBlistersLit' + n)

# the baleen: the pickers come out across the silt by lantern for the plates the currents bring in at night
for n, (x, y) in (('A', (98, 106)), ('B', (70, 84)), ('C', (100, 34))):
    im, d = base('Baleen/Baleen' + n, [(x, y - 4, 9, 200)])
    d = overglow(im, [(64, 64, 28, 40)])
    lantern(d, x, y, w=10, h=14, hook=0)
    save(im, 'BaleenLit/BaleenLit' + n)

# the manna lichen: in a hungry year the gleaners go out after it by lantern, before the wind takes it on again
for n, (x, y) in (('A', (32, 44)), ('B', (64, 104)), ('C', (96, 98))):
    im, d = base('MannaLichen/MannaLichen' + n, [(x, y - 4, 9, 200)])
    d = overglow(im, [(64, 64, 28, 40)])
    lantern(d, x, y, w=10, h=14, hook=0)
    save(im, 'MannaLichenLit/MannaLichenLit' + n)
print('ok')
