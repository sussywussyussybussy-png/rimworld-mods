# Round 300 of the perfect cesspit: star jelly, the rot of the stars, lying in lumps on the starfall's black where the
# small stars came down, three ways (Graphic_Random). 1x1.
#   StarJelly/StarJellyA.png  one great glossy lump, grey-violet and clear, bubbles caught in it.
#   StarJelly/StarJellyB.png  three small lumps strewn in a line, as if dropped one after another.
#   StarJelly/StarJellyC.png  a lump gone slack and spread over the dust, a black cinder of star sunk in the middle.
#   python art_starjelly.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'StarJelly')
S = 4
OL = (40, 34, 56, 255)
JEL, JEL2, JEL3 = (176, 168, 214, 190), (210, 204, 240, 210), (130, 120, 176, 200)
HI = (250, 250, 255, 255)
BUB = (236, 234, 252, 200)
CINDER, CINDER2 = (24, 22, 28, 255), (90, 86, 104, 255)
SHADOW = (0, 0, 0, 55)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def blob(rnd, cx, cy, rx, ry, n=30, j=0.08):
    ph = rnd.uniform(0, 6.3)
    return [(cx + math.cos(2 * math.pi * k / n) * rx * (1 + j * math.sin(3 * 2 * math.pi * k / n + ph) + rnd.uniform(-j / 3, j / 3)),
             cy + math.sin(2 * math.pi * k / n) * ry * (1 + j * math.sin(3 * 2 * math.pi * k / n + ph) + rnd.uniform(-j / 3, j / 3))) for k in range(n)]


def lump(im, rnd, cx, cy, rx, ry, bubbles=6, cinder=False):
    sh = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(sh).ellipse(sc([(cx - rx * 1.05, cy - ry * 0.2), (cx + rx * 1.2, cy + ry * 1.25)]), fill=SHADOW)
    im.alpha_composite(sh)
    lay = Image.new('RGBA', im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(lay)
    d.polygon(sc(blob(rnd, cx, cy, rx, ry)), fill=JEL, outline=OL, width=int(1.4 * S))
    # the deeper body, and a brighter dome on top
    d.polygon(sc(blob(rnd, cx + rx * 0.08, cy + ry * 0.18, rx * 0.72, ry * 0.62)), fill=JEL3)
    d.polygon(sc(blob(rnd, cx - rx * 0.1, cy - ry * 0.12, rx * 0.62, ry * 0.5)), fill=JEL2)
    if cinder:
        d.polygon(sc(blob(rnd, cx + 1, cy + 2, rx * 0.22, ry * 0.26, 12, 0.3)), fill=CINDER, outline=OL, width=int(1 * S))
        d.line(sc([(cx - rx * 0.08, cy - ry * 0.05), (cx + rx * 0.05, cy - ry * 0.15)]), fill=CINDER2, width=int(1 * S))
    for k in range(bubbles):
        a = rnd.uniform(0, 2 * math.pi); r = math.sqrt(rnd.uniform(0, 1)) * 0.65
        bx, by, br = cx + math.cos(a) * rx * r, cy + math.sin(a) * ry * r, rnd.uniform(0.9, 2.2)
        d.ellipse(sc([(bx - br, by - br), (bx + br, by + br)]), outline=BUB, width=int(0.7 * S))
    # the wet shine
    d.arc(sc([(cx - rx * 0.75, cy - ry * 0.8), (cx + rx * 0.3, cy + ry * 0.2)]), 190, 260, fill=HI, width=int(2 * S))
    d.ellipse(sc([(cx - rx * 0.42, cy - ry * 0.55), (cx - rx * 0.26, cy - ry * 0.38)]), fill=HI)
    im.alpha_composite(lay)


def a():
    im, d = new(); rnd = random.Random(41)
    lump(im, rnd, 64, 66, 36, 26, bubbles=10)
    return im


def b():
    im, d = new(); rnd = random.Random(42)
    for (x, y, r) in ((34, 46, 13), (62, 66, 16), (94, 86, 12)):
        lump(im, rnd, x, y, r, r * 0.72, bubbles=3)
    return im


def c():
    im, d = new(); rnd = random.Random(43)
    lump(im, rnd, 64, 68, 44, 22, bubbles=7, cinder=True)
    return im


save(a(), 'StarJellyA')
save(b(), 'StarJellyB')
save(c(), 'StarJellyC')
print('ok')
