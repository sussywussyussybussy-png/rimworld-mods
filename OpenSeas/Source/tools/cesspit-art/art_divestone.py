# Round 269 of the perfect cesspit: the pearl divers' weight stones, three ways (Graphic_Random). 1x1.
#   DiveStone/DiveStoneA.png  a round stone with a hole bored through, its rope going up out of the picture, a net bag of clams by it.
#   DiveStone/DiveStoneB.png  a squared stone bound in rope, the rope coiled slack on the sand, a clam knife stuck in the sand.
#   DiveStone/DiveStoneC.png  a stone with a wooden toggle, the net bag tipped open and clams and one pearl rolled out.
#   python art_divestone.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'DiveStone')
S = 4
OL = (22, 22, 28, 255)
STONE, STONE2, STONE3 = (130, 136, 146, 255), (96, 102, 112, 255), (170, 176, 186, 255)
ROPE, ROPE2 = (206, 182, 128, 255), (160, 136, 88, 255)
NET = (120, 150, 140, 255)
CLAM, CLAM2 = (182, 160, 150, 255), (140, 120, 112, 255)
PEARL, PEARL2 = (246, 242, 236, 255), (210, 220, 236, 255)
WOOD, WOOD2 = (150, 108, 64, 255), (110, 76, 44, 255)
STEEL = (190, 196, 204, 255)
SHADOW = (10, 10, 16, 80)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def rope(d, pts, w=2.6):
    d.line(sc(pts), fill=OL, width=int((w + 2) * S), joint='curve')
    d.line(sc(pts), fill=ROPE, width=int(w * S), joint='curve')
    for i in range(len(pts) - 1):
        (x0, y0), (x1, y1) = pts[i], pts[i + 1]
        mx, my = (x0 + x1) / 2, (y0 + y1) / 2
        d.line(sc([(mx - 1, my - 1), (mx + 1, my + 1)]), fill=ROPE2, width=S)


def clam(d, x, y, r=6, open_=False):
    d.pieslice(sc([(x - r, y - r), (x + r, y + r)]), 180, 360, fill=CLAM, outline=OL, width=int(1.4 * S))
    d.line(sc([(x - r, y), (x + r, y)]), fill=OL, width=int(1.4 * S))
    for k in (-0.5, 0, 0.5):
        d.line(sc([(x, y), (x + k * r * 1.6, y - r * 0.8)]), fill=CLAM2, width=S)


def bag(d, x, y, w=22, h=18):
    d.ellipse(sc([(x - w / 2 - 4, y + h / 2 - 2), (x + w / 2 + 4, y + h / 2 + 6)]), fill=SHADOW)
    d.ellipse(sc([(x - w / 2, y - h / 2), (x + w / 2, y + h / 2)]), fill=(80, 100, 96, 255), outline=OL, width=int(1.8 * S))
    for k in range(-2, 3):
        clam(d, x + k * 4.5, y + 2 - abs(k) * 1.4, 4)
    for k in range(-3, 4):
        d.line(sc([(x + k * 3.2 - 4, y - h / 2 + 1), (x + k * 3.2 + 4, y + h / 2 - 1)]), fill=NET, width=S)
        d.line(sc([(x + k * 3.2 + 4, y - h / 2 + 1), (x + k * 3.2 - 4, y + h / 2 - 1)]), fill=NET, width=S)
    d.line(sc([(x - 5, y - h / 2), (x, y - h / 2 - 5), (x + 5, y - h / 2)]), fill=OL, width=int(2.4 * S))


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(22, 84), (84, 102)]), fill=SHADOW)
    d.ellipse(sc([(24, 52), (80, 96)]), fill=STONE, outline=OL, width=int(2.2 * S))
    d.ellipse(sc([(30, 56), (58, 74)]), fill=STONE3)
    d.ellipse(sc([(60, 74), (76, 90)]), fill=STONE2)
    d.ellipse(sc([(46, 66), (58, 78)]), fill=(40, 42, 48, 255), outline=OL, width=int(1.4 * S))
    rope(d, [(52, 70), (56, 56), (62, 42), (66, 26), (68, 12)])
    bag(d, 96, 82, 28, 22)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(28, 80), (92, 100)]), fill=SHADOW)
    d.polygon(sc([(32, 58), (84, 54), (88, 86), (34, 92)]), fill=STONE, outline=OL, width=int(2.2 * S))
    d.polygon(sc([(66, 56), (84, 54), (88, 86), (68, 88)]), fill=STONE2)
    d.polygon(sc([(36, 60), (60, 58), (56, 66), (38, 68)]), fill=STONE3)
    rope(d, [(34, 72), (86, 68)])
    rope(d, [(58, 56), (60, 90)])
    # the slack rope coiled on the sand
    for r in (13, 9, 5):
        d.ellipse(sc([(30 - r, 108 - r * 0.5), (30 + r, 108 + r * 0.5)]), outline=OL, width=int(4.4 * S))
        d.ellipse(sc([(30 - r, 108 - r * 0.5), (30 + r, 108 + r * 0.5)]), outline=ROPE, width=int(2.4 * S))
    rope(d, [(40, 104), (50, 96), (58, 90)])
    # the clam knife stuck in the sand
    d.polygon(sc([(100, 64), (104, 64), (103, 86), (101, 86)]), fill=STEEL, outline=OL, width=int(1.2 * S))
    d.rectangle(sc([(98, 50), (106, 64)]), fill=WOOD, outline=OL, width=int(1.4 * S))
    d.line(sc([(102, 52), (102, 62)]), fill=WOOD2, width=S)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(14, 78), (70, 98)]), fill=SHADOW)
    d.ellipse(sc([(16, 50), (66, 92)]), fill=STONE, outline=OL, width=int(2.2 * S))
    d.ellipse(sc([(22, 54), (48, 70)]), fill=STONE3)
    rope(d, [(42, 56), (44, 40), (48, 24), (50, 10)])
    # the wooden toggle on the rope
    d.rounded_rectangle(sc([(38, 34), (54, 40)]), radius=2 * S, fill=WOOD, outline=OL, width=int(1.4 * S))
    # the net bag tipped over, clams rolled out and one pearl in an open shell
    bag(d, 88, 68, 26, 20)
    clam(d, 82, 94, 6)
    clam(d, 104, 90, 5)
    x, y = 98, 104
    d.ellipse(sc([(x - 9, y - 4), (x + 9, y + 6)]), fill=CLAM, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(x - 6, y - 2), (x + 6, y + 4)]), fill=(236, 220, 226, 255))
    d.ellipse(sc([(x - 3, y - 2.6), (x + 3, y + 3.4)]), fill=PEARL, outline=OL, width=S)
    d.ellipse(sc([(x - 1.6, y - 1.4), (x, y)]), fill=(255, 255, 255, 255))
    return im


save(a(), 'DiveStoneA')
save(b(), 'DiveStoneB')
save(c(), 'DiveStoneC')
print('ok')
