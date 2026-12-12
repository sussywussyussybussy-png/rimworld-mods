# Round 216 of the perfect cesspit: night twins for the hospital's ward screens and the school's teacher's desks,
# drawn over their day art (run their batch art first). 128x128.
#   WardScreenLit.png    a lamp lit behind the screen: the cloth glowing, and on it the shadow of someone sitting up by
#                        the bed.
#   TeachersDeskLit.png  a brass oil lamp lit on the desk, over the register.
#   python art_nighttwins216.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (30, 24, 24, 255)
WAX = (246, 238, 214, 255)
FLAME, FLAME2 = (255, 200, 90, 255), (255, 246, 210, 255)
IRON = (70, 72, 80, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def base(name, glows):
    day = Image.open(os.path.join(D, name + '.png')).convert('RGBA').resize((128 * S, 128 * S), Image.LANCZOS)
    im = Image.new('RGBA', day.size, (0, 0, 0, 0))
    glow = Image.new('RGBA', day.size, (0, 0, 0, 0))
    g = ImageDraw.Draw(glow)
    for (x, y, r, a) in glows:
        g.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(255, 196, 110, a))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(9 * S)))
    im.alpha_composite(day)
    return im, ImageDraw.Draw(im)


def candle(d, x, y, h=9):
    d.rectangle(sc([(x - 2.4, y - h), (x + 2.4, y)]), fill=WAX, outline=OL, width=S)
    d.polygon(sc([(x, y - h - 7), (x + 2.8, y - h - 1.6), (x, y - h + 0.6), (x - 2.8, y - h - 1.6)]), fill=FLAME, outline=OL, width=S)
    d.polygon(sc([(x, y - h - 4.4), (x + 1.2, y - h - 1.6), (x, y - h), (x - 1.2, y - h - 1.6)]), fill=FLAME2)


def save(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def lantern(d, x, y, w=12, h=16, hook=6):
    if hook: d.line(sc([(x, y - h / 2 - hook), (x, y - h / 2)]), fill=OL, width=int(1.4 * S))
    d.rectangle(sc([(x - w / 2, y - h / 2), (x + w / 2, y + h / 2)]), fill=IRON, outline=OL, width=2 * S)
    d.rectangle(sc([(x - w / 2 + 2.6, y - h / 2 + 3), (x + w / 2 - 2.6, y + h / 2 - 3)]), fill=FLAME)
    d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 3)]), fill=FLAME2)
    d.line(sc([(x - w / 2 - 1, y - h / 2), (x + w / 2 + 1, y - h / 2)]), fill=OL, width=int(2.4 * S))





BRASS, BRASS2 = (214, 170, 80, 255), (160, 120, 50, 255)
SHADE, SHADE2 = (255, 238, 176, 255), (255, 250, 220, 255)


def oil_lamp(d, x, y):
    # a brass oil lamp standing at (x, y): the font, the collar, the glass chimney with the flame in it
    d.ellipse(sc([(x - 7, y - 6), (x + 7, y)]), fill=BRASS, outline=OL, width=int(1.6 * S))
    d.rectangle(sc([(x - 2.4, y - 9), (x + 2.4, y - 5)]), fill=BRASS2, outline=OL, width=S)
    d.rectangle(sc([(x - 3.6, y - 22), (x + 3.6, y - 9)]), fill=(255, 244, 214, 255), outline=OL, width=int(1.4 * S))
    d.polygon(sc([(x, y - 19), (x + 2, y - 14), (x, y - 11), (x - 2, y - 14)]), fill=FLAME)
    d.ellipse(sc([(x - 0.9, y - 15.4), (x + 0.9, y - 12.6)]), fill=FLAME2)



# the ward screen: lit from behind, a sitter's shadow on the middle panel
day = Image.open(os.path.join(D, 'WardScreen.png')).convert('RGBA').resize((128 * S, 128 * S), Image.LANCZOS)
im = Image.new('RGBA', day.size, (0, 0, 0, 0))
halo = Image.new('RGBA', day.size, (0, 0, 0, 0))
ImageDraw.Draw(halo).ellipse(sc([(14, 8), (114, 100)]), fill=(255, 214, 150, 150))
im.alpha_composite(halo.filter(ImageFilter.GaussianBlur(10 * S)))
im.alpha_composite(day)
cloth = Image.new('RGBA', day.size, (0, 0, 0, 0))
cd = ImageDraw.Draw(cloth)
for (x0, x1) in ((15.5, 38.5), (53.5, 76.5), (91.5, 114.5)):
    cd.rectangle(sc([(x0, 24), (x1, 96)]), fill=(232, 236, 196, 255))
    cd.rectangle(sc([(x0 + 3, 34), (x1 - 3, 86)]), fill=(250, 246, 214, 255))
cloth = cloth.filter(ImageFilter.GaussianBlur(1.5 * S))
panel = Image.new('L', day.size, 0)
pd = ImageDraw.Draw(panel)
for (x0, x1) in ((15.5, 38.5), (53.5, 76.5), (91.5, 114.5)):
    pd.rectangle(sc([(x0, 23.5), (x1, 96.5)]), fill=255)
im.paste(cloth, (0, 0), panel)
shadow = Image.new('RGBA', day.size, (0, 0, 0, 0))
sd = ImageDraw.Draw(shadow)
SH = (86, 96, 82, 200)
sd.ellipse(sc([(58, 40), (72, 55)]), fill=SH)                                   # the head
sd.polygon(sc([(56, 60), (74, 60), (80, 72), (82, 98), (48, 98), (50, 72)]), fill=SH)   # shoulders, the back of the chair
sd.ellipse(sc([(54, 56), (76, 68)]), fill=SH)
sd.line(sc([(74, 70), (88, 76)]), fill=SH, width=int(4 * S))                    # an arm out to the bed
shadow = shadow.filter(ImageFilter.GaussianBlur(1.8 * S))
shade = Image.new('RGBA', day.size, (0, 0, 0, 0))
shade.paste(shadow, (0, 0), Image.composite(shadow.split()[3], Image.new('L', day.size, 0), panel))
im.alpha_composite(shade)
save(im, 'WardScreenLit')

# the teacher's desk: a brass oil lamp lit on it, the register catching the light
im, d = base('TeachersDesk', [(36, 36, 20, 190), (64, 64, 24, 90)])
oil_lamp(d, 36, 53)
save(im, 'TeachersDeskLit')
print('ok')
