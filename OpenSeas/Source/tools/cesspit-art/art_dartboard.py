# Round 131 of the perfect cesspit: Dartboard.png, the pub's dartboard in its little cabinet on the wall, the doors open
# on the chalked scores, three darts in the board (one in the treble twenty). 128x128, in the cesspit features' flat style.
#   python art_dartboard.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = sys.argv[1]
OUT = (34, 30, 30, 255)
im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
# the cabinet and its open doors, the scores chalked on their blackboards
d.rectangle((30, 18, 98, 110), fill=(110, 70, 40, 255), outline=OUT, width=3)
for (x0, x1) in ((6, 30), (98, 122)):
    d.rectangle((x0, 20, x1, 108), fill=(110, 70, 40, 255), outline=OUT, width=3)
    d.rectangle((x0 + 4, 26, x1 - 4, 102), fill=(40, 46, 44, 255))
    for k, z in enumerate(range(32, 98, 10)):
        d.line((x0 + 7, z, x0 + 7 + (k * 5) % 11 + 4, z), fill=(225, 225, 215, 255), width=2)
# the board
cx, cy, R = 64, 64, 30
d.ellipse((cx - R, cy - R, cx + R, cy + R), fill=(30, 28, 26, 255), outline=OUT, width=2)
for k in range(20):
    a0, a1 = k * 18 - 99, k * 18 - 81
    light = (232, 220, 180, 255) if k % 2 == 0 else (30, 30, 28, 255)
    ring = (190, 40, 40, 255) if k % 2 == 0 else (40, 130, 60, 255)
    d.pieslice((cx - R + 2, cy - R + 2, cx + R - 2, cy + R - 2), a0, a1, fill=ring)
    d.pieslice((cx - R + 5, cy - R + 5, cx + R - 5, cy + R - 5), a0, a1, fill=light)
    d.pieslice((cx - 15, cy - 15, cx + 15, cy + 15), a0, a1, fill=ring)
    d.pieslice((cx - 13, cy - 13, cx + 13, cy + 13), a0, a1, fill=light)
d.ellipse((cx - 5, cy - 5, cx + 5, cy + 5), fill=(40, 130, 60, 255))
d.ellipse((cx - 2, cy - 2, cx + 2, cy + 2), fill=(190, 40, 40, 255))
# three darts: flights out toward the viewer, drawn as little crosses with a shaft
for (x, y) in ((64, 50), (72, 58), (52, 74)):
    d.line((x, y, x + 6, y - 6), fill=(200, 180, 90, 255), width=2)
    d.polygon([(x + 5, y - 9), (x + 9, y - 5), (x + 11, y - 11)], fill=(60, 90, 170, 255), outline=OUT)
im.save(os.path.join(D, 'Dartboard.png'))
print('ok')
