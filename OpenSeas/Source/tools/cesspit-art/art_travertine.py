# Round 332 of the perfect cesspit: travertine by the sulphur springs' runnels, three ways (Graphic_Random). 1x1.
#   Travertine/TravertineA.png  a little stair of rimstone dams, each holding a shallow step of warm milky water.
#   Travertine/TravertineB.png  a narrower stair of it, the water sheeting over the lowest lip.
#   Travertine/TravertineC.png  an old dry stair, the dams cracked and a block broken out of the front.
#   python art_travertine.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'Travertine')
S = 4
OL = (60, 44, 30, 255)
T1, T2, T3 = (232, 220, 190, 255), (248, 240, 218, 255), (200, 176, 136, 255)
RUST, RUST2 = (194, 128, 72, 255), (214, 160, 96, 255)
W1, W2 = (176, 214, 206, 255), (224, 244, 238, 255)
DRY = (214, 200, 168, 255)
SH = (0, 0, 0, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def lobe(cx, cy, rx, ry, rnd, n=26, top=True):
    """a scalloped dam outline: the front edge of a rimstone pool, wavy, half an ellipse"""
    pts = []
    for i in range(n + 1):
        t = math.pi * i / n
        r = 1.0 + 0.06 * math.sin(i * 1.9 + rnd.uniform(0, 0.4))
        pts.append((cx - math.cos(t) * rx * r, cy + math.sin(t) * ry * r))
    return pts


def step(d, rnd, cx, cy, rx, ry, wet=True, cracked=False):
    """one terrace: the dam's front face (banded) and the pool on top"""
    front = lobe(cx, cy, rx, ry, rnd)
    face = front + [(cx + rx, cy - 6), (cx - rx, cy - 6)]
    d.polygon(sc(face), fill=OL)
    d.line(sc(front), fill=OL, width=int(3 * S))
    d.polygon(sc(lobe(cx, cy - 1, rx - 1.2, ry - 1.2, rnd) + [(cx + rx - 1.2, cy - 6), (cx - rx + 1.2, cy - 6)]), fill=T3)
    # the bands down the face where the water drips over
    for k in range(-int(rx // 5), int(rx // 5) + 1):
        x = cx + k * 5 + rnd.uniform(-1, 1)
        yb = cy + ry * math.sqrt(max(0.0, 1 - ((x - cx) / rx) ** 2)) - 1.5
        d.line(sc([(x, cy - 3), (x + rnd.uniform(-0.6, 0.6), yb)]), fill=RUST if k % 2 else RUST2, width=int(1.4 * S))
    # the top: the rim and the pool held behind it
    d.ellipse(sc([(cx - rx, cy - 6 - ry * 0.55), (cx + rx, cy - 6 + ry * 0.55)]), fill=OL)
    d.ellipse(sc([(cx - rx + 1.4, cy - 6 - ry * 0.55 + 1.4), (cx + rx - 1.4, cy - 6 + ry * 0.55 - 1.4)]), fill=T2)
    if wet:
        d.ellipse(sc([(cx - rx + 4, cy - 6 - ry * 0.55 + 3), (cx + rx - 4, cy - 6 + ry * 0.55 - 2.4)]), fill=W1)
        d.ellipse(sc([(cx - rx * 0.4, cy - 6 - ry * 0.3), (cx - rx * 0.05, cy - 6 - ry * 0.12)]), fill=W2)
    else:
        d.ellipse(sc([(cx - rx + 4, cy - 6 - ry * 0.55 + 3), (cx + rx - 4, cy - 6 + ry * 0.55 - 2.4)]), fill=DRY)
    if cracked:
        x0 = cx + rnd.uniform(-rx * 0.3, rx * 0.3)
        d.line(sc([(x0, cy - 6 - ry * 0.4), (x0 + 3, cy - 4), (x0 - 1, cy + ry * 0.6)]), fill=OL, width=int(1.4 * S))


def slope(d, rnd, pts):
    """the mass the terraces are built on: an irregular mound of travertine behind and under the pools"""
    d.polygon(sc(pts), fill=OL)
    d.line(sc(pts + [pts[0]]), fill=OL, width=int(3 * S))
    inner = [(x + (64 - x) * 0.04, y + (70 - y) * 0.04) for (x, y) in pts]
    d.polygon(sc(inner), fill=T1)
    for k in range(7):
        y = 40 + k * 10 + rnd.uniform(-2, 2)
        d.line(sc([(24 + rnd.uniform(0, 8), y), (104 - rnd.uniform(0, 8), y + rnd.uniform(-3, 3))]), fill=RUST2, width=int(1.2 * S))


def a():
    im, d = new(); rnd = random.Random(71)
    d.ellipse(sc([(12, 80), (116, 114)]), fill=SH)
    slope(d, rnd, [(46, 24), (78, 22), (96, 40), (112, 70), (114, 98), (88, 108), (40, 108), (14, 96), (18, 66), (32, 40)])
    for (cx, cy, rx, ry) in ((62, 38, 16, 6), (44, 56, 18, 7), (80, 60, 20, 7), (58, 78, 26, 8), (90, 86, 18, 7), (40, 98, 20, 7)):
        step(d, rnd, cx, cy, rx, ry)
    return im


def b():
    im, d = new(); rnd = random.Random(72)
    d.ellipse(sc([(14, 78), (114, 114)]), fill=SH)
    slope(d, rnd, [(50, 30), (76, 28), (100, 52), (110, 88), (90, 106), (40, 108), (18, 90), (26, 52)])
    for (cx, cy, rx, ry) in ((64, 42, 14, 5), (52, 58, 16, 6), (78, 64, 18, 6), (60, 80, 24, 7), (64, 98, 32, 8)):
        step(d, rnd, cx, cy, rx, ry)
    # the water sheeting over the lowest lip
    for x in (44, 56, 70, 84):
        d.line(sc([(x, 98), (x - 1, 106)]), fill=W1, width=int(1.6 * S))
    return im


def c():
    im, d = new(); rnd = random.Random(73)
    d.ellipse(sc([(14, 78), (114, 112)]), fill=SH)
    slope(d, rnd, [(44, 30), (80, 28), (102, 50), (108, 86), (86, 102), (36, 102), (16, 84), (24, 50)])
    for (cx, cy, rx, ry) in ((60, 44, 18, 6), (46, 64, 18, 7), (80, 70, 20, 7), (60, 88, 28, 8)):
        step(d, rnd, cx, cy, rx, ry, wet=False, cracked=rnd.random() < 0.6)
    blk = [(86, 100), (102, 96), (108, 106), (92, 112)]
    d.polygon(sc(blk), fill=OL); d.line(sc(blk + [blk[0]]), fill=OL, width=int(3 * S))
    d.polygon(sc([(88, 101), (101, 98), (105, 105), (92, 109)]), fill=T3)
    d.polygon(sc([(88, 101), (101, 98), (102, 100), (90, 103)]), fill=T2)
    return im


save(a(), 'TravertineA')
save(b(), 'TravertineB')
save(c(), 'TravertineC')
print('ok')
