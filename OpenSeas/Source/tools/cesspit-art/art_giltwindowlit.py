# Round 148 of the perfect cesspit: GiltWindowLit.png, the office window at night with a clerk working late: a green-
# shaded lamp lit somewhere inside, the clear glass gone warm behind the gilt letters (lit from behind they
# show black), the frosted half glowing. Made from GiltWindow.png.
#   python art_giltwindowlit.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image

D = sys.argv[1]
im = Image.open(os.path.join(D, 'GiltWindow.png')).convert('RGBA')
px = im.load()
for y in range(128):
    for x in range(128):
        r, g, b, a = px[x, y]
        if a == 0: continue
        k = max(0.0, 1.0 - math.hypot(x - 84, y - 78) / 80.0)
        if (r, g, b) == (64, 88, 108):                                         # the clear glass: lamplight behind it
            px[x, y] = (int(150 + 90 * k), int(130 + 70 * k), int(70 + 30 * k), a)
        elif (r, g, b) in ((196, 206, 210), (182, 192, 198)):                  # the frosted half, glowing
            px[x, y] = (int(220 + 30 * k), int(214 + 26 * k), int(170 + 20 * k), a)
        elif (r, g, b) in ((110, 40, 40), (86, 30, 30)):                       # the curtain, lit through
            px[x, y] = (min(255, r + 60), g + 20, b + 10, a)
        elif (r, g, b) == (222, 184, 82) and 20 <= y <= 64:                    # the letters, black against the light
            px[x, y] = (62, 44, 26, a)
        elif (r, g, b) == (160, 120, 40) and 20 <= y <= 64:
            px[x, y] = (110, 80, 36, a)
        elif (r, g, b) in ((60, 44, 36), (34, 30, 30)):
            pass
        else:
            px[x, y] = (r, g, b, a)
im.save(os.path.join(D, 'GiltWindowLit.png'))
print('ok')
