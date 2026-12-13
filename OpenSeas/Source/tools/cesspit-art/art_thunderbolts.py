# Round 338 of the perfect cesspit: thunderbolts (belemnites) weathered out into the scree under the fossil bed's scarps,
# three ways (Graphic_Random). 1x1.
#   Thunderbolts/ThunderboltsA.png  a fan of buff scree, four amber thunderbolts lying in it.
#   Thunderbolts/ThunderboltsB.png  scree with two thunderbolts, one snapped to show its rays, and a string of star beads.
#   Thunderbolts/ThunderboltsC.png  a nodule split in two on the scree, a thunderbolt lying in the mould of one half.
#   python art_thunderbolts.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw

D = os.path.join(sys.argv[1], 'Thunderbolts')
S = 4
OL = (40, 30, 22, 255)
ST, STH, STD = (214, 190, 146, 255), (236, 218, 180, 255), (172, 146, 106, 255)
AM, AMH, AMD = (184, 112, 52, 255), (236, 170, 96, 255), (132, 74, 34, 255)
BEAD, BEADH = (196, 182, 160, 255), (230, 222, 206, 255)
NOD, NODH, NODD = (150, 136, 118, 255), (184, 170, 150, 255), (110, 98, 84, 255)
SH = (0, 0, 0, 40)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def save(im, name):
    os.makedirs(D, exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(D, name + '.png'))


def new():
    im = Image.new('RGBA', (128 * S, 128 * S), (0, 0, 0, 0))
    return im, ImageDraw.Draw(im)


def chip(rnd, x, y, r):
    n = rnd.randint(4, 6)
    a0 = rnd.uniform(0, 6.3)
    return [(x + math.cos(a0 + k * 6.283 / n + rnd.uniform(-0.3, 0.3)) * r * rnd.uniform(0.7, 1.15),
             y + math.sin(a0 + k * 6.283 / n + rnd.uniform(-0.3, 0.3)) * r * rnd.uniform(0.45, 0.75)) for k in range(n)]


def scree(d, rnd, cx, cy, w, h, n):
    d.ellipse(sc([(cx - w * 0.95, cy - h * 0.5), (cx + w * 0.95, cy + h * 0.95)]), fill=SH)
    chips = []
    for k in range(n):
        u, v = rnd.uniform(-1, 1), rnd.uniform(-1, 1)
        if u * u + v * v > 1: continue
        chips.append((cx + u * w * 0.85, cy + v * h * 0.75, rnd.uniform(3.0, 6.5)))
    chips.sort(key=lambda q: q[1])
    for (x, y, r) in chips:
        p = chip(rnd, x, y, r)
        d.polygon(sc(p), fill=OL)
        d.line(sc(p + [p[0]]), fill=OL, width=int(1.8 * S))
        d.polygon(sc(p), fill=rnd.choice((ST, ST, STD)))
        d.line(sc(p[:2]), fill=STH, width=int(0.9 * S))


def bolt(d, x, y, ang, l, w=7.0, snapped=False):
    """a belemnite guard: a long bullet, blunt at the head (with its hollow), tapering to a point"""
    ca, sa = math.cos(ang), math.sin(ang)
    def P(u, v): return (x + ca * u - sa * v, y + sa * u + ca * v)
    end = l * (0.62 if snapped else 1.0)
    pts = [P(0, -w / 2), P(end * 0.7, -w * 0.42)]
    if snapped:
        pts += [P(end, -w * 0.38), P(end + 0.6, 0), P(end, w * 0.38)]
    else:
        pts += [P(l * 0.92, -w * 0.18), P(l, 0), P(l * 0.92, w * 0.18)]
    pts += [P(end * 0.7, w * 0.42), P(0, w / 2), P(-1.0, 0)]
    d.polygon(sc(pts), fill=OL)
    d.line(sc(pts + [pts[0]]), fill=OL, width=int(2.0 * S))
    d.polygon(sc(pts), fill=AM)
    d.polygon(sc([P(0.5, -w * 0.1), P(end * 0.75, -w * 0.08), P(end * 0.75, w * 0.12), P(0.5, w * 0.16)]), fill=(206, 136, 70, 255))
    d.line(sc([P(0.5, -w * 0.28), P(end * 0.8, -w * 0.2)]), fill=AMH, width=int(1.4 * S))
    d.line(sc([P(0.5, w * 0.26), P(end * 0.75, w * 0.2)]), fill=AMD, width=int(0.8 * S))
    d.ellipse(sc([(P(0, 0)[0] - w * 0.22, P(0, 0)[1] - w * 0.22), (P(0, 0)[0] + w * 0.22, P(0, 0)[1] + w * 0.22)]), fill=AMD)
    if snapped:
        # the broken face, its fibres of calcite running out from the middle
        fx, fy = P(end, 0)
        d.ellipse(sc([(fx - w * 0.3, fy - w * 0.45), (fx + w * 0.3, fy + w * 0.45)]), fill=AMH)
        for k in range(6):
            a = k * math.pi / 3
            d.line(sc([(fx, fy), (fx + math.cos(a) * w * 0.28, fy + math.sin(a) * w * 0.42)]), fill=AMD, width=int(0.5 * S))
        # and the snapped-off point lying by it
        bolt(d, P(end + 4, w * 1.4)[0], P(end + 4, w * 1.4)[1], ang + 0.5, l * 0.36, w * 0.8)


def beads(d, x, y, ang, n, r=2.2):
    """a crinoid stem: a string of star-edged discs"""
    for st in (0, 1):
        for k in range(n):
            bx, by = x + math.cos(ang) * k * r * 1.5, y + math.sin(ang) * k * r * 1.5 + math.sin(k * 0.9) * 0.6
            if st == 0:
                d.ellipse(sc([(bx - r - 1, by - r * 1.25 - 1), (bx + r + 1, by + r * 1.25 + 1)]), fill=OL)
            else:
                d.ellipse(sc([(bx - r, by - r * 1.25), (bx + r, by + r * 1.25)]), fill=BEAD)
                d.line(sc([(bx - r * 0.5, by - r * 0.6), (bx - r * 0.5, by + r * 0.5)]), fill=BEADH, width=int(0.8 * S))


def a():
    im, d = new(); rnd = random.Random(381)
    scree(d, rnd, 64, 74, 50, 30, 140)
    bolt(d, 26, 68, -0.25, 40)
    bolt(d, 64, 88, 0.18, 36, 6.4)
    bolt(d, 98, 60, 2.8, 30, 5.6)
    bolt(d, 42, 100, -0.6, 24, 5.0)
    return im


def b():
    im, d = new(); rnd = random.Random(382)
    scree(d, rnd, 64, 76, 50, 28, 130)
    bolt(d, 22, 74, -0.1, 44, 7.6, snapped=True)
    bolt(d, 66, 98, -0.35, 34, 6.2)
    beads(d, 64, 58, 0.3, 9, 3.0)
    return im


def c():
    im, d = new(); rnd = random.Random(383)
    scree(d, rnd, 64, 84, 50, 22, 90)
    # the two halves of the nodule, lying open: rough grey lumps, the inside faces turned up
    for (cx, cy, rx, ry, seed, inner) in ((42, 70, 28, 18, 5, True), (94, 78, 22, 15, 9, False)):
        r2 = random.Random(seed)
        n = 16
        rim = [(cx + math.cos(k * 6.283 / n) * rx * r2.uniform(0.9, 1.08), cy + math.sin(k * 6.283 / n) * ry * r2.uniform(0.88, 1.1)) for k in range(n)]
        side = [(x, y + 5) for (x, y) in rim]
        d.polygon(sc(side), fill=OL); d.line(sc(side + [side[0]]), fill=OL, width=int(2.0 * S))
        d.polygon(sc(side), fill=NODD)
        d.polygon(sc(rim), fill=OL); d.line(sc(rim + [rim[0]]), fill=OL, width=int(2.0 * S))
        d.polygon(sc(rim), fill=NOD)
        inside = [(x * 0.84 + cx * 0.16, y * 0.82 + cy * 0.18) for (x, y) in rim]
        d.polygon(sc(inside), fill=NODH)
        for k in range(14):
            x, y = cx + r2.uniform(-rx, rx) * 0.6, cy + r2.uniform(-ry, ry) * 0.5
            d.ellipse(sc([(x - 0.8, y - 0.6), (x + 0.8, y + 0.6)]), fill=NOD)
    bolt(d, 22, 69, -0.08, 40, 7.4)
    # the empty mould in the other half
    d.polygon(sc([(78, 77), (104, 74), (110, 77), (104, 80), (78, 81)]), fill=NODD)
    return im


save(a(), 'ThunderboltsA')
save(b(), 'ThunderboltsB')
save(c(), 'ThunderboltsC')
print('ok')
