# Round 79 of the perfect cesspit: the greenhouse's paraffin heater, a tall green enamel drum on legs with a little
# mica window and a pierced top, stood in the aisles to keep the frost off; and the same lit, as it is at night, the
# mica window glowing orange and the pierced top throwing a pattern of light.
#   python art_paraffinheater.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *
from PIL import ImageFilter

GREEN = (64, 112, 78, 255); GREEND = (42, 78, 54, 255); MICA = (120, 104, 80, 255)

def heater(lit):
    c = C()
    c.e(30, 100, 98, 118, (0, 0, 0, 60), ol=(0, 0, 0, 0), w=0)                     # its shadow
    for x in (40, 88): c.l([(x, 96), (x - 4, 112)], f=SLATE, w=4)               # its legs
    c.l([(64, 98), (64, 113)], f=SLATE, w=4)
    c.r(36, 36, 92, 100, GREEN, rad=6)                                          # the drum
    c.r(36, 36, 92, 46, GREEND, rad=4)                                          # its collar
    c.e(40, 22, 88, 44, TIN)                                                    # the pierced top
    for i in range(8):
        x = 46 + i * 5
        c.e(x, 30, x + 3, 33, (255, 220, 140, 255) if lit else (60, 60, 64, 255), ol=(0, 0, 0, 0), w=0)
    c.r(52, 58, 76, 80, (255, 160, 60, 255) if lit else MICA, rad=3)           # the mica window
    c.r(58, 86, 70, 94, TIN)                                                    # the wick knob
    c.l([(92, 60), (104, 60), (104, 72)], f=TIN, w=3)                           # the handle
    if lit: c.e(58, 64, 70, 76, (255, 230, 150, 255), ol=(0, 0, 0, 0), w=0)         # the flame behind the mica
    c.save('ParaffinHeaterLit' if lit else 'ParaffinHeater')

heater(False)
heater(True)
# the lit one's warmth: a soft orange halo under everything
im = Image.open(os.path.join(OUT, 'ParaffinHeaterLit.png')).convert('RGBA')
g = Image.new('RGBA', im.size, (0, 0, 0, 0))
ImageDraw.Draw(g).ellipse((14, 14, 114, 114), fill=(255, 170, 80, 110))
g = g.filter(ImageFilter.GaussianBlur(12))
g.alpha_composite(im)
g.save(os.path.join(OUT, 'ParaffinHeaterLit.png'))
print('ok')
