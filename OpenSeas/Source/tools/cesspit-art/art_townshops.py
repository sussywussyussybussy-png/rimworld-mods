# Round 109 of the perfect cesspit: the shops on the corners of the town's terraces.
#  ShopCounter.png (128x128): a length of a corner shop's counter, dark wood, on it the tall jars of sweets with their
#                  lids, the brass scales with a paper twist on the pan, a slab of something under a glass dome.
#  PubBar.png      (128x128): a length of a back-street pub's bar, mahogany, three beer engine handles with their brass
#                  collars and their enamel badges, a pint pulled and left, a drip tray.
#   python art_townshops.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = sys.argv[1]
OUT = (34, 28, 26, 255)
WOOD, WOOD2, WOOD3 = (104, 66, 40, 255), (78, 48, 28, 255), (134, 90, 56, 255)
MAH, MAH2, MAH3 = (110, 40, 34, 255), (80, 28, 24, 255), (146, 62, 50, 255)
GLASS = (200, 226, 226, 150)
BRASS, BRASS2 = (214, 170, 72, 255), (164, 122, 44, 255)
CREAM = (236, 226, 200, 255)

im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
d.rectangle((4, 70, 124, 120), fill=WOOD, outline=OUT, width=3)           # the counter's front
for x in (24, 64, 104): d.rectangle((x - 14, 80, x + 14, 112), outline=WOOD2, width=2)   # its panels
d.rectangle((0, 62, 127, 72), fill=WOOD3, outline=OUT, width=2)           # its top
for (x, c) in ((16, (226, 96, 110, 255)), (36, (120, 190, 110, 255)), (56, (236, 196, 80, 255))):    # the sweet jars
    d.rectangle((x - 8, 26, x + 8, 62), fill=GLASS, outline=OUT, width=2)
    d.rectangle((x - 6, 40, x + 6, 60), fill=c)
    for k in range(6): d.ellipse((x - 6 + (k % 3) * 4, 40 + (k // 3) * 8, x - 2 + (k % 3) * 4, 44 + (k // 3) * 8), fill=CREAM)
    d.rectangle((x - 9, 20, x + 9, 27), fill=(60, 60, 66, 255), outline=OUT)
d.line((82, 34, 82, 62), fill=OUT, width=4); d.line((82, 34, 82, 62), fill=BRASS2, width=2)          # the scales
d.line((70, 36, 94, 36), fill=OUT, width=4); d.line((70, 36, 94, 36), fill=BRASS, width=2)
d.ellipse((62, 40, 78, 48), fill=BRASS, outline=OUT); d.ellipse((86, 44, 102, 52), fill=BRASS, outline=OUT)
d.polygon([(66, 40), (74, 40), (70, 32)], fill=CREAM, outline=OUT)        # a paper twist on the pan
d.rectangle((80, 58, 86, 62), fill=BRASS2, outline=OUT)
d.pieslice((100, 34, 126, 74), 180, 360, fill=GLASS, outline=OUT, width=2)   # the dome
d.rectangle((104, 48, 122, 54), fill=(236, 212, 120, 255), outline=OUT)      # the cheese under it
im.save(os.path.join(D, 'ShopCounter.png'))

im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
d.rectangle((4, 70, 124, 120), fill=MAH, outline=OUT, width=3)
for x in (24, 64, 104): d.rectangle((x - 14, 80, x + 14, 112), outline=MAH2, width=2)
d.line((6, 116, 122, 116), fill=BRASS, width=3)                            # the foot rail
d.rectangle((0, 62, 127, 72), fill=MAH3, outline=OUT, width=2)
d.rectangle((6, 58, 74, 63), fill=(60, 60, 64, 255), outline=OUT)          # the drip tray
for (x, badge) in ((16, (200, 40, 40, 255)), (38, (40, 90, 170, 255)), (60, (230, 200, 90, 255))):   # the beer engines
    d.rectangle((x - 4, 50, x + 4, 60), fill=BRASS, outline=OUT)
    d.line((x, 50, x + 4, 14), fill=OUT, width=7); d.line((x, 50, x + 4, 14), fill=(236, 226, 206, 255), width=4)
    d.ellipse((x - 3, 22, x + 9, 34), fill=badge, outline=OUT)
    d.rectangle((x + 1, 10, x + 7, 15), fill=BRASS2, outline=OUT)
d.polygon([(88, 30), (108, 30), (105, 62), (91, 62)], fill=(170, 96, 30, 230), outline=OUT)   # the pint, pulled and left
d.rectangle((89, 30, 107, 38), fill=CREAM)
d.line((92, 40, 94, 58), fill=(214, 140, 60, 255), width=2)
d.ellipse((112, 52, 124, 62), fill=(180, 180, 176, 255), outline=OUT)       # a beer mat, an ashtray
im.save(os.path.join(D, 'PubBar.png'))
print('ok')

# Round 110: PubBarLit.png, the bar at night: a brass oil lamp lit on it, the glow on the mahogany and in the pint.
from PIL import ImageFilter
day = Image.open(os.path.join(D, 'PubBar.png')).convert('RGBA')
glow = Image.new('RGBA', day.size, (0, 0, 0, 0))
g = ImageDraw.Draw(glow)
g.ellipse((60, 6, 128, 74), fill=(255, 200, 120, 120))
glow = glow.filter(ImageFilter.GaussianBlur(6))
out = Image.alpha_composite(day, glow)
o = ImageDraw.Draw(out)
o.rectangle((76, 54, 88, 62), fill=(214, 170, 72, 255), outline=OUT)          # the lamp's brass foot
o.polygon([(76, 54), (88, 54), (86, 46), (78, 46)], fill=(214, 170, 72, 255), outline=OUT)
o.ellipse((74, 22, 90, 46), fill=(255, 236, 180, 200), outline=OUT)            # its glass chimney, lit
o.ellipse((79, 30, 85, 40), fill=(255, 250, 220, 255))
o.rectangle((89, 31, 107, 37), fill=(255, 244, 214, 255))                      # the light on the pint's head
out.save(os.path.join(D, 'PubBarLit.png'))
print('lit ok')
