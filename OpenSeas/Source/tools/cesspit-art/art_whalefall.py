# Round 170 of the perfect cesspit: the whale fall gets what the whale left besides its bones. 128x128 each, 1x1.
#   SpentHarpoon.png  an old iron toggle harpoon that fell out of the whale as it rotted: the rusted head with its
#                     toggle barb, the shank, the wooden pole broken short, a coil of tarred line, barnacles on it.
#   Ambergris.png     a lump of ambergris from the whale's gut lying in the sand: grey and waxy, marbled paler and
#                     darker, the black beaks of the squid it ate set in it.
#   python art_whalefall.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (30, 28, 28, 255)
IRON, RUST, RUST2 = (82, 78, 76, 255), (156, 82, 44, 255), (118, 62, 36, 255)
POLE, POLE2, LINE = (148, 110, 70, 255), (108, 78, 48, 255), (70, 58, 44, 255)


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def thick(d, pts, col, w):
    d.line(sc(pts), fill=OL, width=int((w + 3) * S), joint='curve')
    d.line(sc(pts), fill=col, width=int(w * S), joint='curve')


# ---------------------------------------------------------------- the harpoon
im, d = canvas()
d.polygon(sc([(20, 104), (110, 30), (118, 40), (28, 114)]), fill=(26, 24, 22, 70))       # shadow
# the coil of line, under it all
for r in (16, 12, 8):
    d.ellipse(sc([(28 - r, 86 - r * 0.6), (28 + r, 86 + r * 0.6)]), outline=OL, width=int(3.6 * S))
    d.ellipse(sc([(28 - r, 86 - r * 0.6), (28 + r, 86 + r * 0.6)]), outline=LINE, width=int(2 * S))
thick(d, [(40, 84), (50, 78), (58, 76)], LINE, 2)
# the broken pole and the iron shank
thick(d, [(36, 98), (60, 76)], POLE, 6)
d.polygon(sc([(30, 104), (36, 96), (40, 102), (34, 108), (38, 106)]), fill=POLE2, outline=OL, width=2 * S)   # splintered end
thick(d, [(60, 76), (98, 42)], IRON, 3.5)
d.rectangle(sc([(56, 74), (64, 82)]), fill=IRON, outline=OL, width=2 * S)                  # the socket
# the head: the toggle barb, turned across
d.polygon(sc([(96, 34), (116, 26), (108, 46), (100, 46)]), fill=RUST, outline=OL, width=3 * S)
d.line(sc([(100, 40), (112, 30)]), fill=RUST2, width=int(1.6 * S))
d.ellipse(sc([(96, 40), (102, 46)]), fill=IRON, outline=OL, width=S)                       # its pivot
for (x, y) in ((74, 62), (84, 54), (66, 70)):                                              # rust on the shank
    d.ellipse(sc([(x - 3, y - 2), (x + 3, y + 2)]), fill=RUST2)
for (x, y) in ((48, 88), (54, 84), (22, 80), (34, 92)):                                    # barnacles
    d.ellipse(sc([(x - 3, y - 3), (x + 3, y + 3)]), fill=(214, 206, 188, 255), outline=OL, width=S)
    d.ellipse(sc([(x - 1, y - 1), (x + 1, y + 1)]), fill=(90, 84, 76, 255))
save(im, 'SpentHarpoon')

# ---------------------------------------------------------------- the ambergris
im, d = canvas()
rnd = random.Random(7)
pts = []
for i in range(36):
    a = i / 36 * 2 * math.pi
    rr = 1 + 0.12 * math.sin(a * 2 + 0.5) + 0.08 * math.sin(a * 5 + 1.3)
    pts.append((64 + 44 * rr * math.cos(a), 70 + 30 * rr * math.sin(a)))
d.polygon(sc([(x + 4, y + 8) for x, y in pts]), fill=(26, 24, 22, 90))
d.polygon(sc(pts), fill=(188, 172, 132, 255), outline=OL, width=3 * S)
# marbling, paler and darker swirls, clipped to the lump
mask = Image.new('L', im.size, 0)
ImageDraw.Draw(mask).polygon(sc(pts), fill=255)
sw = Image.new('RGBA', im.size, (0, 0, 0, 0))
g = ImageDraw.Draw(sw)
for k in range(14):
    x, y = rnd.uniform(26, 102), rnd.uniform(46, 96)
    a = rnd.uniform(0, 6.3)
    line = [(x, y)]
    for s in range(10):
        a += rnd.uniform(-0.5, 0.5)
        x += math.cos(a) * 4; y += math.sin(a) * 2.4
        line.append((x, y))
    g.line(sc(line), fill=(226, 214, 176, 255) if k % 2 else (136, 120, 90, 255), width=int(rnd.uniform(1.5, 3.5) * S), joint='curve')
im.paste(sw, (0, 0), Image.composite(sw, Image.new('RGBA', im.size, (0, 0, 0, 0)), mask).split()[3])
d = ImageDraw.Draw(im)
d.polygon(sc(pts), outline=OL, width=3 * S)
# a waxy sheen, top left
d.arc(sc([(30, 46), (80, 80)]), 200, 280, fill=(236, 234, 222, 255), width=int(2.4 * S))
# squid beaks set in it, black and hooked
for (x, y, a) in ((48, 62, 0.4), (78, 74, 2.2), (62, 86, 4.0), (88, 58, 5.1)):
    tip = (x + 6 * math.cos(a), y + 6 * math.sin(a))
    l = (x + 4 * math.cos(a + 2.2), y + 4 * math.sin(a + 2.2))
    r = (x + 4 * math.cos(a - 2.2), y + 4 * math.sin(a - 2.2))
    d.polygon(sc([tip, l, (x, y), r]), fill=(28, 24, 26, 255), outline=(60, 50, 44, 255))
save(im, 'Ambergris')
print('ok')
