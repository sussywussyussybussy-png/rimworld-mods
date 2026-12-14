# Plants round 591 (14 Dec): four more drowned places that grew nothing get a plant of their own: candyfloss weed (the
# drowned fairground: Asparagopsis, soft pink feathery tufts on bare stems like candyfloss on sticks, among dropped
# paper cones), sea lace (the drowned department store: Hydroclathrus, a crumpled golden-brown net full of round holes,
# draped like lace off the haberdashery counter's edge), orrery weed (the drowned planetarium: Codium bursa, dark green
# velvet balls of every size from a pea to a fist, set about the floor like the planets of an orrery, one with a ring of
# tiny shells round it) and ballgown weed (the drowned ballroom: Padina, the peacock's tail, cream-and-tan fans banded
# in curves and rolled at the edge, standing in frills like the skirts of gowns turning, on the parquet); three growing
# looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants591.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
src = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')).read()
exec(src[src.index("import sys"):src.index("# ---------------- sucker kelp")])
from PIL import Image, ImageDraw, ImageFilter


def lw(w): return max(1, int(w * S))


def stalk(d, pts, col, w=2.6):
    d.line(sc(pts), fill=OL, width=lw(w + 1.6)); d.line(sc(pts), fill=col, width=lw(w))


def base(d, col, grout=None):
    d.ellipse(sc([(58, 222), (198, 246)]), fill=col, outline=OL)
    if grout:
        for x in range(70, 190, 14): d.line(sc([(x, 224), (x - 2, 244)]), fill=grout, width=lw(0.8))


# ---------------- candyfloss weed
CF, CFD, CFL = (246, 150, 190, 255), (200, 90, 140, 255), (255, 214, 232, 255)


def floss(im, x, y, r, rnd, n=70):
    # a soft feathery pink tuft: many short curled filaments, outlined as a whole, lit on top
    l = Image.new('RGBA', im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(l)
    for _ in range(9):   # the soft body of the tuft
        a = rnd.uniform(0, 2 * math.pi); rr = r * 0.55 * math.sqrt(rnd.random()); q = r * rnd.uniform(0.4, 0.6)
        cx_, cy_ = x + math.cos(a) * rr, y + math.sin(a) * rr * 0.85
        d.ellipse(sc([(cx_ - q, cy_ - q * 0.85), (cx_ + q, cy_ + q * 0.85)]), fill=CF)
    for _ in range(n):
        a = rnd.uniform(0, 2 * math.pi); rr = r * (0.75 + 0.3 * rnd.random())
        px, py = x + math.cos(a) * rr, y + math.sin(a) * rr * 0.85
        b = rnd.uniform(0, 2 * math.pi); L = rnd.uniform(3, 7)
        d.line(sc([(x + math.cos(a) * rr * 0.7, y + math.sin(a) * rr * 0.6), (px, py), (px + math.cos(b) * L * 0.5, py + math.sin(b) * L * 0.5)]), fill=CF, width=lw(1.6), joint='curve')
    l = l.filter(ImageFilter.GaussianBlur(0.5 * S))
    a_ = l.split()[3].point(lambda v: 255 if v > 60 else 0).filter(ImageFilter.MaxFilter(5))
    o = Image.new('RGBA', im.size, OL[:3] + (0,)); o.putalpha(a_)
    im.alpha_composite(o); im.alpha_composite(l)
    d = ImageDraw.Draw(im)
    for _ in range(n // 3):
        a = rnd.uniform(math.pi * 1.1, math.pi * 1.9); rr = r * rnd.uniform(0.3, 0.9)
        px, py = x + math.cos(a) * rr, y + math.sin(a) * rr * 0.85
        d.line(sc([(px, py), (px + rnd.uniform(-3, 3), py - rnd.uniform(1, 3))]), fill=CFL, width=lw(1.0))
    for _ in range(n // 4):
        a = rnd.uniform(0.2, math.pi - 0.2); rr = r * rnd.uniform(0.4, 0.95)
        px, py = x + math.cos(a) * rr, y + math.sin(a) * rr * 0.85
        d.line(sc([(px, py), (px + rnd.uniform(-3, 3), py + rnd.uniform(1, 3))]), fill=CFD, width=lw(1.0))


def candyfloss(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (120, 120, 110, 255))   # the fairground's trodden ground
    for _ in range(3):   # dropped paper cones, striped
        x, y = rnd.uniform(78, 170), rnd.uniform(228, 238); a = rnd.uniform(-0.5, 0.5)
        c, s_ = math.cos(a), math.sin(a)
        pts = [(x + dx * c - dy * s_, y + dx * s_ + dy * c) for dx, dy in ((-10, -4), (10, 0), (-10, 4))]
        d.polygon(sc(pts), fill=(250, 246, 236, 255), outline=OL)
        d.line(sc([((pts[0][0] + pts[1][0]) / 2, (pts[0][1] + pts[1][1]) / 2), ((pts[2][0] + pts[1][0]) / 2, (pts[2][1] + pts[1][1]) / 2)]), fill=(220, 60, 70, 255), width=lw(1.2))
    tufts = []
    for k in range(rnd.randint(5, 7)):
        x = rnd.uniform(84, 172); top = rnd.uniform(96, 176); lean = rnd.uniform(-14, 14)
        tufts.append((top, x, lean))
    for top, x, lean in sorted(tufts):
        stalk(d, [(x, 234), (x + lean * 0.5, (234 + top) / 2 + 10), (x + lean, top + 8)], (170, 80, 110, 255), 1.6)
    for top, x, lean in sorted(tufts, reverse=True):
        floss(im, x + lean, top, rnd.uniform(16, 24), rnd)
    return im


def candyfloss_harvest():
    rnd = random.Random(5911)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    for x, y in ((48, 64), (78, 60), (62, 82), (88, 84)):
        floss(im, x, y, 15, rnd, 50)
    return im


# ---------------- sea lace
LC, LCD, LCL = (196, 156, 70, 255), (130, 96, 40, 255), (236, 206, 130, 255)


def lace(im, box, rnd, holes=26):
    # a crumpled net: a blob of golden-brown with round holes punched through it, each hole rimmed
    x0, y0, x1, y1 = box
    l = Image.new('RGBA', im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(l)
    pts = []
    for k in range(24):
        t = k / 24 * 2 * math.pi
        rx, ry = (x1 - x0) / 2, (y1 - y0) / 2
        f = rnd.uniform(0.82, 1.05)
        pts.append(((x0 + x1) / 2 + math.cos(t) * rx * f, (y0 + y1) / 2 + math.sin(t) * ry * f))
    d.polygon(sc(pts), fill=LC)
    for _ in range(18):   # the crumples, darker and lighter
        x, y = rnd.uniform(x0, x1), rnd.uniform(y0, y1); r = rnd.uniform(4, 9)
        d.ellipse(sc([(x - r, y - r * 0.6), (x + r, y + r * 0.6)]), fill=rnd.choice([LCD[:3] + (60,), LCL[:3] + (90,)]))
    hl = []
    for _ in range(holes):
        x, y = rnd.uniform(x0 + 6, x1 - 6), rnd.uniform(y0 + 5, y1 - 5); r = rnd.uniform(2.4, 5)
        hl.append((x, y, r))
    for x, y, r in hl:
        d.ellipse(sc([(x - r - 1.2, y - r - 1.2), (x + r + 1.2, y + r + 1.2)]), fill=LCD)
    from PIL import ImageChops
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(sc(pts), fill=255)
    a = ImageChops.darker(l.split()[3], m)
    for x, y, r in hl:
        ImageDraw.Draw(a).ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=0)
    l.putalpha(a)
    from PIL import ImageChops
    o = Image.new('RGBA', im.size, OL[:3] + (0,)); o.putalpha(ImageChops.subtract(a.filter(ImageFilter.MaxFilter(5)), a))
    im.alpha_composite(o); im.alpha_composite(l)


def sealace(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (150, 40, 50, 255))   # the store's red carpet
    for x in range(66, 194, 10): d.line(sc([(x, 228), (x + 4, 242)]), fill=(120, 26, 36, 255), width=lw(0.8))
    # the corner of the haberdashery counter, polished wood, a brass measuring rule along its edge
    d.rectangle(sc([(56, 150), (130, 226)]), fill=(120, 70, 40, 255), outline=OL, width=lw(1.2))
    d.rectangle(sc([(56, 150), (130, 158)]), fill=(214, 176, 90, 255), outline=OL)
    for x in range(60, 130, 4): d.line(sc([(x, 151), (x, 154 + (2 if x % 12 == 0 else 0))]), fill=OL, width=lw(0.6))
    # the lace draped off the counter's edge, and heaped beside it on the carpet
    lace(im, (60, 138, 132, 196), rnd, 18)
    lace(im, (100, 178, 186, 236), rnd, 30)
    lace(im, (150, 128, 200, 196), rnd, 18)
    return im


def sealace_harvest():
    rnd = random.Random(5912)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    lace(im, (22, 48, 106, 102), rnd, 28)
    return im


# ---------------- orrery weed
OR, ORD, ORL = (46, 100, 56, 255), (22, 56, 30, 255), (120, 170, 110, 255)


def globe(d, im, x, y, r, rnd):
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=OR, outline=OL, width=lw(1.0))
    g = Image.new('RGBA', im.size, (0, 0, 0, 0)); gd = ImageDraw.Draw(g)
    gd.ellipse(sc([(x - r * 0.7, y - r * 0.8), (x + r * 0.1, y - r * 0.05)]), fill=ORL[:3] + (150,))
    gd.ellipse(sc([(x - r * 0.2, y + r * 0.1), (x + r * 0.9, y + r * 0.95)]), fill=ORD[:3] + (170,))
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(r * 0.25 * S)))
    d = ImageDraw.Draw(im)
    for _ in range(int(r * r * 0.5)):   # the velvet nap
        a = rnd.uniform(0, 2 * math.pi); rr = r * math.sqrt(rnd.random()) * 0.92
        px, py = x + math.cos(a) * rr, y + math.sin(a) * rr
        d.point(sc([(px, py)]), fill=rnd.choice([ORL, ORD]))
    d.ellipse(sc([(x - r * 0.5, y - r * 0.6), (x - r * 0.25, y - r * 0.35)]), fill=(220, 250, 220, 200))   # a star from the projector, caught on it
    return d


def orrery(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (36, 36, 52, 255))   # the dark floor of the dome
    for _ in range(14): x, y = rnd.uniform(70, 186), rnd.uniform(226, 242); d.ellipse(sc([(x - 0.8, y - 0.8), (x + 0.8, y + 0.8)]), fill=(240, 240, 200, 255))
    d.arc(sc([(70, 214), (186, 250)]), 190, 350, fill=(170, 150, 90, 255), width=lw(1.0))   # a brass orbit line set in the floor
    sizes = sorted([rnd.uniform(5, 9) for _ in range(5)] + [rnd.uniform(14, 22), rnd.uniform(24, 30)], reverse=True)
    placed = []
    for r in sizes:
        for _ in range(60):
            x = rnd.uniform(78 + r, 180 - r); y = 232 - r * 0.9 - rnd.uniform(0, 8)
            if all(math.hypot(x - px, y - py) > r + pr - 2 for px, py, pr in placed): break
        placed.append((x, y, r))
    for x, y, r in sorted(placed, key=lambda q: q[1] + q[2]):
        d = globe(d, im, x, y, r, rnd)
        if 14 < r < 23:   # one with a ring of tiny shells round it, like Saturn
            d.arc(sc([(x - r * 1.7, y - r * 0.4), (x + r * 1.7, y + r * 0.4)]), 160, 380, fill=(236, 222, 190, 255), width=lw(1.6))
            for k in range(14):
                a = math.radians(-20 + k * 15)
                d.ellipse(sc([(x + math.cos(a) * r * 1.7 - 1.3, y + math.sin(a) * r * 0.4 - 1.3), (x + math.cos(a) * r * 1.7 + 1.3, y + math.sin(a) * r * 0.4 + 1.3)]), fill=(250, 240, 220, 255), outline=OL)
    return im


def orrery_harvest():
    rnd = random.Random(5913)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for x, y, r in ((50, 66, 14), (80, 70, 11), (64, 90, 9), (88, 92, 7)):
        d = globe(d, im, x, y, r, rnd)
    # one cut open: dense pale green threads inside
    d.ellipse(sc([(30, 82), (50, 100)]), fill=(150, 200, 130, 255), outline=OL)
    d.ellipse(sc([(33, 85), (47, 97)]), fill=(196, 232, 170, 255))
    return im


# ---------------- ballgown weed
BG, BGD, BGL = (226, 200, 150, 255), (150, 110, 60, 255), (250, 240, 210, 255)


def gownfan(d, x, y, ang, r, rnd):
    # a peacock's tail fan: a frilled half-disc, banded in curves of tan and cream, rolled at the rim
    a0, a1 = ang - 70, ang + 70
    pts = [(x, y)]
    for k in range(29):
        a = math.radians(a0 + (a1 - a0) * k / 28)
        rr = r * (1 + 0.06 * math.sin(k * 1.7))
        pts.append((x + math.cos(a) * rr, y + math.sin(a) * rr))
    d.polygon(sc(pts), fill=BG, outline=OL)
    for j in range(1, 5):   # the bands
        rr = r * j / 5
        d.arc(sc([(x - rr, y - rr), (x + rr, y + rr)]), a0 + 4, a1 - 4, fill=BGD if j % 2 else (200, 160, 100, 255), width=lw(1.4))
    d.line(sc(pts[1:]), fill=BGL, width=lw(2.4))   # the rolled rim
    d.line(sc(pts[1:]), fill=OL, width=lw(0.6))
    for k in range(7):   # fine hairs along the bands
        a = math.radians(a0 + 10 + k * (a1 - a0 - 20) / 6)
        d.line(sc([(x + math.cos(a) * r * 0.2, y + math.sin(a) * r * 0.2), (x + math.cos(a) * r * 0.9, y + math.sin(a) * r * 0.9)]), fill=(240, 226, 190, 160), width=lw(0.5))


def ballgown(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (170, 120, 70, 255))   # the parquet
    for k in range(9):
        x = 66 + k * 14
        d.line(sc([(x, 224), (x + 7, 234), (x, 244)]), fill=(130, 86, 46, 255), width=lw(0.8))
    stems = []
    for k in range(rnd.randint(4, 6)):
        x = rnd.uniform(88, 170); top = rnd.uniform(118, 180)
        stems.append((top, x))
    for top, x in sorted(stems):
        stalk(d, [(x, 234), (x + rnd.uniform(-3, 3), top)], (130, 96, 60, 255), 1.6)
        for j in range(rnd.randint(2, 3)):   # frills, one over another, like skirts turning
            gownfan(d, x + rnd.uniform(-4, 4), top + j * 16, -90 + rnd.uniform(-35, 35), rnd.uniform(24, 32) - j * 3, rnd)
    return im


def ballgown_harvest():
    rnd = random.Random(5914)
    im = new(128); shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k, (x, y, a) in enumerate(((48, 92, -110), (66, 96, -80), (84, 92, -50), (60, 104, -95))):
        gownfan(d, x, y, a, 26 - k * 2, rnd)
    return im


for i, L in enumerate('ABC'):
    save_plant(candyfloss(6110 + i), 'CandyflossWeed', L)
    save_plant(sealace(6120 + i), 'SeaLace', L)
    save_plant(orrery(6130 + i), 'OrreryWeed', L)
    save_plant(ballgown(6140 + i), 'BallgownWeed', L)
save_harvest(candyfloss_harvest(), 'CandyflossWeed')
save_harvest(sealace_harvest(), 'SeaLace')
save_harvest(orrery_harvest(), 'OrreryWeed')
save_harvest(ballgown_harvest(), 'BallgownWeed')
