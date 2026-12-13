# Round 428 of the perfect cesspit: the blazing reef's bare ground (PitPlacesG.cs, the end of ReefLayout).
#   CoralRubble A/B/C  on the lagoon's grey shingle, the rubble of storms: broken fingers of staghorn and branch coral,
#                      bleached white or faded pink, lying crossed every way, a little live coral starting on one
#   SeaFans A/B/C      in the grooves out past the crest, gorgonian sea fans standing up out of the floor across the
#                      current: flat lace fans of purple, red or gold, a dark stalk at the foot, a little cowrie on one
#   ConchTrails A/B/C  on the lagoon's white silt drifts, queen conchs ploughing along: heavy spired shells, knobbed
#                      and tawny, the great flared lip turned up pink, each at the end of the furrow it has dragged
#   128x128 each, drawn at 4x and brought down.
#   python art_reeffloor.py "<staged Textures>/OpenSeas/Cesspit/Features"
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



INK = (30, 24, 24, 255)


def branch(d, rnd, x, y, a, L, w, col, dark, depth=0):
    # a finger of branching coral, forking once or twice, its tip rounded
    pts = [(x, y)]
    cx, cy, ca = x, y, a
    n = 5
    for k in range(n):
        ca += rnd.uniform(-0.25, 0.25)
        cx += math.cos(ca) * L / n; cy += math.sin(ca) * L / n
        pts.append((cx, cy))
    for k in range(len(pts) - 1):
        ww = w * (1 - k / (len(pts) + 1.0) * 0.4)
        d.line(sc([pts[k], pts[k + 1]]), fill=dark, width=int((ww + 1.0) * S))
    for k in range(len(pts) - 1):
        ww = w * (1 - k / (len(pts) + 1.0) * 0.4)
        d.line(sc([pts[k], pts[k + 1]]), fill=col, width=int(ww * S))
        d.ellipse(sc([(pts[k][0] - ww / 2, pts[k][1] - ww / 2), (pts[k][0] + ww / 2, pts[k][1] + ww / 2)]), fill=col)
    tx, ty = pts[-1]; ww = w * 0.62
    d.ellipse(sc([(tx - ww / 2, ty - ww / 2), (tx + ww / 2, ty + ww / 2)]), fill=col)
    # the little cups of the polyps along it, as dots
    for k in range(1, len(pts)):
        px, py = pts[k]
        d.ellipse(sc([(px - 0.5, py - 0.5), (px + 0.5, py + 0.5)]), fill=dark[:3] + (90,))
    if depth < 1 and L > 10:
        for _ in range(rnd.randint(1, 2)):
            j = rnd.randint(2, n - 1)
            branch(d, rnd, pts[j][0], pts[j][1], ca + rnd.choice([-1, 1]) * rnd.uniform(0.5, 0.9), L * 0.45, w * 0.75, col, dark, depth + 1)


def rubble(seed):
    rnd = random.Random(seed)
    im = new()
    cx, cy = 64 + rnd.uniform(-6, 6), 64 + rnd.uniform(-6, 6)
    pieces = []
    for _ in range(rnd.randint(9, 13)):
        a = rnd.uniform(0, 2 * math.pi); r = abs(rnd.gauss(0, 20))
        pieces.append((cx + math.cos(a) * r, cy + math.sin(a) * r * 0.85, rnd.uniform(0, 2 * math.pi), rnd.uniform(14, 28)))
    blurred(im, lambda d: [d.ellipse(sc([(x - L * 0.6, y - L * 0.35), (x + L * 0.6, y + L * 0.35)]), fill=(0, 0, 0, 60)) for x, y, a, L in pieces], 3)
    d = ImageDraw.Draw(im)
    for i, (x, y, a, L) in enumerate(pieces):
        bleached = rnd.random() < 0.65
        col = rnd.choice([(236, 232, 220, 255), (244, 240, 230, 255), (222, 216, 200, 255)]) if bleached else rnd.choice([(230, 170, 168, 255), (214, 150, 140, 255), (236, 190, 176, 255)])
        dark = (150, 144, 130, 255) if bleached else (150, 96, 92, 255)
        sx, sy = x - math.cos(a) * L / 2, y - math.sin(a) * L / 2
        branch(d, rnd, sx, sy, a, L, rnd.uniform(3.0, 4.4), col, dark)
        # the broken end, a raw pale stub
        d.ellipse(sc([(sx - 1.6, sy - 1.6), (sx + 1.6, sy + 1.6)]), fill=(250, 248, 240, 255), outline=dark, width=max(1, int(0.5 * S)))
    # live coral starting again on one piece: a little crust of yellow-green polyps
    x, y, a, L = pieces[0]
    for _ in range(10):
        u = rnd.uniform(-L * 0.3, L * 0.3)
        px, py = x + math.cos(a) * u + rnd.gauss(0, 1), y + math.sin(a) * u + rnd.gauss(0, 1)
        d.ellipse(sc([(px - 1.1, py - 1.1), (px + 1.1, py + 1.1)]), fill=(190, 214, 90, 255))
    return im


def fan(seed):
    rnd = random.Random(seed)
    im = new()
    pal = [((150, 60, 170), (90, 30, 110)), ((200, 60, 60), (120, 30, 30)), ((226, 176, 60), (140, 100, 30))]
    fans = []
    for k in range(rnd.randint(2, 3)):
        col, dark = pal[(seed + k) % 3] if k else pal[seed % 3]
        fx, fy = 64 + (k - 1) * 30 + rnd.uniform(-6, 6), 92 + rnd.uniform(-8, 8)
        fans.append((fx, fy, col, dark, rnd.uniform(34, 46), rnd.uniform(-0.3, 0.3)))
    fans.sort(key=lambda f: f[1])
    for fx, fy, col, dark, H, tilt in fans:
        shadow(im, fx + 6, fy + 2, H * 0.45, 4, 90)
        lace = new(); ld = ImageDraw.Draw(lace)
        # ribs spreading from the stalk's top across a wide arc, wavering, each forking once; then the mesh between
        # them in rings, the lace of it
        a0 = -math.pi / 2 + tilt
        sx, sy = fx + math.cos(a0) * 7, fy + math.sin(a0) * 7
        nrib = rnd.randint(11, 15)
        ribs = []
        for k in range(nrib):
            a = a0 + (k / (nrib - 1.0) - 0.5) * rnd.uniform(1.9, 2.3)
            R = H * rnd.uniform(0.78, 1.0) * (1 - abs(k / (nrib - 1.0) - 0.5) * 0.5)
            pts = []
            for t in range(9):
                r = R * t / 8.0
                aa = a + math.sin(t * 1.3 + k) * 0.05
                pts.append((sx + math.cos(aa) * r, sy + math.sin(aa) * r * 0.92))
            ribs.append(pts)
        for k, pts in enumerate(ribs):
            for t in range(len(pts) - 1):
                ld.line(sc([pts[t], pts[t + 1]]), fill=col + (255,), width=max(1, int((2.4 - t * 0.2) * S)))
        for t in range(2, 9):
            for k in range(len(ribs) - 1):
                if rnd.random() < 0.85:
                    p0 = ribs[k][t]; p1 = ribs[k + 1][min(8, t + rnd.choice([-1, 0, 0, 1]))]
                    ld.line(sc([p0, p1]), fill=col + (230,), width=max(1, int(0.9 * S)))
        tips = [r[-1] for r in ribs]
        lace_dark = Image.new('RGBA', lace.size, dark + (0,)); lace_dark.putalpha(lace.split()[3].filter(ImageFilter.MaxFilter(5)))
        im.alpha_composite(lace_dark)
        im.alpha_composite(lace)
        d = ImageDraw.Draw(im)
        d.line(sc([(fx, fy), (sx, sy)]), fill=(40, 30, 36, 255), width=int(3.2 * S))
        d.ellipse(sc([(fx - 4, fy - 2), (fx + 4, fy + 3)]), fill=(60, 50, 50, 255))     # the holdfast
        # polyps along the edge, tiny pale dots
        for x, y in tips[::2]:
            d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(255, 240, 240, 220))
    # a flamingo-tongue cowrie on the first fan
    fx, fy = fans[0][0], fans[0][1] - fans[0][4] * 0.45
    d = ImageDraw.Draw(im)
    d.ellipse(sc([(fx - 3, fy - 2), (fx + 3, fy + 2)]), fill=(250, 214, 150, 255), outline=(60, 40, 20, 255), width=max(1, int(0.5 * S)))
    for k in range(3): d.ellipse(sc([(fx - 2 + k * 1.6, fy - 0.6), (fx - 1 + k * 1.6, fy + 0.6)]), fill=(30, 20, 10, 255))
    return im


def conchs(seed):
    rnd = random.Random(seed)
    im = new()
    placed = []
    for k in range(rnd.randint(1, 2) + (seed % 2)):
        for _ in range(40):
            x, y = 64 + rnd.uniform(-26, 26), 64 + rnd.uniform(-26, 26)
            if all((x - a2) ** 2 + (y - b2) ** 2 > 40 ** 2 for a2, b2 in placed): break
        placed.append((x, y))
        a = rnd.uniform(0, 2 * math.pi)
        # the trail behind it: a winding double furrow, darker at its walls
        trail = [(x, y)]
        ca = a + math.pi
        for t in range(14):
            ca += rnd.uniform(-0.3, 0.3)
            trail.append((trail[-1][0] + math.cos(ca) * 4.5, trail[-1][1] + math.sin(ca) * 4.5))
        tr = spline(trail, 4)
        blurred(im, lambda d: [d.line(sc(tr), fill=(90, 80, 60, 70), width=int(7 * S))], 1.2)
        blurred(im, lambda d: [d.line(sc(tr), fill=(255, 250, 236, 60), width=int(3 * S))], 1.0)
        shadow(im, x + 2, y + 2, 17, 12, 110)
        d = ImageDraw.Draw(im)
        ca_, sa_ = math.cos(a), math.sin(a)
        K = 1.35
        def P(u, v): return (x + K * (u * ca_ - v * sa_), y + K * (u * sa_ + v * ca_))
        # the body whorl, the spire behind it with its knobs, then the flared lip on one side
        body = [P(u, v) for u, v in [(-12, 0), (-6, -7), (4, -8), (12, -3), (13, 2), (6, 7), (-6, 6)]]
        lip = [P(u, v) for u, v in [(-4, 4), (4, 6), (13, 3), (15, 10), (6, 15), (-6, 12)]]
        d.polygon(sc(spline(lip + [lip[0]], 4)), fill=(240, 160, 150, 255), outline=(150, 80, 70, 255))
        d.polygon(sc(spline([P(-2, 7), (P(6, 8)), P(10, 9), P(4, 12), P(-3, 10), P(-2, 7)], 4)), fill=(252, 206, 186, 255))
        d.polygon(sc(spline(body + [body[0]], 4)), fill=(206, 160, 104, 255), outline=(110, 76, 44, 255))
        # the shoulder knobs along the top of the body whorl
        for k2 in range(6):
            kx, ky = P(-4 + k2 * 3.2, -6.2 + abs(k2 - 2.5) * 0.5)
            d.ellipse(sc([(kx - 1.7, ky - 1.7), (kx + 1.7, ky + 1.7)]), fill=(232, 200, 150, 255), outline=(120, 84, 48, 255))
        # a few faint growth lines along the whorl
        for k2 in range(3):
            d.line(sc(spline([P(-8, -3 + k2 * 3), P(2, -4 + k2 * 3.4), P(11, -1 + k2 * 2)], 4)), fill=(170, 124, 76, 200), width=max(1, int(0.7 * S)))
        # the spire at the back, seen from above: a coil of knobbed whorls narrowing to a point
        spx, spy = P(-9, -1)
        d.ellipse(sc([(spx - 6.5 * K, spy - 6.5 * K), (spx + 6.5 * K, spy + 6.5 * K)]), fill=(214, 172, 116, 255), outline=(110, 76, 44, 255), width=max(1, int(0.8 * S)))
        coil = []
        for t in range(60):
            th = t * 0.28; r = 6.0 * K * (1 - t / 62.0)
            coil.append((spx + math.cos(th + a) * r, spy + math.sin(th + a) * r))
        d.line(sc(coil), fill=(120, 84, 48, 255), width=max(1, int(0.8 * S)))
        for t in range(0, 40, 5):
            kx, ky = coil[t]
            d.ellipse(sc([(kx - 1.0, ky - 1.0), (kx + 1.0, ky + 1.0)]), fill=(240, 214, 170, 255))
        # the eye stalk peeping out from under the lip
        ex, ey = P(14, 4)
        d.line(sc([P(10, 4), (ex, ey)]), fill=(120, 110, 60, 255), width=int(1.2 * S))
        d.ellipse(sc([(ex - 1.4, ey - 1.4), (ex + 1.4, ey + 1.4)]), fill=(240, 210, 60, 255), outline=(30, 30, 10, 255))
    return im


for i, L in enumerate('ABC'):
    save(rubble(4280 + i), 'CoralRubble', 'CoralRubble' + L)
    save(fan(4283 + i), 'SeaFans', 'SeaFans' + L)
    save(conchs(4286 + i), 'ConchTrails', 'ConchTrails' + L)
print('ok')
