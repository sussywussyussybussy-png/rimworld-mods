# Round 324 of the perfect cesspit: pillow lava spilled out of the rift onto the vents' plain, three ways (Graphic_Random). 1x1.
#   PillowLava/PillowLavaA.png  a heap of black glassy pillows, each with its cracked crust and a seam where it budded.
#   PillowLava/PillowLavaB.png  a long tube of pillows squeezed out one after another like paste from a tube, toward the viewer.
#   PillowLava/PillowLavaC.png  one great pillow broken open: the glassy rind, the radial cracks, the grey core and the hollow.
#   python art_pillowlava.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'PillowLava')
S = 4
OL = (16, 16, 20, 255)
B1, B2, B3 = (46, 48, 56, 255), (70, 74, 84, 255), (104, 110, 122, 255)
GL = (150, 164, 180, 255)
CR = (26, 26, 32, 255)
CORE, CORE2 = (98, 96, 92, 255), (124, 120, 112, 255)
RUST = (120, 76, 44, 255)
SH = (0, 0, 0, 70)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def blob(cx, cy, rx, ry, rnd, n=26, wob=0.07, ang=0.0):
    pts = []
    ph = [rnd.uniform(0, 6.3) for _ in range(3)]
    for i in range(n):
        t = i / n * 2 * math.pi
        r = 1.0 + wob * (math.sin(t * 2 + ph[0]) * 0.6 + math.sin(t * 3 + ph[1]) * 0.4 + math.sin(t * 5 + ph[2]) * 0.25)
        x, y = math.cos(t) * rx * r, math.sin(t) * ry * r
        ca, sa = math.cos(ang), math.sin(ang)
        pts.append((cx + x * ca - y * sa, cy + x * sa + y * ca * 0.6 + y * 0.4))
    return pts


def lobe(d, rnd, cx, cy, rx, ry, ang=0.0, rust=False, stage=0):
    """one pillow lobe: a flattened lumpy loaf, rind darker at the foot, striations along its length where the skin
    stretched as it squeezed out, a glassy sheen along the crown"""
    seed = rnd.random()
    if stage == 0:
        d.polygon(sc(blob(cx, cy, rx + 1.5, ry + 1.5, random.Random(seed), wob=0.16, ang=ang)), fill=OL)
        return
    r2 = random.Random(seed)
    d.polygon(sc(blob(cx, cy, rx, ry, r2, wob=0.16, ang=ang)), fill=B1)
    r2 = random.Random(seed)
    d.polygon(sc(blob(cx - 1, cy - ry * 0.22, rx * 0.86, ry * 0.68, r2, wob=0.16, ang=ang)), fill=B2)
    ca, sa = math.cos(ang), math.sin(ang)
    for k in (-0.35, 0.0, 0.32):
        pts = []
        for i in range(9):
            u = -0.7 + 1.4 * i / 8
            x, y = u * rx, (k + 0.12 * math.sin(u * 3)) * ry * (1 - abs(u) * 0.4) - ry * 0.2
            pts.append((cx + x * ca - y * sa, cy + x * sa + y * ca))
        d.line(sc(pts), fill=CR, width=int(1.0 * S), joint='curve')
    hx, hy = cx - rx * 0.25 * ca, cy - ry * 0.45 - rx * 0.25 * sa
    d.ellipse(sc([(hx - rx * 0.3, hy - ry * 0.14), (hx + rx * 0.3, hy + ry * 0.14)]), fill=B3)
    d.ellipse(sc([(hx - rx * 0.14, hy - ry * 0.07), (hx + rx * 0.08, hy + ry * 0.06)]), fill=GL)
    if rust:
        d.ellipse(sc([(cx + rx * 0.2, cy + ry * 0.2), (cx + rx * 0.55, cy + ry * 0.5)]), fill=RUST)


def heap2(d, seed, lobes):
    for i, (x, y, rx, ry, ang, ru) in enumerate(lobes):
        lobe(d, random.Random(seed * 100 + i), x, y, rx, ry, ang, ru, 0)
        lobe(d, random.Random(seed * 100 + i), x, y, rx, ry, ang, ru, 1)


def a():
    im, d = new()
    d.ellipse(sc([(12, 78), (116, 114)]), fill=SH)
    heap2(d, 1, ((52, 66, 20, 11, 0.25, False), (84, 70, 18, 10, -0.3, True), (34, 86, 18, 11, -0.15, False),
                 (70, 88, 24, 13, 0.1, False), (100, 94, 13, 9, 0.4, False)))
    return im


def b():
    im, d = new()
    d.ellipse(sc([(14, 60), (116, 112)]), fill=SH)
    # a tube that squeezed out toward us and to the right, budding a fresh pillow each time its skin set
    heap2(d, 2, ((30, 58, 13, 8, 0.5, False), (46, 68, 15, 9, 0.45, False), (64, 78, 17, 10, 0.35, True),
                 (84, 90, 19, 11, 0.25, False), (32, 92, 12, 8, -0.2, False)))
    return im


def c():
    im, d = new()
    d.ellipse(sc([(12, 72), (116, 114)]), fill=SH)
    heap2(d, 3, ((44, 72, 22, 12, -0.1, False), (86, 76, 20, 11, 0.2, True)))
    # the front pillow broken open: rind, radial cracks, the grey core
    cx, cy, rx, ry = 62, 94, 28, 14
    d.polygon(sc(blob(cx, cy, rx + 1.5, ry + 1.5, random.Random(7), wob=0.12)), fill=OL)
    d.polygon(sc(blob(cx, cy, rx, ry, random.Random(7), wob=0.12)), fill=B1)
    d.chord(sc([(cx - rx * 0.8, cy - ry * 0.5), (cx + rx * 0.8, cy + ry * 1.1)]), 180, 360, fill=OL)
    d.chord(sc([(cx - rx * 0.74, cy - ry * 0.42), (cx + rx * 0.74, cy + ry * 1.0)]), 180, 360, fill=CORE)
    d.chord(sc([(cx - rx * 0.5, cy - ry * 0.2), (cx + rx * 0.3, cy + ry * 0.7)]), 180, 360, fill=CORE2)
    rc = random.Random(11)
    for k in range(6):
        t = math.pi + (k + rc.uniform(0.2, 0.8)) / 6 * math.pi
        x0, y0 = cx + math.cos(t) * rx * 0.74, cy + ry * 0.29 + math.sin(t) * ry * 0.71
        l = rc.uniform(0.3, 0.6)
        xm, ym = x0 - math.cos(t) * rx * l * 0.5 + rc.uniform(-1.5, 1.5), y0 - math.sin(t) * ry * l * 0.5
        x1, y1 = x0 - math.cos(t + rc.uniform(-0.4, 0.4)) * rx * l, y0 - math.sin(t) * ry * l
        d.line(sc([(x0, y0), (xm, ym), (x1, y1)]), fill=CR, width=int(1.1 * S), joint='curve')
    for k in range(10):
        t = math.pi + rc.uniform(0.15, 0.85) * math.pi
        rr = rc.uniform(0.15, 0.6)
        x, y = cx + math.cos(t) * rx * rr, cy + ry * 0.29 + math.sin(t) * ry * rr
        d.ellipse(sc([(x - 0.9, y - 0.7), (x + 0.9, y + 0.7)]), fill=(84, 82, 80, 255) if k % 2 else (146, 142, 134, 255))
    d.line(sc([(cx - rx * 0.8, cy + ry * 0.3), (cx + rx * 0.8, cy + ry * 0.3)]), fill=OL, width=int(1.6 * S))
    return im


save(a(), 'PillowLavaA')
save(b(), 'PillowLavaB')
save(c(), 'PillowLavaC')
print('ok')
