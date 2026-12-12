# Round 68 of the perfect cesspit: the chemist's at night. Every spirit lamp on the retort bench is lit, blue, and
# whatever is in the glass has come to the boil and glows: the retort green, the flask paler, the receiver amber.
#   python art_retortnight.py "<...>/Textures/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]

def halo(size, cx, cy, r, col, alpha):
    g = Image.new('RGBA', size, (0, 0, 0, 0))
    ImageDraw.Draw(g).ellipse((cx - r, cy - r, cx + r, cy + r), fill=col + (alpha,))
    return g.filter(ImageFilter.GaussianBlur(r / 3))

base = Image.open(os.path.join(D, 'RetortBench.png')).convert('RGBA')
px = base.load()
w, h = base.size
MAP = [((180, 220, 199), (150, 255, 170, 235)),                                       # the retort, glowing green
       ((120, 199, 120), (200, 255, 150, 235)),                                       # the flask, paler
       ((199, 160, 90), (255, 196, 80, 235))]                                         # the receiver, amber
for y in range(h):
    for x in range(w):
        r, g, b, a = px[x, y]
        if a < 120: continue
        for src, dst in MAP:
            if abs(r - src[0]) + abs(g - src[1]) + abs(b - src[2]) < 40: px[x, y] = dst; break
out = Image.new('RGBA', base.size, (0, 0, 0, 0))
out.alpha_composite(halo(base.size, 32, 40, 28, (120, 255, 150), 110))
out.alpha_composite(halo(base.size, 68, 52, 16, (200, 255, 150), 90))
out.alpha_composite(halo(base.size, 98, 54, 16, (255, 190, 90), 90))
out.alpha_composite(base)
d = ImageDraw.Draw(out)
for cx in (30, 68, 98):                                                              # the spirit lamps, burning blue
    d.ellipse((cx - 5, 64, cx + 5, 70), fill=(60, 60, 70, 255))
    d.polygon([(cx - 3, 64), (cx, 56), (cx + 3, 64)], fill=(110, 170, 255, 255))
    d.polygon([(cx - 1, 64), (cx, 59), (cx + 1, 64)], fill=(220, 240, 255, 255))
for x, y, r in ((22, 36, 2), (30, 28, 3), (38, 42, 2), (34, 20, 2), (66, 48, 2), (70, 42, 1.5)):   # bubbles
    d.ellipse((x - r, y - r, x + r, y + r), outline=(240, 255, 245, 255), width=1)
out.save(os.path.join(D, 'RetortBenchLit.png'))
print('ok')
