# Round 417 of the perfect cesspit: the drowned fairground's litter (PitPlaces2.cs, the end of FairLayout).
#   TicketStubs A/B/C    on the fairground floor: torn ticket stubs, red, yellow, blue, ADMIT ONE, a few to a dozen,
#                        trodden flat, the torn edge ragged
#   PopcornSpill A/B/C   on the fairground floor: a red and white striped paper bag dropped on its side, the popcorn
#                        spilled out of it in a fan, mostly gone grey and soft, a few pieces still white
#   LostBalloon A/B/C    on the grey silt: a balloon gone soft and wrinkled lying flat at the end of its string, red,
#                        yellow or blue, a face drawn on it that has slid
#   128x128 each, drawn at 4x and brought down.
#   python art_fairlitter.py "<staged Textures>/OpenSeas/Cesspit/Features"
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



INK = (40, 30, 26, 255)
TICKET = [((196, 50, 44), (150, 30, 28)), ((222, 186, 70), (170, 136, 40)), ((70, 120, 186), (44, 84, 140)), ((226, 140, 60), (176, 100, 36))]


def stub(im, x, y, a, rnd):
    col, dark = TICKET[rnd.randrange(len(TICKET))]
    col = lerp(col, (150, 140, 120), rnd.uniform(0.15, 0.4))            # gone dull in the water
    w, h = rnd.uniform(22, 27), rnd.uniform(11, 14)
    ca, sa = math.cos(a), math.sin(a)
    R = lambda px, py: (x + px * ca - py * sa, y + px * sa + py * ca)
    # the torn end: a ragged edge on the right
    pts = [R(-w / 2, -h / 2)]
    n = 6
    for k in range(n + 1):
        t = k / n
        pts.append(R(w / 2 + rnd.uniform(-1.4, 1.2), -h / 2 + h * t))
    pts.append(R(-w / 2, h / 2))
    shadow(im, x, y, w / 2, h / 2, 70)
    d = ImageDraw.Draw(im)
    d.polygon(sc(pts), fill=col + (255,), outline=INK)
    # a border line and a block of print
    inner = [R(-w / 2 + 1.6, -h / 2 + 1.6), R(w / 2 - 2.2, -h / 2 + 1.6), R(w / 2 - 2.2, h / 2 - 1.6), R(-w / 2 + 1.6, h / 2 - 1.6)]
    d.line(sc(inner + [inner[0]]), fill=dark + (255,), width=max(1, int(0.5 * S)))
    for k, (ww, yy) in enumerate([(w * 0.5, -h * 0.18), (w * 0.33, h * 0.16)]):
        d.line(sc([R(-w / 2 + 3, yy), R(-w / 2 + 3 + ww, yy)]), fill=dark + (255,), width=int(1.1 * S))
    ox, oy = R(w / 2 - 4.5, 0)
    d.ellipse(sc([(ox - 0.6, oy - 0.6), (ox + 0.6, oy + 0.6)]), fill=dark + (255,))
    # a thumbprint, sometimes
    if rnd.random() < 0.25:
        cx_, cy_ = R(-2, 0)
        for r in (1.2, 2.0, 2.8):
            d.ellipse(sc([(cx_ - r, cy_ - r * 1.2), (cx_ + r, cy_ + r * 1.2)]), outline=dark + (120,), width=max(1, int(0.3 * S)))


def stubs(seed):
    rnd = random.Random(seed)
    im = new()
    n = rnd.randint(6, 10)
    cx, cy = 64 + rnd.uniform(-8, 8), 64 + rnd.uniform(-8, 8)
    for _ in range(n):
        r = abs(rnd.gauss(0, 26)); a = rnd.uniform(0, 2 * math.pi)
        x, y = cx + math.cos(a) * r, cy + math.sin(a) * r * 0.8
        if not (20 < x < 108 and 20 < y < 108): continue
        stub(im, x, y, rnd.uniform(0, math.pi), rnd)
    return im


def kernel(d, x, y, r, col, rnd):
    pts = []
    for k in range(7):
        a = k / 7 * 2 * math.pi + rnd.uniform(-0.2, 0.2)
        rr = r * rnd.uniform(0.7, 1.15)
        pts.append((x + math.cos(a) * rr, y + math.sin(a) * rr))
    d.polygon(sc(pts), fill=col + (255,), outline=(70, 64, 56, 255))
    if rnd.random() < 0.5: d.ellipse(sc([(x - 0.6, y - 0.6), (x + 0.6, y + 0.6)]), fill=(196, 150, 70, 255))


def popcorn(seed):
    rnd = random.Random(seed)
    im = new()
    a = rnd.uniform(0, 2 * math.pi)
    bx, by = 64 - math.cos(a) * 30, 64 - math.sin(a) * 30           # the bag's bottom, the mouth toward the middle
    L, Wd = 42, 28
    ca, sa = math.cos(a), math.sin(a)
    R = lambda px, py: (bx + px * ca - py * sa, by + px * sa + py * ca)
    shadow(im, *R(L / 2, 0), L / 2 + 2, Wd / 2)
    # the spill first, in a fan out of the mouth
    d = ImageDraw.Draw(im)
    for _ in range(90):
        t = rnd.uniform(-0.75, 0.75); r = L + abs(rnd.gauss(5, 14))
        x, y = R(r * math.cos(t), r * math.sin(t) * 1.1)
        if not (10 < x < 118 and 10 < y < 118): continue
        col = (236, 230, 206) if rnd.random() < 0.22 else lerp((150, 146, 130), (186, 178, 156), rnd.random())
        kernel(d, x, y, rnd.uniform(2.8, 4.0), col, rnd)
    # the bag lying on its side: a slightly flared box, red and white stripes running along it
    bag = [R(0, -Wd / 2 + 2), R(L, -Wd / 2 - 1), R(L, Wd / 2 + 1), R(0, Wd / 2 - 2)]
    d.polygon(sc(bag), fill=(232, 224, 206, 255))
    for k in range(5):
        if k % 2: continue
        y0, y1 = -Wd / 2 + k * Wd / 5, -Wd / 2 + (k + 1) * Wd / 5
        f = lambda px, py: R(px, py * (1 + 0.15 * px / L))
        d.polygon(sc([f(0, y0 * 0.85), f(L, y0), f(L, y1), f(0, y1 * 0.85)]), fill=(184, 52, 48, 255))
    d.polygon(sc(bag), outline=INK, width=int(0.9 * S))
    # the open mouth, crumpled, and a few kernels still in it
    d.line(sc([R(L, -Wd / 2 - 1), R(L + 2, -2), R(L - 1, 2), R(L + 1, Wd / 2 + 1)]), fill=INK, width=int(0.9 * S))
    for _ in range(4):
        x, y = R(L - rnd.uniform(1, 5), rnd.uniform(-Wd / 3, Wd / 3))
        kernel(d, x, y, 3.2, (200, 192, 168), rnd)
    return im


BALLOON = [((200, 52, 56), (140, 30, 36)), ((226, 196, 70), (170, 140, 40)), ((70, 120, 200), (42, 80, 150))]


def balloon(seed):
    rnd = random.Random(seed)
    im = new()
    col, dark = BALLOON[seed % 3]
    a = rnd.uniform(0, 2 * math.pi)
    cx, cy = 64 + math.cos(a) * 12, 64 + math.sin(a) * 12
    # the string, wandering away across the silt
    pts = [(cx - math.cos(a) * 30, cy - math.sin(a) * 30)]
    for k in range(5):
        b = a + math.pi + rnd.uniform(-0.9, 0.9)
        x, y = pts[-1]
        pts.append((x + math.cos(b) * 10, y + math.sin(b) * 10))
    pts = [(min(118, max(10, x)), min(118, max(10, y))) for x, y in pts]
    d = ImageDraw.Draw(im)
    d.line(sc(spline(pts, 8)), fill=(70, 66, 60, 255), width=int(1.6 * S), joint='curve')
    d.line(sc(spline(pts, 8)), fill=(214, 206, 190, 255), width=int(0.8 * S), joint='curve')
    # the balloon: a soft, wrinkled, flattened oval, the knot at the string end
    shadow(im, cx, cy, 30, 22, 90)
    d = ImageDraw.Draw(im)
    outline = []
    for k in range(40):
        t = k / 40 * 2 * math.pi
        rr = 1 + 0.08 * math.sin(t * 5 + seed) + rnd.uniform(-0.03, 0.03)
        px, py = math.cos(t) * 30 * rr, math.sin(t) * 22 * rr
        outline.append((cx + px * math.cos(a) - py * math.sin(a), cy + px * math.sin(a) + py * math.cos(a)))
    d.polygon(sc(outline), fill=col + (255,), outline=INK)
    R = lambda px, py: (cx + px * math.cos(a) - py * math.sin(a), cy + px * math.sin(a) + py * math.cos(a))
    for k in range(5):                                                   # wrinkles
        y0 = rnd.uniform(-15, 15)
        d.line(sc(spline([R(rnd.uniform(-22, -10), y0), R(0, y0 + rnd.uniform(-4, 4)), R(rnd.uniform(10, 22), y0 + rnd.uniform(-3, 3))], 6)), fill=dark + (255,), width=max(1, int(0.8 * S)))
    qx, qy = R(-11, -9)
    d.ellipse(sc([(qx - 4, qy - 3), (qx + 4, qy + 3)]), fill=lerp(col, (255, 255, 255), 0.45) + (200,))      # a shine, still
    # the slid face: two dot eyes and a smile, gone lopsided
    fx, fy = rnd.uniform(-2, 4), rnd.uniform(-2, 2)
    for ex in (-5, 4):
        qx, qy = R(fx + 3, fy + ex)
        d.ellipse(sc([(qx - 1.5, qy - 1.5), (qx + 1.5, qy + 1.5)]), fill=INK)
    d.line(sc(spline([R(fx - 6, fy - 6), R(fx - 9, fy + 1), R(fx - 6, fy + 7)], 6)), fill=INK, width=int(1.2 * S))
    # the knot
    k0 = R(-30, 0)
    d.polygon(sc([k0, R(-34, -3), R(-34, 3)]), fill=dark + (255,), outline=INK)
    return im


for i, L in enumerate('ABC'):
    save(stubs(4170 + i), 'TicketStubs', 'TicketStubs' + L)
    save(popcorn(4173 + i), 'PopcornSpill', 'PopcornSpill' + L)
    save(balloon(4176 + i), 'LostBalloon', 'LostBalloon' + L)
print('ok')
