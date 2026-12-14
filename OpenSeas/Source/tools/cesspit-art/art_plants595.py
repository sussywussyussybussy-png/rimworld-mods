# Plants round 595 (14 Dec): four more drowned places that grew nothing get a plant of their own:
#   cornet weed (the drowned bandstand: a sea squirt colony, Clavelina, gone brassy gold, each zooid a little flared
#     bell on a curved stalk like the bell of a cornet or a tuba, crowded in a band, the mouths all turned outward),
#   vane weed (the drowned weather station: a stalked jellyfish, Haliclystus, its four arms held out flat with a little
#     cup at the end of each like an anemometer, standing on its stalk in the instrument yard and turning),
#   oakum moss (the drowned boatyard: a tarry black-brown tangle of hair weed, Chaetomorpha, grown in thick twisted
#     hanks between the boards, exactly like the oakum a caulker hammers into a hull's seams),
#   hose kelp (the drowned fire station: long flat strap kelp, Saccharina, gone red as canvas fire hose, coiled on the
#     floor in flat rolls and run out across it, a swollen brassy bladder at its tip like a nozzle);
# three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants595.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')).read()
exec(src[src.index("import sys"):src.index("# ---------------- sucker kelp")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def lw(w): return max(1, int(w * S))


def stalk(d, pts, col, w=2.6):
    d.line(sc(pts), fill=OL, width=lw(w + 1.6), joint='curve'); d.line(sc(pts), fill=col, width=lw(w), joint='curve')


def spl(ps, n=8):
    out = []
    for i in range(len(ps) - 1):
        p0 = ps[max(0, i - 1)]; p1 = ps[i]; p2 = ps[i + 1]; p3 = ps[min(len(ps) - 1, i + 2)]
        for k in range(n):
            t = k / n
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t * t + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t ** 3) for j in range(2)))
    out.append(ps[-1])
    return out


def base(d, col, lines=None, horizontal=False):
    d.ellipse(sc([(58, 222), (198, 246)]), fill=col, outline=OL)
    if lines:
        if horizontal:
            for y in range(226, 244, 5): d.line(sc([(66, y), (190, y)]), fill=lines, width=lw(0.8))
        else:
            for x in range(70, 190, 14): d.line(sc([(x, 224), (x - 2, 244)]), fill=lines, width=lw(0.8))


# ---------------- cornet weed
BR, BRD, BRL = (214, 170, 60, 255), (140, 96, 28, 255), (252, 230, 150, 255)


def bell(d, x, y, tx, ty, r, ang):
    """A stalk curving up from (x, y) to a flared bell at (tx, ty) opening toward ang."""
    mx, my = (x + tx) / 2 + math.cos(ang + math.pi / 2) * 8, (y + ty) / 2 + 6
    stalk(d, spl([(x, y), (mx, my), (tx, ty)], 6), BRD, 4.2)
    stalk(d, spl([(x, y), (mx, my), (tx, ty)], 6), BR, 2.4)
    ca, sa = math.cos(ang), math.sin(ang)
    # the flare: a trumpet profile from the throat out to the rim
    prof = [(0, 2.2), (r * 0.35, 3.0), (r * 0.75, r * 0.45), (r * 1.0, r * 0.95)]
    left = [(tx + ca * a - sa * b, ty + sa * a + ca * b) for a, b in prof]
    right = [(tx + ca * a + sa * b, ty + sa * a - ca * b) for a, b in prof]
    d.polygon(sc(left + right[::-1]), fill=BR, outline=OL)
    rx, ry = tx + ca * r, ty + sa * r
    # the rim, seen a little edge-on, its dark mouth
    pts = []
    for k in range(24):
        u = 2 * math.pi * k / 24
        a, b = math.cos(u) * r * 0.22, math.sin(u) * r * 0.95
        pts.append((rx + ca * a - sa * b, ry + sa * a + ca * b))
    d.polygon(sc(pts), fill=BRL, outline=OL)
    pts2 = [(rx + (p[0] - rx) * 0.74, ry + (p[1] - ry) * 0.74) for p in pts]
    d.polygon(sc(pts2), fill=(70, 40, 20, 255))
    d.line(sc([left[1], left[3]]), fill=BRL, width=lw(1.1))


def cornet(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (164, 128, 90, 255), (120, 88, 56, 255), False)   # the bandstand's boards
    # a crowded band of them, the bells turned outward all round, the back row higher
    n = rnd.randint(8, 12)
    items = []
    for k in range(n):
        x = rnd.uniform(94, 162)
        h = rnd.uniform(36, 96)
        side = -1 if x < 128 else 1
        ang = math.radians(-90 + side * rnd.uniform(15, 60))
        items.append((h, x, ang, rnd.uniform(15, 22)))
    for h, x, ang, r in sorted(items, key=lambda c: -c[0]):
        tx = x + math.cos(ang) * h * 0.35
        bell(d, x, 234, tx, 234 - h, r, ang)
    for _ in range(5):   # little ones budding at the foot
        x = rnd.uniform(90, 166)
        bell(d, x, 238, x + rnd.uniform(-6, 6), 238 - rnd.uniform(10, 18), rnd.uniform(4, 6), math.radians(-90 + rnd.uniform(-50, 50)))
    return im


def cornet_harvest():
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    for x, y, a in ((60, 200, -20), (70, 150, 10), (110, 220, -5), (120, 170, 20)):   # cut bells laid on their sides
        ang = math.radians(a)
        bell(d, x, y, x + math.cos(ang) * 50, y + math.sin(ang) * 50, 34, ang)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- vane weed
VN, VND, VNL = (150, 200, 210, 200), (60, 110, 130, 255), (220, 246, 250, 255)


def vane(im, x, y, h, rot, rnd, s=1.0):
    """A stalked jellyfish on its stalk: a goblet of a calyx and four arms held out flat with a cup on each."""
    d = ImageDraw.Draw(im)
    stalk(d, spl([(x, y), (x + rnd.uniform(-5, 5), y - h * 0.5), (x, y - h)], 6), VND, 2.4 * s)
    cx, cy = x, y - h
    # the four arms, seen from a little above: an ellipse of directions, turned by rot
    arms = []
    for k in range(4):
        u = rot + k * math.pi / 2
        ax, ay = cx + math.cos(u) * 30 * s, cy + math.sin(u) * 10 * s - 2
        arms.append((math.sin(u), ax, ay, u))
    for depth, ax, ay, u in sorted(arms):
        d.line(sc([(cx, cy - 3 * s), (ax, ay)]), fill=OL, width=lw(4.0 * s)); d.line(sc([(cx, cy - 3 * s), (ax, ay)]), fill=VNL, width=lw(2.4 * s))
        # the cup: a little hemisphere opening the way the arm turns, with the tentacle knot under it
        cr = 6.5 * s
        ox = -math.sin(u)
        d.ellipse(sc([(ax - cr, ay - cr * 0.8), (ax + cr, ay + cr * 0.8)]), fill=VN, outline=OL)
        d.ellipse(sc([(ax - cr * 0.6 + ox * 2, ay - cr * 0.5), (ax + cr * 0.6 + ox * 2, ay + cr * 0.5)]), fill=VND)
        for k in range(5):
            tx = ax + (k - 2) * 1.6 * s
            d.line(sc([(tx, ay + cr * 0.6), (tx, ay + cr * 0.6 + 3 * s)]), fill=VNL, width=lw(0.8))
        d.ellipse(sc([(ax - 1.6 * s, ay - cr * 0.7), (ax + 0.2, ay - cr * 0.4)]), fill=(255, 255, 255, 230))
    # the calyx: a translucent goblet with the eight pink gonads showing through
    g = [(cx - 9 * s, cy - 8 * s), (cx + 9 * s, cy - 8 * s), (cx + 4 * s, cy + 4 * s), (cx - 4 * s, cy + 4 * s)]
    d.polygon(sc(g), fill=VN, outline=OL)
    for k in range(4): d.line(sc([(cx - 6 * s + k * 4 * s, cy - 7 * s), (cx - 2 * s + k * 1.3 * s, cy + 2 * s)]), fill=(230, 140, 170, 255), width=lw(1.4 * s))
    d.ellipse(sc([(cx - 9 * s, cy - 11 * s), (cx + 9 * s, cy - 5 * s)]), fill=VNL, outline=OL)


def vaneweed(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (120, 140, 110, 255))   # the instrument yard's turf
    for _ in range(26):
        x, y = rnd.uniform(70, 186), rnd.uniform(226, 242)
        if ((x - 128) / 66.0) ** 2 + ((y - 234) / 11.0) ** 2 > 0.85: continue
        d.line(sc([(x, y), (x + rnd.uniform(-2, 2), y - 4)]), fill=(80, 110, 70, 255), width=lw(0.9))
    n = rnd.randint(3, 4)
    items = [(rnd.uniform(96, 160), rnd.uniform(228, 240), rnd.uniform(44, 110), rnd.uniform(0, math.pi), rnd.uniform(1.2, 1.6)) for _ in range(n)]
    for x, y, h, rot, s in sorted(items, key=lambda c: -c[2]):
        vane(im, x, y, h, rot, rnd, s)
    return im


def vaneweed_harvest():
    rnd = random.Random(5952)
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    for x, y, rot in ((90, 200, 0.3), (166, 214, 1.1), (128, 150, 0.7)):
        vane(big, x, y + 30, 30, rot, rnd, 1.7)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- oakum moss
OK, OKD, OKL = (92, 62, 34, 255), (40, 26, 16, 255), (156, 116, 66, 255)


def hank(d, pts, w, rnd):
    """A twisted hank of tarry hair weed: many fine strands laid round each other along pts."""
    line = spl(pts, 10)
    d.line(sc(line), fill=OL, width=lw(w + 2), joint='curve')
    d.line(sc(line), fill=OKD, width=lw(w), joint='curve')
    for k in range(7):
        off = (k - 3) * w / 8.0
        ph = rnd.uniform(0, 6)
        strand = []
        for i, (x, y) in enumerate(line):
            if i == 0: continue
            px, py = line[i - 1]
            dx, dy = x - px, y - py; L = math.hypot(dx, dy) or 1
            nx, ny = -dy / L, dx / L
            o = off * math.cos(i * 0.5 + ph)
            strand.append((x + nx * o, y + ny * o))
        d.line(sc(strand), fill=rnd.choice([OK, OKL, OK, (120, 84, 44, 255)]), width=lw(0.9))
    # frayed ends
    ex, ey = line[-1]
    for k in range(7):
        a = rnd.uniform(0, 2 * math.pi)
        d.line(sc([(ex, ey), (ex + math.cos(a) * rnd.uniform(4, 9), ey + math.sin(a) * rnd.uniform(4, 9))]), fill=OKL, width=lw(0.8))


def oakum(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (150, 110, 70, 255), (90, 60, 34, 255), True)   # the slip's boards
    # tar oozed along the seams
    for y in range(226, 244, 5):
        for _ in range(3):
            x = rnd.uniform(72, 184)
            d.ellipse(sc([(x - 4, y - 1.2), (x + 4, y + 1.2)]), fill=(24, 18, 14, 255))
    n = rnd.randint(5, 8)
    hanks = []
    for k in range(n):
        x = rnd.uniform(86, 170); h = rnd.uniform(40, 110); sway = rnd.uniform(-30, 30)
        hanks.append((h, x, sway))
    for h, x, sway in sorted(hanks, key=lambda c: -c[0]):
        pts = [(x, 236), (x + sway * 0.2, 236 - h * 0.35), (x + sway * 0.7 + rnd.uniform(-6, 6), 236 - h * 0.7), (x + sway, 236 - h)]
        hank(d, pts, rnd.uniform(6, 9), rnd)
    for _ in range(4):   # loose tangles on the boards
        x = rnd.uniform(80, 176)
        hank(d, [(x, 238), (x + 10, 232), (x + 22, 236)], 4, rnd)
    return im


def oakum_harvest():
    rnd = random.Random(5953)
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    # a skein of it pulled out and twisted for the seams, laid in a loop
    for k in range(3):
        r = 64 - k * 14
        pts = [(128 + math.cos(u) * r, 160 + math.sin(u) * r * 0.55) for u in [i * 2 * math.pi / 14 for i in range(15)]]
        hank(d, pts, 12, rnd)
    hank(d, [(180, 170), (206, 196), (226, 222)], 12, rnd)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- hose kelp
HK, HKD, HKL = (190, 50, 40, 255), (110, 24, 22, 255), (236, 110, 90, 255)
BRASS = (220, 176, 70, 255)


def strap(d, line, w):
    d.line(sc(line), fill=OL, width=lw(w + 2), joint='curve')
    d.line(sc(line), fill=HK, width=lw(w), joint='curve')
    d.line(sc(line), fill=HKD, width=lw(w * 0.18), joint='curve')   # the midrib, like the hose's flat seam
    d.line(sc([(x - w * 0.25, y - w * 0.15) for x, y in line]), fill=HKL, width=lw(w * 0.18), joint='curve')


def coil(d, cx, cy, r0, turns, w):
    pts = []
    t = 0.0
    while t < turns * 2 * math.pi:
        r = r0 + (w + 1.2) * t / (2 * math.pi)
        pts.append((cx + math.cos(t) * r, cy + math.sin(t) * r * 0.45))
        t += 0.2
    for i in range(len(pts) - 1, 0, -1):
        pass
    strap(d, pts, w)
    return pts[-1]


def nozzle(d, x, y, ang, s=1.0):
    ca, sa = math.cos(ang), math.sin(ang)
    p = [(0, 4), (14, 2.6), (14, -2.6), (0, -4)]
    pts = [(x + (ca * a - sa * b) * s, y + (sa * a + ca * b) * s) for a, b in p]
    d.polygon(sc(pts), fill=BRASS, outline=OL)
    d.ellipse(sc([(x + ca * 14 * s - 3 * s, y + sa * 14 * s - 3 * s), (x + ca * 14 * s + 3 * s, y + sa * 14 * s + 3 * s)]), fill=(250, 220, 120, 255), outline=OL)
    d.line(sc([(x + ca * 4 * s, y + sa * 4 * s - 2 * s), (x + ca * 11 * s, y + sa * 11 * s - 1.4 * s)]), fill=(255, 246, 200, 255), width=lw(0.9))


def hosekelp(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (150, 150, 146, 255), (110, 110, 106, 255), False)   # the engine-house's concrete
    # a flat coil of it lying on the floor, and two or three straps run out and up into the water, nozzle-tipped
    end = coil(d, rnd.uniform(112, 144), 232, 4, rnd.uniform(2.2, 3.2), 5.0)
    for k in range(rnd.randint(2, 3)):
        x = rnd.uniform(92, 164); h = rnd.uniform(80, 150); sway = rnd.uniform(-34, 34)
        pts = spl([(x, 236), (x + sway * 0.3, 236 - h * 0.3), (x - sway * 0.2, 236 - h * 0.65), (x + sway, 236 - h)], 8)
        strap(d, pts, 7.0)
        a = math.atan2(pts[-1][1] - pts[-3][1], pts[-1][0] - pts[-3][0])
        nozzle(d, pts[-1][0], pts[-1][1], a)
    a = rnd.uniform(-0.6, 0.6)
    strap(d, spl([end, (end[0] + 14, end[1] - 6), (end[0] + 28, end[1] - 2)], 6), 5.0)
    nozzle(d, end[0] + 28, end[1] - 2, a, 0.8)
    return im


def hosekelp_harvest():
    big = new(256); shadow(big, (32, 184, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    end = coil(d, 128, 168, 8, 3.2, 13.0)
    nozzle(d, end[0], end[1], 0.4, 2.2)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


for i, L in enumerate('ABC'):
    save_plant(cornet(6510 + i), 'CornetWeed', L)
    save_plant(vaneweed(6520 + i), 'VaneWeed', L)
    save_plant(oakum(6530 + i), 'OakumMoss', L)
    save_plant(hosekelp(6540 + i), 'HoseKelp', L)
save_harvest(cornet_harvest(), 'CornetWeed')
save_harvest(vaneweed_harvest(), 'VaneWeed')
save_harvest(oakum_harvest(), 'OakumMoss')
save_harvest(hosekelp_harvest(), 'HoseKelp')
