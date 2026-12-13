# Round 359 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SoundingPlateLit/SoundingPlateLit{A,B,C}.png      a listener's oil lamp set on the sand by the plate, the brass alight.
#   ClootieThornLit/ClootieThornLit{A,B,C}.png        jam-jar lights hung in the clootie thorn among the rags.
#   ThistledownDriftLit/ThistledownDriftLit{A,B,C}.png fireflies come down into the thistledown, green-gold.
#   python art_nighttwins359.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (30, 24, 24, 255)
FLAME, FLAME2 = (255, 200, 90, 255), (255, 246, 210, 255)
BRASS, BRASS2 = (214, 170, 80, 255), (160, 120, 50, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def base(name, glows, col=(255, 196, 110)):
    day = Image.open(os.path.join(D, name + '.png')).convert('RGBA').resize((128 * S, 128 * S), Image.LANCZOS)
    im = Image.new('RGBA', day.size, (0, 0, 0, 0))
    glow = Image.new('RGBA', day.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(glow)
    for (x, y, r, a) in glows:
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col + (a,))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(9 * S)))
    im.alpha_composite(day)
    return im, ImageDraw.Draw(im)


def overglow(im, glows, blur=6, col=(255, 196, 110)):
    over = Image.new('RGBA', im.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(over)
    for (x, y, r, a) in glows:
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col + (a,))
    im.alpha_composite(over.filter(ImageFilter.GaussianBlur(blur * S)))
    return ImageDraw.Draw(im)


def save(im, name):
    out = np.array(im.resize((128, 128), Image.LANCZOS)).astype(float)
    yy, xx = np.mgrid[0:128, 0:128]
    edge = np.minimum(np.minimum(xx, 127 - xx), np.minimum(yy, 127 - yy))
    out[:, :, 3] *= np.clip(edge / 6.0, 0, 1)
    Image.fromarray(out.astype('uint8'), 'RGBA').save(os.path.join(D, name + '.png'))


def oil_lamp(d, x, y):
    d.ellipse(sc([(x - 7, y - 6), (x + 7, y)]), fill=BRASS, outline=OL, width=int(1.6 * S))
    d.rectangle(sc([(x - 2.4, y - 9), (x + 2.4, y - 5)]), fill=BRASS2, outline=OL, width=S)
    d.rectangle(sc([(x - 3.6, y - 22), (x + 3.6, y - 9)]), fill=(255, 244, 214, 255), outline=OL, width=int(1.4 * S))
    d.polygon(sc([(x, y - 19), (x + 2, y - 14), (x, y - 11), (x - 2, y - 14)]), fill=FLAME)
    d.ellipse(sc([(x - 0.9, y - 15.4), (x + 0.9, y - 12.6)]), fill=FLAME2)


def jar(d, x, y):
    # a jam jar on a string, a candle end burning in it
    d.line(sc([(x, y - 9), (x, y - 4)]), fill=(220, 210, 190, 255), width=S)
    d.rectangle(sc([(x - 3.2, y - 4), (x + 3.2, y + 4)]), fill=(255, 226, 150, 235), outline=OL, width=S)
    d.line(sc([(x - 3.6, y - 4), (x + 3.6, y - 4)]), fill=OL, width=int(1.6 * S))
    d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 2.4)]), fill=FLAME2)


for k in ('SoundingPlateLit', 'ClootieThornLit', 'ThistledownDriftLit'): os.makedirs(os.path.join(D, k), exist_ok=True)

# the listener's lamp by the plate, the brass and the sand figure lit gold
for n, (x, y) in (('A', (104, 112)), ('B', (104, 110)), ('C', (24, 30))):
    im, d = base('SoundingPlate/SoundingPlate' + n, [(x, y - 12, 18, 220), (64, 62, 30, 90)])
    d = overglow(im, [(x, y - 14, 12, 70)], 4)
    oil_lamp(d, x, y)
    save(im, 'SoundingPlateLit/SoundingPlateLit' + n)

# jars hung in the thorn
for n, seed, cnt in (('A', 11, 4), ('B', 12, 2), ('C', 13, 5)):
    rnd = random.Random(seed)
    pts = []
    for i in range(cnt):
        a = i / cnt * 2 * math.pi + rnd.uniform(-0.4, 0.4)
        r = rnd.uniform(12, 22)
        pts.append((60 + math.cos(a) * r, 62 + math.sin(a) * r))
    im, d = base('ClootieThorn/ClootieThorn' + n, [(x, y, 13, 170) for (x, y) in pts])
    d = overglow(im, [(x, y, 5, 90) for (x, y) in pts], 3)
    for (x, y) in pts: jar(d, x, y)
    save(im, 'ClootieThornLit/ClootieThornLit' + n)

# fireflies settled in the down, green-gold
FF = (214, 246, 120)
for n, seed, cnt in (('A', 21, 16), ('B', 22, 9), ('C', 23, 13)):
    rnd = random.Random(seed)
    pts = [(64 + rnd.gauss(0, 18), 64 + rnd.gauss(0, 7)) for i in range(cnt)]
    pts += [(64 + rnd.uniform(-40, 40), 64 + rnd.uniform(-34, 34)) for i in range(cnt // 3)]      # a few up off it, flying
    im, d = base('ThistledownDrift/ThistledownDrift' + n, [(64, 64, 34, 70)], FF)
    d = overglow(im, [(x, y, 4.5, 150) for (x, y) in pts], 2.5, FF)
    for (x, y) in pts:
        d.ellipse(sc([(x - 1.3, y - 1.3), (x + 1.3, y + 1.3)]), fill=(240, 255, 190, 255))
        d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(255, 255, 255, 255))
    save(im, 'ThistledownDriftLit/ThistledownDriftLit' + n)
print('ok')
