# Round 73 of the perfect cesspit: the drowned kitchen at night. The fire under the great stockpot is stoked up by
# nobody, and the pot comes to a rolling boil: the brick ring glowing orange, the broth heaving, the steam thick.
#   python art_stockpotnight.py "<...>/Textures/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
base = Image.open(os.path.join(D, 'StockPot.png')).convert('RGBA')
w, h = base.size
fire = Image.new('RGBA', base.size, (0, 0, 0, 0))
ImageDraw.Draw(fire).ellipse((6, 20, 122, 124), fill=(255, 130, 40, 200))
fire = fire.filter(ImageFilter.GaussianBlur(8))
out = Image.new('RGBA', base.size, (0, 0, 0, 0))
out.alpha_composite(fire)
out.alpha_composite(base)
d = ImageDraw.Draw(out)
# the broth at a rolling boil: bubbles breaking all over it
for x, y, r in ((40, 50, 5), (58, 44, 4), (84, 52, 6), (70, 66, 4), (46, 74, 5), (88, 74, 4), (60, 84, 5), (34, 62, 3), (94, 62, 3)):
    d.ellipse((x - r, y - r, x + r, y + r), fill=(176, 120, 60, 255), outline=(230, 190, 130, 255))
    d.arc((x - r + 1, y - r + 1, x + r - 1, y + r - 1), 200, 300, fill=(255, 230, 180, 255))
# the glow of the fire showing under the pot's rim, low down
d.arc((16, 70, 112, 122), 20, 160, fill=(255, 170, 60, 255), width=3)
# thick steam rising over the top
steam = Image.new('RGBA', base.size, (0, 0, 0, 0))
sd = ImageDraw.Draw(steam)
for x, y, r in ((40, 10, 9), (58, 6, 11), (78, 9, 10), (96, 14, 8), (50, 22, 7), (72, 20, 8)):
    sd.ellipse((x - r, y - r, x + r, y + r), fill=(235, 235, 240, 150))
out.alpha_composite(steam.filter(ImageFilter.GaussianBlur(3)))
out.save(os.path.join(D, 'StockPotBoiling.png'))
print('ok')
