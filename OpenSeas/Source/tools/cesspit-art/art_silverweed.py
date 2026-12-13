# Round 321 of the perfect cesspit: silverweed in the sand joints of the mirror floor, three ways (Graphic_Random). 1x1.
#   Silverweed/SilverweedA.png  a rosette of feathered leaves, green above and silver beneath, two yellow flowers.
#   Silverweed/SilverweedB.png  a rosette sending out red runners, a daughter rosette rooting at the end of each.
#   Silverweed/SilverweedC.png  a rosette half lifted, its pale fat roots showing, the leaves flopped back silver side up.
#   python art_silverweed.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'Silverweed')
S = 4
OL = (22, 26, 24, 255)
GR, GRH = (96, 124, 92, 255), (126, 152, 114, 255)
SI, SIH = (182, 192, 190, 255), (222, 228, 226, 255)
MID = (70, 92, 70, 255)
RUN = (150, 60, 58, 255)
YE, YEC = (236, 200, 60, 255), (196, 140, 30, 255)
ROOT, ROOTH = (214, 196, 160, 255), (236, 222, 192, 255)
SH = (0, 0, 0, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def leaflet(cx, cy, ang, l, w):
    """a toothed oval leaflet pointing along ang"""
    pts = []
    n = 14
    for i in range(n):
        t = i / n * 2 * math.pi
        r = 1.0 + (0.18 if i % 2 else 0.0)
        x, y = math.cos(t) * l * 0.5 * r, math.sin(t) * w * 0.5 * r
        ca, sa = math.cos(ang), math.sin(ang)
        pts.append((cx + x * ca - y * sa, cy + x * sa + y * ca))
    return pts


def leaf(d, x, y, ang, length, silver, stage):
    """a feathered leaf: a midrib with pairs of leaflets, largest near the tip"""
    tip = (x + math.cos(ang) * length, y + math.sin(ang) * length)
    pairs = max(3, int(length / 7))
    pieces = []
    for i in range(pairs):
        t = 0.25 + 0.75 * (i + 1) / (pairs + 0.6)
        px, py = x + math.cos(ang) * length * t, y + math.sin(ang) * length * t
        size = 3.2 + 3.4 * t
        for side in (-1, 1):
            a2 = ang + side * 1.15
            lx, ly = px + math.cos(a2) * size * 0.6, py + math.sin(a2) * size * 0.6
            pieces.append(leaflet(lx, ly, a2, size, size * 0.5))
    pieces.append(leaflet(tip[0], tip[1], ang, 6.5, 3.8))
    if stage == 0:
        d.line(sc([(x, y), tip]), fill=OL, width=int(3.2 * S))
        for p in pieces:
            d.polygon(sc(p), fill=OL)
            d.line(sc(p + [p[0]]), fill=OL, width=int(2.2 * S))
    else:
        top, hi = (SI, SIH) if silver else (GR, GRH)
        for p in pieces:
            d.polygon(sc(p), fill=top)
        for p in pieces[::3]:
            cxp = sum(q[0] for q in p) / len(p); cyp = sum(q[1] for q in p) / len(p)
            d.ellipse(sc([(cxp - 1.2, cyp - 1.2), (cxp + 1.2, cyp + 1.2)]), fill=hi)
        d.line(sc([(x, y), tip]), fill=MID if not silver else (150, 160, 158, 255), width=int(1.2 * S))


def flower(d, x, y, r=4.2):
    for stage in (0, 1):
        for k in range(5):
            a = k / 5 * 2 * math.pi - math.pi / 2
            px, py = x + math.cos(a) * r * 0.75, y + math.sin(a) * r * 0.75
            rr = r * 0.62 + (1.0 if stage == 0 else 0)
            d.ellipse(sc([(px - rr, py - rr), (px + rr, py + rr)]), fill=OL if stage == 0 else YE)
    d.ellipse(sc([(x - 1.5, y - 1.5), (x + 1.5, y + 1.5)]), fill=YEC)


def rosette(d, rnd, cx, cy, n, length, silver_share=0.4, flowers=(), scale=1.0):
    d.ellipse(sc([(cx - length * 1.1, cy - length * 0.45), (cx + length * 1.1, cy + length * 0.75)]), fill=SH)
    leaves = []
    for k in range(n):
        ang = k / n * 2 * math.pi + rnd.uniform(-0.2, 0.2)
        leaves.append((ang, length * rnd.uniform(0.8, 1.05) * scale, rnd.random() < silver_share))
    # squash into perspective: leaves are drawn in a flattened ellipse, the far ones first
    leaves.sort(key=lambda q: math.sin(q[0]))
    for stage in (0, 1):
        for (ang, l, sil) in leaves:
            # flatten the leaf's direction vertically
            dx, dy = math.cos(ang), math.sin(ang) * 0.62
            a2 = math.atan2(dy, dx)
            lf = l * math.hypot(dx, dy)
            leaf(d, cx, cy, a2, lf, sil, stage)
    for (fx, fy) in flowers:
        d.line(sc([(cx, cy), (cx + fx, cy + fy)]), fill=OL, width=int(2.6 * S))
        d.line(sc([(cx, cy), (cx + fx, cy + fy)]), fill=MID, width=int(1.0 * S))
        flower(d, cx + fx, cy + fy)


def runner(d, pts):
    d.line(sc(pts), fill=OL, width=int(3.4 * S), joint='curve')
    d.line(sc(pts), fill=RUN, width=int(1.5 * S), joint='curve')


def a():
    im, d = new(); rnd = random.Random(71)
    rosette(d, rnd, 64, 70, 9, 40, 0.45, flowers=((-12, -26), (16, -18)))
    return im


def b():
    im, d = new(); rnd = random.Random(72)
    runner(d, [(58, 62), (40, 72), (24, 82), (18, 94)])
    runner(d, [(66, 64), (86, 76), (102, 90), (108, 100)])
    rosette(d, rnd, 20, 98, 6, 15, 0.3)
    rosette(d, rnd, 105, 102, 6, 14, 0.3)
    rosette(d, rnd, 62, 58, 8, 32, 0.4, flowers=((4, -26),))
    return im


def c():
    im, d = new(); rnd = random.Random(73)
    # the dug side: a scoop of sand and the fat pale roots lying out of it
    d.ellipse(sc([(30, 74), (100, 104)]), fill=(0, 0, 0, 70))
    chains = ([(56, 76), (44, 82), (34, 86), (26, 92)], [(70, 78), (82, 84), (92, 92), (100, 94)], [(62, 80), (58, 90), (64, 98)])
    for stage in (0, 1):
        for pts in chains:
            d.line(sc(pts), fill=OL if stage == 0 else (120, 96, 70, 255), width=int((4.0 if stage == 0 else 1.6) * S), joint='curve')
        for pts in chains:
            for i, (x, y) in enumerate(pts[1:]):
                rx, ry = 5.2 - i * 0.6, 3.6 - i * 0.4
                if stage == 0:
                    d.ellipse(sc([(x - rx - 1.2, y - ry - 1.2), (x + rx + 1.2, y + ry + 1.2)]), fill=OL)
                else:
                    d.ellipse(sc([(x - rx, y - ry), (x + rx, y + ry)]), fill=ROOT)
                    d.ellipse(sc([(x - rx * 0.6, y - ry * 0.7), (x - rx * 0.1, y - ry * 0.2)]), fill=ROOTH)
    rosette(d, rnd, 64, 56, 8, 34, 0.85)
    return im


save(a(), 'SilverweedA')
save(b(), 'SilverweedB')
save(c(), 'SilverweedC')
print('ok')
