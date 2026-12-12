# Round 140 of the perfect cesspit: GiltWindow.png, an office's ground-floor window, its lower half frosted, gilt
# lettering in an arc across the clear upper half (a firm's name nobody can read now), a brass rail with a half
# curtain. 128x128, in the cesspit features' flat style.
#   python art_giltwindow.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = sys.argv[1]
OUT = (34, 30, 30, 255)
GOLD, GOLD2 = (222, 184, 82, 255), (160, 120, 40, 255)
im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
d.rectangle((10, 12, 118, 114), fill=(60, 44, 36, 255), outline=OUT, width=4)            # the frame, dark mahogany
d.rectangle((18, 20, 110, 104), fill=(64, 88, 108, 255), outline=OUT, width=2)          # the glass
d.rectangle((20, 66, 108, 102), fill=(196, 206, 210, 255))                              # the frosted half
for y in range(70, 102, 5): d.line((22, y, 106, y), fill=(182, 192, 198, 255))
d.line((18, 66, 110, 66), fill=GOLD2, width=3)                                          # the brass rail
d.rectangle((20, 68, 108, 80), fill=(110, 40, 40, 255))                                 # the half curtain
for x in range(24, 108, 8): d.line((x, 68, x, 80), fill=(86, 30, 30, 255))
# the gilt lettering in an arc: blocky strokes, edged dark
cx, cy, r = 64, 92, 52
for i in range(11):
    a = math.radians(220 + i * 10)
    x, y = cx + r * math.cos(a), cy + r * math.sin(a)
    h = 9
    d.rectangle((x - 2, y - h / 2, x + 2, y + h / 2), fill=GOLD, outline=GOLD2)
    if i % 3 == 1: d.line((x - 2, y, x + 2, y), fill=GOLD2)
# the smaller second line, straight
for x in range(44, 84, 7): d.rectangle((x, 53, x + 4, 58), fill=GOLD, outline=GOLD2)
im.save(os.path.join(D, 'GiltWindow.png'))
print('ok')
