# Round 333 of the perfect cesspit: the skimmers' warning stakes marking the safe ways across the tar flats (Graphic_Random). 1x1.
#   WarningStake/WarningStakeA.png  a peeled stake driven in the silt, a rag dipped in pitch tied to the top and stiff with it.
#   WarningStake/WarningStakeB.png  a stake with a bunch of white bones lashed on under the rag, so it can be seen at dusk.
#   WarningStake/WarningStakeC.png  a stake leaning where the ground went soft under it, its rag gone, a cairn of stones at its foot.
#   python art_warningstake.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'WarningStake')
S = 4
OL = (26, 22, 20, 255)
W1, W2, W3 = (170, 138, 96, 255), (200, 170, 124, 255), (130, 102, 70, 255)
PITCH, PITCH2 = (34, 32, 36, 255), (78, 76, 86, 255)
BONE, BONE2 = (230, 222, 200, 255), (196, 186, 160, 255)
ROPE = (150, 124, 80, 255)
STONE, STONE2 = (132, 128, 120, 255), (164, 160, 150, 255)
SH = (0, 0, 0, 70)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def stake(d, x0, y0, x1, y1, w=6.0):
    """a peeled pole from foot (x0, y0) to top (x1, y1), pointed top cut square"""
    d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int((w + 3) * S))
    d.line(sc([(x0, y0), (x1, y1)]), fill=W1, width=int(w * S))
    d.line(sc([(x0 - w * 0.25, y0), (x1 - w * 0.25, y1)]), fill=W2, width=int(w * 0.35 * S))
    # tarred foot where it stands in the silt
    fx, fy = x0 + (x1 - x0) * 0.12, y0 + (y1 - y0) * 0.12
    d.line(sc([(x0, y0), (fx, fy)]), fill=PITCH, width=int(w * S))
    d.ellipse(sc([(x1 - w / 2 - 1.2, y1 - 2.4), (x1 + w / 2 + 1.2, y1 + 2.4)]), fill=OL)
    d.ellipse(sc([(x1 - w / 2, y1 - 1.4), (x1 + w / 2, y1 + 1.4)]), fill=W3)


def rag(d, x, y, flip=1):
    """a rag tied round the top and hanging stiff with pitch, a corner sticking out"""
    pts = [(x - 4, y), (x + 4, y), (x + 4 + 12 * flip, y + 4), (x + 4 + 16 * flip, y + 14), (x + 2 + 10 * flip, y + 12),
           (x + 2 + 8 * flip, y + 20), (x + 2, y + 16), (x - 4, y + 9)]
    d.polygon(sc(pts), fill=OL); d.line(sc(pts + [pts[0]]), fill=OL, width=int(2.6 * S))
    d.polygon(sc(pts), fill=PITCH)
    d.line(sc([(x + 4 + 4 * flip, y + 3), (x + 2 + 12 * flip, y + 9)]), fill=PITCH2, width=int(1.4 * S))
    d.line(sc([(x - 4, y + 2), (x + 4, y + 2)]), fill=ROPE, width=int(1.6 * S))


def a():
    im, d = new()
    d.ellipse(sc([(44, 104), (84, 114)]), fill=SH)
    stake(d, 62, 108, 66, 20)
    rag(d, 66, 24)
    return im


def b():
    im, d = new()
    d.ellipse(sc([(44, 104), (84, 114)]), fill=SH)
    stake(d, 64, 108, 62, 20)
    rag(d, 62, 24, -1)
    # the bones lashed on under the rag
    for (bx, by, ang) in ((62, 54, 0.5), (62, 58, -0.4), (62, 62, 0.15)):
        ca, sa = math.cos(ang), math.sin(ang)
        a0, a1 = (bx - ca * 14, by - sa * 14), (bx + ca * 14, by + sa * 14)
        d.line(sc([a0, a1]), fill=OL, width=int(5.6 * S))
        for e in (a0, a1):
            d.ellipse(sc([(e[0] - 3.6, e[1] - 3.6), (e[0] + 3.6, e[1] + 3.6)]), fill=OL)
        d.line(sc([a0, a1]), fill=BONE, width=int(3 * S))
        for e in (a0, a1):
            d.ellipse(sc([(e[0] - 2.4, e[1] - 2.4), (e[0] + 2.4, e[1] + 2.4)]), fill=BONE)
    d.line(sc([(57, 58), (67, 58)]), fill=ROPE, width=int(1.8 * S))
    return im


def c():
    im, d = new(); rnd = random.Random(5)
    d.ellipse(sc([(30, 98), (100, 114)]), fill=SH)
    stake(d, 56, 104, 84, 26)
    d.line(sc([(84, 30), (82, 38)]), fill=ROPE, width=int(1.6 * S))
    for (sx, sy, r) in ((42, 104, 8), (60, 108, 9), (76, 104, 7), (50, 96, 7), (68, 97, 6)):
        pts = [(sx + math.cos(t) * r * rnd.uniform(0.75, 1.0), sy + math.sin(t) * r * 0.65 * rnd.uniform(0.75, 1.0)) for t in [i * 1.05 for i in range(6)]]
        d.polygon(sc(pts), fill=OL); d.line(sc(pts + [pts[0]]), fill=OL, width=int(2.6 * S))
        d.polygon(sc(pts), fill=STONE)
        d.ellipse(sc([(sx - r * 0.5, sy - r * 0.5), (sx, sy - r * 0.1)]), fill=STONE2)
    return im


save(a(), 'WarningStakeA')
save(b(), 'WarningStakeB')
save(c(), 'WarningStakeC')
print('ok')
