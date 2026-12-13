# Round 312 of the perfect cesspit: baleen on the whale fall's floor, the plates that fell out of the jaw as it rotted
# and were carried off across the silt, three ways (Graphic_Random). 1x1.
#   Baleen/BaleenA.png  a rack of plates still joined at the gum, lying on its side, fringe out.
#   Baleen/BaleenB.png  three loose plates fallen across one another.
#   Baleen/BaleenC.png  a curved length of rack, the longest plates at one end.
#   python art_baleen.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'Baleen')
S = 4
OL = (16, 14, 16, 255)
PL1, PL2, PL3 = (52, 50, 56, 255), (84, 80, 86, 255), (36, 34, 40, 255)
FR1, FR2 = (196, 184, 156, 255), (228, 218, 190, 255)
GUM = (150, 112, 100, 255)
SHADOW = (0, 0, 0, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def plate(d, rnd, bx, by, ang, l, w, shade=True):
    """one plate: a long tapering blade from its base (bx, by) along ang, the inner edge fringed with bristles"""
    ca, sa = math.cos(ang), math.sin(ang)
    px, py = -sa, ca
    def at(u, v): return (bx + ca * u + px * v, by + sa * u + py * v)
    outer = [at(u * l, -w * (1 - u) ** 0.8) for u in [k / 10 for k in range(11)]]
    inner = [at(u * l, w * 0.15 * (1 - u)) for u in [k / 10 for k in range(10, -1, -1)]]
    if shade: d.polygon(sc([(x + 2.5, y + 3) for (x, y) in outer + inner]), fill=SHADOW)
    # the fringe first, so the blade sits on it
    for k in range(int(l / 1.6)):
        u = k * 1.6 / l
        x0, y0 = at(u * l, w * 0.1 * (1 - u))
        fl = 4 + 3 * (1 - u) + rnd.uniform(-1, 1.5)
        d.line(sc([(x0, y0), (x0 + px * fl + ca * 1.5, y0 + py * fl + sa * 1.5)]), fill=OL, width=int(1.6 * S))
    for k in range(int(l / 1.6)):
        u = k * 1.6 / l
        x0, y0 = at(u * l, w * 0.1 * (1 - u))
        fl = 4 + 3 * (1 - u) + rnd.uniform(-1, 1.5)
        d.line(sc([(x0, y0), (x0 + px * fl + ca * 1.5, y0 + py * fl + sa * 1.5)]), fill=rnd.choice((FR1, FR2)), width=int(0.8 * S))
    d.polygon(sc(outer + inner), fill=PL1, outline=OL, width=int(1.3 * S))
    for k in range(1, 4):
        v = -w * k / 4.5
        d.line(sc([at(0, v), at(l * (1 - k / 5.0), v * 0.4)]), fill=PL2 if k == 1 else PL3, width=int(0.8 * S))


def rack(d, rnd, pts, angs, lens, w):
    # the gum strip along the bases, then the plates from it
    for i in range(len(pts)):
        plate(d, rnd, pts[i][0], pts[i][1], angs[i], lens[i], w)
    d.line(sc(pts), fill=OL, width=int(5 * S), joint='curve')
    d.line(sc(pts), fill=GUM, width=int(3 * S), joint='curve')


def a():
    im, d = new(); rnd = random.Random(41)
    n = 7
    pts = [(24 + i * 12.5, 96 - i * 3) for i in range(n)]
    angs = [-math.pi / 2 - 0.3 for i in range(n)]
    lens = [36 + 18 * math.sin(math.pi * i / (n - 1)) for i in range(n)]
    rack(d, rnd, pts, angs, lens, 10)
    return im


def b():
    im, d = new(); rnd = random.Random(42)
    plate(d, rnd, 20, 84, -0.5, 64, 11)
    plate(d, rnd, 34, 108, -0.12, 70, 11)
    plate(d, rnd, 104, 98, -2.4, 56, 10)
    return im


def c():
    im, d = new(); rnd = random.Random(43)
    n = 6
    pts = [(28 + i * 13, 70 + 18 * math.sin(math.pi * i / (n - 1) * 0.9)) for i in range(n)]
    angs = [-math.pi / 2 - 0.55 + i * 0.08 for i in range(n)]
    lens = [48 - 4 * i for i in range(n)]
    rack(d, rnd, pts, angs, lens, 9.5)
    plate(d, rnd, 50, 112, -0.08, 50, 9)
    return im


save(a(), 'BaleenA')
save(b(), 'BaleenB')
save(c(), 'BaleenC')
print('ok')
