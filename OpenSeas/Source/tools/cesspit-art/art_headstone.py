# Round 153 of the perfect cesspit: Headstone.png, a churchyard headstone seen from a little to the front: a grey
# slate with a rounded top, leaning a little, lichen on its shoulder, the lettering cut in lines too worn to read, a
# jam jar of flowers at its foot. 128x128, in the cesspit features' flat style.
#   python art_headstone.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = sys.argv[1]
OUT = (34, 30, 30, 255)
im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
d.ellipse((30, 98, 98, 116), fill=(70, 80, 60, 120))                                    # its shadow, the grass mound
stone = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
s = ImageDraw.Draw(stone)
s.rectangle((40, 40, 88, 104), fill=(150, 152, 150, 255), outline=OUT, width=3)
s.pieslice((40, 16, 88, 64), 180, 360, fill=(150, 152, 150, 255), outline=OUT, width=3)
s.rectangle((43, 38, 85, 44), fill=(150, 152, 150, 255))
for y in (50, 60, 68, 76, 84):
    w = 16 if y == 50 else 12 if y in (60, 84) else 18
    s.line((64 - w, y, 64 + w, y), fill=(110, 112, 112, 255), width=2)
s.ellipse((44, 24, 60, 38), fill=(170, 176, 110, 255))                                   # lichen
s.ellipse((52, 20, 64, 30), fill=(190, 186, 120, 255))
stone = stone.rotate(-5, resample=Image.NEAREST, center=(64, 104))
im.alpha_composite(stone)
d = ImageDraw.Draw(im)
d.rectangle((78, 98, 88, 112), fill=(200, 220, 225, 200), outline=OUT)                   # the jam jar
for (fx, fy, c) in ((80, 92, (220, 80, 90, 255)), (86, 90, (240, 220, 90, 255)), (83, 88, (240, 240, 240, 255))):
    d.line((fx, fy + 3, 83, 100), fill=(70, 110, 60, 255), width=1)
    d.ellipse((fx - 3, fy - 3, fx + 3, fy + 3), fill=c, outline=OUT)
im.save(os.path.join(D, 'Headstone.png'))
print('ok')
