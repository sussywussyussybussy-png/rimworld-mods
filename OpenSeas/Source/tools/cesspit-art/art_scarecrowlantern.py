# Round 152 of the perfect cesspit: ScarecrowLantern.png, the scarecrow at night: its turnip head hollowed out and a
# candle lit inside it, a turnip lantern, so the kind face somebody drew on it with a burnt stick shines out through
# the cut eyes and mouth. Made from Scarecrow.png: the head turned to a glowing orange rind, the face's dark marks to
# candlelight, the rest of it in the dusk.
#   python art_scarecrowlantern.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image

D = sys.argv[1]
im = Image.open(os.path.join(D, 'Scarecrow.png')).convert('RGBA')
px = im.load()
HX, HY = 64, 32
for y in range(128):
    for x in range(128):
        r, g, b, a = px[x, y]
        if a == 0: continue
        dd = math.hypot(x - HX, y - HY)
        if dd < 13.5 and r > 180 and g > 170:                                   # the rind, lit through
            k = max(0.0, 1.0 - dd / 13.5)
            px[x, y] = (255, int(150 + 70 * k), int(50 + 60 * k), a)
        elif dd < 10 and r < 90 and g < 90:                                     # the cut eyes and mouth: the candle
            px[x, y] = (255, 244, 190, a)
        else:
            px[x, y] = (int(r * 0.62), int(g * 0.62), int(b * 0.7), a)          # the coat and the sticks in the dusk
im.save(os.path.join(D, 'ScarecrowLantern.png'))
print('ok')
