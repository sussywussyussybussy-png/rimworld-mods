# Round 124 of the perfect cesspit: RagCart.png, the rag-and-bone man's handcart left in a back lane: a wooden barrow on
# two big wheels, its shafts down, heaped with rags in every colour, a few bones, a bottle or two, the brass handbell hung
# on the shaft. Top-down, 128x128, in the cesspit features' flat style (dark outline, flat fills).
#   python art_ragcart.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, random
from PIL import Image, ImageDraw

D = sys.argv[1]
random.seed(124)
OUT = (34, 30, 30, 255)
im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
# the shafts, down on the ground toward the front
for x in (44, 84):
    d.rectangle((x - 3, 86, x + 3, 124), fill=(120, 84, 50, 255), outline=OUT, width=2)
# the wheels either side
for x in (16, 112):
    d.rounded_rectangle((x - 9, 34, x + 9, 92), radius=6, fill=(96, 70, 44, 255), outline=OUT, width=3)
    for z in (46, 63, 80): d.line((x - 7, z, x + 7, z), fill=OUT, width=2)
# the body
d.rectangle((24, 22, 104, 94), fill=(140, 98, 58, 255), outline=OUT, width=3)
for z in (40, 58, 76): d.line((26, z, 102, z), fill=(110, 76, 44, 255), width=2)
# the heap: rags in every colour
cols = [(150, 60, 60), (70, 90, 140), (190, 170, 120), (90, 120, 80), (160, 120, 160), (200, 200, 190), (120, 100, 80), (180, 110, 60)]
for k in range(52):
    x, z = random.randint(28, 90), random.randint(24, 80)
    w, h = random.randint(9, 18), random.randint(7, 13)
    c = cols[k % len(cols)]
    d.rounded_rectangle((x, z, x + w, z + h), radius=4, fill=c + (255,), outline=OUT, width=2)
# bones
for (x, z, a) in ((40, 44, 0), (70, 70, 1), (78, 34, 0)):
    if a == 0:
        d.line((x, z, x + 16, z), fill=(235, 230, 215, 255), width=4)
        for e in (x, x + 16): d.ellipse((e - 3, z - 4, e + 3, z + 4), fill=(235, 230, 215, 255), outline=OUT, width=1)
    else:
        d.line((x, z, x, z + 14), fill=(235, 230, 215, 255), width=4)
        for e in (z, z + 14): d.ellipse((x - 4, e - 3, x + 4, e + 3), fill=(235, 230, 215, 255), outline=OUT, width=1)
# bottles
for (x, z, c) in ((58, 52, (60, 120, 80)), (88, 58, (120, 80, 40))):
    d.rounded_rectangle((x, z, x + 7, z + 16), radius=3, fill=c + (255,), outline=OUT, width=2)
    d.rectangle((x + 2, z - 4, x + 5, z), fill=c + (255,), outline=OUT, width=1)
# the handbell on the shaft
d.polygon([(80, 104), (90, 104), (93, 114), (77, 114)], fill=(210, 170, 70, 255), outline=OUT)
d.line((85, 98, 85, 104), fill=OUT, width=2)
im.save(os.path.join(D, 'RagCart.png'))
print('ok')
