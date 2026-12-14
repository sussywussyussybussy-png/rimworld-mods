# Round 470 of the perfect cesspit: the drowned apiary's flower beds, its lime grove and the field by the lane
# (PitPlacesD.cs, the end of ApiaryLayout).
#   BeeFlowers A/B/C   in the flower beds of the south-west quarter: what was sown for the bees, still in flower in the
#                      dark; lavender in grey-violet spikes, borage in drooping blue stars, white clover heads
#   LimeBracts A/B/C   under the limes of the south-east grove: the fallen bracts, pale green tongues each with its
#                      cluster of little round seeds, and among them, as under every lime in July, the bumblebees
#                      that fell drunk on the nectar and did not get up
#   BlownSkeps A/B/C   in the field by the south lane: straw skeps blown off their stands and rolled away, lying on
#                      their sides with the coils of straw showing and the comb hanging dark inside, one burst
#   128x128 each, drawn at 4x and brought down.
#   python art_apiaryground.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




def lavender(o, rng, x0, y0, x1, y1):
    o.line(sc([(x0, y0), (x1, y1)]), fill=(120, 136, 110, 255), width=int(1.1 * S))
    for k in range(9):
        t = 0.45 + k * 0.065
        x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
        for s in (-1, 1):
            o.ellipse(sc([(x + s * 1.4 - 1.5, y - 1.5), (x + s * 1.4 + 1.5, y + 1.5)]), fill=rng.choice(((150, 128, 196), (126, 104, 176), (170, 150, 210))) + (255,))


def borage(o, rng, cx, cy):
    for k in range(5):
        a = k * 1.2566 + rng.uniform(-0.1, 0.1)
        tip = (cx + math.cos(a) * 5, cy + math.sin(a) * 5)
        o.polygon(sc([(cx, cy), (cx + math.cos(a - 0.35) * 3, cy + math.sin(a - 0.35) * 3), tip, (cx + math.cos(a + 0.35) * 3, cy + math.sin(a + 0.35) * 3)]), fill=(84, 120, 214, 255), outline=OL)
    o.ellipse(sc([(cx - 1.4, cy - 1.4), (cx + 1.4, cy + 1.4)]), fill=(30, 26, 34, 255))


def clover(o, rng, cx, cy):
    o.ellipse(sc([(cx - 4, cy - 4), (cx + 4, cy + 4)]), fill=(226, 226, 214, 255), outline=OL)
    for k in range(10):
        a, d = rng.uniform(0, 6.28), rng.uniform(0, 3)
        x, y = cx + math.cos(a) * d, cy + math.sin(a) * d
        o.ellipse(sc([(x - 0.9, y - 0.9), (x + 0.9, y + 0.9)]), fill=(196, 190, 176, 255))


def leafy(o, rng, cx, cy, r, col):
    for k in range(7):
        a = rng.uniform(0, 6.28); rr = r * rng.uniform(0.6, 1.0)
        pts = wob(cx + math.cos(a) * rr * 0.5, cy + math.sin(a) * rr * 0.5, rr * 0.5, rr * 0.26, rng, 14, 0.1, a)
        o.polygon(sc(pts), fill=col + (255,), outline=OL)


def flowers(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    if i == 0:
        for k in range(7):
            x = 34 + k * 9 + rng.uniform(-2, 2)
            lavender(o, rng, x, 100, x + rng.uniform(-10, 10), 30 + rng.uniform(-6, 8))
    elif i == 1:
        leafy(o, rng, 62, 70, 30, (80, 110, 84))
        for k in range(9):
            borage(o, rng, 62 + rng.uniform(-28, 28), 66 + rng.uniform(-24, 24))
    else:
        leafy(o, rng, 50, 76, 22, (70, 112, 70)); leafy(o, rng, 84, 56, 20, (70, 112, 70))
        for k in range(8):
            clover(o, rng, 64 + rng.uniform(-36, 36), 66 + rng.uniform(-30, 30))
        lavender(o, rng, 30, 108, 22, 50)
    drop(lay, im, 80)
    return im


def bract(o, rng, cx, cy, a):
    L = 22
    tip = (cx + math.cos(a) * L, cy + math.sin(a) * L)
    pts = wob((cx + tip[0]) / 2, (cy + tip[1]) / 2, L * 0.5, 4.2, rng, 18, 0.06, a)
    o.polygon(sc(pts), fill=rng.choice(((196, 206, 140), (180, 192, 120), (206, 200, 150))) + (255,), outline=OL)
    o.line(sc([(cx, cy), tip]), fill=(150, 160, 100, 255), width=int(0.7 * S))
    mx, my = cx + math.cos(a) * L * 0.45, cy + math.sin(a) * L * 0.45            # the stalk off the middle of it
    b = a + 0.9
    ex, ey = mx + math.cos(b) * 10, my + math.sin(b) * 10
    o.line(sc([(mx, my), (ex, ey)]), fill=(120, 110, 70, 255), width=int(0.9 * S))
    for k in range(rng.randint(2, 4)):
        c = b + rng.uniform(-0.8, 0.8)
        x, y = ex + math.cos(c) * 4, ey + math.sin(c) * 4
        o.line(sc([(ex, ey), (x, y)]), fill=(120, 110, 70, 255), width=int(0.6 * S))
        o.ellipse(sc([(x - 2.2, y - 2.2), (x + 2.2, y + 2.2)]), fill=(150, 140, 92, 255), outline=OL)


def bumblebee(o, rng, cx, cy, a, z=1.8):
    def R(pts): return rotp([(cx + (x - cx) * z, cy + (y - cy) * z) for x, y in pts], cx, cy, a)
    for s in (-1, 1):                                                         # the wings, folded
        o.polygon(sc(R([(cx - 1, cy + s * 1), (cx - 8, cy + s * 4), (cx - 6, cy + s * 1)])), fill=(220, 226, 236, 200), outline=OL)
    o.polygon(sc(R(wob(cx - 3, cy, 5, 3.6, rng, 16, 0.04))), fill=(36, 30, 28, 255), outline=OL)
    o.polygon(sc(R([(cx - 1.5, cy - 3.4), (cx + 0.5, cy - 3.6), (cx + 0.5, cy + 3.6), (cx - 1.5, cy + 3.4)])), fill=(236, 196, 60, 255))
    o.polygon(sc(R([(cx - 7.6, cy - 2), (cx - 6.4, cy - 2.6), (cx - 6.4, cy + 2.6), (cx - 7.6, cy + 2)])), fill=(240, 236, 220, 255))
    o.polygon(sc(R(wob(cx + 1.8, cy, 2.4, 2.4, rng, 12, 0.02))), fill=(46, 40, 36, 255), outline=OL)
    for s in (-1, 1):                                                         # legs in the air
        for k in range(3):
            p0 = R([(cx - 1 + k * 1.4, cy)])[0]
            e = R([(cx - 2 + k * 2, cy + s * 5.5)])[0]
            o.line(sc([p0, e]), fill=(30, 26, 24, 255), width=int(0.7 * S))


def bracts(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    n = (6, 4, 7)[i]
    for k in range(n):
        bract(o, rng, 64 + rng.uniform(-34, 22), 64 + rng.uniform(-34, 30), rng.uniform(0, 6.28))
    for k in range((2, 1, 3)[i]):
        bumblebee(o, rng, 64 + rng.uniform(-26, 26), 64 + rng.uniform(-26, 26), rng.uniform(0, 6.28))
    drop(lay, im, 80)
    return im


STRAW, STRAWD, STRAWL = (196, 160, 92), (140, 108, 58), (224, 196, 132)


def skep(o, rng, cx, cy, r, a, burst):
    # a skep on its side, seen from above: a dome of coiled straw, the open mouth at one end, dark comb inside
    def R(pts): return rotp(pts, cx, cy, a)
    body = [(cx - r * 0.2 + math.cos(t) * r * (1.15 if math.cos(t) > 0 else 0.6), cy + math.sin(t) * r) for t in [k * 6.283 / 36 for k in range(36)]]
    o.polygon(sc(R(body)), fill=STRAW + (255,), outline=OL)
    for k in range(1, 6):                                                     # the coils
        x = cx - r * 0.6 + k * r * 0.3
        hh = r * math.sqrt(max(0.0, 1 - ((x - cx + r * 0.2) / (r * 1.15)) ** 2)) if x > cx - r * 0.2 else r
        o.line(sc(R([(x, cy - hh * 0.95), (x + 1.5, cy), (x, cy + hh * 0.95)])), fill=STRAWD + (255,), width=int(1.1 * S))
    o.polygon(sc(R([(cx - r * 0.7 + math.cos(t) * r * 0.25, cy + math.sin(t) * r * 0.9) for t in [k * 6.283 / 24 for k in range(24)]])), fill=(50, 38, 24, 255), outline=OL)   # the mouth
    for k in range(4):                                                        # comb hanging in it
        y = cy - r * 0.6 + k * r * 0.4
        o.line(sc(R([(cx - r * 0.7, y), (cx - r * 0.62, y + r * 0.2)])), fill=(150, 104, 40, 255), width=int(1.6 * S))
    if burst:
        hole = wob(cx + r * 0.4, cy - r * 0.3, r * 0.26, r * 0.2, rng, 14, 0.3)
        o.polygon(sc(R(hole)), fill=(60, 44, 26, 255))
        for hx, hy in hole[::2]:                                              # broken straw round the hole
            o.line(sc(R([(hx, hy), (hx + rng.uniform(-3, 3), hy + rng.uniform(-3, 3))])), fill=STRAWL + (255,), width=int(0.8 * S))
        for k in range(6):
            x, y = cx + r * rng.uniform(0.6, 1.4), cy + r * rng.uniform(-1.2, 0.2)
            o.line(sc(R([(x, y), (x + rng.uniform(-6, 6), y + rng.uniform(-4, 4))])), fill=STRAWL + (255,), width=int(0.8 * S))


def skeps(i, seed):
    rng = random.Random(seed)
    im = new()
    lay = new(); o = ImageDraw.Draw(lay)
    if i == 0: skep(o, rng, 64, 64, 24, 0.4, False)
    elif i == 1:
        skep(o, rng, 50, 50, 20, 2.6, False); skep(o, rng, 84, 86, 18, -0.6, True)
    else:
        skep(o, rng, 66, 62, 22, 1.4, True)
        for k in range(8):                                                    # loose straw
            x, y = rng.uniform(24, 104), rng.uniform(80, 112)
            o.line(sc([(x, y), (x + rng.uniform(-8, 8), y + rng.uniform(-3, 3))]), fill=STRAWL + (255,), width=int(0.8 * S))
    drop(lay, im, 90)
    return im


for i, L in enumerate('ABC'):
    save(flowers(i, 4700 + i), 'BeeFlowers', 'BeeFlowers' + L)
    save(bracts(i, 47000 + i), 'LimeBracts', 'LimeBracts' + L)
    save(skeps(i, 470000 + i), 'BlownSkeps', 'BlownSkeps' + L)
