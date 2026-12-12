# Round 119 of the perfect cesspit: CookFireLit.png, the showmen's cook fire at night, burning up round the black kettle
# on its tripod, the ring of stones lit red. Drawn over the day fire (staged CookFire.png); the kettle and the tripod's
# legs are put back over the flames so the fire is under them.
#   python art_cookfirelit.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, random
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
random.seed(119)
day = Image.open(os.path.join(D, 'CookFire.png')).convert('RGBA')
glow = Image.new('RGBA', day.size, (0, 0, 0, 0))
g = ImageDraw.Draw(glow)
g.ellipse((14, 44, 114, 124), fill=(255, 150, 60, 130))
glow = glow.filter(ImageFilter.GaussianBlur(10))
out = Image.alpha_composite(day, glow)
d = ImageDraw.Draw(out)
d.ellipse((40, 78, 88, 104), fill=(200, 70, 30, 255))                      # the bed of embers
for k in range(9):                                                         # the flames, licking up round the kettle
    x = 44 + k * 5 + random.randint(-1, 1)
    top = random.randint(58, 72)
    d.polygon([(x - 4, 98), (x + 4, 98), (x + random.randint(-2, 2), top)], fill=(240, 120, 40, 255))
    d.polygon([(x - 2, 98), (x + 2, 98), (x, top + 10)], fill=(255, 215, 100, 255))
# the kettle and the tripod's legs back in front of the fire: the day's dark pixels above the embers
px, src = out.load(), day.load()
for y in range(0, 100):
    for x in range(day.size[0]):
        r, gg, b, a = src[x, y]
        if (y < 78 or x < 44 or x > 84) and a > 200 and r < 70 and gg < 70 and b < 70: px[x, y] = (r, gg, b, a)   # not the day's embers
out.save(os.path.join(D, 'CookFireLit.png'))
print('ok')
