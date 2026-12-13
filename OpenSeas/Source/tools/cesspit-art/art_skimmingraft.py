# Round 289 of the perfect cesspit: the tar skimmers' rafts, poled out over the pits to the softest pitch, three ways
# (Graphic_Random). 1x1. Drawn with a skirt of tar round them so they read as lying on it.
#   SkimmingRaft/SkimmingRaftA.png  a raft of five planks on two crossbeams, a long ladle laid across it, a pail of pitch.
#   SkimmingRaft/SkimmingRaftB.png  a raft gone down at one corner, that corner under the tar, the pail tipped over.
#   SkimmingRaft/SkimmingRaftC.png  a small raft with its pole laid along it and a coil of rope to haul it back by.
#   python art_skimmingraft.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'SkimmingRaft')
S = 4
OL = (16, 14, 14, 255)
TAR, TAR2, TAR3 = (34, 32, 36, 200), (24, 22, 26, 255), (120, 124, 140, 255)
PLANK, PLANK2, PLANK3 = (140, 104, 64, 255), (104, 74, 44, 255), (172, 134, 88, 255)
BEAM = (86, 60, 36, 255)
IRON, IRON2 = (96, 98, 106, 255), (62, 64, 70, 255)
PITCH = (30, 26, 24, 255)
ROPE, ROPE2 = (196, 170, 116, 255), (150, 124, 80, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def skirt(d, rnd, x0, y0, x1, y1):
    pts = []
    cx, cy, rx, ry = (x0 + x1) / 2, (y0 + y1) / 2, (x1 - x0) / 2 + 8, (y1 - y0) / 2 + 8
    for k in range(30):
        t = k / 30 * 2 * math.pi
        r = 1 + rnd.uniform(-0.06, 0.06)
        pts.append((cx + math.cos(t) * rx * r, cy + math.sin(t) * ry * r))
    d.polygon(sc(pts), fill=TAR)
    for k in range(3):
        a = rnd.uniform(0, 2 * math.pi)
        hx, hy = cx + math.cos(a) * rx * 0.85, cy + math.sin(a) * ry * 0.85
        d.arc(sc([(hx - 5, hy - 3), (hx + 5, hy + 3)]), 200, 340, fill=TAR3, width=int(1.2 * S))


def raft(d, x0, y0, x1, y1, n=5):
    for yy in (y0 + 6, y1 - 6):
        d.rectangle(sc([(x0 - 3, yy - 3), (x1 + 3, yy + 3)]), fill=BEAM, outline=OL, width=int(1.4 * S))
    w = (x1 - x0) / n
    for k in range(n):
        a, b = x0 + k * w + 0.6, x0 + (k + 1) * w - 0.6
        d.rectangle(sc([(a, y0), (b, y1)]), fill=PLANK if k % 2 == 0 else PLANK3, outline=OL, width=int(1.4 * S))
        d.line(sc([(a + w * 0.3, y0 + 4), (a + w * 0.35, y1 - 4)]), fill=PLANK2, width=int(0.9 * S))
        for yy in (y0 + 6, y1 - 6):
            d.ellipse(sc([((a + b) / 2 - 1.2, yy - 1.2), ((a + b) / 2 + 1.2, yy + 1.2)]), fill=OL)
    # tar smeared on the boards
    d.ellipse(sc([(x0 + w * 1.2, y1 - 16), (x0 + w * 2.2, y1 - 8)]), fill=PITCH)
    d.ellipse(sc([(x1 - w * 1.4, y0 + 10), (x1 - w * 0.8, y0 + 16)]), fill=PITCH)


def pail(d, x, y, r=8, tipped=False):
    if tipped:
        d.polygon(sc([(x - r, y - r * 0.6), (x + r, y - r * 0.8), (x + r * 0.9, y + r * 0.8), (x - r * 0.9, y + r * 0.6)]), fill=IRON, outline=OL, width=int(1.4 * S))
        d.ellipse(sc([(x + r * 0.6, y - r * 0.9), (x + r * 1.3, y + r * 0.9)]), fill=PITCH, outline=OL, width=int(1.2 * S))
        d.polygon(sc([(x + r * 1.2, y - r * 0.4), (x + r * 2.4, y - r * 0.2), (x + r * 2.6, y + r * 0.6), (x + r * 1.2, y + r * 0.5)]), fill=PITCH)
        return
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=IRON, outline=OL, width=int(1.6 * S))
    d.ellipse(sc([(x - r * 0.75, y - r * 0.75), (x + r * 0.75, y + r * 0.75)]), fill=PITCH)
    d.arc(sc([(x - r * 0.5, y - r * 0.6), (x + r * 0.1, y - r * 0.1)]), 180, 270, fill=TAR3, width=int(1 * S))
    d.arc(sc([(x - r - 2, y - r - 2), (x + r + 2, y + r + 2)]), 200, 340, fill=IRON2, width=int(1.4 * S))


def ladle(d, x0, y0, x1, y1):
    d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int(4.4 * S))
    d.line(sc([(x0, y0), (x1, y1)]), fill=PLANK3, width=int(2.4 * S))
    d.ellipse(sc([(x1 - 7, y1 - 7), (x1 + 7, y1 + 7)]), fill=IRON, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(x1 - 4.4, y1 - 4.4), (x1 + 4.4, y1 + 4.4)]), fill=PITCH)


def a():
    im, d = new()
    rnd = random.Random(1)
    skirt(d, rnd, 26, 26, 102, 102)
    raft(d, 26, 26, 102, 102)
    ladle(d, 20, 92, 96, 40)
    pail(d, 46, 48)
    return im


def b():
    im, d = new()
    rnd = random.Random(2)
    skirt(d, rnd, 24, 28, 104, 100)
    raft(d, 26, 28, 102, 100)
    # the corner gone under: tar welling over it
    d.polygon(sc([(70, 100), (108, 100), (108, 62), (96, 70), (84, 88)]), fill=TAR2, outline=OL, width=int(1.2 * S))
    d.arc(sc([(82, 76), (102, 92)]), 200, 330, fill=TAR3, width=int(1.2 * S))
    pail(d, 46, 52, tipped=True)
    return im


def c():
    im, d = new()
    rnd = random.Random(3)
    skirt(d, rnd, 34, 34, 94, 94)
    raft(d, 34, 34, 94, 94, n=4)
    # the pole laid along it, running off over the tar
    d.line(sc([(30, 104), (100, 22)]), fill=OL, width=int(5 * S))
    d.line(sc([(30, 104), (100, 22)]), fill=PLANK3, width=int(3 * S))
    # a coil of rope
    for k, r in enumerate((12, 9, 6)):
        d.ellipse(sc([(70 - r, 72 - r * 0.8), (70 + r, 72 + r * 0.8)]), outline=OL, width=int(4.2 * S))
        d.ellipse(sc([(70 - r, 72 - r * 0.8), (70 + r, 72 + r * 0.8)]), outline=ROPE if k != 1 else ROPE2, width=int(2.4 * S))
    d.line(sc([(82, 72), (108, 80)]), fill=OL, width=int(4.2 * S))
    d.line(sc([(82, 72), (108, 80)]), fill=ROPE, width=int(2.4 * S))
    return im


save(a(), 'SkimmingRaftA')
save(b(), 'SkimmingRaftB')
save(c(), 'SkimmingRaftC')
print('ok')
