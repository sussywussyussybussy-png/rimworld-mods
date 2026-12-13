# Round 270 of the perfect cesspit: a well's windlass come down after the coins, three ways (Graphic_Random). 1x1.
#   FallenWindlass/FallenWindlassA.png  the drum on its side, rope still wound on it, the iron crank sticking up, coins round it.
#   FallenWindlass/FallenWindlassB.png  the drum with one of its two uprights still pinned to it, the rope run out in a loop.
#   FallenWindlass/FallenWindlassC.png  the drum split along its length, the crank broken off and lying apart.
#   python art_fallenwindlass.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'FallenWindlass')
S = 4
OL = (24, 20, 16, 255)
WOOD, WOOD2, WOOD3 = (156, 112, 66, 255), (112, 78, 44, 255), (190, 148, 96, 255)
ROPE, ROPE2 = (208, 184, 128, 255), (160, 136, 88, 255)
IRON, IRON2 = (84, 84, 92, 255), (130, 130, 138, 255)
RUST = (150, 86, 50, 255)
COIN, COIN2 = (224, 184, 80, 255), (180, 186, 196, 255)
WEED = (86, 128, 80, 255)
SHADOW = (10, 8, 6, 80)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def drum(d, x0, x1, cy, r, rope_from=0.2, rope_to=0.85, split=False):
    # a log drum lying across, seen side on: the body, the end grain at the right, the rope wound round its middle
    d.rectangle(sc([(x0, cy - r), (x1, cy + r)]), fill=WOOD, outline=OL, width=int(2 * S))
    d.line(sc([(x0 + 2, cy - r * 0.5), (x1 - 2, cy - r * 0.5)]), fill=WOOD3, width=int(1.4 * S))
    d.line(sc([(x0 + 2, cy + r * 0.55), (x1 - 2, cy + r * 0.55)]), fill=WOOD2, width=int(1.4 * S))
    if not split:
        a, b = x0 + (x1 - x0) * rope_from, x0 + (x1 - x0) * rope_to
        d.rectangle(sc([(a, cy - r - 1.4), (b, cy + r + 1.4)]), fill=ROPE, outline=OL, width=int(1.6 * S))
        x = a + 2
        while x < b - 1:
            d.line(sc([(x, cy - r - 1), (x + 2.4, cy + r + 1)]), fill=ROPE2, width=int(1.2 * S))
            x += 3.4
    d.ellipse(sc([(x1 - r * 0.55, cy - r), (x1 + r * 0.55, cy + r)]), fill=WOOD3, outline=OL, width=int(2 * S))
    for k in (0.75, 0.45):
        d.ellipse(sc([(x1 - r * 0.55 * k, cy - r * k), (x1 + r * 0.55 * k, cy + r * k)]), outline=WOOD2, width=S)
    d.ellipse(sc([(x1 - 2, cy - 2), (x1 + 2, cy + 2)]), fill=IRON, outline=OL, width=S)


def crank(d, x, y, ang=-70, ln=20):
    a = math.radians(ang)
    ex, ey = x + math.cos(a) * ln, y + math.sin(a) * ln
    d.line(sc([(x, y), (ex, ey)]), fill=OL, width=int(5.4 * S))
    d.line(sc([(x, y), (ex, ey)]), fill=IRON2, width=int(3 * S))
    hx, hy = ex + 10, ey
    d.line(sc([(ex, ey), (hx, hy)]), fill=OL, width=int(5.4 * S))
    d.line(sc([(ex, ey), (hx, hy)]), fill=IRON2, width=int(3 * S))
    d.rounded_rectangle(sc([(hx - 1, hy - 3.5), (hx + 9, hy + 3.5)]), radius=2 * S, fill=WOOD, outline=OL, width=int(1.4 * S))
    d.line(sc([(x + 2, y - 2), (x + 3, y - 8)]), fill=RUST, width=int(1.4 * S))


def coins(d, pts):
    for i, (x, y) in enumerate(pts):
        col = COIN if i % 3 else COIN2
        d.ellipse(sc([(x - 3.4, y - 2), (x + 3.4, y + 2)]), fill=col, outline=OL, width=S)


def weed(d, x, y, h=12):
    d.line(sc([(x, y), (x - 2, y - h * 0.5), (x + 1, y - h)]), fill=OL, width=int(3.4 * S), joint='curve')
    d.line(sc([(x, y), (x - 2, y - h * 0.5), (x + 1, y - h)]), fill=WEED, width=int(1.8 * S), joint='curve')


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(14, 80), (114, 100)]), fill=SHADOW)
    drum(d, 12, 84, 76, 13)
    crank(d, 92, 76, -60, 18)
    # the rope's loose end out on the coins
    d.line(sc([(50, 89), (40, 100), (24, 104), (12, 98)]), fill=OL, width=int(4.4 * S), joint='curve')
    d.line(sc([(50, 89), (40, 100), (24, 104), (12, 98)]), fill=ROPE, width=int(2.4 * S), joint='curve')
    coins(d, [(70, 104), (82, 100), (92, 106), (30, 60), (106, 94)])
    weed(d, 28, 64)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(10, 74), (112, 102)]), fill=SHADOW)
    # an upright still pinned to the drum's end, lying flat out behind it
    d.polygon(sc([(84, 70), (118, 40), (124, 46), (90, 78)]), fill=WOOD, outline=OL, width=int(2 * S))
    d.line(sc([(88, 70), (118, 44)]), fill=WOOD3, width=int(1.2 * S))
    d.ellipse(sc([(112, 38), (122, 48)]), fill=IRON, outline=OL, width=int(1.2 * S))
    drum(d, 14, 86, 78, 12, 0.3, 0.7)
    # the rope run out in a loop on the coins
    pts = [(40, 90), (30, 102), (46, 112), (70, 108), (78, 96), (66, 92)]
    d.line(sc(pts), fill=OL, width=int(4.4 * S), joint='curve')
    d.line(sc(pts), fill=ROPE, width=int(2.4 * S), joint='curve')
    coins(d, [(20, 60), (32, 56), (100, 96), (56, 100)])
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(12, 72), (104, 98)]), fill=SHADOW)
    drum(d, 14, 82, 72, 13, split=True)
    # the split: a dark crack along it and the halves sprung apart
    d.line(sc([(16, 72), (40, 70), (58, 74), (80, 71)]), fill=OL, width=int(2.8 * S))
    d.polygon(sc([(30, 70), (48, 69), (44, 73), (32, 73)]), fill=(60, 40, 24, 255))
    # rope ends hanging off the split drum
    for x in (34, 54):
        d.line(sc([(x, 85), (x - 3, 94), (x + 2, 100)]), fill=OL, width=int(4.4 * S), joint='curve')
        d.line(sc([(x, 85), (x - 3, 94), (x + 2, 100)]), fill=ROPE, width=int(2.4 * S), joint='curve')
    # the crank broken off and lying apart
    d.line(sc([(92, 100), (110, 92)]), fill=OL, width=int(5.4 * S))
    d.line(sc([(92, 100), (110, 92)]), fill=IRON2, width=int(3 * S))
    d.line(sc([(110, 92), (112, 80)]), fill=OL, width=int(5.4 * S))
    d.line(sc([(110, 92), (112, 80)]), fill=IRON2, width=int(3 * S))
    d.rounded_rectangle(sc([(108, 70), (116, 81)]), radius=2 * S, fill=WOOD, outline=OL, width=int(1.4 * S))
    coins(d, [(24, 96), (70, 100), (80, 92), (94, 60)])
    weed(d, 70, 60, 14)
    return im


save(a(), 'FallenWindlassA')
save(b(), 'FallenWindlassB')
save(c(), 'FallenWindlassC')
print('ok')
