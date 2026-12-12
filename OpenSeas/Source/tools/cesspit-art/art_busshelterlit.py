# Round 127 of the perfect cesspit: BusShelterLit.png, the glass bus shelter at night with the strip lamp in its roof
# lit: the glass gone a warm white, the timetable bright in its frame, the light spilling round it onto the pavement.
# Drawn over the day shelter (staged BusShelter.png).
#   python art_busshelterlit.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
day = Image.open(os.path.join(D, 'BusShelter.png')).convert('RGBA')
glow = Image.new('RGBA', day.size, (0, 0, 0, 0))
ImageDraw.Draw(glow).rounded_rectangle((0, 22, 127, 106), radius=20, fill=(255, 236, 180, 110))
out = Image.alpha_composite(glow.filter(ImageFilter.GaussianBlur(8)), day)
px = out.load()
for y in range(out.size[1]):
    for x in range(out.size[0]):
        r, g, b, a = px[x, y]
        if a > 200 and r > 170 and g > 190 and b > 180 and abs(g - b) < 20:   # the glass: lamplight in it
            px[x, y] = (250, 240, 205, a)
d = ImageDraw.Draw(out)
d.rectangle((50, 38, 100, 41), fill=(255, 252, 230, 255), outline=(120, 110, 80, 255))   # the strip lamp in the roof
out.save(os.path.join(D, 'BusShelterLit.png'))
print('ok')
