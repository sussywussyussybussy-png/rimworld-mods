# Round 473 of the perfect cesspit: the drowned ropewalk's yard, the yard's ends and the ground behind the cottages
# (PitPlacesD.cs, the end of RopewalkLayout).
#   PracticeKnots A/B/C  on the yard round the hole: the apprentices' knots, tied on short ends of rope and dropped where
#                        they were shown to the foreman; a monkey's fist, a figure of eight, a Turk's head, a bowline
#   LayingTops A/B/C     out at the ends of the yard: old laying tops thrown aside, the grooved wooden cones the strands
#                        ran in to be laid into rope, split or worn through, one still with its handles
#   WildHemp A/B/C       past the last of the cottage gardens: hemp gone wild out of the seed the carts dropped, tall
#                        stems with hands of seven narrow leaves, gone to seed at the top
#   128x128 each, drawn at 4x and brought down.
#   python art_ropeyard.py "<staged Textures>/OpenSeas/Cesspit/Features"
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


def drop(lay, im, a=70):
    alpha = lay.split()[3].filter(ImageFilter.GaussianBlur(1.2 * S))
    sh = Image.new('RGBA', (W, W), (0, 0, 0, 0)); sh.putalpha(alpha.point(lambda v: v * a // 255))
    sh = ImageChops.offset(sh, int(1 * S), int(1.5 * S))
    im.alpha_composite(sh); im.alpha_composite(lay)


def wob(cx, cy, rx, ry, rng, n=28, w=0.12, rot=0.0):
    pts = []
    for i in range(n):
        a = i * 6.283 / n
        k = 1 + rng.uniform(-w, w)
        x, y = math.cos(a) * rx * k, math.sin(a) * ry * k
        pts.append((cx + x * math.cos(rot) - y * math.sin(rot), cy + x * math.sin(rot) + y * math.cos(rot)))
    return pts


def rotp(pts, cx, cy, a):
    ca, sa = math.cos(a), math.sin(a)
    return [(cx + (x - cx) * ca - (y - cy) * sa, cy + (x - cx) * sa + (y - cy) * ca) for x, y in pts]




ROPE, ROPED, ROPEL = (196, 168, 112), (140, 116, 72), (224, 204, 156)


def rope_line(o, pts, w=3.2):
    o.line(sc(pts), fill=OL, width=int((w + 1.2) * S), joint='curve')
    o.line(sc(pts), fill=ROPE + (255,), width=int(w * S), joint='curve')
    for k in range(0, len(pts) - 1):                                         # the lay of it, little slants along
        (x0, y0), (x1, y1) = pts[k], pts[k + 1]
        a = math.atan2(y1 - y0, x1 - x0)
        L = math.hypot(x1 - x0, y1 - y0)
        n = max(1, int(L / 2.6))
        for j in range(n):
            t = j / n; x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
            o.line(sc([(x - math.cos(a + 0.9) * w * 0.45, y - math.sin(a + 0.9) * w * 0.45), (x + math.cos(a + 0.9) * w * 0.45, y + math.sin(a + 0.9) * w * 0.45)]), fill=ROPED + (255,), width=max(1, int(0.5 * S)))


def end(o, x, y):
    for k in range(5):
        a = k * 1.25
        o.line(sc([(x, y), (x + math.cos(a) * 3, y + math.sin(a) * 3)]), fill=ROPEL + (255,), width=max(1, int(0.5 * S)))


def monkeys_fist(o, rng, cx, cy):
    rope_line(o, spline([(cx - 40, cy + 26), (cx - 24, cy + 12), (cx - 10, cy + 6)], 8))
    o.ellipse(sc([(cx - 12, cy - 12), (cx + 12, cy + 12)]), fill=ROPE + (255,), outline=OL)
    for k in range(3):                                                        # three turns each way
        o.arc(sc([(cx - 12, cy - 12 + k * 7), (cx + 12, cy - 4 + k * 7)]), 180, 360, fill=ROPED + (255,), width=int(1.3 * S))
        o.arc(sc([(cx - 12 + k * 7, cy - 12), (cx - 4 + k * 7, cy + 12)]), 90, 270, fill=ROPED + (255,), width=int(1.3 * S))
    end(o, cx - 40, cy + 26)


def eight(o, rng, cx, cy):
    pts = spline([(cx - 44, cy + 6), (cx - 20, cy + 6), (cx - 6, cy - 10), (cx + 8, cy - 14), (cx + 12, cy), (cx, cy + 12), (cx - 12, cy), (cx - 4, cy - 14), (cx + 10, cy - 4), (cx + 22, cy + 8), (cx + 44, cy + 4)], 6)
    rope_line(o, pts)
    end(o, cx - 44, cy + 6); end(o, cx + 44, cy + 4)


def turks_head(o, rng, cx, cy):
    rope_line(o, spline([(cx - 46, cy - 18), (cx - 20, cy - 4), (cx + 20, cy + 4), (cx + 46, cy + 18)], 8), 3.6)
    for k in range(3):                                                        # the woven ring round the rope
        r = 9
        o.ellipse(sc([(cx - r, cy - r + 1), (cx + r, cy + r - 1)]), outline=OL, width=int(3.4 * S))
        o.ellipse(sc([(cx - r, cy - r + 1), (cx + r, cy + r - 1)]), outline=ROPEL + (255,), width=int(2.2 * S))
        cx += 1
    for k in range(6):
        a = k * 1.047
        o.line(sc([(cx - 1 + math.cos(a) * 9, cy + math.sin(a) * 8), (cx - 1 + math.cos(a + 0.5) * 9, cy + math.sin(a + 0.5) * 8)]), fill=ROPED + (255,), width=int(1.2 * S))
    end(o, cx - 47, cy - 18); end(o, cx + 45, cy + 18)


def bowline(o, rng, cx, cy):
    loop = [(cx + 16 * math.cos(t), cy - 6 + 14 * math.sin(t)) for t in [k * 6.283 / 20 for k in range(21)]]
    rope_line(o, loop)
    rope_line(o, spline([(cx - 4, cy + 8), (cx - 8, cy + 22), (cx - 18, cy + 40)], 6))
    rope_line(o, spline([(cx + 4, cy + 8), (cx + 2, cy + 18)], 4), 3.0)
    end(o, cx - 18, cy + 40); end(o, cx + 2, cy + 18)


def knots(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    if i == 0: monkeys_fist(o, rng, 72, 58)
    elif i == 1: eight(o, rng, 64, 50); bowline(o, rng, 48, 84)
    else: turks_head(o, rng, 64, 64)
    drop(lay, im, 80)
    return im


WOOD, WOODD, WOODL = (150, 110, 70), (100, 70, 44), (186, 146, 100)


def top(o, rng, cx, cy, a, split, handles):
    L, R0, R1 = 40, 16, 5
    def P(t, s): return (cx + math.cos(a) * L * (t - 0.5) - math.sin(a) * (R0 + (R1 - R0) * t) * s, cy + math.sin(a) * L * (t - 0.5) + math.cos(a) * (R0 + (R1 - R0) * t) * s)
    body = [P(t / 12, -1) for t in range(13)] + [P(1 - t / 12, 1) for t in range(13)]
    o.polygon(sc(body), fill=WOOD + (255,), outline=OL)
    for s in (-0.5, 0.0, 0.5):                                                 # the grooves the strands ran in
        o.line(sc([P(t / 10, s) for t in range(11)]), fill=WOODD + (255,), width=int(1.6 * S))
    o.line(sc([P(t / 10, -0.85) for t in range(11)]), fill=WOODL + (255,), width=int(0.7 * S))
    if split:
        o.line(sc([P(0.1, 0.25), P(0.45, 0.1), P(0.7, 0.3)]), fill=(40, 28, 18, 255), width=int(1.2 * S))
    if handles:
        for s in (-1, 1):
            x, y = P(0.35, s * 1.0)
            ex, ey = x - math.sin(a) * s * 16, y + math.cos(a) * s * 16
            o.line(sc([(x, y), (ex, ey)]), fill=OL, width=int(4.2 * S))
            o.line(sc([(x, y), (ex, ey)]), fill=WOODL + (255,), width=int(3 * S))


def tops(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    if i == 0: top(o, rng, 64, 64, 0.5, False, True)
    elif i == 1: top(o, rng, 52, 52, -0.4, True, False); top(o, rng, 82, 86, 2.4, False, False)
    else: top(o, rng, 64, 66, 1.9, True, True)
    drop(lay, im, 90)
    return im


def hemp_plant(o, rng, x0, y0, x1, y1):
    o.line(sc([(x0, y0), (x1, y1)]), fill=(96, 116, 64, 255), width=int(1.6 * S))
    for k in range(2):                                                        # hands of leaves up the stem
        t = 0.3 + k * 0.32
        x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
        base = math.atan2(y1 - y0, x1 - x0) + (1.6 if k % 2 else -1.6)
        for j in range(7):
            a = base + (j - 3) * 0.46
            L = (27 - abs(j - 3) * 5.0) * rng.uniform(0.9, 1.1)
            tip = (x + math.cos(a) * L, y + math.sin(a) * L)
            mid = ((x + tip[0]) / 2, (y + tip[1]) / 2)
            o.polygon(sc([(x, y), (mid[0] + math.cos(a + 1.57) * 2.2, mid[1] + math.sin(a + 1.57) * 2.2), tip, (mid[0] - math.cos(a + 1.57) * 2.2, mid[1] - math.sin(a + 1.57) * 2.2)]), fill=rng.choice(((92, 130, 64), (110, 142, 72), (80, 112, 56))) + (255,), outline=OL)
    for k in range(22):                                                       # gone to seed at the top
        x, y = x1 + rng.uniform(-5, 5), y1 + rng.uniform(-8, 4)
        o.ellipse(sc([(x - 1.6, y - 1.6), (x + 1.6, y + 1.6)]), fill=rng.choice(((150, 140, 90), (170, 156, 100))) + (255,))


def hemp(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    n = (2, 2, 1)[i]
    for k in range(n):
        x = (64 if n == 1 else 44 + k * 40) + rng.uniform(-4, 4)
        hemp_plant(o, rng, x, 110, x + rng.uniform(-14, 14), 22 + rng.uniform(0, 16))
    drop(lay, im, 80)
    return im


for i, L in enumerate('ABC'):
    save(knots(i, 4730 + i), 'PracticeKnots', 'PracticeKnots' + L)
    save(tops(i, 47300 + i), 'LayingTops', 'LayingTops' + L)
    save(hemp(i, 473000 + i), 'WildHemp', 'WildHemp' + L)
