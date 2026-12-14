# Plants round 600 (14 Dec): a second plant of their own for four natural layers (GenStep_CesspitLayer.plant2):
#   coinweed (the coral reef: Halimeda, the cactus alga, chains of flat green kidney-shaped segments stiff with lime,
#     forking like a prickly pear, chalk-white at the edges; the sand of the reef is mostly its old coins),
#   grease lace (the whale fall: a tuft of fine white threads, the sulphur mats that grow on the fat of a whale, standing
#     up off the grey silt and waving, tipped yellow, with an oily sheen round the root),
#   pillow wrack (the lava fields: black glossy bladders stacked like pillow lava, each cracked across with a glowing
#     orange seam, a few dark blades out of the top),
#   ink lily (the kraken's grotto: a tall dark purple trumpet lily on a stem, its leaves curling like arms with pale
#     sucker spots along them, a drop of ink always hanging off the flower's lip);
# three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants600.py <OpenSeas Textures>/Cesspit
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


def base(d, col, rnd=None, pebbles=None):
    d.ellipse(sc([(58, 222), (198, 246)]), fill=col, outline=OL)
    if rnd and pebbles:
        for _ in range(12):
            x, y = rnd.uniform(70, 186), rnd.uniform(227, 241)
            d.ellipse(sc([(x - 2, y - 1.2), (x + 2, y + 1.2)]), fill=pebbles)


# ---------------- coinweed
CG, CGD, CGL = (110, 170, 90, 255), (54, 100, 50, 255), (226, 240, 210, 255)


def coin(d, x, y, ang, r):
    """One flat kidney-shaped segment, chalky at the rim."""
    ca, sa = math.cos(ang), math.sin(ang)
    pts = []
    for k in range(20):
        a = 2 * math.pi * k / 20
        rr = r * (1 - 0.18 * max(0, math.cos(a + math.pi)) ** 4)
        px, py = math.cos(a) * rr * 1.05, math.sin(a) * rr * 0.8
        pts.append((x + px * ca - py * sa, y + px * sa + py * ca))
    d.polygon(sc(pts), fill=CGL, outline=OL)
    inner = [(x + (px - x) * 0.82, y + (py - y) * 0.82) for px, py in pts]
    d.polygon(sc(inner), fill=CG)
    d.line(sc([(x - ca * r * 0.4, y - sa * r * 0.4), (x + ca * r * 0.4, y + sa * r * 0.4)]), fill=CGD, width=lw(0.7))


def coinchain(d, x, y, ang, n, r, rnd, depth=0):
    for k in range(n):
        coin(d, x, y, ang + math.pi / 2, r)
        if depth < 2 and k == n - 2 and rnd.random() < 0.75:
            coinchain(d, x, y, ang + rnd.choice((-1, 1)) * rnd.uniform(0.5, 0.8), rnd.randint(2, 3), r * 0.9, rnd, depth + 1)
        x += math.cos(ang) * r * 1.35; y += math.sin(ang) * r * 1.35
        ang += rnd.uniform(-0.25, 0.25)


def coinweed(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (226, 214, 180, 255), rnd, (250, 246, 230, 255))     # the reef's sand, its old coins in it
    for k in range(rnd.randint(3, 4)):
        x = 84 + k * 30 + rnd.uniform(-6, 6)
        ang = math.radians(-90 + rnd.uniform(-30, 30))
        coinchain(d, x, 232, ang, rnd.randint(6, 8), rnd.uniform(12, 14), rnd)
    return im


def coinweed_harvest():
    rnd = random.Random(6001)
    big = new(256); shadow(big, (32, 190, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    for _ in range(22):
        coin(d, rnd.uniform(70, 190), rnd.uniform(130, 210), rnd.uniform(0, 6.3), rnd.uniform(14, 18))
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- grease lace
LW_, LWD = (240, 236, 222, 255), (170, 164, 150, 255)
YT = (240, 210, 70, 255)


def lace(seed, harvest=False):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (120, 118, 112, 255))
    # the oily sheen round the root
    sh = new(256); ImageDraw.Draw(sh).ellipse(sc([(80, 222), (176, 242)]), fill=(140, 120, 200, 70))
    im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    for k in range(rnd.randint(4, 5)):
        x0 = 84 + k * 22 + rnd.uniform(-6, 6)
        for j in range(9):
            h = rnd.uniform(90, 170)
            sway = rnd.uniform(-30, 30)
            pts = spl([(x0 + rnd.uniform(-4, 4), 234), (x0 + sway * 0.3, 234 - h * 0.4), (x0 + sway * 0.8, 234 - h * 0.75), (x0 + sway, 234 - h)], 6)
            d.line(sc(pts), fill=LWD, width=lw(2.2))
            d.line(sc(pts), fill=LW_, width=lw(1.2))
            tx, ty = pts[-1]
            d.ellipse(sc([(tx - 1.8, ty - 1.8), (tx + 1.8, ty + 1.8)]), fill=YT, outline=OL)
    return im


def lace_harvest():
    rnd = random.Random(6002)
    big = new(256); shadow(big, (32, 190, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    for k in range(40):   # a skein of it laid across
        y0 = 150 + rnd.uniform(-20, 20)
        pts = spl([(50, y0), (110, y0 + rnd.uniform(-20, 20)), (160, y0 + rnd.uniform(-20, 20)), (210, y0 + rnd.uniform(-14, 14))], 6)
        d.line(sc(pts), fill=LWD, width=lw(2.0)); d.line(sc(pts), fill=LW_, width=lw(1.0))
        d.ellipse(sc([(208, pts[-1][1] - 1.6), (212, pts[-1][1] + 1.6)]), fill=YT)
    d.rectangle(sc([(118, 120), (132, 190)]), fill=(150, 110, 70, 255), outline=OL)   # tied in the middle
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- pillow wrack
PB, PBD, PBL = (40, 34, 40, 255), (14, 12, 16, 255), (120, 110, 130, 255)
LAVA = (255, 120, 30, 255)


def pillow(d, glow, x, y, rx, ry, rnd):
    d.ellipse(sc([(x - rx, y - ry), (x + rx, y + ry)]), fill=PB, outline=OL, width=lw(1.4))
    d.ellipse(sc([(x - rx * 0.6, y - ry * 0.75), (x - rx * 0.1, y - ry * 0.35)]), fill=PBL)
    seam = spl([(x - rx * 0.8, y + rnd.uniform(-3, 3)), (x - rx * 0.2, y + rnd.uniform(-4, 4)), (x + rx * 0.3, y + rnd.uniform(-4, 4)), (x + rx * 0.8, y + rnd.uniform(-3, 3))], 5)
    d.line(sc(seam), fill=LAVA, width=lw(1.4))
    glow.line(sc(seam), fill=(255, 120, 20, 160), width=lw(5))


def pillowwrack(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (60, 50, 50, 255), rnd, (110, 60, 40, 255))
    g = new(256); gd = ImageDraw.Draw(g)
    # a few dark blades out of the top first
    for k in range(rnd.randint(3, 5)):
        x = rnd.uniform(96, 160)
        h = rnd.uniform(60, 110)
        pts = spl([(x, 190), (x + rnd.uniform(-14, 14), 190 - h * 0.5), (x + rnd.uniform(-24, 24), 190 - h)], 6)
        stalk(d, pts, (60, 46, 40, 255), 5)
    stack = []
    for row, (y, n, rx) in enumerate(((222, 4, 20), (196, 3, 18), (172, 2, 16))):
        for i in range(n):
            x = 128 + (i - (n - 1) / 2.0) * rx * 1.7 + rnd.uniform(-4, 4)
            if rnd.random() < 0.85: stack.append((y + rnd.uniform(-3, 3), x, rx * rnd.uniform(0.85, 1.1)))
    for y, x, rx in sorted(stack, key=lambda q: q[0]):
        pillow(d, gd, x, y, rx, rx * 0.66, rnd)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(2 * S)))
    return im


def pillowwrack_harvest():
    rnd = random.Random(6003)
    big = new(256); shadow(big, (32, 190, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    g = new(256); gd = ImageDraw.Draw(g)
    for x, y, r in ((90, 170, 30), (160, 160, 34), (124, 206, 28), (190, 206, 22)):
        pillow(d, gd, x, y, r, r * 0.66, rnd)
    big.alpha_composite(g.filter(ImageFilter.GaussianBlur(2 * S)))
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- ink lily
IL, ILD, ILL = (84, 40, 110, 255), (40, 16, 56, 255), (170, 120, 200, 255)
LEAF, LEAFD = (70, 60, 80, 255), (34, 28, 40, 255)
INKC = (20, 14, 30, 255)


def arm_leaf(d, x, y, ang, L, rnd):
    pts = []
    for k in range(10):
        t = k / 9.0
        a = ang + t * rnd.uniform(0.8, 1.4) * (1 if ang > -math.pi / 2 else -1)
        pts.append((x + math.cos(a) * L * t, y + math.sin(a) * L * t))
    path = spl(pts, 4)
    for i, (px, py) in enumerate(path):
        w = 8.0 * (1 - i / float(len(path))) + 0.8
        d.ellipse(sc([(px - w - 1, py - w - 1), (px + w + 1, py + w + 1)]), fill=OL)
    for i, (px, py) in enumerate(path):
        w = 8.0 * (1 - i / float(len(path))) + 0.8
        d.ellipse(sc([(px - w, py - w), (px + w, py + w)]), fill=LEAF)
    for i in range(2, len(path) - 4, 4):
        px, py = path[i]; w = 3.2 * (1 - i / float(len(path)))
        d.ellipse(sc([(px - w, py - w), (px + w, py + w)]), fill=(200, 180, 210, 255))


def lily(d, x, y, s, rnd):
    """A trumpet flower facing sideways-up, with an ink drop off its lip."""
    d.polygon(sc([(x, y), (x - 16 * s, y - 30 * s), (x - 4 * s, y - 34 * s), (x + 8 * s, y - 36 * s), (x + 20 * s, y - 28 * s)]), fill=IL, outline=OL)
    d.polygon(sc([(x, y), (x - 6 * s, y - 32 * s), (x + 8 * s, y - 34 * s)]), fill=ILL)
    d.ellipse(sc([(x - 18 * s, y - 40 * s), (x + 22 * s, y - 26 * s)]), fill=ILD, outline=OL)
    for k in range(5):
        a = math.radians(200 + k * 35)
        d.line(sc([(x + 2 * s, y - 33 * s), (x + 2 * s + math.cos(a) * 14 * s, y - 33 * s + math.sin(a) * 5 * s)]), fill=ILL, width=lw(0.7))
    dx, dy = x + 20 * s, y - 26 * s
    d.ellipse(sc([(dx - 2.4, dy), (dx + 2.4, dy + 6)]), fill=INKC, outline=OL)


def inklily(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (70, 64, 76, 255))
    d.ellipse(sc([(110, 230), (150, 240)]), fill=INKC)   # the ink stain under it
    for k in range(rnd.randint(4, 6)):
        arm_leaf(d, 128 + rnd.uniform(-10, 10), 232, math.radians(rnd.choice((-130, -50)) + rnd.uniform(-15, 15)), rnd.uniform(60, 90), rnd)
    for k in range(rnd.randint(2, 3)):
        x = 108 + k * 22 + rnd.uniform(-6, 6)
        top = (x + rnd.uniform(-20, 20), rnd.uniform(70, 110))
        stalk(d, spl([(x, 232), ((x + top[0]) / 2 + rnd.uniform(-8, 8), (232 + top[1]) / 2), top], 6), LEAF, 3)
        lily(d, top[0], top[1] + 6, rnd.uniform(1.1, 1.4), rnd)
    return im


def inklily_harvest():
    rnd = random.Random(6004)
    big = new(256); shadow(big, (32, 190, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    for k in range(3):   # three cut lilies laid together, tied, ink pooling
        stalk(d, [(60 + k * 6, 210 - k * 8), (190 + k * 4, 150 - k * 10)], LEAF, 3.2)
        lily(d, 190 + k * 4, 170 - k * 10, 1.4, rnd)
    d.ellipse(sc([(50, 206), (100, 226)]), fill=INKC)
    d.rectangle(sc([(110, 170), (122, 196)]), fill=(200, 180, 120, 255), outline=OL)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


for i, L in enumerate('ABC'):
    save_plant(coinweed(6010 + i), 'Coinweed', L)
    save_plant(lace(6020 + i), 'GreaseLace', L)
    save_plant(pillowwrack(6030 + i), 'PillowWrack', L)
    save_plant(inklily(6040 + i), 'InkLily', L)
save_harvest(coinweed_harvest(), 'Coinweed')
save_harvest(lace_harvest(), 'GreaseLace')
save_harvest(pillowwrack_harvest(), 'PillowWrack')
save_harvest(inklily_harvest(), 'InkLily')
