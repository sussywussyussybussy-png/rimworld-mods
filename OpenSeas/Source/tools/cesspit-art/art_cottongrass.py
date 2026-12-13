# Round 322 of the perfect cesspit: cottongrass under the aurora's curtains, three ways (Graphic_Random). 1x1.
#   Cottongrass/CottongrassA.png  a tuft of thin blades with white cotton heads nodding on tall stalks.
#   Cottongrass/CottongrassB.png  a wider tuft, the heads blown out to one side and wisps of cotton trailing off them.
#   Cottongrass/CottongrassC.png  a tuft picked over: bare stalks, two heads left, loose fluff caught in the blades.
#   python art_cottongrass.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'Cottongrass')
S = 4
OL = (22, 26, 22, 255)
BL1, BL2, BL3 = (92, 112, 64, 255), (124, 140, 78, 255), (150, 120, 70, 255)
ST = (70, 76, 50, 255)
W1, W2, W3 = (226, 234, 230, 255), (248, 252, 250, 255), (186, 206, 200, 255)
SH = (0, 0, 0, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def curve(x0, y0, x1, y1, bend, n=8):
    pts = []
    for i in range(n + 1):
        t = i / n
        x = x0 + (x1 - x0) * t + bend * math.sin(t * math.pi * 0.5) * t
        y = y0 + (y1 - y0) * t
        pts.append((x, y))
    return pts


def blades(d, rnd, cx, cy, n, h, spread, stage):
    for k in range(n):
        x0 = cx + rnd.uniform(-spread * 0.3, spread * 0.3)
        ang = (k - (n - 1) / 2) / max(1, n - 1) * 1.4 + rnd.uniform(-0.15, 0.15)
        l = h * rnd.uniform(0.45, 0.8)
        x1, y1 = x0 + math.sin(ang) * l, cy - math.cos(ang) * l
        pts = curve(x0, cy, x1, y1, math.sin(ang) * l * 0.4)
        col = (BL1, BL2, BL3)[k % 3]
        if stage == 0:
            d.line(sc(pts), fill=OL, width=int(3.8 * S), joint='curve')
        else:
            d.line(sc(pts), fill=col, width=int(1.8 * S), joint='curve')


def head(d, x, y, r, stage, lean=0.0, wisps=0, rnd=None):
    """a cotton head: an untidy teardrop of fluff hanging a little from the stalk tip, with strands sticking out"""
    hr = random.Random(int(x * 31 + y * 17))
    lobes = []
    for i in range(11):
        t = hr.random()
        lx = hr.uniform(-0.7, 0.7) * (1.0 - 0.35 * t) + lean * 0.5 * t
        ly = -0.4 + t * 1.5
        lobes.append((x + lx * r, y + ly * r, r * hr.uniform(0.38, 0.6)))
    strands = []
    for i in range(7):
        a = hr.uniform(0, 2 * math.pi)
        l = r * hr.uniform(1.0, 1.5)
        strands.append((x + math.cos(a) * r * 0.3, y + r * 0.4 + math.sin(a) * r * 0.3, x + math.cos(a) * l, y + r * 0.4 + math.sin(a) * l * 0.9))
    if stage == 0:
        for (x0, y0, x1, y1) in strands:
            d.line(sc([(x0, y0), (x1, y1)]), fill=OL, width=int(2.6 * S))
        for (lx, ly, lr) in lobes:
            d.ellipse(sc([(lx - lr - 1.1, ly - lr - 1.1), (lx + lr + 1.1, ly + lr + 1.1)]), fill=OL)
    else:
        for (x0, y0, x1, y1) in strands:
            d.line(sc([(x0, y0), (x1, y1)]), fill=W3, width=int(0.9 * S))
        for (lx, ly, lr) in lobes:
            d.ellipse(sc([(lx - lr, ly - lr), (lx + lr, ly + lr)]), fill=W3)
        for (lx, ly, lr) in lobes:
            d.ellipse(sc([(lx - lr * 0.85, ly - lr), (lx + lr * 0.7, ly + lr * 0.55)]), fill=W1)
        d.ellipse(sc([(x - r * 0.45, y - r * 0.4), (x + r * 0.05, y + r * 0.2)]), fill=W2)


def stalk(d, x0, y0, x1, y1, bend, stage):
    pts = curve(x0, y0, x1, y1, bend)
    d.line(sc(pts), fill=OL if stage == 0 else ST, width=int((2.8 if stage == 0 else 1.0) * S), joint='curve')


def tuft(d, rnd, cx, cy, heads, h=34, spread=26, lean=0.0, wisps=0, bare=()):
    d.ellipse(sc([(cx - spread * 0.9, cy - 5), (cx + spread * 0.9, cy + 7)]), fill=SH)
    tops = []
    for (dx, hh, r) in heads:
        tops.append((cx + dx + lean * hh * 0.5, cy - hh, r))
    for stage in (0, 1):
        blades(d, random.Random(rnd), cx, cy, 9, h, spread, stage)
        for (tx, ty, r) in tops:
            stalk(d, cx + (tx - cx) * 0.25, cy - 2, tx, ty, lean * 6, stage)
        for (bx, bh) in bare:
            tx, ty = cx + bx, cy - bh
            stalk(d, cx + bx * 0.25, cy - 2, tx, ty, 0, stage)
            if stage == 1:
                d.ellipse(sc([(tx - 1.4, ty - 2.2), (tx + 1.4, ty + 0.6)]), fill=BL3)
        wr = random.Random(rnd * 7)
        for (tx, ty, r) in tops:
            head(d, tx, ty, r, stage, lean, wisps, wr)


def a():
    im, d = new()
    tuft(d, 81, 64, 106, [(-18, 58, 6.2), (-6, 74, 6.8), (8, 66, 6.4), (20, 54, 5.8), (2, 46, 5.4)])
    return im


def b():
    im, d = new()
    tuft(d, 82, 56, 108, [(-20, 50, 6.0), (-8, 66, 6.4), (6, 72, 6.6), (18, 58, 6.0), (28, 46, 5.4)], spread=32, lean=0.45)
    # loose cotton blown off downwind
    for (x, y, r) in ((104, 42, 3.4), (114, 56, 2.6), (96, 28, 2.4)):
        d.ellipse(sc([(x - r - 1, y - r - 1), (x + r + 1, y + r + 1)]), fill=OL)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=W1)
    return im


def c():
    im, d = new()
    tuft(d, 83, 64, 104, [(-14, 62, 6.0), (16, 50, 5.4)], bare=((-2, 70), (6, 58), (26, 44), (-26, 48)))
    for (x, y, r) in ((40, 104, 3.2), (86, 102, 3.6), (62, 112, 2.8), (30, 96, 2.4)):
        d.ellipse(sc([(x - r - 1, y - r * 0.7 - 1), (x + r + 1, y + r * 0.7 + 1)]), fill=OL)
        d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=W1)
    return im


save(a(), 'CottongrassA')
save(b(), 'CottongrassB')
save(c(), 'CottongrassC')
print('ok')
