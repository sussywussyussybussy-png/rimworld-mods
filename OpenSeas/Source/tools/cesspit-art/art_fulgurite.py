# Round 254 of the perfect cesspit: fulgurites where the drowned sky's lightning came down, three ways (Graphic_Random). 1x1.
#   Fulgurite/FulguriteA.png  a branching tube of fused glass standing up out of a scorch, rough outside, glassy at its tips.
#   Fulgurite/FulguriteB.png  a shorter, thicker fulgurite, one arm snapped off and lying by it showing its hollow.
#   Fulgurite/FulguriteC.png  a fulgurite with a little spark still crawling up it, and a beetle come to look.
#   python art_fulgurite.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'Fulgurite')
S = 4
OL = (36, 32, 40, 255)
CRUST, CRUST2 = (150, 126, 98, 255), (104, 84, 64, 255)
SHEEN = (150, 206, 186, 255)
GLASS, GLASS2 = (170, 226, 214, 255), (250, 255, 255, 255)
SCORCH = (60, 54, 60, 110)
SPARK, SPARK2 = (255, 236, 120, 255), (255, 255, 230, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def scorch(d, x, y, r, rnd):
    d.ellipse(sc([(x - r, y - r * 0.36), (x + r, y + r * 0.36)]), fill=SCORCH)
    for k in range(9):
        a = rnd.uniform(0, 6.28)
        l = rnd.uniform(r * 0.8, r * 1.3)
        d.line(sc([(x, y), (x + math.cos(a) * l, y + math.sin(a) * l * 0.36)]), fill=SCORCH, width=int(1.6 * S))


def tube(segs, rnd, x, y, ang, l, w, depth):
    # a gnarled arm: a few kinks along its length, branching at the end
    pts = [(x, y)]
    cx, cy = x, y
    for k in range(3):
        a = ang + rnd.uniform(-14, 14)
        cx += math.cos(math.radians(a)) * l / 3
        cy += math.sin(math.radians(a)) * l / 3
        pts.append((cx, cy))
    segs.append((pts, w))
    if depth > 0:
        for da in (-rnd.uniform(24, 40), rnd.uniform(24, 40)):
            if rnd.random() < 0.85:
                tube(segs, rnd, cx, cy, ang + da, l * rnd.uniform(0.5, 0.7), w * 0.66, depth - 1)


def samples(pts, step=1.4):
    out = []
    for k in range(len(pts) - 1):
        (x0, y0), (x1, y1) = pts[k], pts[k + 1]
        n = max(1, int(math.hypot(x1 - x0, y1 - y0) / step))
        for t in range(n):
            out.append((x0 + (x1 - x0) * t / n, y0 + (y1 - y0) * t / n))
    out.append(pts[-1])
    return out


def draw_tubes(d, segs, rnd):
    # knobbly: a run of lumps of slightly different sizes along each arm, outlined, then filled, then the sheen
    lumps = []
    for (pts, w) in segs:
        for (px, py) in samples(pts):
            lumps.append((px, py, w / 2 * rnd.uniform(0.8, 1.2), w))
    for (px, py, r, w) in lumps:
        d.ellipse(sc([(px - r - 1.3, py - r - 1.3), (px + r + 1.3, py + r + 1.3)]), fill=OL)
    for (px, py, r, w) in lumps:
        d.ellipse(sc([(px - r, py - r), (px + r, py + r)]), fill=CRUST)
    for (px, py, r, w) in lumps:
        if rnd.random() < 0.5:
            d.ellipse(sc([(px - r * 0.7, py - r * 0.4), (px - r * 0.1, py + r * 0.3)]), fill=SHEEN)
        if rnd.random() < 0.25:
            d.ellipse(sc([(px + r * 0.2, py - 0.8), (px + r * 0.2 + 1.6, py + 0.8)]), fill=CRUST2)
    for (pts, w) in segs:
        tx, ty = pts[-1]
        d.ellipse(sc([(tx - w * 0.42, ty - w * 0.42), (tx + w * 0.42, ty + w * 0.42)]), fill=GLASS, outline=OL, width=int(0.8 * S))
        d.ellipse(sc([(tx - w * 0.22, ty - w * 0.3), (tx + w * 0.02, ty - w * 0.06)]), fill=GLASS2)


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(4)
    scorch(d, 64, 108, 30, rnd)
    segs = []
    tube(segs, rnd, 64, 110, -90, 46, 9, 2)
    tube(segs, rnd, 62, 104, -140, 22, 5, 1)
    draw_tubes(d, segs, rnd)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(9)
    scorch(d, 56, 108, 26, rnd)
    segs = []
    tube(segs, rnd, 56, 110, -84, 34, 12, 1)
    draw_tubes(d, segs, rnd)
    # the snapped arm lying beside, its broken end showing the glass-lined hollow
    d.line(sc([(80, 104), (108, 96)]), fill=OL, width=int(9.6 * S))
    d.line(sc([(80, 104), (108, 96)]), fill=CRUST, width=int(7 * S))
    d.ellipse(sc([(74, 99), (85, 109)]), fill=CRUST, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(76.6, 101.6), (82.4, 106.4)]), fill=GLASS, outline=OL, width=S)
    d.ellipse(sc([(78, 102.6), (80.6, 105)]), fill=(70, 80, 96, 255))
    for px in (88, 96, 103):
        d.ellipse(sc([(px - 0.9, 99 - (px - 80) * 0.28), (px + 0.9, 100.8 - (px - 80) * 0.28)]), fill=CRUST2)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(15)
    scorch(d, 66, 108, 28, rnd)
    segs = []
    tube(segs, rnd, 66, 110, -96, 40, 8, 2)
    draw_tubes(d, segs, rnd)
    # the spark crawling up it
    pts = segs[0][0]
    mx, my = (pts[1][0] + pts[2][0]) / 2 + 5, (pts[1][1] + pts[2][1]) / 2
    zz = [(mx - 4, my + 6), (mx + 1, my + 2), (mx - 2, my - 1), (mx + 4, my - 6)]
    d.line(sc(zz), fill=OL, width=int(3.4 * S))
    d.line(sc(zz), fill=SPARK, width=int(1.8 * S))
    d.ellipse(sc([(mx + 2.2, my - 7.8), (mx + 5.8, my - 4.2)]), fill=SPARK2)
    # a beetle come to look
    bx, by = 96, 104
    d.ellipse(sc([(bx - 4, by - 3), (bx + 4, by + 3)]), fill=(70, 110, 150, 255), outline=OL, width=int(1.2 * S))
    d.line(sc([(bx, by - 3), (bx, by + 3)]), fill=OL, width=S)
    d.ellipse(sc([(bx - 7, by - 1.6), (bx - 3.4, by + 1.6)]), fill=OL)
    return im


save(a(), 'FulguriteA')
save(b(), 'FulguriteB')
save(c(), 'FulguriteC')
print('ok')
