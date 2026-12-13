# Round 226 of the perfect cesspit: brimstone grown up out of the sulphur flats, three ways (Graphic_Random). 1x1.
#   Brimstone/BrimstoneA.png  a knobbly yellow mound of sulphur round a little vent hole, wisp of fume.
#   Brimstone/BrimstoneB.png  a cluster of yellow needles grown out of a crack, orange at the roots.
#   Brimstone/BrimstoneC.png  a low crusted ring of yellow round a dead hole, white bloom on it.
#   python art_brimstone.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

D = os.path.join(sys.argv[1], 'Brimstone')
S = 4
OL = (40, 34, 16, 255)
Y1, Y2, Y3 = (236, 214, 64, 255), (200, 170, 40, 255), (255, 246, 150, 255)
OR = (214, 130, 40, 255)
WHITE = (246, 244, 226, 255)
HOLE = (40, 34, 24, 255)
ROCK, ROCK2 = (110, 100, 70, 255), (84, 76, 52, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def blob(cx, cy, rx, ry, n, jit, seed):
    rnd = random.Random(seed)
    return [(cx + math.cos(2 * math.pi * i / n) * rx * (1 + rnd.uniform(-jit, jit)),
             cy + math.sin(2 * math.pi * i / n) * ry * (1 + rnd.uniform(-jit, jit))) for i in range(n)]


def fume(im, x, y):
    st = Image.new('RGBA', im.size, (0, 0, 0, 0))
    sd = ImageDraw.Draw(st)
    for (dx, dy, r) in ((0, -6, 5), (4, -16, 6), (0, -27, 6)):
        sd.ellipse(sc([(x + dx - r, y + dy - r), (x + dx + r, y + dy + r)]), fill=(240, 240, 200, 90))
    im.alpha_composite(st.filter(ImageFilter.GaussianBlur(2.2 * S)))


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.polygon(sc(blob(64, 76, 40, 26, 20, 0.12, 2)), fill=Y2, outline=OL, width=int(2.2 * S))
    rnd = random.Random(4)
    for _ in range(16):   # knobs
        a_ = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(8, 30)
        x, y = 64 + math.cos(a_) * r, 74 + math.sin(a_) * r * 0.6
        k = rnd.uniform(4, 7)
        d.ellipse(sc([(x - k, y - k * 0.8), (x + k, y + k * 0.8)]), fill=Y1, outline=OL, width=int(1.4 * S))
        d.ellipse(sc([(x - k * 0.5, y - k * 0.6), (x, y - k * 0.1)]), fill=Y3)
    d.ellipse(sc([(56, 64), (72, 74)]), fill=OR, outline=OL, width=int(1.6 * S))
    d.ellipse(sc([(59, 66), (69, 72)]), fill=HOLE)
    fume(im, 64, 66)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # the crack in a slab of crust
    d.polygon(sc(blob(64, 80, 42, 22, 16, 0.1, 6)), fill=ROCK, outline=OL, width=int(2 * S))
    d.line(sc([(26, 84), (44, 78), (62, 84), (80, 76), (102, 82)]), fill=HOLE, width=int(4 * S))
    d.line(sc([(30, 84), (44, 80), (62, 86), (80, 78), (98, 82)]), fill=OR, width=int(1.6 * S))
    # the needles, fanned up out of it
    rnd = random.Random(8)
    for k in range(17):
        bx = 34 + k * 3.6 + rnd.uniform(-1.5, 1.5)
        by = 80 + math.sin(bx * 0.2) * 2
        ang = math.radians(-90 + (bx - 64) * 1.1 + rnd.uniform(-10, 10))
        L = rnd.uniform(18, 34) * (1 - abs(bx - 64) / 70)
        tx, ty = bx + math.cos(ang) * L, by + math.sin(ang) * L
        w = rnd.uniform(2.4, 3.6)
        nx, ny = -math.sin(ang) * w, math.cos(ang) * w
        d.polygon(sc([(bx - nx, by - ny), (tx, ty), (bx + nx, by + ny)]), fill=Y1 if k % 3 else Y2, outline=OL, width=int(1.2 * S))
        d.line(sc([(bx - nx * 0.3, by - ny * 0.3), (tx, ty)]), fill=Y3, width=int(0.8 * S))
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    d.polygon(sc(blob(64, 72, 42, 28, 20, 0.08, 10)), fill=Y2, outline=OL, width=int(2.2 * S))
    d.polygon(sc(blob(64, 72, 32, 20, 18, 0.1, 12)), fill=Y1)
    d.polygon(sc(blob(64, 72, 18, 11, 14, 0.12, 14)), fill=ROCK2, outline=OL, width=int(1.8 * S))
    d.polygon(sc(blob(64, 73, 12, 7, 12, 0.15, 16)), fill=HOLE)
    rnd = random.Random(18)
    for _ in range(22):   # white bloom on the crust
        a_ = rnd.uniform(0, 2 * math.pi); r = rnd.uniform(22, 36)
        x, y = 64 + math.cos(a_) * r, 72 + math.sin(a_) * r * 0.64
        k = rnd.uniform(1.4, 2.8)
        d.ellipse(sc([(x - k, y - k), (x + k, y + k)]), fill=WHITE)
    for a_ in (0.4, 2.0, 3.6, 5.0):   # ridges in the crust
        x, y = 64 + math.cos(a_) * 26, 72 + math.sin(a_) * 17
        d.arc(sc([(x - 8, y - 5), (x + 8, y + 5)]), 200, 340, fill=Y2, width=int(1.4 * S))
    return im


save(a(), 'BrimstoneA')
save(b(), 'BrimstoneB')
save(c(), 'BrimstoneC')
print('ok')
