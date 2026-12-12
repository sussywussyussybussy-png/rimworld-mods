# Round 117 of the perfect cesspit: ParlourGrateLit.png, the terraced house's parlour fire at night, lit at last: flames
# behind the bars of the grate, the coals glowing red, the firelight on the tiles and the china on the mantelpiece.
# Drawn over the day grate (staged ParlourGrate.png).
#   python art_parlourfire.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, random
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
random.seed(117)
day = Image.open(os.path.join(D, 'ParlourGrate.png')).convert('RGBA')
glow = Image.new('RGBA', day.size, (0, 0, 0, 0))
g = ImageDraw.Draw(glow)
g.ellipse((20, 30, 108, 118), fill=(255, 170, 80, 110))
glow = glow.filter(ImageFilter.GaussianBlur(8))
out = Image.alpha_composite(day, glow)
d = ImageDraw.Draw(out)
d.rectangle((40, 46, 88, 104), fill=(46, 30, 26, 255))                    # the back of the grate, lit
for k in range(7):                                                         # the flames
    x = 44 + k * 6 + random.randint(-1, 1)
    top = random.randint(50, 62)
    d.polygon([(x - 4, 100), (x + 4, 100), (x + 1, top)], fill=(240, 120, 40, 255))
    d.polygon([(x - 2, 100), (x + 2, 100), (x, top + 12)], fill=(255, 210, 90, 255))
d.rectangle((44, 92, 84, 102), fill=(200, 60, 30, 255))                    # the coals
for k in range(10): x = random.randint(45, 82); d.ellipse((x, 93, x + 4, 97), fill=(255, 150, 60, 255))
for x in range(46, 86, 6): d.line((x, 70, x, 102), fill=(30, 28, 30, 255), width=3)   # the bars, in front
d.line((44, 70, 86, 70), fill=(30, 28, 30, 255), width=3)
out.save(os.path.join(D, 'ParlourGrateLit.png'))
print('ok')
