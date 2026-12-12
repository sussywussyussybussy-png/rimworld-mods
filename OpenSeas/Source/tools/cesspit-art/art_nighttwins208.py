# Round 208 of the perfect cesspit: night twins for the brine lake's crocks, the glass forest's rack and the oar that
# dips through the underside's floor, drawn over their day art (run art_brinelake.py, art_glass.py and art_batchH.py
# first). 128x128.
#   PickleCrocksLit.png a lantern stood on the jetty boards beside the crocks.
#   PaneRackLit.png     a lantern hung from the middle of the rack's beam, the panes catching it.
#   DippedOarLit.png    the light of a lantern in the boat above, coming down round the oar and lying in its rings.
#   python art_nighttwins208.py "<staged Textures>/OpenSeas/Cesspit/Features"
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





# the crocks: a lantern stood on the boards to the right of the front crock
im, d = base('PickleCrocks', [(96, 94, 22, 200)])
lantern(d, 100, 100, 11, 15, 0)
save(im, 'PickleCrocksLit')

# the rack: a lantern hung from the middle of the beam, a gleam down each pane near it
im, d = base('PaneRack', [(64, 56, 30, 180)])
for x in (54, 76):
    d.line(sc([(x, 50), (x - 2, 74)]), fill=(255, 246, 214, 255), width=int(1.6 * S))
lantern(d, 64, 50, 10, 14, 7)
save(im, 'PaneRackLit')

# the oar: the boat's lantern light coming down round it, warm in the rings, and the lantern itself shining in them
im, d = base('DippedOar', [(64, 100, 30, 170)])
d.arc(sc([(27, 92), (101, 118)]), 200, 330, fill=(255, 214, 140, 255), width=int(1.6 * S))
d.ellipse(sc([(80, 96), (92, 102)]), fill=(255, 200, 90, 255), outline=OL, width=S)
d.ellipse(sc([(83, 97.5), (89, 100.5)]), fill=(255, 246, 210, 255))
save(im, 'DippedOarLit')
print('ok')
