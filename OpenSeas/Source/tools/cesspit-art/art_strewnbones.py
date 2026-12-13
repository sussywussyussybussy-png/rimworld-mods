# Round 238 of the perfect cesspit: whale bones the scavengers dragged out onto the open floor, three ways (Graphic_Random). 1x1.
#   StrewnBones/StrewnBonesA.png  half a lower jaw, bowed, the bone-worms furring it red at the hinge end.
#   StrewnBones/StrewnBonesB.png  a flipper's bones still lying in order, the arm and the long fingers fanned like a hand.
#   StrewnBones/StrewnBonesC.png  a vertebra rolled on its side and two rib shards, a hagfish knotted round them.
#   python art_strewnbones.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'StrewnBones')
S = 4
OL = (64, 50, 38, 255)
BONE, BONE2, BONE3 = (224, 208, 172, 255), (186, 164, 124, 255), (244, 236, 212, 255)
STAIN = (150, 120, 84, 255)
WORM, WORM2 = (214, 52, 48, 255), (250, 120, 104, 255)
MAT = (240, 240, 232, 200)
HAG, HAG2, HAG3 = (176, 132, 136, 255), (136, 96, 104, 255), (214, 176, 176, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def limb(d, pts, widths, fill=BONE, hi=BONE3):
    # a bone along a centreline, its width varying, outlined; a pale streak down one side
    left, right = [], []
    for i, (x, y) in enumerate(pts):
        a = pts[max(i - 1, 0)]
        b = pts[min(i + 1, len(pts) - 1)]
        dx, dy = b[0] - a[0], b[1] - a[1]
        l = math.hypot(dx, dy) or 1
        nx, ny = -dy / l, dx / l
        w = widths[i] / 2
        left.append((x + nx * w, y + ny * w))
        right.append((x - nx * w, y - ny * w))
    d.polygon(sc(left + right[::-1]), fill=fill, outline=OL, width=int(1.6 * S))
    streak = [((lx * 2 + x) / 3, (ly * 2 + y) / 3) for (lx, ly), (x, y) in zip(left, pts)]
    d.line(sc(streak[1:-1]), fill=hi, width=int(1.4 * S))


def knob(d, x, y, rx, ry):
    d.ellipse(sc([(x - rx, y - ry), (x + rx, y + ry)]), fill=BONE, outline=OL, width=int(1.6 * S))
    d.ellipse(sc([(x - rx * 0.6, y - ry * 0.7), (x - rx * 0.05, y - ry * 0.15)]), fill=BONE3)


def worms(d, x, y, r, n, rnd):
    # a fur of bone-worm plumes: little red tufts packed on the bone
    for _ in range(n):
        a, k = rnd.uniform(0, 6.3), rnd.uniform(0, r)
        px, py = x + math.cos(a) * k, y + math.sin(a) * k * 0.8
        d.ellipse(sc([(px - 1.5, py - 1.5), (px + 1.5, py + 1.5)]), fill=WORM)
        d.ellipse(sc([(px - 0.6, py - 1.2), (px + 0.4, py - 0.2)]), fill=WORM2)


def mat(d, x, y, rx, ry):
    d.ellipse(sc([(x - rx, y - ry), (x + rx, y + ry)]), fill=MAT)


def arc(cx, cy, r, a0, a1, n):
    return [(cx + math.cos(math.radians(a0 + (a1 - a0) * i / (n - 1))) * r,
             cy + math.sin(math.radians(a0 + (a1 - a0) * i / (n - 1))) * r * 0.55) for i in range(n)]


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(3)
    mat(d, 34, 84, 22, 9)
    # half a lower jaw, bowed across the floor, thick at the hinge and narrowing to the chin
    pts = [(22, 80), (30, 66), (40, 54), (52, 44), (64, 38), (76, 35), (88, 36), (98, 40), (106, 46), (112, 54)]
    widths = [22, 21, 19, 17, 15, 13, 12, 10, 9, 7]
    limb(d, pts, widths)
    knob(d, 18, 86, 11, 9)
    for (x, y) in pts[3:9]:
        d.ellipse(sc([(x - 1.8, y - 1), (x + 1.8, y + 1)]), fill=STAIN)
    worms(d, 22, 80, 11, 70, rnd)
    worms(d, 64, 40, 5, 18, rnd)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(5)
    mat(d, 36, 96, 24, 9)
    # the arm: one short thick bone, then two side by side
    limb(d, [(20, 104), (30, 94), (40, 84)], [22, 16, 20])
    knob(d, 18, 106, 12, 10)
    limb(d, [(42, 78), (52, 68), (60, 60)], [11, 9, 11])
    limb(d, [(50, 88), (62, 80), (70, 72)], [11, 9, 11])
    # the fingers, fanned, each a row of short bones with rounded knuckles
    for k, ang in enumerate((-80, -55, -30, -6)):
        x, y = 62 + k * 4, 62 + k * 3
        for j in range(4 - (k == 0) - (k == 3)):
            l = 14 - j * 2.5
            ex = x + math.cos(math.radians(ang)) * l
            ey = y + math.sin(math.radians(ang)) * l
            w = 9 - j * 1.6
            limb(d, [(x, y), ((x + ex) / 2, (y + ey) / 2), (ex, ey)], [w, w * 0.75, w * 0.9])
            x, y = ex + math.cos(math.radians(ang)) * 2, ey + math.sin(math.radians(ang)) * 2
    worms(d, 28, 98, 9, 40, rnd)
    worms(d, 58, 74, 4, 12, rnd)
    return im


def hagfish(d, pts):
    limb(d, pts, [9] + [10] * (len(pts) - 3) + [7, 4], fill=HAG, hi=HAG3)
    hx, hy = pts[0]
    d.ellipse(sc([(hx - 5, hy - 4.5), (hx + 4, hy + 4.5)]), fill=HAG, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(hx - 1.5, hy - 2.5), (hx + 0.5, hy - 0.5)]), fill=HAG2)
    for k in (-2, 0, 2):
        d.line(sc([(hx - 4, hy + k), (hx - 8, hy + k * 1.8)]), fill=OL, width=int(1 * S))


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    rnd = random.Random(7)
    mat(d, 64, 82, 34, 11)
    # two rib shards, rounded and broken
    limb(d, [(14, 98), (24, 88), (36, 82), (48, 80)], [10, 10, 9, 8])
    limb(d, [(84, 112), (96, 104), (108, 100), (116, 100)], [10, 9, 8, 7])
    # the vertebra on its side: the round body, its wings, the spine up
    limb(d, [(22, 64), (36, 62), (48, 60)], [8, 11, 14])
    limb(d, [(80, 60), (92, 62), (106, 64)], [14, 11, 8])
    limb(d, [(64, 52), (66, 34), (68, 16)], [16, 11, 7])
    d.ellipse(sc([(42, 42), (86, 84)]), fill=BONE, outline=OL, width=int(2 * S))
    d.ellipse(sc([(49, 49), (79, 77)]), fill=BONE2, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(53, 52), (65, 62)]), fill=BONE3)
    worms(d, 70, 70, 8, 40, rnd)
    worms(d, 66, 28, 4, 12, rnd)
    # the hagfish, knotted round the shards and under the vertebra
    hagfish(d, [(20, 108), (30, 104), (40, 100), (50, 96), (62, 96), (74, 98), (84, 94), (92, 88), (100, 86), (108, 88)])
    return im


save(a(), 'StrewnBonesA')
save(b(), 'StrewnBonesB')
save(c(), 'StrewnBonesC')
print('ok')
