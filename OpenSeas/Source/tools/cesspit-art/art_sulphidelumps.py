# Round 248 of the perfect cesspit: lumps of sulphide ore on the brine vents' plains, three ways (Graphic_Random). 1x1.
#   SulphideLumps/SulphideLumpsA.png  a broken stump of old chimney, sooty black, brassy ore shining in its broken face.
#   SulphideLumps/SulphideLumpsB.png  a scatter of lumps, one split to show bands of brass, grey and rust.
#   SulphideLumps/SulphideLumpsC.png  a big lump with a white yeti crab sat on it, hairy-armed, and a white mat at its foot.
#   python art_sulphidelumps.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'SulphideLumps')
S = 4
OL = (28, 24, 22, 255)
SOOT, SOOT2, SOOT3 = (62, 56, 54, 255), (40, 36, 36, 255), (96, 88, 84, 255)
BRASS, BRASS2, BRASS3 = (214, 176, 72, 255), (160, 124, 40, 255), (250, 226, 140, 255)
RUST = (170, 84, 44, 255)
GREY = (140, 140, 150, 255)
SHADOW = (20, 16, 14, 100)
MAT = (236, 236, 226, 200)
YETI, YETI2 = (240, 236, 224, 255), (196, 190, 176, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def blob(cx, cy, r, n, rnd, jag=0.18, sq=0.8):
    return [(cx + math.cos(2 * math.pi * k / n) * r * rnd.uniform(1 - jag, 1 + jag),
             cy + math.sin(2 * math.pi * k / n) * r * sq * rnd.uniform(1 - jag, 1 + jag)) for k in range(n)]


def lump(d, cx, cy, r, rnd, glints=4):
    pts = blob(cx, cy, r, 9, rnd)
    d.polygon(sc([(x + 3, y + 4) for x, y in pts]), fill=SHADOW)
    d.polygon(sc(pts), fill=SOOT, outline=OL, width=int(1.6 * S))
    d.polygon(sc(blob(cx - r * 0.2, cy - r * 0.25, r * 0.55, 7, rnd, 0.2)), fill=SOOT3)
    for _ in range(glints):
        a, k = rnd.uniform(0, 6.3), rnd.uniform(0.1, 0.6)
        x, y = cx + math.cos(a) * r * k, cy + math.sin(a) * r * k * 0.8
        g = rnd.uniform(1.4, 2.6)
        d.polygon(sc([(x, y - g), (x + g, y), (x, y + g), (x - g, y)]), fill=BRASS, outline=BRASS2)
        d.point(sc([(x - 0.4, y - 0.6)]), fill=BRASS3)


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(2)
    # the stump: a short broken column, its top a jagged break with the ore showing
    d.ellipse(sc([(30, 88), (102, 108)]), fill=SHADOW)
    body = [(38, 96), (36, 60), (44, 44), (56, 40), (70, 36), (84, 42), (92, 56), (94, 96), (66, 104)]
    d.polygon(sc(body), fill=SOOT, outline=OL, width=int(1.8 * S))
    d.line(sc([(44, 60), (44, 92)]), fill=SOOT3, width=int(2 * S))
    for (x0, y0, x1, y1) in ((58, 62, 54, 88), (76, 60, 80, 84), (86, 70, 90, 92)):
        d.line(sc([(x0, y0), ((x0 + x1) / 2 + 2, (y0 + y1) / 2), (x1, y1)]), fill=SOOT2, width=int(1.6 * S))
    for (x, y) in ((50, 76), (70, 70), (84, 88)):
        d.polygon(sc([(x, y - 2), (x + 2, y), (x, y + 2), (x - 2, y)]), fill=BRASS, outline=BRASS2)
    top = [(40, 50), (50, 40), (60, 46), (70, 36), (80, 44), (90, 50), (82, 58), (64, 60), (48, 58)]
    d.polygon(sc(top), fill=BRASS2, outline=OL, width=int(1.4 * S))
    d.polygon(sc([(48, 50), (56, 44), (64, 50), (72, 42), (80, 50), (66, 55), (54, 55)]), fill=BRASS)
    d.line(sc([(56, 48), (64, 50)]), fill=BRASS3, width=int(1.4 * S))
    d.line(sc([(70, 46), (78, 50)]), fill=RUST, width=int(1.6 * S))
    lump(d, 20, 100, 7, rnd, 1)
    lump(d, 108, 98, 6, rnd, 1)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(4)
    lump(d, 30, 44, 12, rnd)
    lump(d, 96, 90, 13, rnd)
    lump(d, 26, 96, 8, rnd)
    # the split lump: its two halves apart, the inner faces banded
    for (cx, flip) in ((54, -1), (76, 1)):
        outer = [(cx, 46), (cx + flip * 14, 50), (cx + flip * 18, 64), (cx + flip * 12, 80), (cx, 84)]
        d.polygon(sc([(x + 3, y + 4) for x, y in outer]), fill=SHADOW)
        d.polygon(sc(outer), fill=SOOT, outline=OL, width=int(1.6 * S))
        face = [(cx, 48), (cx + flip * 6, 52), (cx + flip * 7, 66), (cx + flip * 5, 78), (cx, 82)]
        d.polygon(sc(face), fill=GREY, outline=OL, width=int(1 * S))
        for (y, col) in ((54, BRASS), (60, RUST), (66, BRASS), (72, BRASS2), (77, RUST)):
            d.line(sc([(cx, y), (cx + flip * 6, y + 1)]), fill=col, width=int(2.2 * S))
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(6)
    d.ellipse(sc([(14, 86), (114, 112)]), fill=MAT)
    lump(d, 62, 72, 30, rnd, 7)
    # the yeti crab on top: a pale body, long arms thick with white hair
    bx, by = 66, 50
    for sgn in (-1, 1):
        for k in range(3):
            d.line(sc([(bx + sgn * 6, by + 2 + k * 2), (bx + sgn * (14 + k * 2), by + 6 + k * 4), (bx + sgn * (17 + k * 2), by + 12 + k * 4)]), fill=OL, width=int(2.2 * S))
            d.line(sc([(bx + sgn * 6, by + 2 + k * 2), (bx + sgn * (14 + k * 2), by + 6 + k * 4), (bx + sgn * (17 + k * 2), by + 12 + k * 4)]), fill=YETI2, width=int(1 * S))
        arm = [(bx + sgn * 6, by - 2), (bx + sgn * 18, by - 10), (bx + sgn * 28, by - 6)]
        for k in range(16):
            t = k / 15
            x = arm[0][0] + (arm[1][0] - arm[0][0]) * min(1, t * 2) + (arm[2][0] - arm[1][0]) * max(0, t * 2 - 1)
            y = arm[0][1] + (arm[1][1] - arm[0][1]) * min(1, t * 2) + (arm[2][1] - arm[1][1]) * max(0, t * 2 - 1)
            for h in range(3):
                hx, hy = x + rnd.uniform(-3, 3), y + rnd.uniform(3, 7)
                d.line(sc([(x, y), (hx, hy)]), fill=OL, width=int(2 * S))
        d.line(sc(arm), fill=OL, width=int(7 * S))
        d.line(sc(arm), fill=YETI, width=int(5 * S))
        for k in range(16):
            t = k / 15
            x = arm[0][0] + (arm[1][0] - arm[0][0]) * min(1, t * 2) + (arm[2][0] - arm[1][0]) * max(0, t * 2 - 1)
            y = arm[0][1] + (arm[1][1] - arm[0][1]) * min(1, t * 2) + (arm[2][1] - arm[1][1]) * max(0, t * 2 - 1)
            for h in range(3):
                d.line(sc([(x, y), (x + rnd.uniform(-3, 3), y + rnd.uniform(3, 7))]), fill=YETI, width=int(1.1 * S))
        d.polygon(sc([(bx + sgn * 26, by - 8), (bx + sgn * 33, by - 10), (bx + sgn * 32, by - 4), (bx + sgn * 27, by - 3)]), fill=YETI, outline=OL, width=int(1 * S))
    d.ellipse(sc([(bx - 11, by - 8), (bx + 11, by + 8)]), fill=YETI, outline=OL, width=int(1.6 * S))
    d.ellipse(sc([(bx - 5, by - 5), (bx, by - 1)]), fill=(255, 255, 250, 255))
    return im


save(a(), 'SulphideLumpsA')
save(b(), 'SulphideLumpsB')
save(c(), 'SulphideLumpsC')
print('ok')
