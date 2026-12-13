# Round 310 of the perfect cesspit: heartsease on the heart's flesh beside the veins, the little wild pansy the old
# physicians gave for a heavy heart, three ways (Graphic_Random). 1x1.
#   Heartsease/HeartseaseA.png  a clump in full flower, four faces turned up.
#   Heartsease/HeartseaseB.png  a looser spread of small faces, more purple.
#   Heartsease/HeartseaseC.png  a clump going over, two flowers left and the seed pods split.
#   python art_heartsease.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'Heartsease')
S = 4
OL = (24, 22, 30, 255)
LEAF, LEAF2, LEAF3 = (70, 120, 56, 255), (104, 156, 74, 255), (48, 88, 42, 255)
PURP, PURP2 = (92, 52, 140, 255), (130, 90, 186, 255)
LAV, WHITE = (186, 168, 222, 255), (240, 236, 246, 255)
YEL, YEL2 = (236, 196, 52, 255), (252, 226, 110, 255)
WHISK = (40, 26, 50, 255)
POD = (150, 150, 92, 255)
SHADOW = (0, 0, 0, 55)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def leaf(d, x, y, ang, l, w):
    ca, sa = math.cos(ang), math.sin(ang)
    pts = []
    for k in range(12):
        t = k / 11
        r = math.sin(t * math.pi) * w * (1 + 0.15 * math.sin(t * 18))
        pts.append((t * l, r))
    pts += [(t, -r) for (t, r) in reversed(pts)]
    pts = [(x + px * ca - py * sa, y + px * sa + py * ca) for px, py in pts]
    d.polygon(sc(pts), fill=LEAF, outline=OL, width=int(1.2 * S))
    d.line(sc([(x, y), (x + ca * l * 0.8, y + sa * l * 0.8)]), fill=LEAF3, width=int(0.8 * S))


def face(d, x, y, r, top=PURP, side=LAV):
    # two upper petals, two side petals, the broad lower lip with its whiskers to the yellow eye
    for (dx, dy) in ((-0.45, -0.55), (0.45, -0.55)):
        d.ellipse(sc([(x + dx * r - r * 0.62, y + dy * r - r * 0.6), (x + dx * r + r * 0.62, y + dy * r + r * 0.6)]), fill=top, outline=OL, width=int(1.1 * S))
    for (dx, dy) in ((-0.7, 0.05), (0.7, 0.05)):
        d.ellipse(sc([(x + dx * r - r * 0.5, y + dy * r - r * 0.42), (x + dx * r + r * 0.5, y + dy * r + r * 0.42)]), fill=side, outline=OL, width=int(1.1 * S))
    d.ellipse(sc([(x - r * 0.62, y - r * 0.05), (x + r * 0.62, y + r * 0.9)]), fill=YEL, outline=OL, width=int(1.1 * S))
    d.ellipse(sc([(x - r * 0.4, y + r * 0.1), (x + r * 0.3, y + r * 0.55)]), fill=YEL2)
    for k in (-2, -1, 0, 1, 2):
        d.line(sc([(x, y + r * 0.1), (x + k * r * 0.17, y + r * 0.5)]), fill=WHISK, width=int(0.6 * S))
    d.ellipse(sc([(x - r * 0.13, y - r * 0.05), (x + r * 0.13, y + r * 0.2)]), fill=WHITE)


def pod(d, x, y):
    for a in (-0.6, 0.0, 0.6):
        d.polygon(sc([(x, y), (x + math.sin(a) * 5 - 1.8, y - math.cos(a) * 7), (x + math.sin(a) * 5 + 1.8, y - math.cos(a) * 7)]), fill=POD, outline=OL, width=S)


def clump(d, rnd, cx, cy, nleaf, spread):
    d.ellipse(sc([(cx - spread - 4, cy - 6), (cx + spread + 6, cy + 12)]), fill=SHADOW)
    for k in range(nleaf):
        ang = rnd.uniform(math.pi * 0.95, math.pi * 2.05)
        leaf(d, cx + rnd.uniform(-spread * 0.4, spread * 0.4), cy + rnd.uniform(-2, 4), ang, rnd.uniform(13, 18), rnd.uniform(4, 5.5))


def stalk(d, x0, y0, x1, y1):
    d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int(2.2 * S))
    d.line(sc([(x0, y0), (x1, y1)]), fill=LEAF2, width=int(1 * S))


def a():
    im, d = new(); rnd = random.Random(31)
    clump(d, rnd, 64, 84, 9, 22)
    for (x, y, r) in ((44, 56, 8.5), (70, 46, 9), (90, 62, 8), (60, 70, 7.5)):
        stalk(d, 64, 84, x, y + r * 0.6)
    for (x, y, r) in ((44, 56, 8.5), (90, 62, 8), (70, 46, 9), (60, 70, 7.5)):
        face(d, x, y, r)
    return im


def b():
    im, d = new(); rnd = random.Random(32)
    clump(d, rnd, 50, 90, 6, 14)
    clump(d, rnd, 84, 80, 6, 14)
    for (x, y, r, bx, by) in ((34, 66, 6.5, 50, 90), (56, 60, 6, 50, 90), (78, 52, 6.5, 84, 80), (98, 62, 6, 84, 80), (66, 76, 5.5, 84, 80)):
        stalk(d, bx, by, x, y + r * 0.6)
        face(d, x, y, r, top=PURP, side=PURP2)
    return im


def c():
    im, d = new(); rnd = random.Random(33)
    clump(d, rnd, 64, 86, 8, 20)
    for (x, y) in ((46, 58), (84, 54), (66, 50)):
        stalk(d, 64, 86, x, y + 4)
        pod(d, x, y + 4)
    for (x, y, r) in ((50, 72, 7.5), (82, 70, 8)):
        stalk(d, 64, 86, x, y + r * 0.6)
        face(d, x, y, r, top=PURP2, side=WHITE)
    return im


save(a(), 'HeartseaseA')
save(b(), 'HeartseaseB')
save(c(), 'HeartseaseC')
print('ok')
