# Round 134 of the perfect cesspit: PackingCases.png, a stack of wooden packing cases on a warehouse floor, top-down:
# four cases of two sizes, stencilled with arrows and marks, rope round one, a tea chest lined with foil on top.
# 128x128, in the cesspit features' flat style (dark outline, flat fills).
#   python art_packingcases.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = sys.argv[1]
OUT = (34, 30, 30, 255)
WOOD, WOOD2, PLANK = (176, 132, 82, 255), (150, 110, 66, 255), (128, 92, 54, 255)
im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)

def case(x0, y0, x1, y1, fill):
    d.rectangle((x0, y0, x1, y1), fill=fill, outline=OUT, width=3)
    for y in range(y0 + 10, y1 - 4, 10): d.line((x0 + 3, y, x1 - 3, y), fill=PLANK, width=1)
    d.line((x0 + 3, y0 + 3, x1 - 3, y1 - 3), fill=PLANK, width=2)                 # the brace

case(8, 10, 66, 64, WOOD)
case(62, 20, 120, 72, WOOD2)
case(14, 60, 72, 118, WOOD2)
case(70, 70, 118, 118, WOOD)
# stencils: arrows (THIS WAY UP) and a diamond mark
for (x, y) in ((30, 30), (92, 42)):
    d.polygon([(x, y - 8), (x - 6, y), (x - 2, y), (x - 2, y + 8), (x + 2, y + 8), (x + 2, y), (x + 6, y)], fill=(40, 40, 40, 255))
d.polygon([(43, 82), (51, 90), (43, 98), (35, 90)], outline=(40, 40, 40, 255))
d.line((94, 78, 94, 112), fill=(40, 40, 40, 255), width=1)
# rope round one
d.line((62, 46, 120, 46), fill=(200, 180, 120, 255), width=3)
d.line((92, 20, 92, 72), fill=(200, 180, 120, 255), width=3)
# the tea chest on top, its foil lining showing
d.rectangle((84, 82, 112, 110), fill=(150, 110, 66, 255), outline=OUT, width=2)
d.rectangle((88, 86, 108, 106), fill=(200, 205, 210, 255), outline=(120, 120, 125, 255), width=1)
im.save(os.path.join(D, 'PackingCases.png'))
print('ok')
