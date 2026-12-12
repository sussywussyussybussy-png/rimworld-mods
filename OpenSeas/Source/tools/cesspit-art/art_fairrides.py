# Round 104 of the perfect cesspit: two more of the fairground's rides.
#  SwingBoats.png      (256x128, a 4x2 piece): the A-frame of striped poles, the crossbar, and two little boats hanging
#                      from it on their rods, red and gold, their ropes dangling, one swung further than the other.
#  ShowmansEngine.png  (192x128, a 3x2 piece): the showman's road engine that drove the rides and made the light, black
#                      and maroon, the brass on its chimney and its twisted canopy poles, the big red wheels.
#   python art_fairrides.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = sys.argv[1]
OUT = (34, 28, 26, 255)
RED, RED2 = (178, 40, 44, 255), (132, 26, 32, 255)
GOLD, GOLD2 = (222, 178, 70, 255), (168, 126, 40, 255)
CREAM = (238, 228, 204, 255)
WOOD, WOOD2 = (128, 86, 52, 255), (96, 62, 36, 255)
BLACK, BLACK2 = (40, 38, 42, 255), (66, 64, 70, 255)
MAROON = (110, 30, 42, 255)
BRASS = (214, 170, 72, 255)


def pole(d, x0, y0, x1, y1, w):
    # a pole striped red and cream, with its outline
    d.line((x0, y0, x1, y1), fill=OUT, width=w + 4)
    n = 12
    for k in range(n):
        a, b = k / float(n), (k + 1) / float(n)
        d.line((x0 + (x1 - x0) * a, y0 + (y1 - y0) * a, x0 + (x1 - x0) * b, y0 + (y1 - y0) * b), fill=RED if k % 2 == 0 else CREAM, width=w)


def boat(d, cx, cy, tilt):
    # one swing boat, seen from the side: a hull shape with a gold rail, its two rods up to the bar
    d.line((cx - 10 + tilt, 20, cx - 10, cy - 8), fill=OUT, width=4); d.line((cx - 10 + tilt, 20, cx - 10, cy - 8), fill=GOLD2, width=2)
    d.line((cx + 10 + tilt, 20, cx + 10, cy - 8), fill=OUT, width=4); d.line((cx + 10 + tilt, 20, cx + 10, cy - 8), fill=GOLD2, width=2)
    hull = [(cx - 30, cy - 10), (cx + 30, cy - 10), (cx + 22, cy + 14), (cx - 22, cy + 14)]
    d.polygon(hull, fill=RED, outline=OUT)
    d.line((cx - 30, cy - 10, cx + 30, cy - 10), fill=OUT, width=3)
    d.rectangle((cx - 26, cy - 8, cx + 26, cy - 4), fill=GOLD, outline=OUT)
    d.polygon([(cx - 22, cy + 6), (cx + 22, cy + 6), (cx + 22, cy + 14), (cx - 22, cy + 14)], fill=RED2)
    d.ellipse((cx - 5, cy - 1, cx + 5, cy + 9), fill=GOLD, outline=OUT)      # the painted star on her side
    d.line((cx - 26, cy - 6, cx - 30, cy + 20), fill=CREAM, width=2)          # the pulling ropes, hanging
    d.line((cx + 26, cy - 6, cx + 31, cy + 22), fill=CREAM, width=2)


im = Image.new('RGBA', (256, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
d.rectangle((8, 112, 248, 122), fill=WOOD2, outline=OUT)                       # the boarded base it stands on
for x in range(14, 246, 16): d.line((x, 113, x, 121), fill=WOOD)
pole(d, 16, 112, 40, 16, 7); pole(d, 64, 112, 40, 16, 7)                       # the A-frames at each end
pole(d, 240, 112, 216, 16, 7); pole(d, 192, 112, 216, 16, 7)
d.rectangle((34, 12, 222, 22), fill=GOLD, outline=OUT)                          # the bar across the top
for x in range(44, 216, 18): d.ellipse((x - 3, 14, x + 3, 20), fill=RED)
d.ellipse((34, 8, 46, 24), fill=GOLD, outline=OUT); d.ellipse((210, 8, 222, 24), fill=GOLD, outline=OUT)
boat(d, 96, 80, -8)
boat(d, 162, 86, 4)
im.save(os.path.join(D, 'SwingBoats.png'))

im = Image.new('RGBA', (192, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
d.rectangle((14, 10, 178, 18), fill=MAROON, outline=OUT)                        # the canopy over it
for x in range(20, 176, 14): d.rectangle((x, 12, x + 6, 16), fill=GOLD)
for x in (22, 168):                                                             # its twisted brass poles
    d.rectangle((x - 3, 18, x + 3, 96), fill=BRASS, outline=OUT)
    for y in range(22, 94, 8): d.line((x - 3, y, x + 3, y + 5), fill=GOLD2, width=2)
d.rounded_rectangle((40, 50, 140, 86), 10, fill=BLACK, outline=OUT, width=3)   # the boiler
for x in (62, 92, 122): d.rectangle((x, 50, x + 4, 86), fill=BRASS)              # its brass bands
d.rectangle((126, 40, 158, 92), fill=MAROON, outline=OUT, width=3)              # the cab
d.rectangle((130, 44, 154, 56), fill=BLACK2)
d.rectangle((46, 24, 58, 52), fill=BLACK, outline=OUT, width=3)                 # the chimney, its brass top
d.rectangle((43, 20, 61, 27), fill=BRASS, outline=OUT, width=2)
d.ellipse((82, 36, 104, 52), fill=BLACK2, outline=OUT, width=2)                 # the dynamo on its bracket
d.rectangle((88, 30, 98, 37), fill=BRASS, outline=OUT)
d.ellipse((28, 76, 58, 106), fill=RED, outline=OUT, width=3)                     # the front wheel
d.ellipse((38, 86, 48, 96), fill=GOLD, outline=OUT)
d.ellipse((116, 64, 170, 118), fill=RED, outline=OUT, width=4)                   # the big driving wheel
for k in range(8):
    import math
    a = k * math.pi / 4
    d.line((143, 91, 143 + 22 * math.cos(a), 91 + 22 * math.sin(a)), fill=RED2, width=3)
d.ellipse((136, 84, 150, 98), fill=GOLD, outline=OUT, width=2)
d.ellipse((60, 92, 76, 100), fill=(60, 54, 50, 200))                            # a smut of soot on the ground
im.save(os.path.join(D, 'ShowmansEngine.png'))
print('ok')

# Round 105: ShowmansEngineLit.png, the engine at night: the firebox open and glowing, sparks over the chimney, the bulbs
# along its canopy lit and the dynamo's brass shining. Drawn over the day engine.
from PIL import ImageFilter
day = Image.open(os.path.join(D, 'ShowmansEngine.png')).convert('RGBA')
glow = Image.new('RGBA', day.size, (0, 0, 0, 0))
g = ImageDraw.Draw(glow)
for x in range(23, 176, 14): g.ellipse((x - 5, 8, x + 9, 22), fill=(255, 210, 120, 150))
g.ellipse((126, 46, 158, 74), fill=(255, 150, 60, 170))
g.ellipse((76, 28, 110, 58), fill=(255, 230, 160, 90))
glow = glow.filter(ImageFilter.GaussianBlur(4))
out = Image.alpha_composite(day, glow)
o = ImageDraw.Draw(out)
for x in range(20, 176, 14): o.rectangle((x + 1, 12, x + 5, 16), fill=(255, 244, 196, 255))   # the bulbs lit
o.rectangle((136, 56, 148, 66), fill=(255, 176, 70, 255), outline=OUT)                          # the firebox door open
o.rectangle((139, 59, 145, 63), fill=(255, 236, 150, 255))
o.ellipse((86, 38, 100, 50), fill=(250, 220, 140, 255), outline=OUT)                            # the dynamo running
for (x, y) in ((50, 12), (56, 6), (46, 4), (60, 14), (52, 0)): o.rectangle((x, y, x + 1, y + 1), fill=(255, 200, 110, 255))   # sparks
out.save(os.path.join(D, 'ShowmansEngineLit.png'))
print('lit ok')
