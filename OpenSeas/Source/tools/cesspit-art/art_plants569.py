# Plants round 569 (14 Dec): four more cesspit plants, each its biome's own instead of the plant it shared: saucer
# polyp (the jellyfish bloom, was glass kelp: pink stalked polyps topped with stacks of little saucers that come off
# one by one as baby jellyfish), prismwort (the prism caves, was glass kelp: clear faceted leaves whose edges split the
# light into bands of colour), grotto ice plant (the ice grotto, was snow anemone: a low rosette of thick blue-white
# leaves crusted with glittering beads like frost) and cinderbloom (the lava gardens, was smoke fern: charred black
# stalks tipped with glowing orange ember-flowers); three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest
# (Harvest/NAME, 128).
#   python art_plants569.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')).read()
exec(src[src.index("import sys"):src.index("# ---------------- sucker kelp")])
from PIL import Image, ImageDraw, ImageFilter


def lw(w): return max(1, int(w * S))


def glow(im, pts, col, r, blur=4, n=256):
    g = new(n); gd = ImageDraw.Draw(g)
    for (x, y) in pts: gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


# ---------------- saucer polyp
PP, PPD, PPL = (232, 150, 176, 255), (170, 84, 116, 255), (252, 206, 220, 255)
SILT = (214, 160, 170, 255)


def saucer(d, x, y, r, col=PPL, edge=PPD):
    d.ellipse(sc([(x - r, y - r * 0.32), (x + r, y + r * 0.32)]), fill=col, outline=OL)
    for k in range(8):   # the eight notched lobes of an ephyra's rim
        a = k / 8.0 * math.pi * 2
        d.ellipse(sc([(x + math.cos(a) * r * 0.86 - 1.2, y + math.sin(a) * r * 0.27 - 0.8), (x + math.cos(a) * r * 0.86 + 1.2, y + math.sin(a) * r * 0.27 + 0.8)]), fill=edge)


def saucerstalk(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (50, 212, 206, 244))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(58, 218), (198, 242)]), fill=SILT, outline=OL)
    tips = []
    n = rnd.randint(4, 6)
    for k in range(n):
        f = (k - (n - 1) / 2.0) / max(1, (n - 1) / 2.0)
        bx = 128 + f * 44 + rnd.uniform(-4, 4)
        h = rnd.uniform(70, 150) * (1 - abs(f) * 0.35)
        top = (bx + f * 10 + rnd.uniform(-6, 6), 228 - h)
        pts = spline([(bx, 228), ((bx + top[0]) / 2 + rnd.uniform(-6, 6), 228 - h * 0.5), top], 10)
        d.line(sc(pts), fill=OL, width=lw(5.2)); d.line(sc(pts), fill=PP, width=lw(3.4)); d.line(sc(pts), fill=PPL, width=lw(0.8))
        tips.append(top)
    glow(im, tips, (255, 190, 220, 90), 12)
    d = ImageDraw.Draw(im)
    for (x, y) in tips:   # the stack of saucers, smaller towards the top
        m = rnd.randint(4, 7)
        for j in range(m):
            saucer(d, x, y - j * 5, 9 - j * 0.6)
        for j in range(6):   # the polyp's tentacles round the top
            a = math.pi + j / 5.0 * math.pi
            d.line(sc([(x, y - m * 5 + 2), (x + math.cos(a) * 9, y - m * 5 - 6 + math.sin(a) * 4)]), fill=PPD, width=lw(0.8))
    for k in range(rnd.randint(2, 4)):   # little ones come off and swim away
        x, y = rnd.uniform(60, 196), rnd.uniform(30, 90)
        saucer(d, x, y, rnd.uniform(5, 7), (255, 220, 232, 220))
    bubbles(d, rnd, 2, (60, 30, 196, 120))
    return im


def saucerstalk_harvest():
    rnd = random.Random(5691)
    im = new(128)
    shadow(im, (14, 92, 116, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for (x, y, m) in ((44, 96, 6), (66, 100, 8), (88, 94, 5), (56, 82, 5), (78, 82, 6)):   # stacks of pink saucers
        for j in range(m):
            saucer(d, x, y - j * 4, 12 - j * 0.4)
    return im


# ---------------- prismwort
PZ, PZD = (214, 236, 246, 200), (130, 170, 196, 255)
SPECT = [(255, 90, 90, 255), (255, 176, 60, 255), (250, 236, 80, 255), (90, 220, 110, 255), (80, 160, 255, 255), (170, 100, 240, 255)]
CAVE = (110, 104, 130, 255)


def facet_leaf(d, base, ang, L, W, rnd):
    ca, sa = math.cos(ang), math.sin(ang)
    loc = [(0, 0), (L * 0.35, -W), (L * 0.8, -W * 0.6), (L, 0), (L * 0.8, W * 0.6), (L * 0.35, W)]
    P = [(base[0] + u * ca - v * sa, base[1] + u * sa + v * ca) for (u, v) in loc]
    d.polygon(sc(P), fill=PZ, outline=OL)
    for (a, b) in ((0, 2), (0, 4), (1, 3), (5, 3)):
        d.line(sc([P[a], P[b]]), fill=(255, 255, 255, 200), width=lw(0.6))
    # the rainbow edge along one side
    k0 = rnd.randint(0, 5)
    for j in range(3):
        c = SPECT[(k0 + j) % 6]
        p, q = P[1], P[2]
        off = (j + 1) * 1.1
        d.line(sc([(p[0] - sa * off, p[1] + ca * off), (q[0] - sa * off, q[1] + ca * off)]), fill=c, width=lw(1.0))
    return P


def prismwort(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (50, 212, 206, 244))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(56, 232), (80, 216), (176, 214), (202, 230), (170, 244), (84, 244)]), fill=CAVE, outline=OL)
    stems = rnd.randint(3, 4)
    tips = []
    for k in range(stems):
        f = (k - (stems - 1) / 2.0) / max(1, (stems - 1) / 2.0)
        bx = 128 + f * 20
        h = rnd.uniform(110, 170) * (1 - abs(f) * 0.25)
        tx = bx + f * 40
        pts = spline([(bx, 228), (bx + f * 14, 228 - h * 0.5), (tx, 228 - h)], 10)
        d.line(sc(pts), fill=OL, width=lw(3.6)); d.line(sc(pts), fill=PZD, width=lw(2.0))
        for j in range(4, len(pts) - 2, 5):
            s = 1 if j % 2 else -1
            facet_leaf(d, pts[j], -math.pi / 2 + s * rnd.uniform(0.6, 1.0), rnd.uniform(22, 32), rnd.uniform(6, 9), rnd)
        facet_leaf(d, pts[-1], -math.pi / 2 + f * 0.3, 30, 9, rnd)
        tips.append(pts[-1])
    sp = new(256); spd = ImageDraw.Draw(sp)                  # the light it throws, in a fan of bands on the cave floor
    for j, c in enumerate(SPECT):
        spd.polygon(sc([(128, 150), (60 + j * 22, 236), (80 + j * 22, 236)]), fill=c[:3] + (40,))
    im.alpha_composite(sp.filter(ImageFilter.GaussianBlur(2 * S)))
    glow(im, tips, (255, 255, 255, 120), 6, 3)
    d = ImageDraw.Draw(im)
    bubbles(d, rnd, 2, (60, 30, 196, 120))
    return im


def prismwort_harvest():
    rnd = random.Random(5692)
    im = new(128)
    shadow(im, (14, 92, 116, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(7):
        facet_leaf(d, (30 + k * 9 + rnd.uniform(-2, 2), 100 - (k % 2) * 6), -0.4 - rnd.uniform(0, 0.4), rnd.uniform(30, 40), 9, rnd)
    return im


# ---------------- grotto ice plant
IP, IPD, IPL = (168, 206, 226, 255), (90, 130, 162, 255), (222, 240, 250, 255)
ICE = (206, 226, 240, 255)


def beads(d, rnd, P, n):
    xs = [p[0] for p in P]; ys = [p[1] for p in P]
    for _ in range(n):
        x, y = rnd.uniform(min(xs), max(xs)), rnd.uniform(min(ys), max(ys))
        r = rnd.uniform(0.9, 1.7)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=(245, 252, 255, 230))


def fat_leaf(d, rnd, base, ang, L, W):
    P = leaf(d, base, ang, L, W, IP, IPD)
    return P


def iceplant(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (40, 206, 216, 246))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(48, 214), (208, 244)]), fill=ICE, outline=OL)
    for k in range(5):   # icicles of the grotto floor
        x = rnd.uniform(60, 196)
        d.polygon(sc([(x - 4, 226), (x, 206 + rnd.uniform(-6, 6)), (x + 4, 226)]), fill=IPL, outline=OL)
    Ps = []
    rings = [(14, 56, 16), (10, 44, 14), (7, 30, 11)]
    for ri, (n, L, W) in enumerate(rings):
        for k in range(n):
            a = -math.pi + (k + 0.5) / n * math.pi + rnd.uniform(-0.08, 0.08)
            Ps.append(fat_leaf(d, rnd, (128, 214 - ri * 8), a, L * rnd.uniform(0.85, 1.1), W * 0.75))
    lay = new(256); ld = ImageDraw.Draw(lay)
    for P in Ps: beads(ld, rnd, P, 5)
    im.alpha_composite(lay)
    glow(im, [(128, 190)], (220, 240, 255, 60), 30, 6)
    d = ImageDraw.Draw(im)
    for k in range(rnd.randint(1, 3)):   # little white star flowers in the middle
        x, y = 128 + rnd.uniform(-14, 14), 196 + rnd.uniform(-8, 6)
        for j in range(10):
            a = j / 10.0 * math.pi * 2
            d.line(sc([(x, y), (x + math.cos(a) * 6, y + math.sin(a) * 4)]), fill=(255, 255, 255, 255), width=lw(1.2))
        d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(250, 220, 120, 255))
    bubbles(d, rnd, 2, (60, 40, 196, 140))
    return im


def iceplant_harvest():
    rnd = random.Random(5693)
    im = new(128)
    shadow(im, (14, 92, 116, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    lay = new(128); ld = ImageDraw.Draw(lay)
    for k in range(9):
        P = leaf(d, (24 + k * 9, 102 - (k % 3) * 5), -0.5 - rnd.uniform(0, 0.4), rnd.uniform(30, 42), 7, IP, IPD)
        beads(ld, rnd, P, 10)
    im.alpha_composite(lay)
    return im


# ---------------- cinderbloom
CH, CHL = (36, 30, 30, 255), (84, 70, 66, 255)
EMB, EMBL, EMBD = (255, 140, 40, 255), (255, 226, 120, 255), (200, 60, 20, 255)
BASALT = (58, 52, 56, 255)


def ember(d, x, y, r, rnd):
    for j in range(6):
        a = -math.pi / 2 + (j - 2.5) * 0.42
        d.polygon(sc([(x, y), (x + math.cos(a - 0.2) * r, y + math.sin(a - 0.2) * r), (x + math.cos(a) * r * 1.25, y + math.sin(a) * r * 1.25), (x + math.cos(a + 0.2) * r, y + math.sin(a + 0.2) * r)]), fill=EMB if j % 2 else EMBD, outline=OL)
    d.ellipse(sc([(x - r * 0.35, y - r * 0.35), (x + r * 0.35, y + r * 0.35)]), fill=EMBL)


def cinderbloom(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (50, 212, 206, 244))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(52, 234), (78, 216), (182, 214), (206, 232), (176, 246), (80, 246)]), fill=BASALT, outline=OL)
    for k in range(4):   # glowing cracks in the basalt
        x = rnd.uniform(72, 184)
        d.line(sc([(x, 236), (x + 6, 230), (x + 2, 224)]), fill=EMBD, width=lw(1.0))
    tips = []
    n = rnd.randint(4, 6)
    for k in range(n):
        f = (k - (n - 1) / 2.0) / max(1, (n - 1) / 2.0)
        bx = 128 + f * 26
        h = rnd.uniform(80, 160) * (1 - abs(f) * 0.3)
        tx = bx + f * 36 + rnd.uniform(-6, 6)
        pts = [(bx + (tx - bx) * t + math.sin(t * 9 + k) * 3, 228 - h * t) for t in [i / 12.0 for i in range(13)]]   # crooked, like a burnt twig
        d.line(sc(pts), fill=OL, width=lw(4.4)); d.line(sc(pts), fill=CH, width=lw(2.8)); d.line(sc(pts), fill=CHL, width=lw(0.6))
        for j in (4, 7, 9):
            s = 1 if (j + k) % 2 else -1
            p = pts[j]
            d.line(sc([p, (p[0] + s * 12, p[1] - 10)]), fill=OL, width=lw(2.6)); d.line(sc([p, (p[0] + s * 12, p[1] - 10)]), fill=CH, width=lw(1.4))
            tips.append((p[0] + s * 12, p[1] - 10, 4.5))
        tips.append((pts[-1][0], pts[-1][1], rnd.uniform(8, 11)))
    glow(im, [(x, y) for (x, y, r) in tips], (255, 120, 30, 110), 10, 5)
    d = ImageDraw.Draw(im)
    for (x, y, r) in tips: ember(d, x, y, r, rnd)
    for k in range(rnd.randint(4, 7)):   # sparks rising
        x, y = rnd.uniform(70, 186), rnd.uniform(30, 110)
        d.ellipse(sc([(x - 1.2, y - 1.2), (x + 1.2, y + 1.2)]), fill=EMBL)
    return im


def cinderbloom_harvest():
    rnd = random.Random(5694)
    im = new(128)
    shadow(im, (14, 92, 116, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    pods = [(36, 96), (52, 100), (68, 96), (84, 100), (98, 94), (46, 84), (62, 84), (78, 86), (92, 82)]
    glow(im, pods, (255, 120, 30, 90), 10, 4, 128)
    d = ImageDraw.Draw(im)
    for (x, y) in pods:   # charred black pods split open on the glowing seed inside
        d.ellipse(sc([(x - 9, y - 6), (x + 9, y + 6)]), fill=CH, outline=OL)
        d.polygon(sc([(x - 5, y), (x, y - 3.4), (x + 5, y), (x, y + 3.4)]), fill=EMB, outline=EMBD)
        d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=EMBL)
    return im


for i, L in enumerate('ABC'):
    save_plant(saucerstalk(5695 + i), 'SaucerPolyp', L)
    save_plant(prismwort(5698 + i), 'Prismwort', L)
    save_plant(iceplant(5701 + i), 'GrottoIcePlant', L)
    save_plant(cinderbloom(5704 + i), 'Cinderbloom', L)
save_harvest(saucerstalk_harvest(), 'SaucerPolyp')
save_harvest(prismwort_harvest(), 'Prismwort')
save_harvest(iceplant_harvest(), 'GrottoIcePlant')
save_harvest(cinderbloom_harvest(), 'Cinderbloom')
print('ok')
