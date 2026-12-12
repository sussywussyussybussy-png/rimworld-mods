# Round 112 of the perfect cesspit: the back yards of the town's terraces.
#  AshBin.png (128x128): a galvanised bin by the yard gate, its lid on crooked, grey ash and cinders heaped over the rim.
#  YardPrivy.png (128x128): the privy at the end of the yard, a little brick outhouse with a slate roof and a plank door
#             with a diamond cut in it, the door a little open.
#   python art_townyards.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, random
from PIL import Image, ImageDraw

D = sys.argv[1]
random.seed(112)
OUT = (34, 28, 26, 255)
ZINC, ZINC2, ZINC3 = (150, 156, 160, 255), (112, 118, 124, 255), (188, 194, 198, 255)
ASH, ASH2 = (120, 116, 112, 255), (80, 76, 74, 255)
BRICK, BRICK2, MORTAR = (150, 70, 52, 255), (118, 52, 40, 255), (186, 170, 150, 255)
SLATE, SLATE2 = (70, 78, 90, 255), (52, 58, 70, 255)
PLANK, PLANK2 = (112, 120, 84, 255), (86, 94, 62, 255)

im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
d.rectangle((30, 46, 98, 118), fill=ZINC, outline=OUT, width=3)           # the bin
for y in range(56, 116, 12): d.line((32, y, 96, y), fill=ZINC2, width=2)   # its ribs
d.rectangle((36, 50, 44, 114), fill=ZINC3)
d.rectangle((24, 62, 30, 72), fill=ZINC2, outline=OUT); d.rectangle((98, 62, 104, 72), fill=ZINC2, outline=OUT)   # handles
d.polygon([(30, 46), (40, 30), (80, 34), (98, 46)], fill=ASH, outline=OUT)                  # the ash heaped over the rim
for k in range(40):
    x, y = random.randint(36, 92), random.randint(34, 46)
    d.point((x, y), fill=random.choice((ASH2, (150, 146, 140, 255), (60, 50, 46, 255))))
d.polygon([(70, 28), (112, 18), (118, 30), (76, 40)], fill=ZINC3, outline=OUT)              # the lid, on crooked
d.rectangle((90, 18, 98, 24), fill=ZINC2, outline=OUT)
for k in range(6):                                                                          # cinders spilled at its foot
    x = random.randint(14, 112); d.ellipse((x, 116, x + 5, 121), fill=ASH2)
im.save(os.path.join(D, 'AshBin.png'))

im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
d.rectangle((18, 34, 110, 122), fill=BRICK, outline=OUT, width=3)          # the brick walls
for row, y in enumerate(range(40, 120, 8)):
    d.line((20, y, 108, y), fill=MORTAR, width=1)
    for x in range(20 + (row % 2) * 8, 108, 16): d.line((x, y - 8, x, y), fill=MORTAR, width=1)
d.polygon([(10, 36), (64, 8), (118, 36)], fill=SLATE, outline=OUT)        # the slate roof
for y in range(16, 36, 6): d.line((64 - (y - 8) * 54 // 28, y, 64 + (y - 8) * 54 // 28, y), fill=SLATE2)
d.rectangle((40, 52, 86, 122), fill=(30, 26, 24, 255), outline=OUT, width=2)    # the dark inside
d.polygon([(40, 52), (78, 56), (78, 122), (40, 122)], fill=PLANK, outline=OUT)  # the plank door, a little open
for x in (50, 60, 70): d.line((x, 54, x, 120), fill=PLANK2)
d.line((42, 70, 76, 72), fill=PLANK2, width=3); d.line((42, 106, 76, 108), fill=PLANK2, width=3)
d.polygon([(59, 60), (64, 66), (59, 72), (54, 66)], fill=(20, 18, 16, 255))     # the diamond cut in it
d.ellipse((70, 86, 75, 91), fill=(160, 150, 120, 255), outline=OUT)            # the latch
im.save(os.path.join(D, 'YardPrivy.png'))
print('ok')
