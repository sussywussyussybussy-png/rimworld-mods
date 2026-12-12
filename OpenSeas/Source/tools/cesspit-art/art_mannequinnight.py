# Round 67 of the perfect cesspit: the department store at night. The dummies step down off their stands and go
# walking in the aisles; the stands are left bare, the price tickets on the floor, a few wet footprints going away.
#   python art_mannequinnight.py "<...>/Textures/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = sys.argv[1]
base = Image.open(os.path.join(D, 'Mannequin.png')).convert('RGBA')
px = base.load()
w, h = base.size
for y in range(0, 97):
    for x in range(w): px[x, y] = (0, 0, 0, 0)
d = ImageDraw.Draw(base)
WOOD = (122, 78, 40, 255)
d.rectangle((62, 18, 66, 100), fill=WOOD)                                          # the bare pole
d.ellipse((56, 6, 72, 16), fill=WOOD, outline=(70, 46, 24, 255))                  # its turned knob
d.polygon([(90, 112), (104, 108), (106, 116), (92, 120)], fill=(230, 226, 206, 255), outline=(120, 110, 90, 255))   # the ticket, fallen
for i, (x, y) in enumerate(((78, 100), (86, 90), (96, 82), (104, 70), (114, 62))):   # wet footprints, going away
    d.ellipse((x, y, x + 5, y + 8), fill=(120, 150, 170, 150 - i * 20))
base.save(os.path.join(D, 'MannequinGone.png'))
print('ok')
