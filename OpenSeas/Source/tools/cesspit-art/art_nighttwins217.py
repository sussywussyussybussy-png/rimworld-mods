# Round 217 of the perfect cesspit: night twins for the lighthouse keeper's desk and the cinema's paybox, drawn over their
# day art (run art_batchA.py and the cinema's art first). 128x128.
#   KeepersDeskLit.png    the keeper's lamp lit on its stand over the log.
#   CinemaPayboxLit.png   the ring of bulbs round the paybox's sign lit, and a light on inside the booth behind the glass.
#   python art_nighttwins217.py "<staged Textures>/OpenSeas/Cesspit/Features"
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



# the keeper's desk: the lamp on its stand lit, light down on the open log
im, d = base('KeepersDesk', [(100, 46, 18, 200), (60, 72, 26, 90)])
d.ellipse(sc([(95.6, 43.2), (104.4, 50.6)]), fill=SHADE)
d.ellipse(sc([(98, 44.6), (102, 48.4)]), fill=SHADE2)
save(im, 'KeepersDeskLit')

# the paybox: every bulb round the sign lit, a light on in the booth
day = Image.open(os.path.join(D, 'CinemaPaybox.png')).convert('RGBA').resize((128 * S, 128 * S), Image.LANCZOS)
im = Image.new('RGBA', day.size, (0, 0, 0, 0))
glow = Image.new('RGBA', day.size, (0, 0, 0, 0))
g = ImageDraw.Draw(glow)
g.rectangle(sc([(14, 8), (114, 30)]), fill=(255, 210, 120, 150))
g.ellipse(sc([(30, 40), (98, 90)]), fill=(255, 220, 160, 110))
im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(6 * S)))
im.alpha_composite(day)
d = ImageDraw.Draw(im)
d.rectangle(sc([(15, 15.4), (113, 21.8)]), fill=(120, 70, 36, 255))
halo = Image.new('RGBA', im.size, (0, 0, 0, 0))
hd = ImageDraw.Draw(halo)
for k in range(10):
    x = 18.3 + 10 * k + (0.6 if k == 9 else 0)
    hd.ellipse(sc([(x - 4.4, 14.2), (x + 4.4, 23)]), fill=(255, 214, 130, 200))
im.alpha_composite(halo.filter(ImageFilter.GaussianBlur(1.4 * S)))
d = ImageDraw.Draw(im)
for k in range(10):
    x = 18.3 + 10 * k + (0.6 if k == 9 else 0)
    d.ellipse(sc([(x - 2.4, 16.2), (x + 2.4, 21)]), fill=(255, 250, 220, 255))
    d.ellipse(sc([(x - 1.2, 17.4), (x + 1.2, 19.8)]), fill=(255, 255, 255, 255))
# the window glowing from a lamp inside
win = Image.new('RGBA', day.size, (0, 0, 0, 0))
ImageDraw.Draw(win).rectangle(sc([(28, 42), (100, 80)]), fill=(255, 232, 170, 120))
win = win.filter(ImageFilter.GaussianBlur(2 * S))
glass = Image.new('L', day.size, 0)
ImageDraw.Draw(glass).rectangle(sc([(27, 41), (101, 81)]), fill=255)
im.paste(Image.alpha_composite(im.crop((0, 0) + im.size), win), (0, 0), glass)
save(im, 'CinemaPayboxLit')
print('ok')
