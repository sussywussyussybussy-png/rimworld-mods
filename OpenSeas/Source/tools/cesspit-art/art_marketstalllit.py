# Round 145 of the perfect cesspit: MarketStallLit.png, the market stall at night: a naphtha flare hung at each end of
# the awning, roaring, its light thrown hot and yellow over the boxes of fruit. Made from MarketStall.png (run
# art_marketstall.py first).
#   python art_marketstalllit.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = sys.argv[1]
im = Image.open(os.path.join(D, 'MarketStall.png')).convert('RGBA')
px = im.load()
W, H = im.size
flares = ((56, 66), (200, 66))
for y in range(H):
    for x in range(W):
        r, g, b, a = px[x, y]
        if a == 0: continue
        k = max(max(0.0, 1.0 - math.hypot(x - fx, (y - fy) * 1.3) / 120.0) for (fx, fy) in flares)
        f = 0.5 + 0.8 * k
        px[x, y] = (min(255, int(r * f + 50 * k)), min(255, int(g * f + 30 * k)), min(255, int(b * f * 0.8)), a)
d = ImageDraw.Draw(im)
OUT = (34, 30, 30, 255)
for (fx, fy) in flares:
    d.line((fx, fy - 14, fx, fy - 4), fill=OUT, width=2)                                   # the hook
    d.ellipse((fx - 5, fy - 6, fx + 5, fy + 2), fill=(90, 80, 70, 255), outline=OUT)       # the flare's pot
    d.polygon([(fx - 4, fy + 1), (fx + 4, fy + 1), (fx + 2, fy + 12), (fx, fy + 16), (fx - 2, fy + 12)], fill=(255, 200, 70, 255))   # the flame
    d.polygon([(fx - 2, fy + 2), (fx + 2, fy + 2), (fx, fy + 10)], fill=(255, 246, 200, 255))
im.save(os.path.join(D, 'MarketStallLit.png'))
print('ok')
