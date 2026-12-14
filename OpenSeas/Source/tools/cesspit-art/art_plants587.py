# Plants round 587 (14 Dec): four more drowned places that grew nothing get a plant of their own: cathedral glasswort
# (the salt cathedral: marsh samphire's jointed succulent spires, green going red at the tips, crusted with salt crystals
# that catch the light), sea pennywort (the wishing floor: navelwort's round dimpled leaves on their stalks, glossy as
# coins, some gone copper like old pennies), tank fern (the upturned aquarium: java fern's long dark lance leaves off a
# rhizome gripping an aquarium ornament's driftwood, little plantlets budding on the leaf tips) and sea milkwort (the
# drowned dairy: a low creeping mat of fleshy paired leaves with tiny pale pink flowers, and a milky bead on every
# flower); three growing looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants587.py <OpenSeas Textures>/Cesspit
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



GW, GWD, GWR = (110, 160, 80, 255), (60, 96, 44, 255), (200, 70, 60, 255)
SALT = (250, 250, 246, 255)
PW, PWD, PWC = (96, 160, 90, 255), (52, 100, 50, 255), (196, 120, 70, 255)
JF, JFD, JFL = (40, 96, 52, 255), (20, 56, 30, 255), (90, 150, 90, 255)
WOOD, WOODD = (120, 84, 54, 255), (74, 50, 30, 255)
MW, MWD, MWF = (120, 170, 120, 255), (64, 104, 66, 255), (246, 206, 214, 255)
SILT, SILTD = (150, 136, 110, 255), (110, 98, 78, 255)


def spire(d, x, y, h, w, rnd):
    segs = rnd.randint(5, 8); top = []
    sy = y
    for k in range(segs):
        seg = h / segs
        t = k / max(1, segs - 1)
        col = tuple(int(GW[i] + (GWR[i] - GW[i]) * max(0.0, t - 0.45) / 0.55) for i in range(3)) + (255,) if t > 0.45 else GW
        ww = w * (1 - 0.35 * t)
        d.rounded_rectangle(sc([(x - ww, sy - seg), (x + ww, sy)]), radius=int(min(ww, seg / 2 - 0.2) * S), fill=col, outline=OL, width=lw(0.9))
        d.line(sc([(x - ww, sy - 0.5), (x + ww, sy - 0.5)]), fill=GWD, width=lw(0.8))
        sy -= seg
    return (x, sy)


def glasswort(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    bed(d, (226, 222, 210, 255), rnd, (190, 186, 176, 255))
    tops = []
    for k in range(rnd.randint(7, 10)):
        x = rnd.uniform(78, 178); h = rnd.uniform(70, 150)
        tops.append(spire(d, x, 232, h, rnd.uniform(4, 6), rnd))
        if rnd.random() < 0.6:
            bx, by = x, 232 - h * rnd.uniform(0.3, 0.5)
            s = 1 if rnd.random() < 0.5 else -1
            tops.append(spire(d, bx + s * 10, by, h * 0.4, 3.4, rnd))
            d.line(sc([(bx, by), (bx + s * 10, by)]), fill=GW, width=lw(4))
    for _ in range(60):   # the salt crusted on it, catching the light
        x, y = rnd.uniform(74, 182), rnd.uniform(90, 230)
        r = rnd.uniform(0.8, 1.8)
        d.polygon(sc([(x, y - r), (x + r, y), (x, y + r), (x - r, y)]), fill=SALT)
    return im


def glasswort_harvest():
    rnd = random.Random(5874)
    im = new(128)
    shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(8):
        spire(d, 36 + k * 8, 106, rnd.uniform(50, 70), 3.4, rnd)
    d.rectangle(sc([(32, 84), (100, 90)]), fill=(200, 180, 130, 255), outline=OL)
    for _ in range(20):
        x, y = rnd.uniform(34, 98), rnd.uniform(40, 104)
        d.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=SALT)
    return im


def coin_leaf(d, x, y, r, col):
    d.ellipse(sc([(x - r, y - r * 0.8), (x + r, y + r * 0.8)]), fill=col, outline=OL, width=lw(1))
    d.ellipse(sc([(x - r * 0.25, y - r * 0.2), (x + r * 0.25, y + r * 0.2)]), fill=PWD)     # the dimple where the stalk meets it
    for k in range(6):
        a = k * math.pi / 3
        d.line(sc([(x, y), (x + math.cos(a) * r * 0.8, y + math.sin(a) * r * 0.65)]), fill=PWD, width=lw(0.6))
    d.arc(sc([(x - r * 0.8, y - r * 0.65), (x + r * 0.2, y + r * 0.1)]), 190, 260, fill=(220, 240, 200, 255), width=lw(1.2))


def pennywort(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    bed(d, SILT, rnd, SILTD)
    for _ in range(6):   # real coins in the silt, from the wishing floor
        x, y = rnd.uniform(70, 186), rnd.uniform(226, 240)
        d.ellipse(sc([(x - 3, y - 2), (x + 3, y + 2)]), fill=rnd.choice([(200, 160, 60, 255), (180, 110, 60, 255), (190, 190, 196, 255)]), outline=OL)
    leaves = []
    for k in range(rnd.randint(9, 13)):
        x = rnd.uniform(80, 176); top = rnd.uniform(110, 210)
        stalk(d, [(x, 230), (x + rnd.uniform(-8, 8), (230 + top) / 2), (x + rnd.uniform(-10, 10), top)], PWD, 1.8)
        leaves.append((x + rnd.uniform(-10, 10), top))
    leaves.sort(key=lambda q: q[1])
    for (x, y) in leaves:
        coin_leaf(d, x, y, rnd.uniform(10, 15), PWC if rnd.random() < 0.25 else PW)
    return im


def pennywort_harvest():
    rnd = random.Random(5875)
    im = new(128)
    shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(9):
        x, y = rnd.uniform(34, 94), rnd.uniform(42, 96)
        coin_leaf(d, x, y, rnd.uniform(9, 13), PWC if k % 4 == 0 else PW)
    return im


def lance(d, base, ang, L, w, rnd):
    x, y = base
    ux, uy = math.cos(ang), math.sin(ang)
    nx, ny = -uy, ux
    pts = []
    for t in [j / 10 for j in range(11)]:
        ww = w * math.sin(math.pi * min(1, t * 1.15)) * (1 - t * 0.3)
        cx, cy = x + ux * L * t + nx * math.sin(t * 2) * 4, y + uy * L * t + ny * math.sin(t * 2) * 4
        pts.append((cx + nx * ww, cy + ny * ww))
    for t in [j / 10 for j in range(10, -1, -1)]:
        ww = w * math.sin(math.pi * min(1, t * 1.15)) * (1 - t * 0.3)
        cx, cy = x + ux * L * t + nx * math.sin(t * 2) * 4, y + uy * L * t + ny * math.sin(t * 2) * 4
        pts.append((cx - nx * ww, cy - ny * ww))
    d.polygon(sc(pts), fill=JF if rnd.random() < 0.6 else JFL, outline=OL)
    ex, ey = x + ux * L + nx * math.sin(2) * 4, y + uy * L + ny * math.sin(2) * 4
    d.line(sc([(x, y), (ex, ey)]), fill=JFD, width=lw(1))
    for k in range(1, 6):
        t = k / 6
        cx, cy = x + ux * L * t, y + uy * L * t
        d.line(sc([(cx, cy), (cx + (nx + ux) * w * 0.6, cy + (ny + uy) * w * 0.6)]), fill=JFD, width=lw(0.6))
    return ex, ey


def tankfern(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (50, 214, 206, 244))
    d = ImageDraw.Draw(im)
    bed(d, (200, 196, 180, 255), rnd, (150, 140, 120, 255))   # aquarium gravel
    for _ in range(30):
        x, y = rnd.uniform(66, 190), rnd.uniform(226, 242)
        d.ellipse(sc([(x - 2, y - 1.5), (x + 2, y + 1.5)]), fill=rnd.choice([(230, 220, 200, 255), (120, 160, 200, 255), (200, 120, 120, 255)]))
    # the driftwood ornament it grips
    d.polygon(sc([(70, 228), (96, 206), (150, 200), (188, 214), (186, 230)]), fill=WOOD, outline=OL)
    for k in range(4): d.line(sc([(90 + k * 22, 210), (110 + k * 22, 226)]), fill=WOODD, width=lw(1))
    d.line(sc([(84, 212), (172, 206)]), fill=OL, width=lw(4)); d.line(sc([(84, 212), (172, 206)]), fill=(90, 70, 50, 255), width=lw(2.6))   # the rhizome
    tips = []
    for k in range(rnd.randint(8, 11)):
        bx = rnd.uniform(90, 168); by = 210
        tips.append(lance(d, (bx, by), math.radians(rnd.uniform(-150, -30)), rnd.uniform(60, 110), rnd.uniform(6, 9), rnd))
    for (x, y) in tips:
        if rnd.random() < 0.45:   # plantlets budding on the tips
            for j in range(3):
                a = math.radians(-90 + (j - 1) * 40)
                d.line(sc([(x, y), (x + math.cos(a) * 7, y + math.sin(a) * 7)]), fill=JFL, width=lw(2))
    return im


def tankfern_harvest():
    rnd = random.Random(5876)
    im = new(128)
    shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(6):
        lance(d, (40 + k * 9, 104), math.radians(-80 + k * 3), rnd.uniform(56, 72), 6, rnd)
    d.rectangle(sc([(36, 86), (96, 92)]), fill=(200, 180, 130, 255), outline=OL)
    return im


def milkwort(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (40, 200, 216, 244))
    d = ImageDraw.Draw(im)
    bed(d, SILT, rnd, SILTD)
    flowers = []
    for k in range(rnd.randint(6, 9)):   # low creeping stems across the silt, rising a little at the tips
        x0 = rnd.uniform(70, 180); y0 = rnd.uniform(222, 236)
        a = math.radians(rnd.uniform(-170, -10))
        pts = [(x0, y0)]
        for j in range(5):
            a += rnd.uniform(-0.3, 0.3)
            x, y = pts[-1]
            pts.append((x + math.cos(a) * 14, y + math.sin(a) * 7 - 6))
        stalk(d, pts, MWD, 1.8)
        for j, (x, y) in enumerate(pts[1:]):
            for s in (-1, 1):   # fleshy paired leaves
                d.ellipse(sc([(x + s * 3 - 4, y - 3), (x + s * 3 + 4, y + 3)]), fill=MW, outline=OL, width=lw(0.8))
            if j % 2 == 1: flowers.append((x, y - 2))
    for (x, y) in flowers:
        for k in range(5):
            a = k * 2 * math.pi / 5
            d.ellipse(sc([(x + math.cos(a) * 3 - 2, y + math.sin(a) * 3 - 2), (x + math.cos(a) * 3 + 2, y + math.sin(a) * 3 + 2)]), fill=MWF, outline=(170, 120, 130, 255))
        d.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=(250, 250, 246, 255), outline=OL)   # a milky bead
    return im


def milkwort_harvest():
    rnd = random.Random(5877)
    im = new(128)
    shadow(im, (16, 92, 114, 118), 128, 90, 2)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(26, 58), (102, 108)]), fill=(150, 104, 60, 255), outline=OL)   # a little wooden butter dish of it
    d.ellipse(sc([(32, 62), (96, 102)]), fill=(120, 80, 44, 255))
    for k in range(30):
        x, y = rnd.uniform(38, 90), rnd.uniform(66, 98)
        d.ellipse(sc([(x - 3, y - 2), (x + 3, y + 2)]), fill=MW, outline=OL, width=lw(0.6))
    for k in range(6):
        x, y = rnd.uniform(40, 88), rnd.uniform(68, 96)
        d.ellipse(sc([(x - 2, y - 2), (x + 2, y + 2)]), fill=MWF, outline=OL, width=lw(0.6))
    return im


for i, L in enumerate('ABC'):
    save_plant(glasswort(5890 + i), 'CathedralGlasswort', L)
    save_plant(pennywort(5900 + i), 'SeaPennywort', L)
    save_plant(tankfern(5910 + i), 'TankFern', L)
    save_plant(milkwort(5920 + i), 'SeaMilkwort', L)
save_harvest(glasswort_harvest(), 'CathedralGlasswort')
save_harvest(pennywort_harvest(), 'SeaPennywort')
save_harvest(tankfern_harvest(), 'TankFern')
save_harvest(milkwort_harvest(), 'SeaMilkwort')
print('ok')
