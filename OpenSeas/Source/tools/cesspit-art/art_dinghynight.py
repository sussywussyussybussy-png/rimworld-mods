# Round 75 of the perfect cesspit: the ship graveyard at night. In every row of laid-out rowing boats a lantern has been
# lit at the bow of some of them, the way boats show a light at anchor, so that nobody runs them down in the dark.
#   python art_dinghynight.py "<...>/Textures/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
base = Image.open(os.path.join(D, 'SunkDinghy.png')).convert('RGBA')
w, h = base.size
cx, cy = w // 2, 46                                        # the lantern, at the bow
glow = Image.new('RGBA', base.size, (0, 0, 0, 0))
ImageDraw.Draw(glow).ellipse((cx - 44, cy - 44, cx + 44, cy + 44), fill=(255, 210, 110, 140))
glow = glow.filter(ImageFilter.GaussianBlur(14))
out = Image.new('RGBA', base.size, (0, 0, 0, 0))
out.alpha_composite(base)
out.alpha_composite(glow)
d = ImageDraw.Draw(out)
d.line((cx, cy - 20, cx, cy - 10), fill=(40, 34, 30, 255), width=2)            # its bail
d.rectangle((cx - 8, cy - 10, cx + 8, cy + 12), fill=(40, 34, 30, 255))        # its frame
d.rectangle((cx - 6, cy - 8, cx + 6, cy + 10), fill=(255, 226, 140, 255))      # its glass, lit
d.ellipse((cx - 3, cy - 3, cx + 3, cy + 5), fill=(255, 250, 220, 255))         # the flame
d.polygon([(cx - 10, cy - 10), (cx + 10, cy - 10), (cx, cy - 18)], fill=(40, 34, 30, 255))   # its cap
out.save(os.path.join(D, 'SunkDinghyLit.png'))
print('ok')
