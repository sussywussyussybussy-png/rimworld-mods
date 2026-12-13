# Round 242 of the perfect cesspit: the leviathan's cast pellets, three ways (Graphic_Random). 1x1, pass-through.
#   CastPellet/CastPelletA.png  a pellet stuck with shells, a corked bottle and a rusted helmet.
#   CastPellet/CastPelletB.png  a pellet with a ship's wheel and loops of chain coming out of it, and bones.
#   CastPellet/CastPelletC.png  a pellet split open: ribs, a sea-boot, and coins glinting in it.
#   python art_castpellet.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'CastPellet')
S = 4
OL = (46, 38, 32, 255)
LUMP, LUMP2, LUMP3 = (122, 108, 90, 255), (92, 80, 66, 255), (152, 138, 116, 255)
SHADOW = (30, 24, 20, 100)
SHELL, SHELL2 = (232, 222, 200, 255), (190, 176, 150, 255)
BONE, BONE2 = (226, 214, 184, 255), (180, 164, 130, 255)
RUST, RUST2, RUST3 = (150, 76, 40, 255), (110, 52, 30, 255), (192, 112, 64, 255)
IRON, IRON2 = (96, 94, 96, 255), (140, 138, 136, 255)
LEATHER, LEATHER2 = (62, 48, 40, 255), (96, 76, 62, 255)
GOLD = (236, 196, 80, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def blob(cx, cy, rx, ry, n, rnd, jag=0.07):
    return [(cx + math.cos(2 * math.pi * k / n) * rx * rnd.uniform(1 - jag, 1 + jag),
             cy + math.sin(2 * math.pi * k / n) * ry * rnd.uniform(1 - jag, 1 + jag)) for k in range(n)]


def lump(d, cx, cy, rx, ry, rnd):
    pts = blob(cx, cy, rx, ry, 22, rnd)
    d.polygon(sc([(x + 4, y + 6) for x, y in pts]), fill=SHADOW)
    d.polygon(sc(pts), fill=LUMP, outline=OL, width=int(1.8 * S))
    d.polygon(sc(blob(cx - rx * 0.15, cy - ry * 0.2, rx * 0.7, ry * 0.55, 16, rnd, 0.1)), fill=LUMP3)
    d.polygon(sc(blob(cx + rx * 0.2, cy + ry * 0.45, rx * 0.65, ry * 0.3, 14, rnd, 0.1)), fill=LUMP2)
    # felted fibres and grit
    for _ in range(70):
        a, k = rnd.uniform(0, 6.3), rnd.uniform(0, 0.9)
        x, y = cx + math.cos(a) * rx * k, cy + math.sin(a) * ry * k
        l = rnd.uniform(1.5, 3.5)
        b = rnd.uniform(0, 6.3)
        d.line(sc([(x, y), (x + math.cos(b) * l, y + math.sin(b) * l)]), fill=rnd.choice((LUMP2, LUMP3, (80, 70, 58, 255))), width=int(0.8 * S))


def shell(d, x, y, r, ang):
    ca, sa = math.cos(ang), math.sin(ang)
    pts = []
    for k in range(9):
        t = math.pi * k / 8
        u, v = math.cos(t) * r, -math.sin(t) * r * 0.85
        pts.append((x + ca * u - sa * v, y + sa * u + ca * v))
    d.polygon(sc(pts), fill=SHELL, outline=OL, width=int(1.2 * S))
    for k in range(1, 8, 2):
        t = math.pi * k / 8
        u, v = math.cos(t) * r * 0.9, -math.sin(t) * r * 0.75
        d.line(sc([(x, y), (x + ca * u - sa * v, y + sa * u + ca * v)]), fill=SHELL2, width=int(0.9 * S))


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(1)
    lump(d, 62, 68, 44, 32, rnd)
    # a green bottle half out of it, corked
    G, G2, G3 = (70, 130, 84, 230), (40, 90, 56, 255), (170, 220, 170, 255)
    d.polygon(sc([(40, 58), (22, 40), (28, 34), (46, 52)]), fill=G, outline=OL, width=int(1.6 * S))
    d.polygon(sc([(24, 38), (14, 28), (18, 24), (28, 34)]), fill=G, outline=OL, width=int(1.4 * S))
    d.polygon(sc([(16, 26), (10, 20), (14, 16), (20, 22)]), fill=(178, 132, 90, 255), outline=OL, width=int(1.2 * S))
    d.line(sc([(28, 40), (40, 52)]), fill=G3, width=int(1.4 * S))
    d.line(sc([(40, 58), (46, 52)]), fill=G2, width=int(1.4 * S))
    # the helmet, rusted, half sunk in it
    d.chord(sc([(64, 40), (98, 74)]), 180, 360, fill=RUST, outline=OL, width=int(1.8 * S))
    d.line(sc([(60, 57), (102, 57)]), fill=OL, width=int(3.4 * S))
    d.line(sc([(61, 57), (101, 57)]), fill=RUST2, width=int(2 * S))
    d.arc(sc([(70, 44), (92, 66)]), 200, 260, fill=RUST3, width=int(1.6 * S))
    for (x, y, r, ang) in ((40, 84, 8, 0.4), (54, 92, 6, -0.3), (88, 86, 7, 0.9), (30, 70, 5, -0.8)):
        shell(d, x, y, r, ang)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(3)
    # chain loops trailing out on the floor
    for k in range(5):
        x, y = 92 + k * 6, 92 + (k % 2) * 3
        d.ellipse(sc([(x - 4.4, y - 3), (x + 4.4, y + 3)]), outline=OL, width=int(3.2 * S))
        d.ellipse(sc([(x - 4.4, y - 3), (x + 4.4, y + 3)]), outline=IRON2, width=int(1.8 * S))
    lump(d, 60, 70, 42, 30, rnd)
    # a ship's wheel half out of it, its spokes and handles
    W, W2 = (176, 112, 58, 255), (130, 80, 40, 255)
    cx, cy = 84, 46
    for k in range(8):
        a_ = math.radians(-160 + k * 22)
        x1, y1 = cx + math.cos(a_) * 30, cy + math.sin(a_) * 30
        d.line(sc([(cx, cy), (x1, y1)]), fill=OL, width=int(4 * S))
        d.line(sc([(cx, cy), (x1, y1)]), fill=W, width=int(2.2 * S))
        d.ellipse(sc([(x1 - 3, y1 - 3), (x1 + 3, y1 + 3)]), fill=W2, outline=OL, width=int(1 * S))
    d.arc(sc([(cx - 22, cy - 22), (cx + 22, cy + 22)]), 196, 344, fill=OL, width=int(6.4 * S))
    d.arc(sc([(cx - 22, cy - 22), (cx + 22, cy + 22)]), 196, 344, fill=W, width=int(4 * S))
    d.ellipse(sc([(cx - 5, cy - 5), (cx + 5, cy + 5)]), fill=W2, outline=OL, width=int(1.2 * S))
    for (x, y) in ((76, 84), (82, 88), (88, 90)):
        d.ellipse(sc([(x - 4.4, y - 3), (x + 4.4, y + 3)]), outline=OL, width=int(3.2 * S))
        d.ellipse(sc([(x - 4.4, y - 3), (x + 4.4, y + 3)]), outline=IRON2, width=int(1.8 * S))
    # bones stuck through it
    for (x0, y0, x1, y1) in ((20, 58, 44, 74), (36, 50, 52, 44)):
        d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int(5 * S))
        d.line(sc([(x0, y0), (x1, y1)]), fill=BONE, width=int(3.2 * S))
        d.ellipse(sc([(x0 - 3.4, y0 - 3.4), (x0 + 3.4, y0 + 3.4)]), fill=BONE, outline=OL, width=int(1.2 * S))
    shell(d, 48, 90, 7, 0.2)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(5)
    lump(d, 64, 68, 46, 32, rnd)
    # split open: a dark hollow, ribs across it, coins glinting
    hollow = blob(60, 66, 24, 15, 16, rnd, 0.12)
    d.polygon(sc(hollow), fill=(58, 48, 40, 255), outline=OL, width=int(1.4 * S))
    for k in range(4):
        x = 44 + k * 9
        d.arc(sc([(x - 6, 54), (x + 6, 82)]), 200, 340, fill=OL, width=int(3.6 * S))
        d.arc(sc([(x - 6, 54), (x + 6, 82)]), 200, 340, fill=BONE, width=int(2 * S))
    for (x, y) in ((52, 74), (60, 77), (68, 73), (57, 70)):
        d.ellipse(sc([(x - 2.4, y - 1.8), (x + 2.4, y + 1.8)]), fill=GOLD, outline=OL, width=int(0.8 * S))
    # a sea-boot sticking out of the right side
    boot = [(96, 46), (110, 40), (116, 48), (114, 62), (122, 70), (120, 78), (104, 78), (100, 64)]
    d.polygon(sc(boot), fill=LEATHER, outline=OL, width=int(1.6 * S))
    d.line(sc([(100, 50), (112, 46)]), fill=LEATHER2, width=int(1.6 * S))
    d.line(sc([(104, 76), (120, 76)]), fill=LEATHER2, width=int(1.4 * S))
    shell(d, 30, 86, 7, -0.4)
    shell(d, 84, 92, 6, 0.6)
    return im


save(a(), 'CastPelletA')
save(b(), 'CastPelletB')
save(c(), 'CastPelletC')
print('ok')
