# Round 259 of the perfect cesspit: night twins drawn over their day art. 128x128.
#   SulphurBarrowLit/SulphurBarrowLit{A,B,C}.png  the sulphur miners' barrows, a lantern hung off a handle or stood by.
#   WaymarkLit/WaymarkLit{A,B,C}.png              the aurora watchers' waymarks, a lamp at the foot or a lantern on the arm.
#   TrawlDoorLit.png                              the twilight shelf's trawl door, a diver's lamp left standing on it.
#   python art_nighttwins259.py "<staged Textures>/OpenSeas/Cesspit/Features"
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








for sub in ('SulphurBarrowLit', 'WaymarkLit'):
    os.makedirs(os.path.join(D, sub), exist_ok=True)

# the sulphur barrows: a miner's lantern hung off a handle, or stood by the tipped one
im, d = base('SulphurBarrow/SulphurBarrowA', [(26, 82, 11, 200), (60, 76, 26, 60)])
lantern(d, 25, 82, w=10, h=14, hook=12)
save(im, 'SulphurBarrowLit/SulphurBarrowLitA')
im, d = base('SulphurBarrow/SulphurBarrowB', [(33, 96, 11, 200), (66, 90, 20, 60)])
lantern(d, 33, 98, w=10, h=14, hook=0)
save(im, 'SulphurBarrowLit/SulphurBarrowLitB')
im, d = base('SulphurBarrow/SulphurBarrowC', [(28, 84, 11, 200), (60, 76, 26, 60)])
lantern(d, 27, 84, w=10, h=14, hook=12)
save(im, 'SulphurBarrowLit/SulphurBarrowLitC')

# the waymarks: a lamp set at the foot of one, a lantern hung from the arm of another, so the line can be walked at night
im, d = base('Waymark/WaymarkA', [(90, 100, 12, 200), (64, 80, 26, 60)])
oil_lamp(d, 90, 112)
save(im, 'WaymarkLit/WaymarkLitA')
im, d = base('Waymark/WaymarkB', [(74, 76, 14, 210), (56, 80, 26, 60)])
lantern(d, 74, 77, w=10, h=14, hook=10)
save(im, 'WaymarkLit/WaymarkLitB')
im, d = base('Waymark/WaymarkC', [(27, 98, 11, 200), (50, 92, 26, 60)])
lantern(d, 27, 100, w=10, h=14, hook=0)
save(im, 'WaymarkLit/WaymarkLitC')

# the trawl door: a diver's lamp left standing on the board
im, d = base('TrawlDoor', [(98, 44, 11, 200), (64, 60, 30, 60)])
lantern(d, 100, 42, w=10, h=14, hook=0)
save(im, 'TrawlDoorLit')
print('ok')
