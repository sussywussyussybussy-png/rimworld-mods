# Round 141 of the perfect cesspit: VacancyCardLit.png, the boarding-house window at night: the lamp lit in the front
# room behind the lace, the glass gone warm amber, the card black against it. Made from VacancyCard.png (run
# art_vacancycard.py first): the dark glass turned to lamplight, brighter towards the middle.
#   python art_vacancycardlit.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image

D = sys.argv[1]
im = Image.open(os.path.join(D, 'VacancyCard.png')).convert('RGBA')
px = im.load()
for y in range(128):
    for x in range(128):
        r, g, b, a = px[x, y]
        if (r, g, b) == (70, 96, 120):                                  # the glass
            k = max(0.0, 1.0 - math.hypot(x - 64, y - 60) / 60.0)
            px[x, y] = (int(214 + 40 * k), int(150 + 60 * k), int(70 + 40 * k), 255)
        elif 18 <= x <= 110 and 22 <= y <= 92 and (r, g, b) in ((245, 243, 235), (205, 200, 190)):   # the lace, lit through
            px[x, y] = (255, 236, 196, 255) if (r, g, b) == (245, 243, 235) else (226, 196, 150, 255)
im.save(os.path.join(D, 'VacancyCardLit.png'))
print('ok')
