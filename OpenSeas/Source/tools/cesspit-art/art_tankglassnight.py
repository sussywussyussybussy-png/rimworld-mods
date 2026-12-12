# Round 74 of the perfect cesspit: the aquarium after hours. The tanks' lamps are on behind the glass, the water lit
# green-blue, and against the glass a fish asleep, as fish sleep, still, with its eyes open.
#   python art_tankglassnight.py "<...>/Textures/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
base = Image.open(os.path.join(D, 'TankGlass.png')).convert('RGBA')
px = base.load()
w, h = base.size
for y in range(h):                                        # the glass, lit from behind
    for x in range(w):
        r, g, b, a = px[x, y]
        if a > 80 and abs(r - 150) < 12 and abs(g - 199) < 12 and abs(b - 197) < 12:        # the glass, (150,199,197) at 110
            t = 1.0 - abs(y - 61) / 40.0
            px[x, y] = (int(120 + 70 * t), int(220 + 35 * t), int(215 + 35 * t), 235)
glow = Image.new('RGBA', base.size, (0, 0, 0, 0))
ImageDraw.Draw(glow).rectangle((4, 30, 124, 92), fill=(120, 240, 230, 120))
glow = glow.filter(ImageFilter.GaussianBlur(9))
out = Image.new('RGBA', base.size, (0, 0, 0, 0))
out.alpha_composite(glow)
out.alpha_composite(base)
d = ImageDraw.Draw(out)
# a fish asleep against the glass: a dark silhouette, its eye open
d.ellipse((58, 50, 92, 70), fill=(40, 70, 80, 230))
d.polygon([(58, 60), (46, 51), (46, 69)], fill=(40, 70, 80, 230))
d.ellipse((82, 56, 86, 60), fill=(230, 240, 220, 255))
for x, y in ((98, 44), (102, 38), (97, 34)): d.ellipse((x, y, x + 3, y + 3), outline=(230, 255, 250, 255))   # its breath
out.save(os.path.join(D, 'TankGlassLit.png'))
print('ok')
