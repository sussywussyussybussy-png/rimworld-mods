# Plants round 584 (14 Dec): four more drowned places that grew nothing get a plant of their own: lamp samphire (the
# drowned lighthouse: rock samphire's fleshy fingers, each tipped with a faint glow like a lamp turned low), sea hops
# (the drowned brewery: a hop bine still climbing its string, its cones swollen into pale green bladders like
# bladderwrack floats), sea comfrey (the drowned cottage hospital: knitbone, its broad leaves gone to soft kelp blades and
# its hanging purple bells to little jelly bells) and fireweed kelp (the drowned railway station: the railway weed, rosebay
# willowherb, its tall magenta spikes gone feathery like anemones, its seed fluff drifting); three growing looks each
# (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants584.py <OpenSeas Textures>/Cesspit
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


def glowdots(im, pts, col, r, blur, n=256):
    g = new(n); gd = ImageDraw.Draw(g)
    for (x, y) in pts: gd.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=col)
    im.alpha_composite(g.filter(ImageFilter.GaussianBlur(blur * S)))


# ---------------- lamp samphire
SAM, SAMD, SAML = (110, 160, 96, 255), (60, 100, 56, 255), (170, 210, 140, 255)
LAMPC = (255, 236, 150, 255)
ROCK, ROCKD = (120, 116, 112, 255), (78, 74, 72, 255)


def finger(d, x, y, ang, L, w):
    ex, ey = x + math.cos(ang) * L, y + math.sin(ang) * L
    stalk(d, [(x, y), ((x + ex) / 2 + math.cos(ang + 1.5) * 2, (y + ey) / 2 + math.sin(ang + 1.5) * 2), (ex, ey)], SAM, w)
    return ex, ey


def samphire(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (46, 214, 210, 244))
    d = ImageDraw.Draw(im)
    d.polygon(sc([(60, 236), (84, 206), (122, 200), (150, 210), (178, 204), (200, 236)]), fill=ROCK, outline=OL)   # the rock it grows on
    for k in range(5): d.line(sc([(80 + k * 24, 214 + (k % 2) * 6), (90 + k * 24, 230)]), fill=ROCKD, width=lw(1))
    tips = []
    d = ImageDraw.Draw(im)
    for c in range(rnd.randint(4, 6)):   # clumps of branching fleshy fingers
        bx = rnd.uniform(86, 172); by = 210
        for k in range(rnd.randint(4, 6)):
            a = math.radians(rnd.uniform(-150, -30)); L = rnd.uniform(40, 90)
            mx, my = finger(d, bx, by, a, L * 0.55, 3.6)
            for j in range(rnd.randint(2, 3)):
                b = a + rnd.uniform(-0.6, 0.6)
                ex, ey = finger(d, mx, my, b, L * rnd.uniform(0.3, 0.5), 2.8)
                tips.append((ex, ey))
    glowdots(im, tips, (255, 230, 140, 170), 6, 3)
    d = ImageDraw.Draw(im)
    for (x, y) in tips:
        d.ellipse(sc([(x - 2.6, y - 2.6), (x + 2.6, y + 2.6)]), fill=LAMPC, outline=SAMD)
    return im


def samphire_harvest():
    rnd = random.Random(5841)
    im = new(128)
    shadow(im, (16, 90, 114, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(9):   # a bundle of the fingers tied with string
        a = math.radians(-90 + (k - 4) * 9)
        x, y = 64, 100
        ex, ey = x + math.cos(a) * 66, y + math.sin(a) * 66
        stalk(d, [(x + (k - 4) * 1.5, y), (ex, ey)], SAM if k % 2 else SAML, 3)
        d.ellipse(sc([(ex - 2.4, ey - 2.4), (ex + 2.4, ey + 2.4)]), fill=LAMPC, outline=SAMD)
    d.rectangle(sc([(54, 82), (74, 88)]), fill=(200, 180, 130, 255), outline=OL)
    return im


# ---------------- sea hops
BINE, BINED = (96, 130, 60, 255), (56, 84, 36, 255)
CONE, CONED, CONEL = (186, 214, 120, 230), (110, 140, 66, 255), (230, 246, 190, 255)
STRING = (200, 184, 150, 255)


def cone(d, x, y, r):
    for k in range(4):   # overlapping bracts, a bladder at heart
        yy = y - r + k * r * 0.55
        rr = r * (0.7 + 0.3 * math.sin(math.pi * (k + 0.5) / 4))
        d.ellipse(sc([(x - rr, yy - rr * 0.7), (x + rr, yy + rr * 0.7)]), fill=CONE, outline=CONED)
    d.ellipse(sc([(x - r * 0.4, y - r * 0.6), (x - r * 0.05, y - r * 0.1)]), fill=CONEL)


def seahops(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (46, 214, 210, 244))
    d = ImageDraw.Draw(im)
    bed(d, (96, 80, 60, 255), rnd, (60, 50, 40, 255))
    for sx in (100, 156):   # the strings the bine climbs, going up out of sight
        d.line(sc([(sx, 230), (sx + rnd.uniform(-10, 10), 6)]), fill=STRING, width=lw(1.2))
    for sx in (100, 156):
        pts = [(sx, 230)]
        for k in range(1, 12):   # the bine winding up the string
            pts.append((sx + math.sin(k * 1.3 + seed) * 7, 230 - k * 19))
        stalk(d, spline(pts, 6), BINE, 2.6)
        for k in range(2, 11):
            y = 230 - k * 19
            for s in (-1, 1):
                if rnd.random() < 0.7:
                    leaf(d, (sx + s * 3, y), math.radians(180 if s < 0 else 0) + rnd.uniform(-0.4, 0.4), 18, 8, BINE, BINED)
            if rnd.random() < 0.8: cone(d, sx + rnd.choice((-12, 12)), y + 8, rnd.uniform(5, 7))
    return im


def seahops_harvest():
    rnd = random.Random(5842)
    im = new(128)
    shadow(im, (16, 90, 114, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for _ in range(11):
        cone(d, rnd.uniform(28, 100), rnd.uniform(56, 96), rnd.uniform(7, 10))
    return im


# ---------------- sea comfrey
COM, COMD, COML = (70, 120, 84, 255), (40, 76, 52, 255), (120, 170, 120, 255)
BELL, BELLD, BELLL = (160, 100, 200, 220), (96, 54, 130, 255), (220, 190, 245, 255)


def jbell(d, x, y, r, rnd):
    d.chord(sc([(x - r, y - r), (x + r, y + r)]), 180, 360, fill=BELL, outline=BELLD)
    d.line(sc([(x - r, y), (x + r, y)]), fill=BELLD, width=lw(0.8))
    for k in range(4):   # its little trailing threads
        tx = x - r * 0.7 + k * r * 0.47
        d.line(sc([(tx, y), (tx + rnd.uniform(-2, 2), y + r * 1.4)]), fill=BELLL, width=lw(0.6))
    d.arc(sc([(x - r * 0.6, y - r * 0.8), (x + r * 0.2, y - r * 0.1)]), 190, 260, fill=BELLL, width=lw(1))


def comfrey(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (46, 214, 210, 244))
    d = ImageDraw.Draw(im)
    bed(d, (110, 96, 80, 255), rnd, (70, 60, 50, 255))
    for k in range(9):   # broad soft blades, ruffled like kelp
        a = math.radians(-90 + (k - 4) * 17 + rnd.uniform(-6, 6))
        P = leaf(d, (128 + (k - 4) * 4, 226), a, rnd.uniform(70, 110), rnd.uniform(16, 22), COM if k % 2 else COML, COMD)
        for j in range(4, len(P) // 2, 3):
            x, y = P[j]; d.arc(sc([(x - 3, y - 3), (x + 3, y + 3)]), 0, 180, fill=COMD, width=lw(0.7))
    for s in range(rnd.randint(2, 3)):   # the flower stems, curled over, hung with jelly bells
        x0 = rnd.uniform(108, 148)
        top = (x0 + rnd.uniform(-20, 20), rnd.uniform(60, 90))
        pts = spline([(x0, 226), ((x0 + top[0]) / 2, 140), top, (top[0] + 18, top[1] + 8)], 8)
        stalk(d, pts, COMD, 2.2)
        for j in range(5):
            bx, by = pts[-1 - j * 3]
            jbell(d, bx + rnd.uniform(-2, 2), by + 8, rnd.uniform(4.5, 6), rnd)
    return im


def comfrey_harvest():
    rnd = random.Random(5843)
    im = new(128)
    shadow(im, (16, 90, 114, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(5):   # a folded stack of the soft leaves, and a bell or two
        leaf(d, (24 + k * 3, 88 - k * 5), math.radians(-12 + k * 4), 80, 16, COML if k % 2 else COM, COMD)
    jbell(d, 92, 54, 7, rnd); jbell(d, 104, 62, 6, rnd)
    return im


# ---------------- fireweed kelp
FW, FWD = (96, 120, 70, 255), (60, 80, 44, 255)
MAG, MAGD, MAGL = (214, 70, 160, 235), (140, 30, 100, 255), (250, 170, 220, 255)
FLUFF = (248, 246, 240, 200)


def feather(d, x, y, r, rnd):
    for k in range(7):   # an anemone-like feathery flower
        a = math.radians(-90 + (k - 3) * 30 + rnd.uniform(-8, 8))
        ex, ey = x + math.cos(a) * r, y + math.sin(a) * r
        d.line(sc([(x, y), (ex, ey)]), fill=MAGD, width=lw(1.8))
        d.line(sc([(x, y), (ex, ey)]), fill=MAG, width=lw(1.1))
        d.ellipse(sc([(ex - 1.2, ey - 1.2), (ex + 1.2, ey + 1.2)]), fill=MAGL)


def fireweed(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (46, 214, 210, 244))
    d = ImageDraw.Draw(im)
    bed(d, (90, 84, 80, 255), rnd, (56, 52, 50, 255))
    d.rectangle(sc([(62, 228), (194, 233)]), fill=(110, 100, 92, 255), outline=OL)   # an old rail through the bed
    for k in range(rnd.randint(4, 6)):   # tall spikes
        x0 = rnd.uniform(84, 172); top = rnd.uniform(26, 70)
        lean = rnd.uniform(-14, 14)
        pts = spline([(x0, 228), (x0 + lean * 0.4, (228 + top) / 2), (x0 + lean, top)], 10)
        stalk(d, pts, FW, 2.4)
        for j in range(4, len(pts) - 2, 3):   # narrow leaves down the stem
            x, y = pts[j]
            if y > (228 + top) / 2: leaf(d, (x, y), math.radians(rnd.choice((-160, -20)) + rnd.uniform(-10, 10)), 22, 4, FW, FWD)
        for j in range(len(pts) - 1, len(pts) // 2, -3):   # the flowers up the top of the spike
            x, y = pts[j]
            feather(d, x + rnd.uniform(-3, 3), y, rnd.uniform(5, 8), rnd)
    for _ in range(10):   # seed fluff drifting
        x, y = rnd.uniform(70, 190), rnd.uniform(10, 120)
        for k in range(5):
            a = k * math.pi * 2 / 5
            d.line(sc([(x, y), (x + math.cos(a) * 4, y + math.sin(a) * 4)]), fill=FLUFF, width=lw(0.6))
    return im


def fireweed_harvest():
    rnd = random.Random(5844)
    im = new(128)
    shadow(im, (16, 90, 114, 116), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(6):   # young shoots, the way they were eaten, in a bundle
        x = 40 + k * 9
        stalk(d, [(x, 104), (x + 6, 34)], FW if k % 2 else (130, 150, 90, 255), 3.2)
        feather(d, x + 6, 32, 6, rnd)
    d.rectangle(sc([(38, 84), (96, 90)]), fill=(200, 180, 130, 255), outline=OL)
    return im


for i, L in enumerate('ABC'):
    save_plant(samphire(5850 + i), 'LampSamphire', L)
    save_plant(seahops(5860 + i), 'SeaHops', L)
    save_plant(comfrey(5870 + i), 'SeaComfrey', L)
    save_plant(fireweed(5880 + i), 'FireweedKelp', L)
save_harvest(samphire_harvest(), 'LampSamphire')
save_harvest(seahops_harvest(), 'SeaHops')
save_harvest(comfrey_harvest(), 'SeaComfrey')
save_harvest(fireweed_harvest(), 'FireweedKelp')
print('ok')
