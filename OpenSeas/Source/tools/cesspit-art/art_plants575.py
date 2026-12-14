# Plants round 575 (14 Dec): two more cesspit plants, each its biome's own instead of the plant it shared: the drowned
# rose (the drowned garden, was bell kelp: an old garden rose gone feral under the sea, its canes dark and thorny, its
# leaves gone thick and rubbery, its petals soft pink frills that open and close like anemone tentacles, and orange hips
# on it) and the lampflower (the glass garden, was glass kelp: flowers of clear glass on thin glass stems, each holding a
# small warm light in its cup, with glass leaves); three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest
# (Harvest/NAME, 128).
#   python art_plants575.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')).read()
exec(src[src.index("import sys"):src.index("# ---------------- sucker kelp")])
from PIL import Image, ImageDraw, ImageFilter


def lw(w): return max(1, int(w * S))


def glow(im, pts, col, r, blur=4, n=256):
    g = new(n); gd = ImageDraw.Draw(g)
    for (x, y) in pts: gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


# ---------------- the drowned rose
CANE, CANED = (70, 52, 46, 255), (40, 28, 26, 255)
RL, RLD = (62, 104, 70, 255), (36, 66, 44, 255)
PET, PETD, PETL = (232, 130, 160, 255), (176, 70, 110, 255), (252, 196, 212, 255)
HIP, HIPD = (232, 110, 40, 255), (170, 64, 24, 255)
SILT = (196, 186, 160, 255)


def rose(d, x, y, r, rnd):
    """A rose whose petals have gone soft and frilled, half open like an anemone: frilled tentacle-tips round a cup."""
    for k in range(11):
        a = -math.pi / 2 + (k - 5) * 0.32
        L = r * rnd.uniform(1.0, 1.35)
        tip = (x + math.cos(a) * L, y + math.sin(a) * L * 0.9)
        d.line(sc([(x, y), tip]), fill=OL, width=lw(3.2))
        d.line(sc([(x, y), tip]), fill=PETD if k % 2 else PET, width=lw(2.0))
        d.ellipse(sc([(tip[0] - 1.6, tip[1] - 1.6), (tip[0] + 1.6, tip[1] + 1.6)]), fill=PETL, outline=OL)
    d.ellipse(sc([(x - r * 0.7, y - r * 0.45), (x + r * 0.7, y + r * 0.45)]), fill=PET, outline=OL)
    for k in range(3):
        d.arc(sc([(x - r * (0.55 - k * 0.15), y - r * (0.35 - k * 0.1)), (x + r * (0.55 - k * 0.15), y + r * (0.35 - k * 0.1))]), 180, 360, fill=PETD, width=lw(1))
    d.ellipse(sc([(x - 1.6, y - 1.2), (x + 1.6, y + 1.2)]), fill=(250, 220, 120, 255))


def hip(d, x, y, r):
    d.ellipse(sc([(x - r * 0.8, y - r), (x + r * 0.8, y + r)]), fill=HIP, outline=OL)
    d.ellipse(sc([(x - r * 0.3, y - r * 0.6), (x, y - r * 0.2)]), fill=(255, 190, 120, 255))
    for k in range(3): d.line(sc([(x, y - r), (x - 2 + k * 2, y - r - 3)]), fill=CANED, width=lw(0.8))


def thorny(d, pts, rnd):
    d.line(sc(pts), fill=OL, width=lw(4.2)); d.line(sc(pts), fill=CANE, width=lw(2.6))
    for i in range(1, len(pts) - 1, 2):
        x, y = pts[i]; s = 1 if i % 4 == 1 else -1
        d.polygon(sc([(x, y - 1.5), (x + s * 5, y - 3), (x, y + 1.5)]), fill=CANED, outline=OL)


def drownedrose(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (46, 214, 210, 244))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(58, 222), (198, 246)]), fill=SILT, outline=OL)
    heads, hips, leaves = [], [], []
    n = rnd.randint(4, 6)
    for k in range(n):
        f = (k - (n - 1) / 2.0) / max(1, (n - 1) / 2.0)
        bx = 128 + f * 20
        h = rnd.uniform(90, 160) * (1 - abs(f) * 0.25)
        tx = bx + f * 60 + rnd.uniform(-10, 10)
        pts = [(bx + (tx - bx) * t ** 1.4 + math.sin(t * 6 + k) * 4, 232 - h * t) for t in [i / 12.0 for i in range(13)]]   # arching canes
        thorny(d, pts, rnd)
        heads.append((pts[-1][0], pts[-1][1], rnd.uniform(10, 14)))
        for j in (5, 8):
            leaves.append((pts[j], (-1 if f < 0 else 1) * rnd.uniform(0.5, 1.2) - math.pi / 2 * (0.4)))
        if rnd.random() < 0.7: hips.append((pts[7][0] + rnd.choice([-8, 8]), pts[7][1] + 4, rnd.uniform(4.5, 6)))
    for (p, ang) in leaves:   # thick, rubbery, sea-green leaves in threes
        for da in (-0.5, 0, 0.5): leaf(d, p, ang + da - (0 if ang > 0 else math.pi), 18, 6.5, RL, RLD)
    for (x, y, r) in hips: hip(d, x, y, r)
    for (x, y, r) in heads: rose(d, x, y, r, rnd)
    bubbles(d, rnd, 3, (70, 30, 190, 110))
    return im


def drownedrose_harvest():
    im = new(128)
    shadow(im, (16, 92, 114, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for (x, y) in [(34, 92), (50, 98), (66, 94), (82, 98), (96, 92), (42, 80), (58, 82), (74, 80), (90, 80), (58, 68), (74, 68)]:
        hip(d, x, y, 7.5)
    return im


# ---------------- the lampflower
GLS, GLSD, GLSL = (200, 232, 236, 150), (120, 170, 180, 230), (245, 252, 255, 230)
LAMP, LAMPL = (255, 200, 110, 255), (255, 240, 200, 255)
SAND = (226, 230, 224, 255)


def cup(im, x, y, r, rnd):
    glow(im, [(x, y - r * 0.3)], (255, 190, 90, 150), r * 1.4, 5)
    d = ImageDraw.Draw(im)
    pts = []
    for k in range(6):                                                    # a tulip cup of five glass petals
        a = math.pi + k * math.pi / 5
        pts.append((x + math.cos(a) * r, y + math.sin(a) * r * 1.1))
    shape = [(x - r * 0.55, y + r * 0.4)] + pts + [(x + r * 0.55, y + r * 0.4)]
    l = new(256); ImageDraw.Draw(l).polygon(sc(shape), fill=(222, 244, 248, 235))
    im.alpha_composite(outlined(l, 1.0))
    d = ImageDraw.Draw(im)
    for k in range(1, 5):
        px, py = pts[k]
        d.line(sc([(x, y + r * 0.3), (px, py)]), fill=GLSD, width=lw(0.8))
    d.ellipse(sc([(x - r * 0.32, y - r * 0.5), (x + r * 0.32, y)]), fill=LAMP)
    d.ellipse(sc([(x - r * 0.14, y - r * 0.38), (x + r * 0.14, y - r * 0.14)]), fill=LAMPL)
    d.line(sc([(x - r * 0.7, y - r * 0.5), (x - r * 0.5, y - r * 0.9)]), fill=GLSL, width=lw(1.2))   # the glint


def glassleaf(im, base, ang, L, W):
    l = new(256); d = ImageDraw.Draw(l)
    P = leaf(d, base, ang, L, W, GLS, GLSD)
    im.alpha_composite(l)


def lampflower(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (54, 216, 202, 244), a=60)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(60, 222), (196, 246)]), fill=SAND, outline=OL)
    for _ in range(30):                                                   # glass sand glinting
        x, y = rnd.uniform(70, 186), rnd.uniform(226, 242)
        d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(255, 255, 255, 255))
    heads = []
    n = rnd.randint(3, 5)
    for k in range(n):
        f = (k - (n - 1) / 2.0) / max(1, (n - 1) / 2.0)
        bx = 128 + f * 18
        h = rnd.uniform(90, 170) * (1 - abs(f) * 0.25)
        tx = bx + f * 40 + rnd.uniform(-8, 8)
        pts = [(bx + (tx - bx) * t, 232 - h * t + math.sin(t * 3) * 2) for t in [i / 10.0 for i in range(11)]]
        l = new(256); ld = ImageDraw.Draw(l)
        ld.line(sc(pts), fill=GLSD, width=lw(2.6)); ld.line(sc(pts), fill=GLSL, width=lw(0.8))
        im.alpha_composite(l)
        for j in (3, 6):
            glassleaf(im, pts[j], -math.pi / 2 + (0.9 if (j + k) % 2 else -0.9) + rnd.uniform(-0.2, 0.2), 24, 6)
        heads.append((pts[-1][0], pts[-1][1], rnd.uniform(11, 15)))
    for (x, y, r) in heads: cup(im, x, y, r, rnd)
    return im


def lampflower_harvest():
    rnd = random.Random(5754)
    im = new(128)
    shadow(im, (14, 92, 116, 116), 128, 70, 2)
    beads = [(30, 94), (44, 100), (58, 96), (72, 100), (86, 96), (100, 92), (38, 82), (52, 84), (66, 82), (80, 84), (94, 80), (58, 70), (74, 70)]
    glow(im, beads, (255, 200, 110, 90), 7, 3, 128)
    d = ImageDraw.Draw(im)
    for (x, y) in beads:   # clear beads of nectar, set hard as boiled sweets, a warm light in each
        d.ellipse(sc([(x - 6.5, y - 6), (x + 6.5, y + 6)]), fill=(250, 220, 160, 210), outline=OL)
        d.ellipse(sc([(x - 2.5, y - 2.5), (x + 2.5, y + 2.5)]), fill=LAMP)
        d.ellipse(sc([(x - 4.5, y - 4.5), (x - 1.5, y - 2)]), fill=(255, 255, 255, 230))
    return im


for i, L in enumerate('ABC'):
    save_plant(drownedrose(5750 + i), 'DrownedRose', L)
    save_plant(lampflower(5760 + i), 'Lampflower', L)
save_harvest(drownedrose_harvest(), 'DrownedRose')
save_harvest(lampflower_harvest(), 'Lampflower')
print('ok')
