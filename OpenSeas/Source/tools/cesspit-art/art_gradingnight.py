# Round 77 of the perfect cesspit: the egg orchard's packing shed at night. Candling is done in the dark: an egg is held
# on the candling lamp, lit right through, and you can see what is curled up in it. It moves.
#   python art_gradingnight.py "<...>/Textures/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
base = Image.open(os.path.join(D, 'GradingTable.png')).convert('RGBA')
cx, cy = 29, 87                                          # the candling lamp's hole
glow = Image.new('RGBA', base.size, (0, 0, 0, 0))
ImageDraw.Draw(glow).ellipse((cx - 34, cy - 40, cx + 34, cy + 30), fill=(255, 190, 110, 150))
glow = glow.filter(ImageFilter.GaussianBlur(12))
out = Image.new('RGBA', base.size, (0, 0, 0, 0))
out.alpha_composite(base)
out.alpha_composite(glow)
d = ImageDraw.Draw(out)
# the egg held on the lamp, lit through: amber, its shell bright at the rim
d.ellipse((cx - 9, cy - 22, cx + 9, cy + 2), fill=(255, 170, 80, 235), outline=(255, 236, 190, 255))
# what is curled up in it: a dark comma, an eye
d.arc((cx - 6, cy - 17, cx + 5, cy - 3), 40, 330, fill=(110, 50, 30, 255), width=3)
d.ellipse((cx - 2, cy - 14, cx + 1, cy - 11), fill=(60, 20, 10, 255))
out.save(os.path.join(D, 'GradingTableLit.png'))
print('ok')
