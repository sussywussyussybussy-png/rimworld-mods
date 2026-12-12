# Round 205 of the perfect cesspit: night twins for three more pieces of the deep natural layers, drawn over their day
# art (run the day scripts first: art_unbottom.py, art_prism.py, art_pearl.py). 128x128.
#   SoundingReelLit.png  a lantern hung on the reel's crank, the line lit going down over the lip.
#   LensGrinderLit.png   a lantern stood by the grinder, the wheel and the lenses catching it.
#   ShuckingBenchLit.png a lantern stood on the shucking bench: they open the oysters by night too.
#   python art_nighttwins205.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


im, d = base('SoundingReel', [(98, 70, 30, 190), (60, 60, 26, 80)])
lantern(d, 100, 74, 11, 15, 6)
save(im, 'SoundingReelLit')

im, d = base('LensGrinder', [(30, 96, 20, 190), (62, 48, 26, 90)])
lantern(d, 30, 100, 12, 16, 0)
save(im, 'LensGrinderLit')

im, d = base('ShuckingBench', [(48, 46, 24, 200), (30, 60, 20, 90)])
lantern(d, 48, 50, 10, 14, 0)
save(im, 'ShuckingBenchLit')
print('ok')
