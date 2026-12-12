# Round 221 of the perfect cesspit: the drowned sky. 128x128 each, 1x1.
#   CloudNest.png         a wide nest of sticks on a cloudbank, kite ribbon woven through it, two big pale eggs, and the
#                         bird's hoard of bright things tucked in the rim: a ring, coins, a spoon, a key.
#   BalloonBasketLit.png  the fallen balloon at night: the day art with a lantern set down on the cloud beside it.
#   python art_cloudnest.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = sys.argv[1]
S = 4
OL = (30, 28, 34, 255)
SHADOW = (60, 80, 110, 70)
STICK, STICK2, STICK3 = (150, 112, 74, 255), (112, 82, 54, 255), (184, 148, 102, 255)
CUP = (92, 68, 46, 255)
EGG, EGG2, SPECK = (214, 230, 236, 255), (180, 200, 212, 255), (120, 130, 150, 255)
RIBBON, RIBBON2 = (214, 66, 72, 255), (240, 196, 70, 255)
GOLD, GOLD2 = (236, 190, 70, 255), (255, 236, 150, 255)
SILVER, SILVER2 = (190, 196, 206, 255), (240, 244, 250, 255)
IRON = (70, 72, 80, 255)
FLAME, FLAME2 = (255, 200, 90, 255), (255, 246, 210, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def nest():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(sh).ellipse(sc([(14, 60), (118, 112)]), fill=SHADOW)
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    cx, cy = 64, 76
    # the bowl
    d.ellipse(sc([(cx - 48, cy - 30), (cx + 48, cy + 30)]), fill=STICK2, outline=OL, width=int(2.4 * S))
    d.ellipse(sc([(cx - 30, cy - 18), (cx + 30, cy + 18)]), fill=CUP, outline=OL, width=int(1.8 * S))
    # sticks laid round the rim, crossing every way, some poking out past the edge
    rnd = random.Random(21)
    for k in range(46):
        a = rnd.uniform(0, 2 * math.pi)
        r = rnd.uniform(33, 44)
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.62
        t = a + math.pi / 2 + rnd.uniform(-0.7, 0.7)
        L = rnd.uniform(9, 17)
        x0, y0, x1, y1 = x - math.cos(t) * L, y - math.sin(t) * L * 0.62, x + math.cos(t) * L, y + math.sin(t) * L * 0.62
        d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int(3.2 * S))
        d.line(sc([(x0, y0), (x1, y1)]), fill=rnd.choice((STICK, STICK, STICK3)), width=int(1.6 * S))
    # a strand of kite ribbon woven in and out of the rim
    pts = [(cx - 40 + i * 4, cy + 22 + math.sin(i * 0.9) * 3) for i in range(14)]
    d.line(sc(pts), fill=OL, width=int(4 * S))
    d.line(sc(pts), fill=RIBBON, width=int(2.2 * S))
    d.line(sc([(cx + 12, cy - 26), (cx + 26, cy - 22), (cx + 38, cy - 27)]), fill=OL, width=int(4 * S))
    d.line(sc([(cx + 12, cy - 26), (cx + 26, cy - 22), (cx + 38, cy - 27)]), fill=RIBBON2, width=int(2.2 * S))
    # two big pale eggs in the cup
    for (x, y) in ((cx - 9, cy - 1), (cx + 9, cy + 3)):
        d.ellipse(sc([(x - 9, y - 11), (x + 9, y + 11)]), fill=EGG, outline=OL, width=int(1.8 * S))
        d.ellipse(sc([(x + 1, y), (x + 7, y + 8)]), fill=EGG2)
        for (sx, sy) in ((-4, -5), (2, -7), (-2, 3), (4, -1), (-5, 6)):
            d.ellipse(sc([(x + sx - 1.1, y + sy - 0.9), (x + sx + 1.1, y + sy + 0.9)]), fill=SPECK)
        d.ellipse(sc([(x - 5, y - 8), (x - 2, y - 4)]), fill=(250, 254, 255, 255))
    # the hoard, tucked in among the sticks
    d.ellipse(sc([(cx - 44, cy - 6), (cx - 34, cy + 2)]), outline=OL, width=int(3.4 * S))   # a ring
    d.ellipse(sc([(cx - 44, cy - 6), (cx - 34, cy + 2)]), outline=GOLD, width=int(1.8 * S))
    d.ellipse(sc([(cx - 37.5, cy - 9), (cx - 33.5, cy - 5)]), fill=(120, 200, 230, 255), outline=OL, width=int(1 * S))
    for (x, y, c, c2) in ((cx + 30, cy + 10, GOLD, GOLD2), (cx + 36, cy + 4, SILVER, SILVER2), (cx - 22, cy + 22, SILVER, SILVER2), (cx + 22, cy + 20, GOLD, GOLD2)):
        d.ellipse(sc([(x - 4.5, y - 3.5), (x + 4.5, y + 3.5)]), fill=c, outline=OL, width=int(1.4 * S))
        d.ellipse(sc([(x - 2.5, y - 2), (x, y)]), fill=c2)
    # a spoon across the back rim
    d.line(sc([(cx - 22, cy - 26), (cx - 2, cy - 30)]), fill=OL, width=int(3.6 * S))
    d.line(sc([(cx - 22, cy - 26), (cx - 2, cy - 30)]), fill=SILVER, width=int(1.8 * S))
    d.ellipse(sc([(cx - 30, cy - 30), (cx - 19, cy - 22)]), fill=SILVER, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(cx - 27, cy - 28), (cx - 23, cy - 25)]), fill=SILVER2)
    # a key on the right rim
    d.line(sc([(cx + 38, cy - 10), (cx + 48, cy - 16)]), fill=OL, width=int(3.4 * S))
    d.line(sc([(cx + 38, cy - 10), (cx + 48, cy - 16)]), fill=GOLD, width=int(1.6 * S))
    d.ellipse(sc([(cx + 32, cy - 11), (cx + 40, cy - 4)]), outline=OL, width=int(3 * S))
    d.ellipse(sc([(cx + 32, cy - 11), (cx + 40, cy - 4)]), outline=GOLD, width=int(1.4 * S))
    d.line(sc([(cx + 46, cy - 15), (cx + 48, cy - 11)]), fill=OL, width=int(2.4 * S))
    return im


def lantern(d, x, y, w=11, h=15):
    d.rectangle(sc([(x - w / 2, y - h / 2), (x + w / 2, y + h / 2)]), fill=IRON, outline=OL, width=2 * S)
    d.rectangle(sc([(x - w / 2 + 2.6, y - h / 2 + 3), (x + w / 2 - 2.6, y + h / 2 - 3)]), fill=FLAME)
    d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 3)]), fill=FLAME2)
    d.line(sc([(x - w / 2 - 1, y - h / 2), (x + w / 2 + 1, y - h / 2)]), fill=OL, width=int(2.4 * S))
    d.arc(sc([(x - 4, y - h / 2 - 6), (x + 4, y - h / 2 + 2)]), 180, 360, fill=OL, width=int(1.4 * S))


def basket_lit():
    day = Image.open(os.path.join(D, 'BalloonBasket.png')).convert('RGBA').resize((128 * S, 128 * S), Image.LANCZOS)
    im = Image.new('RGBA', day.size, (0, 0, 0, 0))
    glow = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(glow).ellipse(sc([(82, 88), (114, 116)]), fill=(255, 200, 120, 170))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(6 * S)))
    im.alpha_composite(day)
    d = ImageDraw.Draw(im)
    lantern(d, 98, 104)
    return im


save(nest(), 'CloudNest')
save(basket_lit(), 'BalloonBasketLit')
print('ok')
