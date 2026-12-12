# The drowned bakery (round 24 of the perfect cesspit): the kneading trough with the night's dough risen over its lip
# (drawn over the old KneadingTrough.png), and a cake stand for the tea room and the window.
#   python art_bakery.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *
import sys, os
from PIL import Image, ImageDraw, ImageFilter

OUT = sys.argv[1]
DOUGH = (244, 228, 196, 255); DOUGHD = (214, 192, 152, 255); SPONGE = (232, 196, 130, 255); ICING = (252, 246, 240, 255)
PINK = (240, 160, 180, 255); CHERRY = (200, 30, 50, 255); SILVER = (200, 204, 212, 255)

def trough_risen():
    base = Image.open(os.path.join(OUT, 'KneadingTrough.png')).convert('RGBA')
    d = ImageDraw.Draw(base)
    # the dough, risen in the night and swelling up over the lip in pale domes
    for (x0, y0, x1, y1) in ((14, 30, 62, 74), (44, 22, 92, 70), (74, 32, 118, 76)):
        d.ellipse((x0, y0, x1, y1), fill=DOUGH, outline=DOUGHD, width=2)
    for (x, y) in ((30, 46), (64, 38), (94, 50), (52, 58)):
        d.ellipse((x, y, x + 5, y + 4), fill=DOUGHD)                          # bubbles in it
    base.save(os.path.join(OUT, 'KneadingTroughRisen.png'))

def cake_stand():
    c = C()
    c.r(56, 96, 72, 122, SILVER, w=2); c.e(30, 112, 98, 126, SILVER, w=2)   # the stand
    c.e(14, 86, 114, 104, SILVER, w=2)                                      # the plate
    c.r(26, 54, 102, 94, SPONGE, rad=6)                                     # the bottom tier
    c.r(26, 54, 102, 64, ICING, rad=4); c.l([(26, 74), (102, 74)], PINK, 4)
    c.r(40, 24, 88, 56, SPONGE, rad=6); c.r(40, 24, 88, 34, ICING, rad=4)    # the top tier
    for x in range(30, 100, 12): c.e(x, 58, x + 8, 66, PINK, ol=None, w=0)
    c.e(58, 10, 70, 22, CHERRY, w=1); c.l([(64, 10), (70, 2)], (60, 120, 50, 255), 2)
    c.save('CakeStand')

trough_risen(); cake_stand()
print('ok')
