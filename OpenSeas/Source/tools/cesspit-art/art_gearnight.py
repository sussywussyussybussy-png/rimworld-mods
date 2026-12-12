# Round 78 of the perfect cesspit: the drowned clockworks at night. In the dark the great wheels' jewels show: the ruby
# at the arbor and the rubies set round the rim glow like coals.
#   python art_gearnight.py "<...>/Textures/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
base = Image.open(os.path.join(D, 'GearWheel.png')).convert('RGBA')
w, h = base.size
c = w / 2.0
jewels = [(c, c, 7)] + [(c + 34 * math.cos(math.radians(a)), c + 34 * math.sin(math.radians(a)), 4) for a in range(-90, 270, 72)]
glow = Image.new('RGBA', base.size, (0, 0, 0, 0))
gd = ImageDraw.Draw(glow)
for x, y, r in jewels: gd.ellipse((x - r * 3, y - r * 3, x + r * 3, y + r * 3), fill=(255, 60, 70, 140))
glow = glow.filter(ImageFilter.GaussianBlur(6))
out = Image.new('RGBA', base.size, (0, 0, 0, 0))
out.alpha_composite(base)
out.alpha_composite(glow)
d = ImageDraw.Draw(out)
for x, y, r in jewels:
    d.ellipse((x - r, y - r, x + r, y + r), fill=(220, 30, 50, 255), outline=(120, 10, 20, 255))
    d.ellipse((x - r / 2.5 - 1, y - r / 2.5 - 1, x - r / 2.5 + 1, y - r / 2.5 + 1), fill=(255, 210, 210, 255))
out.save(os.path.join(D, 'GearWheelJewelled.png'))
print('ok')
