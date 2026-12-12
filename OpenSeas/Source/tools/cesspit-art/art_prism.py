# Round 189 of the perfect cesspit: the prism caves get the lens grinders who come down for the clear crystal. 128x128.
#   LensGrinder.png   (1x1, drawn at 1.5) a treadle grinding wheel on a wooden frame, the stone wheel grey with wet,
#                     a half-ground lens in its clamp, a little tray of finished lenses throwing colours.
#   PackedLenses.png  (1x1, drawn at 1.3) an open crate packed with straw, round clear lenses stood in it on edge and a
#                     raw lump of the cave's crystal on top, a little rainbow where the light goes through.
#   python art_prism.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = sys.argv[1]
S = 4
OL = (28, 26, 30, 255)
WOOD, WOOD2, WOOD3 = (140, 104, 66, 255), (104, 76, 48, 255), (172, 136, 94, 255)
STONE, STONE2, STONE3 = (150, 150, 156, 255), (110, 110, 118, 255), (190, 190, 196, 255)
LENS, LENS2 = (214, 236, 246, 255), (170, 206, 222, 255)
STRAW, STRAW2 = (226, 196, 110, 255), (190, 156, 74, 255)
IRON = (90, 92, 98, 255)
RAINBOW = ((240, 80, 80, 255), (250, 170, 60, 255), (240, 230, 80, 255), (90, 200, 110, 255), (80, 140, 240, 255), (160, 100, 220, 255))


def canvas():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def lens(d, x, y, rx, ry):
    d.ellipse(sc([(x - rx, y - ry), (x + rx, y + ry)]), fill=LENS, outline=OL, width=int(1.8 * S))
    d.ellipse(sc([(x - rx * 0.6, y - ry * 0.6), (x + rx * 0.1, y - ry * 0.1)]), fill=(250, 254, 255, 255))
    d.arc(sc([(x - rx * 0.8, y - ry * 0.8), (x + rx * 0.8, y + ry * 0.8)]), 20, 110, fill=LENS2, width=S)


def rainbow(d, x0, y0, x1, y1, w=1.4):
    for k, col in enumerate(RAINBOW):
        off = (k - 2.5) * w
        d.line(sc([(x0, y0 + off), (x1, y1 + off * 1.8)]), fill=col, width=max(1, int(w * S)))


# ---------------------------------------------------------------- the grinder
im, d = canvas()
d.ellipse(sc([(10, 104), (118, 124)]), fill=(20, 18, 22, 100))
for a, b in (((24, 114), (40, 50)), ((96, 114), (82, 50)), ((32, 82), (90, 82))):               # the frame
    d.line(sc([a, b]), fill=OL, width=int(7 * S))
    d.line(sc([a, b]), fill=WOOD, width=int(4.6 * S))
d.polygon(sc([(30, 112), (70, 104), (74, 112), (34, 120)]), fill=WOOD2, outline=OL, width=2 * S)    # the treadle
d.line(sc([(52, 108), (60, 58)]), fill=OL, width=int(3 * S))                                     # the rod up to the crank
d.line(sc([(52, 108), (60, 58)]), fill=IRON, width=int(1.6 * S))
# the stone wheel
d.ellipse(sc([(36, 22), (88, 74)]), fill=STONE, outline=OL, width=3 * S)
d.ellipse(sc([(44, 30), (80, 66)]), fill=STONE3)
d.chord(sc([(36, 22), (88, 74)]), 300, 120, fill=STONE2)
d.ellipse(sc([(36, 22), (88, 74)]), outline=OL, width=3 * S)
d.ellipse(sc([(57, 43), (67, 53)]), fill=IRON, outline=OL, width=2 * S)                          # the hub
# the clamp with a lens in it, against the wheel
d.line(sc([(88, 46), (106, 40)]), fill=OL, width=int(5 * S))
d.line(sc([(88, 46), (106, 40)]), fill=WOOD3, width=int(3 * S))
lens(d, 86, 46, 5, 8)
# the tray of finished lenses
d.polygon(sc([(84, 78), (120, 74), (122, 86), (86, 90)]), fill=WOOD2, outline=OL, width=2 * S)
for k in range(3):
    lens(d, 92 + k * 10, 80 - k * 1.2, 4.5, 3.4)
rainbow(d, 98, 88, 122, 100)
save(im, 'LensGrinder')

# ---------------------------------------------------------------- the packed lenses
im, d = canvas()
rnd = random.Random(5)
d.ellipse(sc([(10, 100), (118, 124)]), fill=(20, 18, 22, 100))
front = [(18, 62), (96, 66), (94, 114), (20, 110)]
d.polygon(sc([(18, 62), (40, 46), (116, 50), (96, 66)]), fill=STRAW, outline=OL, width=3 * S)    # the open top, straw in it
for k in range(24):
    x, y = rnd.uniform(28, 104), rnd.uniform(50, 64)
    d.line(sc([(x, y), (x + rnd.uniform(-6, 6), y + rnd.uniform(-2, 2))]), fill=STRAW2, width=S)
for k in range(5):                                                                              # lenses stood on edge in the straw
    lens(d, 36 + k * 13, 50 + k * 0.6, 4, 9)
# the raw lump of crystal on top
d.polygon(sc([(66, 44), (78, 18), (92, 26), (96, 44), (84, 54), (70, 52)]), fill=(214, 236, 246, 230), outline=OL, width=2 * S)
d.polygon(sc([(78, 18), (84, 30), (96, 44), (92, 26)]), fill=(170, 206, 222, 230))
d.line(sc([(84, 30), (70, 52)]), fill=(250, 254, 255, 255), width=int(1.4 * S))
rainbow(d, 96, 36, 124, 30)
d.polygon(sc(front), fill=WOOD, outline=OL, width=3 * S)
d.polygon(sc([(96, 66), (116, 50), (114, 96), (94, 114)]), fill=WOOD2, outline=OL, width=3 * S)
for t in (0.33, 0.66):
    d.line(sc([(18 + 2 * t, 62 + 48 * t), (96 - 2 * t, 66 + 48 * t)]), fill=WOOD2, width=int(1.6 * S))
d.line(sc([(22, 70), (92, 108)]), fill=WOOD2, width=int(2.6 * S))
save(im, 'PackedLenses')
print('ok')
