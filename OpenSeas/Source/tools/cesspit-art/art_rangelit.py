# Round 118 of the perfect cesspit: KitchenRangeLit.png, the kitchen range at night with its fire drawn up: the firebox
# door open on the flames, the hotplates glowing at their rims, the firelight across the rag rug. Drawn over the day
# range (staged KitchenRange.png).
#   python art_rangelit.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, random
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
random.seed(118)
day = Image.open(os.path.join(D, 'KitchenRange.png')).convert('RGBA')
glow = Image.new('RGBA', day.size, (0, 0, 0, 0))
g = ImageDraw.Draw(glow)
g.ellipse((50, 50, 124, 126), fill=(255, 160, 70, 120))                    # the firelight, down over the rug
glow = glow.filter(ImageFilter.GaussianBlur(9))
out = Image.alpha_composite(day, glow)
d = ImageDraw.Draw(out)
d.rectangle((63, 57, 112, 77), fill=(60, 24, 16, 255))                      # the firebox, its door open
for k in range(8):                                                           # the flames
    x = 66 + k * 6 + random.randint(-1, 1)
    top = random.randint(59, 66)
    d.polygon([(x - 3, 76), (x + 3, 76), (x, top)], fill=(240, 120, 40, 255))
    d.polygon([(x - 1, 76), (x + 1, 76), (x, top + 6)], fill=(255, 215, 100, 255))
d.rectangle((63, 73, 112, 77), fill=(210, 70, 30, 255))                     # the coals
for (cx, cy, r) in ((78, 31, 10), (101, 32, 8)):                             # the hotplates, red at the rims
    d.ellipse((cx - r - 1, cy - r - 1, cx + r + 1, cy + r + 1), outline=(220, 80, 40, 255), width=2)
out.save(os.path.join(D, 'KitchenRangeLit.png'))
print('ok')
