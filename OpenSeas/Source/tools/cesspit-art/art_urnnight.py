# Round 80 of the perfect cesspit: the drowned garden at night. When the light from far above goes out, the weed in the
# urns stops leaning and puts out pale flowers at the tip of every strand, open only in the dark, glowing faintly.
#   python art_urnnight.py "<...>/Textures/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
base = Image.open(os.path.join(D, 'GardenUrn.png')).convert('RGBA')
tips = [(21, 6), (44, 12), (51, 18), (74, 6), (81, 12), (104, 18)]     # the strands' tips (found from the day art)
glow = Image.new('RGBA', base.size, (0, 0, 0, 0))
gd = ImageDraw.Draw(glow)
for x, y in tips: gd.ellipse((x - 12, y - 12, x + 12, y + 12), fill=(220, 240, 255, 120))
glow = glow.filter(ImageFilter.GaussianBlur(6))
out = Image.new('RGBA', base.size, (0, 0, 0, 0))
out.alpha_composite(glow)
out.alpha_composite(base)
d = ImageDraw.Draw(out)
for x, y in tips:
    # a trumpet flower opened at the tip: five pale petals, a yellow throat
    for dx, dy in ((0, -5), (5, -1), (3, 4), (-3, 4), (-5, -1)):
        d.ellipse((x + dx - 3, y + dy - 3, x + dx + 3, y + dy + 3), fill=(240, 246, 255, 255), outline=(180, 190, 210, 255))
    d.ellipse((x - 2, y - 2, x + 2, y + 2), fill=(250, 230, 140, 255))
out.save(os.path.join(D, 'GardenUrnBloom.png'))
print('ok')
