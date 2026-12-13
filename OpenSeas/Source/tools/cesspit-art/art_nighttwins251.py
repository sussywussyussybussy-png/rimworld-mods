# Round 251 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SnaggedAnchorLit.png  the kelp forest's snagged anchor, a lantern hung off the end of its stock.
#   WrackHeapLit.png      the kelp forest's wrack heap, a gatherer's lantern stood on top of it.
#   KrakenHoardLit.png    the kraken's hoard, a candle left burning in the middle of the arc.
#   python art_nighttwins251.py "<staged Textures>/OpenSeas/Cesspit/Features"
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








# the snagged anchor: somebody has hung a lantern off the end of its stock, to find it again
im, d = base('SnaggedAnchor', [(28, 50, 16, 210), (50, 70, 28, 70)])
lantern(d, 28, 52, w=11, h=15, hook=9)
save(im, 'SnaggedAnchorLit')

# the wrack heap: a gatherer's lantern stood on top of it, the floats shining round it
im, d = base('WrackHeap', [(96, 62, 16, 210), (70, 74, 30, 70)])
lantern(d, 96, 62, w=11, h=15, hook=0)
for (x, y) in ((82, 70), (104, 76), (74, 80)):
    d.ellipse(sc([(x - 1, y - 1.4), (x + 1, y + 0.4)]), fill=(255, 246, 214, 255))
save(im, 'WrackHeapLit')

# the kraken's hoard: a candle left burning in the middle of the arc, everything shining in it
im, d = base('KrakenHoard', [(64, 70, 14, 210), (64, 70, 32, 80)])
candle(d, 64, 76, h=8)
for (x, y) in ((31, 52), (63, 48), (49, 59), (85, 55), (72, 78)):
    d.ellipse(sc([(x - 1.1, y - 1.6), (x + 1.1, y + 0.4)]), fill=(255, 250, 226, 255))
save(im, 'KrakenHoardLit')
print('ok')
