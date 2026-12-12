# Round 65 of the perfect cesspit: the umbrella stand at night. At dusk the lost umbrellas go out (it must be raining
# somewhere up there) and only a walking stick is left in the stand; at dawn they are all back, every one wet.
#   python art_umbrellanight.py "<...>/Textures/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = sys.argv[1]
base = Image.open(os.path.join(D, 'UmbrellaStand.png')).convert('RGBA')
px = base.load()
w, h = base.size
top = None
for y in range(h):                                           # the stand's rim: the first row that is mostly the stand's grey
    row = [px[x, y] for x in range(w)]
    grey = sum(1 for r, g, b, a in row if a > 200 and abs(r - g) < 12 and abs(g - b) < 16 and r > 110)
    if grey > 30: top = y; break
top = top or 64
for y in range(0, top - 3):
    for x in range(w): px[x, y] = (0, 0, 0, 0)
d = ImageDraw.Draw(base)
d.rectangle((36, top - 6, 92, top + 2), fill=(28, 28, 34, 255), outline=(40, 40, 46, 255))    # the open mouth of the stand
d.line((70, top - 2, 76, 26), fill=(96, 62, 36, 255), width=4)                                    # the walking stick left behind
d.arc((70, 16, 90, 36), 180, 360, fill=(96, 62, 36, 255), width=4)
d.rectangle((78, 40, 86, 46), fill=(220, 196, 120, 255), outline=(120, 100, 60, 255))            # its tag
for x, y in ((48, top - 10), (58, top - 14), (44, top - 18)): d.ellipse((x, y, x + 3, y + 5), fill=(150, 190, 220, 200))   # the last drips
base.save(os.path.join(D, 'UmbrellaStandEmpty.png'))
print('ok', top)
