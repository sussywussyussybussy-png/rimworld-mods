# Plants round 580 (14 Dec): four drowned places that grew nothing get a plant of their own: the sea tomato (the
# drowned greenhouse: a tomato vine gone feral on its canes, the fruit swollen into clusters of glassy red beads like
# sea grapes), roe wheat (the drowned bakery: wheat gone to sea grass, its ears swollen into golden roe), honey heather
# (the drowned apiary: low heather whose bells are full of something sweet, with amber drops on it) and the cucumber
# rush (the drowned canal: bulrushes whose brown heads have gone soft and velvet, like sea cucumbers on sticks); three
# growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants580.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')).read()
exec(src[src.index("import sys"):src.index("# ---------------- sucker kelp")])
from PIL import Image, ImageDraw, ImageFilter


def lw(w): return max(1, int(w * S))


def stalk(d, pts, col, w=2.6):
    d.line(sc(pts), fill=OL, width=lw(w + 1.6)); d.line(sc(pts), fill=col, width=lw(w))


def bed(d, col, rnd, specks):
    d.ellipse(sc([(58, 222), (198, 246)]), fill=col, outline=OL)
    for _ in range(18):
        x, y = rnd.uniform(70, 186), rnd.uniform(227, 241)
        d.ellipse(sc([(x - 1, y - 0.8), (x + 1, y + 0.8)]), fill=specks)


# ---------------- the sea tomato
VINE, VINED = (78, 120, 62, 255), (44, 76, 40, 255)
TL, TLD = (70, 126, 78, 255), (40, 80, 50, 255)
RED, REDD, REDL = (214, 52, 50, 235), (140, 26, 34, 255), (255, 170, 160, 255)
CANE = (176, 150, 104, 255)


def bead(d, x, y, r):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=RED, outline=OL)
    d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x - r * 0.05, y - r * 0.15)]), fill=REDL)
    d.arc(sc([(x - r * 0.8, y - r * 0.8), (x + r * 0.8, y + r * 0.8)]), 20, 110, fill=REDD, width=lw(0.8))


def truss(d, x, y, rnd, n):
    pts = [(x, y)]
    for k in range(n):
        a = rnd.uniform(0, 2 * math.pi); rr = rnd.uniform(2, 9)
        pts.append((x + math.cos(a) * rr, y + 6 + abs(math.sin(a)) * rr))
    pts.sort(key=lambda p: p[1])
    for (px, py) in pts: d.line(sc([(x, y - 6), (px, py)]), fill=VINED, width=lw(1))
    for (px, py) in pts: bead(d, px, py, rnd.uniform(3.6, 5.2))
    d.polygon(sc([(x - 4, y - 6), (x, y - 9), (x + 4, y - 6), (x, y - 4)]), fill=VINE, outline=OL)


def seatomato(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (46, 214, 210, 244))
    d = ImageDraw.Draw(im)
    bed(d, (120, 92, 70, 255), rnd, (80, 60, 46, 255))
    for cx in (98, 158):   # the old garden canes, leaning
        stalk(d, [(cx, 234), (cx + rnd.uniform(-8, 8), 70)], CANE, 2.2)
        for yy in (110, 160, 200): d.line(sc([(cx - 4, yy), (cx + 4, yy + 2)]), fill=(200, 190, 170, 255), width=lw(1))
    trusses, leaves = [], []
    for k in range(rnd.randint(2, 3)):
        x0 = rnd.uniform(108, 148); H = rnd.uniform(130, 165); pts = []
        for i in range(16):
            t = i / 15.0
            pts.append((x0 + math.sin(t * 7 + k * 2) * 26 * t, 234 - t * H))
        stalk(d, pts, VINE, 2.4)
        for j in (3, 6, 9, 12):
            leaves.append((pts[j], -math.pi / 2 + (1.0 if (j + k) % 2 else -1.0) + rnd.uniform(-0.3, 0.3)))
        for j in (5, 9, 13):
            if rnd.random() < 0.8: trusses.append((pts[j][0] + rnd.choice([-12, 12]), pts[j][1] + 4))
    for (p, a) in leaves:   # the leaves gone ragged and frond-like, cut deep like a sea lettuce
        for da in (-0.35, 0.35): leaf(d, p, a + da, 20, 7, TL, TLD)
    for (x, y) in trusses: truss(d, x, y, rnd, rnd.randint(5, 8))
    bubbles(d, rnd, 3, (70, 30, 190, 110))
    return im


def seatomato_harvest():
    rnd = random.Random(5801)
    im = new(128)
    shadow(im, (16, 92, 114, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for (x, y) in [(40, 84), (64, 80), (88, 84)]: truss(d, x, y, rnd, 7)
    return im


# ---------------- roe wheat
STEM, STEMD = (150, 160, 90, 255), (96, 104, 56, 255)
ROE, ROED, ROEL = (246, 176, 60, 255), (190, 116, 30, 255), (255, 232, 160, 255)
GRASS, GRASSD = (96, 140, 92, 255), (56, 90, 60, 255)


def ear(d, x, y, ang, L, rnd):
    """An ear of wheat swollen into golden roe: pairs of beads up a rachis, with long soft awns trailing like feelers."""
    ux, uy = math.cos(ang), math.sin(ang); px, py = -uy, ux
    for i in range(9):
        t = i / 8.0; cx, cy = x + ux * L * t, y + uy * L * t
        r = 3.4 * (1 - t * 0.45)
        for s in (-1, 1):
            bx, by = cx + px * s * r * 0.9, cy + py * s * r * 0.9
            aw = [(bx, by), (bx + px * s * 6 + ux * 10, by + py * s * 6 + uy * 10 + math.sin(i) * 2)]
            d.line(sc(aw), fill=(230, 210, 150, 200), width=lw(0.7))
    for i in range(9):
        t = i / 8.0; cx, cy = x + ux * L * t, y + uy * L * t
        r = 3.4 * (1 - t * 0.45)
        for s in (-1, 1):
            bx, by = cx + px * s * r * 0.9, cy + py * s * r * 0.9
            d.ellipse(sc([(bx - r, by - r), (bx + r, by + r)]), fill=ROE, outline=OL)
            d.ellipse(sc([(bx - r * 0.45, by - r * 0.5), (bx, by - r * 0.05)]), fill=ROEL)
            d.point(sc([(bx + r * 0.25, by + r * 0.2)]), fill=ROED)


def roewheat(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (46, 214, 210, 244))
    d = ImageDraw.Draw(im)
    bed(d, (204, 188, 150, 255), rnd, (240, 226, 190, 255))
    ears = []
    n = rnd.randint(7, 10)
    for k in range(n):
        f = (k - (n - 1) / 2.0) / ((n - 1) / 2.0)
        bx = 128 + f * 34 + rnd.uniform(-3, 3)
        h = rnd.uniform(120, 170) * (1 - abs(f) * 0.2)
        lean = f * 34 + rnd.uniform(-10, 10)
        pts = [(bx + lean * t ** 1.6 + math.sin(t * 4 + k) * 3, 234 - h * t) for t in [i / 10.0 for i in range(11)]]
        stalk(d, pts, STEM, 1.8)
        a1 = math.atan2(pts[-1][1] - pts[-2][1], pts[-1][0] - pts[-2][0])
        ears.append((pts[-1][0], pts[-1][1], a1 + rnd.uniform(-0.3, 0.3) + (0.5 if f > 0 else -0.5) * abs(f)))
        leaf(d, pts[3], -math.pi / 2 + (1.1 if k % 2 else -1.1), 30, 4.5, GRASS, GRASSD)
    for (x, y, a) in ears: ear(d, x, y, a, rnd.uniform(26, 34), rnd)
    bubbles(d, rnd, 3, (70, 30, 190, 110))
    return im


def roewheat_harvest():
    rnd = random.Random(5802)
    im = new(128)
    shadow(im, (16, 92, 114, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(22, 70), (106, 104)]), fill=(226, 206, 160, 255), outline=OL)   # a heap of loose roe grain
    for _ in range(80):
        x, y = rnd.uniform(28, 100), rnd.uniform(62, 98)
        if ((x - 64) / 40.0) ** 2 + ((y - 86) / 24.0) ** 2 > 1: continue
        r = rnd.uniform(2.6, 3.6)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=ROE, outline=OL)
        d.ellipse(sc([(x - r * 0.45, y - r * 0.5), (x, y)]), fill=ROEL)
    return im


# ---------------- honey heather
HTH, HTHD = (84, 108, 70, 255), (48, 66, 44, 255)
BELL, BELLD, BELLL = (198, 120, 196, 255), (126, 64, 132, 255), (240, 196, 236, 255)
HON, HONL = (240, 168, 40, 230), (255, 226, 140, 255)


def bell(d, x, y, r, rnd):
    d.polygon(sc([(x - r, y - r * 0.6), (x + r, y - r * 0.6), (x + r * 0.8, y + r * 0.8), (x, y + r * 1.1), (x - r * 0.8, y + r * 0.8)]), fill=BELL, outline=OL)
    d.line(sc([(x - r * 0.4, y - r * 0.4), (x - r * 0.3, y + r * 0.7)]), fill=BELLL, width=lw(0.8))
    d.arc(sc([(x - r * 0.8, y + r * 0.4), (x + r * 0.8, y + r * 1.2)]), 0, 180, fill=BELLD, width=lw(0.8))
    if rnd.random() < 0.35:   # a bead of honey hanging from the mouth
        d.ellipse(sc([(x - 1.8, y + r * 1.1), (x + 1.8, y + r * 1.1 + 4)]), fill=HON, outline=OL)
        d.point(sc([(x - 0.6, y + r * 1.1 + 1)]), fill=HONL)


def honeyheather(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (40, 214, 216, 244))
    d = ImageDraw.Draw(im)
    bed(d, (110, 96, 80, 255), rnd, (150, 130, 100, 255))
    bells = []
    for k in range(rnd.randint(15, 19)):   # a low, wiry, rounded bush
        bx = rnd.uniform(100, 156); h = rnd.uniform(50, 110) * (1 - abs(bx - 128) / 80.0)
        tx = 128 + (bx - 128) * 3.2 + rnd.uniform(-14, 14)
        pts = [(bx + (tx - bx) * t + math.sin(t * 5 + k) * 3, 234 - h * t) for t in [i / 8.0 for i in range(9)]]
        stalk(d, pts, HTHD, 1.6)
        for i in range(2, 9):   # needle leaves in whorls
            x, y = pts[i]
            for s in (-1, 1): d.line(sc([(x, y), (x + s * 4, y - 2)]), fill=HTH, width=lw(1.3))
        for i in (4, 5, 6, 7, 8):
            x, y = pts[i]; bells.append((x + rnd.uniform(-6, 6), y + rnd.uniform(-2, 4), rnd.uniform(4.2, 5.4)))
    bells.sort(key=lambda b: b[1])
    for (x, y, r) in bells: bell(d, x, y, r, rnd)
    for _ in range(3):   # a heather shrimp visiting, like a bee
        x, y = rnd.uniform(80, 176), rnd.uniform(90, 150)
        d.ellipse(sc([(x - 4, y - 2), (x + 4, y + 2)]), fill=(250, 200, 120, 255), outline=OL)
        for j in range(3): d.line(sc([(x - 2 + j * 2, y - 2), (x - 2 + j * 2, y + 2)]), fill=(140, 80, 30, 255), width=lw(0.6))
        d.line(sc([(x + 4, y), (x + 10, y - 4)]), fill=OL, width=lw(0.5)); d.line(sc([(x + 4, y), (x + 10, y - 1)]), fill=OL, width=lw(0.5))
    bubbles(d, rnd, 3, (70, 30, 190, 110))
    return im


def honeyheather_harvest():
    rnd = random.Random(5803)
    im = new(128)
    shadow(im, (16, 92, 114, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for (x, y) in [(36, 94), (50, 98), (64, 94), (78, 98), (92, 94), (44, 82), (58, 84), (72, 82), (86, 84), (52, 70), (66, 72), (80, 70)]:
        bell(d, x, y, 6.5, rnd)
    return im


# ---------------- cucumber rush
RUSH, RUSHD = (110, 134, 80, 255), (66, 86, 50, 255)
CUC, CUCD, CUCL = (120, 70, 44, 255), (70, 38, 26, 255), (170, 112, 72, 255)


def head(d, x, y, L, w, rnd):
    """A bulrush head gone soft and velvet, warty like a sea cucumber, with a ring of little feeding tentacles on top."""
    d.rounded_rectangle(sc([(x - w, y - L), (x + w, y)]), radius=w * S, fill=CUC, outline=OL, width=lw(1))
    d.line(sc([(x - w * 0.45, y - L + 3), (x - w * 0.45, y - 3)]), fill=CUCL, width=lw(1.2))
    for _ in range(int(L / 3)):
        px, py = x + rnd.uniform(-w * 0.7, w * 0.7), rnd.uniform(y - L + 2, y - 2)
        d.ellipse(sc([(px - 0.9, py - 0.9), (px + 0.9, py + 0.9)]), fill=CUCD)
    for k in range(7):
        a = -math.pi / 2 + (k - 3) * 0.38
        d.line(sc([(x, y - L), (x + math.cos(a) * 6, y - L + math.sin(a) * 6)]), fill=(232, 200, 170, 255), width=lw(1))


def cucumberrush(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    bed(d, (96, 104, 92, 255), rnd, (60, 70, 60, 255))
    heads = []
    n = rnd.randint(6, 9)
    for k in range(n):
        f = (k - (n - 1) / 2.0) / ((n - 1) / 2.0)
        bx = 128 + f * 30 + rnd.uniform(-4, 4)
        h = rnd.uniform(140, 200) * (1 - abs(f) * 0.15)
        lean = f * 22
        pts = [(bx + lean * t + math.sin(t * 3 + k) * 2, 234 - h * t) for t in [i / 10.0 for i in range(11)]]
        if k % 3 != 1:
            stalk(d, pts, RUSH, 1.8)
            heads.append((pts[8][0] + lean * 0.05, pts[8][1] + 16, rnd.uniform(28, 36), rnd.uniform(5, 6.5)))
        else:   # the flat blades, taller and bending over
            tip = (pts[-1][0] + f * 30 + (14 if f >= 0 else -14), pts[-1][1] + 20)
            blade = [pts[0], pts[4], pts[7], (pts[9][0] + (tip[0] - pts[9][0]) * 0.5, pts[9][1] - 6), tip]
            stalk(d, blade, RUSHD, 2.4); d.line(sc(blade), fill=RUSH, width=lw(1))
    for (x, y, L, w) in heads: head(d, x, y, L, w, rnd)
    bubbles(d, rnd, 3, (70, 30, 190, 110))
    return im


def cucumberrush_harvest():
    rnd = random.Random(5804)
    im = new(128)
    shadow(im, (16, 92, 114, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k, (x, y) in enumerate([(40, 100), (58, 104), (76, 100), (94, 104), (50, 90), (70, 92), (86, 90)]):
        d.line(sc([(x, y), (x + 14, y - 30)]), fill=OL, width=lw(3)); d.line(sc([(x, y), (x + 14, y - 30)]), fill=RUSH, width=lw(1.6))
    for (x, y) in [(46, 86), (64, 90), (82, 86), (98, 90)]:   # the soft hearts, cut and bundled
        head(d, x, y, 26, 5, rnd)
    return im


for i, L in enumerate('ABC'):
    save_plant(seatomato(5810 + i), 'SeaTomato', L)
    save_plant(roewheat(5820 + i), 'RoeWheat', L)
    save_plant(honeyheather(5830 + i), 'HoneyHeather', L)
    save_plant(cucumberrush(5840 + i), 'CucumberRush', L)
save_harvest(seatomato_harvest(), 'SeaTomato')
save_harvest(roewheat_harvest(), 'RoeWheat')
save_harvest(honeyheather_harvest(), 'HoneyHeather')
save_harvest(cucumberrush_harvest(), 'CucumberRush')
print('ok')
