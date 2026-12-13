# Round 294 of the perfect cesspit: lava-tree moulds, the hollow stone stumps a flow left where it wrapped round living
# trees and the trees burned out of them, standing in groves on the lava gardens' black glass (Graphic_Random). 1x1.
#   LavaTree/LavaTreeA.png  a squat stump of ropy black rock, its hollow open at the top, a charred heart still in it.
#   LavaTree/LavaTreeB.png  a tall one broken off slantwise, the cast of the bark ridged up the inside of the break.
#   LavaTree/LavaTreeC.png  a mould fallen over and lying along the glass, the tube of it open at one end.
#   python art_lavatree.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'LavaTree')
S = 4
OL = (14, 10, 12, 255)
R1, R2, R3 = (62, 56, 60, 255), (40, 36, 40, 255), (96, 88, 92, 255)
HOLE, HOLE2 = (12, 9, 10, 255), (28, 22, 24, 255)
CHAR, CHAR2 = (52, 36, 26, 255), (90, 62, 40, 255)
ASH = (120, 112, 108, 255)
SHADOW = (0, 0, 0, 70)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def ragged(rnd, cx, cy, rx, ry, n=28, j=0.1):
    return [(cx + math.cos(2 * math.pi * k / n) * rx * rnd.uniform(1 - j, 1 + j),
             cy + math.sin(2 * math.pi * k / n) * ry * rnd.uniform(1 - j, 1 + j)) for k in range(n)]


def ropes(d, rnd, x0, x1, y0, y1, n):
    # the ropy skin of the flow that set round the trunk: curved folds across the face
    for k in range(n):
        y = y0 + (y1 - y0) * (k + rnd.uniform(0.2, 0.8)) / n
        pts = []
        for i in range(9):
            t = i / 8
            x = x0 + (x1 - x0) * t
            pts.append((x, y + math.sin(t * math.pi) * 3 + rnd.uniform(-0.6, 0.6)))
        d.line(sc(pts), fill=R2, width=int(1.4 * S))
        d.line(sc([(px, py - 1.4) for px, py in pts[2:7]]), fill=R3, width=int(1 * S))


def side(rnd, x, y0, y1, out, n=10):
    # one lumpy side of a trunk of set lava: clots bulging out of it
    pts = []
    for k in range(n + 1):
        t = k / n
        bulge = out * (rnd.uniform(0, 3.2) if 0 < k < n else 0)
        pts.append((x + bulge, y0 + (y1 - y0) * t))
    return pts


def stump(d, rnd, cx, foot, top, rw, top_slant=0.0, heart=True, bark=False):
    d.ellipse(sc([(cx - rw * 1.6, foot - 8), (cx + rw * 1.7, foot + 10)]), fill=SHADOW)
    # the flare at the foot where the flow pooled round it, in lobes
    d.polygon(sc(ragged(rnd, cx, foot, rw * 1.5, 8, 30, 0.18)), fill=R2, outline=OL, width=int(1.4 * S))
    for k in range(5):
        a = rnd.uniform(0.2, 2.9); lx, ly = cx + math.cos(a) * rw * 1.15, foot + math.sin(a) * 5
        d.ellipse(sc([(lx - 6, ly - 3), (lx + 6, ly + 3)]), fill=R1, outline=OL, width=int(1 * S))
    tl, tr = top - top_slant, top + top_slant
    L = side(rnd, cx - rw, tl, foot, -1)
    R = side(rnd, cx + rw, foot, tr, 1)
    d.polygon(sc(L + R), fill=R1, outline=OL, width=int(1.6 * S))
    # lit on the left
    d.polygon(sc([(x + 4, y) for x, y in L[1:-1]] + [(cx - rw * 0.45, foot - 3), (cx - rw * 0.5, tl + 5)]), fill=R3)
    # pahoehoe folds: drooping arcs, uneven
    y = top + 9
    while y < foot - 6:
        w = rw * rnd.uniform(0.7, 0.95); x0 = cx - w + rnd.uniform(-2, 2)
        pts = [(x0 + 2 * w * i / 8, y + math.sin(math.pi * i / 8) * rnd.uniform(3.5, 5) + (tr - tl) * (i / 8 - 0.5) * 0.5) for i in range(9)]
        d.line(sc(pts), fill=R2, width=int(1.6 * S))
        d.line(sc([(px, py - 1.5) for px, py in pts[1:8]]), fill=R3, width=int(0.9 * S))
        y += rnd.uniform(7, 12)
    # the rim, broken, and the hollow
    my = (tl + tr) / 2
    rim = ragged(rnd, cx, my, rw * 1.02, rw * 0.42, 26, 0.1)
    rim = [(x, y + (x - cx) / rw * top_slant) for x, y in rim]
    d.polygon(sc(rim), fill=R3, outline=OL, width=int(1.4 * S))
    hole = [(cx + (x - cx) * 0.64, my + (y - my) * 0.6) for x, y in rim]
    d.polygon(sc(hole), fill=HOLE, outline=OL, width=int(1 * S))
    if bark:
        for k in range(-3, 4):
            x = cx + k * rw * 0.16
            yy = my + (x - cx) / rw * top_slant * 0.6
            d.line(sc([(x, yy - rw * 0.15), (x + 0.6, yy + rw * 0.15)]), fill=HOLE2, width=int(1.2 * S))
    if heart:
        hx, hy = cx + rw * 0.1, my + 1
        d.polygon(sc([(hx - 6, hy + 2), (hx - 5, hy - 4), (hx - 1, hy - 8), (hx + 1, hy - 3), (hx + 4, hy - 6), (hx + 6, hy + 2)]), fill=CHAR, outline=OL, width=int(1 * S))
        for k in range(3):
            d.line(sc([(hx - 3 + k * 3, hy - 4), (hx - 2 + k * 3, hy + 1)]), fill=CHAR2, width=int(1 * S))


def a():
    im, d = new(); rnd = random.Random(1)
    stump(d, rnd, 62, 100, 48, 26)
    for x, y in ((26, 108), (100, 110)): d.ellipse(sc([(x - 3, y - 2), (x + 3, y + 2)]), fill=ASH, outline=OL, width=S)
    return im


def b():
    im, d = new(); rnd = random.Random(2)
    stump(d, rnd, 64, 108, 30, 20, top_slant=8, heart=False, bark=True)
    # a shard of the broken top lying at its foot
    d.polygon(sc([(88, 112), (96, 104), (110, 108), (104, 118)]), fill=R1, outline=OL, width=int(1.4 * S))
    return im


def c():
    im, d = new(); rnd = random.Random(3)
    d.ellipse(sc([(14, 70), (118, 100)]), fill=SHADOW)
    # the fallen tube, lying from upper left to lower right, open end toward the viewer at the right
    ax, ay, bx, by = 22, 62, 92, 84
    ang = math.atan2(by - ay, bx - ax); px, py = -math.sin(ang), math.cos(ang); r = 15
    top_e, bot_e = [], []
    for k in range(13):
        t = k / 12
        cx, cy = ax + (bx - ax) * t, ay + (by - ay) * t
        b1 = rnd.uniform(0, 3) if 0 < k < 12 else 0
        b2 = rnd.uniform(0, 3) if 0 < k < 12 else 0
        bot_e.append((cx + px * (r + b1), cy + py * (r + b1)))
        top_e.append((cx - px * (r + b2), cy - py * (r + b2)))
    d.polygon(sc(bot_e + top_e[::-1]), fill=R1, outline=OL, width=int(1.6 * S))
    for k in range(4):
        lx, ly = ax + (bx - ax) * rnd.uniform(0.1, 0.9) + px * (r + 3), ay + (by - ay) * rnd.uniform(0.1, 0.9) + py * (r + 3)
        d.ellipse(sc([(lx - 5, ly - 2.5), (lx + 5, ly + 2.5)]), fill=R2, outline=OL, width=int(1 * S))
    d.polygon(sc(ragged(rnd, ax, ay, 7, 15, 20, 0.12)), fill=R2, outline=OL, width=int(1.4 * S))
    t = 0.12
    while t < 0.9:
        cx, cy = ax + (bx - ax) * t, ay + (by - ay) * t
        w = rnd.uniform(4.5, 7.5)
        d.arc(sc([(cx - w, cy - r * 0.95), (cx + w, cy + r * 0.95)]), 270 + rnd.randint(-15, 15), 90 + rnd.randint(-15, 15), fill=R2, width=int(1.5 * S))
        t += rnd.uniform(0.1, 0.17)
    d.line(sc([(ax - px * r * 0.7, ay - py * r * 0.7), (bx - px * r * 0.7, by - py * r * 0.7)]), fill=R3, width=int(2 * S))
    end = ragged(rnd, bx, by, 9, 15, 24, 0.07)
    d.polygon(sc(end), fill=R3, outline=OL, width=int(1.4 * S))
    d.polygon(sc([(bx + (x - bx) * 0.62, by + (y - by) * 0.66) for x, y in end]), fill=HOLE, outline=OL, width=int(1 * S))
    for x, y in ((106, 100), (112, 92), (30, 92)): d.ellipse(sc([(x - 3, y - 2), (x + 3, y + 2)]), fill=ASH, outline=OL, width=S)
    return im


save(a(), 'LavaTreeA')
save(b(), 'LavaTreeB')
save(c(), 'LavaTreeC')
print('ok')
