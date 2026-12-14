# Round 482 of the perfect cesspit: the black maw's lanes (PitPlacesH.cs, the end of MawLayout).
#   TasteBuds A/B/C        far out in the wide lanes: clusters of papillae, pale pink, the size of a thumb, standing up
#                          out of the black like a field of little mushrooms, each with a pore in its cap, a blush of
#                          pink in the floor round them
#   PickedSkeletons A/B/C  nearer the throat: fish skeletons picked clean, spine and skull, ribs in fans, the tail's rays,
#                          white on the black, a drift of silver scales round each
#   128x128 each, drawn at 4x and brought down.
#   python art_mawlanes.py "<staged Textures>/OpenSeas/Cesspit/Features"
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




def darker(c, k=40): return tuple(max(0, min(255, v - k)) for v in c[:3]) + (255,)


PINK, PINKL, PINKD = (226, 150, 160), (250, 200, 204), (160, 84, 100)
BONE, BONED = (238, 232, 214), (176, 168, 150)


def buds(seed):
    rng = random.Random(seed)
    im = new()
    blush = new(); bd = ImageDraw.Draw(blush)
    bd.polygon(sc(wob(64, 66, 44, 36, rng, 26, 0.18)), fill=(150, 70, 90, 110))
    im.alpha_composite(blush.filter(ImageFilter.GaussianBlur(6 * S)))
    pts = []
    for t in range(400):
        if len(pts) >= rng.randint(16, 26): break
        a = rng.uniform(0, 6.283); r = 40 * math.sqrt(rng.random())
        x, y = 64 + math.cos(a) * r, 66 + math.sin(a) * r * 0.8
        if all((x - u) ** 2 + (y - v) ** 2 > 64 for u, v, _ in pts): pts.append((x, y, rng.uniform(3.8, 6.2)))
    pts.sort(key=lambda q: q[1])
    lay = new(); d = ImageDraw.Draw(lay)
    for x, y, r in pts:                                                                          # each papilla: a stalk and a cap
        d.ellipse(sc([(x - r * 1.1, y + r * 0.2), (x + r * 1.1, y + r * 1.2)]), fill=(20, 12, 16, 90))
        d.rectangle(sc([(x - r * 0.45, y), (x + r * 0.45, y + r * 0.9)]), fill=darker(PINK, 30), outline=OL)
        d.ellipse(sc([(x - r, y - r * 0.75), (x + r, y + r * 0.55)]), fill=PINK + (255,), outline=OL, width=int(1.0 * S))
        d.arc(sc([(x - r * 0.8, y - r * 0.65), (x + r * 0.6, y + r * 0.2)]), 190, 280, fill=PINKL + (255,), width=max(1, int(1.0 * S)))
        d.ellipse(sc([(x - 0.8, y - 0.6), (x + 0.8, y + 0.4)]), fill=PINKD + (255,))                    # its pore
    drop(lay, im, 60)
    return im


def skeleton(d, cx, cy, L, ang, rng):
    def P(u, v): return (cx + u * math.cos(ang) - v * math.sin(ang), cy + u * math.sin(ang) + v * math.cos(ang))
    # the spine
    d.line(sc([P(-L * 0.42, 0), P(L * 0.38, 0)]), fill=OL, width=int(2.6 * S))
    d.line(sc([P(-L * 0.42, 0), P(L * 0.38, 0)]), fill=BONE + (255,), width=int(1.4 * S))
    n = int(L / 5.0)
    for k in range(n):                                                                           # ribs in fans, the long ones forward
        u = -L * 0.3 + k * (L * 0.62 / n)
        h = L * 0.22 * (1 - abs(u + L * 0.02) / (L * 0.42)) + 1.5
        for s in (-1, 1):
            rib = [P(u, 0), P(u - h * 0.35, s * h * 0.6), P(u - h * 0.55, s * h)]
            d.line(sc(rib), fill=OL, width=max(1, int(2.0 * S)), joint='curve')
            d.line(sc(rib), fill=BONE + (255,), width=max(1, int(0.9 * S)), joint='curve')
    # the skull: a wedge with an eye socket and the jaw a little open
    sk = [P(L * 0.36, -L * 0.1), P(L * 0.52, -L * 0.05), P(L * 0.6, 0), P(L * 0.52, L * 0.07), P(L * 0.36, L * 0.11)]
    d.polygon(sc(sk), fill=BONE + (255,), outline=OL)
    d.line(sc(sk + [sk[0]]), fill=OL, width=int(1.2 * S))
    e = P(L * 0.45, -L * 0.02)
    d.ellipse(sc([(e[0] - 1.8, e[1] - 1.8), (e[0] + 1.8, e[1] + 1.8)]), fill=OL)
    d.line(sc([P(L * 0.5, L * 0.06), P(L * 0.62, L * 0.12)]), fill=BONED + (255,), width=max(1, int(1 * S)))
    # the tail's rays
    for s in (-1, 1):
        for k in range(4):
            t = (k + 1) / 4
            d.line(sc([P(-L * 0.42, 0), P(-L * 0.42 - L * 0.16, s * L * 0.16 * t)]), fill=BONED + (255,), width=max(1, int(0.8 * S)))


def skeletons(seed):
    rng = random.Random(seed)
    im = new()
    sc_lay = new(); sd = ImageDraw.Draw(sc_lay)
    lay = new(); d = ImageDraw.Draw(lay)
    n = rng.choice([1, 2, 2, 3])
    for i in range(n):
        cx, cy = (64 + rng.uniform(-8, 8), 64 + rng.uniform(-8, 8)) if n == 1 else (64 + rng.uniform(-14, 14), 30 + i * (68 / (n - 1)) + rng.uniform(-4, 4))
        L = rng.uniform(56, 76) if n == 1 else rng.uniform(36, 52)
        for k in range(40):                                                                      # the drift of scales round it
            x, y = cx + rng.gauss(0, L * 0.3), cy + rng.gauss(0, L * 0.22)
            r = rng.uniform(0.8, 1.6)
            sd.ellipse(sc([(x - r, y - r * 0.7), (x + r, y + r * 0.7)]), fill=(200, 210, 220, rng.randint(120, 220)))
        skeleton(d, cx, cy, L, (rng.uniform(-0.5, 0.5) if n > 1 else rng.uniform(0, 6.283)) + (math.pi if rng.random() < 0.5 else 0), rng)
    im.alpha_composite(sc_lay)
    drop(lay, im, 70)
    return im


for n, sd in zip('ABC', (4821, 4822, 4823)):
    save(buds(sd), 'TasteBuds', 'TasteBuds' + n)
    save(skeletons(sd + 10), 'PickedSkeletons', 'PickedSkeletons' + n)
print('ok')
