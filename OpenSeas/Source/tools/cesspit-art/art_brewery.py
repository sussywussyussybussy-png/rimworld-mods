# The drowned brewery (round 22 of the perfect cesspit): the copper with its fire lit at night (drawn over the old
# Copper.png), the beer engine on the brewery tap's bar, and sacks of malt for the maltings.
#   python art_brewery.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *
import sys, os
from PIL import Image, ImageDraw, ImageFilter

OUT = sys.argv[1]
WOOD = (130, 84, 46, 255); WOODD = (90, 56, 30, 255); BRASS = (214, 176, 90, 255); SACK = (204, 184, 140, 255)

def copper_lit():
    base = Image.open(os.path.join(OUT, 'Copper.png')).convert('RGBA')
    glow = Image.new('RGBA', base.size, (0, 0, 0, 0)); d = ImageDraw.Draw(glow)
    d.ellipse((10, 70, 118, 132), fill=(255, 140, 40, 150))
    glow = glow.filter(ImageFilter.GaussianBlur(10))
    out = Image.alpha_composite(glow, base)
    d = ImageDraw.Draw(out)
    for x, h in ((40, 18), (54, 26), (66, 22), (80, 28), (92, 16)):          # the flames under it
        d.polygon([(x - 6, 124), (x, 124 - h), (x + 6, 124)], fill=(255, 170, 50, 255), outline=(200, 80, 20, 255))
        d.polygon([(x - 3, 124), (x, 124 - h // 2), (x + 3, 124)], fill=(255, 240, 160, 255))
    out.save(os.path.join(OUT, 'CopperLit.png'))

def beer_engine():
    c = C()
    c.r(2, 58, 126, 124, WOODD, rad=3); c.r(2, 52, 126, 64, WOOD, w=2)     # the bar
    for i, x in enumerate((22, 54, 86)):
        c.r(x - 4, 30, x + 4, 54, BRASS, w=2)                               # the pump's body
        c.l([(x, 30), (x + 6, 4)], (60, 40, 30, 255), 6)                    # the handle
        c.e(x + 1, 0, x + 11, 10, (240, 230, 210, 255), w=1)
        c.r(x - 8, 38, x + 8, 48, [(200, 60, 50, 255), (60, 110, 60, 255), (60, 70, 140, 255)][i], w=1)   # the clip
    c.r(104, 28, 120, 52, (230, 170, 60, 210), ol=(250, 250, 240, 255), w=2)   # a pint drawn
    c.r(104, 26, 120, 32, (250, 246, 230, 255), ol=None, w=0)
    c.save('BeerEngine')

def malt():
    c = C()
    for (x, y) in ((6, 50), (44, 46), (82, 52), (24, 12), (62, 10)):
        c.r(x, y, x + 40, y + 60, SACK, rad=10)
        c.l([(x + 6, y + 10), (x + 34, y + 10)], (150, 120, 80, 255), 3)
        c.r(x + 10, y + 24, x + 30, y + 40, (240, 230, 200, 255), w=1)
        c.l([(x + 14, y + 30), (x + 26, y + 30)], (120, 60, 40, 255), 2)
    for k in range(8): c.e(40 + k * 7, 112, 44 + k * 7, 116, (210, 170, 90, 255), ol=None, w=0)   # spilt grain
    c.save('MaltSacks')

copper_lit(); beer_engine(); malt()
print('ok')
