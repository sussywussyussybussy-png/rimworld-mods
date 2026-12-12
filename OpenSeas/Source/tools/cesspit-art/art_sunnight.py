# Round 70 of the perfect cesspit: the planet walk's sun at night. At dusk the gilt globe lights from inside, the way it did
# for the evening show, and throws its light down the path to the planets.
#   python art_sunnight.py "<...>/Textures/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
base = Image.open(os.path.join(D, 'PlanetSun.png')).convert('RGBA')
px = base.load()
w, h = base.size
for y in range(h):                                           # the gilt: warmer and brighter, as if lit from inside
    for x in range(w):
        r, g, b, a = px[x, y]
        if a > 200 and r > 200 and 150 < g < 215 and b < 120: px[x, y] = (255, min(255, g + 30), min(255, b + 40), a)
glow = Image.new('RGBA', base.size, (0, 0, 0, 0))
ImageDraw.Draw(glow).ellipse((22, 22, 106, 106), fill=(255, 220, 120, 170))
glow = glow.filter(ImageFilter.GaussianBlur(10))
out = base.copy()
out.alpha_composite(glow)
core = Image.new('RGBA', base.size, (0, 0, 0, 0))
ImageDraw.Draw(core).ellipse((44, 44, 84, 84), fill=(255, 250, 220, 150))
out.alpha_composite(core.filter(ImageFilter.GaussianBlur(6)))
out.save(os.path.join(D, 'PlanetSunLit.png'))
print('ok')
