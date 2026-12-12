# Round 61 of the perfect cesspit: the pawnshop's night. Pawnbrokers kept late hours (Saturday night, before the
# wages were gone), and the drowned one still does: at night a lantern is lit on the bracket and the three balls,
# green by day, shine gold, as if somebody had been out with the polish.
#   python art_nightlit3.py "<...>/Textures/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]

def halo(size, cx, cy, r, col, alpha):
    g = Image.new('RGBA', size, (0, 0, 0, 0))
    ImageDraw.Draw(g).ellipse((cx - r, cy - r, cx + r, cy + r), fill=col + (alpha,))
    return g.filter(ImageFilter.GaussianBlur(r / 3))

base = Image.open(os.path.join(D, 'ThreeBalls.png')).convert('RGBA')
px = base.load()
w, h = base.size
for y in range(h):
    for x in range(w):
        r, g, b, a = px[x, y]
        if a > 0 and g > r + 15 and g > b + 15:                       # the verdigris: polished back to brass, lit warm
            lum = (r + g + b) / 3.0
            k = min(1.0, lum / 150.0)
            px[x, y] = (int(150 + 105 * k), int(110 + 100 * k), int(30 + 60 * k), a)
out = Image.new('RGBA', base.size, (0, 0, 0, 0))
for cx, cy in ((38, 50), (90, 50), (64, 94)): out.alpha_composite(halo(base.size, cx, cy, 24, (255, 200, 90), 110))
out.alpha_composite(halo(base.size, 20, 30, 16, (255, 220, 120), 170))
out.alpha_composite(base)
d = ImageDraw.Draw(out)
d.line((20, 14, 20, 20), fill=(40, 40, 44, 255), width=2)            # the lantern on its hook
d.rectangle((15, 20, 25, 36), fill=(255, 226, 140, 255), outline=(40, 40, 44, 255), width=2)
d.rectangle((18, 24, 22, 32), fill=(255, 250, 220, 255))
d.polygon([(13, 20), (27, 20), (20, 15)], fill=(40, 40, 44, 255))
for cx, cy in ((34, 45), (86, 45), (60, 89)): d.ellipse((cx - 3, cy - 2, cx + 3, cy + 2), fill=(255, 252, 230, 255))   # the shine
out.save(os.path.join(D, 'ThreeBallsLit.png'))
print('ok')
