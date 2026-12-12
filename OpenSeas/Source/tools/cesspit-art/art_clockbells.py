# Round 107 of the perfect cesspit: the clockworks' striking and driving.
#  HourBell.png       (128x128, a 2x2 piece): a bronze bell hung from an iron yoke in a frame, the striking hammer drawn
#                     back on its arm beside it.
#  DrivingWeight.png  (128x128, a 1x1 piece): one of the great cast-iron weights that drive the clock, hanging on its
#                     chain, the chain going up out of sight.
#   python art_clockbells.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = sys.argv[1]
OUT = (34, 28, 26, 255)
BRONZE, BRONZE2, BRONZE3 = (176, 124, 56, 255), (130, 86, 36, 255), (222, 176, 98, 255)
IRON, IRON2, IRON3 = (70, 72, 78, 255), (48, 50, 56, 255), (104, 106, 112, 255)
RUST = (126, 70, 40, 255)
BRASS = (214, 170, 72, 255)

im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
d.rectangle((10, 18, 18, 120), fill=IRON, outline=OUT)                 # the frame's posts
d.rectangle((110, 18, 118, 120), fill=IRON, outline=OUT)
d.rectangle((6, 12, 122, 22), fill=IRON2, outline=OUT)                 # its beam
d.rectangle((44, 22, 84, 30), fill=IRON3, outline=OUT)                 # the yoke
bell = [(48, 30), (80, 30), (84, 44), (88, 70), (98, 90), (100, 98), (28, 98), (30, 90), (40, 70), (44, 44)]
d.polygon(bell, fill=BRONZE, outline=OUT)
d.polygon([(48, 32), (56, 32), (52, 70), (44, 90), (36, 92), (42, 70)], fill=BRONZE3)    # the light down its side
d.rectangle((26, 94, 102, 102), fill=BRONZE2, outline=OUT)            # the lip
d.line((34, 80, 94, 80), fill=BRONZE2, width=2)                         # the cast rings round it
d.line((40, 60, 88, 60), fill=BRONZE2, width=2)
d.ellipse((58, 100, 70, 112), fill=BRONZE2, outline=OUT)               # the clapper hanging out of its mouth
d.line((106, 40, 92, 76), fill=OUT, width=6); d.line((106, 40, 92, 76), fill=IRON3, width=3)   # the striking hammer's arm
d.rectangle((86, 72, 100, 84), fill=IRON, outline=OUT)                 # its head, drawn back
d.ellipse((102, 36, 110, 44), fill=BRASS, outline=OUT)                 # its pivot on the post
im.save(os.path.join(D, 'HourBell.png'))

im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
for y in range(0, 34, 8):                                               # the chain, going up out of sight
    d.ellipse((58, y, 70, y + 10), outline=OUT, width=4); d.ellipse((59, y + 1, 69, y + 9), outline=IRON3, width=2)
d.rectangle((60, 34, 68, 44), fill=IRON2, outline=OUT)                 # the hook and eye
d.rounded_rectangle((36, 44, 92, 120), 8, fill=IRON, outline=OUT, width=3)   # the weight
d.rectangle((44, 50, 52, 114), fill=IRON3)                              # the light down it
d.rectangle((36, 60, 92, 66), fill=IRON2); d.rectangle((36, 98, 92, 104), fill=IRON2)   # its cast bands
for (x, y) in ((70, 72), (78, 88), (60, 108), (84, 54), (50, 84)): d.ellipse((x - 3, y - 2, x + 4, y + 3), fill=RUST)    # rust
im.save(os.path.join(D, 'DrivingWeight.png'))
print('ok')
