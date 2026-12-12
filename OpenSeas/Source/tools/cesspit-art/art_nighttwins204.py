# Round 204 of the perfect cesspit: night twins for four pieces of the deep natural layers, drawn over their day art
# (run the day scripts first: art_fossil.py, art_hollow.py, art_maw.py, art_mirror.py). 128x128.
#   ChiselRackLit.png     a lantern lit and hung on the diggers' rack: they worked on by lamplight.
#   PlantedPennantLit.png a little lamp hung on the pennant's pole, for the walkers to find their way back to.
#   ToothTackleLit.png    a lantern hung on a leg of the tripod, the fang in its chain catching the light.
#   KneelingMatLit.png    the shuttered lantern by the mat opened and lit.
#   python art_nighttwins204.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (30, 24, 24, 255)
IRON = (70, 72, 80, 255)
FLAME, FLAME2 = (255, 200, 90, 255), (255, 246, 210, 255)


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


def lantern(d, x, y, w=12, h=16, hook=6):
    if hook: d.line(sc([(x, y - h / 2 - hook), (x, y - h / 2)]), fill=OL, width=int(1.4 * S))
    d.rectangle(sc([(x - w / 2, y - h / 2), (x + w / 2, y + h / 2)]), fill=IRON, outline=OL, width=2 * S)
    d.rectangle(sc([(x - w / 2 + 2.6, y - h / 2 + 3), (x + w / 2 - 2.6, y + h / 2 - 3)]), fill=FLAME)
    d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 3)]), fill=FLAME2)
    d.line(sc([(x - w / 2 - 1, y - h / 2), (x + w / 2 + 1, y - h / 2)]), fill=OL, width=int(2.4 * S))


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


im, d = base('ChiselRack', [(100, 62, 40, 190)])
lantern(d, 100, 58, 12, 16, 16)
save(im, 'ChiselRackLit')

im, d = base('PlantedPennant', [(48, 40, 34, 190), (60, 108, 30, 90)])
d.line(sc([(60, 26), (50, 26)]), fill=OL, width=int(2 * S))
lantern(d, 48, 40, 10, 14, 6)
save(im, 'PlantedPennantLit')

im, d = base('ToothTackle', [(36, 72, 34, 190), (64, 92, 20, 90)])
lantern(d, 36, 74, 11, 15, 6)
save(im, 'ToothTackleLit')

im, d = base('KneelingMat', [(100, 30, 16, 200), (80, 60, 26, 110)])
lantern(d, 105, 24, 14, 18, 0)
save(im, 'KneelingMatLit')
print('ok')
