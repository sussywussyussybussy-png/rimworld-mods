# Plants round 566 (14 Dec): four more cesspit plants, each its biome's own instead of the plant it shared: seedpearl
# grass (the pearl beds, was mirror pearlweed), sea acanthus (the drowned hall, was mirror pearlweed), bellbine (the
# field of bells, was deep lantern) and cloudcap (the drowned sky, was choir lily); three growing looks each
# (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants566.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')).read()
exec(src[src.index("import sys"):src.index("# ---------------- sucker kelp")])
from PIL import Image, ImageDraw, ImageFilter


def lw(w): return max(1, int(w * S))


# ---------------- seedpearl grass: a tuft of eelgrass, every blade strung with little seed pearls
EG, EGD, EGL = (96, 150, 92, 255), (54, 96, 58, 255), (150, 196, 130, 255)
PEARL, PEARLD = (246, 240, 232, 255), (196, 186, 196, 255)


def pearl(d, x, y, r):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=PEARL, outline=OL)
    d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x - r * 0.05, y - r * 0.15)]), fill=(255, 255, 255, 255))
    d.arc(sc([(x - r * 0.8, y - r * 0.8), (x + r * 0.8, y + r * 0.8)]), 20, 120, fill=(220, 200, 230, 255), width=lw(0.6))


def blade(d, rnd, base, h, lean, pearls=True):
    pts = [(base[0] + lean * (t ** 1.8) * h * 0.5 + math.sin(t * 5 + base[0]) * 2, base[1] - t * h) for t in [i / 14.0 for i in range(15)]]
    d.line(sc(pts), fill=OL, width=lw(5.6)); d.line(sc(pts), fill=EG, width=lw(3.8))
    d.line(sc(pts[:-2]), fill=EGL, width=lw(1.0))
    if pearls:
        for i in range(3, 14, rnd.randint(2, 3)):
            x, y = pts[i]
            pearl(d, x + 3.2, y, rnd.uniform(2.2, 3.2))
    return pts[-1]


def seedpearl(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(64, 220), (192, 242)]), fill=(214, 200, 170, 255), outline=OL)                 # sand
    for k in range(8):                                                     # shells about its foot
        x = rnd.uniform(74, 182); y = rnd.uniform(226, 238)
        d.chord(sc([(x - 5, y - 4), (x + 5, y + 4)]), 180, 360, fill=(230, 220, 214, 255), outline=OL)
    n = rnd.randint(9, 12)
    for k in sorted(range(n), key=lambda k: rnd.random()):
        f = (k - (n - 1) / 2.0) / ((n - 1) / 2.0)
        blade(d, rnd, (128 + f * 30, 230), rnd.uniform(120, 200) * (1 - abs(f) * 0.3), f * 0.8 + rnd.uniform(-0.2, 0.2))
    bubbles(d, rnd, 3, (60, 30, 196, 140))
    return im


def seedpearl_harvest():
    rnd = random.Random(5661)
    im = new(128)
    shadow(im, (14, 90, 116, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(20, 70), (108, 108)]), fill=(150, 112, 70, 255), outline=OL)                    # a little basket
    d.ellipse(sc([(26, 72), (102, 98)]), fill=(110, 80, 50, 255))
    for _ in range(46):                                                    # heaped seed pearls, like rice
        x, y = 64 + rnd.gauss(0, 12), 82 + rnd.gauss(0, 5) - 6
        pearl(d, x, y, rnd.uniform(2.6, 3.6))
    for k in range(5):
        d.line(sc([(30 + k * 6, 100), (40 + k * 4, 104)]), fill=(120, 86, 52, 255), width=lw(0.8))
    return im


# ---------------- sea acanthus: deep-cut leaves curling over exactly like the carved leaves on the hall's capitals
AC, ACD, ACL = (128, 156, 120, 255), (72, 96, 72, 255), (196, 214, 180, 255)
MARB = (226, 222, 214, 255)


def acanthus_leaf(d, rnd, base, ang, L, curl):
    """A deeply lobed leaf rising and curling over at its tip like a volute."""
    ca, sa = math.cos(ang), math.sin(ang)
    spine = []
    for i in range(15):
        t = i / 14.0
        a = ang + curl * t ** 2.5 * 2.4
        if i == 0: spine.append(base)
        else:
            px, py = spine[-1]
            spine.append((px + math.cos(a) * L / 14, py + math.sin(a) * L / 14))
    left, right = [], []
    for i, (x, y) in enumerate(spine):
        t = i / 14.0
        a = ang + curl * t ** 2.5 * 2.4
        w = 16 * math.sin(math.pi * min(1, t * 1.15)) * (0.55 + 0.45 * abs(math.sin(t * 13)))      # the lobes
        left.append((x + math.cos(a - math.pi / 2) * w, y + math.sin(a - math.pi / 2) * w))
        right.append((x + math.cos(a + math.pi / 2) * w, y + math.sin(a + math.pi / 2) * w))
    d.polygon(sc(left + right[::-1]), fill=AC, outline=OL)
    d.line(sc(spine), fill=ACD, width=lw(1.6))
    for i in range(2, 13, 2):                                             # the cut veins to each lobe
        x, y = spine[i]
        d.line(sc([(x, y), left[i + 1]]), fill=ACD, width=lw(0.8))
        d.line(sc([(x, y), right[i + 1]]), fill=ACD, width=lw(0.8))
    tx, ty = spine[-1]
    d.ellipse(sc([(tx - 4, ty - 4), (tx + 4, ty + 4)]), fill=ACL, outline=OL)                    # the volute's eye


def acanthus(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (44, 210, 212, 244))
    d = ImageDraw.Draw(im)
    # a broken bit of marble at its foot, where it grows out of the hall's floor
    d.polygon(sc([(70, 236), (90, 214), (172, 212), (190, 236)]), fill=MARB, outline=OL)
    for k in range(4):
        d.line(sc([(84 + k * 22, 216), (80 + k * 24, 234)]), fill=(186, 180, 172, 255), width=lw(0.8))
    n = rnd.randint(5, 7)
    for k in sorted(range(n), key=lambda k: -abs(k - (n - 1) / 2.0)):
        f = (k - (n - 1) / 2.0) / ((n - 1) / 2.0)
        ang = -math.pi / 2 + f * 0.9
        acanthus_leaf(d, rnd, (128 + f * 20, 222), ang, rnd.uniform(110, 160) * (1 - abs(f) * 0.25), (1 if f >= 0 else -1) * rnd.uniform(0.8, 1.1))
    # a spike of hooded flowers out of the middle
    d.line(sc([(128, 220), (130, 70)]), fill=OL, width=lw(4)); d.line(sc([(128, 220), (130, 70)]), fill=ACD, width=lw(2.4))
    for k in range(9):
        y = 84 + k * 13
        for s in (-1, 1):
            d.polygon(sc([(129, y), (129 + s * 10, y - 4), (129 + s * 12, y + 4), (129 + s * 4, y + 6)]), fill=(214, 190, 220, 255), outline=OL)
            d.line(sc([(129 + s * 3, y + 1), (129 + s * 10, y - 3)]), fill=(120, 90, 130, 255), width=lw(0.8))
    bubbles(d, rnd, 3, (60, 30, 196, 140))
    return im


def acanthus_harvest():
    rnd = random.Random(5662)
    im = new(128)
    shadow(im, (14, 90, 116, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(4):                                                    # pale hearts of the leaves, cut, in a heap
        x = 36 + k * 18; y = 92 - abs(k - 1.5) * 4
        acanthus_leaf(d, rnd, (x + 4, y + 8), -math.pi / 2 + (k - 1.5) * 0.3, 30, 0.6 if k % 2 else -0.6)
    for k in range(3):
        x = 44 + k * 20
        d.ellipse(sc([(x - 8, 98), (x + 8, 110)]), fill=ACL, outline=OL)
        d.ellipse(sc([(x - 4, 101), (x + 4, 107)]), fill=(234, 240, 220, 255))
    return im


# ---------------- bellbine: a bindweed twining up a rusted stake, hung with verdigris trumpet bells
BB, BBD = (78, 132, 92, 255), (40, 80, 52, 255)
VERD, VERDD, VERDL = (98, 178, 160, 255), (54, 112, 100, 255), (176, 228, 210, 255)


def bell(d, x, y, r, ang):
    ca, sa = math.cos(ang), math.sin(ang)
    def p(u, v): return (x + ca * u - sa * v, y + sa * u + ca * v)
    pts = [p(0, -r * 0.3), p(r * 1.4, -r * 0.9), p(r * 1.6, -r * 1.0), p(r * 1.6, r * 1.0), p(r * 1.4, r * 0.9), p(0, r * 0.3)]
    d.polygon(sc(pts), fill=VERD, outline=OL)
    d.line(sc([p(r * 0.2, 0), p(r * 1.5, 0)]), fill=VERDL, width=lw(1.0))
    m = p(r * 1.6, 0)
    d.ellipse(sc([(m[0] - r * 0.4, m[1] - r * 1.0), (m[0] + r * 0.4, m[1] + r * 1.0)]) if abs(ca) > 0.5 else sc([(m[0] - r, m[1] - r * 0.4), (m[0] + r, m[1] + r * 0.4)]), fill=VERDD, outline=OL)
    c = p(r * 1.75, 0)
    d.ellipse(sc([(c[0] - 1.4, c[1] - 1.4), (c[0] + 1.4, c[1] + 1.4)]), fill=(214, 180, 90, 255))     # the clapper


def bellbine(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(70, 222), (186, 242)]), fill=(120, 110, 96, 255), outline=OL)
    # the rusted stake (an old diving-bell bolt rod) it climbs
    sx = 128 + rnd.uniform(-8, 8)
    d.polygon(sc([(sx - 4, 232), (sx - 3, 40), (sx + 3, 40), (sx + 4, 232)]), fill=(140, 82, 50, 255), outline=OL)
    d.ellipse(sc([(sx - 7, 34), (sx + 7, 44)]), fill=(160, 96, 58, 255), outline=OL)
    for k in range(6):
        y = rnd.uniform(60, 220); d.ellipse(sc([(sx - 2, y), (sx + 2, y + 3)]), fill=(196, 120, 66, 255))
    # the bines twining round it, two of them, and wandering off
    leaves, bells = [], []
    for b in range(2):
        ph = b * math.pi + rnd.uniform(0, 0.6)
        pts = [(sx + math.sin(t * 0.09 + ph) * 13, 232 - t) for t in range(0, 190, 4)]
        d.line(sc(pts), fill=OL, width=lw(3.4)); d.line(sc(pts), fill=BB, width=lw(1.8))
        for i in range(5 + b * 4, len(pts), 8):
            x, y = pts[i]
            side = 1 if (i // 8 + b) % 2 else -1
            leaves.append((x, y, side))
            if (i // 8) % 2 == 0: bells.append((x + side * 18, y + 6, side))
        # a runner wandering off the stake, with a bell at its end
        i = rnd.randint(14, 30); x, y = pts[i]; sd = 1 if b else -1
        run = spline([(x, y), (x + sd * 30, y - 10), (x + sd * 52, y + 10)], 8)
        d.line(sc(run), fill=OL, width=lw(3.0)); d.line(sc(run), fill=BB, width=lw(1.6))
        leaves.append((x + sd * 30, y - 10, sd)); bells.append((x + sd * 54, y + 12, sd))
    for (x, y, side) in leaves:                                            # heart-shaped leaves
        leaf(d, (x, y), -0.5 if side > 0 else math.pi + 0.5, 22, 13, BB, BBD)
    for (x, y, side) in bells:
        d.line(sc([(x - side * 12, y - 6), (x, y)]), fill=BB, width=lw(1.6))
        bell(d, x, y, rnd.uniform(9, 12), (1.2 if side > 0 else math.pi - 1.2) + rnd.uniform(-0.2, 0.2))
    bubbles(d, rnd, 3, (60, 30, 196, 140))
    return im


def bellbine_harvest():
    rnd = random.Random(5663)
    im = new(128)
    shadow(im, (14, 90, 116, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(7):                                                     # a handful of picked bells
        x, y = 40 + (k % 4) * 16 + (k // 4) * 8, 84 + (k // 4) * 12
        bell(d, x, y, 8, rnd.uniform(-0.8, 0.8) + (math.pi if k % 2 else 0))
    return im


# ---------------- cloudcap: a cluster of puffball mushrooms, soft white and heaped like cumulus
CC, CCD, CCL = (240, 242, 248, 255), (186, 192, 210, 255), (255, 255, 255, 255)


def puff(d, x, y, r, rnd):
    d.ellipse(sc([(x - r, y - r * 0.85), (x + r, y + r * 0.85)]), fill=CC, outline=OL)
    d.chord(sc([(x - r * 0.9, y - r * 0.2), (x + r * 0.9, y + r * 0.8)]), 0, 180, fill=CCD)
    d.ellipse(sc([(x - r * 0.55, y - r * 0.65), (x - r * 0.05, y - r * 0.25)]), fill=CCL)
    for _ in range(int(r * 0.8)):                                        # the soft warts on it
        a = rnd.uniform(math.pi * 1.1, math.pi * 1.9); rr = rnd.uniform(0.3, 0.8) * r
        px, py = x + math.cos(a) * rr, y + math.sin(a) * rr * 0.8
        d.ellipse(sc([(px - 0.9, py - 0.9), (px + 0.9, py + 0.9)]), fill=(220, 224, 236, 255))


def cloudcap(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (40, 206, 216, 244))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(52, 214), (204, 242)]), fill=(206, 212, 226, 255), outline=OL)               # the cloud floor it grows from
    for k in range(6):
        x = rnd.uniform(60, 196); d.ellipse(sc([(x - 12, 210), (x + 12, 230)]), fill=(226, 230, 240, 255))
    caps = []
    slots = [-52, -20, 14, 48]
    rnd.shuffle(slots)
    for k, sx in enumerate(slots[:rnd.randint(3, 4)]):
        r = rnd.uniform(16, 22) if k else rnd.uniform(30, 38)
        caps.append((128 + sx * (0.5 if k == 0 else 1) + rnd.uniform(-5, 5), 222 - r - rnd.uniform(14, 40), r))
    for k in range(3):                                                    # little new ones in the floor
        caps.append((128 + rnd.uniform(-70, 70), 222 - 6, rnd.uniform(6, 9)))
    for (x, y, r) in sorted(caps, key=lambda q: q[1] + q[2]):
        d.polygon(sc([(x - r * 0.28, y + r * 0.5), (x - r * 0.36, 224), (x + r * 0.36, 224), (x + r * 0.28, y + r * 0.5)]), fill=(222, 226, 236, 255), outline=OL)
        d.line(sc([(x - r * 0.1, y + r * 0.8), (x - r * 0.15, 222)]), fill=CCD, width=lw(0.8))
        puff(d, x, y, r, rnd)
    big = max(caps, key=lambda q: q[2])
    g = new(256); gd = ImageDraw.Draw(g)                                    # a breath of spores off the big one, like steam
    for j in range(7):
        yy = big[1] - big[2] - 6 - j * 10
        gd.ellipse(sc([(big[0] + math.sin(j) * 6 - 6 - j, yy - 5), (big[0] + math.sin(j) * 6 + 6 + j, yy + 5)]), fill=(240, 244, 255, 110 - j * 12))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    bubbles(d, rnd, 2, (60, 30, 196, 120))
    return im


def cloudcap_harvest():
    rnd = random.Random(5664)
    im = new(128)
    shadow(im, (14, 90, 116, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(5):                                                    # thick slices of puffball, white all through
        x = 34 + k * 14; y = 92 - abs(k - 2) * 3
        d.ellipse(sc([(x - 14, y - 10), (x + 14, y + 10)]), fill=(250, 250, 252, 255), outline=OL)
        d.ellipse(sc([(x - 11, y - 8), (x + 11, y + 8)]), outline=CCD, width=lw(0.8))
        for _ in range(5):
            px, py = x + rnd.uniform(-7, 7), y + rnd.uniform(-5, 5)
            d.ellipse(sc([(px - 0.6, py - 0.6), (px + 0.6, py + 0.6)]), fill=(226, 228, 236, 255))
    return im


for i, L in enumerate('ABC'):
    save_plant(seedpearl(5665 + i), 'Seedpearl', L)
    save_plant(acanthus(5668 + i), 'SeaAcanthus', L)
    save_plant(bellbine(5671 + i), 'Bellbine', L)
    save_plant(cloudcap(5674 + i), 'Cloudcap', L)
save_harvest(seedpearl_harvest(), 'Seedpearl')
save_harvest(acanthus_harvest(), 'SeaAcanthus')
save_harvest(bellbine_harvest(), 'Bellbine')
save_harvest(cloudcap_harvest(), 'Cloudcap')
print('ok')
