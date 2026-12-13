# Round 262 of the perfect cesspit: the pilgrims' tin hearts pinned into the beating heart's walls, three ways
# (Graphic_Random). 1x1.
#   TinHearts/TinHeartsA.png  a cluster of little stamped tin hearts pinned into the warm red floor-wall, ribbons through them.
#   TinHearts/TinHeartsB.png  one bigger silver heart with a flame stamped on it, a few tin ones round it, a folded note.
#   TinHearts/TinHeartsC.png  a ring of tin hearts round a candle stub burned out long ago, a sprig of dried flowers.
#   python art_tinhearts.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'TinHearts')
S = 4
OL = (40, 20, 24, 255)
TIN, TIN2, TIN3 = (186, 188, 196, 255), (130, 132, 142, 255), (244, 246, 250, 255)
SIL, SIL2 = (220, 222, 232, 255), (160, 162, 176, 255)
RIBBONS = [(214, 60, 70, 255), (70, 110, 200, 255), (240, 200, 70, 255), (90, 170, 110, 255)]
PATCH = (150, 60, 66, 110)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def heart(d, x, y, r, fill=TIN, shade=TIN2, mark=None):
    # two lobes and a point
    d.ellipse(sc([(x - r, y - r * 0.9), (x, y + r * 0.1)]), fill=OL)
    d.ellipse(sc([(x, y - r * 0.9), (x + r, y + r * 0.1)]), fill=OL)
    d.polygon(sc([(x - r * 1.02, y - r * 0.3), (x + r * 1.02, y - r * 0.3), (x, y + r * 1.15)]), fill=OL)
    k = r * 0.16
    d.ellipse(sc([(x - r + k, y - r * 0.9 + k), (x - k * 0.3, y + r * 0.1 - k)]), fill=fill)
    d.ellipse(sc([(x + k * 0.3, y - r * 0.9 + k), (x + r - k, y + r * 0.1 - k)]), fill=fill)
    d.polygon(sc([(x - r + k * 1.1, y - r * 0.32), (x + r - k * 1.1, y - r * 0.32), (x, y + r * 1.15 - k * 1.6)]), fill=fill)
    d.ellipse(sc([(x - r * 0.7, y - r * 0.62), (x - r * 0.35, y - r * 0.3)]), fill=TIN3)
    d.line(sc([(x + r * 0.1, y + r * 0.7), (x + r * 0.5, y + r * 0.1)]), fill=shade, width=int(1 * S))
    if mark == 'flame':
        d.polygon(sc([(x, y - r * 0.5), (x + r * 0.25, y), (x, y + r * 0.35), (x - r * 0.25, y)]), fill=shade)
    # the pin through the top
    d.ellipse(sc([(x - 1, y - r * 0.4 - 1), (x + 1, y - r * 0.4 + 1)]), fill=OL)


def ribbon(d, x, y, col, l, lean):
    d.line(sc([(x, y), (x + lean * 0.5, y + l * 0.5), (x + lean, y + l)]), fill=OL, width=int(3.4 * S), joint='curve')
    d.line(sc([(x, y), (x + lean * 0.5, y + l * 0.5), (x + lean, y + l)]), fill=col, width=int(1.8 * S), joint='curve')


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(4)
    d.ellipse(sc([(22, 46), (106, 104)]), fill=PATCH)
    spots = [(44, 60), (64, 54), (84, 62), (52, 80), (74, 80), (62, 96), (90, 86), (36, 84)]
    for k, (x, y) in enumerate(spots):
        ribbon(d, x, y + 6, RIBBONS[k % 4], rnd.uniform(10, 16), rnd.uniform(-5, 5))
    for (x, y) in spots:
        heart(d, x, y, rnd.uniform(6, 8))
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(7)
    d.ellipse(sc([(24, 44), (104, 106)]), fill=PATCH)
    ribbon(d, 64, 82, RIBBONS[0], 18, -6)
    ribbon(d, 68, 82, RIBBONS[2], 16, 6)
    heart(d, 64, 70, 15, SIL, SIL2, 'flame')
    for k, (x, y) in enumerate(((38, 58), (90, 60), (40, 90), (88, 92))):
        ribbon(d, x, y + 5, RIBBONS[(k + 1) % 4], 11, rnd.uniform(-4, 4))
        heart(d, x, y, 6)
    # a folded note tucked under the big heart
    d.polygon(sc([(74, 92), (92, 98), (88, 106), (70, 100)]), fill=(240, 232, 212, 255), outline=OL, width=int(1.2 * S))
    d.line(sc([(74, 97), (86, 101)]), fill=(150, 140, 120, 255), width=S)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(11)
    d.ellipse(sc([(22, 46), (106, 106)]), fill=PATCH)
    # the burned-out candle stub in the middle, wax run out round it
    d.ellipse(sc([(54, 80), (74, 90)]), fill=(240, 232, 210, 255), outline=OL, width=int(1.2 * S))
    d.rectangle(sc([(60, 72), (68, 85)]), fill=(240, 232, 210, 255), outline=OL, width=int(1.2 * S))
    d.line(sc([(64, 72), (64, 68)]), fill=OL, width=int(1.4 * S))
    for k in range(7):
        import math
        a = k * 6.28 / 7 + 0.3
        x, y = 64 + math.cos(a) * 30, 78 + math.sin(a) * 20
        ribbon(d, x, y + 5, RIBBONS[k % 4], rnd.uniform(8, 12), rnd.uniform(-4, 4))
        heart(d, x, y, 6)
    # dried flowers laid by it
    d.line(sc([(70, 96), (94, 104)]), fill=(110, 120, 70, 255), width=int(1.6 * S))
    for (x, y) in ((92, 100), (96, 106), (88, 105)):
        d.ellipse(sc([(x - 2.4, y - 2.4), (x + 2.4, y + 2.4)]), fill=(200, 150, 180, 255), outline=OL, width=S)
    return im


save(a(), 'TinHeartsA')
save(b(), 'TinHeartsB')
save(c(), 'TinHeartsC')
print('ok')
