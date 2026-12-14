# Plants round 552 (14 Dec): three new cesspit plants, each its biome's own instead of the ink moss they shared:
# sucker kelp (the kraken's lair), roe vine (the egg orchard) and iris bloom (the eye); three growing looks each
# (Plants/NAME/NAMEA..C, 256) and the harvest (Harvest/NAME, 128).
#   python art_plants552.py <OpenSeas Textures>/Cesspit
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



# ---------------- sucker kelp: broad olive-brown ribbons that curl at the tips like tentacles, rows of pale suckers
def ribbon(d, base, ang, L, W, rnd, col, dark):
    pts = []; x, y = base; a = ang
    curl = rnd.choice((-1, 1)) * rnd.uniform(1.4, 2.2)
    for i in range(22):
        t = i / 21.0
        pts.append((x, y))
        a = ang + curl * max(0, t - 0.55) ** 1.5 * 3.2 + math.sin(t * 5 + rnd.random()) * 0.08
        x += math.cos(a) * L / 21; y += math.sin(a) * L / 21
    left, right = [], []
    for i, (px, py) in enumerate(pts):
        t = i / 21.0
        w = W * (1 - t * 0.85)
        nx, ny = (pts[min(i + 1, 21)][0] - pts[max(i - 1, 0)][0]), (pts[min(i + 1, 21)][1] - pts[max(i - 1, 0)][1])
        n = math.hypot(nx, ny) or 1
        ox, oy = -ny / n * w, nx / n * w
        left.append((px + ox, py + oy)); right.append((px - ox, py - oy))
    d.polygon(sc(left + list(reversed(right))), fill=col, outline=OL)
    d.line(sc(right), fill=dark, width=max(1, int(1.6 * S)))                      # the underside, darker
    for i in range(2, 21, 2):                                              # rows of pale suckers down the inner edge
        t = i / 21.0
        r = 2.6 * (1 - t * 0.7)
        px, py = (pts[i][0] * 0.4 + right[i][0] * 0.6), (pts[i][1] * 0.4 + right[i][1] * 0.6)
        d.ellipse(sc([(px - r, py - r), (px + r, py + r)]), fill=(232, 206, 180, 255), outline=OL)
        d.ellipse(sc([(px - r * 0.4, py - r * 0.4), (px + r * 0.4, py + r * 0.4)]), fill=(150, 104, 90, 255))
    return pts


def suckerkelp(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (64, 222, 192, 248))
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(108, 220), (148, 240)]), fill=(70, 56, 50, 255), outline=OL)       # the holdfast, a knot on the silt
    for j in range(5):
        a = math.pi + j * math.pi / 4
        d.line(sc([(128, 232), (128 + math.cos(a) * 26, 234 - math.sin(a) * 4)]), fill=OL, width=int(3 * S))
        d.line(sc([(128, 232), (128 + math.cos(a) * 26, 234 - math.sin(a) * 4)]), fill=(84, 66, 56, 255), width=int(1.6 * S))
    n = rnd.randint(5, 7)
    order = list(range(n)); rnd.shuffle(order)
    for k in order:
        ang = -math.pi / 2 + (k - (n - 1) / 2) * 0.26 + rnd.uniform(-0.1, 0.1)
        col = rnd.choice([(112, 96, 52, 255), (124, 104, 58, 255), (100, 88, 50, 255), (132, 92, 70, 255)])
        ribbon(d, (128 + rnd.uniform(-8, 8), 230), ang, rnd.uniform(120, 175), rnd.uniform(8, 11), rnd, col, (70, 58, 34, 255))
    bubbles(d, rnd, 4, (70, 30, 186, 120))
    return im


def suckerkelp_harvest():
    rnd = random.Random(5521)
    im = new(128)
    shadow(im, (14, 88, 114, 112), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for k in range(3):                                                     # folded strips of the ribbon, sucker side up
        y = 46 + k * 18
        pts = [(18 + k * 4, y), (110 - k * 4, y - 6), (112 - k * 4, y + 12), (16 + k * 4, y + 16)]
        d.polygon(sc(pts), fill=[(124, 104, 58, 255), (112, 96, 52, 255), (132, 92, 70, 255)][k], outline=OL)
        for i in range(7 - (k > 0)):
            x = 26 + k * 4 + i * 12
            yy = y + 6 - i * 0.7
            d.ellipse(sc([(x - 3, yy - 3), (x + 3, yy + 3)]), fill=(232, 206, 180, 255), outline=OL)
            d.ellipse(sc([(x - 1.2, yy - 1.2), (x + 1.2, yy + 1.2)]), fill=(150, 104, 90, 255))
    return im


# ---------------- roe vine: a pink-green vine hung with grape-bunches of glossy orange eggs
def roevine(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (60, 222, 196, 248))
    d = ImageDraw.Draw(im)
    stems = []
    for k in range(rnd.randint(3, 4)):                                     # arching stems up from the silt
        x0 = 128 + rnd.uniform(-26, 26)
        top = (x0 + rnd.uniform(-60, 60), rnd.uniform(40, 80))
        mid = ((x0 + top[0]) / 2 + rnd.uniform(-20, 20), (232 + top[1]) / 2 - 10)
        s = spline([(x0, 234), mid, top], 12)
        stems.append(s)
        d.line(sc(s), fill=OL, width=int(4.6 * S))
        d.line(sc(s), fill=(150, 120, 110, 255), width=int(3 * S))
        d.line(sc([(p[0] - 0.6, p[1]) for p in s]), fill=(196, 160, 150, 255), width=max(1, int(0.8 * S)))
    for s in stems:                                                        # pale heart-shaped leaves along them
        for i in range(4, len(s) - 2, 6):
            x, y = s[i]
            leaf(d, (x, y), rnd.choice((-1, 1)) * rnd.uniform(0.3, 1.2) + (math.pi if rnd.random() < 0.5 else 0), rnd.uniform(14, 20), rnd.uniform(5, 7), (126, 160, 112, 255), (90, 120, 80, 255))
    for s in stems:                                                        # the bunches of roe, hanging from the arch
        for i in (len(s) // 2, len(s) - 3):
            x, y = s[i]
            d.line(sc([(x, y), (x, y + 10)]), fill=OL, width=int(1.6 * S))
            rows = [(0, 4), (1, 4), (2, 3), (3, 3), (4, 2), (5, 1)]
            for (row, cnt) in rows:
                for c in range(cnt):
                    bx = x + (c - (cnt - 1) / 2) * 6.4 + rnd.uniform(-0.6, 0.6)
                    by = y + 14 + row * 5.6
                    r = 3.6
                    d.ellipse(sc([(bx - r, by - r), (bx + r, by + r)]), fill=rnd.choice([(240, 126, 40, 255), (250, 146, 50, 255), (230, 110, 36, 255)]), outline=OL)
                    d.ellipse(sc([(bx - 1.0, by - 1.0), (bx + 1.0, by + 1.0)]), fill=(140, 50, 20, 255))      # the eye in each egg
                    d.ellipse(sc([(bx - r * 0.6, by - r * 0.7), (bx - r * 0.1, by - r * 0.25)]), fill=(255, 236, 200, 240))
    bubbles(d, rnd, 3, (70, 30, 186, 120))
    return im


def roevine_harvest():
    rnd = random.Random(5522)
    im = new(128)
    shadow(im, (16, 90, 112, 112), 128, 90, 2)
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(18, 70), (110, 108)]), fill=(214, 222, 228, 255), outline=OL)      # a little dish
    d.ellipse(sc([(24, 72), (104, 100)]), fill=(236, 240, 244, 255))
    for k in range(40):                                                    # a heap of loose roe
        x, y = 64 + max(-30, min(30, rnd.gauss(0, 12))), 86 + max(-4, min(6, rnd.gauss(0, 3))) - abs(rnd.gauss(0, 5))
        r = 4
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=rnd.choice([(240, 126, 40, 255), (250, 146, 50, 255), (230, 110, 36, 255)]), outline=OL)
        d.ellipse(sc([(x - r * 0.6, y - r * 0.7), (x - r * 0.1, y - r * 0.25)]), fill=(255, 236, 200, 240))
    return im


# ---------------- iris bloom: a flower whose heart is an eye, ringed with lash-like black petals
def irisbloom(seed):
    rnd = random.Random(seed)
    im = new(256)
    shadow(im, (66, 222, 190, 248))
    d = ImageDraw.Draw(im)
    for k in range(6):                                                     # long blue-green leaves from the base
        ang = -math.pi / 2 + (k - 2.5) * 0.42 + rnd.uniform(-0.08, 0.08)
        leaf(d, (128 + rnd.uniform(-6, 6), 232), ang, rnd.uniform(60, 84), rnd.uniform(7, 9), (70, 120, 116, 255), (46, 90, 86, 255))
    heads = []
    for k in range(rnd.randint(2, 3)):
        top = (128 + (k - 1) * 46 + rnd.uniform(-10, 10), rnd.uniform(60, 110))
        s = spline([(128 + rnd.uniform(-6, 6), 232), (top[0] * 0.6 + 51, (232 + top[1]) / 2), top], 10)
        d.line(sc(s), fill=OL, width=int(3.6 * S))
        d.line(sc(s), fill=(80, 130, 110, 255), width=int(2 * S))
        heads.append((top, rnd.uniform(20, 26), rnd.choice([(70, 150, 200), (90, 170, 110), (170, 120, 60), (120, 100, 190)])))
    for (c, R, iris) in heads:
        x, y = c
        for j in range(18):                                                # the lashes: thin curved black petals
            a = j * 2 * math.pi / 18
            p0 = (x + math.cos(a) * R * 0.8, y + math.sin(a) * R * 0.8)
            p1 = (x + math.cos(a + 0.18) * R * 1.5, y + math.sin(a + 0.18) * R * 1.5)
            p2 = (x + math.cos(a + 0.4) * R * 1.75, y + math.sin(a + 0.4) * R * 1.75)
            d.line(sc(spline([p0, p1, p2], 6)), fill=(20, 18, 22, 255), width=int(2 * S))
        d.ellipse(sc([(x - R, y - R), (x + R, y + R)]), fill=(244, 238, 226, 255), outline=OL)     # the white
        for j in range(6):                                                 # thin red veins in the white
            a = rnd.uniform(0, 2 * math.pi)
            d.line(sc(spline([(x + math.cos(a) * R * 0.95, y + math.sin(a) * R * 0.95), (x + math.cos(a + 0.2) * R * 0.75, y + math.sin(a + 0.2) * R * 0.75), (x + math.cos(a + 0.1) * R * 0.6, y + math.sin(a + 0.1) * R * 0.6)], 4)), fill=(210, 110, 110, 200), width=max(1, int(0.6 * S)))
        r = R * 0.58
        d.ellipse(sc([(x - r, y - r), (x + r, y + r)]), fill=iris + (255,), outline=OL)
        for j in range(16):                                                # the iris's fibres
            a = j * 2 * math.pi / 16
            d.line(sc([(x + math.cos(a) * r * 0.45, y + math.sin(a) * r * 0.45), (x + math.cos(a) * r * 0.95, y + math.sin(a) * r * 0.95)]), fill=tuple(int(v * 0.7) for v in iris) + (255,), width=max(1, int(0.7 * S)))
        p = r * 0.46
        d.ellipse(sc([(x - p, y - p), (x + p, y + p)]), fill=(12, 10, 14, 255))
        d.ellipse(sc([(x - p * 1.1 - 1, y - p * 1.2 - 1), (x - p * 0.3, y - p * 0.5)]), fill=(255, 255, 255, 240))      # the catchlight
    bubbles(d, rnd, 3, (70, 30, 186, 110))
    return im


def irisbloom_harvest():
    rnd = random.Random(5523)
    im = new(128)
    shadow(im, (16, 90, 112, 112), 128, 90, 2)
    d = ImageDraw.Draw(im)
    for (x, y, R, iris) in ((42, 70, 15, (70, 150, 200)), (82, 62, 16, (90, 170, 110)), (64, 92, 14, (170, 120, 60)), (96, 92, 12, (120, 100, 190))):
        d.ellipse(sc([(x - R, y - R), (x + R, y + R)]), fill=(244, 238, 226, 255), outline=OL)      # closed bulbs: the white showing, lid half down
        r = R * 0.6
        d.ellipse(sc([(x - r, y - r + 2), (x + r, y + r + 2)]), fill=iris + (255,), outline=OL)
        d.ellipse(sc([(x - r * 0.45, y - r * 0.45 + 2), (x + r * 0.45, y + r * 0.45 + 2)]), fill=(12, 10, 14, 255))
        d.chord(sc([(x - R, y - R), (x + R, y + R)]), 180, 360, fill=(70, 120, 116, 255), outline=OL)      # the green lid
        for j in range(7):
            a = math.pi + (j + 0.5) * math.pi / 7
            d.line(sc([(x + math.cos(a) * R * 0.2, y), (x + math.cos(a) * R * 1.2, y + 3)]), fill=(20, 18, 22, 255), width=max(1, int(1.2 * S)))
    return im


for i, L in enumerate('ABC'):
    save_plant(suckerkelp(5520 + i), 'SuckerKelp', L)
    save_plant(roevine(5524 + i), 'RoeVine', L)
    save_plant(irisbloom(5527 + i), 'IrisBloom', L)
save_harvest(suckerkelp_harvest(), 'SuckerKelp')
save_harvest(roevine_harvest(), 'RoeVine')
save_harvest(irisbloom_harvest(), 'IrisBloom')
print('ok')
