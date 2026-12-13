# Round 314 of the perfect cesspit: tar blisters on the pits, domes of pitch pushed up by the gas under them, glossy
# and slow, three ways (Graphic_Random). 1x1.
#   TarBlisters/TarBlistersA.png  one big dome, tight and shining, with two small ones by it.
#   TarBlisters/TarBlistersB.png  a dome just burst: a ring of torn lip round a hollow, a drip of gas-sheen in it.
#   TarBlisters/TarBlistersC.png  a cluster of little ones, like a pot just off the boil, one with a bubble at its top.
#   python art_tarblisters.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'TarBlisters')
S = 4
OL = (6, 6, 10, 255)
T1, T2, T3 = (30, 30, 38, 255), (54, 56, 70, 255), (18, 18, 24, 255)
HI, HI2 = (150, 160, 190, 255), (230, 236, 250, 255)
SHEEN = [(120, 70, 150, 255), (60, 120, 150, 255), (150, 140, 70, 255)]


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def dome(d, x, y, r, h=0.8):
    # a low glossy dome: the skirt where it flows out into the pit, the dome, the long highlight
    d.ellipse(sc([(x - r * 1.25, y - r * 0.35), (x + r * 1.25, y + r * 0.75)]), fill=T3, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(x - r, y - r * h), (x + r, y + r * 0.55)]), fill=T1, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(x - r * 0.75, y - r * h * 0.85), (x + r * 0.45, y + r * 0.1)]), fill=T2)
    d.arc(sc([(x - r * 0.7, y - r * h * 0.8), (x + r * 0.3, y)]), 200, 280, fill=HI, width=int(2.2 * S))
    d.ellipse(sc([(x - r * 0.48, y - r * h * 0.62), (x - r * 0.26, y - r * h * 0.44)]), fill=HI2)


def a():
    im, d = new()
    dome(d, 92, 88, 11, 0.7)
    dome(d, 34, 74, 8, 0.7)
    dome(d, 62, 64, 26, 0.9)
    return im


def b():
    im, d = new(); rnd = random.Random(62)
    x, y, r = 64, 66, 28
    d.ellipse(sc([(x - r * 1.25, y - r * 0.5), (x + r * 1.25, y + r * 0.75)]), fill=T3, outline=OL, width=int(1.2 * S))
    # the torn lip: a ragged ring
    pts = []
    for k in range(28):
        a = 2 * math.pi * k / 28
        f = 1 + (rnd.uniform(-0.12, 0.2) if k % 2 else rnd.uniform(-0.05, 0.05))
        pts.append((x + math.cos(a) * r * f, y + math.sin(a) * r * 0.55 * f))
    d.polygon(sc(pts), fill=T1, outline=OL, width=int(1.4 * S))
    inner = [(x + (px - x) * 0.68, y + (py - y) * 0.68 + 2) for (px, py) in pts]
    d.polygon(sc(inner), fill=T3, outline=OL, width=int(1.2 * S))
    # the sheen of oil in the hollow
    for i, c in enumerate(SHEEN):
        d.arc(sc([(x - 12 + i * 2, y - 4 + i), (x + 12 - i * 2, y + 10 - i)]), 190, 340, fill=c, width=int(1.6 * S))
    # highlights on the rim
    for a in (3.6, 4.0, 4.4):
        hx, hy = x + math.cos(a) * r * 0.95, y + math.sin(a) * r * 0.5
        d.ellipse(sc([(hx - 2.2, hy - 1.2), (hx + 2.2, hy + 1.2)]), fill=HI)
    return im


def c():
    im, d = new(); rnd = random.Random(63)
    for (x, y, r) in sorted(((40, 52, 10), (76, 46, 12), (100, 70, 8), (30, 82, 9), (60, 84, 14), (88, 96, 9)), key=lambda q: q[1]):
        dome(d, x, y, r, 0.75)
    # a bubble standing on the biggest, about to go
    d.ellipse(sc([(55, 62), (67, 74)]), fill=(70, 74, 92, 200), outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(57, 64), (61, 67)]), fill=HI2)
    return im


save(a(), 'TarBlistersA')
save(b(), 'TarBlistersB')
save(c(), 'TarBlistersC')
print('ok')
