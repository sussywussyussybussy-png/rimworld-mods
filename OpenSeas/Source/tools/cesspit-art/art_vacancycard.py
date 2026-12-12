# Round 137 of the perfect cesspit: VacancyCard.png, a seaside boarding house's front window: lace curtains looped
# back, a china shepherdess on the sill and the card propped against the glass, VACANCIES in red. 128x128, in the cesspit
# features' flat style. (Letters drawn as blocky strokes so they read at any size.)
#   python art_vacancycard.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = sys.argv[1]
OUT = (34, 30, 30, 255)
im = Image.new('RGBA', (128, 128), (0, 0, 0, 0))
d = ImageDraw.Draw(im)
# the bay: its frame, the glass, the lace curtains looped back either side
d.rectangle((10, 14, 118, 112), fill=(236, 232, 220, 255), outline=OUT, width=4)
d.rectangle((18, 22, 110, 92), fill=(70, 96, 120, 255), outline=OUT, width=2)
for (x0, x1) in ((18, 40), (88, 110)):
    d.rectangle((x0, 22, x1, 92), fill=(245, 243, 235, 255), outline=(180, 175, 165, 255), width=1)
    for y in range(28, 90, 6):
        for x in range(x0 + 3, x1 - 2, 6): d.ellipse((x, y, x + 3, y + 3), outline=(205, 200, 190, 255))
d.line((64, 22, 64, 92), fill=OUT, width=2)                                               # the glazing bar
# the sill
d.rectangle((14, 92, 114, 104), fill=(200, 190, 170, 255), outline=OUT, width=2)
# the card, propped up
d.rectangle((38, 52, 92, 74), fill=(250, 248, 240, 255), outline=OUT, width=2)
red = (190, 40, 40, 255)
x = 42
for ch in 'VACANCIES':
    # tiny blocky letters, 4 px wide
    if ch == 'V': d.line((x, 58, x + 2, 68), fill=red, width=1); d.line((x + 2, 68, x + 4, 58), fill=red, width=1)
    elif ch == 'A': d.line((x, 68, x + 2, 58), fill=red, width=1); d.line((x + 2, 58, x + 4, 68), fill=red, width=1); d.line((x + 1, 64, x + 3, 64), fill=red)
    elif ch == 'C': d.line((x + 4, 58, x, 58), fill=red); d.line((x, 58, x, 68), fill=red); d.line((x, 68, x + 4, 68), fill=red)
    elif ch == 'N': d.line((x, 68, x, 58), fill=red); d.line((x, 58, x + 4, 68), fill=red); d.line((x + 4, 68, x + 4, 58), fill=red)
    elif ch == 'I': d.line((x + 2, 58, x + 2, 68), fill=red)
    elif ch == 'E': d.line((x, 58, x, 68), fill=red); d.line((x, 58, x + 4, 58), fill=red); d.line((x, 63, x + 3, 63), fill=red); d.line((x, 68, x + 4, 68), fill=red)
    elif ch == 'S': d.line((x + 4, 58, x, 58), fill=red); d.line((x, 58, x, 63), fill=red); d.line((x, 63, x + 4, 63), fill=red); d.line((x + 4, 63, x + 4, 68), fill=red); d.line((x + 4, 68, x, 68), fill=red)
    x += 4 if ch == 'I' else 5
# a china shepherdess on the sill
d.ellipse((96, 82, 104, 90), fill=(245, 240, 235, 255), outline=OUT)
d.polygon([(94, 100), (106, 100), (100, 88)], fill=(170, 200, 230, 255), outline=OUT)
im.save(os.path.join(D, 'VacancyCard.png'))
print('ok')
