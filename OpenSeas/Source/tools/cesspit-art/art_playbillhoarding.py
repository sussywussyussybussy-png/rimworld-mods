# Round 138 of the perfect cesspit: PlaybillHoarding.png, a board fence on the pavement pasted over with playbills:
# a big red-and-yellow bill across the middle, smaller ones round it, one peeling, all of them for the same night.
# 2 cells wide: 256x128, in the cesspit features' flat style.
#   python art_playbillhoarding.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = sys.argv[1]
OUT = (34, 30, 30, 255)
im = Image.new('RGBA', (256, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
# the boards and the posts
d.rectangle((6, 26, 250, 104), fill=(120, 92, 62, 255), outline=OUT, width=4)
for x in range(30, 250, 24): d.line((x, 28, x, 102), fill=(98, 74, 50, 255), width=1)
for x in (14, 128, 242): d.rectangle((x - 4, 18, x + 4, 112), fill=(90, 68, 46, 255), outline=OUT, width=2)
# the bills
def bill(x0, y0, x1, y1, ground, band, lines):
    d.rectangle((x0, y0, x1, y1), fill=ground, outline=(60, 50, 45, 255), width=1)
    d.rectangle((x0 + 3, y0 + 3, x1 - 3, y0 + 3 + (y1 - y0) // 4), fill=band)
    for i in range(lines):
        y = y0 + 6 + (y1 - y0) // 4 + i * 6
        if y < y1 - 3: d.line((x0 + 6, y, x1 - 6 - (i % 2) * 8, y), fill=(60, 50, 45, 255), width=2)
bill(22, 34, 70, 96, (236, 226, 196, 255), (40, 70, 130, 255), 6)
bill(78, 30, 178, 100, (240, 214, 90, 255), (190, 40, 40, 255), 7)                  # the big one
bill(186, 36, 236, 94, (236, 226, 196, 255), (40, 110, 70, 255), 6)
# a star on the big one, a peeling corner on the right
d.polygon([(128, 70), (133, 80), (144, 81), (136, 88), (139, 98), (128, 92), (117, 98), (120, 88), (112, 81), (123, 80)], fill=(190, 40, 40, 255), outline=OUT)
d.polygon([(236, 36), (220, 36), (236, 52)], fill=(120, 92, 62, 255))
d.polygon([(220, 36), (236, 52), (224, 50)], fill=(206, 196, 168, 255), outline=(60, 50, 45, 255))
im.save(os.path.join(D, 'PlaybillHoarding.png'))
print('ok')
