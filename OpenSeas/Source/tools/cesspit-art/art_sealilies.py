# Round 244 of the perfect cesspit: sea lilies on the twilight shelf, three ways (Graphic_Random). 1x1, standable.
#   SeaLilies/SeaLiliesA.png  three pale sea lilies on beaded stalks, their feathered arms open to the current.
#   SeaLilies/SeaLiliesB.png  two, one tall and red, one short and yellow, leaning the same way.
#   SeaLilies/SeaLiliesC.png  one open and one with its arms curled shut, a brittle star at their feet.
#   python art_sealilies.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'SeaLilies')
S = 4
OL = (40, 34, 40, 255)
PALE, PALE2, PALE3 = (232, 222, 190, 255), (190, 176, 140, 255), (250, 246, 226, 255)
RED, RED2, RED3 = (200, 70, 72, 255), (150, 44, 52, 255), (236, 130, 120, 255)
YEL, YEL2, YEL3 = (230, 196, 84, 255), (180, 144, 50, 255), (250, 230, 150, 255)
STAR, STAR2 = (196, 120, 160, 255), (150, 80, 120, 255)
SHADOW = (20, 20, 30, 90)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def bez(p0, p1, p2, n=12):
    return [((1 - t) ** 2 * p0[0] + 2 * (1 - t) * t * p1[0] + t * t * p2[0],
             (1 - t) ** 2 * p0[1] + 2 * (1 - t) * t * p1[1] + t * t * p2[1]) for t in [i / (n - 1) for i in range(n)]]


def lily(d, x, y, h, lean, col, open_=True):
    c1, c2, c3 = col
    # the holdfast, its little roots
    d.ellipse(sc([(x - 6, y - 1), (x + 6, y + 4)]), fill=SHADOW)
    for k in (-1, 1):
        d.line(sc([(x, y), (x + k * 5, y + 2)]), fill=OL, width=int(2.4 * S))
        d.line(sc([(x, y), (x + k * 5, y + 2)]), fill=c2, width=int(1.2 * S))
    top = (x + lean, y - h)
    stalk = bez((x, y), (x + lean * 0.1, y - h * 0.6), top)
    d.line(sc(stalk), fill=OL, width=int(4 * S))
    d.line(sc(stalk), fill=c2, width=int(2.2 * S))
    for (sx, sy) in stalk[1:-1]:
        d.ellipse(sc([(sx - 1.6, sy - 0.8), (sx + 1.6, sy + 0.8)]), fill=c1, outline=OL, width=int(0.6 * S))
    # the cup
    d.ellipse(sc([(top[0] - 4, top[1] - 3), (top[0] + 4, top[1] + 3)]), fill=c1, outline=OL, width=int(1.4 * S))
    if open_:
        # the arms, feathered, fanned up and over toward the lean
        for k in range(7):
            ang = math.radians(-170 + k * 27)
            l = 22 + (k % 2) * 5
            tip = (top[0] + math.cos(ang) * l + lean * 0.25, top[1] + math.sin(ang) * l * 0.9)
            mid = (top[0] + math.cos(ang) * l * 0.5, top[1] + math.sin(ang) * l * 0.5 - 3)
            arm = bez(top, mid, tip, 8)
            d.line(sc(arm), fill=OL, width=int(2.8 * S))
            d.line(sc(arm), fill=c1, width=int(1.4 * S))
            for i in range(1, len(arm) - 1):
                ax, ay = arm[i]
                bx, by = arm[i + 1][0] - arm[i - 1][0], arm[i + 1][1] - arm[i - 1][1]
                nl = math.hypot(bx, by) or 1
                nx, ny = -by / nl, bx / nl
                for sgn in (-1, 1):
                    d.line(sc([(ax, ay), (ax + nx * sgn * 3.4, ay + ny * sgn * 3.4)]), fill=c3, width=int(0.8 * S))
    else:
        # arms curled shut, a closed bud: the arm lines drawn up to a point
        tx, ty = top
        bud = [(tx - 4, ty), (tx - 9, ty - 8), (tx - 7, ty - 17), (tx, ty - 24), (tx + 7, ty - 17), (tx + 9, ty - 8), (tx + 4, ty)]
        d.polygon(sc(bud), fill=c1, outline=OL, width=int(1.6 * S))
        for k in (-6, -3, 0, 3, 6):
            d.line(sc(bez((tx + k * 0.6, ty - 1), (tx + k * 1.3, ty - 12), (tx, ty - 23), 8)), fill=c2, width=int(1 * S))
        d.line(sc(bez((tx - 5, ty - 4), (tx - 7, ty - 12), (tx - 3, ty - 19), 6)), fill=c3, width=int(1 * S))


def brittle_star(d, x, y):
    for k in range(5):
        a = math.radians(k * 72 + 10)
        pts = bez((x, y), (x + math.cos(a + 0.5) * 7, y + math.sin(a + 0.5) * 5), (x + math.cos(a) * 13, y + math.sin(a) * 9), 8)
        d.line(sc(pts), fill=OL, width=int(2.6 * S))
        d.line(sc(pts), fill=STAR, width=int(1.3 * S))
    d.ellipse(sc([(x - 3.6, y - 3), (x + 3.6, y + 3)]), fill=STAR, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(x - 1.2, y - 1), (x + 1.2, y + 1)]), fill=STAR2)


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    lily(d, 34, 112, 62, 10, (PALE, PALE2, PALE3))
    lily(d, 90, 116, 54, 9, (PALE, PALE2, PALE3))
    lily(d, 62, 104, 40, 7, (PALE, PALE2, PALE3))
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    lily(d, 44, 114, 70, 12, (RED, RED2, RED3))
    lily(d, 88, 112, 42, 8, (YEL, YEL2, YEL3))
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    lily(d, 40, 108, 58, 10, (YEL, YEL2, YEL3))
    lily(d, 86, 104, 46, 8, (PALE, PALE2, PALE3), open_=False)
    brittle_star(d, 70, 114)
    return im


save(a(), 'SeaLiliesA')
save(b(), 'SeaLiliesB')
save(c(), 'SeaLiliesC')
print('ok')
