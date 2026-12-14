# Plants round 602 (14 Dec): a second plant of their own for four more natural layers (GenStep_CesspitLayer.plant2):
#   feather boa kelp (the kelp cathedral: long golden-brown stipes, each lined both sides with small paired blades like the
#     plumes of a boa, little bladder floats among them),
#   frostbeard (the ice grotto: clumps of fine golden-brown strands, the ice algae that grow on the underside of the sea
#     ice, here standing up off a frosted mound like a beard, every tip beaded with white rime),
#   saltbead (the brinicle flats: low rosettes of glassy, sea-green succulent leaves, each tip beaded with a white cube of
#     salt it has wept out of itself),
#   hydroid plume (the jellyfish bloom: feathery plumes of hydroid, pale lilac and white, a stem with fine branches
#     both sides like a quill, tiny polyps along them; the jellies' nursery, they bud medusae);
# three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants602.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_plants600.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')", repr(os.path.join(here, 'art_plants552.py')))
exec(src[src.index("import sys"):src.index("# ---------------- coinweed")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


# ---------------- feather boa kelp
FB, FBD, FBL = (176, 132, 54, 255), (110, 76, 28, 255), (226, 190, 110, 255)


def blade(d, x, y, ang, L, w):
    ca, sa = math.cos(ang), math.sin(ang)
    nx, ny = -sa, ca
    pts = [(x, y), (x + ca * L * 0.5 + nx * w, y + sa * L * 0.5 + ny * w), (x + ca * L, y + sa * L), (x + ca * L * 0.5 - nx * w, y + sa * L * 0.5 - ny * w)]
    d.polygon(sc(pts), fill=FB, outline=OL)
    d.line(sc([(x, y), (x + ca * L * 0.85, y + sa * L * 0.85)]), fill=FBL, width=lw(0.6))


def boa_stipe(d, x0, h, sway, rnd):
    pts = spl([(x0, 234), (x0 + sway * 0.3, 234 - h * 0.35), (x0 + sway * 0.8, 234 - h * 0.7), (x0 + sway, 234 - h)], 10)
    stalk(d, pts, FBD, 2.2)
    for k in range(4, len(pts) - 1, 2):
        (x, y), (x2, y2) = pts[k], pts[k + 1]
        a = math.atan2(y2 - y, x2 - x)
        for s in (-1, 1):
            blade(d, x, y, a + s * 1.15 + rnd.uniform(-0.15, 0.15), rnd.uniform(9, 13), 3.2)
        if k % 8 == 0:
            d.ellipse(sc([(x - 3, y - 3), (x + 3, y + 3)]), fill=FBL, outline=OL)   # a little float
    tx, ty = pts[-1]
    blade(d, tx, ty, math.atan2(ty - pts[-3][1], tx - pts[-3][0]), 14, 3.6)


def featherboa(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (90, 78, 60, 255))
    for k in range(rnd.randint(2, 3)):
        boa_stipe(d, 104 + k * 24 + rnd.uniform(-6, 6), rnd.uniform(150, 200), rnd.uniform(-40, 40), rnd)
    return im


def featherboa_harvest():
    rnd = random.Random(6021)
    big = new(256); shadow(big, (32, 190, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    for k in range(4):
        y0 = 140 + k * 14
        pts = spl([(46, y0), (110, y0 - 8), (170, y0 + 6), (214, y0 - 4)], 8)
        stalk(d, pts, FBD, 2.0)
        for j in range(2, len(pts) - 1, 2):
            (x, y), (x2, y2) = pts[j], pts[j + 1]
            a = math.atan2(y2 - y, x2 - x)
            for s in (-1, 1): blade(d, x, y, a + s * 1.2, 10, 3)
    d.rectangle(sc([(120, 126), (132, 196)]), fill=(150, 110, 70, 255), outline=OL)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- frostbeard
FR, FRD, RIME = (190, 150, 74, 255), (120, 88, 40, 255), (246, 250, 255, 255)


def frostbeard(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    # a frosted mound
    d.ellipse(sc([(58, 210), (198, 246)]), fill=(196, 222, 240, 255), outline=OL)
    d.ellipse(sc([(80, 214), (150, 226)]), fill=(240, 248, 255, 255))
    for k in range(rnd.randint(4, 6)):
        x0 = 80 + k * 20 + rnd.uniform(-6, 6)
        for j in range(10):
            h = rnd.uniform(60, 130)
            sway = rnd.uniform(-22, 22)
            droop = rnd.uniform(6, 22)
            pts = spl([(x0 + rnd.uniform(-5, 5), 228), (x0 + sway * 0.4, 228 - h * 0.5), (x0 + sway, 228 - h), (x0 + sway * 1.3, 228 - h + droop)], 6)
            d.line(sc(pts), fill=FRD, width=lw(2.4))
            d.line(sc(pts), fill=FR, width=lw(1.3))
            for t in (len(pts) // 2, len(pts) - 4, len(pts) - 1):   # rime beads along it, one at the tip
                x, y = pts[t]
                r = 1.6 if t == len(pts) - 1 else 1.1
                d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=RIME, outline=(150, 180, 210, 255))
    return im


def frostbeard_harvest():
    rnd = random.Random(6022)
    big = new(256); shadow(big, (32, 190, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    for k in range(50):
        y0 = 160 + rnd.uniform(-26, 26)
        pts = spl([(60, y0), (110, y0 + rnd.uniform(-16, 16)), (160, y0 + rnd.uniform(-16, 16)), (200, y0 + rnd.uniform(-12, 12))], 6)
        d.line(sc(pts), fill=FRD, width=lw(2.0)); d.line(sc(pts), fill=FR, width=lw(1.0))
        if rnd.random() < 0.6:
            x, y = pts[-1]
            d.ellipse(sc([(x - 1.4, y - 1.4), (x + 1.4, y + 1.4)]), fill=RIME)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- saltbead
SG, SGD, SGL = (130, 200, 180, 230), (60, 130, 120, 255), (210, 246, 236, 255)
SALT = (252, 252, 248, 255)


def succ_leaf(d, x, y, ang, L, w):
    ca, sa = math.cos(ang), math.sin(ang)
    nx, ny = -sa, ca
    pts = [(x + nx * w * 0.5, y + ny * w * 0.5), (x + ca * L * 0.6 + nx * w, y + sa * L * 0.6 + ny * w), (x + ca * L, y + sa * L),
           (x + ca * L * 0.6 - nx * w, y + sa * L * 0.6 - ny * w), (x - nx * w * 0.5, y - ny * w * 0.5)]
    d.polygon(sc(pts), fill=SG, outline=SGD)
    d.line(sc([(x + ca * L * 0.2 + nx * w * 0.3, y + sa * L * 0.2 + ny * w * 0.3), (x + ca * L * 0.8, y + sa * L * 0.8)]), fill=SGL, width=lw(1.0))
    tx, ty = x + ca * L, y + sa * L
    s = w * 0.45
    d.polygon(sc([(tx - s, ty - s * 0.6), (tx, ty - s * 1.2), (tx + s, ty - s * 0.6), (tx + s, ty + s * 0.5), (tx, ty + s), (tx - s, ty + s * 0.5)]), fill=SALT, outline=(150, 160, 170, 255))


def rosette(d, x, y, r, rnd):
    for ring, (n, f) in enumerate(((9, 1.0), (7, 0.7), (5, 0.42))):
        for k in range(n):
            a = -math.pi / 2 + (k / float(n) - 0.5) * math.pi * 1.25 + ring * 0.2 + rnd.uniform(-0.08, 0.08)
            succ_leaf(d, x, y, a, r * f, r * 0.24 * (1.1 - ring * 0.15))


def saltbead(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (226, 224, 216, 255), rnd, (250, 250, 246, 255))
    spots = [(128, 226, 46)] + [(86 + rnd.uniform(-4, 4), 230, 30), (170 + rnd.uniform(-4, 4), 230, 32)][:rnd.randint(1, 2)]
    for x, y, r in sorted(spots, key=lambda s: s[2]):
        rosette(d, x, y, r, rnd)
    return im


def saltbead_harvest():
    rnd = random.Random(6023)
    big = new(256); shadow(big, (32, 190, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    for x, y in ((90, 190), (150, 196), (120, 160), (176, 160)):
        rosette(d, x, y, 30, rnd)
    for _ in range(14):
        x, y = rnd.uniform(60, 200), rnd.uniform(196, 220)
        d.rectangle(sc([(x - 2.6, y - 2.6), (x + 2.6, y + 2.6)]), fill=SALT, outline=(150, 160, 170, 255))
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- hydroid plume
HP, HPD, HPL = (206, 186, 226, 255), (120, 96, 150, 255), (250, 246, 255, 255)


def plume(d, x0, h, sway, rnd):
    pts = spl([(x0, 234), (x0 + sway * 0.3, 234 - h * 0.4), (x0 + sway * 0.8, 234 - h * 0.75), (x0 + sway, 234 - h)], 10)
    stalk(d, pts, HPD, 1.8)
    n = len(pts)
    for k in range(3, n - 1):
        (x, y), (x2, y2) = pts[k], pts[k + 1]
        a = math.atan2(y2 - y, x2 - x)
        L = 18 * math.sin(math.pi * (k - 2) / (n - 2)) + 4
        for s in (-1, 1):
            bx, by = x + math.cos(a + s * 1.0) * L, y + math.sin(a + s * 1.0) * L
            d.line(sc([(x, y), (bx, by)]), fill=HPD, width=lw(1.6))
            d.line(sc([(x, y), (bx, by)]), fill=HP, width=lw(0.8))
            for t in (0.5, 1.0):   # the polyps along the branch, white
                px, py = x + (bx - x) * t, y + (by - y) * t
                d.ellipse(sc([(px - 1.1, py - 1.1), (px + 1.1, py + 1.1)]), fill=HPL)


def hydroidplume(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (176, 170, 190, 255))
    for k in range(rnd.randint(3, 4)):
        plume(d, 90 + k * 24 + rnd.uniform(-6, 6), rnd.uniform(110, 190), rnd.uniform(-26, 26), rnd)
    # a baby jelly budding off the tallest, drifting up
    x, y = 150 + rnd.uniform(-20, 20), 40 + rnd.uniform(0, 20)
    d.chord(sc([(x - 6, y - 5), (x + 6, y + 5)]), 180, 360, fill=(236, 226, 250, 230), outline=HPD)
    for j in range(4): d.line(sc([(x - 4 + j * 2.6, y), (x - 4 + j * 2.6, y + 6)]), fill=HPD, width=lw(0.5))
    return im


def hydroidplume_harvest():
    rnd = random.Random(6024)
    big = new(256); shadow(big, (32, 190, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    for k in range(4):
        x0 = 90 + k * 22
        pts = spl([(x0, 222), (x0 + 10, 180), (x0 + 30, 140), (x0 + 50, 110)], 8)
        stalk(d, pts, HPD, 1.6)
        for j in range(2, len(pts) - 1):
            (x, y), (x2, y2) = pts[j], pts[j + 1]
            a = math.atan2(y2 - y, x2 - x)
            for s in (-1, 1):
                bx, by = x + math.cos(a + s * 1.0) * 12, y + math.sin(a + s * 1.0) * 12
                d.line(sc([(x, y), (bx, by)]), fill=HP, width=lw(0.9))
    d.rectangle(sc([(108, 196), (156, 206)]), fill=(150, 110, 70, 255), outline=OL)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


for i, L in enumerate('ABC'):
    save_plant(featherboa(6210 + i), 'FeatherBoa', L)
    save_plant(frostbeard(6220 + i), 'Frostbeard', L)
    save_plant(saltbead(6230 + i), 'Saltbead', L)
    save_plant(hydroidplume(6240 + i), 'HydroidPlume', L)
save_harvest(featherboa_harvest(), 'FeatherBoa')
save_harvest(frostbeard_harvest(), 'Frostbeard')
save_harvest(saltbead_harvest(), 'Saltbead')
save_harvest(hydroidplume_harvest(), 'HydroidPlume')
