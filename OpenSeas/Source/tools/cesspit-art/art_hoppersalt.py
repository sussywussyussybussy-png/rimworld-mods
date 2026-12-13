# Round 336 of the perfect cesspit: hopper salt afloat on the brine lake, three ways (Graphic_Random). 1x1.
#   HopperSalt/HopperSaltA.png  three square hopper crystals riding the brine, stepped hollow funnels, rings round them.
#   HopperSalt/HopperSaltB.png  a raft of little hoppers grown together into one plate, a big one at its middle.
#   HopperSalt/HopperSaltC.png  a raft breaking up, plates drifting apart, a flamingo's pink feather caught among them.
#   python art_hoppersalt.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'HopperSalt')
S = 4
OL = (34, 44, 56, 255)
STEPS = [(246, 246, 240, 255), (222, 228, 230, 255), (196, 210, 218, 255), (164, 186, 200, 255), (120, 150, 172, 255)]
HI = (255, 255, 255, 255)
RIM = (210, 216, 214, 255)
RING = (190, 214, 230, 150)
WET = (60, 96, 128, 70)
PINK, PINKH = (236, 140, 150, 255), (250, 190, 196, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def rhomb(x, y, r, rot=0.0, sq=0.56):
    r *= 1.45
    pts = []
    for k in range(4):
        a = math.radians(45 + 90 * k) + rot
        pts.append((x + math.cos(a) * r, y + math.sin(a) * r * sq))
    return pts


def ripple(d, x, y, r):
    d.ellipse(sc([(x - r * 1.35, y - r * 0.5), (x + r * 1.35, y + r * 0.95)]), fill=WET)
    d.ellipse(sc([(x - r * 1.35, y - r * 0.5), (x + r * 1.35, y + r * 0.95)]), outline=RING, width=int(1.0 * S))
    d.ellipse(sc([(x - r * 1.7, y - r * 0.7), (x + r * 1.7, y + r * 1.2)]), outline=(190, 214, 230, 80), width=int(0.8 * S))


def hopper(d, x, y, r, rot=0.0, steps=5):
    """a square hollow funnel of salt seen from above and to the south: a thick rim, then steps down to a dark eye"""
    out = rhomb(x, y, r + 1.6, rot)
    d.polygon(sc(out), fill=OL)
    d.line(sc(out + [out[0]]), fill=OL, width=int(1.4 * S))
    # the rim's south faces, its thickness
    for k in range(steps):
        rr = r * (1 - k / (steps + 0.6))
        d.polygon(sc(rhomb(x, y + k * 0.5, rr, rot)), fill=STEPS[min(k, len(STEPS) - 1)])
        d.line(sc(rhomb(x, y + k * 0.5, rr, rot) + [rhomb(x, y + k * 0.5, rr, rot)[0]]), fill=(150, 170, 182, 255), width=int(0.6 * S))
    e = r * (1 - steps / (steps + 0.6)) + 0.6
    d.polygon(sc(rhomb(x, y + steps * 0.5, e, rot)), fill=(70, 104, 134, 255))
    # light along the north-west edges
    o = rhomb(x, y, r, rot)
    d.line(sc([o[2], o[3]]), fill=HI, width=int(1.0 * S))
    d.line(sc([o[1], o[2]]), fill=HI, width=int(0.8 * S))


def plate(d, pts):
    d.polygon(sc(pts), fill=OL)
    d.line(sc(pts + [pts[0]]), fill=OL, width=int(2.6 * S))
    d.polygon(sc(pts), fill=RIM)
    rnd = random.Random(len(pts) * 7 + int(pts[0][0]))
    xs = [q[0] for q in pts]; ys = [q[1] for q in pts]
    from PIL import ImageDraw as _D
    for k in range(90):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        # inside test
        ins = False
        for i in range(len(pts)):
            (x1, y1), (x2, y2) = pts[i], pts[(i + 1) % len(pts)]
            if (y1 > y) != (y2 > y) and x < (x2 - x1) * (y - y1) / (y2 - y1) + x1: ins = not ins
        if not ins: continue
        r = rnd.uniform(0.8, 2.0)
        d.rectangle(sc([(x - r, y - r * 0.6), (x + r, y + r * 0.6)]), fill=STEPS[0] if k % 3 else STEPS[2])
    d.line(sc(pts[:len(pts) // 2]), fill=HI, width=int(1.0 * S))


def a():
    im, d = new()
    for (x, y, r) in ((44, 60, 22), (88, 50, 16), (72, 90, 14)):
        ripple(d, x, y + 2, r)
    hopper(d, 88, 50, 13, 0.12)
    hopper(d, 44, 60, 17, -0.08)
    hopper(d, 72, 90, 11, 0.3)
    return im


def b():
    im, d = new(); rnd = random.Random(362)
    ripple(d, 64, 66, 34)
    pts = [(22, 62), (36, 46), (60, 40), (88, 44), (106, 58), (100, 78), (78, 90), (48, 90), (28, 80)]
    plate(d, pts)
    for (x, y, r) in ((36, 60, 5), (50, 50, 4), (82, 50, 5), (94, 66, 4.5), (40, 76, 4.5), (86, 80, 5), (62, 85, 3.5), (28, 70, 3)):
        hopper(d, x, y, r, rnd.uniform(-0.25, 0.25), 3)
    hopper(d, 64, 64, 11, 0.05)
    return im


def c():
    im, d = new(); rnd = random.Random(363)
    for (x, y, r) in ((44, 58, 20), (90, 72, 13), (52, 94, 9)):
        ripple(d, x, y, r)
    plate(d, [(24, 56), (38, 44), (60, 46), (66, 60), (56, 70), (34, 70)])
    hopper(d, 44, 56, 10, 0.1, 4)
    plate(d, [(78, 66), (92, 60), (104, 68), (100, 80), (84, 82)])
    hopper(d, 91, 71, 7, -0.2, 3)
    hopper(d, 52, 92, 8, 0.4, 4)
    # the feather caught between the plates
    for stage in (0, 1):
        q = [(64, 80), (70, 74), (78, 72), (74, 78), (66, 82)]
        if stage == 0:
            d.polygon(sc(q), fill=OL); d.line(sc(q + [q[0]]), fill=OL, width=int(2.0 * S))
        else:
            d.polygon(sc(q), fill=PINK)
            d.line(sc([(63, 82), (77, 73)]), fill=PINKH, width=int(0.9 * S))
    return im


save(a(), 'HopperSaltA')
save(b(), 'HopperSaltB')
save(c(), 'HopperSaltC')
print('ok')
