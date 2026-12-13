# Round 266 of the perfect cesspit: the hollow moon's frost and the moon hare's mortars, three ways each (Graphic_Random). 1x1.
#   ShadowFrost/ShadowFrostA-C.png  white crusts of frost grown on the dust in a crater's shadow: a feathered crust,
#                                   a cluster of needles, a frozen skin over a dip with a crack across it.
#   HareMortar/HareMortarA-C.png    the moon hare's stone mortar: with the pestle lying in it and pale herb at the bottom,
#                                   tipped on its side with the pounded stuff spilt, and one with a sprig of herb laid by it.
#   python art_shadowfrost_haremortar.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

ROOT = sys.argv[1]
S = 4
OL = (20, 22, 32, 255)
FROST, FROST2, FROST3 = (226, 238, 250, 255), (170, 196, 224, 255), (255, 255, 255, 255)
ICE = (140, 176, 214, 200)
STONE, STONE2, STONE3 = (190, 186, 176, 255), (142, 138, 130, 255), (222, 218, 208, 255)
HERB, HERB2 = (220, 234, 196, 255), (150, 190, 120, 255)
LEAF, LEAF2 = (120, 170, 96, 255), (84, 130, 70, 255)
SHADOW = (8, 8, 14, 80)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, folder, name):
    d = os.path.join(ROOT, folder)
    os.makedirs(d, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(d, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def feather(d, x, y, ang, ln, w=2.2):
    a = math.radians(ang)
    ex, ey = x + math.cos(a) * ln, y + math.sin(a) * ln
    d.line(sc([(x, y), (ex, ey)]), fill=OL, width=int((w + 2) * S))
    d.line(sc([(x, y), (ex, ey)]), fill=FROST, width=int(w * S))
    for k in range(1, 4):
        t = k / 4.0
        bx, by = x + (ex - x) * t, y + (ey - y) * t
        for s in (-1, 1):
            b = a + s * 0.8
            fx, fy = bx + math.cos(b) * ln * 0.22, by + math.sin(b) * ln * 0.22
            d.line(sc([(bx, by), (fx, fy)]), fill=OL, width=int(3.2 * S))
            d.line(sc([(bx, by), (fx, fy)]), fill=FROST3, width=int(1.4 * S))


def frost_a():
    im, d = new()
    rnd = random.Random(2)
    d.ellipse(sc([(18, 40), (110, 98)]), fill=FROST2, outline=OL, width=int(2 * S))
    d.ellipse(sc([(26, 46), (100, 90)]), fill=FROST)
    for k in range(9):
        ang = k * 40 + rnd.uniform(-10, 10)
        feather(d, 64, 69, ang, rnd.uniform(18, 30))
    d.ellipse(sc([(58, 63), (70, 75)]), fill=FROST3, outline=OL, width=int(1.4 * S))
    return im


def frost_b():
    im, d = new()
    rnd = random.Random(7)
    d.ellipse(sc([(24, 78), (104, 102)]), fill=FROST2, outline=OL, width=int(1.6 * S))
    needles = [(30, 90, 22), (42, 92, 34), (54, 94, 46), (66, 93, 38), (78, 92, 28), (90, 90, 20), (48, 86, 26), (72, 86, 30)]
    for x, y, h in needles:
        lean = rnd.uniform(-6, 6)
        d.polygon(sc([(x - 4, y), (x + 4, y), (x + lean, y - h)]), fill=FROST, outline=OL, width=int(1.6 * S))
        d.line(sc([(x - 1, y - 2), (x + lean * 0.8 - 0.5, y - h + 4)]), fill=FROST3, width=int(1.2 * S))
        d.line(sc([(x + 2, y - 2), (x + lean * 0.8 + 1.5, y - h + 6)]), fill=FROST2, width=int(1 * S))
    return im


def frost_c():
    im, d = new()
    d.ellipse(sc([(14, 44), (114, 100)]), fill=FROST2, outline=OL, width=int(2 * S))
    d.ellipse(sc([(24, 52), (104, 92)]), fill=ICE, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(30, 56), (70, 72)]), fill=(200, 222, 244, 220))
    # the crack across it
    d.line(sc([(30, 80), (46, 72), (58, 76), (74, 64), (92, 66)]), fill=OL, width=int(2 * S))
    d.line(sc([(58, 76), (64, 86)]), fill=OL, width=int(1.6 * S))
    # frost feathers growing in from the rim
    for ang in (200, 250, 300, 20, 330):
        a = math.radians(ang)
        feather(d, 64 + math.cos(a) * 46, 72 + math.sin(a) * 24, ang + 180, 12, 1.8)
    return im


def mortar(d, cx, cy, tipped=False):
    d.ellipse(sc([(cx - 30, cy + 6), (cx + 34, cy + 24)]), fill=SHADOW)
    if not tipped:
        # the bowl: a squat stone cup with its rim in view
        d.polygon(sc([(cx - 26, cy - 10), (cx + 26, cy - 10), (cx + 20, cy + 14), (cx - 20, cy + 14)]), fill=STONE, outline=OL, width=int(2 * S))
        d.polygon(sc([(cx + 8, cy - 8), (cx + 24, cy - 8), (cx + 19, cy + 12), (cx + 8, cy + 12)]), fill=STONE2)
        d.rectangle(sc([(cx - 22, cy + 12), (cx + 22, cy + 18)]), fill=STONE2, outline=OL, width=int(1.6 * S))
        d.ellipse(sc([(cx - 26, cy - 20), (cx + 26, cy)]), fill=STONE3, outline=OL, width=int(2 * S))
        d.ellipse(sc([(cx - 20, cy - 16), (cx + 20, cy - 4)]), fill=STONE2)
        d.ellipse(sc([(cx - 14, cy - 13), (cx + 14, cy - 5)]), fill=HERB)
        d.ellipse(sc([(cx - 6, cy - 11), (cx + 2, cy - 7)]), fill=HERB2)
    else:
        d.ellipse(sc([(cx - 4, cy - 16), (cx + 30, cy + 16)]), fill=STONE2, outline=OL, width=int(2 * S))
        d.polygon(sc([(cx - 22, cy - 14), (cx + 13, cy - 16), (cx + 13, cy + 16), (cx - 18, cy + 12)]), fill=STONE, outline=OL, width=int(2 * S))
        d.ellipse(sc([(cx + 0, cy - 12), (cx + 26, cy + 12)]), fill=(90, 86, 80, 255), outline=OL, width=int(1.6 * S))
        # the pounded stuff spilt on the dust
        d.ellipse(sc([(cx + 22, cy + 0), (cx + 48, cy + 14)]), fill=HERB, outline=OL, width=int(1.2 * S))
        d.ellipse(sc([(cx + 30, cy + 4), (cx + 38, cy + 9)]), fill=HERB2)


def pestle(d, x0, y0, x1, y1):
    d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int(9 * S))
    d.line(sc([(x0, y0), (x1, y1)]), fill=STONE3, width=int(5.6 * S))
    d.ellipse(sc([(x1 - 6, y1 - 6), (x1 + 6, y1 + 6)]), fill=STONE3, outline=OL, width=int(1.8 * S))


def sprig(d, x, y, ang, ln):
    a = math.radians(ang)
    ex, ey = x + math.cos(a) * ln, y + math.sin(a) * ln
    d.line(sc([(x, y), (ex, ey)]), fill=OL, width=int(3 * S))
    d.line(sc([(x, y), (ex, ey)]), fill=LEAF2, width=int(1.4 * S))
    for k in range(1, 5):
        t = k / 5.0
        bx, by = x + (ex - x) * t, y + (ey - y) * t
        for s in (-1, 1):
            b = a + s * 1.0
            lx, ly = bx + math.cos(b) * 6, by + math.sin(b) * 6
            d.ellipse(sc([(lx - 3, ly - 2.2), (lx + 3, ly + 2.2)]), fill=LEAF, outline=OL, width=int(1 * S))
    d.ellipse(sc([(ex - 3, ey - 3), (ex + 3, ey + 3)]), fill=HERB, outline=OL, width=int(1 * S))


def mortar_a():
    im, d = new()
    mortar(d, 60, 74)
    pestle(d, 64, 64, 92, 36)
    return im


def mortar_b():
    im, d = new()
    mortar(d, 50, 70, tipped=True)
    pestle(d, 24, 96, 56, 102)
    return im


def mortar_c():
    im, d = new()
    mortar(d, 56, 70)
    pestle(d, 26, 98, 50, 104)
    sprig(d, 80, 98, -40, 26)
    return im


save(frost_a(), 'ShadowFrost', 'ShadowFrostA')
save(frost_b(), 'ShadowFrost', 'ShadowFrostB')
save(frost_c(), 'ShadowFrost', 'ShadowFrostC')
save(mortar_a(), 'HareMortar', 'HareMortarA')
save(mortar_b(), 'HareMortar', 'HareMortarB')
save(mortar_c(), 'HareMortar', 'HareMortarC')
print('ok')
