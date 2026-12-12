# Round 108 of the perfect cesspit: the observatory's chart table.
#  StarChartTable.png (192x128, a 3x2 piece): a long table seen from above with a star chart unrolled across it, deep
#  blue with its stars and the lines between them, held flat by a book at one end and an inkwell at the other, a pair of
#  brass dividers open on it and a pencil.
#   python art_starchart.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, random
from PIL import Image, ImageDraw

D = sys.argv[1]
random.seed(108)
OUT = (34, 28, 26, 255)
WOOD, WOOD2, WOOD3 = (120, 80, 48, 255), (92, 60, 34, 255), (148, 104, 64, 255)
CHART, CHART2 = (30, 44, 82, 255), (44, 62, 108, 255)
STAR = (240, 232, 196, 255)
LINE = (150, 170, 210, 255)
BRASS = (214, 170, 72, 255)
PAPER = (226, 214, 180, 255)

im = Image.new('RGBA', (192, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
for (x, y) in ((14, 104), (172, 104), (14, 20), (172, 20)): d.rectangle((x, y, x + 6, y + 16), fill=WOOD2, outline=OUT)   # the legs
d.rectangle((6, 14, 186, 110), fill=WOOD, outline=OUT, width=3)          # the top
d.line((8, 20, 184, 20), fill=WOOD3, width=2)
for y in range(34, 104, 18): d.line((10, y, 182, y), fill=WOOD2)         # the boards
d.rectangle((22, 24, 170, 98), fill=CHART, outline=OUT, width=2)         # the chart
d.rectangle((22, 24, 170, 30), fill=PAPER); d.rectangle((22, 92, 170, 98), fill=PAPER)   # its curling paper edges
d.ellipse((60, 36, 132, 90), outline=CHART2, width=2)                    # its circles of declination
d.ellipse((80, 48, 112, 78), outline=CHART2, width=1)
d.line((96, 30, 96, 92), fill=CHART2); d.line((24, 63, 168, 63), fill=CHART2)
pts = [(40, 44), (52, 54), (66, 48), (74, 60), (120, 40), (130, 52), (142, 46), (150, 70), (138, 80), (112, 84)]
for a, b in ((0, 1), (1, 2), (2, 3), (4, 5), (5, 6), (6, 7), (7, 8), (8, 9)): d.line(pts[a] + pts[b], fill=LINE, width=1)
for (x, y) in pts: d.rectangle((x - 1, y - 1, x + 1, y + 1), fill=STAR)
for k in range(40):
    x, y = random.randint(26, 166), random.randint(33, 89)
    d.point((x, y), fill=(200, 196, 170, 255))
d.rectangle((150, 26, 176, 50), fill=(110, 36, 40, 255), outline=OUT, width=2)   # a book holding it down
d.line((154, 30, 154, 46), fill=(180, 140, 70, 255), width=2)
d.ellipse((24, 80, 38, 94), fill=(30, 30, 36, 255), outline=OUT, width=2)        # the inkwell holding the other end
d.ellipse((28, 84, 34, 90), fill=(14, 14, 20, 255))
d.line((86, 70, 104, 46), fill=OUT, width=4); d.line((86, 70, 104, 46), fill=BRASS, width=2)    # the dividers, open
d.line((104, 46, 118, 72), fill=OUT, width=4); d.line((104, 46, 118, 72), fill=BRASS, width=2)
d.ellipse((101, 43, 107, 49), fill=BRASS, outline=OUT)
d.line((44, 72, 70, 80), fill=OUT, width=4); d.line((44, 72, 70, 80), fill=(214, 186, 90, 255), width=2)   # a pencil
im.save(os.path.join(D, 'StarChartTable.png'))
print('ok')
