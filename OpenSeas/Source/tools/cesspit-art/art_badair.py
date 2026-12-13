# Round 353 of the perfect cesspit: the sulphur springs' gas hollows (Graphic_Random, 128x128).
#   BadAirBoard/BadAirBoard{A,B,C}.png  a board on a stake round a hollow where the bad air lies, painted yellow with a black
#                                       skull and bones: upright, hanging askew on one nail, and blown down face up.
#   GasDead/GasDead{A,B,C}.png          what walked or flew into the hollow and did not come out: small birds on their
#                                       backs, a rat, feathers and little white bones, the crust round them stained.
#   python art_badair.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

ROOT = sys.argv[1]
S = 4
OL = (32, 26, 22, 255)
WOOD, WOODH = (128, 94, 60, 255), (166, 128, 84, 255)
YEL, YELD = (236, 204, 60, 255), (190, 156, 36, 255)
BONE = (240, 234, 216, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def save(im, folder, name):
    os.makedirs(os.path.join(ROOT, folder), exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, folder, name + '.png'))


def skull(d, cx, cy, s=1.0, ink=OL):
    # crossed bones behind, the skull in front
    for a in (40, -40):
        r = math.radians(a)
        dx, dy = math.cos(r) * 11 * s, math.sin(r) * 11 * s
        d.line(sc([(cx - dx, cy + 4 * s - dy), (cx + dx, cy + 4 * s + dy)]), fill=ink, width=int(3 * s * S))
        for (bx, by) in ((cx - dx, cy + 4 * s - dy), (cx + dx, cy + 4 * s + dy)):
            d.ellipse(sc([(bx - 2.2 * s, by - 2.2 * s), (bx + 2.2 * s, by + 2.2 * s)]), fill=ink)
    d.ellipse(sc([(cx - 7 * s, cy - 9 * s), (cx + 7 * s, cy + 4 * s)]), fill=ink)
    d.rectangle(sc([(cx - 4 * s, cy + 2 * s), (cx + 4 * s, cy + 6 * s)]), fill=ink)
    for ex in (-3, 3):
        d.ellipse(sc([(cx + ex * s - 2 * s, cy - 4 * s), (cx + ex * s + 2 * s, cy)]), fill=YEL)


def board(d, x0, y0, x1, y1, tilt=0.0):
    cx, cy = (x0 + x1) / 2, (y0 + y1) / 2
    c, s_ = math.cos(tilt), math.sin(tilt)
    def R(x, y): return (cx + (x - cx) * c - (y - cy) * s_, cy + (x - cx) * s_ + (y - cy) * c)
    pts = [R(x0, y0), R(x1, y0), R(x1, y1), R(x0, y1)]
    d.polygon(sc([(x + 3, y + 4) for x, y in pts]), fill=(0, 0, 0, 50))
    d.polygon(sc(pts), fill=YEL)
    d.line(sc(pts + [pts[0]]), fill=OL, width=int(2 * S))
    inner = [R(x0 + 3, y0 + 3), R(x1 - 3, y0 + 3), R(x1 - 3, y1 - 3), R(x0 + 3, y1 - 3)]
    d.line(sc(inner + [inner[0]]), fill=YELD, width=S)
    return cx, cy


def stake(d, x, y0, y1):
    d.line(sc([(x + 6, y1), (x + 26, y1 - 14)]), fill=(0, 0, 0, 45), width=int(3 * S))
    d.line(sc([(x, y0), (x, y1)]), fill=OL, width=int(5 * S))
    d.line(sc([(x, y0), (x, y1)]), fill=WOOD, width=int(3 * S))
    d.line(sc([(x - 0.6, y0 + 2), (x - 0.6, y1 - 2)]), fill=WOODH, width=S)


# A: upright on its stake
im, d = new()
stake(d, 64, 40, 104)
cx, cy = board(d, 38, 22, 90, 58)
skull(d, cx, cy + 1)
save(im, 'BadAirBoard', 'BadAirBoardA')
# B: hanging askew on one nail
im, d = new()
stake(d, 60, 30, 104)
cx, cy = board(d, 36, 30, 88, 64, 0.35)
skull(d, cx, cy + 1, 0.95)
d.ellipse(sc([(58, 30), (62, 34)]), fill=(90, 90, 96, 255))
save(im, 'BadAirBoard', 'BadAirBoardB')
# C: blown down, lying face up, the stake snapped beside it
im, d = new()
d.line(sc([(30, 98), (62, 92)]), fill=OL, width=int(5 * S)); d.line(sc([(30, 98), (62, 92)]), fill=WOOD, width=int(3 * S))
cx, cy = board(d, 44, 46, 98, 82, -0.18)
skull(d, cx, cy + 1)
d.line(sc([(84, 104), (98, 110)]), fill=OL, width=int(5 * S)); d.line(sc([(84, 104), (98, 110)]), fill=WOOD, width=int(3 * S))
save(im, 'BadAirBoard', 'BadAirBoardC')


def stain(d, x, y, r):
    d.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=(150, 132, 40, 70))


def bird(d, x, y, a, col, k=1.6):
    # a small bird on its back: the round breast up, wings out, the little feet in the air
    c, s_ = math.cos(a), math.sin(a)
    def R(u, v): return (x + (u * c - v * s_) * k, y + (u * s_ + v * c) * k)
    d.polygon(sc([R(-9, 0), R(-4, -8), R(4, -7), R(9, 0), R(4, 7), R(-4, 8)]), fill=col, outline=OL)      # the wings spread
    d.ellipse(sc([(x - 5.5 * k, y - 5.5 * k), (x + 5.5 * k, y + 5.5 * k)]), fill=(min(250, col[0] + 40), min(250, col[1] + 40), min(250, col[2] + 30), 255), outline=OL, width=S)
    hx, hy = R(8, 0)
    d.ellipse(sc([(hx - 3.4 * k, hy - 3.4 * k), (hx + 3.4 * k, hy + 3.4 * k)]), fill=col, outline=OL, width=S)
    ex, ey = R(8.6, -1.4)
    d.line(sc([(ex - 1.2 * k, ey - 1.2 * k), (ex + 1.2 * k, ey + 1.2 * k)]), fill=OL, width=S)
    d.line(sc([(ex - 1.2 * k, ey + 1.2 * k), (ex + 1.2 * k, ey - 1.2 * k)]), fill=OL, width=S)
    bx, by = R(12, 0)
    d.polygon(sc([R(10.5, -1), (bx, by), R(10.5, 1)]), fill=(220, 160, 60, 255))
    for v in (-2, 2):
        fx, fy = R(-2, v)
        d.line(sc([(fx, fy), (fx - 2 * k, fy - 4 * k)]), fill=OL, width=int(1.4 * S))
    tx, ty = R(-13, 0)
    d.polygon(sc([R(-8, -2), (tx, ty - 2), (tx, ty + 2), R(-8, 2)]), fill=col, outline=OL)


def rat(d, x, y, a):
    c, s_ = math.cos(a), math.sin(a)
    def R(u, v): return (x + u * c - v * s_, y + u * s_ + v * c)
    tail = [R(-10, 0), R(-16, 3), R(-22, 1), R(-27, 4)]
    d.line(sc(tail), fill=(190, 150, 140, 255), width=int(1.6 * S))
    d.ellipse(sc([(x - 10, y - 6), (x + 10, y + 6)]), fill=(120, 110, 104, 255), outline=OL, width=S)
    hx, hy = R(11, 0)
    d.polygon(sc([R(7, -4), R(15, 0), R(7, 4)]), fill=(120, 110, 104, 255), outline=OL)
    d.ellipse(sc([(hx - 2, hy - 5), (hx + 2, hy - 1)]), fill=(200, 160, 150, 255), outline=OL)


def bones(d, rnd, n, box):
    x0, y0, x1, y1 = box
    for i in range(n):
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1)
        a = rnd.uniform(0, math.pi)
        dx, dy = math.cos(a) * 4, math.sin(a) * 4
        d.line(sc([(x - dx, y - dy), (x + dx, y + dy)]), fill=OL, width=int(2.6 * S))
        d.line(sc([(x - dx, y - dy), (x + dx, y + dy)]), fill=BONE, width=int(1.4 * S))


def feathers(d, rnd, n, box, col):
    x0, y0, x1, y1 = box
    for i in range(n):
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1)
        a = rnd.uniform(0, math.pi)
        dx, dy = math.cos(a) * 4, math.sin(a) * 4
        d.line(sc([(x - dx, y - dy), (x + dx, y + dy)]), fill=col, width=int(2.4 * S))


rnd = random.Random(2)
im, d = new()
stain(d, 64, 64, 40)
bird(d, 44, 50, 0.4, (226, 190, 40, 255)); bird(d, 84, 78, 2.6, (70, 62, 66, 255)); feathers(d, rnd, 6, (34, 34, 96, 96), (214, 196, 60, 255))
save(im, 'GasDead', 'GasDeadA')
im, d = new()
stain(d, 64, 64, 38)
rat(d, 62, 58, -0.3); bird(d, 84, 88, 1.2, (130, 104, 80, 255), 1.3); bones(d, rnd, 3, (30, 76, 60, 100))
save(im, 'GasDead', 'GasDeadB')
im, d = new()
stain(d, 64, 64, 36)
bones(d, rnd, 9, (34, 40, 96, 92)); feathers(d, rnd, 5, (36, 36, 94, 94), (140, 128, 110, 255))
d.ellipse(sc([(52, 54), (64, 64)]), fill=BONE, outline=OL, width=S)               # a little skull
d.ellipse(sc([(55, 57), (58, 60)]), fill=OL)
save(im, 'GasDead', 'GasDeadC')
print('ok')
