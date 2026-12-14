# Plants round 549 (14 Dec): three new cesspit plants, each its biome's own instead of the ink moss they shared:
# pitch reed (the tar pits), stone lily (the fossil bed) and pulse vine (the beating heart); three growing looks each
# (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants549.py <OpenSeas Textures>/Cesspit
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



def shadow(im, box, n=256, a=90, blur=3):
    sh = new(n); ImageDraw.Draw(sh).ellipse(sc([box[:2], box[2:]]), fill=(0, 0, 0, a)); im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(blur * S)))


def bubbles(d, rnd, k, box):
    for i in range(k):
        x, y = rnd.uniform(box[0], box[2]), rnd.uniform(box[1], box[3])
        r = rnd.uniform(1.5, 3)
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), outline=(220, 240, 250, 200), width=max(1, int(0.7 * S)))


# ---------------- pitch reed: black glossy reeds, bulrush heads beaded with pitch
def pitchreed(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (60, 222, 196, 248))
    # a little pool of tar at the foot
    pool = new(256); ImageDraw.Draw(pool).ellipse(sc([(74, 222), (182, 244)]), fill=(16, 14, 18, 255))
    im.alpha_composite(outlined(pool, 0.6))
    d = ImageDraw.Draw(im)
    d.arc(sc([(90, 226), (150, 238)]), 190, 300, fill=(120, 120, 140, 200), width=max(1, int(1 * S)))
    reeds = []
    for k in range(rnd.randint(6, 8)):
        x0 = 128 + rnd.uniform(-34, 34)
        top = (x0 + rnd.uniform(-30, 30), rnd.uniform(30, 90))
        reeds.append((spline([(x0, 232), ((x0 + top[0]) / 2 + rnd.uniform(-6, 6), (232 + top[1]) / 2), top], 8), rnd.random() < 0.7))
    lay = new(256); ld = ImageDraw.Draw(lay)
    for s, head in reeds:
        ld.line(sc(s), fill=(30, 28, 34, 255), width=int(3.2 * S))
    for k in range(5):                                                     # long blade leaves
        x0 = 128 + rnd.uniform(-30, 30)
        side = rnd.choice((-1, 1))
        blade = spline([(x0, 232), (x0 + side * 16, 170), (x0 + side * rnd.uniform(40, 60), rnd.uniform(110, 150))], 8)
        ld.polygon(sc(blade + [(p[0] + 4, p[1] + 2) for p in reversed(blade)]), fill=(40, 38, 46, 255))
    im.alpha_composite(outlined(lay, 0.8))
    d = ImageDraw.Draw(im)
    for s, head in reeds:                                                  # the gloss down each reed
        d.line(sc([(p[0] - 0.8, p[1]) for p in s[len(s) // 3:]]), fill=(120, 124, 150, 200), width=max(1, int(0.8 * S)))
    for s, head in reeds:
        if not head: continue
        tx, ty = s[-1]; px, py = s[-4]
        ang = math.atan2(ty - py, tx - px)
        ca, sa = math.cos(ang), math.sin(ang)
        L, W = 34, 6.5                                                     # the seed head, a fat cigar
        pts = [(tx - ca * L * (1 - t) - sa * W * math.sin(math.pi * t) ** 0.6 * sgn, ty - sa * L * (1 - t) + ca * W * math.sin(math.pi * t) ** 0.6 * sgn)
               for sgn in (1, -1) for t in ([i / 12 for i in range(13)] if sgn == 1 else [i / 12 for i in range(12, -1, -1)])]
        d.polygon(sc(pts), fill=(52, 34, 26, 255), outline=OL)
        d.line(sc([pts[3], pts[9]]), fill=(110, 80, 60, 230), width=max(1, int(1 * S)))
        d.line(sc([(tx, ty), (tx + ca * 8, ty + sa * 8)]), fill=OL, width=int(1.6 * S))
        for j in range(5):                                                 # beads of pitch catching the light
            t = rnd.uniform(0.15, 0.85)
            bx, by = tx - ca * L * (1 - t) + rnd.uniform(-4, 4), ty - sa * L * (1 - t) + rnd.uniform(-4, 4)
            r = rnd.uniform(1.6, 2.6)
            d.ellipse(sc([(bx - r, by - r), (bx + r, by + r)]), fill=(14, 12, 16, 255), outline=OL)
            d.ellipse(sc([(bx - r * 0.5, by - r * 0.6), (bx, by - r * 0.1)]), fill=(230, 220, 200, 240))
    bubbles(d, rnd, 4, (90, 30, 170, 120))
    return im


def pitchreed_harvest():
    rnd = random.Random(5491)
    im = new(128)
    shadow(im, (16, 90, 112, 110), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(4):                                                     # peeled hearts, white, with black skin curled back
        a = math.radians(-78 + k * 12)
        x0, y0 = 26 + k * 14, 102
        tip = (x0 + math.cos(a) * 66, y0 + math.sin(a) * 66)
        d.line(sc([(x0, y0), tip]), fill=OL, width=int(7 * S))
        d.line(sc([(x0, y0), tip]), fill=(240, 236, 214, 255), width=int(5 * S))
        d.line(sc([(x0 + 1, y0 - 1), tip]), fill=(255, 252, 240, 255), width=int(1.4 * S))
        mx, my = x0 + (tip[0] - x0) * 0.3, y0 + (tip[1] - y0) * 0.3
        for side in (-1, 1):                                               # the black skin peeled back
            d.polygon(sc([(mx, my), (mx + side * 9, my + 4), (x0 + side * 5, y0 + 2), (x0, y0)]), fill=(34, 30, 38, 255), outline=OL)
        d.ellipse(sc([(tip[0] - 2.4, tip[1] - 2.4), (tip[0] + 2.4, tip[1] + 2.4)]), fill=(214, 220, 170, 255), outline=OL)
    return im


# ---------------- stone lily: a crinoid, a stalk of stacked discs and a crown of feathery arms
def feather_arm(d, base, ang, L, col, pin, rnd, curl):
    pts = []
    for i in range(14):
        t = i / 13.0
        a = ang + curl * t * t * 1.6
        if i == 0: x, y = base
        else: x, y = pts[-1][0] + math.cos(a) * L / 13, pts[-1][1] + math.sin(a) * L / 13
        pts.append((x, y))
    d.line(sc(pts), fill=OL, width=int(4.4 * S))
    for i in range(1, 13):                                                 # the pinnules, little side branches
        x, y = pts[i]; px, py = pts[i - 1]
        a = math.atan2(y - py, x - px)
        l = 6 * (1 - i / 16)
        for side in (-1, 1):
            q = (x + math.cos(a + side * 1.0) * l, y + math.sin(a + side * 1.0) * l)
            d.line(sc([(x, y), q]), fill=OL, width=int(2.2 * S))
            d.line(sc([(x, y), q]), fill=pin, width=max(1, int(1 * S)))
    d.line(sc(pts), fill=col, width=int(2.6 * S))
    return pts


def stonelily(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (70, 224, 186, 246))
    d = ImageDraw.Draw(im)
    for k in range(5):                                                     # fossil shells and a stalk fragment in the bed
        x, y = rnd.uniform(70, 186), rnd.uniform(224, 242)
        r = rnd.uniform(5, 9)
        d.ellipse(sc([(x - r, y - r * 0.5), (x + r, y + r * 0.5)]), fill=(150, 140, 120, 255), outline=OL)
        for j in range(3):
            d.arc(sc([(x - r * (1 - j * 0.3), y - r * 0.5 * (1 - j * 0.3)), (x + r * (1 - j * 0.3), y + r * 0.5 * (1 - j * 0.3))]), 180, 360, fill=(110, 100, 86, 255), width=max(1, int(0.7 * S)))
    stems = 1 if rnd.random() < 0.5 else 2
    for st in range(stems):
        x0 = 128 + (st * 2 - 1) * 22 * (stems - 1) + rnd.uniform(-6, 6)
        topy = rnd.uniform(70, 96) + st * 26
        top = (x0 + rnd.uniform(-20, 20), topy)
        s = spline([(x0, 234), ((x0 + top[0]) / 2 + rnd.uniform(-10, 10), (234 + topy) / 2), top], 10)
        for k in range(1, len(s)):                                         # the stalk, a column of stacked discs
            x, y = s[k]
            w = 5.4 - k / len(s) * 1.4
            d.rectangle(sc([(x - w, y - 2.4), (x + w, y + 2.4)]), fill=(150, 146, 138, 255), outline=OL)
            d.line(sc([(x - w + 1, y - 1.4), (x + w - 1, y - 1.4)]), fill=(196, 192, 182, 255), width=max(1, int(0.7 * S)))
        tx, ty = s[-1]
        d.ellipse(sc([(tx - 10, ty - 8), (tx + 10, ty + 8)]), fill=(184, 134, 70, 255), outline=OL)      # the cup
        for j in range(4):
            d.arc(sc([(tx - 10 + j * 2, ty - 8 + j * 2), (tx + 10 - j * 2, ty + 8 - j * 2)]), 20, 160, fill=(130, 90, 46, 255), width=max(1, int(0.7 * S)))
        n = rnd.randint(8, 10)
        for a_i in range(n):                                               # the crown of feathery arms, opening
            ang = -math.pi / 2 + (a_i - (n - 1) / 2) * 0.32
            curl = 1 if ang > -math.pi / 2 else -1
            feather_arm(d, (tx, ty - 4), ang, rnd.uniform(44, 60), rnd.choice([(204, 150, 74, 255), (218, 166, 86, 255), (190, 138, 64, 255)]), (240, 200, 130, 255), rnd, curl * 0.9)
    bubbles(d, rnd, 3, (80, 20, 180, 80))
    return im


def stonelily_harvest():
    rnd = random.Random(5492)
    im = new(128)
    shadow(im, (14, 88, 114, 112), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for (x, y, r) in ((40, 70, 17), (78, 64, 19), (60, 92, 15), (92, 92, 13)):
        d.ellipse(sc([(x - r, y - r * 0.9), (x + r, y + r * 0.9)]), fill=(170, 150, 112, 255), outline=OL)
        for j in range(5):                                                 # the closed arms, knobbly ridges
            a = -math.pi / 2 + (j - 2) * 0.5
            d.line(sc([(x, y + r * 0.6), (x + math.cos(a) * r * 0.9, y + math.sin(a) * r * 0.8)]), fill=(120, 100, 70, 255), width=max(1, int(1.2 * S)))
        d.ellipse(sc([(x - r * 0.5, y - r * 0.7), (x - r * 0.1, y - r * 0.4)]), fill=(214, 200, 160, 220))
    d.chord(sc([(56, 32), (84, 50)]), 0, 180, fill=(246, 236, 210, 255), outline=OL)       # one cracked open: the pale meat
    return im


# ---------------- pulse vine: dark red branching tendrils like veins, plum-dark berries
def vein(d, p, ang, L, w, depth, rnd, tips):
    if depth == 0 or L < 6:
        tips.append(p); return
    q = (p[0] + math.cos(ang) * L, p[1] + math.sin(ang) * L * 0.62)        # flattened: it creeps over the floor
    mid = ((p[0] + q[0]) / 2 + rnd.uniform(-4, 4), (p[1] + q[1]) / 2 + rnd.uniform(-3, 3))
    pts = spline([p, mid, q], 6)
    d.line(sc(pts), fill=OL, width=int((w + 1.6) * S))
    d.line(sc(pts), fill=(150, 26, 40, 255), width=int(w * S))
    d.line(sc(pts), fill=(214, 70, 80, 220), width=max(1, int(w * 0.3 * S)))
    for side in (-1, 1):
        if rnd.random() < 0.85:
            vein(d, q, ang + side * rnd.uniform(0.3, 0.8), L * rnd.uniform(0.6, 0.78), max(1.2, w * 0.7), depth - 1, rnd, tips)


def pulsevine(seed):
    rnd = random.Random(seed)
    im = new(256)
    glow = new(256); ImageDraw.Draw(glow).ellipse(sc([(36, 120), (220, 236)]), fill=(200, 40, 60, 70))
    im.alpha_composite(glow.filter(ImageFilter.GaussianBlur(14 * S)))
    lay = new(256); ld = ImageDraw.Draw(lay)
    tips = []
    c = (128 + rnd.uniform(-8, 8), 182 + rnd.uniform(-6, 6))
    for k in range(rnd.randint(5, 7)):
        vein(ld, c, k * 2 * math.pi / 6 + rnd.uniform(-0.3, 0.3), rnd.uniform(30, 40), 4.4, 4, rnd, tips)
    im.alpha_composite(lay)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(c[0] - 9, c[1] - 6), (c[0] + 9, c[1] + 6)]), fill=(120, 20, 34, 255), outline=OL)   # the knot it grows from
    d.ellipse(sc([(c[0] - 4, c[1] - 4), (c[0] + 1, c[1] - 1)]), fill=(220, 90, 100, 220))
    rnd.shuffle(tips)
    for (x, y) in tips[:rnd.randint(4, 6)]:                               # clusters of plum-dark berries
        for j in range(rnd.randint(3, 5)):
            bx, by = x + rnd.uniform(-6, 6), y + rnd.uniform(-5, 5) - 4
            r = rnd.uniform(3.2, 4.4)
            d.ellipse(sc([(bx - r, by - r), (bx + r, by + r)]), fill=rnd.choice([(84, 20, 52, 255), (100, 26, 60, 255), (70, 16, 44, 255)]), outline=OL)
            d.ellipse(sc([(bx - r * 0.55, by - r * 0.6), (bx - r * 0.05, by - r * 0.15)]), fill=(230, 150, 180, 230))
    bubbles(d, rnd, 3, (80, 60, 180, 140))
    return im


def pulsevine_harvest():
    rnd = random.Random(5493)
    im = new(128)
    shadow(im, (18, 86, 110, 110), 128, 90, 2)
    d = ImageDraw.Draw(im)
    d.line(sc(spline([(24, 40), (50, 54), (74, 46), (100, 58)], 8)), fill=OL, width=int(4 * S))      # a sprig of the vine
    d.line(sc(spline([(24, 40), (50, 54), (74, 46), (100, 58)], 8)), fill=(150, 26, 40, 255), width=int(2.4 * S))
    for k in range(16):                                                    # a heap of berries, staining the cloth under them
        x, y = 64 + rnd.gauss(0, 15), 80 + rnd.gauss(0, 7)
        r = rnd.uniform(5, 7)
        d.ellipse(sc([(x - r - 2, y + r - 3), (x + r + 2, y + r + 2)]), fill=(150, 40, 80, 70))
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([(84, 20, 52, 255), (100, 26, 60, 255), (70, 16, 44, 255)]), outline=OL)
        d.ellipse(sc([(x - r * 0.55, y - r * 0.6), (x - r * 0.05, y - r * 0.15)]), fill=(230, 150, 180, 230))
    return im


for i, L in enumerate('ABC'):
    save_plant(pitchreed(5490 + i), 'PitchReed', L)
    save_plant(stonelily(5494 + i), 'StoneLily', L)
    save_plant(pulsevine(5497 + i), 'PulseVine', L)
save_harvest(pitchreed_harvest(), 'PitchReed')
save_harvest(stonelily_harvest(), 'StoneLily')
save_harvest(pulsevine_harvest(), 'PulseVine')
print('ok')
