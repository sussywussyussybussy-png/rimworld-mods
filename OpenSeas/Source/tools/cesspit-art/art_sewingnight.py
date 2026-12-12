# Round 66 of the perfect cesspit: the tailor's at night. The sewing machines run by themselves after dark, each under
# its little work lamp, and by morning there is a waistcoat finished and folded beside every one.
#   python art_sewingnight.py "<...>/Textures/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]

def halo(size, cx, cy, rx, ry, col, alpha):
    g = Image.new('RGBA', size, (0, 0, 0, 0))
    ImageDraw.Draw(g).ellipse((cx - rx, cy - ry, cx + rx, cy + ry), fill=col + (alpha,))
    return g.filter(ImageFilter.GaussianBlur(min(rx, ry) / 2.5))

base = Image.open(os.path.join(D, 'SewingMachine.png')).convert('RGBA')
out = Image.new('RGBA', base.size, (0, 0, 0, 0))
out.alpha_composite(halo(base.size, 46, 64, 34, 18, (255, 226, 150), 150))
out.alpha_composite(base)
out.alpha_composite(halo(base.size, 42, 58, 22, 10, (255, 236, 170), 110))      # the pool of light on the cloth, over the machine
d = ImageDraw.Draw(out)
# the work lamp: a clamp on the table's edge, a gooseneck, a green shade over the needle
d.rectangle((8, 62, 14, 72), fill=(60, 60, 66, 255))
d.line([(11, 62), (11, 34), (18, 24), (28, 22)], fill=(60, 60, 66, 255), width=3)
d.polygon([(22, 18), (40, 18), (44, 30), (18, 30)], fill=(40, 110, 70, 255), outline=(24, 60, 40, 255))
d.ellipse((24, 26, 38, 34), fill=(255, 246, 200, 255))
# the light on the cloth under the foot, and the stitches running
d.line([(36, 60), (60, 60)], fill=(255, 250, 220, 255), width=1)
for x in range(30, 66, 4): d.line([(x, 63), (x + 2, 63)], fill=(250, 230, 150, 255), width=1)
# a waistcoat finished and folded beside it
d.rectangle((88, 56, 114, 66), fill=(70, 80, 120, 255), outline=(30, 34, 54, 255))
d.line([(101, 56), (101, 66)], fill=(30, 34, 54, 255), width=1)
for y in (58, 61, 64): d.point((103, y), fill=(220, 190, 90, 255))
out.save(os.path.join(D, 'SewingMachineLit.png'))
print('ok')
