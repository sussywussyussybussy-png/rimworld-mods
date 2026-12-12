# The drowned smithy (round 23 of the perfect cesspit): the forge with its fire lit at night (drawn over the old
# Forge.png), cart wheels at the wheelwright's, a rack of bar iron at the ironmonger's, and the slates of jobs on their nail.
#   python art_smithy.py "<...>/Textures/OpenSeas/Cesspit/Features"
from furniture_base import *
import sys, os, math
from PIL import Image, ImageDraw, ImageFilter

OUT = sys.argv[1]
WOOD = (140, 96, 54, 255); WOODD = (94, 62, 32, 255); IRON = (84, 88, 96, 255); IROND = (50, 52, 58, 255)
SLATE = (70, 78, 90, 255); CHALK = (230, 230, 220, 255); RUST = (150, 84, 48, 255)

def forge_lit():
    base = Image.open(os.path.join(OUT, 'Forge.png')).convert('RGBA')
    glow = Image.new('RGBA', base.size, (0, 0, 0, 0)); d = ImageDraw.Draw(glow)
    d.ellipse((14, 14, 114, 114), fill=(255, 120, 30, 140))
    glow = glow.filter(ImageFilter.GaussianBlur(12))
    out = Image.alpha_composite(glow, base)
    d = ImageDraw.Draw(out)
    d.ellipse((44, 50, 84, 82), fill=(255, 150, 40, 230))                  # the coals, white-hot at the heart
    d.ellipse((54, 58, 74, 74), fill=(255, 236, 160, 255))
    for x, h in ((50, 16), (60, 24), (70, 20), (78, 12)):
        d.polygon([(x - 5, 64), (x, 64 - h), (x + 5, 64)], fill=(255, 200, 80, 255))
    out.save(os.path.join(OUT, 'ForgeLit.png'))

def wheels():
    c = C()
    for (cx, cy, r) in ((40, 64, 34), (86, 60, 30), (64, 92, 26)):
        c.e(cx - r, cy - r, cx + r, cy + r, None, ol=WOODD, w=6)
        c.e(cx - r + 3, cy - r + 3, cx + r - 3, cy + r - 3, None, ol=IRON, w=2)   # the iron tyre
        for a in range(0, 360, 30):
            c.l([(cx, cy), (cx + (r - 4) * math.cos(math.radians(a)), cy + (r - 4) * math.sin(math.radians(a)))], WOOD, 3)
        c.e(cx - 6, cy - 6, cx + 6, cy + 6, WOODD, w=1)
    c.save('CartWheels')

def iron_stock():
    c = C()
    c.r(6, 8, 122, 20, WOODD, w=2); c.r(6, 108, 122, 120, WOODD, w=2)
    for x in (10, 116): c.r(x - 4, 8, x + 4, 120, WOOD, w=1)
    for i in range(14):                                                    # the bars standing in the rack
        x = 18 + i * 7
        col = IRON if i % 3 else RUST
        c.r(x, 14 + (i % 4) * 2, x + 5, 114, col, ol=IROND, w=1)
    c.save('IronStock')

def slates():
    c = C()
    c.e(60, 4, 68, 12, (160, 160, 170, 255), w=1)                          # the nail
    for k, (x, y, a) in enumerate(((30, 20, -10), (48, 18, 0), (66, 22, 8), (40, 34, -4), (60, 36, 6))):
        c.r(x, y, x + 34, y + 44, SLATE, rad=3, ol=WOODD, w=3)
        for j in range(3): c.l([(x + 5, y + 10 + j * 9), (x + 28 - j * 5, y + 10 + j * 9)], CHALK, 2)
        c.l([(x + 17, y), (64, 8)], (180, 160, 120, 255), 1)               # the string to the nail
    c.save('JobSlates')

forge_lit(); wheels(); iron_stock(); slates()
print('ok')
