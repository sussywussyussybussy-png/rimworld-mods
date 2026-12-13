# Round 265 of the perfect cesspit: the lighthouse keepers' gleanings from the tide line, three ways (Graphic_Random). 1x1.
#   ShoreGleanings/ShoreGleaningsA.png  driftwood stacked in a little rick to dry, grey and silvered, a stone on top.
#   ShoreGleanings/ShoreGleaningsB.png  a stove-in barrel on its side, hoops sprung, a coil of rope and a cork float by it.
#   ShoreGleanings/ShoreGleaningsC.png  a ship's nameboard propped on a broken spar, a lifebuoy hung on its end.
#   python art_shoregleanings.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'ShoreGleanings')
S = 4
OL = (22, 20, 20, 255)
DRIFT, DRIFT2, DRIFT3 = (178, 168, 150, 255), (138, 128, 112, 255), (214, 206, 190, 255)
STAVE, STAVE2 = (132, 92, 54, 255), (98, 66, 38, 255)
HOOP = (80, 76, 74, 255)
ROPE, ROPE2 = (196, 168, 112, 255), (150, 124, 78, 255)
CORK = (200, 150, 92, 255)
BOARD, BOARD2 = (40, 70, 92, 255), (30, 52, 70, 255)
GILT = (232, 196, 96, 255)
BUOYR, BUOYW = (210, 64, 52, 255), (240, 236, 226, 255)
STONE = (120, 124, 130, 255)
SHADOW = (10, 10, 14, 80)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def log(d, x0, y0, x1, y1, w, col=DRIFT):
    d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int((w + 2.4) * S))
    d.line(sc([(x0, y0), (x1, y1)]), fill=col, width=int(w * S))
    # grain
    d.line(sc([(x0 + (x1 - x0) * 0.15, y0 + (y1 - y0) * 0.15 - w * 0.2), (x0 + (x1 - x0) * 0.7, y0 + (y1 - y0) * 0.7 - w * 0.2)]), fill=DRIFT3, width=S)
    d.ellipse(sc([(x1 - w * 0.5 - 0.6, y1 - w * 0.5 - 0.6), (x1 + w * 0.5 + 0.6, y1 + w * 0.5 + 0.6)]), fill=OL)
    d.ellipse(sc([(x1 - w * 0.5 + 0.6, y1 - w * 0.5 + 0.6), (x1 + w * 0.5 - 0.6, y1 + w * 0.5 - 0.6)]), fill=DRIFT2)


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(18, 74), (112, 104)]), fill=SHADOW)
    # the rick: crossed pairs, short to long
    log(d, 20, 92, 104, 86, 9, DRIFT2)
    log(d, 26, 82, 100, 78, 9)
    log(d, 30, 72, 96, 70, 8, DRIFT2)
    log(d, 38, 62, 90, 62, 8)
    log(d, 44, 53, 84, 55, 7, DRIFT2)
    # a twisted root-end sticking out
    d.line(sc([(20, 92), (12, 84), (10, 76)]), fill=OL, width=int(5 * S))
    d.line(sc([(20, 92), (12, 84), (10, 76)]), fill=DRIFT, width=int(2.6 * S))
    # a stone on top to hold it
    d.ellipse(sc([(56, 40), (74, 54)]), fill=STONE, outline=OL, width=int(1.8 * S))
    d.ellipse(sc([(60, 43), (66, 47)]), fill=(156, 160, 166, 255))
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(16, 76), (100, 104)]), fill=SHADOW)
    # the barrel on its side, end towards us
    d.rounded_rectangle(sc([(22, 48), (78, 92)]), radius=10 * S, fill=STAVE, outline=OL, width=int(2 * S))
    for y in (56, 70, 84):
        d.line(sc([(24, y), (76, y)]), fill=STAVE2, width=S)
    for x in (34, 66):
        d.line(sc([(x, 49), (x, 91)]), fill=HOOP, width=int(3 * S))
    # stove in: the near end broken open
    d.ellipse(sc([(66, 46), (88, 94)]), fill=STAVE2, outline=OL, width=int(2 * S))
    d.polygon(sc([(72, 56), (82, 62), (78, 74), (84, 84), (74, 86), (70, 70)]), fill=(30, 24, 20, 255))
    # a sprung hoop lying loose
    d.ellipse(sc([(8, 86), (40, 102)]), outline=OL, width=int(4 * S))
    d.ellipse(sc([(8, 86), (40, 102)]), outline=HOOP, width=int(2 * S))
    # the coil of rope and a cork float
    d.ellipse(sc([(84, 70), (118, 98)]), fill=ROPE2, outline=OL, width=int(2 * S))
    for r in (14, 10.5, 7, 3.5):
        d.ellipse(sc([(101 - r, 84 - r * 0.75), (101 + r, 84 + r * 0.75)]), outline=OL, width=int(1.2 * S))
        d.ellipse(sc([(101 - r + 1.2, 84 - r * 0.75 + 1), (101 + r - 1.2, 84 + r * 0.75 - 1)]), outline=ROPE, width=int(1.2 * S))
    d.line(sc([(88, 90), (80, 98), (68, 100)]), fill=OL, width=int(3.6 * S))
    d.line(sc([(88, 90), (80, 98), (68, 100)]), fill=ROPE, width=int(1.8 * S))
    d.ellipse(sc([(88, 36), (112, 52)]), fill=SHADOW)
    d.rounded_rectangle(sc([(86, 30), (110, 46)]), radius=6 * S, fill=CORK, outline=OL, width=int(1.8 * S))
    d.line(sc([(90, 35), (104, 34)]), fill=(226, 184, 128, 255), width=int(1.4 * S))
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(12, 80), (116, 106)]), fill=SHADOW)
    # the broken spar lying under it
    d.line(sc([(14, 94), (108, 80)]), fill=OL, width=int(9 * S))
    d.line(sc([(14, 94), (108, 80)]), fill=DRIFT2, width=int(6 * S))
    d.polygon(sc([(104, 76), (114, 74), (110, 84), (116, 86), (106, 86)]), fill=DRIFT2, outline=OL, width=int(1.4 * S))
    # the nameboard propped on it, letters in old gilt
    d.polygon(sc([(18, 56), (88, 46), (92, 72), (22, 84)]), fill=BOARD, outline=OL, width=int(2 * S))
    d.line(sc([(22, 60), (88, 50)]), fill=BOARD2, width=int(1.4 * S))
    x = 30
    for k in range(7):
        y = 66 - (x - 30) * 0.14
        if k == 3:
            x += 6
            continue
        d.rectangle(sc([(x, y - 4), (x + 3.4, y + 4)]), fill=GILT)
        x += 7
    # the scroll at each end
    for ex, ey in ((20, 70), (90, 59)):
        d.ellipse(sc([(ex - 4, ey - 4), (ex + 4, ey + 4)]), fill=GILT, outline=OL, width=int(1.2 * S))
    # the lifebuoy hung on the spar's end
    cx, cy, r = 96, 50, 15
    d.ellipse(sc([(cx - r, cy - r), (cx + r, cy + r)]), fill=BUOYW, outline=OL, width=int(2 * S))
    for k in range(4):
        a0 = k * 90 + 20
        d.pieslice(sc([(cx - r + 1, cy - r + 1), (cx + r - 1, cy + r - 1)]), a0, a0 + 45, fill=BUOYR)
    d.ellipse(sc([(cx - 7, cy - 7), (cx + 7, cy + 7)]), fill=(0, 0, 0, 0), outline=OL, width=int(2 * S))
    # punch the middle out
    im2 = Image.new('RGBA', im.size, (0, 0, 0, 0))
    ImageDraw.Draw(im2).ellipse(sc([(cx - 6, cy - 6), (cx + 6, cy + 6)]), fill=(255, 255, 255, 255))
    px = im.load(); m = im2.load()
    for yy in range((cy - 7) * S, (cy + 7) * S):
        for xx in range((cx - 7) * S, (cx + 7) * S):
            if m[xx, yy][3]:
                px[xx, yy] = (0, 0, 0, 0)
    d.line(sc([(cx - 8, cy - 12), (cx - 4, cy - 3)]), fill=ROPE, width=int(1.6 * S))
    return im


save(a(), 'ShoreGleaningsA')
save(b(), 'ShoreGleaningsB')
save(c(), 'ShoreGleaningsC')
print('ok')
