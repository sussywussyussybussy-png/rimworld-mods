# Plants round 606 (14 Dec): a second plant of their own for four more natural layers (GenStep_CesspitLayer.plant2):
#   matchweed (the sulphur springs: a tuft of white sulphur-bacteria filaments, each tipped with a bead of yellow sulphur like a match head),
#   hemweed (the glowing curtain: translucent violet ribbons rising and folding over like a curtain hem, every edge lit blue),
#   picklewort (the brine lake: fat glossy segmented pods, green going purple, crusted with salt),
#   altar lace (the sponge cathedral: a cream fan of glass lace, ribs and cross-threads, like an altar cloth stood on end);
# three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants606.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
here = os.path.dirname(os.path.abspath(__file__))
src = open(os.path.join(here, 'art_plants600.py')).read()
src = src.replace("os.path.join(os.path.dirname(os.path.abspath(__file__)), 'art_plants552.py')", repr(os.path.join(here, 'art_plants552.py')))
exec(src[src.index("import sys"):src.index("# ---------------- coinweed")])
from PIL import Image, ImageDraw, ImageFilter, ImageChops


def lerp(a, b, t): return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(4))


# ---------------- matchweed
MW, MWD = (236, 232, 214, 255), (170, 160, 136, 255)
SUL, SULL, SULD = (246, 214, 40, 255), (255, 246, 160, 255), (190, 140, 10, 255)


def matchhead(d, x, y, r, red=False):
    c = (214, 70, 40, 255) if red else SUL
    d.ellipse(sc([(x - r * 0.85, y - r * 1.2), (x + r * 0.85, y + r * 0.8)]), fill=c, outline=OL)
    d.ellipse(sc([(x - r * 0.45, y - r * 0.9), (x, y - r * 0.4)]), fill=SULL if not red else (255, 170, 140, 255))


def filament(d, x0, y0, h, sway, rnd, head=True):
    pts = spl([(x0, y0), (x0 + sway * 0.3, y0 - h * 0.45), (x0 + sway, y0 - h)], 8)
    d.line(sc(pts), fill=OL, width=lw(4.4), joint='curve')
    d.line(sc(pts), fill=MW, width=lw(2.8), joint='curve')
    d.line(sc([(px - 0.7, py) for px, py in pts[1:-2]]), fill=(255, 255, 250, 255), width=lw(0.9))
    if head:
        matchhead(d, pts[-1][0], pts[-1][1], rnd.uniform(5.4, 7.0), rnd.random() < 0.12)
    return pts[-1]


def crust(d, rnd):
    d.ellipse(sc([(56, 220), (200, 248)]), fill=(196, 132, 52, 255), outline=OL)
    d.ellipse(sc([(80, 222), (176, 240)]), fill=(228, 176, 70, 255))
    for _ in range(14):
        x, y = rnd.uniform(70, 186), rnd.uniform(226, 242)
        r = rnd.uniform(2, 4)
        d.ellipse(sc([(x - r, y - r * 0.6), (x + r, y + r * 0.6)]), fill=SUL, outline=SULD)


def matchweed(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    crust(d, rnd)
    n = rnd.randint(16, 22)
    fil = []
    for k in range(n):
        x = 128 + rnd.gauss(0, 18)
        fil.append((rnd.uniform(70, 150), x, (x - 128) * rnd.uniform(0.5, 1.1) + rnd.uniform(-10, 10)))
    for h, x, sway in sorted(fil, key=lambda f: -f[0]):
        filament(d, x, 232, h, sway, rnd)
    # the white bacterial fuzz at the foot
    for _ in range(60):
        x, y = 128 + rnd.gauss(0, 20), 232 + rnd.uniform(-6, 4)
        d.line(sc([(x, y), (x + rnd.uniform(-3, 3), y - rnd.uniform(3, 9))]), fill=MW, width=lw(1.4))
    return im


def matchweed_harvest():
    rnd = random.Random(6061)
    big = new(256); shadow(big, (32, 190, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    for k in range(14):
        y = 146 + k * 5.4 + rnd.uniform(-1.5, 1.5)
        x0, L = 54 + rnd.uniform(-4, 4), rnd.uniform(130, 150)
        d.line(sc([(x0, y), (x0 + L, y - 6 + k * 0.6)]), fill=OL, width=lw(3.4))
        d.line(sc([(x0, y), (x0 + L, y - 6 + k * 0.6)]), fill=MW, width=lw(2.0))
        matchhead(d, x0 + L + 3, y - 5 + k * 0.6, 7, rnd.random() < 0.15)
    d.rectangle(sc([(86, 140), (98, 214)]), fill=(150, 110, 70, 255), outline=OL)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- hemweed
HW, HWD = (150, 110, 200, 150), (90, 60, 140, 200)
HEM = (120, 220, 255, 255)


def ribbon(d, gd, x0, y0, h, lean, w, rnd):
    # the spine rises, then folds over at the top like a hem
    sp = spl([(x0, y0), (x0 + lean * 0.2, y0 - h * 0.5), (x0 + lean * 0.6, y0 - h * 0.92), (x0 + lean, y0 - h), (x0 + lean * 1.35, y0 - h * 0.86)], 10)
    left, right = [], []
    n = len(sp)
    for k in range(n):
        x, y = sp[k]
        x2, y2 = sp[min(k + 1, n - 1)] if k < n - 1 else (x + (x - sp[k - 1][0]), y + (y - sp[k - 1][1]))
        a = math.atan2(y2 - y, x2 - x)
        t = k / float(n - 1)
        ww = w * (0.35 + 0.65 * math.sin(math.pi * min(1, t * 1.3) * 0.5 + 0.2)) * (1 + 0.12 * math.sin(k * 1.3 + x0)) * (1 - 0.85 * max(0, (t - 0.7) / 0.3) ** 1.5)
        nx, ny = -math.sin(a) * ww, math.cos(a) * ww
        left.append((x + nx, y + ny)); right.append((x - nx, y - ny))
    poly = left + right[::-1]
    d.polygon(sc(poly), fill=HW, outline=OL)
    d.line(sc(sp), fill=HWD, width=lw(1.4))
    for edge in (left, right):
        d.line(sc(edge[2:]), fill=HEM, width=lw(1.3))
        gd.line(sc(edge[2:]), fill=HEM[:3] + (170,), width=lw(5))


def hemweed_draw(seed, harvest=False):
    rnd = random.Random(seed)
    im = new(256)
    if harvest: shadow(im, (32, 190, 228, 236), 256, 90, 2)
    else: shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    glow = new(256); gd = ImageDraw.Draw(glow)
    if not harvest:
        base(d, (30, 30, 46, 255), rnd, (60, 58, 80, 255))
        k = rnd.randint(5, 7)
        for i in range(k):
            x = 88 + i * (80.0 / max(1, k - 1)) + rnd.uniform(-4, 4)
            ribbon(d, gd, x, 232, rnd.uniform(120, 190), (x - 128) * 0.5 + rnd.uniform(-22, 22), rnd.uniform(9, 12), rnd)
    else:
        for i in range(4):
            # lie the ribbons down: draw upright on a scratch image and rotate
            sc_im = new(256); sd = ImageDraw.Draw(sc_im); sg = new(256); sgd = ImageDraw.Draw(sg)
            ribbon(sd, sgd, 128, 236, 150, 26, 9, rnd)
            r = sc_im.rotate(-82 + i * 4, resample=Image.BICUBIC, center=(128 * S, 200 * S))
            rg = sg.rotate(-82 + i * 4, resample=Image.BICUBIC, center=(128 * S, 200 * S))
            off = (int(-50 * S), int((-24 + i * 9) * S))
            im.alpha_composite(r, off); glow.alpha_composite(rg, off)
        d = ImageDraw.Draw(im)
        d.rectangle(sc([(86, 150), (98, 214)]), fill=(150, 110, 70, 255), outline=OL)
    g = glow.filter(ImageFilter.GaussianBlur(4 * S))
    g.alpha_composite(im)
    return g


# ---------------- picklewort
PK, PKD, PKL = (96, 150, 60, 255), (50, 88, 34, 255), (170, 214, 120, 255)
PKP = (130, 70, 140, 255)


def pod(d, x, y, ang, L, w, t, rnd):
    col = PK if t < 0.55 else lerp((160, 60, 110, 255), PKP, (t - 0.55) / 0.45)
    ex, ey = x + math.cos(ang) * L, y + math.sin(ang) * L
    nx, ny = -math.sin(ang) * w, math.cos(ang) * w
    pts = []
    for k in range(13):
        u = k / 12.0
        bulge = math.sin(math.pi * u) * 1.0 + 0.35
        pts.append((x + (ex - x) * u + nx * bulge, y + (ey - y) * u + ny * bulge))
    for k in range(12, -1, -1):
        u = k / 12.0
        bulge = math.sin(math.pi * u) * 1.0 + 0.35
        pts.append((x + (ex - x) * u - nx * bulge, y + (ey - y) * u - ny * bulge))
    d.polygon(sc(pts), fill=col, outline=OL)
    # gloss and salt
    d.line(sc([(x + (ex - x) * 0.3 + nx * 0.6, y + (ey - y) * 0.3 + ny * 0.6), (x + (ex - x) * 0.7 + nx * 0.6, y + (ey - y) * 0.7 + ny * 0.6)]),
           fill=PKL if t < 0.55 else (226, 160, 210, 255), width=lw(w * 0.4))
    for _ in range(3):
        u = rnd.uniform(0.15, 0.85); s = rnd.uniform(-0.8, 0.8)
        px, py = x + (ex - x) * u + nx * s, y + (ey - y) * u + ny * s
        d.rectangle(sc([(px - 0.9, py - 0.9), (px + 0.9, py + 0.9)]), fill=(250, 250, 246, 255))
    return ex, ey


def pickle_stem(d, x, y, ang, n, L, w, rnd, t0=0.0):
    for k in range(n):
        t = min(1, t0 + k / float(n + 1) * 1.1)
        ex, ey = pod(d, x, y, ang, L, w, t, rnd)
        if rnd.random() < 0.45 and k < n - 1:
            s = rnd.choice((-1, 1))
            pickle_stem(d, ex, ey, ang + s * rnd.uniform(0.6, 0.9), max(1, n - k - 2), L * 0.82, w * 0.85, rnd, t + 0.15)
        x, y = ex, ey
        ang += rnd.uniform(-0.18, 0.18)
        L *= 0.9; w *= 0.92


def saltflat(d, rnd):
    d.ellipse(sc([(56, 220), (200, 248)]), fill=(214, 214, 206, 255), outline=OL)
    for _ in range(9):
        x, y = rnd.uniform(70, 186), rnd.uniform(226, 242)
        d.polygon(sc([(x, y - 3), (x + 3, y), (x, y + 2), (x - 3, y)]), fill=(250, 250, 255, 255), outline=(150, 150, 160, 255))


def picklewort(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    saltflat(d, rnd)
    for a in sorted(rnd.sample([-0.7, -0.4, -0.15, 0.1, 0.35, 0.65], rnd.randint(4, 5)), key=lambda a: abs(a), reverse=True):
        pickle_stem(d, 128 + a * 22, 232, -math.pi / 2 + a, rnd.randint(4, 6), rnd.uniform(26, 32), 7.5, rnd)
    return im


def picklewort_harvest():
    rnd = random.Random(6063)
    big = new(256); shadow(big, (32, 190, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    for k in range(6):
        x, y = 70 + (k % 3) * 44 + rnd.uniform(-6, 6), 168 + (k // 3) * 26 + rnd.uniform(-4, 4)
        pod(d, x, y, rnd.uniform(-0.3, 0.3), 40, 10, rnd.uniform(0, 1), rnd)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


# ---------------- altar lace
AL, ALD, ALF = (248, 240, 218, 255), (214, 200, 168, 255), (240, 232, 208, 205)


def lacefan(d, cx, cy, R, a0, a1, rnd, ribs=9, rings=6):
    # fill
    pts = [(cx, cy)] + [(cx + math.cos(a0 + (a1 - a0) * k / 20.0) * R * (1 + 0.05 * math.sin(k * 1.9)),
                         cy + math.sin(a0 + (a1 - a0) * k / 20.0) * R * (1 + 0.05 * math.sin(k * 1.9))) for k in range(21)]
    d.polygon(sc(pts), fill=ALF)
    # cross threads (rings), wavy
    for j in range(1, rings + 1):
        r = R * j / float(rings)
        ring = []
        for k in range(31):
            a = a0 + (a1 - a0) * k / 30.0
            rr = r * (1 + 0.05 * math.sin(k * 1.9) * j / rings) + math.sin(k * 3.1 + j) * 1.6
            ring.append((cx + math.cos(a) * rr, cy + math.sin(a) * rr))
        d.line(sc(ring), fill=OL, width=lw(2.6)); d.line(sc(ring), fill=AL, width=lw(1.4))
    # diagonal lattice between rings
    for j in range(rings):
        r0, r1 = R * j / float(rings), R * (j + 1) / float(rings)
        m = ribs + j
        for k in range(m):
            aa = a0 + (a1 - a0) * k / float(m)
            ab = a0 + (a1 - a0) * (k + 1) / float(m)
            for (p, q) in (((aa, r0), (ab, r1)), ((ab, r0), (aa, r1))):
                d.line(sc([(cx + math.cos(p[0]) * p[1], cy + math.sin(p[0]) * p[1]), (cx + math.cos(q[0]) * q[1], cy + math.sin(q[0]) * q[1])]),
                       fill=ALD, width=lw(0.8))
    # ribs
    for k in range(ribs + 1):
        a = a0 + (a1 - a0) * k / float(ribs)
        rib = spl([(cx, cy), (cx + math.cos(a) * R * 0.5 + rnd.uniform(-2, 2), cy + math.sin(a) * R * 0.5), (cx + math.cos(a) * R, cy + math.sin(a) * R)], 6)
        d.line(sc(rib), fill=OL, width=lw(3.6)); d.line(sc(rib), fill=AL, width=lw(2.2))
    # little glass knots where ribs meet the rim
    for k in range(ribs + 1):
        a = a0 + (a1 - a0) * k / float(ribs)
        x, y = cx + math.cos(a) * R, cy + math.sin(a) * R
        d.ellipse(sc([(x - 2.6, y - 2.6), (x + 2.6, y + 2.6)]), fill=(255, 255, 255, 255), outline=OL)


def altarlace(seed):
    rnd = random.Random(seed)
    im = new(256); shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    base(d, (190, 196, 200, 255), rnd, (226, 232, 236, 255))
    tilt = rnd.uniform(-0.2, 0.2)
    if rnd.random() < 0.5:
        lacefan(d, 110, 232, rnd.uniform(62, 74), -math.pi + 0.7 + tilt, -math.pi / 2 - 0.1 + tilt, rnd, 4, 3)
    lacefan(d, 128, 234, rnd.uniform(100, 116), -math.pi + 0.75 + tilt, -0.75 + tilt, rnd, 7, 5)
    d.polygon(sc([(118, 236), (124, 214), (132, 214), (138, 236)]), fill=AL, outline=OL)
    return im


def altarlace_harvest():
    rnd = random.Random(6064)
    big = new(256); shadow(big, (32, 190, 228, 236), 256, 90, 2)
    d = ImageDraw.Draw(big)
    lacefan(d, 128, 214, 96, -math.pi + 0.8, -0.8, rnd, 6, 4)
    d.polygon(sc([(118, 216), (124, 196), (132, 196), (138, 216)]), fill=AL, outline=OL)
    return big.resize((128 * S, 128 * S), Image.LANCZOS)


for i, L in enumerate('ABC'):
    save_plant(matchweed(6610 + i), 'Matchweed', L)
    save_plant(hemweed_draw(6620 + i), 'Hemweed', L)
    save_plant(picklewort(6630 + i), 'Picklewort', L)
    save_plant(altarlace(6640 + i), 'AltarLace', L)
save_harvest(matchweed_harvest(), 'Matchweed')
save_harvest(hemweed_draw(6062, True).resize((128 * S, 128 * S), Image.LANCZOS), 'Hemweed')
save_harvest(picklewort_harvest(), 'Picklewort')
save_harvest(altarlace_harvest(), 'AltarLace')
