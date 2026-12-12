# Round 144 of the perfect cesspit: PlaybillHoardingLit.png, the playbill hoarding at night: a gas lamp on a bracket
# over the middle post lit, its light falling warm across the bills, brightest under the lamp. Made from
# PlaybillHoarding.png (run art_playbillhoarding.py first).
#   python art_playbillhoardinglit.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = sys.argv[1]
im = Image.open(os.path.join(D, 'PlaybillHoarding.png')).convert('RGBA')
px = im.load()
W, H = im.size
for y in range(H):
    for x in range(W):
        r, g, b, a = px[x, y]
        if a == 0: continue
        k = max(0.0, 1.0 - math.hypot((x - 128) / 1.6, y - 20) / 95.0)        # the pool of lamplight
        f = 0.55 + 0.75 * k
        px[x, y] = (min(255, int(r * f + 40 * k)), min(255, int(g * f + 26 * k)), min(255, int(b * f * 0.9)), a)
d = ImageDraw.Draw(im)
OUT = (34, 30, 30, 255)
d.line((128, 18, 128, 8), fill=OUT, width=3)                                    # the bracket
d.line((128, 8, 140, 8), fill=OUT, width=3)
d.polygon([(134, 8), (146, 8), (143, 20), (137, 20)], fill=(255, 226, 150, 255), outline=OUT)   # the lamp, lit
d.ellipse((136, 12, 144, 18), fill=(255, 250, 220, 255))
im.save(os.path.join(D, 'PlaybillHoardingLit.png'))
print('ok')
