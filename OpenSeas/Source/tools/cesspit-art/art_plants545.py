# Plants round 545 (14 Dec): three new cesspit plants, each its biome's own instead of the ink moss they shared:
# sea basil (the drowned kitchen), resin bloom (the amber trench) and paper fern (the drowned library); three growing
# looks each (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants545.py <OpenSeas Textures>/Cesspit
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter

ROOT = sys.argv[1]
S = 4
OL = (22, 20, 18, 255)


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(n): return Image.new('RGBA', (n * S, n * S), (0, 0, 0, 0))


def outlined(im, w=1.4):
    a = im.split()[3].point(lambda v: 255 if v > 40 else 0)
    k = int(w * S) * 2 + 1
    grown = a.filter(ImageFilter.MaxFilter(k))
    out = Image.new('RGBA', im.size, OL)
    out.putalpha(grown)
    out.alpha_composite(im)
    return out


def spline(ps, n=10):
    out = []
    for i in range(len(ps) - 1):
        p0 = ps[i - 1] if i > 0 else ps[i]; p1 = ps[i]; p2 = ps[i + 1]; p3 = ps[i + 2] if i + 2 < len(ps) else ps[i + 1]
        for k in range(n):
            t = k / n; t2 = t * t; t3 = t2 * t
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in range(2)))
    out.append(ps[-1])
    return out


def save_plant(im, name, letter):
    os.makedirs(os.path.join(ROOT, 'Plants', name), exist_ok=True)
    im.resize((256, 256), Image.LANCZOS).save(os.path.join(ROOT, 'Plants', name, name + letter + '.png'))


def save_harvest(im, name):
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, 'Harvest', name + '.png'))


def leaf(d, base, ang, L, W, col, vein):
    ca, sa = math.cos(ang), math.sin(ang)
    pts = []
    for i in range(13):
        t = i / 12.0
        w = W * math.sin(math.pi * t) ** 0.8
        pts.append((t * L, -w))
    for i in range(12, -1, -1):
        t = i / 12.0
        w = W * math.sin(math.pi * t) ** 0.8
        pts.append((t * L, w))
    P = [(base[0] + u * ca - v * sa, base[1] + u * sa + v * ca) for (u, v) in pts]
    d.polygon(sc(P), fill=col, outline=OL)
    d.line(sc([base, (base[0] + L * 0.9 * ca, base[1] + L * 0.9 * sa)]), fill=vein, width=max(1, int(0.6 * S)))
    return P


# ---------------- sea basil
def basil(seed):
    rnd = random.Random(seed)
    im = new(256); d = ImageDraw.Draw(im)
    sh = new(256); ImageDraw.Draw(sh).ellipse(sc([(70, 226), (186, 246)]), fill=(0, 0, 0, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    stems = []
    for k in range(rnd.randint(4, 6)):
        x0 = 128 + rnd.uniform(-14, 14)
        top = (x0 + rnd.uniform(-46, 46), rnd.uniform(70, 120))
        s = spline([(x0, 236), ((x0 + top[0]) / 2 + rnd.uniform(-8, 8), (236 + top[1]) / 2), top], 8)
        stems.append(s)
    lay = new(256); ld = ImageDraw.Draw(lay)
    for s in stems:
        ld.line(sc(s), fill=(70, 120, 60, 255), width=int(3.4 * S))
    im.alpha_composite(outlined(lay, 0.8))
    d = ImageDraw.Draw(im)
    for s in stems:
        n = len(s)
        for j in range(4, n, 4):                                           # leaves in opposite pairs up the stem
            x, y = s[j]
            px, py = s[j - 1]
            ang = math.atan2(y - py, x - px)
            size = 1.0 - j / n * 0.45
            for side in (-1, 1):
                a = ang + side * rnd.uniform(1.0, 1.4)
                col = rnd.choice([(80, 170, 70, 255), (96, 186, 80, 255), (70, 150, 66, 255)])
                P = leaf(d, (x, y), a, 26 * size, 9 * size, col, (50, 110, 50, 255))
                mx, my = P[4]
                d.arc(sc([(mx - 4, my - 3), (mx + 4, my + 3)]), 200, 300, fill=(190, 240, 210, 220), width=max(1, int(0.8 * S)))   # the wet shine
        tx, ty = s[-1]                                                     # a spike of little white flowers at the top
        for k in range(6):
            fy = ty - 4 - k * 4
            d.ellipse(sc([(tx - 3, fy - 2), (tx + 3, fy + 2)]), fill=(246, 244, 236, 255), outline=OL)
    for k in range(5):                                                     # a few bubbles going up
        x, y = rnd.uniform(90, 170), rnd.uniform(40, 120)
        r = rnd.uniform(1.5, 3)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=(220, 240, 250, 200), width=max(1, int(0.7 * S)))
    return im


def basil_harvest():
    rnd = random.Random(5451)
    im = new(128); d = ImageDraw.Draw(im)
    sh = new(128); ImageDraw.Draw(sh).ellipse(sc([(20, 92), (110, 112)]), fill=(0, 0, 0, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    for k in range(5):                                                     # a bunch of sprigs, stems together
        a = math.radians(-120 + k * 15 + rnd.uniform(-4, 4))
        base = (64, 98)
        tip = (64 + math.cos(a) * 66, 98 + math.sin(a) * 66)
        d.line(sc([base, tip]), fill=OL, width=int(3 * S)); d.line(sc([base, tip]), fill=(70, 120, 60, 255), width=int(1.8 * S))
        for j in range(1, 4):
            t = j / 4.0
            x, y = base[0] + (tip[0] - base[0]) * t, base[1] + (tip[1] - base[1]) * t
            for side in (-1, 1):
                leaf(d, (x, y), a + side * 0.9, 18 * (1.1 - t * 0.4), 7 * (1.1 - t * 0.4), rnd.choice([(86, 176, 74, 255), (96, 190, 84, 255)]), (50, 110, 50, 255))
        leaf(d, tip, a, 14, 6, (100, 196, 90, 255), (50, 110, 50, 255))
    d.rectangle(sc([(58, 86), (70, 94)]), fill=(214, 190, 140, 255), outline=OL)      # tied with string
    d.line(sc([(70, 90), (80, 100)]), fill=(214, 190, 140, 255), width=int(1.2 * S))
    return im


# ---------------- resin bloom
def resin(seed):
    rnd = random.Random(seed)
    im = new(256)
    sh = new(256); ImageDraw.Draw(sh).ellipse(sc([(60, 222), (196, 246)]), fill=(0, 0, 0, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    glow = new(256); ImageDraw.Draw(glow).ellipse(sc([(40, 80), (216, 240)]), fill=(255, 180, 60, 90)); im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(14 * S)))
    lay = new(256); d = ImageDraw.Draw(lay)
    cx, cy = 128, 210
    petals = []
    for ring, (n, L, W, lift) in enumerate([(9, 80, 24, 0.95), (7, 66, 20, 1.25), (5, 46, 15, 1.5)]):
        for k in range(n):
            a = math.pi + (k + 0.5 * ring) * math.pi / (n - 1) * 1.0 + rnd.uniform(-0.08, 0.08)
            a = -math.pi * (0.05 + 0.9 * (k / (n - 1))) + rnd.uniform(-0.06, 0.06)
            petals.append((ring, a, L * rnd.uniform(0.9, 1.1), W, lift))
    for ring, a, L, W, lift in petals:                                     # fleshy pointed petals, translucent amber
        ca, sa = math.cos(a), math.sin(a) * lift
        tip = (cx + ca * L, cy + sa * L)
        lft = (cx + math.cos(a - 0.35) * W, cy + math.sin(a - 0.35) * W * lift)
        rgt = (cx + math.cos(a + 0.35) * W, cy + math.sin(a + 0.35) * W * lift)
        body = spline([lft, (cx + math.cos(a - 0.18) * L * 0.7, cy + math.sin(a - 0.18) * L * 0.7 * lift), tip, (cx + math.cos(a + 0.18) * L * 0.7, cy + math.sin(a + 0.18) * L * 0.7 * lift), rgt], 6)
        col = [(214, 120, 30, 235), (232, 150, 44, 235), (246, 186, 70, 235)][ring]
        d.polygon(sc(body + [(cx, cy)]), fill=col, outline=OL)
        d.line(sc([(cx + ca * L * 0.2, cy + sa * L * 0.2), (cx + ca * L * 0.8, cy + sa * L * 0.8)]), fill=(255, 220, 140, 200), width=max(1, int(1.2 * S)))
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    for k in range(rnd.randint(4, 6)):                                     # beads of resin, dripping off the petal tips
        ring, a, L, W, lift = rnd.choice(petals)
        x, y = cx + math.cos(a) * L * 0.9, cy + math.sin(a) * L * 0.9 * lift
        r = rnd.uniform(3, 5.5)
        d.line(sc([(x, y), (x, y + r * 1.4)]), fill=(240, 160, 40, 255), width=int(1.6 * S))
        d.ellipse(sc([(x - r, y + r * 1.2), (x + r, y + r * 3.2)]), fill=(250, 170, 40, 245), outline=OL)
        d.ellipse(sc([(x - r * 0.5, y + r * 1.6), (x - r * 0.05, y + r * 2.1)]), fill=(255, 250, 220, 255))
    d.ellipse(sc([(cx - 8, cy - 14), (cx + 8, cy - 2)]), fill=(255, 220, 120, 255), outline=OL)   # the heart of it
    return im


def resin_harvest():
    im = new(128); d = ImageDraw.Draw(im)
    sh = new(128); ImageDraw.Draw(sh).ellipse(sc([(22, 90), (106, 110)]), fill=(0, 0, 0, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    g = new(128); ImageDraw.Draw(g).ellipse(sc([(20, 30), (108, 108)]), fill=(255, 170, 60, 90)); im.alpha_composite(g.filter(ImageFilter.GaussianBlur(10 * S)))
    d = ImageDraw.Draw(im)
    for (x, y, r) in [(46, 74, 16), (78, 78, 14), (62, 52, 12)]:          # three beads of resin, like drops of honey gone hard
        d.ellipse(sc([(x - r, y - r * 1.1), (x + r, y + r)]), fill=(232, 140, 30, 245), outline=OL, width=int(1.2 * S))
        d.ellipse(sc([(x - r * 0.7, y - r * 0.8), (x + r * 0.5, y + r * 0.6)]), fill=(250, 180, 60, 230))
        d.ellipse(sc([(x - r * 0.5, y - r * 0.7), (x - r * 0.1, y - r * 0.3)]), fill=(255, 250, 220, 255))
    d.ellipse(sc([(74, 74), (78, 78)]), fill=(120, 60, 20, 255))         # a speck caught inside one
    return im


# ---------------- paper fern
PAGE, PAGED, LINE = (238, 230, 206, 255), (206, 194, 160, 255), (170, 160, 200, 255)


def frond(d, base, ang, L, rnd, curl=True):
    spine = []
    for i in range(18):
        t = i / 17.0
        a = ang + 0.5 * t * t * (1 if ang > -math.pi / 2 else -1)
        spine.append((base[0] + math.cos(ang) * L * t + math.cos(a) * 2 * t, base[1] + math.sin(ang) * L * t + math.sin(a) * 2 * t))
    for i in range(2, len(spine) - 3):                                     # the pinnae, little pages, either side
        x, y = spine[i]
        t = i / len(spine)
        w = 14 * (1 - t) + 4
        for side in (-1, 1):
            a = ang + side * 1.2
            p0 = (x, y)
            p1 = (x + math.cos(a) * w, y + math.sin(a) * w)
            p2 = (x + math.cos(a) * w + math.cos(ang) * 4.5, y + math.sin(a) * w + math.sin(ang) * 4.5)
            p3 = (x + math.cos(ang) * 4.5, y + math.sin(ang) * 4.5)
            d.polygon(sc([p0, p1, p2, p3]), fill=rnd.choice([PAGE, (244, 238, 218, 255), (230, 220, 192, 255)]), outline=OL)
            for k in (0.35, 0.65):                                         # faint ruled lines on each
                q0 = (p0[0] + (p3[0] - p0[0]) * k, p0[1] + (p3[1] - p0[1]) * k)
                q1 = (p1[0] + (p2[0] - p1[0]) * k, p1[1] + (p2[1] - p1[1]) * k)
                d.line(sc([q0, q1]), fill=LINE, width=max(1, int(0.4 * S)))
    d.line(sc(spine), fill=(120, 140, 80, 255), width=int(1.6 * S))
    if curl:                                                               # the tip, still curled up like a scroll
        x, y = spine[-1]
        for k in range(3):
            r = 5 - k * 1.4
            d.arc(sc([(x - r, y - r), (x + r, y + r)]), 0, 300, fill=OL, width=int(2.2 * S))
            d.arc(sc([(x - r, y - r), (x + r, y + r)]), 0, 300, fill=PAGE, width=int(1.2 * S))


def paperfern(seed):
    rnd = random.Random(seed)
    im = new(256)
    sh = new(256); ImageDraw.Draw(sh).ellipse(sc([(64, 224), (192, 246)]), fill=(0, 0, 0, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(3 * S)))
    d = ImageDraw.Draw(im)
    base = (128, 234)
    n = rnd.randint(5, 7)
    for k in range(n):
        ang = -math.pi / 2 + (k - (n - 1) / 2) * 0.33 + rnd.uniform(-0.08, 0.08)
        frond(d, base, ang, rnd.uniform(110, 150), rnd, curl=rnd.random() < 0.5)
    for k in range(2):                                                     # young fiddleheads at the foot
        x = 128 + (k * 2 - 1) * rnd.uniform(10, 18)
        d.line(sc([(x, 234), (x, 214)]), fill=(120, 140, 80, 255), width=int(2 * S))
        for j in range(3):
            r = 7 - j * 2
            d.arc(sc([(x - r, 206 - r), (x + r, 206 + r)]), 20, 320, fill=OL, width=int(2.6 * S))
            d.arc(sc([(x - r, 206 - r), (x + r, 206 + r)]), 20, 320, fill=(200, 210, 150, 255), width=int(1.5 * S))
    return im


def paperfern_harvest():
    rnd = random.Random(5453)
    im = new(128); d = ImageDraw.Draw(im)
    sh = new(128); ImageDraw.Draw(sh).ellipse(sc([(18, 88), (110, 110)]), fill=(0, 0, 0, 90)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(2 * S)))
    d = ImageDraw.Draw(im)
    for (x, y, r) in [(40, 70, 16), (72, 62, 14), (88, 84, 13), (56, 90, 12)]:   # fiddleheads, coiled like scrolls
        d.line(sc([(x + r * 0.8, y + r * 0.2), (x + r * 1.8, y + r * 1.4)]), fill=OL, width=int(4 * S))
        d.line(sc([(x + r * 0.8, y + r * 0.2), (x + r * 1.8, y + r * 1.4)]), fill=(150, 170, 100, 255), width=int(2.6 * S))
        for j in range(4):
            rr = r - j * r / 4.2
            d.arc(sc([(x - rr, y - rr), (x + rr, y + rr)]), 30 + j * 20, 330, fill=OL, width=int(3.4 * S))
            d.arc(sc([(x - rr, y - rr), (x + rr, y + rr)]), 30 + j * 20, 330, fill=rnd.choice([(214, 214, 164, 255), (226, 222, 180, 255)]), width=int(2.2 * S))
    return im


for i, L in enumerate('ABC'):
    save_plant(basil(5450 + i), 'SeaBasil', L)
    save_plant(resin(5460 + i), 'ResinBloom', L)
    save_plant(paperfern(5470 + i), 'PaperFern', L)
save_harvest(basil_harvest(), 'SeaBasil')
save_harvest(resin_harvest(), 'ResinBloom')
save_harvest(paperfern_harvest(), 'PaperFern')
print('ok')
