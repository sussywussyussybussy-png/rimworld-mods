# Round 276 of the perfect cesspit: the picklers' floats riding on the brine's skin over their crocks, three ways
# (Graphic_Random). 1x1. Drawn over a brine-coloured ripple so they read as floating.
#   CrockFloat/CrockFloatA.png  a cork float, painted red at the top, its line going down into the brine, rings round it.
#   CrockFloat/CrockFloatB.png  a glass float in a net of cord, the line down, a white crust of salt on its upper side.
#   CrockFloat/CrockFloatC.png  a small wooden keg float with a tally stick tied on, the crock's mark cut in it.
#   python art_crockfloat.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'CrockFloat')
S = 4
OL = (18, 22, 30, 255)
RIP, RIP2 = (200, 222, 236, 150), (170, 198, 220, 90)
LINE = (210, 196, 150, 255)
CORK, CORK2 = (196, 150, 96, 255), (156, 112, 66, 255)
RED = (200, 60, 50, 255)
GLASS, GLASS2, GLASS3 = (110, 170, 150, 230), (70, 130, 116, 230), (210, 240, 230, 255)
CORD = (180, 160, 110, 255)
SALT = (246, 246, 240, 255)
WOOD, WOOD2, WOOD3 = (150, 108, 64, 255), (110, 76, 44, 255), (186, 144, 92, 255)
HOOP = (80, 80, 88, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def rings(d, cx, cy, r):
    for k, col in ((2.0, RIP2), (1.45, RIP)):
        d.ellipse(sc([(cx - r * k, cy - r * k * 0.36), (cx + r * k, cy + r * k * 0.36)]), outline=col, width=int(2 * S))


def line_down(d, x, y):
    # the line going down into the brine: drawn short and fading under the skin
    d.line(sc([(x, y), (x + 3, y + 10), (x + 1, y + 18)]), fill=LINE, width=int(1.6 * S), joint='curve')
    d.ellipse(sc([(x - 3, y + 16), (x + 5, y + 20)]), outline=RIP, width=int(1.2 * S))


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    cx, cy = 62, 70
    rings(d, cx, cy + 8, 22)
    line_down(d, cx + 8, cy + 10)
    # the cork: a fat spindle floating upright, half under
    d.ellipse(sc([(cx - 14, cy - 22), (cx + 14, cy + 14)]), fill=CORK, outline=OL, width=int(2 * S))
    d.chord(sc([(cx - 14, cy - 22), (cx + 14, cy + 14)]), 180, 360, fill=RED, outline=OL, width=int(2 * S))
    d.line(sc([(cx - 14, cy - 4), (cx + 14, cy - 4)]), fill=OL, width=int(1.6 * S))
    d.ellipse(sc([(cx - 8, cy - 18), (cx - 2, cy - 10)]), fill=(240, 130, 120, 255))
    for (x, y) in ((cx - 6, cy + 4), (cx + 4, cy + 8), (cx + 7, cy - 1)):
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=CORK2)
    # the brine's skin cutting across its lower part
    d.chord(sc([(cx - 16, cy + 2), (cx + 16, cy + 20)]), 0, 180, fill=(120, 160, 190, 170))
    d.line(sc([(cx - 16, cy + 11), (cx + 16, cy + 11)]), fill=RIP, width=int(1.6 * S))
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    cx, cy = 64, 66
    rings(d, cx, cy + 12, 24)
    line_down(d, cx - 6, cy + 16)
    d.ellipse(sc([(cx - 18, cy - 18), (cx + 18, cy + 18)]), fill=GLASS, outline=OL, width=int(2 * S))
    d.ellipse(sc([(cx - 4, cy - 2), (cx + 16, cy + 16)]), fill=GLASS2)
    # the salt crust on its upper side
    d.chord(sc([(cx - 18, cy - 18), (cx + 18, cy + 18)]), 200, 330, fill=SALT, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(cx - 10, cy - 4), (cx - 4, cy + 2)]), fill=GLASS3)
    # the net of cord
    for k in range(-2, 3):
        d.arc(sc([(cx - 18 + abs(k) * 2, cy - 18), (cx + 18 - abs(k) * 2, cy + 18)]), 0, 360, fill=CORD, width=S) if k == 0 else None
        d.line(sc([(cx + k * 7, cy - 17 + abs(k) * 3), (cx + k * 7, cy + 17 - abs(k) * 3)]), fill=CORD, width=int(1.2 * S))
    for y in (cy - 6, cy + 6):
        d.line(sc([(cx - 17, y), (cx + 17, y)]), fill=CORD, width=int(1.2 * S))
    d.chord(sc([(cx - 20, cy + 6), (cx + 20, cy + 24)]), 0, 180, fill=(120, 160, 190, 170))
    d.line(sc([(cx - 20, cy + 15), (cx + 20, cy + 15)]), fill=RIP, width=int(1.6 * S))
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    cx, cy = 60, 70
    rings(d, cx, cy + 8, 26)
    line_down(d, cx + 10, cy + 12)
    # the little keg on its side
    d.rounded_rectangle(sc([(cx - 22, cy - 14), (cx + 18, cy + 12)]), radius=8 * S, fill=WOOD, outline=OL, width=int(2 * S))
    for x in (cx - 12, cx + 8):
        d.line(sc([(x, cy - 13), (x, cy + 11)]), fill=HOOP, width=int(2.6 * S))
    d.line(sc([(cx - 20, cy - 4), (cx + 16, cy - 4)]), fill=WOOD3, width=int(1.2 * S))
    d.ellipse(sc([(cx + 12, cy - 14), (cx + 24, cy + 12)]), fill=WOOD2, outline=OL, width=int(2 * S))
    # the tally stick tied on top, the crock's mark cut in it
    d.line(sc([(cx - 14, cy - 18), (cx + 10, cy - 24)]), fill=OL, width=int(5 * S))
    d.line(sc([(cx - 14, cy - 18), (cx + 10, cy - 24)]), fill=WOOD3, width=int(3 * S))
    for k in range(4):
        x = cx - 10 + k * 5
        d.line(sc([(x, cy - 20 - k * 1.2), (x + 1, cy - 17 - k * 1.2)]), fill=OL, width=int(1.2 * S))
    d.line(sc([(cx - 4, cy - 22), (cx - 2, cy - 12)]), fill=CORD, width=int(1.4 * S))
    d.chord(sc([(cx - 24, cy + 2), (cx + 26, cy + 20)]), 0, 180, fill=(120, 160, 190, 170))
    d.line(sc([(cx - 24, cy + 11), (cx + 26, cy + 11)]), fill=RIP, width=int(1.6 * S))
    return im


save(a(), 'CrockFloatA')
save(b(), 'CrockFloatB')
save(c(), 'CrockFloatC')
print('ok')
