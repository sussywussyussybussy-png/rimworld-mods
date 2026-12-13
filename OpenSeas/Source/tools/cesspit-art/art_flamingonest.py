# Round 256 of the perfect cesspit: the brine lake's flamingo colony, three ways (Graphic_Random). 1x1.
#   FlamingoNest/FlamingoNestA.png  a mud cone nest with a pink flamingo sitting on it, neck folded back over itself.
#   FlamingoNest/FlamingoNestB.png  a nest left a moment, one big white egg in the cup, a pink feather by it.
#   FlamingoNest/FlamingoNestC.png  a grey downy chick in the cup and its parent standing over it on one leg.
#   python art_flamingonest.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'FlamingoNest')
S = 4
OL = (52, 34, 34, 255)
MUD, MUD2, MUD3 = (150, 122, 96, 255), (116, 92, 72, 255), (184, 160, 132, 255)
PINK, PINK2, PINK3 = (244, 140, 150, 255), (214, 96, 112, 255), (255, 196, 196, 255)
BLACK = (36, 30, 34, 255)
EGG = (250, 248, 238, 255)
SHADOW = (40, 30, 20, 80)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def nest(d, x, y):
    # a truncated cone of mud, seen from the side and a little above, a cup in the top
    d.ellipse(sc([(x - 30, y + 4), (x + 30, y + 16)]), fill=SHADOW)
    d.polygon(sc([(x - 26, y + 10), (x - 16, y - 12), (x + 16, y - 12), (x + 26, y + 10)]), fill=MUD, outline=OL, width=int(1.8 * S))
    d.ellipse(sc([(x - 26, y + 2), (x + 26, y + 16)]), fill=MUD, outline=OL, width=int(1.8 * S))
    d.polygon(sc([(x - 24.6, y + 9), (x - 15, y - 11), (x + 15, y - 11), (x + 24.6, y + 9)]), fill=MUD)
    # the layers of mud it was built up in
    for k, yy in enumerate((y - 4, y + 3)):
        w = 19 + k * 4
        d.arc(sc([(x - w, yy - 4), (x + w, yy + 4)]), 10, 170, fill=MUD2, width=int(1.2 * S))
    d.line(sc([(x - 13, y - 8), (x - 21, y + 8)]), fill=MUD3, width=int(1.4 * S))
    # the rim and the cup
    d.ellipse(sc([(x - 17, y - 17), (x + 17, y - 7)]), fill=MUD3, outline=OL, width=int(1.6 * S))
    d.ellipse(sc([(x - 12, y - 15), (x + 12, y - 9)]), fill=MUD2)


def body(d, x0, y0, x1, y1, rear_left=True):
    # a teardrop body, pointed at the rear, the black flight feathers a short band along the rear of the folded wing
    my = (y0 + y1) / 2
    if rear_left:
        pts = [(x0 - 6, my - 4), (x0 + 6, y0 + 1), (x1 - 8, y0), (x1, my), (x1 - 8, y1), (x0 + 8, y1 - 1)]
        band = [(x0 - 4, my - 3.6), (x0 + 6, y0 + 3), (x0 + 12, my - 1), (x0 + 2, my + 1)]
    else:
        pts = [(x1 + 6, my - 4), (x1 - 6, y0 + 1), (x0 + 8, y0), (x0, my), (x0 + 8, y1), (x1 - 8, y1 - 1)]
        band = [(x1 + 4, my - 3.6), (x1 - 6, y0 + 3), (x1 - 12, my - 1), (x1 - 2, my + 1)]
    d.polygon(sc(pts), fill=PINK, outline=OL, width=int(1.8 * S))
    d.polygon(sc(band), fill=BLACK)
    d.arc(sc([(x0 + 8, y0 + 4), (x1 - 6, y1 + 2)]), 200, 320, fill=PINK3, width=int(1.6 * S))


def neck_head(d, pts, hx, hy, facing):
    d.line(sc(pts), fill=OL, width=int(6.6 * S), joint='curve')
    d.line(sc(pts), fill=PINK, width=int(3.8 * S), joint='curve')
    d.ellipse(sc([(hx - 6, hy - 5), (hx + 6, hy + 5)]), fill=PINK, outline=OL, width=int(1.6 * S))
    f = 1 if facing > 0 else -1
    # the beak: out, then bent sharply down, the bent half black
    beak = [(hx + f * 4, hy - 3), (hx + f * 12, hy - 1), (hx + f * 13, hy + 8), (hx + f * 9, hy + 9), (hx + f * 8, hy + 3), (hx + f * 4, hy + 3)]
    d.polygon(sc(beak), fill=PINK3, outline=OL, width=int(1.2 * S))
    d.polygon(sc([(hx + f * 11, hy + 2), (hx + f * 13, hy + 8), (hx + f * 9, hy + 9), (hx + f * 8.6, hy + 3)]), fill=BLACK)
    d.ellipse(sc([(hx - 1.5, hy - 2.5), (hx + 1.5, hy + 0.5)]), fill=(250, 220, 100, 255))
    d.ellipse(sc([(hx - 0.6, hy - 1.6), (hx + 0.6, hy - 0.4)]), fill=OL)


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    nest(d, 64, 100)
    body(d, 42, 68, 84, 90, True)
    neck_head(d, [(80, 76), (88, 60), (82, 46), (78, 36)], 80, 30, 1)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    nest(d, 64, 98)
    d.ellipse(sc([(56, 78), (70, 88)]), fill=EGG, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(59, 79.6), (63, 82.6)]), fill=(255, 255, 255, 255))
    # a feather dropped on the flat
    d.polygon(sc([(92, 110), (104, 100), (108, 102), (96, 112)]), fill=PINK3, outline=OL, width=S)
    d.line(sc([(90, 112), (106, 101)]), fill=PINK2, width=S)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    nest(d, 48, 102)
    # the chick in the cup
    d.ellipse(sc([(40, 76), (56, 90)]), fill=(196, 196, 200, 255), outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(46, 68), (56, 78)]), fill=(196, 196, 200, 255), outline=OL, width=int(1.4 * S))
    d.polygon(sc([(55, 72), (60, 74), (55, 76)]), fill=BLACK)
    d.ellipse(sc([(51, 71), (53, 73)]), fill=OL)
    # the parent standing over it on one leg, the other tucked up
    d.line(sc([(94, 120), (94, 100), (92, 88)]), fill=OL, width=int(3.6 * S))
    d.line(sc([(94, 120), (94, 100), (92, 88)]), fill=PINK2, width=int(1.8 * S))
    d.line(sc([(92, 88), (86, 96), (94, 98)]), fill=OL, width=int(3.6 * S))
    d.line(sc([(92, 88), (86, 96), (94, 98)]), fill=PINK2, width=int(1.8 * S))
    body(d, 76, 66, 108, 88, False)
    neck_head(d, [(80, 74), (72, 54), (66, 40), (60, 44), (62, 52)], 62, 54, -1)
    return im


save(a(), 'FlamingoNestA')
save(b(), 'FlamingoNestB')
save(c(), 'FlamingoNestC')
print('ok')
