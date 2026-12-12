# Round 207 of the perfect cesspit: night twins for four natural layers that had no night change, drawn over their day
# art (run art_amber.py, art_tar.py, art_sulphur.py and art_kraken.py first). 128x128.
#   AmberBasketLit.png    the pickers' lantern hung on the pick, the amber lit through like honey.
#   PitchBarrelsLit.png   a skimmer's lantern stood on the lid of the far barrel.
#   SulphurBasketsLit.png a miner's lamp hung from the middle of the carrying pole.
#   InkPotsLit.png        a candle stub stood on the last pot of ink.
#   python art_nighttwins207.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




# the amber: a lantern hung on the pick's head, the lumps lit through
im, d = base('AmberBasket', [(60, 48, 30, 150), (104, 54, 16, 190)])
lantern(d, 110, 54, 11, 15, 6)
save(im, 'AmberBasketLit')

# the pitch: a lantern stood on the lid of the far barrel
im, d = base('PitchBarrels', [(86, 40, 22, 200)])
lantern(d, 88, 39, 11, 15, 0)
save(im, 'PitchBarrelsLit')

# the sulphur: a miner's lamp hung from the middle of the pole, between the baskets
im, d = base('SulphurBaskets', [(64, 52, 26, 190)])
lantern(d, 64, 50, 10, 14, 7)
save(im, 'SulphurBasketsLit')

# the ink: a candle stub stood on the last pot
im, d = base('InkPots', [(98, 64, 20, 190)])
candle(d, 104, 70, 7)
save(im, 'InkPotsLit')
print('ok')
