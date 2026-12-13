# Round 258 of the perfect cesspit: rafts of floating weed on the upside-down sea, seen from beneath, three ways
# (Graphic_Random). 1x1.
#   WeedRaft/WeedRaftA.png  a raft of golden weed, its little round floats bunched like grapes, fronds trailing down.
#   WeedRaft/WeedRaftB.png  a smaller raft with a weed crab clinging under it, the same gold as the weed.
#   WeedRaft/WeedRaftC.png  a raft with a baby turtle sheltering under it, its flippers out.
#   python art_weedraft.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'WeedRaft')
S = 4
OL = (52, 40, 18, 255)
WEED, WEED2, WEED3 = (196, 150, 50, 255), (150, 108, 34, 255), (232, 196, 100, 255)
FLOAT, FLOAT2 = (214, 170, 64, 255), (250, 226, 140, 255)
RIPPLE = (255, 255, 255, 60)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def frond(d, x, y, ang, l, rnd):
    pts = [(x, y)]
    a = ang
    for k in range(5):
        a += rnd.uniform(-22, 22)
        x += math.cos(math.radians(a)) * l / 5
        y += math.sin(math.radians(a)) * l / 5
        pts.append((x, y))
    d.line(sc(pts), fill=OL, width=int(4.4 * S), joint='curve')
    d.line(sc(pts), fill=WEED2, width=int(2.4 * S), joint='curve')
    # little leaves along it
    for (px, py) in pts[1:-1]:
        la = a + rnd.choice((-70, 70))
        qx, qy = px + math.cos(math.radians(la)) * 4, py + math.sin(math.radians(la)) * 4
        d.line(sc([(px, py), (qx, qy)]), fill=OL, width=int(3.4 * S))
        d.line(sc([(px, py), (qx, qy)]), fill=WEED, width=int(1.6 * S))


def raft(d, rnd, x, y, r, n):
    d.ellipse(sc([(x - r - 8, y - r * 0.8 - 8), (x + r + 8, y + r * 0.8 + 8)]), outline=RIPPLE, width=int(1.4 * S))
    for k in range(9):
        frond(d, x + rnd.uniform(-r * 0.6, r * 0.6), y + rnd.uniform(-r * 0.4, r * 0.4), rnd.uniform(0, 360), rnd.uniform(r * 0.7, r * 1.2), rnd)
    balls = []
    for k in range(n):
        a, rr = rnd.uniform(0, 6.28), r * math.sqrt(rnd.random()) * 0.8
        balls.append((x + math.cos(a) * rr, y + math.sin(a) * rr * 0.8, rnd.uniform(2.4, 3.6)))
    for (bx, by, br) in balls:
        d.ellipse(sc([(bx - br - 1.2, by - br - 1.2), (bx + br + 1.2, by + br + 1.2)]), fill=OL)
    for (bx, by, br) in balls:
        d.ellipse(sc([(bx - br, by - br), (bx + br, by + br)]), fill=FLOAT)
        d.ellipse(sc([(bx - br * 0.6, by - br * 0.6), (bx - br * 0.05, by - br * 0.05)]), fill=FLOAT2)


def a():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    raft(d, random.Random(2), 64, 64, 30, 34)
    return im


def b():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    raft(d, random.Random(5), 60, 62, 24, 22)
    # a weed crab, the weed's own colour, clinging to the raft's edge
    cx, cy = 84, 82
    for sg in (-1, 1):
        for k in range(3):
            ax = cx + sg * (5 + k * 2)
            d.line(sc([(cx + sg * 3, cy - 1 + k * 2), (ax + sg * 3, cy + 4 + k * 2)]), fill=OL, width=int(2.4 * S))
            d.line(sc([(cx + sg * 3, cy - 1 + k * 2), (ax + sg * 3, cy + 4 + k * 2)]), fill=WEED3, width=int(1 * S))
        d.line(sc([(cx + sg * 4, cy - 3), (cx + sg * 8, cy - 8)]), fill=OL, width=int(2.4 * S))
        d.ellipse(sc([(cx + sg * 8 - 2.6, cy - 11), (cx + sg * 8 + 2.6, cy - 6)]), fill=WEED3, outline=OL, width=S)
    d.ellipse(sc([(cx - 6, cy - 5), (cx + 6, cy + 5)]), fill=WEED3, outline=OL, width=int(1.4 * S))
    d.ellipse(sc([(cx - 3, cy - 3), (cx - 0.6, cy - 0.6)]), fill=(255, 240, 190, 255))
    return im


def c():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    raft(d, random.Random(9), 62, 60, 26, 26)
    # a baby turtle sheltering under the raft
    tx, ty = 68, 88
    SH, SH2, SK = (110, 84, 56, 255), (140, 110, 74, 255), (120, 130, 96, 255)
    for (fx, fy, gx, gy) in ((-6, -3, -15, -8), (6, -3, 15, -8), (-5, 5, -11, 11), (5, 5, 11, 11)):
        d.polygon(sc([(tx + fx, ty + fy - 1.6), (tx + gx, ty + gy), (tx + fx, ty + fy + 1.6)]), fill=SK, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(tx - 3.4, ty - 15), (tx + 3.4, ty - 7)]), fill=SK, outline=OL, width=int(1.2 * S))
    d.ellipse(sc([(tx - 8, ty - 9), (tx + 8, ty + 9)]), fill=SH, outline=OL, width=int(1.6 * S))
    d.ellipse(sc([(tx - 4, ty - 5), (tx + 4, ty + 5)]), fill=SH2, outline=OL, width=S)
    d.ellipse(sc([(tx - 2.2, ty - 13), (tx - 0.8, ty - 11.6)]), fill=OL)
    d.ellipse(sc([(tx + 0.8, ty - 13), (tx + 2.2, ty - 11.6)]), fill=OL)
    return im


save(a(), 'WeedRaftA')
save(b(), 'WeedRaftB')
save(c(), 'WeedRaftC')
print('ok')
