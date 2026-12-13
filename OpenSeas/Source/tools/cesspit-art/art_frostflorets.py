# Round 328 of the perfect cesspit: frost flowers on the brinicle field's salt flat, three ways (Graphic_Random). 1x1.
#   FrostFlorets/FrostFloretsA.png  a scatter of small frost flowers: tufts of feathered ice crystals standing up off the flat.
#   FrostFlorets/FrostFloretsB.png  a close bed of bigger ones, some gone pink with what lives in their brine.
#   FrostFlorets/FrostFloretsC.png  three tall ones and a small one whose brine has run out round it in a wet stain.
#   python art_frostflorets.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'FrostFlorets')
S = 4
OL = (40, 58, 76, 255)
I1, I2, I3 = (214, 232, 244, 255), (248, 252, 255, 255), (168, 196, 218, 255)
P1, P2 = (232, 196, 214, 255), (250, 226, 238, 255)
WET = (120, 150, 170, 110)
SH = (0, 0, 0, 45)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def feather(x, y, ang, l):
    """one feathered crystal: a stem and pairs of barbs, as line segments"""
    segs = []
    tx, ty = x + math.cos(ang) * l, y + math.sin(ang) * l
    segs.append(((x, y), (tx, ty), 1.6))
    nb = max(2, int(l / 3.2))
    for i in range(1, nb + 1):
        t = i / (nb + 1)
        bx, by = x + (tx - x) * t, y + (ty - y) * t
        bl = l * 0.32 * (1.0 - t * 0.6)
        for sg in (-1, 1):
            a2 = ang + sg * 0.75
            segs.append(((bx, by), (bx + math.cos(a2) * bl, by + math.sin(a2) * bl), 1.1))
    return segs


def flower(d, rnd, x, y, size, pink=False, slump=False):
    """a tuft of feathers standing up off the ice, fanned; seen a little from the side so they rise upward"""
    d.ellipse(sc([(x - size * 0.7, y - size * 0.18), (x + size * 0.7, y + size * 0.28)]), fill=SH)
    segs = []
    n = rnd.randint(5, 8)
    for k in range(n):
        if slump:
            ang = rnd.choice((math.pi * 0.1, math.pi * 0.9)) + rnd.uniform(-0.3, 0.3)
            l = size * rnd.uniform(0.5, 0.8)
        else:
            ang = -math.pi / 2 + (k - (n - 1) / 2) / n * 2.2 + rnd.uniform(-0.15, 0.15)
            l = size * rnd.uniform(0.7, 1.0) * (1.0 - abs(math.cos(ang)) * 0.35)
        segs += feather(x + rnd.uniform(-1, 1), y, ang, l)
    c1, c2 = (P1, P2) if pink else (I1, I2)
    for (a, b, w) in segs:
        d.line(sc([a, b]), fill=OL, width=int((w + 1.6) * S))
    for (a, b, w) in segs:
        d.line(sc([a, b]), fill=c1 if w < 1.5 else I3, width=int(w * S))
    for (a, b, w) in segs:
        if w < 1.5:
            d.ellipse(sc([(b[0] - 0.7, b[1] - 0.7), (b[0] + 0.7, b[1] + 0.7)]), fill=c2)


def a():
    im, d = new(); rnd = random.Random(31)
    spots = [(30, 54, 18), (64, 44, 20), (98, 56, 17), (44, 82, 19), (82, 86, 20), (22, 104, 14), (106, 104, 14), (62, 108, 15)]
    for (x, y, s) in sorted(spots, key=lambda q: q[1]):
        flower(d, rnd, x, y, s)
    return im


def b():
    im, d = new(); rnd = random.Random(32)
    spots = [(34, 52, 18, False), (66, 46, 20, True), (96, 56, 17, False), (48, 78, 20, True), (84, 82, 21, False),
             (30, 100, 15, False), (64, 104, 18, True), (100, 102, 14, False)]
    for (x, y, s, pk) in sorted(spots, key=lambda q: q[1]):
        flower(d, rnd, x, y, s, pk)
    return im


def c():
    im, d = new(); rnd = random.Random(33)
    d.ellipse(sc([(52, 86), (112, 108)]), fill=WET)
    for (x, y, s, pk, sl) in sorted([(38, 64, 26, False, False), (70, 56, 24, True, False), (28, 96, 20, False, False),
                                     (84, 100, 13, False, False)], key=lambda q: q[1]):
        flower(d, rnd, x, y, s, pk, sl)
    return im


save(a(), 'FrostFloretsA')
save(b(), 'FrostFloretsB')
save(c(), 'FrostFloretsC')
print('ok')
