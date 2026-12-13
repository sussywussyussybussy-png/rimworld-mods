# Round 413, the brine lake: alkali flies in mats on the shingle, and brine shrimp blooming pink under the brine's skin.
#   python art_brineflies.py "<staged Textures>/OpenSeas/Cesspit/Features"
#                         under them, like a lamprey's, lying where they fell, pale and ridged, some whole, some split,
#                         one still sharp enough to cut
#   BreathPores A/B/C     out in the open lanes between the rows: pores in the black floor that breathe, a ring of
#                         dull pink, puckered tissue round each dark mouth, the warm water shimmering up out of it
#                         with a string of bubbles
#   128x128 each, drawn at 4x and brought down.
#   python art_mawcaps.py "<staged Textures>/OpenSeas/Cesspit/Features"
import sys, os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageChops

ROOT = sys.argv[1]
S = 4
W = 128 * S
OL = (28, 26, 24, 255)


def save(im, folder, name):
    os.makedirs(os.path.join(ROOT, folder), exist_ok=True)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(ROOT, folder, name + '.png'))


def sc(pts): return [(x * S, y * S) for x, y in pts]


def new(): return Image.new('RGBA', (W, W), (0, 0, 0, 0))


def lerp(a, b, t):
    t = max(0.0, min(1.0, t))
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(len(a)))


def blurred(im, fn, r):
    lay = new(); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))


def shadow(im, cx, cy, rx, ry, a=110):
    blurred(im, lambda d: d.ellipse(sc([(cx - rx + 2, cy - ry + 3), (cx + rx + 2, cy + ry + 3)]), fill=(30, 26, 18, a)), 2)


def spline(ps, n=10):
    out = []
    P = [ps[0]] + list(ps) + [ps[-1]]
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]
        for k in range(n):
            t = k / n; t2, t3 = t * t, t * t * t
            out.append(tuple(0.5 * ((2 * p1[j]) + (-p0[j] + p2[j]) * t + (2 * p0[j] - 5 * p1[j] + 4 * p2[j] - p3[j]) * t2 + (-p0[j] + 3 * p1[j] - 3 * p2[j] + p3[j]) * t3) for j in (0, 1)))
    out.append(ps[-1])
    return out


def ribbon(pts, w0, w1):
    top, bot = [], []
    n = len(pts)
    for i in range(n):
        x0, y0 = pts[max(0, i - 1)]; x1, y1 = pts[min(n - 1, i + 1)]
        a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
        t = i / max(1, n - 1); w = (w0 + (w1 - w0) * t) / 2
        top.append((pts[i][0] - nx * w, pts[i][1] - ny * w)); bot.append((pts[i][0] + nx * w, pts[i][1] + ny * w))
    return top + bot[::-1]





def blurred_on(im, fn, r, bg):
    lay = Image.new('RGBA', (W, W), bg + (0,)); fn(ImageDraw.Draw(lay)); im.alpha_composite(lay.filter(ImageFilter.GaussianBlur(r * S)))


SHINGLE = (98, 90, 82)
BRINE = (92, 122, 140)


def flies(seed):
    random.seed(seed)
    im = new()
    cx, cy = 64 + random.uniform(-4, 4), 64 + random.uniform(-4, 4)
    # the mat's outline: a lumpy blob, a few lobes
    lobes = [(cx + random.uniform(-22, 22), cy + random.uniform(-18, 18), random.uniform(12, 22)) for _ in range(random.randint(3, 5))]
    def inside(x, y):
        best = 0.0
        for lx, ly, lr in lobes:
            d = math.hypot(x - lx, (y - ly) * 1.2) / lr
            best = max(best, 1.0 - d)
        return best
    # a damp dark stain under the mat
    blurred(im, lambda d: [d.ellipse(sc([(lx - lr, ly - lr * 0.8), (lx + lr, ly + lr * 0.8)]), fill=(40, 34, 28, 70)) for lx, ly, lr in lobes], 3)
    # the flies: thousands, packed in the middle of each lobe, thinning out at the edge
    d = ImageDraw.Draw(im)
    pts = []
    for _ in range(4200):
        x, y = random.uniform(10, 118), random.uniform(10, 118)
        v = inside(x, y)
        if v <= 0 or random.random() > v * 1.6: continue
        pts.append((x, y))
    for x, y in pts:
        a = random.uniform(0, math.pi)
        r = random.uniform(0.55, 0.85)
        col = lerp((22, 20, 18), (58, 48, 38), random.random())
        dx, dy = math.cos(a) * r * 1.4, math.sin(a) * r * 1.4
        d.ellipse(sc([(x - r - abs(dx) * 0.3, y - r - abs(dy) * 0.3), (x + r + abs(dx) * 0.3, y + r + abs(dy) * 0.3)]), fill=col + (255,))
        if random.random() < 0.18:        # a wing catching the light: green-gold, blue
            g = random.choice([(150, 170, 110), (120, 150, 170), (190, 180, 120)])
            d.ellipse(sc([(x + dx * 0.4 - 0.5, y + dy * 0.4 - 0.4), (x + dx * 0.4 + 0.5, y + dy * 0.4 + 0.4)]), fill=g + (200,))
    # a few up in the air off the mat, wings blurred, a soft shadow under each
    for _ in range(random.randint(9, 14)):
        lx, ly, lr = random.choice(lobes)
        a = random.uniform(0, 2 * math.pi); rr = lr * random.uniform(0.9, 1.5)
        x, y = lx + math.cos(a) * rr, ly + math.sin(a) * rr * 0.8
        if not (8 < x < 120 and 8 < y < 120): continue
        blurred(im, lambda dd, x=x, y=y: dd.ellipse(sc([(x - 1.2, y + 3.0), (x + 1.2, y + 4.2)]), fill=(30, 26, 20, 90)), 0.6)
        d = ImageDraw.Draw(im)
        d.ellipse(sc([(x - 2.2, y - 1.6), (x - 0.2, y + 0.2)]), fill=(200, 210, 215, 110))
        d.ellipse(sc([(x + 0.2, y - 1.6), (x + 2.2, y + 0.2)]), fill=(200, 210, 215, 110))
        d.ellipse(sc([(x - 0.8, y - 0.9), (x + 0.8, y + 1.1)]), fill=(24, 22, 20, 255))
    # the edge of the mat crawling with stragglers, and a thin scum line of drowned ones where it touches wet
    d = ImageDraw.Draw(im)
    for _ in range(160):
        lx, ly, lr = random.choice(lobes)
        a = random.uniform(0, 2 * math.pi); rr = lr * random.uniform(1.0, 1.35)
        x, y = lx + math.cos(a) * rr, ly + math.sin(a) * rr / 1.2
        if not (6 < x < 122 and 6 < y < 122) or inside(x, y) > 0: continue
        d.ellipse(sc([(x - 0.5, y - 0.5), (x + 0.5, y + 0.5)]), fill=(30, 26, 22, 230))
    return im


def shrimp_bloom(seed):
    random.seed(seed)
    im = new()
    cx, cy = 64, 64
    turns = random.uniform(0.9, 1.4) * random.choice([-1, 1])
    a0 = random.uniform(0, 2 * math.pi)
    arms = random.randint(2, 3)
    # the pink of them in the brine: a soft swirling haze
    def haze(dd):
        for k in range(arms):
            for i in range(60):
                t = i / 59.0
                a = a0 + k * 2 * math.pi / arms + turns * t * 2 * math.pi * 0.6
                r = 8 + t * 40
                x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.85
                w = 9 - t * 4
                dd.ellipse(sc([(x - w, y - w), (x + w, y + w)]), fill=(236, 118, 112, 44))
        dd.ellipse(sc([(cx - 14, cy - 12), (cx + 14, cy + 12)]), fill=(240, 128, 116, 60))
    blurred(im, haze, 5)
    # the shrimp: tiny, curled, rust-red to pink, facing round the swirl, each with its two black eyes on stalks
    d = ImageDraw.Draw(im)
    for k in range(arms):
        for i in range(85):
            t = random.random()
            a = a0 + k * 2 * math.pi / arms + turns * t * 2 * math.pi * 0.6 + random.uniform(-0.25, 0.25)
            r = 8 + t * 40 + random.uniform(-6, 6)
            x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.85
            if not (8 < x < 120 and 8 < y < 120): continue
            hd = a + (math.pi / 2 if turns > 0 else -math.pi / 2)
            L = random.uniform(3.0, 4.4)
            col = lerp((205, 70, 60), (250, 150, 130), random.random())
            body = []
            for j in range(6):
                u = j / 5.0
                bend = 0.9 * u * u
                bx = x - math.cos(hd + bend) * L * u
                by = y - math.sin(hd + bend) * L * u
                body.append((bx, by))
            for j in range(len(body) - 1):
                w = 0.75 - 0.4 * j / 5.0
                d.line(sc([body[j], body[j + 1]]), fill=col + (235,), width=max(1, int(w * 2 * S)))
            # legs: a faint fringe
            for j in range(1, 4):
                bx, by = body[j]
                d.line(sc([(bx, by), (bx + math.cos(hd + 1.6) * 0.9, by + math.sin(hd + 1.6) * 0.9)]), fill=(250, 180, 160, 150), width=S // 2 + 1)
            for s in (-1, 1):
                ex, ey = x + math.cos(hd + s * 0.7) * 0.8, y + math.sin(hd + s * 0.7) * 0.8
                d.ellipse(sc([(ex - 0.3, ey - 0.3), (ex + 0.3, ey + 0.3)]), fill=(40, 22, 22, 230))
    # glints on the brine's skin over them
    for _ in range(14):
        x, y = random.uniform(24, 104), random.uniform(24, 104)
        d.line(sc([(x - 1.6, y), (x + 1.6, y)]), fill=(240, 245, 250, 120), width=S)
    return im


for i, s in enumerate('ABC'):
    save(flies(4130 + i), 'AlkaliFlies', 'AlkaliFlies' + s)
    save(shrimp_bloom(4140 + i), 'ShrimpBloom', 'ShrimpBloom' + s)
print('ok')
