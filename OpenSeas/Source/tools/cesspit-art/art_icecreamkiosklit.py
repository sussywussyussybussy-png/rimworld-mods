# Round 146 of the perfect cesspit: IceCreamKioskLit.png, the ice-cream kiosk at night, the seaside illuminations: a
# string of coloured bulbs along the awning's edge and down both sides, the window lit from inside. Made from
# IceCreamKiosk.png.
#   python art_icecreamkiosklit.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = sys.argv[1]
im = Image.open(os.path.join(D, 'IceCreamKiosk.png')).convert('RGBA')
px = im.load()
for y in range(128):
    for x in range(128):
        r, g, b, a = px[x, y]
        if a == 0: continue
        if 24 <= x <= 104 and 50 <= y <= 92 and 120 <= a <= 160:                                    # the window glass (half clear)
            px[x, y] = (255, 236, 190, 255)
        else:
            px[x, y] = (int(r * 0.7), int(g * 0.7), int(b * 0.75), a)                                   # the rest in the dusk
d = ImageDraw.Draw(im)
cols = [(255, 70, 70, 255), (255, 220, 70, 255), (90, 210, 110, 255), (80, 150, 255, 255), (255, 120, 220, 255)]
pts = [(x, 44) for x in range(12, 120, 9)] + [(14, y) for y in range(54, 118, 10)] + [(114, y) for y in range(54, 118, 10)]
for i, (x, y) in enumerate(pts):
    d.ellipse((x - 3, y - 3, x + 3, y + 3), fill=cols[i % len(cols)], outline=(30, 26, 26, 255))
    d.point((x - 1, y - 1), fill=(255, 255, 255, 255))
d.line((10, 41, 118, 41), fill=(30, 26, 26, 255), width=1)                                                # the flex
im.save(os.path.join(D, 'IceCreamKioskLit.png'))
print('ok')
