# Plants round 604 (14 Dec): a second plant of their own for four more natural layers (GenStep_CesspitLayer.plant2):
#   gutterhorn (the drowned city: Codium, velvet horn, thick dark-green fingers forking in twos, up out of a storm-drain grate),
#   tearfern (the amber layer: stiff bronze fronds off a lump of resin, a bead of clear amber hanging from every leaflet),
#   lumen grass (the aurora: long seagrass blades dark at the root, glowing green to rose along the upper half),
#   sheen moss (the tar seeps: black-green velvet cushions on the tar, each holding up a rainbow blister of oil);
# three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants604.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_plants600.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')", repr(os.path.join(here, 'art_plants552.py')))
exec(src[src.index("import sys"):src.index("# ---------------- coinweed")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


# ---------------- gutterhorn
VH, VHD, VHL = (62, 112, 52, 255), (30, 62, 28, 255), (120, 170, 96, 255)


def horn(d, x, y, ang, L, w, depth, rnd):
    ex, ey = x + math.cos(ang) * L, y + math.sin(ang) * L
    mx, my = (x + ex) / 2 + rnd.uniform(-3, 3), (y + ey) / 2
    pts = spl([(x, y), (mx, my), (ex, ey)], 6)
    d.line(sc(pts), fill=OL, width=lw(w + 1.6), joint='curve')
    d.line(sc(pts), fill=VH, width=lw(w), joint='curve')
    d.line(sc([(px - w * 0.18, py) for px, py in pts[1:]]), fill=VHL, width=lw(w * 0.3))
    if depth > 0:
        for s in (-1, 1):
            horn(d, ex, ey, ang + s * rnd.uniform(0.32, 0.55), L * rnd.uniform(0.72, 0.88), w * 0.84, depth - 1, rnd)
    else:
        r = w * 0.5
        d.ellipse(sc([(ex - r, ey - r), (ex + r, ey + r)]), fill=VH, outline=OL)


def grate(d):
    d.ellipse(sc([(58, 222), (198, 246)]), fill=(96, 98, 100, 255), outline=OL)
    d.rectangle(sc([(92, 226), (164, 242)]), fill=(28, 30, 34, 255), outline=OL)
    for k in range(7):
        x = 98 + k * 10
        d.line(sc([(x, 227), (x, 241)]), fill=(118, 112, 104, 255), width=lw(2.4))


def gutterhorn(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    grate(d)
    for k in range(rnd.randint(3, 4)):
        x = 106 + k * 14 + rnd.uniform(-4, 4)
        horn(d, x, 234, -math.pi / 2 + rnd.uniform(-0.4, 0.4), rnd.uniform(38, 48), 14, 2, rnd)
    return im


def gutterhorn_harvest():
    rnd = random.Random(6041)
    big = new(256); shadow(big, (32, 190, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    for k in range(3):
        horn(d, 56 + k * 6, 200 - k * 16, -0.12 + k * 0.08, 52, 14, 2, rnd)
    d.rectangle(sc([(84, 160), (96, 214)]), fill=(150, 110, 70, 255), outline=OL)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- tearfern
TF, TFD = (140, 96, 44, 255), (82, 52, 22, 255)
AMB, AMBL, AMBD = (238, 166, 40, 220), (255, 236, 170, 255), (170, 96, 20, 255)


def bead(d, x, y, r, gnat=False):
    d.line(sc([(x, y - r * 1.6), (x, y - r * 0.4)]), fill=AMB, width=lw(r * 0.7))
    d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=AMB, outline=AMBD)
    d.ellipse(sc([(x - r * 0.55, y - r * 0.6), (x - r * 0.1, y - r * 0.15)]), fill=AMBL)
    if gnat:
        d.line(sc([(x - r * 0.3, y + r * 0.2), (x + r * 0.35, y + r * 0.1)]), fill=(40, 26, 12, 255), width=lw(0.6))


def frond(d, x0, y0, ang, L, rnd, bead_p=1.0):
    ex, ey = x0 + math.cos(ang) * L, y0 + math.sin(ang) * L
    cx, cy = x0 + math.cos(ang) * L * 0.6, y0 + math.sin(ang) * L * 0.6 - L * 0.25
    pts = spl([(x0, y0), (cx, cy), (ex, ey + L * 0.15)], 10)
    d.line(sc(pts), fill=OL, width=lw(3.2)); d.line(sc(pts), fill=TFD, width=lw(1.8))
    n = len(pts)
    for k in range(2, n - 1, 2):
        (x, y), (x2, y2) = pts[k], pts[k + 1]
        a = math.atan2(y2 - y, x2 - x)
        Lf = 11 * (1 - k / float(n)) + 4
        for s in (-1, 1):
            la = a + s * 0.9
            lx, ly = x + math.cos(la) * Lf, y + math.sin(la) * Lf + 2
            nx, ny = -math.sin(la) * 2.2, math.cos(la) * 2.2
            d.polygon(sc([(x, y), ((x + lx) / 2 + nx, (y + ly) / 2 + ny), (lx, ly), ((x + lx) / 2 - nx, (y + ly) / 2 - ny)]), fill=TF, outline=OL)
            if rnd.random() < 0.55 * bead_p:
                bead(d, lx, ly + 3.2, 2.2, rnd.random() < 0.08)


def resinlump(d, rnd):
    d.ellipse(sc([(58, 222), (198, 246)]), fill=(120, 80, 34, 255), outline=OL)
    d.ellipse(sc([(92, 210), (164, 240)]), fill=(214, 140, 40, 255), outline=OL)
    d.ellipse(sc([(104, 214), (130, 224)]), fill=(250, 210, 120, 255))


def tearfern(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    resinlump(d, rnd)
    angs = [-math.pi / 2 + a for a in (-0.95, -0.5, -0.1, 0.35, 0.8)]
    rnd.shuffle(angs)
    for a in angs[:rnd.randint(4, 5)]:
        side = 1 if math.cos(a) > 0 else -1
        frond(d, 128 + side * 6, 218, a, rnd.uniform(90, 125), rnd)
    return im


def tearfern_harvest():
    rnd = random.Random(6042)
    big = new(256); shadow(big, (32, 190, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    for k in range(4):
        frond(d, 60, 176 + k * 9, -0.12 + k * 0.05, 140, rnd, 0.8)
    d.rectangle(sc([(80, 168), (92, 214)]), fill=(150, 110, 70, 255), outline=OL)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- lumen grass
LG_ROOT, LG_MID = (30, 58, 52, 255), (54, 120, 96, 255)


def lerp(a, b, t): return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(4))


def grassblade(d, gd, x0, y0, h, sway, w, rnd):
    pts = spl([(x0, y0), (x0 + sway * 0.25, y0 - h * 0.4), (x0 + sway * 0.7, y0 - h * 0.75), (x0 + sway, y0 - h)], 8)
    n = len(pts)
    d.line(sc(pts), fill=OL, width=lw(w + 1.6), joint='curve')
    for k in range(n - 1):
        t = k / float(n - 1)
        if t < 0.45: col = lerp(LG_ROOT, LG_MID, t / 0.45)
        else:
            u = (t - 0.45) / 0.55
            col = lerp((110, 240, 170, 255), (255, 130, 190, 255), u)
            gd.line(sc([pts[k], pts[k + 1]]), fill=col[:3] + (150,), width=lw(w * 3.2))
        d.line(sc([pts[k], pts[k + 1]]), fill=col, width=lw(w * (1 - 0.5 * t)))


def lumengrass_draw(seed, harvest=False):
    rnd = random.Random(seed)
    im = new(256)
    if harvest: shadow(im, (32, 190, 228, 236), 256, 90, 2)
    else: shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    glow = new(256); gd = ImageDraw.Draw(glow)
    if not harvest:
        base(d, (40, 52, 64, 255), rnd, (70, 86, 100, 255))
        for k in range(rnd.randint(11, 15)):
            x = rnd.uniform(86, 170)
            grassblade(d, gd, x, 234, rnd.uniform(110, 200), rnd.uniform(-46, 46), rnd.uniform(3.0, 4.2), rnd)
    else:
        for k in range(12):
            y = 150 + k * 5 + rnd.uniform(-2, 2)
            pts_sway = rnd.uniform(-18, 18)
            # lying down: draw as a rotated blade by swapping axes
            x0 = 62
            h = rnd.uniform(110, 150)
            p = spl([(x0, y), (x0 + h * 0.4, y + pts_sway * 0.25), (x0 + h * 0.75, y + pts_sway * 0.7), (x0 + h, y + pts_sway)], 8)
            n = len(p)
            d.line(sc(p), fill=OL, width=lw(5))
            for j in range(n - 1):
                t = j / float(n - 1)
                col = lerp(LG_ROOT, LG_MID, t / 0.45) if t < 0.45 else lerp((110, 240, 170, 255), (255, 130, 190, 255), (t - 0.45) / 0.55)
                if t >= 0.45: gd.line(sc([p[j], p[j + 1]]), fill=col[:3] + (110,), width=lw(9))
                d.line(sc([p[j], p[j + 1]]), fill=col, width=lw(3.4 * (1 - 0.4 * t)))
        d.rectangle(sc([(84, 140), (96, 214)]), fill=(150, 110, 70, 255), outline=OL)
    g = glow.filter(ImageFilter.GaussianBlur(4 * S))
    g.alpha_composite(im)
    return g


# ---------------- sheen moss
SM, SMD, SML = (34, 52, 36, 255), (14, 22, 16, 255), (70, 96, 62, 255)


def cushion(d, x, y, rx, ry, rnd):
    d.ellipse(sc([(x - rx, y - ry), (x + rx, y + ry)]), fill=SM, outline=OL)
    for _ in range(int(rx * ry / 6)):
        a = rnd.uniform(0, math.tau); r = math.sqrt(rnd.random())
        px, py = x + math.cos(a) * rx * r * 0.9, y + math.sin(a) * ry * r * 0.9
        c = SML if py < y else SMD
        d.line(sc([(px, py), (px + rnd.uniform(-1, 1), py - rnd.uniform(1.5, 3))]), fill=c, width=lw(0.8))
    # oil blisters
    for _ in range(max(1, int(rx / 12)) + rnd.randint(0, 1)):
        bx, by = x + rnd.uniform(-rx * 0.6, rx * 0.6), y - ry * rnd.uniform(0.2, 0.8)
        r = rnd.uniform(5.5, 8.0)
        by -= 4
        d.line(sc([(bx, by + r), (bx, by + r + 6)]), fill=SML, width=lw(1.6))
        d.ellipse(sc([(bx - r, by - r), (bx + r, by + r)]), fill=(26, 24, 40, 255), outline=OL)
        rb = ((250, 90, 170, 255), (250, 170, 60, 255), (250, 236, 90, 255), (90, 230, 150, 255), (80, 170, 250, 255), (160, 100, 240, 255))
        for i, col in enumerate(rb):
            f = 0.9 - i * 0.12
            d.ellipse(sc([(bx - r * f + r * 0.1, by - r * f + r * 0.15), (bx + r * f + r * 0.1, by + r * f + r * 0.15)]), outline=col, width=lw(1.1))
        d.ellipse(sc([(bx - r * 0.55, by - r * 0.65), (bx - r * 0.1, by - r * 0.2)]), fill=(250, 250, 255, 255))


def sheenmoss(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(52, 220), (204, 248)]), fill=(18, 16, 16, 255), outline=OL)   # the tar
    d.ellipse(sc([(80, 226), (120, 232)]), fill=(70, 66, 80, 255))
    spots = [(128, 206, 46, 24)] + [(82, 222, 30, 15), (174, 220, 32, 16), (104, 186, 26, 14), (154, 184, 26, 13)][:rnd.randint(2, 4)]
    for x, y, rx, ry in sorted(spots, key=lambda s: s[1]):
        cushion(d, x + rnd.uniform(-4, 4), y, rx, ry, rnd)
    return im


def sheenmoss_harvest():
    rnd = random.Random(6044)
    big = new(256); shadow(big, (32, 190, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    for x, y, rx, ry in ((100, 196, 30, 16), (156, 198, 28, 15), (128, 170, 30, 16)):
        cushion(d, x, y, rx, ry, rnd)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


for i, L in enumerate('ABC'):
    save_plant(gutterhorn(6410 + i), 'Gutterhorn', L)
    save_plant(tearfern(6420 + i), 'Tearfern', L)
    save_plant(lumengrass_draw(6430 + i), 'LumenGrass', L)
    save_plant(sheenmoss(6440 + i), 'Sheenmoss', L)
save_harvest(gutterhorn_harvest(), 'Gutterhorn')
save_harvest(tearfern_harvest(), 'Tearfern')
save_harvest(lumengrass_draw(6043, True).resize((128 * S, 128 * S), Image.LANCZOS), 'LumenGrass')
save_harvest(sheenmoss_harvest(), 'Sheenmoss')
