# Round 250 of the perfect cesspit: red coral bushes on the blazing reef's lagoon, three ways (Graphic_Random). 1x1.
#   RedCoral/RedCoralA.png  a branching bush of deep red coral, its polyps open white along the twigs.
#   RedCoral/RedCoralB.png  a smaller bush, and a little goby striped orange sitting in its fork.
#   RedCoral/RedCoralC.png  a bush half broken, a branch lying on the sand, a cowrie at its foot.
#   python art_redcoral.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'RedCoral')
S = 4
OL = (52, 20, 24, 255)
RED, RED2, RED3 = (204, 44, 52, 255), (150, 26, 36, 255), (240, 110, 110, 255)
POLYP = (252, 240, 236, 255)
SHADOW = (40, 20, 20, 90)
GOBY, GOBY2 = (246, 150, 60, 255), (250, 240, 230, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def branch(d, rnd, x, y, ang, l, w, depth, tips, segs):
    x2, y2 = x + math.cos(math.radians(ang)) * l, y + math.sin(math.radians(ang)) * l
    segs.append(((x, y), (x2, y2), w))
    if depth == 0 or l < 5:
        tips.append((x2, y2))
        return
    for da in (-rnd.uniform(18, 34), rnd.uniform(18, 34)):
        branch(d, rnd, x2, y2, ang + da, l * rnd.uniform(0.62, 0.78), w * 0.72, depth - 1, tips, segs)


def bush(d, rnd, x, y, size, depth=4):
    tips, segs = [], []
    branch(d, rnd, x, y, -90 + rnd.uniform(-8, 8), size, size * 0.34, depth, tips, segs)
    d.ellipse(sc([(x - size * 0.9, y - 4), (x + size * 0.9, y + 5)]), fill=SHADOW)
    for (a, b, w) in segs:
        d.line(sc([a, b]), fill=OL, width=int((w + 2) * S))
    for (a, b, w) in segs:
        d.line(sc([a, b]), fill=RED, width=int(w * S))
        d.ellipse(sc([(b[0] - w / 2, b[1] - w / 2), (b[0] + w / 2, b[1] + w / 2)]), fill=RED)
    for (a, b, w) in segs:
        d.line(sc([(a[0] - w * 0.2, a[1]), (b[0] - w * 0.2, b[1])]), fill=RED3, width=int(max(0.8, w * 0.3) * S))
    for (tx, ty) in tips:
        d.ellipse(sc([(tx - 2.4, ty - 2.4), (tx + 2.4, ty + 2.4)]), fill=RED, outline=OL, width=int(1 * S))
        for k in range(4):
            a = rnd.uniform(0, 6.3)
            px, py = tx + math.cos(a) * 2.6, ty + math.sin(a) * 2.6
            d.line(sc([(tx, ty), (px, py)]), fill=POLYP, width=int(0.8 * S))
    for (a, b, w) in segs[::3]:
        mx, my = (a[0] + b[0]) / 2, (a[1] + b[1]) / 2
        d.point(sc([(mx + 1, my)]), fill=POLYP)
    return tips


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    bush(d, random.Random(3), 64, 112, 34)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    bush(d, random.Random(8), 58, 110, 28)
    # the goby in the fork
    gx, gy = 66, 62
    d.ellipse(sc([(gx - 9, gy - 3.6), (gx + 9, gy + 3.6)]), fill=GOBY, outline=OL, width=int(1.2 * S))
    d.polygon(sc([(gx + 8, gy), (gx + 14, gy - 4), (gx + 14, gy + 4)]), fill=GOBY, outline=OL, width=int(1 * S))
    for k in (-4, 0, 4):
        d.line(sc([(gx + k, gy - 3.4), (gx + k, gy + 3.4)]), fill=GOBY2, width=int(1.2 * S))
    d.ellipse(sc([(gx - 7.5, gy - 2), (gx - 4.5, gy + 1)]), fill=(255, 255, 255, 255))
    d.ellipse(sc([(gx - 6.6, gy - 1.2), (gx - 5.2, gy + 0.2)]), fill=OL)
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    bush(d, random.Random(11), 46, 104, 28, 3)
    # a branch broken off, lying on the sand
    rnd = random.Random(4)
    tips, segs = [], []
    branch(d, rnd, 76, 100, -20, 16, 5, 2, tips, segs)
    for (p0, p1, w) in segs:
        d.line(sc([p0, p1]), fill=OL, width=int((w + 2) * S))
    for (p0, p1, w) in segs:
        d.line(sc([p0, p1]), fill=RED2, width=int(w * S))
    # the cowrie
    d.ellipse(sc([(96, 108), (116, 120)]), fill=(206, 150, 96, 255), outline=OL, width=int(1.2 * S))
    d.line(sc([(99, 114), (113, 113)]), fill=OL, width=int(1.2 * S))
    d.ellipse(sc([(99, 109), (106, 112)]), fill=(240, 210, 170, 255))
    return im


save(a(), 'RedCoralA')
save(b(), 'RedCoralB')
save(c(), 'RedCoralC')
print('ok')
