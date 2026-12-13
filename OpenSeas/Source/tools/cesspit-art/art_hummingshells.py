# Round 246 of the perfect cesspit: great shells in the bone choir's sand, humming, three ways (Graphic_Random). 1x1.
#   HummingShells/HummingShellsA.png  one great whelk half sunk, its pink mouth up, rings in the sand round it from the hum.
#   HummingShells/HummingShellsB.png  two smaller whelks, a hermit crab looking out of one.
#   HummingShells/HummingShellsC.png  a great banded turban shell on its side, and a cowrie beside it.
#   python art_hummingshells.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'HummingShells')
S = 4
OL = (60, 46, 38, 255)
SH, SH2, SH3 = (236, 222, 196, 255), (198, 172, 136, 255), (250, 244, 230, 255)
BAND = (172, 120, 84, 255)
PINK, PINK2 = (240, 168, 160, 255), (206, 120, 120, 255)
RING = (120, 104, 84, 90)
SHADOW = (40, 32, 26, 90)
CRAB, CRAB2 = (220, 104, 60, 255), (170, 66, 40, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def rings(d, x, y, rs):
    for r in rs:
        d.arc(sc([(x - r, y - r * 0.5), (x + r, y + r * 0.5)]), 0, 360, fill=RING, width=int(1.4 * S))


def whelk(d, x, y, s, flip=1):
    # spire up and back (to the left when flip=1), the body whorl round the mouth, the mouth pink and open up-right
    d.ellipse(sc([(x - 24 * s, y + 2 * s), (x + 26 * s, y + 16 * s)]), fill=SHADOW)
    whorls = [(-18, -18, 6), (-13, -12, 8.5), (-7, -5, 12), (0, 3, 17)]
    for (dx, dy, r) in whorls:
        cx, cy = x + dx * s * flip, y + dy * s
        d.ellipse(sc([(cx - r * s, cy - r * 0.8 * s), (cx + r * s, cy + r * 0.8 * s)]), fill=SH, outline=OL, width=int(1.6 * S))
        d.arc(sc([(cx - r * s, cy - r * 0.8 * s), (cx + r * s, cy + r * 0.8 * s)]), 200, 320, fill=SH3, width=int(1.4 * S))
        d.arc(sc([(cx - r * 0.8 * s, cy - r * 0.55 * s), (cx + r * 0.8 * s, cy + r * 0.6 * s)]), 20, 160, fill=BAND, width=int(1.4 * S))
    # knobs along the shoulder
    for k in range(4):
        a = math.radians(200 + k * 30)
        kx, ky = x + math.cos(a) * 15 * s * flip, y + 3 * s + math.sin(a) * 12 * s
        d.ellipse(sc([(kx - 2 * s, ky - 2 * s), (kx + 2 * s, ky + 2 * s)]), fill=SH2, outline=OL, width=int(1 * S))
    # the mouth and its flared lip: a long teardrop opening up and outward
    mx, my = x + 8 * s * flip, y + 1 * s
    def drop(rx, ry, n=28):
        pts = []
        for k in range(n):
            t = 2 * math.pi * k / n
            r = 1 + 0.35 * math.cos(t)
            px, py = math.cos(t) * rx * r, math.sin(t) * ry
            a = math.radians(-35)
            pts.append((mx + (px * math.cos(a) - py * math.sin(a)) * s * flip, my + (px * math.sin(a) + py * math.cos(a)) * s))
        return pts
    d.polygon(sc(drop(11, 8)), fill=SH3, outline=OL, width=int(1.6 * S))
    d.polygon(sc(drop(8, 5.2)), fill=PINK, outline=PINK2, width=int(1 * S))
    d.line(sc([(mx - 2 * s * flip, my + 1 * s), (mx + 5 * s * flip, my - 3 * s)]), fill=PINK2, width=int(1.4 * S))
    return mx, my


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rings(d, 66, 76, (34, 44, 54))
    whelk(d, 66, 70, 1.7)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rings(d, 70, 80, (40, 50))
    whelk(d, 42, 56, 1.0, flip=-1)
    mx, my = whelk(d, 82, 84, 1.2)
    # the hermit crab looking out of the right one: eyes on stalks, a claw over the lip
    for ex in (-3, 3):
        d.line(sc([(mx + 6 + ex, my - 2), (mx + 7 + ex * 1.5, my - 10)]), fill=OL, width=int(1.6 * S))
        d.ellipse(sc([(mx + 5.5 + ex * 1.5, my - 12.5), (mx + 8.5 + ex * 1.5, my - 9.5)]), fill=(30, 26, 26, 255))
    d.ellipse(sc([(mx + 4, my - 4), (mx + 16, my + 4)]), fill=CRAB, outline=OL, width=int(1.4 * S))
    d.polygon(sc([(mx + 14, my - 2), (mx + 22, my - 6), (mx + 24, my), (mx + 16, my + 3)]), fill=CRAB, outline=OL, width=int(1.2 * S))
    d.line(sc([(mx + 20, my - 5), (mx + 23, my - 2)]), fill=CRAB2, width=int(1 * S))
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rings(d, 58, 74, (36, 48))
    # the turban shell on its side: a round body, banded, its round mouth toward us with a pearly lining
    d.ellipse(sc([(20, 70), (100, 94)]), fill=SHADOW)
    d.ellipse(sc([(22, 34), (92, 88)]), fill=SH, outline=OL, width=int(1.8 * S))
    for k, r in enumerate((30, 22, 14)):
        d.arc(sc([(57 - r - 8 + k * 3, 61 - r * 0.78), (57 + r - 8 + k * 3, 61 + r * 0.78)]), 150, 390, fill=BAND, width=int(2.2 * S))
    d.ellipse(sc([(30, 40), (48, 52)]), fill=SH3)
    d.ellipse(sc([(64, 56), (96, 84)]), fill=SH3, outline=OL, width=int(1.6 * S))
    d.ellipse(sc([(69, 61), (91, 80)]), fill=(214, 220, 232, 255), outline=PINK2, width=int(1 * S))
    d.ellipse(sc([(74, 64), (84, 72)]), fill=(246, 246, 252, 255))
    # the cowrie
    d.ellipse(sc([(92, 92), (116, 108)]), fill=(206, 150, 96, 255), outline=OL, width=int(1.4 * S))
    d.line(sc([(95, 101), (113, 99)]), fill=OL, width=int(1.4 * S))
    for x in range(97, 113, 3):
        d.line(sc([(x, 99), (x, 102)]), fill=OL, width=int(0.8 * S))
    d.ellipse(sc([(96, 94), (104, 98)]), fill=(240, 210, 170, 255))
    return im


save(a(), 'HummingShellsA')
save(b(), 'HummingShellsB')
save(c(), 'HummingShellsC')
print('ok')
