# Round 81 of the perfect cesspit: the field of bells at night. In some of the bells a light comes on behind the
# portholes, yellow, as if somebody inside had lit a lamp, and at one porthole there is a face.
#   python art_bellnight.py "<...>/Textures/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
base = Image.open(os.path.join(D, 'UprightBell.png')).convert('RGBA')
holes = [(48, 73), (80, 73)]
glow = Image.new('RGBA', base.size, (0, 0, 0, 0))
gd = ImageDraw.Draw(glow)
for x, y in holes: gd.ellipse((x - 16, y - 16, x + 16, y + 16), fill=(255, 220, 120, 130))
glow = glow.filter(ImageFilter.GaussianBlur(7))
out = Image.new('RGBA', base.size, (0, 0, 0, 0))
out.alpha_composite(base)
out.alpha_composite(glow)
d = ImageDraw.Draw(out)
for x, y in holes: d.ellipse((x - 6, y - 6, x + 6, y + 6), fill=(255, 226, 140, 255), outline=(60, 40, 20, 255))
# the face at the right-hand porthole: a pale oval, two dark eyes
x, y = holes[1]
d.ellipse((x - 5, y - 6, x + 5, y + 7), fill=(214, 200, 182, 255))
d.ellipse((x - 4, y - 2, x - 1, y + 1), fill=(20, 14, 14, 255)); d.ellipse((x + 1, y - 2, x + 4, y + 1), fill=(20, 14, 14, 255))
out.save(os.path.join(D, 'UprightBellLit.png'))
print('ok')
